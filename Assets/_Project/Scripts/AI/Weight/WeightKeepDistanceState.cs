using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.Weight
{
    /// <summary>
    /// Mesafe Koru: stay between preferredMin and preferredMax distance with a clear shot.
    /// It scores spots on a ring around the player (distance, line of sight, how far it has to walk)
    /// and walks to the best one. When in a good spot and the cooldown is ready it attacks.
    /// </summary>
    public class WeightKeepDistanceState : IState
    {
        const int RingSamples = 16;
        const float ReevaluateInterval = 0.6f;

        readonly WeightBrain brain;
        float reevaluateTimer;

        public string Name => "Mesafe Koru";

        public WeightKeepDistanceState(WeightBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.Config.chaseSpeed;
            reevaluateTimer = 0f;
        }

        public void Tick(float dt)
        {
            Perception2D senses = brain.Perception;
            WeightConfig cfg = brain.Config;

            if (!senses.CanSeePlayer && senses.TimeSinceSeen > cfg.memoryDuration)
            {
                brain.Investigate.SetTarget(senses.LastKnownPlayerPosition);
                brain.Machine.ChangeState(brain.Investigate);
                return;
            }

            float distance = senses.DistanceToPlayer;
            bool inBand = distance >= cfg.preferredMinDistance && distance <= cfg.preferredMaxDistance;

            if (senses.CanSeePlayer)
                brain.Mover.FaceTowards(senses.PlayerPosition - brain.Position);

            if (senses.CanSeePlayer && inBand && Time.time >= brain.NextFireTime)
            {
                brain.Machine.ChangeState(brain.Attack);
                return;
            }

            reevaluateTimer -= dt;
            bool needsNewSpot = !inBand || !senses.CanSeePlayer || distance < cfg.tooCloseDistance;
            if (needsNewSpot && (reevaluateTimer <= 0f || brain.Mover.HasArrived))
            {
                reevaluateTimer = ReevaluateInterval;
                Vector2 around = senses.CanSeePlayer ? senses.PlayerPosition : senses.LastKnownPlayerPosition;
                brain.Mover.SetDestination(FindBestSpot(around));
            }
            else if (!needsNewSpot)
            {
                brain.Mover.Stop();
            }
        }

        Vector2 FindBestSpot(Vector2 playerPos)
        {
            PathGrid grid = PathGrid.Instance;
            WeightConfig cfg = brain.Config;
            if (grid == null) return brain.Position;

            float idealDistance = (cfg.preferredMinDistance + cfg.preferredMaxDistance) * 0.5f;
            Vector2 best = brain.Position;
            float bestScore = float.MinValue;

            for (int i = 0; i < RingSamples; i++)
            {
                Vector2 dir = Quaternion.Euler(0f, 0f, i * 360f / RingSamples) * Vector2.right;
                Vector2 candidate = playerPos + dir * idealDistance;
                Vector2Int cell = grid.WorldToCell(candidate);
                if (!grid.IsAllowed(cell, brain.Mover.Profile)) continue;
                candidate = grid.CellToWorld(cell);

                bool clearShot = !Physics2D.Linecast(candidate, playerPos, brain.Perception.SightBlockers);
                float travel = Vector2.Distance(brain.Position, candidate);

                float score = (clearShot ? 10f : 0f) - travel * 0.8f;
                if (score > bestScore) { bestScore = score; best = candidate; }
            }
            return best;
        }

        public void Exit() { }
    }
}
