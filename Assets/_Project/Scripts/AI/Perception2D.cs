using Hopeless.Core;
using Hopeless.Pathfinding;
using Hopeless.Player;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// An enemy's senses.
    ///  Sight   = distance (bigger when the player's light is bigger) + view-cone angle
    ///            + Physics2D.Raycast line-of-sight against walls.
    ///  Hearing = NoiseSystem events within (radius * hearingMultiplier).
    /// Seeing the player raises Awareness (0..1) gradually, so enemies react believably
    /// instead of instantly: first suspicious, then alerted.
    /// </summary>
    public class Perception2D : MonoBehaviour
    {
        [SerializeField] LayerMask sightBlockers;
        [SerializeField] Vector2 eyeOffset = new Vector2(0f, 0.15f);

        EnemyConfig config;
        Transform player;
        PlayerLight playerLight;

        /// <summary>
        /// A sound may travel this much further than its radius when it goes around corners
        /// (the grid search counts in straight steps, so a diagonal way looks a bit longer).
        /// </summary>
        const float SoundDetour = 1.3f;

        bool hasPendingNoise;
        NoiseEvent pendingNoise;

        public LayerMask SightBlockers => sightBlockers;
        public Vector2 EyePosition => (Vector2)transform.position + eyeOffset;
        public float Awareness { get; private set; }
        public bool CanSeePlayer { get; private set; }
        public bool IsAlerted => Awareness >= 1f;
        public bool IsSuspicious => Awareness >= config.suspiciousThreshold;
        public Vector2 LastKnownPlayerPosition { get; private set; }
        public float TimeSinceSeen { get; private set; } = 999f;
        public Vector2 Facing { get; set; } = Vector2.down;
        public Vector2 PlayerPosition => player.position;
        public float DistanceToPlayer => Vector2.Distance(transform.position, player.position);
        public float CurrentViewDistance =>
            config.viewDistance + (playerLight != null ? playerLight.Radius * config.lightVisibilityFactor : 0f);

        public void Initialize(EnemyConfig enemyConfig, Transform playerTransform, PlayerLight light)
        {
            config = enemyConfig;
            player = playerTransform;
            playerLight = light;
            LastKnownPlayerPosition = transform.position;
        }

        void OnEnable() => NoiseSystem.OnNoise += HandleNoise;
        void OnDisable() => NoiseSystem.OnNoise -= HandleNoise;

        /// <summary>Called by the brain every frame before the state machine runs.</summary>
        public void Tick(float dt)
        {
            if (player == null) return;

            CanSeePlayer = CheckSight(out float distance);
            if (CanSeePlayer)
            {
                // Closer = notice faster (up to 3x at point blank).
                float closeness = 1f + 2f * (1f - Mathf.Clamp01(distance / Mathf.Max(0.01f, CurrentViewDistance)));
                Awareness = Mathf.Min(1f, Awareness + config.awarenessGainPerSecond * closeness * dt);
                LastKnownPlayerPosition = player.position;
                TimeSinceSeen = 0f;
            }
            else
            {
                Awareness = Mathf.Max(0f, Awareness - config.awarenessDecayPerSecond * dt);
                TimeSinceSeen += dt;
            }
        }

        bool CheckSight(out float distance)
        {
            Vector2 eye = (Vector2)transform.position + eyeOffset;
            Vector2 toPlayer = (Vector2)player.position - eye;
            distance = toPlayer.magnitude;

            if (distance > CurrentViewDistance) return false;

            bool inCone = distance <= config.closeSenseRadius ||
                          Vector2.Angle(Facing, toPlayer) <= config.viewAngle * 0.5f;
            if (!inCone) return false;

            // Line of sight: is there a wall between the eye and the player?
            RaycastHit2D hit = Physics2D.Raycast(eye, toPlayer / Mathf.Max(distance, 0.0001f), distance, sightBlockers);
            return hit.collider == null;
        }

        void HandleNoise(NoiseEvent noise)
        {
            if (noise.Source == gameObject || config == null) return;

            float radius = noise.Radius * (noise.Type == NoiseType.Alert ? 1f : config.hearingMultiplier);
            if (((Vector2)transform.position - noise.Position).sqrMagnitude > radius * radius) return;

            // Sound does not go through walls, it goes around them. If the way around (through the doors
            // and corridors) is too long, this enemy did not hear it. Before, the straight distance was
            // used, so an enemy in the next room "heard" the player through the wall and walked to the
            // closest place it could reach: the other side of the wall.
            PathGrid grid = PathGrid.Instance;
            if (grid != null && grid.IsBuilt)
            {
                int around = grid.SoundDistance(noise.Position, transform.position, Mathf.CeilToInt(radius * SoundDetour));
                if (around < 0) return;
            }

            // Keep the most important noise this frame (alerts and flares beat footsteps).
            if (!hasPendingNoise || noise.Type >= pendingNoise.Type)
            {
                pendingNoise = noise;
                hasPendingNoise = true;
            }
        }

        /// <summary>Returns (and clears) the last noise heard.</summary>
        public bool TryConsumeNoise(out NoiseEvent noise)
        {
            noise = pendingNoise;
            if (!hasPendingNoise) return false;
            hasPendingNoise = false;
            return true;
        }

        /// <summary>Used when another enemy calls for help or a flare hits us: we know where the player is.</summary>
        public void ForceAlert(Vector2 playerPosition)
        {
            Awareness = 1f;
            LastKnownPlayerPosition = playerPosition;
            TimeSinceSeen = 0f;
        }

        public void ResetAwareness(float value = 0f) => Awareness = value;

        void OnDrawGizmosSelected()
        {
            EnemyConfig cfg = config;
            if (cfg == null && TryGetComponent(out EnemyBrain brain)) cfg = brain.BaseConfig;
            if (cfg == null) return;
            Vector3 eye = (Vector2)transform.position + eyeOffset;
            float dist = Application.isPlaying && player != null ? CurrentViewDistance : cfg.viewDistance;

            Gizmos.color = CanSeePlayer ? Color.red : new Color(1f, 1f, 0f, 0.6f);
            Vector2 left = Quaternion.Euler(0, 0, cfg.viewAngle * 0.5f) * Facing;
            Vector2 right = Quaternion.Euler(0, 0, -cfg.viewAngle * 0.5f) * Facing;
            Gizmos.DrawLine(eye, eye + (Vector3)(left * dist));
            Gizmos.DrawLine(eye, eye + (Vector3)(right * dist));
            const int segments = 16;
            for (int i = 0; i < segments; i++)
            {
                Vector2 a = Quaternion.Euler(0, 0, Mathf.Lerp(cfg.viewAngle * 0.5f, -cfg.viewAngle * 0.5f, i / (float)segments)) * Facing;
                Vector2 b = Quaternion.Euler(0, 0, Mathf.Lerp(cfg.viewAngle * 0.5f, -cfg.viewAngle * 0.5f, (i + 1) / (float)segments)) * Facing;
                Gizmos.DrawLine(eye + (Vector3)(a * dist), eye + (Vector3)(b * dist));
            }
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
            Gizmos.DrawWireSphere(eye, cfg.closeSenseRadius);
        }
    }
}
