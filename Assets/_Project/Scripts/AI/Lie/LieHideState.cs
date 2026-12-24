using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.Lie
{
    /// <summary>
    /// Saklan: run (A*) to a place where Alihan can not see it and become a message again.
    /// It tries 16 directions at two distances. A place behind a wall, seen from him, is worth the most;
    /// after that, the further from him the better.
    /// </summary>
    public class LieHideState : IState
    {
        const int Directions = 16;
        const float OutOfSightBonus = 8f;
        const int MaxWalk = 30;

        readonly LieBrain brain;

        public string Name => "Saklan";

        public LieHideState(LieBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.Config.fleeSpeed;
            brain.Mover.SetDestination(BestPlace());
        }

        public void Tick(float dt)
        {
            bool there = brain.Mover.HasArrived || brain.Mover.PathFailed;
            if (there || brain.Machine.TimeInState >= brain.Config.maxHideTime) brain.Machine.ChangeState(brain.Disguise);
        }

        Vector2 BestPlace()
        {
            PathGrid grid = PathGrid.Instance;
            Vector2 best = brain.Home;
            if (grid == null) return best;

            float bestScore = float.MinValue;
            for (int i = 0; i < Directions * 2; i++)
            {
                float distance = brain.Config.hideDistance * (i < Directions ? 1f : 0.55f);
                Vector2 direction = Quaternion.Euler(0f, 0f, i * 360f / Directions) * Vector2.right;
                Vector2Int around = grid.WorldToCell(brain.Position + direction * distance);
                if (!grid.TryFindNearestAllowed(around, 2, brain.Config.pathProfile, out Vector2Int cell)) continue;

                Vector2 place = grid.CellToWorld(cell);
                if (Vector2.Distance(place, brain.Home) > brain.Config.leash) continue;
                if (grid.SoundDistance(brain.Position, place, MaxWalk) < 0) continue;   // another room, too far to walk

                float score = Score(place);
                if (score > bestScore) { bestScore = score; best = place; }
            }
            return best;
        }

        float Score(Vector2 place)
        {
            Vector2 player = brain.Player.position;
            bool outOfSight = Physics2D.Linecast(player, place, brain.Perception.SightBlockers);
            return Vector2.Distance(player, place) + (outOfSight ? OutOfSightBonus : 0f);
        }

        public void Exit() => brain.Mover.Stop();
    }
}
