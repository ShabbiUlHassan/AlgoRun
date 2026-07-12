namespace AlgoRun.Core
{
    /// <summary>
    /// Central list of scene names so we never scatter magic strings through the
    /// codebase. These names must match the scene files created by the bootstrap
    /// and registered in Build Settings.
    /// </summary>
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string Level1 = "Level1_BubbleSort";
        public const string Level2 = "Level2_SelectionSort";
        public const string Level3 = "Level3_InsertionSort";

        /// <summary>Level scene names indexed by level number (1..3).</summary>
        public static string ForLevel(int levelNumber)
        {
            switch (levelNumber)
            {
                case 1: return Level1;
                case 2: return Level2;
                case 3: return Level3;
                default: return MainMenu;
            }
        }

        /// <summary>Total number of playable levels.</summary>
        public const int LevelCount = 3;
    }
}
