using AlgoRun.Core;
using UnityEngine;

namespace AlgoRun.Data
{
    /// <summary>
    /// Designer-authored, data-only description of a level. Stored as a
    /// ScriptableObject asset so levels can be tweaked in the Inspector without
    /// touching code. One asset lives in Resources/Levels per level and is loaded
    /// by the <c>LevelController</c> at runtime.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "AlgoRun/Level Config", order = 0)]
    public sealed class LevelConfig : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("1-based level number. Must match the scene / build order.")]
        public int LevelNumber = 1;

        [Tooltip("Which sorting algorithm this level teaches.")]
        public AlgorithmType Algorithm = AlgorithmType.BubbleSort;

        [Header("Puzzle")]
        [Tooltip("The starting (unsorted) values shown on the blocks, left to right.")]
        public int[] StartingValues = { 5, 2, 8, 1, 4 };

        [Header("Presentation")]
        [TextArea(2, 4)]
        [Tooltip("Optional extra hint shown on screen when the level starts.")]
        public string LevelHint = "";

        /// <summary>Number of blocks in this level.</summary>
        public int BlockCount => StartingValues != null ? StartingValues.Length : 0;
    }
}
