using System.Collections.Generic;
using System.IO;
using System.Text;
using DeepDelve.Battle;
using DeepDelve.Cards;
using DeepDelve.Cards.Effects;
using DeepDelve.Core;
using DeepDelve.Run;
using UnityEditor;
using UnityEngine;

namespace DeepDelve.EditorTools
{
    /// <summary>
    /// Builds every card, enemy and the run config from code. Existing assets are updated in place,
    /// so their GUIDs (and any scene references to them) survive re-generation.
    /// </summary>
    public static class ContentGenerator
    {
        private const string CardFolder = "Assets/_Project/Data/Cards";
        private const string EnemyFolder = "Assets/_Project/Data/Enemies";
        private const string RunConfigPath = "Assets/_Project/Data/RunConfig.asset";

        [MenuItem("Tools/Deep Delve/Generate Content")]
        public static void Generate()
        {
            EnsureFolder(CardFolder);
            EnsureFolder(EnemyFolder);

            // Starting deck cards
            CardData pickaxeSwing = CreateCard("pickaxe_swing", "Pickaxe Swing", 1, new DealDamage(6));
            CardData brace = CreateCard("brace", "Brace", 1, new GainBlock(5));
            CardData chisel = CreateCard("chisel", "Chisel", 1, new ApplyStatus(StatusType.Vulnerable, 2));

            var startingDeck = new List<CardData>();
            AddCopies(startingDeck, pickaxeSwing, 5);
            AddCopies(startingDeck, brace, 4);
            AddCopies(startingDeck, chisel, 1);

            var rewardPool = new List<CardData>
            {
                CreateCard("heavy_swing", "Heavy Swing", 2, new DealDamage(14)),
                CreateCard("quick_jabs", "Quick Jabs", 1, new DealDamage(4, hits: 2)),
                CreateCard("dynamite", "Dynamite", 2, new DealDamage(8), new ApplyStatus(StatusType.Vulnerable, 2)),
                CreateCard("find_the_crack", "Find the Crack", 1, new ConditionalDamage(StatusType.Vulnerable, 5, 10)),
                CreateCard("rock_wall", "Rock Wall", 2, new GainBlock(12)),
                CreateCard("steady_footing", "Steady Footing", 1, new GainBlock(4), new DrawCards(1)),
                CreateCard("boulder_bash", "Boulder Bash", 1, new DamageEqualToBlock()),
                CreateCard("read_the_map", "Read the Map", 1, new DrawCards(2)),
                CreateCard("ration", "Ration", 0, new GainEnergy(1)),
                CreateCard("scout_ahead", "Scout Ahead", 0, new DrawCards(1)),
            };

            var stages = new List<EnemyData>
            {
                CreateEnemy("cave_bat", "Cave Bat", 30,
                    new EnemyIntent("Bite", new DealDamage(7)),
                    new EnemyIntent("Bite", new DealDamage(5), new GainBlock(5))),

                CreateEnemy("stone_golem", "Stone Golem", 40,
                    new EnemyIntent("Harden", new GainBlock(10)),
                    new EnemyIntent("Slam", new DealDamage(12)),
                    new EnemyIntent("Punch", new DealDamage(6))),

                CreateEnemy("the_burrower", "The Burrower", 80,
                    new EnemyIntent("Tremor", new ApplyStatus(StatusType.Vulnerable, 2)),
                    new EnemyIntent("Bite", new DealDamage(12)),
                    new EnemyIntent("Thrash", new DealDamage(5, hits: 2)),
                    new EnemyIntent("Bite", new DealDamage(15))),
            };

            RunConfig config = LoadOrCreate<RunConfig>(RunConfigPath);
            config.EditorSetup(startingDeck, rewardPool, stages);
            EditorUtility.SetDirty(config);

            AssetDatabase.SaveAssets();
            Selection.activeObject = config;
            Debug.Log(BuildSummary(config));
        }

        private static CardData CreateCard(string id, string displayName, int cost, params CardEffect[] effects)
        {
            CardData card = LoadOrCreate<CardData>($"{CardFolder}/{id}.asset");
            card.EditorSetup(id, displayName, cost, new List<CardEffect>(effects));
            EditorUtility.SetDirty(card);
            return card;
        }

        private static EnemyData CreateEnemy(string id, string displayName, int maxHp, params EnemyIntent[] intents)
        {
            EnemyData enemy = LoadOrCreate<EnemyData>($"{EnemyFolder}/{id}.asset");
            enemy.EditorSetup(id, displayName, maxHp, new List<EnemyIntent>(intents));
            EditorUtility.SetDirty(enemy);
            return enemy;
        }

        private static void AddCopies(List<CardData> deck, CardData card, int copies)
        {
            for (int i = 0; i < copies; i++)
                deck.Add(card);
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
                return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Prints the generated text of every card and intent so content can be checked at a glance.</summary>
        private static string BuildSummary(RunConfig config)
        {
            var sb = new StringBuilder("[Deep Delve] Content generated.\n");

            sb.AppendLine($"Starting deck ({config.StartingDeck.Count} cards):");
            var listed = new HashSet<CardData>();
            foreach (CardData card in config.StartingDeck)
                if (listed.Add(card))
                    AppendCard(sb, card);

            sb.AppendLine($"Reward pool ({config.RewardPool.Count} cards):");
            foreach (CardData card in config.RewardPool)
                AppendCard(sb, card);

            sb.AppendLine("Stages:");
            foreach (EnemyData enemy in config.Stages)
            {
                sb.AppendLine($"  {enemy.DisplayName} ({enemy.MaxHp} HP)");
                foreach (EnemyIntent intent in enemy.Intents)
                    sb.AppendLine($"    {intent.Label}: {intent.GetDescription(null).Replace("\n", " ")}");
            }
            return sb.ToString();
        }

        private static void AppendCard(StringBuilder sb, CardData card) =>
            sb.AppendLine($"  {card.DisplayName} [{card.Cost}E]: {card.GetDescription(null).Replace("\n", " ")}");
    }
}
