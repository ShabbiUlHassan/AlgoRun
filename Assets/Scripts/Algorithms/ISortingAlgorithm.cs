using System.Collections.Generic;

namespace AlgoRun.Algorithms
{
    /// <summary>
    /// Contract for a sorting algorithm that can be *visualised*.
    /// Implementations do not sort in place for the player – instead they emit
    /// an ordered trace of <see cref="SortStep"/>s describing exactly what the
    /// algorithm would do to reach a sorted array. The game replays / inspects
    /// that trace to teach the algorithm and to score the player.
    ///
    /// This is the Strategy pattern: each level plugs in a different strategy
    /// without the rest of the game knowing the details (Open/Closed Principle).
    /// </summary>
    public interface ISortingAlgorithm
    {
        /// <summary>Display name, e.g. "Bubble Sort".</summary>
        string DisplayName { get; }

        /// <summary>
        /// One-paragraph instructions describing how the algorithm works,
        /// shown in the HUD and instructions panel.
        /// </summary>
        string Instructions { get; }

        /// <summary>
        /// Produce the full ordered trace of steps that sort a COPY of the given
        /// values. The input array is never mutated. Some algorithms (Bubble Sort)
        /// resume this trace from their own internal traversal progress rather than
        /// always starting over, because their true next step depends on more than
        /// just the current values – see <see cref="ResetProgress"/>.
        /// </summary>
        IReadOnlyList<SortStep> GenerateSteps(int[] values);

        /// <summary>
        /// Resets any internal traversal progress this algorithm tracks beyond the raw
        /// block values (e.g. Bubble Sort's current pass/sweep position). Must be
        /// called once whenever a level (re)starts, before validating any pushes.
        /// Algorithms whose next move is fully determined by the current values alone
        /// (Selection/Insertion Sort) can leave this a no-op.
        /// </summary>
        void ResetProgress();

        /// <summary>
        /// The player has pushed the block sitting at <paramref name="pushedIndex"/> in
        /// direction <paramref name="dir"/> (-1 left, +1 right). If that is (the start of)
        /// the move THIS algorithm would make next for the CURRENT arrangement
        /// <paramref name="currentValues"/>, returns true and outputs the slot it should
        /// actually be swapped with. That slot is usually the adjacent one, but for an
        /// algorithm whose textbook swap is between two non-adjacent positions (Selection
        /// Sort's minimum and the first unsorted slot) it can be further away – the swap
        /// still happens as a single exchange of exactly those two slots, nothing in
        /// between is disturbed. Returns false to reject the push entirely.
        /// </summary>
        bool TryGetSwapTarget(int[] currentValues, int pushedIndex, int dir, out int targetIndex);
    }
}
