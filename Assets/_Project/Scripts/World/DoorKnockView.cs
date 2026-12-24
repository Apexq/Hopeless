using System.Collections;
using Hopeless.CameraSystem;
using Hopeless.UI;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// How Ece's door shows itself: a golden frame and a knocking hand while it waits for you, and for every knock
    /// a "TAK!", a ring that spreads from the wood and a door that rattles. EceDoor tells it when.
    /// </summary>
    public class DoorKnockView : MonoBehaviour
    {
        [Tooltip("The closed door, drawn over the one in the house picture so it can rattle on its own.")]
        [SerializeField] SpriteRenderer door;
        [SerializeField] SpriteRenderer frame;
        [SerializeField] SpriteRenderer hand;
        [SerializeField] SpriteRenderer[] rings;
        [SerializeField] SoundWords words;
        [SerializeField] Color wordColor = new Color(1f, 0.93f, 0.7f);

        Vector3 doorHome, handHome;
        float rattle;
        float[] ringAge;
        int nextRing;

        /// <summary>The door waits for a knock: frame and hand are on.</summary>
        public bool Inviting { get; set; }

        void Awake()
        {
            doorHome = door.transform.localPosition;
            handHome = hand.transform.localPosition;
            ringAge = new float[rings.Length];
            for (int i = 0; i < rings.Length; i++) { ringAge[i] = 1f; rings[i].enabled = false; }
            frame.enabled = hand.enabled = false;
        }

        /// <summary>One row of knocks; times = the seconds of the thumps in the sound.</summary>
        public IEnumerator Knock(float[] times)
        {
            float t = 0f;
            for (int i = 0; i < times.Length; i++)
            {
                while (t < times[i]) { t += Time.deltaTime; yield return null; }
                rattle = 1f;
                ringAge[nextRing++ % rings.Length] = 0f;
                CameraShake.Add(0.28f);
                Word(new Vector3((i - 1) * 1.5f, 1.5f + (i % 2) * 0.45f, 0f), "TAK!", 1.5f, 0.9f);
            }
        }

        /// <summary>A sound word near the door ("tıp", "KLİK"); offset from the middle of the door.</summary>
        public void Word(Vector3 offset, string text, float size, float seconds) =>
            words.Pop(door.transform.parent.TransformPoint(doorHome) + offset, text, size, wordColor, seconds);

        /// <summary>The house picture with the open door takes over.</summary>
        public void Open() => door.enabled = false;

        void Update()
        {
            rattle = Mathf.MoveTowards(rattle, 0f, 4f * Time.deltaTime);
            door.transform.localPosition = doorHome + Vector3.right * (Mathf.Sin(Time.time * 90f) * 0.07f * rattle);

            for (int i = 0; i < rings.Length; i++)
            {
                ringAge[i] += Time.deltaTime / 0.6f;
                rings[i].enabled = ringAge[i] < 1f;
                rings[i].transform.localScale = Vector3.one * Mathf.Lerp(0.15f, 0.95f, ringAge[i]);
                Color c = wordColor;
                c.a = 1f - ringAge[i];
                rings[i].color = c;
            }

            frame.enabled = hand.enabled = Inviting;
            if (!Inviting) return;
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4f);
            frame.color = new Color(1f, 0.85f, 0.45f, 0.45f + 0.55f * pulse);
            // The hand knocks twice, then rests: the gesture says what to do.
            float beat = Mathf.Repeat(Time.time, 1.4f);
            float hit = beat < 0.6f ? Mathf.Abs(Mathf.Sin(beat / 0.6f * Mathf.PI * 2f)) : 0f;
            hand.transform.localPosition = handHome + new Vector3(-0.25f * hit, 0f, 0f);
            hand.transform.localRotation = Quaternion.Euler(0f, 0f, 18f * hit);
        }
    }
}
