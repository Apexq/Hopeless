using System;
using Hopeless.AI.States;
using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using Hopeless.Player;
using Hopeless.World;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// Shared base of every enemy: owns the state machine, senses (Perception2D) and legs (GridMover).
    /// Shared states (Patrol, Investigate, Flee, Stagger, Defeated) ask the brain what to do on key events
    /// through the virtual On... methods, so each enemy type can react in its own way.
    /// Damage comes in through two interfaces: IDamageable (a hit) and IRepellable (the Selektör).
    /// </summary>
    [RequireComponent(typeof(Perception2D), typeof(GridMover), typeof(EnemyHealth))]
    public abstract class EnemyBrain : MonoBehaviour, IRepellable, IDamageable
    {
        [Header("Player (assigned by the level builder, never searched at runtime)")]
        [SerializeField] Transform player;
        [SerializeField] HopeSystem playerHope;
        [SerializeField] PlayerLight playerLight;
        [SerializeField] PlayerMotor playerMotor;
        [SerializeField] PlayerStatusEffects playerStatus;

        [Header("Patrol route (optional)")]
        [SerializeField] Vector2[] patrolPoints;

        [Header("Being hurt")]
        [SerializeField] AudioClip hurtClip;
        [SerializeField] AudioClip defeatClip;
        [SerializeField] HopeSpark sparkPrefab;

        public Perception2D Perception { get; private set; }
        public GridMover Mover { get; private set; }
        public EnemyHealth Health { get; private set; }
        public StateMachine Machine { get; } = new StateMachine();

        public Transform Player => player;
        public HopeSystem PlayerHope => playerHope;
        public PlayerMotor PlayerMotor => playerMotor;
        public PlayerStatusEffects PlayerStatus => playerStatus;
        public Vector2 Position => transform.position;
        public Vector2 Home { get; private set; }
        public Vector2[] PatrolPoints => patrolPoints;
        public string CurrentStateName => Machine.Current != null ? Machine.Current.Name : "-";

        public abstract EnemyConfig BaseConfig { get; }

        // Simple questions the visuals/audio can ask without knowing the concrete states.
        public bool IsPatrolling => Machine.Current == Patrol;
        public bool IsInvestigating => Machine.Current == Investigate;
        public bool IsFleeing => Machine.Current == Flee;
        public bool IsStaggered => Machine.Current == Stagger;
        public bool IsDefeated => Machine.Current == Defeated;
        /// <summary>Actively going after the player (chase, keep distance, attack, latch).</summary>
        public abstract bool IsHunting { get; }
        /// <summary>Currently holding on to the player (whisper latch).</summary>
        public virtual bool IsHolding => false;
        /// <summary>Looks like something harmless right now (the Lie), so people do not notice it.</summary>
        public virtual bool IsDisguised => false;
        /// <summary>0..1 while it is getting ready to attack: the visuals swell as a warning.</summary>
        public virtual float WindupProgress => 0f;
        /// <summary>A hit from Alihan now counts surpriseMultiplier times.</summary>
        protected virtual bool IsOffGuard => IsPatrolling && !Perception.IsAlerted;

        // Shared states every enemy has.
        public PatrolState Patrol { get; private set; }
        public InvestigateState Investigate { get; private set; }
        public FleeState Flee { get; private set; }
        public StaggerState Stagger { get; private set; }
        public DefeatedState Defeated { get; private set; }

        /// <summary>Out of health; it is dissolving now.</summary>
        public event Action<EnemyBrain> OnDefeated;

        float regenTimer;

        protected virtual void Awake()
        {
            Perception = GetComponent<Perception2D>();
            Mover = GetComponent<GridMover>();
            Health = GetComponent<EnemyHealth>();
            Home = transform.position;

            Perception.Initialize(BaseConfig, player, playerLight);
            Mover.Initialize(BaseConfig);
            Health.SetMax(BaseConfig.maxHealth);

            Patrol = new PatrolState(this);
            Investigate = new InvestigateState(this);
            Flee = new FleeState(this);
            Stagger = new StaggerState(this);
            Defeated = new DefeatedState(this);
            CreateStates();
        }

        protected virtual void Start() => Machine.ChangeState(Patrol);

        /// <summary>Create the enemy-specific states here.</summary>
        protected abstract void CreateStates();

        protected virtual void Update()
        {
            if (player == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Perception.Facing = Mover.Facing;
            Perception.Tick(dt);
            Machine.Tick(dt);
            Recover(dt);
        }

        /// <summary>Stands still and only watches, for a story scene (Ece's door). It lets go of Alihan first.</summary>
        public void Freeze()
        {
            if (!enabled || IsDefeated) return;
            Machine.ChangeState(Patrol);
            Mover.Stop();
            Mover.enabled = false;
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            enabled = false;
        }

        /// <summary>Slowly heals while nobody is fighting it.</summary>
        void Recover(float dt)
        {
            if (IsHunting || IsStaggered || IsDefeated || Health.Current >= Health.Max) { regenTimer = 0f; return; }
            regenTimer += dt;
            if (regenTimer < BaseConfig.healthRegenInterval) return;
            regenTimer = 0f;
            Health.Heal(1);
        }

        // ---------- being hurt ----------

        /// <summary>
        /// IDamageable: hit by Alihan's lamp, the watchman or the dog. Hurt, thrown back (Sendele), and at zero
        /// health it dissolves (Dağıl). A hit it did not see coming counts more: sneaking up is worth it.
        /// </summary>
        public bool TakeHit(in HitInfo hit)
        {
            if (IsDefeated) return false;
            bool surprised = hit.FromPlayer && IsOffGuard;
            if (!Hurt(hit.Damage * (surprised ? BaseConfig.surpriseMultiplier : 1))) return true;

            if (hit.FromPlayer) Perception.ForceAlert(hit.Source);   // now it knows exactly where he is
            Stagger.SetHit(hit);
            Machine.ChangeState(Stagger);
            return true;
        }

        /// <summary>Takes health away. Returns true if it survived, otherwise it is dissolving now.</summary>
        protected bool Hurt(int damage)
        {
            Health.TakeDamage(damage);
            bool alive = Health.Current > 0;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(alive ? hurtClip : defeatClip, Position);
            if (alive) return true;

            Machine.ChangeState(Defeated);
            if (sparkPrefab != null)
                Instantiate(sparkPrefab, transform.position, Quaternion.identity).Launch(playerHope, BaseConfig.hopeDrop);
            OnDefeated?.Invoke(this);
            return false;
        }

        // ---------- decisions the shared states delegate to the concrete enemy ----------

        /// <summary>Awareness reached 1: the enemy is sure it has seen the player.</summary>
        public abstract void OnPlayerSpotted();

        /// <summary>A noise worth checking was heard while patrolling / investigating.</summary>
        public virtual void OnNoiseHeard(NoiseEvent noise)
        {
            if (noise.Type == NoiseType.Alert) Perception.ForceAlert(noise.InterestPoint);
            Investigate.SetTarget(noise.InterestPoint);
            if (Machine.Current != Investigate) Machine.ChangeState(Investigate);
        }

        /// <summary>Investigation finished without finding anyone.</summary>
        public virtual void OnInvestigationFinished() => Machine.ChangeState(Patrol);

        /// <summary>Fleeing finished.</summary>
        public virtual void OnFleeFinished() => Machine.ChangeState(Patrol);

        /// <summary>Back on its feet after a hit: by default, go after whoever it knows about.</summary>
        public virtual void OnStaggerFinished()
        {
            if (KnowsPlayer) OnPlayerSpotted();
            else Machine.ChangeState(Patrol);
        }

        /// <summary>Alerted, or saw / was hit by the player less than a second ago.</summary>
        protected bool KnowsPlayer => Perception.IsAlerted || Perception.TimeSinceSeen < 1f;

        /// <summary>Light burst (IRepellable).</summary>
        public abstract void Repel(Vector2 sourcePosition, float strength);

        /// <summary>Shared helper used by patrol and investigate: react to what the senses report.</summary>
        public bool HandleSenses()
        {
            if (Perception.IsAlerted)
            {
                OnPlayerSpotted();
                return true;
            }

            if (Perception.TryConsumeNoise(out NoiseEvent noise))
            {
                OnNoiseHeard(noise);
                return true;
            }
            return false;
        }

        protected bool IsStandingInLight()
        {
            PathGrid grid = PathGrid.Instance;
            return grid != null && grid.IsLit(Position);
        }

#if UNITY_EDITOR
        protected virtual void OnDrawGizmos()
        {
            // State label above the enemy, handy for the demo and for debugging.
            var style = new GUIStyle { normal = { textColor = Color.white }, fontSize = 11 };
            UnityEditor.Handles.Label(transform.position + Vector3.up * 0.8f, CurrentStateName, style);

            if (patrolPoints == null) return;
            Gizmos.color = new Color(0.5f, 0.8f, 1f, 0.6f);
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                Gizmos.DrawWireSphere(patrolPoints[i], 0.15f);
                Gizmos.DrawLine(patrolPoints[i], patrolPoints[(i + 1) % patrolPoints.Length]);
            }
        }
#endif
    }
}
