using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// What GridMover needs to walk someone along an A* path. Both the shadows (EnemyConfig) and the friendly
    /// people (NpcConfig) build on it, so they share the same legs.
    /// </summary>
    public abstract class AgentConfig : ScriptableObject
    {
        [Header("Movement")]
        public float patrolSpeed = 1.6f;
        public float chaseSpeed = 3.2f;
        public float acceleration = 14f;
        public PathProfile pathProfile;
        [Tooltip("Seconds between path recalculations while following a moving target.")]
        public float repathInterval = 0.25f;
    }
}
