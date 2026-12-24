using UnityEngine;
using UnityEngine.Tilemaps;

namespace Hopeless.Pathfinding
{
    /// <summary>
    /// The navigation grid of a level, built from the Tilemaps.
    /// A cell is walkable if it has a floor tile, no wall tile and no static obstacle.
    /// It also tracks two things that change at runtime:
    ///  - dynamic blockers (closed doors, pushable boxes),
    ///  - light (cells lit by lamps; whispers refuse to enter them).
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class PathGrid : MonoBehaviour
    {
        public static PathGrid Instance { get; private set; }

        [SerializeField] Tilemap floorTilemap;
        [SerializeField] Tilemap wallTilemap;
        [Tooltip("Furniture etc. Cells overlapping these colliders are not walkable.")]
        [SerializeField] LayerMask staticObstacleMask;
        [SerializeField] bool drawGizmos = true;

        bool[,] staticWalkable;
        int[,] dynamicBlocked;
        int[,] litCount;
        bool[,] pits;
        BoundsInt bounds;

        public int Width => bounds.size.x;
        public int Height => bounds.size.y;
        public int CellCount => Width * Height;
        public bool IsBuilt => staticWalkable != null;

        void Awake()
        {
            Instance = this;
            Build();
        }

        // Build once more in Start: by then every static collider of the scene (tables, glass, bushes)
        // is guaranteed to be in the physics world. This runs before other Starts (execution order -50),
        // so lamps add their light to the final grid.
        void Start()
        {
            Physics2D.SyncTransforms();
            Build();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        public void Build()
        {
            floorTilemap.CompressBounds();
            wallTilemap.CompressBounds();
            bounds = floorTilemap.cellBounds;
            BoundsInt wb = wallTilemap.cellBounds;
            var min = Vector3Int.Min(bounds.min, wb.min);
            var max = Vector3Int.Max(bounds.max, wb.max);
            bounds = new BoundsInt(min.x, min.y, 0, max.x - min.x, max.y - min.y, 1);

            staticWalkable = new bool[Width, Height];
            dynamicBlocked = new int[Width, Height];
            litCount = new int[Width, Height];
            pits = new bool[Width, Height];

            Vector2 boxSize = floorTilemap.layoutGrid.cellSize * 0.8f;
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                var cell = new Vector3Int(bounds.xMin + x, bounds.yMin + y, 0);
                bool walkable = floorTilemap.HasTile(cell) && !wallTilemap.HasTile(cell);
                if (walkable && staticObstacleMask.value != 0)
                    walkable = Physics2D.OverlapBox(floorTilemap.GetCellCenterWorld(cell), boxSize, 0f, staticObstacleMask) == null;
                staticWalkable[x, y] = walkable;
            }
        }

        // ---------- coordinates ----------

        /// <summary>Grid index (0..Width-1, 0..Height-1) of a world position.</summary>
        public Vector2Int WorldToCell(Vector2 world)
        {
            Vector3Int c = floorTilemap.WorldToCell(world);
            return new Vector2Int(c.x - bounds.xMin, c.y - bounds.yMin);
        }

        public Vector2 CellToWorld(Vector2Int cell)
        {
            return floorTilemap.GetCellCenterWorld(new Vector3Int(cell.x + bounds.xMin, cell.y + bounds.yMin, 0));
        }

        public int ToIndex(Vector2Int c) => c.y * Width + c.x;
        public Vector2Int FromIndex(int i) => new Vector2Int(i % Width, i / Width);

        public bool InBounds(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < Width && c.y < Height;

        // ---------- queries ----------

        public bool IsWalkable(Vector2Int c) => InBounds(c) && staticWalkable[c.x, c.y] && dynamicBlocked[c.x, c.y] == 0;

        public bool IsLit(Vector2Int c) => InBounds(c) && litCount[c.x, c.y] > 0;

        public bool IsLit(Vector2 world) => IsLit(WorldToCell(world));

        /// <summary>Walkable for an agent with this profile (whispers also refuse lit cells).</summary>
        public bool IsAllowed(Vector2Int c, in PathProfile profile)
        {
            if (!IsWalkable(c)) return false;
            if (profile.avoidLight && IsLit(c)) return false;
            if (profile.avoidPits && pits[c.x, c.y]) return false;
            return true;
        }

        /// <summary>Called by every Pit when the level starts. Shadows float over pits; people (avoidPits) go around.</summary>
        public void MarkPit(Vector2 world)
        {
            Vector2Int c = WorldToCell(world);
            if (InBounds(c)) pits[c.x, c.y] = true;
        }

        /// <summary>True if every cell on the straight line from a to b is allowed (used to smooth paths).</summary>
        public bool LineAllowed(Vector2Int a, Vector2Int b, in PathProfile profile)
        {
            int x = a.x, y = a.y;
            int dx = Mathf.Abs(b.x - a.x), dy = Mathf.Abs(b.y - a.y);
            int sx = a.x < b.x ? 1 : -1, sy = a.y < b.y ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (!IsAllowed(new Vector2Int(x, y), profile)) return false;
                if (x == b.x && y == b.y) return true;

                int e2 = 2 * err;
                bool stepX = e2 > -dy, stepY = e2 < dx;
                // When stepping diagonally, both side cells must be free too (no squeezing through corners).
                if (stepX && stepY &&
                    (!IsAllowed(new Vector2Int(x + sx, y), profile) || !IsAllowed(new Vector2Int(x, y + sy), profile)))
                    return false;
                if (stepX) { err -= dy; x += sx; }
                if (stepY) { err += dx; y += sy; }
            }
        }

        /// <summary>True if no wall blocks the straight line (used for lamp light).</summary>
        bool LineOfSightStatic(Vector2Int a, Vector2Int b)
        {
            int x = a.x, y = a.y;
            int dx = Mathf.Abs(b.x - a.x), dy = Mathf.Abs(b.y - a.y);
            int sx = a.x < b.x ? 1 : -1, sy = a.y < b.y ? 1 : -1;
            int err = dx - dy;
            while (true)
            {
                if (x == b.x && y == b.y) return true;
                if ((x != a.x || y != a.y) && !staticWalkable[x, y]) return false;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x += sx; }
                if (e2 < dx) { err += dx; y += sy; }
            }
        }

        // ---------- sound ----------

        int[] soundVisited;   // the search number that last reached each cell (no clearing needed)
        int[] soundSteps;
        int[] soundQueue;
        int soundSearch;

        /// <summary>
        /// How far a sound has to travel from one place to another, going AROUND the walls (through the
        /// rooms and corridors), in cells. A breadth-first flood fill from the sound, at most maxSteps
        /// cells far. Returns -1 if it does not get there: then the listener can not hear it at all.
        /// Doors and boxes are ignored (sound goes through them), only walls and furniture count.
        /// </summary>
        public int SoundDistance(Vector2 from, Vector2 to, int maxSteps)
        {
            Vector2Int start = WorldToCell(from), goal = WorldToCell(to);
            if (!InBounds(start) || !InBounds(goal)) return -1;
            if (start == goal) return 0;

            if (soundVisited == null || soundVisited.Length != CellCount)
            {
                soundVisited = new int[CellCount];
                soundSteps = new int[CellCount];
                soundQueue = new int[CellCount];
                soundSearch = 0;
            }
            soundSearch++;

            int head = 0, tail = 0, startIndex = ToIndex(start), goalIndex = ToIndex(goal);
            soundQueue[tail++] = startIndex;
            soundVisited[startIndex] = soundSearch;
            soundSteps[startIndex] = 0;
            while (head < tail)
            {
                int index = soundQueue[head++];
                int steps = soundSteps[index];
                if (steps >= maxSteps) continue;
                Vector2Int c = FromIndex(index);
                for (int n = 0; n < 4; n++)
                {
                    Vector2Int next = c + (n == 0 ? Vector2Int.right : n == 1 ? Vector2Int.left : n == 2 ? Vector2Int.up : Vector2Int.down);
                    if (!InBounds(next)) continue;
                    int ni = ToIndex(next);
                    if (soundVisited[ni] == soundSearch) continue;
                    if (ni == goalIndex) return steps + 1;          // the listener may stand on a blocked cell
                    if (!staticWalkable[next.x, next.y]) continue;  // a wall: the sound goes around it
                    soundVisited[ni] = soundSearch;
                    soundSteps[ni] = steps + 1;
                    soundQueue[tail++] = ni;
                }
            }
            return -1;
        }

        /// <summary>Closest allowed cell to 'from' within maxRadius rings, or false.</summary>
        public bool TryFindNearestAllowed(Vector2Int from, int maxRadius, in PathProfile profile, out Vector2Int result)
        {
            if (IsAllowed(from, profile)) { result = from; return true; }

            for (int r = 1; r <= maxRadius; r++)
            {
                float best = float.MaxValue;
                result = from;
                bool found = false;
                for (int dx = -r; dx <= r; dx++)
                for (int dy = -r; dy <= r; dy++)
                {
                    if (Mathf.Abs(dx) != r && Mathf.Abs(dy) != r) continue; // ring only
                    var c = new Vector2Int(from.x + dx, from.y + dy);
                    if (!IsAllowed(c, profile)) continue;
                    float d = dx * dx + dy * dy;
                    if (d < best) { best = d; result = c; found = true; }
                }
                if (found) return true;
            }
            result = from;
            return false;
        }

        // ---------- runtime changes ----------

        public void AddBlocker(Vector2Int c, int delta)
        {
            if (!InBounds(c)) return;
            dynamicBlocked[c.x, c.y] = Mathf.Max(0, dynamicBlocked[c.x, c.y] + delta);
        }

        /// <summary>Lamps call this with +1 when switched on. Light doesn't pass through walls.</summary>
        public void AddLight(Vector2 worldCenter, float radius, int delta)
        {
            Vector2Int center = WorldToCell(worldCenter);
            int r = Mathf.CeilToInt(radius);
            float r2 = radius * radius;

            for (int dx = -r; dx <= r; dx++)
            for (int dy = -r; dy <= r; dy++)
            {
                if (dx * dx + dy * dy > r2) continue;
                var c = new Vector2Int(center.x + dx, center.y + dy);
                if (!InBounds(c) || !staticWalkable[c.x, c.y]) continue;
                if (!LineOfSightStatic(center, c)) continue;
                litCount[c.x, c.y] = Mathf.Max(0, litCount[c.x, c.y] + delta);
            }
        }

        void OnDrawGizmosSelected()
        {
            if (!drawGizmos || staticWalkable == null) return;
            Vector3 size = floorTilemap.layoutGrid.cellSize * 0.9f;
            for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
            {
                var c = new Vector2Int(x, y);
                if (!staticWalkable[x, y]) continue;
                if (dynamicBlocked[x, y] > 0) Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
                else if (litCount[x, y] > 0) Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.25f);
                else Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.08f);
                Gizmos.DrawCube(CellToWorld(c), size);
            }
        }
    }

    /// <summary>How an agent wants its path: may it walk through light, and should it prefer the dark?</summary>
    [System.Serializable]
    public struct PathProfile
    {
        [Tooltip("Lit cells are forbidden (whispers).")]
        public bool avoidLight;
        [Tooltip("Extra cost per lit cell when light isn't forbidden.")]
        public float lightPenalty;
        [Tooltip("Pits are forbidden (people and the dog; the shadows float over them).")]
        public bool avoidPits;
    }
}
