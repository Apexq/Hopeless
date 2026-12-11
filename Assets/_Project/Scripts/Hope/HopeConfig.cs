using UnityEngine;

namespace Hopeless.Hope
{
    public enum HopeTier
    {
        /// <summary>Below heavyThreshold: slow, grey, muffled.</summary>
        Heavy,
        Tired,
        /// <summary>Above hopefulThreshold: fast, colourful, clear.</summary>
        Hopeful
    }

    /// <summary>
    /// Every number of the hope mechanic in one asset, so the whole "despair makes you heavy"
    /// feeling can be tuned from the Inspector. Curves take normalized hope (0..1) as input.
    /// </summary>
    [CreateAssetMenu(menuName = "Hopeless/Hope Config", fileName = "HopeConfig")]
    public class HopeConfig : ScriptableObject
    {
        [Header("Amount")]
        public float maxHope = 100f;
        public float startHope = 60f;
        [Tooltip("Hope slowly fades on its own, per second.")]
        public float passiveDrainPerSecond = 0.9f;
        [Tooltip("Lamps and the cat only restore hope up to this (normalized). Real hope comes from memories and messages.")]
        [Range(0f, 1f)] public float regenCap = 0.7f;

        [Header("Tiers (normalized)")]
        [Range(0f, 1f)] public float heavyThreshold = 0.3f;
        [Range(0f, 1f)] public float hopefulThreshold = 0.7f;

        [Header("How hope changes the player (x = hope 0..1)")]
        public AnimationCurve moveSpeedMultiplier = new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(0.3f, 0.82f), new Keyframe(0.7f, 1f), new Keyframe(1f, 1.08f));
        [Tooltip("Higher = reaches top speed slower (heavier feel).")]
        public AnimationCurve accelerationTimeMultiplier = new AnimationCurve(new Keyframe(0f, 2.6f), new Keyframe(0.3f, 1.7f), new Keyframe(0.7f, 1f), new Keyframe(1f, 0.9f));
        public AnimationCurve dashDistanceMultiplier = new AnimationCurve(new Keyframe(0f, 0.55f), new Keyframe(0.3f, 0.62f), new Keyframe(0.5f, 0.85f), new Keyframe(0.7f, 1f), new Keyframe(1f, 1.1f));

        [Header("How hope changes the world")]
        [Tooltip("Radius of the player's light in world units.")]
        public AnimationCurve lightRadius = new AnimationCurve(new Keyframe(0f, 1.6f), new Keyframe(0.3f, 2.6f), new Keyframe(1f, 5f));
        [Tooltip("Radius (world units) of the circle Alihan can see. The screen is about 23 x 13 units.")]
        public AnimationCurve visionRadius = new AnimationCurve(new Keyframe(0f, 1.7f), new Keyframe(0.3f, 3f), new Keyframe(0.5f, 4.6f), new Keyframe(0.7f, 7.2f), new Keyframe(1f, 15f));
        [Tooltip("How black it is outside that circle (0 = clear, 1 = fully black).")]
        public AnimationCurve visionDarkness = new AnimationCurve(new Keyframe(0f, 0.985f), new Keyframe(0.3f, 0.95f), new Keyframe(0.5f, 0.9f), new Keyframe(0.7f, 0.78f), new Keyframe(1f, 0.3f));
        [Tooltip("URP Color Adjustments saturation (-100 = grey).")]
        public AnimationCurve saturation = new AnimationCurve(new Keyframe(0f, -95f), new Keyframe(0.3f, -70f), new Keyframe(0.7f, -10f), new Keyframe(1f, 10f));
        public AnimationCurve vignetteIntensity = new AnimationCurve(new Keyframe(0f, 0.55f), new Keyframe(0.3f, 0.42f), new Keyframe(1f, 0.22f));
        [Tooltip("Music low-pass cutoff in Hz. Low = muffled.")]
        public AnimationCurve musicLowPassCutoff = new AnimationCurve(new Keyframe(0f, 550f), new Keyframe(0.3f, 1200f), new Keyframe(0.6f, 6000f), new Keyframe(1f, 22000f));
        [Tooltip("Heartbeat loop volume.")]
        public AnimationCurve heartbeatVolume = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.3f, 0.55f), new Keyframe(0.45f, 0f), new Keyframe(1f, 0f));

        public HopeTier GetTier(float normalized)
        {
            if (normalized < heavyThreshold) return HopeTier.Heavy;
            if (normalized >= hopefulThreshold) return HopeTier.Hopeful;
            return HopeTier.Tired;
        }
    }
}
