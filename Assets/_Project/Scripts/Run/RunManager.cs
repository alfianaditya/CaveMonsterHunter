using System;
using System.Collections.Generic;
using System.Linq;
using DeepDelve.Battle;
using DeepDelve.Cards;
using DeepDelve.Core;

namespace DeepDelve.Run
{
    /// <summary>
    /// Owns everything that outlives a single battle: the run deck, player HP, depth and the Mining
    /// Report stats. Flow: battle → reward → next battle, until the last stage is won or the player dies.
    /// Plain C#, so the editor simulator can play full runs without a scene.
    /// </summary>
    public class RunManager
    {
        private readonly RunConfig config;
        private readonly Random rng;

        private List<CardInstance> deck;
        private List<CardData> pendingReward = new List<CardData>();
        private int playerHp;

        /// <summary>Current stage, counted from 1.</summary>
        public int Depth { get; private set; }
        public int MaxDepth => config.Stages.Count;

        /// <summary>HP removed from enemies this run. Damage absorbed by Block does not count.</summary>
        public int TotalDamageDealt { get; private set; }
        public int CardsAdded { get; private set; }

        /// <summary>Raised right before a battle starts, so views can bind to it.</summary>
        public event Action<BattleStateMachine> BattleStarted;

        /// <summary>Raised after a non-final victory. Answer with ChooseReward or SkipReward.</summary>
        public event Action<IReadOnlyList<CardData>> RewardOffered;

        /// <summary>Raised when the run is over. True = the final stage was cleared.</summary>
        public event Action<bool> RunEnded;

        public RunManager(RunConfig config, Random rng)
        {
            this.config = config;
            this.rng = rng;
        }

        /// <summary>Resets all run state and enters Depth 1.</summary>
        public void StartNewRun()
        {
            deck = config.StartingDeck.Select(data => new CardInstance(data)).ToList();
            pendingReward.Clear();
            playerHp = config.PlayerMaxHp;
            Depth = 0;
            TotalDamageDealt = 0;
            CardsAdded = 0;
            StartNextBattle();
        }

        /// <summary>Adds one of the offered cards to the run deck and descends.</summary>
        public void ChooseReward(CardData card)
        {
            if (!pendingReward.Contains(card))
                return;

            deck.Add(new CardInstance(card));
            CardsAdded++;
            LeaveReward();
        }

        /// <summary>Descends without adding a card.</summary>
        public void SkipReward()
        {
            if (pendingReward.Count > 0)
                LeaveReward();
        }

        private void LeaveReward()
        {
            pendingReward.Clear();
            StartNextBattle();
        }

        private void StartNextBattle()
        {
            Depth++;
            var player = new Combatant("Miner", config.PlayerMaxHp, playerHp);
            var enemy = new Enemy(config.Stages[Depth - 1]);
            var battle = new BattleStateMachine(player, enemy, new DeckManager(deck, rng),
                config.EnergyPerTurn, config.CardsPerTurn);

            enemy.Combatant.DamageTaken += hpLost => TotalDamageDealt += hpLost;
            BattleStarted?.Invoke(battle);

            // Subscribed after the views, so they finish drawing the last hit before the run moves on.
            battle.StateChanged += state => OnBattleStateChanged(battle, state);
            battle.Start();
        }

        private void OnBattleStateChanged(BattleStateMachine battle, BattleState state)
        {
            if (state == BattleState.Defeat)
            {
                RunEnded?.Invoke(false);
            }
            else if (state == BattleState.Victory)
            {
                playerHp = battle.Player.Hp;
                if (Depth == MaxDepth)
                    RunEnded?.Invoke(true);
                else
                    OfferReward();
            }
        }

        /// <summary>Shuffles a copy of the pool and takes the first few: random, and never a duplicate offer.</summary>
        private void OfferReward()
        {
            var pool = new List<CardData>(config.RewardPool);
            pool.Shuffle(rng);
            pendingReward = pool.Take(config.RewardChoices).ToList();
            RewardOffered?.Invoke(pendingReward);
        }
    }
}
