using System;
using UnityEngine;

namespace DeepDelve.Cards.Effects
{
    /// <summary>Deal <c>amount</c> damage to the target, <c>hits</c> times. Each hit is modified separately.</summary>
    [Serializable]
    public class DealDamage : CardEffect
    {
        [SerializeField, Min(0)] private int amount;
        [SerializeField, Min(1)] private int hits = 1;

        public DealDamage() { } // required by Unity serialization

        public DealDamage(int amount, int hits = 1)
        {
            this.amount = amount;
            this.hits = hits;
        }

        public override EffectKind Kind => EffectKind.Attack;

        public override void Execute(EffectContext ctx)
        {
            for (int i = 0; i < hits && !ctx.Target.IsDead; i++)
                ctx.Target.TakeDamage(amount);
        }

        public override string GetDescription(EffectContext ctx)
        {
            int damage = PreviewDamage(ctx, amount);
            return hits > 1 ? $"Deal {damage} damage {hits} times." : $"Deal {damage} damage.";
        }
    }
}
