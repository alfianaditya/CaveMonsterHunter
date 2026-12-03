using System.Collections.Generic;
using UnityEngine;

namespace DeepDelve.Battle
{
    /// <summary>An enemy definition: stats plus a fixed, repeating list of intents.</summary>
    [CreateAssetMenu(menuName = "Deep Delve/Enemy", fileName = "NewEnemy")]
    public class EnemyData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField, Min(1)] private int maxHp = 1;
        [SerializeField] private Sprite sprite;
        [Tooltip("Shown behind the battle while this enemy's stage is played.")]
        [SerializeField] private Sprite background;
        [SerializeField] private List<EnemyIntent> intents = new List<EnemyIntent>();

        public string Id => id;
        public string DisplayName => displayName;
        public int MaxHp => maxHp;
        public Sprite Sprite => sprite;
        public Sprite Background => background;
        public IReadOnlyList<EnemyIntent> Intents => intents;

#if UNITY_EDITOR
        /// <summary>Editor-only: used by the content generator. Leaves the sprites untouched.</summary>
        public void EditorSetup(string id, string displayName, int maxHp, List<EnemyIntent> intents)
        {
            this.id = id;
            this.displayName = displayName;
            this.maxHp = maxHp;
            this.intents = intents;
        }
#endif
    }
}
