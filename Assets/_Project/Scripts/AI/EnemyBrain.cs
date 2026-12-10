using Hopeless.AI.States;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Pathfinding;
using Hopeless.Player;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>
    /// Shared base of every enemy: owns the state machine, senses (Perception2D) and legs (EnemyMover).
    /// Shared states (Patrol, Investigate, Flee) ask the brain what to do on key events
    /// through the virtual On... methods, so each enemy type can react in its own way.
    /// </summary>
    [RequireComponent(typeof(Perception2D), typeof(EnemyMover))]
    public abstract class EnemyBrain : MonoBehaviour, IRepellable
    {
        [Header("Player (assigned by the level builder, never searched at runtime)")]
        [SerializeField] Transform player;
        [SerializeField] HopeSystem playerHope;
        [SerializeField] PlayerLight playerLight;
        [SerializeField] PlayerMotor playerMotor;
        [SerializeField] PlayerStatusEffects playerStatus;

        [Header("Patrol route (optional)")]
        [SerializeField] Vector2[] patrolPoints;

        public Perception2D Perception { get; private set; }
        public EnemyMover Mover { get; private set; }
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
        /// <summary>Actively going after the player (chase, keep distance, attack, latch).</summary>
        public abstract bool IsHunting { get; }
        /// <summary>Currently holding on to the player (whisper latch).</summary>
        public virtual bool IsHolding => false;

        // Shared states every enemy has.
        public PatrolState Patrol { get; private set; }
        public InvestigateState Investigate { get; private set; }
        public FleeState Flee { get; private set; }

        protected virtual void Awake()
        {
            Perception = GetComponent<Perception2D>();
            Mover = GetComponent<EnemyMover>();
            Home = transform.position;

            Perception.Initialize(BaseConfig, player, playerLight);
            Mover.Initialize(BaseConfig);

            Patrol = new PatrolState(this);
            Investigate = new InvestigateState(this);
            Flee = new FleeState(this);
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
