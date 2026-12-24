using Hopeless.Core;
using Hopeless.Hope;
using Hopeless.Player;
using UnityEngine;

namespace Hopeless.AI.Weight
{
    /// <summary>
    /// "Kara düşünce": a slow projectile. On hit it costs a little hope and makes the player heavy
    /// (slower) for a while. Dashing through it (i-frames) avoids it completely, and a well-timed swing of the
    /// lamp breaks it in the air (IDamageable).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class DarkThoughtProjectile : MonoBehaviour, IDamageable
    {
        [SerializeField] float lifetime = 4f;
        [SerializeField] LayerMask wallMask;
        [SerializeField] ParticleSystem impactPrefab;

        Rigidbody2D body;
        float damage;
        float heaviness;
        GameObject owner;

        public void Launch(Vector2 velocity, float damageAmount, float heavinessSeconds, GameObject shooter)
        {
            body = GetComponent<Rigidbody2D>();
            body.linearVelocity = velocity;
            damage = damageAmount;
            heaviness = heavinessSeconds;
            owner = shooter;
            transform.right = velocity;
            Destroy(gameObject, lifetime);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject == owner) return;

            if ((wallMask.value & (1 << other.gameObject.layer)) != 0)
            {
                Impact();
                return;
            }

            HopeSystem hope = other.GetComponentInParent<HopeSystem>();
            if (hope == null) return;

            // Damage() returns false during a dash: the thought passes straight through.
            if (hope.Damage(damage))
            {
                PlayerStatusEffects status = other.GetComponentInParent<PlayerStatusEffects>();
                if (status != null) status.ApplyHeaviness(heaviness);
                Impact();
            }
        }

        public bool TakeHit(in HitInfo hit)
        {
            Impact();
            return true;
        }

        void Impact()
        {
            if (impactPrefab != null)
            {
                ParticleSystem fx = Instantiate(impactPrefab, transform.position, Quaternion.identity);
                Destroy(fx.gameObject, 2f);
            }
            Destroy(gameObject);
        }
    }
}
