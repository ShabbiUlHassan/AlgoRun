using System.Collections.Generic;
using UnityEngine;

namespace AlgoRun.Core
{
    /// <summary>
    /// Names of the audio clips. These MUST match the file names generated into
    /// Assets/Resources/Audio by the bootstrap so Resources.Load can find them.
    /// </summary>
    public static class Sfx
    {
        public const string Music = "music";
        public const string Jump = "jump";
        public const string Push = "push";
        public const string Swap = "swap";
        public const string DoorOpen = "dooropen";
        public const string Success = "success";
        public const string ButtonClick = "buttonclick";
        public const string GameComplete = "gamecomplete";
    }

    /// <summary>
    /// Central audio service. Owns one looping music source and one effects source,
    /// loads clips on demand from Resources/Audio, and applies the player's volume
    /// settings. Persists across scenes as a singleton.
    /// </summary>
    public sealed class AudioManager : Singleton<AudioManager>
    {
        private AudioSource _musicSource;
        private AudioSource _sfxSource;

        // Clip cache so each clip is only loaded from Resources once.
        private readonly Dictionary<string, AudioClip> _cache = new Dictionary<string, AudioClip>();

        private float _musicVolume = 0.6f;
        private float _soundVolume = 0.8f;

        protected override void OnAwake()
        {
            // Two dedicated sources let us control music and effects volumes separately.
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
        }

        /// <summary>Loads a clip by name from Resources/Audio, caching the result.</summary>
        private AudioClip GetClip(string clipName)
        {
            if (string.IsNullOrEmpty(clipName))
            {
                return null;
            }

            if (!_cache.TryGetValue(clipName, out AudioClip clip))
            {
                clip = Resources.Load<AudioClip>($"Audio/{clipName}");
                _cache[clipName] = clip; // cache even nulls to avoid repeated lookups
                if (clip == null)
                {
                    Debug.LogWarning($"[AudioManager] Missing audio clip 'Audio/{clipName}'.");
                }
            }
            return clip;
        }

        /// <summary>Starts (or restarts) the looping background music.</summary>
        public void PlayMusic(string clipName = Sfx.Music)
        {
            AudioClip clip = GetClip(clipName);
            if (clip == null)
            {
                return;
            }

            if (_musicSource.clip == clip && _musicSource.isPlaying)
            {
                return; // already playing this track
            }

            _musicSource.clip = clip;
            _musicSource.volume = _musicVolume;
            _musicSource.Play();
        }

        public void StopMusic() => _musicSource.Stop();

        /// <summary>Plays a one-shot sound effect (safe to call every frame).</summary>
        public void PlaySfx(string clipName)
        {
            AudioClip clip = GetClip(clipName);
            if (clip != null)
            {
                _sfxSource.PlayOneShot(clip, _soundVolume);
            }
        }

        public void SetMusicVolume(float volume)
        {
            _musicVolume = Mathf.Clamp01(volume);
            _musicSource.volume = _musicVolume;
        }

        public void SetSoundVolume(float volume)
        {
            _soundVolume = Mathf.Clamp01(volume);
        }
    }
}
