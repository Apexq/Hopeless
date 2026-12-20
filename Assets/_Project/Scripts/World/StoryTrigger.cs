using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// A thought that appears once, the first time the player walks into this area
    /// (used at the crossroads where the accident happened). The lying voice can answer it.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class StoryTrigger : MonoBehaviour
    {
        [SerializeField, TextArea] string text;
        [SerializeField] CollectionTracker story;
        [Tooltip("Optional: what the lying voice says about this place, once the text is read.")]
        [SerializeField] string voiceReply;
        [SerializeField] AudioClip voiceReplyClip;
        [SerializeField] DespairWhispers whispers;

        bool shown;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (shown || other.GetComponentInParent<HopeSystem>() == null) return;
            shown = true;
            story.ShowStory(text);
            if (whispers != null) whispers.SayAfterReading(voiceReply, voiceReplyClip, story, 1.5f); // after you have read it
        }
    }
}
