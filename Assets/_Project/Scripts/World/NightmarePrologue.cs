using System.Collections;
using System.Collections.Generic;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Player;
using Hopeless.UI;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Hopeless.World
{
    /// <summary>
    /// The opening of the game: the night of the accident, as a short playable nightmare.
    /// Then Alihan wakes up in his bed.
    ///
    ///  1. Dream    - a night street in the rain, shops on both sides. Kuzgun (his motorbike) waits ahead
    ///                with its headlight on and the engine running, and on it... Alihan himself, the Alihan
    ///                of that night, with Ece on the back seat. He jumps ("!"): "Kuzgun?! O... ben miyim?".
    ///                Ece laughs "Hadi Alihan! Daha hızlı!" to the one riding. He watches it happen again.
    ///                His words and Ece's are speech bubbles only (no voices yet: they come after the crash).
    ///                Walk to them (your legs are heavy, like in a dream): they keep sliding away.
    ///  2. Crash    - just as you catch up, Ece says "Alihan... yavaşla." and Kuzgun takes off at full
    ///                throttle. A car comes out of the crossroads: horn, locked brakes, impact. The bike
    ///                falls and slides on its side throwing sparks, both of them are thrown onto the road.
    ///                Then only the rain, and the engine sputtering out.
    ///  3. Collapse - Ece does not get up... then she does, as a shadow: "Senin yüzünden." Then the guilt:
    ///                the voices pile up from every side, faster and louder ("Ece öldü.", "Yavaşlamadın.",
    ///                "Katil."), Alihan: "Hayır... Hayır, ben...". Hope is pulled down, so the circle of view
    ///                closes and the heartbeat gets loud. Glowing eyes close in, and the fallen bike's
    ///                headlight flares up until everything is white. (The voice lies: Ece is alive.)
    ///  4. Wake     - silence, a gasp. He is in his bed, the screen shakes, he jumps up. Then the chapter
    ///                pages open and the normal level starts.
    ///
    /// Sound design: one thing at a time, in the order things happen, so the player can tell what they
    /// hear. The music steps back for the voices and is gone before the crash. Every voice has a subtitle.
    ///
    /// The road is a walled-off part of the level map, so no separate scene is needed.
    /// "Bölümü yeniden başlat" skips all of this, like it skips the chapter pages.
    /// </summary>
    public class NightmarePrologue : MonoBehaviour
    {
        public enum Phase { Waiting, Dream, Crash, Collapse, Wake, Done }

        [Header("Scene")]
        [SerializeField] PlayerMotor player;
        [SerializeField] HopeSystem hope;
        [SerializeField] PlayerInputReader input;
        [SerializeField] SpriteRenderer playerSprite;
        [SerializeField] CameraFollow2D cameraFollow;
        [Tooltip("The circle of view: moved towards the crash so it can be seen.")]
        [SerializeField] DespairVision vision;
        [SerializeField] Light2D globalLight;
        [SerializeField] DespairWave wave;
        [Tooltip("Plays the voices with subtitles; its random whispers are kept quiet during the dream.")]
        [SerializeField] DespairWhispers whispers;
        [Tooltip("Shows the short lines at the top of the screen.")]
        [SerializeField] CollectionTracker story;
        [Tooltip("The chapter pages: started only after waking up.")]
        [SerializeField] Behaviour chapterPages;
        [Tooltip("The level's first thoughts: started after the chapter pages.")]
        [SerializeField] Behaviour levelIntro;
        [Tooltip("HUD parts that make no sense in a dream (hope bar, clock, flare).")]
        [SerializeField] GameObject[] hiddenHud;
        [Tooltip("Full-screen image used for the fade in and the white flash.")]
        [SerializeField] Image screenFlash;

        [Header("Dream")]
        [Tooltip("Speech bubbles: Alihan's own words and Ece's.")]
        [SerializeField] SpeechBubble alihanBubble;
        [SerializeField] SpeechBubble eceBubble;
        [Tooltip("Walking speed in the dream (heavy legs), so the conversation fits before you reach them.")]
        [SerializeField, Range(0.3f, 1f)] float dreamLegs = 0.5f;
        [SerializeField] Transform dreamStart;
        [Tooltip("Kuzgun, the motorbike.")]
        [SerializeField] SpriteRenderer motorbike;
        [Tooltip("Ece on the back seat (a child of the bike until the crash throws her off).")]
        [SerializeField] SpriteRenderer ece;
        [Tooltip("Alihan of that night on the front seat: the player watches himself ride into the crash.")]
        [SerializeField] SpriteRenderer rider;
        [SerializeField] Sprite eceShadow;
        [SerializeField] Light2D headlight;
        [Tooltip("Headlight glow drawn above the darkness, so it can be seen from far away.")]
        [SerializeField] SpriteRenderer headlightGlow;
        [SerializeField] SpriteRenderer shadowEyes;
        [Tooltip("Engine idle loop; louder as you get closer.")]
        [SerializeField] AudioSource engine;
        [SerializeField] ParticleSystem rain;
        [Tooltip("The sound of the rain (stops with the dream).")]
        [SerializeField] AudioSource rainSound;
        [Tooltip("The end of the road (x).")]
        [SerializeField] float roadEndX;
        [Tooltip("The middle of the side road (x): the car comes down it.")]
        [SerializeField] float carX;
        [Tooltip("Where the car hits the bike (x), just before the side road's middle. The bike waits a few steps before it.")]
        [SerializeField] float crashX;
        [Tooltip("It slides away so it always stays this far in front of you.")]
        [SerializeField] float lead = 5f;
        [Tooltip("You can never get closer than this: always one step too late.")]
        [SerializeField] float minimumGap = 2.4f;
        [SerializeField] float slideSpeed = 3.8f;
        [Tooltip("If the player never reaches it, the crash comes anyway after this many seconds.")]
        [SerializeField] float dreamTimeout = 28f;
        [Tooltip("Hope is held here during the dream (big enough circle to see the motorbike).")]
        [SerializeField] float dreamHope = 72f;
        [SerializeField] Color dreamLightColor = new Color(0.65f, 0.16f, 0.2f);
        [SerializeField] float dreamLightIntensity = 0.32f;

        [Header("Crash")]
        [Tooltip("The car that comes out of the crossroads.")]
        [SerializeField] DreamCar car;
        [Tooltip("How far up the side road the car starts; out of sight.")]
        [SerializeField] float carStart = 13f;
        [Tooltip("The front bumper at the impact, above the middle of the bike.")]
        [SerializeField] float carImpact = 0.45f;
        [Tooltip("Where it comes to a stop, past the crossing.")]
        [SerializeField] float carStop = -4.4f;
        [SerializeField] ParticleSystem sparks;
        [SerializeField] SpriteRenderer skidMarks;

        [Header("Collapse")]
        [Tooltip("Same length as the sting sound, which ends exactly at the white flash.")]
        [SerializeField] float collapseSeconds = 4.5f;
        [SerializeField] int shadowCount = 10;
        [SerializeField] Sprite[] shadowFrames;
        [SerializeField] Sprite eyesSprite;
        [SerializeField] Material litMaterial;
        [SerializeField] Material unlitMaterial;

        [Header("Guilt")]
        [Tooltip("Seconds the voices pile up before the sting starts.")]
        [SerializeField] float guiltSeconds = 5f;
        [SerializeField] string[] guiltLines;
        [SerializeField] AudioClip[] guiltClips;
        [SerializeField] string denial;

        [Header("Waking up")]
        [SerializeField] SpriteRenderer bed;
        [SerializeField] Sprite bedSleeping;
        [SerializeField] Sprite bedEmpty;

        [Header("Texts")]
        [Tooltip("Alihan's words: [0] he sees Kuzgun, [1] he sees Ece, [2] it slips away, [3] Ece does not get up.")]
        [SerializeField] string[] dreamLines;
        [SerializeField] string wakeLine;
        [Tooltip("Ece's words: only in her speech bubble. The voices in his head only start after the crash.")]
        [SerializeField] string callWords;
        [SerializeField] string warningWords;
        [Tooltip("Subtitle of shadowVoice.")]
        [SerializeField] string shadowWords;

        [Header("Sounds")]
        [SerializeField] AudioClip dreamMusic;
        [SerializeField] AudioClip levelMusic;
        [SerializeField] AudioClip shadowVoice;
        [SerializeField] AudioClip engineDies;
        [SerializeField] AudioClip sting;
        [SerializeField] AudioClip horn;
        [SerializeField] AudioClip brakes;
        [SerializeField] AudioClip engineRev;
        [SerializeField] AudioClip crash;
        [SerializeField] AudioClip scrape;
        [SerializeField] AudioClip thud;
        [SerializeField] AudioClip wakeGasp;

        class Shadow
        {
            public Transform Body;
            public SpriteRenderer Sprite;
            public Vector2 Offset;
            public float Wobble;
        }

        public Phase Current { get; private set; } = Phase.Waiting;
        readonly List<Shadow> shadows = new List<Shadow>();
        int eyesLayer;

        void Awake()
        {
            if (SceneLoader.IsReload)
            {
                Current = Phase.Done;
                return;
            }
            // Everything that normally starts with the level waits for the dream to end.
            chapterPages.enabled = false;
            levelIntro.enabled = false;
            wave.enabled = false;
            SetFlash(Color.black, 1f); // hides the bedroom during the first frame
        }

        IEnumerator Start()
        {
            if (Current == Phase.Done) yield break;

            eyesLayer = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            Vector2 bedside = player.transform.position;
            float startHope = hope.Current;
            Color normalLight = globalLight.color;
            float normalIntensity = globalLight.intensity;

            yield return null; // let every other Start run first (the checkpoint stays at the bed)

            yield return Dream();
            yield return Crash();
            yield return Collapse();
            yield return Wake(bedside, startHope, normalLight, normalIntensity);
        }

        // ------------------------------------------------------------------ 1. dream

        IEnumerator Dream()
        {
            Current = Phase.Dream;
            input.AbilitiesEnabled = false;   // no dash, no Selektör in the dream
            foreach (GameObject part in hiddenHud) part.SetActive(false);
            player.Teleport(dreamStart.position);
            cameraFollow.SnapToTarget();
            globalLight.color = dreamLightColor;
            globalLight.intensity = dreamLightIntensity;
            whispers.Silenced = true;   // no random voices: the dream has its own
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ChangeMusic(dreamMusic);
                AudioManager.Instance.SetMusicDuck(0.5f);   // a low drone under the rain and the engine
            }
            rain.Play();
            rainSound.volume = 0.35f * AudioManager.SfxVolume;
            rainSound.Play();
            engine.Play();
            StartCoroutine(FadeFlash(Color.black, 1f, 0f, 1.8f));

            float baseHeadlight = headlight.intensity;
            player.ExternalSpeedMultiplier = dreamLegs;   // in a dream you can never run properly
            bool slipped = false, slipLine = false;
            int talk = 0;           // how far the conversation has got
            float nextLine = 0.6f;  // when the next line comes
            for (float t = 0f; ; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                Vector2 me = player.transform.position;
                Vector3 bike = motorbike.transform.position;

                // The conversation, one line after the other: he jumps, sees Kuzgun, then Ece on it.
                if (talk < 4 && t >= nextLine)
                {
                    switch (talk)
                    {
                        case 0: StartCoroutine(Hop()); CameraShake.Add(0.15f); AlihanSays("!", 1.1f); nextLine = t + 1f; break;
                        case 1: AlihanSays(dreamLines[0], 2.2f); nextLine = t + 2f; break;
                        case 2: EceSays(callWords, 2.8f); nextLine = t + 3f; break;
                        default: AlihanSays(dreamLines[1], 2.2f); nextLine = t + 2.2f; break;
                    }
                    talk++;
                }
                bool talkDone = talk >= 4 && t >= nextLine;

                // Dream logic: the closer you get, the further it is.
                float target = Mathf.Min(Mathf.Max(bike.x, me.x + lead), WaitX);
                if (!slipped && target > bike.x + 0.05f) slipped = true;
                if (slipped && talkDone && !slipLine) { slipLine = true; AlihanSays(dreamLines[2], 2.2f); }
                // While they are still talking it may slide a bit further; even a dash never reaches it.
                float cap = talkDone ? WaitX : crashX - 4f;
                bike.x = Mathf.MoveTowards(bike.x, target, slideSpeed * Time.deltaTime);
                bike.x = Mathf.Min(Mathf.Max(bike.x, me.x + minimumGap), cap);
                motorbike.transform.position = bike;

                // The engine idles: the headlight trembles with it, and it is louder up close.
                headlight.intensity = baseHeadlight * (0.88f + 0.12f * Mathf.PerlinNoise(t * 14f, 0f));
                engine.volume = Mathf.Lerp(0.7f, 0.15f, Mathf.InverseLerp(2f, 12f, Vector2.Distance(me, bike))) * AudioManager.SfxVolume;
                engine.panStereo = Mathf.Clamp((bike.x - me.x) / 10f, -0.7f, 0.7f);

                // He pushed through before the talk was over: skip the rest of it.
                if (!talkDone && bike.x >= cap - 0.05f && me.x > bike.x - minimumGap - 0.1f) { talk = 4; nextLine = 0f; talkDone = true; }

                bool reached = talkDone && bike.x >= WaitX - 0.05f && Vector2.Distance(me, bike) < 2.6f;
                if (reached || t > dreamTimeout) yield break;
                yield return null;
            }
        }

        // ------------------------------------------------------------------ 2. crash

        /// <summary>Where the bike waits for you, a run-up before the crossroads.</summary>
        float WaitX => crashX - 6.5f;

        IEnumerator Crash()
        {
            Current = Phase.Crash;
            AudioManager music = AudioManager.Instance;
            float roadY = motorbike.transform.position.y;

            // a) "Alihan... yavaşla." Ece's voice alone; the bike stays just out of reach.
            //    If he still pushes on until the bike has no room left, it takes off right then.
            if (music != null) music.SetMusicDuck(0.15f);
            engine.volume *= 0.5f;
            EceSays(warningWords, 2.2f);
            float lastWait = crashX - 4f;
            for (float t = 0f; t < 3.3f; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                LookAtCrash();
                Vector3 p = motorbike.transform.position;
                float me = player.transform.position.x;
                p.x = Mathf.Min(Mathf.Max(p.x, me + minimumGap), lastWait);
                motorbike.transform.position = p;
                if (p.x >= lastWait && me > p.x - minimumGap) break;
                yield return null;
            }

            // b) Full throttle. A car comes out of the crossroads: horn, the brakes lock, too late.
            engine.Stop();
            if (music != null) music.StopMusic();
            Say(engineRev, 0.9f);
            float carY = roadY + carStart;
            car.Show(new Vector2(carX, carY));
            float launchX = motorbike.transform.position.x;
            const float run = 1.5f;
            bool honked = false, braked = false;
            for (float t = 0f; t < run; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                LookAtCrash();
                float k = t / run;
                Vector3 p = motorbike.transform.position;
                p.x = Mathf.Lerp(launchX, crashX, Mathf.Pow(k, 1.3f)); // faster and faster
                p.x = Mathf.Min(Mathf.Max(p.x, player.transform.position.x + minimumGap), crashX); // still out of reach
                motorbike.transform.position = p;
                if (p.x >= crashX)                    // pushed all the way to the crossroads already
                {
                    if (!braked) { Say(brakes, 0.8f); car.Brake(); }
                    break;
                }
                carY = roadY + Mathf.Lerp(carStart, carImpact, 1f - Mathf.Pow(1f - k, 1.4f)); // fast, then braking: it arrives at the impact
                car.Drive(new Vector2(carX, carY), 0f);
                if (!honked && t > 0.3f) { honked = true; Say(horn, 0.8f); }
                if (!braked && t > 0.8f) { braked = true; Say(brakes, 0.8f); car.Brake(); }
                if (braked) motorbike.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 30f) * 6f); // the back swings
                yield return null;
            }

            // The bike got there early? It still has to be the car that hits it.
            float impactY = roadY + carImpact;
            while (carY - impactY > 0.01f)   // a small margin: floats are never compared for "exactly there"
            {
                HoldHope(dreamHope);
                LookAtCrash();
                carY = Mathf.MoveTowards(carY, impactY, 14f * Time.deltaTime);
                car.Drive(new Vector2(carX, carY), 0f);
                yield return null;
            }

            // c) Impact. The bike falls on its side and slides with sparks; Ece is thrown onto the road.
            car.Damage();
            Say(crash, 1f);
            Say(scrape, 0.8f);
            CameraShake.Add(1.2f);
            StartCoroutine(FadeFlash(Color.white, 0.55f, 0f, 0.35f));
            skidMarks.transform.position = new Vector3(crashX - 1.5f, roadY - 0.95f, 0f);
            skidMarks.enabled = true;
            ece.transform.SetParent(transform, true);
            StartCoroutine(Throw(ece.transform, new Vector3(Mathf.Min(crashX + 4.5f, roadEndX), roadY - 0.3f, 0f)));
            rider.transform.SetParent(transform, true);   // he is thrown too, not as far
            StartCoroutine(Throw(rider.transform, new Vector3(Mathf.Min(crashX + 2.2f, roadEndX - 1.5f), roadY + 0.55f, 0f), false));
            sparks.Play();

            Transform bike = motorbike.transform;
            Vector3 slideFrom = bike.position;
            var slideTo = new Vector3(Mathf.Min(crashX + 3f, roadEndX - 1f), roadY - 0.45f, 0f);
            Vector3 standing = bike.localScale;
            var fallen = new Vector3(standing.x, standing.y * 0.55f, standing.z); // flat on the ground
            ParticleSystem.EmissionModule emission = sparks.emission;
            float sparkRate = emission.rateOverTime.constant;
            float baseHeadlight = headlight.intensity;
            const float slide = 1.5f;
            for (float t = 0f; t < slide; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                LookAtCrash();
                float k = t / slide, eased = 1f - (1f - k) * (1f - k); // slows down
                bike.position = Vector3.Lerp(slideFrom, slideTo, eased);
                bike.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -150f, eased)); // spinning as it slides
                bike.localScale = Vector3.Lerp(standing, fallen, Mathf.Clamp01(k * 5f));
                emission.rateOverTime = sparkRate * (1f - k);
                car.Drive(new Vector2(carX, roadY + Mathf.Lerp(carImpact, carStop, eased)), 14f * eased); // locked wheels: it slides on and turns
                bool on = Random.value > 0.25f;
                headlight.intensity = on ? baseHeadlight : baseHeadlight * 0.2f;
                headlightGlow.enabled = on;
                yield return null;
            }
            sparks.Stop();

            // d) Only the rain. The fallen engine sputters out, the headlight dims.
            yield return Hold(0.5f);
            Say(engineDies, 0.8f);
            for (float t = 0f; t < 1.2f; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                LookAtCrash();
                bool on = Random.value > 0.2f + 0.5f * (t / 1.2f);
                headlight.intensity = (on ? 1f : 0.2f) * baseHeadlight * Mathf.Lerp(1f, 0.35f, t / 1.2f);
                headlightGlow.enabled = on;
                yield return null;
            }
            headlight.intensity = baseHeadlight * 0.35f;
            headlightGlow.enabled = true;
            yield return Hold(0.8f);
        }

        /// <summary>Someone flies off in an arc, turning, lands (with a thud) and slides a little.</summary>
        IEnumerator Throw(Transform body, Vector3 to, bool thudSound = true)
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
            if (thudSound) { Say(thud, 0.7f); CameraShake.Add(0.3f); }
            Vector3 landed = to;
            for (float t = 0f; t < 0.3f; t += Time.deltaTime)
            {
                body.position = Vector3.Lerp(landed, landed + Vector3.right * 0.4f, t / 0.3f);
                yield return null;
            }
        }

        /// <summary>
        /// The camera and the circle of view move to between Alihan and the crossroads, and the circle widens,
        /// so the whole crash is on screen and out of the darkness.
        /// </summary>
        void LookAtCrash()
        {
            float middle = Mathf.Clamp((crashX + 2f - player.transform.position.x) * 0.5f, 0f, 7f);
            SetFocus(new Vector2(middle, 0f), Mathf.MoveTowards(vision.ExtraRadius, 3f, Time.deltaTime * 3f));
        }

        void SetFocus(Vector2 offset, float extraRadius)
        {
            cameraFollow.FocusOffset = offset;
            vision.CenterOffset = offset;
            vision.ExtraRadius = extraRadius;
        }

        // ------------------------------------------------------------------ 3. collapse

        IEnumerator Collapse()
        {
            Current = Phase.Collapse;

            // e) "ECE!" She does not move... then she gets up, as a shadow, with the voice from his head.
            AlihanSays(dreamLines[3], 2f);
            yield return Hold(0.8f);
            ece.sprite = eceShadow;
            shadowEyes.enabled = true;
            Voice(shadowWords, shadowVoice, 1f, 0f);
            Quaternion lying = ece.transform.rotation;
            Color riderColor = rider.color;
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                LookAtCrash();
                ece.transform.rotation = Quaternion.Slerp(lying, Quaternion.identity, Mathf.SmoothStep(0f, 1f, t / 0.9f));
                riderColor.a = 1f - t / 2.4f;        // the Alihan of that night fades: only this one is left
                rider.color = riderColor;
                yield return null;
            }
            rider.gameObject.SetActive(false);

            // f) The guilt. The shadows come, and the voices pile up from every side, faster and louder.
            SpawnShadows();
            float total = guiltSeconds + collapseSeconds, nextVoice = 0.2f;
            int line = 0;
            bool denied = false;
            for (float t = 0f; t < guiltSeconds; t += Time.deltaTime)
            {
                Darken(t, t / total);
                GuiltVoices(t, t / total, ref nextVoice, ref line);
                if (!denied && t > 2.2f) { denied = true; AlihanSays(denial, 2.4f); }
                yield return null;
            }

            // g) The rising sting, every voice at once, and the fallen bike's headlight flares up until
            //    everything is white.
            Say(sting, 1f);
            headlightGlow.transform.SetParent(transform, true);   // a round glow, not a squashed one
            headlightGlow.transform.rotation = Quaternion.identity;
            Color glowColor = headlightGlow.color;
            float glowSize = headlightGlow.transform.lossyScale.x, lightRadius = headlight.pointLightOuterRadius;
            float shake = 0f;
            for (float t = 0f; t < collapseSeconds; t += Time.deltaTime)
            {
                float time = guiltSeconds + t, k = t / collapseSeconds;
                Darken(time, time / total);
                GuiltVoices(time, time / total, ref nextVoice, ref line);

                // The headlight: dim at first, then it swells over the last part.
                float flare = Mathf.Pow(Mathf.InverseLerp(0.55f, 1f, k), 2f);
                headlightGlow.transform.localScale = Vector3.one * Mathf.Lerp(glowSize, 40f, flare);
                glowColor.a = Mathf.Lerp(0.6f, 1f, flare);
                headlightGlow.color = glowColor;
                headlight.intensity = Mathf.Lerp(0.5f, 8f, flare);
                headlight.pointLightOuterRadius = Mathf.Lerp(lightRadius, 16f, flare);

                // Shake that grows towards the end.
                shake += Time.deltaTime;
                if (shake > 0.1f)
                {
                    shake = 0f;
                    CameraShake.Add(0.06f + 0.3f * k * k);
                }
                yield return null;
            }
        }

        /// <summary>
        /// The dark closes in (k: 0 -> 1 over the guilt and the sting): hope falls, so the circle of view
        /// shrinks and the heartbeat rises; the light goes; the shadows keep their place around Alihan and
        /// only close the distance (no escape); the rain steps back.
        /// </summary>
        void Darken(float time, float k)
        {
            HoldHope(Mathf.Lerp(dreamHope, 2f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k * 1.3f))));
            globalLight.intensity = Mathf.Lerp(dreamLightIntensity, 0.05f, k);
            car.SetLights(1f - Mathf.Clamp01(k * 2f));   // the car sinks into the dark: only the guilt is left
            SetFocus(Vector2.Lerp(cameraFollow.FocusOffset, Vector2.zero, Time.deltaTime * 2f), Mathf.Lerp(3f, 0f, k * 3f));

            Vector2 me = player.transform.position;
            float closing = Mathf.Pow(1f - k, 1.3f);
            foreach (Shadow s in shadows)
            {
                Vector2 wobble = new Vector2(Mathf.Sin(time * 2.3f + s.Wobble), Mathf.Cos(time * 1.9f + s.Wobble)) * 0.25f;
                s.Body.position = me + s.Offset * closing + wobble;
                s.Sprite.sprite = shadowFrames[(int)(time * 8f + s.Wobble) % shadowFrames.Length];
            }
            rainSound.volume = Mathf.Lerp(0.35f, 0.1f, k) * AudioManager.SfxVolume;
        }

        /// <summary>
        /// The guilt speaks: the next line, from a random side, a little louder each time, with less and less
        /// time between them (1.3 s at first, 0.25 s at the end, when they overlap into a chorus).
        /// </summary>
        void GuiltVoices(float time, float k, ref float nextVoice, ref int line)
        {
            if (time < nextVoice || guiltLines.Length == 0) return;
            int i = line % guiltLines.Length;
            float pan = Random.Range(0.3f, 0.9f) * (line % 2 == 0 ? -1f : 1f);
            whispers.Say(guiltLines[i], guiltClips[i], Mathf.Lerp(0.55f, 1f, k), pan, chorus: true); // they talk over each other on purpose
            line++;
            nextVoice = time + Mathf.Lerp(1.3f, 0.25f, k);
        }

        void SpawnShadows()
        {
            for (int i = 0; i < shadowCount; i++)
            {
                float angle = (i / (float)shadowCount + Random.Range(-0.03f, 0.03f)) * Mathf.PI * 2f;
                var body = new GameObject("Nightmare Shadow " + i);
                body.transform.SetParent(transform, false);
                body.transform.localScale = Vector3.one * Random.Range(1f, 1.5f);
                var sprite = body.AddComponent<SpriteRenderer>();
                sprite.sharedMaterial = litMaterial;
                sprite.sprite = shadowFrames[i % shadowFrames.Length];

                // The eyes are drawn above the darkness: you see them long before the bodies.
                var eyes = new GameObject("Eyes").AddComponent<SpriteRenderer>();
                eyes.transform.SetParent(body.transform, false);
                eyes.sprite = eyesSprite;
                eyes.sharedMaterial = unlitMaterial;
                eyes.sortingLayerID = eyesLayer;
                eyes.sortingOrder = 1001;

                shadows.Add(new Shadow
                {
                    Body = body.transform,
                    Sprite = sprite,
                    Offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(6.5f, 8.5f),
                    Wobble = Random.Range(0f, 10f),
                });
            }
        }

        // ------------------------------------------------------------------ 3. wake

        IEnumerator Wake(Vector2 bedside, float startHope, Color normalLight, float normalIntensity)
        {
            Current = Phase.Wake;

            // Hard cut: the headlight becomes a white screen, the dream is gone.
            SetFlash(Color.white, 1f);
            input.SetGameplayEnabled(false);
            foreach (Shadow s in shadows) Destroy(s.Body.gameObject);
            shadows.Clear();
            motorbike.gameObject.SetActive(false);
            ece.gameObject.SetActive(false);
            rider.gameObject.SetActive(false);
            headlightGlow.gameObject.SetActive(false);
            skidMarks.enabled = false;
            car.Hide();
            SetFocus(Vector2.zero, 0f);
            player.ExternalSpeedMultiplier = 1f;
            alihanBubble.Hide();
            eceBubble.Hide();
            rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            rainSound.Stop();

            player.Teleport(bedside);
            cameraFollow.SnapToTarget();
            playerSprite.enabled = false;  // he is still lying under the blanket
            bed.sprite = bedSleeping;
            globalLight.color = normalLight;
            globalLight.intensity = normalIntensity;
            hope.Restore(startHope, 0f);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMusicDuck(1f);
                AudioManager.Instance.ChangeMusic(levelMusic);
            }
            whispers.Silenced = false;
            Say(wakeGasp, 1f);
            CameraShake.Add(0.9f);

            // The white clears and we see him still lying under the blanket...
            yield return new WaitForSeconds(0.15f);
            StartCoroutine(FadeFlash(Color.white, 1f, 0f, 0.9f));
            yield return new WaitForSeconds(1.15f);

            // ...then he jumps out of bed.
            bed.sprite = bedEmpty;
            playerSprite.enabled = true;
            CameraShake.Add(0.5f);
            StartCoroutine(Hop());
            yield return new WaitForSeconds(0.6f);

            story.ShowStory(wakeLine);
            foreach (GameObject part in hiddenHud) part.SetActive(true);
            wave.enabled = true;
            yield return new WaitForSeconds(2.6f);

            input.SetGameplayEnabled(true);
            input.AbilitiesEnabled = true;
            Current = Phase.Done;
            chapterPages.enabled = true; // its Start opens the chapter pages (the game freezes)
            yield return null;
            while (GameStateManager.Instance != null && !GameStateManager.Instance.IsPlaying) yield return null;
            levelIntro.enabled = true;   // "Bacağım yine sızlıyor..."
        }

        IEnumerator Hop()
        {
            Transform t = playerSprite.transform;
            Vector3 rest = t.localPosition;
            for (float time = 0f; time < 0.3f; time += Time.deltaTime)
            {
                float k = time / 0.3f;
                t.localPosition = rest + Vector3.up * (4f * k * (1f - k) * 0.35f);
                yield return null;
            }
            t.localPosition = rest;
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>The dream decides how hopeful Alihan is, not the normal drain.</summary>
        void HoldHope(float value) => hope.Restore(value, 0f);

        static void Say(AudioClip clip, float volume)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(clip, volume, 0f);
        }

        /// <summary>Alihan says something: a speech bubble over his head.</summary>
        void AlihanSays(string words, float seconds) => alihanBubble.Show(player.transform, words, seconds, 0.95f);

        /// <summary>Ece says something: only a speech bubble over her head (no voice, it is a memory).</summary>
        void EceSays(string words, float seconds) => eceBubble.Show(ece.transform, words, seconds, 1.1f);

        /// <summary>A voice in his head: played from the given side, with its words on screen as a whisper.</summary>
        void Voice(string words, AudioClip clip, float volume, float pan) => whispers.Say(words, clip, volume, pan);

        /// <summary>Waits, while the dream keeps hope where it is.</summary>
        IEnumerator Hold(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                yield return null;
            }
        }

        void SetFlash(Color color, float alpha)
        {
            color.a = alpha;
            screenFlash.color = color;
        }

        /// <summary>Game time, so the pause menu also pauses the fade.</summary>
        IEnumerator FadeFlash(Color color, float from, float to, float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                SetFlash(color, Mathf.Lerp(from, to, t / seconds));
                yield return null;
            }
            SetFlash(color, to);
        }
    }
}
