using System;
using System.Linq;
using DeepDelve.Cards;
using DeepDelve.Core;

namespace DeepDelve.Battle
{
    /// <summary>
    /// Runs one battle as a hand-written state machine:
    /// PlayerTurnStart → PlayerTurn → EnemyTurn → (back to PlayerTurnStart) until Victory or Defeat.
    /// Plain C# with no Unity or UI references: the UI subscribes to the events and calls
    /// <see cref="TryPlayCard"/> / <see cref="EndTurn"/>; a test can drive it the same way.
    /// </summary>
    public class BattleStateMachine : IPlayerActions
    {
        private readonly int energyPerTurn;
        private readonly int cardsPerTurn;

        public BattleState State { get; private set; } = BattleState.NotStarted;
        public bool IsOver => State == BattleState.Victory || State == BattleState.Defeat;
        public int TurnNumber { get; private set; }
        public int Energy { get; private set; }
        public int EnergyPerTurn => energyPerTurn;

        public Combatant Player { get; }
        public Enemy Enemy { get; }
        public DeckManager Deck { get; }

        /// <summary>Context for player cards. Also used by the UI to preview card text.</summary>
        public EffectContext PlayerContext { get; }

        /// <summary>Context for enemy intents. Also used by the UI to preview intent numbers.</summary>
        public EffectContext EnemyContext { get; }

        public event Action<BattleState> StateChanged;
        public event Action<int> EnergyChanged;
        public event Action<CardInstance> CardPlayed;
        public event Action<EnemyIntent> EnemyActed;

        public BattleStateMachine(Combatant player, Enemy enemy, DeckManager deck, int energyPerTurn, int cardsPerTurn)
        {
            Player = player;
            Enemy = enemy;
            Deck = deck;
            this.energyPerTurn = energyPerTurn;
            this.cardsPerTurn = cardsPerTurn;

            PlayerContext = new EffectContext(player, enemy.Combatant, this);
            EnemyContext = new EffectContext(enemy.Combatant, player, null);
        }

        public void Start()
        {
            if (State == BattleState.NotStarted)
                BeginPlayerTurn();
        }

        /// <summary>True if it is the player's turn, the card is in hand and there is enough energy.</summary>
        public bool CanPlay(CardInstance card) =>
            State == BattleState.PlayerTurn && card.Cost <= Energy && Deck.Hand.Contains(card);

        /// <summary>Pays the cost, resolves the card's effects, then discards it.</summary>
        public bool TryPlayCard(CardInstance card)
        {
            if (!CanPlay(card))
                return false;

            SetEnergy(Energy - card.Cost);
            EffectResolver.Resolve(card.Data.Effects, PlayerContext);
            Deck.Discard(card);
            CardPlayed?.Invoke(card);

            CheckBattleOver();
            return true;
        }

        /// <summary>Discards the hand and lets the enemy act. Ignored outside the player's turn.</summary>
        public void EndTurn()
        {
            if (State != BattleState.PlayerTurn)
                return;

            Deck.DiscardHand();
            RunEnemyTurn();
        }

        // IPlayerActions — called by DrawCards / GainEnergy effects.
        public void DrawCards(int count) => Deck.Draw(count);
        public void GainEnergy(int amount) => SetEnergy(Energy + amount);

        private void BeginPlayerTurn()
        {
            TurnNumber++;
            SetState(BattleState.PlayerTurnStart);

            Player.ClearBlock();
            SetEnergy(energyPerTurn);
            Deck.Draw(cardsPerTurn);

            SetState(BattleState.PlayerTurn);
        }

        private void RunEnemyTurn()
        {
            SetState(BattleState.EnemyTurn);

            Enemy.Combatant.ClearBlock();
            EnemyIntent intent = Enemy.CurrentIntent;
            EffectResolver.Resolve(intent.Effects, EnemyContext);
            EnemyActed?.Invoke(intent);

            if (CheckBattleOver())
                return;

            // End of round: every status on both sides loses one stack.
            Player.TickStatuses();
            Enemy.Combatant.TickStatuses();
            Enemy.AdvanceIntent();

            BeginPlayerTurn();
        }

        private bool CheckBattleOver()
        {
            if (Enemy.Combatant.IsDead)
                SetState(BattleState.Victory);
            else if (Player.IsDead)
                SetState(BattleState.Defeat);
            return IsOver;
        }

        private void SetEnergy(int value)
        {
            Energy = value;
            EnergyChanged?.Invoke(Energy);
        }

        private void SetState(BattleState next)
        {
            State = next;
            StateChanged?.Invoke(next);
        }
    }
}
