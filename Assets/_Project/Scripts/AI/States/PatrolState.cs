using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.States
{
    /// <summary>
    /// Walk between patrol points (or wander around home), pausing and looking around at each one.
    /// If the enemy becomes suspicious it stops and stares towards the player;
    /// once fully alerted the brain decides what to do (chase / keep distance).
    /// </summary>
    public class PatrolState : IState
    {
        readonly EnemyBrain brain;
        int pointIndex = -1;
        bool waiting;
        float waitTimer;
        Vector2 lookBase;

        public string Name => "Devriye";

        public PatrolState(EnemyBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.BaseConfig.patrolSpeed;
            waiting = false;
            GoToNextPoint();
        }

        public void Tick(float dt)
        {
            if (brain.HandleSenses()) return;

            if (brain.Perception.IsSuspicious)
            {
                // "Did I just see something?" - stop and look that way.
                brain.Mover.Stop();
                brain.Mover.FaceTowards(brain.Perception.PlayerPosition - brain.Position);
                waiting = true;
                waitTimer = brain.BaseConfig.waypointWaitTime;
                lookBase = brain.Mover.Facing;
                return;
            }

            if (waiting)
            {
                waitTimer -= dt;
                // Look left and right while waiting.
                float angle = Mathf.Sin(waitTimer * 2.2f) * 70f;
                brain.Mover.FaceTowards(Quaternion.Euler(0f, 0f, angle) * lookBase);
                if (waitTimer <= 0f)
                {
                    waiting = false;
                    GoToNextPoint();
                }
                return;
            }

            if (brain.Mover.PathFailed)
            {
                GoToNextPoint();
            }
            else if (brain.Mover.HasArrived)
            {
                waiting = true;
                waitTimer = brain.BaseConfig.waypointWaitTime;
                lookBase = brain.Mover.Facing;
            }
        }

        public void Exit() { }

        void GoToNextPoint()
        {
            Vector2[] points = brain.PatrolPoints;
            if (points != null && points.Length > 0)
            {
                pointIndex = (pointIndex + 1) % points.Length;
                brain.Mover.SetDestination(points[pointIndex]);
                return;
            }

            // No route: wander to a random reachable spot near home.
            PathGrid grid = PathGrid.Instance;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                Vector2 candidate = brain.Home + Random.insideUnitCircle * brain.BaseConfig.wanderRadius;
                if (grid != null && grid.IsAllowed(grid.WorldToCell(candidate), brain.Mover.Profile))
                {
                    brain.Mover.SetDestination(candidate);
                    return;
                }
            }
            brain.Mover.SetDestination(brain.Home);
        }
    }
}
