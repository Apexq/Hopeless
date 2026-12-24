using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// Everything you see and hear of a despair wave. DespairWave decides when; this only shows it.
    ///   Warning: a wall of black smoke rolls in from one side with eyes in it, a howl rises, the music sinks,
    ///            the ground shakes, a voice says "Kaçamazsın."
    ///   Active:  the wall breaks over Alihan: a screaming face, a boom, smoke everywhere except a small circle
    ///            around him, eyes staring in from its edge. Lamp light pushes the smoke back.
    ///   Calm:    the smoke thins out.
    /// Sits on a quad that follows the camera (DespairWave.shader draws the smoke).
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public class DespairWaveView : MonoBehaviour
    {
        static readonly int CenterId = Shader.PropertyToID("_Center");
        static readonly int SourceId = Shader.PropertyToID("_Source");
        static readonly int FrontId = Shader.PropertyToID("_Front");
        static readonly int HoleId = Shader.PropertyToID("_Hole");
        static readonly int AmountId = Shader.PropertyToID("_Amount");

        [SerializeField] DespairWave wave;
        [SerializeField] Transform player;
        [SerializeField] Camera targetCamera;

        [Header("In the smoke")]
        [SerializeField] SpriteRenderer face;
        [SerializeField] SpriteRenderer[] eyes;

        [Header("Shape (world units)")]
        [Tooltip("Where the front starts: just outside the screen.")]
        [SerializeField] float farFront = 14f;
        [Tooltip("Where it is at the end of the warning.")]
        [SerializeField] float nearFront = 4f;
        [SerializeField] float darkHole = 3.1f;
        [SerializeField] float shelteredHole = 4.8f;

        [Header("Sound")]
        [SerializeField] AudioSource stinger;
        [Tooltip("A howling loop; its volume follows the wave.")]
        [SerializeField] AudioSource roar;
        [SerializeField] AudioClip riseClip;
        [SerializeField] AudioClip hitClip;
        [SerializeField] DespairWhispers whispers;
        [SerializeField] string[] voiceLines;
        [SerializeField] AudioClip[] voiceClips;

        MeshRenderer quad;
        Material material;
        Vector2 source = Vector2.right;
        float amount, hole, front, shakeTimer, breaking;
        int nextLine;
        bool spoken;
        Vector3[] eyeSeeds;   // x: sideways, y: depth in the smoke, z: blink phase

        void Awake()
        {
            quad = GetComponent<MeshRenderer>();
            material = quad.material;   // a runtime copy, the asset stays clean
            eyeSeeds = new Vector3[eyes.Length];
            Show(false);
        }

        void OnDestroy() => Destroy(material);
        void OnEnable() => wave.OnPhaseChanged += HandlePhase;
        void OnDisable() => wave.OnPhaseChanged -= HandlePhase;

        void HandlePhase(WavePhase phase)
        {
            AudioManager audio = AudioManager.Instance;
            switch (phase)
            {
                case WavePhase.Warning:
                    // From the left or the right, a little tilted, so no two waves look the same.
                    float tilt = Random.Range(-25f, 25f) * Mathf.Deg2Rad;
                    source = new Vector2(Mathf.Cos(tilt) * (Random.value < 0.5f ? -1f : 1f), Mathf.Sin(tilt));
                    for (int i = 0; i < eyes.Length; i++)
                    {
                        eyeSeeds[i] = new Vector3(Mathf.Lerp(-7f, 7f, (i + Random.value) / eyes.Length), Random.Range(0.8f, 5f), Random.value * 10f);
                        eyes[i].transform.localScale = Vector3.one * Random.Range(1f, 2.2f);
                    }
                    hole = darkHole;
                    amount = 1f;
                    spoken = false;
                    Show(true);
                    PlayStinger(riseClip);
                    if (audio != null) audio.SetMusicDuck(0.3f);
                    break;

                case WavePhase.Active:
                    breaking = 0f;
                    PlayStinger(hitClip);
                    CameraShake.Add(0.9f);
                    if (audio != null) audio.SetMusicDuck(0.12f);
                    break;

                default:
                    if (audio != null) audio.SetMusicDuck(1f);
                    break;
            }
        }

        void PlayStinger(AudioClip clip)
        {
            stinger.clip = clip;
            stinger.volume = AudioManager.SfxVolume;
            stinger.Play();
        }

        void LateUpdate()
        {
            if (!quad.enabled) return;
            float dt = Time.unscaledDeltaTime;   // it also has to clear away behind the "Biraz dinlen" screen
            if (Time.timeScale > 0f) stinger.UnPause(); else stinger.Pause();   // the pause menu holds the howl too
            bool sheltered = wave.IsSheltered;
            float progress = wave.PhaseProgress;

            switch (wave.Phase)
            {
                case WavePhase.Warning:
                    front = Mathf.Lerp(farFront, nearFront, progress);
                    Rumble(0.05f + 0.13f * progress);
                    if (!spoken && progress > 0.3f) Speak();
                    break;
                case WavePhase.Active:
                    breaking += Time.deltaTime;
                    front = nearFront - 32f * breaking;          // the wall breaks and is past him in under a second
                    Rumble(sheltered ? 0.12f : 0.18f);
                    break;
                default:
                    amount -= dt / 1.3f;
                    if (amount <= 0f) { Show(false); return; }
                    break;
            }

            hole = Mathf.MoveTowards(hole, sheltered ? shelteredHole : darkHole, 4f * dt);
            float loud = wave.Phase == WavePhase.Warning ? 0.15f + 0.45f * progress : wave.Phase == WavePhase.Active ? (sheltered ? 0.4f : 0.8f) : 0f;
            roar.volume = Mathf.MoveTowards(roar.volume, Time.timeScale > 0f ? loud * AudioManager.SfxVolume : 0f, 1.5f * dt);

            // Much bigger than the view, like the circle of view.
            float size = targetCamera.orthographicSize * 2f * Mathf.Max(3f, targetCamera.aspect * 1.5f);
            Vector3 cam = targetCamera.transform.position;
            transform.position = new Vector3(cam.x, cam.y, 0f);
            transform.localScale = new Vector3(size, size, 1f);
            material.SetVector(CenterId, player.position);
            material.SetVector(SourceId, source);
            material.SetFloat(FrontId, front);
            material.SetFloat(HoleId, hole + 0.15f * Mathf.Sin(Time.time * 5f));
            material.SetFloat(AmountId, Mathf.Clamp01(amount));

            PlaceEyes();
            PlaceFace(progress);
        }

        /// <summary>In the wall while it comes; then in a ring around Alihan, looking in.</summary>
        void PlaceEyes()
        {
            Vector2 me = player.position, side = Vector2.Perpendicular(source);
            float around = wave.Phase == WavePhase.Warning ? 0f : Mathf.SmoothStep(0f, 1f, breaking / 0.8f);
            for (int i = 0; i < eyes.Length; i++)
            {
                Vector3 seed = eyeSeeds[i];
                Vector2 inWall = me + source * (Mathf.Max(front, nearFront) + 1.2f + seed.y) + side * (seed.x + 0.3f * Mathf.Sin(Time.time * 1.7f + seed.z));
                float angle = (i / (float)eyes.Length) * Mathf.PI * 2f + Time.time * 0.12f;
                Vector2 inRing = me + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (hole * 1.35f + 0.5f + seed.y * 0.35f);
                eyes[i].transform.position = Vector2.Lerp(inWall, inRing, around);
                bool blink = Mathf.Repeat(Time.time + seed.z, 3.1f) < 0.12f;
                eyes[i].color = new Color(1f, 0.25f, 0.25f, blink ? 0f : Mathf.Clamp01(amount));
            }
        }

        /// <summary>A face half seen in the smoke at the end of the warning; when the wave breaks it lunges at him.</summary>
        void PlaceFace(float progress)
        {
            Color c = face.color;
            if (wave.Phase == WavePhase.Warning)
            {
                float k = Mathf.InverseLerp(0.45f, 1f, progress);
                c.a = 0.75f * k;
                face.transform.position = (Vector2)player.position + source * (front + 2.6f);
                face.transform.localScale = Vector3.one * Mathf.Lerp(1f, 1.5f, k);
            }
            else
            {
                float k = Mathf.Clamp01(breaking / 0.75f);
                c.a = wave.Phase == WavePhase.Active ? 1f - k * k : 0f;
                face.transform.position = (Vector2)player.position + source * Mathf.Lerp(nearFront + 2.6f, 0f, k);
                face.transform.localScale = Vector3.one * Mathf.Lerp(1.5f, 3.6f, k);
            }
            face.color = c;
        }

        void Speak()
        {
            spoken = true;
            if (whispers == null || voiceLines.Length == 0) return;
            int i = nextLine++ % voiceLines.Length;
            whispers.Say(voiceLines[i], voiceClips[i], 1f, source.x * 0.8f);   // from the side the wave comes from
        }

        /// <summary>Keeps the ground trembling (the shake fades by itself, so it is fed a little all the time).</summary>
        void Rumble(float strength)
        {
            shakeTimer -= Time.deltaTime;
            if (shakeTimer > 0f || Time.timeScale <= 0f) return;
            shakeTimer = 0.12f;
            CameraShake.Add(strength);
        }

        void Show(bool visible)
        {
            quad.enabled = face.enabled = visible;
            foreach (SpriteRenderer e in eyes) e.enabled = visible;
            if (visible) { roar.volume = 0f; roar.Play(); }
            else { roar.Stop(); stinger.Stop(); }
        }
    }
}
