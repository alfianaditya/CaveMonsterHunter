using DeepDelve.Battle;
using DeepDelve.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeepDelve.UI
{
    /// <summary>
    /// Root of the battle UI. Waits for <see cref="RunManager.BattleStarted"/>, hands the battle to
    /// each child view, wires the End Turn button and shows a one-line message about what just happened.
    /// </summary>
    public class BattleScreen : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private CombatantView playerStats;
        [SerializeField] private CombatantView enemyStats;
        [SerializeField] private EnemyView enemyView;
        [SerializeField] private PlayerHUD playerHud;
        [SerializeField] private HandView hand;
        [SerializeField] private Button endTurnButton;
        [SerializeField] private TMP_Text messageText;

        private BattleStateMachine battle;
        private string lastEnemyAction = "";

        // Awake runs before GameController.Start, so we are subscribed before the first battle begins.
        private void Awake()
        {
            game.Run.BattleStarted += Bind;
            endTurnButton.onClick.AddListener(() => battle?.EndTurn());
        }

        private void OnDestroy()
        {
            game.Run.BattleStarted -= Bind;
            Unbind();
        }

        private void Bind(BattleStateMachine target)
        {
            Unbind();
            battle = target;
            lastEnemyAction = "";

            playerStats.Bind(battle.Player);
            enemyStats.Bind(battle.Enemy.Combatant);
            enemyView.Bind(battle);
            playerHud.Bind(battle);
            hand.Bind(battle);

            battle.StateChanged += OnStateChanged;
            battle.EnemyActed += OnEnemyActed;
        }

        private void Unbind()
        {
            if (battle == null)
                return;
            battle.StateChanged -= OnStateChanged;
            battle.EnemyActed -= OnEnemyActed;
            battle = null;
        }

        private void OnEnemyActed(EnemyIntent intent) =>
            lastEnemyAction = $"{battle.Enemy.Data.DisplayName} used {intent.Label}. ";

        private void OnStateChanged(BattleState state)
        {
            endTurnButton.interactable = state == BattleState.PlayerTurn;

            switch (state)
            {
                case BattleState.PlayerTurn:
                    messageText.text = $"Depth {game.Run.Depth}/{game.Run.MaxDepth} | {lastEnemyAction}Turn {battle.TurnNumber}: your move.";
                    break;
                case BattleState.Victory:
                    messageText.text = $"{battle.Enemy.Data.DisplayName} defeated!";
                    break;
                case BattleState.Defeat:
                    messageText.text = "You collapsed in the dark...";
                    break;
            }
        }
    }
}
