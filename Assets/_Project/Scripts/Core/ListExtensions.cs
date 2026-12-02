using System.Collections.Generic;

namespace DeepDelve.Core
{
    /// <summary>Small list helpers shared by gameplay systems.</summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Fisher–Yates shuffle: walk from the end, swap each item with a random earlier (or same) one.
        /// Every ordering is equally likely. The caller passes the RNG so results can be seeded.
        /// </summary>
        public static void Shuffle<T>(this IList<T> list, System.Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1); // 0..i inclusive
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
