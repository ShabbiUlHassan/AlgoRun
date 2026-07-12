using System.Text;
using AlgoRun.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.UI
{
    /// <summary>
    /// The in-game heads-up display. Shows the live block order, move counter,
    /// current algorithm, current pass, which blocks are being compared / swapped,
    /// and the per-step teaching hint. All fields update in real time as the player
    /// rearranges blocks.
    /// </summary>
    public sealed class HUDController : MonoBehaviour
    {
        [Header("Text fields (wired by the bootstrap)")]
        [SerializeField] private Text algorithmNameText;
        [SerializeField] private Text orderText;
        [SerializeField] private Text movesText;
        [SerializeField] private Text optimalText;
        [SerializeField] private Text passText;
        [SerializeField] private Text comparingText;
        [SerializeField] private Text swappingText;
        [SerializeField] private Text instructionsText;
        [SerializeField] private Text stepHintText;
        [SerializeField] private Text solvedText;

        // Colours used to tint compared / swapped positions in the order readout.
        private const string CompareHex = "#FFD833"; // yellow
        private const string SwapHex = "#F25A4C";    // red

        private int[] _values = new int[0];

        private void Awake()
        {
            if (solvedText != null)
            {
                solvedText.gameObject.SetActive(false);
            }
        }

        public void SetAlgorithm(string displayName, string instructions)
        {
            if (algorithmNameText != null) algorithmNameText.text = displayName;
            if (instructionsText != null) instructionsText.text = instructions;
        }

        public void SetOptimal(int optimal)
        {
            if (optimalText != null)
            {
                optimalText.text = $"Optimal: {optimal}";
            }
        }

        public void UpdateMoves(int moves)
        {
            if (movesText != null)
            {
                movesText.text = $"Moves: {moves}";
            }
        }

        /// <summary>Stores the latest values; the coloured readout is built in UpdateTeaching.</summary>
        public void UpdateOrder(int[] values)
        {
            _values = values;
            if (orderText != null)
            {
                orderText.text = BuildOrderString(-1, -1, -1, -1);
            }
        }

        public void UpdateTeaching(TeachingInfo info)
        {
            if (passText != null)
            {
                passText.text = info.Solved ? "Pass: -" : $"Pass: {info.Pass}";
            }

            if (comparingText != null)
            {
                comparingText.text = info.CompareA >= 0
                    ? $"Comparing: {Slot(info.CompareA)} & {Slot(info.CompareB)}"
                    : "Comparing: -";
            }

            if (swappingText != null)
            {
                swappingText.text = info.SwapA >= 0
                    ? $"Swapping: {Slot(info.SwapA)} & {Slot(info.SwapB)}"
                    : "Swapping: -";
            }

            if (stepHintText != null)
            {
                stepHintText.text = info.Description;
            }

            // Re-render the order line with the compared / swapped positions coloured.
            if (orderText != null)
            {
                orderText.text = BuildOrderString(info.CompareA, info.CompareB, info.SwapA, info.SwapB);
            }
        }

        /// <summary>
        /// Briefly overrides the step hint to tell the player their last push wasn't the
        /// algorithm's next step. The hint reverts to the real teaching text on the next
        /// successful move (via UpdateTeaching).
        /// </summary>
        public void ShowInvalidMove()
        {
            if (stepHintText != null)
            {
                stepHintText.text = "Not yet – that's not the next step. Try again!";
            }
        }

        public void ShowSolvedMessage()
        {
            if (solvedText != null)
            {
                solvedText.gameObject.SetActive(true);
                solvedText.text = "Sorted! Walk into the door →";
            }
        }

        // Convert a 0-based index to a friendly 1-based value shown to the player.
        private string Slot(int index)
        {
            if (index < 0 || index >= _values.Length)
            {
                return "?";
            }
            return _values[index].ToString();
        }

        private string BuildOrderString(int cmpA, int cmpB, int swpA, int swpB)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < _values.Length; i++)
            {
                if (i > 0) sb.Append("  ");

                string token = _values[i].ToString();
                if (i == swpA || i == swpB)
                {
                    sb.Append($"<color={SwapHex}><b>{token}</b></color>");
                }
                else if (i == cmpA || i == cmpB)
                {
                    sb.Append($"<color={CompareHex}><b>{token}</b></color>");
                }
                else
                {
                    sb.Append(token);
                }
            }
            return sb.ToString();
        }
    }
}
