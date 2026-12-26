using System;
using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.World;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Hopeless.Hope
{
    /// <summary>
    /// The voices in Alihan's head. The lower the hope, the more often and the louder they speak,
    /// from the left or the right ear. A murmuring crowd loop fades in underneath.
    /// WhisperTextUI listens to OnWhisper and shows the same words on screen.
    /// </summary>
    public class DespairWhispers : MonoBehaviour
    {
        [SerializeField] HopeSystem hope;
        [SerializeField] DespairWave wave;
        [Tooltip("Looping murmur that gets louder as hope falls.")]
        [SerializeField] AudioSource crowdSource;
        [Tooltip("What the voices say in this level. clips[i] is the recording of lines[i].")]
        [SerializeField] string[] lines;
        [SerializeField] AudioClip[] clips;

        [Header("When (normalized hope)")]
        [Tooltip("The voices are silent above this hope.")]
        [SerializeField, Range(0f, 1f)] float startBelow = 0.65f;
        [Tooltip("Seconds between whispers: just below the threshold / at zero hope.")]
        [SerializeField] float rareInterval = 13f;
        [SerializeField] float frequentInterval = 3.5f;

        [Header("Volume")]
        [SerializeField, Range(0f, 1f)] float quietVolume = 0.35f;
        [SerializeField, Range(0f, 1f)] float loudVolume = 0.95f;
        [SerializeField, Range(0f, 1f)] float crowdVolume = 0.5f;

        float timer = 5f;
        int lastLine = -1;

        /// <summary>0 = silent, 1 = no hope left. A despair wave makes the voices bolder.</summary>
        public float Strength
        {
            get
            {
                float s = Mathf.Clamp01(1f - hope.Normalized / startBelow);
                if (wave != null && wave.Phase == WavePhase.Active) s = Mathf.Max(s, 0.6f);
                return s;
            }
        }

        /// <summary>True during scripted scenes: no random lines, the crowd fades out.</summary>
        public bool Silenced { get; set; }

        /// <summary>(words, pan -1..1, strength 0..1)</summary>
        public event Action<string, float, float> OnWhisper;

        void Update()
        {
            float strength = Silenced ? 0f : Strength;
            if (crowdSource != null)
                crowdSource.volume = Mathf.MoveTowards(crowdSource.volume,
                    strength * crowdVolume * GameSettings.SfxVolume, 0.4f * Time.unscaledDeltaTime);

            if (strength <= 0f || lines.Length == 0) return;

            // A despair wave speaks for itself (DespairWaveView): no random line may start just before it and be cut off.
            if (wave != null && wave.Phase != WavePhase.Calm) { timer = Mathf.Max(timer, 1.5f); return; }

            // The clock runs faster the less hope there is, so a sudden drop is heard right away.
            timer -= Time.deltaTime * (rareInterval / Mathf.Lerp(rareInterval, frequentInterval, strength));
            if (timer > 0f) return;

            // Someone else is speaking (an enemy, a story line): try again in a moment.
            if (AudioManager.Instance != null && AudioManager.Instance.IsVoiceBusy(VoicePriority.Whisper)) { timer = 1f; return; }
            timer = rareInterval * Random.Range(0.75f, 1.25f);
            Speak(strength);
        }

        /// <summary>
        /// Plays one specific voice line and shows its words like the other whispers
        /// (used by the nightmare, so every voice the player hears also has a subtitle).
        /// It goes on the voice channel and cuts off a random whisper or a shout.
        /// chorus = true: plays over the others on purpose (the guilt at the end of the nightmare).
        /// </summary>
        public void Say(string words, AudioClip clip, float volume, float pan, bool chorus = false)
        {
            if (AudioManager.Instance != null)
            {
                if (chorus) AudioManager.Instance.PlaySfxPanned(clip, volume, pan);
                else AudioManager.Instance.PlayVoice(clip, volume, pan, VoicePriority.Story);
            }
            OnWhisper?.Invoke(words, pan, 1f);
        }

        /// <summary>
        /// The lying voice answering something (Ece's message, the flowers at the crossroads): the same as Say,
        /// a moment later, from a random side. Runs here because the thing that asked for it may be gone by then.
        /// </summary>
        public void SayLater(string words, AudioClip clip, float delay)
        {
            if (string.IsNullOrEmpty(words)) return;
            StartCoroutine(SayAfter(words, clip, delay));
        }

        /// <summary>
        /// The lying voice answering something the player is reading (Ece's message, the flowers): it waits
        /// until the text has left the screen, then 'pause' more seconds, so the player reads it first.
        /// </summary>
        public void SayAfterReading(string words, AudioClip clip, CollectionTracker story, float pause)
        {
            if (string.IsNullOrEmpty(words)) return;
            StartCoroutine(SayAfterStory(words, clip, story, pause));
        }

        System.Collections.IEnumerator SayAfterStory(string words, AudioClip clip, CollectionTracker story, float pause)
        {
            yield return null;   // the popup starts showing the text this frame
            for (float waited = 0f; story != null && story.IsStoryShowing && waited < 15f; waited += Time.deltaTime)
                yield return null;
            yield return SayAfter(words, clip, pause);
        }

        System.Collections.IEnumerator SayAfter(string words, AudioClip clip, float delay)
        {
            yield return new WaitForSeconds(delay);
            // If another story line is still being said, wait for it to finish instead of talking over it.
            while (AudioManager.Instance != null && AudioManager.Instance.IsVoiceBusy(VoicePriority.Story)) yield return null;
            if (Silenced) yield break;   // the voices were silenced meanwhile (Ece opened the door): the lie stays unsaid
            Say(words, clip, 0.9f, Random.Range(0.4f, 0.8f) * (Random.value < 0.5f ? -1f : 1f));
        }

        void Speak(float strength)
        {
            // Any line except the one we just heard.
            int i = Random.Range(0, lines.Length);
            if (i == lastLine) i = (i + 1) % lines.Length;
            lastLine = i;

            float pan = Random.Range(0.35f, 0.9f) * (Random.value < 0.5f ? -1f : 1f);
            if (AudioManager.Instance != null && i < clips.Length)
                AudioManager.Instance.PlayVoice(clips[i], Mathf.Lerp(quietVolume, loudVolume, strength), pan, VoicePriority.Whisper);
            OnWhisper?.Invoke(lines[i], pan, strength);
        }
    }
}
