using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// Values shared by every enemy type: senses, memory and health (movement is in AgentConfig).
    /// WhisperConfig and WeightConfig add their own values on top.
    /// </summary>
    public abstract class EnemyConfig : AgentConfig
    {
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

        [Header("Health")]
        public int maxHealth = 3;
        [Tooltip("Seconds it can do nothing after a hit.")]
        public float staggerTime = 0.35f;
        [Tooltip("Damage multiplier when Alihan hits it before it noticed him (still on patrol).")]
        public int surpriseMultiplier = 2;
        [Tooltip("Seconds to recover one health point while not fighting.")]
        public float healthRegenInterval = 6f;
        [Tooltip("Hope in the little light it leaves behind when it dissolves.")]
        public float hopeDrop = 6f;
    }
}
