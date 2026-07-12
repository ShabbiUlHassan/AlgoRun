using System;
using System.Collections;
using AlgoRun.Core;
using UnityEngine;

namespace AlgoRun.Gameplay
{
    /// <summary>
    /// The level exit. Starts locked; when the puzzle is solved it plays an opening
    /// animation and becomes walk-through. Entering the open door raises
    /// <see cref="OnPlayerEntered"/> so the level can show its completion screen.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ExitDoor : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer doorPanel;     // the moving door leaf
        [SerializeField] private SpriteRenderer lockIcon;      // shown while locked (optional)
        [SerializeField] private ParticleSystem openParticles; // burst when unlocking (optional)
        [SerializeField] private float openDuration = 0.6f;
        [SerializeField] private float openRiseHeight = 1.6f;

        /// <summary>Raised when the player walks into the opened door.</summary>
        public event Action OnPlayerEntered;

        public bool IsOpen { get; private set; }

        /// <summary>Play the opening animation and allow the player through.</summary>
        public void Open()
        {
            if (IsOpen)
            {
                return;
            }
            IsOpen = true;

            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlaySfx(Sfx.DoorOpen);
            }
            if (lockIcon != null)
            {
                lockIcon.enabled = false;
            }
            if (openParticles != null)
            {
                openParticles.Play();
            }
            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            if (doorPanel == null)
            {
                yield break;
            }

            Vector3 from = doorPanel.transform.localPosition;
            Vector3 to = from + Vector3.up * openRiseHeight;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / openDuration;
                doorPanel.transform.localPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
                // Fade the leaf out as it rises.
                Color c = doorPanel.color;
                c.a = Mathf.Lerp(1f, 0.15f, t);
                doorPanel.color = c;
                yield return null;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsOpen && other.GetComponent<PlayerController>() != null)
            {
                OnPlayerEntered?.Invoke();
            }
        }
    }
}
