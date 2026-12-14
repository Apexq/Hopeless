using System.Collections;
using System.Collections.Generic;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Hopeless.World
{
    /// <summary>
    /// The opening of the game: a short, playable nightmare, then Alihan wakes up in his bed.
    ///
    ///  1. Dream    - a red, endless hallway. The grandfather waits at the end with his lantern and says
    ///                "Korkma Alihan. Sabah olacak." Walk to him: he keeps sliding away.
    ///  2. Collapse - when you reach him, the lantern goes out and he turns into a shadow ("Sabah olmayacak.").
    ///                Hope is pulled down, so the existing systems react on their own: the circle of view
    ///                closes, the whispers and the heartbeat get loud. Glowing eyes close in from every side.
    ///  3. Wake     - a white flash, silence, a gasp. He is in his bed, the screen shakes, he jumps up.
    ///                Then the chapter pages open and the normal level starts.
    ///
    /// The hallway is a walled-off part of the level map, so no separate scene is needed.
    /// "Bölümü yeniden başlat" skips all of this, like it skips the chapter pages.
    /// </summary>
    public class NightmarePrologue : MonoBehaviour
    {
        public enum Phase { Waiting, Dream, Collapse, Wake, Done }

        [Header("Scene")]
        [SerializeField] PlayerMotor player;
        [SerializeField] HopeSystem hope;
        [SerializeField] PlayerInputReader input;
        [SerializeField] SpriteRenderer playerSprite;
        [SerializeField] CameraFollow2D cameraFollow;
        [SerializeField] Light2D globalLight;
        [SerializeField] DespairWave wave;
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
        [SerializeField] Transform dreamStart;
        [SerializeField] SpriteRenderer grandpa;
        [SerializeField] Sprite grandpaShadow;
        [SerializeField] Light2D lantern;
        [Tooltip("Lantern glow drawn above the darkness, so it can be seen from far away.")]
        [SerializeField] SpriteRenderer lanternGlow;
        [SerializeField] SpriteRenderer grandpaEyes;
        [Tooltip("The grandfather never goes past this x (the end of the hallway).")]
        [SerializeField] float hallwayEndX;
        [Tooltip("He slides away so he always stays this far in front of you.")]
        [SerializeField] float grandpaLead = 5f;
        [SerializeField] float grandpaSpeed = 3.8f;
        [Tooltip("If the player never reaches him, the light goes out anyway after this many seconds.")]
        [SerializeField] float dreamTimeout = 28f;
        [Tooltip("Hope is held here during the dream (big enough circle to see him).")]
        [SerializeField] float dreamHope = 72f;
        [SerializeField] Color dreamLightColor = new Color(0.65f, 0.16f, 0.2f);
        [SerializeField] float dreamLightIntensity = 0.32f;

        [Header("Collapse")]
        [Tooltip("Same length as the sting sound, which ends exactly at the white flash.")]
        [SerializeField] float collapseSeconds = 5f;
        [SerializeField] int shadowCount = 10;
        [SerializeField] Sprite[] shadowFrames;
        [SerializeField] Sprite shadowEyes;
        [SerializeField] Material litMaterial;
        [SerializeField] Material unlitMaterial;

        [Header("Waking up")]
        [SerializeField] SpriteRenderer bed;
        [SerializeField] Sprite bedSleeping;
        [SerializeField] Sprite bedEmpty;

        [Header("Texts")]
        [Tooltip("[0] at the start, [1] when he slips away, [2] when his light goes out.")]
        [SerializeField] string[] dreamLines;
        [SerializeField] string wakeLine;

        [Header("Sounds")]
        [SerializeField] AudioClip dreamMusic;
        [SerializeField] AudioClip levelMusic;
        [SerializeField] AudioClip grandpaVoice;
        [SerializeField] AudioClip shadowVoice;
        [SerializeField] AudioClip lanternOut;
        [SerializeField] AudioClip sting;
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
            yield return Collapse();
            yield return Wake(bedside, startHope, normalLight, normalIntensity);
        }

        // ------------------------------------------------------------------ 1. dream

        IEnumerator Dream()
        {
            Current = Phase.Dream;
            foreach (GameObject part in hiddenHud) part.SetActive(false);
            player.Teleport(dreamStart.position);
            cameraFollow.SnapToTarget();
            globalLight.color = dreamLightColor;
            globalLight.intensity = dreamLightIntensity;
            if (AudioManager.Instance != null) AudioManager.Instance.ChangeMusic(dreamMusic);
            StartCoroutine(FadeFlash(Color.black, 1f, 0f, 1.8f));

            float baseLantern = lantern.intensity;
            bool spoke = false, called = false, slipped = false;
            for (float t = 0f; ; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                Vector2 me = player.transform.position;
                Vector3 him = grandpa.transform.position;

                if (!called && t > 1.2f) { called = true; story.ShowStory(dreamLines[0]); }
                if (!spoke && (t > 3f || Vector2.Distance(me, him) < 7f))
                {
                    spoke = true;
                    Say(grandpaVoice, 0.9f);
                }

                // Dream logic: the closer you get, the further he is.
                float target = Mathf.Min(Mathf.Max(him.x, me.x + grandpaLead), hallwayEndX);
                if (!slipped && target > him.x + 0.05f)
                {
                    slipped = true;
                    story.ShowStory(dreamLines[1]);
                }
                him.x = Mathf.MoveTowards(him.x, target, grandpaSpeed * Time.deltaTime);
                grandpa.transform.position = him;
                lantern.intensity = baseLantern * (0.85f + 0.15f * Mathf.PerlinNoise(t * 3f, 0f));

                bool reached = him.x >= hallwayEndX - 0.05f && Vector2.Distance(me, him) < 2.4f;
                if (reached || t > dreamTimeout) yield break;
                yield return null;
            }
        }

        // ------------------------------------------------------------------ 2. collapse

        IEnumerator Collapse()
        {
            Current = Phase.Collapse;
            story.ShowStory(dreamLines[2]);
            Say(lanternOut, 1f);

            // The lantern dies with a flicker.
            float baseLantern = lantern.intensity;
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                HoldHope(dreamHope);
                bool on = Random.value > 0.45f;
                lantern.intensity = on ? baseLantern : baseLantern * 0.1f;
                lanternGlow.enabled = on;
                yield return null;
            }
            lantern.enabled = false;
            lanternGlow.enabled = false;
            grandpa.sprite = grandpaShadow;
            grandpaEyes.enabled = true;
            Say(shadowVoice, 1f);
            Say(sting, 1f);
            SpawnShadows();

            Vector3 grandpaFrom = grandpa.transform.position;
            float shake = 0f;
            for (float t = 0f; t < collapseSeconds; t += Time.deltaTime)
            {
                float k = t / collapseSeconds;
                // Hope falls -> the circle closes, whispers and heartbeat rise (their own systems do that).
                HoldHope(Mathf.Lerp(dreamHope, 2f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k * 1.4f))));
                globalLight.intensity = Mathf.Lerp(dreamLightIntensity, 0.05f, k);

                // The shadows keep their place around the player and only close the distance: no escape.
                Vector2 me = player.transform.position;
                float closing = Mathf.Pow(1f - k, 1.3f);
                foreach (Shadow s in shadows)
                {
                    Vector2 wobble = new Vector2(Mathf.Sin(t * 2.3f + s.Wobble), Mathf.Cos(t * 1.9f + s.Wobble)) * 0.25f;
                    s.Body.position = me + s.Offset * closing + wobble;
                    s.Sprite.sprite = shadowFrames[(int)(t * 8f + s.Wobble) % shadowFrames.Length];
                }
                grandpa.transform.position = Vector3.Lerp(grandpaFrom, me + new Vector2(0.6f, 0.2f), k * k);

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
                eyes.sprite = shadowEyes;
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

            // Hard cut: white screen, the dream is gone.
            SetFlash(Color.white, 1f);
            input.SetGameplayEnabled(false);
            foreach (Shadow s in shadows) Destroy(s.Body.gameObject);
            shadows.Clear();
            grandpa.gameObject.SetActive(false);

            player.Teleport(bedside);
            cameraFollow.SnapToTarget();
            playerSprite.enabled = false;  // he is still lying under the blanket
            bed.sprite = bedSleeping;
            globalLight.color = normalLight;
            globalLight.intensity = normalIntensity;
            hope.Restore(startHope, 0f);
            if (AudioManager.Instance != null) AudioManager.Instance.ChangeMusic(levelMusic);
            Say(wakeGasp, 1f);
            CameraShake.Add(0.9f);

            // The white clears and we see him still lying under the blanket...
            yield return new WaitForSeconds(0.15f);
            StartCoroutine(FadeFlash(Color.white, 1f, 0f, 0.9f));
            yield return new WaitForSeconds(1.15f);

            // He jumps out of bed.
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
            Current = Phase.Done;
            chapterPages.enabled = true; // its Start opens the chapter pages (the game freezes)
            yield return null;
            while (GameStateManager.Instance != null && !GameStateManager.Instance.IsPlaying) yield return null;
            levelIntro.enabled = true;   // "Kalbim hâlâ küt küt atıyor..."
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
