using System;
using System.Collections.Generic;
using DeepDelve.Cards;
using UnityEngine;

namespace DeepDelve.Battle
{
    /// <summary>
    /// One move in an enemy's pattern. Built from the same <see cref="CardEffect"/> classes as
    /// player cards, so enemies follow exactly the same rules.
    /// </summary>
    [Serializable]
    public class EnemyIntent
    {
        [SerializeField] private string label;
        [SerializeReference] private List<CardEffect> effects = new List<CardEffect>();

        public string Label => label;
        public IReadOnlyList<CardEffect> Effects => effects;

        /// <summary>The first effect decides the category, so list the main effect first.</summary>
        public EffectKind Kind => effects[0].Kind;

        public EnemyIntent() { } // required by Unity serialization

        public EnemyIntent(string label, params CardEffect[] effects)
        {
            this.label = label;
            this.effects = new List<CardEffect>(effects);
        }

        public string GetDescription(EffectContext ctx) => EffectResolver.Describe(effects, ctx);
    }
}
