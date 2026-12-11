using System.Collections.Generic;
using UnityEngine;

namespace Hopeless.Pathfinding
{
    /// <summary>
    /// A* search on the PathGrid (8 directions, no corner cutting).
    ///
    ///  g = cost from the start so far, h = straight-line (octile) estimate to the goal,
    ///  f = g + h. We always expand the open cell with the lowest f (binary min-heap),
    ///  so the first time we reach the goal we have the cheapest path.
    ///
    /// Arrays are reused between searches; a "search id" stamp marks which entries are from the
    /// current search, so we never have to clear them.
    /// </summary>
    public class AStarPathfinder
    {
        const float Straight = 1f;
        const float Diagonal = 1.41421356f;

        static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1),
            new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1)
        };

        readonly PathGrid grid;
        float[] gScore;
        int[] parent;
        int[] seenStamp;    // == searchId -> gScore/parent valid
        int[] closedStamp;  // == searchId -> already expanded
        int searchId;
        readonly MinHeap open = new MinHeap(256);

        public AStarPathfinder(PathGrid grid) => this.grid = grid;

        /// <summary>
        /// Fills 'result' with cells from start to goal (inclusive). Returns false if the goal can't be reached;
        /// 'result' then leads to the reachable cell closest to the goal (e.g. up to the glass the player is behind).
        /// </summary>
        public bool FindPath(Vector2Int start, Vector2Int goal, in PathProfile profile, List<Vector2Int> result)
        {
            result.Clear();
            if (!grid.InBounds(start) || !grid.InBounds(goal)) return false;
            if (!grid.IsAllowed(goal, profile)) return false;
            EnsureCapacity();

            searchId++;
            open.Clear();

            int startIndex = grid.ToIndex(start);
            int goalIndex = grid.ToIndex(goal);
            Visit(startIndex, 0f, -1);
            open.Push(startIndex, Heuristic(start, goal));

            int closest = startIndex;
            float closestDistance = Heuristic(start, goal);

            while (open.Count > 0)
            {
                int current = open.Pop();
                if (closedStamp[current] == searchId) continue; // stale heap entry
                closedStamp[current] = searchId;

                if (current == goalIndex)
                {
                    BuildPath(current, result);
                    return true;
                }

                Vector2Int c = grid.FromIndex(current);
                float toGoal = Heuristic(c, goal);
                if (toGoal < closestDistance) { closestDistance = toGoal; closest = current; }

                for (int i = 0; i < Directions.Length; i++)
                {
                    Vector2Int d = Directions[i];
                    Vector2Int n = c + d;
                    if (!grid.InBounds(n)) continue;
                    int ni = grid.ToIndex(n);
                    if (closedStamp[ni] == searchId) continue;
                    if (!grid.IsAllowed(n, profile)) continue;

                    bool diagonal = d.x != 0 && d.y != 0;
                    // No cutting corners: both side cells of a diagonal step must be free.
                    if (diagonal && (!grid.IsAllowed(new Vector2Int(c.x + d.x, c.y), profile) ||
                                     !grid.IsAllowed(new Vector2Int(c.x, c.y + d.y), profile)))
                        continue;

                    float step = diagonal ? Diagonal : Straight;
                    if (!profile.avoidLight && profile.lightPenalty > 0f && grid.IsLit(n))
                        step += profile.lightPenalty;

                    float tentative = gScore[current] + step;
                    if (seenStamp[ni] == searchId && tentative >= gScore[ni]) continue;

                    Visit(ni, tentative, current);
                    open.Push(ni, tentative + Heuristic(n, goal));
                }
            }

            BuildPath(closest, result);
            return false;
        }

        void Visit(int index, float g, int from)
        {
            seenStamp[index] = searchId;
            gScore[index] = g;
            parent[index] = from;
        }

        void BuildPath(int goalIndex, List<Vector2Int> result)
        {
            for (int i = goalIndex; i != -1; i = parent[i])
                result.Add(grid.FromIndex(i));
            result.Reverse();
        }

        static float Heuristic(Vector2Int a, Vector2Int b)
        {
            // Octile distance: exact cost on an empty 8-direction grid, so it never overestimates.
            int dx = Mathf.Abs(a.x - b.x), dy = Mathf.Abs(a.y - b.y);
            return Straight * (dx + dy) + (Diagonal - 2f * Straight) * Mathf.Min(dx, dy);
        }

        void EnsureCapacity()
        {
            int n = grid.CellCount;
            if (gScore != null && gScore.Length == n) return;
            gScore = new float[n];
            parent = new int[n];
            seenStamp = new int[n];
            closedStamp = new int[n];
            searchId = 0;
        }

        /// <summary>Binary min-heap of (cell index, priority). Duplicates are allowed; stale ones are skipped.</summary>
        class MinHeap
        {
            int[] items;
            float[] priorities;
            public int Count { get; private set; }

            public MinHeap(int capacity)
            {
                items = new int[capacity];
                priorities = new float[capacity];
            }

            public void Clear() => Count = 0;

            public void Push(int item, float priority)
            {
                if (Count == items.Length)
                {
                    System.Array.Resize(ref items, Count * 2);
                    System.Array.Resize(ref priorities, Count * 2);
                }
                int i = Count++;
                items[i] = item;
                priorities[i] = priority;
                while (i > 0)
                {
                    int p = (i - 1) / 2;
                    if (priorities[p] <= priorities[i]) break;
                    Swap(i, p);
                    i = p;
                }
            }

            public int Pop()
            {
                int top = items[0];
                Count--;
                items[0] = items[Count];
                priorities[0] = priorities[Count];

                int i = 0;
                while (true)
                {
                    int l = i * 2 + 1, r = l + 1, smallest = i;
                    if (l < Count && priorities[l] < priorities[smallest]) smallest = l;
                    if (r < Count && priorities[r] < priorities[smallest]) smallest = r;
                    if (smallest == i) break;
                    Swap(i, smallest);
                    i = smallest;
                }
                return top;
            }

            void Swap(int a, int b)
            {
                (items[a], items[b]) = (items[b], items[a]);
                (priorities[a], priorities[b]) = (priorities[b], priorities[a]);
            }
        }
    }
}
