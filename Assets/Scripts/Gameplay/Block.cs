using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.Gameplay
{
    /// <summary>
    /// A single numbered, pushable block. Knows its value and which slot it lives
    /// in, smoothly animates to its slot position (with a little hop when swapping)
    /// and can be highlighted in different colours to teach the algorithm.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Block : MonoBehaviour
    {
        [Header("Wired by the bootstrap / prefab")]
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private SpriteRenderer glowRenderer; // optional soft glow behind the block
        [SerializeField] private Text label;                  // world-space number label

        [Header("Animation")]
        [SerializeField] private float moveSpeed = 8f;        // how fast it slides to its slot
        [SerializeField] private float hopHeight = 0.6f;      // arc height while swapping

        /// <summary>The numeric value shown on the block.</summary>
        public int Value { get; private set; }

        /// <summary>Current slot index (0 = leftmost).</summary>
        public int SlotIndex { get; set; }

        // Animation state.
        private Vector3 _startPos;
        private Vector3 _targetPos;
        private float _moveT = 1f;      // 1 = arrived
        private bool _arc;

        // Colours used for the different teaching highlights.
        private static readonly Color NormalColor = new Color(0.20f, 0.55f, 0.90f);   // blue
        private static readonly Color CompareColor = new Color(1.00f, 0.85f, 0.20f);  // yellow
        private static readonly Color SwapColor = new Color(0.95f, 0.35f, 0.30f);     // red
        private static readonly Color MinColor = new Color(0.65f, 0.35f, 0.90f);      // purple
        private static readonly Color KeyColor = new Color(0.20f, 0.80f, 0.65f);      // teal
        private static readonly Color SortedColor = new Color(0.30f, 0.80f, 0.35f);   // green

        /// <summary>The teaching highlight currently applied to a block.</summary>
        public enum Highlight { Normal, Compare, Swap, Minimum, Key, Sorted }

        /// <summary>Initialise the block with a value and starting world position.</summary>
        public void Initialise(int value, int slotIndex, Vector3 worldPos)
        {
            Value = value;
            SlotIndex = slotIndex;
            transform.position = worldPos;
            _targetPos = worldPos;
            _moveT = 1f;

            if (bodyRenderer == null)
            {
                bodyRenderer = GetComponent<SpriteRenderer>();
            }
            if (label != null)
            {
                label.text = value.ToString();
            }
            SetHighlight(Highlight.Normal);
        }

        /// <summary>Begin sliding to a new slot position, optionally with a hop arc.</summary>
        public void MoveToSlot(int newSlotIndex, Vector3 worldPos, bool arc)
        {
            SlotIndex = newSlotIndex;
            _startPos = transform.position;
            _targetPos = worldPos;
            _moveT = 0f;
            _arc = arc;
        }

        private void Update()
        {
            if (_moveT < 1f)
            {
                _moveT = Mathf.Min(1f, _moveT + Time.deltaTime * moveSpeed);
                Vector3 pos = Vector3.Lerp(_startPos, _targetPos, _moveT);

                if (_arc)
                {
                    // Sin curve gives a smooth up-and-over hop that reads as a "swap".
                    pos.y += Mathf.Sin(_moveT * Mathf.PI) * hopHeight;
                }
                transform.position = pos;
            }
        }

        /// <summary>True while the block is still animating to its slot.</summary>
        public bool IsMoving => _moveT < 1f;

        /// <summary>Apply one of the teaching highlight colours.</summary>
        public void SetHighlight(Highlight highlight)
        {
            Color color;
            bool glow = true;
            switch (highlight)
            {
                case Highlight.Compare: color = CompareColor; break;
                case Highlight.Swap: color = SwapColor; break;
                case Highlight.Minimum: color = MinColor; break;
                case Highlight.Key: color = KeyColor; break;
                case Highlight.Sorted: color = SortedColor; break;
                default: color = NormalColor; glow = false; break;
            }

            if (bodyRenderer != null)
            {
                bodyRenderer.color = color;
            }
            if (glowRenderer != null)
            {
                // Fade the glow in for highlighted states, off for normal.
                Color g = color;
                g.a = glow ? 0.55f : 0f;
                glowRenderer.color = g;
                glowRenderer.enabled = glow;
            }
        }
    }
}
