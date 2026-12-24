using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>
    /// Koru: run at the shadow, raise the lamp (a short wind-up), hit it, wait, again. Stops when the shadow is
    /// gone, too far from its post, or Alihan has left (NpcBrain.ShouldProtect).
    /// </summary>
    public class NpcProtectState : IState
    {
        readonly NpcBrain brain;
        float windup;
        float readyAt;

        public string Name => "Koru";
        public bool IsWindingUp => windup > 0f;

        public NpcProtectState(NpcBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.Config.chaseSpeed;
            windup = 0f;
        }

        public void Tick(float dt)
        {
            if (!brain.ShouldProtect())
            {
                // The senses blink for a moment when the shadow passes behind something: do not give up at once.
                if (brain.Senses.TimeSinceThreat > brain.Config.calmDownTime || brain.Senses.Threat != null) brain.ReturnToNormal();
                return;
            }

            EnemyBrain threat = brain.Senses.Threat;
            Vector2 to = threat.Position - brain.Position;
            if (to.magnitude > brain.Config.attackRange)
            {
                windup = 0f;
                brain.Mover.SetDestination(threat.Position);
                return;
            }

            brain.Mover.Stop();
            brain.Mover.FaceTowards(to);
            if (Time.time < readyAt) return;
            windup += dt;
            if (windup < brain.Config.windupTime) return;

            windup = 0f;
            readyAt = Time.time + brain.Config.attackCooldown;
            brain.Strike(threat);
        }

        public void Exit() => brain.Mover.Stop();
    }
}
