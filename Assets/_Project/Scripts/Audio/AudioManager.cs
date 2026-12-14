using Hopeless.Core;
using UnityEngine;

namespace Hopeless.Audio
{
    /// <summary>
    /// Plays music and one-shot sound effects, and applies the volume settings.
    /// One instance survives scene loads; extra copies placed in other scenes destroy themselves
    /// (but hand over their music clip so each scene can choose its own track).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] AudioClip music;
        [SerializeField, Range(0f, 1f)] float musicBaseVolume = 0.55f;
        [Tooltip("Number of pooled sources for overlapping sound effects.")]
        [SerializeField, Range(4, 32)] int sfxVoices = 12;
        [Tooltip("How far (in world units) a sound can be from the camera before it is silent.")]
        [SerializeField] float hearingDistance = 16f;

        AudioSource musicSource;
        AudioLowPassFilter musicLowPass;
        AudioSource[] sfxSources;
        int nextVoice;

        public static float SfxVolume => GameSettings.SfxVolume;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Instance.ChangeMusic(music);
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            CreateSources();
            ApplyVolumes();
            ChangeMusic(music);
        }

        void OnEnable() => GameSettings.OnChanged += ApplyVolumes;
        void OnDisable() => GameSettings.OnChanged -= ApplyVolumes;

        void CreateSources()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicLowPass = gameObject.AddComponent<AudioLowPassFilter>();
            musicLowPass.cutoffFrequency = 22000f;

            sfxSources = new AudioSource[sfxVoices];
            for (int i = 0; i < sfxVoices; i++)
            {
                var child = new GameObject("SFX Voice " + i);
                child.transform.SetParent(transform, false);
                sfxSources[i] = child.AddComponent<AudioSource>();
                sfxSources[i].playOnAwake = false;
            }
        }

        void ApplyVolumes()
        {
            if (musicSource != null) musicSource.volume = musicBaseVolume * musicDuck * GameSettings.MusicVolume;
        }

        float musicDuck = 1f;

        /// <summary>Turns the music down (0..1) so one important sound can be heard clearly; 1 = normal.</summary>
        public void SetMusicDuck(float multiplier)
        {
            musicDuck = Mathf.Clamp01(multiplier);
            ApplyVolumes();
        }

        /// <summary>Silence (the next ChangeMusic starts it again).</summary>
        public void StopMusic()
        {
            if (musicSource == null) return;
            musicSource.Stop();
            musicSource.clip = null;
        }

        public void ChangeMusic(AudioClip clip)
        {
            if (clip == null || musicSource == null || musicSource.clip == clip) return;
            musicSource.clip = clip;
            musicSource.Play();
        }

        /// <summary>Used by HopeAudio: lower cutoff = muffled, "underwater" music when hope is low.</summary>
        public void SetMusicLowPass(float cutoffHz)
        {
            if (musicLowPass != null) musicLowPass.cutoffFrequency = cutoffHz;
        }

        /// <summary>Non-positional sound (UI, the player's own actions).</summary>
        public void PlaySfx(AudioClip clip, float volume = 1f, float pitchVariation = 0.05f)
        {
            Play(clip, volume, pitchVariation, 0f);
        }

        /// <summary>Non-positional sound placed in one ear (-1 left .. 1 right), for the voices in Alihan's head.</summary>
        public void PlaySfxPanned(AudioClip clip, float volume, float pan) => Play(clip, volume, 0.06f, pan);

        /// <summary>
        /// Positional sound for a 2D game: volume fades with distance from the camera,
        /// and the sound is panned left/right depending on where it happened.
        /// </summary>
        public void PlaySfxAt(AudioClip clip, Vector2 position, float volume = 1f, float pitchVariation = 0.08f)
        {
            Camera cam = Camera.main;
            if (cam == null) { PlaySfx(clip, volume, pitchVariation); return; }

            Vector2 offset = position - (Vector2)cam.transform.position;
            float distance01 = Mathf.Clamp01(offset.magnitude / hearingDistance);
            float attenuation = 1f - distance01 * distance01;
            if (attenuation <= 0.01f) return;

            float pan = Mathf.Clamp(offset.x / (hearingDistance * 0.5f), -1f, 1f) * 0.8f;
            Play(clip, volume * attenuation, pitchVariation, pan);
        }

        void Play(AudioClip clip, float volume, float pitchVariation, float pan)
        {
            if (clip == null || sfxSources == null) return;

            AudioSource source = sfxSources[nextVoice];
            nextVoice = (nextVoice + 1) % sfxSources.Length;

            source.clip = clip;
            source.volume = volume * GameSettings.SfxVolume;
            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.panStereo = pan;
            source.Play();
        }
    }
}
