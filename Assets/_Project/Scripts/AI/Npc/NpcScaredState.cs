using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>
    /// Kork: get away from the shadow and duck. It tries the cells around it in 16 directions and picks the one
    /// furthest from the shadow; lamp light counts extra (shadows can not go there), and so does being near Alihan.
    /// Calms down when no shadow was in sight for a while.
    /// </summary>
    public class NpcScaredState : IState
    {
        const int Directions = 16;
        const float RethinkInterval = 1f;

        readonly NpcBrain brain;
        float rethink;

        public string Name => "Kork";

        public NpcScaredState(NpcBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.Config.chaseSpeed;
            rethink = 0f;
        }

        public void Tick(float dt)
        {
            if (brain.Senses.TimeSinceThreat >= brain.Config.calmDownTime)
            {
                brain.ReturnToNormal();
                return;
            }

            rethink -= dt;
            EnemyBrain threat = brain.Senses.Threat;
            if (threat == null || rethink > 0f) return;
            rethink = RethinkInterval;
            brain.Mover.SetDestination(BestHidingPlace(threat.Position));
        }

        Vector2 BestHidingPlace(Vector2 threat)
        {
            PathGrid grid = PathGrid.Instance;
            if (grid == null) return brain.Position;

            Vector2 best = brain.Position;
            float bestScore = Score(grid, best, threat);   // staying is an option too
            for (int i = 0; i < Directions; i++)
            {
                Vector2 direction = Quaternion.Euler(0f, 0f, i * 360f / Directions) * Vector2.right;
                Vector2 candidate = brain.Position + direction * brain.Config.hideDistance;
                if (!grid.TryFindNearestAllowed(grid.WorldToCell(candidate), 2, brain.Mover.Profile, out Vector2Int cell)) continue;
                Vector2 spot = grid.CellToWorld(cell);
                // never run past the shadow to get there
                if (Vector2.Dot((spot - brain.Position).normalized, (threat - brain.Position).normalized) > 0.5f) continue;
                float score = Score(grid, spot, threat);
                if (score > bestScore) { bestScore = score; best = spot; }
            }
            return best;
        }

        float Score(PathGrid grid, Vector2 spot, Vector2 threat) =>
            Vector2.Distance(spot, threat) + (grid.IsLit(spot) ? 4f : 0f) - 0.4f * Vector2.Distance(spot, brain.PlayerPosition);

        public void Exit() => brain.Mover.Stop();
    }
}
