using UnityEngine;

namespace Hopeless.CameraSystem
{
    /// <summary>
    /// Smoothly follows the player and looks a little ahead in the direction of movement,
    /// so the player sees what they're walking into. The camera is clamped to the level bounds.
    /// </summary>
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Rigidbody2D targetBody;
        [SerializeField, Range(0.01f, 1f)] float smoothTime = 0.18f;
        [Tooltip("How far ahead (world units) the camera leads at full speed.")]
        [SerializeField] float lookAheadDistance = 1.6f;
        [SerializeField] float lookAheadSmoothTime = 0.4f;
        [SerializeField] float lookAheadReferenceSpeed = 4.5f;

        [Header("Bounds (world space)")]
        [SerializeField] bool clampToBounds = true;
        [SerializeField] Rect bounds = new Rect(0, 0, 40, 30);

        Camera cam;
        Vector3 velocity;
        Vector2 lookAhead;
        Vector2 lookAheadVelocity;

        public Vector3 ShakeOffset { get; set; }

        /// <summary>Looks this far away from the target (smoothly), e.g. towards something happening off screen.</summary>
        public Vector2 FocusOffset { get; set; }

        void Awake() => cam = GetComponent<Camera>();

        public void SetBounds(Rect worldBounds) => bounds = worldBounds;

        public void SnapToTarget()
        {
            if (target == null) return;
            Vector3 p = ClampPosition(target.position);
            transform.position = new Vector3(p.x, p.y, transform.position.z);
            velocity = Vector3.zero;
            lookAhead = Vector2.zero;
        }

        void Start() => SnapToTarget();

        void LateUpdate()
        {
            if (target == null) return;

            Vector2 desiredLead = Vector2.zero;
            if (targetBody != null && lookAheadReferenceSpeed > 0f)
                desiredLead = Vector2.ClampMagnitude(targetBody.linearVelocity / lookAheadReferenceSpeed, 1f) * lookAheadDistance;
            lookAhead = Vector2.SmoothDamp(lookAhead, desiredLead, ref lookAheadVelocity, lookAheadSmoothTime);

            Vector3 desired = target.position + (Vector3)lookAhead + (Vector3)FocusOffset;
            desired = ClampPosition(desired);
            desired.z = transform.position.z;

            Vector3 basePos = transform.position - ShakeOffset;
            basePos = Vector3.SmoothDamp(basePos, desired, ref velocity, smoothTime);
            transform.position = basePos + ShakeOffset;
        }

        Vector3 ClampPosition(Vector3 p)
        {
            if (!clampToBounds || cam == null) return p;

            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;

            p.x = bounds.width > halfW * 2f ? Mathf.Clamp(p.x, bounds.xMin + halfW, bounds.xMax - halfW) : bounds.center.x;
            p.y = bounds.height > halfH * 2f ? Mathf.Clamp(p.y, bounds.yMin + halfH, bounds.yMax - halfH) : bounds.center.y;
            return p;
        }
    }
}
