using DeepDelve.Battle;
using TMPro;
using UnityEngine;

namespace DeepDelve.UI
{
    /// <summary>Player resources that are not part of <see cref="CombatantView"/>: energy and pile sizes.</summary>
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text energyText;
        [SerializeField] private TMP_Text drawPileText;
        [SerializeField] private TMP_Text discardPileText;

        private BattleStateMachine battle;

        public void Bind(BattleStateMachine target)
        {
            Unbind();
            battle = target;
            battle.EnergyChanged += OnEnergyChanged;
            battle.Deck.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            if (battle == null)
                return;
            battle.EnergyChanged -= OnEnergyChanged;
            battle.Deck.Changed -= Refresh;
            battle = null;
        }

        private void OnEnergyChanged(int _) => Refresh();

        private void Refresh()
        {
            energyText.text = $"Energy {battle.Energy}/{battle.EnergyPerTurn}";
            drawPileText.text = $"Draw pile: {battle.Deck.DrawPileCount}";
            discardPileText.text = $"Discard: {battle.Deck.DiscardPileCount}";
        }
    }
}
