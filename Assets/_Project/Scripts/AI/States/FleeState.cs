using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.States
{
    /// <summary>
    /// Run away from a threat (a light burst, or low health) to the best reachable spot
    /// in the opposite direction, then cower there until the flee time is over.
    /// </summary>
    public class FleeState : IState
    {
        const int CandidateDirections = 16;

        readonly EnemyBrain brain;
        Vector2 threat;
        bool escapeLightOnly;
        float timer;
        int failedAttempts;

        public string Name => "Kaç";

        public FleeState(EnemyBrain brain) => this.brain = brain;

        /// <summary>Flee away from a position.</summary>
        public void SetThreat(Vector2 threatPosition)
        {
            threat = threatPosition;
            escapeLightOnly = false;
        }

        /// <summary>A lamp was switched on right on top of us: just get to the nearest dark cell.</summary>
        public void SetEscapeLight()
        {
            threat = brain.Position;
            escapeLightOnly = true;
        }

        public void Enter()
        {
            brain.Mover.Speed = brain.BaseConfig.fleeSpeed;
            timer = brain.BaseConfig.fleeDuration;
            failedAttempts = 0;
            PickDestination();
        }

        public void Tick(float dt)
        {
            timer -= dt;

            if (brain.Mover.PathFailed && failedAttempts < 4)
            {
                failedAttempts++;
                PickDestination();
            }

            if (brain.Mover.HasArrived)
                brain.Mover.FaceTowards(threat - brain.Position); // cower, watching the threat

            if (timer <= 0f && (brain.Mover.HasArrived || brain.Mover.PathFailed || timer < -2f))
                brain.OnFleeFinished();
        }

        public void Exit() { }

        void PickDestination()
        {
            PathGrid grid = PathGrid.Instance;
            if (grid == null) return;
            PathProfile profile = brain.Mover.Profile;

            if (escapeLightOnly)
            {
                if (grid.TryFindNearestAllowed(grid.WorldToCell(brain.Position), 10, profile, out Vector2Int dark))
                    brain.Mover.SetDestination(grid.CellToWorld(dark));
                return;
            }

            Vector2 away = brain.Position - threat;
            if (away.sqrMagnitude < 0.01f) away = Random.insideUnitCircle;
            away.Normalize();

            float bestScore = float.MinValue;
            Vector2 best = brain.Position;
            float offset = Random.Range(0f, 360f / CandidateDirections);
            for (int i = 0; i < CandidateDirections; i++)
            {
                Vector2 dir = Quaternion.Euler(0f, 0f, offset + i * 360f / CandidateDirections) * Vector2.right;
                Vector2 candidate = brain.Position + dir * brain.BaseConfig.fleeDistance;
                if (!grid.TryFindNearestAllowed(grid.WorldToCell(candidate), 2, profile, out Vector2Int cell)) continue;

                Vector2 world = grid.CellToWorld(cell);
                // Prefer far from the threat and in the "away" direction; a little randomness per attempt.
                float score = Vector2.Distance(world, threat) + Vector2.Dot(dir, away) * 2f + Random.value * (1 + failedAttempts);
                if (score > bestScore) { bestScore = score; best = world; }
            }
            brain.Mover.SetDestination(best);
        }
    }
}
