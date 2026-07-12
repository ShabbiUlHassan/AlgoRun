using System;

namespace AlgoRun.Core
{
    /// <summary>
    /// Per-level progress the game remembers between sessions.
    /// </summary>
    [Serializable]
    public class LevelProgress
    {
        /// <summary>True once the player has reached this level.</summary>
        public bool Unlocked;

        /// <summary>Best (highest) star count earned, 0-3.</summary>
        public int BestStars;

        /// <summary>Fewest moves used on a successful clear (0 = not cleared yet).</summary>
        public int BestMoves;
    }

    /// <summary>
    /// The complete save payload. Plain serialisable data only – no Unity
    /// references – so it round-trips cleanly through JsonUtility.
    /// </summary>
    [Serializable]
    public class GameData
    {
        // ----- Progression -----
        public LevelProgress[] Levels;

        // ----- Settings -----
        public float MusicVolume = 0.6f;
        public float SoundVolume = 0.8f;
        public bool Fullscreen = true;
        public int ResolutionWidth = 0;   // 0 = use the display's native resolution
        public int ResolutionHeight = 0;

        /// <summary>Creates a fresh save with level 1 unlocked and the rest locked.</summary>
        public static GameData CreateDefault()
        {
            var data = new GameData
            {
                Levels = new LevelProgress[SceneNames.LevelCount]
            };

            for (int i = 0; i < data.Levels.Length; i++)
            {
                data.Levels[i] = new LevelProgress();
            }

            data.Levels[0].Unlocked = true; // Level 1 is always playable.
            return data;
        }

        /// <summary>Safely fetch progress for a 1-based level number.</summary>
        public LevelProgress GetLevel(int levelNumber)
        {
            int index = levelNumber - 1;
            if (Levels == null || index < 0 || index >= Levels.Length)
            {
                return new LevelProgress();
            }
            return Levels[index];
        }

        /// <summary>Highest level number that is currently unlocked.</summary>
        public int HighestUnlockedLevel()
        {
            int highest = 1;
            for (int i = 0; i < Levels.Length; i++)
            {
                if (Levels[i].Unlocked)
                {
                    highest = i + 1;
                }
            }
            return highest;
        }
    }
}
