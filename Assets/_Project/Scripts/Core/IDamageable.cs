using UnityEngine;

namespace Hopeless.Core
{
    /// <summary>One hit: how strong, where it came from, how far it pushes, and who did it.</summary>
    public readonly struct HitInfo
    {
        public readonly int Damage;
        public readonly Vector2 Source;
        /// <summary>Push speed (units per second) away from Source.</summary>
        public readonly float Knockback;
        /// <summary>True when Alihan did it: then the victim also learns where he is.</summary>
        public readonly bool FromPlayer;

        public HitInfo(int damage, Vector2 source, float knockback, bool fromPlayer)
        {
            Damage = damage;
            Source = source;
            Knockback = knockback;
            FromPlayer = fromPlayer;
        }
    }

    /// <summary>
    /// Anything a hit of light can hurt: the shadows, and the dark thoughts they throw.
    /// The attacker (Alihan's lamp, the watchman, the dog) only knows this interface.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>Returns true if the hit did something (false = already defeated).</summary>
        bool TakeHit(in HitInfo hit);
    }
}
