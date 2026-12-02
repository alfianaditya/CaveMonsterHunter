using System;
using System.Collections.Generic;
using System.Linq;
using DeepDelve.Battle;
using DeepDelve.Cards;
using DeepDelve.Core;
using UnityEngine;

namespace DeepDelve.Run
{
    /// <summary>
    /// The scene's entry point. Creates battles from the <see cref="RunConfig"/> and announces them
    /// through events. It never touches UI: UI scripts find this component and subscribe.
    /// </summary>
    public class GameController : MonoBehaviour
    {
        [SerializeField] private RunConfig config;

        private readonly System.Random rng = new System.Random();
        private List<CardInstance> runDeck;

        /// <summary>Raised right before a new battle starts, so views can bind to it.</summary>
        public event Action<BattleStateMachine> BattleStarted;

        private void Start()
        {
            runDeck = config.StartingDeck.Select(data => new CardInstance(data)).ToList();
            StartBattle(config.Stages[0], config.PlayerMaxHp);
        }

        private void StartBattle(EnemyData enemyData, int playerHp)
        {
            var player = new Combatant("Miner", config.PlayerMaxHp, playerHp);
            var enemy = new Enemy(enemyData);
            var deck = new DeckManager(runDeck, rng);

            var battle = new BattleStateMachine(player, enemy, deck, config.EnergyPerTurn, config.CardsPerTurn);
            BattleStarted?.Invoke(battle);
            battle.Start();
        }
    }
}
