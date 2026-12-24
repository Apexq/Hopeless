using System.Collections.Generic;
using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// Moves a shadow or a friendly NPC along an A* path on the PathGrid.
    ///  - Repaths at most every repathInterval while the target moves.
    ///  - Smooths the path by skipping waypoints that are in a straight, free line.
    ///  - Detects being stuck (no progress) and recovers by repathing / nudging.
    /// States only call SetDestination / Stop and read HasArrived.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class GridMover : MonoBehaviour
    {
        const int MaxSmoothLookahead = 6;
        const float ArriveDistance = 0.12f;
        const float PartialRetryInterval = 0.7f;

        [SerializeField] bool drawPath = true;

        Rigidbody2D body;
        AgentConfig config;
        AStarPathfinder pathfinder;
        readonly List<Vector2Int> path = new List<Vector2Int>();
        int pathIndex;

        Vector2Int goalCell = new Vector2Int(int.MinValue, int.MinValue);
        Vector2 finalTarget;
        float nextRepathTime;
        bool hasDestination;
        bool partialPath;      // the goal is unreachable right now: we walk as close as possible

        // stuck detection
        Vector2 stuckCheckPosition;
        float stuckTimer;

        public float Speed { get; set; }
        public bool HasArrived { get; private set; } = true;
        public bool PathFailed { get; private set; }
        public Vector2 Velocity => body.linearVelocity;
        public Vector2 Facing { get; private set; } = Vector2.down;
        public PathProfile Profile => config.pathProfile;
        /// <summary>The current A* path (grid cells) and the waypoint being walked to. Read by AIDebugView.</summary>
        public IReadOnlyList<Vector2Int> Path => path;
        public int PathIndex => pathIndex;
        public Vector2 CellToWorld(Vector2Int cell) => Grid.CellToWorld(cell);

        void Awake() => body = GetComponent<Rigidbody2D>();

        public void Initialize(AgentConfig agentConfig)
        {
            config = agentConfig;
            Speed = config.patrolSpeed;
        }

        PathGrid Grid => PathGrid.Instance;

        /// <summary>Walk to a world position. Cheap to call every frame: the path is only rebuilt when needed.</summary>
        public void SetDestination(Vector2 target)
        {
            if (Grid == null) return;

            Vector2Int cell = Grid.WorldToCell(target);
            // Can't stand there (wall, or light for a whisper)? Go to the closest place we can.
            if (!Grid.TryFindNearestAllowed(cell, 6, config.pathProfile, out cell))
            {
                PathFailed = true;
                Stop();
                return;
            }

            Vector2 exactTarget = Grid.IsAllowed(Grid.WorldToCell(target), config.pathProfile) ? target : Grid.CellToWorld(cell);
            bool goalChanged = cell != goalCell;

            if (!goalChanged && partialPath)
            {
                // Try again now and then: a door may have opened or a box may have moved.
                if (Time.time >= nextRepathTime) Repath();
                return;
            }

            if (!goalChanged && !PathFailed)
            {
                // Same cell as before: just follow the exact point inside it, no new search.
                finalTarget = exactTarget;
                if (HasArrived && Vector2.Distance(body.position, finalTarget) > ArriveDistance * 2f)
                {
                    hasDestination = true;
                    HasArrived = false;
                }
                return;
            }

            if (goalChanged && hasDestination && Time.time < nextRepathTime && path.Count > 0)
                return; // throttle: keep following the old path a little longer

            goalCell = cell;
            finalTarget = exactTarget;
            Repath();
        }

        public void Stop()
        {
            hasDestination = false;
            partialPath = false;
            path.Clear();
            HasArrived = true;
            goalCell = new Vector2Int(int.MinValue, int.MinValue);
        }

        float knockedUntil;

        /// <summary>Thrown back by a hit: slides away, and keeps looking at whoever hit it.</summary>
        public void Knock(Vector2 velocity, float seconds)
        {
            body.linearVelocity = velocity;
            knockedUntil = Time.time + seconds;
        }

        /// <summary>Turns to look in a direction without moving (look-around, aiming).</summary>
        public void FaceTowards(Vector2 direction)
        {
            if (direction.sqrMagnitude > 0.0001f) Facing = direction.normalized;
        }

        void Repath()
        {
            nextRepathTime = Time.time + config.repathInterval;
            pathfinder ??= new AStarPathfinder(Grid);

            Vector2Int start = Grid.WorldToCell(body.position);
            bool reached = pathfinder.FindPath(start, goalCell, config.pathProfile, path);
            PathFailed = path.Count == 0;
            partialPath = !reached && !PathFailed;
            if (partialPath)
            {
                finalTarget = Grid.CellToWorld(path[path.Count - 1]);
                nextRepathTime = Time.time + PartialRetryInterval;
            }
            pathIndex = path.Count > 1 ? 1 : 0;
            hasDestination = !PathFailed;
            HasArrived = PathFailed;
            stuckTimer = 0f;
            stuckCheckPosition = body.position;
        }

        void FixedUpdate()
        {
            if (config == null) return;

            Vector2 desiredVelocity = Vector2.zero;

            if (hasDestination && path.Count > 0)
            {
                SkipVisibleWaypoints();
                bool lastWaypoint = pathIndex >= path.Count - 1;
                Vector2 waypoint = lastWaypoint ? finalTarget : Grid.CellToWorld(path[pathIndex]);
                Vector2 toWaypoint = waypoint - body.position;

                if (toWaypoint.magnitude <= ArriveDistance)
                {
                    if (lastWaypoint) { hasDestination = false; HasArrived = true; }
                    else pathIndex++;
                }
                else
                {
                    // Slow down when close to the final point so we don't overshoot.
                    float speed = lastWaypoint ? Mathf.Min(Speed, toWaypoint.magnitude * 6f) : Speed;
                    desiredVelocity = toWaypoint.normalized * speed;
                }

                CheckStuck();
            }

            body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, desiredVelocity, config.acceleration * Time.fixedDeltaTime);
            if (body.linearVelocity.sqrMagnitude > 0.05f && Time.time >= knockedUntil) Facing = body.linearVelocity.normalized;
        }

        /// <summary>String-pulling: aim at the furthest upcoming waypoint we can reach in a straight line.</summary>
        void SkipVisibleWaypoints()
        {
            Vector2Int here = Grid.WorldToCell(body.position);
            int furthest = pathIndex;
            int limit = Mathf.Min(path.Count - 1, pathIndex + MaxSmoothLookahead);
            for (int i = pathIndex + 1; i <= limit; i++)
            {
                if (Grid.LineAllowed(here, path[i], config.pathProfile)) furthest = i;
                else break;
            }
            pathIndex = furthest;
        }

        void CheckStuck()
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer < 0.8f) return;

            float moved = Vector2.Distance(body.position, stuckCheckPosition);
            if (moved < 0.15f && Speed > 0.1f)
            {
                // Pushed by a box or another enemy: nudge sideways and recompute the path.
                body.position += Random.insideUnitCircle * 0.1f;
                Repath();
            }
            stuckTimer = 0f;
            stuckCheckPosition = body.position;
        }

        void OnDrawGizmos()
        {
            if (!drawPath || !hasDestination || Grid == null || path.Count == 0) return;
            Gizmos.color = new Color(0.6f, 0.4f, 1f, 0.9f);
            Vector3 prev = body != null ? (Vector3)body.position : transform.position;
            for (int i = pathIndex; i < path.Count; i++)
            {
                Vector3 p = Grid.CellToWorld(path[i]);
                Gizmos.DrawLine(prev, p);
                prev = p;
            }
        }
    }
}
