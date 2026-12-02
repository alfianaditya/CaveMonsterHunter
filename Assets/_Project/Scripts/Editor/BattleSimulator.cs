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
    /// Plays a whole run with a simple auto-player (play the first affordable card until none are left,
    /// take a random reward) and logs every step. Used to test the battle logic without UI and to sanity-check balance.
    /// It only talks to the run and battle through their public commands and events, exactly like the UI will.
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
            var run = new RunManager(config, rng);

            BattleStateMachine battle = null;
            IReadOnlyList<CardData> reward = null;
            bool ended = false;
            var log = new StringBuilder();

            run.BattleStarted += started =>
            {
                battle = started;
                log.Clear().AppendLine($"[Sim] Depth {run.Depth}: {battle.Enemy.Data.DisplayName} (seed {seed})");
                LogEvents(battle, log);
            };
            run.RewardOffered += choices => reward = choices;
            run.RunEnded += won =>
            {
                ended = true;
                Debug.Log($"[Sim] Run {(won ? "won" : "lost")} at depth {run.Depth}. " +
                          $"HP {battle.Player.Hp}, damage dealt {run.TotalDamageDealt}, cards added {run.CardsAdded}.");
            };

            run.StartNewRun();
            while (!ended)
            {
                while (!battle.IsOver && battle.TurnNumber <= MaxTurnsPerBattle)
                {
                    AutoPlayTurn(battle);
                    battle.EndTurn();
                }
                Debug.Log(log.ToString());

                if (!battle.IsOver)
                {
                    Debug.LogWarning($"[Sim] Stopped: no winner after {MaxTurnsPerBattle} turns.");
                    return;
                }
                if (!ended)
                    run.ChooseReward(reward[rng.Next(reward.Count)]);
            }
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
