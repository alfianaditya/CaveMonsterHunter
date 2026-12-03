using System;
using UnityEngine;

namespace DeepDelve.Cards.Effects
{
    /// <summary>The source gains Block, which absorbs damage until the source's next turn starts.</summary>
    [Serializable]
    public class GainBlock : CardEffect
    {
        [SerializeField, Min(0)] private int amount;

        public GainBlock() { } // required by Unity serialization

        public GainBlock(int amount)
        {
            this.amount = amount;
        }

        public override EffectKind Kind => EffectKind.Block;

        public override void Execute(EffectContext ctx) => ctx.Source.GainBlock(amount);

        public override string GetDescription(EffectContext ctx) => $"Gain {amount} Block.";
    }
}
