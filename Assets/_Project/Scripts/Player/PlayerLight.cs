using System.Collections;
using Hopeless.Hope;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.Player
{
    /// <summary>
    /// The light around the player IS the hope bar: its radius follows hope,
    /// it flickers when hope is low, shrinks when dimmed and flashes on a light burst.
    /// Enemies read Radius to decide how far away they can see the player.
    /// </summary>
    public class PlayerLight : MonoBehaviour
    {
        [SerializeField] Light2D light2D;
        [SerializeField] HopeSystem hope;
        [SerializeField] PlayerDim dim;
        [SerializeField, Range(0.1f, 1f)] float dimmedRadiusMultiplier = 0.35f;
        [SerializeField] float radiusSmoothTime = 0.25f;
        [SerializeField] float baseIntensity = 1.1f;
        [Tooltip("Flicker strength at zero hope (fades out as hope rises).")]
        [SerializeField] float lowHopeFlicker = 0.25f;

        float radiusVelocity;
        float flashBoost;

        public float Radius { get; private set; }
        /// <summary>1 at the start of a light burst, fading to 0. DespairVision opens the view with it.</summary>
        public float FlashAmount => flashBoost;

        void Start()
        {
            Radius = TargetRadius();
            ApplyToLight();
        }

        float TargetRadius()
        {
            float r = hope != null ? hope.Config.lightRadius.Evaluate(hope.Normalized) : 4f;
            if (dim != null && dim.IsDimmed) r *= dimmedRadiusMultiplier;
            return r;
        }

        void Update()
        {
            Radius = Mathf.SmoothDamp(Radius, TargetRadius(), ref radiusVelocity, radiusSmoothTime);
            ApplyToLight();
        }

        void ApplyToLight()
        {
            if (light2D == null) return;

            float hopeN = hope != null ? hope.Normalized : 1f;
            float flicker = (1f - hopeN) * lowHopeFlicker * (Mathf.PerlinNoise(Time.time * 7f, 0.37f) - 0.5f) * 2f;

            light2D.pointLightOuterRadius = Radius * (1f + flicker * 0.3f) + flashBoost * 4f;
            light2D.pointLightInnerRadius = light2D.pointLightOuterRadius * 0.25f;
            light2D.intensity = baseIntensity * (1f + flicker) + flashBoost * 2f;
        }

        public void Flash(float duration = 0.35f) => StartCoroutine(FlashRoutine(duration));

        IEnumerator FlashRoutine(float duration)
        {
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                flashBoost = 1f - t / duration;
                yield return null;
            }
            flashBoost = 0f;
        }
    }
}
