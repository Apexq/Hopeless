using Hopeless.Audio;
using Hopeless.Core;
using Hopeless.Pathfinding;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Hopeless.World
{
    /// <summary>
    /// A street/room lamp. Switching it on:
    ///  - lights the area (whispers can't enter lit cells, so A* paths change around it),
    ///  - becomes a checkpoint,
    ///  - enables a HopeRegenZone that slowly restores hope while you stand in it ("nefes al").
    /// </summary>
    public class Lamp : MonoBehaviour, IInteractable
    {
        [SerializeField] bool startsOn;
        [SerializeField] bool isCheckpoint = true;
        [SerializeField] Light2D lampLight;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Sprite offSprite;
        [SerializeField] Sprite onSprite;
        [SerializeField] CheckpointTracker checkpoints;
        [Tooltip("Child object with a HopeRegenZone; only active while the lamp is on.")]
        [SerializeField] GameObject regenZone;
        [SerializeField] LoopingSoundEmitter hum;
        [SerializeField] ParticleSystem switchOnParticles;
        [SerializeField] AudioClip switchOnClip;

        [Header("Tuning")]
        [Tooltip("Radius (world units) that counts as 'lit' for enemies.")]
        [SerializeField] float safeRadius = 3f;
        [SerializeField] float onIntensity = 1.4f;
        [SerializeField] float offIntensity = 0.35f;

        public bool IsOn { get; private set; }
        public string Prompt => "Lambayı yak";
        public bool CanInteract => !IsOn;
        public float SafeRadius => safeRadius;

        void Start()
        {
            if (startsOn) SwitchOn(silent: true);
            else ApplyVisuals();
        }

        public void Interact(GameObject interactor)
        {
            if (!IsOn) SwitchOn(silent: false);
        }

        void SwitchOn(bool silent)
        {
            IsOn = true;
            if (PathGrid.Instance != null) PathGrid.Instance.AddLight(transform.position, safeRadius, +1);
            ApplyVisuals();

            if (silent) return;
            if (isCheckpoint && checkpoints != null) checkpoints.SetCheckpoint(transform.position + Vector3.down * 0.7f);
            if (switchOnParticles != null) switchOnParticles.Play();
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(switchOnClip);
        }

        void ApplyVisuals()
        {
            if (lampLight != null)
            {
                lampLight.intensity = IsOn ? onIntensity : offIntensity;
                lampLight.pointLightOuterRadius = IsOn ? safeRadius + 1.2f : 1.4f;
                lampLight.pointLightInnerRadius = IsOn ? safeRadius * 0.4f : 0.2f;
            }
            if (spriteRenderer != null) spriteRenderer.sprite = IsOn ? onSprite : offSprite;
            if (regenZone != null) regenZone.SetActive(IsOn);
            if (hum != null) hum.SetVolumeMultiplier(IsOn ? 1f : 0f);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.4f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, safeRadius);
        }
    }
}
