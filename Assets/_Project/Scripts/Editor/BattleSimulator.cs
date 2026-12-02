using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DeepDelve.Battle;
using DeepDelve.Cards;
using DeepDelve.Core;
using DeepDelve.Run;
using UnityEditor;
using UnityEngine;

namespace DeepDelve.EditorTools
{
    /// <summary>
    /// Plays a whole run with a simple auto-player (play the first affordable card until none are left)
    /// and logs every step. Used to test the battle logic without UI and to sanity-check balance.
    /// It only talks to the battle through its public commands and events, exactly like the UI will.
    /// </summary>
    public static class BattleSimulator
    {
        private const string RunConfigPath = "Assets/_Project/Data/RunConfig.asset";
        private const int MaxTurnsPerBattle = 30;
        private const int MaxPlaysPerTurn = 20; // safety net against 0-cost draw loops

        [MenuItem("Tools/Deep Delve/Simulate Run (Auto-Play)")]
        public static void SimulateRun()
        {
            RunConfig config = AssetDatabase.LoadAssetAtPath<RunConfig>(RunConfigPath);
            if (config == null)
            {
                Debug.LogError("[Sim] RunConfig not found. Run Tools/Deep Delve/Generate Content first.");
                return;
            }

            int seed = Environment.TickCount;
            var rng = new System.Random(seed);
            List<CardInstance> runDeck = config.StartingDeck.Select(data => new CardInstance(data)).ToList();
            int playerHp = config.PlayerMaxHp;

            for (int depth = 1; depth <= config.Stages.Count; depth++)
            {
                var player = new Combatant("Miner", config.PlayerMaxHp, playerHp);
                var enemy = new Enemy(config.Stages[depth - 1]);
                var battle = new BattleStateMachine(player, enemy, new DeckManager(runDeck, rng),
                    config.EnergyPerTurn, config.CardsPerTurn);

                var log = new StringBuilder($"[Sim] Depth {depth}: {enemy.Data.DisplayName} (seed {seed})\n");
                LogEvents(battle, log);

                battle.Start();
                while (battle.State == BattleState.PlayerTurn && battle.TurnNumber <= MaxTurnsPerBattle)
                {
                    AutoPlayTurn(battle);
                    battle.EndTurn();
                }
                Debug.Log(log.ToString());

                if (battle.State != BattleState.Victory)
                {
                    Debug.Log($"[Sim] Run lost at depth {depth}.");
                    return;
                }
                playerHp = player.Hp;
            }
            Debug.Log($"[Sim] Run won with {playerHp}/{config.PlayerMaxHp} HP left.");
        }

        private static void AutoPlayTurn(BattleStateMachine battle)
        {
            for (int plays = 0; plays < MaxPlaysPerTurn; plays++)
            {
                CardInstance card = battle.Deck.Hand.FirstOrDefault(battle.CanPlay);
                if (card == null)
                    return;
                battle.TryPlayCard(card);
            }
        }

        private static void LogEvents(BattleStateMachine battle, StringBuilder log)
        {
            Combatant player = battle.Player;
            Combatant enemy = battle.Enemy.Combatant;

            battle.StateChanged += state =>
            {
                if (state == BattleState.PlayerTurn)
                {
                    EnemyIntent intent = battle.Enemy.CurrentIntent;
                    log.AppendLine($"-- Turn {battle.TurnNumber} | {Describe(player)} | {Describe(enemy)}");
                    log.AppendLine($"   Intent: {intent.Label} ({Flatten(intent.GetDescription(battle.EnemyContext))})");
                    log.AppendLine($"   Hand: {string.Join(", ", battle.Deck.Hand)} | Draw {battle.Deck.DrawPileCount} / Discard {battle.Deck.DiscardPileCount}");
                }
                else if (battle.IsOver)
                {
                    log.AppendLine($"== {state} on turn {battle.TurnNumber} | {Describe(player)}");
                }
            };
            battle.CardPlayed += card =>
                log.AppendLine($"   Play {card.Data.DisplayName} -> {Describe(enemy)} | Energy {battle.Energy}");
            battle.EnemyActed += intent =>
                log.AppendLine($"   {enemy.Name} uses {intent.Label} -> {Describe(player)}");
            battle.Deck.Reshuffled += () =>
                log.AppendLine("   (discard pile shuffled into draw pile)");
        }

        private static string Describe(Combatant c)
        {
            string text = $"{c.Name} {c.Hp}/{c.MaxHp} HP, {c.Block} Block";
            int vulnerable = c.GetStacks(StatusType.Vulnerable);
            return vulnerable > 0 ? $"{text}, Vulnerable {vulnerable}" : text;
        }

        private static string Flatten(string text) => text.Replace("\n", " ");
    }
}
