using AlgoRun.Core;

namespace AlgoRun.Algorithms
{
    /// <summary>
    /// An immutable description of one step a sorting algorithm takes.
    /// A full run of an algorithm produces an ordered list of these steps,
    /// which the game uses to (a) count the optimal number of swaps and
    /// (b) drive the real-time teaching HUD and block highlighting.
    /// </summary>
    public readonly struct SortStep
    {
        /// <summary>What kind of action this step represents.</summary>
        public readonly SortStepType Type;

        /// <summary>Primary array index involved in the step.</summary>
        public readonly int IndexA;

        /// <summary>
        /// Secondary array index (for Compare / Swap). -1 when only one index applies.
        /// </summary>
        public readonly int IndexB;

        /// <summary>
        /// 1-based pass number. Sorting algorithms loop over the data in "passes";
        /// the HUD shows the current pass so learners can follow along.
        /// </summary>
        public readonly int Pass;

        /// <summary>A short human-readable explanation shown in the HUD.</summary>
        public readonly string Description;

        public SortStep(SortStepType type, int indexA, int indexB, int pass, string description)
        {
            Type = type;
            IndexA = indexA;
            IndexB = indexB;
            Pass = pass;
            Description = description;
        }

        /// <summary>Convenience factory for a single-index step.</summary>
        public static SortStep Single(SortStepType type, int index, int pass, string description)
        {
            return new SortStep(type, index, -1, pass, description);
        }
    }
}
