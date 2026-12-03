using System;
using UnityEngine;

namespace DeepDelve.Cards.Effects
{
    /// <summary>The player draws cards. Does nothing when an enemy is the source.</summary>
    [Serializable]
    public class DrawCards : CardEffect
    {
        [SerializeField, Min(1)] private int count = 1;

        public DrawCards() { } // required by Unity serialization

        public DrawCards(int count)
        {
            this.count = count;
        }

        public override EffectKind Kind => EffectKind.Utility;

        public override void Execute(EffectContext ctx) => ctx.PlayerActions?.DrawCards(count);

        public override string GetDescription(EffectContext ctx) =>
            count == 1 ? "Draw 1 card." : $"Draw {count} cards.";
    }
}
