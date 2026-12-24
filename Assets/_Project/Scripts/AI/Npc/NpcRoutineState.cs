using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>Gezin: walk the route (or stay at home), pause at every point, and look at Alihan when he comes near.</summary>
    public class NpcRoutineState : IState
    {
        readonly NpcBrain brain;
        int next;
        float wait;

        public string Name => "Gezin";

        public NpcRoutineState(NpcBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.Config.patrolSpeed;
            wait = 0.5f;
        }

        public void Tick(float dt)
        {
            if (brain.DistanceToPlayer <= brain.Config.greetRadius)
            {
                brain.Mover.Stop();
                brain.Mover.FaceTowards(brain.PlayerPosition - brain.Position);
                wait = 1f;
                return;
            }

            if (!brain.Mover.HasArrived) return;
            wait -= dt;
            if (wait > 0f) return;
            wait = brain.Config.waypointWaitTime;

            Vector2[] route = brain.Route;
            bool hasRoute = route != null && route.Length > 0;
            Vector2 target = hasRoute ? route[next % route.Length] : brain.Home;
            if (hasRoute) next++;
            if (Vector2.Distance(brain.Position, target) > 0.3f) brain.Mover.SetDestination(target);
        }

        public void Exit() => brain.Mover.Stop();
    }
}
