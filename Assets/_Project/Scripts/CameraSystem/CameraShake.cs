using UnityEngine;

namespace Hopeless.CameraSystem
{
    /// <summary>
    /// Trauma-based screen shake: events add "trauma" (0..1), shake strength is trauma squared,
    /// and trauma decays over time. Perlin noise makes the motion smooth instead of random jitter.
    /// </summary>
    [RequireComponent(typeof(CameraFollow2D))]
    public class CameraShake : MonoBehaviour
    {
        static CameraShake instance;

        [SerializeField] float maxOffset = 0.35f;
        [SerializeField] float traumaDecayPerSecond = 1.6f;
        [SerializeField] float frequency = 22f;

        CameraFollow2D follow;
        float trauma;
        float seed;

        void Awake()
        {
            instance = this;
            follow = GetComponent<CameraFollow2D>();
            seed = Random.value * 100f;
        }

        void OnDestroy() { if (instance == this) instance = null; }

        /// <summary>Adds shake from anywhere: CameraShake.Add(0.4f).</summary>
        public static void Add(float amount)
        {
            if (instance != null) instance.trauma = Mathf.Clamp01(instance.trauma + amount);
        }

        void Update()
        {
            // Unscaled time so the shake still settles during hit-stop.
            trauma = Mathf.Max(0f, trauma - traumaDecayPerSecond * Time.unscaledDeltaTime);
            float shake = trauma * trauma;
            float t = Time.unscaledTime * frequency;

            follow.ShakeOffset = new Vector3(
                (Mathf.PerlinNoise(seed, t) * 2f - 1f) * maxOffset * shake,
                (Mathf.PerlinNoise(seed + 1f, t) * 2f - 1f) * maxOffset * shake,
                0f);
        }
    }
}
