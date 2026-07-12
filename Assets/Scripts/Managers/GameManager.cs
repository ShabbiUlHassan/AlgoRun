using UnityEngine;
using UnityEngine.SceneManagement;

namespace AlgoRun.Core
{
    /// <summary>
    /// The top-level game service. Owns the persistent <see cref="GameData"/>,
    /// applies saved settings on start-up, records level results, unlocks levels
    /// and drives scene transitions. Lives for the whole session as a singleton.
    /// </summary>
    public sealed class GameManager : Singleton<GameManager>
    {
        /// <summary>The loaded save data. Never null after Awake.</summary>
        public GameData Data { get; private set; }

        /// <summary>The level number the player most recently chose to play (1-based).</summary>
        public int CurrentLevel { get; private set; } = 1;

        protected override void OnAwake()
        {
            Data = SaveManager.Load();
        }

        private void Start()
        {
            // Apply settings after every manager's Awake has run.
            ApplySavedSettings();
            if (AudioManager.Exists)
            {
                AudioManager.Instance.PlayMusic();
            }
        }

        /// <summary>Pushes the saved audio + display settings into the live systems.</summary>
        public void ApplySavedSettings()
        {
            if (AudioManager.Exists)
            {
                AudioManager.Instance.SetMusicVolume(Data.MusicVolume);
                AudioManager.Instance.SetSoundVolume(Data.SoundVolume);
            }

            // Apply display settings. A width of 0 means "keep current resolution".
            if (Data.ResolutionWidth > 0 && Data.ResolutionHeight > 0)
            {
                Screen.SetResolution(Data.ResolutionWidth, Data.ResolutionHeight, Data.Fullscreen);
            }
            else
            {
                Screen.fullScreen = Data.Fullscreen;
            }
        }

        public void SaveGame() => SaveManager.Save(Data);

        // ---------------------------------------------------------------------
        //  Scene navigation
        // ---------------------------------------------------------------------

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        /// <summary>Loads the given level if it is unlocked, otherwise does nothing.</summary>
        public void LoadLevel(int levelNumber)
        {
            if (levelNumber < 1 || levelNumber > SceneNames.LevelCount)
            {
                return;
            }
            if (!Data.GetLevel(levelNumber).Unlocked)
            {
                Debug.Log($"[GameManager] Level {levelNumber} is locked.");
                return;
            }

            CurrentLevel = levelNumber;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.ForLevel(levelNumber));
        }

        /// <summary>
        /// Records which level is active WITHOUT loading a scene. Called by a level
        /// when it starts so that Restart / Next work even if the scene was opened
        /// directly in the editor.
        /// </summary>
        public void LoadLevelBookkeeping(int levelNumber)
        {
            CurrentLevel = Mathf.Clamp(levelNumber, 1, SceneNames.LevelCount);
        }

        public void RestartCurrentLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.ForLevel(CurrentLevel));
        }

        public bool IsLastLevel(int levelNumber) => levelNumber >= SceneNames.LevelCount;

        public void LoadNextLevel()
        {
            if (IsLastLevel(CurrentLevel))
            {
                LoadMainMenu();
            }
            else
            {
                LoadLevel(CurrentLevel + 1);
            }
        }

        // ---------------------------------------------------------------------
        //  Progression
        // ---------------------------------------------------------------------

        /// <summary>
        /// Records the outcome of a completed level: keeps the best stars / fewest
        /// moves, unlocks the next level and persists everything to disk.
        /// </summary>
        public void RecordLevelResult(int levelNumber, int moves, int stars)
        {
            LevelProgress progress = Data.GetLevel(levelNumber);
            progress.Unlocked = true;

            if (stars > progress.BestStars)
            {
                progress.BestStars = stars;
            }
            if (progress.BestMoves == 0 || moves < progress.BestMoves)
            {
                progress.BestMoves = moves;
            }

            // Unlock the following level.
            int nextIndex = levelNumber; // 0-based index of the *next* level
            if (nextIndex < Data.Levels.Length)
            {
                Data.Levels[nextIndex].Unlocked = true;
            }

            SaveGame();
        }
    }
}
