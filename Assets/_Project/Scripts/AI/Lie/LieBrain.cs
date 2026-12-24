using Hopeless.Audio;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.AI.Lie
{
    /// <summary>
    /// Yalan - an ambusher. The other shadows come looking for Alihan; this one lets him come.
    ///   Kılık (disguise): lies on the floor and looks like a message from Ece
    ///     -> Atıl (lunge) when he is close and in plain sight -> Yorul (tired) -> Saklan (hide, A*) -> Kılık ...
    ///   Any state -> Sendele / Dağıl when hit, like every shadow.
    /// Hitting it while it is disguised or tired counts double; the Selektör exposes it from a safe distance.
    /// </summary>
    public class LieBrain : EnemyBrain
    {
        [SerializeField] LieConfig config;
        [Tooltip("Things it can not jump through: walls, doors, furniture.")]
        [SerializeField] LayerMask lungeBlockers;
        [SerializeField] AudioClip revealClip;

        [Header("What the voice says when he falls for it")]
        [SerializeField] DespairWhispers whispers;
        [SerializeField] string mockingLine = "Kandırdım seni.";
        [SerializeField] AudioClip mockingClip;

        public LieConfig Config => config;
        public override EnemyConfig BaseConfig => config;

        public LieDisguiseState Disguise { get; private set; }
        public LieLungeState Lunge { get; private set; }
        public LieTiredState Tired { get; private set; }
        public LieHideState Hide { get; private set; }

        public override bool IsHunting => Machine.Current == Lunge;
        public override bool IsDisguised => Machine.Current == Disguise;
        public override float WindupProgress => Machine.Current == Lunge ? Lunge.WindupProgress : 0f;
        protected override bool IsOffGuard => IsDisguised || Machine.Current == Tired;

        protected override void CreateStates()
        {
            Disguise = new LieDisguiseState(this);
            Lunge = new LieLungeState(this);
            Tired = new LieTiredState(this);
            Hide = new LieHideState(this);
        }

        /// <summary>It does not patrol: it is already lying there when the level starts.</summary>
        protected override void Start() => Machine.ChangeState(Disguise);

        public bool CanLunge => Perception.CanSeePlayer && !Physics2D.Linecast(Position, Player.position, lungeBlockers);

        public override void OnPlayerSpotted()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(revealClip, Position);
            Machine.ChangeState(Lunge);
        }

        /// <summary>The lunge reached him.</summary>
        public void OnFooled()
        {
            if (whispers != null && AudioManager.Instance != null && !AudioManager.Instance.IsVoiceBusy(VoicePriority.Story))
                whispers.Say(mockingLine, mockingClip, 0.8f, 0f);
        }

        // Found out: it never fights on, it looks for a new place to lie.
        public override void OnStaggerFinished() => Machine.ChangeState(Hide);

        public override void Repel(Vector2 sourcePosition, float strength)
        {
            if (IsDefeated || !Hurt(Mathf.Max(1, Mathf.RoundToInt(strength)))) return;
            Machine.ChangeState(Hide);
        }
    }
}
