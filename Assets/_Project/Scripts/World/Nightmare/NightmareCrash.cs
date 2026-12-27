using System.Collections;
using Hopeless.CameraSystem;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// Scene 2. Just as he catches up, Ece says "Alihan... yavaşla." and Kuzgun takes off at full throttle.
    /// A car comes out of the crossroads: horn, locked brakes, impact. The bike falls and slides on its side
    /// throwing sparks, both of them are thrown onto the road. Then only the rain, and the engine sputtering out.
    /// Each step below is one method, in the order they happen.
    /// </summary>
    public class NightmareCrash : NightmareScene
    {
        [Tooltip("The middle of the side road (x): the car comes down it.")]
        [SerializeField] float carX;
        [Tooltip("The end of the road (x).")]
        [SerializeField] float roadEndX;
        [Tooltip("How far up the side road the car starts; out of sight.")]
        [SerializeField] float carStart = 13f;
        [Tooltip("The front bumper at the impact, above the middle of the bike.")]
        [SerializeField] float carImpact = 0.45f;
        [Tooltip("Where it comes to a stop, past the crossing.")]
        [SerializeField] float carStop = -4.4f;
        [SerializeField] SpriteRenderer skidMarks;
        [Tooltip("Ece, just before the crash (speech bubble).")]
        [SerializeField] string eceWarns;

        [Header("Sounds, in order")]
        [SerializeField] AudioClip engineRev;
        [SerializeField] AudioClip horn;
        [SerializeField] AudioClip brakes;
        [SerializeField] AudioClip crash;
        [SerializeField] AudioClip scrape;
        [SerializeField] AudioClip thud;
        [SerializeField] AudioClip engineDies;

        float roadY;     // the lane the bike rides in
        float carY;      // where the car's front bumper is

        public override IEnumerator Play()
        {
            roadY = bike.Position.y;
            carY = roadY + carStart;
            yield return Warning();
            yield return FullThrottle();
            yield return CarArrives();
            Impact();
            yield return SlideOnTheRoad();
            yield return EngineDies();
        }

        /// <summary>
        /// "Alihan... yavaşla." The bike stays just out of reach. If he still pushes on until the bike has no
        /// room left, it takes off right then.
        /// </summary>
        IEnumerator Warning()
        {
            stage.DuckMusic(0.15f);
            bike.QuietEngine();
            stage.EceSays(eceWarns, 2.2f);
            float lastWait = stage.CrashX - 4f;
            for (float t = 0f; t < 3.3f; t += Time.deltaTime)
            {
                Watch();
                float me = stage.PlayerPosition.x;
                bike.MoveTo(bike.Position.x, me, lastWait);
                if (bike.Position.x >= lastWait && me > bike.Position.x - bike.MinimumGap) break;
                yield return null;
            }
        }

        /// <summary>The bike races to the crossroads, faster and faster. The car: horn, the brakes lock, too late.</summary>
        IEnumerator FullThrottle()
        {
            bike.StopEngine();
            stage.ChangeMusic(null);
            stage.Sound(engineRev, 0.9f);
            car.Show(new Vector2(carX, carY));
            float launchX = bike.Position.x;
            const float run = 1.5f;
            bool honked = false, braked = false;
            for (float t = 0f; t < run; t += Time.deltaTime)
            {
                Watch();
                float k = t / run;
                bike.MoveTo(Mathf.Lerp(launchX, stage.CrashX, Mathf.Pow(k, 1.3f)), stage.PlayerPosition.x, stage.CrashX);
                if (bike.Position.x >= stage.CrashX)   // pushed all the way to the crossroads already
                {
                    if (!braked) Brake();
                    break;
                }
                DriveCar(Mathf.Lerp(carStart, carImpact, 1f - Mathf.Pow(1f - k, 1.4f))); // fast, then braking: it arrives at the impact
                if (!honked && t > 0.3f) { honked = true; stage.Sound(horn, 0.8f); }
                if (!braked && t > 0.8f) { braked = true; Brake(); }
                if (braked) bike.Swing(t);
                yield return null;
            }
        }

        /// <summary>The bike got there early? It still has to be the car that hits it.</summary>
        IEnumerator CarArrives()
        {
            float impactY = roadY + carImpact;
            while (carY - impactY > 0.01f)   // a small margin: floats are never compared for "exactly there"
            {
                Watch();
                DriveCar(Mathf.MoveTowards(carY, impactY, 14f * Time.deltaTime) - roadY);
                yield return null;
            }
        }

        void Impact()
        {
            car.Damage();
            stage.Sound(crash, 1f);
            stage.Sound(scrape, 0.8f);
            CameraShake.Add(1.2f);
            stage.FadeFlash(Color.white, 0.55f, 0f, 0.35f);
            skidMarks.transform.position = new Vector3(stage.CrashX - 1.5f, roadY - 0.95f, 0f);
            skidMarks.enabled = true;
            bike.ThrowOff(transform);
            StartCoroutine(Throw(bike.Ece, new Vector3(Mathf.Min(stage.CrashX + 4.5f, roadEndX), roadY - 0.3f, 0f), true));
            // he is thrown too, not as far
            StartCoroutine(Throw(bike.Rider, new Vector3(Mathf.Min(stage.CrashX + 2.2f, roadEndX - 1.5f), roadY + 0.55f, 0f), false));
        }

        IEnumerator SlideOnTheRoad()
        {
            Vector3 from = bike.Position;
            var to = new Vector3(Mathf.Min(stage.CrashX + 3f, roadEndX - 1f), roadY - 0.45f, 0f);
            const float slide = 1.5f;
            for (float t = 0f; t < slide; t += Time.deltaTime)
            {
                Watch();
                float k = t / slide, eased = 1f - (1f - k) * (1f - k);
                bike.Slide(from, to, k);
                DriveCar(Mathf.Lerp(carImpact, carStop, eased), 14f * eased); // locked wheels: it slides on and turns
                yield return null;
            }
            bike.StopSparks();
        }

        /// <summary>Only the rain. The fallen engine sputters out, the headlight dims.</summary>
        IEnumerator EngineDies()
        {
            yield return stage.Hold(0.5f);
            stage.Sound(engineDies, 0.8f);
            const float dying = 1.2f;
            for (float t = 0f; t < dying; t += Time.deltaTime)
            {
                Watch();
                float k = t / dying;
                bike.Flicker(0.2f + 0.5f * k, Mathf.Lerp(1f, 0.35f, k));
                yield return null;
            }
            bike.DimHeadlight(0.35f);
            yield return stage.Hold(0.8f);
        }

        /// <summary>Someone flies off in an arc, turning, lands and slides a little.</summary>
        IEnumerator Throw(Transform body, Vector3 to, bool withThud)
        {
            Vector3 from = body.position;
            const float flight = 0.75f;
            for (float t = 0f; t < flight; t += Time.deltaTime)
            {
                float k = t / flight;
                body.position = Vector3.Lerp(from, to, k) + Vector3.up * (4f * k * (1f - k) * 0.8f);
                body.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -95f, k));
                yield return null;
            }
            if (withThud) { stage.Sound(thud, 0.7f); CameraShake.Add(0.3f); }
            for (float t = 0f; t < 0.3f; t += Time.deltaTime)
            {
                body.position = Vector3.Lerp(to, to + Vector3.right * 0.4f, t / 0.3f);
                yield return null;
            }
        }

        // ---------- helpers ----------

        /// <summary>Every frame of the crash: hope is held and the camera looks at the crossroads.</summary>
        void Watch()
        {
            stage.HoldHope();
            stage.LookAtCrash();
        }

        void DriveCar(float aboveLane, float angle = 0f)
        {
            carY = roadY + aboveLane;
            car.Drive(new Vector2(carX, carY), angle);
        }

        void Brake()
        {
            stage.Sound(brakes, 0.8f);
            car.Brake();
        }
    }
}
