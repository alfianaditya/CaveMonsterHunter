using System.Collections.Generic;

namespace DeepDelve.Cards
{
    /// <summary>
    /// The single resolution path for both player cards and enemy intents:
    /// effects run in the order they are listed.
    /// </summary>
    public static class EffectResolver
    {
        public static void Resolve(IReadOnlyList<CardEffect> effects, EffectContext ctx)
        {
            foreach (CardEffect effect in effects)
                effect.Execute(ctx);
        }

        /// <summary>Joins every effect's text into one block, one line per effect.</summary>
        public static string Describe(IReadOnlyList<CardEffect> effects, EffectContext ctx)
        {
            var lines = new List<string>(effects.Count);
            foreach (CardEffect effect in effects)
                lines.Add(effect.GetDescription(ctx));
            return string.Join("\n", lines);
        }
    }
}
