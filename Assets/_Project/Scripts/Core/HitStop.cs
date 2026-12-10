using System.Collections;
using UnityEngine;

namespace Hopeless.Core
{
    /// <summary>
    /// "Hit-stop": freezes time for a few frames when something hits hard. A classic game-feel trick.
    /// Only runs while the game is in the Playing state so it never fights the pause menu.
    /// </summary>
    public class HitStop : MonoBehaviour
    {
        static HitStop instance;
        Coroutine routine;

        void Awake() => instance = this;
        void OnDestroy() { if (instance == this) instance = null; }

        public static void Trigger(float duration, float timeScale = 0.05f)
        {
            if (instance == null) return;
            if (GameStateManager.Instance != null && !GameStateManager.Instance.IsPlaying) return;

            if (instance.routine != null) instance.StopCoroutine(instance.routine);
            instance.routine = instance.StartCoroutine(instance.Run(duration, timeScale));
        }

        IEnumerator Run(float duration, float scale)
        {
            Time.timeScale = scale;
            yield return new WaitForSecondsRealtime(duration);
            if (GameStateManager.Instance == null || GameStateManager.Instance.IsPlaying)
                Time.timeScale = 1f;
            routine = null;
        }
    }
}
