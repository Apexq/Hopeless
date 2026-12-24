using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>
    /// How a friendly person (or dog) behaves. One asset per kind, tunable in the Inspector:
    ///   Civilian - strolls, talks, steps away from shadows;
    ///   Child    - talks, follows Alihan, hides when a shadow comes near;
    ///   Guard    - patrols, talks, attacks shadows that come near Alihan;
    ///   Dog      - follows Alihan and chases shadows away.
    /// </summary>
    [CreateAssetMenu(menuName = "Hopeless/NPC Config", fileName = "NpcConfig")]
    public class NpcConfig : AgentConfig
    {
        [Header("Routine")]
        public float waypointWaitTime = 2f;
        [Tooltip("Stops and looks at Alihan when he is this close.")]
        public float greetRadius = 2.2f;

        [Header("Talking")]
        [Tooltip("The talk ends if Alihan walks further away than this.")]
        public float talkBreakDistance = 3f;

        [Header("Senses: shadows it can see (range + line of sight)")]
        public float dangerRadius = 3f;
        [Tooltip("Also notices a shadow in disguise (the dog smells it).")]
        public bool seesThroughDisguise;

        [Header("Kork (scared)")]
        public bool fearful = true;
        public float hideDistance = 4f;
        [Tooltip("Seconds without any shadow in sight before it calms down.")]
        public float calmDownTime = 1.5f;

        [Header("Takip et (follow)")]
        public float followDistance = 1.3f;
        [Tooltip("Runs instead of walking when further away than this.")]
        public float runDistance = 3f;

        [Header("Koru (protect)")]
        public bool protects;
        [Tooltip("Only fights while Alihan is this close: it is protecting him, not hunting.")]
        public float careRadius = 9f;
        [Tooltip("Does not go further than this from its post (or from Alihan, when following).")]
        public float leash = 7f;
        public float attackRange = 1.5f;
        [Tooltip("Raises the lamp / growls this long before the hit.")]
        public float windupTime = 0.35f;
        public float attackCooldown = 1.3f;
        public int attackDamage = 1;
        public float attackKnockback = 6f;
    }
}
