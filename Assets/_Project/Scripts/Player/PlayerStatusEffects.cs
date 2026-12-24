using System;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Temporary slow-downs: "heaviness" from a dark-thought projectile, and being held by a whisper.
    /// PlayerMotor multiplies its speed by SpeedMultiplier.
    /// </summary>
    public class PlayerStatusEffects : MonoBehaviour
    {
        [SerializeField, Range(0.1f, 1f)] float heavySpeedMultiplier = 0.55f;
        [SerializeField, Range(0.1f, 1f)] float heldSpeedMultiplier = 0.35f;

        float heavyUntil;
        int holders;

        public bool IsHeavy => Time.time < heavyUntil;
        public bool IsHeld => holders > 0;
        public float HeavyTimeLeft => Mathf.Max(0f, heavyUntil - Time.time);

        public float SpeedMultiplier =>
            (IsHeavy ? heavySpeedMultiplier : 1f) * (IsHeld ? heldSpeedMultiplier : 1f);

        public event Action<bool> OnHeavyChanged;
        /// <summary>The first whisper grabbed him (true) / the last one let go (false).</summary>
        public event Action<bool> OnHeldChanged;

        bool wasHeavy;

        public void ApplyHeaviness(float seconds)
        {
            heavyUntil = Mathf.Max(heavyUntil, Time.time + seconds);
        }

        public void AddHolder()
        {
            holders++;
            if (holders == 1) OnHeldChanged?.Invoke(true);
        }

        public void RemoveHolder()
        {
            if (holders == 0) return;
            holders--;
            if (holders == 0) OnHeldChanged?.Invoke(false);
        }

        void Update()
        {
            if (IsHeavy != wasHeavy)
            {
                wasHeavy = IsHeavy;
                OnHeavyChanged?.Invoke(wasHeavy);
            }
        }
    }
}
