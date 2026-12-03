using System;
using DeepDelve.Core;
using UnityEngine;

namespace DeepDelve.Cards.Effects
{
    /// <summary>Deal <c>normalAmount</c> damage, or <c>bonusAmount</c> if the target has <c>status</c>.</summary>
    [Serializable]
    public class ConditionalDamage : CardEffect
    {
        [SerializeField] private StatusType status;
        [SerializeField, Min(0)] private int normalAmount;
        [SerializeField, Min(0)] private int bonusAmount;

        public ConditionalDamage() { } // required by Unity serialization

        public ConditionalDamage(StatusType status, int normalAmount, int bonusAmount)
        {
            this.status = status;
            this.normalAmount = normalAmount;
            this.bonusAmount = bonusAmount;
        }

        public override EffectKind Kind => EffectKind.Attack;

        public override void Execute(EffectContext ctx)
        {
            int amount = ctx.Target.HasStatus(status) ? bonusAmount : normalAmount;
            ctx.Target.TakeDamage(amount);
        }

        public override string GetDescription(EffectContext ctx)
        {
            if (ctx?.Target != null && ctx.Target.HasStatus(status))
                return $"Deal {PreviewDamage(ctx, bonusAmount)} damage (target is {status}).";
            return $"Deal {normalAmount} damage. If the target is {status}, deal {bonusAmount} instead.";
        }
    }
}
