using Hopeless.Core;
using UnityEngine;

namespace Hopeless.AI.States
{
    /// <summary>
    /// Sendele: hit by light, the shadow is thrown back and can do nothing for a moment.
    /// This is the player's reward for a hit: the chase, the hold or the throw it was doing is interrupted.
    /// </summary>
    public class StaggerState : IState
    {
        readonly EnemyBrain brain;
        HitInfo hit;

        public string Name => "Sendele";

        public StaggerState(EnemyBrain brain) => this.brain = brain;

        public void SetHit(in HitInfo info) => hit = info;

        public void Enter()
        {
            brain.Mover.Stop();
            Vector2 away = brain.Position - hit.Source;
            if (away.sqrMagnitude < 0.01f) away = -brain.Mover.Facing;   // it was hugging him: push it back the way it came
            brain.Mover.Knock(away.normalized * hit.Knockback, brain.BaseConfig.staggerTime);
            brain.Mover.FaceTowards(hit.Source - brain.Position);
        }

        public void Tick(float dt)
        {
            if (brain.Machine.TimeInState >= brain.BaseConfig.staggerTime) brain.OnStaggerFinished();
        }

        public void Exit() { }
    }
}
