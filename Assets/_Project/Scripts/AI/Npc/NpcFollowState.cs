using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>Takip et: stay a few steps behind Alihan along an A* path; run when he gets far ahead.</summary>
    public class NpcFollowState : IState
    {
        readonly NpcBrain brain;

        public string Name => "Takip et";

        public NpcFollowState(NpcBrain brain) => this.brain = brain;

        public void Enter() { }

        public void Tick(float dt)
        {
            if (brain.TryArrive()) return;

            float distance = brain.DistanceToPlayer;
            if (distance <= brain.Config.followDistance)
            {
                brain.Mover.Stop();
                brain.Mover.FaceTowards(brain.PlayerPosition - brain.Position);
            }
            else if (distance > brain.Config.followDistance + 0.4f)   // a small gap, so it does not start and stop all the time
            {
                brain.Mover.Speed = distance > brain.Config.runDistance ? brain.Config.chaseSpeed : brain.Config.patrolSpeed;
                brain.Mover.SetDestination(brain.PlayerPosition);
            }
        }

        public void Exit() => brain.Mover.Stop();
    }
}
