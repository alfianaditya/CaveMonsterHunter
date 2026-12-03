using System;

namespace DeepDelve.Cards
{
    /// <summary>
    /// One rule a card (or an enemy intent) performs. Stored inside assets with [SerializeReference],
    /// so a card is just a list of these. Add a new mechanic = add a new subclass.
    /// </summary>
    [Serializable]
    public abstract class CardEffect
    {
        public abstract EffectKind Kind { get; }

        public abstract void Execute(EffectContext ctx);

        /// <summary>
        /// Player-facing rules text. With a context (in battle) numbers include modifiers such as
        /// Vulnerable; with null (reward screen, deck view) the base numbers are shown.
        /// </summary>
        public abstract string GetDescription(EffectContext ctx);

        /// <summary>Base damage after the target's modifiers, for previews. Block is not subtracted.</summary>
        protected static int PreviewDamage(EffectContext ctx, int baseDamage) =>
            ctx?.Target != null ? ctx.Target.ModifyIncomingDamage(baseDamage) : baseDamage;
    }
}
