using DeepDelve.Battle;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeepDelve.UI
{
    /// <summary>
    /// Enemy portrait and its next move. Intent text is generated from the intent's effects with the
    /// enemy's context, so the numbers already include the player's Vulnerable.
    /// </summary>
    public class EnemyView : MonoBehaviour
    {
        [SerializeField] private Image portrait;
        [SerializeField] private TMP_Text intentText;

        private BattleStateMachine battle;

        public void Bind(BattleStateMachine target)
        {
            Unbind();
            battle = target;
            battle.StateChanged += OnStateChanged;
            battle.Player.Changed += Refresh; // player's Vulnerable changes the shown damage

            Sprite sprite = battle.Enemy.Data.Sprite;
            portrait.sprite = sprite;
            portrait.enabled = sprite != null;
            Refresh();
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            if (battle == null)
                return;
            battle.StateChanged -= OnStateChanged;
            battle.Player.Changed -= Refresh;
            battle = null;
        }

        private void OnStateChanged(BattleState _) => Refresh();

        private void Refresh()
        {
            if (battle.IsOver)
            {
                intentText.text = "";
                return;
            }
            EnemyIntent intent = battle.Enemy.CurrentIntent;
            intentText.text = $"Next: {intent.Label}\n{intent.GetDescription(battle.EnemyContext)}";
        }
    }
}
