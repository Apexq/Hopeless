using Hopeless.Core;
using UnityEngine;

namespace Hopeless.AI.Weight
{
    /// <summary>
    /// Ağırlık - a ranged shadow.
    ///   Devriye -> Şüphelen -> Mesafe Koru (find a spot at a good distance with line of sight)
    ///   -> Fırlat (wind up, then throw a dark thought) -> back to Mesafe Koru.
    ///   Hits and light bursts hurt it; at low health it flees and calls nearby whispers to the player.
    /// </summary>
    public class WeightBrain : EnemyBrain
    {
        [SerializeField] WeightConfig config;
        [SerializeField] DarkThoughtProjectile projectilePrefab;
        [SerializeField] Transform firePoint;
        [SerializeField] AudioClip fireClip;
        [SerializeField] AudioClip alertClip;

        public WeightConfig Config => config;
        public override EnemyConfig BaseConfig => config;

        public WeightKeepDistanceState KeepDistance { get; private set; }
        public WeightAttackState Attack { get; private set; }

        public float NextFireTime { get; set; }
        public DarkThoughtProjectile ProjectilePrefab => projectilePrefab;
        public Vector2 FirePoint => firePoint != null ? (Vector2)firePoint.position : Position;
        public AudioClip FireClip => fireClip;

        public override float WindupProgress => Machine.Current == Attack ? Attack.WindupProgress : 0f;
        public override bool IsHunting => Machine.Current == KeepDistance || Machine.Current == Attack;

        protected override void CreateStates()
        {
            KeepDistance = new WeightKeepDistanceState(this);
            Attack = new WeightAttackState(this);
        }

        public override void OnPlayerSpotted()
        {
            if (Machine.Current != KeepDistance && Machine.Current != Attack)
                Machine.ChangeState(KeepDistance);
        }

        public override void Repel(Vector2 sourcePosition, float strength)
        {
            if (IsDefeated || !Hurt(Mathf.Max(1, Mathf.RoundToInt(strength)))) return;

            // Getting hit tells it exactly where the player is.
            Perception.ForceAlert(sourcePosition);
            FightOrFlee(sourcePosition);
        }

        public override void OnStaggerFinished()
        {
            if (KnowsPlayer) FightOrFlee(Perception.LastKnownPlayerPosition);
            else Machine.ChangeState(Patrol);
        }

        /// <summary>After being hurt: at low health call for help and run, otherwise keep fighting from a distance.</summary>
        void FightOrFlee(Vector2 playerPosition)
        {
            if (Health.Current > config.fleeAtHealth) { Machine.ChangeState(KeepDistance); return; }
            CallForHelp(playerPosition);
            Flee.SetThreat(playerPosition);
            Machine.ChangeState(Flee);
        }

        /// <summary>Alert noise: nearby enemies investigate the player's position.</summary>
        public void CallForHelp(Vector2 playerPosition)
        {
            NoiseSystem.Emit(Position, config.alertRadius, NoiseType.Alert, gameObject, playerPosition);
            if (Audio.AudioManager.Instance != null) Audio.AudioManager.Instance.PlaySfxAt(alertClip, Position);
        }

        public override void OnFleeFinished()
        {
            Perception.ResetAwareness(0.3f);
            Machine.ChangeState(Patrol);
        }
    }
}
