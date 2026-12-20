using System.Collections.Generic;
using System.Text;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// A level drawn as a grid of characters (x right, y DOWN, like text). The SceneFactory turns it into
    /// tilemaps and objects. Empty cells (' ') that touch something become walls automatically.
    ///
    /// Legend:
    ///   .  main floor      ,  second floor     ;  grass        #  wall
    ///   P  player start    l  lamp (on)        L  lamp (off)
    ///   M  memory          S  message          D  door         E  exit
    ///   B  pushable box    O  pit              C  cat
    ///   T  table/bench     g  glass            b  bush
    ///   Z  bed (top cell)  :  nightmare road   N  nightmare start   G  Kuzgun the motorbike (nightmare)
    ///   K  accident crossroads (skid marks, flowers, a thought)
    ///   U  ticket turnstile (metro)    H  Ece's door: her house stands on the wall above, knock here
    ///   Night street of the nightmare:  =  sidewalk   _  road with the middle line (horizontal road)
    ///   |  road with the middle line (vertical road)   %  zebra crossing. The walls next to it become shops.
    ///   1-9 tutorial hint (3x3 trigger, the cell itself is floor)
    /// Enemies are listed separately in LevelDefinition (with their patrol routes).
    /// </summary>
    public class LevelLayout
    {
        public readonly int Width;
        public readonly int Height;
        readonly char[,] cells;

        public LevelLayout(int width, int height)
        {
            Width = width;
            Height = height;
            cells = new char[width, height];
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++) cells[x, y] = ' ';
        }

        public char this[int x, int y] => InBounds(x, y) ? cells[x, y] : ' ';
        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public LevelLayout Fill(int x, int y, int w, int h, char c)
        {
            for (int ix = x; ix < x + w; ix++)
            for (int iy = y; iy < y + h; iy++)
                if (InBounds(ix, iy)) cells[ix, iy] = c;
            return this;
        }

        public LevelLayout Put(int x, int y, char c) => Fill(x, y, 1, 1, c);

        public static bool IsFloorChar(char c) => c == '.' || c == ',' || c == ';' || IsStreetChar(c);

        /// <summary>The night street of the nightmare (road, its markings and the sidewalk).</summary>
        public static bool IsStreetChar(char c) => c == ':' || c == '_' || c == '|' || c == '%' || c == '=';
        public bool IsEmpty(int x, int y) => this[x, y] == ' ';

        /// <summary>
        /// An empty cell within 2 cells of anything is drawn as wall ('#' always is), so thin
        /// gaps between corridors become solid blocks instead of black holes.
        /// </summary>
        public bool IsWall(int x, int y)
        {
            char c = this[x, y];
            if (c == '#') return true;
            if (c != ' ') return false;
            for (int dx = -2; dx <= 2; dx++)
            for (int dy = -2; dy <= 2; dy++)
            {
                char n = this[x + dx, y + dy];
                if (n != ' ' && n != '#') return true;
            }
            return false;
        }

        /// <summary>
        /// Which floor goes under an object cell (lamp, memory...): the most common floor
        /// character around it, so a lamp on grass gets grass under it.
        /// </summary>
        public char FloorUnder(int x, int y)
        {
            char c = this[x, y];
            if (IsFloorChar(c)) return c;
            for (int r = 1; r <= 3; r++)
            {
                var counts = new Dictionary<char, int>();
                for (int dx = -r; dx <= r; dx++)
                for (int dy = -r; dy <= r; dy++)
                {
                    char n = this[x + dx, y + dy];
                    if (!IsFloorChar(n)) continue;
                    counts.TryGetValue(n, out int k);
                    counts[n] = k + 1;
                }
                char best = '\0';
                int bestCount = 0;
                foreach (var kv in counts)
                    if (kv.Value > bestCount) { best = kv.Key; bestCount = kv.Value; }
                if (bestCount > 0) return best;
            }
            return '.';
        }

        /// <summary>All cells holding character c, in reading order (top row first, left to right).</summary>
        public List<(int x, int y)> Find(char c)
        {
            var result = new List<(int, int)>();
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (cells[x, y] == c) result.Add((x, y));
            return result;
        }

        /// <summary>Walkable for the player (floors and pickups; not walls, furniture, glass, bushes or pits).</summary>
        public bool IsWalkable(int x, int y)
        {
            char c = this[x, y];
            return c != ' ' && c != '#' && c != 'T' && c != 'g' && c != 'b' && c != 'O' && c != 'Z' && c != 'U';
        }

        /// <summary>Text dump with walls drawn, handy for checking a map in the Console.</summary>
        public string ToAscii()
        {
            var sb = new StringBuilder();
            for (int y = -2; y <= Height + 1; y++)
            {
                for (int x = -2; x <= Width + 1; x++)
                {
                    char c = this[x, y];
                    sb.Append(c == ' ' ? (IsWall(x, y) ? '#' : ' ') : c);
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
