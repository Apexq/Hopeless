using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>
    /// Sıçra: the whisper's attack, in three parts the player can read:
    ///   1. warning - it stops one leap away, swells, hisses, and a red ring closes in on it (AttackWarning);
    ///   2. leap    - a fast straight jump. The direction is fixed at take-off, so a dash or a side step avoids it;
    ///   3. miss    - it lands empty-handed and needs a moment: the time to hit back.
    /// If the leap touches Alihan it goes on to Sarıl.
    /// </summary>
    public class WhisperPounceState : IState
    {
        enum Phase { Warning, Leap, Missed }

        readonly WhisperBrain brain;
        readonly Rigidbody2D body;
        Phase phase;
        float timer;
        Vector2 direction;

        public string Name => "Sıçra";
        /// <summary>0..1 during the warning, 0 afterwards.</summary>
        public float WindupProgress => phase == Phase.Warning ? Mathf.Clamp01(timer / brain.Config.pounceWindup) : 0f;

        public WhisperPounceState(WhisperBrain brain)
        {
            this.brain = brain;
            body = brain.GetComponent<Rigidbody2D>();
        }

        public void Enter()
        {
            phase = Phase.Warning;
            timer = 0f;
            brain.Mover.Speed = brain.Config.chaseSpeed;
        }

        public void Tick(float dt)
        {
            timer += dt;
            WhisperConfig cfg = brain.Config;
            Vector2 player = brain.Player.position;

            switch (phase)
            {
                case Phase.Warning:
                    // It keeps its distance to one leap, but follows if he runs: walking away in a
                    // straight line is not enough to be safe.
                    if (Vector2.Distance(brain.Position, player) > cfg.pounceGap) brain.Mover.SetDestination(player);
                    else
                    {
                        brain.Mover.Stop();
                        brain.Mover.FaceTowards(player - brain.Position);
                    }
                    if (timer >= cfg.pounceWindup) TakeOff(player);
                    break;

                case Phase.Leap:
                    body.linearVelocity = direction * cfg.pounceSpeed;
                    if (brain.CanGrab()) brain.Machine.ChangeState(brain.Latch);
                    else if (timer >= cfg.pounceTime) Miss();
                    break;

                case Phase.Missed:
                    body.linearVelocity = Vector2.zero;
                    if (timer >= cfg.missRecovery) brain.Machine.ChangeState(brain.Chase);
                    break;
            }
        }

        void TakeOff(Vector2 player)
        {
            // He got behind something, or into the light, during the warning: call it off.
            if (!brain.CanPounce(1.8f))
            {
                brain.Machine.ChangeState(brain.Chase);
                return;
            }
            if (brain.PlayerMotor != null) player += brain.PlayerMotor.Velocity * brain.Config.pounceLead;
            direction = (player - brain.Position).normalized;
            brain.Mover.FaceTowards(direction);
            brain.Mover.Stop();
            brain.Mover.enabled = false;   // the leap is plain physics, not a walk along a path
            phase = Phase.Leap;
            timer = 0f;
        }

        void Miss()
        {
            phase = Phase.Missed;
            timer = 0f;
        }

        public void Exit()
        {
            body.linearVelocity = Vector2.zero;
            brain.Mover.enabled = true;
        }
    }
}
