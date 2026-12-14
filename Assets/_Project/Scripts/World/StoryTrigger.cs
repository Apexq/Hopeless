using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// A thought that appears once, the first time the player walks into this area
    /// (used at the crossroads where the accident happened).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class StoryTrigger : MonoBehaviour
    {
        [SerializeField, TextArea] string text;
        [SerializeField] CollectionTracker story;

        bool shown;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (shown || other.GetComponentInParent<HopeSystem>() == null) return;
            shown = true;
            story.ShowStory(text);
        }
    }
}
