using System;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// Counts the memories collected in this level (doors need them) and relays story texts
    /// from pickups to the UI, so pickups never talk to the UI directly.
    /// </summary>
    public class CollectionTracker : MonoBehaviour
    {
        [Tooltip("Set by the level builder: how many memory pickups exist in this level.")]
        [SerializeField] int totalMemories;

        public int Memories { get; private set; }

        /// <summary>
        /// True while a story line is on screen (set by StoryPopup). The lying voice waits for this,
        /// so the player can read Ece's message before the voice answers it.
        /// </summary>
        public bool IsStoryShowing { get; set; }
        public int TotalMemories => totalMemories;

        /// <summary>(collected, total)</summary>
        public event Action<int, int> OnMemoriesChanged;
        /// <summary>A line of story to show on screen.</summary>
        public event Action<string> OnStoryText;

        void Start() => OnMemoriesChanged?.Invoke(Memories, totalMemories);

        public void AddMemory()
        {
            Memories++;
            OnMemoriesChanged?.Invoke(Memories, totalMemories);
        }

        public void ShowStory(string text)
        {
            if (!string.IsNullOrWhiteSpace(text)) OnStoryText?.Invoke(text);
        }
    }
}
