using UnityEngine;

namespace Hopeless.Feedback
{
    /// <summary>Loops a few sprite frames. Used for small props (cat, lamp flame, pickups).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] Sprite[] frames;
        [SerializeField] float framesPerSecond = 4f;
        [SerializeField] bool randomStart = true;

        SpriteRenderer spriteRenderer;
        float time;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (randomStart) time = Random.value * 10f;
        }

        public void SetFrames(Sprite[] newFrames) => frames = newFrames;

        void Update()
        {
            if (frames == null || frames.Length == 0) return;
            time += Time.deltaTime;
            spriteRenderer.sprite = frames[(int)(time * framesPerSecond) % frames.Length];
        }
    }
}
