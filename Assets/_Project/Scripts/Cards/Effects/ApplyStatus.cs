using System;
using DeepDelve.Core;
using UnityEngine;

namespace DeepDelve.Cards.Effects
{
    /// <summary>Who a status-applying effect lands on, relative to the source.</summary>
    public enum EffectTarget
    {
        Opponent,
        Self
    }

    /// <summary>Add stacks of a status to the opponent or to the source itself.</summary>
    [Serializable]
    public class ApplyStatus : CardEffect
    {
        [SerializeField] private StatusType status;
        [SerializeField, Min(1)] private int stacks = 1;
        [SerializeField] private EffectTarget target;

        public ApplyStatus() { } // required by Unity serialization

        public ApplyStatus(StatusType status, int stacks, EffectTarget target = EffectTarget.Opponent)
        {
            this.status = status;
            this.stacks = stacks;
            this.target = target;
        }

        public override EffectKind Kind => EffectKind.Status;

        public override void Execute(EffectContext ctx)
        {
            Combatant receiver = target == EffectTarget.Self ? ctx.Source : ctx.Target;
            receiver.AddStatus(status, stacks);
        }

        public override string GetDescription(EffectContext ctx) =>
            target == EffectTarget.Self ? $"Gain {stacks} {status}." : $"Apply {stacks} {status}.";
    }
}
