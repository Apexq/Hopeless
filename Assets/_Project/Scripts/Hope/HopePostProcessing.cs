using Hopeless.World;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Hopeless.Hope
{
    /// <summary>
    /// Drains colour out of the world as hope falls (URP Volume: Color Adjustments + Vignette).
    /// Listens to HopeSystem.OnHopeChanged and eases towards the new look.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class HopePostProcessing : MonoBehaviour
    {
        [SerializeField] HopeSystem hope;
        [SerializeField] float easeSpeed = 2.5f;
        [Header("Despair wave")]
        [SerializeField] DespairWave wave;
        [Tooltip("Extra vignette while a wave is active (half of it during the warning).")]
        [SerializeField] float waveVignette = 0.22f;

        ColorAdjustments colorAdjustments;
        Vignette vignette;
        float targetHope = 1f;
        float shownHope = 1f;
        float shownWave;

        void Awake()
        {
            // .profile (not sharedProfile) makes a runtime copy, so the asset on disk isn't modified.
            VolumeProfile profile = GetComponent<Volume>().profile;
            profile.TryGet(out colorAdjustments);
            profile.TryGet(out vignette);
        }

        void OnEnable() { if (hope != null) hope.OnHopeChanged += HandleHopeChanged; }
        void OnDisable() { if (hope != null) hope.OnHopeChanged -= HandleHopeChanged; }

        void Start()
        {
            if (hope == null) return;
            targetHope = shownHope = hope.Normalized;
            Apply();
        }

        void HandleHopeChanged(float normalized) => targetHope = normalized;

        void Update()
        {
            float targetWave = wave == null || wave.Phase == WavePhase.Calm ? 0f : wave.Phase == WavePhase.Warning ? 0.5f : 1f;
            if (Mathf.Approximately(shownHope, targetHope) && Mathf.Approximately(shownWave, targetWave)) return;
            shownWave = Mathf.MoveTowards(shownWave, targetWave, Time.unscaledDeltaTime);
            shownHope = Mathf.MoveTowards(shownHope, targetHope, easeSpeed * Time.unscaledDeltaTime);
            Apply();
        }

        void Apply()
        {
            HopeConfig cfg = hope.Config;
            if (colorAdjustments != null)
            {
                colorAdjustments.saturation.overrideState = true;
                colorAdjustments.saturation.value = cfg.saturation.Evaluate(shownHope);
            }
            if (vignette != null)
            {
                vignette.intensity.overrideState = true;
                vignette.intensity.value = Mathf.Clamp01(cfg.vignetteIntensity.Evaluate(shownHope) + waveVignette * shownWave);
            }
        }
    }
}
