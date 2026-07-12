using AlgoRun.Core;
using UnityEngine;

namespace AlgoRun.Gameplay
{
    /// <summary>
    /// 2D platformer character: walk left/right, jump, and push numbered blocks.
    /// Movement uses Rigidbody2D physics; block pushing is a short raycast that asks
    /// the <see cref="SortManager"/> to swap the touched block with its neighbour.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 12f;

        [Header("Ground check")]
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private float groundCheckRadius = 0.18f;

        [Header("Pushing blocks")]
        [SerializeField] private LayerMask blockLayer;
        [SerializeField] private float pushReach = 0.85f;
        [Tooltip("Press this key to push the block you are facing.")]
        [SerializeField] private KeyCode pushKey = KeyCode.E;

        private Rigidbody2D _rb;
        private Collider2D _collider;
        private SpriteRenderer _sprite;
        private SortManager _sortManager;

        private float _horizontalInput;
        private int _facing = 1;          // 1 = right, -1 = left
        private bool _jumpQueued;
        private bool _isGrounded;
        private bool _controlsEnabled = true;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _sprite = GetComponentInChildren<SpriteRenderer>();
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            _sortManager = FindFirstObjectByType<SortManager>();
        }

        private void Update()
        {
            if (!_controlsEnabled)
            {
                _horizontalInput = 0f;
                return;
            }

            _horizontalInput = Input.GetAxisRaw("Horizontal");

            // Queue a jump; it is consumed in FixedUpdate where physics runs.
            if (Input.GetButtonDown("Jump") && _isGrounded)
            {
                _jumpQueued = true;
            }

            UpdateFacing();

            // Push is an explicit, one-per-press action in the facing direction.
            // A dedicated key (not "walk into") keeps swaps deterministic – holding
            // a direction never churns two blocks back and forth.
            if (Input.GetKeyDown(pushKey))
            {
                TryPush(_facing);
            }
        }

        private void FixedUpdate()
        {
            // Ground test from the bottom-centre of the collider.
            Vector2 feet = new Vector2(_collider.bounds.center.x, _collider.bounds.min.y);
            _isGrounded = Physics2D.OverlapCircle(feet, groundCheckRadius, groundLayer);

            float targetX = _controlsEnabled ? _horizontalInput * moveSpeed : 0f;
            _rb.linearVelocity = new Vector2(targetX, _rb.linearVelocity.y);

            if (_jumpQueued)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
                _jumpQueued = false;
                if (AudioManager.Exists)
                {
                    AudioManager.Instance.PlaySfx(Sfx.Jump);
                }
            }
        }

        private void UpdateFacing()
        {
            if (Mathf.Abs(_horizontalInput) > 0.01f)
            {
                _facing = _horizontalInput < 0f ? -1 : 1;
                if (_sprite != null)
                {
                    _sprite.flipX = _facing < 0;
                }
            }
        }

        private void TryPush(int dir)
        {
            if (_sortManager == null)
            {
                return;
            }

            Vector2 origin = _collider.bounds.center;
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * dir, pushReach, blockLayer);
            if (hit.collider == null)
            {
                return;
            }

            Block block = hit.collider.GetComponent<Block>();
            if (block == null)
            {
                return;
            }

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(Sfx.Push);
            }
            _sortManager.TryPush(block, dir);
        }

        /// <summary>Enable/disable player control (used on pause and on win).</summary>
        public void SetControlsEnabled(bool enabled)
        {
            _controlsEnabled = enabled;
            if (!enabled)
            {
                _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            }
        }
    }
}
