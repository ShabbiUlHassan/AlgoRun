using System;
using System.Collections.Generic;
using AlgoRun.Core;

namespace AlgoRun.Algorithms
{
    /// <summary>
    /// Insertion Sort visualiser (Level 3).
    /// Grows a sorted region on the left. Each new "key" element is compared
    /// backwards and shifted into its correct slot within the sorted region.
    /// </summary>
    public sealed class InsertionSort : ISortingAlgorithm
    {
        public string DisplayName => "Insertion Sort";

        public string Instructions =>
            "Treat the first block as a sorted list of one. Take the next block (the " +
            "'key'), slide it left past every bigger block, and drop it into the right " +
            "spot. Repeat until every block has been inserted.";

        /// <summary>
        /// No-op: Insertion Sort's next move is always fully determined by the current
        /// values alone – the already-processed prefix is always genuinely sorted, so a
        /// fresh trace from scratch naturally continues the correct cascade with no need
        /// to remember which key was being inserted.
        /// </summary>
        public void ResetProgress()
        {
        }

        public IReadOnlyList<SortStep> GenerateSteps(int[] values)
        {
            var steps = new List<SortStep>();
            int[] a = (int[])values.Clone();
            int n = a.Length;

            for (int i = 1; i < n; i++)
            {
                int passNumber = i;
                int key = a[i];
                int j = i - 1;

                steps.Add(SortStep.Single(
                    SortStepType.SelectKey, i, passNumber,
                    $"Pick up block {key} to insert into the sorted part"));

                while (j >= 0 && a[j] > key)
                {
                    steps.Add(new SortStep(
                        SortStepType.Compare, j, j + 1, passNumber,
                        $"Block {a[j]} is bigger than key {key} – shift it right"));

                    steps.Add(new SortStep(
                        SortStepType.Swap, j, j + 1, passNumber,
                        $"Slide block {a[j]} one place to the right"));

                    a[j + 1] = a[j];
                    j--;
                }

                a[j + 1] = key;
                steps.Add(SortStep.Single(
                    SortStepType.Insert, j + 1, passNumber,
                    $"Drop key {key} into position {j + 2}"));
            }

            steps.Add(SortStep.Single(SortStepType.Done, 0, 0, "The blocks are sorted!"));
            return steps;
        }

        public bool TryGetSwapTarget(int[] currentValues, int pushedIndex, int dir, out int targetIndex)
        {
            targetIndex = pushedIndex + dir;
            if (targetIndex < 0 || targetIndex >= currentValues.Length)
            {
                return false;
            }

            IReadOnlyList<SortStep> steps = GenerateSteps(currentValues);
            if (!SortingUtility.TryGetNextSwap(steps, out SortStep nextSwap))
            {
                return false; // the key currently being inserted is already in its slot
            }

            int lo = Math.Min(pushedIndex, targetIndex);
            int hi = Math.Max(pushedIndex, targetIndex);
            return lo == nextSwap.IndexA && hi == nextSwap.IndexB;
        }
    }
}
