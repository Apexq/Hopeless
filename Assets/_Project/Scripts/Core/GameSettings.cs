using System;
using UnityEngine;

namespace Hopeless.Core
{
    /// <summary>
    /// Player preferences (volume) saved with PlayerPrefs.
    /// The settings menu writes here; AudioManager listens to OnChanged.
    /// </summary>
    public static class GameSettings
    {
        const string MusicKey = "hopeless.musicVolume";
        const string SfxKey = "hopeless.sfxVolume";

        public static event Action OnChanged;

        public static float MusicVolume
        {
            get => PlayerPrefs.GetFloat(MusicKey, 0.7f);
            set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); OnChanged?.Invoke(); }
        }

        public static float SfxVolume
        {
            get => PlayerPrefs.GetFloat(SfxKey, 0.8f);
            set { PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value)); PlayerPrefs.Save(); OnChanged?.Invoke(); }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => OnChanged = null;
    }
}
