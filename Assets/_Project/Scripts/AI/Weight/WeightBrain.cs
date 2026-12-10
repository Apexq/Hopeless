using Hopeless.Core;
using UnityEngine;

namespace Hopeless.AI.Weight
{
    /// <summary>
    /// Ağırlık - a ranged shadow.
    ///   Devriye -> Şüphelen -> Mesafe Koru (find a spot at a good distance with line of sight)
    ///   -> Fırlat (wind up, then throw a dark thought) -> back to Mesafe Koru.
    ///   Light bursts hurt it; at low health it flees and calls nearby whispers to the player.
    /// </summary>
    [RequireComponent(typeof(EnemyHealth))]
    public class WeightBrain : EnemyBrain
    {
        [SerializeField] WeightConfig config;
        [SerializeField] DarkThoughtProjectile projectilePrefab;
        [SerializeField] Transform firePoint;
        [SerializeField] AudioClip fireClip;
        [SerializeField] AudioClip hurtClip;
        [SerializeField] AudioClip alertClip;

        public WeightConfig Config => config;
        public override EnemyConfig BaseConfig => config;
        public EnemyHealth Health { get; private set; }

        public WeightKeepDistanceState KeepDistance { get; private set; }
        public WeightAttackState Attack { get; private set; }

        public float NextFireTime { get; set; }
        public DarkThoughtProjectile ProjectilePrefab => projectilePrefab;
        public Vector2 FirePoint => firePoint != null ? (Vector2)firePoint.position : Position;
        public AudioClip FireClip => fireClip;

        public override bool IsHunting => Machine.Current == KeepDistance || Machine.Current == Attack;

        float regenTimer;

        protected override void Awake()
        {
            Health = GetComponent<EnemyHealth>();
            base.Awake();
            Health.SetMax(config.maxHealth);
        }

        protected override void CreateStates()
        {
            KeepDistance = new WeightKeepDistanceState(this);
            Attack = new WeightAttackState(this);
        }

        protected override void Update()
        {
            base.Update();

            // Slowly recover while not in a fight.
            bool fighting = Machine.Current == KeepDistance || Machine.Current == Attack;
            if (!fighting && Health.Current < Health.Max)
            {
                regenTimer += Time.deltaTime;
                if (regenTimer >= config.healthRegenInterval) { regenTimer = 0f; Health.Heal(1); }
            }
            else regenTimer = 0f;
        }

        public override void OnPlayerSpotted()
        {
            if (Machine.Current != KeepDistance && Machine.Current != Attack)
                Machine.ChangeState(KeepDistance);
        }

        public override void Repel(Vector2 sourcePosition, float strength)
        {
            Health.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(strength)));
            if (Audio.AudioManager.Instance != null) Audio.AudioManager.Instance.PlaySfxAt(hurtClip, Position);

            // Getting hit tells it exactly where the player is.
            Perception.ForceAlert(sourcePosition);

            if (Health.Current <= config.fleeAtHealth)
            {
                CallForHelp(sourcePosition);
                Flee.SetThreat(sourcePosition);
                Machine.ChangeState(Flee);
            }
            else
            {
                Machine.ChangeState(KeepDistance);
            }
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
