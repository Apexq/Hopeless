using UnityEngine;

namespace Hopeless.AI.Npc
{
    /// <summary>Finds the nearest shadow a friendly NPC can see: in range, and no wall in between (raycast).</summary>
    public class NpcSenses : MonoBehaviour
    {
        const float ScanInterval = 0.15f;

        [SerializeField] LayerMask enemyMask;
        [SerializeField] LayerMask sightBlockers;

        readonly Collider2D[] found = new Collider2D[16];
        float nextScan;

        /// <summary>The nearest visible shadow, or null.</summary>
        public EnemyBrain Threat { get; private set; }
        public float TimeSinceThreat { get; private set; } = 999f;

        public void Tick(float radius, bool seesThroughDisguise, float dt)
        {
            TimeSinceThreat = Threat != null ? 0f : TimeSinceThreat + dt;
            if (Time.time < nextScan) return;
            nextScan = Time.time + ScanInterval;

            Threat = null;
            float best = float.MaxValue;
            Vector2 here = transform.position;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = enemyMask, useTriggers = false };
            int count = Physics2D.OverlapCircle(here, radius, filter, found);
            for (int i = 0; i < count; i++)
            {
                EnemyBrain enemy = found[i].GetComponentInParent<EnemyBrain>();
                if (enemy == null || enemy.IsDefeated || (enemy.IsDisguised && !seesThroughDisguise)) continue;
                float distance = Vector2.Distance(here, enemy.Position);
                if (distance >= best || Physics2D.Linecast(here, enemy.Position, sightBlockers)) continue;
                best = distance;
                Threat = enemy;
            }
        }
    }
}
