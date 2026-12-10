using Hopeless.Audio;
using UnityEngine;

namespace Hopeless.AI.Weight
{
    /// <summary>
    /// Fırlat: stop, wind up (a visible telegraph), then throw a dark thought at where the player
    /// is heading. Returns to Mesafe Koru afterwards.
    /// </summary>
    public class WeightAttackState : IState
    {
        readonly WeightBrain brain;
        bool fired;

        public string Name => "Fırlat";

        /// <summary>0..1 progress of the wind-up, used by the visuals to make the eye glow.</summary>
        public float WindupProgress { get; private set; }

        public WeightAttackState(WeightBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Stop();
            fired = false;
            WindupProgress = 0f;
        }

        public void Tick(float dt)
        {
            WeightConfig cfg = brain.Config;
            brain.Mover.FaceTowards(brain.Perception.PlayerPosition - brain.Position);

            if (!fired)
            {
                WindupProgress = Mathf.Clamp01(brain.Machine.TimeInState / cfg.windupTime);
                if (WindupProgress >= 1f)
                {
                    Fire();
                    fired = true;
                }
                return;
            }

            // Short recovery after the throw.
            if (brain.Machine.TimeInState >= cfg.windupTime + 0.3f)
                brain.Machine.ChangeState(brain.KeepDistance);
        }

        void Fire()
        {
            WeightConfig cfg = brain.Config;
            Vector2 target = brain.Perception.PlayerPosition;

            // Lead the target: aim where the player will be when the projectile arrives.
            if (brain.PlayerMotor != null)
            {
                float flightTime = Vector2.Distance(brain.FirePoint, target) / cfg.projectileSpeed;
                target += brain.PlayerMotor.Velocity * flightTime * cfg.aimPrediction;
            }

            Vector2 direction = (target - brain.FirePoint).normalized;
            if (brain.ProjectilePrefab != null)
            {
                DarkThoughtProjectile p = Object.Instantiate(brain.ProjectilePrefab, brain.FirePoint, Quaternion.identity);
                p.Launch(direction * cfg.projectileSpeed, cfg.projectileDamage, cfg.heavinessDuration, brain.gameObject);
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(brain.FireClip, brain.Position);
            brain.NextFireTime = Time.time + cfg.fireCooldown;
            WindupProgress = 0f;
        }

        public void Exit() => WindupProgress = 0f;
    }
}
