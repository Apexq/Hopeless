using Hopeless.Audio;
using Hopeless.Core;
using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>
    /// Fısıltı - a melee shadow.
    ///   Devriye (patrol) -> Şüphelen (investigate a noise) -> Kovala (chase) -> Sarıl (latch, drain hope)
    ///   Any state -> Kaç (flee) when hit by a light burst or when a lamp lights up its cell.
    /// On spotting the player it also calls the whispers around it (pack hunting).
    /// Whispers can never enter light (their PathProfile forbids lit cells), so lamps are safe zones.
    /// </summary>
    public class WhisperBrain : EnemyBrain
    {
        [SerializeField] WhisperConfig config;
        [Tooltip("Whispers Alihan's name when it spots him.")]
        [SerializeField] AudioClip spottedClip;

        public WhisperConfig Config => config;
        public override EnemyConfig BaseConfig => config;

        public WhisperChaseState Chase { get; private set; }
        public WhisperLatchState Latch { get; private set; }

        public float LatchReadyTime { get; set; }
        float nextPackCall;

        public override bool IsHunting => Machine.Current == Chase || Machine.Current == Latch;
        public override bool IsHolding => Machine.Current == Latch;

        protected override void CreateStates()
        {
            Chase = new WhisperChaseState(this);
            Latch = new WhisperLatchState(this);
        }

        protected override void Update()
        {
            // Lamp switched on over us? Get out of the light first, whatever we were doing.
            if (Machine.Current != Flee && IsStandingInLight())
            {
                Flee.SetEscapeLight();
                Machine.ChangeState(Flee);
            }
            base.Update();
        }

        public override void OnPlayerSpotted()
        {
            if (Machine.Current != Chase) Machine.ChangeState(Chase);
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
            Flee.SetThreat(sourcePosition);
            Machine.ChangeState(Flee);
        }
    }
}
