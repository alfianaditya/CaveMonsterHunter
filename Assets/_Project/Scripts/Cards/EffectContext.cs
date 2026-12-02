using DeepDelve.Core;

namespace DeepDelve.Cards
{
    /// <summary>
    /// Everything an effect needs to resolve: who is acting, who is on the other side, and
    /// (for the player only) access to deck and energy.
    /// </summary>
    public class EffectContext
    {
        /// <summary>The combatant playing the card or executing the intent.</summary>
        public Combatant Source { get; }

        /// <summary>The opposing combatant.</summary>
        public Combatant Target { get; }

        /// <summary>Null when the source is an enemy: enemies have no deck or energy.</summary>
        public IPlayerActions PlayerActions { get; }

        public EffectContext(Combatant source, Combatant target, IPlayerActions playerActions)
        {
            Source = source;
            Target = target;
            PlayerActions = playerActions;
        }
    }
}
