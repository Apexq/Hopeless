using System;
using UnityEngine;

namespace Hopeless.AI
{
    /// <summary>Health of a shadow. EnemyBrain sets the maximum from its config and decides what happens at zero.</summary>
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] int maxHealth = 3;

        public int Current { get; private set; }
        public int Max => maxHealth;

        /// <summary>(current, max)</summary>
        public event Action<int, int> OnHealthChanged;
        public event Action OnDamaged;

        void Awake() => Current = maxHealth;

        public void SetMax(int value, bool refill = true)
        {
            maxHealth = Mathf.Max(1, value);
            if (refill) Current = maxHealth;
            OnHealthChanged?.Invoke(Current, maxHealth);
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || Current <= 0) return;
            Current = Mathf.Max(0, Current - amount);
            OnDamaged?.Invoke();
            OnHealthChanged?.Invoke(Current, maxHealth);
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || Current >= maxHealth) return;
            Current = Mathf.Min(maxHealth, Current + amount);
            OnHealthChanged?.Invoke(Current, maxHealth);
        }
    }
}
