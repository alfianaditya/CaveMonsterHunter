using System.Collections.Generic;
using DeepDelve.Battle;
using DeepDelve.Cards;
using UnityEngine;

namespace DeepDelve.Run
{
    /// <summary>
    /// All tuning for one run in a single asset: player stats, starting deck, reward pool and
    /// the ordered list of stages. Balancing never requires touching code.
    /// </summary>
    [CreateAssetMenu(menuName = "Deep Delve/Run Config", fileName = "RunConfig")]
    public class RunConfig : ScriptableObject
    {
        [Header("Player")]
        [SerializeField, Min(1)] private int playerMaxHp = 50;
        [SerializeField, Min(0)] private int energyPerTurn = 3;
        [SerializeField, Min(1)] private int cardsPerTurn = 5;

        [Header("Cards")]
        [Tooltip("One entry per copy: list a card 5 times to start with 5 copies.")]
        [SerializeField] private List<CardData> startingDeck = new List<CardData>();
        [SerializeField] private List<CardData> rewardPool = new List<CardData>();
        [SerializeField, Min(1)] private int rewardChoices = 3;

        [Header("Stages (in order, last one is the boss)")]
        [SerializeField] private List<EnemyData> stages = new List<EnemyData>();

        public int PlayerMaxHp => playerMaxHp;
        public int EnergyPerTurn => energyPerTurn;
        public int CardsPerTurn => cardsPerTurn;
        public IReadOnlyList<CardData> StartingDeck => startingDeck;
        public IReadOnlyList<CardData> RewardPool => rewardPool;
        public int RewardChoices => rewardChoices;
        public IReadOnlyList<EnemyData> Stages => stages;

#if UNITY_EDITOR
        /// <summary>Editor-only: used by the content generator. Player numbers keep their inspector values.</summary>
        public void EditorSetup(List<CardData> startingDeck, List<CardData> rewardPool, List<EnemyData> stages)
        {
            this.startingDeck = startingDeck;
            this.rewardPool = rewardPool;
            this.stages = stages;
        }
#endif
    }
}
