using System;
using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.UI;
using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>
    /// A friendly person in the night (or the dog). Uses the same StateMachine, GridMover and A* as the shadows:
    ///   Gezin (routine)  -> Konuş (talk) when Alihan presses E
    ///   Konuş            -> Takip et (follow) for those who come along, otherwise back to Gezin
    ///   any state        -> Kork (scared) or Koru (protect) when a shadow comes near, depending on NpcConfig
    /// Who it is and what it says is set per person; how it behaves is in the NpcConfig asset.
    /// </summary>
    [RequireComponent(typeof(GridMover), typeof(NpcSenses))]
    public class NpcBrain : MonoBehaviour, IInteractable
    {
        [SerializeField] NpcConfig config;

        [Header("Who")]
        [SerializeField] string displayName = "Komşu";
        [SerializeField] string talkPrompt = "Konuş";
        [SerializeField, TextArea] string[] lines;
        [Tooltip("Said when you talk to them again.")]
        [SerializeField, TextArea] string repeatLine;
        [Tooltip("A short shout when a shadow comes near (scared or protecting).")]
        [SerializeField] string alarmLine;
        [Tooltip("Hope for listening to the end, once.")]
        [SerializeField] float hopeGift = 10f;

        [Header("What they do")]
        [SerializeField] Vector2[] route;
        [SerializeField] bool followsAfterTalk;
        [Tooltip("Optional: where a follower wants to go.")]
        [SerializeField] bool hasGoal;
        [SerializeField] Vector2 goal;
        [SerializeField] float goalRadius = 2.5f;
        [SerializeField, TextArea] string arrivalLine;
        [SerializeField] float arrivalGift = 20f;

        [Header("Wiring")]
        [SerializeField] Transform player;
        [SerializeField] HopeSystem playerHope;
        [SerializeField] SpeechBubble bubble;
        [SerializeField] float bubbleHeight = 1.5f;
        [SerializeField] AudioClip voiceClip;
        [SerializeField] AudioClip actClip;

        public NpcConfig Config => config;
        public GridMover Mover { get; private set; }
        public NpcSenses Senses { get; private set; }
        public StateMachine Machine { get; } = new StateMachine();
        public Vector2 Position => transform.position;
        public Vector2 PlayerPosition => player.position;
        public float DistanceToPlayer => Vector2.Distance(Position, player.position);
        public Vector2 Home { get; private set; }
        public Vector2[] Route => route;
        public string DisplayName => displayName;
        public string CurrentStateName => Machine.Current != null ? Machine.Current.Name : "-";
        public bool IsScared => Machine.Current == Scared;
        public bool IsProtecting => Machine.Current == Protect;

        /// <summary>The lines are finished (from then on only repeatLine).</summary>
        public bool HasTalked { get; private set; }
        /// <summary>Comes along with Alihan.</summary>
        public bool IsFollowing { get; private set; }

        public NpcRoutineState Routine { get; private set; }
        public NpcTalkState Talk { get; private set; }
        public NpcFollowState Follow { get; private set; }
        public NpcScaredState Scared { get; private set; }
        public NpcProtectState Protect { get; private set; }

        /// <summary>It hit a shadow (the visuals flash the lamp).</summary>
        public event Action OnAct;

        // ---------- IInteractable ----------
        // A follower stands right next to Alihan all the time, so it must not take the E key away from doors and lamps.
        public bool CanInteract => !IsFollowing && (Machine.Current == Routine || Machine.Current == Talk);
        public string Prompt => Machine.Current == Talk ? "Devam" : talkPrompt;

        public void Interact(GameObject interactor)
        {
            if (Machine.Current == Talk) Talk.Next();
            else if (CanInteract) Machine.ChangeState(Talk);
        }

        void Awake()
        {
            Mover = GetComponent<GridMover>();
            Senses = GetComponent<NpcSenses>();
            Mover.Initialize(config);
            Home = transform.position;
            Routine = new NpcRoutineState(this);
            Talk = new NpcTalkState(this);
            Follow = new NpcFollowState(this);
            Scared = new NpcScaredState(this);
            Protect = new NpcProtectState(this);
        }

        void Start() => Machine.ChangeState(Routine);

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || player == null) return;

            Senses.Tick(config.dangerRadius, config.seesThroughDisguise, dt);
            ReactToDanger();
            Machine.Tick(dt);
        }

        /// <summary>A shadow in sight interrupts everything else: the brave attack it, the others hide.</summary>
        void ReactToDanger()
        {
            if (Senses.Threat == null || IsScared || IsProtecting) return;
            IState reaction = config.protects ? (ShouldProtect() ? Protect : null) : config.fearful ? Scared : (IState)null;
            if (reaction == null) return;
            Machine.ChangeState(reaction);
            Bark(alarmLine);
        }

        /// <summary>Is there a shadow near its post (or near Alihan, when following), and is Alihan around to protect?</summary>
        public bool ShouldProtect()
        {
            EnemyBrain threat = Senses.Threat;
            if (threat == null || DistanceToPlayer > config.careRadius) return false;
            Vector2 post = IsFollowing ? PlayerPosition : Home;
            return Vector2.Distance(threat.Position, post) <= config.leash;
        }

        /// <summary>Danger over: carry on with what it was doing.</summary>
        public void ReturnToNormal() => Machine.ChangeState(IsFollowing ? Follow : (IState)Routine);

        // ---------- used by the states ----------

        /// <summary>The line to say now, or null when there is nothing left to say.</summary>
        public string LineAt(int index)
        {
            if (HasTalked) return index == 0 ? repeatLine : null;
            return lines != null && index < lines.Length ? lines[index] : null;
        }

        public void Say(string text, float seconds)
        {
            if (bubble == null || string.IsNullOrEmpty(text)) return;
            bubble.Show(transform, $"<size=20><color=#7a5a1e>{displayName}</color></size>\n{text}", seconds, bubbleHeight);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(voiceClip, Position, 0.5f, 0.04f);
        }

        /// <summary>A short shout; never replaces a bubble that is being read.</summary>
        void Bark(string text)
        {
            if (bubble != null && !bubble.IsShowing) Say(text, 1.4f);
        }

        public void StopTalking() { if (bubble != null) bubble.HideFor(transform); }

        /// <summary>Heard to the end. The first time it helps: talking to someone is where hope comes from.</summary>
        public void FinishTalk()
        {
            if (!HasTalked)
            {
                HasTalked = true;
                playerHope.Add(hopeGift);
                IsFollowing = followsAfterTalk;
            }
            ReturnToNormal();
        }

        /// <summary>Called by Follow: the one who came along is where they wanted to be.</summary>
        public bool TryArrive()
        {
            if (!hasGoal || Vector2.Distance(Position, goal) > goalRadius) return false;
            IsFollowing = false;
            Home = goal;
            route = null;
            repeatLine = arrivalLine;
            playerHope.Add(arrivalGift);
            Say(arrivalLine, 6f);
            Machine.ChangeState(Routine);
            return true;
        }

        public void Strike(EnemyBrain enemy)
        {
            enemy.TakeHit(new HitInfo(config.attackDamage, Position, config.attackKnockback, fromPlayer: false));
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfxAt(actClip, Position, 0.9f);
            OnAct?.Invoke();
        }

        void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Gizmos.color = new Color(0.4f, 1f, 0.9f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, config.dangerRadius);
            if (hasGoal) Gizmos.DrawWireSphere(goal, goalRadius);
        }
    }
}
