using System;
using System.IO;
using UnityEngine;

namespace AlgoRun.Core
{
    /// <summary>
    /// Handles reading and writing the <see cref="GameData"/> save file as JSON in
    /// Unity's per-user persistent data folder. This is the single place that knows
    /// about the file format and location (Single Responsibility Principle).
    /// </summary>
    public static class SaveManager
    {
        private const string FileName = "algorun_save.json";

        private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        /// <summary>
        /// Load the save file, or return a fresh default save if none exists or the
        /// file is corrupt. Never throws – a bad file simply resets progress.
        /// </summary>
        public static GameData Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    GameData data = JsonUtility.FromJson<GameData>(json);
                    if (data != null && data.Levels != null &&
                        data.Levels.Length == SceneNames.LevelCount)
                    {
                        return data;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Could not load save, starting fresh. {e.Message}");
            }

            return GameData.CreateDefault();
        }

        /// <summary>Serialise and write the given save data to disk.</summary>
        public static void Save(GameData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, prettyPrint: true);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveManager] Failed to save game: {e.Message}");
            }
        }

        /// <summary>Deletes the save file (used by a "reset progress" option).</summary>
        public static void Delete()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Could not delete save: {e.Message}");
            }
        }
    }
}
