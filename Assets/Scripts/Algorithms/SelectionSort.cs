using System.Collections.Generic;
using AlgoRun.Core;

namespace AlgoRun.Algorithms
{
    /// <summary>
    /// Selection Sort visualiser (Level 2).
    /// For every position from left to right, scan the unsorted remainder to find
    /// the SMALLEST value, then move it into place. The highlighted "minimum"
    /// updates as the scan proceeds so learners can see the search.
    /// </summary>
    public sealed class SelectionSort : ISortingAlgorithm
    {
        public string DisplayName => "Selection Sort";

        public string Instructions =>
            "For each slot from left to right, search the remaining blocks for the " +
            "SMALLEST value, then bring it to that slot. The glowing block marks the " +
            "current smallest found so far.";

        /// <summary>
        /// No-op: Selection Sort's next move is always fully determined by the current
        /// values alone – the first unsorted slot and its true minimum are found by
        /// scanning the array fresh each time, with no traversal state to remember.
        /// </summary>
        public void ResetProgress()
        {
        }

        public IReadOnlyList<SortStep> GenerateSteps(int[] values)
        {
            var steps = new List<SortStep>();
            int[] a = (int[])values.Clone();
            int n = a.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int passNumber = i + 1;
                int minIndex = i;

                steps.Add(SortStep.Single(
                    SortStepType.SelectMinimum, minIndex, passNumber,
                    $"Assume block {a[minIndex]} is the smallest"));

                for (int j = i + 1; j < n; j++)
                {
                    steps.Add(new SortStep(
                        SortStepType.Compare, minIndex, j, passNumber,
                        $"Is block {a[j]} smaller than current smallest {a[minIndex]}?"));

                    if (a[j] < a[minIndex])
                    {
                        minIndex = j;
                        steps.Add(SortStep.Single(
                            SortStepType.SelectMinimum, minIndex, passNumber,
                            $"New smallest is block {a[minIndex]}"));
                    }
                }

                if (minIndex != i)
                {
                    steps.Add(new SortStep(
                        SortStepType.Swap, i, minIndex, passNumber,
                        $"Move smallest block {a[minIndex]} into position {i + 1}"));
                    (a[i], a[minIndex]) = (a[minIndex], a[i]);
                }

                steps.Add(SortStep.Single(
                    SortStepType.MarkSorted, i, passNumber,
                    $"Block {a[i]} is now in its final place"));
            }

            // The last remaining element is automatically in place.
            steps.Add(SortStep.Single(
                SortStepType.MarkSorted, n - 1, n - 1, $"Block {a[n - 1]} is in place"));
            steps.Add(SortStep.Single(SortStepType.Done, 0, 0, "The blocks are sorted!"));
            return steps;
        }

        /// <summary>
        /// Selection Sort's textbook swap exchanges exactly two slots – the first unsorted
        /// position and wherever the minimum happens to be – however far apart they are.
        /// Everything in between is left untouched. The player can only physically reach an
        /// adjacent block, but once they push the block holding the minimum toward home, the
        /// whole swap resolves in that single move (the target slot returned here can be more
        /// than one step away). Pushing anything else, or pushing the minimum the wrong way,
        /// is rejected.
        /// </summary>
        public bool TryGetSwapTarget(int[] currentValues, int pushedIndex, int dir, out int targetIndex)
        {
            targetIndex = -1;

            IReadOnlyList<SortStep> steps = GenerateSteps(currentValues);
            if (!SortingUtility.TryGetNextSwap(steps, out SortStep nextSwap))
            {
                return false; // this slot already holds the correct minimum – nothing to swap
            }

            int homePos = nextSwap.IndexA; // first unsorted slot for this pass
            int minPos = nextSwap.IndexB;  // where the minimum currently sits (always > homePos)

            if (pushedIndex == minPos && dir == -1)
            {
                targetIndex = homePos; // push the minimum home – one swap, no matter the distance
                return true;
            }

            if (pushedIndex == homePos && dir == +1 && homePos + 1 == minPos)
            {
                targetIndex = minPos; // minimum is already adjacent – pushing from the other side works too
                return true;
            }

            return false;
        }
    }
}
