using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>All movement and dash tuning for the player.</summary>
    [CreateAssetMenu(menuName = "Hopeless/Player Movement Config", fileName = "PlayerMovementConfig")]
    public class PlayerMovementConfig : ScriptableObject
    {
        [Header("Walking")]
        public float maxSpeed = 4.2f;
        [Tooltip("Seconds from standing still to full speed (at normal hope).")]
        public float accelerationTime = 0.14f;
        [Tooltip("Seconds from full speed to standing still.")]
        public float decelerationTime = 0.09f;
        [Tooltip("Shape of the speed-up. x = time progress 0..1, y = fraction of max speed.")]
        public AnimationCurve accelerationCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 2.2f), new Keyframe(1f, 1f, 0f, 0f));
        [Tooltip("Speed multiplier while hiding your light.")]
        [Range(0.2f, 1f)] public float dimSpeedMultiplier = 0.55f;

        [Header("Dash")]
        public float dashDistance = 3.2f;
        public float dashDuration = 0.15f;
        [Tooltip("Seconds after a dash before the next one (shown on the HUD).")]
        public float dashCooldown = 1.5f;
        [Tooltip("A dash pressed this long before the cooldown ends still happens (input buffering).")]
        public float dashBufferTime = 0.15f;

        [Header("Noise (radius in world units, heard by enemies)")]
        public float footstepNoiseRadius = 2.6f;
        public float footstepInterval = 0.38f;
        public float dashNoiseRadius = 5f;
    }
}
