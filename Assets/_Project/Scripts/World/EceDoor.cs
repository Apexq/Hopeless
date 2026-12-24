using System.Collections;
using Hopeless.AI;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Player;
using Hopeless.UI;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.World
{
    /// <summary>
    /// The end of the game: Ece's front door. You do not walk through it, you knock.
    ///  Near the door the camera leans towards it; a golden frame and a knocking hand show what to do.
    ///  1st knock: TAK TAK TAK. "Ece... benim. Alihan." Silence. The lying voice: "Kimse açmayacak."
    ///             "Gördün mü? Dön artık." Alihan: "Hayır. Bir daha çalacağım."
    ///  2nd knock: the light in her room upstairs goes out (did she leave?), steps come down inside, the porch lamp
    ///             comes on, the lock clicks, the door opens: Ece. The whispers stop and the shadows dissolve.
    ///             Then the last pages of the story.
    /// It is a scene, not a fight: from the first knock the shadows only stand and watch and no wave comes.
    /// The door only takes a knock once every memory of the level is collected (Alihan needs them to dare).
    /// </summary>
    public class EceDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] CollectionTracker tracker;
        [SerializeField] int requiredMemories = 3;
        [SerializeField] GameStateManager gameState;
        [SerializeField] DespairWhispers whispers;
        [SerializeField] DespairWave wave;

        [Header("Alihan")]
        [SerializeField] PlayerInputReader input;
        [SerializeField] PlayerMotor motor;
        [SerializeField] HopeSystem hope;
        [SerializeField] SpeechBubble alihanBubble;
        [SerializeField] SpeechBubble eceBubble;

        [Header("The camera")]
        [SerializeField] CameraFollow2D follow;
        [SerializeField] Camera sceneCamera;
        [Tooltip("The camera leans towards the door from this far away.")]
        [SerializeField] float noticeDistance = 6f;
        [SerializeField] float sceneZoom = 4.6f;

        [Header("The house")]
        [SerializeField] DoorKnockView view;
        [SerializeField] SpriteRenderer house;
        [SerializeField] Sprite openSprite;
        [Tooltip("The same house with her window dark.")]
        [SerializeField] Sprite darkSprite;
        [Tooltip("Ece's room upstairs: on at first, goes out after the second knock.")]
        [SerializeField] Light2D roomLight;
        [SerializeField] SpriteRenderer roomGlow;
        [SerializeField] Light2D porchLight;
        [Tooltip("The warm light that falls out of the open door.")]
        [SerializeField] Light2D doorwayLight;

        [Header("Sounds")]
        [SerializeField] AudioClip knock;
        [Tooltip("When the thumps are in the knock sound, in seconds.")]
        [SerializeField] float[] knockTimes = { 0f, 0.45f, 0.9f };
        [SerializeField] AudioClip stepsInside;
        [SerializeField] AudioClip unlock;
        [SerializeField] AudioClip doorOpens;

        [Header("The lying voice, while nobody answers")]
        [SerializeField] string[] lies;
        [SerializeField] AudioClip[] lieClips;

        int knocks;
        bool busy, opened, leaning;
        float normalZoom;

        int Have => tracker != null ? tracker.Memories : 0;
        bool Ready => Have >= requiredMemories;

        public bool CanInteract => !busy && !opened;
        public bool IsKeyMoment => true;
        public string Prompt => !Ready ? $"ÖNCE ANILARINI TOPLA ({Have}/{requiredMemories})"
                              : knocks == 0 ? "KAPIYI ÇAL"
                              : "BİR DAHA ÇAL";

        void Awake() => normalZoom = sceneCamera.orthographicSize;

        void Update()
        {
            view.Inviting = Ready && CanInteract;
            LeanCamera();
        }

        /// <summary>Near the door the camera moves up to show the house; during the scene it also comes closer.</summary>
        void LeanCamera()
        {
            Vector2 toDoor = transform.position - motor.transform.position;
            bool lean = busy || opened || toDoor.magnitude < noticeDistance;
            float zoom = busy || opened ? sceneZoom : normalZoom;
            sceneCamera.orthographicSize = Mathf.Lerp(sceneCamera.orthographicSize, zoom, 2.5f * Time.deltaTime);
            if (!lean && !leaning) return;   // far away: the offset is not ours to touch
            leaning = lean;
            follow.FocusOffset = lean ? toDoor * 0.6f + Vector2.up * 1.2f : Vector2.zero;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;
            if (!Ready)
            {
                Say(alihanBubble, motor.transform, "Elim kapıya gitmiyor... Anılarım eksik.", 2.5f);
                return;
            }
            StartCoroutine(knocks == 0 ? FirstKnock() : SecondKnock());
        }

        IEnumerator FirstKnock()
        {
            yield return StepUpAndKnock();
            Say(alihanBubble, motor.transform, "Ece... benim. Alihan.", 2f);
            yield return new WaitForSeconds(2.6f);           // nothing. nobody.
            Lie(0);
            yield return new WaitForSeconds(2.2f);
            Lie(1);
            yield return new WaitForSeconds(1.8f);
            Say(alihanBubble, motor.transform, "Hayır. Bir daha çalacağım.", 1.7f);
            yield return new WaitForSeconds(1.8f);
            knocks = 1;
            busy = false;
            input.SetGameplayEnabled(true);
        }

        IEnumerator SecondKnock()
        {
            yield return StepUpAndKnock();
            knocks = 2;
            yield return new WaitForSeconds(1.2f);

            // Her room goes dark... is she gone? Then steps, coming down the stairs.
            roomLight.enabled = false;
            roomGlow.enabled = false;
            house.sprite = darkSprite;
            Say(alihanBubble, motor.transform, "Işık söndü...", 1.6f);
            yield return new WaitForSeconds(1.4f);
            Play(stepsInside, 0.9f);
            yield return ShowSteps(stepsInside.length * 0.9f);

            // The porch lamp, the lock, the door.
            yield return Fade(porchLight, 0f, 0.7f, 0.4f);
            Play(unlock, 0.9f);
            view.Word(new Vector3(0.9f, 0.6f, 0f), "KLİK", 1.2f, 0.9f);
            yield return new WaitForSeconds(0.8f);
            Play(doorOpens, 1f);
            opened = true;
            view.Open();
            house.sprite = openSprite;
            whispers.Silenced = true;                           // and the voices are quiet
            // The lie is over: every shadow on the street dissolves.
            foreach (var enemy in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)) enemy.gameObject.SetActive(false);
            yield return Fade(doorwayLight, 0f, 0.8f, 0.8f);
            Say(eceBubble, view.transform, "Alihan?!  Geldin...", 2.6f);
            yield return new WaitForSeconds(2.8f);

            input.SetGameplayEnabled(true);
            gameState.CompleteLevel();                          // the last pages, then the morning
        }

        /// <summary>Alihan walks up to the door, turns to it and knocks three times.</summary>
        IEnumerator StepUpAndKnock()
        {
            busy = true;
            input.SetGameplayEnabled(false);
            wave.StopForStory();
            hope.Restore(Mathf.Max(hope.Current, 40f), 30f);    // nothing interrupts him now
            foreach (var enemy in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)) enemy.Freeze();

            Vector2 spot = (Vector2)transform.position + Vector2.down * 0.25f;
            for (float t = 0f; t < 1f && Vector2.Distance(motor.transform.position, spot) > 0.03f; t += Time.deltaTime)
            {
                motor.Teleport(Vector2.MoveTowards(motor.transform.position, spot, 3f * Time.deltaTime));
                yield return null;
            }
            motor.Face(Vector2.up);
            yield return new WaitForSeconds(0.35f);
            Play(knock, 1f);
            yield return view.Knock(knockTimes);
            yield return new WaitForSeconds(0.6f);
        }

        /// <summary>"tıp ... tıp ... tıp": from her window down to the door, bigger as she comes closer.</summary>
        IEnumerator ShowSteps(float seconds)
        {
            const int count = 6;
            for (int i = 0; i < count; i++)
            {
                float k = i / (count - 1f);
                view.Word(Vector3.Lerp(new Vector3(-1.8f, 1.9f, 0f), new Vector3(-0.2f, 0.3f, 0f), k), "tıp", Mathf.Lerp(0.7f, 1.2f, k), 0.7f);
                yield return new WaitForSeconds(seconds / count);
            }
        }

        static void Say(SpeechBubble bubble, Transform who, string words, float seconds)
        {
            if (bubble != null) bubble.Show(who, words, seconds, 0.9f);
        }

        void Lie(int i)
        {
            if (whispers == null || lies == null || i >= lies.Length) return;
            whispers.Say(lies[i], lieClips != null && i < lieClips.Length ? lieClips[i] : null, 0.9f, i % 2 == 0 ? -0.6f : 0.6f);
        }

        static void Play(AudioClip clip, float volume)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(clip, volume, 0f);
        }

        static IEnumerator Fade(Light2D light, float from, float to, float seconds)
        {
            light.enabled = true;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                light.intensity = Mathf.Lerp(from, to, t / seconds);
                yield return null;
            }
            light.intensity = to;
        }
    }
}
