using UnityEngine;

namespace AlgoRun.Core
{
    /// <summary>
    /// Generic base class for a persistent MonoBehaviour singleton.
    /// Guarantees a single instance that survives scene loads. Reused by all
    /// manager classes so the singleton wiring lives in exactly one place (DRY).
    /// </summary>
    /// <typeparam name="T">The concrete manager type.</typeparam>
    public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        /// <summary>The single shared instance, or null before it is created.</summary>
        public static T Instance { get; private set; }

        /// <summary>True once the instance exists (avoids accidental creation).</summary>
        public static bool Exists => Instance != null;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // A duplicate arrived (e.g. re-entering the menu scene). Destroy it.
                Destroy(gameObject);
                return;
            }

            Instance = (T)this;
            // Only root objects can be marked DontDestroyOnLoad.
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
            OnAwake();
        }

        /// <summary>Override for one-time initialisation instead of Awake().</summary>
        protected virtual void OnAwake() { }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
