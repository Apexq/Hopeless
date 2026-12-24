using Hopeless.Pathfinding;
using Hopeless.Player;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// A hole in the floor. Walking into it makes you fall; dashing carries you over it.
    /// At low hope the dash is shorter, so a two-tile pit can't be crossed until you find hope.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Pit : MonoBehaviour
    {
        [Tooltip("How close to the pit centre the player's feet must be to fall (half a tile = 0.5).")]
        [SerializeField] float fallRadius = 0.38f;

        // After PathGrid.Start (execution order -50) has built the final grid.
        void Start() { if (PathGrid.Instance != null) PathGrid.Instance.MarkPit(transform.position); }

        void OnTriggerEnter2D(Collider2D other)
        {
            PlayerFall fall = other.GetComponentInParent<PlayerFall>();
            if (fall != null) fall.EnterPit();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            PlayerFall fall = other.GetComponentInParent<PlayerFall>();
            if (fall != null) fall.ExitPit();
        }

        void OnTriggerStay2D(Collider2D other)
        {
            PlayerFall fall = other.GetComponentInParent<PlayerFall>();
            if (fall == null) return;

            Vector2 feet = other.attachedRigidbody != null ? other.attachedRigidbody.position : (Vector2)other.transform.position;
            if (Vector2.Distance(feet, transform.position) <= fallRadius) fall.Fall();
        }
    }
}
