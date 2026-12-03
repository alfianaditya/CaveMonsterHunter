using DeepDelve.Battle;
using DeepDelve.Cards;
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

        [Header("Intent icon")]
        [SerializeField] private Image intentIcon;
        [SerializeField] private Sprite attackIcon;
        [SerializeField] private Sprite blockIcon;
        [SerializeField] private Sprite statusIcon;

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
            intentIcon.enabled = !battle.IsOver;
            if (battle.IsOver)
            {
                intentText.text = "";
                return;
            }
            EnemyIntent intent = battle.Enemy.CurrentIntent;
            intentText.text = $"Next: {intent.Label}\n{intent.GetDescription(battle.EnemyContext)}";
            intentIcon.sprite = GetIcon(intent.Kind);
        }

        private Sprite GetIcon(EffectKind kind)
        {
            switch (kind)
            {
                case EffectKind.Attack: return attackIcon;
                case EffectKind.Block: return blockIcon;
                default: return statusIcon;
            }
        }
    }
}
