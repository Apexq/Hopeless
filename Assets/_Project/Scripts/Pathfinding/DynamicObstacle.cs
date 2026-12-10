using UnityEngine;

namespace Hopeless.Pathfinding
{
    /// <summary>
    /// Marks the grid cell under this object as blocked (pushable boxes, closed doors).
    /// When a box is pushed, the blocked cell moves with it and enemy paths change.
    /// </summary>
    public class DynamicObstacle : MonoBehaviour
    {
        [SerializeField] bool blocking = true;

        Vector2Int currentCell;
        bool registered;

        public bool Blocking
        {
            get => blocking;
            set
            {
                if (blocking == value) return;
                blocking = value;
                Refresh(force: true);
            }
        }

        void Start() => Refresh(force: true);

        void FixedUpdate() => Refresh(force: false);

        void OnDisable() => Unregister();

        void Refresh(bool force)
        {
            PathGrid grid = PathGrid.Instance;
            if (grid == null || !grid.IsBuilt) return;

            Vector2Int cell = grid.WorldToCell(transform.position);
            if (!force && registered == blocking && cell == currentCell) return;

            Unregister();
            if (!blocking) return;
            currentCell = cell;
            grid.AddBlocker(currentCell, +1);
            registered = true;
        }

        void Unregister()
        {
            if (!registered) return;
            if (PathGrid.Instance != null) PathGrid.Instance.AddBlocker(currentCell, -1);
            registered = false;
        }
    }
}
