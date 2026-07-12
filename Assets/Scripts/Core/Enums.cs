namespace AlgoRun.Core
{
    /// <summary>
    /// The three sorting algorithms the game teaches, one per level.
    /// </summary>
    public enum AlgorithmType
    {
        BubbleSort = 0,
        SelectionSort = 1,
        InsertionSort = 2
    }

    /// <summary>
    /// A single conceptual action a sorting algorithm performs.
    /// These drive both the teaching HUD (what is being compared / swapped)
    /// and the visual highlighting of blocks.
    /// </summary>
    public enum SortStepType
    {
        /// <summary>Two elements are being looked at / compared.</summary>
        Compare,
        /// <summary>Two elements should exchange places.</summary>
        Swap,
        /// <summary>Selection sort: this index is the current minimum candidate.</summary>
        SelectMinimum,
        /// <summary>Insertion sort: this index is the element currently being inserted.</summary>
        SelectKey,
        /// <summary>Insertion sort: the key is shifted / placed at this index.</summary>
        Insert,
        /// <summary>An element is now in its final sorted position.</summary>
        MarkSorted,
        /// <summary>The array is fully sorted. Nothing left to do.</summary>
        Done
    }

    /// <summary>
    /// High level state of a single gameplay level.
    /// </summary>
    public enum LevelState
    {
        Playing,
        Paused,
        Completed
    }
}
