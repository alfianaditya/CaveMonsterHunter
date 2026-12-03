using System;
using UnityEngine;

namespace DeepDelve.Cards.Effects
{
    /// <summary>The player gains energy this turn. Does nothing when an enemy is the source.</summary>
    [Serializable]
    public class GainEnergy : CardEffect
    {
        [SerializeField, Min(1)] private int amount = 1;

        public GainEnergy() { } // required by Unity serialization

        public GainEnergy(int amount)
        {
            this.amount = amount;
        }

        public override EffectKind Kind => EffectKind.Utility;

        public override void Execute(EffectContext ctx) => ctx.PlayerActions?.GainEnergy(amount);

        public override string GetDescription(EffectContext ctx) => $"Gain {amount} Energy.";
    }
}
