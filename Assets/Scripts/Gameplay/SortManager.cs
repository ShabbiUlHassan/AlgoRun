using System;
using System.Collections.Generic;
using AlgoRun.Algorithms;
using AlgoRun.Core;
using UnityEngine;

namespace AlgoRun.Gameplay
{
    /// <summary>
    /// A snapshot of what the taught algorithm would do next, given the CURRENT
    /// arrangement of blocks. Drives the real-time teaching HUD and highlighting.
    /// Index fields are -1 when not applicable.
    /// </summary>
    public struct TeachingInfo
    {
        public int Pass;
        public int CompareA, CompareB;
        public int SwapA, SwapB;
        public int SpecialIndex;              // minimum (selection) or key (insertion)
        public Block.Highlight SpecialType;
        public string Description;
        public bool Solved;
    }

    /// <summary>
    /// Owns the row of blocks and all logic for swapping them, deciding when the
    /// row is sorted, and computing the live teaching hints. It knows nothing about
    /// scoring, UI or scene flow – those live in <see cref="LevelController"/> and
    /// subscribe to its events (separation of concerns).
    /// </summary>
    public sealed class SortManager : MonoBehaviour
    {
        // blocks[i] is the block currently sitting in slot i (0 = leftmost).
        private readonly List<Block> _blocks = new List<Block>();
        private Vector3[] _slotPositions;
        private ISortingAlgorithm _algorithm;
        private int[] _sortedTarget;

        /// <summary>Raised after a successful player-driven swap.</summary>
        public event Action OnSwapPerformed;

        /// <summary>Raised once, the moment the row becomes fully sorted.</summary>
        public event Action OnSolved;

        /// <summary>
        /// Raised when the player attempts a push that does not match the next
        /// step the level's algorithm would take (e.g. comparing/swapping blocks
        /// out of order). The move is rejected – no swap happens.
        /// </summary>
        public event Action OnInvalidMove;

        /// <summary>True once the puzzle has been solved.</summary>
        public bool IsSolved { get; private set; }

        public int BlockCount => _blocks.Count;

        /// <summary>Wire up the manager with the level's blocks and layout.</summary>
        public void Initialise(List<Block> orderedBlocks, Vector3[] slotPositions,
            ISortingAlgorithm algorithm)
        {
            _blocks.Clear();
            _blocks.AddRange(orderedBlocks);
            _slotPositions = slotPositions;
            _algorithm = algorithm;
            _algorithm?.ResetProgress();

            // The ascending target used to detect "in place" blocks.
            _sortedTarget = CurrentValues();
            Array.Sort(_sortedTarget);

            IsSolved = SortingUtility.IsSorted(CurrentValues());
            RefreshHighlights();
        }

        /// <summary>The current block values from left to right.</summary>
        public int[] CurrentValues()
        {
            var values = new int[_blocks.Count];
            for (int i = 0; i < _blocks.Count; i++)
            {
                values[i] = _blocks[i].Value;
            }
            return values;
        }

        /// <summary>
        /// Attempt to push <paramref name="block"/> one slot in direction
        /// <paramref name="dir"/> (-1 left, +1 right). The block physically pushed must have
        /// a real neighbour in that direction, but the resulting swap target is decided by
        /// the level's algorithm – usually that same neighbour, but for a swap whose two
        /// slots aren't adjacent (e.g. Selection Sort moving its minimum straight home) it can
        /// be further away; everything in between stays untouched. Returns true if a swap
        /// actually happened.
        /// </summary>
        public bool TryPush(Block block, int dir)
        {
            if (IsSolved || block == null || AnyBlockMoving())
            {
                return false;
            }

            int i = block.SlotIndex;
            int adjacent = i + dir;
            if (i < 0 || i >= _blocks.Count || adjacent < 0 || adjacent >= _blocks.Count)
            {
                return false; // pushing off the end – nothing to swap with
            }

            // Only allow the swap if it is the move the taught algorithm would make next
            // for the CURRENT arrangement – this is what enforces Bubble/Selection/Insertion
            // Sort's specific rules instead of accepting any adjacent swap.
            if (_algorithm == null || !_algorithm.TryGetSwapTarget(CurrentValues(), i, dir, out int j))
            {
                OnInvalidMove?.Invoke();
                return false;
            }

            // Swap the two blocks in the slot list (may be non-adjacent; nothing between them moves).
            Block other = _blocks[j];
            _blocks[i] = other;
            _blocks[j] = block;

            // Animate: the pushed block hops over to its target, which slides across.
            other.MoveToSlot(i, _slotPositions[i], arc: false);
            block.MoveToSlot(j, _slotPositions[j], arc: true);

            OnSwapPerformed?.Invoke();

            if (!IsSolved && SortingUtility.IsSorted(CurrentValues()))
            {
                IsSolved = true;
                RefreshHighlights();
                OnSolved?.Invoke();
            }
            else
            {
                RefreshHighlights();
            }
            return true;
        }

        private bool AnyBlockMoving()
        {
            for (int i = 0; i < _blocks.Count; i++)
            {
                if (_blocks[i].IsMoving)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Compute what the algorithm would do next for the current arrangement.
        /// </summary>
        public TeachingInfo GetTeachingInfo()
        {
            var info = new TeachingInfo
            {
                Pass = 0,
                CompareA = -1, CompareB = -1,
                SwapA = -1, SwapB = -1,
                SpecialIndex = -1,
                SpecialType = Block.Highlight.Normal,
                Description = string.Empty,
                Solved = IsSolved
            };

            if (IsSolved || _algorithm == null)
            {
                info.Description = "Sorted! Head for the exit door.";
                return info;
            }

            IReadOnlyList<SortStep> steps = _algorithm.GenerateSteps(CurrentValues());
            bool haveHeadline = false;

            foreach (SortStep step in steps)
            {
                if (!haveHeadline && step.Type != SortStepType.Done)
                {
                    info.Pass = step.Pass;
                    info.Description = step.Description;
                    haveHeadline = true;
                }

                switch (step.Type)
                {
                    case SortStepType.Compare:
                        if (info.CompareA < 0) { info.CompareA = step.IndexA; info.CompareB = step.IndexB; }
                        break;
                    case SortStepType.Swap:
                        if (info.SwapA < 0) { info.SwapA = step.IndexA; info.SwapB = step.IndexB; }
                        break;
                    case SortStepType.SelectMinimum:
                        if (info.SpecialIndex < 0) { info.SpecialIndex = step.IndexA; info.SpecialType = Block.Highlight.Minimum; }
                        break;
                    case SortStepType.SelectKey:
                        if (info.SpecialIndex < 0) { info.SpecialIndex = step.IndexA; info.SpecialType = Block.Highlight.Key; }
                        break;
                }

                // Once we know the first compare and swap we have enough to teach.
                if (info.CompareA >= 0 && info.SwapA >= 0)
                {
                    break;
                }
            }

            return info;
        }

        /// <summary>Recolour every block to reflect the current teaching state.</summary>
        public void RefreshHighlights()
        {
            TeachingInfo info = GetTeachingInfo();

            // 1) Base: normal, but mark blocks already in their correct final position.
            for (int slot = 0; slot < _blocks.Count; slot++)
            {
                bool inPlace = _sortedTarget != null && _blocks[slot].Value == _sortedTarget[slot];
                _blocks[slot].SetHighlight(inPlace ? Block.Highlight.Sorted : Block.Highlight.Normal);
            }

            if (IsSolved)
            {
                return; // everything green
            }

            // 2) Special (minimum / key) below compare/swap priority.
            SetSlotHighlight(info.SpecialIndex, info.SpecialType);

            // 3) Compare pair.
            SetSlotHighlight(info.CompareA, Block.Highlight.Compare);
            SetSlotHighlight(info.CompareB, Block.Highlight.Compare);

            // 4) Swap pair takes top priority.
            SetSlotHighlight(info.SwapA, Block.Highlight.Swap);
            SetSlotHighlight(info.SwapB, Block.Highlight.Swap);
        }

        private void SetSlotHighlight(int slot, Block.Highlight highlight)
        {
            if (slot >= 0 && slot < _blocks.Count && highlight != Block.Highlight.Normal)
            {
                _blocks[slot].SetHighlight(highlight);
            }
        }
    }
}
