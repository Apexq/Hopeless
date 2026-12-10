using System.IO;
using UnityEngine;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// A tiny pixel-art canvas. Coordinates are (x right, y DOWN) like an image editor;
    /// they are flipped when saved because Unity textures start at the bottom.
    /// </summary>
    public class PixelPainter
    {
        public readonly int Width;
        public readonly int Height;
        readonly Color32[] pixels;
        readonly System.Random random;

        public PixelPainter(int width, int height, int seed = 1)
        {
            Width = width;
            Height = height;
            pixels = new Color32[width * height];
            random = new System.Random(seed);
        }

        public float Rand() => (float)random.NextDouble();

        public bool Inside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public Color32 Get(int x, int y) => Inside(x, y) ? pixels[(Height - 1 - y) * Width + x] : new Color32(0, 0, 0, 0);

        public void Set(int x, int y, Color c)
        {
            if (!Inside(x, y)) return;
            pixels[(Height - 1 - y) * Width + x] = c;
        }

        public void Fill(Color c)
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++) Set(x, y, c);
        }

        /// <summary>Fills with a colour plus per-pixel brightness noise (+-amount).</summary>
        public void FillNoise(Color c, float amount)
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++) Set(x, y, Shade(c, (Rand() * 2f - 1f) * amount));
        }

        public void Rect(int x, int y, int w, int h, Color c)
        {
            for (int iy = y; iy < y + h; iy++)
            for (int ix = x; ix < x + w; ix++) Set(ix, iy, c);
        }

        public void Circle(float cx, float cy, float r, Color c)
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                if (dx * dx + dy * dy <= r * r) Set(x, y, c);
            }
        }

        public void Ellipse(float cx, float cy, float rx, float ry, Color c)
        {
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                if (dx * dx + dy * dy <= 1f) Set(x, y, c);
            }
        }

        public void Line(int x0, int y0, int x1, int y1, Color c)
        {
            int dx = Mathf.Abs(x1 - x0), dy = -Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, err = dx + dy;
            while (true)
            {
                Set(x0, y0, c);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 >= dy) { err += dy; x0 += sx; }
                if (e2 <= dx) { err += dx; y0 += sy; }
            }
        }

        /// <summary>Draws a 1px outline around every opaque pixel (on transparent neighbours).</summary>
        public void Outline(Color c)
        {
            var copy = (Color32[])pixels.Clone();
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                if (copy[(Height - 1 - y) * Width + x].a > 0) continue;
                bool edge = false;
                for (int k = 0; k < 4 && !edge; k++)
                {
                    int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                    if (nx < 0 || ny < 0 || nx >= Width || ny >= Height) continue;
                    if (copy[(Height - 1 - ny) * Width + nx].a > 100) edge = true;
                }
                if (edge) Set(x, y, c);
            }
        }

        /// <summary>Applies a function to every opaque pixel (used to make desaturated "heavy" frames).</summary>
        public void Tint(System.Func<Color, Color> f)
        {
            for (int i = 0; i < pixels.Length; i++)
                if (pixels[i].a > 0) pixels[i] = f(pixels[i]);
        }

        public static Color Shade(Color c, float amount) =>
            new Color(Mathf.Clamp01(c.r + amount), Mathf.Clamp01(c.g + amount), Mathf.Clamp01(c.b + amount), c.a);

        public static Color Rgb(int r, int g, int b, int a = 255) => new Color32((byte)r, (byte)g, (byte)b, (byte)a);

        public void SavePng(string assetPath)
        {
            var tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            tex.SetPixels32(pixels);
            tex.Apply();
            string full = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            File.WriteAllBytes(full, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
