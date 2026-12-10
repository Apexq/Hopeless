using Hopeless.Core;
using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>The end of a level (the stairs out of the flat, Ece's door).</summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitZone : MonoBehaviour
    {
        [SerializeField] GameStateManager gameState;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<HopeSystem>() == null) return;
            gameState.CompleteLevel();
        }
    }
}
