using Hopeless.Hope;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// Shows the whispered words as faint, trembling text at the side they are heard from
    /// (so the voices also work without sound). Uses a small pool of labels.
    /// </summary>
    public class WhisperTextUI : MonoBehaviour
    {
        [SerializeField] DespairWhispers source;
        [SerializeField] Text[] labels;
        [SerializeField] Color color = new Color(0.72f, 0.66f, 0.9f);
        [SerializeField] float lifetime = 3.2f;
        [SerializeField, Range(0f, 1f)] float maxAlpha = 0.65f;

        class Entry { public float Age, Alpha; public Vector2 Position; }

        Entry[] entries;
        int next;

        void Awake()
        {
            entries = new Entry[labels.Length];
            for (int i = 0; i < labels.Length; i++)
            {
                entries[i] = new Entry { Age = lifetime };
                labels[i].color = Color.clear;
            }
        }

        void OnEnable() => source.OnWhisper += Show;
        void OnDisable() => source.OnWhisper -= Show;

        void Show(string words, float pan, float strength)
        {
            Entry e = entries[next];
            e.Age = 0f;
            e.Alpha = maxAlpha * Mathf.Lerp(0.5f, 1f, strength);
            e.Position = new Vector2(pan * 620f, Random.Range(-160f, 230f));
            labels[next].text = words;
            labels[next].fontSize = Mathf.RoundToInt(Mathf.Lerp(26f, 46f, strength));
            next = (next + 1) % labels.Length;
        }

        void Update()
        {
            for (int i = 0; i < labels.Length; i++)
            {
                Entry e = entries[i];
                if (e.Age >= lifetime) continue;
                e.Age += Time.deltaTime;

                float life = Mathf.Clamp01(e.Age / lifetime);
                Color c = color;
                c.a = e.Alpha * Mathf.Sin(life * Mathf.PI); // fade in, then out
                labels[i].color = c;

                Vector2 tremble = new Vector2(Mathf.PerlinNoise(Time.time * 6f, i) - 0.5f, Mathf.PerlinNoise(i, Time.time * 6f) - 0.5f) * 8f;
                labels[i].rectTransform.anchoredPosition = e.Position + tremble + Vector2.up * (life * 26f);
            }
        }
    }
}
