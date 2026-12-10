using Hopeless.Core;
using UnityEngine;

namespace Hopeless.Audio
{
    /// <summary>
    /// A looping sound attached to something in the world (whisper hiss, cat purr, lamp hum).
    /// Volume follows distance to the camera and the SFX volume setting; pan follows the x offset.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class LoopingSoundEmitter : MonoBehaviour
    {
        [SerializeField] AudioClip clip;
        [SerializeField, Range(0f, 1f)] float volume = 0.5f;
        [SerializeField] float audibleDistance = 9f;

        AudioSource source;
        float volumeMultiplier = 1f;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0f;
            if (clip != null)
            {
                source.time = Random.Range(0f, clip.length);
                source.Play();
            }
        }

        /// <summary>Lets the owner make the loop louder or quieter (e.g. whispers get louder when chasing).</summary>
        public void SetVolumeMultiplier(float multiplier) => volumeMultiplier = multiplier;

        public void SetClip(AudioClip newClip)
        {
            clip = newClip;
            if (source == null) return;
            source.clip = clip;
            if (clip != null) source.Play();
        }

        void Update()
        {
            Camera cam = Camera.main;
            if (cam == null || source == null) return;

            Vector2 offset = (Vector2)transform.position - (Vector2)cam.transform.position;
            float t = Mathf.Clamp01(offset.magnitude / audibleDistance);
            source.volume = volume * volumeMultiplier * (1f - t) * (1f - t) * GameSettings.SfxVolume;
            source.panStereo = Mathf.Clamp(offset.x / audibleDistance, -1f, 1f) * 0.8f;
        }
    }
}
