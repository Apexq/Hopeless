using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>
    /// Kovala: run at the player along an A* path. If the player is out of sight, go to the last
    /// known position; if they stay hidden for memoryDuration, start investigating.
    /// If the player stands in lamp light the whisper can't follow: it lurks at the edge and
    /// eventually gives up.
    /// </summary>
    public class WhisperChaseState : IState
    {
        readonly WhisperBrain brain;
        float lurkTimer;

        public string Name => "Kovala";

        public WhisperChaseState(WhisperBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Speed = brain.Config.chaseSpeed;
            lurkTimer = 0f;
        }

        public void Tick(float dt)
        {
            Perception2D senses = brain.Perception;
            WhisperConfig cfg = brain.Config;

            // Lost them?
            if (!senses.CanSeePlayer && senses.TimeSinceSeen > cfg.memoryDuration)
            {
                brain.Investigate.SetTarget(senses.LastKnownPlayerPosition);
                brain.Machine.ChangeState(brain.Investigate);
                return;
            }

            // Player hiding in the light: wait at the edge.
            PathGrid grid = PathGrid.Instance;
            bool playerInLight = grid != null && grid.IsLit(senses.PlayerPosition);
            lurkTimer = playerInLight ? lurkTimer + dt : 0f;
            if (lurkTimer > cfg.lurkGiveUpTime)
            {
                senses.ResetAwareness(0.4f);
                brain.Investigate.SetTarget(brain.Position);
                brain.Machine.ChangeState(brain.Investigate);
                return;
            }

            brain.Mover.SetDestination(senses.CanSeePlayer ? InterceptPoint() : senses.LastKnownPlayerPosition);

            if (senses.CanSeePlayer && CanGrab())
                brain.Machine.ChangeState(brain.Latch);
        }

        /// <summary>
        /// Aim a little ahead of a running player instead of at their back. The lead shrinks when close,
        /// and is dropped if it points into a wall.
        /// </summary>
        Vector2 InterceptPoint()
        {
            Vector2 player = brain.Perception.PlayerPosition;
            PathGrid grid = PathGrid.Instance;
            if (brain.PlayerMotor == null || grid == null) return player;

            float lead = brain.Config.interceptTime * Mathf.Clamp01(brain.Perception.DistanceToPlayer / 3f);
            Vector2 ahead = player + Vector2.ClampMagnitude(brain.PlayerMotor.Velocity, 5f) * lead;
            return grid.IsAllowed(grid.WorldToCell(ahead), brain.Mover.Profile) ? ahead : player;
        }

        bool CanGrab()
        {
            if (Time.time < brain.LatchReadyTime) return false;
            if (brain.PlayerMotor != null && brain.PlayerMotor.IsDashing) return false;
            if (brain.PlayerHope != null && brain.PlayerHope.IsInvulnerable) return false;
            return brain.Perception.DistanceToPlayer <= brain.Config.latchRange;
        }

        public void Exit() { }
    }
}
