using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.AI.Npc
{
    /// <summary>
    /// Shows what an NPC is doing: walk frames while it moves, ducking and trembling when scared, a "..." icon while
    /// it still has something to say, and (for those who protect) a lamp that points where they look and flashes on a hit.
    /// </summary>
    public class NpcVisuals : MonoBehaviour
    {
        [SerializeField] NpcBrain brain;
        [SerializeField] SpriteRenderer body;
        [SerializeField] SpriteRenderer talkIcon;
        [SerializeField] Sprite[] idleFrames;
        [SerializeField] Sprite[] walkFrames;
        [SerializeField] float idleFps = 2.5f;
        [SerializeField] float walkFps = 8f;
        [Tooltip("Optional: the lamp of the watchman.")]
        [SerializeField] Light2D lamp;
        [SerializeField] float lampDistance = 0.8f;
        [SerializeField] float lampIntensity = 1f;
        [SerializeField] float lampFlash = 2.5f;

        Vector3 bodyBase, bodyScale;
        float flash;

        void Awake()
        {
            bodyBase = body.transform.localPosition;
            bodyScale = body.transform.localScale;
        }

        void OnEnable() => brain.OnAct += Flash;
        void OnDisable() => brain.OnAct -= Flash;
        void Flash() => flash = 1f;

        void Update()
        {
            bool moving = brain.Mover.Velocity.sqrMagnitude > 0.05f;
            Sprite[] frames = moving ? walkFrames : idleFrames;
            body.sprite = frames[(int)(Time.time * (moving ? walkFps : idleFps)) % frames.Length];

            Vector2 facing = brain.Mover.Facing;
            if (Mathf.Abs(facing.x) > 0.1f) body.flipX = facing.x < 0f;

            // Scared and standing: duck and tremble.
            bool ducking = brain.IsScared && !moving;
            body.transform.localScale = new Vector3(bodyScale.x, bodyScale.y * (ducking ? 0.8f : 1f), 1f);
            body.transform.localPosition = bodyBase + new Vector3(ducking ? Mathf.Sin(Time.time * 45f) * 0.03f : 0f, ducking ? -0.1f : 0f, 0f);

            talkIcon.enabled = !brain.HasTalked && brain.CanInteract && brain.Machine.Current != brain.Talk;

            if (lamp == null) return;
            flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 4f);
            lamp.transform.localPosition = facing * lampDistance;
            lamp.intensity = lampIntensity + lampFlash * flash;
        }
    }
}
