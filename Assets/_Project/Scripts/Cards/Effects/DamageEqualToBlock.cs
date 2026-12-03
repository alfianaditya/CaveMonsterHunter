using System;

namespace DeepDelve.Cards.Effects
{
    /// <summary>Deal damage equal to the source's current Block. Block is not spent.</summary>
    [Serializable]
    public class DamageEqualToBlock : CardEffect
    {
        public override EffectKind Kind => EffectKind.Attack;

        public override void Execute(EffectContext ctx) => ctx.Target.TakeDamage(ctx.Source.Block);

        public override string GetDescription(EffectContext ctx)
        {
            if (ctx?.Source == null)
                return "Deal damage equal to your Block.";
            return $"Deal damage equal to your Block ({PreviewDamage(ctx, ctx.Source.Block)}).";
        }
    }
}
