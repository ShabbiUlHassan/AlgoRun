using UnityEngine;

namespace AlgoRun.Effects
{
    /// <summary>
    /// Smoothly follows a target (the player) and can shake on demand – used to
    /// punish a "mistake" move that makes the puzzle less sorted. A lightweight,
    /// dependency-free alternative to Cinemachine so the project needs no extra
    /// packages to run.
    /// </summary>
    public sealed class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float followSmoothTime = 0.15f;
        [SerializeField] private Vector2 followOffset = new Vector2(0f, 1f);

        [Header("Optional horizontal clamp (min < max to enable)")]
        [SerializeField] private float minX = 0f;
        [SerializeField] private float maxX = 0f;

        private Vector3 _velocity;
        private float _shakeTimeLeft;
        private float _shakeMagnitude;

        public void SetTarget(Transform newTarget) => target = newTarget;

        /// <summary>Trigger a short screen shake.</summary>
        public void Shake(float duration = 0.25f, float magnitude = 0.25f)
        {
            _shakeTimeLeft = Mathf.Max(_shakeTimeLeft, duration);
            _shakeMagnitude = magnitude;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = new Vector3(
                target.position.x + followOffset.x,
                target.position.y + followOffset.y,
                transform.position.z);

            if (maxX > minX)
            {
                desired.x = Mathf.Clamp(desired.x, minX, maxX);
            }

            Vector3 smoothed = Vector3.SmoothDamp(transform.position, desired, ref _velocity, followSmoothTime);

            if (_shakeTimeLeft > 0f)
            {
                _shakeTimeLeft -= Time.deltaTime;
                Vector2 offset = Random.insideUnitCircle * _shakeMagnitude;
                smoothed.x += offset.x;
                smoothed.y += offset.y;
            }

            transform.position = smoothed;
        }
    }
}
