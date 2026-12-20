using Hopeless.Audio;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    public enum PickupKind
    {
        /// <summary>Anı - an old photo. Counts towards opening doors.</summary>
        Memory,
        /// <summary>Mesaj - a message from Ece. Moves the story forward.</summary>
        Message
    }

    /// <summary>Restores hope when touched and shows a short line of story.</summary>
    public class Pickup : MonoBehaviour
    {
        [SerializeField] PickupKind kind;
        [SerializeField] float hopeAmount = 15f;
        [SerializeField, TextArea] string storyText;
        [SerializeField] CollectionTracker tracker;
        [SerializeField] AudioClip collectClip;
        [SerializeField] ParticleSystem collectEffectPrefab;

        [Header("The lying voice")]
        [Tooltip("What the voices say back after you read this (empty = nothing).")]
        [SerializeField] string voiceReply;
        [SerializeField] AudioClip voiceReplyClip;
        [SerializeField] DespairWhispers whispers;

        bool collected;

        public PickupKind Kind => kind;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (collected) return;
            HopeSystem hope = other.GetComponentInParent<HopeSystem>();
            if (hope == null) return;

            collected = true;
            hope.Add(hopeAmount);

            if (tracker != null)
            {
                if (kind == PickupKind.Memory) tracker.AddMemory();
                tracker.ShowStory(storyText);
            }
            // Ece writes something kind... and the darkness has an answer ready: once you have read it.
            if (whispers != null) whispers.SayAfterReading(voiceReply, voiceReplyClip, tracker, 2f);

            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(collectClip);
            if (collectEffectPrefab != null)
            {
                ParticleSystem fx = Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
                Destroy(fx.gameObject, 2f);
            }
            Destroy(gameObject);
        }
    }
}
