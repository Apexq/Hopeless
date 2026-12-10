using Hopeless.Audio;
using Hopeless.Core;
using UnityEngine;

namespace Hopeless.Hope
{
    /// <summary>
    /// Makes hope audible: the music gets muffled and a heartbeat fades in as hope drops.
    /// </summary>
    public class HopeAudio : MonoBehaviour
    {
        [SerializeField] HopeSystem hope;
        [SerializeField] AudioSource heartbeatSource;
        [SerializeField] float easeSpeed = 2f;

        float target = 1f;
        float shown = 1f;

        void OnEnable() { if (hope != null) hope.OnHopeChanged += HandleHopeChanged; }
        void OnDisable()
        {
            if (hope != null) hope.OnHopeChanged -= HandleHopeChanged;
            // Leave the (persistent) music clear when this level unloads.
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusicLowPass(22000f);
        }

        void Start()
        {
            if (heartbeatSource != null)
            {
                heartbeatSource.loop = true;
                heartbeatSource.volume = 0f;
                heartbeatSource.Play();
            }
            if (hope != null) target = shown = hope.Normalized;
            Apply();
        }

        void HandleHopeChanged(float normalized) => target = normalized;

        void Update()
        {
            shown = Mathf.MoveTowards(shown, target, easeSpeed * Time.unscaledDeltaTime);
            Apply();
        }

        void Apply()
        {
            if (hope == null) return;
            HopeConfig cfg = hope.Config;
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetMusicLowPass(cfg.musicLowPassCutoff.Evaluate(shown));
            if (heartbeatSource != null)
                heartbeatSource.volume = cfg.heartbeatVolume.Evaluate(shown) * GameSettings.SfxVolume;
        }
    }
}
