using UnityEngine;

namespace Hopeless.AI.Whisper
{
    /// <summary>Tuning for the Whisper (Fısıltı): a shadow that hunts you and drains your hope when it holds you.</summary>
    [CreateAssetMenu(menuName = "Hopeless/Enemies/Whisper Config", fileName = "WhisperConfig")]
    public class WhisperConfig : EnemyConfig
    {
        [Header("Latch (holding the player)")]
        public float latchRange = 0.6f;
        [Tooltip("Hope lost the moment it grabs you.")]
        public float latchHitDamage = 8f;
        public float drainPerSecond = 9f;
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
