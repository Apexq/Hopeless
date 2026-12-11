using UnityEngine;

namespace Hopeless.Core
{
    /// <summary>Remembers the last level reached, so the main menu can offer "Devam et".</summary>
    public static class GameProgress
    {
        const string LevelKey = "hopeless.lastLevel";

        public static string LastLevel => PlayerPrefs.GetString(LevelKey, "");

        /// <summary>False for a fresh start, or if the saved scene no longer exists in the build.</summary>
        public static bool HasSave => LastLevel != "" && Application.CanStreamedLevelBeLoaded(LastLevel);

        public static void Save(string sceneName)
        {
            PlayerPrefs.SetString(LevelKey, sceneName);
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(LevelKey);
            PlayerPrefs.Save();
        }
    }
}
