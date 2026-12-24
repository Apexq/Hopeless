using UnityEngine;

namespace Hopeless.AI.Lie
{
    /// <summary>
    /// Atıl: shows itself, shakes for a moment (telegraph), then jumps in a straight line. The direction is fixed when
    /// it leaves the ground, so a dash or a step to the side avoids it. One hit per jump; a wall ends it early.
    /// </summary>
    public class LieLungeState : IState
    {
        readonly LieBrain brain;
        readonly Rigidbody2D body;
        Vector2 direction;
        bool jumping;

        public string Name => "Atıl";
        /// <summary>0..1 while it is getting ready, 0 in the air.</summary>
        public float WindupProgress => jumping ? 0f : Mathf.Clamp01(brain.Machine.TimeInState / brain.Config.windupTime);

        public LieLungeState(LieBrain brain)
        {
            this.brain = brain;
            body = brain.GetComponent<Rigidbody2D>();
        }

        public void Enter()
        {
            jumping = false;
            brain.Mover.Stop();
        }

        public void Tick(float dt)
        {
            LieConfig cfg = brain.Config;
            Vector2 toPlayer = (Vector2)brain.Player.position - brain.Position;
            float airTime = brain.Machine.TimeInState - cfg.windupTime;

            if (!jumping)
            {
                brain.Mover.FaceTowards(toPlayer);
                if (airTime < 0f) return;
                jumping = true;
                direction = toPlayer.normalized;
                brain.Mover.enabled = false;   // the jump is plain physics, not a walk along a path
            }

            body.linearVelocity = direction * cfg.lungeSpeed;
            if (toPlayer.magnitude <= cfg.hitRadius && brain.PlayerHope.Damage(cfg.lungeDamage))
            {
                brain.OnFooled();
                brain.Machine.ChangeState(brain.Tired);
            }
            else if (airTime >= cfg.lungeTime) brain.Machine.ChangeState(brain.Tired);
        }

        public void Exit()
        {
            body.linearVelocity = Vector2.zero;
            brain.Mover.enabled = true;
        }
    }
}
