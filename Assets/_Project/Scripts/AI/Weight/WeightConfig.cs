using UnityEngine;

namespace Hopeless.AI.Weight
{
    /// <summary>Tuning for the Weight (Ağırlık): a ranged shadow that keeps its distance and throws dark thoughts.</summary>
    [CreateAssetMenu(menuName = "Hopeless/Enemies/Weight Config", fileName = "WeightConfig")]
    public class WeightConfig : EnemyConfig
    {
        [Header("Keeping distance")]
        public float preferredMinDistance = 3.5f;
        public float preferredMaxDistance = 6f;
        [Tooltip("Closer than this and it backs away instead of shooting.")]
        public float tooCloseDistance = 2.2f;

        [Header("Attack")]
        public float fireCooldown = 1.8f;
        [Tooltip("Telegraph time before the shot: the eye glows so the player can react.")]
        public float windupTime = 0.55f;
        public float projectileSpeed = 6.5f;
        [Tooltip("0 = aim at the player, 1 = fully predict where they are going.")]
        [Range(0f, 1f)] public float aimPrediction = 0.5f;
        public float projectileDamage = 8f;
        public float heavinessDuration = 3f;

        [Header("Health")]
        public int maxHealth = 3;
        [Tooltip("Flees and calls for help at or below this health.")]
        public int fleeAtHealth = 1;
        public float alertRadius = 11f;
        [Tooltip("Seconds to recover one health point while not fighting.")]
        public float healthRegenInterval = 6f;
    }
}
