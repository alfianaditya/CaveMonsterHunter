using System.Collections.Generic;
using UnityEngine;

namespace DeepDelve.Cards
{
    /// <summary>
    /// A card definition: pure data, shared by every copy of the card. Never modified at runtime;
    /// per-copy state lives in <see cref="CardInstance"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Deep Delve/Card", fileName = "NewCard")]
    public class CardData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField, Min(0)] private int cost;
        [SerializeReference] private List<CardEffect> effects = new List<CardEffect>();

        public string Id => id;
        public string DisplayName => displayName;
        public int Cost => cost;
        public IReadOnlyList<CardEffect> Effects => effects;

        /// <summary>The first effect decides the category, so list the main effect first.</summary>
        public EffectKind Kind => effects[0].Kind;

        /// <summary>Rules text generated from the effects, so text and behaviour can never disagree.</summary>
        public string GetDescription(EffectContext ctx) => EffectResolver.Describe(effects, ctx);

#if UNITY_EDITOR
        /// <summary>Editor-only: used by the content generator to fill the asset.</summary>
        public void EditorSetup(string id, string displayName, int cost, List<CardEffect> effects)
        {
            this.id = id;
            this.displayName = displayName;
            this.cost = cost;
            this.effects = effects;
        }
#endif
    }
}
