using System;
using UnityEngine;

namespace Hopeless.Hope
{
    /// <summary>
    /// The player's hope: health, light and mood in one number.
    /// Everything else (HUD, light, post-processing, music, movement) reads it through
    /// events or the Normalized property, so this class knows nothing about them.
    /// </summary>
    public class HopeSystem : MonoBehaviour
    {
        [SerializeField] HopeConfig config;

        float current;
        HopeTier tier;
        bool depleted;
        int regenSources;          // how many regen zones (lamps, the cat) the player is inside
        float regenPerSecond;      // their combined strength
        float invulnerableUntil;

        public HopeConfig Config => config;
        public float Current => current;
        public float Max => config.maxHope;
        public float Normalized => config.maxHope > 0f ? current / config.maxHope : 0f;
        public HopeTier Tier => tier;
        public bool IsRegenerating => regenSources > 0 && !RegenBlocked;
        public bool IsInvulnerable => Time.time < invulnerableUntil;

        /// <summary>Set by PlayerDim: hiding your light also stops you from recovering.</summary>
        public bool RegenBlocked { get; set; }
        /// <summary>Set by PlayerMotor while dashing (i-frames).</summary>
        public bool DamageBlocked { get; set; }

        /// <summary>Set by DespairWave while a wave hits the player.</summary>
        public float ExtraDrainPerSecond { get; set; }

        /// <summary>(normalized value) - fires whenever hope changes.</summary>
        public event Action<float> OnHopeChanged;
        public event Action<HopeTier> OnTierChanged;
        /// <summary>(amount lost) - only for real damage, not the passive drain.</summary>
        public event Action<float> OnDamaged;
        /// <summary>(amount gained) - pickups and similar.</summary>
        public event Action<float> OnGained;
        public event Action OnDepleted;

        void Awake()
        {
            current = config.startHope;
            tier = config.GetTier(Normalized);
        }

        void Start() => OnHopeChanged?.Invoke(Normalized);

        void Update()
        {
            if (depleted) return;

            float delta = -(config.passiveDrainPerSecond + ExtraDrainPerSecond) * Time.deltaTime;

            // Resting (lamp, cat) helps, but only up to the cap.
            float cap = config.regenCap * config.maxHope;
            if (IsRegenerating && current <= cap)
                delta = Mathf.Min(delta + regenPerSecond * Time.deltaTime, cap - current);

            Change(delta);
        }

        /// <summary>Damage from enemies. Ignored during dash i-frames or right after respawning.</summary>
        public bool Damage(float amount)
        {
            if (depleted || amount <= 0f || DamageBlocked || IsInvulnerable) return false;
            Change(-amount);
            OnDamaged?.Invoke(amount);
            return true;
        }

        /// <summary>Spending hope on an ability. Not "damage", so no hit reaction.</summary>
        public bool Spend(float amount)
        {
            if (depleted || current - amount <= 0f) return false;
            Change(-amount);
            return true;
        }

        public void Add(float amount)
        {
            if (depleted || amount <= 0f) return;
            Change(amount);
            OnGained?.Invoke(amount);
        }

        /// <summary>Brings the player back after the rest screen.</summary>
        public void Restore(float value, float invulnerableSeconds = 2f)
        {
            depleted = false;
            current = 0f;
            invulnerableUntil = Time.time + invulnerableSeconds;
            Change(value);
        }

        public void AddRegenSource(float perSecond) { regenSources++; regenPerSecond += perSecond; }

        public void RemoveRegenSource(float perSecond)
        {
            regenSources = Mathf.Max(0, regenSources - 1);
            regenPerSecond = regenSources == 0 ? 0f : Mathf.Max(0f, regenPerSecond - perSecond);
        }

        void Change(float delta)
        {
            float previous = current;
            current = Mathf.Clamp(current + delta, 0f, config.maxHope);
            if (Mathf.Approximately(previous, current)) return;

            OnHopeChanged?.Invoke(Normalized);

            HopeTier newTier = config.GetTier(Normalized);
            if (newTier != tier)
            {
                tier = newTier;
                OnTierChanged?.Invoke(tier);
            }

            if (current <= 0f && !depleted)
            {
                depleted = true;
                OnDepleted?.Invoke();
            }
        }
    }
}
