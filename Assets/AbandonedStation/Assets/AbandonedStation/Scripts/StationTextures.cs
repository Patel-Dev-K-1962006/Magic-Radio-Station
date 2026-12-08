using UnityEngine;

namespace AbandonedStation
{
    /// Procedural textures: concrete, tiles, puzzle symbols, scratches, plaque, vending machine, ghost...
    /// Symbol indices: 0 Circle, 1 Triangle, 2 Square, 3 Cross, 4 Diamond.
    public static class StationTextures
    {
        public const int SymbolCount = 5;

        // ------------------------------------------------------------ plumbing
        static Texture2D MakeTex(Color32[] px, int w, int h, bool repeat, bool mips)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, mips);
            t.SetPixels32(px);
            t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Bilinear;
            if (mips) t.anisoLevel = 4;
            t.Apply(mips);
            return t;
        }

        static Texture2D MakeMask(float[] a, int w, int h)
        {
            var px = new Color32[a.Length];
            for (int i = 0; i < a.Length; i++)
                px[i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a[i]) * 255f));
            return MakeTex(px, w, h, false, false);
        }

        static float White(System.Random r) { return (float)(r.NextDouble() * 2.0 - 1.0); }

        // ------------------------------------------------------------ tileable noise
        static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1442695041;
                h = (h ^ (h >> 13)) * 1274126177;
                h ^= h >> 16;
                return (h & 0xFFFF) / 65535f;
            }
        }

        static int Mod(int a, int m) { int r = a % m; return r < 0 ? r + m : r; }
        static float Smooth(float t) { return t * t * (3f - 2f * t); }

        static float VNoise(float x, float y, int period, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = Smooth(x - x0), fy = Smooth(y - y0);
            int xa = Mod(x0, period), xb = Mod(x0 + 1, period), ya = Mod(y0, period), yb = Mod(y0 + 1, period);
            float a = Hash(xa, ya, seed), b = Hash(xb, ya, seed), c = Hash(xa, yb, seed), d = Hash(xb, yb, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static float Fbm(float u, float v, int basePeriod, int seed)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            int p = basePeriod;
            for (int o = 0; o < 4; o++)
            {
                sum += VNoise(u * p, v * p, p, seed + o * 17) * amp;
                norm += amp;
                amp *= 0.5f;
                p *= 2;
            }
            return sum / norm;
        }

        // ------------------------------------------------------------ surfaces
        public static Texture2D Concrete(int seed)
        {
            const int S = 256;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float u = x / (float)S, v = y / (float)S;
                    float n = Fbm(u, v, 4, seed);
                    float fine = Hash(x, y, seed + 5);
                    float stain = Mathf.Clamp01((Fbm(u, v, 2, seed + 9) - 0.5f) * 3f);
                    float g = 0.62f + 0.4f * (n - 0.5f) + 0.07f * (fine - 0.5f) - 0.22f * stain;
                    byte b = (byte)(Mathf.Clamp01(g) * 255f);
                    px[y * S + x] = new Color32(b, b, b, 255);
                }
            return MakeTex(px, S, S, true, true);
        }

        public static Texture2D Tiles()
        {
            const int S = 256, cell = 64;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    int cx = x % cell, cy = y % cell;
                    bool grout = cx < 2 || cy < 2;
                    float tv = Hash(x / cell, y / cell, 31);
                    float dirt = Fbm(x / (float)S, y / (float)S, 4, 7);
                    float g = grout ? 0.28f : 0.80f + 0.1f * (tv - 0.5f);
                    g *= 0.62f + 0.55f * dirt;
                    if (!grout)
                    {
                        float edge = Mathf.Min(Mathf.Min(cx, cell - 1 - cx), Mathf.Min(cy, cell - 1 - cy)) / 6f;
                        g *= 0.9f + 0.1f * Mathf.Clamp01(edge);
                    }
                    px[y * S + x] = new Color32(
                        (byte)(Mathf.Clamp01(g * 0.92f) * 255f),
                        (byte)(Mathf.Clamp01(g) * 255f),
                        (byte)(Mathf.Clamp01(g * 0.94f) * 255f), 255);
                }
            return MakeTex(px, S, S, true, true);
        }

        // ------------------------------------------------------------ strokes & symbols
        static void Stamp(float[] a, int W, int H, float cx, float cy, float r)
        {
            int xa = Mathf.Max(0, (int)(cx - r - 2)), xb = Mathf.Min(W - 1, (int)(cx + r + 2));
            int ya = Mathf.Max(0, (int)(cy - r - 2)), yb = Mathf.Min(H - 1, (int)(cy + r + 2));
            for (int y = ya; y <= yb; y++)
                for (int x = xa; x <= xb; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                    float v = Mathf.Clamp01(r + 1f - d);
                    int idx = y * W + x;
                    if (v > a[idx]) a[idx] = v;
                }
        }

        static void Stroke(float[] a, int W, int H, Vector2 p0, Vector2 p1, float r, float rough, System.Random rng)
        {
            float len = Vector2.Distance(p0, p1);
            int steps = Mathf.Max(2, (int)(len * 1.5f));
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = Vector2.Lerp(p0, p1, i / (float)steps);
                float rr = r * (1f + rough * White(rng));
                if (rough > 0f) p += new Vector2(White(rng), White(rng)) * rough * r * 0.6f;
                Stamp(a, W, H, p.x, p.y, Mathf.Max(0.8f, rr));
            }
        }

        static Vector2[] P(params float[] c)
        {
            var r = new Vector2[c.Length / 2];
            for (int i = 0; i < r.Length; i++) r[i] = new Vector2(c[i * 2], c[i * 2 + 1]);
            return r;
        }

        static Vector2[] CirclePath()
        {
            var r = new Vector2[29];
            for (int i = 0; i <= 28; i++)
            {
                float ang = i / 28f * Mathf.PI * 2f;
                r[i] = new Vector2(0.5f + Mathf.Cos(ang) * 0.34f, 0.5f + Mathf.Sin(ang) * 0.34f);
            }
            return r;
        }

        static readonly Vector2[][][] Paths =
        {
            new[] { CirclePath() },
            new[] { P(0.5f, 0.86f, 0.14f, 0.2f, 0.86f, 0.2f, 0.5f, 0.86f) },
            new[] { P(0.2f, 0.2f, 0.8f, 0.2f, 0.8f, 0.8f, 0.2f, 0.8f, 0.2f, 0.2f) },
            new[] { P(0.2f, 0.2f, 0.8f, 0.8f), P(0.2f, 0.8f, 0.8f, 0.2f) },
            new[] { P(0.5f, 0.88f, 0.85f, 0.5f, 0.5f, 0.12f, 0.15f, 0.5f, 0.5f, 0.88f) }
        };

        static void DrawSymbol(float[] a, int W, int H, int idx, float ox, float oy, float size, float r, float rough, System.Random rng)
        {
            foreach (var line in Paths[idx])
                for (int i = 0; i < line.Length - 1; i++)
                    Stroke(a, W, H,
                        new Vector2(ox + line[i].x * size, oy + line[i].y * size),
                        new Vector2(ox + line[i + 1].x * size, oy + line[i + 1].y * size), r, rough, rng);
        }

        static Texture2D[] iconCache;

        /// Clean symbol (slots on the keypad and the HUD journal).
        public static Texture2D SymbolIcon(int idx)
        {
            if (iconCache == null) iconCache = new Texture2D[SymbolCount];
            if (iconCache[idx] == null)
            {
                const int S = 128;
                var a = new float[S * S];
                DrawSymbol(a, S, S, idx, 8f, 8f, S - 16f, 5f, 0f, new System.Random(idx + 1));
                iconCache[idx] = MakeMask(a, S, S);
            }
            return iconCache[idx];
        }

        /// Symbol clawed into a wall (rough, repeated strokes).
        public static Texture2D GougedSymbol(int idx)
        {
            const int S = 256;
            var a = new float[S * S];
            for (int pass = 0; pass < 3; pass++)
            {
                float off = (pass - 1) * 3.5f;
                DrawSymbol(a, S, S, idx, 30f + off, 30f - off, 196f, 4.2f, 0.55f, new System.Random(100 + pass * 7 + idx));
            }
            return MakeMask(a, S, S);
        }

        /// Old painted station emblem: ring + symbol, eroded by age.
        public static Texture2D Emblem(int idx)
        {
            const int S = 256;
            var a = new float[S * S];
            var rng = new System.Random(55 + idx);
            for (int i = 0; i < 90; i++)
            {
                float a0 = i / 90f * Mathf.PI * 2f, a1 = (i + 1) / 90f * Mathf.PI * 2f;
                Stroke(a, S, S,
                    new Vector2(128f + Mathf.Cos(a0) * 112f, 128f + Mathf.Sin(a0) * 112f),
                    new Vector2(128f + Mathf.Cos(a1) * 112f, 128f + Mathf.Sin(a1) * 112f), 4f, 0f, rng);
            }
            DrawSymbol(a, S, S, idx, 54f, 54f, 148f, 6f, 0.05f, rng);
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                    a[y * S + x] *= Mathf.Clamp01((Fbm(x / (float)S, y / (float)S, 3, 21) - 0.3f) * 3.5f);
            return MakeMask(a, S, S);
        }

        static readonly string[][] DigitGlyphs =
        {
            new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" }, // 1
            new[] { "01110", "10001", "00001", "00010", "00100", "01000", "11111" }, // 2
            new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" }, // 3
            new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" }, // 4
            new[] { "11111", "10000", "11110", "00001", "00001", "10001", "01110" }  // 5
        };

        public const float LegendAspect = 480f / 132f;

        /// Maintenance decal: the five symbols, numbered 1-5 (maps knock counts to symbols).
        public static Texture2D Legend()
        {
            const int cell = 96, W = cell * SymbolCount, H = 132;
            var a = new float[W * H];
            var rng = new System.Random(5);
            for (int i = 0; i < SymbolCount; i++)
            {
                DrawSymbol(a, W, H, i, i * cell + 14f, 52f, 68f, 3.2f, 0f, rng);
                var g = DigitGlyphs[i];
                for (int gy = 0; gy < 7; gy++)
                    for (int gx = 0; gx < 5; gx++)
                    {
                        if (g[gy][gx] != '1') continue;
                        int x0 = i * cell + 35 + gx * 5, y0 = 8 + (6 - gy) * 5;
                        for (int yy = 0; yy < 4; yy++)
                            for (int xx = 0; xx < 4; xx++)
                                a[(y0 + yy) * W + x0 + xx] = 1f;
                    }
            }
            return MakeMask(a, W, H);
        }

        public static Texture2D BlankSlot()
        {
            const int S = 128;
            var a = new float[S * S];
            for (int y = 60; y < 68; y++)
                for (int x = 40; x < 88; x++)
                    a[y * S + x] = 1f;
            return MakeMask(a, S, S);
        }

        // ------------------------------------------------------------ scratches
        public static Texture2D Scratches()
        {
            const int S = 256;
            var a = new float[S * S];
            for (int k = 0; k < 4; k++)
            {
                float x0 = 50 + k * 48 + (k % 2) * 6, y0 = 240;
                float x1 = x0 + 34 + k * 3, y1 = 14 + k * 6;
                const int steps = 220;
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    float x = Mathf.Lerp(x0, x1, t) + Mathf.Sin(t * 5f + k) * 3f;
                    float y = Mathf.Lerp(y0, y1, t);
                    Stamp(a, S, S, x, y, Mathf.Lerp(3.2f, 0.8f, t * t));
                }
            }
            return MakeMask(a, S, S);
        }

        // ------------------------------------------------------------ plaque, ghost, vending, vignette
        /// Rows of worn lettering. The top ~45% stays empty so the emblem can sit there.
        public static Texture2D PlaqueLines()
        {
            const int W = 256, H = 160;
            var a = new float[W * H];
            var rng = new System.Random(9);
            int[] rows = { 70, 54, 38, 22 };
            for (int r = 0; r < rows.Length; r++)
            {
                int x = 24;
                int end = (r == rows.Length - 1) ? 150 : 232;
                while (x < end)
                {
                    int w = 8 + rng.Next(0, 22);
                    if (x + w > end) w = end - x;
                    for (int yy = rows[r]; yy < rows[r] + 7; yy++)
                        for (int xx = x; xx < x + w; xx++)
                            a[yy * W + xx] = 0.85f;
                    x += w + 6 + rng.Next(0, 6);
                }
            }
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    a[y * W + x] *= Mathf.Clamp01((Fbm(x / (float)W, y / (float)H, 4, 13) - 0.25f) * 3f);
            return MakeMask(a, W, H);
        }

        static float Ell(float x, float y, float cx, float cy, float rx, float ry)
        {
            float dx = (x - cx) / rx, dy = (y - cy) / ry;
            return Mathf.Clamp01((1f - Mathf.Sqrt(dx * dx + dy * dy)) * 4f);
        }

        /// Head-and-shoulders silhouette that dissolves at the feet. Aspect 1:2.
        public static Texture2D Ghost()
        {
            const int W = 128, H = 256;
            var a = new float[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float v = Mathf.Max(Ell(x, y, 64, 214, 19, 23), Mathf.Max(Ell(x, y, 64, 188, 9, 14), Ell(x, y, 64, 96, 44, 92)));
                    float fade = Mathf.Clamp01(y / 40f);
                    float wear = 0.7f + 0.3f * Fbm(x / (float)W, y / (float)H, 4, 3);
                    a[y * W + x] = v * fade * wear;
                }
            return MakeMask(a, W, H);
        }

        public static Texture2D VendingFront()
        {
            const int W = 256, H = 384;
            var px = new Color32[W * H];
            var bg = new Color32(14, 18, 26, 255);
            for (int i = 0; i < px.Length; i++) px[i] = bg;
            var rng = new System.Random(8);
            Color[] pal =
            {
                new Color(0.9f, 0.2f, 0.2f), new Color(0.2f, 0.6f, 0.9f), new Color(0.95f, 0.8f, 0.2f),
                new Color(0.3f, 0.8f, 0.4f), new Color(0.9f, 0.5f, 0.2f), new Color(0.8f, 0.3f, 0.7f)
            };
            const int cols = 4, rows = 5, gx = 14, gy = 62, cw = 56, ch = 54;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    if (rng.NextDouble() < 0.25) continue;   // empty slot
                    Color col = pal[rng.Next(pal.Length)];
                    int x0 = gx + c * cw + 5, y0 = gy + r * ch + 6;
                    for (int yy = 0; yy < ch - 14; yy++)
                        for (int xx = 0; xx < cw - 11; xx++)
                        {
                            float k = 0.65f + 0.35f * (yy / (float)(ch - 14));
                            px[(y0 + yy) * W + x0 + xx] = new Color(col.r * k, col.g * k, col.b * k, 1f);
                        }
                }
            for (int y = 346; y < H; y++)
                for (int x = 0; x < W; x++)
                    px[y * W + x] = new Color32(235, 240, 255, 255);
            return MakeTex(px, W, H, false, false);
        }

        public static Texture2D Vignette()
        {
            const int S = 128;
            var px = new Color32[S * S];
            var c = new Vector2(S * 0.5f, S * 0.5f);
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), c) / (S * 0.5f * 1.414f);
                    float a = Smooth(Mathf.Clamp01((d - 0.35f) / 0.65f));
                    px[y * S + x] = new Color32(0, 0, 0, (byte)(a * 255f));
                }
            return MakeTex(px, S, S, false, false);
        }
    }
}
