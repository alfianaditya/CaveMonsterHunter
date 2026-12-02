using DeepDelve.Core;

namespace DeepDelve.Battle
{
    /// <summary>
    /// A live enemy in battle: its definition, its <see cref="Combatant"/> state, and where it is in
    /// its repeating intent pattern. The next move is always known, so the player can plan around it.
    /// </summary>
    public class Enemy
    {
        private int intentIndex;

        public EnemyData Data { get; }
        public Combatant Combatant { get; }
        public EnemyIntent CurrentIntent => Data.Intents[intentIndex];

        public Enemy(EnemyData data)
        {
            Data = data;
            Combatant = new Combatant(data.DisplayName, data.MaxHp, data.MaxHp);
        }

        /// <summary>Moves to the next intent, looping back to the first after the last.</summary>
        public void AdvanceIntent()
        {
            intentIndex = (intentIndex + 1) % Data.Intents.Count;
        }
    }
}
