using System;
using System.Collections.Generic;

namespace DeepDelve.Core
{
    /// <summary>
    /// HP, Block and statuses for anything that fights. The player and every enemy use this same
    /// class, so the damage rules are written exactly once.
    /// </summary>
    public class Combatant
    {
        private const int VulnerableDamagePercent = 150;

        private readonly Dictionary<StatusType, int> statuses = new Dictionary<StatusType, int>();

        public string Name { get; }
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public int Block { get; private set; }
        public bool IsDead => Hp <= 0;

        /// <summary>Raised after HP, Block or statuses change. UI listens to refresh.</summary>
        public event Action Changed;

        /// <summary>Raised with the HP actually lost (after Block). Used for run statistics.</summary>
        public event Action<int> DamageTaken;

        public Combatant(string name, int maxHp, int currentHp)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = Math.Clamp(currentHp, 0, maxHp);
        }

        public int GetStacks(StatusType status) =>
            statuses.TryGetValue(status, out int stacks) ? stacks : 0;

        public bool HasStatus(StatusType status) => GetStacks(status) > 0;

        /// <summary>
        /// Damage this combatant would receive from a hit of <paramref name="baseDamage"/>, before Block.
        /// Used both for real hits and for previews on cards and enemy intents.
        /// </summary>
        public int ModifyIncomingDamage(int baseDamage)
        {
            if (HasStatus(StatusType.Vulnerable))
                return baseDamage * VulnerableDamagePercent / 100; // integer division = round down
            return baseDamage;
        }

        /// <summary>Damage order: base → Vulnerable ×1.5 (floor) → Block absorbs → HP. Returns HP lost.</summary>
        public int TakeDamage(int baseDamage)
        {
            int damage = ModifyIncomingDamage(baseDamage);

            int absorbed = Math.Min(Block, damage);
            Block -= absorbed;
            damage -= absorbed;

            int hpLost = Math.Min(Hp, damage);
            Hp -= hpLost;

            Changed?.Invoke();
            if (hpLost > 0)
                DamageTaken?.Invoke(hpLost);
            return hpLost;
        }

        public void GainBlock(int amount)
        {
            Block += amount;
            Changed?.Invoke();
        }

        public void ClearBlock()
        {
            Block = 0;
            Changed?.Invoke();
        }

        public void AddStatus(StatusType status, int stacks)
        {
            statuses[status] = GetStacks(status) + stacks;
            Changed?.Invoke();
        }

        /// <summary>Every status loses 1 stack; statuses at 0 are removed.</summary>
        public void TickStatuses()
        {
            foreach (StatusType status in new List<StatusType>(statuses.Keys))
            {
                int remaining = statuses[status] - 1;
                if (remaining > 0)
                    statuses[status] = remaining;
                else
                    statuses.Remove(status);
            }
            Changed?.Invoke();
        }
    }
}
