using System;
using UnityEngine;

namespace Hopeless.Core
{
    public enum NoiseType
    {
        Footstep,
        Dash,
        Flare,
        /// <summary>An enemy calling other enemies for help.</summary>
        Alert
    }

    /// <summary>
    /// A sound event in the world. Enemies "hear" it if they are within Radius of Position.
    /// InterestPoint is where a listener should go to investigate: usually the same as Position,
    /// but an Alert carries the player's last known position instead.
    /// </summary>
    public readonly struct NoiseEvent
    {
        public readonly Vector2 Position;
        public readonly float Radius;
        public readonly NoiseType Type;
        public readonly GameObject Source;
        public readonly Vector2 InterestPoint;

        public NoiseEvent(Vector2 position, float radius, NoiseType type, GameObject source, Vector2 interestPoint)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Source = source;
            InterestPoint = interestPoint;
        }
    }

    /// <summary>
    /// Tiny event bus for sounds. The player (and enemies that call for help) emit noises,
    /// every Perception2D listens. Emitters and listeners never reference each other directly.
    /// </summary>
    public static class NoiseSystem
    {
        public static event Action<NoiseEvent> OnNoise;

        public static void Emit(Vector2 position, float radius, NoiseType type, GameObject source)
            => Emit(position, radius, type, source, position);

        public static void Emit(Vector2 position, float radius, NoiseType type, GameObject source, Vector2 interestPoint)
        {
            if (radius <= 0f) return;
            OnNoise?.Invoke(new NoiseEvent(position, radius, type, source, interestPoint));
        }

        // Static events survive scene reloads (and domain-reload-free play mode),
        // so we clear them when a new play session starts.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => OnNoise = null;
    }
}
