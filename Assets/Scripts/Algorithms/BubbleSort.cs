using System;
using System.Collections.Generic;
using AlgoRun.Core;

namespace AlgoRun.Algorithms
{
    /// <summary>
    /// Bubble Sort visualiser (Level 1).
    /// Repeatedly steps through the list, compares each pair of ADJACENT items
    /// and swaps them if they are in the wrong order. After each pass the largest
    /// remaining value has "bubbled" to the end and is marked sorted.
    /// </summary>
    public sealed class BubbleSort : ISortingAlgorithm
    {
        // Where the naive sweep currently stands. Bubble Sort's true next move depends
        // on more than just the current values: a swap made partway through a pass can
        // expose a NEW inversion further back (e.g. [3,4,1,2] -> swap(1,2) -> [3,1,4,2],
        // which now has an earlier inversion at (0,1)), but real Bubble Sort only
        // revisits that on the NEXT full pass – it keeps sweeping forward within the
        // current one. Re-deriving everything from scratch on every push would erase
        // that distinction and collapse into "always fix the leftmost inversion", which
        // is indistinguishable from Insertion Sort. Tracking the cursor here is what
        // keeps the two algorithms genuinely different in play.
        private int _pass;
        private int _sweepIndex;

        public string DisplayName => "Bubble Sort";

        public string Instructions =>
            "Compare each pair of neighbouring blocks. If the left block is bigger " +
            "than the right one, swap them. Repeat pass after pass – the biggest " +
            "block 'bubbles' to the right each time.";

        public void ResetProgress()
        {
            _pass = 0;
            _sweepIndex = 0;
        }

        /// <summary>
        /// Resumes the trace from the current pass/sweep position (both zero at the
        /// start of a level) instead of always restarting at pass 0 – this is what lets
        /// the teaching HUD and move validation always agree on what happens next.
        /// </summary>
        public IReadOnlyList<SortStep> GenerateSteps(int[] values)
        {
            var steps = new List<SortStep>();
            // Work on a copy so the caller's array is untouched.
            int[] a = (int[])values.Clone();
            int n = a.Length;

            for (int pass = _pass; pass < n - 1; pass++)
            {
                int passNumber = pass + 1;
                int startIndex = pass == _pass ? _sweepIndex : 0;

                // Naive sweep: scan every adjacent pair across the row, regardless of
                // which positions already hold their final value.
                for (int i = startIndex; i < n - 1; i++)
                {
                    steps.Add(new SortStep(
                        SortStepType.Compare, i, i + 1, passNumber,
                        $"Comparing block {a[i]} and block {a[i + 1]}"));

                    if (a[i] > a[i + 1])
                    {
                        steps.Add(new SortStep(
                            SortStepType.Swap, i, i + 1, passNumber,
                            $"{a[i]} is bigger than {a[i + 1]} – swap them"));

                        (a[i], a[i + 1]) = (a[i + 1], a[i]);
                    }
                }

                // The value now at the end of this pass's range is finalised.
                steps.Add(SortStep.Single(
                    SortStepType.MarkSorted, n - 1 - pass, passNumber,
                    $"Block {a[n - 1 - pass]} is now in its final place"));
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
                return false; // nothing left for this pass/sweep position to swap
            }

            int lo = Math.Min(pushedIndex, targetIndex);
            int hi = Math.Max(pushedIndex, targetIndex);
            bool matches = lo == nextSwap.IndexA && hi == nextSwap.IndexB;

            if (matches)
            {
                // Advance the cursor past the swap that was just applied, so the next
                // push continues this same pass instead of restarting from position 0.
                _pass = nextSwap.Pass - 1;
                _sweepIndex = nextSwap.IndexA + 1;
            }

            return matches;
        }
    }
}
