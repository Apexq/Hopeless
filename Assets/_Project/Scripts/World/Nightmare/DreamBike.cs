using Hopeless.Audio;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.World
{
    /// <summary>
    /// Kuzgun in the nightmare, engine running, with the Alihan of that night on it and Ece on the back seat.
    /// The scenes tell it where to be; this class knows how it looks and sounds: the trembling headlight,
    /// the engine that gets louder up close, the slide on its side with sparks.
    /// </summary>
    public class DreamBike : MonoBehaviour
    {
        [Header("On the bike (children of it until the crash throws them off)")]
        [SerializeField] SpriteRenderer ece;
        [Tooltip("Alihan of that night on the front seat: the player watches himself ride into the crash.")]
        [SerializeField] SpriteRenderer rider;
        [SerializeField] Sprite eceShadow;
        [SerializeField] SpriteRenderer shadowEyes;

        [Header("Light and sound")]
        [SerializeField] Light2D headlight;
        [Tooltip("Headlight glow drawn above the darkness, so it can be seen from far away.")]
        [SerializeField] SpriteRenderer headlightGlow;
        [Tooltip("Engine idle loop; louder as you get closer.")]
        [SerializeField] AudioSource engine;
        [SerializeField] ParticleSystem sparks;

        [Tooltip("Alihan can never get closer than this: always one step too late.")]
        [SerializeField] float minimumGap = 2.4f;

        float fullHeadlight;      // its normal strength
        float sparkRate;
        Vector3 standing, fallen; // its scale upright and on its side
        float glowSize, lightRadius;

        public Transform Ece => ece.transform;
        public Transform Rider => rider.transform;
        public float MinimumGap => minimumGap;
        public Vector3 Position { get => transform.position; set => transform.position = value; }

        void Awake()
        {
            fullHeadlight = headlight.intensity;
            sparkRate = sparks.emission.rateOverTime.constant;
            standing = transform.localScale;
            fallen = new Vector3(standing.x, standing.y * 0.55f, standing.z);
        }

        // ---------- riding ----------

        /// <summary>Moves along the road, but never too close to Alihan and never past limit.</summary>
        public void MoveTo(float x, float playerX, float limit)
        {
            Vector3 p = transform.position;
            p.x = Mathf.Min(Mathf.Max(x, playerX + minimumGap), limit);
            transform.position = p;
        }

        /// <summary>The engine idles: the headlight trembles with it, and it is louder up close.</summary>
        public void Idle(float time, Vector2 listener)
        {
            headlight.intensity = fullHeadlight * (0.88f + 0.12f * Mathf.PerlinNoise(time * 14f, 0f));
            float distance = Vector2.Distance(listener, transform.position);
            engine.volume = Mathf.Lerp(0.7f, 0.15f, Mathf.InverseLerp(2f, 12f, distance)) * AudioManager.SfxVolume;
            engine.panStereo = Mathf.Clamp((transform.position.x - listener.x) / 10f, -0.7f, 0.7f);
        }

        public void StartEngine() => engine.Play();
        public void QuietEngine() => engine.volume *= 0.5f;
        public void StopEngine() => engine.Stop();

        /// <summary>The brakes lock and the back swings from side to side.</summary>
        public void Swing(float time) => transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 30f) * 6f);

        // ---------- crashing ----------

        /// <summary>Impact: both of them come off the bike, sparks fly.</summary>
        public void ThrowOff(Transform newParent)
        {
            ece.transform.SetParent(newParent, true);
            rider.transform.SetParent(newParent, true);
            sparks.Play();
        }

        /// <summary>It slides on its side, spinning and throwing fewer and fewer sparks (k: 0 -> 1).</summary>
        public void Slide(Vector3 from, Vector3 to, float k)
        {
            float eased = 1f - (1f - k) * (1f - k); // slows down
            transform.position = Vector3.Lerp(from, to, eased);
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -150f, eased));
            transform.localScale = Vector3.Lerp(standing, fallen, Mathf.Clamp01(k * 5f));
            ParticleSystem.EmissionModule emission = sparks.emission;
            emission.rateOverTime = sparkRate * (1f - k);
            Flicker(0.25f, 1f);
        }

        public void StopSparks() => sparks.Stop();

        /// <summary>A loose contact: the headlight goes out for a moment, with the given chance each frame.</summary>
        public void Flicker(float chance, float strength)
        {
            bool on = Random.value > chance;
            headlight.intensity = fullHeadlight * strength * (on ? 1f : 0.2f);
            headlightGlow.enabled = on;
        }

        public void DimHeadlight(float strength)
        {
            headlight.intensity = fullHeadlight * strength;
            headlightGlow.enabled = true;
        }

        // ---------- after the crash ----------

        /// <summary>Ece on the road becomes a shadow with glowing eyes.</summary>
        public void TurnEceIntoShadow()
        {
            ece.sprite = eceShadow;
            shadowEyes.enabled = true;
        }

        /// <summary>The Alihan of that night fades: only this one is left.</summary>
        public void FadeRider(float alpha)
        {
            Color c = rider.color;
            c.a = alpha;
            rider.color = c;
            if (alpha <= 0f) rider.gameObject.SetActive(false);
        }

        /// <summary>Frees the glow from the fallen bike, so it swells as a round light and not a squashed one.</summary>
        public void PrepareFlare(Transform newParent)
        {
            headlightGlow.transform.SetParent(newParent, true);
            headlightGlow.transform.rotation = Quaternion.identity;
            glowSize = headlightGlow.transform.lossyScale.x;
            lightRadius = headlight.pointLightOuterRadius;
        }

        /// <summary>The headlight swells (0 -> 1) until it fills the screen.</summary>
        public void Flare(float amount)
        {
            headlightGlow.transform.localScale = Vector3.one * Mathf.Lerp(glowSize, 40f, amount);
            Color c = headlightGlow.color;
            c.a = Mathf.Lerp(0.6f, 1f, amount);
            headlightGlow.color = c;
            headlight.intensity = Mathf.Lerp(0.5f, 8f, amount);
            headlight.pointLightOuterRadius = Mathf.Lerp(lightRadius, 16f, amount);
        }

        /// <summary>The dream is over: the bike and everything that came off it.</summary>
        public void Hide()
        {
            gameObject.SetActive(false);
            ece.gameObject.SetActive(false);
            rider.gameObject.SetActive(false);
            headlightGlow.gameObject.SetActive(false);
        }
    }
}
