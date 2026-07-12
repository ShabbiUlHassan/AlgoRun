using UnityEngine;

namespace AlgoRun.Core
{
    /// <summary>
    /// Applies and persists user settings (audio volumes, fullscreen, resolution).
    /// It is a thin coordinator: it writes to the shared <see cref="GameData"/> via
    /// the <see cref="GameManager"/> and pushes changes into the live systems.
    /// </summary>
    public sealed class SettingsManager : Singleton<SettingsManager>
    {
        private static GameData Data => GameManager.Instance.Data;

        public float MusicVolume => Data.MusicVolume;
        public float SoundVolume => Data.SoundVolume;
        public bool Fullscreen => Data.Fullscreen;

        public void SetMusicVolume(float value)
        {
            Data.MusicVolume = Mathf.Clamp01(value);
            if (AudioManager.Exists)
            {
                AudioManager.Instance.SetMusicVolume(Data.MusicVolume);
            }
        }

        public void SetSoundVolume(float value)
        {
            Data.SoundVolume = Mathf.Clamp01(value);
            if (AudioManager.Exists)
            {
                AudioManager.Instance.SetSoundVolume(Data.SoundVolume);
            }
        }

        public void SetFullscreen(bool value)
        {
            Data.Fullscreen = value;
            Screen.fullScreen = value;
        }

        /// <summary>Applies a resolution given a Screen.resolutions index.</summary>
        public void SetResolution(int width, int height)
        {
            Data.ResolutionWidth = width;
            Data.ResolutionHeight = height;
            Screen.SetResolution(width, height, Data.Fullscreen);
        }

        /// <summary>Writes all current settings to disk. Call when leaving the menu.</summary>
        public void PersistSettings()
        {
            if (GameManager.Exists)
            {
                GameManager.Instance.SaveGame();
            }
        }
    }
}
