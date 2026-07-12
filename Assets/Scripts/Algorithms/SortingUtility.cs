using System;
using System.Collections.Generic;
using AlgoRun.Core;

namespace AlgoRun.Algorithms
{
    /// <summary>
    /// Pure, engine-independent helpers shared by the gameplay and scoring code.
    /// Keeping these free of UnityEngine references makes them trivially unit-testable.
    /// </summary>
    public static class SortingUtility
    {
        /// <summary>
        /// Factory (Simple Factory pattern) that maps a level's algorithm type to a
        /// concrete visualiser strategy.
        /// </summary>
        public static ISortingAlgorithm Create(AlgorithmType type)
        {
            switch (type)
            {
                case AlgorithmType.SelectionSort: return new SelectionSort();
                case AlgorithmType.InsertionSort: return new InsertionSort();
                case AlgorithmType.BubbleSort:
                default: return new BubbleSort();
            }
        }

        /// <summary>True if the array is in non-decreasing (ascending) order.</summary>
        public static bool IsSorted(IReadOnlyList<int> values)
        {
            for (int i = 1; i < values.Count; i++)
            {
                if (values[i - 1] > values[i])
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Number of inversions = the minimum number of ADJACENT swaps required to
        /// sort the array. Because the game's core mechanic is swapping neighbouring
        /// blocks, this is the theoretically optimal move count used for the 3-star
        /// rating. Computed in O(n^2), which is ample for the tiny arrays used here.
        /// </summary>
        public static int CountInversions(IReadOnlyList<int> values)
        {
            int inversions = 0;
            for (int i = 0; i < values.Count; i++)
            {
                for (int j = i + 1; j < values.Count; j++)
                {
                    if (values[i] > values[j])
                    {
                        inversions++;
                    }
                }
            }
            return inversions;
        }

        /// <summary>
        /// Generates <paramref name="count"/> distinct random values, shuffled into an
        /// order that is guaranteed not to already be sorted, so every playthrough gets
        /// a fresh puzzle instead of the same fixed numbers every time.
        /// </summary>
        public static int[] GenerateRandomStartingValues(int count, Random random = null)
        {
            random ??= new Random();

            // Draw from a pool comfortably larger than `count` so the chosen values stay
            // varied instead of always being some permutation of 1..count.
            int poolSize = Math.Max(count * 4, 20);
            var pool = new int[poolSize];
            for (int v = 0; v < poolSize; v++)
            {
                pool[v] = v + 1;
            }

            // Fisher-Yates shuffle the pool, then take the first `count` values.
            for (int i = pool.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            var values = new int[count];
            Array.Copy(pool, values, count);

            // Extremely unlikely for count >= 3, but make sure there's always something
            // to solve rather than handing the player an already-sorted row.
            while (count > 1 && IsSorted(values))
            {
                int i = random.Next(values.Length - 1);
                (values[i], values[i + 1]) = (values[i + 1], values[i]);
            }

            return values;
        }

        /// <summary>Counts how many Swap steps a generated trace contains.</summary>
        public static int CountSwaps(IReadOnlyList<SortStep> steps)
        {
            int count = 0;
            for (int i = 0; i < steps.Count; i++)
            {
                if (steps[i].Type == SortStepType.Swap)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Finds the first Swap step in a trace – i.e. the very next swap the algorithm
        /// would perform from the state the trace was generated from. Comparisons and
        /// other bookkeeping steps before it are informational only and never require a
        /// player action, so this is the single source of truth for move validation.
        /// </summary>
        public static bool TryGetNextSwap(IReadOnlyList<SortStep> steps, out SortStep swapStep)
        {
            for (int i = 0; i < steps.Count; i++)
            {
                if (steps[i].Type == SortStepType.Swap)
                {
                    swapStep = steps[i];
                    return true;
                }
            }
            swapStep = default;
            return false;
        }
    }
}
