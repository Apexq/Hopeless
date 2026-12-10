using System.Collections;
using Hopeless.Audio;
using Hopeless.CameraSystem;
using Hopeless.Core;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// All the feedback when the player gets hurt: flash, screen shake, hit-stop, sound, particles.
    /// Also a soft glow + sound when hope is gained.
    /// </summary>
    public class PlayerHitReaction : MonoBehaviour
    {
        [SerializeField] HopeSystem hope;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] ParticleSystem hitParticles;
        [SerializeField] ParticleSystem gainParticles;
        [SerializeField] AudioClip hitClip;
        [SerializeField] Color hitColor = new Color(0.55f, 0.35f, 1f);
        [SerializeField] float flashDuration = 0.18f;
        [SerializeField] float shakePerDamage = 0.035f;
        [SerializeField] float hitStopDuration = 0.06f;
        [Tooltip("Damage smaller than this (continuous draining) only flashes, no shake/stop.")]
        [SerializeField] float bigHitThreshold = 4f;

        float soundCooldownUntil;

        public event System.Action OnHit;

        void OnEnable()
        {
            if (hope == null) return;
            hope.OnDamaged += HandleDamaged;
            hope.OnGained += HandleGained;
        }

        void OnDisable()
        {
            if (hope == null) return;
            hope.OnDamaged -= HandleDamaged;
            hope.OnGained -= HandleGained;
        }

        void HandleDamaged(float amount)
        {
            StopAllCoroutines();
            StartCoroutine(Flash(hitColor));

            if (amount >= bigHitThreshold)
            {
                CameraShake.Add(Mathf.Clamp(amount * shakePerDamage, 0.15f, 0.6f));
                HitStop.Trigger(hitStopDuration);
                if (hitParticles != null) hitParticles.Play();
                OnHit?.Invoke();
            }

            if (Time.time >= soundCooldownUntil && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySfx(hitClip, amount >= bigHitThreshold ? 0.9f : 0.35f);
                soundCooldownUntil = Time.time + 0.4f;
            }
        }

        void HandleGained(float amount)
        {
            if (gainParticles != null) gainParticles.Play();
        }

        IEnumerator Flash(Color color)
        {
            if (spriteRenderer == null) yield break;
            for (float t = 0f; t < flashDuration; t += Time.unscaledDeltaTime)
            {
                spriteRenderer.color = Color.Lerp(color, Color.white, t / flashDuration);
                yield return null;
            }
            spriteRenderer.color = Color.white;
        }
    }
}
