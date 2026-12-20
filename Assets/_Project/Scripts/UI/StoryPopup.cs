using System.Collections;
using System.Collections.Generic;
using Hopeless.World;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>Fades story lines in and out at the top of the screen, one at a time.</summary>
    public class StoryPopup : MonoBehaviour
    {
        [SerializeField] CollectionTracker source;
        [SerializeField] CanvasGroup group;
        [SerializeField] Text label;
        [SerializeField] float fadeTime = 0.4f;
        [SerializeField] float secondsPerCharacter = 0.045f;
        [SerializeField] float minimumTime = 2.4f;

        readonly Queue<string> queue = new Queue<string>();
        bool running;

        void Awake() => group.alpha = 0f;

        void OnEnable() { if (source != null) source.OnStoryText += Enqueue; }
        void OnDisable()
        {
            if (source != null) source.OnStoryText -= Enqueue;
            // Hiding the HUD stops our coroutine halfway, so start clean next time.
            queue.Clear();
            running = false;
            if (source != null) source.IsStoryShowing = false;
            group.alpha = 0f;
        }

        public void Enqueue(string text)
        {
            queue.Enqueue(text);
            if (!running) StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            running = true;
            if (source != null) source.IsStoryShowing = true;
            while (queue.Count > 0)
            {
                string text = queue.Dequeue();
                label.text = text;
                yield return Fade(0f, 1f);
                yield return new WaitForSeconds(Mathf.Max(minimumTime, text.Length * secondsPerCharacter));
                yield return Fade(1f, 0f);
            }
            running = false;
            if (source != null) source.IsStoryShowing = false;
        }

        IEnumerator Fade(float from, float to)
        {
            for (float t = 0f; t < fadeTime; t += Time.deltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, t / fadeTime);
                yield return null;
            }
            group.alpha = to;
        }
    }
}
