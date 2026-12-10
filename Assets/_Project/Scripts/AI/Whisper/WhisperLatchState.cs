using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>
    /// Sarıl: cling to the player and drain their hope. The player escapes by dashing
    /// (breaks the hold), a light burst, or reaching lamp light. After maxLatchTime it lets go.
    /// </summary>
    public class WhisperLatchState : IState
    {
        readonly WhisperBrain brain;
        Rigidbody2D body;
        Vector2 offset;
        bool dashed;

        public string Name => "Sarıl";

        public WhisperLatchState(WhisperBrain brain) => this.brain = brain;

        public void Enter()
        {
            body = brain.GetComponent<Rigidbody2D>();
            brain.Mover.Stop();
            brain.Mover.enabled = false;
            body.linearVelocity = Vector2.zero;

            offset = Vector2.ClampMagnitude(brain.Position - (Vector2)brain.Player.position, 0.35f);
            dashed = false;

            if (brain.PlayerMotor != null) brain.PlayerMotor.OnDashStarted += HandleDash;
            if (brain.PlayerStatus != null) brain.PlayerStatus.AddHolder();
            if (brain.PlayerHope != null) brain.PlayerHope.Damage(brain.Config.latchHitDamage);
        }

        void HandleDash(Vector2 _) => dashed = true;

        public void Tick(float dt)
        {
            WhisperConfig cfg = brain.Config;
            Vector2 playerPos = brain.Player.position;

            bool inLight = PathGrid.Instance != null && PathGrid.Instance.IsLit(playerPos);
            if (dashed || inLight || brain.Machine.TimeInState >= cfg.maxLatchTime)
            {
                brain.Flee.SetThreat(playerPos);
                brain.Machine.ChangeState(brain.Flee);
                return;
            }

            body.MovePosition(playerPos + offset);
            brain.Mover.FaceTowards(-offset);
            if (brain.PlayerHope != null) brain.PlayerHope.Damage(cfg.drainPerSecond * dt);
        }

        public void Exit()
        {
            brain.Mover.enabled = true;
            brain.LatchReadyTime = Time.time + brain.Config.latchCooldown;
            if (brain.PlayerMotor != null) brain.PlayerMotor.OnDashStarted -= HandleDash;
            if (brain.PlayerStatus != null) brain.PlayerStatus.RemoveHolder();
        }
    }
}
