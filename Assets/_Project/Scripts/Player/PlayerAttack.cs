using System;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Fener darbesi: Alihan swings the lamp he made from Kuzgun's headlight. Everything IDamageable inside
    /// the arc takes damage and is pushed back.
    ///   - free (costs no hope) but short, and it makes some noise: the Selektör is the strong, expensive answer;
    ///   - aims by itself at the nearest target in reach, otherwise where he is looking;
    ///   - a wall, a door or furniture between him and the target blocks the hit (Linecast);
    ///   - pressed a moment too early, it is remembered and happens when ready (input buffering).
    /// </summary>
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] PlayerInputReader input;
        [SerializeField] PlayerMotor motor;
        [SerializeField] AudioClip swingClip;
        [SerializeField] AudioClip hitClip;

        [Header("Tuning")]
        [SerializeField] int damage = 1;
        [SerializeField] float range = 1.6f;
        [Tooltip("Width of the swing in degrees.")]
        [SerializeField, Range(30f, 360f)] float arc = 130f;
        [SerializeField] float cooldown = 0.45f;
        [SerializeField] float bufferTime = 0.15f;
        [SerializeField] float knockback = 7f;
        [Tooltip("Enemies this close can hear the swing.")]
        [SerializeField] float noiseRadius = 3.5f;

        [Header("Layers")]
        [Tooltip("What can be hit: enemies and their projectiles.")]
        [SerializeField] LayerMask targetMask;
        [Tooltip("What stops a hit: walls, doors, furniture, glass.")]
        [SerializeField] LayerMask blockMask;

        readonly Collider2D[] found = new Collider2D[24];
        float readyAt;
        float bufferedAt = -10f;

        /// <summary>0 right after a swing, 1 when ready (shown on the HUD).</summary>
        public float CooldownProgress => cooldown <= 0f ? 1f : Mathf.Clamp01(1f - (readyAt - Time.time) / cooldown);
        public float Range => range;

        /// <summary>(direction, how many targets were hit) - the visuals, the animator and the HUD listen.</summary>
        public event Action<Vector2, int> OnAttack;

        void OnEnable() { if (input != null) input.AttackPressed += Buffer; }
        void OnDisable() { if (input != null) input.AttackPressed -= Buffer; }

        void Buffer() => bufferedAt = Time.time;

        void Update()
        {
            if (Time.time - bufferedAt > bufferTime || Time.time < readyAt || motor.IsDashing) return;
            bufferedAt = -10f;
            Swing();
        }

        void Swing()
        {
            readyAt = Time.time + cooldown;
            Vector2 origin = transform.position;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = targetMask, useTriggers = true };
            int count = Physics2D.OverlapCircle(origin, range, filter, found);

            Vector2 direction = AimDirection(origin, count);
            motor.Face(direction);

            int hits = 0;
            for (int i = 0; i < count; i++)
            {
                if (!CanReach(origin, found[i], out IDamageable target, out Vector2 to)) continue;
                // Someone already holding on to him is hit whatever the angle.
                if (to.magnitude > 0.7f && Vector2.Angle(direction, to) > arc * 0.5f) continue;
                if (target.TakeHit(new HitInfo(damage, origin, knockback, fromPlayer: true))) hits++;
            }

            NoiseSystem.Emit(origin, noiseRadius, NoiseType.Dash, gameObject);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(swingClip, 0.6f);
                if (hits > 0) AudioManager.Instance.PlaySfx(hitClip, 0.9f);
            }
            if (hits > 0)
            {
                CameraShake.Add(0.18f);
                HitStop.Trigger(0.05f);
            }
            OnAttack?.Invoke(direction, hits);
        }

        /// <summary>Towards the nearest target in reach; with nobody there, where Alihan is looking.</summary>
        Vector2 AimDirection(Vector2 origin, int count)
        {
            Vector2 best = motor.Facing;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (!CanReach(origin, found[i], out _, out Vector2 to)) continue;
                if (to.magnitude >= bestDistance || to.sqrMagnitude < 0.0001f) continue;
                bestDistance = to.magnitude;
                best = to.normalized;
            }
            return best;
        }

        /// <summary>Is it something that can be hurt, and is nothing solid in between?</summary>
        bool CanReach(Vector2 origin, Collider2D other, out IDamageable target, out Vector2 to)
        {
            target = other.GetComponentInParent<IDamageable>();
            to = (Vector2)other.bounds.center - origin;
            return target != null && !Physics2D.Linecast(origin, other.bounds.center, blockMask);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.75f, 0.3f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
