using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// A door that opens once enough memories are collected. While closed it blocks movement,
    /// sight (it's on the Walls layer) and enemy pathfinding (DynamicObstacle).
    /// </summary>
    public class Door : MonoBehaviour, IInteractable
    {
        [SerializeField] int requiredMemories = 1;
        [SerializeField] CollectionTracker tracker;
        [SerializeField] Collider2D blockingCollider;
        [SerializeField] DynamicObstacle obstacle;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;
        [SerializeField] AudioClip openClip;
        [SerializeField] AudioClip lockedClip;

        public bool IsOpen { get; private set; }
        public bool CanInteract => !IsOpen;

        int Have => tracker != null ? tracker.Memories : 0;
        bool Unlocked => Have >= requiredMemories;

        public string Prompt => Unlocked
            ? "Kapıyı aç"
            : $"Kilitli - anılarını topla ({Have}/{requiredMemories})";

        void Start() => Apply();

        public void Interact(GameObject interactor)
        {
            if (IsOpen) return;
            if (!Unlocked)
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(lockedClip);
                return;
            }
            IsOpen = true;
            Apply();
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(openClip);
        }

        void Apply()
        {
            if (blockingCollider != null) blockingCollider.enabled = !IsOpen;
            if (obstacle != null) obstacle.Blocking = !IsOpen;
            if (spriteRenderer != null) spriteRenderer.sprite = IsOpen ? openSprite : closedSprite;
        }
    }
}
