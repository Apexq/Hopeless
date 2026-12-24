using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.Pathfinding;
using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>
    /// Fısıltı - a melee shadow.
    ///   Devriye (patrol) -> Şüphelen (investigate a noise) -> Kovala (chase) -> Sıçra (warning, leap) -> Sarıl (latch, drain hope)
    ///   Any state -> Kaç (flee) when hit by a light burst or when a lamp lights up its cell.
    ///   Any state -> Sendele (stagger) when hit, -> Dağıl (dissolve) when out of health.
    /// On spotting the player it also calls the whispers around it (pack hunting).
    /// Whispers can never enter light (their PathProfile forbids lit cells), so lamps are safe zones.
    /// </summary>
    public class WhisperBrain : EnemyBrain
    {
        [SerializeField] WhisperConfig config;
        [Tooltip("Whispers Alihan's name when it spots him.")]
        [SerializeField] AudioClip spottedClip;

        [Tooltip("It does not leap through these: walls, doors, glass, furniture.")]
        [SerializeField] LayerMask pounceBlockers;

        public WhisperConfig Config => config;
        public override EnemyConfig BaseConfig => config;

        public WhisperChaseState Chase { get; private set; }
        public WhisperPounceState Pounce { get; private set; }
        public WhisperLatchState Latch { get; private set; }

        public float LatchReadyTime { get; set; }
        float nextPackCall;

        public override bool IsHunting => Machine.Current == Chase || Machine.Current == Pounce || Machine.Current == Latch;
        public override bool IsHolding => Machine.Current == Latch;
        public override float WindupProgress => Machine.Current == Pounce ? Pounce.WindupProgress : 0f;

        protected override void CreateStates()
        {
            Chase = new WhisperChaseState(this);
            Pounce = new WhisperPounceState(this);
            Latch = new WhisperLatchState(this);
        }

        /// <summary>Close enough to attack, with nothing solid in between, and Alihan is not in lamp light.</summary>
        public bool CanPounce(float rangeFactor = 1f)
        {
            Vector2 target = Player.position;
            if (Time.time < LatchReadyTime || Vector2.Distance(Position, target) > config.pounceRange * rangeFactor) return false;
            if (PathGrid.Instance != null && PathGrid.Instance.IsLit(target)) return false;
            return !Physics2D.Linecast(Position, target, pounceBlockers);
        }

        /// <summary>The leap reached him. A dash slips through its hands.</summary>
        public bool CanGrab()
        {
            if (PlayerMotor != null && PlayerMotor.IsDashing) return false;
            if (PlayerHope != null && PlayerHope.IsInvulnerable) return false;
            return Vector2.Distance(Position, Player.position) <= config.latchRange;
        }

        protected override void Update()
        {
            // Lamp switched on over us? Get out of the light first, whatever we were doing.
            if (!IsFleeing && !IsStaggered && !IsDefeated && IsStandingInLight())
            {
                Flee.SetEscapeLight();
                Machine.ChangeState(Flee);
            }
            base.Update();
        }

        public override void OnPlayerSpotted()
        {
            if (!IsHunting) Machine.ChangeState(Chase);
            CallPack();
        }

        /// <summary>
        /// Tells nearby enemies where the player is. Only a whisper that really sees the player calls,
        /// otherwise one call would trigger the next and wake up the whole level.
        /// </summary>
        void CallPack()
        {
            if (!Perception.CanSeePlayer || Time.time < nextPackCall) return;
            nextPackCall = Time.time + config.packCallCooldown;
            // "Alihan!" on the voice channel: it cuts off a whisper, but never a story line or another shout,
            // and two whispers seeing him at once do not shout over each other.
            if (AudioManager.Instance != null && !AudioManager.Instance.IsVoiceBusy(VoicePriority.Shout))
                AudioManager.Instance.PlayVoiceAt(spottedClip, Position, 0.9f, VoicePriority.Shout);
            NoiseSystem.Emit(Position, config.packCallRadius, NoiseType.Alert, gameObject, Perception.PlayerPosition);
        }

        public override void OnFleeFinished()
        {
            // After fleeing we still remember roughly where the player was.
            Perception.ResetAwareness(0.5f);
            Investigate.SetTarget(Perception.LastKnownPlayerPosition);
            Machine.ChangeState(Investigate);
        }

        public override void Repel(Vector2 sourcePosition, float strength)
        {
            if (IsDefeated || !Hurt(Mathf.Max(1, Mathf.RoundToInt(strength)))) return;
            Flee.SetThreat(sourcePosition);
            Machine.ChangeState(Flee);
        }
    }
}
