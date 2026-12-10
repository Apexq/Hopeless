using Hopeless.Core;
using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>
    /// Fısıltı - a melee shadow.
    ///   Devriye (patrol) -> Şüphelen (investigate a noise) -> Kovala (chase) -> Sarıl (latch, drain hope)
    ///   Any state -> Kaç (flee) when hit by a light burst or when a lamp lights up its cell.
    /// Whispers can never enter light (their PathProfile forbids lit cells), so lamps are safe zones.
    /// </summary>
    public class WhisperBrain : EnemyBrain
    {
        [SerializeField] WhisperConfig config;

        public WhisperConfig Config => config;
        public override EnemyConfig BaseConfig => config;

        public WhisperChaseState Chase { get; private set; }
        public WhisperLatchState Latch { get; private set; }

        public float LatchReadyTime { get; set; }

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
