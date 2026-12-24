using UnityEngine;

namespace Hopeless.AI.Lie
{
    /// <summary>
    /// Tuning for the Lie (Yalan): a shadow that pretends to be a message from Ece and waits.
    /// Its ambush distance is viewDistance (range + line of sight are checked by Perception2D like for everyone else).
    /// </summary>
    [CreateAssetMenu(menuName = "Hopeless/Enemies/Lie Config", fileName = "LieConfig")]
    public class LieConfig : EnemyConfig
    {
        [Header("Kılık (disguise)")]
        [Tooltip("After lying down it needs this long before it can jump again.")]
        public float armTime = 0.8f;
        [Tooltip("The fake screen turns red for a moment this often: the only thing that gives it away.")]
        public float glitchInterval = 2.6f;
        public float glitchTime = 0.16f;

        [Header("Atıl (lunge)")]
        [Tooltip("Shakes this long before it jumps: the player's chance to dash or step aside.")]
        public float windupTime = 0.45f;
        public float lungeSpeed = 9.5f;
        public float lungeTime = 0.42f;
        public float hitRadius = 0.65f;
        public float lungeDamage = 27f;

        [Header("Yorul (tired)")]
        [Tooltip("Lies there after a lunge: the moment to hit it (surpriseMultiplier counts here too).")]
        public float tiredTime = 1.2f;

        [Header("Saklan (hide)")]
        public float hideDistance = 7f;
        [Tooltip("Never settles further than this from where it started.")]
        public float leash = 11f;
        [Tooltip("Gives up looking for a hiding place after this long and lies down where it is.")]
        public float maxHideTime = 5f;
    }
}
