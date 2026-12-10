using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// Values shared by every enemy type: movement, senses and memory.
    /// WhisperConfig and WeightConfig add their own values on top.
    /// </summary>
    public abstract class EnemyConfig : ScriptableObject
    {
        [Header("Movement")]
        public float patrolSpeed = 1.6f;
        public float chaseSpeed = 3.2f;
        public float acceleration = 14f;
        public PathProfile pathProfile;
        [Tooltip("Seconds between path recalculations while following a moving target.")]
        public float repathInterval = 0.25f;

        [Header("Patrol")]
        public float waypointWaitTime = 1.2f;
        [Tooltip("Used when the enemy has no waypoints: wanders around its spawn point.")]
        public float wanderRadius = 4f;

        [Header("Vision")]
        public float viewDistance = 5f;
        [Range(10f, 360f)] public float viewAngle = 110f;
        [Tooltip("The player's light makes them visible from further away: + lightRadius * this.")]
        public float lightVisibilityFactor = 0.8f;
        [Tooltip("Always notices the player this close, even from behind.")]
        public float closeSenseRadius = 1.3f;
        [Tooltip("Awareness 0..1 gained per second while the player is visible (faster when close).")]
        public float awarenessGainPerSecond = 2.2f;
        public float awarenessDecayPerSecond = 0.35f;
        [Tooltip("Awareness above this makes the enemy look towards the player (suspicious).")]
        [Range(0f, 1f)] public float suspiciousThreshold = 0.3f;

        [Header("Hearing")]
        [Tooltip("Multiplies every noise radius for this enemy.")]
        public float hearingMultiplier = 1f;

        [Header("Memory")]
        [Tooltip("How long the enemy keeps chasing the last known position after losing sight.")]
        public float memoryDuration = 3f;
        public float investigateLookTime = 2.5f;

        [Header("Fleeing")]
        public float fleeSpeed = 4f;
        public float fleeDuration = 2.5f;
        public float fleeDistance = 6f;
    }
}
