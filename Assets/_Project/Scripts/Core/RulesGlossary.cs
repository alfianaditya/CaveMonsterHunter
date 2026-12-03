using System;
using System.Collections.Generic;

namespace DeepDelve.Core
{
    /// <summary>
    /// Player-facing explanations of game terms. Tooltips look up whichever terms appear in a text,
    /// so any new card that mentions a known term gets its tooltip for free.
    /// </summary>
    public static class RulesGlossary
    {
        private static readonly (string term, string explanation)[] Entries =
        {
            (nameof(StatusType.Vulnerable),
                $"Takes {Combatant.VulnerableDamagePercent - 100}% more damage, rounded down. " +
                "Loses 1 stack after each enemy turn."),
            ("Block", "Absorbs damage before HP. Removed at the start of its owner's next turn."),
            ("Energy", "Pays for cards. Refills at the start of your turn; unused Energy is lost."),
            ("Draw pile", "Cards you will draw. When it is empty, the discard pile is shuffled into it."),
            ("Discard", "Played cards, and cards left in hand at end of turn, go here.")
        };

        /// <summary>Explanations for every known term found in the text, or an empty string if none.</summary>
        public static string ExplainTermsIn(string text)
        {
            var lines = new List<string>();
            foreach ((string term, string explanation) in Entries)
                if (text.Contains(term, StringComparison.Ordinal))
                    lines.Add($"<b>{term}</b>: {explanation}");
            return string.Join("\n\n", lines);
        }
    }
}
