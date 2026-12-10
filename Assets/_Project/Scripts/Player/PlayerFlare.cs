using System;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Light burst: spend hope to push every nearby enemy away (IRepellable).
    /// It is loud, so enemies further away will come to investigate - a risk/reward choice.
    /// </summary>
    public class PlayerFlare : MonoBehaviour
    {
        [SerializeField] PlayerInputReader input;
        [SerializeField] HopeSystem hope;
        [SerializeField] PlayerLight playerLight;
        [SerializeField] ParticleSystem burstParticles;
        [SerializeField] AudioClip flareClip;
        [SerializeField] AudioClip failClip;

        [Header("Tuning")]
        [SerializeField] float hopeCost = 12f;
        [SerializeField] float cooldown = 1.6f;
        [SerializeField] float radius = 3.6f;
        [SerializeField] float strength = 1f;
        [SerializeField] float noiseRadius = 8f;
        [SerializeField] LayerMask enemyMask;

        readonly Collider2D[] hits = new Collider2D[24];
        float readyAt;

        public float Radius => radius;
        public float HopeCost => hopeCost;
        public float CooldownProgress => cooldown <= 0f ? 1f : Mathf.Clamp01(1f - (readyAt - Time.time) / cooldown);

        public event Action OnFlare;

        void OnEnable() { if (input != null) input.FlarePressed += TryFlare; }
        void OnDisable() { if (input != null) input.FlarePressed -= TryFlare; }

        void TryFlare()
        {
            if (Time.time < readyAt) return;

            if (hope == null || !hope.Spend(hopeCost))
            {
                // Not enough hope left: a weak "fizzle" so the player understands why nothing happened.
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(failClip, 0.6f);
                return;
            }

            readyAt = Time.time + cooldown;
            Vector2 origin = transform.position;

            ContactFilter2D filter = new ContactFilter2D { useLayerMask = true, layerMask = enemyMask, useTriggers = true };
            int count = Physics2D.OverlapCircle(origin, radius, filter, hits);
            for (int i = 0; i < count; i++)
            {
                IRepellable target = hits[i].GetComponentInParent<IRepellable>();
                if (target != null) target.Repel(origin, strength);
            }

            NoiseSystem.Emit(origin, noiseRadius, NoiseType.Flare, gameObject);
            if (playerLight != null) playerLight.Flash();
            if (burstParticles != null) burstParticles.Play();
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(flareClip);
            CameraShake.Add(0.35f);
            OnFlare?.Invoke();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.9f, 0.5f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
