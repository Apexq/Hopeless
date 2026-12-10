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

        ColorAdjustments colorAdjustments;
        Vignette vignette;
        float targetHope = 1f;
        float shownHope = 1f;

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
            if (Mathf.Approximately(shownHope, targetHope)) return;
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
                vignette.intensity.value = cfg.vignetteIntensity.Evaluate(shownHope);
            }
        }
    }
}
