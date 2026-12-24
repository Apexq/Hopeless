using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// Sounds written into the world like in a comic: "TAK!", "tıp", "KLİK". A word pops up at a place, swells,
    /// drifts up a little and fades. So a moment that lives from its sounds also works with the volume off.
    /// </summary>
    public class SoundWords : MonoBehaviour
    {
        [SerializeField] Text[] labels;
        [SerializeField] Camera worldCamera;

        struct Word { public Vector3 At; public float Born, Seconds, Size; public Color Color; }
        Word[] words;
        int next;

        void Awake()
        {
            words = new Word[labels.Length];
            foreach (Text t in labels) t.enabled = false;
        }

        public void Pop(Vector3 at, string text, float size, Color color, float seconds)
        {
            int i = next++ % labels.Length;   // the oldest one is reused
            words[i] = new Word { At = at, Born = Time.time, Seconds = seconds, Size = size, Color = color };
            labels[i].text = text;
            labels[i].enabled = true;
            labels[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, i % 2 == 0 ? 8f : -8f);
            Place(i);
        }

        void LateUpdate()
        {
            for (int i = 0; i < labels.Length; i++)
                if (labels[i].enabled) Place(i);
        }

        void Place(int i)
        {
            Word w = words[i];
            float k = (Time.time - w.Born) / w.Seconds;
            if (k >= 1f) { labels[i].enabled = false; return; }
            labels[i].rectTransform.anchoredPosition = CanvasSpace.FromWorld(worldCamera, (RectTransform)labels[i].transform.parent, w.At + Vector3.up * (0.5f * k));
            labels[i].rectTransform.localScale = Vector3.one * (w.Size * (1f + 0.5f * Mathf.Clamp01(1f - k * 6f)));
            Color c = w.Color;
            c.a *= Mathf.Clamp01((1f - k) * 2.5f);
            labels[i].color = c;
        }
    }
}
