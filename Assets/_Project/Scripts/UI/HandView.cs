using System.Collections.Generic;
using DeepDelve.Battle;
using DeepDelve.Cards;
using UnityEngine;

namespace DeepDelve.UI
{
    /// <summary>
    /// Shows the cards in hand and turns clicks into <see cref="BattleStateMachine.TryPlayCard"/>.
    /// One action raises several events (energy, HP, piles), so the hand is only marked dirty and
    /// rebuilt once per frame in LateUpdate.
    /// </summary>
    public class HandView : MonoBehaviour
    {
        [SerializeField] private CardView cardPrefab;

        private readonly List<CardView> views = new List<CardView>();
        private BattleStateMachine battle;
        private bool dirty;

        public void Bind(BattleStateMachine target)
        {
            Unbind();
            battle = target;
            battle.StateChanged += OnStateChanged;
            battle.EnergyChanged += OnEnergyChanged;
            battle.Deck.Changed += MarkDirty;
            battle.Player.Changed += MarkDirty;          // e.g. Boulder Bash text depends on Block
            battle.Enemy.Combatant.Changed += MarkDirty; // e.g. damage text depends on Vulnerable
            MarkDirty();
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            if (battle == null)
                return;
            battle.StateChanged -= OnStateChanged;
            battle.EnergyChanged -= OnEnergyChanged;
            battle.Deck.Changed -= MarkDirty;
            battle.Player.Changed -= MarkDirty;
            battle.Enemy.Combatant.Changed -= MarkDirty;
            battle = null;
        }

        private void OnStateChanged(BattleState _) => MarkDirty();
        private void OnEnergyChanged(int _) => MarkDirty();
        private void MarkDirty() => dirty = true;

        private void LateUpdate()
        {
            if (!dirty || battle == null)
                return;
            dirty = false;
            Rebuild();
        }

        private void Rebuild()
        {
            foreach (CardView view in views)
                Destroy(view.gameObject);
            views.Clear();

            foreach (CardInstance card in battle.Deck.Hand)
            {
                CardView view = Instantiate(cardPrefab, transform);
                view.Show(card.Data, battle.PlayerContext, battle.CanPlay(card));
                view.Clicked += () => battle.TryPlayCard(card);
                views.Add(view);
            }
        }
    }
}
