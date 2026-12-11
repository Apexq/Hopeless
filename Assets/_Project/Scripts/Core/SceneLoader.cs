using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Hopeless.Core
{
    /// <summary>
    /// Loads scenes behind a black fade. Lives on a persistent object created on demand,
    /// so any script can call SceneLoader.Load("Level2") without a scene reference.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        const float FadeDuration = 0.6f;

        static SceneLoader instance;
        CanvasGroup fade;
        bool busy;

        /// <summary>True if the current level was restarted, not entered for the first time.</summary>
        public static bool IsReload { get; private set; }

        public static void Load(string sceneName) => GetInstance().StartLoad(sceneName, false);

        public static void Reload() => GetInstance().StartLoad(SceneManager.GetActiveScene().name, true);

        static SceneLoader GetInstance()
        {
            if (instance != null) return instance;

            var go = new GameObject("[SceneLoader]");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<SceneLoader>();
            instance.BuildFadeCanvas();
            return instance;
        }

        void BuildFadeCanvas()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;

            fade = gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.blocksRaycasts = false;

            var image = new GameObject("Fade").AddComponent<UnityEngine.UI.Image>();
            image.transform.SetParent(transform, false);
            image.color = Color.black;
            var rect = image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        void StartLoad(string sceneName, bool reload)
        {
            if (busy) return;
            IsReload = reload;
            StartCoroutine(LoadRoutine(sceneName));
        }

        IEnumerator LoadRoutine(string sceneName)
        {
            busy = true;
            fade.blocksRaycasts = true;
            yield return Fade(0f, 1f);

            Time.timeScale = 1f;
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone) yield return null;

            yield return Fade(1f, 0f);
            fade.blocksRaycasts = false;
            busy = false;
        }

        IEnumerator Fade(float from, float to)
        {
            // Unscaled time: the game may be paused (timeScale 0) when we leave a menu.
            for (float t = 0f; t < FadeDuration; t += Time.unscaledDeltaTime)
            {
                fade.alpha = Mathf.Lerp(from, to, t / FadeDuration);
                yield return null;
            }
            fade.alpha = to;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
            IsReload = false;
        }
    }
}
