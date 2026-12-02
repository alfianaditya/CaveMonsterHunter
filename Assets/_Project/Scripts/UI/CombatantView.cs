using System;
using System.Collections.Generic;
using DeepDelve.Core;
using TMPro;
using UnityEngine;

namespace DeepDelve.UI
{
    /// <summary>
    /// Shows name, HP, Block and statuses of one <see cref="Combatant"/>. Used for both the player
    /// and the enemy, mirroring the shared Combatant class on the logic side.
    /// </summary>
    public class CombatantView : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text hpText;
        [SerializeField] private TMP_Text blockText;
        [SerializeField] private TMP_Text statusText;

        private Combatant combatant;

        public void Bind(Combatant target)
        {
            Unbind();
            combatant = target;
            combatant.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            if (combatant != null)
                combatant.Changed -= Refresh;
            combatant = null;
        }

        private void Refresh()
        {
            nameText.text = combatant.Name;
            hpText.text = $"HP {combatant.Hp}/{combatant.MaxHp}";
            blockText.text = combatant.Block > 0 ? $"Block {combatant.Block}" : "";
            statusText.text = FormatStatuses(combatant);
        }

        private static string FormatStatuses(Combatant c)
        {
            var parts = new List<string>();
            foreach (StatusType status in Enum.GetValues(typeof(StatusType)))
            {
                int stacks = c.GetStacks(status);
                if (stacks > 0)
                    parts.Add($"{status} {stacks}");
            }
            return string.Join("  ", parts);
        }
    }
}
