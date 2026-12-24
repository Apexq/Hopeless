using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>Tuning for the Whisper (Fısıltı): a shadow that hunts you and drains your hope when it holds you.</summary>
    [CreateAssetMenu(menuName = "Hopeless/Enemies/Whisper Config", fileName = "WhisperConfig")]
    public class WhisperConfig : EnemyConfig
    {
        [Header("Pounce (the attack)")]
        [Tooltip("Starts its attack from this far away.")]
        public float pounceRange = 2.2f;
        [Tooltip("Length of the warning (red ring) before it leaps.")]
        public float pounceWindup = 0.5f;
        [Tooltip("Stops this far away during the warning, so there is a gap to dodge in. Follows if he runs.")]
        public float pounceGap = 1.6f;
        public float pounceSpeed = 8f;
        public float pounceTime = 0.42f;
        [Tooltip("Aims this many seconds ahead of a running player.")]
        public float pounceLead = 0.06f;
        [Tooltip("Helpless for this long after a miss.")]
        public float missRecovery = 0.55f;

        [Header("Latch (holding the player)")]
        public float latchRange = 0.6f;
        [Tooltip("Hope lost the moment it grabs you.")]
        public float latchHitDamage = 18f;
        public float drainPerSecond = 18f;
        [Tooltip("Lets go by itself after this long.")]
        public float maxLatchTime = 3.5f;
        [Tooltip("Can't grab again for this long after letting go.")]
        public float latchCooldown = 2f;

        [Header("Pack hunting")]
        [Tooltip("When it spots the player it calls other enemies within this radius.")]
        public float packCallRadius = 7f;
        public float packCallCooldown = 8f;
        [Tooltip("Runs to where the player will be this many seconds from now, to cut them off.")]
        public float interceptTime = 0.45f;

        [Header("Light")]
        [Tooltip("If the player stays inside lamp light this long, the whisper gives up the chase.")]
        public float lurkGiveUpTime = 3f;
    }
}
