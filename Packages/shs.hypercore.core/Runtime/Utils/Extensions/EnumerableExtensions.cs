using System;
using System.Collections.Generic;
using System.Linq;

namespace SHS.HyperCore.Core.Utils.Extensions
{
    /// <summary>
    /// Provides utility extension methods for <see cref="IEnumerable{T}"/> collections.
    /// </summary>
    public static class EnumerableExtensions
    {
        private static readonly Random _globalRandom = new Random();

        /// <summary>
        /// Shuffles the elements in the list in place using the Fisher–Yates algorithm.
        /// </summary>
        /// <typeparam name="T">The type of the elements in the list.</typeparam>
        /// <param name="list">The list whose elements should be shuffled.</param>
        /// <param name="random">Optional random number generator. If not provided a shared generator is used.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="list"/> is <c>null</c>.</exception>
        public static void Shuffle<T>(this IList<T> list, Random random = null)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            random ??= _globalRandom;

            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(i + 1);
                (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
            }
        }

        /// <summary>
        /// Gets a random element from the enumerable.
        /// </summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="source">The enumerable to pick an element from.</param>
        /// <param name="random">Optional random number generator. If not provided a shared generator is used.</param>
        /// <returns>A randomly selected element.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the sequence is empty.</exception>
        public static T RandomElement<T>(this IEnumerable<T> source, Random random = null)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            random ??= _globalRandom;

            if (source is IList<T> list && list.Count > 0)
            {
                return list[random.Next(list.Count)];
            }

            using IEnumerator<T> enumerator = source.GetEnumerator();
            if (!enumerator.MoveNext())
            {
                throw new InvalidOperationException("Sequence contains no elements.");
            }

            T current = enumerator.Current;
            int count = 1;

            while (enumerator.MoveNext())
            {
                count++;
                if (random.Next(count) == 0)
                {
                    current = enumerator.Current;
                }
            }

            return current;
        }

        /// <summary>
        /// Determines whether the enumerable is <c>null</c> or contains no elements.
        /// </summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="source">The enumerable to inspect.</param>
        /// <returns><c>true</c> if the enumerable is <c>null</c> or empty; otherwise, <c>false</c>.</returns>
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
        {
            return source == null || !source.Any();
        }

        /// <summary>
        /// Converts the enumerable to a read-only collection, avoiding additional allocations when possible.
        /// </summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="source">The enumerable to convert.</param>
        /// <returns>A read-only collection containing the same elements.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is <c>null</c>.</exception>
        public static IReadOnlyList<T> ToReadOnlyList<T>(this IEnumerable<T> source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (source is IReadOnlyList<T> readOnlyList)
            {
                return readOnlyList;
            }

            return source.ToList();
        }
    }
}
