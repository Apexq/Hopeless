using System.Collections;
using Hopeless.AI;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.World
{
    /// <summary>
    /// The end of the game: Ece's front door. You do not walk through it, you knock.
    ///  1st knock: nothing. Silence. The lying voice: "Kimse açmayacak." ... "Gördün mü? Dön artık."
    ///  2nd knock: the light in her room upstairs goes out (did she leave?), steps inside coming closer,
    ///             the porch lamp comes on, the lock clicks, the door opens: Ece, her wrist in a cast.
    ///             The whispers stop and the shadows on the street dissolve. Then the last pages of the story.
    /// The player can still move while waiting (the shadows are still out there), so nobody is stuck in place.
    /// The door only takes a knock once every memory of the level is collected (Alihan needs them to dare).
    /// </summary>
    public class EceDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] CollectionTracker tracker;
        [SerializeField] int requiredMemories = 3;
        [SerializeField] GameStateManager gameState;
        [SerializeField] PlayerInputReader input;
        [SerializeField] DespairWhispers whispers;

        [Header("The house")]
        [SerializeField] SpriteRenderer house;
        [SerializeField] Sprite openSprite;
        [Tooltip("Ece's room upstairs: on at first, goes out after the second knock.")]
        [SerializeField] Light2D roomLight;
        [SerializeField] SpriteRenderer roomGlow;
        [SerializeField] Light2D porchLight;
        [Tooltip("The warm light that falls out of the open door.")]
        [SerializeField] Light2D doorwayLight;

        [Header("Sounds")]
        [SerializeField] AudioClip knock;
        [SerializeField] AudioClip stepsInside;
        [SerializeField] AudioClip unlock;
        [SerializeField] AudioClip doorOpens;

        [Header("The lying voice, while nobody answers")]
        [SerializeField] string[] lies;
        [SerializeField] AudioClip[] lieClips;

        int knocks;
        bool busy, opened;

        int Have => tracker != null ? tracker.Memories : 0;
        bool Ready => Have >= requiredMemories;

        public bool CanInteract => !busy && !opened;
        public string Prompt => !Ready ? $"Elim kapıya gitmiyor... önce anılarını topla ({Have}/{requiredMemories})"
                              : knocks == 0 ? "Kapıyı çal"
                              : "Bir daha çal";

        public void Interact(GameObject interactor)
        {
            if (!CanInteract || !Ready) return;
            StartCoroutine(knocks == 0 ? FirstKnock() : SecondKnock());
        }

        IEnumerator FirstKnock()
        {
            busy = true;
            Play(knock, 0.9f);
            CameraShake.Add(0.08f);
            yield return new WaitForSeconds(2.2f);           // nothing. nobody.
            Lie(0);
            yield return new WaitForSeconds(2.8f);
            Lie(1);
            yield return new WaitForSeconds(1.5f);
            knocks = 1;
            busy = false;
        }

        IEnumerator SecondKnock()
        {
            busy = true;
            knocks = 2;
            Play(knock, 1f);
            CameraShake.Add(0.12f);
            yield return new WaitForSeconds(1.6f);

            // Her room goes dark... is she gone? Then steps, coming down the stairs.
            if (roomLight != null) roomLight.enabled = false;
            if (roomGlow != null) roomGlow.enabled = false;
            yield return new WaitForSeconds(1.0f);
            Play(stepsInside, 0.9f);
            yield return new WaitForSeconds(stepsInside != null ? stepsInside.length * 0.85f : 2f);

            // The porch lamp, the lock, the door.
            yield return Fade(porchLight, 0f, 1.1f, 0.4f);
            Play(unlock, 0.9f);
            yield return new WaitForSeconds(0.7f);
            Play(doorOpens, 1f);
            opened = true;
            house.sprite = openSprite;
            if (whispers != null) whispers.Silenced = true;   // and the voices are quiet
            // The lie is over: every shadow on the street dissolves, and Alihan stands still in the light.
            foreach (var enemy in FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None)) enemy.gameObject.SetActive(false);
            if (input != null) input.SetGameplayEnabled(false);
            yield return Fade(doorwayLight, 0f, 1.6f, 1.2f);
            yield return new WaitForSeconds(1.6f);

            if (input != null) input.SetGameplayEnabled(true);
            gameState.CompleteLevel();                          // the last pages, then the morning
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
            if (light == null) yield break;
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
