// Generates all of the game's pixel art: Assets/Atlas.png (every sprite packed into one atlas),
// Assets/Atlas.json (sprite name to [x, y, w, h]) and Assets/Icon.png. No packages, and the output is
// deterministic (seeded randomness, same bytes every run). File-based app - run from the repo root:
// `dotnet run --file Scripts/MakeArt.cs` (--file stops dotnet from running the game project instead).

using System.IO.Compression;
using System.Text;

if (!Directory.Exists("Scripts"))
{
    Console.Error.WriteLine("Run from the repo root.");
    return 1;
}

Art.Generate("Assets");
return 0;

readonly record struct Rgba(byte R, byte G, byte B, byte A = 255)
{
    public static Rgba Hex(string hex, int alpha = 255) => new(Convert.ToByte(hex.Substring(0, 2), 16), Convert.ToByte(hex.Substring(2, 2), 16), Convert.ToByte(hex.Substring(4, 2), 16), (byte)alpha);

    public static implicit operator Rgba(string hex) => Hex(hex);

    public Rgba Mix(Rgba other, float t) => new(Lerp(R, other.R, t), Lerp(G, other.G, t), Lerp(B, other.B, t), A);

    public Rgba WithAlpha(int alpha) => new(R, G, B, (byte)alpha);

    private static byte Lerp(byte a, byte b, float t) => (byte)Math.Clamp((int)MathF.Round(a + ((b - a) * t)), 0, 255);
}

// Three tone shading ramp. Shadows drift toward plum and highlights toward warm cream.
readonly record struct Ramp(Rgba Dark, Rgba Mid, Rgba Light)
{
    public static Ramp Of(Rgba mid) => new(mid.Mix("3b2149", 0.34f), mid, mid.Mix("fff1bd", 0.34f));

    public static implicit operator Ramp(string hex) => Of(Rgba.Hex(hex));
}

sealed class Canvas(int width, int height)
{
    private static readonly Rgba Ink = "2b1a2c";
    private readonly Rgba[] pixels = new Rgba[width * height];

    public int W => width;

    public int H => height;

    public Rgba Get(int x, int y) => x < 0 || y < 0 || x >= width || y >= height ? default : pixels[(y * width) + x];

    public bool Solid(int x, int y) => Get(x, y).A >= 160;

    public Canvas Px(int x, int y, Rgba c)
    {
        if (x < 0 || y < 0 || x >= width || y >= height || c.A == 0)
        {
            return this;
        }

        int i = (y * width) + x;
        Rgba under = pixels[i];
        if (c.A == 255 || under.A == 0)
        {
            pixels[i] = c;
            return this;
        }

        float sa = c.A / 255f;
        float da = under.A / 255f;
        float oa = sa + (da * (1 - sa));
        pixels[i] = new Rgba(
            (byte)(((c.R * sa) + (under.R * da * (1 - sa))) / oa),
            (byte)(((c.G * sa) + (under.G * da * (1 - sa))) / oa),
            (byte)(((c.B * sa) + (under.B * da * (1 - sa))) / oa),
            (byte)(oa * 255));
        return this;
    }

    // Writes a pixel wrapping around the edges, for seamless tiles.
    public void Wrap(int x, int y, Rgba c) => Px(((x % width) + width) % width, ((y % height) + height) % height, c);

    public void Clear(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < width && y < height)
        {
            pixels[(y * width) + x] = default;
        }
    }

    public Canvas Rect(int x, int y, int w, int h, Rgba c)
    {
        for (int j = y; j < y + h; j++)
        {
            for (int i = x; i < x + w; i++)
            {
                Px(i, j, c);
            }
        }

        return this;
    }

    // A rectangle with a lit top/left edge and a shaded bottom/right edge.
    public Canvas Box(int x, int y, int w, int h, Ramp r)
    {
        Rect(x, y, w, h, r.Mid);
        Rect(x, y, w, 1, r.Light);
        Rect(x, y, 1, h, r.Light);
        Rect(x, y + h - 1, w, 1, r.Dark);
        Rect(x + w - 1, y, 1, h, r.Dark);
        return this;
    }

    public Canvas Line(int x0, int y0, int x1, int y1, Rgba c)
    {
        int n = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
        for (int i = 0; i <= n; i++)
        {
            float t = n == 0 ? 0 : i / (float)n;
            Px((int)MathF.Floor(x0 + ((x1 - x0) * t) + 0.5f), (int)MathF.Floor(y0 + ((y1 - y0) * t) + 0.5f), c);
        }

        return this;
    }

    public Canvas Ellipse(float cx, float cy, float rx, float ry, Rgba c)
    {
        for (int y = (int)(cy - ry) - 1; y <= (int)(cy + ry) + 1; y++)
        {
            for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;
                if ((dx * dx) + (dy * dy) <= 1f)
                {
                    Px(x, y, c);
                }
            }
        }

        return this;
    }

    // An ellipse shaded as a rounded form lit from the top left.
    public Canvas Ball(float cx, float cy, float rx, float ry, Ramp r)
    {
        for (int y = (int)(cy - ry) - 1; y <= (int)(cy + ry) + 1; y++)
        {
            for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;
                if ((dx * dx) + (dy * dy) > 1f)
                {
                    continue;
                }

                float lit = (-dx - dy) * 0.707f;
                Px(x, y, lit > 0.38f ? r.Light : lit < -0.32f ? r.Dark : r.Mid);
            }
        }

        return this;
    }

    public Canvas Poly(Rgba c, params (int X, int Y)[] points)
    {
        int minY = points.Min(p => p.Y);
        int maxY = points.Max(p => p.Y);
        for (int y = minY; y <= maxY; y++)
        {
            float sy = Math.Clamp(y + 0.5f, minY + 0.01f, maxY - 0.01f);
            List<float> xs = [];
            for (int i = 0; i < points.Length; i++)
            {
                (int X, int Y) a = points[i];
                (int X, int Y) b = points[(i + 1) % points.Length];
                if ((a.Y <= sy && b.Y > sy) || (b.Y <= sy && a.Y > sy))
                {
                    xs.Add(a.X + ((sy - a.Y) / (b.Y - a.Y) * (b.X - a.X)));
                }
            }

            xs.Sort();
            for (int i = 0; i + 1 < xs.Count; i += 2)
            {
                for (int x = (int)MathF.Floor(xs[i]); x <= (int)MathF.Ceiling(xs[i + 1]); x++)
                {
                    if (x + 0.5f >= xs[i] && x + 0.5f <= xs[i + 1] + 0.01f)
                    {
                        Px(x, y, c);
                    }
                }
            }
        }

        return this;
    }

    // Draws string art; characters missing from the palette (such as '.') are skipped.
    public Canvas Stamp(int x, int y, Dictionary<char, Rgba> palette, params string[] rows)
    {
        for (int j = 0; j < rows.Length; j++)
        {
            for (int i = 0; i < rows[j].Length; i++)
            {
                if (palette.TryGetValue(rows[j][i], out Rgba c))
                {
                    Px(x + i, y + j, c);
                }
            }
        }

        return this;
    }

    public Canvas Blit(Canvas src, int x, int y)
    {
        for (int j = 0; j < src.H; j++)
        {
            for (int i = 0; i < src.W; i++)
            {
                Px(x + i, y + j, src.Get(i, j));
            }
        }

        return this;
    }

    public Canvas Flip()
    {
        Canvas result = new(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                result.Px(width - 1 - x, y, Get(x, y));
            }
        }

        return result;
    }

    // Rotates a square canvas a quarter turn clockwise.
    public Canvas Rotate()
    {
        Canvas result = new(height, width);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                result.Px(height - 1 - y, x, Get(x, y));
            }
        }

        return result;
    }

    // Adds a 1px outline around the opaque pixels, tinted by the color it borders.
    public Canvas Outline(float strength = 0.8f)
    {
        List<(int X, int Y, Rgba C)> edges = [];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Solid(x, y))
                {
                    continue;
                }

                Rgba? near = Solid(x, y - 1) ? Get(x, y - 1)
                    : Solid(x - 1, y) ? Get(x - 1, y)
                    : Solid(x + 1, y) ? Get(x + 1, y)
                    : Solid(x, y + 1) ? Get(x, y + 1)
                    : (Rgba?)null;
                if (near is Rgba n)
                {
                    edges.Add((x, y, n.WithAlpha(255).Mix(Ink, strength)));
                }
            }
        }

        foreach ((int x, int y, Rgba c) in edges)
        {
            pixels[(y * width) + x] = c;
        }

        return this;
    }

    public Canvas Scale(int factor)
    {
        Canvas result = new(width * factor, height * factor);
        for (int y = 0; y < result.H; y++)
        {
            for (int x = 0; x < result.W; x++)
            {
                result.Px(x, y, Get(x / factor, y / factor));
            }
        }

        return result;
    }

    // Raw scanlines with the PNG "none" filter byte in front of each.
    public byte[] Scanlines()
    {
        byte[] data = new byte[height * ((width * 4) + 1)];
        int i = 0;
        for (int y = 0; y < height; y++)
        {
            data[i++] = 0;
            for (int x = 0; x < width; x++)
            {
                Rgba c = pixels[(y * width) + x];
                data[i++] = c.R;
                data[i++] = c.G;
                data[i++] = c.B;
                data[i++] = c.A;
            }
        }

        return data;
    }
}

static class Png
{
    private static readonly uint[] Table = MakeTable();

    public static void Save(string path, Canvas image)
    {
        using FileStream file = File.Create(path);
        file.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        byte[] header = new byte[13];
        BigEndian(header, 0, (uint)image.W);
        BigEndian(header, 4, (uint)image.H);
        header[8] = 8;
        header[9] = 6;
        Chunk(file, "IHDR", header);
        using MemoryStream packed = new();
        using (ZLibStream zlib = new(packed, CompressionLevel.SmallestSize, true))
        {
            zlib.Write(image.Scanlines());
        }

        Chunk(file, "IDAT", packed.ToArray());
        Chunk(file, "IEND", []);
    }

    private static void Chunk(Stream stream, string type, byte[] data)
    {
        byte[] body = [.. Encoding.ASCII.GetBytes(type), .. data];
        byte[] number = new byte[4];
        BigEndian(number, 0, (uint)data.Length);
        stream.Write(number);
        stream.Write(body);
        uint crc = 0xFFFFFFFF;
        foreach (byte b in body)
        {
            crc = Table[(crc ^ b) & 0xFF] ^ (crc >> 8);
        }

        BigEndian(number, 0, crc ^ 0xFFFFFFFF);
        stream.Write(number);
    }

    private static void BigEndian(byte[] target, int offset, uint value)
    {
        target[offset] = (byte)(value >> 24);
        target[offset + 1] = (byte)(value >> 16);
        target[offset + 2] = (byte)(value >> 8);
        target[offset + 3] = (byte)value;
    }

    private static uint[] MakeTable()
    {
        uint[] table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++)
            {
                c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
            }

            table[n] = c;
        }

        return table;
    }
}

static partial class Art
{
    private const int AtlasWidth = 1024;
    private static readonly List<(string Name, Canvas Image)> Sprites = [];

    // Shared palette for hand drawn string art.
    private static readonly Dictionary<char, Rgba> P = new()
    {
        ['w'] = "a4693a", ['W'] = "cf9a5c", ['v'] = "70422a",
        ['r'] = "cc463c", ['R'] = "ee7a60", ['q'] = "8e2c38",
        ['o'] = "e2862c", ['O'] = "f8b44a", ['p'] = "a85624",
        ['y'] = "f0c638", ['Y'] = "fdea80", ['u'] = "bc8a28",
        ['g'] = "4c9c3e", ['G'] = "8ccc50", ['f'] = "2c6a38",
        ['b'] = "3e7ac2", ['B'] = "78b8ea", ['d'] = "2c4a8a",
        ['h'] = "8c54b6", ['H'] = "bd8ade", ['i'] = "5a3280",
        ['e'] = "f2ecdc", ['E'] = "ffffff", ['c'] = "c2b8b4",
        ['s'] = "8e8c98", ['S'] = "bcbac4", ['t'] = "5e5a6c",
        ['a'] = "d8ae74", ['A'] = "f2d6a2", ['z'] = "a67a4e",
        ['j'] = "e8869c", ['J'] = "f8c2ca",
        ['x'] = "46c4c0", ['X'] = "aef4e4",
        ['k'] = "3a2434", ['l'] = "7c4a2c", ['L'] = "a06c40",
    };

    public static void Generate(string folder)
    {
        Tiles();
        Terrain();
        Nature();
        Objects();
        Crops();
        Buildings();
        Portraits();
        Enemies();
        Effects();
        Ambience();
        Items();
        Ranch();
        Machines();
        Orchard();
        Scenery();
        Frontier();
        Highlands();
        Keepsakes();
        Wardrobe();
        Marsh();
        Newcomers();
        Pantry();
        Triumphs();
        Seasonal();
        Desert();
        Travellers();
        Charting();
        Isle();
        Homestead();
        Grove();
        Barrow();
        Stargazing();
        Kennelmates();
        Stall();
        LostProperty();
        Minstrelsy();
        Alchemist();
        Tailor();
        Frostpeak();
        Reef();
        Volcano();
        Racing();
        Pedestal();
        Rosette();
        Books();
        SnowAndSand();
        Birdlife();
        Landscaping();
        Pottery();
        Fields();
        Slimekeeping();
        ArenaGrounds();
        SupperService();
        Headland();
        Hollow();
        LanternNight();
        Interface();
        Facings();
        Autotiles();
        Edges();
        Directory.CreateDirectory(folder);
        Pack(folder);
        Png.Save(Path.Combine(folder, "Icon.png"), Icon());
    }

    private static void Add(string name, Canvas image) => Sprites.Add((name, image));

    // A stable per-name seed (string.GetHashCode differs between runs).
    private static Random Seeded(string name)
    {
        uint hash = 2166136261;
        foreach (char ch in name)
        {
            hash = (hash ^ ch) * 16777619;
        }

        return new Random((int)(hash & 0x7FFFFFFF));
    }

    private static Canvas New(int w, int h) => new(w, h);

    // The ground shadows cast by trees, bushes and buildings: stepped, translucent and darkest toward the middle, shown cosmetically by WorldView.
    private static Canvas SoftEllipse(int w, int h)
    {
        Canvas c = New(w, h);
        float[] insets = [1f, 0.86f, 0.7f, 0.52f];
        byte[] alphas = [36, 38, 42, 48];

        for (int i = 0; i < insets.Length; i++)
        {
            c.Ellipse(w / 2f, h / 2f, w / 2f * insets[i], h / 2f * insets[i], Rgba.Hex("180c20", alphas[i]));
        }

        return c;
    }

    private static Canvas SoftBlock()
    {
        Canvas c = New(16, 16);
        byte[] alphas = [14, 18, 22, 26, 30];

        for (int i = 0; i < alphas.Length; i++)
        {
            c.Rect(i, i, 16 - (2 * i), 16 - (2 * i), Rgba.Hex("180c20", alphas[i]));
        }

        foreach ((int x, int y) in ((int, int)[])[(0, 0), (15, 0), (0, 15), (15, 15), (1, 0), (0, 1), (14, 0), (15, 1), (0, 14), (1, 15), (15, 14), (14, 15)])
        {
            c.Clear(x, y);
        }

        return c;
    }

    // Draws a part on its own canvas and outlines it, so overlapping parts stay separated.
    private static void Part(Canvas target, Action<Canvas> draw, float strength = 0.72f)
    {
        Canvas layer = new(target.W, target.H);
        draw(layer);
        target.Blit(layer.Outline(strength), 0, 0);
    }

    private static Dictionary<char, Rgba> With(params (char Key, Rgba Color)[] overrides)
    {
        Dictionary<char, Rgba> palette = new(P);
        foreach ((char key, Rgba color) in overrides)
        {
            palette[key] = color;
        }

        return palette;
    }

    private static void Pack(string folder)
    {
        List<(string Name, Canvas Image)> order = [.. Sprites.OrderByDescending(s => s.Image.H).ThenByDescending(s => s.Image.W).ThenBy(s => s.Name, StringComparer.Ordinal)];
        Dictionary<string, (int X, int Y)> places = [];
        int x = 1;
        int y = 1;
        int shelf = 0;
        foreach ((string name, Canvas image) in order)
        {
            if (x + image.W + 1 > AtlasWidth)
            {
                x = 1;
                y += shelf + 1;
                shelf = 0;
            }

            places.Add(name, (x, y));
            x += image.W + 1;
            shelf = Math.Max(shelf, image.H);
        }

        Canvas atlas = new(AtlasWidth, y + shelf + 1);
        StringBuilder json = new("{\n");
        for (int i = 0; i < Sprites.Count; i++)
        {
            (string name, Canvas image) = Sprites[i];
            (int px, int py) = places[name];
            atlas.Blit(image, px, py);
            json.Append($"  \"{name}\": [{px}, {py}, {image.W}, {image.H}]{(i == Sprites.Count - 1 ? "" : ",")}\n");
        }

        json.Append("}\n");
        Png.Save(Path.Combine(folder, "Atlas.png"), atlas);
        File.WriteAllText(Path.Combine(folder, "Atlas.json"), json.ToString());
        Console.WriteLine($"Packed {Sprites.Count} sprites into {atlas.W}x{atlas.H}.");
    }
}

static partial class Art
{
    private static void Speckle(Canvas c, Random rng, Rgba color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            c.Px(rng.Next(c.W), rng.Next(c.H), color);
        }
    }

    // Scatters small shapes on a jittered grid so they stay evenly spread and wrap around the tile.
    private static void Scatter(Random rng, int cells, Action<int, int> draw)
    {
        int size = 16 / cells;
        for (int j = 0; j < cells; j++)
        {
            for (int i = 0; i < cells; i++)
            {
                draw((i * size) + rng.Next(size), (j * size) + rng.Next(size));
            }
        }
    }

    // A soft, roughly round patch of one tone that wraps round the tile; its rim is thinned out so it is not a clean ellipse.
    private static void Blob(Canvas c, Random rng, float cx, float cy, float rx, float ry, Rgba color)
    {
        for (int y = (int)(cy - ry) - 1; y <= (int)(cy + ry) + 1; y++)
        {
            for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;
                float d = (dx * dx) + (dy * dy);
                if (d <= 0.5f || (d <= 1f && rng.Next(3) > 0))
                {
                    c.Wrap(x, y, color);
                }
            }
        }
    }

    // A small tuft of grass blades, a 'v' or a single blade or a pair, darker at the root with a bright tip.
    private static void Tuft(Canvas c, Random rng, int x, int y)
    {
        Rgba root = "3f8a26";
        Rgba blade = "4c9d2a";
        Rgba tip = "9ae045";
        int lean = rng.Next(2) * 2 - 1;
        switch (rng.Next(3))
        {
            case 0:
                c.Wrap(x, y, root);
                c.Wrap(x - 1, y - 1, blade);
                c.Wrap(x + 1, y - 1, blade);
                c.Wrap(x - 1, y - 2, tip);
                c.Wrap(x + 1, y - 2, rng.Next(2) == 0 ? tip : blade);
                break;
            case 1:
                c.Wrap(x, y, root);
                c.Wrap(x, y - 1, blade);
                c.Wrap(x + lean, y - 2, tip);
                break;
            default:
                c.Wrap(x, y, root);
                c.Wrap(x, y - 1, blade);
                c.Wrap(x + 2, y, root);
                c.Wrap(x + 2, y - 1, blade);
                c.Wrap(x + 2 + lean, y - 2, tip);
                break;
        }
    }

    private static Canvas Grass(string name, bool flowers)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "66b52a");
        for (int i = 0; i < 4; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 2 + (rng.NextSingle() * 1.8f), 1.5f + (rng.NextSingle() * 1.2f), "58a424");
        }

        for (int i = 0; i < 3; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 1.6f + (rng.NextSingle() * 1.4f), 1.2f + (rng.NextSingle() * 0.8f), "7cc634");
        }

        Speckle(c, rng, "5aa828", 10);
        Speckle(c, rng, "78c030", 8);
        Scatter(rng, 2, (x, y) => Tuft(c, rng, x, y));
        Tuft(c, rng, rng.Next(16), rng.Next(16));
        if (flowers)
        {
            (Rgba Petal, Rgba Heart)[] kinds = [("f6f0de", "f0b830"), ("f3d24a", "c87a28"), ("ec92b0", "fbe27a")];
            (int X, int Y)[] spots = [(3, 3), (11, 6), (5, 11)];
            for (int i = 0; i < spots.Length; i++)
            {
                (int x, int y) = spots[i];
                c.Px(x, y + 2, "3f7c36");
                c.Px(x - 1, y, kinds[i].Petal);
                c.Px(x + 1, y, kinds[i].Petal);
                c.Px(x, y - 1, kinds[i].Petal);
                c.Px(x, y + 1, kinds[i].Petal.Mix("5a6a40", 0.25f));
                c.Px(x, y, kinds[i].Heart);
            }
        }

        return c;
    }

    private static Canvas Snow(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "e6eef6");
        for (int i = 0; i < 4; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 2.4f + (rng.NextSingle() * 2f), 1.4f + (rng.NextSingle() * 1.2f), "d7e3f1");
        }

        for (int i = 0; i < 3; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 1.8f + (rng.NextSingle() * 1.6f), 1.1f + (rng.NextSingle() * 0.9f), "f3f8fd");
        }

        Speckle(c, rng, "dde7f2", 30);
        Speckle(c, rng, "f4f9fd", 24);
        Scatter(rng, 2, (x, y) =>
        {
            c.Wrap(x, y, "cbd9ea");
            c.Wrap(x + 1, y, "cbd9ea");
            c.Wrap(x, y - 1, "ffffff");
        });
        return c;
    }

    private static Canvas Soil(string name, Rgba baseColor, int pebbles)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, baseColor);
        for (int i = 0; i < 3; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 2 + (rng.NextSingle() * 1.6f), 1.4f + (rng.NextSingle() * 1.2f), baseColor.Mix("6a3410", 0.07f));
            Blob(c, rng, rng.Next(16), rng.Next(16), 1.6f + (rng.NextSingle() * 1.4f), 1.2f + (rng.NextSingle() * 1f), baseColor.Mix("fff1bd", 0.09f));
        }

        Speckle(c, rng, baseColor.Mix("6a3410", 0.16f), 22);
        Speckle(c, rng, baseColor.Mix("fff1bd", 0.16f), 16);
        Scatter(rng, 3, (x, y) =>
        {
            if (rng.Next(9) >= pebbles)
            {
                return;
            }

            c.Wrap(x, y, baseColor.Mix("fff1bd", 0.34f));
            c.Wrap(x + 1, y, baseColor.Mix("fff1bd", 0.18f));
            c.Wrap(x, y + 1, baseColor.Mix("6a3410", 0.26f));
            c.Wrap(x + 1, y + 1, baseColor.Mix("6a3410", 0.26f));
        });
        return c;
    }

    private static Canvas Water(int frame)
    {
        Random rng = Seeded("water");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "3f86c4");
        for (int i = 0; i < 3; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 2.4f + (rng.NextSingle() * 1.8f), 1.2f + (rng.NextSingle() * 0.9f), "3a7cbb");
            Blob(c, rng, rng.Next(16), rng.Next(16), 2f + (rng.NextSingle() * 1.6f), 1f + (rng.NextSingle() * 0.8f), "4893ce");
        }

        Speckle(c, rng, "3b7fbd", 12);
        Speckle(c, rng, "4a95cf", 8);
        (int X, int Y, int L)[] waves = [(1, 3, 5), (10, 7, 4), (3, 12, 4)];
        for (int i = 0; i < waves.Length; i++)
        {
            (int x, int y, int l) = waves[i];
            int shift = frame == 0 ? 0 : (i % 2 == 0 ? 2 : -2);
            for (int k = 0; k < l; k++)
            {
                c.Wrap(x + shift + k, y, k > 0 && k < l - 1 ? "74b8e4" : "559dd3");
                c.Wrap(x + shift + k + 1, y + 1, "3877b6");
            }

            c.Wrap(x + shift + 1 + frame, y, "bfe6f8");
        }

        (int X, int Y)[] sparkles = [(13, 2), (6, 9), (14, 13), (8, 4), (1, 7), (11, 14)];
        for (int i = 0; i < 3; i++)
        {
            (int x, int y) = sparkles[(frame * 3) + i];
            c.Wrap(x, y, "e4f6fd");
            c.Wrap(x - 1, y, "8cc8ec");
            c.Wrap(x + 1, y, "8cc8ec");
        }

        return c;
    }

    // Worn flagstones in four layouts that meet at the edges of a tile, so that a floor of them shows no courses; one is cracked and two have moss in their joints.
    private static Canvas StoneFloor(int variant)
    {
        Random rng = Seeded("stone_floor" + variant);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "67616e");
        (int X, int Y, int W, int H)[][] layouts =
        [
            [(0, 0, 10, 8), (10, 0, 6, 8), (0, 8, 6, 8), (6, 8, 10, 8)],
            [(0, 0, 7, 10), (7, 0, 9, 10), (0, 10, 11, 6), (11, 10, 5, 6)],
            [(0, 0, 16, 7), (0, 7, 8, 9), (8, 7, 8, 9)],
            [(0, 0, 7, 16), (7, 0, 9, 7), (7, 7, 9, 9)],
        ];
        foreach ((int x, int y, int w, int h) in layouts[variant])
        {
            Rgba tone = rng.Next(3) switch { 0 => "989299", 1 => "a09aa0", _ => "a49c9e" };
            for (int j = 0; j < h - 1; j++)
            {
                for (int i = 0; i < w - 1; i++)
                {
                    bool corner = (i == 0 || i == w - 2) && (j == 0 || j == h - 2);
                    if (!corner)
                    {
                        c.Px(x + i, y + j, j == 0 || i == 0 ? tone.Mix("ffffff", 0.14f) : j == h - 2 || i == w - 2 ? tone.Mix("3b2149", 0.13f) : tone);
                    }
                }
            }

            for (int i = 0; i < 4; i++)
            {
                c.Px(x + 1 + rng.Next(w - 3), y + 1 + rng.Next(h - 3), tone.Mix(i % 2 == 0 ? "3b2149" : "fff1bd", 0.14f));
            }
        }

        if (variant == 2)
        {
            foreach ((int x, int y) in new[] { (10, 8), (10, 9), (11, 10), (11, 11), (12, 12) })
            {
                c.Px(x, y, "77717e");
            }
        }

        if (variant % 2 == 1)
        {
            (int x, int y) = variant == 1 ? (6, 9) : (6, 14);
            c.Px(x, y, "5c8440").Px(x + 1, y, "76a04c").Px(x - 1, y, "5c8440").Px(x, y - 1, "76a04c").Px(x, y + 1, "4c6c38");
        }

        return c;
    }

    private static Canvas Planks(string name, Rgba wood, int height, bool nails, Rgba seam)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16);
        for (int row = 0; row * height < 16; row++)
        {
            int y = row * height;
            Rgba tone = row % 2 == 0 ? wood : wood.Mix("ffdf9a", 0.08f);
            c.Rect(0, y, 16, height, tone);
            c.Rect(0, y, 16, 1, tone.Mix("fff1bd", 0.2f));
            c.Rect(0, y + height - 1, 16, 1, seam);
            int joint = (row * 7) + 3;
            c.Rect(joint % 16, y, 1, height - 1, seam);
            for (int i = 0; i < 3; i++)
            {
                int gx = rng.Next(16);
                int gy = y + 1 + rng.Next(height - 2);
                c.Wrap(gx, gy, tone.Mix("3b2149", 0.14f));
                c.Wrap(gx + 1, gy, tone.Mix("3b2149", 0.14f));
            }

            if (nails)
            {
                c.Wrap(joint + 2, y + (height / 2), "5c3a2c");
            }
        }

        return c;
    }

    // Floorboards: three broad boards to a tile with a soft seam between them. Each of the four variants has at most one joint, so that a floor reads as long planks rather than brickwork.
    private static void AddBoards(string name, Rgba wood, Rgba seam)
    {
        for (int variant = 0; variant < 4; variant++)
        {
            string tile = variant == 0 ? name : name + variant;
            Random rng = Seeded(tile);
            Canvas c = New(16, 16);
            foreach ((int row, int y, int height) in new[] { (0, 0, 5), (1, 5, 5), (2, 10, 6) })
            {
                Rgba tone = row == 1 ? wood.Mix("ffdf9a", 0.05f) : row == 2 ? wood.Mix("3b2149", 0.035f) : wood;
                c.Rect(0, y, 16, height, tone).Rect(0, y, 16, 1, tone.Mix("fff1bd", 0.09f)).Rect(0, y + height - 1, 16, 1, seam);

                for (int streak = 0; streak < 2; streak++)
                {
                    int x = rng.Next(16);
                    int grain = y + 1 + rng.Next(height - 2);
                    for (int i = 0; i < 3 + rng.Next(3); i++)
                    {
                        c.Wrap(x + i, grain, tone.Mix("3b2149", 0.09f));
                    }
                }

                if (row == variant)
                {
                    int joint = 3 + (row * 4) + rng.Next(3);
                    c.Rect(joint, y, 1, height - 1, seam).Rect(joint + 1, y + 1, 1, height - 2, tone.Mix("fff1bd", 0.12f));
                }
            }

            Add(tile, c);
        }
    }

    // A raised deck. Its planks lie across the way it runs: "v" runs up and down and "h" from side to side, the mask telling which of
    // its two sides are open (left or top 1, right or bottom 2) and so carry a beam. Posts stand on the open sides, and the pier and
    // shade are laid on the water below and beside it.
    private static void Bridges()
    {
        Rgba wood = "ae7642";
        Rgba seam = "5e3a28";
        Rgba edge = "3a2218";
        Rgba lit = "dca868";
        Rgba side = "8c5a34";
        Rgba cast = Rgba.Hex("3a2216", 80);

        for (int mask = 0; mask < 4; mask++)
        {
            foreach (bool upright in new[] { true, false })
            {
                string name = $"bridge_{(upright ? 'v' : 'h')}{mask}";
                Random rng = Seeded("bridge");
                Canvas c = New(16, 16);

                // Painted as a deck running up and down, then turned about its diagonal for one running across.
                void Put(int x, int y, Rgba color) => c.Px(upright ? x : y, upright ? y : x, color);

                for (int plank = 0; plank < 4; plank++)
                {
                    Rgba tone = plank % 2 == 0 ? wood : wood.Mix("ffdf9a", 0.09f);
                    for (int x = 0; x < 16; x++)
                    {
                        int y = plank * 4;
                        Put(x, y, tone.Mix("fff1bd", 0.18f));
                        Put(x, y + 1, tone);
                        Put(x, y + 2, tone);
                        Put(x, y + 3, seam);
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        Put(4 + rng.Next(8), (plank * 4) + 1 + rng.Next(2), tone.Mix("3b2149", 0.13f));
                    }

                    if (plank % 2 == 0)
                    {
                        Put(5, (plank * 4) + 1, seam);
                        Put(10, (plank * 4) + 2, seam);
                    }
                }

                for (int y = 0; y < 16; y++)
                {
                    if ((mask & 1) != 0)
                    {
                        Put(0, y, edge);
                        Put(1, y, lit);
                        Put(2, y, side);
                        Put(3, y, c.Get(upright ? 3 : y, upright ? y : 3).Mix("3a2216", 0.3f));
                    }

                    if ((mask & 2) != 0)
                    {
                        // The near edge of a deck running across shows the thickness of its beam.
                        Put(12, y, upright ? edge : lit);
                        Put(13, y, upright ? lit : side);
                        Put(14, y, side);
                        Put(15, y, edge);
                        if (upright)
                        {
                            Put(12, y, c.Get(12, y).Mix(lit, 0.35f));
                        }
                    }
                }

                Add(name, c);
            }
        }

        Canvas Post(int x, int y)
        {
            Canvas c = New(16, 16);
            c.Rect(x, y, 5, 8, edge).Rect(x + 1, y + 1, 3, 2, "f0c888").Rect(x + 1, y + 3, 3, 4, side).Rect(x + 1, y + 3, 1, 4, lit).Rect(x + 1, y + 8, 5, 1, cast);
            return c;
        }

        Add("bridge_post_l", Post(0, 3));
        Add("bridge_post_r", Post(11, 3));
        Add("bridge_post_t", Post(5, 0));
        Add("bridge_post_b", Post(5, 7));

        Canvas pier = New(16, 16);
        pier.Rect(0, 0, 16, 5, Rgba.Hex("10284c", 110)).Rect(0, 5, 16, 2, Rgba.Hex("10284c", 55));

        foreach (int x in new[] { 2, 11 })
        {
            pier.Rect(x, 0, 3, 7, edge).Rect(x + 1, 0, 1, 6, side).Rect(x - 1, 7, 5, 1, Rgba.Hex("b4e4f6", 150));
        }

        Add("bridge_pier", pier);
        Add("bridge_shade", New(16, 16).Rect(0, 0, 3, 16, Rgba.Hex("10284c", 100)).Rect(3, 0, 2, 16, Rgba.Hex("10284c", 50)));
    }

    private static Canvas Rug()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "a83c42");
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                int d = Math.Abs(x - 8) + Math.Abs(y - 8);
                if (d == 7)
                {
                    c.Px(x, y, "e0a848");
                }
                else if (d is 4 or 5)
                {
                    c.Px(x, y, "c65848");
                }
                else if (d <= 1)
                {
                    c.Px(x, y, "f0cc70");
                }
                else if (d >= 14)
                {
                    c.Px(x, y, "3f6c78");
                }
                else if (d == 13)
                {
                    c.Px(x, y, "e0a848");
                }
                else if ((x + y) % 2 == 0)
                {
                    c.Px(x, y, "9c3640");
                }
            }
        }

        return c;
    }

    private static Canvas Wall()
    {
        Random rng = Seeded("wall");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "b98558");
        for (int x = 0; x < 16; x += 8)
        {
            c.Rect(x, 0, 1, 16, "7c5038");
            c.Rect(x + 1, 0, 1, 16, "d4a46c");
            c.Rect(x + 7, 0, 1, 16, "a2704a");
        }

        for (int i = 0; i < 9; i++)
        {
            int x = (rng.Next(2) * 8) + 3 + rng.Next(3);
            int y = rng.Next(16);
            c.Wrap(x, y, "a6724a");
            c.Wrap(x, y + 1, "a6724a");
        }

        return c;
    }

    private static Canvas WallTop()
    {
        Random rng = Seeded("wall_top");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "2a1c28");
        Speckle(c, rng, "30212e", 24);
        Speckle(c, rng, "241723", 24);
        return c;
    }

    private static Canvas CaveFloor(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "6b5a5c");
        Patches(c, rng, "6b5a5c", 0.06f, 3);
        Speckle(c, rng, "625155", 36);
        Speckle(c, rng, "766466", 22);
        Chips(c, rng, "86737a", "7c6a70", "4e3f48", 4);
        return c;
    }

    // Mottling like Mottle but with broad, ragged patches only: small blobs come out as plus signs that repeat visibly when a floor is tiled.
    private static void Patches(Canvas c, Random rng, Rgba tone, float amount, int patches)
    {
        for (int i = 0; i < patches; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 3 + (rng.NextSingle() * 2.5f), 2.4f + (rng.NextSingle() * 1.8f), tone.Mix("3b2149", amount));
            Blob(c, rng, rng.Next(16), rng.Next(16), 2.8f + (rng.NextSingle() * 2f), 2.2f + (rng.NextSingle() * 1.5f), tone.Mix("fff1bd", amount * 1.2f));
        }
    }

    // Scatters small stones of mixed shapes at free positions, kept apart so a tiled floor shows no lattice: a lit pebble, a pair, a crack or a small slab.
    private static void Chips(Canvas c, Random rng, Rgba light, Rgba mid, Rgba dark, int count)
    {
        (int X, int Y, int Tone)[][] shapes =
        [
            [(0, 0, 0), (1, 0, 1), (2, 1, 2)],
            [(0, 0, 0), (0, 1, 2)],
            [(0, 0, 2), (1, 1, 2), (2, 1, 2)],
            [(0, 0, 0), (1, 0, 0), (2, 0, 1), (0, 1, 1), (1, 1, 2), (2, 1, 2)],
            [(0, 0, 2)],
            [(0, 0, 0), (1, 1, 1)],
        ];
        List<(int X, int Y)> placed = [];
        for (int attempt = 0; attempt < count * 8 && placed.Count < count; attempt++)
        {
            int x = rng.Next(16);
            int y = rng.Next(16);
            if (placed.Any(p => Math.Min(Math.Abs(p.X - x), 16 - Math.Abs(p.X - x)) < 5 && Math.Min(Math.Abs(p.Y - y), 16 - Math.Abs(p.Y - y)) < 5))
            {
                continue;
            }

            placed.Add((x, y));
            foreach ((int dx, int dy, int tone) in shapes[rng.Next(shapes.Length)])
            {
                c.Wrap(x + dx, y + dy, tone == 0 ? light : tone == 1 ? mid : dark);
            }
        }
    }

    private static Canvas CaveWall()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "4a3844");
        RockMass(c, Seeded("cave_wall"), "947c86", "755e69", "5c4752", "34252f");
        return c;
    }

    // Irregular boulders of different sizes with ragged rims, each lit from a slightly different angle and shaded by noise, so the mass shows no diagonal repeat.
    private static void RockMass(Canvas c, Random rng, Rgba light, Rgba mid, Rgba dark, Rgba gap)
    {
        (int X, int Y, int Rx, int Ry)[] rocks = [(3, 3, 3, 3), (10, 2, 4, 2), (14, 7, 2, 3), (6, 8, 4, 3), (1, 13, 3, 2), (10, 12, 4, 3), (14, 1, 2, 2)];
        foreach ((int x, int y, int rx, int ry) in rocks)
        {
            float kx = 0.6f + (rng.NextSingle() * 0.8f);
            float ky = 0.4f + (rng.NextSingle() * 0.9f);
            for (int j = -ry - 1; j <= ry + 1; j++)
            {
                for (int i = -rx - 1; i <= rx + 1; i++)
                {
                    float dx = i / (float)rx;
                    float dy = j / (float)ry;
                    float d = (dx * dx) + (dy * dy);
                    if (d > 1f || (d > 0.65f && rng.Next(4) == 0))
                    {
                        continue;
                    }

                    float lit = (-dx * kx) - (dy * ky) + ((rng.NextSingle() - 0.5f) * 0.7f);
                    c.Wrap(x + i, y + j, lit > 0.6f ? light : lit < -0.45f ? dark : mid);
                }
            }
        }

        for (int i = 0; i < 9; i++)
        {
            c.Wrap(rng.Next(16), rng.Next(16), i % 3 == 0 ? light : gap);
        }
    }

    private static Canvas Tilled(string name, bool wet)
    {
        Random rng = Seeded("tilled");
        Rgba soil = wet ? "6a3e28" : "94582c";
        Rgba light = soil.Mix("fff1bd", wet ? 0.14f : 0.24f);
        Rgba dark = soil.Mix("2b1030", 0.3f);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, soil);
        for (int i = 0; i < 3; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 2 + (rng.NextSingle() * 1.8f), 1.2f + (rng.NextSingle() * 0.8f), soil.Mix("2b1030", 0.12f));
            Blob(c, rng, rng.Next(16), rng.Next(16), 1.6f + (rng.NextSingle() * 1.4f), 1f + (rng.NextSingle() * 0.7f), soil.Mix("fff1bd", wet ? 0.07f : 0.1f));
        }

        for (int row = 0; row < 2; row++)
        {
            int y = row * 8;
            for (int x = 0; x < 16; x++)
            {
                int bump = ((x + (row * 3)) % 8) is 0 or 7 ? 1 : 0;
                c.Wrap(x, y + 1 + bump, light);
                c.Wrap(x, y + 5, soil.Mix("2b1030", 0.14f));
                c.Wrap(x, y + 6, dark);
                c.Wrap(x, y + 7 + bump, dark);
            }

            for (int x = row * 3; x < 16 + (row * 3); x += 8)
            {
                c.Wrap(x, y + 3, soil.Mix("2b1030", 0.18f));
                c.Wrap(x, y + 4, soil.Mix("2b1030", 0.18f));
                c.Wrap(x + 3, y + 2, light);
            }
        }

        Scatter(rng, 2, (x, y) =>
        {
            c.Wrap(x, y + 2, light.Mix("fff1bd", 0.2f));
            c.Wrap(x + 1, y + 2, light);
            c.Wrap(x, y + 3, dark);
            c.Wrap(x + 1, y + 3, dark);
        });
        Speckle(c, rng, soil.Mix("2b1030", 0.22f), 10);
        Speckle(c, rng, light, 6);
        if (wet)
        {
            Speckle(c, rng, "8a86a8", 5);
        }

        return c;
    }

    // How deep the grass overhangs a path along one side, by column. It is always 2 at both ends so that neighbouring tiles join up.
    private static int[] Overhang(Random rng)
    {
        float p1 = rng.NextSingle() * MathF.Tau;
        float p2 = rng.NextSingle() * MathF.Tau;
        int[] depth = new int[16];
        for (int i = 0; i < 16; i++)
        {
            float envelope = MathF.Sin(MathF.PI * i / 15f);
            float wave = (1.1f * MathF.Sin((MathF.Tau * i / 16f) + p1)) + (0.7f * MathF.Sin((MathF.Tau * i / 8f) + p2));
            depth[i] = Math.Clamp((int)MathF.Round(2.4f + (envelope * wave)), 1, 4);
        }

        return depth;
    }

    // Paints a mask of where higher ground covers a lower tile: its colours, a darker rim and a soft shadow on the lower ground below the lip.
    private static Canvas Overhung(bool[,] cover, Random rng, Rgba body, Rgba dark, Rgba light, Rgba rim, Rgba shade)
    {
        Canvas c = New(16, 16);
        bool Covered(int x, int y) => x >= 0 && y >= 0 && x <= 15 && y <= 15 && cover[x, y];
        bool Open(int x, int y) => x >= 0 && y >= 0 && x <= 15 && y <= 15 && !cover[x, y];
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (cover[x, y])
                {
                    bool edge = Open(x - 1, y) || Open(x + 1, y) || Open(x, y - 1) || Open(x, y + 1);
                    int roll = rng.Next(100);
                    c.Px(x, y, edge ? rim : roll < 12 ? dark : roll < 20 ? light : body);
                }
                else
                {
                    int alpha = Covered(x, y - 1) || Covered(x - 1, y) ? 120 : Covered(x + 1, y) || Covered(x, y + 1) ? 55 : Covered(x, y - 2) ? 40 : 0;
                    c.Px(x, y, shade.WithAlpha(alpha));
                }
            }
        }

        return c;
    }

    // A lip that overhangs the sides of a lower tile named by the bits of sides (1 north, 2 east, 4 south, 8 west), with its corners rounded where two sides meet.
    private static Canvas SideLip(string name, int sides, Rgba body, Rgba dark, Rgba light, Rgba rim, Rgba shade)
    {
        Random rng = Seeded(name);
        bool[,] cover = new bool[16, 16];
        int[] north = Overhang(rng);
        int[] east = Overhang(rng);
        int[] south = Overhang(rng);
        int[] west = Overhang(rng);
        for (int i = 0; i < 16; i++)
        {
            for (int d = 0; d < 16; d++)
            {
                cover[i, d] |= (sides & 1) != 0 && d < north[i];
                cover[15 - d, i] |= (sides & 2) != 0 && d < east[i];
                cover[i, 15 - d] |= (sides & 4) != 0 && d < south[i];
                cover[d, i] |= (sides & 8) != 0 && d < west[i];
            }
        }

        foreach ((int a, int b, bool right, bool bottom) in new[] { (1, 8, false, false), (1, 2, true, false), (4, 2, true, true), (4, 8, false, true) })
        {
            if ((sides & a) == 0 || (sides & b) == 0)
            {
                continue;
            }

            float r = 3.5f + (rng.NextSingle() * 1.5f);
            float centre = 2 + r;
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    float dx = (right ? 15 - x : x) + 0.5f - centre;
                    float dy = (bottom ? 15 - y : y) + 0.5f - centre;
                    if (dx < 0 && dy < 0 && (dx * dx) + (dy * dy) > r * r)
                    {
                        cover[x, y] = true;
                    }
                }
            }
        }

        return Overhung(cover, rng, body, dark, light, rim, shade);
    }

    // The rounding of an inner corner where the lips of two different grounds meet, laid over both.
    private static Canvas Fillet(string name, int corner, Rgba body, Rgba dark, Rgba light, Rgba rim, Rgba shade)
    {
        Random rng = Seeded(name);
        bool[,] cover = new bool[16, 16];
        bool right = corner is 1 or 2;
        bool bottom = corner is 2 or 3;
        float r = 4.5f;
        float centre = 2 + r;

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float dx = (right ? 15 - x : x) + 0.5f - centre;
                float dy = (bottom ? 15 - y : y) + 0.5f - centre;
                cover[x, y] = dx < 0 && dy < 0 && (dx * dx) + (dy * dy) > r * r;
            }
        }

        return Overhung(cover, rng, body, dark, light, rim, shade);
    }

    // A little notch of higher ground in the corner of a tile where only the diagonal neighbour has it.
    private static Canvas CornerLip(string name, int corner, Rgba body, Rgba dark, Rgba light, Rgba rim, Rgba shade)
    {
        bool[,] cover = new bool[16, 16];
        bool right = corner is 1 or 2;
        bool bottom = corner is 2 or 3;
        for (int j = 0; j < 3; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                if (i + j < 3)
                {
                    cover[right ? 15 - i : i, bottom ? 15 - j : j] = true;
                }
            }
        }

        return Overhung(cover, Seeded(name), body, dark, light, rim, shade);
    }

    private static void PaintedLips()
    {
        (string Kind, Rgba Body, Rgba Dark, Rgba Light, Rgba Rim, Rgba Shade)[] looks =
        [
            ("grass", "66b52a", "58a424", "7cc634", "3e8a24", "4a2c16"),
            ("alpine", "659a5e", "5f935b", "6da263", "4a7a4c", "4a2c16"),
            ("snow", "e6eef6", "dde7f2", "f6fafd", "a9bbd6", "3a4a78"),
            ("sand", "e6cc8c", "dcc282", "f2deaa", "c4a460", "5a3a1c"),
        ];
        foreach ((string kind, Rgba body, Rgba dark, Rgba light, Rgba rim, Rgba shade) in looks)
        {
            for (int sides = 1; sides < 16; sides++)
            {
                for (int variant = 0; variant < 2; variant++)
                {
                    string name = $"edge_{kind}{sides}_{variant}";
                    Add(name, SideLip(name, sides, body, dark, light, rim, shade));
                }
            }

            for (int corner = 0; corner < 4; corner++)
            {
                string name = $"edge_{kind}_notch{corner}";
                Add(name, CornerLip(name, corner, body, dark, light, rim, shade));
                string joint = $"edge_{kind}_fillet{corner}";
                Add(joint, Fillet(joint, corner, body, dark, light, rim, shade));
            }
        }
    }

    private static void Tiles()
    {
        PaintedLips();
        for (int i = 0; i < 4; i++)
        {
            Add($"grass{i}", Grass($"grass{i}", false));
        }

        Add("grass_flowers", Grass("grass_flowers", true));
        Add("snow0", Snow("snow0"));
        Add("snow1", Snow("snow1"));
        Add("dirt", Soil("dirt", "cc8a1e", 4));
        Add("snow_dirt", Soil("snow_dirt", "ae9690", 4));
        Add("earth_floor", Soil("earth_floor", "a47650", 3));
        Add("path", Soil("path", "e0aa38", 7));
        Add("sand", Sand());
        Add("water0", Water(0));
        Add("water1", Water(1));
        for (int i = 0; i < 4; i++)
        {
            Add(i == 0 ? "stone_floor" : "stone_floor" + i, StoneFloor(i));
        }

        AddBoards("wood_floor", "b97c48", "8a5838");
        Add("rug", Rug());
        Add("wall", Wall());
        Add("wall_top", WallTop());
        Add("cave_floor0", CaveFloor("cave_floor0"));
        Add("cave_floor1", CaveFloor("cave_floor1"));
        Add("cave_floor2", CaveFloor("cave_floor2"));
        Add("cave_floor3", CaveFloor("cave_floor3"));
        Add("cave_wall", CaveWall());
        Add("tilled", Tilled("tilled", false));
        Add("tilled_wet", Tilled("tilled_wet", true));
        Bridges();
    }
}

static partial class Art
{
    private static readonly Ramp Bark = new("5a3428", "8a5634", "ac7444");

    // A trunk centred on column 24 of a 48 wide canvas, flaring into roots at the foot (row 78).
    private static void Trunk(Canvas c, int top)
    {
        Random rng = Seeded("trunk");
        Part(c, l =>
        {
            for (int y = top; y < 79; y++)
            {
                float flare = MathF.Max(0, y - 64) / 14f;
                float half = 4.6f + (flare * flare * 2.8f) + (flare * 1f);
                int left = (int)MathF.Round(24 - half);
                int right = (int)MathF.Round(24 + half);
                for (int x = left; x < right; x++)
                {
                    float t = (x - left + 0.5f) / (right - left);
                    l.Px(x, y, t < 0.3f ? Bark.Light : t > 0.68f ? Bark.Dark : Bark.Mid);
                }
            }

            foreach ((int x, Rgba tone) in new[] { (20, Bark.Mid), (22, Bark.Dark), (24, Bark.Dark), (26, Bark.Dark), (27, Bark.Mid) })
            {
                int y = top + rng.Next(4);
                while (y < 66)
                {
                    int length = 4 + rng.Next(6);
                    l.Line(x, y, x, Math.Min(y + length, 66), tone);
                    y += length + 2 + rng.Next(3);
                }
            }

            l.Ellipse(22.5f, 61, 1.6f, 2.2f, Bark.Dark).Px(22, 60, Bark.Mid);
            l.Line(21, 70, 19, 78, Bark.Dark).Line(27, 70, 29, 78, Bark.Dark).Line(20, 70, 17, 77, Bark.Mid);
            l.Rect(14, 77, 2, 2, Bark.Mid).Rect(33, 77, 2, 2, Bark.Dark).Rect(15, 78, 19, 1, Bark.Dark);
        });
    }

    // A dense, rounded mass of leaf clumps lit from the top left, darkest along its underside.
    private static Canvas Crown(int width, int height, (float X, float Y, float Rx, float Ry)[] blobs, Ramp leaf, Random rng, float size)
    {
        Canvas mask = New(width, height);
        foreach ((float x, float y, float rx, float ry) in blobs)
        {
            mask.Ellipse(x, y, rx, ry, leaf.Dark);
        }

        int minX = width;
        int maxX = 0;
        int minY = height;
        int maxY = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (mask.Solid(x, y))
                {
                    minX = Math.Min(minX, x);
                    maxX = Math.Max(maxX, x);
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                }
            }
        }

        float cx = (minX + maxX) / 2f;
        float cy = (minY + maxY) / 2f;
        float hx = ((maxX - minX) / 2f) + 1;
        float hy = ((maxY - minY) / 2f) + 1;
        Canvas crown = New(width, height);
        crown.Blit(mask, 0, 0);
        foreach ((float x, float y, float rx, float ry) in blobs)
        {
            crown.Ellipse(x - 1.5f, y - 2f, rx - 3f, ry - 3.5f, leaf.Mid);
        }

        float step = size * 1.15f;
        int row = 0;
        for (float y = minY; y <= maxY; y += step * 0.8f)
        {
            for (float x = minX; x <= maxX; x += step)
            {
                float px = x + ((row % 2) * step / 2) + ((rng.NextSingle() - 0.5f) * step * 0.7f);
                float py = y + ((rng.NextSingle() - 0.5f) * step * 0.6f);
                if (!mask.Solid((int)px, (int)py))
                {
                    continue;
                }

                float r = size * (0.75f + (rng.NextSingle() * 0.5f));
                float below = (py - cy) / hy;
                float lit = (-(px - cx) / hx * 0.55f) - (below * 0.85f) - (MathF.Max(0, below) * 0.5f) - 0.12f + ((rng.NextSingle() - 0.5f) * 0.8f);
                Rgba tone = lit > 0.55f ? leaf.Light : lit < -0.3f ? leaf.Dark : leaf.Mid;
                crown.Ellipse(px + 0.6f, py + 0.9f, r, r * 0.9f, leaf.Dark);
                crown.Ellipse(px, py, r - 0.2f, (r * 0.88f) - 0.2f, tone);
                crown.Ellipse(px - (r * 0.3f), py - (r * 0.35f), r * 0.45f, r * 0.4f, tone == leaf.Dark ? leaf.Mid : tone == leaf.Light ? leaf.Light.Mix("fff6c8", 0.4f) : leaf.Light);
            }

            row++;
        }

        List<(int X, int Y)> rim = [];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (crown.Solid(x, y) && (!crown.Solid(x, y + 1) || !crown.Solid(x, y + 2)))
                {
                    rim.Add((x, y));
                }
            }
        }

        foreach ((int x, int y) in rim)
        {
            crown.Px(x, y, leaf.Dark);
        }

        return crown;
    }

    // Scattered places well inside a crown, for fruit and berries.
    private static List<(int X, int Y)> Spots(Canvas crown, Random rng, int count, int gap, int reach)
    {
        List<(int X, int Y)> spots = [];
        for (int tries = 0; tries < 800 && spots.Count < count; tries++)
        {
            int x = rng.Next(crown.W);
            int y = rng.Next(crown.H);
            if (crown.Solid(x - reach, y - reach) && crown.Solid(x + reach, y - reach) && crown.Solid(x - reach, y + reach) && crown.Solid(x + reach, y + reach) && !spots.Any(s => Math.Abs(s.X - x) < gap && Math.Abs(s.Y - y) < gap))
            {
                spots.Add((x, y));
            }
        }

        return [.. spots.OrderBy(s => s.Y)];
    }

    private static Canvas Leafy(string name, Ramp leaf)
    {
        Random rng = Seeded(name);
        Canvas c = New(48, 80);
        Trunk(c, 44);
        (float X, float Y, float Rx, float Ry)[] blobs = [(24, 16, 15, 14), (12, 28, 11, 11), (36, 28, 11, 11), (24, 32, 19, 15), (13, 42, 10, 9), (35, 42, 10, 9), (24, 44, 13, 10)];
        c.Blit(Crown(48, 80, blobs, leaf, rng, 3.4f).Outline(0.6f), 0, 0);
        return Grounded(c, 5, 3, 70);
    }

    // One bough of a conifer: pointed, with a drooping fringe (or, for a fir, long swept tips), needle strokes and a dark underside.
    private static void Tier(Canvas c, Ramp needles, Random rng, int top, int bottom, int half, bool fir, bool snowy)
    {
        Canvas l = New(c.W, c.H);
        int mid = c.W / 2;
        if (fir)
        {
            l.Poly(needles.Mid, (mid, top), (mid + (half / 2), bottom - 8), (mid + half, bottom), (mid + (half / 2), bottom - 3), (mid, bottom), (mid - (half / 2), bottom - 3), (mid - half, bottom), (mid - (half / 2), bottom - 8));
        }
        else
        {
            List<(int X, int Y)> points = [(mid, top), (mid + half, bottom - 4)];
            for (int x = mid + half; x - 6 >= mid - half - 1; x -= 6)
            {
                points.Add((x - 3, bottom));
                points.Add((x - 6, bottom - 4));
            }

            l.Poly(needles.Mid, [.. points]);
        }

        for (int y = top; y <= bottom; y++)
        {
            for (int x = mid - half - 1; x <= mid + half + 1; x++)
            {
                if (!l.Solid(x, y))
                {
                    continue;
                }

                float u = (x + 0.5f - mid) / half;
                float v = (y - top) / (float)(bottom - top);
                float lit = (-u * 0.8f) + ((0.4f - v) * 0.25f);
                l.Px(x, y, lit > 0.42f ? needles.Light : lit < -0.25f ? needles.Dark : needles.Mid);
            }
        }

        for (int i = 0; i < half * (bottom - top) / 7; i++)
        {
            int x = mid - half + rng.Next(half * 2);
            int y = top + 3 + rng.Next(bottom - top - 3);
            int sign = x < mid ? -1 : 1;
            if (!l.Solid(x, y) || !l.Solid(x + (2 * sign), y + 1) || !l.Solid(x, y - 1))
            {
                continue;
            }

            Rgba under = l.Get(x, y);
            Rgba tone = under == needles.Dark ? needles.Mid : under == needles.Light ? needles.Mid : x < mid ? needles.Light : needles.Dark;
            l.Px(x, y, tone).Px(x + sign, y + 1, tone).Px(x + (2 * sign), y + 1, tone);
        }

        List<(int X, int Y)> rim = [];
        for (int y = top; y <= bottom; y++)
        {
            for (int x = mid - half - 1; x <= mid + half + 1; x++)
            {
                if (l.Solid(x, y) && (!l.Solid(x, y + 1) || !l.Solid(x, y + 2)))
                {
                    rim.Add((x, y));
                }
            }
        }

        foreach ((int x, int y) in rim)
        {
            l.Px(x, y, needles.Dark);
        }

        if (snowy)
        {
            int[] depth = [.. Enumerable.Range(0, c.W).Select(_ => 3 + rng.Next(3))];
            for (int y = top; y <= bottom; y++)
            {
                for (int x = mid - half - 1; x <= mid + half + 1; x++)
                {
                    if (!l.Solid(x, y))
                    {
                        continue;
                    }

                    float u = (x + 0.5f - mid) / half;
                    float d = y - (top + (MathF.Abs(u) * (bottom - 4 - top)));
                    if (d < depth[x])
                    {
                        l.Px(x, y, d < depth[x] - 2 ? (u > 0.25f ? "d3e1ee" : "eef5fb") : (u > 0.1f ? "bfd2e6" : "dbe8f3"));
                    }
                }
            }
        }

        c.Blit(l.Outline(0.6f), 0, 0);
    }

    private static Canvas Pine(bool snowy)
    {
        Random rng = Seeded(snowy ? "tree_snow" : "tree_pine");
        Canvas c = New(48, 80);
        Trunk(c, 58);
        Ramp needles = snowy ? new Ramp("24494c", "336466", "47807a") : new Ramp("143e2c", "23703a", "58b24a");
        foreach ((int top, int bottom, int half) in new[] { (46, 70, 21), (36, 60, 18), (27, 50, 15), (18, 41, 12), (9, 31, 9), (0, 21, 6) })
        {
            Tier(c, needles, rng, top, bottom, half, false, snowy);
        }

        return Grounded(c, 5, 3, 70);
    }

    private static Canvas Bush(bool berries)
    {
        Random rng = Seeded(berries ? "bush_berry" : "bush");
        Ramp leaf = new("164c36", "27883e", "62c64e");
        Canvas c = New(32, 32);
        Canvas mound = Crown(32, 32, [(16, 14, 11, 10), (8, 21, 8, 8), (24, 21, 8, 8), (16, 21, 13, 8)], leaf, rng, 2.4f);
        c.Blit(mound.Outline(0.6f), 0, 0);
        if (berries)
        {
            foreach ((int x, int y) in Spots(mound, rng, 9, 6, 3))
            {
                c.Rect(x - 1, y - 1, 3, 3, "c83450").Px(x - 1, y - 1, "f6808c").Px(x + 1, y + 1, "7c1c34");
            }
        }

        return Grounded(c, 3, 2, 70);
    }

    private static Canvas Boulder(string name, Ramp stone)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16);
        Rgba bright = stone.Light.Mix(Rgba.Hex("ffffff"), 0.3f);
        Rgba deep = stone.Dark.Mix(Rgba.Hex("0c0614"), 0.4f);
        c.Poly(stone.Mid, (3, 7), (6, 4), (11, 4), (14, 8), (15, 13), (13, 15), (3, 15), (1, 12));
        c.Poly(stone.Light, (3, 7), (6, 4), (10, 4), (9, 7), (5, 9), (2, 11));
        c.Poly(stone.Dark, (11, 7), (14, 8), (15, 13), (13, 15), (4, 15), (4, 13), (10, 12));
        c.Poly(bright, (5, 5), (7, 4), (9, 4), (8, 6), (5, 7));
        c.Rect(4, 14, 9, 1, deep).Rect(13, 10, 2, 3, deep);
        c.Line(8, 8, 9, 11, deep);
        c.Px(9, 9, stone.Dark).Px(7, 9, stone.Light);
        c.Px(5 + rng.Next(3), 11, stone.Light);
        c.Px(12, 5, stone.Mid);
        c.Px(6, 5, Rgba.Hex("ffffff")).Px(7, 4, Rgba.Hex("ffffff")).Px(5, 6, bright);
        return c.Outline();
    }

    private static Canvas Ore(string name, Ramp metal)
    {
        Canvas c = Boulder(name, new Ramp("55495c", "7c7280", "a49aa4"));
        foreach ((int x, int y) in new[] { (4, 7), (9, 5), (11, 10), (6, 11) })
        {
            c.Stamp(x - 1, y - 1, With(('1', metal.Light.Mix(Rgba.Hex("ffffff"), 0.55f)), ('2', metal.Mid), ('3', metal.Dark)), ".22.", "2123", ".23.");
            c.Px(x, y - 1, metal.Light);
        }

        return c;
    }

    private static Canvas CrystalOre()
    {
        Canvas c = New(16, 16);
        Part(c, l => l.Poly("7c7280", (2, 13), (4, 11), (12, 11), (14, 13), (13, 15), (3, 15)).Rect(3, 14, 10, 1, "55495c"));
        Part(c, l => l.Poly("a074d8", (2, 6), (4, 5), (7, 12), (4, 13)).Poly("c9a4f0", (2, 6), (4, 5), (5, 12), (4, 12)));
        Part(c, l => l.Poly("8a62c4", (14, 5), (12, 5), (9, 12), (12, 13)).Poly("b48ee6", (12, 5), (13, 5), (11, 12), (9, 12)));
        Part(c, l => l.Poly("62cce0", (8, 1), (11, 4), (10, 13), (6, 13), (5, 4)).Poly("b8f4f4", (8, 1), (8, 13), (6, 13), (5, 4)));
        c.Px(7, 4, "ffffff");
        c.Px(7, 5, "ffffff");
        return c;
    }

    private static void Nature()
    {
        Add("tree_oak", Leafy("tree_oak", new Ramp("113e22", "22802a", "78cc34")));
        Add("tree_oak_fall", Leafy("tree_oak_fall", new Ramp("a2402c", "d9702c", "f4ae3c")));
        Add("tree_pine", Pine(false));
        Add("tree_snow", Pine(true));

        Canvas sapling = New(16, 16);
        sapling.Stamp(3, 3, P, "....GG....", ".GG.Gg....", "GGggg..GG.", ".gggf.GGg.", "....fgggf.", "....fgff..", "....w.....", "....w.....", "....v.....", "...vwv....", "..vvvvv...");
        Add("sapling", sapling.Outline());

        Canvas stump = New(16, 16);
        stump.Rect(2, 8, 12, 6, Bark.Mid).Rect(2, 8, 3, 6, Bark.Light).Rect(11, 8, 3, 6, Bark.Dark);
        stump.Rect(1, 13, 14, 2, Bark.Mid).Rect(11, 13, 4, 2, Bark.Dark);
        stump.Ellipse(8, 8, 6.5f, 3.4f, "d8a868").Ellipse(8, 8, 4, 2.2f, "b47c48").Ellipse(8, 8, 1.8f, 1.1f, "e6bc7c");
        stump.Line(7, 11, 7, 13, Bark.Dark).Line(10, 11, 10, 12, Bark.Dark);
        Add("stump", stump.Outline());

        Add("bush", Bush(false));
        Add("bush_berry", Bush(true));
        Add("rock", Boulder("rock", new Ramp("48446a", "a09cb4", "eceaf6")));
        Add("ore_copper", Ore("ore_copper", new Ramp("a04c28", "e07c3c", "ffb878")));
        Add("ore_iron", Ore("ore_iron", new Ramp("9a8476", "d8c4b0", "fff6e8")));
        Add("ore_gold", Ore("ore_gold", new Ramp("c08018", "f6c428", "fff488")));
        Add("ore_crystal", CrystalOre());

        Canvas weed = New(16, 16);
        weed.Stamp(2, 5, P, "..G.....G...", "..gG..G.g...", ".G.g..g.g.G.", ".gGgG.gGggg.", "..gggGgggg..", "G..fggggf.G.", "gG.fgfggfGg.", ".ggffffffg..", "...ffffff...");
        weed.Px(11, 6, "e8c8f0");
        weed.Px(5, 5, "f6f0de");
        Add("weed", weed.Outline());

        Canvas log = New(48, 24);
        Part(log, l =>
        {
            l.Rect(7, 6, 36, 16, Bark.Mid);
            l.Rect(7, 6, 36, 4, Bark.Light);
            l.Rect(7, 17, 36, 5, Bark.Dark);
            l.Ellipse(42, 14, 5, 8, Bark.Dark);
            foreach ((int x, int y, int w) in new[] { (12, 11, 9), (26, 13, 11), (15, 16, 8), (33, 9, 6), (23, 19, 9), (10, 19, 6) })
            {
                l.Rect(x, y, w, 1, Bark.Dark);
                l.Rect(x + 1, y + 1, w - 2, 1, Bark.Light);
            }

            l.Ball(30, 6, 3, 4, Bark);
        });
        Part(log, l => l.Ellipse(8, 14, 6.5f, 8, "d8a868").Ellipse(8, 14, 4.8f, 6, "b47c48").Ellipse(8, 14, 3.2f, 4.2f, "d8a868").Ellipse(8, 14, 1.6f, 2.2f, "8a5634").Line(8, 14, 11, 19, "8a5634"));
        Ramp moss = new("3c6c30", "5c9434", "98c448");
        foreach ((float x, float y, float rx, float ry) in new[] { (17f, 6.5f, 6f, 2.5f), (23f, 7f, 4f, 3f), (38f, 7f, 5f, 2.5f), (10f, 6.5f, 4f, 2f) })
        {
            log.Ball(x, y, rx, ry, moss);
        }

        foreach ((int x, int y, int n) in new[] { (16, 8, 3), (21, 9, 2), (39, 8, 3), (24, 9, 4) })
        {
            log.Rect(x, y, 1, n, moss.Mid);
        }

        log.Stamp(33, 1, With(('1', "d8443c"), ('2', "f8e8d0")), ".111.", "12121", ".222.", "..2..", "..2..");
        Add("obstacle_log", log);

        Canvas slide = New(48, 32);
        Ramp rock = new("57506a", "85808e", "b4afb0");
        Ramp tan = new("6a5058", "98807a", "c4ac94");
        foreach ((float x, float y, float rx, float ry, bool warm) in new[]
        {
            (23f, 10f, 11f, 9f, false), (11f, 17f, 10f, 9f, true), (36f, 17f, 10f, 10f, false),
            (25f, 21f, 11f, 9f, true), (7f, 25f, 6.5f, 6f, false), (41f, 25f, 6.5f, 6f, true), (16f, 26f, 7f, 5f, false), (34f, 27f, 7f, 4.5f, false),
        })
        {
            Part(slide, l =>
            {
                Ramp r = warm ? tan : rock;
                l.Ball(x, y, rx, ry, r);
                l.Line((int)x - 2, (int)y - 2, (int)x + 1, (int)y + 1, r.Dark);
                l.Line((int)x + 1, (int)y + 1, (int)x + 1, (int)y + 3, r.Dark);
                l.Px((int)(x - (rx / 2)), (int)(y - (ry / 2)), r.Light.Mix("ffffff", 0.4f));
            });
        }

        Add("obstacle_rockslide", slide);

        Canvas bramble = New(48, 32);
        Random rng = Seeded("obstacle_bramble");
        Ramp vine = new("3c1c52", "6c3488", "a45cbc");
        Ramp vine2 = new("2c1640", "4e2870", "7c44a0");
        Part(bramble, l =>
        {
            for (int i = 0; i < 6; i++)
            {
                l.Ball(6 + (i * 7.2f), 22 + (i % 2 * 2), 6, 8, new Ramp("22102e", "34184a", "4a2464"));
            }
        });
        (int X0, int X1, int Top)[] arcs = [(3, 25, 5), (21, 44, 4), (10, 37, 2), (2, 15, 15), (31, 45, 13), (13, 33, 12), (7, 29, 19), (22, 42, 20)];
        for (int i = 0; i < arcs.Length; i++)
        {
            (int x0, int x1, int top) = arcs[i];
            Ramp r = i % 2 == 0 ? vine : vine2;
            Part(bramble, l =>
            {
                float mid = ((x0 + x1) / 2f) + rng.Next(-5, 6);
                for (int s = 0; s <= 48; s++)
                {
                    float t = s / 48f;
                    float x = ((1 - t) * (1 - t) * x0) + (2 * (1 - t) * t * mid) + (t * t * x1);
                    float y = ((1 - t) * (1 - t) * 29) + (2 * (1 - t) * t * ((top * 2) - 29)) + (t * t * 29);
                    l.Rect((int)x, (int)y, 3, 2, r.Mid);
                    l.Px((int)x, (int)y, r.Light);
                    l.Px((int)x + 2, (int)y + 1, r.Dark);
                    if (s % 8 == 4)
                    {
                        int side = t < 0.5f ? -1 : 1;
                        int tx = (int)x + (side > 0 ? 3 : -1);
                        l.Px(tx, (int)y - 1, "e8c0f4");
                        l.Px(tx + side, (int)y - 2, "e8c0f4");
                    }
                }
            });
        }

        foreach ((int x, int y) in new[] { (9, 10), (22, 5), (35, 12), (17, 20), (40, 22), (29, 24) })
        {
            bramble.Stamp(x - 2, y - 2, With(('1', "ff8cf0"), ('2', "ffe0fc"), ('3', "c848c8")), "..1..", ".121.", "12221", ".323.", "..3..");
        }

        Add("obstacle_bramble", bramble);
    }
}

static partial class Art
{
    private static readonly Ramp Wood = new("6e4030", "a2683a", "cc9456");
    private static readonly Ramp PaleWood = new("96603c", "c89458", "e8bc7c");
    private static readonly Ramp Stone = new("5c5870", "8d8a98", "bab7bc");
    private static readonly Ramp Iron = new("48465c", "6c6c80", "a0a2b2");
    private static readonly Ramp Gold = new("a86c20", "e8b434", "fce678");

    private static void Flame(Canvas c, int x, int y)
    {
        c.Stamp(x - 3, y - 6, With(('1', "e2542c"), ('2', "f89a30"), ('3', "fde060"), ('4', "fffbd0")), "...1...", "..11...", "..121.1", ".12321.", "1123321", "1234321", ".23432.", "..222..");
    }

    private static void Plant(Canvas c, int x, int y, Rgba petal)
    {
        c.Px(x, y + 1, "3c7c34");
        c.Px(x, y + 2, "3c7c34");
        c.Px(x - 1, y, petal);
        c.Px(x + 1, y, petal);
        c.Px(x, y - 1, petal);
        c.Px(x, y, "fbe068");
    }

    // A run of fence seen from the front: rails reach towards the east and west neighbours (mask bits 2 and 8) and a beam towards the north and south ones (bits 1 and 4), so a post stands shorter where a beam leaves it.
    private static Canvas Fence(int mask = 10)
    {
        bool north = (mask & 1) != 0;
        bool east = (mask & 2) != 0;
        bool south = (mask & 4) != 0;
        bool west = (mask & 8) != 0;
        Canvas c = New(16, 16);
        int top = north ? 4 : 1;
        int bottom = south ? 11 : 14;
        Rgba shade = Rgba.Hex("180c20", 55);
        Rgba faint = Rgba.Hex("180c20", 30);
        if (west)
        {
            c.Rect(0, 13, 8, 1, shade).Rect(0, 14, 8, 1, faint);
        }

        if (east)
        {
            c.Rect(8, 13, 8, 1, shade).Rect(8, 14, 8, 1, faint);
        }

        c.Rect(10, bottom, 3, 1, shade).Rect(11, bottom + 1, 2, 1, faint);
        if (north || south)
        {
            c.Rect(10, north ? 0 : 8, 1, (north ? 8 : 0) + (south ? 8 : 0), faint);
        }

        if (east || west)
        {
            int from = west ? 0 : 6;
            int to = east ? 16 : 10;
            foreach (int y in new[] { 4, 9 })
            {
                c.Rect(from, y - 1, to - from, 1, "4a2c28").Rect(from, y, to - from, 1, PaleWood.Light).Rect(from, y + 1, to - from, 1, PaleWood.Mid).Rect(from, y + 2, to - from, 1, Wood.Mid).Rect(from, y + 3, to - from, 1, "4a2c28");
                if (from <= 1)
                {
                    c.Rect(1, y + 1, 3, 1, PaleWood.Mid.Mix(Wood.Mid, 0.5f));
                }

                if (to >= 15)
                {
                    c.Rect(11, y + 1, 4, 1, PaleWood.Mid.Mix(Wood.Mid, 0.5f)).Px(12, y, PaleWood.Mid);
                }
            }
        }

        if (north || south)
        {
            Part(c, l =>
            {
                int from = north ? 0 : 8;
                int to = south ? 16 : 8;
                l.Rect(6, from, 4, to - from, PaleWood.Mid).Rect(6, from, 1, to - from, PaleWood.Light).Rect(7, from, 1, to - from, PaleWood.Light.Mix(PaleWood.Mid, 0.5f));
                l.Rect(9, from, 1, to - from, Wood.Mid.Mix(PaleWood.Mid, 0.4f));
            });
        }

        Part(c, l =>
        {
            l.Rect(6, top, 4, bottom - top + 1, Wood.Mid);
            l.Rect(6, top, 1, bottom - top + 1, Wood.Light);
            l.Rect(9, top, 1, bottom - top + 1, Wood.Dark);
            l.Rect(7, top, 2, 1, PaleWood.Light);
            l.Clear(6, top);
            l.Clear(9, top);
            l.Rect(6, bottom - 2, 4, 3, Wood.Dark.Mix(Wood.Mid, 0.4f));
            l.Px(7, top + 4, PaleWood.Light);
            l.Px(7, top + 6, Wood.Dark);
            if (bottom - top > 8)
            {
                l.Px(8, top + 9, PaleWood.Light).Px(8, top + 2, Wood.Dark);
            }
        });
        return c;
    }

    // The iron fence in the same joins: spear-topped bars between two rails towards east and west, a rail towards north and south, and a post with a ball finial at the middle of every tile.
    private static Canvas IronFence(int mask)
    {
        bool north = (mask & 1) != 0;
        bool east = (mask & 2) != 0;
        bool south = (mask & 4) != 0;
        bool west = (mask & 8) != 0;
        Canvas c = New(16, 16);
        Rgba shade = Rgba.Hex("180c20", 55);
        Rgba faint = Rgba.Hex("180c20", 30);
        Rgba light = Rgba.Hex("c8d0e4");
        Rgba mid = Rgba.Hex("8c96b0");
        Rgba dark = Rgba.Hex("565c78");
        int from = west ? 0 : 6;
        int to = east ? 16 : 10;
        c.Rect(from, 13, to - from, 1, shade).Rect(from, 14, to - from, 1, faint);
        List<int> bars = [];
        if (west)
        {
            bars.Add(3);
        }

        if (east)
        {
            bars.AddRange([11, 15]);
        }

        if (east || west)
        {
            foreach (int y in new[] { 4, 11 })
            {
                c.Rect(from, y, to - from, 1, light).Rect(from, y + 1, to - from, 1, mid).Rect(from, y + 2, to - from, 1, Rgba.Hex("3c4058", 120));
            }
        }

        foreach (int x in bars)
        {
            c.Px(x, 1, light).Rect(x - 1, 2, 3, 1, mid).Px(x, 2, light).Rect(x, 3, 1, 11, light).Rect(x + 1, 3, 1, 11, dark).Px(x - 1, 3, dark);
        }

        if (north || south)
        {
            int start = north ? 0 : 8;
            int length = (north ? 8 : 0) + (south ? 8 : 0);
            Part(c, l => l.Rect(7, start, 2, length, mid).Rect(7, start, 1, length, light), 0.5f);
        }

        int top = north ? 5 : 3;
        int bottom = south ? 11 : 14;
        Part(c, l =>
        {
            l.Rect(7, top, 2, bottom - top + 1, mid).Rect(7, top, 1, bottom - top + 1, light);
            if (!north)
            {
                l.Rect(6, 1, 4, 2, mid).Rect(7, 0, 2, 1, mid).Rect(6, 1, 1, 2, light).Px(7, 0, light).Px(7, 1, light).Px(9, 2, dark).Px(8, 2, dark);
            }
        }, 0.5f);
        return c;
    }

    private static Canvas Chest()
    {
        Canvas c = New(16, 16);
        c.Rect(4, 3, 8, 1, PaleWood.Light).Rect(3, 4, 10, 1, PaleWood.Light).Rect(2, 5, 12, 3, PaleWood.Mid);
        c.Rect(2, 5, 1, 3, PaleWood.Light).Rect(13, 5, 1, 3, Wood.Mid).Rect(3, 6, 10, 1, PaleWood.Mid.Mix(Wood.Mid, 0.5f)).Rect(2, 7, 12, 1, Wood.Dark);
        c.Rect(2, 8, 12, 7, Wood.Mid).Rect(2, 8, 1, 7, Wood.Light).Rect(13, 8, 1, 7, Wood.Dark).Rect(2, 14, 12, 1, Wood.Dark);
        c.Rect(3, 11, 10, 1, Wood.Dark).Rect(3, 12, 10, 1, Wood.Mid.Mix(Wood.Light, 0.35f));
        foreach (int x in new[] { 3, 11 })
        {
            c.Rect(x, 3, 2, 12, Iron.Mid).Rect(x, 3, 1, 12, Iron.Light).Rect(x + 1, 8, 1, 7, Iron.Dark).Px(x, 13, "d8d8e4").Px(x + 1, 5, Iron.Dark);
        }

        c.Rect(6, 6, 4, 5, Gold.Mid).Rect(6, 6, 4, 1, Gold.Light).Rect(6, 6, 1, 5, Gold.Light).Rect(9, 7, 1, 4, Gold.Dark).Px(7, 8, "4a2c28").Rect(7, 9, 2, 1, "4a2c28");
        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas Sprinkler()
    {
        Canvas c = New(16, 16);
        c.Rect(4, 13, 8, 2, Iron.Mid).Rect(4, 13, 8, 1, Iron.Light);
        c.Rect(7, 8, 2, 5, Iron.Mid).Px(7, 8, Iron.Light);
        c.Rect(4, 7, 8, 2, Gold.Mid).Rect(4, 7, 8, 1, Gold.Light);
        c.Rect(7, 5, 2, 2, Gold.Dark);
        c.Outline();
        foreach ((int x, int y) in new[] { (2, 5), (1, 3), (13, 5), (14, 3), (5, 2), (10, 2), (3, 2), (12, 2) })
        {
            c.Px(x, y, "9cdcf8");
        }

        return c;
    }

    private static Canvas Workbench()
    {
        Canvas c = New(16, 16);
        c.Box(2, 9, 2, 6, Wood).Box(12, 9, 2, 6, Wood).Rect(4, 12, 8, 2, Wood.Mid).Rect(4, 12, 8, 1, Wood.Light).Rect(4, 13, 8, 1, Wood.Dark);
        c.Rect(3, 9, 10, 1, Wood.Dark);
        c.Box(1, 6, 14, 3, PaleWood);
        c.Rect(2, 9, 12, 1, PaleWood.Dark);
        c.Px(4, 7, PaleWood.Dark).Px(5, 7, PaleWood.Dark).Px(9, 8, PaleWood.Dark).Px(10, 8, PaleWood.Dark).Px(12, 7, PaleWood.Light);
        c.Rect(2, 3, 5, 3, Iron.Mid).Rect(2, 3, 5, 1, Iron.Light).Rect(2, 5, 5, 1, Iron.Dark).Rect(6, 4, 1, 2, Iron.Dark).Px(3, 4, "d8d8e8");
        c.Rect(4, 6, 1, 1, Iron.Dark).Px(3, 6, Iron.Light);
        c.Rect(8, 5, 5, 1, Wood.Mid).Rect(8, 4, 2, 1, "c8c8d4").Rect(10, 3, 3, 2, Wood.Light).Rect(10, 4, 3, 1, Wood.Mid).Px(8, 5, Wood.Light);
        c.Rect(11, 2, 3, 1, Iron.Light).Px(13, 3, Iron.Mid);
        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas LadderDown()
    {
        Canvas c = New(16, 16);
        c.Ellipse(8, 9.5f, 7, 5.5f, "8a7478").Ellipse(8, 9.5f, 5.8f, 4.4f, "1c1020");
        c.Outline();
        foreach (int x in new[] { 5, 10 })
        {
            c.Rect(x, 4, 1, 9, Wood.Light);
            c.Rect(x, 11, 1, 2, Wood.Dark);
        }

        foreach (int y in new[] { 6, 9, 12 })
        {
            c.Rect(6, y, 4, 1, y > 9 ? Wood.Dark : Wood.Mid);
        }

        return c;
    }

    private static Canvas LadderUp()
    {
        Canvas c = New(16, 16);
        c.Rect(4, 1, 2, 14, Wood.Mid).Rect(10, 1, 2, 14, Wood.Mid);
        c.Rect(4, 1, 1, 14, Wood.Light).Rect(10, 1, 1, 14, Wood.Light);
        foreach (int y in new[] { 3, 6, 9, 12 })
        {
            c.Rect(6, y, 4, 2, PaleWood.Mid);
            c.Rect(6, y, 4, 1, PaleWood.Light);
        }

        return c.Outline();
    }

    private static Canvas Barrel()
    {
        Canvas c = New(16, 16);
        c.Rect(3, 3, 10, 12, Wood.Mid).Rect(2, 5, 12, 8, Wood.Mid);
        c.Rect(3, 5, 2, 8, Wood.Light).Rect(11, 5, 2, 8, Wood.Dark);
        c.Line(6, 5, 6, 13, Wood.Dark).Line(9, 5, 9, 13, Wood.Dark);
        c.Ellipse(8, 3.5f, 5, 2, PaleWood.Mid).Ellipse(8, 3.5f, 3, 1, PaleWood.Dark);
        foreach (int y in new[] { 6, 11 })
        {
            c.Rect(2, y, 12, 1, Iron.Mid);
            c.Rect(3, y, 3, 1, Iron.Light);
        }

        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas Crate()
    {
        Canvas c = New(16, 16);
        c.Box(2, 3, 12, 12, PaleWood);
        c.Rect(4, 5, 8, 8, Wood.Mid);
        c.Line(4, 12, 11, 5, PaleWood.Mid).Line(4, 11, 10, 5, PaleWood.Light);
        c.Rect(4, 5, 8, 1, Wood.Dark);
        foreach ((int x, int y) in new[] { (3, 4), (12, 4), (3, 13), (12, 13) })
        {
            c.Px(x, y, "4a2c28");
        }

        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas FlowerPot()
    {
        Canvas c = New(16, 16);
        c.Ball(6, 7, 3, 3, new Ramp("2f6a3a", "479440", "78bc4c")).Ball(10, 7, 3, 3, new Ramp("2f6a3a", "479440", "78bc4c"));
        Plant(c, 5, 4, "ee6a80");
        Plant(c, 10, 3, "f6f0de");
        Plant(c, 8, 6, "b484e4");
        c.Poly("c4663c", (4, 9), (12, 9), (11, 15), (5, 15)).Rect(3, 8, 10, 2, "de8450").Rect(3, 8, 10, 1, "f0a468").Rect(9, 11, 2, 4, "9c4830");
        return c.Outline();
    }

    private static Canvas Campfire()
    {
        Canvas c = New(16, 16);
        c.Line(3, 12, 12, 14, Wood.Mid).Line(3, 11, 12, 13, Wood.Light).Line(3, 14, 12, 11, Wood.Mid).Line(3, 13, 12, 10, Wood.Light);
        foreach ((int x, int y) in new[] { (2, 13), (4, 14), (7, 15), (10, 14), (13, 13) })
        {
            c.Ball(x, y - 0.5f, 1.8f, 1.5f, Stone);
        }

        c.Outline();
        Flame(c, 8, 11);
        return c;
    }

    private static Canvas Table()
    {
        Canvas c = New(16, 16);
        c.Rect(3, 9, 2, 6, Wood.Dark).Rect(11, 9, 2, 6, Wood.Dark);
        c.Rect(1, 5, 14, 4, PaleWood.Mid).Rect(1, 5, 14, 1, PaleWood.Light).Rect(1, 9, 14, 1, Wood.Mid);
        c.Rect(3, 7, 4, 1, PaleWood.Dark);
        c.Rect(9, 3, 3, 4, "e8e0d0").Rect(11, 3, 1, 4, "b8aca8").Px(12, 4, "e8e0d0").Px(12, 5, "e8e0d0").Rect(9, 3, 3, 1, "8a5030");
        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas Chair()
    {
        Canvas c = New(16, 16);
        c.Rect(4, 2, 2, 8, Wood.Mid).Rect(10, 2, 2, 8, Wood.Mid).Rect(4, 2, 8, 2, PaleWood.Mid).Rect(4, 2, 8, 1, PaleWood.Light).Rect(5, 6, 6, 1, PaleWood.Dark);
        c.Rect(3, 9, 10, 3, PaleWood.Mid).Rect(3, 9, 10, 1, PaleWood.Light).Rect(3, 12, 10, 1, Wood.Mid);
        c.Rect(4, 12, 2, 3, Wood.Dark).Rect(10, 12, 2, 3, Wood.Dark);
        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas PathStone()
    {
        Canvas c = New(16, 16);
        (int X, int Y, int W, int H)[] stones = [(1, 1, 8, 6), (10, 3, 5, 5), (2, 9, 5, 5), (8, 9, 7, 6)];
        foreach ((int x, int y, int w, int h) in stones)
        {
            c.Rect(x + 1, y, w - 2, h, "b4aca4").Rect(x, y + 1, w, h - 2, "b4aca4");
            c.Rect(x + 1, y, w - 2, 1, "d0c8bc").Rect(x, y + 1, 1, h - 2, "d0c8bc");
            c.Rect(x + 1, y + h - 1, w - 2, 1, "787080").Rect(x + w - 1, y + 1, 1, h - 2, "8c8488");
            c.Px(x + (w / 2), y + (h / 2), "a09894");
        }

        return c;
    }

    private static Canvas Scarecrow()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(7, 18, 2, 13, Wood.Mid).Rect(7, 18, 1, 13, Wood.Light).Rect(1, 15, 14, 2, Wood.Mid));
        Part(c, l =>
        {
            l.Poly("b8483c", (3, 14), (13, 14), (13, 18), (11, 18), (12, 25), (4, 25), (5, 18), (3, 18));
            l.Rect(5, 18, 2, 6, "d86c50").Rect(10, 18, 1, 7, "8c3038").Rect(4, 21, 8, 1, "6a3c30").Rect(8, 15, 1, 5, "8c3038");
            l.Px(5, 25, "e8c060").Px(8, 25, "e8c060").Px(10, 25, "e8c060");
        });
        c.Stamp(0, 17, With(('y', "e8c060")), ".y............y.", "y.y..........y.y");
        Part(c, l => l.Ball(8, 10, 4.5f, 4.5f, new Ramp("b0845c", "dcb480", "f4d8a4")));
        c.Px(6, 9, "3a2434");
        c.Px(10, 9, "3a2434");
        c.Line(6, 12, 9, 12, "7c4a38");
        c.Px(8, 10, "c87840");
        Part(c, l => l.Rect(2, 6, 12, 2, "d8a840").Rect(2, 6, 12, 1, "f4d468").Rect(5, 2, 6, 4, "d8a840").Rect(5, 2, 2, 4, "f4d468").Rect(5, 5, 6, 1, "a03c40"));
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas Furnace()
    {
        Canvas c = New(16, 32);
        Part(c, l =>
        {
            l.Rect(9, 5, 4, 10, Stone.Mid).Rect(9, 5, 1, 10, Stone.Light).Rect(12, 5, 1, 10, Stone.Dark).Rect(8, 4, 6, 2, Stone.Light);
        });
        Part(c, l =>
        {
            l.Poly(Stone.Mid, (2, 16), (5, 12), (11, 12), (14, 16), (15, 31), (1, 31));
            l.Poly(Stone.Light, (2, 16), (5, 12), (10, 12), (5, 16), (3, 30), (2, 30));
            l.Rect(12, 17, 2, 14, Stone.Dark);
            foreach ((int x, int y, int w) in new[] { (3, 18, 6), (9, 16, 4), (2, 29, 12), (6, 14, 4) })
            {
                l.Rect(x, y, w, 1, Stone.Dark);
            }
        });
        c.Rect(4, 21, 8, 7, "2a1826").Rect(5, 20, 6, 1, "2a1826");
        c.Rect(5, 25, 6, 3, "e2542c").Rect(6, 24, 4, 3, "f89a30").Rect(7, 25, 2, 2, "fde060").Px(6, 23, "f89a30").Px(9, 22, "e2542c");
        c.Rect(3, 28, 10, 1, Stone.Light);
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas Torch()
    {
        Canvas c = New(16, 32);
        c.Rect(7, 16, 2, 15, Wood.Mid).Rect(7, 16, 1, 15, Wood.Light).Rect(6, 14, 4, 3, "6a4a3c").Rect(6, 14, 4, 1, "8c6a50").Rect(5, 29, 6, 2, Stone.Mid);
        c.Outline();
        Flame(c, 8, 12);
        c.Px(6, 4, Rgba.Hex("fde060", 180));
        c.Px(11, 6, Rgba.Hex("f89a30", 180));
        return c;
    }

    private static Canvas Bed()
    {
        Canvas c = New(16, 32);
        c.Box(1, 2, 14, 7, Wood);
        c.Rect(2, 7, 12, 22, "e8e0d0");
        c.Box(3, 8, 10, 5, new Ramp("c8bcc0", "f4ecdc", "ffffff"));
        c.Rect(2, 15, 12, 14, "b8444c").Rect(2, 15, 12, 3, "f0e8d8").Rect(2, 18, 12, 1, "c8bcc0").Rect(2, 19, 2, 10, "d86460").Rect(12, 19, 2, 10, "8c3040");
        for (int y = 21; y < 28; y += 4)
        {
            for (int x = 5; x < 12; x += 4)
            {
                c.Px(x, y, "f0c050").Px(x + 1, y + 1, "f0c050");
            }
        }

        c.Box(1, 27, 14, 4, Wood);
        return c.Outline();
    }

    private static Canvas Shelf()
    {
        Canvas c = New(16, 32);
        c.Box(1, 3, 14, 27, Wood);
        c.Rect(2, 5, 12, 23, "4c2c2c");
        c.Rect(1, 12, 14, 2, PaleWood.Mid).Rect(1, 20, 14, 2, PaleWood.Mid).Rect(1, 28, 14, 2, PaleWood.Mid);
        string[] books = ["c84c40", "e8b040", "4878b8", "58a050", "9060b0"];
        for (int i = 0; i < 9; i++)
        {
            int h = 4 + (i * 7 % 3);
            int x = 3 + i;
            if (i != 4)
            {
                c.Rect(x, 20 - h, 1, h, books[i % 5]);
            }
        }

        c.Ball(5, 9.5f, 2.5f, 2.5f, new Ramp("2c7480", "40a8a8", "8ce0d0")).Rect(4, 6, 2, 1, "d8c8a0");
        c.Rect(9, 8, 4, 4, "c87848").Rect(9, 8, 4, 1, "e8a068");
        c.Rect(3, 24, 4, 4, "d8c8a0").Rect(3, 24, 4, 1, "a07850").Rect(8, 23, 2, 5, "4878b8").Rect(10, 24, 3, 4, "c84c40");
        return c.Outline();
    }

    private static Canvas Mailbox()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(7, 13, 3, 10, Wood.Mid).Rect(7, 13, 1, 10, Wood.Light).Rect(5, 22, 7, 1, Wood.Dark));
        Part(c, l =>
        {
            l.Rect(2, 7, 12, 8, "4878b0").Rect(3, 5, 10, 2, "6ca0d4").Rect(2, 7, 12, 1, "6ca0d4").Rect(2, 13, 12, 2, "345888");
            l.Rect(3, 8, 5, 6, "345888").Rect(4, 9, 3, 2, "f4ecdc");
        });
        Part(c, l => l.Rect(13, 2, 1, 7, "c8443c").Rect(10, 2, 4, 3, "e05c48"));
        Part(c, l => l.Rect(4, 9, 5, 3, "f4ecdc").Rect(5, 10, 3, 1, "5a4a3c").Rect(11, 11, 2, 2, Gold.Mid));
        Part(c, l => l.Rect(4, 20, 3, 2, "4c9c3e").Rect(10, 19, 3, 3, "4c9c3e").Px(5, 19, "ee6a80").Px(11, 18, "fcd030").Px(12, 20, "f6f0de"), 0.6f);
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas ShippingBin()
    {
        Canvas c = New(32, 16);
        c.Poly(PaleWood.Mid, (3, 2), (29, 2), (31, 7), (1, 7)).Rect(3, 2, 26, 1, PaleWood.Light);
        c.Box(2, 7, 28, 8, Wood);
        c.Rect(2, 7, 28, 1, "4a2c28").Rect(2, 11, 28, 1, Wood.Dark);
        foreach (int x in new[] { 8, 12, 20, 24 })
        {
            c.Rect(x, 8, 1, 7, Wood.Dark).Rect(x + 1, 8, 1, 7, Wood.Light);
        }

        foreach (int x in new[] { 6, 25 })
        {
            c.Rect(x, 2, 1, 13, Iron.Mid).Px(x, 3, Iron.Light).Px(x, 9, Iron.Light).Px(x, 13, Iron.Light).Px(x + 1, 8, Iron.Dark);
        }

        c.Line(9, 3, 8, 6, PaleWood.Dark).Line(15, 3, 15, 6, PaleWood.Dark).Line(21, 3, 22, 6, PaleWood.Dark);
        c.Rect(12, 3, 8, 2, "2c1a28").Rect(12, 5, 8, 1, PaleWood.Light);
        foreach (int x in new[] { 3, 28 })
        {
            c.Rect(x, 9, 1, 3, Iron.Light).Rect(x + 1, 9, 1, 1, Iron.Mid).Rect(x + 1, 11, 1, 1, Iron.Mid);
        }

        c.Rect(13, 8, 6, 5, Gold.Mid).Rect(13, 8, 6, 1, Gold.Light).Rect(13, 12, 6, 1, Gold.Dark);
        c.Rect(16, 9, 1, 2, "4a2c28").Px(15, 10, "4a2c28").Px(17, 10, "4a2c28").Px(16, 11, "4a2c28");
        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static Canvas Bench()
    {
        Canvas c = New(32, 16);
        c.Rect(4, 2, 2, 8, Wood.Dark).Rect(26, 2, 2, 8, Wood.Dark);
        c.Box(2, 2, 28, 3, PaleWood);
        c.Box(2, 5, 28, 3, PaleWood);
        c.Box(1, 9, 30, 3, PaleWood);
        c.Rect(1, 12, 30, 1, Wood.Mid);
        c.Rect(3, 12, 3, 3, Wood.Dark).Rect(26, 12, 3, 3, Wood.Dark);
        return Grounded(c.Outline(), 2, 2, 70);
    }

    private static void Bricks(Canvas c, int x, int y, int w, int h, Ramp r)
    {
        c.Rect(x, y, w, h, r.Mid);
        for (int row = 0; row * 4 < h; row++)
        {
            int top = y + (row * 4);
            c.Rect(x, top, w, 1, r.Light);
            if (top + 3 < y + h)
            {
                c.Rect(x, top + 3, w, 1, r.Dark);
            }

            for (int bx = x + (row % 2 == 0 ? 2 : 5); bx < x + w; bx += 7)
            {
                c.Rect(bx, top, 1, Math.Min(3, y + h - top), r.Dark);
            }
        }
    }

    private static Canvas Fireplace()
    {
        Canvas c = New(32, 32);
        Part(c, l => Bricks(l, 6, 1, 20, 13, new Ramp("7c3c3c", "b0584c", "d4806a")));
        Part(c, l => Bricks(l, 2, 14, 28, 17, new Ramp("5c5870", "8d8a98", "bab7bc")));
        Part(c, l => l.Box(1, 11, 30, 4, PaleWood));
        c.Rect(8, 19, 16, 12, "2a1826").Rect(10, 17, 12, 2, "2a1826");
        c.Rect(10, 28, 12, 2, Wood.Mid).Rect(10, 28, 12, 1, Wood.Light);
        Flame(c, 13, 27);
        Flame(c, 19, 27);
        Flame(c, 16, 26);
        c.Rect(5, 6, 4, 5, "5890c8").Rect(5, 6, 4, 1, "a8d4f0");
        c.Rect(23, 7, 3, 4, "e8e0d0").Rect(24, 5, 1, 2, "fde060");
        c.Ellipse(16, 6, 3.5f, 3.5f, "d8a840").Ellipse(16, 6, 2.4f, 2.4f, "f4ecdc").Line(16, 4, 16, 6, "3a2434").Line(16, 6, 17, 6, "3a2434");
        return c;
    }

    private static Canvas Well()
    {
        Canvas c = New(32, 48);
        Part(c, l => l.Rect(5, 11, 3, 25, Wood.Mid).Rect(5, 11, 1, 25, Wood.Light).Rect(24, 11, 3, 25, Wood.Mid).Rect(26, 11, 1, 25, Wood.Dark));
        Part(c, l => l.Rect(7, 18, 18, 3, Wood.Mid).Rect(7, 18, 18, 1, Wood.Light).Rect(27, 18, 3, 2, Iron.Mid).Rect(29, 18, 2, 6, Iron.Mid));
        c.Rect(15, 21, 1, 8, "d8c090");
        Part(c, l => l.Rect(12, 28, 8, 6, PaleWood.Mid).Rect(12, 30, 8, 1, Iron.Mid).Rect(12, 28, 8, 1, PaleWood.Light));
        Part(c, l =>
        {
            Bricks(l, 3, 36, 26, 11, Stone);
            l.Rect(2, 34, 28, 3, Stone.Light).Rect(2, 36, 28, 1, Stone.Mid);
        });
        c.Rect(6, 34, 20, 1, "2c3c60");
        Part(c, l =>
        {
            l.Poly("b4503c", (1, 13), (9, 1), (23, 1), (31, 13), (31, 15), (1, 15));
            for (int y = 4; y < 14; y += 3)
            {
                for (int x = 1; x < 31; x++)
                {
                    if (l.Solid(x, y))
                    {
                        l.Px(x, y, "8c3438");
                        if ((x + y) % 4 == 0)
                        {
                            l.Px(x, y - 1, "8c3438");
                        }
                    }
                }
            }

            l.Rect(9, 1, 14, 2, "e0785c").Rect(1, 14, 30, 1, "e0785c");
        });
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas QuestBoard()
    {
        Canvas c = New(32, 32);
        Part(c, l => l.Rect(4, 8, 3, 23, Wood.Mid).Rect(25, 8, 3, 23, Wood.Mid).Rect(4, 8, 1, 23, Wood.Light).Rect(27, 8, 1, 23, Wood.Dark));
        Part(c, l =>
        {
            l.Box(2, 8, 28, 18, Wood);
            l.Rect(4, 10, 24, 14, "c89860");
            for (int i = 0; i < 24; i += 5)
            {
                l.Px(5 + i, 12 + (i % 7), "a87848");
            }
        });
        Part(c, l => l.Poly("a84c3c", (1, 8), (6, 3), (26, 3), (31, 8), (31, 9), (1, 9)).Rect(6, 3, 20, 1, "d8705c").Rect(2, 8, 28, 1, "8c3438"));
        foreach ((int x, int y, int w, int h) in new[] { (5, 11, 7, 8), (14, 12, 6, 7), (21, 11, 6, 6), (9, 20, 7, 4), (21, 18, 5, 5) })
        {
            c.Rect(x, y, w, h, "f4ecd4");
            c.Rect(x, y + h, w, 1, "8c6448");
            for (int ly = y + 2; ly < y + h - 1; ly += 2)
            {
                c.Rect(x + 1, ly, w - 2 - (ly % 3), 1, "9c8878");
            }

            c.Px(x + (w / 2), y, "d8443c");
        }

        c.Stamp(13, 0, With(('1', "f8d848")), "..1..", ".111.", "11111", ".1.1.");
        return Grounded(c);
    }

    private static Canvas MarketStall()
    {
        Canvas c = New(48, 48);
        Part(c, l => l.Rect(4, 6, 2, 41, Wood.Mid).Rect(42, 6, 2, 41, Wood.Mid));
        c.Rect(6, 9, 36, 28, Rgba.Hex("3c2430", 200));
        Ramp[] hung = [new("8c7448", "c8b078", "f0dca0"), new("6c2828", "a84438", "d87058"), new("2c5830", "488c3c", "7cbc50")];
        for (int i = 0; i < 5; i++)
        {
            int x = 10 + (i * 7);
            int drop = 16 + (i % 2 * 3);
            c.Rect(x, 9, 1, drop - 9, "c8a870");
            Part(c, l => l.Ball(x + 0.5f, drop + 2, 2.4f, 3.2f, hung[i % 3]), 0.6f);
        }
        Part(c, l =>
        {
            l.Box(3, 36, 42, 11, Wood);
            for (int x = 10; x < 44; x += 8)
            {
                l.Rect(x, 38, 1, 8, Wood.Dark);
            }
        });
        Part(c, l => l.Box(2, 34, 44, 4, PaleWood));
        Ramp[] goods = [new("a8342c", "e0503c", "f8906c"), new("b86c20", "f09c2c", "fcd060"), new("386c30", "58a038", "98d050"), new("603c80", "9058b8", "c490dc")];
        for (int i = 0; i < 4; i++)
        {
            int x = 8 + (i * 10);
            Part(c, l =>
            {
                l.Ball(x, 31.5f, 2.2f, 2.2f, goods[i]).Ball(x + 3.5f, 31.5f, 2.2f, 2.2f, goods[i]).Ball(x + 1.8f, 29.5f, 2.2f, 2.2f, goods[i]);
                l.Rect(x - 3, 32, 10, 3, PaleWood.Mid).Rect(x - 3, 32, 10, 1, PaleWood.Light);
            }, 0.6f);
        }

        Part(c, l =>
        {
            for (int x = 1; x < 47; x++)
            {
                bool red = (x - 1) / 6 % 2 == 0;
                Rgba top = red ? "c8443c" : "f4e8cc";
                int inset = Math.Max(0, 4 - Math.Min(x - 1, 46 - x));
                l.Rect(x, 1 + inset, 1, 8 - inset, top);
                l.Px(x, 1 + inset, red ? "ee7a60" : "fffdf0");
                l.Px(x, 8, red ? "8e2c38" : "c8b8a0");
                int phase = (x - 1) % 6;
                l.Rect(x, 9, 1, phase is 0 or 5 ? 1 : phase is 1 or 4 ? 2 : 3, red ? "a83440" : "dccca8");
            }
        });
        return Grounded(c);
    }

    private static Canvas BrokenBridge()
    {
        Canvas c = New(48, 16);
        Part(c, l =>
        {
            l.Poly(Wood.Mid, (0, 1), (15, 1), (12, 4), (18, 5), (13, 8), (16, 10), (10, 11), (14, 15), (0, 15));
            l.Poly(Wood.Mid, (48, 1), (34, 1), (37, 3), (31, 6), (36, 8), (32, 11), (38, 12), (35, 15), (48, 15));
            foreach (int y in new[] { 5, 10 })
            {
                for (int x = 0; x < 48; x++)
                {
                    if (l.Solid(x, y))
                    {
                        l.Px(x, y, Wood.Dark);
                        l.Px(x, y + 1, Wood.Light);
                    }
                }
            }

            foreach ((int x, int y) in new[] { (3, 3), (3, 8), (3, 13), (44, 3), (44, 8), (44, 13) })
            {
                l.Px(x, y, "3a2434");
            }
        });
        Part(c, l => l.Poly(Wood.Mid, (19, 7), (27, 5), (28, 8), (24, 8), (20, 11)).Line(19, 7, 26, 5, Wood.Light));
        Part(c, l => l.Poly(PaleWood.Dark, (24, 12), (30, 13), (29, 15), (25, 14)));
        return c;
    }

    private static void Objects()
    {
        Add("fence", Fence());
        for (int mask = 0; mask < 16; mask++)
        {
            Add("fence_" + mask, Fence(mask));
        }

        Add("chest", Chest());
        Add("sprinkler", Sprinkler());
        Add("workbench", Workbench());
        Add("ladder_down", LadderDown());
        Add("ladder_up", LadderUp());
        Add("barrel", Barrel());
        Add("crate", Crate());
        Add("flower_pot", FlowerPot());
        Add("campfire", Campfire());
        Add("table", Table());
        Add("chair", Chair());
        Add("path_stone", PathStone());
        Add("scarecrow", Scarecrow());
        Add("furnace", Furnace());
        Add("torch", Torch());
        Add("bed", Bed());
        Add("shelf", Shelf());
        Add("mailbox", Mailbox());
        Add("shipping_bin", ShippingBin());
        Add("bench", Bench());
        Add("fireplace", Fireplace());
        Add("well", Well());
        Add("quest_board", QuestBoard());
        Add("market_stall", MarketStall());
        Add("bridge_broken", BrokenBridge());
    }
}

static partial class Art
{
    private static readonly Ramp CropLeaf = new("2e6c34", "4a9c38", "86cc4c");

    // A pointed leaf from the stem base out to a tip.
    private static void Leaf(Canvas c, int x0, int y0, int x1, int y1, Ramp r)
    {
        int dx = Math.Sign(x1 - x0);
        c.Line(x0, y0, x1, y1, r.Mid);
        c.Line(x0 + dx, y0, x1, y1 + 1, r.Mid);
        c.Line(x0, y0 - 1, x1 - dx, y1, r.Light);
        c.Px(x1, y1, r.Light);
    }

    private static Canvas Crop(string id, int stage)
    {
        Canvas c = New(16, 16);
        Ramp leaf = id switch
        {
            "potato" => new("2c5c38", "428444", "70b058"),
            "cauliflower" => new("346460", "4c8c74", "84bc90"),
            "winterroot" => new("2c5c70", "4890a0", "90ccd0"),
            "wheat" => new("4c7c30", "78a838", "b4d458"),
            "pumpkin" => new("2c6030", "408c38", "70b848"),
            "melon" => new("346c2c", "5ca030", "a0cc48"),
            "pepper" => new("1c4c38", "2c7040", "4c9c4c"),
            "eggplant" => new("34583c", "507c48", "84a860"),
            "cranberry" => new("2c4c30", "447038", "6c9c48"),
            "frost_cabbage" => new("3c6c80", "60a0a8", "a8e0d8"),
            "garlic" => new("46705c", "649878", "a4c8a0"),
            "onion" => new("2c6c54", "429c6c", "80cc90"),
            "beet" => new("2c5830", "42823c", "70b050"),
            "kale" => new("286048", "3e8a60", "84c888"),
            _ => CropLeaf,
        };

        if (stage == 0)
        {
            Seedling(c, leaf);
            return c.Outline(0.6f);
        }

        if (stage >= 2 && Lush(c, id, stage == 3, leaf))
        {
            return c.Outline(0.6f);
        }

        if (stage == 1 && id is "wheat" or "corn")
        {
            Sprout(c, id, leaf);
        }
        else if (stage == 1)
        {
            Young(c, id, leaf);
        }
        else
        {
            Produce(c, id, stage, leaf);
        }

        return c.Outline(0.6f);
    }

    private static readonly Ramp CropSoil = new("4c301e", "7a4e2c", "a87a48");

    // A dark mound of turned earth, with a seed showing and two small leaves just out of it.
    private static void Seedling(Canvas c, Ramp leaf)
    {
        c.Ball(8, 13.4f, 5, 2.3f, CropSoil);
        c.Px(5, 13, "e8d49c").Px(11, 14, "e8d49c");
        c.Line(8, 9, 8, 12, leaf.Dark);
        c.Px(5, 8, leaf.Light).Px(6, 8, leaf.Light).Px(6, 9, leaf.Mid).Px(7, 9, leaf.Mid).Px(7, 10, leaf.Mid);
        c.Px(11, 7, leaf.Light).Px(10, 8, leaf.Light).Px(10, 9, leaf.Mid).Px(9, 9, leaf.Mid).Px(9, 10, leaf.Dark);
    }

    // A young plant whose leaf shape varies by crop, standing on a small mound.
    private static void Young(Canvas c, string id, Ramp leaf)
    {
        c.Ball(8, 14, 4.2f, 1.6f, CropSoil);
        switch (id.Aggregate(0, (sum, ch) => sum + ch) % 3)
        {
            case 0:
                c.Line(8, 8, 8, 13, leaf.Dark);
                Leaf(c, 8, 12, 3, 8, leaf);
                Leaf(c, 8, 12, 13, 8, leaf);
                Leaf(c, 8, 9, 6, 5, leaf);
                Leaf(c, 8, 9, 10, 5, leaf);
                break;
            case 1:
                c.Line(8, 13, 4, 7, leaf.Mid).Line(9, 13, 12, 7, leaf.Mid).Line(8, 13, 8, 5, leaf.Mid);
                c.Line(7, 13, 3, 8, leaf.Dark).Line(10, 13, 13, 8, leaf.Dark).Line(7, 13, 7, 6, leaf.Dark);
                c.Px(4, 7, leaf.Light).Px(12, 7, leaf.Light).Px(8, 5, leaf.Light).Px(8, 8, leaf.Light);
                break;
            default:
                c.Line(8, 9, 8, 13, leaf.Dark);
                c.Ball(5.5f, 10.5f, 2.8f, 2.2f, leaf).Ball(10.5f, 10.5f, 2.8f, 2.2f, leaf).Ball(8, 8, 2.8f, 2.6f, leaf);
                c.Px(5, 10, leaf.Light.Mix("ffffff", 0.3f)).Px(7, 7, leaf.Light.Mix("ffffff", 0.3f));
                break;
        }
    }

    // The young stage of wheat and corn, before they grow tall.
    private static void Sprout(Canvas c, string id, Ramp leaf)
    {
        if (id == "wheat")
        {
            foreach ((int x, int top) in new[] { (5, 10), (8, 9), (11, 10) })
            {
                c.Line(x, top, x + (x < 8 ? 1 : -1), 14, leaf.Mid).Px(x, top - 1, leaf.Light);
            }

            return;
        }

        c.Line(8, 9, 8, 14, leaf.Mid).Line(7, 11, 7, 14, leaf.Dark);
        Leaf(c, 7, 12, 3, 9, leaf);
        Leaf(c, 9, 11, 13, 8, leaf);
    }

    private static void Produce(Canvas c, string id, int stage, Ramp leaf)
    {
        bool ripe = stage == 3;
        switch (id)
        {
            case "radish":
            case "pepper":
            case "eggplant":
            case "frost_cabbage":
                NewProduce(c, id, ripe, leaf);
                break;
            case "garlic":
            case "carrot":
            case "onion":
            case "beet":
                HighProduce(c, id, ripe, leaf);
                break;
            case "parsnip":
                Leaf(c, 7, 11, 3, 5, leaf);
                Leaf(c, 9, 11, 13, 5, leaf);
                Leaf(c, 8, 11, 8, 3, leaf);
                if (ripe)
                {
                    Ramp root = new("b89450", "ecd496", "fff6d0");
                    c.Rect(7, 13, 3, 2, root.Mid).Px(8, 15, root.Dark).Px(9, 14, root.Dark).Px(7, 13, root.Light);
                    c.Ball(8, 11.2f, 3.6f, 2.4f, root);
                    c.Px(6, 11, root.Dark).Px(10, 12, root.Dark).Px(7, 12, root.Mid).Px(9, 13, root.Dark);
                    c.Rect(6, 10, 4, 1, "6cae48");
                }

                break;
            default:
                Leaf(c, 7, 11, 2, 7, leaf);
                Leaf(c, 9, 11, 14, 7, leaf);
                Leaf(c, 7, 11, 5, 3, leaf);
                Leaf(c, 9, 11, 11, 3, leaf);
                if (ripe)
                {
                    c.Rect(5, 10, 7, 2, "d8ecfc").Rect(6, 12, 5, 2, "a8c8f0").Rect(7, 14, 3, 1, "8498d8").Rect(5, 10, 3, 1, "ffffff").Rect(9, 11, 3, 1, "8498d8");
                    c.Px(8, 2, "e8f8ff").Px(2, 3, "e8f8ff").Px(13, 4, "e8f8ff");
                }

                break;
        }
    }

    private static readonly string[] CropIds = ["parsnip", "potato", "cauliflower", "wheat", "strawberry", "tomato", "blueberry", "corn", "pumpkin", "winterroot", "radish", "melon", "pepper", "eggplant", "cranberry", "grape", "frost_cabbage", "garlic", "carrot", "sunflower", "onion", "beet", "kale"];

    private static void Crops()
    {
        foreach (string id in CropIds)
        {
            for (int stage = 0; stage < 4; stage++)
            {
                Add($"crop_{id}_{stage}", TallCrop(id, stage) ?? Crop(id, stage));
            }
        }
    }
}

// The grown and ripe stages of the common one tile crops: lit rounded leaves, fruit with a highlight and a darker edge.
static partial class Art
{
    // Rounded leaves lit from the top left, in a given order so that later ones overlap earlier ones.
    private static void Leaves(Canvas c, Ramp leaf, float rx, float ry, params (float X, float Y)[] spots)
    {
        foreach ((float x, float y) in spots)
        {
            Part(c, l => l.Ball(x, y, rx, ry, leaf), 0.5f);
            c.Px((int)(x - 1), (int)(y - 1), leaf.Light.Mix("ffffff", 0.3f)).Px((int)(x + 1), (int)(y + 1), leaf.Dark);
        }
    }

    // A small round fruit with a highlight, drawn on its own so it reads against the leaves.
    private static void Berry(Canvas c, float x, float y, float r, Ramp skin, Rgba shine)
    {
        Part(c, l => l.Ball(x, y, r, r, skin), 0.5f);
        c.Px((int)(x - (r / 2)), (int)(y - (r / 2)), shine);
    }

    // An upright kale leaf from the base to its tip, curving outward, with a frilled edge that ruffles every other row and a pale midrib.
    private static void KaleLeaf(Canvas c, float bx, float by, float tx, float ty, float width, Ramp leaf)
        => Part(c, l =>
        {
            float cx = bx + ((tx - bx) * 0.12f);
            float cy = ty + ((by - ty) * 0.4f);
            int steps = (int)(MathF.Abs(by - ty) * 3) + 2;
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                float u = 1 - t;
                float x = (u * u * bx) + (2 * u * t * cx) + (t * t * tx);
                float y = (u * u * by) + (2 * u * t * cy) + (t * t * ty);
                float half = (width * MathF.Sin(MathF.PI * MathF.Pow(t, 0.75f))) + (t > 0.2f && t < 0.92f && (int)MathF.Round(y) % 2 == 0 ? 0.8f : 0);
                int row = (int)MathF.Round(y);
                int left = (int)MathF.Round(x - half);
                int right = (int)MathF.Round(x + half);
                for (int px = left; px <= right; px++)
                {
                    Rgba color = px == left ? leaf.Light : px == right && right > left ? leaf.Dark : px == (int)MathF.Round(x) && t > 0.1f && t < 0.8f ? leaf.Light.Mix(leaf.Mid, 0.45f) : leaf.Mid;
                    l.Px(px, row, color);
                }
            }
        }, 0.55f);

    private static bool Lush(Canvas c, string id, bool ripe, Ramp leaf)
    {
        c.Ball(8, 14.2f, 5, 1.8f, new Ramp("4c301e", "6c4426", "8a5c34"));
        switch (id)
        {
            case "potato":
                c.Line(8, 13, 8, 7, leaf.Dark).Line(8, 12, 4, 8, leaf.Dark).Line(8, 12, 12, 8, leaf.Dark);
                Leaves(c, leaf, 2.8f, 2.3f, (4f, 9f), (12f, 9f), (8f, 5.5f), (5.5f, 6f), (10.5f, 6.5f), (8f, 9f));
                if (ripe)
                {
                    foreach ((int x, int y) in new[] { (4, 5), (11, 4), (8, 2) })
                    {
                        c.Stamp(x - 1, y - 1, With(('1', "fffbf4"), ('2', "f8e050"), ('3', "d8c8f0")), ".1.", "121", ".3.");
                    }

                    Ramp tuber = new("8c5a30", "c8905a", "f0c88c");
                    Part(c, l => l.Ball(4.5f, 13.6f, 2.8f, 1.9f, tuber).Ball(11.5f, 13.8f, 2.6f, 1.8f, tuber).Ball(8, 14.6f, 2.2f, 1.2f, tuber), 0.55f);
                    c.Px(4, 13, tuber.Light).Px(12, 13, tuber.Light).Px(5, 14, tuber.Dark).Px(11, 14, tuber.Dark).Px(8, 14, tuber.Light);
                }
                else
                {
                    c.Px(5, 4, "f4ecf8").Px(11, 5, "f4ecf8").Px(8, 2, "d8c8f0");
                }

                return true;
            case "cauliflower":
                Leaves(c, leaf, 3.8f, 3.2f, (4.5f, 10.5f), (11.5f, 10.5f), (8f, 12f));
                if (ripe)
                {
                    Ramp curd = new("b8aa88", "f0e8c8", "fffff0");
                    Part(c, l => l.Ball(2.5f, 8, 2.4f, 4f, leaf).Ball(13.5f, 8, 2.4f, 4f, leaf), 0.5f);
                    Part(c, l => l.Ball(8, 7.5f, 5.2f, 4.6f, curd), 0.55f);
                    foreach ((int x, int y) in new[] { (5, 5), (8, 4), (11, 5), (6, 8), (10, 8) })
                    {
                        c.Px(x, y, curd.Light).Px(x + 1, y + 1, curd.Dark).Px(x - 1, y + 1, curd.Mid);
                    }

                    c.Line(8, 9, 8, 11, curd.Dark);
                    Part(c, l => l.Ball(5.5f, 13, 3.6f, 1.9f, leaf).Ball(10.5f, 13, 3.6f, 1.9f, leaf), 0.5f);
                    c.Px(4, 12, leaf.Light.Mix("ffffff", 0.3f)).Px(9, 12, leaf.Light.Mix("ffffff", 0.3f)).Px(2, 6, leaf.Light);
                }
                else
                {
                    Leaves(c, leaf, 2.8f, 3.6f, (6f, 7f), (10f, 7f));
                    Part(c, l => l.Ball(8, 8, 2.4f, 2f, new Ramp("b8aa88", "f0e8c8", "fffff0")), 0.5f);
                }

                return true;
            case "strawberry":
                Leaves(c, leaf, 3.4f, 2.6f, (4f, 11f), (12f, 11f), (8f, 8.5f), (5.5f, 7f), (10.5f, 7f));
                if (ripe)
                {
                    Ramp red = new("a4182c", "e83440", "ff8a78");
                    foreach ((int x, int y) in new[] { (3, 12), (8, 12), (13, 11), (6, 6) })
                    {
                        Part(c, l => l.Poly(red.Mid, (x - 2, y - 2), (x + 2, y - 2), (x + 1, y + 2), (x, y + 3), (x - 1, y + 2)).Rect(x - 2, y - 2, 1, 3, red.Light).Rect(x + 1, y - 1, 1, 3, red.Dark), 0.5f);
                        c.Px(x, y, "fde888").Px(x + 1, y + 1, "fde888").Rect(x - 1, y - 3, 3, 1, "58a838");
                    }
                }
                else
                {
                    foreach ((int x, int y) in new[] { (4, 6), (10, 4), (12, 8), (7, 10) })
                    {
                        c.Stamp(x - 1, y - 1, With(('1', "fffff4"), ('2', "fce048")), ".1.", "121", ".1.");
                    }

                    Berry(c, 3, 13, 1.5f, new("5c8c28", "98cc48", "d0f080"), "f0ffc0");
                }

                return true;
            case "pumpkin":
                Leaves(c, leaf, 3.8f, 3f, (3.5f, 9f), (12.5f, 9f), (5f, 5f), (11f, 5f));
                c.Line(8, 12, 12, 4, leaf.Dark).Line(12, 4, 14, 5, leaf.Dark);
                if (ripe)
                {
                    Ramp skin = new("a03c14", "e87a1c", "ffb448");
                    Part(c, l =>
                    {
                        l.Ball(8, 10, 6.6f, 4.8f, skin);
                        l.Line(5, 6, 4, 10, skin.Dark).Line(4, 10, 5, 14, skin.Dark).Line(8, 5, 8, 15, skin.Dark).Line(11, 6, 12, 10, skin.Dark).Line(12, 10, 11, 14, skin.Dark);
                        l.Line(6, 6, 6, 13, skin.Light).Line(9, 6, 9, 13, skin.Mid).Rect(7, 3, 2, 3, "6c8c30").Px(9, 3, "6c8c30").Px(10, 2, "6c8c30").Px(7, 3, "98bc48");
                    }, 0.55f);
                    c.Px(5, 7, "ffe8a8").Px(6, 6, "ffe8a8").Px(4, 8, "ffd078");
                }
                else
                {
                    c.Px(8, 2, "ffd830").Px(7, 3, "ffd830").Px(9, 3, "ffd830").Px(8, 3, "fff088");
                    Part(c, l => l.Ball(8, 11.5f, 3.4f, 2.6f, new Ramp("3c6c20", "6ca030", "a8d850")).Line(8, 9, 8, 14, "3c6c20"), 0.5f);
                }

                return true;
            case "melon":
                Leaves(c, leaf, 3.8f, 3f, (3.5f, 8f), (12.5f, 8f), (4f, 4f), (12f, 4.5f));
                c.Line(8, 10, 12, 3, leaf.Dark).Line(12, 3, 14, 4, leaf.Dark);
                if (ripe)
                {
                    Ramp rind = new("3c7c30", "7cb840", "c8f078");
                    Part(c, l =>
                    {
                        l.Ball(8, 10.5f, 7f, 4.8f, rind);
                        foreach ((int x, int bow) in new[] { (4, -1), (6, 0), (8, 1), (10, 0), (12, -1) })
                        {
                            l.Line(x, 7, x + bow, 10, "2c6428").Line(x + bow, 10, x, 14, "2c6428");
                        }

                        l.Rect(7, 4, 2, 2, "6c8c30").Px(9, 4, "98bc48");
                    }, 0.55f);
                    c.Px(5, 8, "f4ffb8").Px(6, 7, "f4ffb8").Px(4, 9, "dcfc90").Px(10, 14, "e8e090");
                }
                else
                {
                    c.Px(8, 2, "ffd830").Px(7, 3, "ffd830").Px(9, 3, "ffd830").Px(8, 3, "fff088");
                    Part(c, l => l.Ball(8, 11.5f, 3.6f, 2.6f, new Ramp("3c7c30", "78b440", "bce870")), 0.5f);
                    c.Line(6, 10, 6, 13, "2c6428").Line(10, 10, 10, 13, "2c6428");
                }

                return true;
            case "kale":
                foreach ((float tx, float ty, float bx, float width) in ripe
                    ? new[] { (2f, 5f, 7f, 1.2f), (14f, 5f, 9f, 1.2f), (8f, 0.5f, 8f, 1.4f), (5f, 1.5f, 7.5f, 1.3f), (11f, 1.5f, 8.5f, 1.3f), (3f, 9f, 7f, 1.6f), (13f, 9f, 9f, 1.6f), (8f, 6f, 8f, 1.8f) }
                    : [(3f, 8f, 7f, 1.3f), (13f, 8f, 9f, 1.3f), (8f, 3.5f, 8f, 1.5f), (5.5f, 6f, 7.5f, 1.4f), (10.5f, 6f, 8.5f, 1.4f)])
                {
                    KaleLeaf(c, bx, 14, tx, ty, width, leaf);
                }

                return true;
            case "cranberry":
                Leaves(c, leaf, 3.6f, 2.6f, (4f, 11.5f), (12f, 11.5f), (8f, 10f), (6f, 7.5f), (10.5f, 7.5f));
                if (ripe)
                {
                    Ramp red = new("8c1030", "d4283c", "ff8090");
                    foreach ((int x, int y) in new[] { (2, 11), (5, 8), (6, 12), (9, 10), (12, 8), (13, 12), (8, 6), (10, 13) })
                    {
                        Berry(c, x + 1, y + 1, 2, red, "ffd0d8");
                    }
                }
                else
                {
                    foreach ((int x, int y) in new[] { (5, 9), (10, 8), (8, 12), (12, 11), (3, 12) })
                    {
                        c.Px(x, y, "fcd8e4").Px(x + 1, y, "f088a8").Px(x, y + 1, "f088a8");
                    }
                }

                return true;
            default:
                return false;
        }
    }
}

// Tall crops stand 16 by 32 from the foot of their tile and overlap the tile above, as the farmer does; every other crop stays one tile.
static partial class Art
{
    private static readonly string[] TallCropIds = ["wheat", "oats", "rye", "rice", "corn", "sunflower", "dusk_sunflower", "tomato", "hops", "grape", "coffee", "cucumber"];

    // The grown plant (stage 2) or ripe plant (stage 3) of a tall crop, or null when the crop is a ground crop or not yet tall.
    private static Canvas? TallCrop(string id, int stage)
    {
        if (stage < 2 || !TallCropIds.Contains(id))
        {
            return null;
        }

        Canvas c = New(16, 32);
        bool ripe = stage == 3;
        c.Ball(8, 29.4f, 5, 2.3f, CropSoil);
        switch (id)
        {
            case "wheat":
                Grain(c, ripe, new("3c7430", "64a838", "a4d458"), new("a8742c", "e0b040", "fce478"), 0);
                break;
            case "oats":
                Grain(c, ripe, new("3c7c4c", "5cac5c", "a0dc90"), new("a08a44", "d8c468", "f8ecaa"), 1);
                break;
            case "rye":
                Grain(c, ripe, new("3c7040", "5ea050", "9cd078"), new("84743c", "bca85c", "ecdc98"), 2);
                break;
            case "rice":
                Grain(c, ripe, new("2c7040", "48a858", "8cdc88"), new("b09448", "e4cc70", "fff4b0"), 3);
                break;
            case "corn":
                Corn(c, ripe);
                break;
            case "sunflower":
                Sunflower(c, ripe, new("b87818", "f4b828", "ffe85c"), new("40221c", "74421c", "ac6c2c"), new("2c6c34", "4aa03c", "88d050"));
                break;
            case "dusk_sunflower":
                Sunflower(c, ripe, new("5c2480", "9c48b8", "ec90b8"), new("3c2430", "684058", "a47488"), new("24543c", "387c4c", "6cac60"));
                break;
            case "tomato":
                Tomato(c, ripe);
                break;
            case "hops":
                Hops(c, ripe);
                break;
            case "grape":
                Grape(c, ripe);
                break;
            case "coffee":
                Coffee(c, ripe);
                break;
            default:
                Cucumber(c, ripe);
                break;
        }

        return c.Outline(0.6f);
    }

    // A long curved leaf along a quadratic curve, lit along its upper edge and shaded along its lower one, tapering to a point.
    private static void Blade(Canvas c, float x0, float y0, float cx, float cy, float x1, float y1, Ramp r, int width = 2)
    {
        int steps = 16;
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float u = 1 - t;
            int x = (int)MathF.Round((u * u * x0) + (2 * u * t * cx) + (t * t * x1));
            int y = (int)MathF.Round((u * u * y0) + (2 * u * t * cy) + (t * t * y1));
            c.Px(x, y, r.Mid);
            if (t < 0.8f && width > 1)
            {
                c.Px(x, y + 1, i % 3 == 0 ? r.Dark : r.Mid);
            }

            if (t < 0.65f && width > 2)
            {
                c.Px(x, y + 2, r.Dark);
            }

            c.Px(x, y - 1, t < 0.9f && i % 2 == 0 ? r.Light : r.Mid);
        }
    }

    // A stalk two pixels wide, lit on its left.
    private static void Stalk(Canvas c, int x, int top, int bottom, Ramp r)
    {
        c.Rect(x, top, 2, bottom - top + 1, r.Mid).Rect(x, top, 1, bottom - top + 1, r.Light).Rect(x + 1, top + 2, 1, bottom - top - 1, r.Dark);
    }

    private static void Grain(Canvas c, bool ripe, Ramp leaf, Ramp gold, int kind)
    {
        Ramp stem = ripe ? gold : leaf;
        Ramp head = ripe ? gold : new("5c9c30", "98d048", "d0f070");
        (int X, int Top)[] stalks = [(2, 10), (6, 3), (10, 6), (14, 11)];
        foreach ((int x, int top) in stalks)
        {
            int baseX = 8 + ((x - 8) / 4);
            c.Line(baseX, 29, x, top + 6, stem.Mid);
            c.Px(x, top + 9, stem.Light).Px(x, top + 14, stem.Light).Px(x, top + 19, stem.Light);
        }

        Ramp blade = ripe ? new("8c6c24", "c49c34", "ecd060") : leaf;
        Blade(c, 7, 29, 0, 22, 0, 27, blade, 3);
        Blade(c, 9, 29, 16, 22, 15, 27, blade, 3);
        Blade(c, 7, 24, 2, 17, 1, 21, blade);
        Blade(c, 9, 22, 14, 16, 14, 20, blade);

        foreach ((int x, int top) in stalks)
        {
            Part(c, l =>
            {
                switch (kind)
                {
                    case 0:
                        for (int k = 0; k < 7; k++)
                        {
                            l.Px(x, top + k, head.Mid).Px(x - 1, top + k, k % 2 == 0 ? head.Light : head.Mid).Px(x + 1, top + k, k % 2 == 0 ? head.Mid : head.Dark);
                        }

                        l.Px(x, top - 1, head.Light);
                        break;
                    case 1:
                        l.Line(x, top, x, top + 2, head.Mid);
                        for (int k = 0; k < 5; k++)
                        {
                            int dx = k % 2 == 0 ? -1 : 1;
                            l.Px(x + dx, top + 2 + k, head.Light).Px(x + dx, top + 3 + k, head.Mid).Px(x, top + 2 + k, head.Dark);
                        }

                        break;
                    case 2:
                        for (int k = 0; k < 9; k++)
                        {
                            l.Px(x, top + k, head.Mid).Px(x - 1, top + k, k % 2 == 0 ? head.Light : head.Mid).Px(x + 1, top + k, k % 2 == 0 ? head.Dark : head.Mid);
                        }

                        break;
                    default:
                        l.Line(x, top, x + 1, top + 2, head.Mid);
                        for (int k = 0; k < 6; k++)
                        {
                            l.Px(x + 1 + (k / 3), top + 2 + k, head.Mid).Px(x + (k / 3), top + 2 + k, head.Light).Px(x + 2 + (k / 3), top + 3 + k, head.Dark);
                        }

                        break;
                }
            }, 0.55f);

            if (ripe && kind is 0 or 2)
            {
                c.Line(x - 1, top - 1, x - 2, top - 4, gold.Light).Line(x + 1, top - 1, x + 2, top - 4, gold.Mid).Line(x, top - 2, x, top - 5, gold.Light);
            }
        }
    }

    private static void Corn(Canvas c, bool ripe)
    {
        Ramp leaf = new("26602c", "46a034", "9cd850");
        Stalk(c, 7, 6, 29, leaf);
        foreach (int y in new[] { 25, 20, 15, 10 })
        {
            c.Px(7, y, leaf.Dark).Px(8, y, leaf.Dark);
        }

        Blade(c, 7, 28, 0, 18, 0, 26, leaf, 3);
        Blade(c, 9, 25, 16, 15, 15, 24, leaf, 3);
        Blade(c, 7, 19, 1, 9, 0, 17, leaf, 3);
        Blade(c, 9, 14, 15, 5, 15, 13, leaf, 3);
        Blade(c, 8, 8, 4, 1, 3, 6, leaf);
        c.Line(8, 6, 6, 2, "e8d070").Line(8, 6, 8, 1, "f8ec98").Line(8, 6, 10, 2, "c8a850").Line(9, 6, 11, 4, "e8d070");

        Ramp husk = new("3c7c2c", "68b43c", "a8e060");
        foreach ((int x, int y, int side) in new[] { (9, 15, 1), (3, 20, -1) })
        {
            if (ripe)
            {
                Part(c, l =>
                {
                    l.Rect(x, y, 4, 9, "f8d030").Rect(x, y, 1, 9, "fff080").Rect(x + 3, y + 1, 1, 8, "d89a1c").Px(x, y, "f8d030").Px(x + 3, y, "f8d030");
                    for (int k = 1; k < 7; k += 2)
                    {
                        l.Px(x + 1, y + k, "d89a1c").Px(x + 2, y + k + 1, "d89a1c").Px(x, y + k + 1, "fff8b8").Px(x + 2, y + k, "fff8b8");
                    }

                    l.Px(x + 1, y - 1, "7c4c2c").Px(x + 2, y - 2, "a87c3c");
                    l.Poly(husk.Mid, (x, y + 5), (x + 3, y + 5), (x + 3, y + 9), (x + 1, y + 10), (x, y + 9)).Rect(x, y + 5, 1, 5, husk.Light).Line(x + 2, y + 6, x + 2, y + 9, husk.Dark);
                }, 0.55f);
            }
            else
            {
                Part(c, l => l.Rect(x, y + 2, 4, 8, husk.Mid).Rect(x, y + 2, 1, 8, husk.Light).Line(x + 3, y + 3, x + 3, y + 9, husk.Dark).Px(x + 1, y + 1, "f4ecb0").Px(x + 2, y, "e8d070").Px(x + 1, y + 2, husk.Light), 0.55f);
            }
        }
    }

    // A sunflower: a stalk with broad drooping leaves under a big round face. Ripe, two rings of pointed petals frame a seed centre; unripe, green bracts close over a first show of yellow.
    private static void Sunflower(Canvas c, bool ripe, Ramp petal, Ramp seed, Ramp leaf)
    {
        float cy = ripe ? 8.5f : 11;
        Stalk(c, 7, (int)cy, 29, leaf);
        c.Px(7, 25, leaf.Dark).Px(8, 20, leaf.Light).Px(8, 15, leaf.Light);
        SunLeaf(c, 7, 27, 3, 25, 0, 29, 1.7f, leaf);
        SunLeaf(c, 8, 23, 12, 21, 15, 25, 1.7f, leaf);
        SunLeaf(c, 7, 19, 3, 17, 1, 21, 1.6f, leaf);
        if (!ripe)
        {
            SunLeaf(c, 8, 15, 12, 13, 15, 17, 1.5f, leaf);
            Part(c, l =>
            {
                SunRing(l, 8, cy, 5.8f, 0, 8, 0f, 2.2f, petal, false);
                SunRing(l, 8, cy, 4.9f, 0, 8, 0.5f, 1.9f, leaf, false);
            }, 0.55f);
            Part(c, l => l.Ball(8, cy + 1, 3, 2.6f, leaf), 0.4f);
            c.Px(7, (int)cy, leaf.Light.Mix("ffffff", 0.3f)).Px(9, (int)cy + 2, leaf.Dark);
            return;
        }

        Part(c, l =>
        {
            SunRing(l, 8, cy, 7.5f, 2, 12, 0.5f, 3f, petal, true);
            SunRing(l, 8, cy, 6.8f, 2, 12, 0f, 2.8f, petal, false);
        }, 0.55f);
        Part(c, l => l.Ball(8, cy, 3.1f, 3.1f, seed), 0.45f);
        for (int k = 0; k < 34; k++)
        {
            float radius = 2.7f * MathF.Sqrt(k / 34f);
            float angle = k * 2.3999632f;
            int x = (int)MathF.Floor(8 + (MathF.Cos(angle) * radius));
            int y = (int)MathF.Floor(cy + (MathF.Sin(angle) * radius));
            c.Px(x, y, x + y < 8 + cy ? seed.Light : seed.Dark);
        }

        c.Px(7, (int)cy, seed.Dark).Px(8, (int)cy - 1, seed.Mid);
    }

    // One ring of pointed petals drawn pixel by pixel in polar form: each petal is widest at the middle of its slot and narrows to a tip, lit from the top left.
    private static void SunRing(Canvas c, float cx, float cy, float outer, float inner, int count, float phase, float point, Ramp petal, bool shaded)
    {
        for (int y = (int)(cy - outer) - 1; y <= (int)(cy + outer) + 1; y++)
        {
            for (int x = (int)(cx - outer) - 1; x <= (int)(cx + outer) + 1; x++)
            {
                float dx = x + 0.5f - cx;
                float dy = y + 0.5f - cy;
                float r = MathF.Sqrt((dx * dx) + (dy * dy));
                float slot = (MathF.Atan2(dy, dx) / (MathF.PI * 2) * count) + phase;
                float edge = MathF.Abs((((slot % 1) + 1) % 1) - 0.5f) * 2;
                if (r > outer - (point * edge) || r < inner)
                {
                    continue;
                }

                float lit = r < 0.01f ? 0 : (-dx - dy) / (r * 1.414f);
                Rgba color = edge > 0.82f && r > 4.2f ? petal.Dark : lit > 0.1f ? petal.Light : lit < -0.6f ? petal.Dark : petal.Mid;
                if (shaded)
                {
                    color = color == petal.Light ? petal.Mid : petal.Dark;
                }
                else if (edge < 0.16f && r > 4.6f && lit > -0.3f)
                {
                    color = petal.Light.Mix("ffffff", 0.25f);
                }

                c.Px(x, y, color);
            }
        }
    }

    // A broad leaf along a quadratic curve that arches out and droops: widest a third of the way along, lit on its upper edge, shaded below, with a pale midrib.
    private static void SunLeaf(Canvas c, float x0, float y0, float cx, float cy, float x1, float y1, float width, Ramp leaf)
        => Part(c, l =>
        {
            int steps = (int)(MathF.Abs(x1 - x0) * 3) + 1;
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                float u = 1 - t;
                float x = (u * u * x0) + (2 * u * t * cx) + (t * t * x1);
                float y = (u * u * y0) + (2 * u * t * cy) + (t * t * y1);
                float half = width * MathF.Sin(MathF.PI * MathF.Pow(t, 0.65f));
                int top = (int)MathF.Round(y - half);
                int bottom = (int)MathF.Round(y + half);
                int mid = (int)MathF.Round(y);
                for (int row = top; row <= bottom; row++)
                {
                    Rgba color = row == top ? leaf.Light : row == mid && t > 0.08f && t < 0.75f ? leaf.Light.Mix(leaf.Mid, 0.4f) : row >= bottom - (half > 2 ? 1 : 0) && bottom > top ? leaf.Dark : leaf.Mid;
                    l.Px((int)MathF.Round(x), row, color);
                }
            }
        }, 0.55f);

    private static void Tomato(Canvas c, bool ripe)
    {
        Ramp leaf = new("2c6430", "4c9c38", "94d450");
        Ramp stake = Wood;
        c.Rect(8, 3, 1, 27, stake.Mid).Rect(7, 3, 1, 27, stake.Light);
        foreach ((float x, float y, float rx, float ry) in new[] { (5f, 25f, 4f, 3f), (11.5f, 22f, 3.6f, 3f), (5.5f, 17f, 4.2f, 3f), (11f, 13f, 4f, 3f), (6f, 9f, 3.8f, 2.8f), (9f, 5f, 3.4f, 2.6f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, leaf), 0.55f);
            c.Px((int)(x - 1), (int)(y - 1), leaf.Light.Mix("ffffff", 0.25f)).Px((int)(x + 1), (int)(y + 1), leaf.Dark).Px((int)(x + 2), (int)y, leaf.Light);
        }

        Ramp fruit = new("a01c34", "e43c34", "ff8068");
        foreach ((int x, int y) in new[] { (3, 26), (12, 23), (3, 18), (12, 15), (4, 10) })
        {
            if (ripe)
            {
                Part(c, l => l.Ball(x, y, 2.6f, 2.5f, fruit).Px(x - 1, y - 3, "4c9c38").Px(x, y - 3, "6cc048").Px(x + 1, y - 3, "4c9c38").Px(x, y - 2, "4c9c38"), 0.55f);
                c.Px(x - 1, y - 1, "ffd8c8");
            }
            else
            {
                Part(c, l => l.Ball(x, y, 1.6f, 1.6f, new Ramp("5c8c28", "8cc040", "c4ec78")), 0.5f);
                c.Px(x + 2, y - 2, "ffe248").Px(x + 3, y - 2, "ffe248").Px(x + 2, y - 3, "fff4a0");
            }
        }
    }

    private static void Hops(Canvas c, bool ripe)
    {
        Ramp bine = new("2c6430", "4c9c38", "94d450");
        int top = ripe ? 1 : 5;
        c.Rect(7, top, 2, 29 - top, Wood.Mid).Rect(7, top, 1, 29 - top, Wood.Light).Rect(8, top + 2, 1, 26 - top, Wood.Dark);
        for (int y = 28; y > top + 3; y -= 4)
        {
            c.Line(6, y + 1, 9, y - 2, bine.Dark).Line(6, y, 9, y - 3, bine.Mid);
        }

        int level = 0;
        for (int y = 26; y > top + 5; y -= 6)
        {
            int side = level++ % 2 == 0 ? -1 : 1;
            int x = 8 + (side * 4);
            c.Line(8, y + 1, x, y - 1, bine.Dark);
            Part(c, l => l.Poly(bine.Mid, (x - 3, y), (x - 1, y - 3), (x, y - 1), (x + 1, y - 3), (x + 3, y), (x + 1, y + 2), (x - 1, y + 2)).Px(x, y - 1, bine.Light).Px(x - 2, y - 1, bine.Light).Px(x + 1, y + 1, bine.Dark).Line(x, y, x, y + 2, bine.Dark), 0.55f);
        }

        Part(c, l => l.Ball(8, top + 1, 2.8f, 2.4f, bine).Px(7, top, bine.Light), 0.55f);
        if (ripe)
        {
            Ramp cone = new("6c9c20", "b0dc40", "f0ffa0");
            foreach ((int x, int y) in new[] { (2, 11), (12, 14), (3, 19), (11, 22), (3, 26), (12, 7) })
            {
                Part(c, l => l.Stamp(x, y, With(('1', cone.Light), ('2', cone.Mid), ('3', cone.Dark)), ".11.", "1221", "1223", "1223", ".23.", "..3."), 0.5f);
            }
        }
        else
        {
            foreach ((int x, int y) in new[] { (3, 12), (12, 15), (3, 20) })
            {
                c.Px(x, y, "d8f888").Px(x + 1, y, "a8d848").Px(x, y + 1, "a8d848");
            }
        }
    }

    private static void Grape(Canvas c, bool ripe)
    {
        Ramp leaf = new("2c6030", "488c34", "88c84c");
        Ramp skin = ripe ? new("40206c", "7a3cb8", "bc88f0") : new("5c8c28", "90c444", "c8ec78");
        c.Rect(1, 8, 2, 22, Wood.Mid).Rect(1, 8, 1, 22, Wood.Light).Rect(13, 8, 2, 22, Wood.Mid).Rect(13, 8, 1, 22, Wood.Light);
        c.Rect(1, 7, 14, 2, Wood.Mid).Rect(1, 7, 14, 1, Wood.Light).Rect(3, 17, 10, 1, Wood.Dark);
        c.Rect(7, 12, 2, 17, "7c5438").Rect(7, 12, 1, 17, "a8784c");
        foreach ((float x, float y, float rx, float ry) in new[] { (4f, 7f, 3.4f, 3f), (8f, 4.5f, 3.8f, 3.2f), (12f, 7f, 3.4f, 3f), (6f, 11.5f, 3.6f, 2.8f), (11f, 12f, 3.4f, 2.8f), (4f, 14f, 2.6f, 2.2f), (8f, 8.5f, 3.2f, 2.6f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, leaf), 0.55f);
            c.Px((int)(x - 1), (int)(y - 1), leaf.Light.Mix("ffffff", 0.25f)).Px((int)x, (int)(y + 1), leaf.Dark);
        }

        foreach ((int x, int y) in new[] { (4, 13), (11, 15), (6, 20), (12, 22) })
        {
            Part(c, l =>
            {
                l.Ball(x - 1.4f, y, 1.7f, 1.7f, skin).Ball(x + 1.4f, y, 1.7f, 1.7f, skin).Ball(x, y + 2, 1.7f, 1.7f, skin).Ball(x - 0.8f, y + 3.6f, 1.4f, 1.4f, skin).Ball(x + 0.8f, y + 3.8f, 1.2f, 1.2f, skin);
                l.Px(x, y - 2, "6c8c30");
            }, 0.55f);
            c.Px(x - 2, y - 1, skin.Light.Mix("ffffff", 0.4f)).Px(x, y + 1, skin.Light);
        }
    }

    private static void Coffee(Canvas c, bool ripe)
    {
        Ramp glossy = new("163c2c", "246c40", "5cb05c");
        c.Rect(7, 18, 2, 11, "6c4830").Rect(7, 18, 1, 11, "9c7048");
        foreach ((float x, float y, float rx, float ry) in new[] { (4f, 25f, 3.6f, 2.6f), (12f, 25f, 3.6f, 2.6f), (4.5f, 19f, 4f, 3f), (11.5f, 19f, 4f, 3f), (5f, 13f, 4.2f, 3f), (11f, 13f, 4.2f, 3f), (8f, 8f, 4.6f, 3.6f), (8f, 3.5f, 3f, 2.4f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, glossy), 0.55f);
            c.Line((int)(x - rx + 1), (int)(y - 1), (int)(x + 1), (int)(y - ry + 1), glossy.Light).Px((int)x, (int)y, glossy.Dark);
        }

        foreach ((int x, int y) in new[] { (2, 22), (13, 21), (3, 16), (12, 16), (7, 11), (10, 9), (5, 8), (8, 5), (6, 26), (11, 27) })
        {
            if (ripe)
            {
                Part(c, l => l.Rect(x, y, 2, 2, "d02c34").Px(x + 1, y + 1, "88182c"), 0.5f);
                c.Px(x, y, "ff8a78");
            }
            else
            {
                c.Px(x, y, "f8f4e8").Px(x + 1, y, "d8d0c0").Px(x, y + 1, y % 2 == 0 ? "a8d060" : "fffbd0");
            }
        }
    }

    private static void Cucumber(Canvas c, bool ripe)
    {
        Ramp leaf = new("2c6430", "4c9c38", "94d450");
        Ramp skin = new("2c6c2c", "4aa038", "a0dc58");
        c.Rect(1, 6, 2, 24, Wood.Mid).Rect(1, 6, 1, 24, Wood.Light).Rect(13, 6, 2, 24, Wood.Mid).Rect(13, 6, 1, 24, Wood.Light);
        c.Rect(1, 5, 14, 2, Wood.Mid).Rect(1, 5, 14, 1, Wood.Light).Rect(2, 17, 12, 1, Wood.Dark);
        c.Line(8, 29, 6, 20, leaf.Dark).Line(6, 20, 9, 12, leaf.Mid).Line(9, 12, 7, 5, leaf.Dark);
        foreach ((float x, float y, float rx, float ry) in new[] { (5f, 26f, 3.2f, 2.4f), (11f, 24f, 3.2f, 2.4f), (4.5f, 19f, 3f, 2.4f), (11f, 16f, 3.4f, 2.6f), (5f, 11f, 3.4f, 2.6f), (10.5f, 8f, 3.4f, 2.6f), (6f, 5f, 3f, 2.2f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, leaf), 0.55f);
            c.Px((int)(x - 1), (int)(y - 1), leaf.Light.Mix("ffffff", 0.25f)).Px((int)(x + 1), (int)(y + 1), leaf.Dark);
        }

        foreach ((int x, int y) in new[] { (3, 20), (11, 19), (4, 12), (9, 22) })
        {
            if (ripe)
            {
                Part(c, l => l.Ball(x + 1, y + 3, 1.9f, 3.6f, skin), 0.5f);
                c.Px(x + 1, y + 1, "d8f488").Px(x + 1, y + 3, skin.Dark).Px(x + 1, y + 5, skin.Dark);
            }
            else
            {
                c.Px(x, y, "ffe248").Px(x + 1, y, "ffe248").Px(x, y + 1, "fff4a0").Px(x + 1, y + 1, "e8a824");
                c.Px(x + 1, y + 2, "6cac38");
            }
        }
    }
}

static partial class Art
{
    private static readonly (string Owner, string Color)[] Owners =
    [
        ("player", "d86438"), ("rowan", "8c5a38"), ("marigold", "e8b030"), ("bram", "62606e"), ("sable", "3e6e44"),
        ("finn", "3c78b4"), ("elowen", "5ca894"), ("juniper", "c0405c"), ("cassius", "5c4c9c"),
        ("hazel", "8a8a38"), ("tamsin", "944a8c"),
        ("wren", "a8483c"), ("orrin", "54787c"), ("samira", "227478"), ("ione", "3c3c88"), ("lark", "b83c7c"), ("odile", "749c2c"), ("teasel", "c0743c"), ("halvard", "3c6ca0"), ("yarrow", "3c8c84"),
    ];

    // Houses whose full roof would cover much of a neighbour behind them or of the crops above.
    private static readonly string[] LowHouses = ["juniper", "cassius", "hazel", "samira", "lark", "odile", "teasel"];

    private readonly record struct HouseFrame(int Door, int DoorTop, int Emblem, int WindowBottom, int LeftWindow, int RightWindow);

    private static void Roof(Canvas target, Ramp r, params (int X, int Y)[] points) => Shingles(target, r, true, points);

    // Overlapping rows of shingles clipped to the roof polygon, each row lit on its top edge and shadowed along its foot,
    // every shingle a hair lighter or darker than its neighbours. The eave drops a soft shadow onto whatever lies below.
    private static void Shingles(Canvas target, Ramp r, bool shade, params (int X, int Y)[] points)
    {
        int minY = points.Min(p => p.Y);
        int maxY = points.Max(p => p.Y);
        int[] feet = new int[target.W];
        Ramp tone = new(r.Dark.Mix("3b2149", 0.1f), r.Mid.Mix(r.Dark, 0.14f), r.Light.Mix(r.Mid, 0.12f));
        Part(target, l =>
        {
            l.Poly(tone.Mid, points);
            for (int y = minY; y <= maxY; y++)
            {
                int row = (y - minY) / 4;
                int line = (y - minY) % 4;
                for (int x = 0; x < l.W; x++)
                {
                    if (!l.Solid(x, y))
                    {
                        continue;
                    }

                    int shifted = x + (row % 2 * 3);
                    int variety = (((shifted / 6) * 7) + (row * 13)) % 5;
                    Rgba body = variety == 0 ? tone.Mid.Mix(tone.Light, 0.22f) : variety == 1 ? tone.Mid.Mix(tone.Dark, 0.2f) : tone.Mid;
                    if (line == 3)
                    {
                        l.Px(x, y, tone.Dark);
                    }
                    else if (shifted % 6 == 0)
                    {
                        l.Px(x, y, body.Mix(tone.Dark, 0.65f));
                    }
                    else if (line == 0)
                    {
                        l.Px(x, y, body.Mix(tone.Light, x < l.W / 2 ? 0.7f : 0.5f));
                    }
                    else if (line == 2)
                    {
                        l.Px(x, y, body.Mix(tone.Dark, 0.18f));
                    }
                    else
                    {
                        l.Px(x, y, body);
                    }
                }
            }

            for (int x = 0; x < l.W; x++)
            {
                for (int y = maxY; y >= minY; y--)
                {
                    if (l.Solid(x, y))
                    {
                        feet[x] = y;
                        l.Px(x, y, tone.Dark.Mix("2b1a2c", 0.2f));
                        l.Px(x, y - 1, tone.Light);
                        break;
                    }
                }

                for (int y = minY; y <= maxY; y++)
                {
                    if (l.Solid(x, y))
                    {
                        l.Px(x, y, tone.Light);
                        l.Px(x, y + 1, tone.Light.Mix(tone.Mid, 0.45f));
                        break;
                    }
                }
            }
        });
        if (!shade)
        {
            return;
        }

        for (int x = 0; x < target.W; x++)
        {
            if (feet[x] > 0 && target.Solid(x, feet[x] + 2))
            {
                target.Px(x, feet[x] + 2, Rgba.Hex("2b1a2c", 100));
                target.Px(x, feet[x] + 3, Rgba.Hex("2b1a2c", 55));
            }
        }
    }

    // A soft contact shadow baked into the empty pixels around the foot of a sprite, so it never changes the sprite's size.
    private static Canvas Grounded(Canvas c, int reach = 3, int depth = 3, int strength = 80)
    {
        int bottom = -1;
        for (int y = c.H - 1; y >= 0 && bottom < 0; y--)
        {
            for (int x = 0; x < c.W; x++)
            {
                if (c.Solid(x, y))
                {
                    bottom = y;
                    break;
                }
            }
        }

        if (bottom < 0)
        {
            return c;
        }

        int left = c.W;
        int right = -1;
        for (int y = Math.Max(0, bottom - 3); y <= bottom; y++)
        {
            for (int x = 0; x < c.W; x++)
            {
                if (c.Solid(x, y))
                {
                    left = Math.Min(left, x);
                    right = Math.Max(right, x);
                }
            }
        }

        float cx = (left + right + 1) / 2f;
        float rx = ((right - left + 1) / 2f) + reach;
        float cy = bottom - 0.5f;
        for (int y = (int)cy - depth; y <= (int)cy + depth + 1; y++)
        {
            for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / depth;
                float d = (dx * dx) + (dy * dy);
                if (d <= 1f && c.Get(x, y).A == 0 && x >= 0 && x < c.W && y >= 0 && y < c.H)
                {
                    c.Px(x, y, Rgba.Hex("180c20", (int)(strength * (1f - (d * 0.6f)))));
                }
            }
        }

        return c;
    }

    private static void SidedWall(Canvas target, int x, int y, int w, int h, Ramp r)
    {
        Part(target, l =>
        {
            l.Rect(x, y, w, h, r.Mid);
            for (int row = y + 4; row < y + h; row += 5)
            {
                l.Rect(x, row, w, 1, r.Dark);
                l.Rect(x, row + 1, w, 1, r.Light);
            }

            l.Rect(x, y, w, 3, r.Dark);
            l.Rect(x, y, 3, h, PaleWood.Mid).Rect(x, y, 1, h, PaleWood.Light);
            l.Rect(x + w - 3, y, 3, h, PaleWood.Dark);
        });
    }

    private static void Window(Canvas c, int x, int y, int w, int h, bool shutters, Ramp trim)
    {
        Ramp frame = new("a88c68", "e8d8b0", "fffae0");
        if (shutters)
        {
            foreach (int sx in new[] { x - 4, x + w + 1 })
            {
                Part(c, l =>
                {
                    l.Box(sx, y - 1, 3, h + 2, trim);
                    for (int sy = y + 1; sy < y + h; sy += 2)
                    {
                        l.Rect(sx + 1, sy, 1, 1, trim.Dark);
                    }
                });
            }
        }

        Part(c, l =>
        {
            l.Box(x - 1, y - 1, w + 2, h + 2, frame);
            l.Rect(x, y, w, h, "5c94c4");
            l.Rect(x, y, w, (h + 1) / 2, "86bce0");
            l.Rect(x, y, w, 1, "3c648c");
            l.Rect(x, y + h - 1, w, 1, "4c80b0");
            l.Line(x + 1, y + h - 2, x + w - 2, y + 1, "d4eefc");
            l.Line(x + 1, y + h - 3, x + w - 3, y + 1, "b4dcf4");
            l.Rect(x + (w / 2), y, 1, h, frame.Mid).Rect(x, y + (h / 2), w, 1, frame.Mid);
            l.Rect(x - 2, y + h + 1, w + 4, 1, frame.Light).Rect(x - 2, y + h + 2, w + 4, 1, frame.Dark);
            int drape = Math.Max(2, (h * 3 / 5) - 1);
            l.Rect(x, y + 1, 2, drape, trim.Light).Rect(x + w - 2, y + 1, 2, drape, trim.Light);
            l.Rect(x, y + 1, 1, drape, trim.Mid).Rect(x + w - 1, y + 1, 1, drape, trim.Mid).Px(x + 1, y + drape, trim.Dark).Px(x + w - 2, y + drape, trim.Dark);
        });
        c.Rect(x - 1, y + h + 3, w + 2, 1, Rgba.Hex("2b1a2c", 70));
        if (shutters)
        {
            Part(c, l =>
            {
                l.Box(x - 2, y + h + 3, w + 4, 3, new Ramp("5c3428", "8c5a38", "b07c4c"));
                for (int fx = x - 1; fx < x + w + 2; fx += 2)
                {
                    l.Rect(fx, y + h + 1, 1, 2, ((fx * 5) + y) % 3 == 0 ? "ee6a80" : ((fx * 5) + y) % 3 == 1 ? "fcd030" : "f6f0de");
                    l.Px(fx + 1, y + h + 2, "4c9c3e");
                }
            });
        }
    }

    private static void Door(Canvas c, int center, int bottom, int w, int h, Ramp r, bool twin = false)
    {
        int x = center - (w / 2);
        int y = bottom - h;
        Part(c, l =>
        {
            l.Rect(x - 1, y + 2, w + 2, h - 2, PaleWood.Mid).Rect(x + 1, y, w - 2, 3, PaleWood.Mid).Rect(x + 2, y - 1, w - 4, 1, PaleWood.Light);
            l.Rect(x + 1, y + 3, w - 2, h - 3, r.Mid).Rect(x + 3, y + 2, w - 6, 1, r.Mid);
            for (int px = x + 4; px < x + w - 2; px += 3)
            {
                l.Rect(px, y + 3, 1, h - 3, r.Dark);
            }

            l.Rect(x + 1, y + 3, 1, h - 3, r.Light);
            l.Rect(x + 1, y + 6, w - 2, 1, Iron.Mid).Rect(x + 1, bottom - 4, w - 2, 1, Iron.Mid);
            if (twin)
            {
                l.Rect(center, y + 2, 1, h - 2, "3a2434");
                l.Px(center - 2, bottom - (h / 2), Gold.Light).Px(center + 1, bottom - (h / 2), Gold.Light);
            }
            else
            {
                l.Rect(x + w - 4, bottom - (h / 2), 2, 2, Gold.Mid).Px(x + w - 4, bottom - (h / 2), Gold.Light);
            }
        });
        Part(c, l => l.Rect(x - 3, bottom, w + 6, 2, Stone.Mid).Rect(x - 3, bottom, w + 6, 1, Stone.Light));
    }

    private static void Chimney(Canvas c, int x, int y, int w, int h, Ramp r)
    {
        Part(c, l =>
        {
            Bricks(l, x, y, w, h, r);
            l.Box(x - 1, y - 2, w + 2, 3, Stone);
        });
    }

    // The rise stretches everything below the pole's foot, so that the pitched tents stand taller than a farmer while the icon keeps the small one.
    private static Canvas Tent(string color, int rise = 0)
    {
        Canvas c = New(48, 40 + rise);
        Ramp cloth = Ramp.Of(color);
        int Y(int y) => 5 + ((y - 5) * (33 + rise) / 33);
        c.Line(9, Y(20), 1, Y(36), "c8ac7c").Line(38, Y(20), 46, Y(36), "c8ac7c");
        c.Rect(1, Y(35), 2, 4, Wood.Dark).Rect(45, Y(35), 2, 4, Wood.Dark);
        Part(c, l =>
        {
            l.Poly(cloth.Mid, (22, 5), (26, 5), (44, Y(38)), (4, Y(38)));
            l.Poly(cloth.Light, (22, 5), (24, 5), (12, Y(38)), (4, Y(38)));
            l.Poly(cloth.Dark, (25, 5), (26, 5), (44, Y(38)), (35, Y(38)));
            l.Line(23, 6, 12, Y(36), cloth.Mid);
            l.Line(8, Y(33), 40, Y(33), cloth.Dark);
            l.Line(9, Y(34), 39, Y(34), cloth.Light);
            l.Rect(30, Y(24), 5, 4, cloth.Light).Rect(30, Y(24), 5, 1, cloth.Dark).Px(31, Y(24) + 2, cloth.Dark).Px(33, Y(24) + 2, cloth.Dark);
        });
        Part(c, l =>
        {
            l.Poly("341e30", (24, Y(14)), (32, Y(38)), (16, Y(38)));
            l.Poly("b87c44", (21, Y(38) - 3), (27, Y(38) - 3), (30, Y(38)), (18, Y(38)));
        });
        Part(c, l => l.Poly(cloth.Light, (24, Y(14)), (19, Y(24)), (18, Y(30)), (12, Y(38)), (16, Y(38))), 0.6f);
        Part(c, l => l.Poly(cloth.Mid, (24, Y(14)), (29, Y(24)), (30, Y(30)), (36, Y(38)), (32, Y(38))), 0.6f);
        c.Rect(17, Y(29), 3, 1, "f4e8c0").Rect(29, Y(29), 3, 1, "f4e8c0");
        Part(c, l => l.Rect(23, 1, 2, 6, Wood.Mid).Poly("f4d060", (25, 1), (31, 3), (25, 5)));
        return c;
    }

    private static Canvas House(string owner, Ramp roof, int tier)
    {
        Ramp wall = tier switch
        {
            1 => new Ramp("8c5a3c", "bc8450", "dcac6c"),
            2 => new Ramp("b49478", "e8d0a8", "faecc8"),
            _ => new Ramp("b8a090", "f0dcc0", "fff4dc"),
        };
        Ramp doorWood = new("5c3028", "8c4c34", "b07048");

        // The rancher builds in weathered boards, the tinker in slate blue.
        if (owner == "hazel" && tier > 1)
        {
            wall = new Ramp("7c4438", "a86444", "c8885c");
        }
        else if (owner == "tamsin")
        {
            wall = tier == 1 ? new Ramp("4c5468", "6c7c8c", "98a8ac") : new Ramp("808ca0", "b4c4c8", "dce8e4");
        }
        else if (owner == "orrin")
        {
            wall = tier == 1 ? new Ramp("5c5060", "847880", "aca0a0") : new Ramp("847884", "b0a6a4", "d4ccc0");
        }
        else if (owner == "samira")
        {
            wall = tier == 1 ? new Ramp("94603c", "c48c58", "e4b478") : new Ramp("b88c68", "e4bc8c", "f8dcac");
        }
        else if (owner == "lark")
        {
            wall = tier == 1 ? new Ramp("3c6c6c", "589494", "80bcb4") : new Ramp("6ca4a4", "a0d0c8", "d0ece0");
        }
        else if (owner == "ione")
        {
            wall = tier == 1 ? new Ramp("48466c", "686890", "9090b4") : new Ramp("8484a8", "b4b4d0", "dcdcec");
        }
        else if (owner == "odile")
        {
            wall = tier == 1 ? new Ramp("6c4c54", "94707c", "bc9ca4") : new Ramp("ac8494", "d8b4c0", "f4dce0");
        }
        else if (owner == "teasel")
        {
            wall = tier == 1 ? new Ramp("5c4c6c", "7c6c90", "a498b4") : new Ramp("a498b8", "d0c4dc", "f0e8f4");
        }
        else if (owner == "halvard")
        {
            wall = tier == 1 ? new Ramp("7c8088", "a4aab0", "ccd2d4") : new Ramp("a4aab4", "d0d6d8", "f0f4f4");
        }

        Canvas c;
        Ramp brick = new("7c3c3c", "ac584c", "d07c68");
        if (tier == 1)
        {
            c = New(72, 88);
            Chimney(c, 54, 6, 8, 30, brick);
            SidedWall(c, 6, 46, 60, 41, wall);
            Part(c, l => Bricks(l, 6, 80, 60, 7, Stone));
            Roof(c, roof, (1, 52), (12, 12), (60, 12), (71, 52));
            Ridge(c, 11, 10, 50, roof);
            Roof(c, roof, (24, 58), (44, 26), (64, 58));
            Part(c, l => l.Poly(wall.Mid, (29, 56), (44, 33), (59, 56)).Rect(30, 55, 29, 5, wall.Mid).Rect(33, 50, 22, 1, wall.Dark));
            RoundWindow(c, 44, 43, 5);
            Door(c, 44, 85, 16, 26, doorWood);
            Window(c, 14, 61, 12, 12, true, roof);
            Window(c, 57, 61, 6, 12, false, roof);
        }
        else if (tier == 2)
        {
            c = New(88, 104);
            Chimney(c, 66, 8, 9, 30, brick);
            Part(c, l => l.Box(7, 56, 74, 46, wall));
            Boards(c, owner, 8, 64, 72, 28, wall);
            Part(c, l => Bricks(l, 7, 92, 74, 10, Stone));
            Part(c, l =>
            {
                foreach (int x in new[] { 7, 29, 56, 78 })
                {
                    l.Box(x, 56, 3, 36, Wood);
                }

                l.Box(7, 89, 74, 3, Wood);
                l.Rect(7, 62, 74, 4, wall.Dark);
            });
            Roof(c, roof, (1, 62), (15, 14), (73, 14), (87, 62));
            Ridge(c, 14, 12, 60, roof);
            Roof(c, roof, (19, 64), (44, 24), (69, 64));
            Part(c, l => l.Poly(wall.Mid, (26, 62), (44, 33), (62, 62)).Rect(27, 61, 35, 5, wall.Mid).Rect(33, 56, 22, 1, wall.Dark));
            RoundWindow(c, 44, 46, 6);
            Roof(c, roof, (28, 74), (33, 66), (55, 66), (60, 74));
            Door(c, 44, 101, 16, 27, doorWood);
            Window(c, 14, 74, 10, 12, true, roof);
            Window(c, 64, 74, 10, 12, true, roof);
        }
        else
        {
            c = New(100, LowHouses.Contains(owner) ? 98 : owner == "player" ? 112 : 120);
            int h = c.H;
            int apex = Math.Max(2, h - 108);
            Part(c, l => l.Box(8, h - 72, 84, 70, wall));
            Boards(c, owner, 9, h - 66, 82, 54, wall);
            Part(c, l => Bricks(l, 8, h - 12, 84, 10, Stone));
            Part(c, l =>
            {
                foreach (int x in new[] { 8, 38, 75, 89 })
                {
                    l.Box(x, h - 72, 3, 60, Wood);
                }

                l.Rect(8, h - 66, 84, 4, wall.Dark);
            });
            Roof(c, roof, (4, h - 66), (16, 8), (84, 8), (96, h - 66));
            Ridge(c, 15, 6, 70, roof);
            Chimney(c, 15, 4, 9, 12, brick);
            Chimney(c, 78, 4, 9, 12, brick);
            Roof(c, roof, (29, h - 60), (58, apex), (87, h - 60));
            Part(c, l => l.Poly(wall.Mid, (36, h - 61), (58, apex + 9), (80, h - 61)).Rect(36, h - 62, 45, 10, wall.Mid));
            Window(c, 54, h - 74, 8, 12, false, roof);
            Window(c, 14, h - 62, 10, 12, true, roof);
            Window(c, 78, h - 62, 9, 12, true, roof);
            Part(c, l =>
            {
                l.Box(41, h - 55, 34, 3, PaleWood);
                for (int x = 43; x < 74; x += 4)
                {
                    l.Rect(x, h - 60, 1, 5, PaleWood.Mid);
                }

                l.Rect(42, h - 61, 32, 2, PaleWood.Light);
            });
            Roof(c, roof, (4, h - 36), (10, h - 46), (90, h - 46), (96, h - 36));
            Door(c, 58, h - 3, 20, 28, doorWood, true);
            Window(c, 22, h - 29, 11, 13, true, roof);
            Window(c, 79, h - 29, 8, 13, true, roof);
        }

        if (tier == 2)
        {
            Lantern(c, 32, 78);
            Lantern(c, 56, 78);
        }
        else if (tier == 3)
        {
            Lantern(c, 43, c.H - 28);
            Lantern(c, 73, c.H - 28);
        }

        Detail(c, owner, tier, roof);
        return Grounded(c);
    }

    // A capped ridge along the top of a broad roof.
    private static void Ridge(Canvas c, int x, int y, int w, Ramp roof)
        => Part(c, l => l.Rect(x, y, w, 3, roof.Dark).Rect(x, y, w, 1, roof.Light));

    private static void RoundWindow(Canvas c, int x, int y, int radius)
        => Part(c, l => l.Ellipse(x, y, radius, radius, Wood.Mid).Ellipse(x, y, radius - 1.5f, radius - 1.5f, "fce48c").Line(x, y - radius + 2, x, y + radius - 2, Wood.Dark).Line(x - radius + 2, y, x + radius - 2, y, Wood.Dark));

    // Where the things on a house picture sit, from the foot up so that a lower roof moves only what is above the walls. The door stands under the door cell, which on an even width of footprint lies half a tile right of the middle.
    private static HouseFrame FrameOf(Canvas c, int tier)
        => tier switch
        {
            1 => new(44, c.H - 29, 43, c.H - 16, 20, 60),
            2 => new(44, c.H - 30, 46, c.H - 19, 19, 69),
            _ => new(58, c.H - 31, c.H - 83, c.H - 16, 27, 83),
        };

    private static void Detail(Canvas c, string owner, int tier, Ramp roof)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int windowBottom = frame.WindowBottom;
        int leftWindow = frame.LeftWindow;
        int rightWindow = frame.RightWindow;
        int doorTop = frame.DoorTop;
        switch (owner)
        {
            case "player":
                Part(c, l => l.Rect(center - 8, bottom - 2, 16, 2, "b85c40").Rect(center - 6, bottom - 2, 12, 1, "e8a860"));
                Part(c, l => l.Rect(8, bottom - 7, 8, 6, "c4663c").Rect(7, bottom - 8, 10, 2, "de8450"));
                Part(c, l => l.Ball(10, bottom - 11, 3, 2.2f, "58a840").Ball(14, bottom - 12, 3, 2.2f, "78c048"));
                break;
            case "rowan":
                foreach ((int x, int y) in new[] { (4, 0), (10, 0), (16, 0), (7, 1), (13, 1), (10, 2) })
                {
                    Part(c, l => l.Ellipse(x + 1, bottom - 4 - (y * 5), 3.5f, 3.2f, Bark.Mid).Ellipse(x + 1, bottom - 4 - (y * 5), 2.3f, 2.1f, "e0b474").Ellipse(x + 1, bottom - 4 - (y * 5), 0.9f, 0.9f, "a8743c"));
                }

                Part(c, l => l.Line(w - 14, bottom - 2, w - 8, bottom - 14, Wood.Light).Line(w - 13, bottom - 2, w - 7, bottom - 14, Wood.Mid).Rect(w - 10, bottom - 17, 7, 4, Iron.Light));
                break;
            case "marigold":
                foreach (int x in new[] { leftWindow, rightWindow })
                {
                    Part(c, l => l.Box(x - 7, windowBottom + 1, 14, 4, new Ramp("7c4430", "b06840", "d08c58")));
                    foreach (int dx in new[] { -5, -1, 3 })
                    {
                        c.Rect(x + dx, windowBottom, 2, 1, "4c9c3e");
                        c.Stamp(x + dx - 1, windowBottom - 2, With(('1', dx == -1 ? "ee6a80" : "fcd030"), ('2', "a85c20")), ".11.", "1221", ".11.");
                    }
                }

                Part(c, l => l.Line(6, bottom - 1, 6, bottom - 14, "4c9c3e").Line(11, bottom - 1, 11, bottom - 10, "4c9c3e").Rect(7, bottom - 7, 3, 2, "8ccc50").Rect(3, bottom - 5, 3, 2, "8ccc50"));
                foreach ((int x, int y) in new[] { (6, 15), (11, 11) })
                {
                    Part(c, l => l.Ellipse(x + 0.5f, bottom - y + 0.5f, 3.5f, 3.5f, "fcd030").Rect(x - 1, bottom - y - 1, 3, 3, "7c4420").Px(x - 1, bottom - y - 1, "a8682c"));
                }

                break;
            case "bram":
                int stack = tier switch { 1 => 12, 2 => 16, _ => 31 };
                Chimney(c, stack, tier == 3 ? 6 : 8, 9, 24, Stone);
                foreach ((int x, int y, int r) in new[] { (5, 3, 2), (9, 1, 2) })
                {
                    int sx = stack + x - 2;
                    c.Ellipse(sx, y + 1, r + 1, r, Rgba.Hex("d8d4dc", 200));
                }

                Part(c, l =>
                {
                    int ax = w - 18;
                    int ay = bottom - 10;
                    l.Rect(ax + 2, ay, 12, 3, Iron.Light).Rect(ax, ay, 3, 2, Iron.Mid).Rect(ax + 5, ay + 3, 6, 3, Iron.Mid).Rect(ax + 3, ay + 6, 10, 2, Iron.Dark);
                    l.Box(ax + 4, ay + 8, 8, 3, Wood);
                });
                break;
            case "sable":
                Part(c, l =>
                {
                    int y = doorTop - 7;
                    Rgba bone = "ecdcb8";
                    l.Rect(center - 2, y + 2, 4, 4, "a87c50");
                    foreach (int s in new[] { -1, 1 })
                    {
                        int x = center + (s < 0 ? -2 : 1);
                        l.Line(x, y + 3, x + (s * 4), y + 1, bone).Line(x + (s * 4), y + 1, x + (s * 7), y - 3, bone);
                        l.Line(x + (s * 4), y + 1, x + (s * 3), y - 3, bone).Line(x + (s * 6), y - 1, x + (s * 10), y - 1, bone);
                    }
                });
                Part(c, l => l.Line(7, bottom - 1, 11, bottom - 18, Wood.Light).Line(15, bottom - 1, 11, bottom - 18, Wood.Mid).Line(8, bottom - 6, 14, bottom - 6, Wood.Dark));
                Part(c, l => l.Poly("a8805c", (9, bottom - 13), (13, bottom - 13), (15, bottom - 7), (7, bottom - 7)));
                break;
            case "finn":
                int top = doorTop - 18;
                for (int j = 0; j < 14; j++)
                {
                    for (int i = 0; i < 14 - (j / 3); i++)
                    {
                        if ((i + j) % 4 == 0 || (i - j + 40) % 4 == 0)
                        {
                            c.Px(w - 17 + i + (j / 5), top + j, "d8c8a0");
                        }
                    }
                }

                c.Rect(w - 18, top - 1, 16, 1, Wood.Dark);
                c.Ball(w - 14, top + 8, 2, 2, "e0503c").Ball(w - 7, top + 4, 2, 2, "f0b030");
                Part(c, l =>
                {
                    int y = doorTop - 7;
                    l.Box(center - 8, y, 16, 8, PaleWood);
                    l.Ellipse(center - 1, y + 4, 5, 2.5f, "4888c0").Poly("4888c0", (center + 3, y + 4), (center + 7, y + 1), (center + 7, y + 7));
                    l.Px(center - 4, y + 3, "ffffff");
                });
                Part(c, l => l.Line(9, bottom - 2, 4, bottom - 26, Wood.Light).Rect(8, bottom - 6, 3, 3, Iron.Light));
                break;
            case "elowen":
                int eave = c.H - (tier == 2 ? 42 : 36);
                int[] hooks = tier switch { 1 => [8, 14, 60, 66], 2 => [8, 18, 70, 80], _ => [10, 36, 80, 90] };
                for (int i = 0; i < hooks.Length; i++)
                {
                    int x = hooks[i];
                    c.Rect(x, eave, 1, 3, "d8c8a0");
                    Part(c, l => l.Poly(i % 2 == 0 ? "5c9c48" : "88a850", (x, eave + 2), (x + 3, eave + 9), (x - 2, eave + 9)));
                    c.Px(x, eave + 7, i % 2 == 0 ? "c090e0" : "f4e8a0").Px(x - 1, eave + 5, "a0d068");
                }

                foreach ((int x, Rgba petal) in new[] { (7, Rgba.Hex("b484e4")), (w - 9, Rgba.Hex("f6f0de")) })
                {
                    Part(c, l => l.Ball(x, bottom - 4, 4.5f, 3.5f, "3c8c50"));
                    Plant(c, x - 2, bottom - 7, petal);
                    Plant(c, x + 2, bottom - 6, petal);
                }

                break;
            case "juniper":
                Lantern(c, center - (tier == 3 ? 15 : 12), doorTop + 3);
                Lantern(c, center + (tier == 3 ? 15 : 12), doorTop + 3);
                Part(c, l => l.Rect(6, bottom - 9, 10, 8, Wood.Mid).Rect(5, bottom - 7, 12, 4, Wood.Mid).Rect(5, bottom - 7, 12, 1, Iron.Mid).Rect(5, bottom - 3, 12, 1, Iron.Mid).Rect(7, bottom - 9, 2, 8, Wood.Light));
                break;
            case "cassius":
                float sy = frame.Emblem + 0.5f;
                float sx2 = center;
                Part(c, l => l.Ellipse(sx2, sy, 6.5f, 6.5f, Gold.Mid).Ellipse(sx2, sy, 5, 5, "2c2860"));
                c.Stamp((int)sx2 - 4, (int)sy - 4, With(('1', "fcec80"), ('2', "ffffff")), "...11...", "...11...", "11122111", ".112211.", "..1111..", ".111111.", ".11..11.", "........");
                foreach ((int x, int y) in new[] { (center - 14, frame.Emblem - 12), (center + 12, frame.Emblem + 1), (center - 24, frame.Emblem + 8) })
                {
                    c.Stamp(x - 1, y - 1, With(('1', "fcec80")), ".1.", "111", ".1.");
                }

                Part(c, l => l.Rect(8, bottom - 12, 2, 11, Iron.Mid).Rect(5, bottom - 2, 8, 2, Iron.Dark));
                Part(c, l => l.Ball(9, bottom - 15, 3.5f, 3.5f, "58b8e0"));
                break;
            case "hazel":
                RanchDetail(c, tier);
                break;
            case "tamsin":
                WorkshopDetail(c, tier);
                break;
            case "wren":
                KennelDetail(c, tier);
                break;
            case "orrin":
                MasonDetail(c, tier);
                break;
            case "samira":
                CaravanDetail(c, tier);
                break;
            case "ione":
                ObservatoryDetail(c, tier);
                break;
            case "lark":
                MinstrelDetail(c, tier);
                break;
            case "odile":
                AlchemistDetail(c, tier);
                break;
            case "teasel":
                TailorDetail(c, tier);
                break;
            case "halvard":
                HalvardDetail(c, tier);
                break;
            case "yarrow":
                YarrowDetail(c, tier);
                break;
        }
    }

    private static void Lantern(Canvas c, int x, int y)
    {
        Part(c, l => l.Rect(x - 1, y - 3, 2, 2, Iron.Mid).Rect(x - 3, y - 1, 6, 2, Iron.Mid).Rect(x - 2, y + 1, 4, 6, "fcc848").Rect(x - 1, y + 2, 2, 4, "fff4b0").Rect(x - 3, y + 7, 6, 1, Iron.Mid));
    }

    private static Canvas Tavern()
    {
        Canvas c = New(116, 128);
        Ramp roof = new("7c2c34", "ac4438", "d46c48");
        Ramp plaster = new("c0a080", "ecd4a8", "fcecc8");
        Ramp stoneRed = new("7c3c3c", "ac584c", "d07c68");
        Chimney(c, 18, 8, 10, 34, stoneRed);
        Chimney(c, 92, 12, 8, 30, stoneRed);
        Part(c, l => l.Box(8, 60, 100, 66, plaster));
        Part(c, l => Bricks(l, 8, 108, 100, 18, Stone));
        Part(c, l =>
        {
            foreach (int x in new[] { 8, 32, 57, 81, 105 })
            {
                l.Box(x, 62, 3, 43, Wood);
            }

            l.Line(11, 103, 31, 71, Wood.Mid).Line(12, 103, 32, 71, Wood.Mid).Line(84, 71, 104, 103, Wood.Mid).Line(83, 71, 103, 103, Wood.Mid);
            l.Box(6, 104, 104, 5, Wood);
            l.Rect(8, 66, 100, 4, plaster.Dark);
        });
        Roof(c, roof, (3, 66), (18, 14), (98, 14), (113, 66));
        Ridge(c, 17, 12, 82, roof);
        Roof(c, roof, (34, 68), (58, 4), (82, 68));
        Part(c, l => l.Poly(plaster.Mid, (41, 66), (58, 21), (75, 66)).Rect(56, 23, 4, 43, Wood.Mid).Rect(42, 62, 33, 3, Wood.Mid));
        Window(c, 49, 46, 5, 9, false, roof);
        Window(c, 62, 46, 5, 9, false, roof);
        foreach (int x in new[] { 15, 38, 70, 93 })
        {
            Window(c, x, 74, 8, 12, x is 15 or 93, new Ramp("2c5040", "3c7050", "589468"));
        }

        Door(c, 58, 125, 22, 28, new Ramp("5c3028", "8c4c34", "b07048"), true);
        Window(c, 18, 111, 14, 9, false, roof);
        Window(c, 84, 111, 14, 9, false, roof);
        Lantern(c, 42, 104);
        Lantern(c, 74, 104);
        Part(c, l => l.Rect(44, 70, 28, 2, Iron.Mid).Rect(46, 72, 1, 3, Iron.Light).Rect(69, 72, 1, 3, Iron.Light));
        Part(c, l =>
        {
            l.Box(42, 74, 32, 17, PaleWood);
            l.Rect(44, 76, 28, 13, "5c3830");

            // A foaming mug and the word INN.
            l.Rect(47, 80, 7, 8, "f0b030").Rect(47, 80, 2, 8, "fcd860").Rect(54, 81, 2, 1, "e8e0d0").Rect(55, 82, 1, 4, "e8e0d0").Rect(54, 85, 2, 1, "e8e0d0");
            l.Rect(46, 78, 9, 3, "fff8e8").Rect(48, 77, 4, 1, "fff8e8").Px(46, 81, "fff8e8");
            l.Stamp(57, 80, With(('1', "fce4a0")), "1.1..1.1..1", "1.11.1.11.1", "1.1111.1111", "1.1.11.1.11", "1.1..1.1..1");
        });
        Part(c, l => l.Rect(100, 113, 11, 12, Wood.Mid).Rect(99, 115, 13, 8, Wood.Mid).Rect(99, 115, 13, 1, Iron.Mid).Rect(99, 122, 13, 1, Iron.Mid).Rect(101, 113, 2, 12, Wood.Light));
        return Grounded(c);
    }

    private static void Buildings()
    {
        foreach ((string owner, string color) in Owners)
        {
            Ramp roof = Ramp.Of(color);
            Add($"house_{owner}_0", Tent(owner == "rowan" ? "b47c4c" : owner == "bram" ? "807c88" : color, 10));
            for (int tier = 1; tier <= 3; tier++)
            {
                Add($"house_{owner}_{tier}", House(owner, roof, tier));
            }
        }

        Add("tavern", Tavern());
    }
}

sealed record Person(string Id, string Skin, string Hair, string Eyes, string Shirt, string Pants, string Boots, int Style)
{
    public bool Broad { get; init; }

    public bool Woman { get; init; }
}

static partial class Art
{
    // Each colour is the wardrobe's entry in the person's own look, so that the portrait and the figure agree.
    private static readonly Person[] People =
    [
        new("rowan", "e0a678", "7e4824", "4a2c1a", "d0423a", "3a4aa4", "5e381e", 2) { Broad = true },
        new("marigold", "f0be94", "de5c26", "3c6c3c", "f6c436", "40aa48", "94582c", 12) { Woman = true },
        new("bram", "6c3c26", "22141c", "1c1418", "5e381e", "3c3648", "3c3648", 0) { Broad = true },
        new("sable", "e0a678", "3c2216", "3c6c3c", "4c6234", "3c3648", "1e1a28", 10) { Woman = true },
        new("finn", "f0be94", "a8642e", "3c6ca8", "f6c436", "3478d0", "d0a468", 4),
        new("elowen", "fbe3d0", "c8c8d6", "3c6c3c", "f6f0e2", "cfc6b6", "94582c", 11) { Woman = true },
        new("juniper", "f0be94", "ac3424", "3c6c3c", "34907a", "843838", "5e381e", 17) { Woman = true },
        new("cassius", "f6d0b0", "22141c", "8c3c6c", "3a4aa4", "3a4aa4", "3c3648", 6),
        new("hazel", "c98a5e", "7e4824", "4a2c1a", "3478d0", "3a4aa4", "94582c", 16) { Woman = true },
        new("tamsin", "f0be94", "50ac64", "8c3c6c", "f6c436", "3c3648", "3c3648", 5) { Woman = true },
        new("wren", "e0a678", "5c361c", "3c6c3c", "4c6234", "5e381e", "5e381e", 13) { Woman = true },
        new("orrin", "b07048", "8c8a98", "3c6c3c", "94582c", "3c3648", "5e381e", 1) { Broad = true },
        new("samira", "8c5232", "22141c", "4a2c1a", "34907a", "843838", "94582c", 15) { Woman = true },
        new("ione", "f6d0b0", "e8e8f4", "3c6ca8", "3a4aa4", "3c3648", "3c3648", 9),
        new("lark", "50291a", "22141c", "3c6c3c", "b850c0", "3a4aa4", "5e381e", 17),
        new("odile", "f0be94", "b454c0", "3c6c3c", "40aa48", "3c3648", "3c3648", 13) { Woman = true },
        new("teasel", "f6d0b0", "3858b0", "4a2c1a", "6c44b0", "3c3648", "3c3648", 7),
        new("halvard", "e0a678", "e8e8f4", "3c6ca8", "3a4aa4", "4c6234", "3c3648", 2) { Broad = true },
        new("yarrow", "f6d0b0", "ecc45e", "3c6c3c", "40bcd0", "34907a", "d0a468", 8),
        // Travellers who stop for supper at the tavern.
        new("pedlar", "e0a678", "cc9034", "4a2c1a", "94582c", "4c6234", "5e381e", 8) { Broad = true },
        new("pilgrim", "f6d0b0", "3c2216", "3c6ca8", "8c8796", "4c6234", "3c3648", 14) { Woman = true },
        new("bargee", "b07048", "3c2216", "3c6c3c", "3478d0", "3c3648", "3c3648", 1),
        new("courier", "f6d0b0", "de5c26", "4a2c1a", "d0423a", "4c6234", "5e381e", 3) { Woman = true },
    ];

    private static readonly string[] HeadFront =
    [
        "................", "................", "................",
        "......SSSS......",
        "....SSeeSSSS....",
        "....SeSSSSSS....",
        "...SSSSSSSSSS...",
        "...SSSSSSSSSS...",
        "..sSSESSSSESSs..",
        "..sSSESSSSESSs..",
        "...SrSSSSSSrS...",
        "....SSSmmSSS....",
        ".....ssssss.....",
    ];

    private static readonly string[] HeadSide =
    [
        "................", "................", "................",
        "......SSSS......",
        "....SSeSSSSS....",
        "...SSSSSSSSSS...",
        "...SSSSSSSSSS...",
        "...SSSSSSSSSS...",
        "...SESSSSSSSS...",
        "..SSESSSssSSS...",
        "...SrSSSssSSs...",
        "....mSSSSSSs....",
        ".....sssssss....",
    ];

}

static partial class Art
{
    private static Canvas Portrait(Person p)
    {
        Canvas c = New(48, 48);
        Ramp skin = new(Rgba.Hex(p.Skin).Mix("a03c50", 0.22f), p.Skin, Rgba.Hex(p.Skin).Mix("fff4dc", 0.42f));
        Ramp hair = Ramp.Of(p.Hair);
        Ramp shirt = Ramp.Of(p.Shirt);
        BackHair(c, p, hair);
        Shoulders(c, p, shirt, skin);
        int jaw = p.Broad ? 12 : p.Woman ? 10 : 11;

        // Ears, then the head with soft side shading.
        Part(c, l => l.Ellipse(24 - jaw - 1, 23, 3, 3.5f, skin.Mid).Ellipse(24 + jaw + 1, 23, 3, 3.5f, skin.Dark), 0.55f);
        Part(c, l =>
        {
            l.Ellipse(24, 20, jaw + 1, 13, skin.Mid);
            l.Poly(skin.Mid, (23 - jaw, 20), (25 + jaw, 20), (24 + jaw - 2, 29), (28, 35), (20, 35), (26 - jaw, 29));
            for (int y = 8; y < 36; y++)
            {
                int right = -1;
                for (int x = 47; x >= 24; x--)
                {
                    if (l.Solid(x, y))
                    {
                        right = x;
                        break;
                    }
                }

                if (right > 0)
                {
                    l.Px(right, y, skin.Dark);
                    l.Px(right - 1, y, skin.Dark);
                }
            }

            l.Ellipse(18, 17, 4, 3, skin.Mid.Mix(skin.Light, 0.5f));
        }, 0.55f);

        Features(c, p, skin, hair);
        FrontHair(c, p, hair);
        Extras(c, p, hair);
        return c;
    }

    // Small hooked highlights and shadows that read as ringlets.
    private static void Curls(Canvas c, Ramp hair, params (int X, int Y)[] spots)
    {
        foreach ((int x, int y) in spots)
        {
            c.Line(x - 1, y - 2, x + 1, y - 2, hair.Light).Px(x - 2, y - 1, hair.Light).Px(x - 2, y, hair.Light);
            c.Line(x - 1, y + 2, x + 1, y + 2, hair.Dark).Px(x + 2, y + 1, hair.Dark).Px(x + 2, y, hair.Dark).Px(x, y, hair.Dark);
        }
    }

    private static void BackHair(Canvas c, Person p, Ramp hair)
    {
        switch (p.Style)
        {
            case 4:
            case 7:
                Part(c, l => l.Ellipse(24, 20, 15, 14, hair.Mid), 0.6f);
                break;
            case 6:
                Part(c, l => l.Ellipse(24, 19, 13.5f, 13, hair.Mid), 0.6f);
                break;
            case 3:
                Part(c, l => l.Ellipse(25, 19, 15, 15, hair.Mid).Poly(hair.Mid, (14, 20), (38, 18), (40, 31), (34, 34), (14, 30)), 0.6f);
                break;
            case 8:
                Part(c, l => l.Ellipse(24, 20, 16, 15, hair.Mid).Poly(hair.Mid, (8, 20), (40, 20), (41, 33), (36, 30), (30, 34), (24, 31), (18, 34), (12, 30), (7, 33)), 0.6f);
                break;
            case 9:
                Part(c, l => l.Ellipse(24, 20, 16.5f, 16, hair.Mid).Poly(hair.Mid, (8, 18), (40, 18), (42, 34), (36, 37), (12, 37), (6, 34)), 0.6f);
                break;
            case 11:
                Part(c, l => l.Ellipse(24, 21, 17, 18, hair.Mid).Poly(hair.Mid, (8, 20), (40, 20), (43, 46), (33, 44), (15, 44), (5, 46)).Line(10, 24, 9, 43, hair.Light).Line(12, 26, 12, 40, hair.Light).Line(38, 24, 39, 43, hair.Dark).Line(36, 28, 36, 42, hair.Dark), 0.6f);
                break;
            case 12:
                Part(c, l =>
                {
                    l.Ellipse(24, 21, 17, 18, hair.Mid).Poly(hair.Mid, (8, 20), (40, 20), (42, 30), (40, 38), (42, 46), (34, 44), (30, 47), (24, 45), (18, 47), (14, 44), (6, 46), (8, 38), (6, 30));
                    l.Line(9, 26, 7, 31, hair.Light).Line(7, 31, 9, 37, hair.Light).Line(9, 37, 8, 43, hair.Light);
                    l.Line(39, 26, 41, 31, hair.Dark).Line(41, 31, 39, 37, hair.Dark).Line(39, 37, 40, 43, hair.Dark);
                }, 0.6f);
                break;
            case 13:
                Part(c, l => l.Ball(39, 18, 6, 7, hair).Poly(hair.Mid, (36, 20), (45, 20), (46, 34), (41, 42), (39, 34)).Line(43, 22, 43, 36, hair.Dark), 0.6f);
                break;
            case 14:
            case 15:
            case 16:
                Part(c, l => l.Ellipse(24, 19, 15, 14, hair.Mid), 0.6f);
                break;
            case 17:
                Part(c, l =>
                {
                    l.Ellipse(24, 20, 15, 15, hair.Mid);
                    foreach ((int x, int y) in new[] { (10, 14), (8, 21), (9, 28), (11, 35), (15, 8), (24, 6), (33, 8), (38, 14), (40, 21), (39, 28), (37, 35) })
                    {
                        l.Ellipse(x, y, 5, 5, hair.Mid);
                    }

                    Curls(l, hair, (7, 19), (8, 26), (10, 33), (13, 29), (9, 12), (40, 19), (39, 26), (37, 33), (35, 28), (38, 12), (14, 37), (33, 37));
                }, 0.6f);
                break;
        }
    }

    private static void Shoulders(Canvas c, Person p, Ramp shirt, Ramp skin)
    {
        int half = p.Broad ? 22 : p.Woman ? 16 : 19;
        Part(c, l => l.Rect(20, 30, 8, 10, skin.Dark).Rect(20, 30, 3, 10, skin.Mid), 0.55f);
        Part(c, l =>
        {
            l.Poly(shirt.Mid, (18, 36), (30, 36), (24 + half - 4, 40), (24 + half, 48), (24 - half, 48), (24 - half + 4, 40));
            l.Poly(shirt.Light, (18, 36), (21, 37), (24 - half + 5, 42), (24 - half + 2, 48), (24 - half, 48), (24 - half + 4, 40));
            l.Poly(shirt.Dark, (30, 36), (24 + half - 4, 40), (24 + half, 48), (24 + half - 5, 48), (24 + half - 7, 41));
            l.Line(24 - half + 7, 44, 24 - half + 7, 47, shirt.Dark);
            l.Line(24 + half - 8, 44, 24 + half - 8, 47, shirt.Dark);
            l.Poly(skin.Dark, (20, 36), (28, 36), (24, 41));
            l.Line(19, 36, 24, 41, shirt.Light);
            l.Line(29, 36, 24, 41, shirt.Dark);
        }, 0.65f);

        switch (p.Id)
        {
            case "rowan":
                for (int y = 37; y < 48; y++)
                {
                    for (int x = 0; x < 48; x++)
                    {
                        Rgba at = c.Get(x, y);
                        if ((at == shirt.Mid || at == shirt.Light) && (x % 6 < 2 || y % 5 == 0))
                        {
                            c.Px(x, y, "7c2c34");
                        }
                    }
                }

                break;
            case "marigold":
                Part(c, l => l.Rect(15, 39, 3, 9, "4c8c4c").Rect(30, 39, 3, 9, "4c8c4c").Rect(15, 43, 18, 5, "4c8c4c").Rect(15, 43, 18, 1, "78b460").Px(16, 43, "fce478").Px(31, 43, "fce478"), 0.6f);
                break;
            case "bram":
                Part(c, l => l.Poly("8c5c3c", (15, 40), (33, 40), (35, 48), (13, 48)).Rect(15, 40, 18, 1, "b4804c").Line(15, 40, 17, 36, "6c4030").Line(33, 40, 31, 36, "6c4030").Rect(19, 44, 10, 4, "7c4c34"), 0.6f);
                break;
            case "sable":
                Part(c, l => l.Line(12, 40, 33, 48, "8c5c38").Line(13, 40, 34, 48, "8c5c38").Line(14, 40, 35, 48, "6c4030").Rect(22, 43, 3, 3, "d8b860"), 0.6f);
                break;
            case "juniper":
                Part(c, l => l.Poly("f4f0e4", (17, 41), (31, 41), (34, 48), (14, 48)).Line(17, 41, 18, 37, "f4f0e4").Line(31, 41, 30, 37, "f4f0e4").Line(24, 43, 24, 47, "d8d0cc"), 0.55f);
                break;
            case "finn":
                Part(c, l => l.Poly(shirt.Light, (17, 35), (23, 41), (16, 42)).Poly(shirt.Mid, (31, 35), (25, 41), (32, 42)).Rect(24, 41, 1, 7, shirt.Dark).Rect(22, 43, 2, 2, "6c4c20").Rect(22, 47, 2, 1, "6c4c20"), 0.6f);
                break;
            case "elowen":
                Part(c, l => l.Line(18, 37, 24, 44, "6ca478").Line(30, 37, 24, 44, "6ca478").Line(19, 37, 24, 43, "6ca478").Line(29, 37, 24, 43, "6ca478").Ball(24, 44, 2.5f, 2.5f, "58b8b0"), 0.6f);
                break;
            case "cassius":
                Part(c, l => l.Poly(shirt.Light, (14, 34), (21, 39), (18, 43)).Poly(shirt.Mid, (34, 34), (27, 39), (30, 43)).Line(24, 41, 24, 47, "e8b840").Ball(24, 41, 2.5f, 2.5f, "f0c040"), 0.6f);
                break;
            case "hazel":
                RancherShoulders(c, shirt);
                break;
            case "tamsin":
                TinkerShoulders(c);
                break;
            case "wren":
                KeeperShoulders(c);
                break;
            case "orrin":
                MasonShoulders(c);
                break;
            case "samira":
                CaravanShoulders(c);
                break;
            case "ione":
                AstronomerShoulders(c);
                break;
            case "lark":
                MinstrelShoulders(c);
                break;
            case "odile":
                AlchemistShoulders(c);
                break;
            case "teasel":
                TailorShoulders(c);
                break;
            case "halvard":
                HalvardShoulders(c);
                break;
            case "yarrow":
                YarrowShoulders(c);
                break;
            case "pedlar":
                PedlarShoulders(c);
                break;
            case "pilgrim":
                PilgrimShoulders(c);
                break;
            case "bargee":
                BargeeShoulders(c);
                break;
            case "courier":
                CourierShoulders(c);
                break;
            case "player4":
            case "player5":
            case "player6":
            case "player7":
                NewcomerShoulders(c, p, shirt);
                break;
        }
    }

    private static void Features(Canvas c, Person p, Ramp skin, Ramp hair)
    {
        Rgba ink = "30202e";
        Rgba iris = Rgba.Hex(p.Eyes).Mix("78b0c0", 0.15f);
        bool sharp = p.Id is "sable" or "bram" or "cassius";
        foreach (int x in new[] { 16, 27 })
        {
            c.Rect(x, 21, 5, 4, "fbf6ee");
            c.Rect(x + 1, 21, 3, 4, iris);
            c.Rect(x + 2, 22, 2, 2, ink);
            c.Px(x + 1, 21, "ffffff").Px(x + 1, 22, "ffffff");
            c.Rect(x, 20, 5, 1, ink);
            c.Px(x == 16 ? x - 1 : x + 5, 21, p.Woman ? ink : skin.Dark);
            c.Rect(x + 1, 25, 3, 1, skin.Mid.Mix(skin.Dark, 0.5f));
            if (sharp)
            {
                c.Rect(x, 21, 5, 1, skin.Dark);
                c.Rect(x + 1, 21, 3, 1, ink);
            }
        }

        // Brows give each face its mood.
        Rgba brow = p.Id == "bram" ? "2c1c28" : hair.Dark.Mix("30202e", 0.25f);
        (int outer, int inner) = p.Id switch
        {
            "bram" => (16, 18),
            "sable" => (16, 18),
            "finn" => (17, 15),
            "elowen" => (17, 16),
            "juniper" => (17, 16),
            "marigold" => (17, 16),
            "cassius" => (15, 17),
            "hazel" => (17, 16),
            "tamsin" => (15, 16),
            "wren" => (17, 16),
            "orrin" => (17, 16),
            "samira" => (17, 16),
            "odile" => (15, 16),
            _ => (17, 17),
        };
        c.Line(15, outer, 20, inner, brow).Line(32, outer, 27, inner, brow);
        if (p.Id is "bram" or "rowan" or "orrin")
        {
            c.Line(15, outer + 1, 20, inner + 1, brow).Line(32, outer + 1, 27, inner + 1, brow);
        }

        c.Line(24, 23, 25, 27, skin.Dark).Px(23, 27, skin.Dark).Px(23, 24, skin.Light);
        if (p.Woman || p.Id is "finn" or "player0" or "player1" or "juniper" or "rowan")
        {
            Rgba blush = Rgba.Hex("e85060", p.Id == "juniper" ? 170 : 90);
            c.Ellipse(15.5f, 27.5f, 3, 1.6f, blush).Ellipse(32.5f, 27.5f, 3, 1.6f, blush);
        }

        Rgba lip = skin.Mid.Mix("8c2840", 0.6f);
        switch (p.Id)
        {
            case "juniper":
            case "finn":
            case "player1":
            case "tamsin":
            case "wren":
            case "player5":
            case "player7":
                c.Rect(20, 29, 9, 1, ink).Rect(21, 30, 7, 2, "8c3044").Rect(22, 30, 5, 1, "fbf6ee").Rect(22, 31, 5, 1, "e8707c");
                break;
            case "marigold":
            case "elowen":
            case "hazel":
            case "samira":
            case "player2":
            case "player0":
            case "player6":
                c.Px(20, 29, lip).Rect(21, 30, 7, 1, lip).Px(28, 29, lip).Rect(23, 31, 3, 1, skin.Dark);
                break;
            case "player3":
                c.Rect(22, 30, 5, 1, lip).Px(27, 29, lip).Rect(23, 31, 3, 1, "d86878");
                break;
            case "sable":
                c.Rect(21, 30, 6, 1, lip).Px(27, 29, lip);
                break;
            default:
                c.Rect(21, 30, 7, 1, lip);
                break;
        }
    }

    private static void FrontHair(Canvas c, Person p, Ramp hair)
    {
        void Locks(Action<Canvas>? extra, params (int X, int Y)[] points) => Part(c, l =>
        {
            l.Poly(hair.Mid, points);
            for (int y = 0; y < 48; y++)
            {
                for (int x = 0; x < 48; x++)
                {
                    if (!l.Solid(x, y))
                    {
                        continue;
                    }

                    // A glossy band and a few strands.
                    int band = y - 8 - (Math.Abs(x - 20) / 4);
                    if (band is 0 or 1 && x > 11 && x < 31 && (x + band) % 5 != 0)
                    {
                        l.Px(x, y, hair.Light);
                    }
                    else if (x > 32 || (x % 5 == 0 && y > 12))
                    {
                        l.Px(x, y, hair.Mid.Mix(hair.Dark, 0.7f));
                    }
                }
            }

            extra?.Invoke(l);
        }, 0.62f);

        switch (p.Style)
        {
            case 0:
                c.Ellipse(19, 10.5f, 4, 2, "f8d0ac").Px(17, 10, "fff4e4").Px(18, 9, "fff4e4");
                break;
            case 1:
                Locks(null, (12, 20), (11, 13), (14, 8), (21, 5), (28, 5), (34, 8), (37, 13), (36, 20), (34, 15), (30, 12), (24, 11), (18, 12), (14, 15));
                break;
            case 2:
                Locks(null, (11, 21), (10, 13), (14, 7), (20, 4), (30, 5), (36, 9), (38, 15), (37, 21), (35, 16), (31, 13), (27, 15), (22, 13), (18, 16), (14, 15), (13, 20));
                break;
            case 3:
                Locks(l => l.Line(17, 6, 22, 12, hair.Dark).Line(18, 6, 23, 12, hair.Light), (11, 24), (10, 13), (14, 7), (21, 3), (31, 5), (37, 10), (39, 16), (37, 24), (35, 19), (34, 15), (28, 12), (22, 14), (18, 18), (15, 19), (13, 24));
                break;
            case 4:
                Locks(null, (11, 22), (9, 14), (11, 10), (10, 6), (15, 7), (17, 3), (22, 6), (27, 2), (31, 6), (36, 4), (36, 9), (40, 12), (38, 17), (38, 22), (35, 17), (33, 14), (30, 17), (27, 13), (23, 17), (20, 13), (16, 17), (13, 16));
                break;
            case 5:
                Locks(null, (11, 21), (6, 15), (11, 13), (8, 6), (16, 8), (17, 1), (23, 5), (29, 0), (31, 7), (40, 4), (37, 11), (43, 15), (37, 16), (37, 22), (34, 15), (30, 12), (28, 17), (24, 12), (19, 17), (17, 13), (13, 20));
                break;
            case 6:
                Locks(l => l.Line(20, 9, 16, 4, hair.Dark).Line(21, 9, 17, 4, hair.Light).Line(15, 14, 13, 8, hair.Dark).Line(29, 10, 31, 5, hair.Dark).Line(33, 13, 36, 8, hair.Dark).Line(25, 9, 27, 4, hair.Light), (11, 22), (10, 13), (14, 7), (21, 4), (30, 5), (36, 8), (38, 14), (37, 22), (35, 18), (33, 13), (29, 10), (24, 9), (19, 10), (15, 13), (13, 18));
                break;
            case 7:
                Locks(null, (11, 26), (9, 15), (12, 8), (20, 4), (30, 4), (37, 8), (39, 15), (37, 26), (35, 24), (35, 16), (13, 16), (13, 24));
                break;
            case 8:
                Locks(null, (10, 28), (9, 15), (12, 8), (20, 4), (30, 4), (37, 8), (39, 15), (38, 28), (36, 23), (35, 17), (32, 19), (30, 14), (27, 18), (24, 14), (21, 18), (18, 14), (15, 19), (13, 17), (12, 23));
                break;
            case 9:
                Locks(null, (9, 34), (8, 17), (11, 9), (19, 4), (30, 4), (37, 10), (40, 19), (39, 34), (35, 32), (35, 16), (31, 15), (22, 16), (14, 15), (13, 20), (13, 32));
                break;
            case 10:
                Locks(null, (11, 27), (10, 13), (14, 7), (22, 4), (32, 6), (37, 11), (38, 27), (35, 22), (34, 14), (29, 11), (23, 13), (19, 16), (16, 20), (14, 18), (13, 24));
                break;
            case 11:
                Locks(null, (9, 36), (9, 16), (13, 8), (24, 5), (35, 8), (39, 16), (39, 36), (35, 33), (34, 18), (28, 11), (25, 9), (22, 11), (14, 18), (13, 33));
                break;
            case 12:
                Locks(l => l.Line(9, 24, 7, 29, hair.Light).Line(8, 31, 10, 36, hair.Dark).Line(38, 24, 40, 29, hair.Dark).Line(39, 31, 37, 36, hair.Light), (10, 38), (8, 33), (10, 28), (8, 22), (9, 16), (13, 8), (24, 5), (35, 8), (39, 16), (40, 22), (38, 28), (40, 33), (38, 38), (35, 34), (34, 28), (33, 19), (29, 13), (24, 11), (19, 13), (15, 19), (14, 28), (13, 34));
                break;
            case 13:
                Locks(null, (11, 25), (9, 14), (13, 7), (21, 4), (31, 5), (37, 11), (38, 21), (35, 16), (30, 12), (22, 11), (18, 15), (13, 19), (13, 25));
                c.Rect(36, 12, 3, 4, "e8b840").Px(36, 12, "fce478");
                break;
            case 14:
                Locks(null, (11, 25), (9, 14), (13, 8), (24, 5), (35, 8), (39, 14), (38, 25), (35, 17), (31, 13), (24, 12), (17, 13), (13, 18));
                foreach (int x in new[] { 9, 39 })
                {
                    Part(c, l =>
                    {
                        l.Ball(x, 28, 3, 3, hair).Poly(hair.Mid, (x - 3, 29), (x + 3, 29), (x + 4, 38), (x + 2, 46), (x - 2, 46), (x - 4, 38)).Line(x - 1, 30, x - 1, 44, hair.Light).Line(x + 2, 30, x + 2, 44, hair.Dark);
                        l.Rect(x - 3, 25, 6, 2, "e05040");
                    }, 0.6f);
                }

                break;
            case 15:
                Locks(null, (12, 21), (13, 13), (19, 10), (29, 10), (35, 13), (36, 21), (33, 15), (28, 14), (23, 13), (18, 16), (14, 17));
                break;
            case 16:
                Locks(null, (11, 24), (10, 13), (14, 8), (24, 6), (34, 8), (38, 13), (37, 24), (35, 18), (31, 14), (25, 13), (24, 17), (22, 13), (16, 15), (13, 19));
                break;
            case 17:
                Part(c, l =>
                {
                    foreach ((int x, int y, int r) in new[] { (13, 15, 4), (17, 11, 5), (24, 9, 5), (31, 11, 5), (35, 16, 4), (11, 22, 3), (37, 22, 3) })
                    {
                        l.Ellipse(x, y, r, r, hair.Mid);
                    }

                    Curls(l, hair, (11, 14), (16, 9), (22, 7), (29, 8), (34, 13), (20, 12), (27, 11), (11, 21), (36, 20));
                }, 0.5f);
                break;
        }
    }

    private static void Extras(Canvas c, Person p, Ramp hair)
    {
        switch (p.Id)
        {
            case "rowan":
            case "bram":
                Ramp beard = p.Id == "bram" ? new Ramp("1e141e", "352832", "5c4a54") : new Ramp("4c2818", "7c4a2a", "a46c3c");
                Part(c, l =>
                {
                    bool full = p.Id == "bram";
                    int low = full ? 44 : 38;
                    int side = full ? 37 : 34;
                    l.Poly(beard.Mid, (12, 22), (15, 27), (19, 28), (24, 27), (29, 28), (33, 27), (36, 22), (37, 30), (34, side), (28, low), (20, low), (14, side), (11, 30));
                    foreach ((int x, int y) in new[] { (15, 31), (18, 35), (23, 38), (29, 36), (33, 31), (26, 40), (20, 39) }.Where(spot => full || spot.Item2 <= 35))
                    {
                        l.Line(x, y, x + 1, y + 2, beard.Dark);
                        l.Line(x - 1, y - 1, x, y, beard.Light);
                    }

                    l.Rect(20, 31, 9, 1, "8c3c44").Rect(21, 32, 7, 1, "c86870");
                }, 0.6f);
                Part(c, l => l.Poly(beard.Mid, (24, 28), (29, 29), (32, 32), (27, 31), (24, 30), (21, 31), (16, 32), (19, 29)).Line(19, 29, 23, 28, beard.Light), 0.4f);
                break;
            case "marigold":
                                Part(c, l =>
                {
                    l.Ellipse(24, 11, 22, 5, "e4bc50").Ellipse(23, 10, 20, 3.4f, "fce488");
                    l.Ellipse(24, 7, 12, 7, "e4bc50").Ellipse(22, 5.5f, 8, 4, "fce488");
                    l.Rect(13, 8, 23, 3, "c8483c").Rect(13, 8, 23, 1, "ec7464");
                    for (int x = 4; x < 46; x += 4)
                    {
                        l.Px(x, 13, "b48830").Px(x + 2, 11, "b48830");
                    }
                }, 0.65f);
                c.Px(17, 27, "b87050").Px(19, 28, "b87050").Px(30, 28, "b87050").Px(32, 27, "b87050");
                break;
            case "finn":
                foreach ((int x, int y) in new[] { (15, 30), (17, 33), (19, 35), (22, 34), (26, 34), (29, 35), (31, 33), (33, 30), (14, 27), (34, 27), (21, 32), (27, 32) })
                {
                    c.Px(x, y, hair.Dark.WithAlpha(150));
                }

                Part(c, l =>
                {
                    l.Poly("3c7cc4", (13, 13), (15, 4), (20, 2), (29, 2), (34, 4), (36, 13)).Poly("78bcec", (15, 6), (19, 3), (24, 3), (18, 7), (15, 12), (14, 12));
                    l.Poly("3c7cc4", (8, 16), (13, 11), (36, 11), (42, 16), (40, 17), (9, 17)).Rect(13, 11, 23, 2, "28508c").Rect(10, 15, 28, 1, "78bcec");
                }, 0.65f);
                break;
            case "sable":
                c.Line(14, 19, 36, 12, "2c1c28").Line(14, 20, 36, 13, "2c1c28").Rect(15, 19, 7, 7, "2c1c28").Rect(16, 20, 4, 1, "4c3c4c");
                c.Line(33, 17, 32, 19, "b86060").Line(31, 25, 29, 29, "b86060");
                Part(c, l => l.Ellipse(11.5f, 29, 1.5f, 2, "d8c8a0").Ellipse(36.5f, 29, 1.5f, 2, "d8c8a0"), 0.6f);
                break;
            case "cassius":
                Rgba rim = "d8b050";
                foreach (int x in new[] { 15, 26 })
                {
                    c.Rect(x + 1, 19, 5, 1, rim).Rect(x + 1, 26, 5, 1, rim).Rect(x, 20, 1, 6, rim).Rect(x + 6, 20, 1, 6, rim);
                }

                c.Rect(22, 21, 4, 1, rim).Line(14, 21, 12, 22, rim).Line(33, 21, 36, 22, rim);
                c.Px(16, 20, "ffffff").Px(27, 20, "ffffff");
                break;
            case "elowen":
                Part(c, l => l.Ball(13, 14, 3, 3, "ec90c4").Ball(17, 11, 2.2f, 2.2f, "f6f0de").Px(13, 14, "fcdc50").Poly("5c9c48", (15, 17), (19, 15), (17, 19)), 0.6f);
                break;
            case "juniper":
                Part(c, l => l.Ellipse(11, 29, 1.6f, 2, "f0c040").Ellipse(37, 29, 1.6f, 2, "f0c040"), 0.6f);
                break;
            case "hazel":
                RancherPortrait(c, hair);
                break;
            case "tamsin":
                TinkerPortrait(c);
                break;
            case "wren":
                KeeperPortrait(c);
                break;
            case "orrin":
                MasonPortrait(c);
                break;
            case "samira":
                CaravanPortrait(c);
                Part(c, l => l.Ball(24, 3, 4.5f, 3.5f, hair).Rect(20, 5, 9, 1, "ac5824"), 0.6f);
                break;
            case "ione":
                AstronomerPortrait(c);
                break;
            case "lark":
                MinstrelPortrait(c);
                break;
            case "odile":
                AlchemistPortrait(c);
                break;
            case "teasel":
                break;
            case "halvard":
                HalvardPortrait(c);
                break;
            case "yarrow":
                YarrowPortrait(c);
                break;
            case "pedlar":
                PedlarPortrait(c, hair);
                break;
            case "pilgrim":
                PilgrimPortrait(c);
                break;
            case "bargee":
                BargeePortrait(c);
                break;
            case "courier":
                CourierPortrait(c);
                break;
        }
    }

    private static void Portraits()
    {
        foreach (Person p in People)
        {
            Add($"portrait_{p.Id}", Portrait(p));
        }
    }
}

static partial class Art
{
    private static Canvas Frames(int w, int h, Action<Canvas, int> draw)
    {
        Canvas sheet = New(w * 2, h);
        for (int frame = 0; frame < 2; frame++)
        {
            Canvas c = New(w, h);
            draw(c, frame);
            sheet.Blit(c, frame * w, 0);
        }

        return sheet;
    }

    private static void Slime(Canvas c, int f)
    {
        Ramp goo = new("2c8c54", "52c45c", "a4ec78");
        float rx = f == 0 ? 6 : 7;
        float ry = f == 0 ? 6 : 4.8f;
        float cy = 15 - ry;
        c.Ball(8, cy, rx, ry, goo).Rect((int)(8 - rx), (int)cy, (int)(rx * 2), (int)ry - 1, goo.Mid).Rect((int)(8 - rx) + 1, 13, (int)(rx * 2) - 2, 2, goo.Dark);
        int top = (int)(cy - ry);
        c.Rect(4, top + 2, 2, 2, "d8fcb0").Px(6, top + 1, "d8fcb0");
        int eye = (int)cy;
        c.Rect(5, eye, 2, 3, "1c3430").Rect(10, eye, 2, 3, "1c3430").Px(5, eye, "ffffff").Px(10, eye, "ffffff");
        c.Rect(8, eye + 3, 1, 1, "1c5438");
        c.Px((int)(8 + rx) - 2, 14, goo.Mid.Mix(goo.Light, 0.55f)).Px((int)(8 + rx) - 1, 13, goo.Mid.Mix(goo.Light, 0.4f)).Px(7, 14, goo.Mid.Mix(goo.Light, 0.35f));
        c.Px(6, eye + 2, "3c6454").Px(11, eye + 2, "3c6454");
        c.Outline();
    }

    private static void Bat(Canvas c, int f)
    {
        Ramp skin = new("3c2458", "5c3c80", "8c64ac");
        foreach (int s in new[] { -1, 1 })
        {
            int X(int d) => s < 0 ? 7 - d : 8 + d;
            if (f == 0)
            {
                c.Poly(skin.Mid, (X(1), 8), (X(7), 2), (X(7), 9), (X(5), 8), (X(4), 11), (X(2), 10));
                c.Line(X(2), 7, X(6), 3, skin.Light);
                c.Line(X(3), 9, X(6), 8, skin.Dark).Line(X(3), 8, X(7), 6, skin.Dark);
            }
            else
            {
                c.Poly(skin.Mid, (X(1), 7), (X(5), 8), (X(7), 14), (X(5), 12), (X(4), 13), (X(2), 11));
                c.Line(X(2), 7, X(6), 10, skin.Light);
                c.Line(X(3), 9, X(6), 12, skin.Dark).Line(X(3), 9, X(4), 12, skin.Dark);
            }
        }

        c.Ball(8, 9, 3.5f, 4, skin);
        c.Poly(skin.Mid, (4, 7), (5, 3), (7, 6)).Poly(skin.Mid, (12, 7), (11, 3), (9, 6)).Px(5, 5, "e08cb0").Px(10, 5, "e08cb0");
        c.Outline();
        c.Rect(6, 8, 1, 2, "ffdc50").Rect(9, 8, 1, 2, "ffdc50").Px(7, 11, "ffffff").Px(8, 11, "ffffff");
    }

    private static void Skeleton(Canvas c, int f)
    {
        Rgba bone = "e8e0c8";
        Rgba shade = "aca088";
        int bob = f;
        c.Stamp(4, 1 + bob, With(('1', bone), ('2', shade), ('0', "24141c")), ".111111.", "11111112", "11111112", "10011002", "10011002", "11100112", ".111112.", "..1010..");
        c.Rect(7, 9 + bob, 2, 6, shade);
        foreach (int y in new[] { 10, 12 })
        {
            c.Rect(5, y + bob, 6, 1, bone);
        }

        c.Rect(5, 15 + bob, 6, 2, bone).Rect(10, 15 + bob, 1, 2, shade);
        int swing = f == 0 ? 0 : 1;
        c.Line(4, 10 + bob, 2, 14 + bob - swing, bone).Line(11, 10 + bob, 13, 14 + bob + swing - 1, shade);
        c.Rect(1, 14 + bob - swing, 2, 2, bone).Rect(13, 13 + bob + swing, 2, 2, bone);
        if (f == 0)
        {
            c.Line(6, 17, 6, 21, bone).Line(9, 17, 9, 21, shade).Rect(4, 22, 3, 1, bone).Rect(9, 22, 3, 1, shade);
        }
        else
        {
            c.Line(6, 18, 4, 21, bone).Line(9, 18, 11, 20, shade).Rect(2, 22, 3, 1, bone).Rect(11, 21, 3, 1, shade);
        }

        c.Outline();
        c.Px(6, 5 + bob, "f45048").Px(9, 5 + bob, "f45048");
    }

    private static void Boar(Canvas c, int f)
    {
        Ramp fur = new("4c2c28", "7c4c34", "a87048");
        int bob = f;
        int a = f == 0 ? 0 : 1;
        foreach ((int x, int lean) in new[] { (4, -a), (8, a), (13, -a), (16, a) })
        {
            c.Line(x, 11, x + lean, 14, fur.Dark).Line(x + 1, 11, x + 1 + lean, 14, fur.Dark).Rect(x + lean, 14, 2, 1, "2c1c20");
        }

        c.Ball(10, 8 + bob, 8, 5, fur);
        c.Ball(17, 9 + bob, 4.5f, 4, fur);
        c.Line(5, 3 + bob, 14, 3 + bob, "34202c");
        foreach (int x in new[] { 6, 8, 10, 12, 14 })
        {
            c.Px(x, 2 + bob, "34202c").Px(x - 1, 4 + bob, "34202c");
        }

        c.Rect(19, 9 + bob, 3, 4, "c88078").Rect(19, 9 + bob, 3, 1, "e4a498").Px(21, 11 + bob, "6c3438");
        c.Poly(fur.Dark, (14, 5 + bob), (14, 1 + bob), (18, 5 + bob));
        c.Line(2, 7 + bob, 1, 5 + bob, fur.Mid);
        c.Outline();
        c.Rect(17, 7 + bob, 1, 2, "1c0c14").Px(17, 7 + bob, "ff6048");
        c.Px(18, 12 + bob, "f8f0dc").Px(18, 13 + bob, "f8f0dc").Px(19, 13 + bob, "f8f0dc").Px(20, 13 + bob, "f8f0dc").Px(21, 12 + bob, "f8f0dc");
    }

    private static void Wisp(Canvas c, int f)
    {
        c.Ellipse(8, 8.5f, 7, 7, Rgba.Hex("60c8ff", 60)).Ellipse(8, 9, 5.5f, 5.5f, Rgba.Hex("80d8ff", 100));
        int s = f == 0 ? 1 : -1;
        c.Ellipse(8, 10, 4, 4, "48a8f0").Poly("48a8f0", (4, 10), (8 + (s * 2), 1), (12, 10));
        c.Ellipse(8, 10.5f, 2.8f, 3, "98e8fc").Poly("98e8fc", (6, 10), (8 + s, 4), (10, 10));
        c.Ellipse(8, 11, 1.6f, 1.8f, "f4ffff");
        c.Rect(6, 9, 1, 2, "1c3c6c").Rect(9, 9, 1, 2, "1c3c6c");
        c.Px(8 - (s * 5), 4, "c8f4ff").Px(8 + (s * 6), 12, "c8f4ff").Px(8 - (s * 3), 2, "80d8ff");
    }

    private static void Golem(Canvas c, int f)
    {
        Ramp rock = new("4c4458", "787080", "a8a0a4");
        Ramp moss = new("3c6c30", "5c9434", "98c448");
        int bob = f;
        Part(c, l => l.Box(8, 23, 6, 8, rock).Box(18, 23, 6, 8, rock).Rect(7, 29, 8, 2, rock.Dark).Rect(17, 29, 8, 2, rock.Dark));
        Part(c, l =>
        {
            l.Poly(rock.Mid, (8, 10 + bob), (24, 10 + bob), (27, 16 + bob), (22, 25), (10, 25), (5, 16 + bob));
            l.Poly(rock.Light, (8, 10 + bob), (18, 10 + bob), (9, 17 + bob), (5, 16 + bob));
            l.Poly(rock.Dark, (27, 16 + bob), (22, 25), (13, 25), (22, 20));
            l.Line(11, 14 + bob, 13, 18 + bob, rock.Dark).Line(22, 13 + bob, 20, 16 + bob, rock.Dark);
        });
        int swing = f == 0 ? 0 : 1;
        Part(c, l => l.Ball(5, 13 + bob, 4.5f, 4.5f, rock).Ball(4, 21 + bob + swing, 3.5f, 4.5f, rock));
        Part(c, l => l.Ball(27, 13 + bob, 4.5f, 4.5f, rock).Ball(28, 22 - swing + bob, 3.5f, 4.5f, rock));
        Part(c, l => l.Poly(rock.Mid, (11, 3 + bob), (21, 3 + bob), (23, 7 + bob), (22, 14 + bob), (10, 14 + bob), (9, 7 + bob)).Poly(rock.Light, (11, 3 + bob), (18, 3 + bob), (11, 7 + bob), (9, 7 + bob)).Rect(11, 7 + bob, 11, 2, rock.Dark));
        c.Rect(12, 9 + bob, 3, 2, "40e8d0").Rect(18, 9 + bob, 3, 2, "40e8d0").Px(12, 9 + bob, "e8fffc").Px(18, 9 + bob, "e8fffc");
        c.Poly("40d8c8", (16, 16 + bob), (19, 19 + bob), (16, 23 + bob), (13, 19 + bob)).Line(16, 17 + bob, 14, 19 + bob, "d0fff8");
        c.Ball(7, 9 + bob, 4, 2, moss).Ball(23, 9 + bob, 3, 1.8f, moss).Ball(16, 3 + bob, 4, 1.8f, moss);
        c.Rect(5, 11 + bob, 1, 3, moss.Mid).Rect(19, 4 + bob, 1, 2, moss.Mid);
    }

    private static void Enemies()
    {
        Add("enemy_slime", Frames(16, 16, Slime));
        Add("enemy_bat", Frames(16, 16, Bat));
        Add("enemy_skeleton", Frames(16, 24, Skeleton));
        Add("enemy_boar", Frames(24, 16, Boar));
        Add("enemy_wisp", Frames(16, 16, Wisp));
        Add("enemy_golem", Frames(32, 32, Golem));
        Add("enemy_spider", Frames(16, 16, Spider));
        Add("enemy_sporeling", Frames(16, 16, Sporeling));
        Add("enemy_ghost", Frames(16, 24, Ghost));
        Add("enemy_crab", Frames(16, 16, Crab));
    }

    private static void Effects()
    {
        Canvas slash = New(24, 24);
        for (int y = 0; y < 24; y++)
        {
            for (int x = 0; x < 24; x++)
            {
                float dx = x + 0.5f - 10;
                float dy = y + 0.5f - 12;
                float outer = MathF.Sqrt((dx * dx) + (dy * dy));
                float ix = x + 0.5f - 5;
                float inner = MathF.Sqrt((ix * ix) + (dy * dy));
                if (outer > 11.5f || inner < 11.5f)
                {
                    continue;
                }

                int alpha = (int)Math.Clamp(255 - (MathF.Abs(dy) * 14), 80, 255);
                slash.Px(x, y, outer > 9.5f ? Rgba.Hex("ffffff", alpha) : outer > 8 ? Rgba.Hex("dcf0ff", alpha) : Rgba.Hex("a0d0f8", alpha * 3 / 4));
            }
        }

        slash.Line(9, 3, 13, 4, Rgba.Hex("ffffff", 120)).Line(9, 20, 13, 19, Rgba.Hex("ffffff", 120));
        Add("fx_slash", slash);

        Canvas hit = New(16, 16);
        hit.Poly("f89830", (8, 0), (10, 5), (15, 3), (12, 8), (16, 12), (10, 11), (8, 16), (6, 11), (0, 12), (4, 8), (1, 3), (6, 5));
        hit.Poly("fce050", (8, 3), (10, 6), (13, 8), (10, 10), (8, 13), (6, 10), (3, 8), (6, 6));
        hit.Ellipse(8, 8, 2.6f, 2.6f, "ffffff");
        Add("fx_hit", hit);

        Add("fx_leaf", New(8, 8).Stamp(0, 0, P, "........", "....GGG.", "..GGGgg.", ".GGGgGg.", ".GGgGgf.", ".Ggggf..", ".vfff...", "v......."));
        Add("fx_chip", New(8, 8).Stamp(0, 0, P, "........", "...SS...", "..SSSs..", ".SSSsss.", ".Sssstt.", "..sstt..", "...tt...", "........").Outline());

        string[] heart = [".11..11.", "13211221", "13222221", "12222221", ".122221.", "..1221..", "...11...", "........"];
        Add("heart", New(8, 8).Stamp(0, 0, With(('1', "7c1c34"), ('2', "e83c54"), ('3', "ffb4bc")), heart));
        Add("heart_empty", New(8, 8).Stamp(0, 0, With(('1', "5c3c4c"), ('2', Rgba.Hex("a08c94", 150)), ('3', Rgba.Hex("c8b8bc", 170))), heart));
        Add("exclaim", New(8, 16).Stamp(0, 0, With(('1', "5c3018"), ('2', "fcd430"), ('3', "fff8a0"), ('4', "e89820")),
            "........", "..1111..", ".132241.", ".132241.", ".132241.", ".132241.", ".132241.", "..1241..", "..1241..", "...11...", "........", "..1111..", ".132241.", ".122441.", "..1111..", "........"));
        Add("bobber", New(8, 8).Stamp(0, 0, With(('1', "5c1c2c"), ('2', "e8443c"), ('3', "ff9c88"), ('4', "f4f0e4"), ('5', "b8b0b8")), "...11...", "..1331..", ".132221.", ".122221.", ".144451.", ".144551.", "..1551..", "...11..."));
        Add("shadow", New(16, 6).Ellipse(8, 3, 8, 3, Rgba.Hex("180c20", 34)).Ellipse(8, 3, 6.6f, 2.4f, Rgba.Hex("180c20", 38)).Ellipse(8, 3, 4.4f, 1.6f, Rgba.Hex("180c20", 44)));
        Add("shadow_tree", SoftEllipse(48, 16));
        Add("shadow_bush", SoftEllipse(30, 10));
        Add("shadow_rock", SoftEllipse(20, 8));
        Add("shadow_pole", SoftEllipse(24, 6));
        Add("shadow_house", SoftBlock());

        Canvas cursor = New(16, 16);
        foreach ((int x, int y, int sx, int sy) in new[] { (0, 0, 1, 1), (15, 0, -1, 1), (0, 15, 1, -1), (15, 15, -1, -1) })
        {
            for (int i = 0; i < 5; i++)
            {
                cursor.Px(x + (sx * i), y, "5c3018").Px(x, y + (sy * i), "5c3018");
            }

            for (int i = 1; i < 5; i++)
            {
                cursor.Px(x + (sx * i), y + sy, i == 4 ? "5c3018" : "ffe468").Px(x + sx, y + (sy * i), i == 4 ? "5c3018" : "ffe468");
            }

            cursor.Px(x + sx, y + sy, "fffbd0");
        }

        Add("cursor", cursor);
        Add("sleep_z", New(8, 8).Stamp(0, 0, With(('1', "2c3c6c"), ('2', "c8e4ff")), "1111111.", "1222221.", "111121..", "..121...", ".121111.", "1222221.", "1111111.", "........"));
    }
}

static partial class Art
{
    // Item art is drawn in a 14x14 area and outlined to fill the 16x16 icon.
    private static void Item(string name, Dictionary<char, Rgba> palette, params string[] rows) => Add($"item_{name}", New(16, 16).Stamp(1, 1, palette, rows).Outline());

    private static void Item(string name, params string[] rows) => Item(name, P, rows);

    private static void Tools()
    {
        (string Suffix, Rgba Light, Rgba Mid, Rgba Dark)[] tiers =
        [
            ("", "bcac98", "908070", "645450"),
            ("_1", "ffb478", "dc7840", "9c482c"),
            ("_2", "f4f8ff", "b0bcd0", "68708c"),
            ("_3", "fff490", "f4c430", "b87c1c"),
        ];
        foreach ((string suffix, Rgba light, Rgba mid, Rgba dark) in tiers)
        {
            Dictionary<char, Rgba> t = With(('1', light), ('2', mid), ('3', dark));
            Item($"hoe{suffix}", t,
                "..............",
                ".....1111.....",
                "...11222233...",
                "..1222233wWv..",
                "..1223...wWv..",
                "..123...wWv...",
                "..33...wWv....",
                "......wWv.....",
                ".....wWv......",
                "....wWv.......",
                "...wWv........",
                "..wWv.........",
                ".wWv..........",
                ".vv...........");
            Item($"watering_can{suffix}", t,
                "..............",
                "......2222....",
                ".....2....2...",
                "....1......3..",
                "1..111111113..",
                "11.12222222333",
                ".1.1222222232.",
                "..3122112223.3",
                "...12122122332",
                "...1222222233.",
                "...122222223..",
                "...122222223..",
                "....3333333...",
                "..............");
            Item($"axe{suffix}", t,
                "..............",
                ".......11.....",
                "......122.....",
                ".....12222wW..",
                "....122222Wv2.",
                "....1222wWv23.",
                "....1223Wv.3..",
                ".....33wWv....",
                "......wWv.....",
                ".....wWv......",
                "....wWv.......",
                "...wWv........",
                "..wWv.........",
                "..vv..........");
            Item($"pickaxe{suffix}", t,
                "...11111......",
                "..11222222....",
                "......33222...",
                "........3wW22.",
                "........wWv22.",
                ".......wWv.22.",
                "......wWv..23.",
                ".....wWv...23.",
                "....wWv....3..",
                "...wWv........",
                "..wWv.........",
                ".wWv..........",
                "wWv...........",
                "vv............");
            Item($"rod{suffix}", t,
                "............12",
                "...........wvc",
                "..........wv.c",
                ".........wv..c",
                "........wv...c",
                ".......wv....c",
                "......wv.....c",
                ".....wv......c",
                "..11wv.......c",
                ".1223........c",
                ".1233.......c.",
                "..3Wv......rR.",
                "..Wv.......rr.",
                ".Wv........ee.");
            // A gold blade needs a ruby guard to stay apart from it.
            if (suffix == "_3")
            {
                t = With(('1', light), ('2', mid), ('3', dark), ('u', "8e2c38"), ('y', "ee5a48"));
            }

            Item($"sword{suffix}", t,
                "............11",
                "...........112",
                "..........1123",
                ".........1123.",
                "........1123..",
                ".......1123...",
                "..u...1123....",
                "..uy.1123.....",
                "...yy123......",
                "....yy3.......",
                "...wvyyu......",
                "..wWv.uu......",
                ".wWv..........",
                "uy............");
        }
    }

    private static void Produce16()
    {
        Item("parsnip",
            "......G..G....",
            ".....Gg.Gg....",
            "..G..gGgg.....",
            "...gG.gg......",
            ".....fgfAA....",
            "....AAAAAAa...",
            "....AAAAAaz...",
            "...AAAAAaaz...",
            "...AAzAaaz....",
            "..AAAAaaz.....",
            "..AAaaaz......",
            "..AazzA.......",
            ".Aaz..........",
            ".z............");
        Item("potato",
            "..............",
            "..............",
            ".....AAAA.....",
            "...AAaaaaaa...",
            "..AAaaazaaaa..",
            ".AAaaaaaaaaaz.",
            ".AaazaaaaaAaz.",
            ".Aaaaaaaaaaaz.",
            ".aaaaaazaaazz.",
            "..aaAaaaaazz..",
            "...zaaaazzz...",
            ".....zzzz.....",
            "..............",
            "..............");
        Item("cauliflower",
            "..............",
            ".....ee.ee....",
            "...eeEEeEEee..",
            "..eEEeeeeeEee.",
            "..eeeceEEecee.",
            ".GeEEeeeeeeecG",
            ".GGeeecEEcceGG",
            ".GgceceeeecgGg",
            "..GggccccggGg.",
            "..gGGggggGGgg.",
            "...ggGggGgff..",
            "....fggggf....",
            ".....ffff.....",
            "..............");
        Item("wheat",
            "...y..Y.......",
            "..yYy.yY..y...",
            "..yYu.Yyu.Yy..",
            "...Yy..Yy.yYu.",
            "..yYu..yYuYy..",
            "...Yu..Yu.yYu.",
            "....u..u.Yyu..",
            "....yu.u.u....",
            ".....uyuu.....",
            ".....rrrr.....",
            ".....yuyu.....",
            "....yu.u.u....",
            "...yu..y..u...",
            "..............");
        Item("strawberry",
            "..............",
            "......g.......",
            "...gG.gg.Gg...",
            "....gGgGGg....",
            "..RRrggggrrr..",
            ".RRrYrrrrYrrq.",
            ".RrrrrrYrrrrq.",
            ".rrYrrrrrrYrq.",
            "..rrrrYrrrrq..",
            "..qrrrrrrYq...",
            "...qrYrrrq....",
            "....qrrrq.....",
            ".....qqq......",
            "..............");
        Item("tomato",
            "..............",
            "......f.......",
            "..GG..g.......",
            "...ggGgGGg....",
            "..RRrggggrrr..",
            ".RERrrgrgrrrr.",
            ".REJRrrrrrrrq.",
            ".RRrrrrrrrrrq.",
            ".rrrrrrrrrrqq.",
            ".rrrrrrrrrrqq.",
            "..qrrrrrrrqq..",
            "...qqqqqqqq...",
            "..............",
            "..............");
        Item("blueberry",
            "..............",
            ".......gG.....",
            ".....GgG......",
            "....BBbg......",
            "...BEbbbdBBb..",
            "...BbbbdBEbbd.",
            "...bbddbBbkbd.",
            "..BBbdddbbbbd.",
            ".BEbbbd.dbbdd.",
            ".Bbbkbbd.ddd..",
            ".bbbbbdd......",
            "..bbbdd.......",
            "...ddd........",
            "..............");
        Item("corn",
            ".......ee.....",
            "......YyYy....",
            ".....YyuyY....",
            ".....yYyYyu...",
            "....YyuyuyG...",
            "..G.yYyYyuGg..",
            "..gGuyuyuyGg..",
            "..gGYyYyuGgg..",
            "..gGGuyuGggf..",
            "..fgGGuyGgf...",
            "...fgGGGgf....",
            "....fggff.....",
            ".....ff.......",
            "..............");
        Item("pumpkin",
            "..............",
            "......fg......",
            ".......gf.....",
            "...OOOoggOoo..",
            "..OOooOOOopop.",
            ".OOpoOOOoopop.",
            ".OopOOooopoopp",
            ".OopOooooopopp",
            ".OopooooooPopp",
            ".oopooooooPopp",
            "..opooooooopp.",
            "...pppppppppp.",
            ".....pp.pp....",
            "..............");
        Item("winterroot",
            "......X.......",
            "...x..X..x....",
            "....x.x.x.....",
            ".....xxx......",
            "....EEeeBB....",
            "...EEeeBBBb...",
            "...EeeBBBbb...",
            "...eeBBBbbd...",
            "....eBBbbd....",
            "....BBbbdd....",
            ".....Bbdd.....",
            "......bd..B...",
            "......d.......",
            "..............");
    }

    // A paper packet with a small emblem of the crop.
    private static void Seeds()
    {
        Dictionary<string, string[]> emblems = new()
        {
            ["parsnip"] = ["..gGg.", "...g..", ".AAAz.", ".AAaz.", "..Az..", "..z..."],
            ["potato"] = ["......", ".zzz..", "zlLLz.", "zLlLLz", ".zLLlz", "..zzz."],
            ["cauliflower"] = [".cEEc.", "cEeEEc", "GeEeeG", "GgeegG", ".gGGg.", "......"],
            ["wheat"] = [".u..u.", "uyuuyu", ".uyyu.", "..uu..", ".uyyu.", "..uu.."],
            ["strawberry"] = [".gggg.", "rRggrr", "rrYrrr", ".rrrY.", ".rYrr.", "..rr.."],
            ["tomato"] = ["..gg..", ".rggr.", "rRRrrr", "rRrrrr", "rrrrrq", ".qqqq."],
            ["blueberry"] = ["...g..", "..bg..", ".bBbbb", ".bbbBb", "bBbbbd", "bbd.d."],
            ["corn"] = ["..yY..", ".yuYy.", "gYyuyg", "gyuYyg", ".gyyg.", "..gg.."],
            ["pumpkin"] = ["...f..", "..f...", "oOooop", "OpOopo", "opoopp", ".pppp."],
            ["winterroot"] = ["x.x.x.", ".xxx..", ".eBBb.", ".BBbd.", "..bd..", "..d..."],
            ["radish"] = [".g.gG.", "..gg..", ".JjjJ.", "Jjjjjq", ".qeeq.", "..e..."],
            ["melon"] = ["..f...", ".GGgg.", "GgGgGf", "GgGgGf", "gGgGgf", ".gfgf."],
            ["pepper"] = ["...l..", "..ll..", ".GGfG.", "GGfGgf", "GgfGgf", ".gf.f."],
            ["eggplant"] = ["...gg.", "..ggg.", "..hHg.", ".hHhi.", "hHhhi.", ".iii.."],
            ["cranberry"] = ["..g...", ".g.gg.", "rR..rR", "rr.grr", "..rR..", "..rr.."],
            ["grape"] = ["..vG..", ".hHhH.", "hHhHhi", ".ihHi.", "..hi..", "..i..."],
            ["frost_cabbage"] = [".XxxX.", "XxEExx", "xEXXEx", "xXEEXb", ".xxxb.", "..E..."],
            ["garlic"] = ["..z...", "..e...", ".eEee.", "eEeheh", "eEehec", ".cccc."],
            ["carrot"] = [".g.Gg.", "..gg..", ".OOop.", ".Oop..", ".op...", ".p...."],
            ["sunflower"] = [".yyyy.", "yYllYy", "ylLllu", "yllllu", "uyyyyu", ".uuuu."],
            ["onion"] = ["..Gg..", "..AA..", ".AOOo.", "AOAOop", "oOOoop", ".pppp."],
            ["beet"] = [".G..G.", "..qg..", ".jqqq.", "jqqqqi", ".qqqi.", "...i.."],
            ["kale"] = [".GgGg.", "GgGggf", "gGfgGf", ".ggfg.", "..GG..", "..G..."],
        };
        foreach (string id in CropIds)
        {
            SeedPacket(id, emblems[id]);
        }
    }

    private static void SeedPacket(string id, string[] emblem)
    {
        Canvas c = New(16, 16);
        c.Rect(3, 1, 10, 14, "e8c890").Rect(3, 1, 10, 3, "c49860").Rect(3, 4, 10, 1, "f8e0b0").Rect(3, 4, 1, 11, "f8e0b0").Rect(12, 4, 1, 11, "c49860").Rect(3, 14, 10, 1, "c49860");
        for (int x = 4; x < 12; x += 2)
        {
            c.Px(x, 2, "e8c890");
        }

        c.Rect(4, 5, 8, 8, "fff4d8");
        c.Stamp(5, 6, P, emblem);
        Add($"item_{id}_seeds", c.Outline());
    }

    private static void Resources()
    {
        Item("wood",
            "..............",
            "..............",
            "....LLLLLLL...",
            "...AAaLLLLLL..",
            "..AazaAlllll..",
            "..AazaAllLLl..",
            "...AaaAlllll..",
            "..LLLLLLLvvv..",
            ".AAaLLLLLLL...",
            "AazaAlllllll..",
            "AazaAllllLLl..",
            ".AaaAllllllv..",
            "..vvvvvvvvv...",
            "..............");
        Item("stone",
            "..............",
            "..............",
            "......SSSS....",
            ".....SSSSss...",
            "....SSSsssst..",
            "...sSssssstt..",
            "..SSSsssstttt.",
            ".SSSSstttttt..",
            ".SSSssst.SSs..",
            ".SssssttSSsst.",
            ".sssstttSsstt.",
            "..tttt..ttttt.",
            "..............",
            "..............");
        Item("fiber",
            "..G...G....G..",
            "..gG..Gg..Gg..",
            "...gG.gG.Gg...",
            "...fgGgGgGg...",
            "....fgGgGg....",
            ".....AAAAa....",
            ".....aaaaz....",
            "....gGfGgG....",
            "...gGgfGgGg...",
            "...Gg.fG..gG..",
            "..Gg..fG...gG.",
            "..g...f.....g.",
            "..............",
            "..............");
        Item("sap",
            "..............",
            "......O.......",
            "......O.......",
            ".....OOo......",
            ".....OOo......",
            "....OEOoo.....",
            "...OEOOooo....",
            "...OEOOooop...",
            "..OOOOOooop...",
            "..OOOOoooop...",
            "..oOOoooopp...",
            "...ooooopp....",
            ".....pppp.....",
            "..............");
        Dictionary<char, Rgba> coal = With(('1', "787088"), ('2', "484458"), ('3', "2c2838"));
        Item("coal", coal,
            "..............",
            "..............",
            ".....1122.....",
            "....1E22223...",
            "...112222333..",
            "..11222112233.",
            "..12223122333.",
            ".112232222333.",
            ".1E2222221233.",
            ".122222223333.",
            "..3222233333..",
            "...3333333....",
            "..............",
            "..............");
        string[] ore =
        [
            "..............",
            "..............",
            "......SSS.....",
            "....SS12Ssst..",
            "...Ss1223sst..",
            "..Sss2233sstt.",
            "..Sssss3sstt..",
            ".SS12sssss12t.",
            ".S1223ss1223t.",
            ".ss233ss2233t.",
            ".sssss12ss3tt.",
            "..tttt23ttt...",
            "..............",
            "..............",
        ];
        string[] bar =
        [
            "..............",
            "..............",
            "..............",
            "....11111111..",
            "...1EE1111122.",
            "..1E111111223.",
            ".222222222233.",
            ".2E22222222333",
            ".222222222233.",
            ".22222222223..",
            ".3333333333...",
            "..............",
            "..............",
            "..............",
        ];
        foreach ((string name, Rgba light, Rgba mid, Rgba dark) in new (string, Rgba, Rgba, Rgba)[]
        {
            ("copper", "ffb478", "dc7840", "9c482c"), ("iron", "fff4e4", "d4bcac", "92786c"), ("gold", "fff490", "f4c430", "b87c1c"),
        })
        {
            Dictionary<char, Rgba> metal = With(('1', light), ('2', mid), ('3', dark));
            Item($"{name}_ore", metal, ore);
            Dictionary<char, Rgba> ingot = name == "iron" ? With(('1', "f4f8ff"), ('2', "b0bcd0"), ('3', "68708c")) : metal;
            Item($"{name}_bar", ingot, bar);
        }

        Item("crystal",
            "..............",
            "......X.......",
            ".....XXx......",
            ".....XXx......",
            "..H..EXx...B..",
            ".HHh.EXx..BBb.",
            ".HHh.XXx..Bbb.",
            "..HhhXXx.Bbd..",
            "..HHhXXxBBbd..",
            "...HhXXxBbd...",
            "..ssHXXxbdss..",
            ".SsssssssssSt.",
            "..tttttttttt..",
            "..............");
        Item("slime_gel",
            "..............",
            "..............",
            "..............",
            ".....GGGG.....",
            "...GGEEGGgg...",
            "..GGEGGGGggg..",
            "..GEGGGGGGgg..",
            ".GGGGGGGGgggg.",
            ".GGGGGGGggggf.",
            ".gGGGGggggggf.",
            "..ggggggggff..",
            "....ffffff....",
            "..............",
            "..............");
        Item("bat_wing",
            "..............",
            "..i...........",
            "..hHHHH.......",
            "..ihhhHHHH....",
            "...ihhhhhHHH..",
            "...hihhhhhhHH.",
            "...hhihhhhhhh.",
            "..hhhhiihhhhh.",
            "..hhhh.hiihhi.",
            "..hh.h..h.hii.",
            "..h.........h.",
            "..............",
            "..............",
            "..............");
        Item("bone",
            "..............",
            ".........ee...",
            "........eEEe..",
            "........eEeee.",
            ".......eEeeec.",
            "......eEec.c..",
            ".....eEec.....",
            "....eEec......",
            "..eeEec.......",
            ".eEEeec.......",
            ".eeeec........",
            "..ceec........",
            "...cc.........",
            "..............");
        Item("wisp_dust",
            ".......X......",
            "......XEX.....",
            "...B...X......",
            "..BEB.....x...",
            "...B...x......",
            "......XX...B..",
            "....XXEXxx....",
            "...XEEXXxxb...",
            "..XEXXXxxxbb..",
            ".XEXXXxxxbbbb.",
            ".xXXxxxxbbbbd.",
            "..bbbbbbbbdd..",
            "..............",
            "..............");
        Item("golem_core",
            "..............",
            "....ssssss....",
            "..sSSsXXsstt..",
            "..SSsXXxxstt..",
            ".sSsXEXxxxstt.",
            ".ssXEXXxxxxst.",
            ".sXXXXxxxxxxt.",
            ".sxXXxxxxxbbt.",
            ".ssxxxxxxbbtt.",
            ".tssxxxxbbstt.",
            "..ttsxbbsstt..",
            "..ttttsstttt..",
            "....tttttt....",
            "..............");
        Item("boar_hide",
            "..............",
            ".ll.......ll..",
            ".lLll...llLl..",
            "..lLLLllLLLl..",
            "...LLWLLLLl...",
            "...LWWLvLLl...",
            "...LWLLLvLl...",
            "..lLLLLvLLLl..",
            "..LLLvLLLLLl..",
            ".lLLLLLLvLLLl.",
            ".lLll.lLl.lLl.",
            ".ll...vv...ll.",
            "..............",
            "..............");
    }

    private static void Forage()
    {
        Item("wild_mushroom",
            "..............",
            ".....llll.....",
            "...llLLLLll...",
            "..lLWWLLLLLl..",
            ".lLWELLLLELLl.",
            ".LLLLLELLLLLv.",
            ".vLLLLLLLLLvv.",
            "..vvvvvvvvvv..",
            "....AAAaa.....",
            "....AAaaa..ll.",
            "....AAaaz.lWLl",
            "...AAAaazz.Aa.",
            "...zaaazz..Az.",
            "..............");
        Item("daffodil",
            ".....YY.......",
            "....YYYy......",
            ".YY.YYYy.YY...",
            ".YYYyooyYYYy..",
            "..YYoOOoYYy...",
            "...yoOOoyy....",
            ".YYYyooyYYY...",
            ".YYy.YY.yYy...",
            ".....YYy......",
            "......gu......",
            "..G...g.......",
            "..Gg..g..G....",
            "...gG.g.Gg....",
            "....gggg......");
        Item("blackberry",
            "..............",
            "........GGg...",
            ".......gGg....",
            "...g...g......",
            "...Gg.g.......",
            "....hHhhh.....",
            "...hHihHih....",
            "...ihhiihhh...",
            "..hHiihHihHi..",
            "..ihhhHihhii..",
            "...iihhiiii...",
            "....hHhiii....",
            ".....iii......",
            "..............");
        Item("mint_herb",
            "......XX......",
            ".....XxxX.....",
            "..XX.XxxX.....",
            ".XxxXXgx..XX..",
            ".XxxxxgXXXxxX.",
            "..XXxxgxxxxxX.",
            "......gxxxXX..",
            "..XXX.g.......",
            ".XxxxXg..XXX..",
            ".XxxxxgXXxxX..",
            "..XXXXgxxXX...",
            "......g.......",
            "......f.......",
            "..............");
        Item("glowcap",
            "..E...........",
            "......XXXX....",
            "....XXEEXxxx..",
            "...XEEXXXXxxx.",
            "...XXXXXEXxxb.",
            "..xxxXXxxxxbb.",
            "...bbbbbbbbb..",
            ".XX...eec.....",
            "XEXx..eec..E..",
            "xxxxx.eec.....",
            ".bbb..eec.....",
            "..ec.eeecc....",
            "..ec.eecccc...",
            "..............");
        Item("snow_flower",
            "..............",
            "......EE......",
            "..B...EE...B..",
            "..BE..BB..EB..",
            "...BEEBBEEB...",
            "....BEEEEB....",
            ".EEBBEyyEBBEE.",
            ".EEBBEyyEBBEE.",
            "....BEEEEB....",
            "...BEEBBEEB...",
            "..BE..BB..EB..",
            "..B...EE...B..",
            "......EE......",
            "..............");
        Item("shell",
            "..............",
            "..............",
            ".....JJJJ.....",
            "...JJjJJjJJ...",
            "..JJjJJJJjJJ..",
            ".JJjJJjjJJjJJ.",
            ".JjJJjJJjJJjJ.",
            ".jJJjJJJJjJJj.",
            "..JjJJjjJJjJ..",
            "...jJjJJjJj...",
            "....jjJJjj....",
            "....AAaaAA....",
            "....aa..aa....",
            "..............");
    }

    private static void Fish()
    {
        // 1 belly, 2 body, 3 back, 4 fins, 5 markings.
        string[] common =
        [
            "..............",
            "..............",
            "..............",
            ".......44.....",
            "4....33344....",
            "44..3333333...",
            "442322222223..",
            ".4422522522k2.",
            ".442222222222.",
            "442111111112..",
            "44..1111411...",
            "4.....44......",
            "..............",
            "..............",
        ];
        Dictionary<char, Rgba> Colors(Rgba belly, Rgba body, Rgba back, Rgba fin, Rgba mark) => With(('1', belly), ('2', body), ('3', back), ('4', fin), ('5', mark));
        Item("carp", Colors("e8d498", "b49448", "7c6430", "c87834", "d4b868"), common);
        Item("trout", Colors("f0e8d8", "a0b08c", "5c7458", "8c9468", "e86c80"), common);
        Item("salmon", Colors("ffd8c8", "f08468", "6c7c90", "c85c58", "ffac90"), common);
        Item("bass", Colors("e4e4b0", "6c9c48", "3c6038", "587838", "2c4830"), common);
        Item("icefish", Colors("ffffff", "b8e8f8", "70b4e0", "88d0f0", "e8fcff"), common);
        Item("cave_fish", Colors("f8e4e4", "e0bcc4", "b48ca4", "c8a0b4", "f0d4d8"),
            "..............",
            "..............",
            "..............",
            "..............",
            "4.....444.....",
            "44...333333...",
            ".4422252222223",
            "..442225222222",
            ".4422111111112",
            "44...1111111..",
            "4......44.....",
            "..............",
            "..............",
            "..............");
        Item("sunfish", Colors("fcec80", "f4ac30", "c46c24", "e8702c", "48b0c0"),
            "..............",
            "......444.....",
            ".....44444....",
            "....3333333...",
            "4..332222223..",
            "44322222222k2.",
            ".4225225222222",
            ".4422252225222",
            "44211111111112",
            "4..111111111..",
            "....1111111...",
            ".....444......",
            "..............",
            "..............");
        Item("catfish", Colors("d8ccb8", "7c7488", "4c4660", "5c546c", "9c94a4"),
            "..............",
            "..............",
            "..............",
            "......44......",
            "4....3333333..",
            "44..333333333.",
            "442222222222k2",
            ".4422522222222",
            "44.11111111222",
            "4...111111.5.5",
            "......44...5.5",
            "..........5...",
            "..............",
            "..............");
        Item("eel", Colors("c8c070", "6c7c3c", "44542c", "8c9448", "a0a850"),
            "..............",
            ".........3333.",
            "........33222.",
            "........322k2.",
            "........2222..",
            "........221...",
            "..333...221...",
            ".33223..221...",
            ".322223.221...",
            ".221.222221...",
            "42....2211....",
            "44.....11.....",
            "4.............",
            "..............");
        Item("legend_fish", Colors("fff8b0", "fcc828", "d46c1c", "e8443c", "ffffff"),
            "..............",
            "......4.4.4...",
            "......44444...",
            "4....333333...",
            "44..33333333..",
            "444322222222..",
            ".4442525252k2.",
            "..44222222222.",
            ".44421111111..",
            "444.11111111..",
            "44....4441....",
            "4......44.....",
            "..5...........",
            "..........5...");
        Item("old_boot",
            "..............",
            "...zzzzzz.....",
            "...LkkkkL.....",
            "...LWLLLv.....",
            "...LWLLev.....",
            "...LWLLLv.....",
            "...LWLLevv....",
            "...LWLLLLLv...",
            "..lLWLLLLLLLv.",
            "..LLLLLLLLWWLv",
            "..LLLLLLLLLLvv",
            "..kkkkkkkkkkkk",
            "..kk..kk..kk..",
            "..............");
    }

    private static void Food()
    {
        Item("bread",
            "..............",
            "..............",
            "..............",
            "....OOOOOOo...",
            "..OOOOOOOOOoo.",
            ".OOAOOAOOAoopp",
            ".OAOOAOOAOoopp",
            ".OOOOOOOOooopp",
            ".oooooooooopp.",
            ".AAAAAAAaaaz..",
            "..zzzzzzzzz...",
            "..............",
            "..............",
            "..............");
        Item("mushroom_soup",
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...AAAAAAAA...",
            ".AAAlAAAzAAAA.",
            ".AzLEzAAlLEzA.",
            ".bBaAAzaAAaAb.",
            ".bBBbbbbbbbbd.",
            "..BeBbbbbbbd..",
            "..bBbbbbbbdd..",
            "...bbbbbbdd...",
            "....dddddd....",
            "..............");
        Item("fish_stew",
            "....c...c.....",
            "...c...c......",
            "....c...c.....",
            "..........SS..",
            "...oooooooSs..",
            ".ooOoeeooOoooo",
            ".orgoeEeorrgo.",
            ".LoooooOoooooL",
            ".LWWLLLLLLLLv.",
            "..LWLLLLLLLv..",
            "..LLLLLLLLvv..",
            "...LLLLLLvv...",
            "....vvvvvv....",
            "..............");
        Item("berry_tart",
            "..............",
            "..............",
            "......g.......",
            "....hHrRhH....",
            "...rRhirrhir..",
            "..hHrrhHrRrhH.",
            ".AhirrhirrhirA",
            ".AAAAAAAAAAAAz",
            ".OaOaOaOaOaOp.",
            "..aOaOaOaOaz..",
            "...zzzzzzzz...",
            "..............",
            "..............",
            "..............");
        Item("salad",
            "..............",
            "..............",
            ".....G..GG....",
            "...GGGgGGgG...",
            "..GgRrGGgggG..",
            ".GGgrqGyYGRrG.",
            ".GgGGgGyyGrqg.",
            ".WWWWWWWWWWWW.",
            ".wWWwwwwwwwwv.",
            "..wWwwwwwwwv..",
            "..wwwwwwwwvv..",
            "...vvvvvvvv...",
            "..............",
            "..............");
        Item("pumpkin_pie",
            "..............",
            "..............",
            "......eE......",
            ".....eEEc.....",
            "...OOOeeooo...",
            "..OOoooooooo..",
            ".AooooooooopA.",
            ".AAoooooooAAz.",
            ".aAAAAAAAAAaz.",
            "..aaaaaaaaaz..",
            "...zzzzzzzz...",
            "..............",
            "..............",
            "..............");
        string[] potion =
        [
            ".....llll.....",
            ".....WLLv.....",
            "....cEEEec....",
            ".....eXXe.....",
            ".....e..e.....",
            "....e1111e....",
            "...e111111e...",
            "..e12E22222e..",
            "..e1EE22222e..",
            "..e1E222223e..",
            "..e22222233e..",
            "...e223333e...",
            "....cccccc....",
            "..............",
        ];
        Item("health_potion", With(('1', "ff8c84"), ('2', "e43444"), ('3', "9c1c40"), ('X', "e8f4f8")), potion);
        Item("energy_tonic",
            With(('1', "d8fc78"), ('2', "7cd034"), ('3', "3c8c30")),
            "......ll......",
            "......WL......",
            ".....cEec.....",
            ".....e11e.....",
            ".....e11e.....",
            "....e1111e....",
            "....e2E22e....",
            "....eAAAAe....",
            "....eAyuAe....",
            "....eAuyAe....",
            "....eAAAAe....",
            "....e2223e....",
            ".....cccc.....",
            "..............");
    }

    // Placeables reuse the world sprite where it fits; tall or wide ones get a small drawing.
    private static void Placeables()
    {
        Add("item_fence", New(16, 16).Stamp(1, 1, P,
            "..............",
            "..A........A..",
            ".AWw......AWw.",
            ".WWw......WWw.",
            "AAAAAAAAAAAAAA",
            "zWWzzzzzzzzWWz",
            ".WWw......WWw.",
            "AAAAAAAAAAAAAA",
            "zWWzzzzzzzzWWz",
            ".WWw......WWw.",
            ".WWw......WWw.",
            ".vvv......vvv.").Outline());
        Add("item_chest", Chest());
        Add("item_sprinkler", Sprinkler());
        Add("item_workbench", Workbench());
        Add("item_path_stone", PathStone());
        Add("item_flower_pot", FlowerPot());
        Add("item_campfire", Campfire());
        Item("scarecrow",
            ".....YYy......",
            "....YYyyu.....",
            "....rrrrr.....",
            "..YYyyyyyyu...",
            "....AAAAa.....",
            "....AkAka.....",
            "....AAoAa.....",
            ".wwrrRrrrrww..",
            ".y.rrRrrrr.y..",
            "y.y.rrRrr.y.y.",
            "....rqrqr.....",
            "......w.......",
            "......w.......",
            "......v.......");
        Item("furnace",
            "........SSt...",
            "........Sst...",
            "....SSSSsst...",
            "...SSssssstt..",
            "..SSsssssssst.",
            "..SsskkkkssSt.",
            "..SskkkkkksSt.",
            "..SskkOOkkstt.",
            "..SskoYYokstt.",
            "..SskoOOokstt.",
            "..SSSSSSSSSst.",
            ".ssssssssssstt",
            ".tttttttttttt.",
            "..............");
        Item("torch",
            "......Y.......",
            ".....yY.......",
            ".....OYy......",
            "....oOYYo.....",
            "....oOYYo.....",
            "....roOOr.....",
            ".....rrr......",
            ".....LzL......",
            ".....lll......",
            "......Ww......",
            "......Ww......",
            "......Ww......",
            "......Ww......",
            "......vv......");
        Item("bench",
            "..............",
            "..............",
            ".AAAAAAAAAAAA.",
            ".WWWWWWWWWWWz.",
            ".v..........v.",
            ".AAAAAAAAAAAA.",
            ".WWWWWWWWWWWz.",
            ".v..........v.",
            "AAAAAAAAAAAAAA",
            "zzzzzzzzzzzzzz",
            ".vv........vv.",
            ".vv........vv.",
            "..............",
            "..............");
    }

    private static void Specials()
    {
        Item("bouquet",
            "...JJ..YY.....",
            "..JjyJYyoY....",
            "..JJjJYYYy.HH.",
            "...JJgGyy.HyhH",
            ".EE.gGGg.gHHh.",
            "EyEcgGgGgGgh..",
            ".EEc.gGgGg....",
            "....AAgGAAa...",
            ".....AAAAa....",
            ".....rrrrr....",
            "......AAar....",
            "......Aar.r...",
            ".......a......",
            "..............");
        Item("lantern_pendant",
            "...yu...uy....",
            "..y.......y...",
            "..u.......u...",
            "...y.....y....",
            "....uy.yu.....",
            "......y.......",
            "....uuuuu.....",
            "...yYYYYyu....",
            "....uXEXu.....",
            "....uEEXu.....",
            "....uXXxu.....",
            "...yyyyyuu....",
            ".....uuu......",
            "..............");
        Item("bait",
            "..............",
            "......jj......",
            ".....jJ.j.....",
            ".....j..jj....",
            "..jJjj...j....",
            "..j..j..jJ....",
            "..SSSjSSjSSS..",
            ".SllLljLLllls.",
            "..SSSSSSSSss..",
            "..SbBBbbbbds..",
            "..SbBeebbbds..",
            "..SbBbbbbbds..",
            "..sssssssstt..",
            "..............");
    }

    private static void Items()
    {
        Tools();
        Seeds();
        Produce16();
        Resources();
        Forage();
        Fish();
        Food();
        Placeables();
        Specials();
        Harvest();
        AnimalGoods();
        Artisan();
        Treasures();
        SeaFish();
        WildGoods();
        Dishes();
        KitchenDishes();
    }

    // A tent and a sprout on a grassy rounded tile, drawn at half size and doubled.
    private static Canvas Icon()
    {
        Canvas c = New(64, 64);
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                c.Px(x, y, y < 18 ? "8cccec" : y < 30 ? "ace0f0" : "6aaa45");
            }
        }

        c.Ellipse(14, 36, 24, 11, "4c9448").Ellipse(52, 38, 24, 12, "4c9448").Rect(0, 39, 64, 25, "6aaa45");
        c.Ellipse(13, 12, 7, 4, "ffffff").Ellipse(19, 14, 6, 3.5f, "ffffff").Ellipse(8, 14, 5, 3, "ffffff");
        c.Ellipse(52, 10, 5, 5, "fce478").Ellipse(51, 9, 3, 3, "fff8c8");
        Random rng = Seeded("icon");
        for (int i = 0; i < 70; i++)
        {
            int x = rng.Next(62);
            int y = 42 + rng.Next(20);
            c.Px(x, y, "529139").Px(x + 1, y + 1, "529139").Px(x + 2, y, "86c552");
        }

        c.Ellipse(24, 50, 23, 4, Rgba.Hex("1c3420", 90));
        c.Blit(Tent("d86438"), 0, 12);
        Part(c, l =>
        {
            l.Ellipse(50, 56, 10, 4.5f, "a56c42").Ellipse(49, 54.5f, 8, 3, "b8804c");
        });
        Part(c, l => l.Rect(49, 42, 3, 13, "4c9c3e").Rect(49, 42, 1, 13, "8ccc50"));
        Part(c, l => l.Poly("5cac40", (49, 45), (45, 39), (38, 37), (40, 43), (45, 46)).Poly("98d458", (49, 45), (45, 39), (38, 37), (43, 42)).Line(40, 39, 48, 45, "3c7c34"));
        Part(c, l => l.Poly("7cc448", (51, 43), (54, 35), (62, 32), (61, 40), (56, 44)).Poly("b4e468", (51, 43), (54, 35), (62, 32), (56, 38)).Line(60, 34, 52, 42, "3c7c34"));

        // Round the corners.
        foreach ((int cx, int cy) in new[] { (0, 0), (63, 0), (0, 63), (63, 63) })
        {
            for (int j = 0; j < 8; j++)
            {
                for (int i = 0; i < 8; i++)
                {
                    if (((7.5f - i) * (7.5f - i)) + ((7.5f - j) * (7.5f - j)) > 64)
                    {
                        c.Clear(cx == 0 ? i : cx - i, cy == 0 ? j : cy - j);
                    }
                }
            }
        }

        return c.Scale(2);
    }
}

static partial class Art
{
    // Vertical boards on the rancher's plank walls.
    private static void Boards(Canvas c, string owner, int x, int y, int w, int h, Ramp r)
    {
        if (owner == "orrin")
        {
            Masonry(c, x, y, w, h, r);
            return;
        }

        if (owner != "hazel")
        {
            return;
        }

        for (int i = x + 4; i < x + w - 2; i += 6)
        {
            c.Rect(i, y, 1, h, r.Dark);
            c.Rect(i + 1, y, 1, h, r.Light);
        }
    }

    private static void Wheel(Canvas c, float cx, float cy, float radius)
    {
        Part(c, l =>
        {
            for (int y = (int)(cy - radius) - 1; y <= (int)(cy + radius) + 1; y++)
            {
                for (int x = (int)(cx - radius) - 1; x <= (int)(cx + radius) + 1; x++)
                {
                    float d = MathF.Sqrt(((x + 0.5f - cx) * (x + 0.5f - cx)) + ((y + 0.5f - cy) * (y + 0.5f - cy)));
                    if (d <= radius && d >= radius - 1.8f)
                    {
                        l.Px(x, y, y < cy ? Wood.Light : Wood.Mid);
                    }
                }
            }

            int reach = (int)radius - 2;
            int mx = (int)cx;
            int my = (int)cy;
            l.Line(mx - reach, my, mx + reach, my, PaleWood.Mid).Line(mx, my - reach, mx, my + reach, PaleWood.Mid);
            l.Line(mx - reach + 1, my - reach + 1, mx + reach - 1, my + reach - 1, Wood.Mid).Line(mx - reach + 1, my + reach - 1, mx + reach - 1, my - reach + 1, Wood.Mid);
            l.Rect(mx - 1, my - 1, 3, 3, Iron.Mid).Px(mx - 1, my - 1, Iron.Light);
        });
    }

    private static void HayBale(Canvas c, int x, int y, int w, int h)
    {
        Part(c, l =>
        {
            Ramp hay = new("b4802c", "e4bc48", "fce484");
            l.Box(x, y, w, h, hay);
            for (int i = 1; i < w - 1; i += 3)
            {
                l.Px(x + i, y + 2 + (i % 4), hay.Dark).Px(x + i + 1, y + h - 3 - (i % 3), hay.Light);
            }

            l.Rect(x + (w / 4), y, 1, h, "a8483c").Rect(x + w - 1 - (w / 4), y, 1, h, "a8483c");
        });
    }

    // A horseshoe on the gable, hay bales, a wagon wheel and a paddock rail.
    private static void RanchDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int gable = frame.Emblem;
        Part(c, l =>
        {
            l.Ellipse(center, gable, 6, 6, PaleWood.Mid).Ellipse(center, gable, 5, 5, PaleWood.Light);
        });
        c.Stamp(center - 4, gable - 4, With(('1', "9c9cb0"), ('2', "60607c")),
            "..1111..",
            ".122221.",
            "12....21",
            "12....21",
            "12....21",
            "12....21",
            ".1....1.",
            "22....22");

        if (tier > 1)
        {
            Part(c, l =>
            {
                foreach (int x in new[] { 2, 14, w - 17, w - 5 })
                {
                    l.Rect(x, bottom - 11, 3, 11, PaleWood.Mid).Rect(x, bottom - 11, 1, 11, PaleWood.Light);
                }

                l.Rect(2, bottom - 9, 15, 2, Wood.Light).Rect(2, bottom - 5, 15, 2, Wood.Mid);
                l.Rect(w - 17, bottom - 9, 15, 2, Wood.Light).Rect(w - 17, bottom - 5, 15, 2, Wood.Mid);
            });
        }

        HayBale(c, 4, bottom - 8, 13, 8);
        if (tier > 1)
        {
            HayBale(c, 7, bottom - 14, 11, 7);
        }

        Wheel(c, w - 10, bottom - 6.5f, tier == 1 ? 6.5f : 8);
    }

    private static void Gear(Canvas c, float cx, float cy, float radius, Ramp metal)
    {
        Part(c, l =>
        {
            for (int tooth = 0; tooth < 8; tooth++)
            {
                float angle = tooth * MathF.PI / 4;
                int tx = (int)MathF.Floor(cx + (MathF.Cos(angle) * radius));
                int ty = (int)MathF.Floor(cy + (MathF.Sin(angle) * radius));
                l.Rect(tx - 1, ty - 1, 2, 2, metal.Mid);
            }

            l.Ball(cx, cy, radius - 0.5f, radius - 0.5f, metal);
            l.Ellipse(cx, cy, radius * 0.35f, radius * 0.35f, "3a2434");
        });
    }

    // A great gear on the gable, a copper pipe with steam, a wind vane and a parts crate.
    private static void WorkshopDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        Ramp copper = new("8c4430", "cc7848", "f4b074");
        int gable = frame.Emblem;
        Gear(c, center, gable + 0.5f, 6, Gold);
        if (tier > 1)
        {
            Gear(c, center + 8, gable + 6, 4, Iron);
        }

        int pipe = w - 12;
        int eave = c.H - (tier switch { 1 => 40, 2 => 46, _ => 66 });
        Part(c, l =>
        {
            l.Rect(pipe, eave, 4, bottom - eave, copper.Mid).Rect(pipe, eave, 1, bottom - eave, copper.Light).Rect(pipe + 3, eave, 1, bottom - eave, copper.Dark);
            l.Rect(pipe, eave, 8, 4, copper.Mid).Rect(pipe, eave, 8, 1, copper.Light);
            l.Rect(pipe + 5, eave - 5, 3, 6, copper.Mid).Rect(pipe + 4, eave - 6, 5, 2, copper.Light);
            for (int y = eave + 8; y < bottom - 3; y += 10)
            {
                l.Rect(pipe - 1, y, 6, 2, Iron.Mid).Rect(pipe - 1, y, 6, 1, Iron.Light);
            }
        });
        c.Ellipse(pipe + 6, eave - 10, 3.5f, 3, Rgba.Hex("e0e0e8", 220)).Ellipse(pipe + 9, eave - 14, 3, 2.5f, Rgba.Hex("e8e8f0", 190)).Px(pipe + 5, eave - 11, "ffffff").Px(pipe + 8, eave - 15, "ffffff");

        int vane = tier switch { 1 => 17, 2 => 21, _ => 30 };
        int peak = tier switch { 1 => 6, 2 => 7, _ => 6 };
        Part(c, l => l.Rect(vane, peak, 2, 9, Wood.Mid));
        Part(c, l =>
        {
            l.Poly("ece4d0", (vane, peak), (vane - 5, peak - 5), (vane - 2, peak - 6), (vane + 1, peak - 1));
            l.Poly("ece4d0", (vane + 2, peak), (vane + 7, peak + 4), (vane + 4, peak + 6), (vane + 1, peak + 2));
            l.Poly("d86848", (vane + 1, peak), (vane + 5, peak - 6), (vane + 7, peak - 4), (vane + 2, peak + 1));
            l.Poly("d86848", (vane, peak + 1), (vane - 5, peak + 4), (vane - 3, peak + 6), (vane + 1, peak + 2));
            l.Rect(vane, peak, 2, 2, Iron.Dark);
        });

        Part(c, l =>
        {
            l.Box(5, bottom - 9, 14, 9, PaleWood);
            l.Rect(5, bottom - 5, 14, 1, Wood.Dark).Rect(8, bottom - 9, 1, 9, Wood.Mid).Rect(15, bottom - 9, 1, 9, Wood.Mid);
        });
        Gear(c, 9, bottom - 11, 3.5f, Iron);
        if (tier > 1)
        {
            Part(c, l => l.Line(13, bottom - 10, 17, bottom - 15, Iron.Light).Line(14, bottom - 10, 18, bottom - 15, Iron.Mid).Rect(16, bottom - 17, 4, 3, Iron.Light).Clear(17, bottom - 17));
        }
    }
}

static partial class Art
{
    private static void RancherShoulders(Canvas c, Ramp shirt)
    {
        for (int y = 37; y < 48; y++)
        {
            for (int x = 0; x < 48; x++)
            {
                Rgba at = c.Get(x, y);
                if (at != shirt.Mid && at != shirt.Light && at != shirt.Dark)
                {
                    continue;
                }

                bool down = x % 7 < 2;
                bool across = y % 6 < 2;
                if (down || across)
                {
                    c.Px(x, y, down && across ? "1c3c50" : "2c5c70");
                }
                else if (x % 7 == 4 || y % 6 == 4)
                {
                    c.Px(x, y, "d8d0a0");
                }
            }
        }

        Part(c, l => l.Poly("d04438", (17, 35), (31, 35), (29, 39), (24, 45), (19, 39)).Poly("ec6c54", (17, 35), (22, 36), (23, 43), (19, 39)).Rect(22, 36, 4, 3, "a02c34"), 0.6f);
    }

    private static void TinkerShoulders(Canvas c)
    {
        Part(c, l =>
        {
            l.Poly("8c5438", (15, 40), (33, 40), (35, 48), (13, 48)).Rect(15, 40, 18, 1, "b47448");
            l.Line(15, 40, 18, 36, "6c3c30").Line(16, 40, 19, 36, "6c3c30").Line(33, 40, 30, 36, "6c3c30").Line(32, 40, 29, 36, "6c3c30");
            l.Rect(18, 44, 12, 4, "6c3c30");
        }, 0.6f);
        Part(c, l => l.Rect(20, 41, 2, 4, "c8ccd8").Rect(19, 39, 4, 2, "e8ecf8").Clear(20, 39), 0.6f);
        Part(c, l => l.Rect(27, 40, 1, 5, "c8ccd8").Rect(26, 43, 3, 2, "e04838"), 0.6f);
        c.Px(16, 42, "fcd860").Px(31, 42, "fcd860");
    }

    private static void RancherPortrait(Canvas c, Ramp hair)
    {
        foreach (int x in new[] { 36 })
        {
            Part(c, l =>
            {
                foreach (int y in new[] { 28, 33, 38 })
                {
                    l.Ball(x, y, 3.5f, 3.5f, hair);
                    l.Line(x - 2, y - 1, x + 1, y + 2, hair.Dark);
                }

                l.Rect(x - 3, 41, 6, 2, "e05040").Poly(hair.Mid, (x - 3, 43), (x + 3, 43), (x + 1, 47), (x - 1, 47));
            }, 0.6f);
        }

        Part(c, l =>
        {
            l.Poly("d8b468", (2, 7), (8, 11), (16, 12), (32, 12), (40, 11), (46, 7), (45, 13), (37, 16), (11, 16), (3, 13));
            l.Line(3, 8, 8, 12, "f8e4a0").Line(8, 12, 22, 13, "f8e4a0").Line(6, 14, 41, 14, "a47c40").Line(12, 15, 35, 15, "a47c40");
        }, 0.65f);
        Part(c, l =>
        {
            l.Poly("d8b468", (13, 11), (15, 3), (19, 1), (24, 4), (29, 1), (33, 3), (35, 11));
            l.Poly("f8e4a0", (15, 4), (19, 2), (22, 4), (18, 5), (15, 10), (14, 10));
            l.Line(24, 4, 24, 7, "a47c40");
            l.Rect(13, 9, 23, 3, "7c3c2c").Rect(13, 9, 23, 1, "a85c40").Rect(22, 9, 4, 3, "e8c050");
        }, 0.65f);
        c.Px(16, 26, "9c5c40").Px(18, 27, "9c5c40").Px(30, 27, "9c5c40").Px(32, 26, "9c5c40");
    }

    private static void TinkerPortrait(Canvas c)
    {
        Part(c, l => l.Poly("e8589c", (25, 5), (31, 0), (29, 5), (36, 8), (39, 14), (33, 11), (28, 9)).Line(28, 6, 35, 10, "fc94c4"), 0.4f);
        Part(c, l => l.Rect(10, 11, 29, 3, "5c3430").Rect(10, 11, 29, 1, "8c5440"), 0.6f);
        foreach (float x in new[] { 17f, 31f })
        {
            Part(c, l =>
            {
                l.Ball(x, 12, 5.5f, 5, Gold);
                l.Ellipse(x, 12, 3.5f, 3, "3c94c8").Ellipse(x - 0.5f, 11.5f, 2.5f, 2, "74d0f0");
                l.Line((int)x - 2, 12, (int)x, 10, "e8fcff");
            }, 0.65f);
        }

        Part(c, l => l.Ellipse(11, 29, 1.5f, 1.5f, "c8ccd8").Rect(36, 28, 2, 4, "c8ccd8"), 0.6f);
        c.Px(30, 28, "6c5c68").Px(31, 28, "6c5c68").Px(31, 29, "6c5c68");
    }
}

static partial class Art
{
    private static void NewProduce(Canvas c, string id, bool ripe, Ramp leaf)
    {
        switch (id)
        {
            case "radish":
                Leaf(c, 7, 11, 3, 6, leaf);
                Leaf(c, 9, 11, 13, 6, leaf);
                Leaf(c, 7, 10, 6, 4, leaf);
                Leaf(c, 9, 10, 10, 4, leaf);
                if (ripe)
                {
                    Part(c, l => l.Ball(8, 12, 3.8f, 3, new Ramp("98245c", "e0407c", "ff8cac")).Rect(7, 14, 2, 1, "f8e8ec"), 0.6f);
                }

                break;
            case "pepper":
                c.Line(8, 8, 8, 14, leaf.Dark);
                c.Ball(8, 6.5f, 4.5f, 3.5f, leaf).Ball(5, 9, 3, 2.5f, leaf).Ball(11, 9, 3, 2.5f, leaf);
                if (ripe)
                {
                    Ramp skin = new("3c8c24", "7cc434", "c8ec70");
                    foreach ((int x, int y) in new[] { (3, 9), (10, 8), (6, 11) })
                    {
                        Part(c, l => l.Rect(x, y, 4, 3, skin.Mid).Rect(x, y, 1, 3, skin.Light).Rect(x + 3, y, 1, 3, skin.Dark).Px(x, y + 3, skin.Mid).Px(x + 1, y + 3, skin.Dark).Px(x + 3, y + 3, skin.Dark).Px(x + 1, y - 1, "7c5c2c"), 0.55f);
                    }
                }
                else
                {
                    c.Px(5, 8, "fcfcf0").Px(10, 6, "fcfcf0").Px(11, 10, "fcfcf0");
                }

                break;
            case "eggplant":
                c.Line(8, 8, 8, 14, "6c4c70");
                Leaf(c, 8, 9, 3, 4, leaf);
                Leaf(c, 8, 9, 13, 4, leaf);
                c.Ball(8, 6, 3.5f, 3, leaf);
                if (ripe)
                {
                    Ramp skin = new("3c1c60", "6c34a0", "a870d0");
                    foreach ((int x, int y) in new[] { (4, 7), (11, 6) })
                    {
                        Part(c, l => l.Ball(x, y + 5, 2.4f, 2.6f, skin).Rect(x - 1, y, 2, 4, skin.Mid).Rect(x - 1, y, 1, 4, skin.Light).Rect(x - 2, y - 1, 4, 1, "8cbc50").Rect(x - 1, y - 2, 2, 1, "8cbc50").Px(x - 1, y + 4, "d8b0f0"), 0.6f);
                    }
                }
                else
                {
                    c.Px(8, 5, leaf.Light).Px(6, 6, leaf.Light);
                    foreach ((int x, int y) in new[] { (5, 8), (11, 7), (8, 4) })
                    {
                        c.Stamp(x - 1, y - 1, With(('1', "c08cf0"), ('2', "fce060")), ".1.", "121", ".1.");
                    }
                }

                break;
            default:
                Leaf(c, 7, 13, 1, 9, leaf);
                Leaf(c, 9, 13, 15, 9, leaf);
                c.Ball(4.5f, 11, 3.5f, 3, leaf).Ball(11.5f, 11, 3.5f, 3, leaf).Ball(8, 12.5f, 4, 2.5f, leaf);
                if (ripe)
                {
                    Part(c, l => l.Ball(8, 9.5f, 4.5f, 4.2f, new Ramp("6498b8", "a8dce4", "f0ffff")).Line(6, 8, 8, 12, "6498b8").Line(11, 8, 9, 12, "6498b8"), 0.6f);
                    c.Px(2, 4, "e8fcff").Px(13, 3, "e8fcff").Px(12, 4, "b8e8f8").Px(13, 5, "b8e8f8").Px(14, 4, "b8e8f8");
                }
                else
                {
                    Leaf(c, 8, 11, 8, 5, leaf);
                }

                break;
        }
    }

    private static Canvas Coop()
    {
        Canvas c = New(72, 88);
        Ramp boards = new("8c4430", "bc6840", "dc9458");
        Ramp roof = new("5c4438", "8c6c4c", "b89868");
        Part(c, l =>
        {
            l.Rect(6, 44, 60, 42, boards.Mid);
            for (int x = 11; x < 64; x += 6)
            {
                l.Rect(x, 44, 1, 42, boards.Dark).Rect(x + 1, 44, 1, 42, boards.Light);
            }

            l.Rect(6, 44, 3, 42, "f0e8d4").Rect(63, 44, 3, 42, "c8bcb0").Rect(6, 83, 60, 3, Wood.Mid).Rect(6, 83, 60, 1, Wood.Light).Rect(6, 48, 60, 4, boards.Dark);
        });
        Roof(c, roof, (1, 50), (16, 14), (56, 14), (71, 50));
        Ridge(c, 15, 12, 42, roof);
        Roof(c, roof, (14, 50), (36, 24), (58, 50));
        Part(c, l => l.Poly(boards.Mid, (20, 49), (36, 31), (52, 49)).Rect(24, 47, 24, 1, boards.Dark));
        Part(c, l => l.Line(19, 49, 35, 31, "f0e8d4").Line(36, 31, 53, 49, "f0e8d4").Line(20, 49, 35, 32, "f0e8d4").Line(36, 32, 52, 49, "c8bcb0"), 0.6f);

        // Nest window with straw.
        Part(c, l => l.Ellipse(36, 42, 5.5f, 5.5f, "f0e8d4").Ellipse(36, 42, 4, 4, "3a2434").Rect(33, 44, 7, 2, "e4bc48").Px(34, 43, "fce484").Px(38, 43, "fce484"));

        // The keeper's door, under the door tile, with a ramp.
        Part(c, l => l.Rect(36, 60, 16, 25, "f0e8d4").Rect(38, 58, 12, 2, "f0e8d4").Rect(38, 62, 12, 23, "8c4430").Rect(39, 60, 10, 2, "8c4430").Rect(43, 62, 1, 23, "6c3024").Rect(47, 72, 2, 2, Gold.Mid));
        Part(c, l => l.Line(38, 64, 49, 82, "f0e8d4").Line(49, 64, 38, 82, "f0e8d4"), 0.5f);

        // The hens' pop hole and its plank.
        Part(c, l => l.Rect(21, 68, 10, 12, "f0e8d4").Rect(23, 70, 6, 10, "3a2434"));
        Part(c, l =>
        {
            l.Poly(PaleWood.Mid, (23, 79), (29, 79), (32, 87), (20, 87));
            foreach (int y in new[] { 81, 84 })
            {
                l.Rect(21, y, 10, 1, PaleWood.Dark);
            }
        });
        foreach (int x in new[] { 10, 55 })
        {
            Part(c, l => l.Box(x, 57, 9, 10, new Ramp("b8a890", "f0e8d4", "ffffff")).Rect(x + 2, 59, 5, 6, "4c3040").Rect(x + 4, 59, 1, 6, "f0e8d4").Rect(x + 2, 62, 5, 1, "f0e8d4"));
        }

        // A hen silhouette on a weather vane.
        Part(c, l => l.Rect(35, 6, 2, 8, Iron.Mid).Ellipse(36, 5, 4, 2.5f, Gold.Mid).Rect(38, 1, 3, 3, Gold.Mid).Poly(Gold.Mid, (32, 5), (31, 1), (35, 4)).Px(41, 3, "e2862c").Px(39, 0, "cc463c"));
        HayBale(c, 55, 78, 13, 8);
        return Grounded(c);
    }

    private static Canvas Barn()
    {
        Canvas c = New(88, 112);
        Ramp red = new("7c2430", "b03c34", "d46448");
        Ramp roof = new("4c4050", "706070", "a09098");
        Rgba trim = "f4ecd8";
        Part(c, l =>
        {
            l.Poly(red.Mid, (6, 58), (14, 30), (44, 8), (74, 30), (82, 58), (82, 110), (6, 110));
            for (int x = 11; x < 81; x += 6)
            {
                for (int y = 8; y < 110; y++)
                {
                    if (l.Solid(x, y))
                    {
                        l.Px(x, y, red.Dark);
                        l.Px(x + 1, y, red.Light);
                    }
                }
            }
        });

        // Gambrel roof bands with a white edge.
        Shingles(c, roof, true, (1, 60), (11, 27), (18, 32), (8, 62));
        Shingles(c, roof, true, (80, 62), (70, 32), (77, 27), (87, 60));
        Shingles(c, roof, false, (11, 27), (44, 3), (44, 13), (18, 32));
        Shingles(c, roof, false, (44, 3), (77, 27), (70, 32), (44, 13));
        Part(c, l => l.Line(18, 34, 43, 15, trim).Line(44, 15, 69, 34, trim).Line(9, 60, 18, 34, trim).Line(69, 34, 78, 60, trim), 0.6f);
        Part(c, l => l.Rect(6, 60, 76, 3, trim).Rect(6, 62, 76, 1, "c8bcb0").Rect(6, 60, 3, 50, trim).Rect(79, 60, 3, 50, "c8bcb0"));

        // Hay loft under its hoist beam.
        Part(c, l =>
        {
            l.Rect(32, 30, 24, 25, trim).Rect(34, 32, 20, 21, "3a2434");
            l.Ball(40, 50, 6, 4, new Ramp("b4802c", "e4bc48", "fce484")).Ball(49, 51, 5, 3.5f, new Ramp("b4802c", "e4bc48", "fce484"));
        });
        Part(c, l => l.Rect(43, 22, 2, 8, Iron.Mid).Rect(41, 26, 6, 1, Iron.Dark));

        // Twin doors with cross braces.
        Part(c, l =>
        {
            l.Rect(22, 74, 44, 36, trim);
            foreach (int x in new[] { 24, 45 })
            {
                l.Rect(x, 76, 19, 34, red.Mid).Rect(x, 92, 19, 2, trim);
                l.Line(x, 76, x + 18, 91, trim).Line(x + 18, 76, x, 91, trim).Line(x, 94, x + 18, 109, trim).Line(x + 18, 94, x, 109, trim);
            }

            l.Rect(43, 76, 2, 34, "3a2434");
            l.Rect(41, 91, 2, 4, Iron.Dark).Rect(45, 91, 2, 4, Iron.Dark);
        });

        foreach (int x in new[] { 10, 69 })
        {
            Part(c, l => l.Box(x, 76, 9, 12, new Ramp("b8a890", "f4ecd8", "ffffff")).Rect(x + 2, 78, 5, 8, "4c3040").Rect(x + 4, 78, 1, 8, trim));
        }

        Part(c, l => l.Rect(4, 109, 80, 3, Stone.Mid).Rect(4, 109, 80, 1, Stone.Light));
        HayBale(c, 68, 101, 16, 10);
        Part(c, l => l.Rect(8, 98, 12, 13, Wood.Mid).Rect(7, 100, 14, 9, Wood.Mid).Rect(7, 100, 14, 1, Iron.Mid).Rect(7, 108, 14, 1, Iron.Mid).Rect(9, 98, 2, 13, Wood.Light));
        return Grounded(c);
    }

    private static void Chicken(Canvas c, int f)
    {
        Ramp white = new("c4b4c0", "f4eee4", "ffffff");
        Rgba leg = "e8962c";
        int a = f;
        c.Line(6, 12, 6 - a, 14, leg).Line(9, 12, 9 + a, 14, leg).Px(7 - a, 14, leg).Px(10 + a, 14, leg);
        Part(c, l => l.Poly(white.Mid, (3, 10), (1, 4), (4, 6), (6, 8)).Ball(7, 9.5f, 5, 3.8f, white));
        Part(c, l => l.Rect(10, 2 + a, 3, 2, "d83c38").Px(11, 1 + a, "d83c38").Ball(11, 6 + a, 2.8f, 3, white), 0.55f);
        c.Rect(14, 6 + a, 2, 1, "f4ac30").Px(14, 7 + a, "c87820").Px(13, 8 + a, "d83c38");
        c.Px(12, 5 + a, "2b1a2c");
        c.Line(5, 9, 8, 11, white.Dark).Line(4, 9, 7, 9, white.Dark);
        c.Outline();
    }

    private static void Duck(Canvas c, int f)
    {
        Ramp body = new("6c4434", "a07048", "cc9c68");
        Ramp head = new("1c4c40", "2c8058", "5cbc78");
        Rgba leg = "ee8428";
        int a = f;
        c.Line(6, 12, 6 - a, 14, leg).Line(9, 12, 9 + a, 14, leg).Rect(6 - a, 14, 2, 1, leg).Rect(9 + a, 14, 2, 1, leg);
        Part(c, l => l.Poly(body.Dark, (3, 10), (1, 6), (6, 9)).Ball(7.5f, 10, 5.8f, 3.4f, body));
        Part(c, l => l.Ball(11.5f, 5.5f + a, 2.8f, 2.8f, head).Rect(10, 8 + a, 3, 1, "f4eee4").Rect(10, 9 + a, 3, 2, body.Light), 0.55f);
        c.Rect(13, 6 + a, 3, 2, "f4b030").Rect(13, 7 + a, 3, 1, "d08420");
        c.Px(12, 4 + a, "100c18");
        c.Line(4, 9, 8, 10, "e8dccc").Line(5, 11, 8, 11, body.Dark);
        c.Outline();
    }

    private static void Cow(Canvas c, int f)
    {
        Ramp hide = new("bcacb4", "f2ece0", "ffffff");
        Rgba patch = "4c3038";
        int a = f;
        foreach ((int x, int lean, Rgba tone) in new[] { (4, -a, hide.Dark), (13, -a, hide.Dark), (7, a, hide.Mid), (16, a, hide.Mid) })
        {
            c.Line(x, 12, x + lean, 18, tone).Line(x + 1, 12, x + 1 + lean, 18, tone).Rect(x + lean, 17, 2, 2, "5c3c34");
        }

        c.Line(2, 8, 1, 14 + a, hide.Dark).Rect(0, 14 + a, 2, 2, patch);
        Part(c, l =>
        {
            l.Ball(10, 10.5f, 8.5f, 5, hide);
            l.Ellipse(6, 8, 3.2f, 2.4f, patch).Ellipse(12.5f, 12, 3, 2.6f, patch).Px(9, 7, patch).Px(5, 11, patch);
        });
        Part(c, l => l.Ellipse(11, 15.5f, 2.8f, 1.8f, "f09ca8").Px(10, 17, "d87488").Px(12, 17, "d87488"), 0.55f);
        Part(c, l =>
        {
            l.Ball(17.5f, 8 + a, 4, 4.2f, hide);
            l.Ellipse(16, 6 + a, 2, 2.2f, patch);
            l.Poly("a86c70", (13, 6 + a), (15, 5 + a), (15, 7 + a));
            l.Rect(18, 9 + a, 5, 4, "f0a4a8").Rect(18, 9 + a, 5, 1, "fcc4c4").Px(21, 11 + a, "8c3c4c");
        });
        c.Px(17, 3 + a, "e8c888").Px(16, 2 + a, "fce4a8").Px(20, 3 + a, "e8c888").Px(21, 2 + a, "fce4a8");
        c.Rect(19, 6 + a, 1, 2, "1c101c").Px(19, 6 + a, "ffffff").Px(19, 7 + a, "1c101c");
        c.Outline();
    }

    private static void Sheep(Canvas c, int f)
    {
        Ramp wool = new("c0acac", "f0e6d4", "fffaec");
        Ramp face = new("2c2030", "50404c", "74606c");
        int a = f;
        foreach ((int x, int lean) in new[] { (5, -a), (8, a), (13, -a), (16, a) })
        {
            c.Line(x, 13, x + lean, 18, face.Mid).Line(x + 1, 13, x + 1 + lean, 18, face.Dark).Rect(x + lean, 18, 2, 1, face.Dark);
        }

        Part(c, l =>
        {
            foreach ((float x, float y, float r) in new[] { (4f, 10f, 3.5f), (7f, 7f, 4f), (12f, 6.5f, 4f), (15f, 9f, 3.5f), (14f, 13f, 3.5f), (9f, 13f, 4f), (5f, 13f, 3f) })
            {
                l.Ball(x, y, r, r, wool);
            }

            l.Ellipse(10, 10, 6, 4, wool.Mid);
            foreach ((int x, int y) in new[] { (6, 9), (10, 7), (9, 11), (13, 10), (6, 13), (12, 13) })
            {
                l.Line(x, y, x + 1, y + 1, wool.Dark).Px(x - 1, y, wool.Light);
            }
        });
        Part(c, l =>
        {
            l.Ball(18.5f, 10 + a, 3.4f, 4, face);
            l.Poly(face.Mid, (15, 7 + a), (13, 10 + a), (16, 10 + a));
            l.Ball(17.5f, 6 + a, 2.6f, 2.2f, wool);
        });
        c.Px(19, 9 + a, "ffffff").Px(20, 9 + a, "100810").Px(21, 12 + a, "e89ca4");
        c.Outline();
    }

    private static void Ranch()
    {
        Add("coop", Coop());
        Add("barn", Barn());
        Add("animal_chicken", Frames(16, 16, Chicken));
        Add("animal_duck", Frames(16, 16, Duck));
        Add("animal_cow", Frames(24, 20, Cow));
        Add("animal_sheep", Frames(24, 20, Sheep));
    }
}

static partial class Art
{
    private static Canvas Keg()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(2, 27, 3, 5, Wood.Dark).Rect(11, 27, 3, 5, Wood.Dark).Rect(3, 28, 10, 2, Wood.Mid));
        Part(c, l =>
        {
            l.Rect(3, 11, 10, 17, Wood.Mid).Rect(2, 13, 12, 13, Wood.Mid).Rect(1, 16, 14, 7, Wood.Mid);
            l.Rect(3, 13, 2, 13, Wood.Light).Rect(11, 13, 2, 13, Wood.Dark);
            l.Line(6, 13, 6, 26, Wood.Dark).Line(9, 13, 9, 26, Wood.Dark);
            foreach (int y in new[] { 14, 24 })
            {
                l.Rect(2, y, 12, 2, Iron.Mid).Rect(3, y, 3, 1, Iron.Light);
            }

            l.Ellipse(8, 11.5f, 5, 2, PaleWood.Mid).Ellipse(8, 11.5f, 3, 1, PaleWood.Dark);
        });
        Part(c, l => l.Rect(7, 20, 2, 2, Gold.Mid).Rect(7, 22, 3, 1, Gold.Mid).Rect(7, 18, 2, 2, Gold.Light));
        c.Px(8, 24, "b0348c").Rect(7, 9, 2, 2, Wood.Dark);
        return c;
    }

    private static Canvas PreservesJar()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(2, 26, 12, 3, PaleWood.Mid).Rect(2, 26, 12, 1, PaleWood.Light).Rect(3, 29, 2, 3, Wood.Dark).Rect(11, 29, 2, 3, Wood.Dark));
        Part(c, l =>
        {
            Ramp glass = new("5c94b0", "a4d4e4", "e8fcff");
            l.Rect(2, 14, 12, 12, glass.Mid).Rect(3, 12, 10, 2, glass.Mid);
            l.Rect(3, 17, 10, 8, "c83458").Rect(3, 17, 10, 1, "ec6c80").Rect(11, 18, 2, 7, "8c2048");
            l.Ellipse(6, 20, 1.5f, 1.5f, "e85470").Ellipse(9, 23, 1.5f, 1.5f, "e85470").Ellipse(10, 19.5f, 1, 1, "e85470");
            l.Rect(3, 14, 1, 11, glass.Light).Rect(4, 14, 1, 3, glass.Light);
        });
        Part(c, l =>
        {
            l.Poly("e8d8b0", (3, 8), (13, 8), (15, 13), (13, 13), (12, 12), (10, 13), (8, 12), (6, 13), (4, 12), (3, 13), (1, 13));
            l.Rect(3, 10, 10, 1, "a85c38").Rect(4, 8, 7, 1, "fff4d8");
            foreach (int x in new[] { 4, 7, 10 })
            {
                l.Px(x, 9, "c8483c").Px(x + 1, 11, "c8483c");
            }
        });
        return c;
    }

    private static Canvas CheesePress()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(1, 10, 3, 22, Wood.Mid).Rect(1, 10, 1, 22, Wood.Light).Rect(12, 10, 3, 22, Wood.Mid).Rect(14, 10, 1, 22, Wood.Dark));
        Part(c, l => l.Box(1, 11, 14, 4, PaleWood));
        Part(c, l => l.Rect(7, 6, 2, 14, Iron.Mid).Rect(7, 6, 1, 14, Iron.Light).Rect(3, 6, 10, 2, Iron.Mid).Rect(3, 6, 10, 1, Iron.Light).Rect(2, 5, 2, 4, Wood.Dark).Rect(12, 5, 2, 4, Wood.Dark));
        for (int y = 15; y < 20; y += 2)
        {
            c.Px(6, y, Iron.Light).Px(9, y + 1, Iron.Dark);
        }

        Part(c, l => l.Box(4, 18, 8, 3, Iron));
        Part(c, l => l.Rect(4, 21, 8, 5, "f4c840").Rect(4, 21, 8, 1, "fce878").Rect(4, 25, 8, 1, "c89028").Px(6, 23, "c89028").Px(9, 22, "c89028"));
        Part(c, l => l.Box(2, 26, 12, 3, PaleWood));
        return c;
    }

    private static Canvas MayoMaker()
    {
        Canvas c = New(16, 32);
        Ramp enamel = new("3c6c88", "5c9cb0", "9cd4d8");
        Part(c, l => l.Rect(3, 28, 2, 4, Iron.Dark).Rect(11, 28, 2, 4, Iron.Dark));
        Part(c, l =>
        {
            l.Rect(2, 17, 12, 12, enamel.Mid).Rect(3, 16, 10, 1, enamel.Mid);
            l.Rect(2, 17, 2, 12, enamel.Light).Rect(12, 17, 2, 12, enamel.Dark).Rect(2, 27, 12, 2, Iron.Mid);
        });
        Part(c, l => l.Ball(6, 10, 2.5f, 3, new Ramp("c8a890", "f8e8d0", "ffffff")), 0.55f);
        Part(c, l => l.Ball(10, 10.5f, 2.5f, 3, new Ramp("ac7050", "e0ac7c", "fce4c4")), 0.55f);
        Part(c, l => l.Poly(Iron.Mid, (1, 11), (15, 11), (11, 16), (5, 16)).Rect(1, 11, 14, 2, Iron.Light).Line(3, 13, 6, 15, Iron.Light));
        c.Rect(6, 20, 4, 4, "f4f0e4").Rect(7, 21, 2, 2, "f8c838").Px(7, 25, Gold.Mid).Px(8, 25, Gold.Mid);
        Part(c, l => l.Line(14, 20, 15, 18, Iron.Light).Rect(14, 16, 2, 2, "cc463c"));
        return c;
    }

    private static Canvas Loom()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(1, 8, 2, 24, Wood.Mid).Rect(1, 8, 1, 24, Wood.Light).Rect(13, 8, 2, 24, Wood.Mid).Rect(14, 8, 1, 24, Wood.Dark));
        for (int x = 4; x < 13; x += 2)
        {
            c.Rect(x, 11, 1, 15, "f0e8d8");
            c.Rect(x + 1, 11, 1, 15, Rgba.Hex("a89890", 170));
        }

        c.Rect(3, 19, 10, 7, "5c8cc0").Rect(3, 20, 10, 1, "f4ecd8").Rect(3, 22, 10, 1, "d86450").Rect(3, 24, 10, 1, "f4ecd8").Rect(3, 19, 10, 1, "8cb8e0");
        Part(c, l => l.Box(0, 8, 16, 3, PaleWood));
        Part(c, l => l.Box(2, 16, 12, 2, Wood));
        Part(c, l => l.Box(0, 26, 16, 3, PaleWood));
        Part(c, l => l.Ellipse(8, 18.5f, 3.5f, 1.2f, "d86450"), 0.5f);
        return c;
    }

    private static Canvas BeeHouse()
    {
        Canvas c = New(16, 32);
        Ramp paint = new("c8a050", "f4dc88", "fff4c0");
        Part(c, l => l.Rect(2, 28, 2, 4, Wood.Dark).Rect(12, 28, 2, 4, Wood.Dark).Rect(1, 28, 14, 2, Wood.Mid));
        Part(c, l => l.Box(2, 21, 12, 7, paint));
        Part(c, l => l.Box(2, 14, 12, 7, paint));
        Part(c, l => l.Poly("b4503c", (0, 14), (3, 8), (13, 8), (16, 14)).Rect(3, 8, 10, 1, "e0785c").Rect(0, 13, 16, 1, "8c3438"));
        c.Rect(5, 25, 6, 1, "3a2434").Rect(6, 17, 4, 2, "3a2434").Rect(4, 27, 8, 1, PaleWood.Light);
        foreach ((int x, int y) in new[] { (3, 4), (11, 2), (12, 23) })
        {
            c.Px(x, y, "fcd030").Px(x + 1, y, "3a2434").Px(x + 2, y, "fcd030").Px(x, y - 1, "e8f8ff").Px(x + 1, y - 1, "e8f8ff");
        }

        return c;
    }

    private static void Machines()
    {
        Add("keg", Keg());
        Add("preserves_jar", PreservesJar());
        Add("cheese_press", CheesePress());
        Add("mayo_maker", MayoMaker());
        Add("loom", Loom());
        Add("bee_house", BeeHouse());
    }
}

static partial class Art
{
    // A compact, round-headed orchard tree; every kind shares the shape so fruit appears on the same tree.
    private static Canvas OrchardTree(Action<Canvas, int, int>? fruit, int count = 8, int gap = 11)
    {
        Random rng = Seeded("tree_fruit");
        Ramp leaf = new("1c4c2a", "32902c", "8ad23c");
        Canvas c = New(48, 80);
        Trunk(c, 34);
        (float X, float Y, float Rx, float Ry)[] blobs = [(24, 16, 12, 12), (14, 27, 9.5f, 9.5f), (34, 27, 9.5f, 9.5f), (24, 30, 14, 12), (16, 37, 8.5f, 8), (32, 37, 8.5f, 8)];
        Canvas crown = Crown(48, 80, blobs, leaf, rng, 3f);
        c.Blit(crown.Outline(0.6f), 0, 0);
        if (fruit is not null)
        {
            foreach ((int x, int y) in Spots(crown, rng, count, gap, 5))
            {
                fruit(c, x, y);
            }
        }

        return c;
    }

    private static Action<Canvas, int, int> RoundFruit(Ramp skin, bool stem)
        => (c, x, y) =>
        {
            Part(c, l => l.Ball(x + 0.5f, y + 0.5f, 3.2f, 3.2f, skin), 0.55f);
            c.Px(x - 1, y - 1, skin.Light.Mix("ffffff", 0.5f)).Px(x, y - 1, skin.Light.Mix("ffffff", 0.5f));
            if (stem)
            {
                c.Px(x, y - 4, "5a3428").Px(x, y - 3, "5a3428").Px(x + 1, y - 4, "8ccc50").Px(x + 2, y - 4, "8ccc50");
            }
        };

    // A cluster of five pink and white petals on the crown of an orchard tree in spring.
    private static void Blossom(Canvas c, int x, int y)
    {
        bool pale = (((x * 7) + (y * 3)) % 3) == 0;
        c.Px(x, y, pale ? "fffafa" : "ffe4ee").Px(x - 1, y, "f8b8d0").Px(x + 1, y, pale ? "ffd8e8" : "f090b8").Px(x, y - 1, "ffffff").Px(x, y + 1, "e078a4");
    }

    // A leafless orchard tree, its boughs forking from the top of the same trunk.
    private static Canvas BareOrchardTree()
    {
        Random rng = Seeded("tree_fruit_winter");
        Canvas c = New(48, 80);
        Trunk(c, 34);
        foreach ((float x, float angle, float length) in new[] { (21f, 2.2f, 12f), (27f, 0.95f, 12f), (24f, 1.57f, 13f) })
        {
            Boughs(c, rng, x, 36, angle, length, 3);
        }

        return c;
    }

    // A bough forking into two thinner, shorter ones, with a third carrying on from the thickest.
    private static void Boughs(Canvas c, Random rng, float x, float y, float angle, float length, int depth)
    {
        float x1 = x + (MathF.Cos(angle) * length);
        float y1 = y - (MathF.Sin(angle) * length);
        c.Line((int)x, (int)y, (int)x1, (int)y1, Bark.Mid);
        if (depth > 1)
        {
            c.Line((int)x + 1, (int)y, (int)x1 + 1, (int)y1, Bark.Dark).Line((int)x - 1, (int)y, (int)x1 - 1, (int)y1, Bark.Light);
        }
        else if (depth == 1)
        {
            c.Line((int)x + 1, (int)y, (int)x1 + 1, (int)y1, Bark.Dark);
        }

        if (depth == 0)
        {
            return;
        }

        float spread = 0.5f + (rng.NextSingle() * 0.25f);
        Boughs(c, rng, x1, y1, angle + spread, length * 0.72f, depth - 1);
        Boughs(c, rng, x1, y1, angle - spread, length * 0.72f, depth - 1);
        if (depth > 2)
        {
            Boughs(c, rng, x1, y1, angle + ((rng.NextSingle() - 0.5f) * 0.3f), length * 0.7f, depth - 1);
        }
    }

    private static Canvas FruitSapling()
    {
        Canvas c = New(32, 48);
        Ramp leaf = new("2c6434", "4c9438", "8cc844");
        Part(c, l => l.Ellipse(16, 45, 9, 2.8f, "8c5c3c").Ellipse(15, 44.2f, 6, 1.6f, "a8744c"));
        Part(c, l => l.Rect(20, 28, 2, 17, PaleWood.Mid).Rect(20, 28, 1, 17, PaleWood.Light));
        Part(c, l => l.Rect(15, 27, 2, 18, Bark.Mid).Rect(15, 27, 1, 18, Bark.Light).Line(15, 36, 11, 32, Bark.Mid).Line(16, 33, 20, 30, Bark.Mid));
        c.Rect(15, 35, 7, 1, "e8d8a8");
        Part(c, l => l.Ball(16, 24, 5.5f, 5, leaf).Ball(11, 30, 3.8f, 3.2f, leaf).Ball(21, 28, 3.5f, 3, leaf).Ball(12.5f, 23, 3, 2.8f, leaf), 0.6f);
        c.Px(14, 21, leaf.Light).Px(17, 25, leaf.Dark).Px(10, 29, leaf.Light).Px(21, 27, leaf.Light);
        return c;
    }

    private static void Orchard()
    {
        Add("fruit_sapling", FruitSapling());
        Add("tree_fruit", OrchardTree(null));
        Add("tree_fruit_spring", OrchardTree(Blossom, 70, 4));
        Add("tree_fruit_winter", BareOrchardTree());
        Add("tree_apple", OrchardTree(RoundFruit(new Ramp("98202c", "dc3834", "ff8058"), true)));
        Add("tree_cherry", OrchardTree((c, x, y) =>
        {
            c.Line(x, y - 4, x - 3, y + 1, "6c3c28").Line(x, y - 4, x + 3, y + 1, "6c3c28").Px(x + 1, y - 4, "8ccc50").Px(x + 2, y - 4, "8ccc50");
            Part(c, l => l.Ball(x - 3, y + 3, 2.5f, 2.5f, new Ramp("901030", "d01c48", "ff8ca0")).Ball(x + 3, y + 3, 2.5f, 2.5f, new Ramp("901030", "d01c48", "ff8ca0")), 0.6f);
        }));
        Add("tree_peach", OrchardTree((c, x, y) =>
        {
            Part(c, l => l.Ball(x + 0.5f, y + 0.5f, 3.5f, 3.3f, new Ramp("d85c68", "f8a078", "ffdca0")), 0.55f);
            c.Line(x + 1, y - 2, x, y + 3, "e8707c").Px(x + 2, y - 3, "b4e060").Px(x + 3, y - 3, "b4e060");
        }));
        Add("tree_orange", OrchardTree(RoundFruit(new Ramp("c05814", "f8941c", "ffcc48"), false)));
    }
}

static partial class Art
{
    private static Canvas Palm()
    {
        Canvas c = New(48, 80);
        Ramp trunk = new("7c5434", "b08450", "dcb474");
        Part(c, l =>
        {
            for (int y = 24; y < 79; y++)
            {
                float t = (78 - y) / 54f;
                int width = y > 70 ? 9 : y > 50 ? 8 : 7;
                int x = 20 + (int)MathF.Round(MathF.Pow(t, 1.8f) * 12) - (width / 2) + 4;
                int row = (78 - y) % 5;
                l.Rect(x, y, width, 1, row == 0 ? trunk.Dark : row == 4 ? trunk.Light : trunk.Mid);
                l.Px(x, y, row == 0 ? trunk.Mid : trunk.Light);
                l.Px(x + width - 1, y, trunk.Dark).Px(x + width - 2, y, trunk.Dark);
            }

            l.Rect(15, 77, 18, 2, trunk.Dark).Rect(17, 76, 4, 1, trunk.Mid);
        });
        Ramp frond = new("24603c", "38924a", "74c850");
        foreach ((int mx, int my, int ex, int ey) in new[] { (20, 8, 3, 13), (42, 8, 43, 15), (13, 20, 3, 42), (44, 22, 43, 44), (31, -2, 16, 5), (26, 20, 8, 36), (40, 18, 40, 36), (37, 5, 43, 3) })
        {
            Part(c, l =>
            {
                for (int s = 0; s <= 38; s++)
                {
                    float t = s / 38f;
                    int x = (int)(((1 - t) * (1 - t) * 33) + (2 * (1 - t) * t * mx) + (t * t * ex));
                    int y = (int)(((1 - t) * (1 - t) * 25) + (2 * (1 - t) * t * my) + (t * t * ey));
                    int blade = (int)(MathF.Sin(t * MathF.PI) * 5f) + 1;
                    l.Rect(x, y, 3, 1, frond.Light);
                    l.Rect(x, y + 1, 3, blade, s % 4 < 2 ? frond.Dark : frond.Mid);
                }
            }, 0.6f);
        }

        Ramp nut = new("4c2c20", "845030", "b87c48");
        Part(c, l => l.Ball(29, 27, 3.5f, 3.5f, nut));
        Part(c, l => l.Ball(36, 27.5f, 3.5f, 3.5f, nut));
        Part(c, l => l.Ball(32.5f, 30.5f, 3.5f, 3.5f, nut));
        return c;
    }

    private static Canvas Driftwood()
    {
        Canvas c = New(16, 16);
        Ramp bleached = new("7c6860", "ac9884", "dccab0");
        c.Poly(bleached.Mid, (1, 13), (3, 10), (12, 6), (14, 8), (13, 10), (4, 15), (2, 15));
        c.Line(5, 9, 3, 5, bleached.Mid).Line(4, 9, 2, 5, bleached.Light).Line(8, 8, 8, 4, bleached.Mid).Line(9, 7, 11, 2, bleached.Light);
        c.Line(11, 10, 14, 13, bleached.Mid).Line(11, 11, 13, 13, bleached.Dark);
        c.Line(3, 11, 12, 7, bleached.Light).Line(5, 13, 12, 9, bleached.Dark).Line(5, 11, 8, 10, bleached.Dark);
        c.Ellipse(2.5f, 13.5f, 1.8f, 1.8f, "d8c4a4").Px(2, 13, "7c6050");
        return c.Outline();
    }

    private static Canvas Boat()
    {
        Canvas c = New(32, 20);
        Ramp paint = new("2c5c88", "4488b4", "7cc0d8");
        Part(c, l =>
        {
            l.Poly(PaleWood.Mid, (1, 7), (7, 4), (25, 4), (31, 6), (28, 10), (4, 10));
            l.Poly("5c3830", (4, 7), (8, 5), (24, 5), (28, 7), (26, 9), (6, 9));
        });
        Part(c, l =>
        {
            l.Poly(paint.Mid, (1, 8), (31, 7), (27, 15), (22, 18), (9, 18), (4, 15));
            l.Line(1, 8, 30, 7, PaleWood.Light).Line(2, 9, 30, 8, "f4ecd8");
            l.Line(5, 13, 28, 12, paint.Dark).Line(6, 14, 27, 13, paint.Light);
            l.Poly("a84c3c", (7, 17), (24, 17), (22, 19), (9, 19));
        });
        Part(c, l => l.Rect(12, 5, 3, 4, PaleWood.Mid).Rect(12, 5, 3, 1, PaleWood.Light).Rect(20, 5, 3, 4, PaleWood.Mid).Rect(20, 5, 3, 1, PaleWood.Light));
        Part(c, l => l.Line(9, 8, 24, 1, Wood.Light).Poly(Wood.Mid, (23, 2), (27, 0), (29, 1), (25, 3)));
        return c;
    }

    private static Canvas Causeway()
    {
        Canvas c = New(48, 24);
        Part(c, l => l.Ball(7, 17, 7, 6.5f, Stone).Ball(39, 17.5f, 8, 6, Stone));
        Part(c, l =>
        {
            l.Poly(Wood.Mid, (9, 20), (30, 3), (35, 7), (14, 23));
            l.Line(11, 20, 31, 4, Wood.Light).Line(14, 22, 34, 7, Wood.Dark);
            l.Px(15, 18, "3a2434").Px(29, 7, "3a2434");
        });
        Part(c, l =>
        {
            l.Poly(PaleWood.Mid, (11, 4), (16, 2), (23, 11), (20, 13), (21, 15), (17, 14));
            l.Line(12, 4, 20, 14, PaleWood.Light).Px(14, 5, "3a2434");
        });
        Part(c, l => l.Ball(23, 15, 8, 6.5f, new Ramp("6a5058", "98807a", "c4ac94")).Line(20, 12, 24, 17, "6a5058"));
        Part(c, l =>
        {
            l.Poly(Wood.Mid, (2, 12), (20, 18), (19, 21), (17, 20), (1, 16));
            l.Line(3, 13, 19, 18, Wood.Light).Px(5, 14, "3a2434");
        });
        Part(c, l =>
        {
            l.Poly(PaleWood.Dark, (27, 20), (44, 11), (46, 14), (43, 15), (44, 17), (30, 23));
            l.Line(28, 20, 44, 12, PaleWood.Mid);
        });
        Part(c, l => l.Ball(33, 20, 4.5f, 3.5f, Stone));
        Part(c, l => l.Ball(14, 21, 3.5f, 2.8f, Stone));
        Part(c, l => l.Rect(40, 3, 3, 12, Wood.Mid).Rect(40, 3, 1, 12, Wood.Light).Rect(39, 5, 5, 1, "d8c090"));
        return c;
    }

    private static Canvas Bunting()
    {
        Canvas c = New(48, 16);
        string[] colors = ["d8443c", "f4c430", "4888c8", "5ca844", "9c5cc0", "ee7c34"];
        int Sag(int x) => 1 + (int)MathF.Round(MathF.Sin(x / 47f * MathF.PI) * 4);
        for (int i = 0; i < 6; i++)
        {
            int x = 2 + (i * 8);
            Ramp cloth = Ramp.Of(colors[i]);
            int y = Sag(x + 3) + 1;
            Part(c, l => l.Poly(cloth.Mid, (x, y), (x + 6, y), (x + 3, y + 8)).Line(x, y, x + 2, y + 5, cloth.Light), 0.55f);
        }

        for (int x = 0; x < 48; x++)
        {
            c.Px(x, Sag(x), "6c4c38").Px(x, Sag(x) + 1, "c8ac7c");
        }

        return c;
    }

    private static Canvas LanternPost()
    {
        Canvas c = New(16, 32);
        c.Ellipse(11, 12.5f, 6, 7, Rgba.Hex("fcd868", 60));
        Part(c, l => l.Rect(3, 3, 2, 27, Wood.Mid).Rect(3, 3, 1, 27, Wood.Light).Rect(3, 3, 10, 2, Wood.Mid).Rect(3, 3, 10, 1, Wood.Light).Line(5, 8, 8, 5, Wood.Dark).Rect(1, 29, 6, 3, Stone.Mid).Rect(1, 29, 6, 1, Stone.Light));
        c.Rect(11, 5, 1, 3, "3a2434");
        Part(c, l =>
        {
            l.Ball(11.5f, 13, 4, 5, new Ramp("c8403c", "f07844", "fcc060"));
            l.Line(11, 9, 11, 17, "fce488").Line(9, 10, 9, 16, "d85c3c").Line(13, 10, 13, 16, "d85c3c");
            l.Rect(9, 7, 5, 2, Iron.Mid).Rect(9, 17, 5, 2, Iron.Mid);
        }, 0.6f);
        c.Rect(11, 19, 1, 3, "e8b434").Rect(10, 21, 3, 2, "cc463c");
        return c;
    }

    private static Canvas BanquetTable()
    {
        Canvas c = New(48, 24);
        Part(c, l => l.Rect(4, 17, 3, 7, Wood.Dark).Rect(41, 17, 3, 7, Wood.Dark));
        Part(c, l =>
        {
            l.Box(1, 9, 46, 6, new Ramp("c8bcb8", "f4ecdc", "ffffff"));
            l.Rect(1, 15, 46, 4, "e4dcd0");
            for (int x = 3; x < 46; x += 6)
            {
                l.Rect(x, 15, 3, 4, "cc463c").Px(x + 1, 19, "cc463c");
            }

            l.Rect(1, 15, 46, 1, "b8aca8");
        });

        // Roast, pie, bread, fruit bowl, jug and candles.
        Part(c, l => l.Ellipse(24, 11, 8, 2.5f, "c8c8d8").Ball(24, 8.5f, 5.5f, 3.8f, new Ramp("84401c", "bc6c28", "f0a448")).Rect(29, 6, 3, 2, "f4ecdc"));
        Part(c, l => l.Ellipse(10, 11, 5, 2.2f, "a67a4e").Ellipse(10, 9.5f, 4.5f, 2, "e2862c").Line(7, 9, 12, 10, "f8c25c").Line(8, 11, 11, 8, "f8c25c"));
        Part(c, l => l.Ball(36, 9, 2.2f, 2.2f, new Ramp("98202c", "dc3834", "ff8058")).Ball(40, 9, 2.2f, 2.2f, new Ramp("c05814", "f8941c", "ffcc48")).Ball(38, 7, 2.2f, 2.2f, new Ramp("447028", "70a838", "b0d860")).Poly(Wood.Mid, (33, 10), (44, 10), (42, 13), (35, 13)).Rect(33, 10, 11, 1, Wood.Light));
        Part(c, l => l.Rect(15, 5, 4, 7, "4888b4").Rect(15, 5, 1, 7, "80bcd8").Rect(14, 5, 1, 1, "4888b4").Rect(19, 7, 1, 3, "4888b4"));
        Part(c, l => l.Ball(4, 11, 2.8f, 1.8f, new Ramp("98602c", "cc9048", "f0c070")).Ball(45, 12, 1.8f, 1.5f, new Ramp("98602c", "cc9048", "f0c070")));
        foreach (int x in new[] { 13, 32 })
        {
            Part(c, l => l.Rect(x, 6, 1, 5, "f4ecdc").Rect(x - 1, 11, 3, 1, Gold.Mid));
            c.Px(x, 4, "fde060").Px(x, 5, "f89a30").Px(x, 3, "fffbd0");
        }

        return c;
    }

    private static Canvas DigSpot()
    {
        Canvas c = New(16, 16);
        c.Ellipse(8, 11.5f, 6.5f, 3.5f, "8c5c3c").Ellipse(7.5f, 11, 4.5f, 2.2f, "6c4030");
        c.Px(3, 10, "c89464").Px(4, 9, "c89464").Px(12, 10, "b47c50").Px(5, 13, "b47c50").Px(11, 13, "c89464");
        c.Outline(0.6f);
        Part(c, l =>
        {
            Rgba worm = "e8869c";
            l.Rect(7, 8, 2, 4, worm).Rect(8, 6, 2, 3, worm).Rect(9, 4, 2, 3, worm).Rect(10, 3, 3, 2, worm);
            l.Px(7, 9, "f8c2ca").Px(8, 7, "f8c2ca").Px(9, 5, "f8c2ca").Px(8, 10, "b8546c").Px(9, 8, "b8546c");
        }, 0.65f);
        c.Px(12, 3, "2b1a2c");
        c.Px(1, 7, "c89464").Px(14, 8, "c89464").Px(2, 4, "e8d49c").Px(14, 13, "a8744c");
        return c;
    }

    // Pale granules and a little green, spread over tilled soil.
    private static Canvas Fertilizer()
    {
        Random rng = Seeded("fertilizer");
        Canvas c = New(16, 16);
        Scatter(rng, 4, (x, y) =>
        {
            Rgba color = rng.Next(3) switch { 0 => "f4ecd0", 1 => "b8e070", _ => "e8d49c" };
            c.Wrap(x, y, color);
            c.Wrap(x, y + 1, Rgba.Hex("3b2149", 110));
        });
        return c;
    }

    private static void Scenery()
    {
        Add("tree_palm", Palm());
        Add("driftwood", Driftwood());
        Add("boat", Boat());
        Add("obstacle_causeway", Causeway());
        Add("bunting", Bunting());
        Add("lantern_post", LanternPost());
        Add("banquet_table", BanquetTable());
        Add("dig_spot", DigSpot());
        Add("fertilizer", Fertilizer());
    }
}

static partial class Art
{
    private static void Spider(Canvas c, int f)
    {
        Ramp shell = new("2c1c40", "4c3868", "806498");
        foreach (int s in new[] { -1, 1 })
        {
            int X(int d) => s < 0 ? 7 - d : 8 + d;
            for (int i = 0; i < 3; i++)
            {
                int lift = (i + f + (s < 0 ? 0 : 1)) % 2;
                int y = 6 + (i * 3);
                c.Line(X(2), y + 2, X(5), y - 1 - lift, "2c1830").Line(X(5), y - 1 - lift, X(7), y + 2 - lift, "2c1830");
            }
        }

        Part(c, l => l.Ball(8, 6.5f + f, 3.8f, 3.6f, shell));
        Part(c, l => l.Ball(8, 11 + f, 3.2f, 2.8f, shell));
        c.Px(7, 4 + f, "e84858").Px(8, 5 + f, "e84858").Px(7, 6 + f, "e84858");
        c.Rect(6, 10 + f, 1, 2, "ff6850").Rect(9, 10 + f, 1, 2, "ff6850").Px(7, 13 + f, "f4ecdc").Px(8, 13 + f, "f4ecdc");
    }

    private static void Sporeling(Canvas c, int f)
    {
        Ramp stem = new("bc9880", "ead4b0", "fff0d4");
        Ramp cap = new("5c2468", "94409c", "c874c8");
        if (f == 0)
        {
            c.Rect(4, 13, 3, 2, stem.Dark).Rect(9, 13, 3, 2, stem.Dark);
        }
        else
        {
            c.Rect(3, 12, 3, 2, stem.Dark).Rect(10, 13, 3, 2, stem.Dark);
        }

        Part(c, l => l.Ball(8, 10.5f + f, 3.8f, 3.2f, stem));
        Part(c, l =>
        {
            l.Ball(8, 6 + f, 7, 5, cap);
            for (int y = 8 + f; y < 13 + f; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    l.Clear(x, y);
                }
            }

            l.Rect(2, 7 + f, 12, 1, "e8b8d8");
            l.Rect(4, 3 + f, 2, 2, "f4e8a0").Rect(10, 4 + f, 2, 2, "f4e8a0").Px(8, 2 + f, "f4e8a0").Px(7, 6 + f, "f4e8a0");
        });
        c.Outline();
        c.Rect(6, 9 + f, 1, 2, "2b1a2c").Rect(9, 9 + f, 1, 2, "2b1a2c").Px(7, 12 + f, "8c4c54").Px(8, 12 + f, "8c4c54");
        c.Px(1, 11 - f, "c8f078").Px(15, 9 + f, "c8f078").Px(14, 2 + (f * 2), "c8f078");
    }

    private static void Ghost(Canvas c, int f)
    {
        Ramp veil = new(Rgba.Hex("8ca0c8", 225), Rgba.Hex("c8dcf0", 225), Rgba.Hex("f4fcff", 235));
        int bob = f;
        c.Ball(8, 9 + bob, 6, 6.5f, veil);
        c.Rect(2, 9 + bob, 12, 9, veil.Mid).Rect(2, 9 + bob, 2, 9, veil.Light).Rect(12, 9 + bob, 2, 9, veil.Dark);
        for (int x = 2; x < 14; x++)
        {
            int drop = ((x + (f * 2)) % 4) is 0 or 1 ? 3 : 1;
            c.Rect(x, 18 + bob, 1, drop, x > 10 ? veil.Dark : veil.Mid);
        }

        c.Rect(1, 12 + bob - f, 2, 3, veil.Mid).Rect(13, 12 + bob - f, 2, 3, veil.Dark);
        c.Outline(0.55f);
        c.Rect(5, 8 + bob, 2, 3, "24204c").Rect(9, 8 + bob, 2, 3, "24204c").Px(5, 8 + bob, "80e8ff").Px(9, 8 + bob, "80e8ff");
        c.Rect(7, 13 + bob, 2, 2, "3c3464");
    }

    // A pincer with a notch cut from its top.
    private static void CrabClaw(Canvas c, Ramp shell, int notch, float x, int lift)
        => Part(c, l =>
        {
            l.Ball(x, 5 + lift, 2.5f, 2.5f, shell);
            for (int y = 2; y <= 4; y++)
            {
                l.Clear(notch, y + lift);
            }
        });

    private static void Crab(Canvas c, int f)
    {
        Ramp shell = new("a02c24", "e0542c", "ff9854");
        int left = f == 0 ? 0 : 2;
        int right = 2 - left;
        foreach (int s in new[] { -1, 1 })
        {
            int X(int d) => s < 0 ? 7 - d : 8 + d;
            c.Line(X(3), 12, X(6), 13 - f, shell.Dark).Line(X(6), 13 - f, X(6), 15 - f, shell.Dark);
            c.Line(X(2), 13, X(4), 14, shell.Dark).Px(X(3 + f), 15, shell.Dark);
        }

        c.Line(2, 7 + left, 4, 11, shell.Dark).Line(13, 7 + right, 11, 11, shell.Dark);
        c.Rect(6, 7, 1, 3, shell.Mid).Rect(9, 7, 1, 3, shell.Mid);
        Part(c, l => l.Ball(8, 11.5f, 4.8f, 3, shell));
        CrabClaw(c, shell, 2, 2.8f, left);
        CrabClaw(c, shell, 13, 13.2f, right);
        Part(c, l => l.Rect(5, 5, 2, 2, "fff8e8").Rect(9, 5, 2, 2, "fff8e8"), 0.6f);
        c.Px(6, 6, "201018").Px(9, 6, "201018").Line(7, 12, 8, 12, "7c1c20").Px(5, 10, "ffc080");
    }
}
static partial class Art
{
    // Palette with a three tone ramp of one color on the keys 1 (light), 2 (mid) and 3 (dark).
    private static Dictionary<char, Rgba> Tinted(string color)
    {
        Ramp r = Ramp.Of(color);
        return With(('1', r.Light), ('2', r.Mid), ('3', r.Dark));
    }

    // An icon built from shapes rather than string art.
    private static void Drawn(string name, Action<Canvas> draw)
    {
        Canvas c = New(16, 16);
        draw(c);
        Add($"item_{name}", c.Outline());
    }

    private static void Harvest()
    {
        Item("radish",
            "......G..G....",
            "..GG..Gg.Gg...",
            "..gGg.gggg....",
            "...ggfggf.....",
            ".....jfj......",
            "...JJjjjjj....",
            "..JJjjjjjqq...",
            "..Jjjjjjjqq...",
            "..jjjjjjjqq...",
            "...jjjjjqq....",
            "....eeeeq.....",
            ".....eec......",
            "......c.......",
            ".......c......");
        Item("melon",
            "..............",
            ".......ff.....",
            "......f.......",
            "....GGGgGG....",
            "..GGgGGgGGgg..",
            ".GGfGGfGGfGgg.",
            ".GfGGfGGGfGgg.",
            ".GfGGfGGGfGgg.",
            ".GfGGfGGGfggf.",
            ".gGfGgfGgfggf.",
            "..ggfggfgfgf..",
            "....ggggggf...",
            "..............",
            "..............");
        Item("pepper",
            "..............",
            "........ll....",
            ".......ll.....",
            ".......f......",
            "...GGGgfffggg.",
            "..GEGggfgggfg.",
            "..GGggfgggfgf.",
            "..Gggfgggfgf..",
            "..ggggfgggfgf.",
            "..ggggfgggfff.",
            "..fgggfgggfff.",
            "...fgfffgfff..",
            "....ff..fff...",
            "..............");
        Item("eggplant",
            ".........ff...",
            "........ff....",
            "......ggGg....",
            ".....gGGGgg...",
            ".....hhgfgg...",
            "....hHHhhih...",
            "...hHHhhhii...",
            "..hHHhhhhii...",
            ".hHEhhhhiii...",
            ".hHhhhhiii....",
            ".hhhhhiii.....",
            "..hhiiii......",
            "....ii........",
            "..............");
        Item("cranberry",
            "..............",
            "......g..G....",
            ".....gGggGg...",
            "....g..g......",
            "...RRr.g.RRr..",
            "..RErrqgRErrq.",
            "..Rrrrq.Rrrrq.",
            "..rrrqqRRrqqq.",
            "...qqqRErrq...",
            "..RRr.Rrrrq...",
            ".RErrqrrrqq...",
            ".rrrqq.qqq....",
            "..qqq.........",
            "..............");
        Item("grape",
            ".......v......",
            "...GG.v.......",
            "..GGGgvg......",
            "...ggHhgHh....",
            "...HhhhiHhhi..",
            "..HEhhiHEhhi..",
            "..hhiiHhhiii..",
            "...HhiHEhhi...",
            "..HEhhhhiii...",
            "..hhiiHhi.....",
            "...iiHEhhi....",
            ".....hhii.....",
            "......ii......",
            "..............");
        Item("frost_cabbage",
            "..E.........E.",
            "..............",
            ".....XXXXx....",
            "...XXEEXXxxx..",
            "..XEEXxxXxxxx.",
            ".xXEXxXXxxXxx.",
            ".XxXxXEEXxxXx.",
            ".XXxxXEXXxxxb.",
            ".xXXxxXXxxxxb.",
            ".BxXXxxxxxbbb.",
            "..BBxXxxbbbb..",
            "...bBBbbbbb...",
            ".....bbbb.....",
            "..............");

        Item("apple",
            "..............",
            ".......v......",
            "......v.GG....",
            "......vGGg....",
            "...RRrvrrrr...",
            "..RERrrrrrrrq.",
            ".RERrrrrrrrrq.",
            ".RRrrrrrrrrrq.",
            ".Rrrrrrrrrrqq.",
            ".rrrrrrrrrrqq.",
            "..rrrrrrrrqq..",
            "..qrrrqqrqqq..",
            "...qqq..qqq...",
            "..............");
        Item("cherry",
            "..............",
            ".........GGg..",
            ".......fgGg...",
            "......v.v.....",
            ".....v...v....",
            "....v.....v...",
            "...v.......v..",
            ".RRrr....RRrr.",
            "RERrrq..RERrrq",
            "RRrrrq..RRrrrq",
            "rrrrqq..rrrrqq",
            ".qqqq....qqqq.",
            "..............",
            "..............");
        Item("peach",
            "..............",
            "........GG....",
            ".......vGGg...",
            "......v.gg....",
            "...OOOvooJJ...",
            "..OAOOjooJJj..",
            ".OAAOOjoooJjj.",
            ".OAOOojooJJjj.",
            ".OOOooJoJJjjj.",
            ".OOoooJJJJjjq.",
            "..ooojJJjjjq..",
            "...jjjjjjqq...",
            ".....qq.qq....",
            "..............");
        Item("orange",
            "..............",
            "........GGG...",
            "......vGGgg...",
            "......v.......",
            "...OOOgfooo...",
            "..OAOOOooooo..",
            ".OAOOOooooopp.",
            ".OOOooopooopp.",
            ".OOooooooooop.",
            ".Ooopooooppop.",
            "..oooooopopp..",
            "...ooopoppp...",
            ".....ppppp....",
            "..............");

        string[][] crowns =
        [
            ["......GG......", "...GG.GGg.GG..", "..GGGggg.GGg..", "...ggg.vgggf..", "......GvGff...", ".....GGv......"],
            [".......G......", "....G..gG.G...", ".GGgggGvGgggG.", "..ffgggvgggf..", "......fvf.....", ".......v......"],
            [".G....Gg...G..", ".gG...gv..Gg..", "..gGg.gv.Ggf..", "...gGgGvGgf...", ".....gGvgf....", "......fvf....."],
            ["...GG...GG....", "..GGgg.GGgg...", "...ggf.vgff...", "....v.vv.v....", ".....vvv......", ".......v......"],
            [".....GGGg.....", "....GGgggg....", "GGG..ggfg..GG.", "GGggg.fvfgGggf", ".gggf..v.fggf.", "..ff...v..ff.."],
        ];
        foreach ((string fruit, string color, int crown, string light, string mid, string dark) in new[]
        {
            ("apple", "dc3834", 0, "8ccc50", "4c9c3e", "2c6a38"),
            ("cherry", "d01c48", 1, "b0dc5c", "68ac3c", "3c7a34"),
            ("peach", "f89878", 2, "a8d868", "7cb848", "4c8c3c"),
            ("orange", "f8941c", 4, "64b84c", "389040", "1f5c34"),
            ("apricot", "f8a838", 3, "a4d070", "78a848", "4a7a3c"),
            ("plum", "7c48b0", 0, "88b068", "587c58", "3a5a4c"),
            ("pomegranate", "b81c34", 2, "c0d058", "80a83c", "507a34"),
            ("lemon", "f8dc30", 4, "c8e468", "90c448", "5c9438"),
            ("olive", "6c7c34", 1, "c4d4a8", "8ca47c", "5c7c5c"),
        })
        {
            Dictionary<char, Rgba> palette = Tinted(color);
            palette['G'] = light;
            palette['g'] = mid;
            palette['f'] = dark;
            Item($"{fruit}_sapling", palette,
                [
                    .. crowns[crown],
                    ".......v..11..",
                    ".......v.1223.",
                    ".......v.2233.",
                    "...zAAAvAA33..",
                    "...AaaaaaaaA..",
                    "...zaarraazz..",
                    "....zaaaazz...",
                    ".....zzzz.....",
                ]);
        }

        Item("fertilizer",
            "..............",
            "....zAAAz.....",
            ".....zrz......",
            "....AAaaa.....",
            "...AAaaaaaz...",
            "..AAaaaaaaaz..",
            "..AaaGGaaaaz..",
            "..Aaa.gGgaaz..",
            "..AaaagfaaazE.",
            "..AaaavaaaazA.",
            "..aaaaaaaazzE.",
            "..zzzzzzzzz.EA",
            "..........EAEE",
            "..............");
    }

    private static void AnimalGoods()
    {
        string[] egg =
        [
            "..............",
            "..............",
            "......11......",
            ".....1EE2.....",
            "....1EE222....",
            "....1E2222....",
            "...11222222...",
            "...12222223...",
            "...12222223...",
            "...22222233...",
            "....222233....",
            ".....3333.....",
            "..............",
            "..............",
        ];
        string[] largeEgg =
        [
            "..............",
            ".....111......",
            "....1EE22..Y..",
            "...1EE2222YYY.",
            "..11E22222.Y..",
            "..1E2222222...",
            ".112222222223.",
            ".122222222223.",
            ".122222222233.",
            ".222222222233.",
            "..2222222333..",
            "...22223333...",
            ".....3333.....",
            "..............",
        ];
        Dictionary<char, Rgba> brown = With(('1', "fce4c4"), ('2', "e0ac7c"), ('3', "ac7050"));
        Item("egg", brown, egg);
        Item("large_egg", brown, largeEgg);
        Item("duck_egg", With(('1', "e4fcf0"), ('2', "a8d8c8"), ('3', "6c98a0")), egg);

        Item("milk",
            "..............",
            ".....bbbb.....",
            ".....BBBd.....",
            "......EE......",
            "......Ee......",
            ".....EEee.....",
            "....EEEeec....",
            "....EEEeec....",
            "....EBBBBc....",
            "....BEEBBd....",
            "....EEEeec....",
            "....EEEeec....",
            ".....cccc.....",
            "..............");
        Item("large_milk",
            "..............",
            "....rrrr......",
            "....RRRq...Y..",
            ".....EE...YYY.",
            "....EEee...Y..",
            "...EEEeecSS...",
            "..EEEEeeec.s..",
            "..EEEEeeec..s.",
            "..ErrrrrrrSSs.",
            "..RrEErrrq.s..",
            "..ErrrrrrqSs..",
            "..EEEEeeec....",
            "...cccccc.....",
            "..............");
        Drawn("wool", c =>
        {
            Ramp wool = new("c0acac", "f0e6d4", "fffaec");
            foreach ((float x, float y, float r) in new[] { (5f, 8f, 3.5f), (8.5f, 5.5f, 3.5f), (11.5f, 8f, 3.2f), (10f, 11f, 3.5f), (6f, 11f, 3.5f) })
            {
                c.Ball(x, y, r, r, wool);
            }

            c.Ellipse(8, 9, 3.5f, 3, wool.Mid);
            c.Line(6, 8, 8, 9, wool.Dark).Line(9, 7, 10, 9, wool.Dark).Line(7, 11, 9, 11, wool.Dark).Px(7, 6, wool.Light);
        });
        Item("hay",
            "..............",
            "..Y....y...Y..",
            "...Yy..Yy.Yy..",
            "....yy.yyyy...",
            "...Yyyyyyuu...",
            "..YyYyyYyyuu..",
            ".YyyyYyyyyuuu.",
            ".rrrrrrrrrrqq.",
            ".YyYyyyYyyuuu.",
            ".yyyYyYyyyuuu.",
            "..yyyyyyuuuu..",
            "..u.uu.uu.u...",
            "..............",
            "..............");
    }

    private static void Artisan()
    {
        // The world sprites are twice the height of an icon, so each machine gets its own small drawing.
        foreach (string name in new[] { "keg", "preserves_jar", "cheese_press", "mayo_maker", "loom", "bee_house" })
        {
            Add($"item_{name}", MachineIcon(name));
        }

        Item("ale",
            "..............",
            "...EEE.EE.....",
            "..EEEEEEEE....",
            "..EEEeEEEee...",
            "..wOOOOOOwwv..",
            "..wOYOOOOw.wv.",
            "..SSSSSSSS..v.",
            "..wOYOOOow..v.",
            "..wOYOOOowwv..",
            "..SSSSSSSSv...",
            "..wOOOooow....",
            "..vvvvvvvv....",
            "..............",
            "..............");
        Item("cheese",
            "..............",
            "..............",
            ".........YY...",
            ".......YYYyy..",
            ".....YYYYyyyy.",
            "...YYYYuYyyyy.",
            ".YYYYYYYYyyyy.",
            ".yyyyyyyyyuuu.",
            ".yyuuyyyyyuuu.",
            ".yyuuyyyuyuuu.",
            ".yyyyyyyyyuu..",
            ".uuuuuuuuuu...",
            "..............",
            "..............");

        string[] mayo =
        [
            "..............",
            "....222222....",
            "....233333....",
            "...cEEEEEEc...",
            "..EEEeeeeeec..",
            "..E11111111c..",
            "..E11EEE111c..",
            "..E1EE22E11c..",
            "..E11EEE111c..",
            "..E11111111c..",
            "..EEeeeeeeec..",
            "..EEeeeeeecc..",
            "...cccccccc...",
            "..............",
        ];
        Item("mayonnaise", With(('1', "f8c838"), ('2', "dc7830"), ('3', "a85024")), mayo);
        Item("duck_mayonnaise", With(('1', "58b8a8"), ('2', "2c8078"), ('3', "1c5058"), ('e', "e4f4c8")), mayo);

        Item("cloth",
            "..............",
            "..............",
            "...EEEEEEEEE..",
            "..EeeEEEEEEEc.",
            ".EecceBBBBBBb.",
            ".ecEEceeeeeec.",
            ".ecEcceBBBBBb.",
            ".eceeceeeeeec.",
            "..eccEeeeeecc.",
            "...cccccccccc.",
            "......EEEEEec.",
            "......BBBBBbd.",
            "......eeeeecc.",
            "......c.c.c.c.");
        Item("honey",
            "..........wv..",
            ".........wv...",
            "....WWWWwv....",
            "....wwwwvv....",
            "...cEOOOOEc...",
            "..eOOOOOOOoc..",
            "..eOEOOOOooc..",
            "..eOEAAAAooc..",
            "..eOOAuyAooc..",
            "..eOOAAAAooc..",
            "..eOooooooopc.",
            "...cooooppc...",
            "....cccccc....",
            "..............");

        string[] wine =
        [
            "......LL......",
            "......Wv......",
            "......ee......",
            "......es......",
            ".....1223.....",
            "....122223....",
            "...12E22223...",
            "...1AAAAAA3...",
            "...1A1221A3...",
            "...1A2332A3...",
            "...1AAAAAA3...",
            "...12222233...",
            "....333333....",
            "..............",
        ];
        string[] jam =
        [
            "..............",
            "....AAAAAA....",
            "...ArArArAa...",
            "..AAAAAAAAaa..",
            "..z.vvvvvv.z..",
            "...c222222c...",
            "..e12222223c..",
            "..e1E111122c..",
            "..eAAAAAAAAc..",
            "..eAA1221AAc..",
            "..eAAAAAAAAc..",
            "..e22222333c..",
            "...cccccccc...",
            "..............",
        ];
        foreach ((string fruit, string color) in new[]
        {
            ("apple", "e09c2c"), ("cherry", "a81438"), ("peach", "f8906c"), ("orange", "f87c14"), ("strawberry", "f04470"),
            ("blueberry", "4c64cc"), ("cranberry", "d42c2c"), ("grape", "8038a8"), ("melon", "8cc840"), ("blackberry", "4c2860"),
            ("apricot", "f4a434"), ("plum", "6c3494"), ("pomegranate", "8c1430"), ("sunfruit", "fccc10"), ("lemon", "f0d424"),
        })
        {
            Item($"wine_{fruit}", Tinted(color), wine);
            Item($"jam_{fruit}", Tinted(color), jam);
        }

        string[] juice =
        [
            "..........rE..",
            ".........rE...",
            "........rE....",
            "..eEEEErEEEc..",
            "..e...rE...c..",
            "..e11111111c..",
            "..e1E222223c..",
            "..e1E222223c..",
            "...e222223c...",
            "...e122233c...",
            "...e222333c...",
            "....e3333c....",
            "....cccccc....",
            "..............",
        ];
        string[] pickles =
        [
            "..............",
            "...SSSSSSSS...",
            "...ssssssst...",
            "..eEEEEEEEEc..",
            "..eXXXXXXXXc..",
            "..eX11XX12Xc..",
            "..eE123X223c..",
            "..eX233X233c..",
            "..eXXX11XXXc..",
            "..eE1X123X1c..",
            "..eX23X233Xc..",
            "..eXXXXXXXXc..",
            "...cccccccc...",
            "..............",
        ];
        foreach ((string crop, string color) in new[]
        {
            ("parsnip", "e8d090"), ("potato", "c08850"), ("cauliflower", "f4f0dc"), ("tomato", "e4402c"), ("corn", "f8cc20"), ("pumpkin", "ec7c1c"),
            ("radish", "e8488c"), ("pepper", "68b428"), ("eggplant", "7c3c9c"), ("frost_cabbage", "98dcc8"), ("winterroot", "6898e0"),
            ("garlic", "e4dcc0"), ("carrot", "f8841c"), ("onion", "d89c40"), ("beet", "a01c54"), ("kale", "3c8840"),
            ("cucumber", "5c9c34"), ("yam", "c4603c"),
        })
        {
            Dictionary<char, Rgba> tint = Tinted(color);
            Item($"juice_{crop}", tint, juice);

            // The brine takes a pale wash of the vegetable inside it.
            tint['X'] = Rgba.Hex(color).Mix("a4c89c", 0.74f);
            Item($"pickles_{crop}", tint, pickles);
        }

        Item("cloudberry_jam", Tinted("f49c28"), jam);
    }

    private static Canvas MachineIcon(string name)
    {
        Canvas c = New(16, 16);
        switch (name)
        {
            case "keg":
                // The barrel without its stand.
                Canvas world = Keg();
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        c.Px(x, y, world.Get(x, y + 11));
                    }
                }

                c.Rect(7, 4, 2, 2, Wood.Dark);
                break;
            case "preserves_jar":
                c.Rect(3, 6, 10, 9, "a4d4e4").Rect(4, 5, 8, 1, "a4d4e4").Rect(4, 8, 8, 6, "c83458").Rect(4, 8, 8, 1, "ec6c80").Rect(10, 9, 2, 5, "8c2048");
                c.Ellipse(7, 11, 1.4f, 1.4f, "e85470").Rect(4, 7, 1, 6, "e8fcff");
                c.Poly("e8d8b0", (4, 1), (12, 1), (14, 5), (12, 6), (10, 5), (8, 6), (6, 5), (4, 6), (2, 5)).Rect(4, 3, 8, 1, "a85c38").Px(5, 2, "c8483c").Px(9, 2, "c8483c");
                c.Outline();
                break;
            case "cheese_press":
                c.Rect(2, 2, 2, 13, Wood.Mid).Rect(12, 2, 2, 13, Wood.Mid).Box(2, 3, 12, 3, PaleWood);
                c.Rect(7, 1, 2, 8, Iron.Light).Rect(5, 1, 6, 1, Iron.Mid);
                c.Box(5, 8, 6, 2, Iron);
                c.Rect(5, 10, 6, 3, "f4c840").Rect(5, 10, 6, 1, "fce878");
                c.Box(1, 13, 14, 2, PaleWood);
                c.Outline();
                break;
            case "mayo_maker":
                c.Rect(3, 9, 10, 6, "5c9cb0").Rect(3, 9, 2, 6, "9cd4d8").Rect(11, 9, 2, 6, "3c6c88");
                c.Ball(6, 4.5f, 2.2f, 2.8f, new Ramp("c8a890", "f8e8d0", "ffffff")).Ball(10, 5, 2.2f, 2.8f, new Ramp("ac7050", "e0ac7c", "fce4c4"));
                c.Poly(Iron.Mid, (2, 5), (14, 5), (10, 9), (6, 9)).Rect(2, 5, 12, 1, Iron.Light);
                c.Rect(6, 10, 4, 3, "f4f0e4").Rect(7, 11, 2, 1, "f8c838").Rect(13, 10, 1, 2, "cc463c");
                c.Outline();
                break;
            case "loom":
                c.Rect(2, 1, 2, 14, Wood.Mid).Rect(12, 1, 2, 14, Wood.Mid);
                for (int x = 5; x < 12; x += 2)
                {
                    c.Rect(x, 3, 1, 10, "f0e8d8");
                }

                c.Rect(4, 8, 8, 5, "5c8cc0").Rect(4, 9, 8, 1, "f4ecd8").Rect(4, 11, 8, 1, "d86450");
                c.Box(1, 2, 14, 2, PaleWood).Box(1, 13, 14, 2, PaleWood);
                c.Outline();
                break;
            default:
                Ramp paint = new("c8a050", "f4dc88", "fff4c0");
                c.Box(3, 10, 10, 4, paint).Box(3, 6, 10, 4, paint).Rect(3, 14, 2, 1, Wood.Dark).Rect(11, 14, 2, 1, Wood.Dark);
                c.Poly("b4503c", (1, 6), (4, 2), (12, 2), (15, 6)).Rect(4, 2, 8, 1, "e0785c").Rect(1, 5, 14, 1, "8c3438");
                c.Rect(6, 12, 4, 1, "3a2434").Rect(7, 7, 2, 2, "3a2434");
                c.Outline();
                break;
        }

        return c;
    }

    private static void Gem(string name, string color, params string[] rows)
    {
        Dictionary<char, Rgba> palette = Tinted(color);
        palette['4'] = Rgba.Hex(color).Mix("ffffff", 0.75f);
        palette['5'] = Rgba.Hex(color).Mix("2b1030", 0.55f);
        Item(name, palette, rows);
    }

    private static void Treasures()
    {
        Gem("amethyst", "9c58c8",
            "..............",
            "......42......",
            ".....4123.....",
            ".....4123..4..",
            "..4..4123.423.",
            ".423.4123.123.",
            ".4123412231235",
            ".1123112231235",
            "..12311223235.",
            "..12312223355.",
            "...5555555555.",
            "..............",
            "..............",
            "..............");
        Gem("topaz", "f0a020",
            "..............",
            "..............",
            "....444111....",
            "...41111122...",
            "..4144222223..",
            "..1142222233..",
            "..1122222233..",
            "..1222222333..",
            "..1222223335..",
            "...22233355...",
            "....335555....",
            "..............",
            "..............",
            "..............");
        Gem("emerald", "20a868",
            "..............",
            "....444444....",
            "...41111113...",
            "..4122222233..",
            "..4124444323..",
            "..4124111323..",
            "..4121122323..",
            "..4121222323..",
            "..4122333323..",
            "..1122222233..",
            "...35555553...",
            "....555555....",
            "..............",
            "..............");
        Gem("ruby", "dc1c48",
            "..............",
            "..............",
            "...44411122...",
            "..4111222223..",
            ".444444443333.",
            ".111222223355.",
            "..1122222355..",
            "...12222355...",
            "....122355....",
            ".....1235.....",
            "......55......",
            "..............",
            "..............",
            "..............");
        Gem("diamond", "a4dcf4",
            "..4...........",
            ".444..........",
            "..4.444444....",
            "...41441443...",
            "..4144114423..",
            ".444444444443.",
            ".114124421233.",
            "..1412442123..",
            "...14244213...",
            "....124423....",
            ".....1443....4",
            "......23....44",
            ".............4",
            "..............");

        Dictionary<char, Rgba> old = With(('1', "d8e0a0"), ('2', "a8a858"), ('3', "6c7048"), ('4', "4c9c88"));
        Item("ancient_coin", old,
            "..............",
            ".....1111.....",
            "...11222223...",
            "..1222442223..",
            "..1233333323..",
            ".124232224243.",
            ".1223233324223",
            ".1223233324223",
            ".142322222443.",
            "..2233333343..",
            "..3222224433..",
            "...33222233...",
            ".....3333.....",
            "..............");
        Item("clay_idol",
            "..............",
            ".....OOoo.....",
            "....OOOooo....",
            "....OkOOkp....",
            "....OOooop....",
            ".....pppp.....",
            "...OOOOooop...",
            "..OOpOYYopopp.",
            "..Op.OYuop.pp.",
            "..pp.OOoop.pp.",
            ".....Oopop....",
            "....OOp.oop...",
            "...ppppppppp..",
            "..............");
        Item("fossil",
            "..............",
            "....SSSSSs....",
            "..SSSSSSSsss..",
            ".SSzzzzzzSsst.",
            ".SzAAzAAAzsst.",
            ".SzzzzzzAAzst.",
            ".SzAzSSAzAzst.",
            ".SzzzSzSzzzst.",
            ".SAAzzzSzAzst.",
            ".SszzAAzzzstt.",
            "..sszzzzzsstt.",
            "...sssssstt...",
            "..............",
            "..............");
        Item("silver_ring",
            "..............",
            ".......X......",
            "......XEX.....",
            ".....SxxxS....",
            "....SESSsSs...",
            "...SEs....Ss..",
            "..SEs......Ss.",
            "..SS.......st.",
            "..SS.......st.",
            "..sSs.....stt.",
            "...sSSsssstt..",
            "....sssstt....",
            "..............",
            "..............");
        Item("rune_tablet",
            "..............",
            "....SSSSSS....",
            "...SSsssssst..",
            "..SssXssXXsst.",
            "..SsXsXssXsst.",
            "..SssXsXXssst.",
            "..Sssssssssst.",
            "..SXXXssXsXst.",
            "..SssXssXXsst.",
            "..SsXsssXsXst.",
            "..Ssssssssstt.",
            "..Sssstsssttt.",
            ".stttttttttttt",
            "..............");
        Item("old_compass",
            "......uu......",
            ".....u..u.....",
            "....yyuuyy....",
            "..yyAAkAAAuu..",
            "..yAAAAArrAu..",
            ".yAAAAArrAAAu.",
            ".ykAAArrAAAku.",
            ".yAAASkAAAAAu.",
            ".yAASSAAAAAAu.",
            "..ySSAAAAAAu..",
            "..yuAAkAAAuu..",
            "....uuuuuu....",
            "..............",
            "..............");
    }

    private static void SeaFish()
    {
        Dictionary<char, Rgba> Colors(Rgba belly, Rgba body, Rgba back, Rgba fin, Rgba mark) => With(('1', belly), ('2', body), ('3', back), ('4', fin), ('5', mark));
        Item("pike", Colors("e8e8b0", "6c9440", "3c5c2c", "c8782c", "d0e488"),
            "..............",
            "..............",
            "..............",
            "..............",
            "..........44..",
            "4....3333333..",
            "44.33333333333",
            ".42252252522k2",
            ".4222522522222",
            "44.11111111...",
            "4....44..44...",
            "..............",
            "..............",
            "..............");
        Item("perch", Colors("fff0a0", "e8b830", "90781c", "e4503c", "4c4420"),
            "..............",
            "..............",
            "......4444....",
            ".....444444...",
            "4...3353353...",
            "44.353353533..",
            ".4225225252k2.",
            ".4225225252222",
            ".4225225251222",
            "44.151151111..",
            "4...11111114..",
            "......44..44..",
            "..............",
            "..............");
        Item("glowfish", Colors("fcffd8", "5cf4c4", "1c9c9c", "c870f0", "ffffff"),
            "..5...........",
            "..........5...",
            "......44......",
            ".....3333.....",
            "4...333333..5.",
            "44.33225222...",
            ".4422211122k2.",
            ".4422215122222",
            "44.222111222..",
            "4...222222....",
            ".....44.4.....",
            "...5..........",
            "...........5..",
            "..............");
        Item("sardine", Colors("f8fcff", "bcd0e0", "5c7ca4", "8ca0bc", "3c5878"),
            "..............",
            "..............",
            "..............",
            "..............",
            "..............",
            "4......4......",
            "44..3333333...",
            ".442525252k23.",
            ".442111111122.",
            "44...11111....",
            "4......4......",
            "..............",
            "..............",
            "..............");
        Item("mackerel", Colors("f0f4f8", "5cb0c4", "246c8c", "3c5c74", "14304c"),
            "..............",
            "..............",
            "..............",
            ".......44.....",
            "44....3333....",
            ".4..35353533..",
            ".4425353535353",
            "..4222222222k2",
            ".4421111111112",
            ".4...1111111..",
            "44....44......",
            "..............",
            "..............",
            "..............");
        Item("tuna", Colors("dce4ec", "5868a4", "28305c", "f4c430", "8c9cd0"),
            "..............",
            ".......4......",
            "......33......",
            "4....33333....",
            "44.433333333..",
            ".4.4222222222.",
            ".334225222k22.",
            "..4222252222222",
            ".34111111111..",
            ".4.411111111..",
            "44....1111....",
            "4......33.....",
            ".......4......",
            "..............");
        Item("pufferfish", Colors("fff8d8", "e8c850", "a87c28", "e89030", "6c4820"),
            "......3.......",
            "..3...3...3...",
            "...33333333...",
            "...325333523..",
            ".3322222222233",
            "4.225222252k2.",
            "442222222222k.",
            "44222252222222",
            "4.211111111144",
            ".33111111112..",
            "...11111111...",
            "...3.1111.3...",
            "..3...3....3..",
            "..............");
        Item("octopus", Colors("ffb4a0", "dc5468", "9c2c54", "dc5468", "ffd8cc"),
            "..............",
            ".....3333.....",
            "...33222222...",
            "..3225522222..",
            "..3252222222..",
            "..32222222222.",
            "..322k222k222.",
            "..32222222222.",
            "...221222122..",
            "..22.22.22.22.",
            ".22..22.22..22",
            ".2.1.2..2..1.2",
            "..11.2..2..11.",
            "....11..11....");
        Item("snapper", Colors("ffd8d0", "ec5c50", "ac2c3c", "f8905c", "ffa090"),
            "..............",
            "..............",
            ".....3.3.3....",
            "....3333333...",
            "...333333333..",
            "4..332222222..",
            "44.32252222k2.",
            ".4222225222222",
            ".4422222242222",
            "4421111144112.",
            "44.111111111..",
            "4...1111111...",
            ".....44..44...",
            "..............");
    }

    private static void WildGoods()
    {
        Item("hazelnut",
            "..............",
            ".......GG.....",
            "......gGg.....",
            "....G.gg.G....",
            "...GgGgGgGg...",
            "...gLLLLLLg...",
            "..LWWLLLLLLv..",
            "..LWELLLLLLv..",
            "..LWLLLLLLLv..",
            "..lLLLLLLLvv..",
            "...lLLLLLvv...",
            "....lLLLvv....",
            "......vv......",
            "..............");
        Item("holly",
            "..............",
            ".G..G.....G..G",
            ".fGGf.....fGGf",
            "fGGGGf...GGGGf",
            ".fGGGGf.GGGGf.",
            "fGGGGGGfGGGGGf",
            ".ffffGrrrffff.",
            ".....RErRr....",
            "....rrrrRErr..",
            "....rrr.rrrr..",
            ".....q...qq...",
            "..............",
            "..............",
            "..............");
        Item("coconut",
            "..............",
            ".....LLLL.....",
            "...LLWLLLLl...",
            "..LWWLLLLLll..",
            ".LWLlLLLLLLll.",
            ".LLLLLkLLkLlv.",
            ".LLlLLLLLLllv.",
            ".LLLLLLkLlllv.",
            ".lLLlLLLllllv.",
            "..lLLLlllllv..",
            "..vllllllvv...",
            "....vvvvv.....",
            "..............",
            "..............");
        Item("coral",
            "..............",
            "..R...........",
            "..Rr...R..R...",
            "..Rr..RR..Rr..",
            "R..Rr.Rr.Rr...",
            "Rr.Rr.Rr.Rr.R.",
            ".Rr.Rr.RrRr.Rr",
            "..RrRr.RrR.Rr.",
            "...RrrRrr.Rr..",
            "....RrrrrRr...",
            ".....rrrrq....",
            "...SSsrqqSSs..",
            "..SssssssssSt.",
            "..............");
        Item("seaweed",
            "..G.......G...",
            "..Gf.....GG...",
            "...Gf...Gf....",
            "...Gf.G.Gf..G.",
            "..Gf..Gf.Gf.Gf",
            ".Gf...Gf.Gf.Gf",
            ".Gf..Gf..GfGf.",
            "..Gf.Gf.Gf.Gf.",
            "...GfGf.Gf.Gf.",
            "...gfgfGf.Gf..",
            "....gfgfgfgf..",
            ".....gfffff...",
            "......ffff....",
            "..............");
    }

    private static void Dishes()
    {
        Item("omelet",
            "..............",
            "..............",
            "..............",
            "....YYYYYy....",
            "..YYYYgYYyyy..",
            ".YYrYYYYYyyyy.",
            ".YYYYYYgYryyu.",
            "eyYYgYYyyyyuue",
            "eEuyyyyyyuuuee",
            ".eEEEEEEEEeec.",
            "..cccccccccc..",
            "..............",
            "..............",
            "..............");
        Item("pizza",
            "..............",
            "..WWWWWWWWWW..",
            ".WWWWWWWWWWwv.",
            ".wYYYYYYYYYyv.",
            "..YrrYYYYYyy..",
            "..YrqYYgYyyy..",
            "...YYYYYrry...",
            "...YgYYYrqy...",
            "....YYYYyy....",
            "....YrrYyy....",
            ".....rqyy.....",
            ".....YYyy.....",
            "......yu......",
            "..............");
        Item("fish_taco",
            "..............",
            "..............",
            "..............",
            "....GG.rG.G...",
            "...GeeGrrGeG..",
            "..GeeeeGGeeeG.",
            ".AAAAAAAAAAAA.",
            ".AOOOOOOOOOOa.",
            ".AOOOaOOOOOaa.",
            "..AOOOOOaOaa..",
            "..aOOaOOOOaz..",
            "...aaaaaaazz..",
            ".....zzzz.....",
            "..............");
        Item("fruit_salad",
            "..............",
            "......hh.g....",
            "..rr.hHhiGG...",
            ".rRrrOOhiYYy..",
            ".rrqOAOooYyu..",
            ".GGgqOoorRryy.",
            ".GgfGGhhrrqjj.",
            ".EBBBBBBBBBBd.",
            ".eBEbbbbbbbbd.",
            "..BEbbbbbbbd..",
            "...bbbbbbbd...",
            "....dddddd....",
            "..............",
            "..............");
        Item("pancakes",
            "..............",
            "......YY......",
            "....oOYYOo....",
            "..OOOpOOOOoo..",
            "..AAAAApAAAz..",
            "..oOOOOOOOpp..",
            "..AAAAAAAAAz..",
            "..oOOOOOOOpp..",
            "..AAAAAAAAAz..",
            "..zppppppppz..",
            ".EEEEEEEEEEec.",
            "..cccccccccc..",
            "..............",
            "..............");
        Item("chowder",
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...cccccccc...",
            ".cEEAEEEgEEec.",
            ".cAEEgEAAEEec.",
            ".rEEEEEEEEEEq.",
            ".rRRrrrrrrrrq.",
            "..RErrrrrrrq..",
            "..rRrrrrrrqq..",
            "...rrrrrrqq...",
            "....qqqqqq....",
            "..............");
        Item("cranberry_sauce",
            "..............",
            "..........SS..",
            ".........Ss...",
            "....rr..Ss....",
            "...rRErsSrr...",
            "..rRrrqrrrRr..",
            ".rrqrrrREqrrq.",
            ".EqqqqqqqqqqE.",
            ".eEEEEEEEEeec.",
            "..eEEEeeeeec..",
            "...eeeeeeec...",
            ".....cccc.....",
            "...cccccccc...",
            "..............");
        Item("stuffed_pepper",
            "..............",
            "..............",
            "......ff......",
            ".....ff.......",
            "....AaYaAy....",
            "...gAYAaAaAg..",
            "..GGaAraYaGGg.",
            "..GEGGGGGGGgf.",
            "..GGGgGGGgGgf.",
            "..GGGgGGGgggf.",
            "..gGGgGGGggff.",
            "...gggfggggf..",
            "....ff..fff...",
            "..............");
        Item("cheesecake",
            "..............",
            "..............",
            ".......rr.....",
            "......rERq....",
            ".....rrrrqr...",
            "...AAArrAArA..",
            ".AAAAAAAAAAAa.",
            ".AAAAAAAAAAAa.",
            ".YAAAAAAAAAAa.",
            ".AAAAAAAAAAaa.",
            ".zlzzlzzlzzzz.",
            ".llllllllllll.",
            "..............",
            "..............");
    }
}

static partial class Art
{
    private static Canvas SeedMaker()
    {
        Canvas c = New(16, 32);
        Ramp paint = new("2c6440", "489850", "80c468");
        Part(c, l => l.Rect(2, 28, 3, 4, Wood.Dark).Rect(11, 28, 3, 4, Wood.Dark));
        Part(c, l => l.Box(2, 17, 12, 12, paint).Rect(4, 24, 8, 3, paint.Dark).Rect(4, 24, 8, 1, paint.Light).Px(7, 25, Gold.Light).Px(8, 25, Gold.Light));
        Part(c, l => l.Ellipse(8, 20, 2.8f, 2.8f, "f4ecd8").Px(7, 19, "bc8a28").Px(8, 20, "70422a").Px(9, 21, "bc8a28").Px(7, 21, "70422a"), 0.6f);
        Part(c, l => l.Poly(Iron.Mid, (1, 7), (15, 7), (10, 16), (6, 16)).Poly(Iron.Light, (1, 7), (6, 7), (8, 16), (6, 16)).Rect(6, 15, 4, 2, Iron.Dark));
        Part(c, l => l.Rect(1, 6, 14, 2, Gold.Mid).Rect(1, 6, 14, 1, Gold.Light));
        c.Px(5, 5, "e8bc7c").Px(6, 4, "c89458").Px(7, 5, "f0c638").Px(9, 5, "c89458").Px(10, 4, "e8bc7c").Px(8, 4, "a4693a").Px(11, 5, "a4693a");
        Part(c, l => l.Line(14, 20, 15, 20, Iron.Light).Rect(15, 18, 1, 3, Iron.Light).Rect(14, 16, 2, 2, "cc463c"), 0.6f);
        return c;
    }

    private static Canvas Kiln()
    {
        Canvas c = New(16, 32);
        Ramp clay = new("8c3c34", "bc6448", "e09068");
        Part(c, l => Bricks(l, 10, 5, 4, 12, clay));
        Part(c, l => l.Rect(9, 3, 6, 3, Stone.Mid).Rect(9, 3, 6, 1, Stone.Light));
        Part(c, l =>
        {
            l.Ball(8, 20, 7, 8.5f, clay).Rect(1, 20, 14, 9, clay.Mid).Rect(1, 20, 2, 9, clay.Light).Rect(12, 20, 3, 9, clay.Dark);
            foreach (int y in new[] { 15, 19, 23, 27 })
            {
                for (int x = 1; x < 15; x++)
                {
                    if (l.Solid(x, y))
                    {
                        l.Px(x, y, clay.Dark);
                    }
                }

                for (int x = 3 + (y % 8 / 4 * 2); x < 14; x += 4)
                {
                    l.Px(x, y + 1, clay.Dark).Px(x, y + 2, clay.Dark);
                }
            }
        });
        Part(c, l => l.Ellipse(8, 23, 4.5f, 3.5f, Stone.Mid).Rect(4, 23, 9, 6, Stone.Mid).Rect(5, 20, 6, 1, Stone.Light), 0.5f);
        c.Ellipse(8, 23.5f, 3, 2.5f, "2c1420").Rect(5, 23, 6, 5, "2c1420");
        c.Rect(5, 26, 6, 2, "e2542c").Rect(6, 25, 4, 2, "f89a30").Px(7, 24, "fde060").Px(8, 25, "fde060").Px(9, 24, "f89a30").Px(7, 26, "fffbd0");
        Part(c, l => l.Rect(0, 29, 16, 3, Stone.Mid).Rect(0, 29, 16, 1, Stone.Light));
        c.Px(12, 1, Rgba.Hex("e8e4e4", 190)).Px(13, 0, Rgba.Hex("e8e4e4", 150)).Px(11, 1, Rgba.Hex("e8e4e4", 130));
        return c;
    }

    private static Canvas FishSmoker()
    {
        Canvas c = New(16, 32);
        Ramp dark = new("4c2c28", "744834", "9c6c44");
        Part(c, l => l.Rect(2, 29, 3, 3, Stone.Dark).Rect(11, 29, 3, 3, Stone.Dark));
        Part(c, l => l.Rect(10, 4, 3, 7, Iron.Mid).Rect(10, 4, 1, 7, Iron.Light).Rect(9, 3, 5, 2, Iron.Dark));
        Part(c, l =>
        {
            l.Box(2, 11, 12, 19, dark);
            for (int x = 5; x < 13; x += 3)
            {
                l.Rect(x, 12, 1, 17, dark.Dark);
            }

            l.Rect(2, 25, 12, 1, Iron.Mid);
        });
        Part(c, l => l.Poly(Wood.Mid, (0, 12), (4, 7), (12, 7), (16, 12)).Rect(4, 7, 8, 1, Wood.Light).Rect(0, 11, 16, 1, Wood.Dark));
        Part(c, l => l.Rect(4, 14, 8, 9, "2c1c24"), 0.4f);
        c.Rect(4, 15, 8, 1, Iron.Light);
        foreach (int x in new[] { 5, 9 })
        {
            c.Px(x, 16, "e8bc7c").Rect(x, 17, 2, 4, "d08c3c").Px(x, 17, "f0b860").Px(x + 1, 20, "8c4c24").Px(x - 1, 21, "b06c30").Px(x + 1, 21, "b06c30").Px(x, 19, "8c4c24");
        }

        c.Rect(6, 27, 4, 2, "2c1420").Rect(6, 28, 4, 1, "e2542c").Px(7, 27, "f89a30").Px(12, 18, Gold.Mid).Px(12, 19, Gold.Dark);
        c.Px(12, 2, Rgba.Hex("d8d4d8", 190)).Px(13, 1, Rgba.Hex("d8d4d8", 160)).Px(11, 0, Rgba.Hex("d8d4d8", 130)).Px(14, 1, Rgba.Hex("d8d4d8", 110));
        return c;
    }

    private static Canvas Tapper()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(2, 6, 4, 26, Wood.Mid).Rect(2, 6, 1, 26, Wood.Light).Rect(5, 6, 1, 26, Wood.Dark).Px(3, 14, Wood.Dark).Px(3, 15, Wood.Dark).Px(4, 23, Wood.Dark));
        Part(c, l => l.Rect(1, 5, 6, 2, PaleWood.Mid).Rect(1, 5, 6, 1, PaleWood.Light));
        Part(c, l => l.Rect(1, 30, 6, 2, Stone.Mid).Rect(1, 30, 6, 1, Stone.Light));
        Part(c, l => l.Rect(6, 11, 5, 2, Iron.Mid).Rect(6, 11, 5, 1, Iron.Light).Rect(10, 12, 1, 3, Iron.Mid));
        c.Line(6, 20, 10, 15, Iron.Dark).Line(14, 20, 10, 15, Iron.Dark);
        Part(c, l =>
        {
            l.Poly(PaleWood.Mid, (6, 19), (15, 19), (14, 29), (7, 29));
            l.Line(7, 20, 8, 28, PaleWood.Light).Line(13, 20, 12, 28, PaleWood.Dark).Line(10, 20, 10, 28, PaleWood.Dark);
            l.Rect(6, 21, 9, 1, Iron.Mid).Rect(7, 26, 7, 1, Iron.Mid);
            l.Rect(6, 19, 9, 1, "e8a030").Px(8, 19, "fcd068");
        });
        c.Px(10, 16, "e8a030").Px(10, 17, "fcd068");
        return c;
    }

    private static Canvas CrabPot()
    {
        Canvas c = New(16, 16);
        c.Ellipse(8, 12.5f, 8, 3, Rgba.Hex("9ed4f0", 110)).Ellipse(8, 12.5f, 6.5f, 2.2f, Rgba.Hex("2c5c90", 150));
        Part(c, l =>
        {
            l.Ellipse(8, 8, 6, 5, Rgba.Hex("3a2434", 150)).Rect(2, 8, 12, 4, Rgba.Hex("3a2434", 150));
            for (int x = 2; x < 14; x += 3)
            {
                for (int y = 3; y < 12; y++)
                {
                    if (l.Get(x, y).A > 0)
                    {
                        l.Px(x, y, PaleWood.Mid);
                    }
                }
            }

            l.Line(4, 4, 11, 4, PaleWood.Light).Line(3, 7, 12, 7, PaleWood.Mid).Rect(2, 11, 12, 1, Wood.Mid).Rect(13, 6, 1, 6, Wood.Mid);
        });
        c.Rect(7, 1, 2, 2, "cc463c").Px(7, 1, "ee7a60");
        c.Line(1, 13, 4, 14, Rgba.Hex("dff4f8", 220)).Line(11, 14, 14, 13, Rgba.Hex("dff4f8", 220)).Px(6, 15, "9ed4f0").Px(7, 15, "9ed4f0").Px(0, 11, "9ed4f0").Px(15, 11, "9ed4f0");
        return c;
    }

    private static Canvas Bomb(int frame)
    {
        Canvas c = New(16, 16);
        Part(c, l => l.Ball(7, 10, 5.5f, 5.5f, new Ramp("221a30", "3c3450", "6c6488")).Px(4, 8, "d8d4ec").Px(5, 7, "d8d4ec"));
        Part(c, l => l.Poly(Iron.Mid, (8, 4), (11, 3), (13, 6), (11, 8)).Line(9, 4, 11, 4, Iron.Light));
        c.Line(11, 4, 12, 3, "d8ae74").Px(13, 3, "a67a4e");
        if (frame == 0)
        {
            c.Px(13, 2, "fffbd0").Px(13, 1, "fde060").Px(12, 2, "fde060").Px(14, 2, "fde060").Px(13, 3, "f89a30").Px(13, 0, "f89a30").Px(11, 2, "e2542c").Px(15, 2, "e2542c");
        }
        else
        {
            c.Px(13, 2, "fffbd0").Px(12, 1, "fde060").Px(14, 1, "fde060").Px(14, 3, "fde060").Px(11, 0, "f89a30").Px(15, 0, "f89a30").Px(15, 4, "f89a30").Px(13, 0, "e2542c").Px(10, 2, "e2542c");
        }

        return c;
    }

    private static Canvas Blast()
    {
        Canvas c = New(32, 32);
        Random rng = Seeded("fx_blast");
        void Burst(float radius, int spikes, float inner, Rgba color)
        {
            (int X, int Y)[] points = new (int X, int Y)[spikes * 2];
            for (int i = 0; i < points.Length; i++)
            {
                float angle = i * MathF.PI / spikes;
                float r = i % 2 == 0 ? radius - rng.Next(3) : radius * inner;
                points[i] = ((int)MathF.Round(16 + (MathF.Cos(angle) * r)), (int)MathF.Round(16 + (MathF.Sin(angle) * r)));
            }

            c.Poly(color, points);
        }

        foreach ((float x, float y, float r) in new[] { (7f, 8f, 5f), (25f, 9f, 4.5f), (6f, 23f, 4f), (24f, 24f, 5f), (16f, 6f, 4f) })
        {
            c.Ball(x, y, r, r, new Ramp("5c4c58", "8c7c80", "c0b0a8"));
        }

        Burst(16, 9, 0.62f, "d8442c");
        Burst(13, 8, 0.66f, "f89830");
        Burst(10, 7, 0.68f, "fce050");
        c.Ellipse(16, 16, 4.5f, 4.5f, "fffbe0");
        c.Outline(0.55f);
        foreach ((int x, int y) in new[] { (2, 15), (29, 18), (15, 30), (28, 3), (3, 29) })
        {
            c.Rect(x, y, 2, 2, "f89830").Px(x, y, "fce050");
        }

        return c;
    }

    private static Canvas FlowerBed()
    {
        Canvas c = New(16, 16);
        Part(c, l => l.Box(1, 10, 14, 5, Wood).Rect(1, 10, 14, 1, PaleWood.Light).Px(5, 13, Wood.Dark).Px(10, 13, Wood.Dark));
        Part(c, l => l.Ellipse(8, 9, 6.5f, 2.5f, "4c9c3e").Ball(4, 8, 3, 2.5f, new Ramp("2c6a38", "4c9c3e", "8ccc50")).Ball(11.5f, 8, 3.5f, 2.5f, new Ramp("2c6a38", "4c9c3e", "8ccc50")));
        foreach ((int x, int y, Rgba petal) in new[] { (3, 5, (Rgba)"e8586c"), (8, 4, (Rgba)"f4f0e4"), (12, 5, (Rgba)"9c70d8"), (6, 8, (Rgba)"f0a030"), (11, 9, (Rgba)"f090b0") })
        {
            c.Px(x - 1, y, petal).Px(x + 1, y, petal).Px(x, y - 1, petal).Px(x, y + 1, petal).Px(x, y, "fbe068");
        }

        return c;
    }

    private static Canvas HayBaleSprite()
    {
        Canvas c = New(16, 16);
        HayBale(c, 1, 4, 14, 11);
        c.Px(0, 13, "e4bc48").Px(1, 3, "fce484").Px(2, 2, "e4bc48").Px(13, 2, "e4bc48").Px(14, 3, "b4802c").Px(15, 14, "e4bc48").Px(8, 3, "fce484");
        return c;
    }

    private static Canvas Gnome()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(4, 21, 3, 2, "5c3428").Rect(9, 21, 3, 2, "5c3428"));
        Part(c, l => l.Poly("3e7ac2", (5, 13), (11, 13), (13, 21), (3, 21)).Line(5, 14, 4, 20, "78b8ea").Line(11, 14, 12, 20, "2c4a8a").Rect(4, 18, 9, 1, "5c3428").Px(8, 18, "f0c638"));
        Part(c, l => l.Ball(8, 10.5f, 3.8f, 3.2f, new Ramp("c88868", "f0b890", "fcd8b8")));
        Part(c, l => l.Poly("f2ecdc", (4, 11), (7, 13), (9, 13), (12, 11), (11, 16), (8, 19), (5, 16)).Line(10, 14, 8, 18, "c2b8b4"), 0.55f);
        Part(c, l => l.Poly("cc463c", (3, 9), (9, 0), (13, 9)).Line(5, 7, 8, 2, "ee7a60").Line(10, 3, 12, 8, "8e2c38").Rect(3, 8, 11, 1, "8e2c38"));
        c.Px(6, 10, "2b1a2c").Px(10, 10, "2b1a2c").Rect(7, 11, 2, 1, "e8869c").Px(8, 12, "ffffff");
        return c;
    }

    private static Canvas LampPost()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(4, 29, 8, 3, Stone.Mid).Rect(4, 29, 8, 1, Stone.Light));
        Part(c, l => l.Rect(7, 12, 2, 17, Iron.Mid).Rect(7, 12, 1, 17, Iron.Light).Rect(6, 26, 4, 3, Iron.Dark).Rect(6, 12, 4, 1, Iron.Light));
        c.Ellipse(8, 7.5f, 8, 7.5f, Rgba.Hex("fce478", 45));
        Part(c, l => l.Rect(5, 5, 6, 6, "fcd050").Rect(6, 6, 4, 4, "fce890").Rect(7, 7, 2, 2, "fffbd0").Rect(5, 5, 1, 6, Iron.Dark).Rect(10, 5, 1, 6, Iron.Dark).Rect(4, 11, 8, 1, Iron.Mid));
        Part(c, l => l.Poly(Iron.Mid, (3, 5), (6, 2), (10, 2), (13, 5)).Rect(6, 2, 4, 1, Iron.Light).Rect(3, 4, 10, 1, Iron.Dark).Rect(7, 0, 2, 2, Iron.Light));
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas BirdBath()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Box(4, 20, 8, 3, Stone));
        Part(c, l => l.Rect(6, 13, 4, 7, Stone.Mid).Rect(6, 13, 1, 7, Stone.Light).Rect(9, 13, 1, 7, Stone.Dark).Rect(5, 13, 6, 1, Stone.Light).Rect(5, 19, 6, 1, Stone.Mid));
        Part(c, l => l.Poly(Stone.Mid, (1, 10), (15, 10), (11, 14), (5, 14)).Ellipse(8, 10, 7.5f, 3, Stone.Light).Ellipse(8, 10, 5.8f, 2, "5ca4d8").Line(4, 10, 7, 9, "b4e4f6"));
        Part(c, l => l.Ball(9.5f, 6.5f, 2.8f, 2.4f, new Ramp("2c4a8a", "3e7ac2", "78b8ea")).Ball(11.5f, 4.5f, 2, 2, new Ramp("2c4a8a", "3e7ac2", "78b8ea")).Line(5, 4, 7, 6, "3e7ac2").Rect(8, 7, 3, 2, "f2a860"), 0.6f);
        c.Px(12, 4, "100c18").Px(14, 5, "f0a030").Px(9, 9, "e2862c").Px(11, 9, "e2862c").Px(3, 8, "dff4f8").Px(4, 7, "dff4f8");
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas Signpost()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(7, 4, 2, 19, Wood.Mid).Rect(7, 4, 1, 19, Wood.Light));
        Part(c, l => l.Poly(PaleWood.Mid, (2, 3), (12, 3), (15, 7), (12, 10), (2, 10)).Rect(2, 3, 10, 1, PaleWood.Light).Rect(2, 9, 10, 1, PaleWood.Dark).Line(4, 5, 9, 5, "5c3a2c").Line(4, 7, 11, 7, "5c3a2c"));
        Part(c, l => l.Poly(PaleWood.Mid, (14, 12), (4, 12), (1, 15), (4, 18), (14, 18)).Rect(4, 12, 10, 1, PaleWood.Light).Rect(4, 17, 10, 1, PaleWood.Dark).Line(5, 15, 11, 15, "5c3a2c"));
        c.Px(7, 4, Iron.Dark).Px(8, 13, Iron.Dark).Rect(5, 22, 6, 1, "529139").Px(4, 21, "6aaa45").Px(11, 21, "6aaa45").Px(10, 22, "86c552");
        return Grounded(c, 2, 2, 70);
    }

    private static Canvas Greenhouse()
    {
        Canvas c = New(88, 96);
        Ramp frame = new("8ca8a0", "dcece0", "ffffff");
        Ramp glass = new("5c9ca8", "8cc8cc", "c4ecec");
        Ramp leaf = new("2c6a38", "4c9c3e", "8ccc50");
        Part(c, l =>
        {
            l.Rect(5, 49, 78, 41, glass.Mid);
            l.Rect(5, 49, 78, 6, glass.Dark);
            for (int x = 9; x < 84; x += 7)
            {
                l.Ball(x, 83 - (x % 4), 4, 5.5f, leaf).Ball(x + 3, 87, 3, 3.5f, leaf);
                l.Px(x, 79 - (x % 4), x % 2 == 0 ? "ee6878" : "fce068").Px(x + 3, 85, "f4f0e4");
            }

            for (int x = 14; x < 76; x += 18)
            {
                l.Line(x, 70, x + 9, 59, Rgba.Hex("ffffff", 150)).Line(x + 3, 73, x + 8, 67, Rgba.Hex("ffffff", 100));
            }

            foreach (int x in new[] { 5, 15, 24, 33, 53, 62, 72, 81 })
            {
                l.Rect(x, 49, 2, 41, frame.Mid).Rect(x, 49, 1, 41, frame.Light);
            }

            l.Rect(5, 66, 78, 1, frame.Mid);
        });
        Part(c, l =>
        {
            l.Poly(glass.Mid, (1, 50), (16, 14), (72, 14), (87, 50));
            l.Poly(glass.Light, (16, 14), (40, 14), (20, 50), (1, 50));
            for (int x = 16; x <= 72; x += 14)
            {
                int foot = 1 + ((x - 16) * 85 / 56);
                l.Line(x, 14, foot, 49, frame.Mid);
            }

            l.Rect(10, 29, 68, 1, frame.Mid).Rect(5, 40, 78, 1, frame.Mid);
            l.Line(48, 27, 58, 18, "ffffff").Line(66, 45, 73, 38, "ffffff");
        });
        Part(c, l => l.Rect(15, 12, 58, 3, frame.Mid).Rect(15, 12, 58, 1, frame.Light));
        Part(c, l => l.Rect(1, 49, 86, 3, frame.Mid).Rect(1, 49, 86, 1, frame.Light).Rect(1, 51, 86, 1, frame.Dark));
        for (int x = 20; x < 72; x += 12)
        {
            Part(c, l => l.Rect(x, 9, 1, 3, frame.Mid).Px(x, 8, Gold.Mid), 0.6f);
        }

        // Gabled porch over the door.
        Part(c, l => l.Poly(glass.Light, (30, 60), (44, 40), (58, 60)));
        Part(c, l => l.Line(30, 60, 44, 40, frame.Light).Line(44, 40, 58, 60, frame.Mid).Line(31, 60, 44, 41, frame.Light).Line(44, 41, 57, 60, frame.Mid).Line(44, 43, 44, 59, frame.Mid).Rect(30, 59, 29, 2, frame.Mid), 0.6f);
        Part(c, l => l.Rect(43, 35, 2, 5, frame.Mid).Rect(42, 34, 4, 2, Gold.Mid).Px(42, 34, Gold.Light), 0.6f);

        Part(c, l =>
        {
            l.Rect(3, 86, 82, 8, Stone.Mid).Rect(3, 86, 82, 1, Stone.Light);
            for (int x = 9; x < 84; x += 8)
            {
                l.Rect(x, 87, 1, 7, Stone.Dark);
            }
        });
        Part(c, l =>
        {
            l.Rect(35, 63, 19, 30, frame.Mid).Rect(35, 63, 19, 1, frame.Light);
            foreach (int x in new[] { 37, 45 })
            {
                l.Rect(x, 65, 7, 19, glass.Mid).Line(x + 1, 74, x + 5, 68, "ffffff").Rect(x, 75, 7, 1, frame.Mid).Rect(x, 85, 7, 7, frame.Dark);
            }

            l.Rect(44, 64, 1, 29, "3a5450").Px(42, 80, Gold.Light).Px(46, 80, Gold.Light);
        });
        Part(c, l => l.Rect(32, 93, 25, 2, Stone.Mid).Rect(32, 93, 25, 1, Stone.Light));
        return Grounded(c);
    }

    private static Canvas Stable()
    {
        Canvas c = New(72, 80);
        Ramp boards = new("6c3c30", "985c38", "c08450");
        Ramp roof = new("2c4c3c", "447054", "6c9c6c");
        Part(c, l =>
        {
            l.Rect(5, 36, 62, 41, boards.Mid);
            for (int x = 10; x < 66; x += 6)
            {
                l.Rect(x, 36, 1, 41, boards.Dark).Rect(x + 1, 36, 1, 41, boards.Light);
            }

            l.Rect(5, 40, 62, 4, boards.Dark);
            l.Rect(5, 36, 3, 41, PaleWood.Mid).Rect(5, 36, 1, 41, PaleWood.Light).Rect(64, 36, 3, 41, PaleWood.Dark);
        });
        Roof(c, roof, (1, 42), (15, 12), (57, 12), (71, 42));
        Ridge(c, 14, 10, 44, roof);
        Roof(c, roof, (24, 44), (44, 16), (64, 44));
        Part(c, l => l.Poly(boards.Mid, (29, 42), (44, 22), (59, 42)).Rect(29, 41, 31, 4, boards.Mid).Line(44, 24, 44, 44, boards.Dark).Line(38, 32, 38, 44, boards.Dark).Line(50, 32, 50, 44, boards.Dark));

        // A horseshoe on the gable.
        Part(c, l => l.Stamp(40, 30, With(('1', Iron.Light), ('2', Iron.Mid), ('3', Gold.Light)), "..1111..", ".122221.", "13....31", "12....21", "12....21", "13....31", "11....11"), 0.6f);

        // Half door: the top stands open on the dark stall, the bottom is shut.
        Part(c, l => l.Rect(31, 46, 26, 31, PaleWood.Mid).Rect(31, 46, 26, 1, PaleWood.Light));
        Part(c, l =>
        {
            l.Rect(34, 49, 20, 14, "2c1a28").Rect(34, 49, 20, 2, "1c1020");
            l.Ball(39, 61, 4, 2.5f, new Ramp("b4802c", "e4bc48", "fce484")).Ball(49, 62, 3.5f, 2, new Ramp("b4802c", "e4bc48", "fce484"));
        });
        Part(c, l =>
        {
            l.Rect(34, 63, 20, 14, boards.Mid).Rect(34, 63, 20, 1, boards.Light);
            l.Line(34, 65, 53, 75, PaleWood.Mid).Line(34, 75, 53, 65, PaleWood.Mid).Rect(34, 76, 20, 1, boards.Dark);
            l.Rect(34, 66, 3, 1, Iron.Dark).Rect(34, 73, 3, 1, Iron.Dark).Rect(49, 64, 3, 1, Iron.Light);
        });
        Part(c, l => l.Rect(32, 62, 24, 2, PaleWood.Light).Rect(32, 63, 24, 1, PaleWood.Mid), 0.6f);

        // The open upper leaf, swung back against the wall.
        Part(c, l => l.Box(57, 48, 8, 15, boards).Line(58, 49, 63, 61, PaleWood.Mid).Rect(57, 51, 2, 1, Iron.Dark).Rect(57, 59, 2, 1, Iron.Dark));
        Part(c, l => l.Box(13, 49, 9, 11, new Ramp("b8a890", "f0e8d4", "ffffff")).Rect(15, 51, 5, 7, "4c3040").Rect(17, 51, 1, 7, "f0e8d4").Rect(15, 54, 5, 1, "f0e8d4"));
        Part(c, l => l.Rect(4, 76, 64, 4, Stone.Mid).Rect(4, 76, 64, 1, Stone.Light));
        HayBale(c, 55, 70, 14, 8);
        Part(c, l => l.Rect(8, 68, 11, 10, Wood.Mid).Rect(8, 68, 11, 1, "5ca4d8").Rect(8, 70, 11, 1, Iron.Mid).Rect(8, 75, 11, 1, Iron.Mid).Rect(9, 69, 1, 9, Wood.Light));
        return Grounded(c);
    }

    // One 32x32 horse. View: 0 front, 1 side (facing left), 2 back. Frame: 0 stands, 1 steps.
    private static Canvas Horse(int view, int frame)
    {
        Canvas c = New(32, 32);
        Ramp coat = new("5c2c24", "8c4c2c", "b46c3c");
        Ramp far = new("44201c", "6c3824", "844828");
        Ramp mane = new("24121c", "3c2020", "5c3428");
        Ramp saddle = new("5c241c", "94402c", "c46840");
        Ramp blanket = new("2c4a8a", "3e7ac2", "78b8ea");
        Rgba hoof = "2c1c20";
        void Leg(int x, int top, int lean, int lift, Ramp r) => Part(c, l => l.Line(x, top, x + lean, 29 - lift, r.Mid).Line(x + 1, top, x + 1 + lean, 29 - lift, r.Dark).Rect(x + lean, 29 - lift, 2, 2, hoof), 0.6f);

        if (view == 1)
        {
            Leg(13, 21, frame == 0 ? 0 : 2, 0, far);
            Leg(25, 21, frame == 0 ? 0 : -2, frame, far);
            Part(c, l => l.Poly(mane.Mid, (26, 15), (29, 16), (31, 21), (30, 27), (28, 25), (28, 20), (25, 18)).Line(28, 17, 30, 24, mane.Light));
            Leg(10, 21, frame == 0 ? 0 : -2, frame, coat);
            Leg(22, 21, frame == 0 ? 0 : 2, 0, coat);
            Part(c, l =>
            {
                l.Ball(13, 19.5f, 5.5f, 5.5f, coat).Ball(23, 19.5f, 5.5f, 5.5f, coat).Rect(13, 15, 11, 9, coat.Mid).Rect(13, 22, 11, 2, coat.Dark);
                l.Poly(coat.Mid, (9, 19), (7, 8), (12, 7), (18, 16)).Line(9, 11, 11, 18, coat.Light);
            });
            Part(c, l => l.Poly(mane.Mid, (9, 5), (12, 6), (15, 10), (18, 15), (15, 16), (13, 12), (10, 8)).Line(10, 6, 16, 14, mane.Light), 0.55f);
            Part(c, l => l.Poly(coat.Mid, (5, 6), (10, 5), (12, 9), (8, 12), (4, 15), (1, 14), (1, 11)).Line(5, 7, 2, 11, coat.Light).Rect(1, 12, 3, 3, "c89c74").Px(1, 12, "e0bc94"));
            Part(c, l => l.Poly(coat.Mid, (8, 6), (9, 2), (11, 6)).Px(9, 4, "c88078"), 0.6f);
            c.Px(6, 8, "100810").Px(6, 9, "100810").Px(2, 13, "4c2428").Line(8, 5, 9, 7, mane.Mid).Line(4, 8, 3, 10, "f4ecd8");
            Part(c, l => l.Poly(blanket.Mid, (14, 14), (23, 14), (23, 20), (14, 20)).Rect(14, 19, 10, 1, "f0c638").Rect(14, 14, 10, 1, blanket.Light), 0.55f);
            Part(c, l => l.Poly(saddle.Mid, (14, 12), (16, 12), (17, 14), (21, 14), (22, 12), (24, 13), (23, 17), (15, 17)).Line(15, 13, 16, 15, saddle.Light).Rect(15, 16, 9, 1, saddle.Dark), 0.6f);
            c.Line(18, 17, 18, 21, saddle.Dark).Rect(17, 22, 3, 1, Gold.Mid).Px(17, 21, Gold.Mid).Px(19, 21, Gold.Mid);
            c.Line(3, 11, 7, 10, saddle.Dark).Line(4, 12, 15, 14, saddle.Dark);
        }
        else if (view == 0)
        {
            Leg(9, 20, 0, frame, far);
            Leg(21, 20, 0, 1 - frame, far);
            Part(c, l => l.Ball(16, 17, 7.5f, 6, coat));
            Part(c, l => l.Poly(blanket.Mid, (9, 13), (23, 13), (24, 20), (8, 20)).Rect(8, 19, 16, 1, "f0c638").Rect(9, 13, 14, 1, blanket.Light), 0.6f);
            Part(c, l => l.Rect(9, 12, 14, 3, saddle.Mid).Rect(9, 12, 14, 1, saddle.Light));
            Leg(11, 23, 0, frame * 2, coat);
            Leg(19, 23, 0, 0, coat);
            Part(c, l => l.Ball(16, 21.5f, 6.5f, 4.5f, coat));
            int bob = frame;
            Part(c, l => l.Poly(coat.Mid, (12, 13 + bob), (13, 9 + bob), (15, 12 + bob)).Poly(coat.Mid, (20, 13 + bob), (19, 9 + bob), (17, 12 + bob)).Px(13, 11 + bob, "c88078").Px(18, 11 + bob, "c88078"), 0.6f);
            Part(c, l =>
            {
                l.Poly(coat.Mid, (12, 12 + bob), (20, 12 + bob), (20, 19 + bob), (19, 25 + bob), (13, 25 + bob), (12, 19 + bob));
                l.Line(12, 13 + bob, 12, 18 + bob, coat.Light).Line(19, 19 + bob, 18, 24 + bob, coat.Dark);
                l.Rect(15, 14 + bob, 2, 9, "f4ecd8");
                l.Ellipse(16, 25 + bob, 3.5f, 2.5f, "c89c74").Rect(14, 23 + bob, 4, 1, "e0bc94");
            });
            c.Rect(13, 17 + bob, 1, 2, "100810").Rect(18, 17 + bob, 1, 2, "100810").Px(14, 25 + bob, "4c2428").Px(17, 25 + bob, "4c2428");
            c.Rect(14, 12 + bob, 4, 2, mane.Mid).Px(15, 14 + bob, mane.Mid).Px(14, 12 + bob, mane.Light);
            c.Rect(13, 21 + bob, 6, 1, saddle.Dark).Px(12, 20 + bob, saddle.Dark).Px(19, 20 + bob, saddle.Dark);
        }
        else
        {
            int bob = frame;
            Leg(12, 17, 0, 1 - frame, far);
            Leg(18, 17, 0, frame, far);
            Part(c, l => l.Poly(coat.Mid, (13, 7 + bob), (19, 7 + bob), (21, 17), (11, 17)).Line(13, 9 + bob, 12, 16, coat.Light));
            Part(c, l => l.Poly(coat.Mid, (12, 6 + bob), (12, 2 + bob), (15, 5 + bob)).Poly(coat.Mid, (20, 6 + bob), (20, 2 + bob), (17, 5 + bob)).Ball(16, 7.5f + bob, 4.5f, 3.8f, coat), 0.6f);
            Part(c, l => l.Rect(15, 4 + bob, 3, 11, mane.Mid).Rect(15, 4 + bob, 1, 11, mane.Light), 0.55f);
            Leg(9, 22, 0, frame * 2, coat);
            Leg(21, 22, 0, 0, coat);
            Part(c, l => l.Ball(12.5f, 20.5f, 5.5f, 6, coat).Ball(19.5f, 20.5f, 5.5f, 6, coat).Rect(13, 16, 6, 10, coat.Mid));
            Part(c, l => l.Poly(blanket.Mid, (9, 14), (23, 14), (24, 19), (8, 19)).Rect(8, 18, 16, 1, "f0c638").Rect(9, 14, 14, 1, blanket.Light), 0.6f);
            Part(c, l => l.Ellipse(16, 14.5f, 6.5f, 3, saddle.Mid).Rect(11, 12, 10, 1, saddle.Light).Rect(11, 16, 10, 1, saddle.Dark));
            Part(c, l => l.Poly(mane.Mid, (14, 18), (18, 18), (19, 24), (17 + frame, 29), (14 + frame, 28), (13, 23)).Line(15, 19, 15 + frame, 27, mane.Light), 0.6f);
        }

        return c;
    }

    private static Canvas HorseSheet()
    {
        Canvas sheet = New(64, 128);
        for (int frame = 0; frame < 2; frame++)
        {
            Canvas side = Horse(1, frame);
            sheet.Blit(Horse(0, frame), frame * 32, 0);
            sheet.Blit(side, frame * 32, 32);
            sheet.Blit(side.Flip(), frame * 32, 64);
            sheet.Blit(Horse(2, frame), frame * 32, 96);
        }

        return sheet;
    }

    private static void Ember(Canvas c, int f)
    {
        Ramp lava = new("b8341c", "ec6c20", "fcb830");
        Ramp crust = new("2c1c28", "4c2c30", "7c4438");
        float rx = f == 0 ? 6 : 7;
        float ry = f == 0 ? 5.5f : 4.5f;
        float cy = 15 - ry;
        c.Ball(8, cy, rx, ry, lava).Rect((int)(8 - rx), (int)cy, (int)(rx * 2), (int)ry - 1, lava.Mid).Rect((int)(8 - rx) + 1, 13, (int)(rx * 2) - 2, 2, lava.Dark);
        int top = (int)(cy - ry);
        c.Rect(5, top, 6, 2, crust.Mid).Rect(6, top, 3, 1, crust.Light).Px(4, top + 2, crust.Mid).Px(11, top + 2, crust.Mid).Rect(2 + f, 12, 3, 2, crust.Mid).Px(2 + f, 12, crust.Light).Rect(11 - f, 13, 3, 2, crust.Dark);
        int eye = (int)cy;
        c.Rect(5, eye, 2, 2, "fffbd0").Rect(10, eye, 2, 2, "fffbd0").Px(6, eye + 1, "3a1420").Px(10, eye + 1, "3a1420");
        c.Px(8, 13, "fde060").Px(7, 12, "fde060").Px(9, top + 3, "fde060");
        c.Outline();
        c.Px(8 + f, top - 1, "f89a30").Px(8 + f, top - 2, "fde060").Px(7 + f, top - 1, "fde060").Px(9 - f, top - 3, "e2542c").Px(2, 5 + f, "f89a30").Px(14, 7 - f, "fde060");
    }

    private static void Shade(Canvas c, int f)
    {
        Ramp cloak = new("1c1030", "342050", "584080");
        int bob = f;
        c.Ellipse(8, 22, 5, 1.5f, Rgba.Hex("342050", 110));
        c.Poly(cloak.Mid, (4, 8 + bob), (12, 8 + bob), (14, 19 + bob), (12 - f, 17 + bob), (11, 21 + bob), (9, 18 + bob), (7 + f, 22), (6, 18 + bob), (4, 21), (4 - f, 17 + bob), (2, 19 + bob));
        c.Line(5, 10 + bob, 3, 17 + bob, cloak.Light).Line(11, 11 + bob, 12, 17 + bob, cloak.Dark).Line(8, 13 + bob, 7, 18 + bob, cloak.Dark);
        c.Ball(8, 6 + bob, 5, 5.5f, cloak).Poly(cloak.Mid, (6, 2 + bob), (9, bob), (11, 3 + bob));
        c.Ellipse(8, 7 + bob, 3.5f, 3.5f, "0c0614");
        c.Line(4, 11 + bob, 1, 13 + bob + f, cloak.Mid).Line(12, 11 + bob, 14, 13 + bob - f, cloak.Mid);
        c.Outline();
        c.Rect(5, 6 + bob, 2, 2, "70f0ff").Rect(9, 6 + bob, 2, 2, "70f0ff").Px(5, 6 + bob, "ffffff").Px(9, 6 + bob, "ffffff");
        c.Px(1, 14 + bob + f, "b4a0e0").Px(14, 14 + bob - f, "b4a0e0").Px(0, 13 + bob + f, "b4a0e0").Px(15, 13 + bob - f, "b4a0e0");
        c.Px(2 + (f * 11), 3, "8c64c8").Px(13 - (f * 10), 15, "8c64c8");
    }

    private static void Wyrm(Canvas c, int f)
    {
        Ramp scale = new("2c3c78", "3c70b0", "70b8dc");
        Ramp belly = new("8c78bc", "c4b0e4", "ece4fc");
        Ramp crystal = new("7c48b4", "d070e8", "fcd0ff");
        int bob = f;
        int sway = f;
        void Spike(Canvas l, int x, int y, int tipX, int tipY) => l.Poly(crystal.Mid, (x - 2, y), (tipX, tipY), (x + 2, y)).Line(x - 1, y, tipX, tipY, crystal.Light);

        // Tail tip and the lower coil.
        Part(c, l =>
        {
            Spike(l, 4, 22, 1, 17 - sway);
            l.Poly(scale.Mid, (6, 28), (2, 24), (2, 19 - sway), (5, 22), (9, 24));
        });
        Part(c, l =>
        {
            Spike(l, 8, 23, 7, 18);
            Spike(l, 25, 23, 28, 17);
            l.Ball(16, 25.5f, 12, 5.5f, scale);
            for (int x = 8; x < 27; x += 4)
            {
                l.Line(x, 28, x + 1, 29, belly.Mid).Px(x + 2, 29, belly.Mid);
                l.Px(x, 23, scale.Light).Px(x + 1, 24, scale.Dark);
            }
        });

        // Raised neck, bent into an S.
        Part(c, l =>
        {
            Spike(l, 9, 18, 5, 14);
            Spike(l, 10, 13 + bob, 6, 8 + bob);
            l.Ball(15, 21, 6.5f, 4.5f, scale).Ball(12.5f, 16.5f, 4.5f, 4.5f, scale).Ball(13.5f, 12.5f + bob, 4.5f, 4.5f, scale).Ball(16.5f, 9.5f + bob, 4.5f, 4.5f, scale);
            foreach ((int x, int y) in new[] { (16, 13), (15, 16), (17, 19), (19, 22) })
            {
                l.Rect(x, y + bob, 3, 2, belly.Mid).Rect(x, y + bob, 3, 1, belly.Light);
            }
        });

        // Head with crystal horns, jaws open.
        Part(c, l =>
        {
            Spike(l, 15, 6 + bob, 9, 1 + bob);
            Spike(l, 19, 4 + bob, 17, bob);
            l.Ball(20, 8 + bob, 6, 5, scale);
            l.Poly(scale.Mid, (22, 5 + bob), (30, 8 + bob), (30, 11 + bob), (22, 11 + bob)).Line(23, 6 + bob, 29, 8 + bob, scale.Light);
            l.Poly(belly.Mid, (21, 13 + bob), (29, 14 + bob + f), (23, 15 + bob + f), (20, 14 + bob));
        });
        c.Rect(23, 12 + bob, 6, 1 + f, "5c1c48").Px(24, 12 + bob, "ffffff").Px(28, 12 + bob, "ffffff").Px(26, 12 + bob + f, "ffffff");
        c.Rect(21, 7 + bob, 3, 2, "fce050").Px(22, 7 + bob, "fffbd0").Px(23, 8 + bob, "3a1420").Line(20, 5 + bob, 24, 6 + bob, "1c2450").Px(29, 9 + bob, "1c2450");
        c.Px(3 + (f * 3), 8, "ffffff").Px(28 - f, 19 + (f * 2), "fcd0ff").Px(5, 29 - (f * 2), "d0fcff");
    }

    private static Canvas DeepFloor(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "453c48");
        Patches(c, rng, "453c48", 0.07f, 3);
        Speckle(c, rng, "3e3542", 36);
        Speckle(c, rng, "4e444f", 22);
        Chips(c, rng, "5c505c", "524752", "2f2634", 4);
        for (int vein = 0; vein < 2; vein++)
        {
            int x = rng.Next(16);
            int y = rng.Next(16);
            for (int i = 0; i < 5; i++)
            {
                c.Wrap(x, y, i == 2 ? "7c343c" : "612f3a");
                x++;
                y += rng.Next(3) - 1;
            }
        }

        return c;
    }

    private static Canvas DeepWall()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "30243a");
        RockMass(c, Seeded("deep_wall"), "665578", "50406a", "3e3050", "211829");

        foreach ((int x, int y) in new[] { (7, 5), (8, 6), (8, 7), (9, 7) })
        {
            c.Wrap(x, y, "74303a");
        }

        c.Wrap(8, 6, "9c4440");
        return c;
    }

    // A smoked fish is the fresh one browned, scored and run through with a stick.
    private static void SmokedFish(string fish)
    {
        Canvas fresh = Sprites.First(s => s.Name == $"item_{fish}").Image;
        Canvas c = New(16, 16);
        Part(c, l => l.Line(1, 14, 14, 1, PaleWood.Light).Line(2, 14, 14, 2, Wood.Mid));
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                Rgba from = fresh.Get(x, y);
                if (from.A == 0)
                {
                    continue;
                }

                float light = ((from.R * 0.3f) + (from.G * 0.59f) + (from.B * 0.11f)) / 255f;
                Rgba smoked = light < 0.5f ? Rgba.Hex("2c1410").Mix("94501f", light * 2) : Rgba.Hex("94501f").Mix("ecb45c", (light - 0.5f) * 2);
                smoked = smoked.Mix(from, 0.16f);
                if (light > 0.4f && (x + (y / 2)) % 4 == 0)
                {
                    smoked = smoked.Mix("3c1810", 0.45f);
                }

                c.Px(x, y, smoked);
            }
        }

        Add($"item_smoked_{fish}", c);
    }

    private static void Rings()
    {
        foreach ((string gem, string color) in new[] { ("ruby", "dc1c48"), ("topaz", "f0a020"), ("amethyst", "9c58c8"), ("emerald", "20a868"), ("diamond", "a4dcf4") })
        {
            Gem($"{gem}_ring", color,
                "......44......",
                ".....4412.....",
                "....441223....",
                ".....12235....",
                "...YYy35uyy...",
                "..YYy.55.uyu..",
                "..Yy......yu..",
                "..Yy......uu..",
                "..yy......uu..",
                "..yyu....uuu..",
                "...uyyyyyuu...",
                "....uuuuuu....",
                "..............",
                "..............");
        }
    }

    private static void ShoreGoods()
    {
        Item("crayfish",
            "..r.......r...",
            ".rRr.....rRr..",
            ".rr.......rr..",
            "..rr.kr.krr...",
            "...rrRRRrr....",
            "..p.rRRRr.p...",
            "...pprRrpp....",
            "..p.rrrrr.p...",
            "...pqrRrqp....",
            "..p..rrr..p...",
            ".....qrq......",
            "....rrrrr.....",
            "...rq.q.qr....",
            "..............");
        Item("mussel", With(('1', "9cb4e0"), ('2', "485488"), ('3', "28284c"), ('4', "f09c50")),
            "..............",
            ".......333....",
            ".....3322223..",
            "....32122223..",
            "...321222233..",
            "..3212222233..",
            "..3122222333..",
            ".31222233.....",
            ".3222333.333..",
            ".333333.32223.",
            "..33...3212223",
            "......32122233",
            ".....32222333.",
            ".....333333...");
        Item("oyster", With(('1', "d8d4c8"), ('2', "a8a49c"), ('3', "706c70"), ('4', "f4e4e0"), ('5', "d0aca8"), ('6', "ffffff"), ('7', "a8d0e8"), ('k', "4c3c48")),
            "....333333....",
            "..3321122133..",
            ".321221122123.",
            ".322122221223.",
            "..3344444433..",
            "...kkkkkkkk...",
            "..kkkk66kkkk..",
            ".3444566754443.",
            ".3444566754443",
            ".3544457744453",
            "..35554455553.",
            "..32222222223.",
            "...332122133..",
            ".....33333....");
        Item("lobster",
            ".rr........rr.",
            "rRRr......rRRr",
            "rr.r......r.rr",
            "rRRr..kk..rRRr",
            ".rr.k....k.rr.",
            "..rr.rRRr.rr..",
            "...rrRRrrrr...",
            "..q..rRrr..q..",
            "...qqrRrrqq...",
            "..q..qqqq..q..",
            ".....rRrr.....",
            ".....qqqq.....",
            "....rRrrrr....",
            "....r.r.rq....");
        Item("snail", With(('1', "f0c890"), ('2', "c8884c"), ('3', "8c502c"), ('4', "d8c8a0"), ('5', "a8946c")),
            "..............",
            "..............",
            "......33333...",
            ".....3221123..",
            "....32233312..",
            "....32312231..",
            ".k.k32321323..",
            ".4.4.3233123..",
            ".444.3211123..",
            ".4k44.32223...",
            ".4444443334...",
            "..44444444444.",
            "...5555555555.",
            "..............");
        Item("maple_syrup",
            "......LL......",
            "......Wv......",
            ".....cEec.....",
            ".....eOOe.....",
            "....eOOOOc....",
            "...eOYOOOoc...",
            "...eAAArAAc...",
            "...eArrrrAc...",
            "...eAArrAAc...",
            "...eAAArAAc...",
            "...eOooooppc..",
            "...eoooooppc..",
            "....cccccc....",
            "..............");
    }

    private static void FrontierDishes()
    {
        Item("lobster_dinner",
            "..............",
            "..rr......rr..",
            ".rRRr....rRRr.",
            "..rRr....rRr..",
            "...rr.kk.rr...",
            "....rrRRrr....",
            "..EqqrRrrqqEY.",
            ".EE..rRrr.EYYy",
            ".eEqqrRrrqqEy.",
            ".eEEGrRrrGEEc.",
            "..cEGGqqEEEc..",
            "...ccrrrrcc...",
            ".....cccc.....",
            "..............");
        Item("mussel_soup", With(('1', "f4d884"), ('2', "485488"), ('3', "28284c"), ('4', "8c9cd0")),
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...42..g.42...",
            ".EE2231142231.",
            ".e1332g11332e.",
            ".GE111111111f.",
            ".GGggggggggff.",
            "..GGggggggff..",
            "..gGggggggff..",
            "...ggggggff...",
            "....ffffff....",
            "..............");
        Item("oyster_stew", With(('1', "f8ecc8"), ('2', "a8a49c"), ('3', "706c70")),
            "....c...c.....",
            "...c...c......",
            "....c...c.....",
            "..............",
            "...22....22...",
            ".11211r11211..",
            ".1e222111222e.",
            ".d1333111333d.",
            ".bBBBBBBBBbbd.",
            "..BEbbbbbbbd..",
            "..bBbbbbbbdd..",
            "...bbbbbbdd...",
            "....dddddd....",
            "..............");
        Item("maple_candy", With(('1', "fcd068"), ('2', "e08c28"), ('3', "a85420")),
            "......1.......",
            ".....112......",
            "..1..122..2...",
            "..11.122.22...",
            "...1112222....",
            "11.1132322.22.",
            ".111223222222.",
            "..1122322223..",
            "...22232233...",
            "..2223332333..",
            ".....2333.....",
            "......3.......",
            "......33......",
            "..............");
        Item("ember_shard", With(('1', "fde060"), ('2', "f07820"), ('3', "a82c24")),
            "..........1...",
            "......1.......",
            ".....1E2......",
            ".....1123.....",
            "....1E123..1..",
            "....11223.123.",
            ".1..11223.123.",
            "123.11223.223.",
            "1223.1223.23..",
            ".123.12231233.",
            "..122322333...",
            "...33333333...",
            "..............",
            "..............");
        Item("wyrm_scale", With(('1', "c4f4f8"), ('2', "48a8c8"), ('3', "3c4c94"), ('4', "d070e8")),
            "..........33..",
            "........33123.",
            "......3311223.",
            "....331122223.",
            "...3112222123.",
            "..31122221223.",
            "..31222212423.",
            ".31222124423..",
            ".3222144443...",
            ".322144443....",
            ".34444443.....",
            "..344433......",
            "...333........",
            "..............");
    }

    private static void FrontierIcons()
    {
        foreach ((string name, Canvas world) in new[] { ("flower_bed", FlowerBed()), ("hay_bale", HayBaleSprite()), ("crab_pot", CrabPot()), ("bomb", Bomb(0)) })
        {
            Add($"item_{name}", world);
        }

        Drawn("seed_maker", c =>
        {
            c.Rect(3, 9, 10, 6, "489850").Rect(3, 9, 10, 1, "80c468").Rect(11, 10, 2, 5, "2c6440");
            c.Ellipse(8, 12, 2, 2, "f4ecd8").Px(7, 11, "bc8a28").Px(8, 12, "70422a");
            c.Poly(Iron.Mid, (2, 3), (14, 3), (10, 9), (6, 9)).Rect(2, 2, 12, 2, Gold.Mid).Rect(2, 2, 12, 1, Gold.Light);
            c.Px(5, 1, "e8bc7c").Px(8, 1, "f0c638").Px(10, 1, "c89458");
        });
        Drawn("kiln", c =>
        {
            c.Rect(10, 1, 3, 6, "bc6448").Rect(10, 1, 3, 1, Stone.Light);
            c.Ball(8, 9, 6, 6, new Ramp("8c3c34", "bc6448", "e09068")).Rect(2, 9, 12, 5, "bc6448").Rect(11, 9, 3, 5, "8c3c34");
            c.Ellipse(8, 10, 3, 2.5f, "2c1420").Rect(5, 10, 6, 4, "2c1420").Rect(5, 12, 6, 2, "e2542c").Rect(6, 11, 4, 2, "f89a30").Px(7, 11, "fde060");
            c.Rect(1, 14, 14, 1, Stone.Mid);
        });
        Drawn("fish_smoker", c =>
        {
            c.Rect(10, 1, 2, 4, Iron.Mid).Box(3, 5, 10, 10, new Ramp("4c2c28", "744834", "9c6c44"));
            c.Poly(Wood.Mid, (1, 6), (4, 3), (12, 3), (15, 6)).Rect(4, 3, 8, 1, Wood.Light);
            c.Rect(5, 7, 6, 5, "2c1c24").Rect(6, 8, 1, 3, "e8a040").Rect(9, 8, 1, 3, "e8a040").Rect(5, 7, 6, 1, Iron.Light);
            c.Rect(6, 13, 4, 1, "e2542c");
        });
        Drawn("tapper", c =>
        {
            c.Rect(2, 1, 3, 14, Wood.Mid).Rect(2, 1, 1, 14, Wood.Light).Rect(5, 4, 5, 1, Iron.Light).Rect(9, 5, 1, 2, Iron.Mid);
            c.Line(6, 9, 9, 6, Iron.Mid).Line(13, 9, 10, 6, Iron.Mid);
            c.Poly(PaleWood.Mid, (6, 8), (14, 8), (13, 15), (7, 15)).Rect(6, 8, 8, 1, "e8a030").Rect(6, 10, 8, 1, Iron.Mid).Rect(7, 13, 6, 1, Iron.Mid);
        });
        Drawn("gnome", c =>
        {
            c.Poly("3e7ac2", (5, 10), (11, 10), (12, 14), (4, 14)).Rect(5, 14, 2, 1, "5c3428").Rect(9, 14, 2, 1, "5c3428");
            c.Rect(5, 6, 6, 3, "f0b890").Poly("f2ecdc", (4, 8), (12, 8), (10, 12), (8, 13), (6, 12));
            c.Poly("cc463c", (4, 7), (9, 0), (12, 7)).Line(6, 5, 8, 2, "ee7a60").Px(6, 7, "2b1a2c").Px(9, 7, "2b1a2c").Rect(7, 8, 2, 1, "e8869c");
        });
        Drawn("lamp_post", c =>
        {
            c.Rect(7, 8, 2, 6, Iron.Mid).Rect(5, 14, 6, 1, Stone.Light);
            c.Rect(5, 3, 6, 5, "fcd050").Rect(7, 4, 2, 3, "fffbd0").Rect(5, 3, 1, 5, Iron.Dark).Rect(10, 3, 1, 5, Iron.Dark);
            c.Poly(Iron.Mid, (3, 3), (6, 1), (10, 1), (13, 3)).Rect(4, 2, 8, 1, Iron.Light).Rect(4, 8, 8, 1, Iron.Mid);
        });
        Drawn("bird_bath", c =>
        {
            c.Rect(6, 9, 4, 4, Stone.Mid).Rect(6, 9, 1, 4, Stone.Light).Box(4, 13, 8, 2, Stone);
            c.Poly(Stone.Mid, (2, 7), (14, 7), (10, 10), (6, 10)).Ellipse(8, 7, 6.5f, 2.2f, Stone.Light).Ellipse(8, 7, 5, 1.4f, "5ca4d8");
            c.Ball(9, 4, 2.4f, 2, new Ramp("2c4a8a", "3e7ac2", "78b8ea")).Ball(10.5f, 2.5f, 1.6f, 1.6f, new Ramp("2c4a8a", "3e7ac2", "78b8ea")).Px(12, 3, "f0a030").Px(11, 2, "100c18").Px(6, 3, "3e7ac2");
        });
        Drawn("signpost", c =>
        {
            c.Rect(7, 2, 2, 13, Wood.Mid);
            c.Poly(PaleWood.Mid, (2, 2), (12, 2), (15, 5), (12, 8), (2, 8)).Rect(2, 2, 10, 1, PaleWood.Light).Line(4, 4, 9, 4, "5c3a2c").Line(4, 6, 11, 6, "5c3a2c");
            c.Poly(PaleWood.Mid, (13, 9), (5, 9), (2, 11), (5, 13), (13, 13)).Line(6, 11, 11, 11, "5c3a2c");
        });
    }

    private static void Frontier()
    {
        Add("seed_maker", SeedMaker());
        Add("kiln", Kiln());
        Add("fish_smoker", FishSmoker());
        Add("tapper", Tapper());
        Add("crab_pot", CrabPot());
        Add("bomb", Frames(16, 16, (c, f) => c.Blit(Bomb(f), 0, 0)));
        Add("fx_blast", Blast());
        FrontierIcons();
        Rings();
        ShoreGoods();
        foreach (string fish in new[] { "sunfish", "carp", "trout", "salmon", "catfish", "bass", "eel", "icefish", "cave_fish", "legend_fish", "pike", "perch", "glowfish", "sardine", "mackerel", "tuna", "pufferfish", "octopus", "snapper" })
        {
            SmokedFish(fish);
        }

        FrontierDishes();
        Add("flower_bed", FlowerBed());
        Add("hay_bale", HayBaleSprite());
        Add("gnome", Gnome());
        Add("lamp_post", LampPost());
        Add("bird_bath", BirdBath());
        Add("signpost", Signpost());
        Add("greenhouse", Greenhouse());
        Add("stable", Stable());
        Add("horse", HorseSheet());
        Add("enemy_ember", Frames(16, 16, Ember));
        Add("enemy_shade", Frames(16, 24, Shade));
        Add("enemy_wyrm", Frames(32, 32, Wyrm));
        Add("deep_floor0", DeepFloor("deep_floor0"));
        Add("deep_floor1", DeepFloor("deep_floor1"));
        Add("deep_floor2", DeepFloor("deep_floor2"));
        Add("deep_floor3", DeepFloor("deep_floor3"));
        Add("deep_wall", DeepWall());
        Add("icon_birthday", New(16, 16).Stamp(1, 1, P,
            "......Y.......",
            ".....yOy......",
            "......o.......",
            "......b.......",
            "......B.......",
            "...EEEEEEEE...",
            "..EEEEEEEEEe..",
            "..JEjEEjEEjj..",
            "..jjjjjjjjjj..",
            "..AAAAAAAAaa..",
            "..JJjjjjjjqq..",
            "..AAAAAAAAaz..",
            ".cccccccccccc.",
            "..............").Outline());
        Add("icon_festival", New(16, 16).Stamp(1, 1, P,
            "..y...........",
            ".yYu..........",
            "..wRrr........",
            "..wRRRrrr.....",
            "..wRRYYRrrrr..",
            "..wrrYYrrrrrrr",
            "..wrrrrrrrqq..",
            "..wqqqqqq.....",
            "..wqqq........",
            "..w...........",
            "..w...........",
            "..w...........",
            "..v...........",
            ".vvv..........").Outline());
    }
}


// The highlands: two new villagers, pets, alpine scenery, new crops and goods, and the travelling merchant.
static partial class Art
{
    // Cut stone courses on the mason's walls.
    private static void Masonry(Canvas c, int x, int y, int w, int h, Ramp r)
    {
        for (int row = 0; row * 6 < h; row++)
        {
            int ry = y + (row * 6);
            c.Rect(x, ry + 5, w, 1, r.Dark);
            for (int i = x + 4 + (row % 2 * 5); i < x + w - 1; i += 10)
            {
                c.Rect(i, ry, 1, Math.Min(5, y + h - ry), r.Dark);
                c.Rect(i + 1, ry, 1, Math.Min(5, y + h - ry), r.Light);
            }
        }
    }

    private static void KeeperShoulders(Canvas c)
    {
        Part(c, l => l.Poly("8c5434", (16, 38), (20, 38), (19, 48), (9, 48), (10, 42)).Poly("6c3c2c", (28, 38), (32, 38), (38, 42), (39, 48), (29, 48)).Line(16, 39, 12, 47, "b47448").Rect(31, 44, 5, 1, "4c2c28"), 0.6f);
        Part(c, l => l.Line(13, 40, 31, 48, "d8443c").Line(14, 40, 32, 48, "d8443c").Line(15, 40, 33, 48, "9c2c34"), 0.5f);
        Part(c, l => l.Ellipse(22, 44, 2.6f, 2.6f, "f0c040").Ellipse(22, 44, 1.2f, 1.2f, "8c5c20"), 0.6f);
    }

    private static void MasonShoulders(Canvas c)
    {
        Ramp roll = new("8c6c48", "c8a870", "ecd49c");
        foreach (int x in new[] { 3, 36 })
        {
            Part(c, l => l.Rect(x, 35, 9, 6, roll.Mid).Rect(x, 35, 9, 2, roll.Light).Rect(x, 40, 9, 1, roll.Dark).Rect(x + 4, 35, 2, 6, "6c4030"), 0.6f);
        }

        Part(c, l => l.Poly("6c4030", (10, 39), (15, 39), (17, 48), (12, 48)).Poly("6c4030", (33, 39), (38, 39), (36, 48), (31, 48)).Line(11, 40, 13, 47, "a06c40").Line(34, 40, 32, 47, "a06c40").Rect(15, 44, 18, 2, "5c3428").Rect(22, 43, 4, 4, "d8b860"), 0.6f);
    }

    private static void KeeperPortrait(Canvas c)
    {
        Rgba cloth = "d45c38";
        Rgba lit = "f49058";
        Rgba dark = "9c3830";
        Part(c, l => l.Poly(cloth, (37, 11), (45, 15), (44, 20), (39, 16)).Poly(dark, (37, 13), (42, 21), (38, 23), (35, 15)), 0.6f);
        Part(c, l =>
        {
            l.Poly(cloth, (8, 17), (10, 9), (16, 4), (24, 2), (32, 4), (38, 9), (40, 17), (33, 13), (24, 11), (15, 13));
            l.Line(11, 9, 18, 4, lit).Line(12, 10, 19, 5, lit).Line(9, 16, 15, 12, dark).Line(15, 12, 24, 10, dark).Line(24, 10, 33, 12, dark).Line(33, 12, 39, 16, dark);
            foreach ((int x, int y) in new[] { (17, 8), (24, 5), (31, 8), (26, 9), (35, 11), (13, 11) })
            {
                l.Rect(x, y, 2, 1, "fce4b8");
            }
        }, 0.65f);
        Part(c, l => l.Ball(38.5f, 13, 2.5f, 2.5f, Ramp.Of(cloth)), 0.6f);
        c.Px(17, 27, "b06c50").Px(19, 28, "b06c50").Px(30, 28, "b06c50").Px(32, 27, "b06c50");
    }

    private static void MasonPortrait(Canvas c)
    {
        Ramp beard = new("948c9c", "d4ced2", "f6f2ec");
        c.Line(14, 26, 16, 27, "a86454").Line(34, 26, 32, 27, "a86454").Px(13, 23, "a86454").Px(35, 23, "a86454");
        Part(c, l =>
        {
            l.Poly(beard.Mid, (15, 30), (18, 27), (24, 28), (30, 27), (33, 30), (29, 29), (24, 29), (19, 29));
            l.Poly(beard.Mid, (21, 32), (28, 32), (28, 37), (25, 41), (22, 37));
            foreach ((int x, int y) in new[] { (22, 33), (24, 35), (26, 34), (23, 37), (25, 38) })
            {
                l.Line(x, y, x, y + 2, beard.Dark);
            }

            l.Line(21, 33, 21, 36, beard.Light);
        }, 0.6f);
        Part(c, l => l.Line(14, 18, 20, 17, beard.Mid).Line(15, 16, 19, 16, beard.Light).Line(33, 18, 27, 17, beard.Mid).Line(32, 16, 28, 16, beard.Light), 0.35f);
        Part(c, l =>
        {
            l.Poly("407c7c", (9, 15), (10, 8), (15, 3), (22, 1), (30, 2), (36, 6), (39, 15));
            l.Poly("70b0a4", (12, 9), (16, 4), (22, 3), (18, 6), (14, 12), (11, 13));
            l.Rect(8, 11, 33, 5, "2c5460").Rect(8, 11, 33, 1, "70b0a4");
            for (int x = 10; x < 40; x += 4)
            {
                l.Rect(x, 13, 2, 2, "e8d49c");
            }
        }, 0.65f);
    }

    // A dog house, a food bowl and a paw sign over the door.
    private static void KennelDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int doorTop = frame.DoorTop;
        Part(c, l => l.Box(center - 6, doorTop - 8, 12, 8, PaleWood));
        c.Stamp(center - 3, doorTop - 7, With(('1', "6c3c2c")),
            ".1..1.",
            "11..11",
            "..11..",
            ".1111.",
            ".1..1.");

        int hx = tier == 1 ? -1 : 0;
        Canvas kennel = New(c.W, c.H);
        bottom -= 1;
        Part(kennel, l => l.Rect(4, bottom - 8, 14, 9, PaleWood.Mid).Rect(4, bottom - 8, 2, 9, PaleWood.Light).Rect(15, bottom - 8, 3, 9, PaleWood.Dark));
        Part(kennel, l => l.Poly("b4483c", (2, bottom - 7), (11, bottom - 14), (20, bottom - 7)).Line(3, bottom - 8, 11, bottom - 14, "e0705c").Rect(2, bottom - 8, 19, 2, "8c3438"));
        Part(kennel, l => l.Ellipse(11, bottom - 3, 3.5f, 3.2f, "341c28").Rect(8, bottom - 3, 7, 4, "341c28"));
        if (tier == 3)
        {
            kennel.Ellipse(11, bottom - 2.5f, 2.5f, 2.5f, "c8884c").Rect(8, bottom - 4, 1, 3, "7c4c30").Rect(13, bottom - 4, 1, 3, "7c4c30").Px(10, bottom - 3, "2b1a2c").Px(12, bottom - 3, "2b1a2c").Rect(10, bottom - 1, 2, 1, "2b1a2c");
        }

        c.Blit(kennel, hx, 0);
        Part(c, l => l.Poly("4888c0", (w - 18, bottom - 2), (w - 10, bottom - 2), (w - 8, bottom + 1), (w - 20, bottom + 1)).Rect(w - 17, bottom - 3, 7, 1, "a8743c"));
        if (tier > 1)
        {
            Part(c, l =>
            {
                for (int x = w - 18; x < w - 2; x += 5)
                {
                    l.Rect(x, bottom - 13, 2, 9, PaleWood.Light).Px(x, bottom - 13, PaleWood.Mid);
                }

                l.Rect(w - 18, bottom - 10, 17, 2, PaleWood.Mid);
            });

            // A leash hung from a peg.
            int lx = tier == 2 ? 31 : 38;
            Part(c, l => l.Rect(lx - 1, doorTop + 2, 3, 2, Iron.Mid).Line(lx - 1, doorTop + 4, lx - 3, doorTop + 11, "d8443c").Line(lx + 1, doorTop + 4, lx + 2, doorTop + 11, "d8443c").Line(lx - 3, doorTop + 11, lx + 2, doorTop + 11, "9c2c34").Px(lx, doorTop + 12, Gold.Light));
        }
    }

    // A mountain medallion on the gable, a trail cairn, dressed blocks and a pick.
    private static void MasonDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int gable = frame.Emblem;
        Part(c, l => l.Ellipse(center, gable, 6, 6, Stone.Mid).Ellipse(center, gable, 5, 5, "9cc8e8"));
        c.Stamp(center - 4, gable - 3, With(('1', "ffffff"), ('2', "6c7490"), ('3', "4c5470")),
            "...1....",
            "..113...",
            "..2133..",
            ".222313.",
            ".2223333",
            "22223333");

        Part(c, l => l.Ball(9, bottom - 2.5f, 6, 3.5f, Stone));
        Part(c, l => l.Ball(9, bottom - 7.5f, 4.5f, 3, new Ramp("6a5058", "98807a", "c4ac94")));
        Part(c, l => l.Ball(9.5f, bottom - 12, 3, 2.5f, Stone));
        if (tier > 1)
        {
            Part(c, l => l.Ball(9, bottom - 15.5f, 2, 1.8f, new Ramp("6a5058", "98807a", "c4ac94")));
        }

        Part(c, l => l.Box(w - 19, bottom - 5, 9, 6, Stone));
        Part(c, l => l.Box(w - 10, bottom - 5, 8, 6, Stone));
        Part(c, l => l.Box(w - 15, bottom - 11, 9, 6, Stone));
        Part(c, l => l.Line(w - 22, bottom, w - 16, bottom - 15, Wood.Light).Line(w - 21, bottom, w - 15, bottom - 15, Wood.Mid));
        Part(c, l => l.Poly(Iron.Light, (w - 22, bottom - 13), (w - 18, bottom - 17), (w - 13, bottom - 16), (w - 10, bottom - 12), (w - 14, bottom - 14), (w - 18, bottom - 14)));
        if (tier == 3)
        {
            Lantern(c, center - 15, frame.DoorTop + 3);
            Lantern(c, center + 15, frame.DoorTop + 3);
        }
    }

    private static void HighProduce(Canvas c, string id, bool ripe, Ramp leaf)
    {
        switch (id)
        {
            case "garlic":
                Leaf(c, 7, 12, 4, ripe ? 3 : 5, leaf);
                Leaf(c, 9, 12, 12, ripe ? 3 : 5, leaf);
                c.Line(8, ripe ? 2 : 4, 8, 12, leaf.Mid);
                c.Px(8, ripe ? 1 : 3, leaf.Light);
                if (ripe)
                {
                    Part(c, l => l.Ball(8, 11.5f, 4.2f, 3.4f, new Ramp("b49cac", "ece4d8", "ffffff")).Rect(7, 7, 2, 2, "ece4d8").Line(7, 9, 6, 13, "b878b0").Line(9, 9, 10, 13, "b878b0"), 0.6f);
                    c.Rect(6, 15, 1, 1, "c8a470").Px(8, 15, "c8a470").Px(10, 15, "c8a470");
                }

                break;
            case "carrot":
                foreach ((int x, int y) in new[] { (3, ripe ? 3 : 6), (6, ripe ? 1 : 4), (11, ripe ? 2 : 5), (13, ripe ? 5 : 7) })
                {
                    c.Line(8, 11, x, y, leaf.Mid);
                    c.Px(x, y, leaf.Light).Px(x - 1, y + 1, leaf.Light).Px(x + 1, y + 1, leaf.Mid);
                    int mx = (x + 8) / 2;
                    int my = (y + 11) / 2;
                    c.Px(mx - 1, my, leaf.Light).Px(mx + 1, my - 1, leaf.Mid).Px(mx - 1, my - 1, leaf.Mid);
                }

                if (ripe)
                {
                    Ramp root = new("b4501c", "f4842c", "ffb858");
                    Part(c, l => l.Poly(root.Mid, (3, 10), (8, 10), (6, 16), (5, 16)).Rect(3, 10, 5, 2, root.Mid).Rect(3, 10, 2, 2, root.Light).Line(5, 13, 6, 13, root.Dark), 0.6f);
                    Part(c, l => l.Poly(root.Mid, (9, 11), (13, 11), (12, 16), (11, 16)).Rect(9, 11, 2, 1, root.Light).Line(11, 13, 12, 13, root.Dark), 0.6f);
                }

                break;
            case "onion":
                foreach ((int x, int y) in new[] { (4, ripe ? 4 : 6), (7, ripe ? 1 : 3), (10, ripe ? 2 : 4), (12, ripe ? 6 : 8) })
                {
                    c.Line(8, 12, x, y, leaf.Mid).Line(9, 12, x + 1, y, leaf.Dark).Px(x, y, leaf.Light);
                }

                if (ripe)
                {
                    Part(c, l => l.Ball(8, 12, 4.5f, 3.4f, new Ramp("a85c24", "e09c3c", "fcd478")).Rect(7, 8, 2, 2, "e09c3c").Line(6, 10, 5, 13, "a85c24").Line(10, 10, 11, 13, "a85c24"), 0.6f);
                    c.Px(7, 15, "e8d49c").Px(9, 15, "e8d49c");
                }

                break;
            case "beet":
                foreach ((int x, int y) in new[] { (3, ripe ? 4 : 6), (8, ripe ? 2 : 4), (13, ripe ? 4 : 6) })
                {
                    c.Line(8, 11, x, y + 2, "c83458");
                    c.Ball(x + (x < 8 ? 0.5f : x > 8 ? -0.5f : 0), y + 1, 2.6f, 2.6f, leaf);
                    c.Px(x, y + 1, "c83458").Px(x, y + 2, "c83458");
                }

                if (ripe)
                {
                    Part(c, l => l.Ball(8, 11.8f, 4, 3.4f, new Ramp("541038", "9c1c54", "d04c78")).Rect(8, 15, 1, 1, "9c1c54"), 0.6f);
                }

                break;
        }
    }

    private static Canvas AlpineGrass(string name, bool flowers)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "659a5e");
        Mottle(c, rng, "659a5e", 0.07f, 4);
        Speckle(c, rng, "5f935b", 28);
        Speckle(c, rng, "6da263", 20);
        Scatter(rng, 3, (x, y) =>
        {
            c.Wrap(x, y, "4e8052");
            c.Wrap(x + 1, y, "4e8052");
            c.Wrap(x, y - 1, "86b472");
        });
        (int X, int Y)[] stones = flowers ? [] : [(11, 10)];
        foreach ((int x, int y) in stones)
        {
            c.Wrap(x, y, "9cac98");
            c.Wrap(x + 1, y, "889884");
            c.Wrap(x, y + 1, "4e7050");
            c.Wrap(x + 1, y + 1, "4e7050");
        }

        if (flowers)
        {
            foreach ((int x, int y, Rgba petal) in new[] { (4, 4, Rgba.Hex("e8ecf4")), (11, 11, Rgba.Hex("8c9ce8")) })
            {
                c.Wrap(x - 1, y, petal);
                c.Wrap(x + 1, y, petal);
                c.Wrap(x, y - 1, petal);
                c.Wrap(x, y + 1, petal);
                c.Wrap(x, y, "f0cc50");
                c.Wrap(x, y + 2, "4e8052");
            }
        }

        return c;
    }

    private static Canvas Scree()
    {
        Random rng = Seeded("scree");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "857e7e");
        Mottle(c, rng, "857e7e", 0.07f, 3);
        Speckle(c, rng, "7d767a", 34);
        Speckle(c, rng, "8d8685", 24);
        foreach ((int x, int y, int wide) in new[] { (1, 1, 3), (9, 3, 2), (5, 7, 2), (12, 9, 3), (2, 12, 2), (8, 14, 2) })
        {
            for (int i = 0; i < wide; i++)
            {
                c.Wrap(x + i, y, i == 0 ? "a8a29e" : "9c9694");
                c.Wrap(x + i, y + 1, "918a8e");
                c.Wrap(x + i, y + 2, "6c646c");
            }
        }

        Speckle(c, rng, "a09a98", 7);
        Speckle(c, rng, "6c646c", 7);
        return c;
    }

    // A narrow spire of many drooping boughs, bluer than the lowland pine.
    private static Canvas Fir()
    {
        Random rng = Seeded("tree_fir");
        Canvas c = New(48, 80);
        Trunk(c, 62);
        Ramp needles = new("1c3c4c", "2c5a60", "55928a");
        foreach ((int top, int bottom, int half) in new[] { (53, 72, 17), (45, 64, 16), (37, 56, 14), (29, 48, 13), (20, 39, 11), (11, 30, 9), (0, 20, 7) })
        {
            Tier(c, needles, rng, top, bottom, half, true, false);
        }

        foreach ((int x, int y) in new[] { (16, 50), (29, 58), (15, 64), (28, 42), (22, 32) })
        {
            c.Rect(x, y, 3, 4, "7c4c8c").Px(x, y, "b484c0").Px(x + 1, y, "b484c0").Px(x + 2, y + 3, "4c2c60").Px(x + 1, y + 3, "4c2c60");
        }

        return c;
    }

    // A steaming pool ringed with rocks, with a low flat step at the front.
    private static Canvas HotSpring()
    {
        Canvas c = New(64, 48);
        Ramp rock = new("57506a", "85808e", "b4afb0");
        Ramp tan = new("6a5058", "98807a", "c4ac94");
        Part(c, l => l.Ellipse(32, 28, 30, 18, "6c6070"));
        Part(c, l =>
        {
            l.Ellipse(32, 28, 25, 14, "2c7c90");
            l.Ellipse(32, 30, 23, 11.5f, "48acb4");
            l.Ellipse(30, 30, 16, 7.5f, "6cccc8");
            l.Ellipse(28, 30, 8, 3.5f, "9ce4d8");
            foreach ((int x, int y, int n) in new[] { (14, 28, 5), (40, 25, 6), (36, 35, 5), (20, 36, 4), (46, 31, 3) })
            {
                l.Rect(x, y, n, 1, "c4f4e8");
            }

            foreach ((int x, int y) in new[] { (24, 25), (38, 30), (31, 33), (45, 27), (18, 32) })
            {
                l.Stamp(x - 1, y - 1, With(('1', "e8fffc")), ".1.", "1.1", ".1.");
            }
        }, 0.5f);

        // Back and sides first so nearer rocks overlap them.
        foreach ((float x, float y, float rx, float ry, bool warm) in new[]
        {
            (22f, 11f, 7f, 6f, false), (42f, 11f, 7f, 6f, true), (32f, 9f, 7f, 7f, false), (13f, 15f, 7f, 6f, true), (51f, 15f, 7f, 6.5f, false),
            (7f, 22f, 6.5f, 6f, false), (57f, 22f, 6.5f, 6f, true), (5f, 30f, 5f, 5.5f, true), (59f, 30f, 5f, 5.5f, false), (8f, 38f, 7f, 5.5f, false), (56f, 38f, 7f, 5.5f, true),
        })
        {
            Part(c, l =>
            {
                Ramp r = warm ? tan : rock;
                l.Ball(x, y, rx, ry, r);
                l.Px((int)(x - (rx / 2)), (int)(y - (ry / 2)), r.Light.Mix("ffffff", 0.4f));
                l.Line((int)x, (int)y, (int)x + 2, (int)y + 2, r.Dark);
            });
        }

        c.Ball(13, 11, 4, 1.8f, new Ramp("3c6c30", "5c9434", "98c448")).Ball(52, 11, 3.5f, 1.8f, new Ramp("3c6c30", "5c9434", "98c448"));
        foreach ((float x, float y, float rx) in new[] { (17f, 43f, 6f), (47f, 43f, 6f) })
        {
            Part(c, l => l.Ball(x, y, rx, 4, rock));
        }

        Part(c, l => l.Poly(tan.Mid, (24, 40), (40, 40), (43, 47), (21, 47)).Poly(tan.Light, (24, 40), (40, 40), (41, 42), (23, 42)).Rect(22, 45, 21, 2, tan.Dark).Line(31, 42, 33, 44, tan.Dark));

        foreach ((int x, int y) in new[] { (19, 22), (33, 18), (45, 23) })
        {
            foreach ((int dx, int dy, float r, int alpha) in new[] { (0, 0, 3.4f, 175), (2, -5, 3f, 150), (-1, -10, 2.6f, 115), (1, -15, 2f, 80) })
            {
                c.Ellipse(x + dx, y + dy, r, r * 0.8f, Rgba.Hex("f4fcff", alpha));
            }
        }

        return c;
    }

    // Angular slabs under snow with a snapped fir across them.
    private static Canvas Rockfall()
    {
        Canvas c = New(48, 32);
        Ramp slate = new("3c4260", "64708c", "9ca8bc");
        void Slab(params (int X, int Y)[] points) => Part(c, l =>
        {
            l.Poly(slate.Mid, points);
            int minX = points.Min(p => p.X);
            int maxX = points.Max(p => p.X);
            int minY = points.Min(p => p.Y);
            int maxY = points.Max(p => p.Y);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    if (!l.Solid(x, y))
                    {
                        continue;
                    }

                    float slant = ((x - minX) / (float)(maxX - minX)) + ((y - minY) / (float)(maxY - minY));
                    if (slant < 0.75f)
                    {
                        l.Px(x, y, slate.Light);
                    }
                    else if (slant > 1.3f)
                    {
                        l.Px(x, y, slate.Dark);
                    }
                }
            }

            // Snow lies along every upward edge.
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (l.Solid(x, y))
                    {
                        int deep = 2 + (x % 5 is 0 or 1 ? 1 : 0);
                        for (int k = 0; k < deep; k++)
                        {
                            l.Px(x, y + k, k == deep - 1 ? "bcd0e8" : "f4f9fd");
                        }

                        break;
                    }
                }
            }
        });

        Slab((14, 9), (23, 1), (31, 4), (34, 20), (16, 21));
        Slab((2, 17), (8, 9), (17, 12), (20, 28), (3, 29));
        Slab((29, 14), (39, 7), (46, 17), (45, 29), (31, 28));
        Slab((15, 22), (22, 15), (33, 18), (35, 30), (17, 30));
        Part(c, l =>
        {
            l.Poly(Bark.Mid, (4, 23), (39, 15), (40, 20), (6, 28));
            l.Line(5, 24, 39, 16, Bark.Light).Line(7, 27, 39, 20, Bark.Dark);
            l.Poly("d8a868", (39, 15), (44, 13), (42, 16), (45, 18), (40, 20));
            l.Line(18, 20, 15, 14, Bark.Mid).Line(27, 22, 31, 27, Bark.Dark);
        });
        Part(c, l => l.Poly("2c5a60", (10, 14), (17, 13), (14, 15), (19, 18), (13, 17), (14, 21), (11, 17)).Line(11, 14, 15, 17, "55928a"), 0.6f);
        Part(c, l => l.Poly(slate.Mid, (36, 25), (41, 22), (46, 26), (45, 30), (37, 30)).Poly(slate.Light, (36, 25), (41, 22), (43, 24), (38, 27)), 0.65f);
        Part(c, l => l.Poly(slate.Mid, (2, 26), (7, 23), (12, 26), (11, 30), (3, 30)).Poly("f4f9fd", (2, 26), (7, 23), (12, 26), (8, 26)), 0.65f);
        return c;
    }

    private static void Dog(Canvas c, int f)
    {
        Ramp coat = new("8c5030", "c8823c", "ecb068");
        Rgba cream = "f8e4c0";
        foreach ((int x, int lean, Rgba tone) in new[] { (3, -f, coat.Dark), (9, -f, coat.Dark), (5, f, coat.Mid), (11, f, coat.Mid) })
        {
            c.Line(x, 11, x + lean, 14, tone).Px(x + lean, 14, cream).Px(x + lean + 1, 14, cream);
        }

        Part(c, l => l.Line(3, 9, 1, 5 + f, coat.Mid).Line(2, 9, 1, 6 + f, coat.Mid).Px(1, 4 + f, cream).Px(2, 5 + f, coat.Light), 0.55f);
        Part(c, l => l.Ball(7, 10, 5.5f, 3.2f, coat).Rect(9, 11, 3, 2, cream));
        Part(c, l => l.Ball(11, 6 + f, 3.4f, 3.4f, coat).Rect(12, 7 + f, 3, 2, cream).Rect(12, 6 + f, 2, 1, coat.Light), 0.55f);
        c.Line(9, 9 + f, 11, 10 + f, "d8443c").Px(11, 11 + f, "fcd860");
        Part(c, l => l.Poly("6c3828", (8, 3 + f), (11, 3 + f), (10, 8 + f), (8, 9 + f)), 0.55f);
        c.Px(12, 5 + f, "2b1a2c").Px(15, 7 + f, "2b1a2c").Px(14, 7 + f, "2b1a2c").Px(13, 9 + f, "e86c80");
        c.Outline();
    }

    private static void Cat(Canvas c, int f)
    {
        Ramp coat = new("4c4860", "7c7a8c", "aca8b0");
        Rgba stripe = "46405a";
        Rgba white = "f4f0ec";
        foreach ((int x, int lean, Rgba tone) in new[] { (3, -f, coat.Dark), (9, -f, coat.Dark), (5, f, coat.Mid), (11, f, coat.Mid) })
        {
            c.Line(x, 11, x + lean, 14, tone).Px(x + lean, 14, white);
        }

        Part(c, l => l.Line(3, 10, 1, 8, coat.Mid).Line(1, 8, 1, 3 + f, coat.Mid).Line(2, 8, 2, 4 + f, coat.Mid).Px(2 + f, 2 + f, coat.Mid).Px(1, 3 + f, stripe).Px(1, 6, stripe), 0.55f);
        Part(c, l => l.Ball(7, 10.5f, 5, 2.8f, coat).Line(5, 8, 5, 10, stripe).Line(7, 8, 7, 10, stripe).Rect(9, 11, 3, 2, white));
        Part(c, l => l.Ball(11.5f, 7 + f, 3.4f, 3, coat).Poly(coat.Mid, (8, 6 + f), (9, 1 + f), (12, 5 + f)).Poly(coat.Mid, (12, 5 + f), (15, 1 + f), (15, 6 + f)).Rect(12, 8 + f, 3, 2, white), 0.55f);
        c.Px(9, 3 + f, "e8869c").Px(14, 3 + f, "e8869c").Px(11, 4 + f, stripe).Px(11, 5 + f, stripe);
        c.Px(11, 6 + f, "a4e450").Px(11, 7 + f, "2b1a2c").Px(14, 6 + f, "a4e450").Px(14, 7 + f, "2b1a2c").Px(13, 8 + f, "e8869c");
        c.Outline();
    }

    private static void Ram(Canvas c, int f)
    {
        // Drawn by hand: the curled horn and pale muzzle have to read at a glance.
        Dictionary<char, Rgba> pal = With(('K', "2c1c28"), ('W', "d4c0a8"), ('w', "a48874"), ('v', "705458"),
            ('H', "fce4a0"), ('h', "d4a458"), ('n', "8c5c30"), ('e', "2c1c28"), ('F', "b08c78"), ('f', "7c5c54"), ('M', "f0dcc4"), ('L', "4c3438"));
        c.Stamp(0, 1 + f, pal,
            "................",
            "........KKKK....",
            ".......KHHHhK...",
            "......KHhnnhhK..",
            "...KKKKHnHHnhFK.",
            "..KWWWKHnHnnFeFK",
            ".KWWwwKhHHhFFFFK",
            "KWwwwwwKhhKfFMMK",
            "KwwWwwwwKKffMMKK",
            "KwwvwwwvwKKfMMK.",
            ".KvvvvvvvvKKKK..");
        string[] legs = f == 0
            ? ["..LLK...KLLK....", "..LK.....KLK....", "..KK.....KKK...."]
            : ["...LLK.LLK......", "...KK..KK.......", "................"];
        c.Stamp(0, 12 + f, pal, legs);
    }

    private static void Hawk(Canvas c, int f)
    {
        Ramp feather = new("4c2c28", "845030", "bc8048");
        foreach (int s in new[] { -1, 1 })
        {
            int X(int d) => s < 0 ? 7 - d : 8 + d;
            if (f == 0)
            {
                c.Poly(feather.Mid, (X(1), 7), (X(4), 3), (X(7), 1), (X(7), 4), (X(6), 7), (X(4), 9), (X(1), 10));
                c.Line(X(1), 7, X(6), 2, feather.Light).Px(X(7), 4, feather.Dark).Px(X(6), 6, feather.Dark).Px(X(5), 8, feather.Dark);
            }
            else
            {
                c.Poly(feather.Mid, (X(1), 7), (X(5), 8), (X(7), 10), (X(7), 14), (X(5), 12), (X(3), 12), (X(1), 10));
                c.Line(X(1), 7, X(6), 9, feather.Light).Px(X(7), 14, feather.Dark).Px(X(5), 12, feather.Dark).Px(X(3), 12, feather.Dark);
            }
        }

        c.Poly(feather.Dark, (7, 11), (9, 11), (11, 15), (5, 15));
        c.Ball(8, 9, 3, 3.8f, feather).Ellipse(8, 10.5f, 2, 2.5f, "f0d8ac").Px(7, 10, feather.Mid).Px(8, 12, feather.Mid);
        c.Ball(8, 5, 3, 2.8f, new Ramp("a08868", "e8d8b8", "fff8e8"));
        c.Outline();
        c.Px(6, 5, "2b1a2c").Px(9, 5, "2b1a2c").Px(6, 4, "845030").Px(9, 4, "845030");
        c.Rect(7, 6, 2, 2, "f4b030").Px(8, 7, "c87820").Px(6, 14, "bc8048").Px(9, 14, "bc8048");
    }

    private static void PetIcons()
    {
        Drawn("pet_dog", c =>
        {
            Ramp coat = new("8c5030", "c8823c", "ecb068");
            c.Ball(8, 8, 5.5f, 5.5f, coat);
            Part(c, l => l.Poly("6c3828", (2, 3), (5, 2), (5, 7), (3, 11), (1, 8)), 0.6f);
            Part(c, l => l.Poly("6c3828", (11, 2), (14, 3), (15, 8), (13, 11), (11, 7)), 0.6f);
            c.Ellipse(8, 11, 3.5f, 2.8f, "f8e4c0").Rect(7, 4, 2, 6, "f8e4c0");
            c.Rect(5, 7, 1, 2, "2b1a2c").Rect(10, 7, 1, 2, "2b1a2c").Rect(7, 9, 2, 2, "2b1a2c").Px(7, 12, "e86c80").Px(8, 12, "e86c80").Px(8, 13, "e86c80");
        });
        Drawn("pet_cat", c =>
        {
            Ramp coat = new("4c4860", "7c7a8c", "aca8b0");
            c.Poly(coat.Mid, (2, 1), (7, 5), (2, 9)).Poly(coat.Mid, (14, 1), (9, 5), (14, 9));
            c.Ball(8, 9, 6, 5, coat);
            c.Px(3, 4, "e8869c").Rect(3, 5, 2, 1, "e8869c").Px(12, 4, "e8869c").Rect(11, 5, 2, 1, "e8869c");
            c.Line(8, 4, 8, 6, "46405a").Px(6, 5, "46405a").Px(10, 5, "46405a").Line(2, 10, 3, 10, "46405a").Line(12, 10, 13, 10, "46405a");
            c.Ellipse(8, 11.5f, 3, 2.2f, "f4f0ec");
            c.Rect(4, 8, 2, 2, "a4e450").Rect(10, 8, 2, 2, "a4e450").Rect(5, 8, 1, 2, "2b1a2c").Rect(10, 8, 1, 2, "2b1a2c").Rect(7, 10, 2, 1, "e8869c").Px(7, 12, "5c4858").Px(8, 11, "5c4858").Px(9, 12, "5c4858");
        });
    }

    // Broad leaves spread around the foot of a giant crop.
    private static void GiantLeaves(Canvas c, Ramp leaf)
    {
        foreach ((int bx, int by, int tx, int ty) in new[] { (20, 34, 1, 22), (28, 34, 46, 22), (18, 40, 1, 38), (30, 40, 46, 38), (20, 40, 6, 43), (28, 40, 42, 43) })
        {
            Part(c, l =>
            {
                int mx = (bx + tx) / 2;
                int my = (by + ty) / 2;
                int dx = (ty - by) / 3;
                int dy = (bx - tx) / 4;
                l.Poly(leaf.Mid, (bx, by), (mx - dx, my - dy - 3), (tx, ty), (mx + dx, my + dy + 3));
                l.Line(bx, by, tx, ty, leaf.Light);
                l.Line(mx, my, mx + ((tx - bx) / 5), my - 3, leaf.Light);
                l.Line(mx, my, mx + ((tx - bx) / 5), my + 3, leaf.Dark);
            }, 0.65f);
        }
    }

    private static Canvas GiantCauliflower()
    {
        Canvas c = New(48, 48);
        Ramp leaf = new("346460", "4c8c74", "84bc90");
        Ramp head = new("c0ac90", "f0e6cc", "fffdf0");
        foreach ((int x, int y, int tx, int ty) in new[] { (10, 34, 3, 9), (38, 34, 45, 9), (14, 28, 12, 4), (34, 28, 36, 4) })
        {
            Part(c, l => l.Poly(leaf.Mid, (x - 7, y), (tx - 3, ty + 6), (tx, ty), (tx + 4, ty + 5), (x + 7, y)).Line(x, y, tx, ty + 3, leaf.Light), 0.65f);
        }

        GiantLeaves(c, leaf);
        foreach ((float x, float y, float r) in new[]
        {
            (24f, 13f, 8f), (15f, 18f, 8f), (33f, 18f, 8f), (24f, 21f, 9f), (11f, 27f, 7f), (37f, 27f, 7f), (18f, 28f, 8.5f), (30f, 28f, 8.5f), (24f, 32f, 8f),
        })
        {
            Part(c, l =>
            {
                l.Ball(x, y, r, r - 0.5f, head);
                foreach ((int dx, int dy) in new[] { (-3, -2), (1, -4), (2, 1), (-2, 3), (4, -1) })
                {
                    l.Px((int)x + dx, (int)y + dy, head.Dark).Px((int)x + dx - 1, (int)y + dy - 1, head.Light);
                }
            }, 0.4f);
        }

        foreach ((int x, int tip, int side) in new[] { (9, 27, -1), (39, 27, 1), (18, 35, -1), (30, 35, 1) })
        {
            Part(c, l => l.Poly(leaf.Mid, (x - (side * 4), 44), (x + (side * 4), tip), (x + (side * 7), tip + 10), (x + (side * 6), 44)).Line(x, 43, x + (side * 4), tip + 2, leaf.Light), 0.65f);
        }

        Part(c, l => l.Ball(24, 42.5f, 11, 4.5f, leaf).Line(24, 39, 24, 46, leaf.Light).Line(24, 43, 18, 40, leaf.Light).Line(24, 43, 30, 40, leaf.Light), 0.65f);
        return c;
    }

    private static Canvas GiantMelon()
    {
        Canvas c = New(48, 48);
        Ramp leaf = new("346c2c", "5ca030", "a0cc48");
        Ramp rind = new("508434", "9ccc50", "dcf08c");
        GiantLeaves(c, leaf);
        Part(c, l =>
        {
            l.Ball(24, 27, 20, 18.5f, rind);
            foreach (int bow in new[] { -17, -9, 0, 9, 17 })
            {
                for (int y = 8; y <= 46; y++)
                {
                    float t = (y - 27) / 19f;
                    int x = 24 + (int)MathF.Round(bow * MathF.Sqrt(MathF.Max(0, 1 - (t * t)))) + (y % 4 < 2 ? 1 : 0);
                    for (int i = -1; i <= 1; i++)
                    {
                        if (l.Solid(x + i, y))
                        {
                            l.Px(x + i, y, bow < 0 ? "48883c" : "2c6034");
                        }
                    }
                }
            }

            l.Ellipse(15, 17, 4, 3, Rgba.Hex("f8ffd0", 150)).Rect(13, 15, 3, 2, "fcffe4");
        }, 0.6f);
        Part(c, l => l.Line(24, 10, 25, 4, "7c6430").Line(25, 10, 26, 4, "a08838").Line(26, 4, 31, 2, "7c6430").Line(31, 2, 34, 4, "7c6430").Line(34, 4, 32, 6, "7c6430"), 0.6f);
        Part(c, l => l.Poly(leaf.Mid, (23, 9), (13, 2), (11, 8), (17, 11)).Line(22, 9, 13, 4, leaf.Light), 0.65f);
        Part(c, l => l.Poly(leaf.Mid, (3, 46), (6, 38), (15, 41), (17, 46)).Line(5, 45, 12, 42, leaf.Light), 0.65f);
        Part(c, l => l.Poly(leaf.Mid, (45, 46), (42, 38), (33, 41), (31, 46)).Line(43, 45, 36, 42, leaf.Light), 0.65f);
        return c;
    }

    private static Canvas GiantPumpkin()
    {
        Canvas c = New(48, 48);
        Ramp leaf = new("2c6030", "408c38", "70b848");
        Ramp skin = new("a84c1c", "e47c24", "fcac40");
        GiantLeaves(c, leaf);
        foreach ((float x, float rx, float ry) in new[] { (11f, 9f, 15f), (37f, 9f, 15f), (17f, 10f, 17.5f), (31f, 10f, 17.5f), (24f, 10f, 18.5f) })
        {
            Part(c, l =>
            {
                l.Ball(x, 46 - ry, rx, ry, skin);
                l.Ellipse(x - (rx / 3), 46 - (ry * 1.55f), 1.5f, 3, "ffd070");
            }, 0.45f);
        }

        Part(c, l => l.Poly("6c8c30", (21, 12), (22, 5), (27, 2), (31, 3), (30, 6), (27, 7), (27, 12)).Line(23, 11, 24, 6, "98b848").Rect(28, 3, 3, 2, "c8b468"), 0.65f);
        Part(c, l => l.Poly(leaf.Mid, (21, 11), (10, 5), (6, 12), (13, 15)).Line(20, 11, 10, 9, leaf.Light), 0.65f);
        Part(c, l => l.Line(28, 11, 35, 8, "70b848").Line(35, 8, 39, 11, "70b848").Line(39, 11, 37, 13, "70b848"), 0.5f);
        Part(c, l => l.Poly(leaf.Mid, (3, 46), (7, 39), (15, 42), (16, 46)).Line(5, 45, 12, 43, leaf.Light), 0.65f);
        Part(c, l => l.Poly(leaf.Mid, (45, 46), (41, 39), (33, 42), (32, 46)).Line(43, 45, 36, 43, leaf.Light), 0.65f);
        return c;
    }

    // A striped cart of wares under an arched cover.
    private static Canvas MerchantCart()
    {
        Canvas c = New(48, 40);
        Part(c, l => l.Line(40, 29, 47, 37, Wood.Mid).Line(40, 30, 46, 37, Wood.Dark).Rect(44, 37, 4, 2, Wood.Light));
        Part(c, l =>
        {
            l.Ellipse(23, 17, 20, 16, "f4e8cc");
            for (int y = 18; y < 40; y++)
            {
                for (int x = 0; x < 48; x++)
                {
                    l.Clear(x, y);
                }
            }

            for (int y = 0; y < 18; y++)
            {
                for (int x = 0; x < 48; x++)
                {
                    if (!l.Solid(x, y))
                    {
                        continue;
                    }

                    // Stripes bend with the hoops of the cover.
                    float t = (17 - y) / 17f;
                    float u = (x - 23) / MathF.Max(0.2f, MathF.Sqrt(1 - (t * t)));
                    int band = ((int)MathF.Floor((u + 24) / 7f)) % 4;
                    Ramp cloth = band switch { 0 => "c8443c", 2 => "389c98", _ => "f4e4bc" };
                    l.Px(x, y, y < 5 || x < 9 ? cloth.Light : x > 36 ? cloth.Dark : cloth.Mid);
                }
            }
        });
        Part(c, l =>
        {
            for (int x = 3; x < 44; x += 5)
            {
                l.Poly(x % 10 == 3 ? "f0b830" : "9858a8", (x, 17), (x + 4, 17), (x + 2, 21));
            }

            l.Rect(3, 16, 41, 2, "7c4c34");
        }, 0.6f);
        c.Rect(7, 21, 33, 8, "3c2430");
        Part(c, l => l.Rect(6, 18, 2, 11, Wood.Mid).Rect(39, 18, 2, 11, Wood.Mid));

        // Wares: jars, cloth bolts, a hanging pan and apples.
        Part(c, l => l.Rect(10, 23, 4, 6, "a4d4e4").Rect(11, 25, 2, 3, "c83458").Rect(10, 22, 4, 1, "e8d8b0"), 0.6f);
        Part(c, l => l.Rect(16, 24, 7, 2, "4c9c3e").Rect(16, 26, 7, 3, "5c6cc8").Rect(16, 24, 7, 1, "8ccc50").Rect(16, 26, 7, 1, "8c9ce8"), 0.6f);
        Part(c, l => l.Ball(26.5f, 26.5f, 2.2f, 2.2f, new Ramp("98202c", "dc3834", "ff8058")).Ball(30.5f, 26.5f, 2.2f, 2.2f, new Ramp("c08018", "f6c428", "fff488")), 0.6f);
        Part(c, l => l.Ball(35.5f, 25.5f, 3, 3.2f, new Ramp("8c5c34", "c89458", "ecc484")).Rect(34, 21, 3, 2, "c89458").Rect(33, 22, 5, 1, "7c4c34"), 0.6f);
        c.Rect(20, 18, 1, 2, Iron.Light);
        Part(c, l => l.Ellipse(20.5f, 22, 2.5f, 2.2f, Iron.Mid).Px(20, 21, Iron.Light), 0.6f);
        Part(c, l =>
        {
            l.Box(3, 28, 40, 6, Wood);
            l.Rect(3, 28, 40, 1, PaleWood.Light);
            for (int x = 11; x < 42; x += 8)
            {
                l.Rect(x, 29, 1, 4, Wood.Dark);
            }
        });
        Wheel(c, 12, 32.5f, 6.5f);
        Wheel(c, 34, 32.5f, 6.5f);
        Lantern(c, 44, 20);
        c.Line(42, 15, 44, 17, Iron.Mid);
        return c;
    }

    private static void HighlandGoods()
    {
        Item("edelweiss", With(('1', "ffffff"), ('2', "e4e8e0"), ('3', "b4bcb0")),
            "......11......",
            "..1...12...1..",
            "..11..12..12..",
            "...112112122..",
            "....1122122...",
            "1111122yy221111",
            ".223321yY12332.",
            "....1123212...",
            "...1223.3122..",
            "..123..g..323.",
            "..3..f.g.f..3.",
            "....ffgggff...",
            "......fgf.....",
            "..............");
        Item("cloudberry", With(('1', "ffd070"), ('2', "f49428"), ('3', "c45c1c")),
            "..............",
            ".....g..gg....",
            "....gGggGg....",
            "......ff......",
            "....112f112...",
            "...1E22112E2..",
            "...12231E223..",
            "..112213122312",
            ".1E22112332E22",
            ".122312E221223",
            "..233.122331..",
            "......23.33...",
            "..gGG.........",
            "...ggf........");
        Item("char", With(('1', "ff9c58"), ('2', "58706c"), ('3', "34484c"), ('4', "e0482c"), ('5', "ffc4b4"), ('6', "ffffff")),
            "..............",
            "..............",
            "..............",
            ".......44.....",
            "4....33333....",
            "44..33353333..",
            "442325222522..",
            ".4422252252k2.",
            ".442222222222.",
            "442111111112..",
            "44..1111114...",
            "4....6444446..",
            "..............",
            "..............");
        Item("sturgeon", With(('1', "e4dcc4"), ('2', "7c7468"), ('3', "4c4448"), ('4', "bcb09c")),
            "..............",
            "..............",
            "..............",
            "4.....4.......",
            "44..4343434...",
            ".4433333333...",
            "..3322222222..",
            "..442424242k23",
            "..4222222222..",
            ".4411111111...",
            "44...44..1.1..",
            "..........1.1.",
            "..............",
            "..............");
        Item("golden_trout", With(('1', "fff4a0"), ('2', "fcc42c"), ('3', "c47c1c"), ('4', "e8642c"), ('5', "c4304c")),
            "..............",
            "..............",
            "..............",
            ".......44.....",
            "4....33344....",
            "44..3333333...",
            "442322222223..",
            ".4425525525k2.",
            ".442222222222.",
            "442111111112..",
            "44..1111411...",
            "4.....44......",
            "..............",
            "..............");
        Item("geode",
            "..............",
            "......llll....",
            "....llLLLLl...",
            "...lLEEEELLl..",
            "..lLEhHHheELv.",
            "..lEhHEHhhhEv.",
            ".lLEHhhHihhEv.",
            ".lLEhiHEhihEv.",
            ".lLEhhhhhiEvv.",
            ".vLLEhihiEvv..",
            "..vLLEEEEvv...",
            "...vvLLvvv....",
            ".....vvv......",
            "..............");
        Item("garlic",
            "..............",
            "......z.......",
            "......az......",
            "......ee......",
            ".....eEec.....",
            "...eeEEehee...",
            "..eEEEehEEee..",
            "..eEehEehehec.",
            "..eEehEehehec.",
            "..eeehEehehcc.",
            "...ceeEehecc..",
            ".....ccccc....",
            ".....z.z.z....",
            "..............");
        Item("carrot",
            "..........G.g.",
            ".........GgGg.",
            "........g.gg..",
            ".......OOgfGG.",
            "......OOOOpg..",
            ".....OOOOopp..",
            ".....OOpoop...",
            "....OOooopp...",
            "...OOooopp....",
            "...OpoOpp.....",
            "..OOoopp......",
            "..Ooopp.......",
            ".oopp.........",
            ".p............");
        Item("sunflower",
            ".....yYYy.....",
            "..yy.YYYy.yy..",
            "..yYYyyyyYYy..",
            "...YyllllyY...",
            ".YYylLlLllyyy.",
            ".YyylllllllyY.",
            ".yyylLllllluu.",
            ".uyyllllllyuu.",
            "...uylllluu...",
            "..uuyuuuuuuu..",
            "..uu.uguu.uu..",
            "...Gg.g.......",
            "....ggg.......",
            "......f.......");
        Item("onion",
            "......G.......",
            "...G..Gg......",
            "....g.g.......",
            "......AA......",
            ".....AAOo.....",
            "...AAOAOOoo...",
            "..AAOOAOOoop..",
            "..AOOAOOoOop..",
            "..AOOAOOoOpp..",
            "..OOOoOOopop..",
            "...pOoOoppp...",
            ".....ppppp....",
            "......z.z.....",
            "..............");
        Item("beet", With(('1', "d0507c"), ('2', "9c1c54"), ('3', "5c103c")),
            "..GG......GG..",
            ".GGGg....GGgg.",
            "..Gg1g..g1gg..",
            "....g1gg1g....",
            "......11......",
            "....112222....",
            "...11222222...",
            "..112222222...",
            "..1222222223..",
            "..2222222233..",
            "...22222233...",
            ".....2233.....",
            "......23......",
            ".......3......");
        Item("kale", With(('x', "c4ec94")),
            ".....gGg.g....",
            "...gGgGGgGGg..",
            "..GgGGxgGgggg.",
            ".gGgGgxGGfgGg.",
            ".GgGfGxgfGggf.",
            "..GGgfxGGgGgf.",
            ".gGgGgxfgGgf..",
            "..gfgGxGgfff..",
            "...ggfxgfff...",
            ".....fGf......",
            "......Gg......",
            "......Gg......",
            ".....zaaz.....",
            "......Gg......");
        foreach (string fish in new[] { "char", "sturgeon", "golden_trout" })
        {
            SmokedFish(fish);
        }
    }

    private static void HighlandDishes()
    {
        Item("garlic_bread",
            "..............",
            "..............",
            "........OOo...",
            "......OOAAoo..",
            "....OOAAYgAop.",
            "..OOAAYEYAAop.",
            ".OAAgYYAAAAopp",
            ".OAYYAAgAAoop.",
            ".oAAAAAAooopp.",
            "..oAAoooopp...",
            "...ooopppp....",
            ".....pp.......",
            "..............",
            "..............");
        Item("carrot_cake",
            "..............",
            ".......g......",
            "......gGg.....",
            "......OOp.....",
            "...EEEEOEEE...",
            ".EEEEEEpEEEEe.",
            ".eeEeeEeeEeee.",
            ".aaOaaaaOaaaz.",
            ".aOaaaOaaaOaz.",
            ".EEEEEEEEEEEe.",
            ".aaaOaaaOaaaz.",
            ".aOaaaaOaaaOz.",
            ".zzzzzzzzzzzz.",
            "..............");
        Item("borscht", With(('1', "d82c58"), ('2', "9c1448")),
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...22222222...",
            ".211EEE112222.",
            ".21EEEE11g122.",
            ".A221E11gf22A.",
            ".AAAaaaaaaaaz.",
            "..AEAaaaaaaz..",
            "..aAaaaaaazz..",
            "...aaaaaazz...",
            "....zzzzzz....",
            "..............");
        Item("kale_soup", With(('1', "c8e070"), ('2', "84ac3c")),
            "....c...c.....",
            "...c...c......",
            "....c...c.....",
            "..............",
            "...22222222...",
            ".211gG11A1222.",
            ".21AAgf1Gg122.",
            ".o221111ff22o.",
            ".oOOooooooopp.",
            "..oAOooooopp..",
            "..oOoooooopp..",
            "...oooooopp...",
            "....pppppp....",
            "..............");
        Item("grilled_char", With(('1', "ff9c58"), ('2', "a8683c"), ('3', "5c3428")),
            "..............",
            "..............",
            "..........YY..",
            ".........YYEY.",
            "3....222222uu.",
            "33..2232232...",
            "33222322322k2.",
            ".3322322322222",
            "33.1131131112.",
            "3....111111...",
            ".EEEEEEEEEEEE.",
            "..cEEEEEEEEc..",
            "....cccccc....",
            "..............");
    }

    private static void Highlands()
    {
        Add("pet_dog", Frames(16, 16, Dog));
        Add("pet_cat", Frames(16, 16, Cat));
        PetIcons();
        Add("alpine_grass0", AlpineGrass("alpine_grass0", false));
        Add("alpine_grass1", AlpineGrass("alpine_grass1", true));
        Add("scree", Scree());
        Add("tree_fir", Fir());
        Add("hot_spring", HotSpring());
        Add("obstacle_rockfall", Rockfall());
        Add("enemy_ram", Frames(16, 16, Ram));
        Add("enemy_hawk", Frames(16, 16, Hawk));
        Add("giant_cauliflower", GiantCauliflower());
        Add("giant_melon", GiantMelon());
        Add("giant_pumpkin", GiantPumpkin());
        Add("merchant_cart", MerchantCart());
        HighlandGoods();
        HighlandDishes();
    }
}

// Wild insects, the net and bow, the hillside shrine and parlor furniture.
static partial class Art
{
    // Draws a critter's two frames; feelers and legs go on after the outline so they stay thin.
    private static void Critter(string id, Action<Canvas, int> body, Action<Canvas, int> details) => Add($"critter_{id}", Frames(16, 16, (c, f) =>
    {
        body(c, f);
        c.Outline();
        details(c, f);
    }));

    private static void Specimen(string id, Action<Canvas> body, Action<Canvas> details)
    {
        Canvas c = New(16, 16);
        body(c);
        c.Outline();
        details(c);
        Add($"item_{id}", c);
    }

    // Half rows mirrored across the middle, for creatures seen from above.
    private static void Mirrored(Canvas c, int y, Dictionary<char, Rgba> pal, params string[] half) => c.Stamp(0, y, pal, [.. half.Select(row => row + new string([.. row.Reverse()]))]);

    // Paints only empty pixels, so light spills around a shape without washing over it.
    private static void Glow(Canvas c, float cx, float cy, float rx, float ry, Rgba color)
    {
        for (int y = 0; y < c.H; y++)
        {
            for (int x = 0; x < c.W; x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;
                if (c.Get(x, y).A == 0 && (dx * dx) + (dy * dy) <= 1f)
                {
                    c.Px(x, y, color);
                }
            }
        }
    }

    // A pair of pixels mirrored left and right.
    private static void Pair(Canvas c, int x, int y, Rgba color) => c.Px(x, y, color).Px(15 - x, y, color);

    private static void Butterflies()
    {
        Rgba feeler = "3a2434";
        Dictionary<char, Rgba> white = With(('1', "ffffff"), ('2', "ece8dc"), ('3', "b8bccc"), ('d', "5e5a6c"));
        Critter("white_butterfly", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 4, white, "..111...", "..11111.", "..1d111k", "...1112k", "....222k", "...1223k", "...2233.", "....33..");
            }
            else
            {
                Mirrored(c, 3, white, "....11..", "....111.", "....1d1.", ".....11k", ".....12k", "......2k", ".....12k", ".....23.");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 3 - f, feeler);
            Pair(c, 5, 2 - f, feeler);
        });
        Specimen("white_butterfly", c => Mirrored(c, 3, white, ".111....", ".111111.", ".11d111k", ".111111k", "..11122k", "...2222k", "..11222k", "..1d223k", "..12233.", "...333.."), c =>
        {
            Pair(c, 6, 2, feeler);
            Pair(c, 5, 1, feeler);
        });

        Dictionary<char, Rgba> monarch = With(('K', "2b1a2c"));
        Critter("monarch", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 4, monarch, ".KKK....", ".KEOKK..", ".KOOooKk", ".KKooOok", "...KoopK", "..KoOopk", "..KEoEKk", "...KKK..");
            }
            else
            {
                Mirrored(c, 3, monarch, "...KK...", "...KEOK.", "...KOoK.", "....KoOk", "....Kook", ".....Kpk", "....Kook", "....KEKk");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 3 - f, feeler);
            Pair(c, 5, 2 - f, feeler);
        });
        Specimen("monarch", c => Mirrored(c, 3, monarch, ".KKK....", ".KEKKKK.", ".KOOOOKk", ".KEOoooK", ".KKKooOk", "...KKKpk", "..KOOoKk", "..KoopKk", "..KEKEK.", "...KKK.."), c =>
        {
            Pair(c, 6, 2, feeler);
            Pair(c, 5, 1, feeler);
        });

        Dictionary<char, Rgba> apollo = With(('1', "fffcf0"), ('2', "dcdcd0"), ('3', "a8a4ac"), ('K', "3a2434"), ('r', "d8362c"), ('R', "ff8460"));
        Critter("apollo", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 4, apollo, ".333....", ".33111..", ".3K11K1k", "..31112k", "...2222k", "..11R12k", "..1rr23.", "...223..");
            }
            else
            {
                Mirrored(c, 3, apollo, "...33...", "...3311.", "...3K11.", "....K11k", ".....12k", ".....22k", "....1R2k", "....1r2.");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 3 - f, feeler);
            Pair(c, 5, 2 - f, feeler);
        });
        Specimen("apollo", c => Mirrored(c, 3, apollo, ".333....", ".333111.", ".33K111k", "..11K1Kk", "..311112", "...2222k", "..1R112k", ".1rr122k", ".11221R.", "..2222.."), c =>
        {
            Pair(c, 6, 2, feeler);
            Pair(c, 5, 1, feeler);
        });

        Dictionary<char, Rgba> moth = With(('1', "ffffff"), ('2', "dce8f8"), ('3', "a4bce0"), ('4', "7088bc"));
        Critter("snow_moth", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 5, moth, "......11", "..1111.1", ".1131111", ".1112211", "..222232", "...3333.", ".....22.");
            }
            else
            {
                Mirrored(c, 4, moth, "......11", "...11..1", "...11111", "...13211", "....2132", "....2232", ".....32.", "......2.");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 4 - f, "c8d8f0");
            Pair(c, 5, 3 - f, "c8d8f0");
            Pair(c, 4, 3 - f, "8ca0cc");
            Pair(c, 5, 2 - f, "8ca0cc");
        });
        Specimen("snow_moth", c => Mirrored(c, 4, moth, "......11", ".111...1", ".1111111", ".1131211", ".1111221", "..122242", "...22332", "...2223.", "....33.."), c =>
        {
            Pair(c, 6, 3, "c8d8f0");
            Pair(c, 5, 2, "c8d8f0");
            Pair(c, 4, 2, "8ca0cc");
            Pair(c, 5, 1, "8ca0cc");
            Pair(c, 3, 1, "8ca0cc");
        });
    }

    // Three legs a side seen from above, the two sides stepping out of turn.
    private static void SixLegs(Canvas c, int f, int inner, int top, Rgba color)
    {
        for (int i = 0; i < 3; i++)
        {
            int slant = i - 1;
            int left = top + (i * 3) + (i == 1 ? -f : f);
            int right = top + (i * 3) + (i == 1 ? f - 1 : 1 - f);
            c.Px(inner, left, color).Px(inner - 1, left + slant, color);
            c.Px(15 - inner, right, color).Px(16 - inner, right + slant, color);
        }
    }

    private static void Beetles()
    {
        Rgba leg = "2b1a2c";
        Ramp red = new("98242c", "dc3c34", "ff8058");
        Critter("ladybug", (c, f) =>
        {
            c.Rect(6, 4, 4, 3, "3a2434").Ball(8, 9.5f, 4, 4, red);
            c.Line(8, 6, 8, 13, "3a2434").Rect(5, 8, 2, 2, "3a2434").Rect(10, 7, 1, 2, "3a2434").Rect(10, 11, 2, 1, "3a2434").Px(6, 12, "3a2434");
            c.Px(6, 5, "ffffff").Px(9, 5, "ffffff");
        }, (c, f) =>
        {
            SixLegs(c, f, 2, 6, leg);
            Pair(c, 5, 2 + f, leg);
        });
        Specimen("ladybug", c =>
        {
            c.Rect(5, 2, 6, 4, "3a2434").Ball(8, 9.5f, 6, 5.5f, red);
            c.Line(8, 5, 8, 14, "3a2434").Rect(4, 7, 2, 2, "3a2434").Rect(11, 7, 2, 2, "3a2434").Rect(5, 11, 2, 2, "3a2434").Rect(10, 11, 2, 2, "3a2434");
            c.Px(6, 3, "ffffff").Px(9, 3, "ffffff").Px(5, 6, "ffb090").Px(6, 5, "ffb090");
        }, c => Pair(c, 4, 0, leg));

        Ramp shell = new("3c1c28", "6c2c28", "a85434");
        Ramp horn = new("2c141c", "542424", "8c4430");
        Critter("stag_beetle", (c, f) =>
        {
            c.Ball(8, 11, 3.6f, 3.8f, shell).Line(8, 9, 8, 14, horn.Dark);
            c.Rect(5, 6, 6, 2, shell.Mid).Rect(5, 6, 6, 1, shell.Light);
            c.Rect(6, 5, 4, 1, horn.Mid);
            int open = f == 0 ? 1 : 0;
            foreach (int s in new[] { -1, 1 })
            {
                int X(int d) => s < 0 ? 7 - d : 8 + d;
                c.Px(X(1), 4, horn.Mid).Px(X(2), 3, horn.Light).Px(X(2 + open), 2, horn.Light).Px(X(1 + open), 1, horn.Mid).Px(X(1), 3, horn.Mid);
            }
        }, (c, f) => SixLegs(c, f, 2, 7, leg));
        Specimen("stag_beetle", c =>
        {
            c.Ball(8, 11.5f, 4.2f, 4, shell).Line(8, 9, 8, 15, horn.Dark);
            c.Rect(4, 7, 8, 2, shell.Mid).Rect(4, 7, 8, 1, shell.Light);
            c.Rect(6, 5, 4, 2, horn.Mid);
            foreach (int s in new[] { -1, 1 })
            {
                int X(int d) => s < 0 ? 7 - d : 8 + d;
                c.Rect(X(2), 3, 1, 3, horn.Mid).Px(X(3), 3, horn.Light).Px(X(3), 2, horn.Light).Px(X(2), 1, horn.Light).Px(X(1), 1, horn.Mid).Px(X(1), 4, horn.Mid);
            }
        }, c => SixLegs(c, 0, 2, 9, leg));

        Ramp dusk = new("141c3c", "243c60", "3c6488");
        void GlowShell(Canvas c, float cy, float rx, float ry, bool bright)
        {
            Rgba spark = bright ? "baffec" : "54dcc8";
            int top = (int)(cy - ry);
            c.Rect(6, top - 2, 4, 3, "1c2444").Ball(8, cy, rx, ry, dusk).Line(8, top + 1, 8, (int)(cy + ry), "141c3c");
            c.Rect(5, (int)cy - 2, 2, 2, spark).Rect(10, (int)cy - 2, 2, 2, spark).Rect(6, (int)cy + 1, 1, 2, spark).Rect(9, (int)cy + 1, 1, 2, spark);
            c.Px(6, top - 1, spark).Px(9, top - 1, spark);
        }

        Critter("glow_beetle", (c, f) => GlowShell(c, 9.5f, 4, 4, f == 0), (c, f) =>
        {
            SixLegs(c, f, 2, 6, "1c2444");
            Pair(c, 5, 3 - f, "54dcc8");
            Glow(c, 8, 9, 6.5f + (f == 0 ? 1 : 0), 7, Rgba.Hex("6cf4dc", f == 0 ? 80 : 45));
            Glow(c, 8, 9, 8, 8, Rgba.Hex("6cf4dc", f == 0 ? 35 : 15));
        });
        Specimen("glow_beetle", c => GlowShell(c, 9, 5, 5.2f, true), c =>
        {
            SixLegs(c, 0, 1, 5, "1c2444");
            Pair(c, 4, 1, "54dcc8");
            Glow(c, 8, 9, 7.5f, 7.5f, Rgba.Hex("6cf4dc", 70));
        });
    }

    private static void Fliers()
    {
        Rgba dark = "2b1a2c";
        Ramp fuzz = new("c88820", "f6c830", "fff488");
        void Wing(Canvas c, float x, float y, float rx, float ry) => Part(c, l => l.Ellipse(x, y, rx, ry, "d8f0f8").Ellipse(x - 0.4f, y - 0.4f, rx * 0.5f, ry * 0.5f, "ffffff"), 0.45f);
        Critter("bumblebee", (c, f) =>
        {
            c.Ball(7.5f, 9.5f, 4.5f, 3.5f, fuzz).Rect(5, 6, 2, 7, "3a2434").Rect(9, 7, 1, 5, "3a2434").Rect(3, 8, 1, 3, "f2ecdc").Ball(11.5f, 9.5f, 2.2f, 2.2f, new Ramp("2c1c28", "3a2434", "6c5464"));
            c.Px(12, 9, "ffffff");
        }, (c, f) =>
        {
            c.Px(2, 10, dark).Px(6, 14 - f, dark).Px(9, 13 + f, dark).Px(13, 7, dark).Px(14, 6 + f, dark);
            if (f == 0)
            {
                Wing(c, 6, 4.5f, 2.2f, 2.8f);
                Wing(c, 10, 4.5f, 1.8f, 2.4f);
            }
            else
            {
                Wing(c, 5, 7, 3, 1.8f);
            }
        });
        Specimen("bumblebee", c =>
        {
            c.Ball(7, 10, 5.5f, 4.5f, fuzz).Rect(4, 6, 2, 9, "3a2434").Rect(8, 6, 2, 8, "3a2434").Rect(1, 9, 2, 3, "f2ecdc").Ball(12.5f, 9.5f, 2.6f, 2.8f, new Ramp("2c1c28", "3a2434", "6c5464"));
            c.Px(13, 9, "ffffff");
        }, c =>
        {
            c.Px(14, 6, dark).Px(15, 5, dark).Px(4, 15, dark).Px(9, 15, dark);
            Wing(c, 6, 4, 2.5f, 3.2f);
            Wing(c, 10.5f, 4, 2, 2.8f);
        });

        Ramp teal = new("1c647c", "2ca4b0", "7ce8d8");
        Rgba glass = "d4f4fc";
        Rgba vein = "98c8e4";
        Critter("dragonfly", (c, f) =>
        {
            c.Rect(7, 7, 2, 7, teal.Mid).Rect(7, 7, 1, 7, teal.Light).Rect(7, 9, 2, 1, teal.Dark).Rect(7, 11, 2, 1, teal.Dark).Rect(6, 5, 4, 3, teal.Mid).Rect(6, 3, 4, 2, "3c7cc0");
        }, (c, f) =>
        {
            foreach (int s in new[] { -1, 1 })
            {
                int X(int d) => s < 0 ? 5 - d : 10 + d;
                if (f == 0)
                {
                    c.Line(X(0), 5, X(4), 3, glass).Line(X(0), 6, X(4), 4, vein).Line(X(0), 8, X(3), 9, glass).Line(X(0), 9, X(3), 10, vein);
                }
                else
                {
                    c.Line(X(0), 6, X(4), 7, glass).Line(X(0), 7, X(4), 8, vein).Line(X(0), 8, X(3), 11, glass).Line(X(0), 9, X(2), 11, vein);
                }
            }

            c.Px(6, 3, "ffffff").Px(9, 3, dark);
        });
        Specimen("dragonfly", c =>
        {
            c.Poly(glass, (8, 6), (3, 1), (1, 3), (7, 8)).Poly(glass, (10, 8), (15, 13), (13, 15), (8, 9));
            c.Line(6, 8, 1, 7, glass).Line(6, 9, 1, 8, vein).Line(8, 10, 9, 15, glass).Line(7, 10, 8, 15, vein);
        }, c =>
        {
            c.Line(2, 2, 6, 6, vein).Line(10, 10, 13, 13, vein);
            Part(c, l =>
            {
                l.Line(1, 14, 9, 6, teal.Mid).Line(2, 14, 10, 6, teal.Dark).Px(3, 12, teal.Light).Px(5, 10, teal.Light).Px(7, 8, teal.Light);
                l.Ball(11, 5, 2.4f, 2.4f, teal).Rect(11, 2, 3, 3, "3c7cc0").Px(12, 2, "ffffff");
            });
        });

        Ramp ember = new("c8a418", "f8e440", "fffcc0");
        void Fly(Canvas c, int f)
        {
            c.Ball(9.5f, 8, 2.5f, 2.2f, new Ramp("241828", "3c2c3c", "6c5460")).Rect(11, 6, 2, 2, "d84c34").Px(12, 8, "3c2c3c");
            c.Ball(6, 10, 2.8f, 2.6f, ember);
        }

        Critter("firefly", Fly, (c, f) =>
        {
            c.Px(13, 5, dark).Px(14, 4 + f, dark).Px(9, 11, dark).Px(11, 11 - f, dark);
            if (f == 0)
            {
                Wing(c, 8, 4.5f, 1.8f, 2.4f);
            }
            else
            {
                Wing(c, 6.5f, 6, 2.6f, 1.4f);
            }

            Glow(c, 6, 10, 4.8f, 4.8f, Rgba.Hex("fff468", f == 0 ? 110 : 70));
            Glow(c, 6, 10, f == 0 ? 6.5f : 5.8f, f == 0 ? 6 : 5.5f, Rgba.Hex("fff468", f == 0 ? 50 : 25));
        });
        Specimen("firefly", c =>
        {
            c.Ball(10, 7, 3.2f, 3, new Ramp("241828", "3c2c3c", "6c5460")).Rect(11, 3, 3, 3, "d84c34").Px(13, 4, "3a2434");
            c.Ball(6, 11, 3.8f, 3.6f, ember).Line(4, 9, 7, 13, ember.Dark);
        }, c =>
        {
            c.Px(14, 2, dark).Px(15, 1, dark);
            Wing(c, 7, 4, 2, 3);
            Glow(c, 6, 11, 5.8f, 5.5f, Rgba.Hex("fff468", 100));
        });
    }

    private static void Hoppers()
    {
        Rgba dark = "2b1a2c";
        Ramp brown = new("3c241c", "6c4028", "a06c40");
        Critter("cricket", (c, f) =>
        {
            c.Ball(7.5f, 10.5f, 4, 2.2f, brown).Ball(11.5f, 9.5f, 2.2f, 2.2f, brown).Line(5, 9, 9, 9, brown.Light).Px(12, 9, "f2ecdc");
        }, (c, f) =>
        {
            Part(c, l => l.Line(7, 11, 3 + f, 7, brown.Light).Line(8, 11, 4 + f, 7, brown.Mid), 0.8f);
            c.Line(2 + f, 8, 2, 13, "2b1a2c").Px(3, 13, "2b1a2c");
            c.Px(8 + f, 13, dark).Px(8, 12, dark).Px(11 - f, 13, dark).Px(11, 12, dark);
            c.Line(12, 7, 10, 4 + f, "4c3028").Px(9, 3 + f, "4c3028").Line(13, 8, 14, 5, "4c3028").Px(15, 4 + f, "4c3028");
        });
        Specimen("cricket", c =>
        {
            c.Ball(7.5f, 10.5f, 5.5f, 3, brown).Ball(12, 9, 3, 3, brown).Line(5, 9, 10, 9, brown.Light).Px(13, 8, "f2ecdc");
        }, c =>
        {
            Part(c, l => l.Line(7, 11, 3, 4, brown.Light).Line(8, 11, 4, 4, brown.Mid), 0.8f);
            c.Line(2, 5, 1, 14, dark).Px(2, 14, dark).Line(9, 13, 10, 15, dark).Line(12, 12, 14, 14, dark);
            c.Line(12, 5, 9, 1, dark).Line(14, 6, 15, 2, dark);
        });

        Ramp green = new("2c6c30", "58a838", "a8dc54");
        Critter("grasshopper", (c, f) =>
        {
            c.Poly(green.Mid, (2, 10), (10, 7), (12, 7), (12, 11), (7, 12)).Line(3, 10, 10, 8, green.Light).Line(6, 11, 11, 11, "e8e080");
            c.Ball(12, 8.5f, 2.4f, 2.4f, green).Rect(12, 7, 2, 2, "f2ecdc").Px(13, 8, "2b1a2c");
        }, (c, f) =>
        {
            if (f == 0)
            {
                c.Line(7, 10, 4, 5, green.Light).Line(8, 10, 5, 5, green.Mid).Line(4, 6, 3, 13, green.Dark).Px(4, 13, green.Dark);
                c.Px(9, 12, dark).Px(9, 13, dark).Px(12, 11, dark).Px(13, 12, dark);
            }
            else
            {
                c.Line(7, 10, 3, 8, green.Light).Line(8, 10, 4, 9, green.Mid).Line(3, 9, 0, 13, green.Dark).Px(1, 13, green.Dark);
                c.Px(9, 12, dark).Px(10, 13, dark).Px(12, 11, dark).Px(12, 12, dark);
            }

            c.Line(13, 6, 11, 3 + f, "3c6c30").Px(10, 2 + f, "3c6c30").Line(14, 7, 15, 4, "3c6c30");
        });
        Specimen("grasshopper", c =>
        {
            c.Poly(green.Mid, (1, 11), (10, 6), (13, 6), (13, 11), (6, 13)).Line(2, 11, 10, 7, green.Light).Line(6, 12, 11, 11, "e8e080");
            c.Ball(12.5f, 7.5f, 3, 3, green).Rect(12, 6, 2, 2, "f2ecdc").Px(13, 7, "2b1a2c");
        }, c =>
        {
            Part(c, l => l.Line(7, 10, 3, 4, green.Light).Line(8, 10, 4, 4, green.Mid), 0.6f);
            c.Line(3, 5, 2, 14, green.Dark).Px(3, 14, green.Dark).Line(9, 13, 10, 15, dark).Line(12, 11, 14, 14, dark);
            c.Line(13, 4, 10, 1, dark).Line(15, 5, 15, 2, dark);
        });
    }

    private static void HuntingGear()
    {
        Drawn("net", c =>
        {
            c.Line(1, 14, 7, 8, Wood.Mid).Line(2, 14, 8, 8, Wood.Dark).Px(3, 12, PaleWood.Light).Px(1, 14, Wood.Dark);
            c.Ellipse(10, 6, 5, 5, Iron.Light).Ellipse(10, 6, 3.8f, 3.8f, "d8e0e8");
            for (int y = 2; y < 10; y++)
            {
                for (int x = 6; x < 14; x++)
                {
                    if (c.Get(x, y) == (Rgba)"d8e0e8" && ((x + y) % 3 == 0 || (x - y + 12) % 3 == 0))
                    {
                        c.Px(x, y, "98a4b8");
                    }
                }
            }

            c.Px(7, 8, Gold.Mid).Px(8, 9, Gold.Mid).Px(8, 3, "ffffff").Px(7, 4, "ffffff");
        });
        Item("bow",
            "..vv..........",
            "..AWWv........",
            "...cvWWv......",
            "....c.vWWv....",
            ".....c..vWv...",
            "......c..WWv..",
            ".......c..Wv..",
            "........c.rqv.",
            ".........crqv.",
            "..........cWv.",
            "...........Wv.",
            "...........cvA",
            "............vv",
            "..............");
        Item("arrow",
            ".........SSSS.",
            "..........SSt.",
            ".........Wzst.",
            "........Wz..t.",
            ".......Wz.....",
            "......Wz......",
            ".....Wz.......",
            "..r.Wz........",
            "..rWz.........",
            "..Wz..........",
            ".Wz.rrr.......",
            "Wz.qq.........",
            ".q............",
            "..............");
        Canvas flight = New(16, 16);
        flight.Rect(3, 7, 9, 1, PaleWood.Light).Rect(3, 8, 9, 1, Wood.Mid);
        flight.Poly(Iron.Light, (10, 5), (11, 5), (15, 8), (11, 8)).Poly(Iron.Mid, (10, 8), (15, 8), (11, 11), (10, 11));
        flight.Rect(2, 5, 3, 1, "ee7a60").Rect(3, 6, 3, 1, "cc463c").Rect(3, 9, 3, 1, "cc463c").Rect(2, 10, 3, 1, "8e2c38").Rect(1, 7, 2, 2, Wood.Dark);
        Add("fx_arrow", flight.Outline());
    }

    // Fills a mossy patch on stone already drawn, leaving empty pixels alone.
    private static void Moss(Canvas c, int x, int y, params string[] rows)
    {
        Dictionary<char, Rgba> moss = With(('1', "98bc48"), ('2', "608c34"), ('3', "3c6430"));
        for (int j = 0; j < rows.Length; j++)
        {
            for (int i = 0; i < rows[j].Length; i++)
            {
                if (c.Solid(x + i, y + j) && moss.TryGetValue(rows[j][i], out Rgba tone))
                {
                    c.Px(x + i, y + j, tone);
                }
            }
        }
    }

    private static Canvas Shrine(bool lit)
    {
        Canvas c = New(64, 72);
        Ramp old = new("57586a", "848890", "b0b4ac");
        Ramp pale = new("74747c", "a0a49c", "ccccb8");
        Rgba crack = "4c4858";

        // Back wall, then the niche and its little stone guardian.
        Part(c, l =>
        {
            l.Box(15, 19, 34, 40, old);
            for (int y = 25; y < 58; y += 6)
            {
                l.Rect(16, y, 32, 1, old.Dark);
                for (int x = 19 + (y % 12 / 2); x < 47; x += 9)
                {
                    l.Rect(x, y - 5, 1, 5, old.Dark);
                }
            }
        });
        Part(c, l =>
        {
            l.Ellipse(32, 34, 10, 9, pale.Mid).Rect(22, 34, 20, 24, pale.Mid).Rect(22, 34, 1, 24, pale.Light).Rect(41, 34, 1, 24, pale.Dark);
            l.Ellipse(32, 34.5f, 8, 7.5f, lit ? "f0a838" : "34283c").Rect(24, 35, 16, 23, lit ? "f0a838" : "34283c");
            if (lit)
            {
                l.Ellipse(32, 40, 6.5f, 11, "fcd460").Ellipse(32, 40, 4.5f, 8, "fff4b0");
            }
        });
        Part(c, l =>
        {
            l.Poly(pale.Mid, (28, 44), (36, 44), (39, 57), (25, 57)).Line(28, 45, 26, 56, pale.Light).Line(36, 45, 38, 56, pale.Dark);
            l.Ball(32, 40, 5, 5, pale);
            l.Rect(29, 40, 2, 1, lit ? "fffbd0" : crack).Rect(33, 40, 2, 1, lit ? "fffbd0" : crack).Rect(31, 43, 2, 1, crack);
            l.Rect(29, 45, 6, 2, "a8443c").Rect(29, 45, 6, 1, "cc6450").Rect(30, 47, 2, 5, "a8443c");
        }, 0.65f);

        // Pillars.
        foreach (int x in new[] { 11, 45 })
        {
            Part(c, l =>
            {
                l.Rect(x, 20, 8, 38, pale.Mid).Rect(x, 20, 2, 38, pale.Light).Rect(x + 6, 20, 2, 38, pale.Dark);
                l.Box(x - 1, 19, 10, 3, pale);
                l.Box(x - 1, 55, 10, 4, old);
                for (int y = 25; y < 53; y += 4)
                {
                    Rgba rune = lit ? "fff4a0" : "74747c";
                    l.Rect(x + 3, y, 2, 1, rune).Px(x + 3 + (y % 8 < 4 ? 1 : 0), y + 1, rune);
                }
            });
        }

        // Roof and lintel.
        Part(c, l =>
        {
            l.Poly(old.Mid, (4, 17), (9, 14), (18, 7), (32, 2), (46, 7), (55, 14), (60, 17), (58, 18), (6, 18));
            l.Line(9, 14, 18, 7, old.Light).Line(18, 7, 31, 2, old.Light).Line(10, 15, 19, 8, old.Light).Line(33, 2, 46, 7, old.Dark).Line(46, 7, 55, 14, old.Dark);
            for (int x = 12; x < 54; x += 8)
            {
                l.Line(x + (x < 32 ? 2 : -1), 13, x, 17, old.Dark);
            }
        });
        Part(c, l =>
        {
            l.Box(7, 17, 50, 5, pale);
            for (int x = 17; x < 52; x += 11)
            {
                l.Rect(x, 18, 1, 3, pale.Dark);
            }
        });
        Part(c, l => l.Ball(32, 11.5f, 4.5f, 4.5f, pale));
        c.Ellipse(32, 11.5f, 2.5f, 2.5f, lit ? "fcd460" : "6c6c74").Ellipse(32, 11.5f, 1.2f, 1.2f, lit ? "fffbd0" : "a0a49c");
        Part(c, l => l.Ball(32, 2.5f, 2.5f, 2.5f, pale));

        // Platform, front step and flagstones.
        Part(c, l =>
        {
            l.Rect(5, 57, 54, 5, pale.Mid).Rect(5, 57, 54, 1, pale.Light).Rect(4, 62, 56, 7, old.Mid).Rect(4, 62, 56, 1, old.Light).Rect(4, 68, 56, 1, old.Dark);
            foreach (int x in new[] { 12, 22, 42, 51 })
            {
                l.Rect(x, 63, 1, 5, old.Dark).Rect(x + 1, 63, 1, 5, old.Light);
            }
        });
        Part(c, l => l.Rect(21, 66, 22, 3, pale.Mid).Rect(21, 66, 22, 1, pale.Light).Rect(21, 69, 22, 2, old.Mid).Rect(21, 70, 22, 1, old.Dark));

        // Stone lanterns at the corners.
        foreach (int x in new[] { 2, 54 })
        {
            Part(c, l =>
            {
                l.Rect(x + 2, 45, 4, 16, old.Mid).Rect(x + 2, 45, 1, 16, old.Light);
                l.Box(x, 60, 8, 3, old);
                l.Box(x + 1, 38, 6, 7, pale);
                l.Rect(x + 3, 40, 2, 3, lit ? "ffdc58" : "34283c");
                l.Poly(old.Mid, (x - 1, 39), (x + 3, 34), (x + 5, 34), (x + 9, 39)).Line(x, 37, x + 3, 34, old.Light);
            });
        }

        // The offering bowl on its stand.
        Part(c, l => l.Rect(29, 64, 6, 3, old.Mid).Rect(29, 64, 1, 3, old.Light).Rect(27, 66, 10, 2, old.Dark));
        Part(c, l => l.Poly(pale.Mid, (23, 60), (41, 60), (37, 65), (27, 65)).Line(24, 61, 28, 64, pale.Light).Ellipse(32, 60, 9, 2.8f, pale.Light).Ellipse(32, 60, 7, 1.8f, "4c4858"));
        if (lit)
        {
            Part(c, l => l.Ball(28, 58.5f, 2.5f, 2.5f, new Ramp("98202c", "dc3834", "ff8058")), 0.55f);
            Part(c, l => l.Ball(36, 58.5f, 2.5f, 2.3f, new Ramp("a85624", "e2862c", "f8b44a")), 0.55f);
            Part(c, l => l.Ball(32, 58, 3, 2.8f, new Ramp("c08018", "f6c428", "fff488")), 0.55f);
            c.Px(28, 55, "4c9c3e").Px(29, 55, "8ccc50").Rect(31, 59, 2, 1, "f8c2ca").Px(34, 59, "8c54b6").Px(25, 60, "ffffff").Px(39, 59, "8cccf0");
        }
        else
        {
            c.Rect(29, 60, 2, 1, "8c7040").Px(34, 60, "6c7c44");
        }

        Moss(c, 17, 6, "....11", "..1122", ".122.3", "122...", "23....");
        Moss(c, 44, 12, "..11...", ".11221.", "1222232", ".3..233", ".....3.");
        Moss(c, 6, 17, "11111..1", "2221.122", "32...23.", "3.....3.");
        Moss(c, 4, 62, "111.......", "22211.....", "3.222.....", "...3......");
        Moss(c, 47, 65, "......111", "...112221", "1122222.3", "233..3...");
        Moss(c, 11, 48, "1..", "21.", "221", "322");
        Moss(c, 49, 22, ".12", ".23", "..2", "..3");
        Moss(c, 53, 30, "111.", ".22.", "..3.");
        Moss(c, 17, 20, "211", "3..", "2..", "21.", ".3.");
        c.Line(41, 6, 39, 9, crack).Line(39, 9, 41, 11, crack).Line(9, 63, 10, 65, crack).Line(10, 65, 9, 67, crack).Line(46, 57, 49, 59, crack).Line(20, 58, 18, 60, crack);

        foreach ((int x, int y) in new[] { (2, 69), (12, 70), (18, 70), (45, 70), (53, 70), (61, 68) })
        {
            c.Px(x, y, "4c9c3e").Px(x - 1, y - 1, "8ccc50").Px(x + 1, y - 2, "8ccc50").Px(x + 1, y - 1, "4c9c3e").Px(x, y + 1, "2c6a38");
        }

        if (lit)
        {
            foreach (int x in new[] { 6, 58 })
            {
                Glow(c, x, 41.5f, 7, 8, Rgba.Hex("ffe468", 80));
            }

            Glow(c, 32, 33, 29, 30, Rgba.Hex("ffe880", 55));
            Glow(c, 32, 33, 32, 33, Rgba.Hex("ffe880", 28));
            foreach ((int x, int y) in new[] { (7, 8), (55, 5), (20, 2), (45, 1), (3, 28), (60, 31) })
            {
                c.Stamp(x - 1, y - 1, With(('1', "fff4a0")), ".1.", "1E1", ".1.");
            }

            c.Px(26, 31, "fffbd0").Px(38, 30, "fffbd0").Px(23, 50, "ffffff").Px(42, 48, "ffffff");
        }

        return c;
    }

    private static Canvas Armchair()
    {
        Canvas c = New(16, 24);
        Ramp plush = new("2c5c4c", "3c8464", "6cb484");
        Part(c, l => l.Rect(2, 20, 2, 3, Wood.Dark).Rect(12, 20, 2, 3, Wood.Dark));
        Part(c, l => l.Ellipse(8, 10, 6, 4, plush.Mid).Rect(2, 10, 12, 8, plush.Mid).Line(4, 8, 6, 6, plush.Light).Line(3, 9, 3, 14, plush.Light).Line(12, 9, 12, 14, plush.Dark));
        c.Px(6, 10, plush.Dark).Px(9, 10, plush.Dark).Px(8, 12, plush.Dark);
        Part(c, l => l.Box(3, 15, 10, 4, plush));
        Part(c, l => l.Rect(2, 18, 12, 3, plush.Mid).Rect(2, 20, 12, 1, plush.Dark));
        Part(c, l => l.Rect(1, 13, 3, 8, plush.Mid).Rect(1, 13, 3, 2, plush.Light).Rect(1, 20, 3, 1, plush.Dark));
        Part(c, l => l.Rect(12, 13, 3, 8, plush.Mid).Rect(12, 13, 3, 2, plush.Light).Rect(14, 15, 1, 6, plush.Dark));
        Part(c, l => l.Poly("f0c050", (7, 12), (11, 13), (10, 16), (6, 15)).Px(8, 13, "fdea80"), 0.5f);
        return c;
    }

    private static Canvas DiningTable()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(2, 17, 2, 6, Wood.Mid).Rect(12, 17, 2, 6, Wood.Dark));
        Part(c, l => l.Rect(0, 11, 16, 6, PaleWood.Mid).Rect(0, 11, 16, 1, PaleWood.Light).Rect(0, 17, 16, 2, Wood.Mid));
        Part(c, l => l.Rect(5, 11, 6, 7, "f2ecdc").Rect(5, 17, 6, 3, "c8bcc0").Rect(6, 11, 1, 9, "cc463c").Rect(9, 11, 1, 9, "cc463c"), 0.5f);
        Part(c, l => l.Ellipse(3, 13.5f, 2.2f, 1.6f, "ffffff").Px(2, 13, "c89458").Px(3, 13, "c89458"), 0.5f);
        Part(c, l => l.Ellipse(13, 13.5f, 2.2f, 1.6f, "ffffff").Px(12, 13, "8ccc50").Px(13, 13, "dc3834"), 0.5f);
        Part(c, l => l.Poly("4888c0", (6, 9), (10, 9), (9, 14), (7, 14)).Rect(7, 10, 1, 3, "8cccf0"), 0.65f);
        c.Line(8, 8, 6, 5, "4c9c3e").Line(8, 8, 8, 4, "4c9c3e").Line(8, 8, 10, 6, "4c9c3e");
        foreach ((int x, int y, Rgba petal) in new[] { (5, 4, Rgba.Hex("e8869c")), (8, 2, Rgba.Hex("fdea80")), (11, 5, Rgba.Hex("ffffff")) })
        {
            Part(c, l => l.Rect(x - 1, y, 3, 1, petal).Rect(x, y - 1, 1, 3, petal).Px(x, y, "e2862c"), 0.55f);
        }

        return c;
    }

    private static Canvas Bookshelf()
    {
        Canvas c = New(16, 32);
        Ramp mahogany = new("4c2428", "783830", "a85c40");
        Part(c, l =>
        {
            l.Box(1, 3, 14, 28, mahogany);
            l.Poly(mahogany.Mid, (1, 4), (4, 1), (12, 1), (15, 4)).Rect(4, 1, 8, 1, mahogany.Light);
            l.Rect(2, 5, 12, 23, "2c1824");
            foreach (int y in new[] { 12, 20, 28 })
            {
                l.Rect(1, y, 14, 1, mahogany.Light).Rect(1, y + 1, 14, 1, mahogany.Dark);
            }
        });
        string[] spines = ["c84c40", "e8b040", "4878b8", "58a050", "9060b0", "d8c8a0", "389c98"];
        foreach ((int floor, int shift, int gap) in new[] { (12, 0, 9), (20, 3, 4), (28, 5, 11) })
        {
            for (int x = 2; x < 14; x++)
            {
                if (x == gap)
                {
                    continue;
                }

                Rgba spine = spines[(x + shift) % spines.Length];
                int h = 4 + ((x + shift) * 5 % 3);
                c.Rect(x, floor - h, 1, h, spine).Px(x, floor - h, spine.Mix("fff1bd", 0.45f)).Px(x, floor - 2, spine.Mix("3b2149", 0.45f));
            }
        }

        c.Px(8, 2, Gold.Light).Px(7, 2, Gold.Mid).Px(9, 2, Gold.Mid);
        return c;
    }

    private static Canvas FloorLamp()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(7, 12, 2, 18, Gold.Mid).Rect(7, 12, 1, 18, Gold.Light).Rect(6, 20, 4, 1, Gold.Dark));
        Part(c, l => l.Ellipse(8, 29.5f, 5, 2, Gold.Mid).Rect(5, 28, 4, 1, Gold.Light));
        Part(c, l =>
        {
            l.Poly("f4d488", (5, 3), (11, 3), (15, 13), (1, 13)).Poly("fff4c0", (6, 4), (9, 4), (7, 12), (3, 12)).Poly("d89c50", (10, 4), (11, 4), (14, 12), (11, 12));
            l.Rect(5, 3, 6, 1, "b85c40").Rect(1, 12, 14, 2, "b85c40").Rect(1, 12, 14, 1, "dc8054");
        });
        c.Rect(6, 14, 4, 1, "fffbd0").Rect(10, 14, 1, 4, "8c6438").Px(10, 18, Gold.Light);
        Glow(c, 8, 10, 8, 10, Rgba.Hex("ffe468", 55));
        return c;
    }

    // Flat on the floor and walked over, so it has no outline.
    private static Canvas RedRug()
    {
        Canvas c = New(16, 16);
        c.Rect(1, 0, 14, 16, "a83038").Rect(2, 1, 12, 14, "e8b040").Rect(3, 2, 10, 12, "b83c40");
        c.Poly("8c2434", (8, 3), (12, 8), (8, 13), (4, 8)).Poly("e8b040", (8, 5), (10, 8), (8, 11), (6, 8)).Rect(7, 7, 2, 2, "f2ecdc");
        foreach ((int x, int y) in new[] { (4, 3), (11, 3), (4, 12), (11, 12) })
        {
            c.Px(x, y, "f2d6a2");
        }

        for (int x = 1; x < 15; x += 2)
        {
            c.Clear(x + 1, 0);
            c.Clear(x + 1, 15);
            c.Px(x, 0, "f2d6a2").Px(x, 15, "d8ae74");
        }

        return c;
    }

    private static Canvas PottedFern()
    {
        Canvas c = New(16, 24);
        Ramp frond = new("2c6434", "48983c", "90cc50");
        foreach ((int mx, int my, int tx, int ty) in new[] { (5, 6, 1, 9), (11, 6, 15, 9), (6, 3, 3, 3), (10, 3, 13, 3), (8, 7, 8, 1), (4, 11, 1, 16), (12, 11, 15, 16) })
        {
            Part(c, l =>
            {
                l.Line(8, 15, mx, my, frond.Mid).Line(mx, my, tx, ty, frond.Mid);
                foreach ((int x0, int y0, int x1, int y1) in new[] { (8, 15, mx, my), (mx, my, tx, ty) })
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        int x = x0 + ((x1 - x0) * i / 3);
                        int y = y0 + ((y1 - y0) * i / 3);
                        bool steep = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);
                        l.Px(steep ? x - 1 : x, steep ? y : y - 1, frond.Light).Px(steep ? x + 1 : x, steep ? y : y + 1, frond.Mid);
                    }
                }
            }, 0.55f);
        }

        Part(c, l => l.Poly("c86c40", (4, 16), (12, 16), (11, 23), (5, 23)).Line(5, 17, 6, 22, "e89460").Line(10, 17, 10, 22, "984830"));
        Part(c, l => l.Box(3, 14, 10, 3, new Ramp("984830", "c86c40", "e89460")));
        return c;
    }

    private static Canvas Easel()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Line(8, 2, 8, 28, Wood.Dark));
        Part(c, l => l.Line(7, 3, 2, 30, Wood.Mid).Line(8, 3, 3, 30, Wood.Light).Line(8, 3, 12, 30, Wood.Mid).Line(9, 3, 13, 30, Wood.Dark));
        Part(c, l =>
        {
            l.Rect(1, 6, 14, 15, "f2ecdc").Rect(14, 7, 1, 14, "c2b8b4");
            l.Rect(2, 7, 12, 8, "8cc8f0").Rect(2, 15, 12, 5, "6cac48");
            l.Ellipse(11, 10, 1.8f, 1.8f, "fdea80").Poly("6c74a8", (2, 15), (6, 9), (10, 15)).Poly("f2ecdc", (5, 11), (6, 9), (8, 11));
            l.Poly("4c9c3e", (6, 15), (10, 12), (14, 15)).Line(5, 19, 8, 16, "e8d49c").Px(3, 17, "e8869c").Px(11, 18, "fdea80").Px(12, 16, "ee7a60");
        });
        Part(c, l => l.Box(1, 21, 14, 3, PaleWood));
        c.Px(4, 21, "cc463c").Px(6, 21, "3e7ac2").Px(8, 21, "f0c638");
        return c;
    }

    private static Canvas GrandfatherClock()
    {
        Canvas c = New(16, 32);
        Ramp walnut = new("48282c", "744430", "a46c40");
        Part(c, l => l.Box(4, 12, 8, 15, walnut));
        Part(c, l => l.Box(3, 26, 10, 5, walnut));
        Part(c, l => l.Ellipse(8, 5, 6, 4.5f, walnut.Mid).Rect(2, 5, 12, 8, walnut.Mid).Rect(2, 5, 1, 8, walnut.Light).Rect(13, 5, 1, 8, walnut.Dark).Rect(2, 12, 12, 1, walnut.Light).Line(4, 2, 7, 1, walnut.Light));
        Part(c, l => l.Ellipse(8, 7, 4.2f, 4.2f, Gold.Mid).Ellipse(8, 7, 3.2f, 3.2f, "f8f0dc"), 0.6f);
        c.Line(7, 7, 7, 5, "2b1a2c").Line(7, 7, 9, 7, "2b1a2c").Px(8, 4, "8c6c58").Px(8, 10, "8c6c58").Px(5, 7, "8c6c58").Px(10, 7, "8c6c58");
        c.Rect(6, 15, 4, 10, "2c1824").Rect(8, 15, 1, 6, Gold.Dark).Ellipse(8, 22, 2, 2, Gold.Mid).Px(7, 21, Gold.Light).Px(6, 16, Rgba.Hex("ffffff", 90)).Px(6, 17, Rgba.Hex("ffffff", 90));
        c.Px(7, 0, Gold.Mid).Px(8, 0, Gold.Light).Rect(6, 28, 4, 1, walnut.Dark);
        return c;
    }

    private static Canvas Piano()
    {
        Canvas c = New(16, 24);
        Ramp ebony = new("241c30", "40344c", "74647c");
        Part(c, l => l.Box(1, 4, 14, 18, ebony));
        Part(c, l => l.Box(0, 3, 16, 3, ebony));
        c.Rect(3, 7, 10, 1, ebony.Light).Rect(3, 8, 10, 5, ebony.Dark).Rect(4, 9, 8, 4, "f2ecdc").Rect(8, 9, 1, 4, "c2b8b4").Rect(5, 10, 2, 1, "8e8c98").Rect(10, 10, 2, 1, "8e8c98").Rect(5, 12, 2, 1, "8e8c98").Rect(10, 12, 2, 1, "8e8c98").Rect(3, 13, 10, 1, Gold.Mid);
        Part(c, l => l.Rect(0, 14, 16, 4, ebony.Mid).Rect(0, 14, 16, 1, ebony.Light).Rect(1, 15, 14, 2, "ffffff"));
        for (int x = 2; x < 15; x += 2)
        {
            c.Px(x, 16, "c2b8b4");
        }

        foreach (int x in new[] { 2, 4, 8, 10, 12 })
        {
            c.Px(x, 15, "2b1a2c");
        }

        Part(c, l => l.Rect(1, 18, 2, 5, ebony.Mid).Rect(13, 18, 2, 5, ebony.Mid));
        c.Px(7, 20, Gold.Light).Px(9, 20, Gold.Light);
        Part(c, l => l.Rect(11, 0, 2, 3, "c8443c").Rect(11, 0, 1, 3, "ee7a60"), 0.6f);
        c.Px(11, 0, "8ccc50").Px(12, 0, "e8869c");
        return c;
    }

    private static void Fishy(Canvas c, int x, int y, int facing, Rgba body, Rgba fin) => c.Rect(x, y, 3, 2, body).Px(x + 1, y - 1, fin).Px(x + 1 - (2 * facing), y, fin).Px(x + 1 - (2 * facing), y + 1, fin).Px(x + 1 + facing, y, "2b1a2c");

    private static Canvas Aquarium()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Box(1, 17, 14, 6, Wood));
        c.Rect(7, 18, 1, 4, Wood.Dark).Px(6, 20, Gold.Light).Px(9, 20, Gold.Light);
        Part(c, l =>
        {
            l.Rect(1, 4, 14, 13, "58b4dc").Rect(1, 4, 14, 2, "a4e4f4").Rect(1, 10, 14, 7, "3c94c8");
            l.Rect(1, 15, 14, 2, "d8ae74").Px(3, 15, "f2d6a2").Px(7, 16, "a67a4e").Px(12, 15, "f2d6a2");
            l.Line(3, 14, 2, 9, "4c9c3e").Line(4, 14, 4, 11, "8ccc50").Line(12, 14, 13, 8, "4c9c3e").Line(11, 14, 11, 12, "8ccc50");
            l.Ellipse(8, 15, 2, 1.5f, "8e8c98");
        });
        Fishy(c, 4, 8, 1, "f8943c", "ffd060");
        Fishy(c, 9, 11, -1, "fdea80", "e2862c");
        c.Px(10, 8, "ffffff").Px(11, 6, "d8f8ff").Px(2, 6, "ffffff").Line(2, 7, 2, 8, Rgba.Hex("ffffff", 140));
        Part(c, l => l.Box(0, 2, 16, 3, Iron));
        return c;
    }

    private static Canvas Globe()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Line(8, 15, 8, 20, Wood.Mid).Line(7, 16, 7, 20, Wood.Light).Line(7, 19, 3, 22, Wood.Mid).Line(8, 19, 12, 22, Wood.Dark).Rect(7, 20, 2, 3, Wood.Mid));
        Part(c, l => l.Ball(8, 9, 5.5f, 5.5f, new Ramp("2c5494", "3e84c8", "80c4ec")));
        Ramp land = new("3c7834", "5ca844", "a0d460");
        c.Poly(land.Mid, (5, 5), (8, 4), (9, 6), (7, 8), (5, 8)).Rect(5, 5, 2, 1, land.Light).Poly(land.Mid, (9, 9), (12, 8), (12, 11), (10, 13), (9, 11)).Rect(10, 11, 2, 1, land.Dark).Rect(4, 11, 2, 2, land.Dark).Px(11, 5, land.Mid);
        Part(c, l =>
        {
            for (float a = -1.15f; a < 2.0f; a += 0.1f)
            {
                l.Px((int)MathF.Floor(8 + (MathF.Cos(a) * 7)), (int)MathF.Floor(9 + (MathF.Sin(a) * 7)), Gold.Mid);
            }

            l.Line(8, 15, 10, 15, Gold.Mid);
        }, 0.6f);
        c.Px(10, 2, Gold.Light).Px(5, 6, "c8f08c");
        return c;
    }

    private static Canvas Banner()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(7, 3, 2, 27, Wood.Mid).Rect(7, 3, 1, 27, Wood.Light));
        Part(c, l => l.Box(4, 29, 8, 3, Stone));
        Part(c, l =>
        {
            l.Poly("3c64b0", (2, 5), (14, 5), (14, 25), (8, 20), (2, 25));
            l.Rect(2, 5, 2, 19, "5c8cd0").Rect(12, 5, 2, 19, "2c4484").Rect(2, 7, 12, 1, Gold.Mid);
            l.Line(2, 22, 8, 18, Gold.Mid).Line(8, 18, 13, 22, Gold.Mid);
            l.Poly(Gold.Mid, (8, 9), (9, 12), (12, 12), (10, 14), (11, 17), (8, 15), (5, 17), (6, 14), (4, 12), (7, 12)).Px(7, 11, Gold.Light).Rect(7, 13, 2, 2, Gold.Light);
        });
        Part(c, l => l.Rect(1, 3, 14, 2, Wood.Mid).Rect(1, 3, 14, 1, PaleWood.Light), 0.6f);
        Part(c, l => l.Ball(8, 2, 2, 2, Gold), 0.6f);
        return c;
    }

    private static void Furnishings()
    {
        Add("armchair", Armchair());
        Add("dining_table", DiningTable());
        Add("bookshelf", Bookshelf());
        Add("floor_lamp", FloorLamp());
        Add("red_rug", RedRug());
        Add("potted_fern", PottedFern());
        Add("easel", Easel());
        Add("grandfather_clock", GrandfatherClock());
        Add("piano", Piano());
        Add("aquarium", Aquarium());
        Add("globe", Globe());
        Add("banner", Banner());

        // The world sprites are taller than an icon, so each piece gets its own small drawing.
        Drawn("armchair", c =>
        {
            Ramp plush = new("2c5c4c", "3c8464", "6cb484");
            c.Ellipse(8, 5, 5, 4, plush.Mid).Rect(3, 5, 10, 7, plush.Mid).Line(5, 2, 7, 1, plush.Light);
            Part(c, l => l.Box(4, 9, 8, 3, plush));
            c.Rect(3, 12, 10, 2, plush.Dark).Rect(2, 14, 2, 1, Wood.Mid).Rect(12, 14, 2, 1, Wood.Mid);
            Part(c, l => l.Box(1, 7, 3, 7, plush), 0.6f);
            Part(c, l => l.Box(12, 7, 3, 7, plush), 0.6f);
        });
        Drawn("dining_table", c =>
        {
            c.Rect(2, 11, 2, 4, Wood.Mid).Rect(12, 11, 2, 4, Wood.Dark).Rect(1, 7, 14, 3, PaleWood.Mid).Rect(1, 7, 14, 1, PaleWood.Light).Rect(1, 10, 14, 1, Wood.Mid);
            c.Rect(5, 7, 6, 6, "f2ecdc").Rect(6, 7, 1, 6, "cc463c").Rect(9, 7, 1, 6, "cc463c");
            c.Rect(7, 4, 2, 4, "4888c0").Px(7, 5, "8cccf0").Rect(5, 2, 2, 2, "e8869c").Rect(7, 1, 2, 2, "fdea80").Rect(9, 2, 2, 2, "ffffff").Px(7, 3, "4c9c3e").Px(8, 3, "4c9c3e");
        });
        Drawn("bookshelf", c =>
        {
            c.Box(2, 1, 12, 14, new Ramp("4c2428", "783830", "a85c40")).Rect(3, 2, 10, 5, "2c1824").Rect(3, 8, 10, 5, "2c1824");
            string[] spines = ["c84c40", "e8b040", "4878b8", "58a050", "9060b0"];
            for (int x = 3; x < 13; x++)
            {
                if (x != 10)
                {
                    c.Rect(x, 3 + (x % 3 == 0 ? 1 : 0), 1, 4 - (x % 3 == 0 ? 1 : 0), spines[x % 5]);
                }

                if (x != 5)
                {
                    c.Rect(x, 9 + (x % 4 == 0 ? 1 : 0), 1, 4 - (x % 4 == 0 ? 1 : 0), spines[(x + 2) % 5]);
                }
            }
        });
        Drawn("floor_lamp", c =>
        {
            c.Rect(7, 7, 2, 7, Gold.Mid).Rect(7, 7, 1, 7, Gold.Light).Rect(4, 13, 8, 2, Gold.Mid).Rect(4, 13, 8, 1, Gold.Light);
            c.Poly("f4d488", (5, 1), (11, 1), (14, 8), (2, 8)).Poly("fff4c0", (6, 2), (8, 2), (6, 7), (4, 7)).Rect(2, 7, 12, 1, "b85c40").Rect(5, 1, 6, 1, "b85c40");
        });
        Drawn("red_rug", c =>
        {
            c.Poly("a83038", (3, 3), (13, 3), (15, 13), (1, 13)).Poly("e8b040", (4, 4), (12, 4), (14, 12), (2, 12)).Poly("b83c40", (5, 5), (11, 5), (12, 11), (4, 11));
            c.Poly("e8b040", (8, 6), (10, 8), (8, 10), (6, 8)).Px(7, 8, "f2ecdc").Px(8, 8, "f2ecdc");
            for (int x = 3; x < 14; x += 2)
            {
                c.Px(x, 2, "f2d6a2").Px(x - 1, 14, "d8ae74").Px(x + 1, 14, "d8ae74");
            }
        });
        Drawn("potted_fern", c =>
        {
            Ramp frond = new("2c6434", "48983c", "90cc50");
            foreach ((int x, int y) in new[] { (1, 6), (15, 6), (3, 2), (12, 2), (8, 1), (2, 10), (14, 10) })
            {
                c.Line(8, 10, (x + 8) / 2, y, frond.Mid).Line((x + 8) / 2, y, x, y + 1, frond.Light);
            }

            c.Ball(8, 7, 3, 3, frond);
            c.Poly("c86c40", (4, 11), (12, 11), (11, 15), (5, 15)).Rect(3, 10, 10, 2, "e89460").Line(10, 12, 10, 14, "984830");
        });
        Drawn("easel", c =>
        {
            c.Line(8, 0, 8, 12, Wood.Dark).Line(5, 9, 3, 15, Wood.Mid).Line(11, 9, 13, 15, Wood.Mid);
            c.Rect(2, 2, 12, 9, "f2ecdc").Rect(3, 3, 10, 4, "8cc8f0").Rect(3, 7, 10, 3, "6cac48").Poly("6c74a8", (3, 7), (6, 4), (9, 7)).Rect(10, 4, 2, 2, "fdea80").Px(10, 8, "e8869c");
            c.Rect(2, 11, 12, 1, PaleWood.Light).Rect(2, 12, 12, 1, Wood.Mid);
        });
        Drawn("grandfather_clock", c =>
        {
            Ramp walnut = new("48282c", "744430", "a46c40");
            c.Box(5, 7, 6, 6, walnut).Box(4, 12, 8, 3, walnut).Box(3, 1, 10, 8, walnut);
            c.Ellipse(8, 5, 3.5f, 3.5f, "f8f0dc").Line(7, 5, 7, 3, "2b1a2c").Line(7, 5, 9, 5, "2b1a2c").Px(7, 0, Gold.Light).Px(8, 0, Gold.Mid);
            c.Rect(7, 9, 2, 3, "2c1824").Rect(7, 10, 2, 2, Gold.Mid);
        });
        Drawn("piano", c =>
        {
            Ramp ebony = new("241c30", "40344c", "74647c");
            c.Box(2, 2, 12, 12, ebony).Box(1, 1, 14, 3, ebony).Rect(4, 5, 8, 3, "f2ecdc").Rect(8, 5, 1, 3, "c2b8b4").Rect(5, 6, 2, 1, "8e8c98").Rect(10, 6, 1, 1, "8e8c98").Rect(4, 8, 8, 1, Gold.Mid);
            c.Rect(1, 9, 14, 3, "ffffff").Rect(1, 9, 14, 1, ebony.Light);
            foreach (int x in new[] { 3, 5, 9, 11, 13 })
            {
                c.Px(x, 10, "2b1a2c");
            }

            c.Rect(5, 12, 6, 2, ebony.Dark).Rect(2, 14, 2, 1, ebony.Mid).Rect(12, 14, 2, 1, ebony.Mid);
        });
        Drawn("aquarium", c =>
        {
            c.Rect(2, 3, 12, 10, "58b4dc").Rect(2, 8, 12, 5, "3c94c8").Rect(2, 11, 12, 2, "d8ae74").Line(12, 10, 12, 6, "4c9c3e").Line(3, 10, 3, 8, "8ccc50");
            c.Rect(1, 2, 14, 2, Iron.Mid).Rect(1, 2, 14, 1, Iron.Light).Rect(1, 13, 14, 2, Wood.Mid).Rect(1, 13, 14, 1, PaleWood.Mid);
            Fishy(c, 6, 6, 1, "f8943c", "ffd060");
            c.Px(10, 5, "ffffff").Px(11, 4, "d8f8ff");
        });
        Drawn("globe", c =>
        {
            c.Rect(7, 11, 2, 3, Wood.Mid).Rect(4, 13, 8, 2, Wood.Mid).Rect(4, 13, 8, 1, PaleWood.Mid);
            c.Ball(7.5f, 6.5f, 5, 5, new Ramp("2c5494", "3e84c8", "80c4ec"));
            c.Poly("5ca844", (4, 3), (7, 2), (8, 5), (5, 6)).Poly("5ca844", (8, 7), (11, 6), (10, 10), (8, 9)).Px(4, 8, "3c7834").Px(4, 3, "a0d460");
            c.Line(11, 1, 13, 3, Gold.Light).Line(14, 4, 14, 8, Gold.Mid).Line(13, 9, 10, 12, Gold.Mid).Px(9, 12, Gold.Dark);
        });
        Drawn("banner", c =>
        {
            c.Rect(2, 1, 12, 2, Wood.Mid).Rect(2, 1, 12, 1, PaleWood.Light);
            c.Poly("3c64b0", (3, 3), (13, 3), (13, 15), (8, 11), (3, 15)).Rect(3, 3, 1, 11, "5c8cd0").Rect(12, 3, 1, 11, "2c4484").Rect(3, 4, 10, 1, Gold.Mid);
            c.Poly(Gold.Mid, (8, 5), (11, 8), (8, 11), (5, 8)).Rect(7, 7, 2, 2, Gold.Light);
        });
    }

    private static void Keepsakes()
    {
        Butterflies();
        Beetles();
        Fliers();
        Hoppers();
        HuntingGear();
        Add("shrine", Shrine(false));
        Add("shrine_lit", Shrine(true));
        Furnishings();
    }
}

// Wearable hats, the war gear and the fish pond with what comes out of it.
static partial class Art
{
    // Hat overlays are 16x20 with the skull top on row 7. The head is ten pixels wide (columns 3 to 12) and the eyes
    // are rows 12 and 13, so a hat hugs those columns, spreads at most two pixels past them and never reaches past row 10 over the face.
    private static Canvas Worn(Dictionary<char, Rgba> pal, int y, string[] rows, Action<Canvas>? extra = null)
    {
        Canvas c = New(16, 20).Stamp(0, y, pal, rows);
        extra?.Invoke(c);
        return c.Outline(0.76f);
    }

    // The icon is the front view cut out and centered, unless the hat needs its own.
    private static void Hat(string id, Canvas down, Canvas left, Canvas up, Canvas? icon = null)
    {
        Canvas sheet = New(64, 20);
        sheet.Blit(down, 0, 0).Blit(left, 16, 0).Blit(left.Flip(), 32, 0).Blit(up, 48, 0);
        Add($"hat_{id}", sheet);
        Add($"item_{id}", Centered(icon ?? down));
    }

    private static Canvas Centered(Canvas source)
    {
        List<(int X, int Y)> filled = [.. Enumerable.Range(0, source.W * source.H).Select(i => (X: i % source.W, Y: i / source.W)).Where(p => source.Get(p.X, p.Y).A > 0)];
        int left = filled.Min(p => p.X);
        int top = filled.Min(p => p.Y);
        int x = (16 - (filled.Max(p => p.X) - left + 1)) / 2;
        int y = (16 - (filled.Max(p => p.Y) - top + 1)) / 2;
        Canvas c = New(16, 16);
        foreach ((int px, int py) in filled)
        {
            c.Px(px - left + x, py - top + y, source.Get(px, py));
        }

        return c;
    }

    private static void Bloom(Canvas c, int x, int y, Rgba petal, Rgba heart) => c.Px(x - 1, y, petal).Px(x + 1, y, petal).Px(x, y - 1, petal).Px(x, y + 1, petal.Mix("5a3a60", 0.25f)).Px(x, y, heart);

    private static string Rw(int from, string body) => (new string('.', from) + body).PadRight(16, '.');

    private static string Rb(int from, int w, int l = 2, int d = 2, char light = 'L', char mid = 'M', char dark = 'D') => Rw(from, new string(light, l) + new string(mid, Math.Max(0, w - l - d)) + new string(dark, d));

    private static string Wide(string row)
    {
        int l = 0;
        while (l < 16 && row[l] == '.') { l++; }
        if (l == 16) { return row; }
        int r = 15;
        while (row[r] == '.') { r--; }
        if (r >= 15) { return row; }
        int m = (l + r) / 2;
        return row[..m] + row[m] + row[m..15];
    }

    private static string[] Side(params string[] rows) => [.. rows.Select(Wide)];

    private static Dictionary<char, Rgba> Tones(Rgba main, Rgba? trim = null, Rgba? accent = null)
    {
        Dictionary<char, Rgba> pal = new()
        {
            ['W'] = "fdf8ee", ['w'] = "e6dcc6", ['v'] = "b8ac98",
            ['K'] = "4a3a52", ['k'] = "2e2236",
            ['G'] = "fce47a", ['g'] = "e8aa2c", ['u'] = "a8701c",
            ['S'] = "d4dce8", ['s'] = "94a0b6", ['t'] = "5c6580",
            ['B'] = "a8dcfc", ['n'] = "5ca4dc", ['R'] = "e85848", ['r'] = "b8383c", ['q'] = "802838",
        };
        Ramp m = Ramp.Of(main);
        pal['L'] = m.Light; pal['M'] = m.Mid; pal['D'] = m.Dark;
        if (trim is Rgba t) { Ramp tr = Ramp.Of(t); pal['a'] = tr.Light; pal['b'] = tr.Mid; pal['c'] = tr.Dark; }
        if (accent is Rgba x) { Ramp xr = Ramp.Of(x); pal['X'] = xr.Light; pal['x'] = xr.Mid; pal['z'] = xr.Dark; }
        return pal;
    }

    // A hood draped over the head: a round dome with a brow shadow, an arched face opening that narrows toward the chin, and a cowl that flares out over the shoulders to a scalloped hem.
    private static string[] HoodFront()
        =>
        [
            Rw(5, "LLMMMD"), Rw(4, "LLMMMMMD"), Rw(3, "LLMMMMMMMD"), Rw(2, "LLLMMMMMMMDD"), Rw(2, "LLMMMMMMMMMD"), Rw(2, "LMMMMMMMMMDD"), Rw(3, "LMDDDDDDMD"),
            Rw(2, "LMD......DMD"), Rw(2, "LD........DD"), Rw(2, "LD........DD"), Rw(2, "LD........DD"), Rw(3, "LD......DM"), Rw(3, "LMD....DMD"),
            Rw(1, "LMMMMMMDMMMMMD"), Rw(2, "LMMMDMMMMDMD"),
        ];

    private static string[] HoodSide()
        =>
        [
            .. Side(Rb(5, 6, 2, 1), Rb(4, 8, 2, 2), Rb(2, 12, 3, 2), Rb(2, 12, 3, 2), Rb(2, 12, 3, 3), Rb(2, 12, 2, 3)), Rw(3, "LMDDDDDDDDMD"),
            Rw(3, "LMD.....MMMD"), Rw(3, "LD......MMMD"), Rw(3, "L.......MMMD"), Rw(3, "L.......MMMD"), Rw(3, "LD.....MMMMD"), Rw(3, "LMD...MMMMMD"),
            Rw(2, "LMMMMMMMMMMMD"), Rw(3, "LMMDMMMDMMD"),
        ];

    private static string[] HoodBack()
        =>
        [
            Rw(5, "LLMMMD"), Rw(4, "LLMMMMMD"), Rw(3, "LLMMMMMMMD"), Rw(2, "LLLMMMMMMMDD"), Rw(2, "LLMMMMDMMMMD"), Rw(2, "LMMMMMDMMMDD"), Rw(2, "LMMMMMDDMMMD"),
            Rw(2, "LMMMMDDMMMMD"), Rw(2, "LMMMMDDMMMMD"), Rw(2, "LMMMMDDMMMMD"), Rw(2, "LMMMMDDMMMMD"), Rw(3, "LMMMDDMMMD"), Rw(3, "LMMMDDMMMD"),
            Rw(1, "LMMMMMMDMMMMMD"), Rw(2, "LMMMDMMMMDMD"),
        ];

    private static void Hats()
    {
        Dictionary<char, Rgba> brown = Tones("a8683a", "6a4430");
        string[] cap = [Rw(6, "LLMM"), Rb(4, 8, 3, 1), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rb(3, 10, 1, 2), Rw(3, "cccccccccc")];
        Hat("carpenters_cap",
            Worn(brown, 3, [.. cap, Rw(4, "bbbbbbbb")], c => c.Px(13, 9, "e8869c").Px(13, 10, "fdea80")),
            Worn(brown, 3, [Rw(5, "LLMM"), Rb(4, 8, 3, 1), Rb(3, 11, 3, 2), Rb(3, 11, 2, 2), Rb(3, 11, 1, 2), Rw(2, "ccccccccccc"), Rw(0, "bbbbbbbbb")], c => c.Px(12, 9, "e8869c").Px(12, 10, "fdea80")),
            Worn(brown, 3, [.. cap, Rw(4, "bbbbbbbb")]));

        Dictionary<char, Rgba> straw = Tones("e8c458", "d0483c");
        string[] strawFront = [Rb(5, 6, 2, 1), Rb(4, 8), Rb(4, 8), Rw(4, "rrrrrrrq"), Rb(2, 12, 3, 2), Rb(2, 12, 0, 2, 'L', 'M', 'D'), Rw(3, "DDDDDDDDDD")];
        Hat("straw_hat",
            Worn(straw, 3, [.. strawFront.Take(3), Rw(4, "bbbbbbbc"), .. strawFront.Skip(4)]),
            Worn(straw, 3, [Rb(5, 6, 2, 1), Rb(4, 8), Rb(4, 8), Rw(4, "bbbbbbbbc"), Rb(1, 13, 3, 2), Rb(1, 13, 0, 2), Rw(2, "DDDDDDDDDDD")]),
            Worn(straw, 3, [.. strawFront.Take(3), Rw(4, "bbbbbbbc"), .. strawFront.Skip(4)]));

        Dictionary<char, Rgba> leather = Tones("b88850", "5c3a28");
        string[] rancherTop = [Rw(4, "LLM..MDD"), Rb(4, 8), Rb(4, 8)];
        Hat("rancher_hat",
            Worn(leather, 3, [.. rancherTop, Rw(2, "LMcccgccccMD"), Rb(2, 12, 3, 2), Rw(2, "MMMMMMMMMMMM"), Rw(4, "DDDDDDDD")]),
            Worn(leather, 3, [Rw(4, "LLM..MDD"), Rb(4, 9), Rb(4, 9), Rw(1, "LMcccccccMMD"), Rb(1, 13, 3, 2), Rw(1, "MMMMMMMMMMMMM"), Rw(2, "DDDDDDDDDDD")]),
            Worn(leather, 3, [.. rancherTop, Rw(2, "LMccccccccMD"), Rb(2, 12, 3, 2), Rw(2, "MMMMMMMMMMMM"), Rw(4, "DDDDDDDD")]));

        Dictionary<char, Rgba> felt = Tones("40384e", null, "d0483c");
        string[] stovepipe = [Rw(4, "LLLLMMMM"), Rb(4, 8, 1, 2), Rb(4, 8, 1, 2), Rb(4, 8, 1, 2), Rb(4, 8, 1, 2), Rb(4, 8, 1, 2), Rw(4, "Xxxxxxxz"), Rw(4, "xxxxxxzz"), Rb(2, 12, 2, 2)];
        Hat("top_hat",
            Worn(felt, 1, stovepipe),
            Worn(felt, 1, [Rw(4, "LLLLMMMMD"), Rb(4, 9, 1, 2), Rb(4, 9, 1, 2), Rb(4, 9, 1, 2), Rb(4, 9, 1, 2), Rb(4, 9, 1, 2), Rw(4, "Xxxxxxxxz"), Rw(4, "xxxxxxxzz"), Rb(1, 13, 2, 2)]),
            Worn(felt, 1, stovepipe));

        Dictionary<char, Rgba> velvet = Tones("6a3e9e", "f0c438", "f0c438");
        string[] witchBase = [Rb(4, 8), Rw(4, "bbbbbbbc"), Rb(2, 12, 3, 2), Rw(2, "MMMMMMMMMMMM"), Rw(3, "DDDDDDDDDD")];
        Hat("witch_hat",
            Worn(velvet, 0, [Rw(9, "LD"), Rw(8, "LMD"), Rw(7, "LMMD"), Rw(6, "LLMMD"), Rb(5, 6), .. witchBase], c => c.Px(7, 6, "fdea80").Px(8, 6, "fdea80")),
            Worn(velvet, 0, [Rw(9, "LD"), Rw(8, "LMD"), Rw(7, "LMMD"), Rw(6, "LLMMMD"), Rb(5, 7), Rb(4, 9), Rw(4, "bbbbbbbbc"), Rb(1, 13, 3, 2), Rw(1, "MMMMMMMMMMMMM"), Rw(2, "DDDDDDDDDDD")]),
            Worn(velvet, 0, [Rw(9, "LD"), Rw(8, "LMD"), Rw(7, "LMMD"), Rw(6, "LLMMD"), Rb(5, 6), .. witchBase]));

        Dictionary<char, Rgba> toque = Tones("f4f0e8");
        string[] puff = [Rb(5, 6, 2, 1, 'W', 'W', 'w'), Rb(3, 10, 3, 2, 'W', 'W', 'w'), Rb(2, 12, 3, 3, 'W', 'W', 'w'), Rb(2, 12, 3, 3, 'W', 'w', 'v'), Rb(2, 12, 2, 3, 'W', 'w', 'v'), Rb(3, 10, 2, 3, 'W', 'w', 'v'), Rw(3, "WwWwWwWwWv"), Rw(3, "WwWwWwWwwv"), Rw(3, "vvvvvvvvvv")];
        Hat("cook_toque", Worn(toque, 0, puff), Worn(toque, 0, puff), Worn(toque, 0, puff));

        Dictionary<char, Rgba> party = Tones("f070a4", "40bcd0", "f6c436");
        string[] cone = [Rw(7, "GG"), Rw(7, "Gg"), Rw(7, "LD"), Rw(6, "LMMD"), Rw(6, "abbc"), Rw(5, "abbbbc"), Rw(5, "LMMMMD"), Rw(4, "LMMMMMMD"), Rw(4, "XxxxxxxZ")];
        Hat("party_hat", Worn(party, 1, cone), Worn(party, 1, cone), Worn(party, 1, cone));

        Dictionary<char, Rgba> gold = Tones("e8b830", null, "d03c48");
        string[] ring = [Rw(3, "g..g..g..g"), Rw(3, "gg.gggg.gg"), Rw(3, "GxzxxxxzxG"), Rw(3, "GggggggggD"), Rw(3, "GgRgggBggD"), Rw(3, "uuuuuuuuuu")];
        Hat("crown", Worn(gold, 3, ring), Worn(gold, 3, ring), Worn(gold, 3, ring));
        Dictionary<char, Rgba> wool = Tones("d8783c", "f4f0e0");
        Hat("knit_cap",
            Worn(wool, 1, [Rw(6, "aabb"), Rw(6, "abbc"), Rb(5, 6, 2, 1), Rb(4, 8, 2, 2), Rb(3, 10, 3, 2), Rw(3, "LMDMLMDMMD"), Rw(2, "abababababab"), Rw(2, "bcbcbcbcbcbc")]),
            Worn(wool, 1, [Rw(6, "aabb"), Rw(6, "abbc"), .. Side(Rb(5, 6, 2, 1), Rb(4, 8, 2, 2), Rb(3, 10, 3, 2), Rw(3, "LMDMLMDMMD")), Rw(2, "abababababab"), Rw(2, "bcbcbcbcbcbc")]),
            Worn(wool, 1, [Rw(6, "aabb"), Rw(6, "abbc"), Rb(5, 6, 2, 1), Rb(4, 8, 2, 2), Rb(3, 10, 3, 2), Rw(3, "LMDMLMDMMD"), Rw(2, "abababababab"), Rw(2, "bcbcbcbcbcbc")]));

        Dictionary<char, Rgba> red = Tones("d0443c");
        string[] bandanaFront = [Rb(5, 6, 2, 1), Rb(4, 8), Rw(3, "LLMWMMMWMD"), Rw(3, "LMMMMWMMDD"), Rw(3, "LMWMMMMMMD"), Rw(3, "DDDDDDDDDD")];
        Hat("bandana",
            Worn(red, 4, bandanaFront, c => c.Stamp(11, 9, red, "DD", ".D", "D.")),
            Worn(red, 4, [.. Side(Rb(5, 6, 2, 1), Rb(4, 8), Rw(3, "LLMWMMMWMD"), Rw(3, "LMMMMWMMDD"), Rw(3, "LMWMMMMMMD")), Rw(3, "DDDDDDDDDDD")], c => c.Stamp(13, 9, red, "MD", "MM", ".D", "D.")),
            Worn(red, 4, [Rb(5, 6, 2, 1), Rb(4, 8), Rw(3, "LLMWMMMWMD"), Rw(3, "LMMMMWMMDD"), Rw(3, "LMWMMMMMMD"), Rw(3, "DDDDDDDDDD")], c => c.Stamp(6, 9, red, "LMMD", "MD.D", "D..D")));

        Dictionary<char, Rgba> relic = Tones("d8a838", null, "3cbc8c");
        string[] barrowFront = [Rw(7, "GD"), Rw(3, "g.g.GD.g.g"), Rw(3, "GggggggggD"), Rw(3, "GgggxXgggD"), Rw(3, "GgggxxgggD"), Rw(3, "GgggggggggD"), Rw(3, "uuuuuuuuuu")];
        Hat("barrow_crown",
            Worn(relic, 2, barrowFront),
            Worn(relic, 2, [Rw(8, "GD"), .. Side(Rw(3, "g.g.GD.g.g"), Rw(3, "GggggggggD"), Rw(3, "GggxXggggD"), Rw(3, "GgggxxgggD"), Rw(3, "GgggggggggD"), Rw(3, "uuuuuuuuuu"))]),
            Worn(relic, 2, [.. barrowFront.Take(3), Rw(3, "GggggggggD"), Rw(3, "GggggggggD"), Rw(3, "GggggggggD"), Rw(3, "uuuuuuuuuu")]));

        Dictionary<char, Rgba> towel = Tones("f6f2ea", "e8808c");
        string[] wrap = [Rb(5, 6, 3, 1), Rb(3, 10, 3, 3), Rb(3, 10, 2, 3), Rw(3, "aaaaaaaaab"), Rw(3, "bbbbbbbbbc"), Rw(3, "LLLLMMMMMD")];
        Hat("bath_towel", Worn(towel, 3, wrap), Worn(towel, 3, [.. Side(wrap[..3]), Rw(3, "aaaaaaaaaab"), Rw(3, "bbbbbbbbbbc"), Rw(3, "LLLLMMMMMMD")]), Worn(towel, 3, wrap));

        Dictionary<char, Rgba> fur = Tones("f8f4ec", "f4a0b8");
        Hat("bunny_ears",
            Worn(fur, 0, [Rw(5, "LM..ML"), Rw(4, "LMD..LMD"), Rw(4, "LaD..LaD"), Rw(4, "LbD..LbD"), Rw(4, "LbD..LbD"), Rw(4, "LMMMMMMD"), Rw(3, "LMMMMMMMMD"), Rw(3, "bbbbbbbbbb"), Rw(3, "bcbcbcbcbc")]),
            Worn(fur, 0, [Rw(6, "LM..LM"), Rw(6, "LMD.LMD"), Rw(6, "LaD.LaD"), Rw(6, "LbD.LbD"), Rw(6, "LbD.LbD"), Rw(5, "LMMMMMMD"), Rw(3, "LMMMMMMMMMD"), Rw(3, "bbbbbbbbbbb"), Rw(3, "bcbcbcbcbcb")]),
            Worn(fur, 0, [Rw(5, "LM..ML"), Rw(4, "LMD..LMD"), Rw(4, "LMD..LMD"), Rw(4, "LMD..LMD"), Rw(4, "LMD..LMD"), Rw(4, "LMMMMMMD"), Rw(3, "LMMMMMMMMD"), Rw(3, "bbbbbbbbbb"), Rw(3, "bcbcbcbcbc")]));

        Dictionary<char, Rgba> brass = Tones("d49a3c", null, "d03c48");
        string[] helmDome = [Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 3), Rb(3, 10, 2, 3), Rw(3, "uuuuuuuuuu")];
        Hat("champion_helm",
            Worn(brass, 0, [Rw(7, "Xx"), Rw(7, "Xx"), Rw(7, "Xz"), .. helmDome, Rw(3, "LM.uu..MD")]),
            Worn(brass, 0, [Rw(6, "XXXXx"), Rw(5, "Xxxxxxz"), Rw(5, "xxz"), .. Side(helmDome), Rw(3, "LM")]),
            Worn(brass, 0, [Rw(7, "Xx"), Rw(7, "Xx"), Rw(7, "Xz"), .. helmDome]));

        Dictionary<char, Rgba> hound = Tones("a8703c", "e83c4c", "f4a0b8");
        Hat("ear_band",
            Worn(hound, 4, [Rw(4, "abbbbbbc"), Rw(3, "abbbbbbbbc"), Rw(1, "LMMD......LMMD"), Rw(1, "LMXD......LXMD"), Rw(1, "LMXD......LXMD"), Rw(1, "LMXD......LXMD"), Rw(1, "LMD........LMD"), Rw(1, "MD..........MD")]),
            Worn(hound, 4, [Rw(4, "abbbbbbbc"), Rw(3, "abbbbbbbbbc"), Rw(6, "LMMD"), Rw(6, "LMXD"), Rw(6, "LMXD"), Rw(7, "LMD"), Rw(7, "MD")]),
            Worn(hound, 4, [Rw(4, "abbbbbbc"), Rw(3, "abbbbbbbbc"), Rw(1, "LMMD......LMMD"), Rw(1, "LMMD......LMMD"), Rw(1, "LMMD......LMMD"), Rw(1, "LMMD......LMMD"), Rw(1, "LMD........LMD"), Rw(1, "MD..........MD")]));

        Dictionary<char, Rgba> plumed = Tones("f0e8d4", "8c7c60", "3cac60");
        string[] softcap = [Rb(5, 6, 2, 1, 'W', 'w', 'v'), Rb(4, 8, 3, 2, 'W', 'w', 'v'), Rb(3, 10, 3, 3, 'W', 'w', 'v'), Rb(3, 10, 2, 3, 'W', 'w', 'v'), Rw(3, "bbbbbbbbbc")];
        Hat("feathered_cap",
            Worn(plumed, 4, softcap, c => c.Stamp(0, 0, plumed, "..............X.", ".............Xx.", "............Xxz.", "...........Xxz..", "..........Xxz...", "...........xz...")),
            Worn(plumed, 4, [.. Side(softcap)], c => c.Stamp(0, 0, plumed, "..............X.", ".............Xx.", "............Xxz.", "...........Xxz..", "..........Xxz...", "...........xz...")),
            Worn(plumed, 4, softcap, c => c.Stamp(0, 0, plumed, "..............X.", ".............Xx.", "............Xxz.", "...........Xxz..", "..........Xxz...", "...........xz...")));

        Dictionary<char, Rgba> khaki = Tones("c4b078", "4c7c8c");
        string[] bucketTop = [Rb(5, 6, 2, 1), Rb(4, 8), Rb(4, 8), Rb(3, 10, 2, 2), Rw(3, "bbbbbbbbbc")];
        Hat("fishing_hat",
            Worn(khaki, 3, [.. bucketTop, Rb(2, 12, 3, 2), Rw(3, "MMMMMMMMMD"), Rw(4, "DDDDDDDD")], c => c.Px(11, 5, "ee7a60").Px(12, 6, "cc463c").Px(12, 7, "f8f4ea").Px(12, 8, "bcbac4")),
            Worn(khaki, 3, [.. Side(bucketTop), Rb(1, 13, 3, 2), Rw(2, "MMMMMMMMMMD"), Rw(3, "DDDDDDDDD")], c => c.Px(11, 5, "ee7a60").Px(11, 6, "cc463c").Px(11, 7, "f8f4ea").Px(11, 8, "bcbac4")),
            Worn(khaki, 3, [.. bucketTop, Rb(2, 12, 3, 2), Rw(3, "MMMMMMMMMD"), Rw(4, "DDDDDDDD")]));

        Dictionary<char, Rgba> vine = Tones("58a844");
        Hat("flower_crown",
            Worn(vine, 6, [Rw(3, "MLMMLMMLMM"), Rw(3, "DM......MD")], c => { Bloom(c, 4, 6, "f8a0bc", "fdea80"); Bloom(c, 8, 5, "ffffff", "f0a830"); Bloom(c, 11, 6, "b890e8", "fdea80"); c.Px(6, 6, "ee6c60").Px(13, 8, "8ccc50"); }),
            Worn(vine, 6, [Rw(3, "MLMMLMMLMMM"), Rw(3, "DM.........D")], c => { Bloom(c, 5, 6, "ffffff", "f0a830"); Bloom(c, 9, 5, "f8a0bc", "fdea80"); Bloom(c, 12, 6, "b890e8", "fdea80"); }),
            Worn(vine, 6, [Rw(3, "MLMMLMMLMM"), Rw(3, "DMLMMLMMMD")], c => { Bloom(c, 5, 6, "b890e8", "fdea80"); Bloom(c, 10, 6, "f8a0bc", "fdea80"); c.Px(8, 4, "ffffff"); }));

        Dictionary<char, Rgba> goggles = Tones("7c4c2c");
        Hat("forge_goggles",
            Worn(goggles, 7, [Rw(3, "LMMMMMMMMD"), Rw(4, "gg....gg"), Rw(2, "MgSsguugSsgM"), Rw(4, "gu....gu")]),
            Worn(goggles, 7, [Rw(3, "LMMMMMMMMMD"), Rw(3, "gg"), Rw(3, "gSsgMMMMMMD"), Rw(3, "gu")]),
            Worn(goggles, 7, [Rw(3, "LMMMMMMMMD"), Rw(3, "MMMMMMMMMD"), Rw(6, "uggu"), Rw(3, "MMMMMMMMMD")]),
            Centered(Worn(goggles, 7, [Rw(4, "gg....gg"), Rw(2, "MgSsguugSsgM"), Rw(4, "gu....gu")])));

        Dictionary<char, Rgba> frog = Tones("6cbc40", null, "f0e090");
        string[] frogDome = [Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rb(3, 10, 1, 3), Rw(3, "XXXXXXXXXx")];
        Hat("frog_hat",
            Worn(frog, 2, [Rw(4, "LM....ML"), Rw(3, "LWkM..LkWM"), Rw(3, "LWWM..LWWM"), .. frogDome], c => c.Px(5, 7, "f08090").Px(6, 7, "f08090").Px(9, 7, "f08090").Px(10, 7, "f08090")),
            Worn(frog, 2, [Rw(3, "LM....LM"), Rw(3, "kWM...kWM"), Rw(3, "WWM...WWM"), .. Side(frogDome)]),
            Worn(frog, 2, [Rw(4, "LM....ML"), Rw(3, "LMMM..MMMD"), Rw(3, "LMMM..MMMD"), .. frogDome.Take(3), Rw(3, "DDDDDDDDDD")]));

        Dictionary<char, Rgba> steel = Tones("9aa6bc", null, "f4ecd8");
        Hat("horned_helm",
            Worn(steel, 1, [Rw(1, "X............z"), Rw(1, "Xx..........xz"), Rw(1, "Xx..........xz"), Rw(2, "XxSSSsssstxz"), Rw(2, "xSSSSsssssttz"), Rw(3, "LLMMMMMMDD"), Rw(3, "tttttttttt"), Rw(3, "LMtMMMMtMD"), Rw(3, "ttttttttt")]),
            Worn(steel, 1, [Rw(2, "X"), Rw(2, "Xx"), Rw(2, "Xx"), Rw(3, "xXSSSsssstt"), Rw(3, "xSSSSssssstt"), Rw(3, "LLMMMMMMDDD"), Rw(3, "ttttttttttt"), Rw(3, "LMtMMMMtMDD")]),
            Worn(steel, 1, [Rw(1, "X............z"), Rw(1, "Xx..........xz"), Rw(1, "Xx..........xz"), Rw(2, "XxSSSsssstxz"), Rw(2, "xSSSSsssssttz"), Rw(3, "LLMMMMMMDD"), Rw(3, "tttttttttt"), Rw(3, "LMMMMMMMMD"), Rw(3, "ttttttttt")]));

        Dictionary<char, Rgba> navy = Tones("2c4c74", "20283c", "f0c438");
        Hat("keeper_cap",
            Worn(navy, 3, [Rb(4, 8, 3, 1), Rb(2, 12, 3, 2), Rb(2, 12, 2, 3), Rw(3, "bbbxXbbbbb"), Rw(4, "bbbbbbbb"), Rw(4, "cccccccc")]),
            Worn(navy, 3, [Rb(4, 9, 3, 1), Rb(2, 13, 3, 2), Rb(2, 13, 2, 3), Rw(3, "bbbbbbbbbbb"), Rw(0, "bbbbbbb"), Rw(0, "cccc")]),
            Worn(navy, 3, [Rb(4, 8, 3, 1), Rb(2, 12, 3, 2), Rb(2, 12, 2, 3), Rw(3, "bbbbbbbbbb"), Rw(4, "cccccccc")]));

        Dictionary<char, Rgba> hardhat = Tones("f0c030");
        string[] hat3 = [Rw(6, "LLMM"), Rb(4, 8, 3, 2), Rw(3, "LLMSWWSMMD"), Rw(3, "LMMsWWsMDD"), Rw(3, "LMMMttMMDD"), Rb(3, 10, 2, 3), Rb(2, 12, 2, 3)];
        Hat("lamp_helmet",
            Worn(hardhat, 3, hat3),
            Worn(hardhat, 3, [Rw(6, "LLMM"), Rw(4, "LLLMMMMD"), Rw(2, "SWLMMMMMMMD"), Rw(2, "sWMMMMMMMMDD"), Rw(2, "ttMMMMMMMMDD"), Rw(3, "LMMMMMMMMDD"), Rw(1, "LLLLMMMMMMMMD")]),
            Worn(hardhat, 3, [Rw(6, "LLMM"), Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rb(3, 10, 2, 3), Rb(3, 10, 2, 3), Rb(2, 12, 2, 3)]));

        Dictionary<char, Rgba> lanternFelt = Tones("c83c3c", null, "e8b830");
        string[] bearer = [Rb(5, 6, 2, 1), Rb(4, 8), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rb(3, 10, 2, 3), Rw(2, "XXXXXXXXXXxz"), Rw(2, "xxxxxxxxxxzz")];
        Action<Canvas> dangle = c => c.Px(14, 7, "3c3c48").Px(14, 8, "3c3c48").Rect(13, 9, 2, 3, "e0402e").Px(14, 10, "fdea80").Px(13, 9, "f87c44");
        Hat("lantern_hat", Worn(lanternFelt, 3, bearer, dangle), Worn(lanternFelt, 3, [.. Side(bearer)], dangle), Worn(lanternFelt, 3, bearer, dangle));

        Dictionary<char, Rgba> maitre = Tones("c0383c", "20202c", "e8b830");
        Hat("maitre_cap",
            Worn(maitre, 3, [Rw(4, "LLLLMMMM"), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rb(3, 10, 2, 3), Rw(3, "XXXxxxxxxz"), Rw(4, "bbbbbbbb")]),
            Worn(maitre, 3, [Rw(4, "LLLLMMMMM"), Rb(3, 11, 3, 2), Rb(3, 11, 2, 2), Rb(3, 11, 2, 3), Rw(3, "XXXxxxxxxxz"), Rw(0, "bbbbbbbbb")]),
            Worn(maitre, 3, [Rw(4, "LLLLMMMM"), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rb(3, 10, 2, 3), Rw(3, "XXXxxxxxxz"), Rw(3, "bbbbbbbbbb")]));

        Dictionary<char, Rgba> magenta = Tones("b83c7c", "70c4b4", "f4f0e0");
        string[] robin = [Rw(9, "LMD"), Rw(5, "LLMMMMMDD"), Rb(4, 9, 3, 2), Rb(3, 10, 2, 3), Rw(3, "abbbbbbbbc")];
        Hat("minstrel_cap",
            Worn(magenta, 3, robin, c => c.Stamp(0, 0, magenta, "............X...", "...........Xx...", "..........Xxz...", ".........xzz....")),
            Worn(magenta, 3, [Rw(9, "LMD"), .. Side(robin.Skip(1).ToArray())], c => c.Stamp(0, 0, magenta, "............X...", "...........Xx...", "..........Xxz...", ".........xzz....")),
            Worn(magenta, 3, robin, c => c.Stamp(0, 0, magenta, "............X...", "...........Xx...", "..........Xxz...", ".........xzz....")));

        Dictionary<char, Rgba> oil = Tones("f0c030", "7c4c14", "d8483c");
        Hat("oilskin_hat",
            Worn(oil, 3, [Rb(5, 6, 2, 1), Rb(4, 8), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rw(3, "bbbbbbbbbc"), Rb(2, 12, 3, 2), Rw(4, "DDDDDDDD")]),
            Worn(oil, 3, [.. Side(Rb(5, 6, 2, 1), Rb(4, 8), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rw(3, "bbbbbbbbbc")), Rw(0, "LLLLMMMMMMMMMMMM"), Rw(10, "MMDDDD"), Rw(11, "MMDD"), Rw(11, "MDD")]),
            Worn(oil, 3, [Rb(5, 6, 2, 1), Rb(4, 8), Rb(3, 10, 3, 2), Rb(3, 10, 2, 2), Rw(3, "bbbbbbbbbc"), Rb(2, 12, 3, 2), Rb(2, 12, 2, 3), Rb(2, 12, 2, 3), Rw(3, "DDDDDDDDDD")]));

        Dictionary<char, Rgba> tar = Tones("3c3448", "e8b830");
        string[] tricorn = [Rw(2, "LM..LLMM..MD"), Rw(2, "LLLLLLMMMMDD"), Rw(2, "XLLLLLMMMMMx"), Rw(2, "xLLLLMMMMMDx"), Rw(3, "XxXxXxXxXx"), Rw(4, "DDDDDDDD")];
        Hat("pirate_hat",
            Worn(tar, 3, tricorn, c => c.Px(7, 5, "f4f0e0").Px(8, 5, "f4f0e0").Px(7, 6, "2e2236").Px(8, 6, "f4f0e0")),
            Worn(tar, 3, [Rw(1, "LM...LLMM..MD"), Rw(1, "LLLLLLLMMMMMDD"), Rw(1, "XLLLLLLMMMMMMx"), Rw(1, "xLLLLLMMMMMMDx"), Rw(2, "XxXxXxXxXxXx"), Rw(3, "DDDDDDDDDD")], c => c.Px(5, 5, "f4f0e0").Px(5, 6, "f4f0e0")),
            Worn(tar, 3, tricorn));

        Dictionary<char, Rgba> propeller = Tones("e04040", "3e7ac2", "f0c030");
        string[] panels = [Rw(5, "LMxxab"), Rw(4, "LMMxxxab"), Rw(3, "LMMMxxxxabc"), Rw(3, "LMMDxxxxabc"), Rw(3, "LMMDxxxxabc"), Rw(3, "DDDDzzzzcc"), Rw(3, "cccccccccc")];
        Hat("propeller_cap",
            Worn(propeller, 1, [Rw(3, "LLLL..abbb"), Rw(7, "uu"), .. panels]),
            Worn(propeller, 1, [Rw(3, "LLLLabbbb"), Rw(7, "uu"), .. Side(panels)]),
            Worn(propeller, 1, [Rw(3, "abbb..LLLL"), Rw(7, "uu"), .. panels]));

        Dictionary<char, Rgba> gown = Tones("3c3858", null, "f0c438");
        Hat("scholar_hat",
            Worn(gown, 2, [Rw(4, "LLLLLLLL"), Rw(2, "LLLLLLLLLLLM"), Rw(2, "DDDDDDDDDDDD"), Rb(4, 8, 3, 2), Rb(3, 10, 2, 3), Rw(3, "DDDDDDDDDD")], c => c.Px(7, 1, "fdea80").Line(8, 1, 12, 2, "f0c438").Line(13, 3, 13, 6, "f0c438").Rect(12, 7, 3, 2, "bc8a28").Px(13, 7, "fdea80")),
            Worn(gown, 2, [Rw(2, "LLLLLLLLLLLM"), Rw(2, "DDDDDDDDDDDD"), .. Side(Rb(4, 8, 3, 2), Rb(3, 10, 2, 3), Rw(3, "DDDDDDDDDD"))], c => c.Px(8, 1, "fdea80").Line(9, 1, 12, 3, "f0c438").Line(12, 4, 12, 6, "f0c438").Rect(11, 7, 2, 2, "bc8a28").Px(11, 7, "fdea80")),
            Worn(gown, 2, [Rw(4, "LLLLLLLL"), Rw(2, "LLLLLLLLLLLM"), Rw(2, "DDDDDDDDDDDD"), Rb(4, 8, 3, 2), Rb(3, 10, 2, 3), Rw(3, "DDDDDDDDDD")], c => c.Line(7, 1, 3, 2, "f0c438").Line(2, 3, 2, 6, "f0c438").Rect(1, 7, 3, 2, "bc8a28").Px(2, 7, "fdea80")));

        Dictionary<char, Rgba> silk = Tones("ac3c74", "e0a028", "46c4c0");
        string[] wound = [Rb(5, 6, 3, 1), Rb(4, 8, 3, 2), Rw(3, "LLMMDMMMDD"), Rw(2, "LLMDMMLMMMDD"), Rw(2, "LMMMLMMDMMDD"), Rw(2, "LMDMMMMMLMDD"), Rw(3, "DDMMDDMMDD"), Rw(3, "DDDDDDDDDD")];
        Hat("silk_turban",
            Worn(silk, 2, wound, c => c.Px(7, 6, "fcec80").Px(8, 6, "e0a028").Px(7, 7, "46c4c0").Px(8, 7, "aef4e4").Px(7, 1, "f4f0e0").Px(8, 0, "f4f0e0").Px(8, 1, "d8d0c0")),
            Worn(silk, 2, [.. Side(wound)], c => c.Px(4, 6, "fcec80").Px(4, 7, "46c4c0").Px(8, 1, "f4f0e0").Px(9, 0, "f4f0e0")),
            Worn(silk, 2, wound, c => c.Px(7, 1, "f4f0e0").Px(8, 0, "f4f0e0").Px(8, 1, "d8d0c0")));

        Dictionary<char, Rgba> char1 = Tones("8c5a38", "6c4a30", "3a3238");
        string[] scorched = [Rw(6, "LLMM"), Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 3), Rw(2, "ggSSgggSSggg"), Rw(3, "uuuuuuuuuu")];
        Hat("singed_cap",
            Worn(char1, 3, scorched, c => c.Px(6, 3, "3a3238").Px(9, 4, "3a3238").Px(5, 5, "3a3238").Px(10, 6, "4a4044")),
            Worn(char1, 3, [Rw(5, "LLMM"), .. Side(Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 3)), Rw(1, "ggSSggggggggg"), Rw(2, "uuuuuuuuuuu")], c => c.Px(6, 3, "3a3238").Px(10, 4, "3a3238")),
            Worn(char1, 3, [Rw(6, "LLMM"), Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 3), Rw(3, "bbbbbbbbbb"), Rw(3, "uuuuuuuuuu")], c => c.Px(7, 3, "3a3238").Px(9, 5, "3a3238")));

        Dictionary<char, Rgba> slimeCap = Tones("52c45c");
        string[] goo = [Rw(7, "WW"), Rb(5, 6, 3, 1), Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 3), Rb(3, 10, 1, 3), Rw(3, "DD.MD..MDD"), Rw(3, "D.......MD")];
        Hat("slime_cap",
            Worn(slimeCap, 1, goo, c => c.Px(5, 4, "e4fcc4").Px(5, 5, "e4fcc4").Px(6, 4, "a4ec78")),
            Worn(slimeCap, 1, [Rw(7, "WW"), .. Side(goo.Skip(1).ToArray())], c => c.Px(5, 4, "e4fcc4").Px(5, 5, "e4fcc4")),
            Worn(slimeCap, 1, [Rw(7, "WW"), Rb(5, 6, 3, 1), Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rb(3, 10, 2, 3), Rb(3, 10, 1, 3), Rw(3, "DDMMDMMMDD"), Rw(3, "D..MD..MDD")], c => c.Px(5, 4, "e4fcc4").Px(5, 5, "e4fcc4")));

        Dictionary<char, Rgba> stars = Tones("34347c", "e8b434", "fce678");
        string[] wizard = [Rw(9, "LD"), Rw(7, "LLMD"), Rw(6, "LLMMD"), Rw(5, "LLMMMMD"), Rw(4, "LLMMMMMD"), Rw(3, "LLMMMMMMDD"), Rw(3, "bbbbbbbbbc"), Rw(2, "LLLLMMMMMMDD"), Rw(3, "DDDDDDDDDD")];
        Hat("stargazer_hat",
            Worn(stars, 1, wizard, c => c.Px(8, 5, "fce678").Px(7, 6, "fce678").Px(8, 6, "ffffff").Px(9, 6, "fce678").Px(8, 7, "fce678")),
            Worn(stars, 1, [Rw(10, "LD"), .. Side(wizard.Skip(1).ToArray())], c => c.Px(7, 6, "fce678").Px(6, 7, "fce678").Px(7, 7, "ffffff").Px(8, 7, "fce678").Px(7, 8, "fce678")),
            Worn(stars, 1, wizard));

        Dictionary<char, Rgba> linen = Tones("ecd89c", "d8483c");
        string[] flopTop = [Rb(5, 6, 3, 1), Rb(4, 8, 3, 2), Rb(3, 10, 3, 2), Rw(3, "bbbbbbbbbc"), Rb(1, 14, 4, 2), Rw(2, "MMMMMMMMMMMM"), Rw(4, "DDDDDDDD")];
        Hat("sun_hat",
            Worn(linen, 3, flopTop),
            Worn(linen, 3, [.. Side(flopTop[..4]), Rb(0, 15, 4, 2), Rw(1, "MMMMMMMMMMMMMM"), Rw(3, "DDDDDDDDDDD")]),
            Worn(linen, 3, flopTop));

        Dictionary<char, Rgba> plum = Tones("6c5c8c", "e8d878", "f0c438");
        string[] beret = [Rw(7, "LL"), Rb(4, 8, 3, 2), Rb(2, 12, 4, 2), Rb(2, 12, 3, 3), Rb(2, 12, 2, 3), Rw(3, "abababababab"), Rw(3, "bcbcbcbcbc")];
        Hat("tailor_cap",
            Worn(plum, 2, beret, c => c.Px(7, 2, "f0c438")),
            Worn(plum, 2, [Rw(8, "LL"), .. Side(beret.Skip(1).ToArray())], c => c.Px(8, 2, "f0c438")),
            Worn(plum, 2, beret));

        Dictionary<char, Rgba> straw2 = Tones("ecd89c", "98783c", "f8ecc0");
        string[] cone2 = [Rw(7, "XL"), Rw(6, "LMMD"), Rw(5, "LMbMMD"), Rw(4, "LMMMbMMD"), Rw(3, "LMbMMMbMMD"), Rw(2, "LMMMbMMMbMMD"), Rw(2, "MMbMMMbMMMbD"), Rw(2, "bbbbbbbbbbbb")];
        Hat("bamboo_hat", Worn(straw2, 2, cone2), Worn(straw2, 2, cone2), Worn(straw2, 2, cone2));

        Dictionary<char, Rgba> moss = Tones("54844c", "a8b868", "e8c040");
        Hat("warden_hood", Worn(moss, 3, HoodFront(), c => c.Px(7, 17, "e8c040").Px(8, 17, "fce678")), Worn(moss, 3, HoodSide()), Worn(moss, 3, HoodBack()));

        Dictionary<char, Rgba> bat = Tones("4c3468", "e08cb0", "f8f4ec");
        Action<Canvas> bearsEars = c => c.Stamp(0, 0, bat, "...L........D...", "...LM......MD...", "...LbM....Mb D..".Replace(" ", ""), "...LbMM..MMbD...");
        Hat("bat_hood",
            Worn(bat, 3, HoodFront(), c => { bearsEars(c); c.Px(5, 10, "f8f4ec").Px(10, 10, "f8f4ec"); }),
            Worn(bat, 3, HoodSide(), c => c.Stamp(0, 0, bat, "......L...L.....", "......LM..LM....", "......LbM.LbM...", ".....LbMMLbMM...")),
            Worn(bat, 3, HoodBack(), bearsEars));

        Dictionary<char, Rgba> veil = Tones("f4e8cc", "3cb0a8", "e8b434");
        string[] veilDome = [Rb(5, 6, 2, 1), Rb(4, 8, 2, 2), Rb(2, 12, 3, 2), Rb(2, 12, 3, 2), Rw(2, "abbbbbbbbbbc"), Rw(2, "LMDDDDDDDDMD")];
        Hat("sun_veil",
            Worn(veil, 3, [.. veilDome, .. HoodFront().Skip(7)], c => c.Px(3, 17, "e8b434").Px(12, 17, "e8b434").Px(7, 8, "e8b434")),
            Worn(veil, 3, [.. Side(veilDome[..5]), Rw(3, "LM"), .. HoodSide().Skip(7)], c => c.Px(13, 17, "e8b434")),
            Worn(veil, 3, [.. veilDome[..5], .. HoodBack().Skip(5)], c => c.Px(3, 17, "e8b434").Px(12, 17, "e8b434")));

        Dictionary<char, Rgba> bone = Tones("f4ecd8", "7c4c34");
        string[] skullFront = [Rb(5, 6, 2, 1), Rb(4, 8, 3, 2), Rw(4, "LkkMMkkD"), Rw(4, "LkkMMkkD"), Rw(4, "LMMkkMMD"), Rw(5, "LkMkMD"), Rw(3, "bbbbbbbbbb")];
        Hat("skull_mask",
            Worn(bone, 2, skullFront),
            Worn(bone, 2, [Rb(5, 6, 2, 1), .. Side(Rb(4, 8, 3, 2)), Rw(4, "LkkMMMMMD"), Rw(4, "LkkMMMMMD"), Rw(4, "LMMkMMMMD"), Rw(5, "LkMkMMD"), Rw(3, "bbbbbbbbbbb")]),
            Worn(bone, 2, [Rb(5, 6, 2, 1), Rb(4, 8, 3, 2), Rb(4, 8, 3, 2), Rb(4, 8, 2, 3), Rb(4, 8, 2, 3), Rw(5, "LMMMMD"), Rw(3, "bbbbbbbbbb"), Rw(5, "bb..bb"), Rw(5, "b....b")]));

    }

    private static Canvas FishPond()
    {
        Canvas c = New(16, 16);
        Part(c, l => l.Ellipse(8, 10, 7.5f, 5, Stone.Dark).Rect(1, 7, 14, 4, Stone.Dark).Ellipse(8, 7.5f, 7.5f, 5.5f, Stone.Mid));
        c.Ellipse(8, 7.5f, 5.8f, 4, "2c4a7c").Ellipse(8, 8.2f, 5.6f, 3.3f, "3f86c4");
        c.Px(3, 4, Stone.Light).Px(4, 3, Stone.Light).Px(5, 3, Stone.Light).Px(6, 2, Stone.Light).Px(7, 2, Stone.Light).Px(1, 7, Stone.Light).Px(2, 5, Stone.Light);
        c.Px(8, 2, Stone.Dark).Px(8, 3, Stone.Dark).Px(13, 5, Stone.Dark).Px(14, 6, Stone.Dark).Px(2, 10, Stone.Dark).Px(3, 11, Stone.Dark).Px(12, 11, Stone.Dark).Px(8, 11, Stone.Dark).Px(8, 12, Stone.Dark);
        c.Px(4, 13, Stone.Mid).Px(11, 13, Stone.Mid).Px(8, 14, Stone.Mid);

        // The fish shadow, nose to the right, and ripples around it.
        c.Rect(7, 7, 4, 3, "234a84").Px(11, 8, "234a84").Px(6, 8, "234a84").Px(5, 8, "234a84").Px(4, 7, "234a84").Px(4, 9, "234a84").Px(8, 6, "2c5c9c").Px(8, 10, "2c5c9c").Px(10, 8, "9ed4f0");
        c.Line(9, 5, 11, 5, "9ed4f0").Line(4, 10, 5, 10, "6cb0de").Px(12, 8, "6cb0de");
        return c;
    }

    private static void Roe(string fish, string eggs, string lid) => Drawn($"roe_{fish}", c =>
    {
        Ramp egg = Ramp.Of(eggs);
        Ramp cap = Ramp.Of(lid);
        c.Rect(3, 5, 10, 9, "c8e0ec").Rect(4, 14, 8, 1, "98b4cc").Rect(3, 5, 1, 9, "e8f6fc").Rect(12, 5, 1, 9, "98b4cc");
        c.Box(4, 1, 8, 3, cap).Rect(5, 4, 6, 1, "98b4cc");
        foreach ((int x, int y) in new[] { (6, 6), (9, 6), (4, 8), (7, 8), (10, 8), (5, 10), (8, 10), (4, 12), (7, 12), (10, 12) })
        {
            c.Rect(x, y, 2, 2, egg.Mid).Px(x, y, egg.Light.Mix("ffffff", 0.4f)).Px(x + 1, y + 1, egg.Dark);
        }
    });

    private static void PondGoods()
    {
        Add("fish_pond", FishPond());
        Add("item_fish_pond", FishPond());

        Roe("sunfish", "f4ac30", "48b0c0");
        Roe("carp", "c4a454", "7c6430");
        Roe("trout", "f09068", "5c7458");
        Roe("salmon", "f05c34", "6c7c90");
        Roe("catfish", "a49cac", "4c4660");
        Roe("bass", "8cb448", "3c6038");
        Roe("eel", "c8c070", "44542c");
        Roe("icefish", "b8e8f8", "4890d0");
        Roe("cave_fish", "ecc4d0", "845c80");
        Roe("legend_fish", "fcd030", "e8443c");
        Roe("pike", "c4e070", "c8782c");
        Roe("perch", "ecc038", "e4503c");
        Roe("glowfish", "5cf4c4", "a850d8");
        Roe("sardine", "c4d4e4", "3c5878");
        Roe("mackerel", "54b4c8", "14304c");
        Roe("tuna", "7084c4", "f4c430");
        Roe("pufferfish", "f4e488", "e89030");
        Roe("octopus", "dc5468", "6c1c4c");
        Roe("snapper", "fc8874", "ac2c3c");
        Roe("char", "ec7430", "4c6460");
        Roe("golden_trout", "ffe050", "c4304c");
        Roe("sturgeon", "50485c", "bcb09c");

        // A flat tin of black eggs with its lid leaning behind.
        Drawn("caviar", c =>
        {
            c.Ellipse(8, 5, 6, 3.5f, Gold.Mid).Ellipse(8, 5, 4.5f, 2.3f, "34588c").Rect(6, 4, 4, 1, "f2ecdc");
            Part(c, l => l.Ellipse(8, 11.5f, 7, 3.5f, Gold.Dark).Rect(1, 9, 14, 3, Gold.Dark).Ellipse(8, 9.5f, 7, 3.8f, Gold.Light));
            c.Ellipse(8, 9.5f, 5.5f, 2.7f, "2c2434");
            foreach ((int x, int y) in new[] { (4, 9), (6, 8), (6, 10), (8, 9), (10, 8), (10, 10), (12, 9), (8, 11) })
            {
                c.Px(x, y, "8c849c").Px(x + 1, y, "443c54");
            }
        });

        // Two rolls and a salmon nigiri on a wooden board.
        Drawn("sushi", c =>
        {
            c.Rect(1, 12, 14, 2, PaleWood.Mid).Rect(1, 12, 14, 1, PaleWood.Light).Rect(2, 14, 2, 1, Wood.Mid).Rect(12, 14, 2, 1, Wood.Mid);
            foreach ((int x, int y, Rgba filling) in new[] { (4, 8, Rgba.Hex("f05c34")), (11, 8, Rgba.Hex("6cb444")) })
            {
                Part(c, l => l.Ellipse(x, y + 1.5f, 3.2f, 2.5f, "24382c").Ellipse(x, y, 3.2f, 2.5f, "34503c"), 0.6f);
                c.Ellipse(x, y, 2.3f, 1.7f, "ffffff").Rect(x - 1, y - 1, 2, 2, filling);
            }

            Part(c, l => l.Ellipse(8, 4.5f, 4.5f, 2.2f, "f2ecdc").Rect(4, 4, 8, 2, "f2ecdc"), 0.6f);
            Part(c, l => l.Poly("f47c54", (3, 3), (6, 1), (13, 2), (13, 4), (4, 5)).Line(6, 2, 5, 4, "ffc4a8").Line(9, 2, 8, 4, "ffc4a8").Line(12, 2, 11, 4, "ffc4a8"), 0.6f);
        });

        Drawn("caviar_toast", c =>
        {
            c.Poly("b47434", (1, 7), (8, 2), (15, 7), (15, 9), (8, 14), (1, 9)).Poly("ecc078", (3, 7), (8, 3), (13, 7), (8, 11)).Line(1, 9, 8, 13, "8c5428").Line(8, 13, 14, 9, "8c5428");
            c.Ellipse(8, 7, 4, 2.6f, "fff8e4");
            foreach ((int x, int y) in new[] { (5, 6), (8, 5), (7, 7), (10, 6), (9, 8) })
            {
                c.Rect(x, y, 2, 1, "342c44").Px(x, y, "948ca8");
            }

            c.Line(11, 4, 12, 2, "4c9c3e").Px(11, 2, "8ccc50").Px(13, 3, "8ccc50");
        });

        Item("spear",
            "...........ESS",
            ".........EESSs",
            "........ESSSs.",
            "........SSSs..",
            ".......rrss...",
            "......rWqq....",
            "......Wv.q....",
            ".....Wv.......",
            "....Wv........",
            "...Wv.........",
            "..Wv..........",
            ".Wv...........",
            "Wv............",
            "v.............");
        Item("war_hammer",
            "........SS....",
            ".......SSSS...",
            "......SSsssS..",
            ".......ssussS.",
            "........sssssS",
            ".......Wvssstt",
            "......Wv.sstt.",
            ".....Wv...tt..",
            "....Wv........",
            "...Wv.........",
            "..rq..........",
            ".rq...........",
            "uy............",
            "..............");
    }

    private static void Wardrobe()
    {
        Hats();
        PondGoods();
    }
}

// The marsh: its ground and scenery, what lives and grows there, and the goods that came with it.
static partial class Art
{
    private static Canvas Mud(string name, bool tufts)
    {
        Random rng = Seeded(name);
        Rgba soil = "6c5438";
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, soil);
        Mottle(c, rng, soil, 0.08f, 4);
        Speckle(c, rng, "644c36", 34);
        Speckle(c, rng, "755c3e", 26);
        (int X, int Y, int W)[] pools = tufts ? [(10, 3, 4)] : [(2, 4, 5), (11, 11, 3)];
        foreach ((int x, int y, int w) in pools)
        {
            for (int k = 0; k < w; k++)
            {
                c.Wrap(x + k, y, "5c4834");
                if (k > 0 && k < w - 1)
                {
                    c.Wrap(x + k, y - 1, "624c36");
                    c.Wrap(x + k, y + 1, "7c6444");
                }
            }

            c.Wrap(x + 1, y, "807c68");
        }

        (int X, int Y)[] lumps = tufts ? [(3, 3), (13, 9), (8, 14)] : [(12, 3), (5, 8), (3, 14), (14, 15)];
        foreach ((int x, int y) in lumps)
        {
            c.Wrap(x, y, "806a48");
            c.Wrap(x + 1, y, "786042");
            c.Wrap(x, y + 1, "58432f");
            c.Wrap(x + 1, y + 1, "58432f");
        }

        if (tufts)
        {
            foreach ((int x, int y) in new[] { (7, 8), (13, 14) })
            {
                c.Wrap(x, y, "546c34");
                c.Wrap(x, y - 1, "7c9440");
                c.Wrap(x + 1, y + 1, "546c34");
                c.Wrap(x + 2, y, "546c34");
                c.Wrap(x + 2, y - 1, "7c9440");
            }
        }

        return c;
    }

    private static Canvas Willow()
    {
        Random rng = Seeded("tree_willow");
        Ramp leaf = new("2e5c3a", "4e9448", "8ccc5c");
        Canvas c = New(48, 80);
        Trunk(c, 30);

        // Hanging fronds: the outer ones fall longest, leaving the trunk in view.
        void Frond(Canvas l, int x, int top, int bottom, Rgba tone, Rgba tip)
        {
            int lean = x < 24 ? -1 : 1;
            for (int y = top; y <= bottom; y++)
            {
                int dx = lean * ((Math.Min(y, bottom - 5) - top) / 12);
                l.Px(x + dx, y, tone);
                if ((y + x) % 3 == 0 && y < bottom - 1)
                {
                    l.Px(x + dx + lean, y + 1, tone);
                }

                if ((y + x) % 4 == 1)
                {
                    l.Px(x + dx, y, tip);
                }
            }
        }

        Part(c, l =>
        {
            foreach ((int x, int top, int bottom) in new[] { (5, 26, 58), (9, 30, 52), (14, 30, 48), (33, 30, 49), (38, 30, 53), (42, 26, 59), (19, 32, 40), (28, 32, 41) })
            {
                Frond(l, x, top, bottom, leaf.Dark, leaf.Mid);
                Frond(l, x + 1, top, bottom - 4, leaf.Dark, leaf.Dark);
                Frond(l, x + 2, top, bottom - 8, leaf.Dark, leaf.Mid);
            }
        }, 0.55f);

        (float X, float Y, float Rx, float Ry)[] blobs = [(24, 15, 17, 13), (11, 24, 10, 10), (37, 24, 10, 10), (24, 26, 17, 10)];
        c.Blit(Crown(48, 80, blobs, leaf, rng, 3f).Outline(0.6f), 0, 0);

        // Front fronds drape over the crown's lower edge.
        foreach ((int x, int top, int bottom) in new[] { (4, 22, 52), (8, 30, 46), (12, 28, 55), (17, 34, 44), (31, 33, 46), (35, 28, 54), (40, 26, 48), (44, 22, 51) })
        {
            Part(c, l =>
            {
                Frond(l, x, top, bottom, leaf.Mid, leaf.Light);
                Frond(l, x + 1, top, bottom - 5, leaf.Mid, leaf.Mid);
            }, 0.5f);
        }

        return c;
    }

    private static Canvas Reeds()
    {
        Canvas c = New(16, 32);
        Ramp blade = new("3c6434", "66903c", "a0bc58");
        Part(c, l =>
        {
            foreach ((int x0, int x1, int y) in new[] { (4, 1, 13), (6, 4, 6), (9, 12, 8), (11, 15, 15), (8, 8, 3), (5, 2, 21), (11, 14, 22) })
            {
                int mid = (x0 + x1) / 2;
                l.Line(x0, 30, mid, (30 + y) / 2, blade.Mid).Line(mid, (30 + y) / 2, x1, y, blade.Mid);
                l.Line(x0 + 1, 30, mid + 1, (30 + y) / 2, blade.Dark);
                l.Px(x1, y, blade.Light).Line(mid, (30 + y) / 2, x1, y + 1, blade.Light);
            }
        }, 0.6f);
        foreach ((int x, int top) in new[] { (3, 8), (10, 3), (13, 11) })
        {
            Part(c, l => l.Line(x, top + 6, x < 8 ? x + 2 : x - 2, 30, blade.Light).Rect(x - 1, top, 2, 6, "8c5430").Rect(x - 1, top, 1, 5, "b87c44").Px(x - 1, top - 1, "d8c070").Px(x - 1, top - 2, "d8c070"), 0.6f);
        }

        Part(c, l =>
        {
            foreach ((int x, int tip, int y) in new[] { (6, 3, 19), (8, 10, 17), (10, 13, 24), (5, 1, 26), (8, 6, 22) })
            {
                l.Line(x, 30, tip, y, blade.Mid).Px(tip, y, blade.Light);
            }

            l.Rect(3, 30, 10, 2, blade.Dark).Rect(5, 29, 6, 1, blade.Mid);
        }, 0.6f);
        return c;
    }

    // Rotted planks sagging into black water, with snapped posts and boards thrown across the way.
    private static Canvas Boardwalk()
    {
        Canvas c = New(48, 32);
        Ramp rot = new("4c3830", "7c6048", "a48c64");
        Ramp wet = new("34282c", "58443c", "7c6450");
        Part(c, l =>
        {
            l.Ellipse(24, 17, 23, 13.5f, "34443c").Ellipse(23, 18, 20, 11, "283834");
            foreach ((int x, int y, int n) in new[] { (3, 17, 5), (40, 12, 5), (37, 26, 6), (6, 25, 4), (20, 15, 5), (24, 27, 4) })
            {
                l.Rect(x, y, n, 1, "5c7c74");
            }
        }, 0.5f);

        void Plank(params (int X, int Y)[] points) => Part(c, l => l.Poly(rot.Mid, points).Line(points[0].X, points[0].Y, points[1].X, points[1].Y, rot.Light).Line(points[3].X, points[3].Y - 1, points[2].X, points[2].Y - 1, rot.Dark), 0.65f);
        void Sunk(params (int X, int Y)[] points) => Part(c, l => l.Poly(wet.Mid, points).Line(points[0].X, points[0].Y, points[1].X, points[1].Y, wet.Light), 0.55f);

        // The walk itself: sound boards at either end, broken and drowned ones between.
        Plank((9, 0), (39, 0), (39, 5), (9, 5));
        Plank((8, 6), (22, 7), (20, 11), (8, 10));
        Plank((28, 7), (40, 6), (40, 10), (26, 11));
        Sunk((11, 13), (27, 16), (26, 19), (11, 17));
        Sunk((30, 15), (39, 13), (39, 17), (32, 19));
        Sunk((9, 21), (18, 20), (20, 24), (9, 25));
        Plank((8, 27), (23, 28), (22, 32), (8, 31));
        Plank((26, 28), (40, 26), (40, 31), (26, 32));
        foreach ((int x, int y) in new[] { (12, 2), (36, 2), (11, 8), (36, 8), (12, 29), (36, 28), (19, 3), (28, 2) })
        {
            c.Px(x, y, "2c2028").Px(x + 1, y, rot.Light);
        }

        // Moss creeps over the rot.
        Ramp moss = new("3c6c30", "5c9434", "98c448");
        c.Ball(32, 3, 4, 1.8f, moss).Ball(11, 7, 2.5f, 1.5f, moss).Ball(37, 29, 3, 1.5f, moss).Ball(14, 22, 3, 1.5f, moss);

        // A broken board jammed upright and another lying across the gap.
        Part(c, l => l.Poly(rot.Mid, (17, 22), (20, 8), (22, 11), (23, 7), (25, 10), (24, 23)).Line(18, 21, 20, 9, rot.Light).Line(23, 22, 24, 11, rot.Dark).Line(21, 14, 21, 19, rot.Dark));
        Part(c, l => l.Poly(rot.Mid, (13, 19), (38, 20), (35, 22), (37, 23), (13, 24)).Line(13, 19, 37, 20, rot.Light).Line(13, 23, 35, 22, rot.Dark).Px(17, 21, rot.Dark).Px(29, 21, rot.Dark));

        void Post(int x, int y, int h) => Part(c, l => l.Rect(x, y, 4, h, wet.Mid).Rect(x, y, 1, h, wet.Light).Rect(x + 3, y, 1, h, wet.Dark).Px(x, y - 1, rot.Light).Px(x + 2, y - 1, rot.Mid).Rect(x, y, 4, 1, rot.Light));
        Post(5, 2, 8);
        Post(39, 1, 9);
        Post(4, 21, 7);
        Post(40, 18, 10);

        // Lily pads and reeds close off the sides.
        Part(c, l => l.Ellipse(33, 25, 3.5f, 2, "5c9434").Line(33, 25, 36, 24, "283834").Px(31, 24, "98c448"), 0.55f);
        Part(c, l => l.Ellipse(5, 15, 3, 1.8f, "5c9434").Line(5, 15, 8, 15, "283834").Px(3, 14, "98c448"), 0.55f);
        Part(c, l =>
        {
            foreach ((int x, int y, int tip) in new[] { (2, 18, 8), (45, 20, 7), (43, 21, 11), (4, 19, 12) })
            {
                l.Line(x, y, x < 24 ? x - 1 : x + 1, tip, "66903c").Px(x < 24 ? x - 1 : x + 1, tip, "a0bc58");
            }
        }, 0.6f);
        return c;
    }

    private static void MarshForage()
    {
        Item("cattail",
            "...A......A...",
            "...a......a...",
            "..LLv....LLv..",
            "..LWv.A..LWv..",
            "..LLv.a..LLv..",
            "..LLvLLv.LLv..",
            "..LLvLWv.lvv..",
            "...g.LLv..g...",
            "...g.LLv.g..G.",
            ".G..gLvv.g.Gg.",
            ".gG.g.g.g.Gf..",
            "..gG.gggggf...",
            "...ggfgffff...",
            ".....ffff.....");
        Item("lotus",
            "..............",
            "......JJ......",
            "......Jj......",
            "...J.JJjj.J...",
            "..JJjJJjjJjj..",
            "..jJjjJjJjjq..",
            "JJ.jJJjjJjq.jj",
            "jJJjjJYYjjjjjq",
            ".jjjjjyujjjqq.",
            "..qjjjjjjjqq..",
            ".GGGgqqqqgggf.",
            "GGGggggggggggf",
            ".fggggggggfff.",
            "...ffffffff...");
        Item("bog_myrtle",
            "........pO....",
            ".......pOop...",
            "....G..oOp.G..",
            "...Ggf.pp.Ggf.",
            "...gff.w.Ggf..",
            "....ffgwggf...",
            ".pO..gGwff....",
            "pOop..Gwf..G..",
            "oOpGg.gwg.Ggf.",
            ".ppggfGwfGgf..",
            "...ffggwggf...",
            "......gwff....",
            "......wv......",
            ".....wv.......");
    }

    private static void MarshFish()
    {
        Dictionary<char, Rgba> Colors(Rgba belly, Rgba body, Rgba back, Rgba fin, Rgba mark) => With(('1', belly), ('2', body), ('3', back), ('4', fin), ('5', mark));
        Item("mudfish", Colors("d8c498", "8c6c48", "584030", "74503c", "3c2c24"),
            "..............",
            "..............",
            "..............",
            "..............",
            ".....4444444..",
            "44..33333333..",
            "442325232523..",
            ".42222222222k2",
            ".4222522522222",
            "442111111111.5",
            "44..111111..5.",
            ".....4....4...",
            "..............",
            "..............");
        Item("koi", Colors("fffcf0", "f8f0e4", "f46c24", "f8a04c", "e03c20"),
            "..............",
            "..............",
            "..............",
            "......444.....",
            "44...33355....",
            "444.335522355.",
            ".4425552225k55",
            "..425522222222",
            ".4422221552222",
            "444.11155111.4",
            "44....44..44..",
            "..............",
            "..............",
            "..............");
        Item("snakehead", Colors("e4dcac", "7c7c3c", "484c28", "a07c34", "242414"),
            "..............",
            "..............",
            "..............",
            "..............",
            "...44444444...",
            "4..3333333333.",
            "44325532553323",
            ".4255225522k23",
            ".4225522552222",
            "44211111111EEE",
            "4....1111.111.",
            "....44444.....",
            "..............",
            "..............");
        foreach (string fish in new[] { "mudfish", "koi", "snakehead" })
        {
            SmokedFish(fish);
        }

        Roe("mudfish", "b48c5c", "5c4430");
        Roe("koi", "fc8430", "e8e0d4");
        Roe("snakehead", "a4ac3c", "3c3c24");
    }

    private static void MarshInsects()
    {
        Rgba dark = "2b1a2c";
        Rgba glass = Rgba.Hex("d4f4fc");
        Rgba vein = "98c8e4";
        Ramp blue = new("2450a8", "3c8cf0", "a4dcff");
        Critter("damselfly", (c, f) =>
        {
            c.Rect(1, 10, 9, 2, blue.Mid).Rect(1, 10, 9, 1, blue.Light).Rect(3, 10, 1, 2, "1c2858").Rect(6, 10, 1, 2, "1c2858");
            c.Ball(10.5f, 10, 2.2f, 2, blue).Ball(13, 9, 2, 2, blue);
        }, (c, f) =>
        {
            c.Px(14, 8, dark).Px(13, 8, "ffffff").Px(10, 12, dark).Px(9, 13, dark).Px(12, 12, dark).Px(12, 13 - f, dark);
            if (f == 0)
            {
                c.Line(9, 8, 3, 3, glass).Line(9, 9, 3, 4, vein).Line(10, 8, 6, 2, glass).Line(11, 8, 7, 2, vein);
            }
            else
            {
                c.Line(9, 9, 2, 7, glass).Line(9, 8, 2, 6, vein).Line(10, 8, 4, 4, glass).Line(10, 7, 4, 3, vein);
            }
        });
        Specimen("damselfly", c =>
        {
            c.Poly(glass, (9, 6), (2, 1), (1, 3), (8, 8)).Poly(vein, (10, 7), (3, 6), (2, 8), (9, 9));
        }, c =>
        {
            c.Line(2, 2, 8, 6, vein);
            Part(c, l =>
            {
                l.Line(1, 14, 9, 8, blue.Mid).Line(2, 14, 10, 8, blue.Dark).Px(1, 14, "1c2858").Px(4, 12, "1c2858").Px(7, 10, "1c2858").Px(3, 12, blue.Light).Px(6, 10, blue.Light);
                l.Ball(10.5f, 7, 2.4f, 2.2f, blue).Ball(13, 5, 2.4f, 2.4f, blue);
            });
            c.Px(13, 4, "ffffff").Px(14, 5, dark).Line(10, 10, 10, 13, dark).Line(12, 8, 14, 11, dark).Px(14, 2, dark).Px(15, 1, dark);
        });

        Ramp shell = new("30242c", "584450", "8c7480");
        Critter("water_strider", (c, f) =>
        {
            c.Ball(8, 9.5f, 4, 1.8f, shell).Ball(12, 9, 1.8f, 1.7f, shell);
        }, (c, f) =>
        {
            c.Px(12, 8, "f2ecdc").Line(13, 8, 15, 6, dark).Line(6, 9, 10, 9, shell.Light);
            c.Line(11, 10, 14, 12, dark).Px(14, 13, dark);
            c.Line(9, 11, 11 - (f * 2), 13, dark).Line(11 - (f * 2), 13, 13 - (f * 3), 14, dark);
            c.Line(7, 11, 4 + (f * 2), 13, dark).Line(4 + (f * 2), 13, 1 + (f * 3), 14, dark);
            c.Line(5, 9, 2, 7 + f, dark).Line(2, 7 + f, 0, 12, dark);
            foreach (int x in new[] { 14, 13 - (f * 3), 1 + (f * 3), 0 })
            {
                c.Px(x - 1, 15, vein).Px(x, 15, glass).Px(x + 1, 15, vein);
            }
        });
        Specimen("water_strider", c =>
        {
            c.Ellipse(8, 12, 7.5f, 3.2f, "5ca4d4").Ellipse(8, 11.5f, 6, 2.4f, "78bce4");
        }, c =>
        {
            c.Line(9, 6, 14, 5, dark).Line(14, 5, 15, 11, dark).Line(10, 8, 12, 11, dark).Line(12, 11, 14, 13, dark);
            c.Line(6, 9, 4, 12, dark).Line(4, 12, 2, 13, dark).Line(5, 7, 1, 7, dark).Line(1, 7, 0, 11, dark);
            c.Line(8, 9, 8, 13, dark).Line(8, 6, 6, 2, dark).Line(6, 2, 3, 2, dark);
            Part(c, l => l.Ball(7.5f, 7.5f, 4, 2.6f, shell).Ball(11, 5.5f, 2.2f, 2.2f, shell));
            c.Line(5, 8, 9, 6, shell.Light).Px(11, 5, "f2ecdc").Line(12, 4, 14, 1, dark).Line(10, 3, 10, 1, dark);
            c.Px(1, 14, "ffffff").Px(14, 14, "ffffff");
        });
    }

    // A squat, warty bog toad facing right; the second frame swells its throat and lifts it off its haunches.
    private static void Toad(Canvas c, int f)
    {
        Ramp skin = new("3c4c24", "6c7c34", "a4ac50");
        Ramp belly = new("a48c54", "d8c47c", "f4e8ac");
        Part(c, l => l.Ball(5.5f, 12, 4.5f, 3.5f, skin).Rect(2, 14, 7, 2, skin.Dark));
        Part(c, l =>
        {
            l.Ball(11, 9.5f - f, 8.5f, 5.5f, skin);
            l.Ball(17, 8.5f - f, 5.5f, 4.5f, skin);
            l.Ball(14, 4.5f - f, 2.5f, 2.5f, skin);
            l.Ball(19.5f, 4.5f - f, 2.5f, 2.5f, skin);
        });
        Part(c, l => l.Ball(17, 12 - (f * 0.5f), 5 + f, 2.6f + (f * 0.6f), belly), 0.55f);
        Part(c, l => l.Rect(15, 12, 3, 3, skin.Mid).Rect(14, 15, 6, 1, skin.Mid).Rect(15, 12, 1, 3, skin.Light), 0.65f);
        c.Line(14, 9 - f, 21, 9 - f, "2c1c20").Px(22, 8 - f, "2c1c20").Px(13, 8 - f, "2c1c20");
        foreach ((int x, int y) in new[] { (5, 7), (8, 5), (10, 8), (7, 10), (3, 11), (12, 6) })
        {
            c.Px(x, y - f, skin.Light).Px(x + 1, y + 1 - f, skin.Dark);
        }

        c.Rect(14, 3 - f, 2, 2, "f8c830").Rect(19, 3 - f, 2, 2, "f8c830").Px(15, 3 - f, "1c0c14").Px(15, 4 - f, "1c0c14").Px(20, 3 - f, "1c0c14").Px(20, 4 - f, "1c0c14").Px(21, 6 - f, "2c3418");
        c.Outline();
    }

    // A giant mosquito in profile, needle first.
    private static void Mosquito(Canvas c, int f)
    {
        Ramp body = new("342430", "5c4450", "8c6c70");
        Rgba leg = "2b1a2c";
        int b = f;
        c.Line(8, 9 + b, 5, 12 + b, leg).Line(5, 12 + b, 4, 15, leg).Line(9, 9 + b, 9 - f, 12 + b, leg).Line(9 - f, 12 + b, 8 - f, 15, leg).Line(10, 9 + b, 12, 12 + b, leg).Line(12, 12 + b, 11, 15, leg);
        Part(c, l => l.Poly(body.Mid, (7, 7 + b), (8, 10 + b), (3, 13 + b), (1, 13 + b), (2, 10 + b)).Line(3, 10 + b, 5, 12 + b, "d8c4a0").Line(5, 9 + b, 7, 10 + b, "d8c4a0"));
        Part(c, l => l.Ball(9, 8 + b, 2.8f, 2.6f, body));
        Part(c, l => l.Ball(12, 7 + b, 2.4f, 2.4f, body), 0.6f);
        c.Rect(12, 6 + b, 2, 2, "e83c3c").Px(12, 6 + b, "ffa090");
        c.Line(13, 9 + b, 15, 13 + b, "c43c40").Px(15, 14 + b, "ff7060").Line(13, 5 + b, 15, 3 + b, leg);
        void Wing(float x, float y, float rx, float ry) => Part(c, l => l.Ellipse(x, y, rx, ry, "c8e8f4").Ellipse(x - 0.4f, y - 0.4f, rx * 0.5f, ry * 0.5f, "f4ffff"), 0.4f);
        if (f == 0)
        {
            Wing(5.5f, 4, 4.5f, 2);
            Wing(8.5f, 3.5f, 2, 3.2f);
        }
        else
        {
            Wing(4, 7, 4.5f, 1.6f);
            Wing(6, 5, 3.2f, 1.8f);
        }
    }

    private static void MarshEnemies()
    {
        Add("enemy_toad", Frames(24, 16, Toad));
        Add("enemy_mosquito", Frames(16, 16, Mosquito));
        Drawn("toad_skin", c =>
        {
            Ramp skin = new("3c4c24", "6c7c34", "a4ac50");
            c.Poly(skin.Mid, (3, 2), (6, 4), (10, 4), (13, 2), (14, 4), (12, 7), (12, 10), (15, 13), (13, 14), (10, 12), (6, 12), (3, 14), (1, 13), (4, 10), (4, 7), (2, 4));
            c.Line(3, 3, 5, 5, skin.Light).Line(5, 5, 5, 10, skin.Light).Line(8, 5, 8, 11, "d8c47c");
            foreach ((int x, int y) in new[] { (6, 6), (10, 5), (10, 9), (6, 10), (11, 11), (3, 12) })
            {
                c.Px(x, y, "c4c060").Px(x + 1, y + 1, skin.Dark);
            }
        });
    }

    private static void Goat(Canvas c, int f)
    {
        Ramp coat = new("a48468", "dcc4a0", "f8ecd4");
        Rgba patch = "8c5834";
        Rgba hoof = "3c2830";
        int a = f;
        foreach ((int x, int lean, Rgba tone) in new[] { (4, -a, coat.Dark), (13, -a, coat.Dark), (7, a, coat.Mid), (15, a, coat.Mid) })
        {
            c.Line(x, 12, x + lean, 18, tone).Line(x + 1, 12, x + 1 + lean, 18, tone).Rect(x + lean, 18, 2, 1, hoof);
        }

        Part(c, l => l.Poly(coat.Mid, (3, 10), (1, 5), (3, 5), (6, 8)));
        Part(c, l =>
        {
            l.Ball(10, 11, 7.5f, 4, coat);
            l.Ellipse(7, 9, 3.5f, 2.2f, patch);
        });
        Part(c, l =>
        {
            l.Poly(coat.Mid, (13, 10), (15, 5 + a), (19, 5 + a), (18, 11));
            l.Ball(17.5f, 6.5f + a, 3.2f, 3, coat);
            l.Rect(18, 7 + a, 5, 3, coat.Mid).Rect(18, 7 + a, 5, 1, coat.Light).Px(22, 8 + a, "6c3438");
        });
        Part(c, l => l.Poly("c8a46c", (16, 4 + a), (14, 1 + a), (11, 1 + a), (10, 3 + a), (13, 2 + a), (15, 5 + a)).Line(13, 1 + a, 15, 3 + a, "f0d8a0"), 0.6f);
        Part(c, l => l.Poly(patch, (15, 5 + a), (12, 7 + a), (13, 8 + a), (16, 7 + a)), 0.55f);
        c.Rect(19, 5 + a, 1, 2, "1c101c").Px(19, 5 + a, "f4b830");
        c.Line(19, 10 + a, 19, 12 + a, coat.Light).Px(20, 10 + a, coat.Mid);
        c.Outline();
    }

    private static void Pig(Canvas c, int f)
    {
        Ramp skin = new("c4707c", "f09ca4", "fcc8c4");
        Rgba hoof = "6c3c44";
        int a = f;
        foreach ((int x, int lean, Rgba tone) in new[] { (4, -a, skin.Dark), (13, -a, skin.Dark), (7, a, skin.Mid), (15, a, skin.Mid) })
        {
            c.Line(x, 14, x + lean, 18, tone).Line(x + 1, 14, x + 1 + lean, 18, tone).Rect(x + lean, 18, 2, 1, hoof);
        }

        c.Px(2, 9, skin.Mid).Px(1, 8, skin.Mid).Px(1, 7, skin.Mid).Px(2, 6 + a, skin.Mid).Px(3, 7 + a, skin.Mid);
        Part(c, l => l.Ball(10, 11.5f, 8.5f, 5.2f, skin));
        Part(c, l => l.Ball(17, 10.5f + a, 4.5f, 4.5f, skin));
        Part(c, l => l.Rect(20, 10 + a, 3, 4, "f8b0b0").Rect(20, 10 + a, 3, 1, "ffd4cc").Px(21, 11 + a, "8c3c4c").Px(21, 13 + a, "8c3c4c"), 0.6f);
        Part(c, l => l.Poly(skin.Mid, (14, 8 + a), (15, 4 + a), (19, 6 + a), (18, 9 + a)).Line(15, 6 + a, 17, 7 + a, skin.Dark).Px(15, 4 + a, skin.Light), 0.65f);
        c.Rect(18, 9 + a, 1, 2, "1c101c").Px(18, 9 + a, "5c3040");
        c.Ellipse(7, 10, 2, 1.5f, "d88088").Px(11, 13, "d88088").Px(12, 13, "d88088");
        c.Outline();
    }

    private static void Rabbit(Canvas c, int f)
    {
        Ramp fur = new("b0a0ac", "ece4e0", "ffffff");
        int a = f;
        Part(c, l => l.Ball(3.5f, 10 - a, 2, 2, fur));
        Part(c, l =>
        {
            l.Ball(7, 11 - a, 4.5f, 3.5f, fur);
            l.Ball(5.5f, 12 - a, 3, 2.8f, fur);
        });
        Part(c, l => l.Rect(4 - a, 14, 4, 1, fur.Mid).Rect(10 + a, 13, 2, 2, fur.Mid).Px(11 + a, 14, fur.Light), 0.6f);
        Part(c, l =>
        {
            l.Poly(fur.Dark, (8, 6 - a), (6, 1 - a + a), (8, 1), (11, 6 - a));
        }, 0.6f);
        Part(c, l => l.Ball(11, 8.5f - a, 3.2f, 3, fur));
        Part(c, l => l.Rect(10, 1, 3, 6 - a, fur.Mid).Rect(10, 1, 1, 6 - a, fur.Light).Rect(11, 2, 1, 4 - a, "f4a0ac"), 0.6f);
        c.Px(12, 7 - a, "2b1a2c").Px(12, 8 - a, "2b1a2c").Px(14, 9 - a, "e87890").Px(11, 10 - a, "f8c0c4");
        c.Outline();
    }

    private static void MarshRanch()
    {
        Add("animal_goat", Frames(24, 20, Goat));
        Add("animal_pig", Frames(24, 20, Pig));
        Add("animal_rabbit", Frames(16, 16, Rabbit));

        Item("goat_milk",
            "..............",
            ".....wwww.....",
            ".....AAAz.....",
            "......EE......",
            "......Ee......",
            ".....EEee.....",
            "....EEEeec....",
            "...EEEEeeec...",
            "...AAAAAAAz...",
            "...AlAAAlAz...",
            "...AAllllAz...",
            "...EEEEeeec...",
            "...EEEeeecc...",
            "....cccccc....");
        Drawn("truffle", c =>
        {
            Ramp skin = new("30202c", "503844", "806068");
            c.Ball(7, 9, 5.5f, 5, skin).Ball(11, 11, 3.5f, 3.2f, skin);
            foreach ((int x, int y) in new[] { (5, 6), (8, 5), (4, 9), (7, 8), (10, 8), (6, 11), (9, 11), (12, 11) })
            {
                c.Px(x, y, "9c7c78").Px(x + 1, y + 1, "281824");
            }

            c.Px(3, 13, "a8784c").Px(4, 14, "a8784c").Px(13, 14, "a8784c");
        });
        Drawn("angora", c =>
        {
            Ramp fluff = new("c8accc", "f4e8f4", "ffffff");
            foreach ((float x, float y, float r) in new[] { (5f, 9f, 3.5f), (8f, 6f, 3.5f), (11f, 9f, 3.2f), (9f, 11f, 3.5f), (6f, 11f, 3f) })
            {
                c.Ball(x, y, r, r, fluff);
            }

            c.Ellipse(8, 9, 3.5f, 3, fluff.Mid).Line(6, 8, 8, 7, fluff.Light).Line(9, 9, 11, 10, fluff.Dark).Line(6, 11, 8, 12, fluff.Dark);
            foreach ((int x, int y) in new[] { (2, 6), (4, 4), (8, 1), (12, 4), (14, 8), (13, 13), (2, 12), (11, 2) })
            {
                c.Px(x, y, Rgba.Hex("fff4ff", 210));
            }
        });
        Item("goat_cheese",
            "..............",
            "..............",
            "..............",
            "...EEEEEE.....",
            "..EEEEEEEEee..",
            "..EeeeeeeeEee.",
            ".GEEEEEEEEeeec",
            ".gGeeeeeeeeecc",
            "..EEEEgGEEeec.",
            "..EEEEEgEEeec.",
            "...eeeeeeecc..",
            ".wwwwwwwwwwwv.",
            "..vvvvvvvvvv..",
            "..............");
        Item("angora_cloth",
            "..............",
            "..............",
            "...JJJJJJJJJ..",
            "..JjjJJJJJJJj.",
            ".Jjqqj.EEEEEEc",
            ".jqJJqjJJJJJJj",
            ".jqJqqjEEEEEEc",
            ".jqjjqjJJJJJJj",
            "..jqqjJJJJJjj.",
            "...jjjjjjjjj..",
            "......JJJJJJj.",
            "......EEEEEec.",
            "......JJJJJjj.",
            "......J.J.J.J.");
        Item("truffle_oil",
            "......LL......",
            "......Wv......",
            "......ee......",
            "......es......",
            ".....eYYc.....",
            "....eYyyyu....",
            "...eEyyyyyu...",
            "...EEEEEEEc...",
            "...EEkllEEc...",
            "...ElllllEc...",
            "...EEllkEEc...",
            "...eyyyyyyu...",
            "....uuuuuu....",
            "..............");
    }

    private static Canvas MarshCrop(string id, int stage)
    {
        if (stage == 0)
        {
            return Crop(id, 0);
        }

        Canvas c = New(16, 16);
        bool ripe = stage == 3;
        switch (id)
        {
            case "coffee":
                Ramp glossy = new("1c4834", "2c7044", "58a458");
                c.Line(8, stage == 1 ? 10 : 5, 8, 14, "6c4830");
                if (stage == 1)
                {
                    Leaf(c, 7, 12, 4, 10, glossy);
                    Leaf(c, 9, 11, 12, 9, glossy);
                    c.Px(8, 9, glossy.Light);
                    break;
                }

                c.Ball(8, 6, 3.5f, 3.5f, glossy).Ball(5, 9, 3.5f, 3, glossy).Ball(11, 9, 3.5f, 3, glossy).Ball(7, 11.5f, 3, 2.2f, glossy).Ball(10, 11.5f, 3, 2.2f, glossy);
                c.Line(4, 8, 6, 10, glossy.Light).Line(10, 8, 12, 10, glossy.Light).Px(8, 4, glossy.Light);
                foreach ((int x, int y) in new[] { (3, 9), (7, 7), (10, 10), (6, 11), (11, 7) })
                {
                    if (ripe)
                    {
                        c.Rect(x, y, 2, 2, "d02c34").Px(x, y, "ff7c6c").Px(x + 1, y + 1, "88182c");
                    }
                    else
                    {
                        c.Px(x, y, "f8f4e8").Px(x + 1, y + 1, "d8d0c0");
                    }
                }

                break;
            case "hops":
                Ramp bine = new("2c6430", "4c9438", "8cc850");
                int top = stage == 1 ? 7 : 1;
                c.Rect(8, top, 1, 15 - top, Wood.Light);
                if (stage == 1)
                {
                    c.Line(7, 14, 9, 11, bine.Mid).Line(9, 11, 7, 9, bine.Mid);
                    Leaf(c, 7, 12, 4, 10, bine);
                    Leaf(c, 9, 10, 12, 8, bine);
                    break;
                }

                for (int y = 13; y > 2; y -= 3)
                {
                    c.Line(7, y + 1, 9, y - 1, bine.Dark);
                }

                Leaf(c, 7, 13, 3, 11, bine);
                Leaf(c, 9, 11, 13, 9, bine);
                Leaf(c, 7, 8, 3, 5, bine);
                Leaf(c, 9, 6, 13, 3, bine);
                c.Px(8, 1, bine.Light).Px(7, 2, bine.Light).Px(10, 2, bine.Mid);
                if (ripe)
                {
                    foreach ((int x, int y) in new[] { (4, 7), (10, 4), (9, 11), (2, 12), (6, 2) })
                    {
                        Part(c, l => l.Stamp(x, y, With(('1', "ecf48c"), ('2', "bcd848"), ('3', "7c9c30")), ".1.", "112", "123", ".3."), 0.55f);
                    }
                }

                break;
            case "tulip":
                Ramp strap = new("2c6848", "489860", "84cc80");
                (int X, int Top)[] stems = stage == 1 ? [(6, 10), (10, 9)] : [(4, 6), (8, 3), (12, 7)];
                Leaf(c, 7, 14, 3, stage == 1 ? 11 : 8, strap);
                Leaf(c, 9, 14, 13, stage == 1 ? 11 : 9, strap);
                Leaf(c, 8, 14, 7, 10, strap);
                foreach ((int x, int y) in stems)
                {
                    c.Line(8 + ((x - 8) / 3), 14, x, y, strap.Mid);
                    if (stage == 2)
                    {
                        c.Rect(x - 1, y - 1, 2, 3, strap.Light).Px(x - 1, y - 2, "ec7c8c").Px(x, y - 2, "c84c68");
                    }
                    else if (ripe)
                    {
                        Rgba petal = x == 8 ? Rgba.Hex("e4344c") : x < 8 ? Rgba.Hex("f4b428") : Rgba.Hex("c454b4");
                        Ramp bloom = Ramp.Of(petal);
                        Part(c, l => l.Rect(x - 2, y - 1, 5, 3, bloom.Mid).Rect(x - 1, y + 2, 3, 1, bloom.Mid).Px(x - 2, y - 2, bloom.Mid).Px(x, y - 2, bloom.Mid).Px(x + 2, y - 2, bloom.Mid).Line(x - 1, y - 1, x - 1, y + 1, bloom.Light).Line(x + 2, y - 1, x + 1, y + 2, bloom.Dark), 0.55f);
                    }
                }

                break;
            default:
                Ramp green = new("3c7030", "68a038", "a8cc50");
                Ramp straw = ripe ? new Ramp("a88c34", "d8bc4c", "f8e88c") : green;

                // Rice stands in a flooded furrow.
                c.Rect(3, 14, 10, 2, "4c8cc0").Rect(4, 14, 3, 1, "9ed4f0").Rect(10, 15, 2, 1, "9ed4f0");
                (int Base, int X, int Y)[] blades = stage == 1
                    ? [(6, 4, 10), (7, 7, 9), (9, 9, 10), (10, 12, 9)]
                    : [(5, 2, 7), (6, 4, 3), (8, 8, 2), (10, 12, 3), (11, 14, 7), (7, 6, 6), (9, 11, 6)];
                foreach ((int root, int x, int y) in blades)
                {
                    c.Line(root, 14, x, y, straw.Mid).Px(x, y, straw.Light);
                }

                if (ripe)
                {
                    // Heavy heads nod outward from the tallest stalks.
                    foreach ((int x, int y, int side) in new[] { (4, 3, -1), (8, 2, 1), (12, 3, 1), (2, 7, -1) })
                    {
                        for (int k = 0; k < 4; k++)
                        {
                            int hx = x + (side * ((k + 1) / 2));
                            c.Px(hx, y + k, "f8e88c").Px(hx + side, y + k + 1, "e8c458").Px(hx, y + k + 1, "c89c34");
                        }
                    }
                }

                break;
        }

        return c.Outline(0.6f);
    }

    private static void MarshCrops()
    {
        Dictionary<string, string[]> emblems = new()
        {
            ["coffee"] = ["..gg..", ".gGg..", "rR.rR.", "rq.rq.", "..rR..", "..rq.."],
            ["hops"] = ["..g...", "..gG..", ".GGgg.", "GgGggf", ".Gggf.", "..gf.."],
            ["tulip"] = ["r.rr.r", "rRrrrq", ".rRrq.", "..qq..", "g.g..g", ".gggg."],
            ["rice"] = ["..zA..", ".zAAz.", "AazzAA", ".EEEe.", "EEeEee", ".ceec."],
        };
        foreach (string id in new[] { "coffee", "hops", "tulip", "rice" })
        {
            for (int stage = 0; stage < 4; stage++)
            {
                Add($"crop_{id}_{stage}", TallCrop(id, stage) ?? MarshCrop(id, stage));
            }

            SeedPacket(id, emblems[id]);
        }

        // Roasted beans, each split down the middle.
        Drawn("coffee", c =>
        {
            Ramp bean = new("381c1c", "6c3c24", "a46c3c");
            foreach ((float x, float y) in new[] { (4.5f, 4.5f), (11.5f, 6f), (6.5f, 11.5f) })
            {
                Part(c, l => l.Ball(x, y, 2.8f, 3.3f, bean).Line((int)x + 1, (int)y - 2, (int)x - 1, (int)y + 1, "281014").Px((int)x - 1, (int)y + 2, "281014"), 0.65f);
            }
        });
        Drawn("hops", c =>
        {
            Ramp cone = new("6c8c28", "a8c840", "e0f088");
            Part(c, l => l.Line(8, 1, 8, 4, "7c5c2c").Poly("4c9c3c", (8, 3), (13, 1), (15, 4), (11, 5)).Line(9, 3, 13, 3, "8ccc50"));
            foreach ((float x, float y, float r) in new[] { (8f, 6f, 3.2f), (5.5f, 8f, 2.8f), (10.5f, 8f, 2.8f), (8f, 9f, 3f), (6.5f, 11f, 2.6f), (9.5f, 11f, 2.6f), (8f, 13f, 2.2f) })
            {
                Part(c, l => l.Ball(x, y, r, r * 0.85f, cone), 0.45f);
            }
        });
        Item("tulip",
            "..r..r..r.....",
            "..rRrRrrq.....",
            "..rRrrrrq.....",
            "..rRrrrrq.....",
            "...rRrrq......",
            "....rqq.......",
            ".....g......G.",
            ".....g.....Gg.",
            ".GG..g....Gg..",
            "..Gg.g...Ggf..",
            "..fGggg.Ggf...",
            "...fGgggGf....",
            "....fgggf.....",
            "......gf......");
        Item("rice",
            "..............",
            "..............",
            ".....EEEE.....",
            "...EEeEEeEE...",
            "..EeEEeEEeEE..",
            ".EEEeEEEEeEec.",
            ".zzzzzzzzzzzz.",
            ".AAAAAAAAAAAz.",
            "..AaAaAaAaaz..",
            "..aAaAaAaAaz..",
            "...AaAaAaaz...",
            "....aaaazz....",
            "..............",
            "..............");
    }

    private static void MarshDishes()
    {
        Canvas cup = New(16, 16).Stamp(1, 1, P,
            "..............",
            "..............",
            "..............",
            "..............",
            "..EEEEEEEEc...",
            "..ElllllllcEE.",
            "..EEEEEEEec..E",
            "..EBBBBBBbd..c",
            "..EBBEBBBbd.c.",
            "..EBBBBBBbdc..",
            "..EEEEEEeec...",
            "...eeeeeec....",
            "....cccc......",
            "..............").Outline();
        foreach ((int x, int y) in new[] { (5, 3), (6, 2), (5, 1), (9, 3), (10, 2), (9, 1) })
        {
            cup.Px(x, y, "f2ecdc");
        }

        Add("item_coffee_cup", cup);
        Item("pale_ale",
            "..............",
            "...EEEEEE.....",
            "..EEEEEEEE....",
            "..eEeEEEee....",
            "..eYYYYYYc....",
            "..eYEyyyyc....",
            "..eYEyEyyc....",
            "..eYEyyyyc....",
            "..eYyyyEyc....",
            "..eYyyyyyc....",
            "..eYyEyyuc....",
            "..eyyyyuuc....",
            "..eEEEEEec....",
            "...cccccc.....");
        Item("rice_pudding",
            "..............",
            "..............",
            "..............",
            "......ll......",
            "....EElzEEe...",
            "..EEEEzlEEEee.",
            "..EEzEEEEzEee.",
            ".BBBBBBBBBBBbd",
            ".BEBBBBBBBBbd.",
            "..BEbbbbbbbd..",
            "..bbbbbbbbbd..",
            "...bbbbbbdd...",
            "....dddddd....",
            "..............");
        Item("truffle_pasta",
            "..............",
            "..............",
            "......lk......",
            "....YklYYY....",
            "...YuYYuklY...",
            "..YYklYYYuYy..",
            "..YuYYYklYuy..",
            ".yYYuYklYYuyy.",
            "EEuyYuuyYuuyec",
            ".EEEyyyyyyeec.",
            "..eEEEEEEeec..",
            "...cccccccc...",
            "..............",
            "..............");
        Item("cheese_salad",
            "..............",
            "..............",
            "......GG......",
            "...GGrRGGEE...",
            "..GGgrqgGEec..",
            ".GEEgGGGgrRGg.",
            ".GEecgrRgrqGg.",
            ".ggggGrqGEEgf.",
            ".WWWWWWWWWWWw.",
            "..WwwwwwwwWv..",
            "..wwwwwwwwvv..",
            "...vvvvvvvv...",
            "..............",
            "..............");
    }

    // A slatted wooden crate heaped with scraps rotting down into black earth.
    private static Canvas CompostBin()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Ball(8, 17, 6.5f, 5, new Ramp("382428", "5c4030", "886040")).Rect(2, 17, 12, 3, "5c4030"));
        Part(c, l => l.Poly("5c9434", (4, 16), (5, 12), (8, 14), (7, 16)).Line(5, 13, 7, 15, "98c448"), 0.6f);
        Part(c, l => l.Rect(9, 13, 4, 2, "f4e8d8").Px(10, 12, "f4e8d8").Px(12, 12, "f4e8d8"), 0.6f);
        Part(c, l => l.Rect(11, 16, 3, 2, "e2862c").Px(14, 15, "4c9c3e"), 0.6f);
        c.Px(6, 17, "cc463c").Px(8, 18, "d8ae74").Px(4, 18, "98c448");
        Part(c, l =>
        {
            for (int y = 19; y < 31; y += 4)
            {
                l.Box(2, y, 12, 3, Wood);
                l.Rect(3, y + 3, 10, 1, "3a2434");
            }
        });
        Part(c, l => l.Box(1, 17, 3, 15, PaleWood).Box(12, 17, 3, 15, PaleWood));
        c.Px(2, 20, Iron.Dark).Px(13, 20, Iron.Dark).Px(2, 28, Iron.Dark).Px(13, 28, Iron.Dark);
        return c;
    }

    private static void Shiitake(Canvas c, float x, float y, float r) => Part(c, l =>
    {
        l.Rect((int)x - 1, (int)y, 2, 3, "ece0c8");
        l.Ball(x, y, r, r * 0.7f, new Ramp("6c3824", "a8643c", "dc9c64"));
        l.Px((int)x - 1, (int)y - 1, "f4d8a8").Px((int)x + 1, (int)y, "f4d8a8");
    }, 0.65f);

    // Two seasoned logs leaning on a rail, flushed with mushrooms.
    private static Canvas MushroomLog()
    {
        Canvas c = New(16, 32);
        void Log(int x, int top, int w) => Part(c, l =>
        {
            l.Rect(x, top, w, 30 - top, Bark.Mid).Rect(x, top, 2, 30 - top, Bark.Light).Rect(x + w - 2, top, 2, 30 - top, Bark.Dark);
            l.Ellipse(x + (w / 2f), top, w / 2f, 2, "d8a868").Ellipse(x + (w / 2f), top, w / 4f, 1, "b47c48");
            for (int y = top + 5; y < 28; y += 6)
            {
                l.Line(x + 2, y, x + 2, y + 2, Bark.Dark).Px(x + w - 3, y + 3, Bark.Dark);
            }
        });
        Log(8, 8, 6);
        Log(2, 12, 7);
        Part(c, l => l.Box(0, 28, 16, 3, Wood).Rect(1, 31, 3, 1, Wood.Dark).Rect(12, 31, 3, 1, Wood.Dark));
        c.Ball(11, 27, 3, 1.5f, new Ramp("3c6c30", "5c9434", "98c448"));
        Shiitake(c, 3, 17, 3);
        Shiitake(c, 13, 14, 2.8f);
        Shiitake(c, 8, 21, 3.5f);
        Shiitake(c, 13.5f, 23, 2.4f);
        Shiitake(c, 4, 25, 2.2f);
        return c;
    }

    // A screw press over a hooped basket, draining golden oil into a jar.
    private static Canvas OilPress()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(1, 9, 2, 20, Iron.Mid).Rect(1, 9, 1, 20, Iron.Light).Rect(13, 9, 2, 20, Iron.Mid).Rect(14, 9, 1, 20, Iron.Dark));
        Part(c, l => l.Box(0, 8, 16, 3, Wood));
        Part(c, l => l.Rect(7, 4, 2, 13, Iron.Light).Rect(8, 4, 1, 13, Iron.Mid).Rect(3, 3, 10, 2, Iron.Mid).Rect(3, 3, 10, 1, Iron.Light).Rect(2, 2, 2, 4, PaleWood.Mid).Rect(12, 2, 2, 4, PaleWood.Mid));
        for (int y = 11; y < 16; y += 2)
        {
            c.Px(7, y, Iron.Dark).Px(8, y + 1, Iron.Dark);
        }

        Part(c, l => l.Box(4, 15, 8, 3, PaleWood));
        Part(c, l =>
        {
            l.Rect(3, 18, 10, 7, Wood.Mid);
            for (int x = 4; x < 13; x += 2)
            {
                l.Rect(x, 18, 1, 7, Wood.Dark);
            }

            l.Rect(3, 19, 10, 1, Iron.Light).Rect(3, 23, 10, 1, Iron.Mid);
        });
        Part(c, l => l.Box(1, 25, 14, 3, Stone).Rect(2, 28, 3, 4, Stone.Dark).Rect(11, 28, 3, 4, Stone.Dark));
        Part(c, l => l.Rect(6, 28, 4, 4, "c8e0ec").Rect(6, 29, 4, 3, "e8b434").Rect(6, 29, 1, 3, "fce678"), 0.6f);
        c.Rect(8, 25, 1, 3, "f0c638").Px(8, 28, "fdea80").Rect(4, 25, 8, 1, "bc8a28");
        return c;
    }

    private static void MarshMachines()
    {
        Add("compost_bin", CompostBin());
        Add("mushroom_log", MushroomLog());
        Add("oil_press", OilPress());

        Drawn("compost_bin", c =>
        {
            c.Ball(8, 6, 5.5f, 3.8f, new Ramp("382428", "5c4030", "886040"));
            c.Rect(5, 3, 2, 2, "5c9434").Px(7, 4, "98c448").Rect(9, 4, 2, 1, "f4e8d8").Px(11, 6, "e2862c");
            for (int y = 7; y < 14; y += 3)
            {
                c.Box(3, y, 10, 2, Wood).Rect(3, y + 2, 10, 1, "3a2434");
            }

            c.Box(2, 6, 2, 9, PaleWood).Box(12, 6, 2, 9, PaleWood);
        });
        Drawn("mushroom_log", c =>
        {
            c.Rect(5, 3, 7, 11, Bark.Mid).Rect(5, 3, 2, 11, Bark.Light).Rect(10, 3, 2, 11, Bark.Dark).Ellipse(8.5f, 3, 3.5f, 1.8f, "d8a868").Ellipse(8.5f, 3, 1.5f, 0.8f, "b47c48");
            c.Line(8, 8, 8, 10, Bark.Dark);
            Shiitake(c, 4.5f, 7, 3);
            Shiitake(c, 11.5f, 10, 3);
            Shiitake(c, 6, 13, 2.4f);
        });
        Drawn("oil_press", c =>
        {
            c.Rect(2, 2, 2, 11, Iron.Mid).Rect(12, 2, 2, 11, Iron.Mid).Box(2, 3, 12, 2, Wood);
            c.Rect(7, 1, 2, 6, Iron.Light).Rect(5, 1, 6, 1, Iron.Mid);
            c.Box(5, 6, 6, 2, PaleWood);
            c.Rect(4, 8, 8, 5, Wood.Mid).Rect(6, 8, 1, 5, Wood.Dark).Rect(9, 8, 1, 5, Wood.Dark).Rect(4, 9, 8, 1, Iron.Light);
            c.Box(2, 12, 12, 3, Stone).Rect(8, 13, 1, 2, "f0c638");
        });
    }

    private static void Marsh()
    {
        Add("mud0", Mud("mud0", false));
        Add("mud1", Mud("mud1", true));
        Add("tree_willow", Willow());
        Add("reeds", Reeds());
        Add("obstacle_boardwalk", Boardwalk());
        MarshForage();
        MarshFish();
        MarshInsects();
        MarshEnemies();
        MarshRanch();
        MarshCrops();
        MarshDishes();
        MarshMachines();
    }
}

// Newer player looks, the children, emotes, fishing tackle, stone fruit, farm gadgets and monster hats.
static partial class Art
{
    private static void NewcomerShoulders(Canvas c, Person p, Ramp shirt)
    {
        switch (p.Id)
        {
            case "player4":
                Part(c, l => l.Rect(9, 43, 30, 3, "f8e4b4").Rect(9, 45, 30, 1, "d8bc88"), 0.4f);
                break;
            case "player5":
                Part(c, l => l.Poly("3c4878", (10, 40), (19, 36), (22, 48), (6, 48)).Poly("3c4878", (38, 40), (29, 36), (26, 48), (42, 48)).Line(19, 37, 22, 47, "6874ac").Line(29, 37, 26, 47, "242c54").Px(22, 44, "e8c860"), 0.6f);
                break;
            case "player6":
                Part(c, l => l.Line(17, 37, 24, 43, "f8d8e4").Line(31, 37, 24, 43, "f8d8e4").Line(17, 38, 24, 44, "f8d8e4").Line(31, 38, 24, 44, "f8d8e4").Ball(24, 45, 2.2f, 2.2f, "f0c040"), 0.55f);
                break;
            case "player7":
                Part(c, l => l.Rect(15, 38, 3, 10, "3c6c94").Rect(30, 38, 3, 10, "3c6c94").Rect(15, 43, 18, 5, "3c6c94").Rect(15, 43, 18, 1, "6c9cc4").Px(16, 43, "fce478").Px(31, 43, "fce478"), 0.6f);
                break;
        }
    }

    private static void Children()
    {
        Canvas cradle = New(16, 16);

        // Rockers, then the hooded box with the baby tucked in.
        Part(cradle, l => l.Rect(2, 14, 12, 1, Wood.Mid).Px(1, 13, Wood.Light).Px(14, 13, Wood.Mid).Rect(3, 12, 2, 2, Wood.Dark).Rect(11, 12, 2, 2, Wood.Dark));
        Part(cradle, l => l.Rect(2, 4, 3, 5, Wood.Mid).Rect(3, 2, 3, 2, Wood.Mid).Rect(2, 4, 1, 5, Wood.Light).Rect(3, 2, 3, 1, Wood.Light));
        Part(cradle, l => l.Ellipse(10, 8, 4, 2.6f, "8cc4ec").Line(8, 7, 11, 9, "d8f0fc").Px(12, 7, "5c94c4"));
        Part(cradle, l => l.Ball(5.5f, 7, 2.5f, 2.5f, new Ramp("d89478", "f6c4a0", "ffe4cc")));
        cradle.Px(5, 7, "3a2434").Px(6, 5, "a86434").Px(5, 5, "a86434");
        Part(cradle, l => l.Box(2, 9, 12, 4, PaleWood).Rect(2, 8, 2, 1, PaleWood.Light).Rect(12, 8, 2, 1, PaleWood.Mid));
        cradle.Rect(5, 10, 1, 2, Wood.Mid).Rect(8, 10, 1, 2, Wood.Mid).Rect(11, 10, 1, 2, Wood.Mid);
        Add("child_baby", cradle);
    }

    // A speech bubble with a tail at the bottom; the picture sits inside the 10 by 8 white area.
    private static void Emote(string name, Dictionary<char, Rgba> palette, params string[] rows)
    {
        Canvas c = New(14, 14);
        c.Rect(2, 1, 10, 10, "fcf8f0").Rect(1, 2, 12, 8, "fcf8f0").Rect(5, 11, 3, 1, "fcf8f0").Px(5, 12, "fcf8f0");
        c.Rect(2, 10, 10, 1, "dcd0d8").Px(12, 9, "dcd0d8");
        c.Outline(0.85f);
        c.Stamp(2, 2, palette, rows);
        Add($"emote_{name}", c);
    }

    private static void Emotes()
    {
        Dictionary<char, Rgba> hand = With(('1', "f6c098"), ('2', "d88c68"), ('3', "5c2c34"), ('4', "5090d0"));
        Emote("wave", hand,
            "....3.3...",
            ".4.313133.",
            "4..3131313",
            ".4.3111113",
            "..33111113",
            "..31111123",
            "...311123.",
            "....3333..");
        Emote("heart", With(('1', "7c1c34"), ('2', "e83c54"), ('3', "ffb4bc")),
            "..........",
            ".11...11..",
            "1321.1221.",
            "1322122221",
            "1222222221",
            ".12222221.",
            "..122221..",
            "....11....");
        Emote("laugh", With(('1', "3a2434"), ('2', "f8cc38"), ('3', "d89420"), ('4', "e8586c"), ('5', "fff0a0")),
            "..333333..",
            ".35522222.",
            "3512222123",
            "3121221213",
            "3222222223",
            "3211111123",
            ".32144123.",
            "..333333..");
        Emote("alarm", With(('1', "8c1c28"), ('2', "e83c3c"), ('3', "ff9c80")),
            "....11....",
            "...1321...",
            "...1321...",
            "...1221...",
            "....11....",
            "..........",
            "....32....",
            "....22....");
    }

    private static void Tackle()
    {
        Drawn("spinner", c =>
        {
            c.Line(3, 2, 5, 4, "bcbac4").Px(2, 1, Iron.Light).Px(3, 1, Iron.Light).Px(2, 2, Iron.Light);
            Part(c, l => l.Ellipse(7.5f, 6.5f, 2.4f, 3.6f, "d4dce8").Line(6, 5, 7, 4, "ffffff").Line(8, 8, 9, 8, "8c94ac"), 0.5f);
            c.Px(10, 4, "d83c48").Px(10, 5, "f4706c").Line(8, 6, 10, 9, Iron.Light);
            c.Rect(9, 9, 2, 2, "f0c638").Px(9, 9, "fff0a0");
            c.Line(11, 11, 11, 13, "d4dce8").Line(8, 13, 10, 13, "d4dce8").Px(8, 12, "d4dce8").Px(13, 12, "d4dce8").Px(12, 13, "bcbac4").Px(13, 11, "bcbac4");
        });
        Drawn("cork_bobber", c =>
        {
            // A float on its line: red above the water mark, white below.
            c.Rect(7, 1, 1, 4, "d49c60").Px(7, 0, "f4706c");
            c.Ball(7.5f, 9, 4.4f, 4.4f, new Ramp("8c94ac", "e8ecf4", "ffffff"));
            c.Rect(5, 5, 6, 1, "d83c48").Rect(4, 6, 8, 3, "d83c48").Rect(5, 6, 2, 1, "f4706c").Rect(10, 7, 2, 2, "a42434");
            c.Rect(4, 9, 8, 1, "3c2c34");
            c.Rect(7, 14, 1, 2, "bcbac4");
        });
        Drawn("treasure_hook", c =>
        {
            Ramp gold = new("b07420", "f0c038", "fff0a0");
            c.Rect(8, 1, 3, 1, gold.Light).Px(8, 2, gold.Mid).Px(10, 2, gold.Mid).Rect(8, 3, 3, 1, gold.Mid);
            c.Rect(9, 4, 2, 6, gold.Mid).Rect(9, 4, 1, 6, gold.Light);
            c.Poly(gold.Mid, (11, 9), (11, 12), (9, 14), (6, 14), (3, 11), (3, 7), (5, 9), (6, 12), (8, 12), (9, 10), (9, 9));
            c.Line(4, 8, 4, 11, gold.Light).Line(6, 13, 8, 13, gold.Dark);
            c.Rect(2, 2, 3, 3, "38c8b0").Px(2, 2, "d0fcf0").Px(4, 4, "1c7c74").Px(13, 6, "ffffff").Px(13, 5, gold.Light).Px(13, 7, gold.Light).Px(12, 6, gold.Light).Px(14, 6, gold.Light);
        });
    }

    private static void StoneFruit()
    {
        Add("tree_apricot", OrchardTree((c, x, y) =>
        {
            Part(c, l => l.Ball(x + 0.5f, y + 0.5f, 3.2f, 3.2f, new Ramp("c86c1c", "f8a830", "ffe078")), 0.55f);
            c.Rect(x + 1, y, 2, 3, "ec6c34").Px(x, y - 3, "b4e060").Px(x + 1, y - 3, "b4e060").Px(x - 1, y - 1, "fff0b0").Px(x, y - 1, "fff0b0");
        }));
        Add("tree_plum", OrchardTree((c, x, y) =>
        {
            Part(c, l => l.Ball(x + 0.5f, y + 1, 3f, 3.7f, new Ramp("3c1c64", "7c3ca8", "b478e0")), 0.55f);
            c.Px(x - 1, y - 1, "dcc4f8").Px(x - 1, y, "dcc4f8").Px(x, y - 3, "5a3428").Px(x, y - 4, "5a3428").Px(x + 1, y - 4, "8ccc50").Px(x + 2, y - 4, "8ccc50");
        }));
        Add("tree_pomegranate", OrchardTree((c, x, y) =>
        {
            Part(c, l => l.Ball(x + 0.5f, y + 1, 3.8f, 3.7f, new Ramp("7c1028", "c42438", "f46458")).Rect(x - 2, y - 4, 2, 2, "c42438").Rect(x + 1, y - 4, 2, 2, "c42438").Rect(x - 1, y - 3, 3, 1, "c42438"), 0.55f);
            c.Px(x - 1, y, "ffa08c").Px(x - 2, y, "ffa08c").Px(x - 1, y - 1, "ffa08c");
        }));

        Item("apricot", With(('1', "ffe078"), ('2', "f8a830"), ('3', "c86c1c"), ('4', "ec6c34")),
            "..............",
            "........GGg...",
            "......vGGgg...",
            "......v.......",
            "...222v2222...",
            "..2112232222..",
            ".211222322442.",
            ".212222324443.",
            ".222222322443.",
            ".222222322433.",
            "..22222322333.",
            "...222232333..",
            ".....33.33....",
            "..............");
        Item("plum", With(('1', "b478e0"), ('2', "7c3ca8"), ('3', "4c2478"), ('4', "dcc4f8")),
            "..............",
            ".........GGg..",
            ".......vGGg...",
            "......v.......",
            "....222v22....",
            "...21122322...",
            "..2141223222..",
            "..2112223223..",
            "..2122223223..",
            "..2222223233..",
            "..2222223233..",
            "...22223333...",
            ".....3333.....",
            "..............");
        Item("pomegranate", With(('1', "f46458"), ('2', "c42438"), ('3', "7c1028"), ('4', "ffb0a0")),
            "..............",
            "....2..2..2...",
            "....22.2.22...",
            ".....22222....",
            "...222333222..",
            "..2114222222..",
            ".214122222223.",
            ".211222222223.",
            ".212222222233.",
            ".222222222233.",
            "..2222222333..",
            "...22223333...",
            ".....3333.....",
            "..............");
    }

    private static Canvas LightningRod()
    {
        Canvas c = New(16, 32);
        Ramp copper = new("8c4428", "d87c40", "ffbc78");
        Part(c, l => l.Box(3, 27, 10, 4, Stone).Box(5, 24, 6, 3, Stone));
        Part(c, l => l.Rect(7, 6, 2, 18, Iron.Mid).Rect(7, 6, 1, 18, Iron.Light));
        Part(c, l => l.Line(4, 27, 7, 19, Iron.Dark).Line(11, 27, 8, 19, Iron.Dark), 0.4f);
        for (int y = 12; y <= 18; y += 3)
        {
            int row = y;
            Part(c, l => l.Rect(5, row, 6, 2, copper.Mid).Rect(5, row, 3, 1, copper.Light).Px(10, row + 1, copper.Dark), 0.6f);
        }

        Part(c, l => l.Ball(8, 6.5f, 2.8f, 2.8f, copper).Rect(7, 1, 2, 4, Gold.Mid).Px(7, 1, Gold.Light).Px(7, 2, Gold.Light), 0.7f);
        foreach ((int x, int y) in new[] { (3, 3), (4, 4), (3, 5), (12, 2), (11, 3), (12, 4) })
        {
            c.Px(x, y, "fcf080");
        }

        return c;
    }

    private static Canvas GreatSprinkler()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Box(2, 20, 12, 3, Gold).Rect(4, 19, 8, 1, Gold.Dark));
        Part(c, l => l.Rect(6, 11, 4, 9, Gold.Mid).Rect(6, 11, 1, 9, Gold.Light).Rect(9, 11, 1, 9, Gold.Dark).Rect(5, 15, 6, 2, Iron.Mid).Rect(5, 15, 6, 1, Iron.Light));
        Part(c, l => l.Box(1, 8, 14, 3, Gold).Rect(1, 7, 2, 5, Gold.Mid).Rect(13, 7, 2, 5, Gold.Mid).Px(1, 7, Gold.Light).Px(13, 7, Gold.Light));
        Part(c, l => l.Ball(8, 6, 3.5f, 3, Gold));
        c.Rect(7, 5, 2, 2, "58b8f0").Px(7, 5, "d0f0ff");
        foreach ((int x, int y) in new[] { (1, 4), (0, 2), (3, 2), (5, 1), (10, 1), (12, 2), (14, 4), (15, 2), (7, 0), (0, 13), (15, 13), (2, 14), (13, 14) })
        {
            c.Px(x, y, "9cdcf8");
        }

        return c;
    }

    private static Canvas AutoPetter()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Box(2, 18, 12, 5, Wood).Rect(3, 22, 2, 1, Wood.Dark).Rect(11, 22, 2, 1, Wood.Dark));
        Part(c, l => l.Rect(3, 8, 3, 10, Iron.Mid).Rect(3, 8, 1, 10, Iron.Light));

        // The arm reaches over from the post and holds a padded glove.
        Part(c, l => l.Rect(4, 6, 7, 2, Iron.Mid).Rect(4, 6, 7, 1, Iron.Light).Rect(10, 8, 2, 3, Iron.Mid));
        Part(c, l => l.Ball(4.5f, 7.5f, 2.6f, 2.6f, Gold));
        c.Px(4, 7, "3a2434").Px(5, 8, "3a2434");
        // A padded glove, fingers hanging down.
        Part(c, l => l.Stamp(7, 9, PetterGlove(),
            ".wwwww..",
            "LLPPPPP.",
            "LPPPPPPd",
            "PPPPPPPd",
            "PP.PP.Pd",
            "PP.PP.Pd",
            "...PP..."), 0.7f);
        c.Rect(7, 19, 2, 2, "e83c54").Px(9, 19, "e83c54").Px(10, 19, "e83c54").Rect(8, 20, 2, 2, "e83c54").Px(7, 19, "ffb4bc");
        return c;
    }

    private static Dictionary<char, Rgba> PetterGlove() => With(('w', "fcf8f0"), ('L', "ffc0cc"), ('P', "ec7c98"), ('d', "b8486c"));

    private static void Gadgets()
    {
        Add("lightning_rod", LightningRod());
        Add("great_sprinkler", GreatSprinkler());
        Add("auto_petter", AutoPetter());
        Drawn("lightning_rod", c =>
        {
            Ramp copper = new("8c4428", "d87c40", "ffbc78");
            c.Box(4, 12, 8, 3, Stone).Rect(7, 4, 2, 8, Iron.Mid).Rect(7, 4, 1, 8, Iron.Light);
            c.Rect(5, 7, 6, 1, copper.Mid).Rect(5, 9, 6, 1, copper.Mid).Px(5, 7, copper.Light).Px(5, 9, copper.Light);
            c.Ball(8, 4, 2.2f, 2.2f, copper).Rect(7, 1, 2, 1, Gold.Light);
            c.Px(3, 2, "fcf080").Px(4, 3, "fcf080").Px(3, 4, "fcf080").Px(12, 2, "fcf080").Px(11, 3, "fcf080").Px(12, 4, "fcf080");
        });
        Drawn("great_sprinkler", c =>
        {
            c.Box(3, 13, 10, 2, Gold).Rect(6, 8, 4, 5, Gold.Mid).Rect(6, 8, 1, 5, Gold.Light).Rect(9, 8, 1, 5, Gold.Dark).Rect(5, 10, 6, 1, Iron.Light);
            c.Box(1, 6, 14, 3, Gold).Rect(1, 5, 2, 5, Gold.Mid).Rect(13, 5, 2, 5, Gold.Mid).Px(1, 5, Gold.Light).Px(13, 5, Gold.Light);
            c.Ball(8, 4.5f, 3, 2.6f, Gold).Rect(7, 4, 2, 2, "58b8f0").Px(7, 4, "d0f0ff");
        });
        Drawn("auto_petter", c =>
        {
            c.Box(2, 11, 12, 4, Wood).Rect(3, 4, 2, 7, Iron.Mid).Rect(3, 4, 1, 7, Iron.Light);
            c.Rect(4, 2, 7, 2, Iron.Light).Rect(9, 4, 2, 2, Iron.Mid).Ball(4, 3, 2, 2, Gold);
            c.Stamp(7, 5, PetterGlove(), ".wwww..", "LPPPPd.", "PPPPPPd", "PP.P.Pd", "PP.P.Pd");
        });
        Drawn("battery", c =>
        {
            Ramp casing = new("2c6c4c", "44a468", "8cdc90");
            c.Rect(6, 1, 4, 2, Iron.Light).Rect(9, 1, 1, 2, Iron.Dark);
            c.Box(4, 3, 8, 12, casing).Box(4, 3, 8, 2, Iron).Box(4, 13, 8, 2, Iron);
            c.Rect(5, 5, 1, 8, "c0f4b8");
            c.Poly("fce050", (9, 5), (6, 10), (8, 10), (7, 13), (11, 8), (9, 8), (10, 5));
        });
    }

    private static void Newcomers()
    {
        Children();
        Emotes();
        Tackle();
        StoneFruit();
        Gadgets();
    }
}

static partial class Art
{
    private static Canvas LavenderCrop(int stage)
    {
        if (stage == 0)
        {
            return Crop("lavender", 0);
        }

        Canvas c = New(16, 16);
        Ramp sage = new("3c6450", "649474", "a0c498");
        if (stage == 1)
        {
            c.Line(8, 10, 8, 14, sage.Mid).Line(7, 14, 5, 10, sage.Mid).Line(9, 14, 11, 10, sage.Mid);
            c.Line(7, 14, 3, 12, sage.Dark).Line(9, 14, 13, 12, sage.Dark);
            c.Px(8, 9, sage.Light).Px(5, 9, sage.Light).Px(11, 9, sage.Light).Px(3, 11, sage.Light);
            return c.Outline(0.6f);
        }

        bool ripe = stage == 3;
        (int X, int Y)[] spikes = [(3, 6), (6, 3), (9, 2), (12, 4), (14, 8)];
        foreach ((int x, int y) in spikes)
        {
            c.Line(8 + ((x - 8) / 3), 13, x, y + 2, sage.Mid);
        }

        c.Ball(5, 12.5f, 3.5f, 2.5f, sage).Ball(11, 12.5f, 3.5f, 2.5f, sage).Ball(8, 12, 3.5f, 3, sage);
        c.Line(4, 13, 6, 10, sage.Light).Line(12, 13, 10, 10, sage.Dark).Line(8, 13, 8, 10, sage.Light);
        foreach ((int x, int y) in spikes)
        {
            if (ripe)
            {
                c.Px(x, y - 1, "d8bcf4").Px(x, y, "a878dc").Px(x - 1, y + 1, "bd8ade").Px(x, y + 1, "8c54b6");
                c.Px(x, y + 2, "a878dc").Px(x + 1, y + 2, "5a3280").Px(x - 1, y + 3, "8c54b6").Px(x, y + 3, "5a3280");
            }
            else
            {
                c.Px(x, y, "c8d8b0").Px(x, y + 1, "a898bc").Px(x, y + 2, sage.Light);
            }
        }

        return c.Outline(0.6f);
    }

    private static void FlowerHoneys()
    {
        // A tall straight jar with a leaf green lid and a sunflower label.
        Item("sunflower_honey", With(('1', "ffd838"), ('2', "f0a814"), ('3', "b86c10")),
            "..............",
            "....GGGGGg....",
            "....gggggf....",
            "...cEEEEEEc...",
            "...E111122c...",
            "...E1yYy22c...",
            "...EyYlYy2c...",
            "...EYlllY2c...",
            "...EyYlYy3c...",
            "...E1yYy23c...",
            "...E122223c...",
            "...E223333c...",
            "....cccccc....",
            "..............");

        // A squat round pot of rosy honey under a pink cloth cover tied with twine.
        Item("tulip_honey", With(('1', "f8908c"), ('2', "dc5468"), ('3', "a03054")),
            "..............",
            "....JJJJJj....",
            "...JJEJJJJj...",
            "..JjJjJjJjJj..",
            "....aaaaaz....",
            "...cE1111ec...",
            "..eE111112ec..",
            ".eE11eeee22ec.",
            ".eE1erereee3c.",
            ".eE1errree23c.",
            ".ee12ergee33c.",
            "..ee222333ec..",
            "...cccccccc...",
            "..............");

        // A narrow necked flask of violet honey, corked, with a sprig of lavender on its label.
        Item("lavender_honey", With(('1', "c498e8"), ('2', "9460c4"), ('3', "603890")),
            "......Ww......",
            "......wv......",
            ".....eEEc.....",
            "......E1c.....",
            ".....hhhhi....",
            "....E1112c....",
            "...E111112c...",
            "..E11eeee22c..",
            "..E1eeHheee2c.",
            "..E1eehHeee3c.",
            "..E12eegee33c.",
            "...E22ege33c..",
            "....cccccc....",
            "..............");
    }

    private static void SoilFeed()
    {
        // A burlap sack, rolled open at the top and heaped with bark chips.
        Drawn("mulch", c =>
        {
            Ramp burlap = new("8c6c44", "bc9860", "dcc088");
            Ramp bark = new("4c2c24", "7c4a2c", "ac744c");
            Part(c, l => l.Poly(burlap.Mid, (3, 6), (13, 6), (15, 12), (14, 15), (2, 15), (1, 12)).Line(3, 7, 2, 13, burlap.Light).Line(13, 8, 13, 14, burlap.Dark).Rect(3, 14, 11, 1, burlap.Dark), 0.6f);
            foreach ((float x, float y) in new[] { (5.5f, 4.5f), (10.5f, 4.5f), (8f, 3f), (8f, 5.5f) })
            {
                Part(c, l => l.Ball(x, y, 2.6f, 2, bark), 0.5f);
            }

            Part(c, l => l.Rect(2, 6, 12, 2, burlap.Light).Rect(2, 7, 12, 1, burlap.Mid), 0.55f);
            c.Rect(5, 9, 6, 5, "f2e4c0").Line(6, 12, 8, 10, bark.Mid).Line(8, 12, 9, 11, bark.Dark).Px(7, 12, bark.Light).Px(9, 10, bark.Light);
        });

        // A drawstring pouch of pale cloth marked with a bone.
        Drawn("bone_meal", c =>
        {
            Ramp cloth = new("a8907c", "d8c4a4", "f4e8cc");
            Part(c, l => l.Poly(cloth.Mid, (4, 2), (12, 2), (10, 5), (6, 5)).Line(5, 2, 7, 4, cloth.Light).Line(11, 2, 9, 4, cloth.Dark), 0.6f);
            Part(c, l => l.Ball(8, 10, 6.5f, 5.3f, cloth), 0.65f);
            Part(c, l => l.Rect(5, 4, 6, 2, "a85c38").Px(11, 6, "a85c38").Px(12, 7, "a85c38"), 0.5f);
            c.Stamp(4, 7, With(('1', "6c4448")),
                ".....11.",
                ".....111",
                "....11..",
                "...11...",
                "..11....",
                "111.....",
                ".11.....");
        });
    }

    private static void TreeLitter()
    {
        Drawn("acorn", c =>
        {
            Ramp nut = new("8c5424", "c8843c", "f0b868");
            Ramp cap = new("503024", "845434", "b48454");
            Part(c, l => l.Ball(8, 9.5f, 4.5f, 5, nut).Rect(7, 14, 2, 1, nut.Dark), 0.65f);
            Part(c, l =>
            {
                l.Ellipse(8, 6, 5.5f, 3.2f, cap.Mid).Line(4, 5, 7, 3, cap.Light).Rect(3, 7, 10, 1, cap.Dark);
                foreach ((int x, int y) in new[] { (6, 5), (9, 4), (11, 6), (8, 6), (4, 6) })
                {
                    l.Px(x, y, cap.Dark).Px(x + 1, y - 1, cap.Light);
                }
            }, 0.65f);
            c.Line(8, 2, 9, 1, "6c4424").Px(8, 3, "6c4424");
        });

        // Rows of pale tipped scales, narrowing toward the top.
        Drawn("pinecone", c =>
        {
            Ramp core = new("3c2018", "6c4028", "94603a");
            c.Rect(7, 1, 2, 2, "6c4424").Ellipse(8, 9, 5, 6.5f, core.Dark);
            foreach ((int y, int[] xs) in new (int, int[])[] { (3, [7]), (5, [5, 9]), (7, [3, 7, 11]), (9, [4, 8, 10]), (11, [4, 7, 10]), (13, [6, 8]) })
            {
                foreach (int x in xs)
                {
                    c.Px(x, y, "e8bc84").Px(x + 1, y, "cc9c64").Px(x, y + 1, core.Light).Px(x + 1, y + 1, core.Mid);
                }
            }
        });
    }

    private static void JournalPage()
        => Drawn("journal_page", c =>
        {
            Ramp parchment = new("b89460", "e4cc94", "f8ecc4");
            c.Poly(parchment.Mid, (3, 2), (5, 1), (7, 2), (10, 1), (13, 3), (12, 6), (14, 8), (13, 12), (14, 14), (11, 13), (9, 15), (6, 14), (3, 15), (3, 11), (2, 9), (3, 6));
            c.Line(4, 3, 4, 12, parchment.Light).Line(5, 2, 6, 2, parchment.Light).Line(12, 9, 12, 12, parchment.Dark).Line(5, 13, 10, 13, parchment.Dark);
            Rgba ink = "6c4c3c";
            c.Rect(5, 4, 3, 1, ink).Rect(9, 4, 2, 1, ink).Rect(5, 6, 5, 1, ink).Rect(5, 8, 2, 1, ink).Rect(8, 8, 3, 1, ink).Rect(5, 10, 4, 1, ink);
            c.Px(10, 11, "a8483c").Px(11, 11, "a8483c").Px(10, 12, "a8483c");
            c.Px(11, 2, parchment.Dark).Px(11, 3, parchment.Light).Px(12, 3, parchment.Light);
        });

    private static void Pantry()
    {
        for (int stage = 0; stage < 4; stage++)
        {
            Add($"crop_lavender_{stage}", LavenderCrop(stage));
        }

        Drawn("lavender", c =>
        {
            Ramp stem = new("3c6450", "649474", "a0c498");
            c.Line(4, 14, 11, 7, stem.Mid).Line(7, 14, 8, 7, stem.Light).Line(10, 14, 5, 8, stem.Dark);
            foreach ((int x, int y, int lean) in new[] { (3, 2, 1), (8, 1, 0), (13, 3, -1) })
            {
                // Separate florets climbing each stalk.
                for (int k = 0; k < 4; k++)
                {
                    int fx = x + (lean * k / 2);
                    c.Px(fx, y + (k * 2), "d8bcf4").Px(fx - 1, y + (k * 2) + 1, "a878dc").Px(fx, y + (k * 2) + 1, "8c54b6").Px(fx + 1, y + (k * 2), "5a3280");
                }
            }

            c.Rect(6, 11, 4, 2, "d8ae74").Px(6, 11, "f2d6a2").Px(10, 13, "a67a4e");
        });
        SeedPacket("lavender", ["H..H..", "hH.hH.", "ih.ih.", ".g.g..", "..gg..", "..g..."]);
        FlowerHoneys();
        SoilFeed();
        TreeLitter();
        JournalPage();
    }
}

// The boots, legendary fish, cask and aged goods, homing charm and prize decorations.
static partial class Art
{
    private static void Pair(string name, Dictionary<char, Rgba> palette, string[] boot, Action<Canvas>? extra = null)
        => Drawn(name, c =>
        {
            Dictionary<char, Rgba> behind = palette.ToDictionary(entry => entry.Key, entry => entry.Value.Mix("2b1a2c", 0.3f));
            c.Stamp(7, 1, behind, boot[..9]);
            Part(c, l => l.Stamp(1, boot.Length > 9 ? 3 : 5, palette, boot));
            extra?.Invoke(c);
        });

    private static void Boots()
    {
        Pair("leather_boots", With(('1', "cc9456"), ('2', "9c6034"), ('3', "70422a"), ('4', "e8bc7c"), ('5', "3a2434")),
        [
            "444444..",
            "333333..",
            "12223...",
            "12423...",
            "12223...",
            "1242233.",
            "12222223",
            "12222223",
            "55555555",
        ]);

        // Warty toad hide on a coiled spring heel.
        Pair("springheel_boots", With(('1', "a4dc54"), ('2', "58a438"), ('3', "2c6a38"), ('4', "e8e080"), ('5', "28483c"), ('S', "f4f8ff"), ('s', "787688")),
        [
            "4.4444..",
            "444444..",
            "12253...",
            "15223...",
            "12213...",
            "1225223.",
            "15222153",
            "44444444",
            "sSSs....",
            ".ss.....",
            "SSSs....",
        ]);

        Pair("ember_boots", With(('1', "746470"), ('2', "483c4c"), ('3', "2c2030"), ('4', "f8a030"), ('5', "e2542c"), ('6', "fde060")),
        [
            "666666..",
            "444444..",
            "12423...",
            "12463...",
            "14223...",
            "1264223.",
            "12246423",
            "44664466",
            "55555555",
        ], c => c.Px(2, 2, "fde060").Px(3, 3, "f8a030").Px(14, 12, "fde060").Px(13, 13, "f8a030").Px(5, 1, "f8a030"));

        Pair("wyrmscale_boots", With(('1', "6ce4cc"), ('2', "2c9c9c"), ('3', "7c4cac"), ('4', "fce678"), ('5', "a86c20")),
        [
            "444444..",
            "555555..",
            "12323...",
            "13232...",
            "12323...",
            "1323234.",
            "12323244",
            "44444444",
            "33333333",
        ], c => c.Px(3, 4, "fff8c0").Px(9, 1, "fff8c0"));
    }

    private static void LegendaryFish()
    {
        Item("ironjaw", With(('1', "a8ac88"), ('2', "546a54"), ('3', "2c3c38"), ('4', "7c5c44"), ('5', "8ca070")),
            "..............",
            "..............",
            ".........444..",
            "4....3333333..",
            "44.3333333333.",
            "443225225233k.",
            ".4222522522233",
            ".4222222222E.E",
            "44111111sSSSqS",
            "4..11111ssqsss",
            ".....44.......",
            "....44........",
            "..............",
            "..............");
        Item("emperor_koi", With(('1', "fff0a0"), ('2', "f8c030"), ('3', "c87c20"), ('4', "e04428"), ('5', "c42428"), ('6', "f89c28")),
            "......664.....",
            "6....66444....",
            "64..1115521...",
            "664115551111..",
            ".6415555221k1.",
            "..442555225552",
            ".6442222222551",
            "664.333333322.",
            "64...6644.64.6",
            "6....664...64.",
            "......64....6.",
            ".......6......",
            "..............",
            "..............");
        Item("tidewarden", With(('1', "a8d4f0"), ('2', "2c60b0"), ('3', "1c2c6c"), ('4', "3c94cc"), ('5', "5ce0e0")),
            "........E..E..",
            ".....E..S.ES..",
            ".....SE.SESS..",
            "4.....SSSSSS..",
            "44..33333333..",
            "444332222222..",
            ".4422522522Ek2",
            "..422252252222",
            ".442SSSSSSSS2.",
            "444.11111111..",
            "44...4411.....",
            "4....44...4...",
            "..............",
            "..............");
        SmokedFish("ironjaw");
        SmokedFish("emperor_koi");
        SmokedFish("tidewarden");
        Roe("ironjaw", "a8c060", "5c5c6c");
        Roe("emperor_koi", "ffb028", "cc2c30");
        Roe("tidewarden", "3c84e0", "bcc4d4");
    }

    // A barrel lying on its side in a cradle, its head and tap turned toward the left.
    private static Canvas Cask()
    {
        Canvas c = New(16, 32);
        Dictionary<char, Rgba> pal = With(('W', Wood.Light), ('w', Wood.Mid), ('v', Wood.Dark), ('H', Iron.Light), ('h', Iron.Mid), ('d', Iron.Dark), ('P', PaleWood.Light), ('a', PaleWood.Mid), ('z', PaleWood.Dark), ('g', Gold.Mid), ('G', Gold.Light));
        Part(c, l => l.Stamp(0, 17, pal,
            "........HWWH....",
            "......WWHWWHWW..",
            "......WWHWWHWWW.",
            "......wwhwwhwww.",
            "......vvhvvhvvv.",
            "......wwhwwhwww.",
            "......wwhwwhwww.",
            "......vvhvvhvv..",
            "........dvvd...."));
        Part(c, l => l.Stamp(1, 18, pal,
            "..hhh..",
            ".hPPPh.",
            "hPPzPPh",
            "hPPzPPh",
            "hPPzPPh",
            "hPPzPPh",
            ".hPPPh.",
            "..ddd.."), 0.75f);
        Part(c, l => l.Stamp(3, 23, pal, "Gg", ".g", ".g"), 0.7f);
        Part(c, l => l.Stamp(1, 26, pal,
            "az..........az",
            "aaz........aaz",
            "PPPPPPPPPPPPPP",
            "zzzzzzzzzzzzzz",
            ".vv........vv.",
            ".vv........vv."), 0.65f);
        return c;
    }

    private static Canvas CaskIcon()
    {
        Canvas world = Cask();
        Canvas c = New(16, 16);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                c.Px(x, y, world.Get(x, y + 16));
            }
        }

        return c;
    }

    private static Canvas Copy(string name) => New(16, 16).Blit(Sprites.First(s => s.Name == name).Image, 0, 0);

    private static void WaxSeal(Canvas c)
    {
        Part(c, l => l.Rect(11, 13, 1, 3, "a42434").Rect(13, 13, 1, 3, "8c1c30"), 0.6f);
        Part(c, l => l.Ellipse(12.5f, 11.5f, 2.8f, 2.8f, "c42c38").Rect(11, 10, 2, 1, "ec5c54"), 0.65f);
        c.Rect(11, 11, 2, 2, Gold.Light).Px(11, 11, "ffffff");
    }

    private static void AgedGoods()
    {
        foreach (string fruit in new[] { "apple", "cherry", "peach", "orange", "strawberry", "blueberry", "cranberry", "grape", "melon", "blackberry", "apricot", "plum", "pomegranate", "sunfruit", "lemon" })
        {
            Canvas c = Copy($"item_wine_{fruit}");
            Rgba glass = c.Get(6, 12);
            c.Rect(5, 8, 6, 4, Gold.Mid).Rect(5, 8, 6, 1, Gold.Light).Rect(5, 11, 6, 1, Gold.Dark).Rect(7, 9, 2, 2, glass).Px(5, 8, "ffffff");
            Part(c, l => l.Rect(6, 1, 4, 3, "c42c38").Rect(6, 1, 4, 1, "ec5c54").Rect(9, 2, 1, 2, "8c1c30").Px(6, 4, "c42c38").Px(9, 4, "8c1c30").Px(9, 5, "8c1c30"), 0.65f);
            c.Px(13, 3, "ffffff").Px(13, 2, Gold.Light).Px(13, 4, Gold.Light).Px(12, 3, Gold.Light).Px(14, 3, Gold.Light);
            Add($"item_aged_wine_{fruit}", c);
        }

        foreach (string good in new[] { "cheese", "goat_cheese", "ale", "pale_ale" })
        {
            Canvas c = Copy($"item_{good}");
            WaxSeal(c);
            Add($"item_aged_{good}", c);
        }
    }

    private static void HomingCharm()
        => Drawn("homing_charm", c =>
        {
            Rgba cord = "a67a4e";
            c.Line(5, 1, 7, 4, cord).Line(10, 1, 8, 4, cord).Rect(6, 0, 4, 1, cord);
            c.Ellipse(8, 7.5f, 6, 5, Rgba.Hex("7cf4e0", 80));
            Part(c, l => l.Ball(8, 7.5f, 4.2f, 3.8f, Stone), 0.6f);
            c.Line(7, 6, 9, 6, "46c4c0").Line(10, 7, 10, 8, "46c4c0").Line(9, 9, 7, 9, "46c4c0").Px(6, 8, "46c4c0").Px(8, 7, "aef4e4").Px(7, 7, "aef4e4");
            Part(c, l => l.Poly("f2ecdc", (6, 11), (7, 12), (4, 15), (2, 15), (3, 13)).Line(6, 12, 3, 15, "a67a4e"), 0.55f);
            Part(c, l => l.Poly("cc6c3c", (10, 11), (9, 12), (12, 15), (14, 15), (13, 13)).Line(10, 12, 13, 15, "70422a"), 0.55f);
            c.Px(8, 12, "e8b434").Px(2, 5, "d8fcf4").Px(13, 4, "d8fcf4").Px(14, 9, "aef4e4").Px(1, 9, "aef4e4");
        });

    private static Canvas Fountain()
    {
        Canvas c = New(16, 32);
        Rgba water = "5ca4d8";
        Rgba foam = "d4f0fc";
        Part(c, l => l.Poly(Stone.Mid, (0, 23), (16, 23), (14, 31), (2, 31)).Rect(2, 30, 12, 1, Stone.Dark).Line(5, 26, 5, 30, Stone.Dark).Line(10, 26, 10, 30, Stone.Dark));
        Part(c, l => l.Ellipse(8, 23, 8, 3.2f, Stone.Light).Ellipse(8, 23, 6.4f, 2.1f, water).Line(3, 23, 5, 22, foam).Line(10, 24, 12, 23, foam), 0.5f);
        Part(c, l => l.Rect(6, 14, 4, 9, Stone.Mid).Rect(6, 14, 1, 9, Stone.Light).Rect(9, 14, 1, 9, Stone.Dark).Rect(5, 21, 6, 2, Stone.Mid));
        Part(c, l => l.Poly(Stone.Mid, (2, 12), (14, 12), (10, 16), (6, 16)).Ellipse(8, 12, 6.2f, 2.4f, Stone.Light).Ellipse(8, 12, 4.8f, 1.5f, water), 0.6f);
        Part(c, l => l.Rect(7, 7, 2, 5, Stone.Mid).Rect(7, 7, 1, 5, Stone.Light).Ball(8, 6.5f, 2, 1.6f, Stone), 0.6f);

        // The jet and the sheets spilling from the upper bowl into the lower one.
        c.Rect(7, 2, 2, 3, water).Px(7, 1, foam).Px(8, 0, foam).Rect(7, 2, 1, 2, foam);
        c.Px(6, 2, water).Px(5, 3, water).Px(4, 5, foam).Px(4, 7, water).Px(9, 2, water).Px(10, 3, water).Px(11, 5, foam).Px(11, 7, water);
        foreach (int x in new[] { 2, 13 })
        {
            c.Rect(x, 14, 1, 8, water).Px(x, 16, foam).Px(x, 19, foam).Px(x - 1, 22, foam).Px(x + 1, 22, foam);
        }

        return c;
    }

    private static Canvas Weathervane()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(4, 29, 8, 3, Stone.Mid).Rect(4, 29, 8, 1, Stone.Light));
        Part(c, l => l.Rect(7, 18, 2, 11, Wood.Mid).Rect(7, 18, 1, 11, Wood.Light));
        Part(c, l => l.Rect(7, 11, 2, 7, Iron.Mid).Rect(2, 19, 12, 1, Iron.Mid).Ball(8, 17, 1.8f, 1.8f, Gold), 0.6f);
        Part(c, l => l.Rect(0, 19, 3, 3, Gold.Mid).Rect(13, 19, 3, 3, Gold.Mid).Px(0, 19, Gold.Light).Px(13, 19, Gold.Light), 0.6f);
        Part(c, l => l.Rect(2, 14, 12, 1, Gold.Mid).Poly(Gold.Mid, (16, 15), (12, 11), (12, 18)).Poly(Gold.Dark, (1, 11), (4, 14), (1, 18)), 0.6f);

        // The rooster, facing the way the arrow points.
        Ramp copper = new("8c4428", "d87c40", "ffbc78");
        Part(c, l => l.Poly(copper.Dark, (5, 8), (1, 7), (1, 2), (4, 1), (3, 4), (6, 6)).Ball(7.5f, 7.5f, 3.8f, 3, copper).Poly(copper.Mid, (8, 7), (9, 3), (12, 3), (11, 8)).Rect(7, 10, 1, 2, Gold.Mid).Rect(9, 10, 1, 2, Gold.Mid).Line(5, 7, 8, 8, copper.Dark), 0.65f);
        Part(c, l => l.Rect(10, 1, 2, 2, "cc463c").Px(9, 2, "cc463c").Px(12, 5, "cc463c").Px(13, 4, Gold.Light), 0.6f);
        c.Px(10, 4, "2b1a2c");
        return c;
    }

    private static Canvas FounderStatue()
    {
        Canvas c = New(16, 32);
        Ramp marble = new("6c6880", "a8a6b4", "d8d6d8");
        Part(c, l => l.Box(1, 28, 14, 4, Stone));
        Part(c, l => l.Box(3, 21, 10, 7, Stone));
        Part(c, l => l.Box(2, 19, 12, 3, Stone));

        // A settler in a wide hat and long coat, leaning on a spade.
        Part(c, l => l.Rect(5, 16, 2, 3, marble.Mid).Rect(9, 16, 2, 3, marble.Dark));
        Part(c, l => l.Poly(marble.Mid, (5, 8), (11, 8), (12, 17), (4, 17)).Line(5, 9, 4, 16, marble.Light).Line(10, 10, 11, 16, marble.Dark).Line(8, 11, 8, 16, marble.Dark).Rect(5, 13, 6, 1, marble.Dark), 0.6f);
        Part(c, l => l.Rect(6, 5, 4, 3, marble.Light).Rect(7, 8, 2, 1, marble.Light), 0.75f);
        Part(c, l => l.Rect(3, 4, 10, 1, marble.Mid).Rect(6, 1, 4, 3, marble.Mid).Rect(6, 1, 4, 1, marble.Light).Rect(6, 3, 4, 1, marble.Dark), 0.75f);
        Part(c, l => l.Rect(13, 6, 1, 11, marble.Light).Rect(12, 6, 3, 1, marble.Mid).Rect(12, 16, 3, 3, marble.Mid).Rect(12, 16, 1, 3, marble.Light), 0.6f);
        Part(c, l => l.Line(10, 9, 12, 12, marble.Mid).Line(10, 10, 12, 13, marble.Dark).Rect(12, 11, 2, 2, marble.Light), 0.5f);
        c.Px(6, 6, "4c4864").Px(9, 6, "4c4864").Rect(7, 8, 2, 1, marble.Mid);
        c.Rect(5, 23, 6, 3, Gold.Mid).Rect(5, 23, 6, 1, Gold.Light).Rect(5, 25, 6, 1, Gold.Dark).Line(6, 24, 9, 24, "6c4424");
        c.Px(2, 31, "529139").Px(3, 30, "6aaa45").Px(13, 31, "6aaa45");
        return c;
    }

    private static void Prizes()
    {
        Add("fountain", Fountain());
        Add("weathervane", Weathervane());
        Add("founder_statue", FounderStatue());

        // The world sprites are taller than an icon, so each prize gets its own small drawing.
        Drawn("fountain", c =>
        {
            c.Poly(Stone.Mid, (1, 10), (15, 10), (13, 15), (3, 15)).Ellipse(8, 10, 7, 2.4f, Stone.Light).Ellipse(8, 10, 5.4f, 1.4f, "5ca4d8");
            c.Rect(7, 6, 2, 5, Stone.Mid).Rect(7, 6, 1, 5, Stone.Light).Poly(Stone.Mid, (4, 5), (12, 5), (9, 7), (7, 7)).Rect(4, 5, 8, 1, Stone.Light);
            c.Rect(7, 2, 2, 3, "78b8ea").Px(7, 1, "d4f0fc").Px(8, 2, "d4f0fc").Px(5, 2, "78b8ea").Px(4, 3, "78b8ea").Px(10, 2, "78b8ea").Px(11, 3, "78b8ea");
            c.Px(3, 6, "78b8ea").Px(3, 8, "d4f0fc").Px(12, 6, "78b8ea").Px(12, 8, "d4f0fc");
        });
        Drawn("weathervane", c =>
        {
            Ramp copper = new("8c4428", "d87c40", "ffbc78");
            c.Rect(7, 8, 2, 7, Wood.Mid).Rect(5, 14, 6, 1, Stone.Light).Rect(3, 12, 10, 1, Iron.Light).Px(3, 11, Gold.Mid).Px(12, 11, Gold.Mid);
            c.Rect(2, 9, 11, 1, Gold.Mid).Poly(Gold.Mid, (15, 10), (12, 7), (12, 12)).Rect(1, 8, 2, 3, Gold.Dark);
            c.Poly(copper.Dark, (5, 6), (2, 4), (2, 1), (4, 1), (4, 3), (6, 5)).Ball(7.5f, 5.5f, 3.2f, 2.4f, copper).Rect(9, 2, 2, 4, copper.Mid);
            c.Rect(9, 1, 2, 1, "cc463c").Px(11, 3, Gold.Light).Px(10, 3, "2b1a2c").Px(8, 8, Gold.Mid);
        });
        Drawn("founder_statue", c =>
        {
            Ramp marble = new("6c6880", "a8a6b4", "d8d6d8");
            c.Box(2, 13, 12, 2, Stone).Box(4, 10, 8, 3, Stone).Rect(6, 11, 4, 1, Gold.Light);
            c.Poly(marble.Mid, (6, 5), (10, 5), (11, 10), (5, 10)).Line(6, 6, 5, 9, marble.Light).Line(8, 7, 8, 9, marble.Dark);
            c.Rect(6, 3, 4, 3, marble.Light).Rect(4, 2, 8, 1, "6c6880").Rect(6, 0, 4, 2, marble.Mid).Px(6, 4, "4c4864").Px(9, 4, "4c4864");
            c.Rect(12, 3, 1, 8, marble.Light).Rect(11, 10, 3, 2, marble.Mid).Px(11, 7, marble.Light);
        });
    }

    private static void Triumphs()
    {
        Boots();
        LegendaryFish();
        Add("cask", Cask());
        Add("item_cask", CaskIcon());
        AgedGoods();
        HomingCharm();
        Prizes();
    }
}

// Festival treats, dress-up hats, seasonal decorations and the pumpkin spirit.
static partial class Art
{
    private static readonly Ramp Pumpkin = new("b0501c", "ec8428", "ffb84c");
    private static readonly Ramp SnowBall = new("a4b4d4", "e4ecf8", "ffffff");

    private static void Gourd(Canvas c, float cx, float cy, float rx, float ry)
    {
        Part(c, l => l.Ball(cx - (rx * 0.45f), cy, rx * 0.6f, ry * 0.94f, Pumpkin).Ball(cx + (rx * 0.45f), cy, rx * 0.6f, ry * 0.94f, Pumpkin), 0.5f);
        Part(c, l => l.Ball(cx, cy, rx * 0.64f, ry, Pumpkin), 0.35f);
    }

    private static Canvas JackOLantern()
    {
        Canvas c = New(16, 16);
        Gourd(c, 8, 9.5f, 7.4f, 5.4f);
        Part(c, l => l.Rect(7, 2, 2, 3, "5c7c30").Px(9, 2, "5c7c30").Px(7, 2, "8cac48"), 0.6f);
        c.Outline();

        Rgba glow = "fde45c";
        Rgba core = "fffcc8";
        Rgba cut = "6c2410";
        foreach (int x in new[] { 4, 9 })
        {
            c.Px(x + 1, 6, glow).Rect(x, 7, 3, 2, glow).Px(x, 6, cut).Px(x + 2, 6, cut).Px(x + 1, 7, core);
        }

        c.Px(3, 10, glow).Rect(4, 11, 8, 1, glow).Px(12, 10, glow).Rect(5, 12, 6, 1, glow).Rect(6, 11, 4, 1, core);
        c.Px(6, 11, cut).Px(9, 11, cut).Px(8, 12, cut).Rect(5, 13, 6, 1, cut);
        return c;
    }

    private static Canvas Snowman()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Ball(8, 19, 6.4f, 4.4f, SnowBall), 0.55f);
        Part(c, l => l.Line(4, 15, 1, 12, "70422a").Px(1, 14, "70422a").Line(11, 15, 14, 12, "70422a").Px(14, 14, "70422a"), 0.4f);
        Part(c, l => l.Ball(8, 15, 4.6f, 3.4f, SnowBall), 0.55f);
        Part(c, l => l.Ball(8, 8.5f, 4.4f, 4, SnowBall), 0.55f);
        Part(c, l => l.Rect(4, 12, 8, 1, "cc463c").Rect(10, 13, 2, 3, "cc463c").Px(10, 15, "8e2c38"), 0.55f);
        Part(c, l => l.Rect(5, 1, 6, 4, "3c3448").Rect(5, 1, 1, 4, "645878").Rect(5, 3, 6, 1, "cc463c").Rect(3, 5, 10, 1, "3c3448"), 0.6f);
        c.Rect(6, 7, 1, 2, "2b1a2c").Rect(9, 7, 1, 2, "2b1a2c");
        c.Rect(8, 9, 3, 1, "f08c28").Px(11, 9, "c05814").Px(8, 10, "c05814");
        c.Px(8, 15, "3a2434").Px(8, 17, "3a2434").Px(8, 19, "3a2434");
        return c;
    }

    private static void PumpkinSpirit(Canvas c, int f)
    {
        Ramp mist = new(Rgba.Hex("7c68b8", 220), Rgba.Hex("ac9ce0", 225), Rgba.Hex("e4dcff", 235));
        int bob = f;
        int sway = f == 0 ? 1 : -1;
        Part(c, l =>
        {
            l.Poly(mist.Mid, (4, 13 + bob), (12, 13 + bob), (11, 18 + bob), (6, 18 + bob));
            l.Line(5, 14 + bob, 6, 17 + bob, mist.Light).Line(11, 14 + bob, 10, 17 + bob, mist.Dark);
            l.Rect(7 + sway, 18 + bob, 3, 1, mist.Mid).Rect(8 + (sway * 2), 19 + bob, 2, 1, mist.Mid).Px(8 + (sway * 3), 20 + bob, mist.Light);
        }, 0.5f);
        Gourd(c, 8, 9 + bob, 7, 5.4f);
        Part(c, l => l.Rect(7, 2 + bob, 2, 2, "5c7c30").Px(9, 2 + bob - f, "5c7c30").Px(7, 2 + bob, "8cac48"), 0.6f);
        Part(c, l => l.Rect(1, 14 + bob - f, 2, 2, mist.Light), 0.5f);
        Part(c, l => l.Rect(13, 14 + bob - f, 2, 2, mist.Mid), 0.5f);

        Rgba glow = "fff47c";
        Rgba cut = "5c200c";
        c.Rect(4, 7 + bob, 3, 3, cut).Rect(9, 7 + bob, 3, 3, cut).Rect(5, 7 + bob, 2, 2, glow).Rect(9, 7 + bob, 2, 2, glow).Px(5, 7 + bob, "ffffff").Px(9, 7 + bob, "ffffff");
        c.Px(5, 11 + bob, cut).Rect(6, 12 + bob, 4, 1, cut).Px(10, 11 + bob, cut).Rect(7, 11 + bob, 2, 1, glow);
        c.Px(1, 5 + (f * 2), "c8f4ff").Px(14, 18 - (f * 2), "c8f4ff");
    }

    private static Canvas PaintedEgg()
    {
        Canvas egg = New(16, 16);
        for (int y = 1; y < 15; y++)
        {
            float t = (y + 0.5f - 8.2f) / 6.8f;
            float half = 5.8f * MathF.Sqrt(Math.Max(0, 1 - (t * t))) * (t < 0 ? 1 + (t * 0.24f) : 1);
            for (int x = 0; x < 16; x++)
            {
                float dx = x + 0.5f - 8;
                if (MathF.Abs(dx) > half)
                {
                    continue;
                }

                int wave = (x % 4) is 1 or 2 ? 0 : 1;
                Rgba paint = y < 4 ? "e8708c"
                    : y == 4 + wave ? "fffcf0"
                    : y < 7 ? "46b4d8"
                    : y < 10 ? (y == 8 && x % 3 == 1 ? "d8344c" : "fcd438")
                    : y == 10 + wave ? "fffcf0"
                    : y < 13 ? "58ac48"
                    : "9460c4";
                float lit = ((-dx / 5.8f) - t) * 0.707f;
                egg.Px(x, y, lit > 0.38f ? paint.Mix("fff1bd", 0.34f) : lit < -0.32f ? paint.Mix("3b2149", 0.3f) : paint);
            }
        }

        return egg.Px(5, 3, "ffffff").Px(6, 2, "ffffff");
    }

    private static void Seasonal()
    {
        Add("item_painted_egg", PaintedEgg().Outline());
        Drawn("pumpkin_candy", c =>
        {
            Ramp foil = new("c05c14", "f8941c", "ffcc58");
            c.Poly("fcd870", (4, 8), (0, 4), (0, 12)).Line(1, 6, 3, 8, "e8a83c").Line(1, 10, 3, 8, "fff4b8");
            c.Poly("fcd870", (12, 8), (16, 4), (16, 12)).Line(14, 6, 12, 8, "fff4b8").Line(14, 10, 12, 8, "e8a83c");
            Part(c, l =>
            {
                l.Ball(8, 8, 4.4f, 4.6f, foil);
                l.Line(7, 4, 6, 6, "5c2c6c").Line(6, 6, 6, 9, "5c2c6c").Line(6, 9, 7, 11, "5c2c6c").Line(9, 4, 10, 6, "5c2c6c").Line(10, 6, 10, 9, "5c2c6c").Line(10, 9, 9, 11, "5c2c6c");
            });
            c.Px(5, 6, "ffffff");
        });
        Add("jack_o_lantern", JackOLantern());
        Add("item_jack_o_lantern", JackOLantern());
        Add("snowman", Snowman());
        Drawn("snowman", c =>
        {
            Part(c, l => l.Ball(8, 11.5f, 5, 3.8f, SnowBall), 0.55f);
            Part(c, l => l.Ball(8, 6.5f, 3.6f, 3.2f, SnowBall), 0.55f);
            Part(c, l => l.Rect(5, 1, 6, 3, "3c3448").Rect(5, 3, 6, 1, "cc463c").Rect(4, 4, 8, 1, "3c3448"), 0.6f);
            c.Rect(5, 9, 6, 1, "cc463c").Rect(10, 10, 1, 2, "cc463c");
            c.Px(6, 6, "2b1a2c").Px(9, 6, "2b1a2c").Rect(8, 7, 3, 1, "f08c28").Px(11, 7, "c05814");
            c.Px(7, 11, "3a2434").Px(7, 13, "3a2434").Line(3, 10, 1, 8, "70422a").Line(12, 10, 14, 8, "70422a");
        });
        Add("enemy_spirit", Frames(16, 24, PumpkinSpirit));
    }
}

// The desert: its sand and scenery, the caravan, what lives and grows there, and the goods that came with it.
static partial class Art
{
    private static Canvas Dune(string name, bool pebbles)
    {
        Random rng = Seeded(name);
        Rgba sand = "dca054";
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, sand);
        Mottle(c, rng, sand, 0.05f, 3);
        Speckle(c, rng, "d69a50", 24);
        Speckle(c, rng, "e2a85c", 18);

        // Wind ripples: short arcs, a lit crest over a shaded trough, set differently in each variant so that no lattice shows.
        foreach (int band in new[] { 2, 10 })
        {
            int left = rng.Next(16);
            int y = band + rng.Next(4);
            int length = 5 + rng.Next(4);

            for (int i = 0; i < length; i++)
            {
                int arc = i < 2 || i >= length - 2 ? 0 : -1;
                c.Wrap(left + i, y + arc, "e9b66a");
                c.Wrap(left + i, y + arc + 1, "cd8f4c");
            }
        }

        if (pebbles)
        {
            foreach ((int x, int y) in new[] { (6, 8), (12, 15) })
            {
                c.Wrap(x, y, "f4d49c");
                c.Wrap(x + 1, y, "a86c44");
                c.Wrap(x, y + 1, "b87c48");
            }
        }

        return c;
    }

    private static Canvas Cactus()
    {
        Canvas c = New(16, 32);
        Ramp skin = new("2c6444", "4c9450", "8cc464");
        Part(c, l => l.Rect(1, 11, 4, 8, skin.Mid).Rect(2, 10, 2, 1, skin.Mid).Rect(1, 11, 1, 7, skin.Light).Rect(4, 11, 1, 5, skin.Dark).Rect(3, 16, 5, 4, skin.Mid).Rect(3, 19, 4, 1, skin.Dark), 0.6f);
        Part(c, l => l.Rect(11, 7, 4, 8, skin.Mid).Rect(12, 6, 2, 1, skin.Mid).Rect(11, 7, 1, 6, skin.Light).Rect(14, 7, 1, 8, skin.Dark).Rect(8, 12, 5, 4, skin.Mid).Rect(8, 15, 6, 1, skin.Dark), 0.6f);
        Part(c, l => l.Rect(5, 4, 6, 27, skin.Mid).Rect(6, 3, 4, 1, skin.Mid).Rect(5, 4, 1, 27, skin.Light).Rect(6, 3, 1, 27, skin.Light).Rect(8, 4, 1, 27, skin.Dark).Rect(10, 4, 1, 27, skin.Dark), 0.6f);

        // Spines down the ribs, and a bloom on the crown.
        foreach ((int x, int y) in new[] { (7, 6), (9, 9), (7, 12), (9, 15), (7, 18), (9, 21), (7, 24), (9, 27), (2, 12), (3, 15), (13, 8), (12, 11), (5, 22), (10, 25) })
        {
            c.Px(x, y, "f4f0c0");
        }

        Part(c, l => l.Rect(6, 1, 4, 2, "ec6c94").Px(5, 1, "ec6c94").Px(10, 1, "ec6c94").Px(6, 0, "ffa8c0").Px(9, 0, "ffa8c0").Rect(7, 1, 2, 1, "fce060"), 0.55f);
        Part(c, l => l.Rect(2, 30, 3, 2, "b87c48").Px(2, 30, "f0c074").Rect(11, 29, 3, 2, "b87c48").Px(11, 29, "f0c074").Px(13, 31, "b87c48"), 0.55f);
        return c;
    }

    private static Canvas DesertBones()
    {
        Canvas c = New(16, 16);
        Ramp bone = new("a8907c", "e0d0b0", "fff8e0");

        // A ribcage half sunk in the sand, with a horned skull lying before it.
        Dictionary<char, Rgba> pal = With(('1', "f4e8c8"), ('2', "c8b494"), ('3', "fff8e0"), ('h', "a8886c"), ('k', "3a2434"));
        // Ribs are shaded on one side only, so that the ground shows between them.
        foreach (int x in new[] { 1, 4, 7 })
        {
            c.Line(x + 2, 7, x + 1, 8, "6c5460").Line(x + 1, 8, x + 1, 11, "6c5460").Line(x + 1, 11, x + 2, 13, "6c5460");
            c.Line(x + 1, 7, x, 8, pal['3']).Line(x, 8, x, 11, pal['1']).Line(x, 11, x + 1, 13, pal['2']);
        }

        c.Line(1, 6, 8, 6, pal['1']).Line(1, 5, 8, 5, "6c5460").Line(2, 14, 9, 14, Rgba.Hex("6c3c28", 110));
        Part(c, l => l.Stamp(8, 4, pal,
            "h......h",
            "h......h",
            "hh3333hh",
            ".311111.",
            "1kk11kk1",
            "1kk11kk2",
            ".111112.",
            "..1112..",
            "..k12k..",
            "..1222.."), 0.7f);
        c.Px(1, 14, "b87c48").Px(2, 14, "f0c074").Px(6, 14, "b87c48").Px(7, 14, "f0c074");
        return c;
    }

    // A desert trader's stall: a peaked tent of striped cloth over a counter of wares.
    private static Canvas Caravan()
    {
        Canvas c = New(48, 56);
        Ramp red = "c84c34";
        Ramp cream = "f4e0b4";
        Ramp teal = "2c8c8c";

        // The back cloth, with a hanging carpet.
        Part(c, l => l.Rect(5, 15, 38, 39, "4c2c40").Rect(5, 15, 38, 4, "341e30"));
        Part(c, l => l.Rect(18, 23, 12, 15, teal.Mid).Rect(20, 25, 8, 11, "e8b434").Rect(22, 28, 4, 5, red.Mid).Rect(18, 23, 12, 1, teal.Light).Px(19, 38, "f4e0b4").Px(22, 38, "f4e0b4").Px(25, 38, "f4e0b4").Px(28, 38, "f4e0b4"), 0.6f);
        Part(c, l => l.Rect(3, 14, 3, 41, Wood.Mid).Rect(3, 14, 1, 41, Wood.Light).Rect(42, 14, 3, 41, Wood.Mid).Rect(44, 14, 1, 41, Wood.Dark));

        // Stripes fan down from the peak.
        Part(c, l =>
        {
            Canvas shape = New(48, 56).Poly(cream.Mid, (22, 4), (26, 4), (33, 9), (47, 17), (1, 17), (15, 9));
            for (int y = 4; y < 17; y++)
            {
                for (int x = 0; x < 48; x++)
                {
                    if (!shape.Solid(x, y))
                    {
                        continue;
                    }

                    float u = (x + 0.5f - 24) / (y - 1f);
                    int band = (int)MathF.Floor((u + 10) / 0.42f);
                    Ramp cloth = band % 2 == 0 ? red : cream;
                    l.Px(x, y, x < 17 ? cloth.Light : x > 33 ? cloth.Dark : cloth.Mid);
                }
            }
        });
        Part(c, l =>
        {
            for (int x = 1; x < 46; x += 6)
            {
                Rgba tone = x % 12 == 1 ? red.Mid : teal.Mid;
                l.Rect(x, 17, 6, 2, tone).Rect(x + 1, 19, 4, 1, tone).Rect(x + 2, 20, 2, 1, tone);
            }

            l.Rect(1, 16, 46, 1, "e8b434");
        }, 0.6f);
        Part(c, l => l.Rect(23, 1, 2, 4, Wood.Mid).Poly(teal.Mid, (25, 0), (32, 2), (25, 4)).Line(25, 1, 28, 2, teal.Light), 0.6f);

        // Wares on the counter: a jar, a heap of cactus fruit, sunfruit and a brass lamp.
        Part(c, l => l.Ball(11, 43, 3.4f, 3.6f, new Ramp("8c4428", "c8743c", "f0a860")).Rect(10, 38, 3, 2, "c8743c").Rect(9, 38, 5, 1, "f0a860").Rect(8, 43, 7, 1, teal.Mid), 0.6f);
        Part(c, l => l.Ball(18, 45, 2, 2.2f, new Ramp("8c1c50", "d8387c", "ff80a8")).Ball(22, 45, 2, 2.2f, new Ramp("8c1c50", "d8387c", "ff80a8")).Ball(20, 43, 2, 2.2f, new Ramp("8c1c50", "d8387c", "ff80a8")), 0.55f);
        Part(c, l => l.Ball(27.5f, 45, 2.2f, 2.2f, new Ramp("c8641c", "fcc41c", "fff078")).Ball(31.5f, 45, 2.2f, 2.2f, new Ramp("c8641c", "fcc41c", "fff078")).Px(28, 42, "4c9c3e").Px(32, 42, "4c9c3e"), 0.55f);
        Part(c, l => l.Ellipse(37, 44.5f, 3.5f, 2, Gold.Mid).Rect(35, 46, 5, 1, Gold.Dark).Rect(36, 41, 2, 2, Gold.Mid).Line(40, 44, 42, 42, Gold.Mid).Px(35, 43, Gold.Light).Px(36, 43, Gold.Light), 0.6f);
        c.Px(42, 40, "fff4b0").Px(42, 39, "fcc848");

        // The counter, draped in a striped rug.
        Part(c, l => l.Box(5, 47, 38, 8, Wood).Rect(5, 47, 38, 1, PaleWood.Light).Rect(14, 48, 1, 6, Wood.Dark).Rect(33, 48, 1, 6, Wood.Dark));
        Part(c, l =>
        {
            l.Rect(16, 47, 16, 6, red.Mid).Rect(16, 49, 16, 1, "e8b434").Rect(16, 51, 16, 1, teal.Mid).Rect(16, 47, 16, 1, red.Light);
            for (int x = 16; x < 32; x += 3)
            {
                l.Px(x, 53, cream.Mid);
            }
        }, 0.6f);

        // A rolled carpet leaning at one side and a sack at the other.
        Part(c, l => l.Poly(teal.Mid, (1, 54), (6, 33), (10, 34), (5, 55)).Line(3, 52, 7, 34, teal.Light).Line(3, 46, 7, 47, "e8b434").Line(5, 39, 9, 40, "e8b434").Ellipse(8, 33.5f, 2, 1.3f, cream.Mid), 0.6f);
        Part(c, l => l.Ball(42.5f, 51, 4.5f, 4.2f, new Ramp("8c6c44", "c8a46c", "ecd098")).Rect(41, 45, 3, 3, "c8a46c").Rect(40, 47, 5, 1, red.Mid), 0.6f);
        return c;
    }

    private static void DesertForage()
    {
        Drawn("cactus_fruit", c =>
        {
            Ramp skin = new("8c1c50", "d8387c", "ff80a8");
            Part(c, l => l.Ball(8, 9.5f, 4.8f, 5.5f, skin), 0.65f);
            Part(c, l => l.Rect(6, 2, 4, 2, "4c9450").Px(6, 2, "8cc464").Px(9, 3, "2c6444"), 0.6f);
            foreach ((int x, int y) in new[] { (6, 6), (9, 7), (5, 9), (8, 10), (11, 10), (6, 12), (9, 13) })
            {
                c.Px(x, y, "fff0b0").Px(x, y + 1, skin.Dark);
            }
        });
        Drawn("desert_rose", c =>
        {
            Ramp petal = new("b83c60", "f4708c", "ffc0c8");
            Ramp stem = new("7c5c4c", "a88870", "d0b498");
            Part(c, l => l.Ball(8, 13, 3, 2.2f, stem).Rect(7, 9, 2, 4, stem.Mid).Line(7, 11, 4, 10, stem.Mid), 0.6f);
            Part(c, l => l.Poly("4c9450", (4, 10), (1, 8), (2, 11)).Poly("4c9450", (9, 11), (14, 9), (13, 12)).Line(10, 11, 13, 10, "8cc464"), 0.55f);
            foreach ((float x, float y) in new[] { (8f, 2.8f), (4.6f, 5.2f), (11.4f, 5.2f), (5.8f, 8.6f), (10.2f, 8.6f) })
            {
                Part(c, l => l.Ball(x, y, 2.6f, 2.4f, petal), 0.4f);
            }

            c.Rect(7, 5, 2, 2, "fce060").Px(7, 5, "fff8c0").Px(6, 6, petal.Dark).Px(9, 6, petal.Dark).Px(8, 4, petal.Dark).Px(8, 7, petal.Dark);
        });
    }

    private static void DesertFish()
    {
        Dictionary<char, Rgba> Colors(Rgba belly, Rgba body, Rgba back, Rgba fin, Rgba mark) => With(('1', belly), ('2', body), ('3', back), ('4', fin), ('5', mark));
        Item("sand_darter", Colors("fff4d4", "e8c878", "b08c4c", "d8a45c", "70482c"),
            "..............",
            "..............",
            "..............",
            "..............",
            "......444.....",
            "4....333333...",
            "44.3353353333.",
            ".42252252222k2",
            "44.1111111111.",
            "4.....44..4...",
            "..............",
            "..............",
            "..............",
            "..............");
        Item("oasis_perch", Colors("f4f0c0", "3cc0a0", "1c7478", "f47c34", "145060"),
            "..............",
            ".....4.4.4....",
            ".....444444...",
            "4...33533533..",
            "44.3253253253.",
            "442252252252k2",
            ".4225225225222",
            "44225225225221",
            "44.1111111111.",
            "4...11111111..",
            ".....44..44...",
            ".....4...4....",
            "..............",
            "..............");
        Item("dune_eel", Colors("fce4a8", "e48c3c", "a45428", "f4b458", "5c2c20"),
            "..............",
            "..............",
            "...444........",
            "..33333.......",
            ".3352533...333",
            "33222223..332k",
            "322111223.3222",
            "42...12253221.",
            "4.....1222221.",
            ".......12521..",
            "........111...",
            "..............",
            "..............",
            "..............");
        foreach (string fish in new[] { "sand_darter", "oasis_perch", "dune_eel" })
        {
            SmokedFish(fish);
        }

        Roe("sand_darter", "e8c46c", "a45c2c");
        Roe("oasis_perch", "48d0a8", "e86c30");
        Roe("dune_eel", "f4883c", "70382c");
    }

    // Two frames of a scarab or desert moth, and the one caught in the net.
    private static void DesertInsects()
    {
        Rgba leg = "2b1a2c";
        Ramp jewel = new("145c68", "1ca088", "7ce8b4");
        void Shell(Canvas c, float cy, float rx, float ry)
        {
            int top = (int)(cy - ry);
            c.Rect(6, top - 3, 4, 2, jewel.Dark).Rect(5, top - 1, 6, 3, jewel.Mid).Ball(8, cy + 1, rx, ry, jewel);
            c.Line(8, top + 2, 8, (int)(cy + ry), "0c3440").Rect(5, top + 1, 6, 1, Gold.Mid).Px(6, top - 1, "baffe0");
            c.Px(5, (int)cy, "baffe0").Px(5, (int)cy - 1, "baffe0").Px(10, (int)cy + 2, Gold.Light);
        }

        Critter("scarab", (c, f) => Shell(c, 9, 4, 4), (c, f) =>
        {
            SixLegs(c, f, 2, 6, leg);
            Pair(c, 6, 1 + f, Gold.Dark);
            Pair(c, 5, f, Gold.Dark);
        });
        Specimen("scarab", c => Shell(c, 8.5f, 5, 5), c =>
        {
            SixLegs(c, 0, 1, 6, leg);
            Pair(c, 6, 0, Gold.Dark);
            Pair(c, 5, 0, Gold.Dark);
        });

        Dictionary<char, Rgba> moth = With(('1', "f4d8a0"), ('2', "c89458"), ('3', "8c4c34"), ('4', "e86c4c"));
        Rgba feeler = "5c3428";
        Critter("desert_moth", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 5, moth, "......33", "2211...3", "21111113", ".2143113", "..221133", "...2443.", ".....22.");
            }
            else
            {
                Mirrored(c, 4, moth, "......33", "...22..3", "...21113", "...21433", "....2113", "....2443", ".....23.", "......2.");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 4 - f, feeler);
            Pair(c, 5, 3 - f, feeler);
            Pair(c, 4, 3 - f, feeler);
        });
        Specimen("desert_moth", c => Mirrored(c, 4, moth, "......33", "222....3", "2111...3", "21331113", ".2314113", "..211133", "...22443", "...2443.", "....22.."), c =>
        {
            Pair(c, 6, 3, feeler);
            Pair(c, 5, 2, feeler);
            Pair(c, 4, 2, feeler);
            Pair(c, 4, 1, feeler);
        });
    }

    // A sand scorpion facing right, its sting curled over its back; the second frame snaps and steps.
    private static void Scorpion(Canvas c, int f)
    {
        Dictionary<char, Rgba> pal = With(('1', "f4a850"), ('2', "c8602c"), ('3', "8c3420"), ('4', "5c241c"), ('s', "ffe070"), ('k', "1c0c14"));
        Rgba leg = "5c241c";
        for (int i = 0; i < 4; i++)
        {
            int x = 6 + (i * 3);
            int step = (i + f) % 2;
            c.Line(x, 12, x - 2 + step, 13, leg).Line(x - 2 + step, 13, x - 3 + (step * 2), 15, leg);
        }

        // The tail loops high and clear of the back.
        c.Stamp(0, 1, pal,
            "......1111..............",
            "....11222211............",
            "...1223..32221..........",
            "..123......3223.........",
            "..23........33..........",
            ".123........ss..........",
            ".223.........s..........",
            ".123....................",
            "..223...................",
            "..1223..................");
        c.Stamp(3, 9, pal,
            "..1111111111..",
            ".222322322321.",
            "22232232232k22",
            ".333333333333.");
        string[] raised = f == 0
            ?
            [
                "..1111.",
                ".122223",
                "1223...",
                "2223...",
                ".222223",
                "..333..",
            ]
            :
            [
                ".......",
                "..1111.",
                ".122222",
                "1223333",
                ".222223",
                "..333..",
            ];
        c.Stamp(17, 4, pal, raised);
        c.Line(15, 10, 18, 9, "c8602c").Line(15, 11, 18, 10, "8c3420");
        c.Line(16, 12, 19, 13, "8c3420").Stamp(19, 12, pal, ".222.", "223..", ".2333");
        c.Outline(0.55f);
    }

    // A banded sand serpent slithering right with its head reared; the second frame ripples and flicks its tongue.
    private static void Serpent(Canvas c, int f)
    {
        Ramp scale = new("9c5c28", "e0a448", "fcdc80");
        Rgba band = "7c3820";
        for (int x = 1; x <= 15; x++)
        {
            int y = 12 + (int)MathF.Round(MathF.Sin((x * 0.74f) + (f * 1.5f)) * 2.1f);
            int top = x < 4 ? y : y - 1;
            c.Rect(x, top, 1, y - top + 2, scale.Mid).Px(x, top, scale.Light).Px(x, y + 1, scale.Dark);
            if (x % 4 == 2)
            {
                c.Rect(x, top, 1, y - top + 2, band);
            }
        }

        // The neck rises off the last bend.
        int end = 12 + (int)MathF.Round(MathF.Sin((15 * 0.74f) + (f * 1.5f)) * 2.1f);
        c.Poly(scale.Mid, (14, end - 1), (15, 6), (16, 4), (19, 4), (18, 8), (17, end + 2), (15, end + 2));
        c.Line(18, 6, 17, end, "fff0c0").Line(17, 6, 16, end, "fff0c0").Line(15, 7, 14, end - 1, scale.Light);
        c.Px(15, 7, band).Px(16, 7, band).Px(14, 9, band).Px(15, 9, band);
        c.Stamp(15, 1, With(('1', scale.Light), ('2', scale.Mid), ('3', scale.Dark), ('y', "fce040"), ('k', "1c0c14"), ('b', band)),
            ".1111..",
            "12yk11.",
            "22bk2221",
            "2222222.",
            ".33333..");
        c.Px(22, 4, "e8344c");
        if (f == 0)
        {
            c.Px(23, 3, "e8344c").Px(23, 5, "e8344c");
        }

        c.Outline(0.55f);
    }

    private static void DesertEnemies()
    {
        Add("enemy_scorpion", Frames(24, 16, Scorpion));
        Add("enemy_serpent", Frames(24, 16, Serpent));
        Drawn("chitin", c =>
        {
            Ramp plate = new("4c1c24", "943c28", "e0843c");

            // A broken dome of shed armor with ridged bands and a jagged lower edge.
            Part(c, l => l.Poly(plate.Mid, (0, 11), (1, 6), (5, 2), (11, 2), (15, 6), (16, 11), (13, 10), (12, 15), (10, 11), (8, 14), (6, 11), (3, 14), (3, 10)), 0.65f);
            c.Line(2, 6, 5, 3, plate.Light).Line(5, 3, 10, 3, plate.Light).Line(11, 4, 13, 6, plate.Light);
            foreach (int y in new[] { 5, 8 })
            {
                c.Line(2, y + 2, 5, y, plate.Dark).Line(5, y, 10, y, plate.Dark).Line(10, y, 13, y + 2, plate.Dark);
                c.Line(5, y + 1, 10, y + 1, plate.Light);
            }

            c.Px(4, 5, "ffd890").Px(5, 4, "ffd890").Px(6, 4, "ffd890");
        });
        Drawn("serpent_scale", c =>
        {
            Ramp pearl = new("8c5424", "e0a040", "fce490");
            Part(c, l => l.Poly(pearl.Dark, (9, 1), (13, 1), (15, 4), (15, 7), (12, 11), (9, 7), (8, 4)).Line(10, 2, 13, 2, pearl.Mid).Line(12, 3, 12, 9, pearl.Mid), 0.65f);
            Part(c, l =>
            {
                l.Poly(pearl.Mid, (3, 3), (9, 3), (12, 7), (11, 10), (6, 15), (1, 10), (0, 7));
                l.Line(3, 4, 8, 4, pearl.Light).Line(3, 4, 1, 7, pearl.Light);
                l.Line(2, 9, 6, 12, pearl.Dark).Line(6, 12, 10, 9, pearl.Dark);
                l.Line(3, 7, 6, 9, "2c9c8c").Line(6, 9, 9, 7, "2c9c8c").Line(4, 6, 6, 8, "7ce0b8");
                l.Line(6, 5, 6, 13, pearl.Dark);
            }, 0.65f);
            c.Px(3, 5, "ffffff").Px(4, 5, "fffce0").Px(3, 6, "fffce0");
        });
    }

    private static Canvas SunfruitCrop(int stage)
    {
        if (stage == 0)
        {
            return Crop("sunfruit", 0);
        }

        Canvas c = New(16, 16);
        Ramp blade = new("3c6c38", "689c3c", "b0cc50");
        if (stage == 1)
        {
            c.Line(8, 14, 8, 9, blade.Mid).Line(7, 14, 4, 9, blade.Mid).Line(9, 14, 12, 9, blade.Mid);
            c.Line(7, 13, 4, 10, blade.Dark).Line(9, 13, 12, 10, blade.Dark);
            c.Px(8, 8, blade.Light).Px(4, 8, blade.Light).Px(12, 8, blade.Light);
            return c.Outline(0.6f);
        }

        // A rosette of stiff pointed leaves.
        foreach ((int x, int y) in new[] { (1, 8), (3, 4), (8, 3), (13, 4), (15, 8), (1, 12), (15, 12) })
        {
            c.Poly(blade.Mid, (7, 14), (x, y), (10, 13)).Line(8, 13, x, y, x < 8 ? blade.Light : blade.Dark);
        }

        c.Ball(8, 13, 4, 2, blade);
        Ramp gold = new("d0641c", "fcc41c", "fff078");
        if (stage == 2)
        {
            foreach ((int x, int y) in new[] { (5, 8), (11, 9), (8, 6) })
            {
                c.Ball(x, y, 1.7f, 1.7f, new Ramp("8c7c24", "d4b030", "f4dc60"));
            }
        }
        else
        {
            foreach ((int x, int y) in new[] { (5, 10), (11, 10), (8, 5) })
            {
                Part(c, l =>
                {
                    l.Px(x - 3, y, "f87c1c").Px(x + 2, y, "f87c1c").Px(x - 1, y - 3, "f87c1c").Px(x, y - 3, "f87c1c").Px(x - 3, y - 1, "f87c1c").Px(x + 2, y - 1, "f87c1c");
                    l.Ball(x, y, 2.5f, 2.5f, gold);
                }, 0.5f);
                c.Px(x - 1, y - 1, "fffcd0");
            }
        }

        return c.Outline(0.6f);
    }

    private static void Sunfruit()
    {
        for (int stage = 0; stage < 4; stage++)
        {
            Add($"crop_sunfruit_{stage}", SunfruitCrop(stage));
        }

        SeedPacket("sunfruit", ["o.OO.o", ".OYYO.", "OYYyyO", "OYyyoO", ".Oyoo.", "o.OO.o"]);
        Drawn("sunfruit", c =>
        {
            Ramp gold = new("d0641c", "fcc41c", "fff078");

            // Short orange points ring the fruit like rays.
            foreach ((int x0, int y0, int x1, int y1, int x2, int y2) in new[] { (4, 6, 1, 6, 3, 10), (12, 6, 15, 6, 13, 10), (4, 11, 2, 14, 7, 13), (12, 11, 14, 14, 9, 13), (4, 8, 3, 3, 8, 5), (12, 8, 13, 3, 8, 5) })
            {
                c.Poly("f8881c", (x0, y0), (x1, y1), (x2, y2));
            }

            Part(c, l => l.Ball(8, 9, 5, 5, gold), 0.45f);
            c.Line(6, 7, 6, 11, "f4a41c").Line(10, 7, 10, 11, "e8901c").Px(6, 6, "fffcd0").Px(7, 5, "fffcd0");
            Part(c, l => l.Poly("4c9c3e", (8, 5), (5, 2), (3, 3), (5, 5)).Poly("4c9c3e", (8, 5), (10, 1), (13, 1), (11, 4)).Line(8, 4, 11, 2, "8ccc50").Rect(7, 3, 2, 2, "6c4424"), 0.55f);
        });
    }

    private static void DesertDishes()
    {
        Item("cactus_salad",
            "..............",
            "..............",
            "......jJ......",
            "...GGjjqGg....",
            "..GGgfjqgGGf..",
            ".GYGfGGggjJgg.",
            ".GgfGgYGfjqgf.",
            ".gggGGfGgGGgf.",
            ".BBBBBBBBBBBd.",
            "..BEbbbbbbbd..",
            "..bbbbbbbbdd..",
            "...dddddddd...",
            "..............",
            "..............");
        Drawn("sunfruit_tart", c =>
        {
            Ramp crust = new("9c5c28", "d89444", "f8cc7c");
            Part(c, l => l.Ellipse(8, 10.5f, 7.5f, 4, crust.Dark).Rect(1, 8, 14, 3, crust.Mid).Ellipse(8, 8, 7.5f, 4.5f, crust.Mid), 0.65f);
            c.Ellipse(8, 8, 5.8f, 3.2f, "f8a01c").Px(2, 7, crust.Light).Px(3, 5, crust.Light).Px(5, 4, crust.Light).Px(7, 3, crust.Light);
            for (int x = 2; x < 15; x += 2)
            {
                c.Px(x, 12, crust.Dark).Px(x, 11, crust.Light);
            }

            foreach ((float x, float y) in new[] { (5f, 7f), (10.5f, 7f), (8f, 9.5f) })
            {
                c.Ellipse(x, y, 2.4f, 1.6f, "fcd428").Px((int)x, (int)y, "fff8a0").Px((int)x - 1, (int)y - 1, "fff8a0").Px((int)x + 1, (int)y, "e8901c");
            }

            c.Px(8, 6, "4c9c3e").Px(9, 5, "8ccc50").Px(7, 5, "8ccc50");
        });
    }

    // A squat helper of stone and fired clay with a harvest basket on its back.
    private static Canvas HarvestGolem()
    {
        Canvas c = New(16, 24);
        Ramp clay = new("94442c", "c86c40", "ec9c64");

        // The basket rides high behind the shoulders, heaped with greens and fruit.
        Part(c, l => l.Ball(5, 5, 2.4f, 2.4f, new Ramp("2c6430", "4c9c3c", "8ccc50")).Ball(11, 5, 2.4f, 2.4f, new Ramp("c8641c", "fcc41c", "fff078")).Ball(8, 4, 2.4f, 2.4f, new Ramp("98202c", "dc3834", "ff8058")), 0.55f);
        Part(c, l =>
        {
            l.Rect(2, 6, 12, 8, PaleWood.Mid).Rect(2, 6, 12, 1, PaleWood.Light);
            for (int x = 3; x < 14; x += 2)
            {
                l.Rect(x, 8, 1, 5, PaleWood.Dark);
            }

            l.Rect(2, 10, 12, 1, Wood.Mid);
        });
        Part(c, l => l.Box(3, 19, 4, 4, Stone).Box(9, 19, 4, 4, Stone).Rect(2, 22, 5, 2, Stone.Dark).Rect(9, 22, 5, 2, Stone.Dark));
        Part(c, l => l.Poly(clay.Mid, (3, 14), (13, 14), (14, 17), (12, 21), (4, 21), (2, 17)).Line(3, 15, 3, 18, clay.Light).Line(13, 15, 12, 20, clay.Dark).Rect(4, 20, 8, 1, clay.Dark), 0.6f);
        Part(c, l => l.Ball(1.8f, 17, 1.8f, 2, Stone).Ball(1.8f, 20, 1.9f, 1.8f, clay), 0.55f);
        Part(c, l => l.Ball(14.2f, 17, 1.8f, 2, Stone).Ball(14.2f, 20, 1.9f, 1.8f, clay), 0.55f);

        // A round stone head with glowing eyes and a sprout on top.
        Part(c, l => l.Poly(Stone.Mid, (5, 9), (11, 9), (13, 11), (13, 15), (11, 16), (5, 16), (3, 15), (3, 11)).Line(5, 9, 10, 9, Stone.Light).Line(3, 11, 3, 14, Stone.Light).Line(12, 12, 12, 15, Stone.Dark).Rect(4, 11, 8, 1, Stone.Dark), 0.65f);
        c.Rect(5, 12, 2, 2, "fcd040").Rect(9, 12, 2, 2, "fcd040").Px(5, 12, "fff8c0").Px(9, 12, "fff8c0").Rect(7, 15, 2, 1, "3a2434");
        c.Px(8, 18, "fcd040").Px(7, 17, "e8a030").Px(9, 17, "e8a030").Px(7, 19, "e8a030").Px(9, 19, "e8a030");
        c.Px(10, 9, "5c9434").Px(11, 8, "8ccc50").Px(9, 8, "5c9434");
        return c;
    }

    // The caravan road, drifted over: two dunes, a wagon wheel and the posts that marked the way.
    private static Canvas Dunegate()
    {
        Canvas c = New(48, 32);
        Ramp sand = new("a8743c", "d8a458", "f4cc80");
        Ramp timber = new("4c2c24", "7c4c30", "a87040");

        void Post(int x, int y, int h) => Part(c, l => l.Rect(x, y, 3, h, timber.Mid).Rect(x, y, 1, h, timber.Light).Rect(x + 2, y, 1, h, timber.Dark), 0.65f);

        Post(5, 4, 22);
        Post(40, 8, 18);
        Part(c, l => l.Line(8, 9, 22, 13, timber.Mid).Line(8, 10, 22, 14, timber.Dark), 0.6f);

        // The wheel of a wagon that never got through.
        Part(c, l => l.Ellipse(31, 15, 9, 9, timber.Mid).Ellipse(31, 15, 6, 6, sand.Dark), 0.65f);
        c.Line(31, 9, 31, 21, timber.Light).Line(25, 15, 37, 15, timber.Light).Line(27, 11, 35, 19, timber.Mid).Line(35, 11, 27, 19, timber.Mid).Ball(31.5f, 15.5f, 2, 2, timber);

        Part(c, l => l.Ellipse(13, 27, 13, 8, sand.Mid).Ellipse(34, 28, 14, 7, sand.Mid).Ellipse(24, 29, 12, 4, sand.Mid), 0.6f);

        foreach ((int x, int y, int n) in new[] { (5, 22, 7), (9, 25, 6), (29, 23, 8), (34, 27, 6), (20, 29, 5) })
        {
            c.Rect(x, y, n, 1, sand.Light).Rect(x + 2, y + 1, n - 2, 1, sand.Dark);
        }

        return c;
    }

    private static void Desert()
    {
        Add("dune0", Dune("dune0", false));
        Add("dune1", Dune("dune1", true));
        Add("dune2", Dune("dune2", false));
        Add("dune3", Dune("dune3", false));
        Add("cactus", Cactus());
        Add("desert_bones", DesertBones());
        Add("caravan", Caravan());
        Add("obstacle_dunegate", Dunegate());
        DesertForage();
        DesertFish();
        DesertInsects();
        DesertEnemies();
        Sunfruit();
        DesertDishes();
        Add("harvest_golem", HarvestGolem());

        // The world sprite is taller than an icon, so the golem gets its own small drawing.
        Drawn("harvest_golem", c =>
        {
            Ramp clay = new("94442c", "c86c40", "ec9c64");
            Part(c, l => l.Ball(5.5f, 3, 2, 2, new Ramp("2c6430", "4c9c3c", "8ccc50")).Ball(10.5f, 3, 2, 2, new Ramp("c8641c", "fcc41c", "fff078")), 0.55f);
            Part(c, l => l.Box(3, 3, 10, 5, PaleWood).Rect(5, 5, 1, 2, PaleWood.Dark).Rect(8, 5, 1, 2, PaleWood.Dark).Rect(11, 5, 1, 2, PaleWood.Dark));
            Part(c, l => l.Rect(4, 13, 3, 2, Stone.Mid).Rect(9, 13, 3, 2, Stone.Mid));
            Part(c, l => l.Rect(4, 11, 8, 2, clay.Mid).Rect(4, 11, 8, 1, clay.Light).Ball(2.5f, 11.5f, 1.6f, 1.8f, clay).Ball(13.5f, 11.5f, 1.6f, 1.8f, clay), 0.6f);
            Part(c, l => l.Box(4, 6, 8, 6, Stone), 0.65f);
            c.Rect(5, 8, 2, 2, "fcd040").Rect(9, 8, 2, 2, "fcd040").Px(5, 8, "fff8c0").Px(9, 8, "fff8c0").Rect(7, 10, 2, 1, "3a2434");
        });
    }
}

// The caravan master, the goods she trades in and the small wildlife of the valley.
static partial class Art
{
    private static void CaravanShoulders(Canvas c)
    {
        Part(c, l => l.Poly("e8942c", (9, 39), (14, 38), (36, 48), (27, 48)).Line(11, 40, 30, 48, "fcc450").Line(14, 39, 35, 47, "ac5824"), 0.6f);
        Part(c, l => l.Line(18, 37, 24, 43, "d8b050").Line(30, 37, 24, 43, "d8b050").Ellipse(24, 43.5f, 2.6f, 2.6f, "f0c040").Px(23, 42, "fff4b0").Ellipse(20, 40, 1.4f, 1.4f, "f0c040").Ellipse(28, 40, 1.4f, 1.4f, "f0c040"), 0.55f);
    }

    private static void CaravanPortrait(Canvas c)
    {
        Part(c, l =>
        {
            l.Poly("e8942c", (6, 29), (7, 15), (12, 6), (19, 2), (29, 2), (36, 6), (41, 15), (42, 29), (38, 33), (37, 19), (33, 13), (24, 11), (15, 13), (11, 19), (10, 33));
            l.Poly("fcc450", (10, 13), (15, 6), (22, 3), (18, 6), (13, 12), (9, 20), (8, 26), (8, 17));
            l.Line(34, 7, 39, 15, "ac5824").Line(39, 16, 40, 30, "ac5824").Line(17, 6, 31, 5, "ac5824").Line(11, 23, 10, 31, "ac5824");
        }, 0.65f);
        Part(c, l =>
        {
            l.Poly("1c747c", (11, 15), (15, 10), (24, 8), (33, 10), (37, 15), (36, 18), (32, 13), (24, 12), (16, 13), (12, 18));
            l.Line(14, 12, 23, 9, "48a8a4");
        }, 0.6f);
        foreach ((int x, int y) in new[] { (14, 13), (18, 11), (28, 11), (32, 13) })
        {
            c.Px(x, y, "fcec80").Px(x + 1, y, "d8a030");
        }

        Part(c, l => l.Ellipse(24, 13, 2.2f, 2.2f, "f0c040").Px(23, 12, "fff4b0"), 0.6f);

        // The loose end thrown over one shoulder.
        Part(c, l => l.Poly("e8942c", (35, 29), (42, 28), (45, 39), (43, 47), (36, 47), (38, 37)).Line(37, 31, 41, 46, "fcc450").Line(43, 33, 43, 45, "ac5824").Rect(36, 44, 8, 1, "1c747c"), 0.65f);
        Part(c, l => l.Ellipse(11.5f, 29.5f, 1.6f, 2.2f, "f0c040").Ellipse(36.5f, 29.5f, 1.6f, 2.2f, "f0c040"), 0.6f);
    }

    // A sun sign on the gable, a striped awning, rolled carpets, water jars and packed bales.
    private static void CaravanDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int gable = frame.Emblem;
        int doorTop = frame.DoorTop;
        int half = tier == 3 ? 13 : 11;

        Part(c, l => l.Ellipse(center, gable, 6, 6, Gold.Mid).Ellipse(center, gable, 4.8f, 4.8f, "1c5c68"));
        c.Stamp(center - 4, gable - 4, With(('1', "fcc450"), ('2', "fff4b0")),
            "...11...",
            ".1.11.1.",
            "..1221..",
            "11222211",
            "11222211",
            "..1221..",
            ".1.11.1.",
            "...11...");

        Part(c, l =>
        {
            l.Rect(center - half, doorTop - 4, half * 2, 4, "e8942c");
            for (int x = center - half; x < center + half; x += 6)
            {
                l.Rect(x + 3, doorTop - 4, 3, 4, "1c747c");
            }

            for (int x = center - half; x < center + half; x += 3)
            {
                bool teal = (x - (center - half)) % 6 == 3;
                l.Rect(x, doorTop, 2, 1, teal ? "1c747c" : "e8942c");
            }

            l.Rect(center - half, doorTop - 5, half * 2, 1, Wood.Mid).Rect(center - half, doorTop - 4, half * 2, 1, Rgba.Hex("fff4c0", 130));
        });

        // Carpets rolled and stood against the wall.
        (int X, int Tall, string Cloth, string Trim)[] rolls = [(3, 18, "a83048", "f0c040"), (8, 15, "1c747c", "fcc450")];
        foreach ((int x, int tall, string cloth, string trim) in rolls)
        {
            Ramp weave = Ramp.Of(cloth);
            Part(c, l =>
            {
                l.Rect(x, bottom - tall, 5, tall, weave.Mid).Rect(x, bottom - tall, 1, tall, weave.Light).Rect(x + 4, bottom - tall, 1, tall, weave.Dark);
                l.Rect(x, bottom - tall + 3, 5, 1, trim).Rect(x, bottom - 4, 5, 1, trim);
                l.Ellipse(x + 2.5f, bottom - tall, 2.5f, 1.6f, weave.Light).Px(x + 2, bottom - tall, weave.Dark);
            }, 0.65f);
        }

        Part(c, l => l.Ball(14.5f, bottom - 3.5f, 3.5f, 3.8f, new Ramp("8c4430", "c06c44", "e49c68")).Rect(13, bottom - 9, 3, 3, "c06c44").Rect(12, bottom - 9, 5, 1, "e49c68"), 0.65f);

        // Bales tied up for the road.
        Part(c, l => l.Box(w - 18, bottom - 7, 10, 8, new Ramp("8c6c48", "c8a870", "ecd49c")).Rect(w - 14, bottom - 7, 2, 8, "6c4030"), 0.65f);
        Part(c, l => l.Box(w - 9, bottom - 6, 7, 7, Ramp.Of("a83048")).Rect(w - 9, bottom - 3, 7, 1, "f0c040"), 0.65f);
        if (tier > 1)
        {
            Part(c, l => l.Box(w - 15, bottom - 13, 9, 6, Ramp.Of("1c747c")).Rect(w - 12, bottom - 13, 2, 6, "fcc450"), 0.65f);
            Lantern(c, center - half - 3, doorTop + 1);
            Lantern(c, center + half + 3, doorTop + 1);
        }
    }

    // Flat on the floor like the red rug: a teal field in a saffron border around a ruby medallion.
    private static Canvas SilkRug()
    {
        Canvas c = New(16, 16);
        c.Rect(0, 1, 16, 14, "7c2448").Rect(1, 2, 14, 12, "f0ac34").Rect(2, 3, 12, 10, "1c6c78");
        for (int x = 1; x < 15; x += 2)
        {
            c.Px(x, 2, "7c2448").Px(x + 1, 13, "7c2448");
        }

        for (int y = 4; y < 13; y += 2)
        {
            c.Px(1, y, "7c2448").Px(14, y - 1, "7c2448");
        }

        c.Poly("fcd468", (8, 3), (13, 8), (8, 13), (3, 8)).Poly("b02c54", (8, 4), (12, 8), (8, 12), (4, 8));
        c.Rect(6, 7, 4, 2, "48b8b0").Rect(7, 6, 2, 4, "48b8b0").Rect(7, 7, 2, 2, "fff4dc");
        foreach ((int x, int y) in new[] { (3, 4), (12, 4), (3, 11), (12, 11) })
        {
            c.Px(x, y, "fcd468").Px(x, y == 4 ? 5 : 10, "e8708c").Px(x == 3 ? 4 : 11, y, "e8708c");
        }

        for (int x = 0; x < 16; x += 2)
        {
            c.Px(x, 0, "f2d6a2").Px(x + 1, 15, "f2d6a2");
        }

        return c;
    }

    // A tall brass stand carrying a pierced lantern of amber glass.
    private static Canvas BrassLamp()
    {
        Canvas c = New(16, 32);
        Ramp brass = new("8c5424", "d89c38", "fce488");
        Part(c, l => l.Ellipse(8, 29.5f, 5.5f, 2, brass.Mid).Ellipse(8, 28, 3.5f, 1.8f, brass.Mid).Rect(4, 28, 4, 1, brass.Light).Rect(8, 30, 5, 1, brass.Dark), 0.65f);
        Part(c, l => l.Rect(7, 15, 2, 13, brass.Mid).Rect(7, 15, 1, 13, brass.Light).Ball(8, 24, 2.4f, 2, brass).Ball(8, 18, 2, 1.6f, brass), 0.65f);
        Part(c, l =>
        {
            l.Ellipse(8, 10, 5.5f, 5.5f, brass.Mid).Rect(5, 15, 6, 1, brass.Dark).Rect(6, 4, 4, 2, brass.Mid);
            l.Poly(brass.Mid, (3, 8), (8, 3), (13, 8)).Rect(3, 7, 10, 1, brass.Light).Line(4, 7, 8, 3, brass.Light);
            l.Rect(7, 1, 2, 2, brass.Mid).Px(7, 0, brass.Light);
        }, 0.65f);
        c.Rect(4, 9, 2, 4, "fcb840").Rect(7, 8, 2, 6, "fff4b0").Rect(10, 9, 2, 4, "e88c2c").Px(7, 8, "ffffff").Rect(6, 9, 1, 4, brass.Dark).Rect(9, 9, 1, 4, brass.Dark);
        c.Px(5, 14, "fce478").Px(8, 14, "fce478").Px(10, 14, "fce478").Px(6, 6, "fff4b0").Px(9, 6, "fcb840").Px(4, 16, brass.Mid).Px(11, 16, brass.Dark).Px(4, 17, "d8443c").Px(11, 17, "46c4c0");
        Glow(c, 8, 10, 8, 10, Rgba.Hex("ffd458", 60));
        return c;
    }

    // Three hinged panels of fretwork, the middle one set back.
    private static Canvas CarvedScreen()
    {
        Canvas c = New(16, 32);
        Ramp rose = new("5c2830", "94482c", "c87c44");
        foreach ((int x, int w, int y) in new[] { (0, 5, 5), (5, 6, 3), (11, 5, 5) })
        {
            Part(c, l =>
            {
                l.Box(x, y, w, 30 - y, rose).Rect(x + 1, y - 1, w - 2, 1, rose.Light).Rect(x + 2, y - 2, w - 4, 1, rose.Mid);
                l.Rect(x, 30, 1, 2, rose.Mid).Rect(x + w - 1, 30, 1, 2, rose.Dark);
            }, 0.6f);
        }

        // Fretwork cut right through, a carved rosette and a solid foot panel.
        foreach ((int x, int y, int wide) in new[] { (1, 7, 3), (6, 5, 4), (12, 7, 3) })
        {
            for (int j = y; j < 22; j++)
            {
                for (int i = x; i < x + wide; i++)
                {
                    if ((i + j) % 2 == 0)
                    {
                        c.Px(i, j, "2c1420");
                    }
                }
            }

            c.Rect(x, 23, wide, 1, rose.Dark).Rect(x, 25, wide, 3, rose.Dark).Rect(x + 1, 25, wide - 2, 2, rose.Light);
        }

        c.Ellipse(8, 12, 2.6f, 2.6f, Gold.Mid).Px(7, 11, Gold.Light).Px(7, 12, rose.Dark).Px(8, 11, rose.Dark);
        c.Px(5, 9, Gold.Light).Px(5, 24, Gold.Light).Px(10, 9, Gold.Mid).Px(10, 24, Gold.Mid);
        return c;
    }

    private static void ExoticDecor()
    {
        Add("silk_rug", SilkRug());
        Add("brass_lamp", BrassLamp());
        Add("carved_screen", CarvedScreen());

        // The lamp and screen are taller than an icon, so each gets its own small drawing.
        Drawn("silk_rug", c =>
        {
            c.Poly("7c2448", (3, 3), (13, 3), (15, 13), (1, 13)).Poly("f0ac34", (4, 4), (12, 4), (14, 12), (2, 12)).Poly("1c6c78", (5, 5), (11, 5), (12, 11), (4, 11));
            c.Poly("b02c54", (8, 5), (11, 8), (8, 11), (5, 8)).Rect(7, 7, 2, 2, "fff4dc");
            for (int x = 3; x < 14; x += 2)
            {
                c.Px(x, 2, "f2d6a2").Px(x - 1, 14, "d8ae74").Px(x + 1, 14, "d8ae74");
            }
        });
        Drawn("brass_lamp", c =>
        {
            Ramp brass = new("8c5424", "d89c38", "fce488");
            c.Rect(4, 13, 8, 2, brass.Mid).Rect(4, 13, 8, 1, brass.Light).Rect(7, 10, 2, 3, brass.Mid);
            c.Ellipse(8, 6.5f, 4.5f, 4, brass.Mid).Poly(brass.Light, (4, 4), (8, 1), (12, 4)).Rect(7, 0, 2, 1, brass.Light);
            c.Rect(5, 5, 1, 4, "fcb840").Rect(7, 5, 2, 5, "fff4b0").Rect(10, 5, 1, 4, "e88c2c").Rect(5, 10, 6, 1, brass.Dark);
        });
        Drawn("carved_screen", c =>
        {
            Ramp rose = new("5c2830", "94482c", "c87c44");
            c.Box(1, 3, 5, 11, rose).Box(6, 1, 4, 13, rose).Box(10, 3, 5, 11, rose).Rect(1, 14, 1, 1, rose.Mid).Rect(14, 14, 1, 1, rose.Dark);
            foreach ((int x, int y, int wide) in new[] { (2, 4, 3), (7, 2, 2), (11, 4, 3) })
            {
                for (int j = y; j < 10; j++)
                {
                    for (int i = x; i < x + wide; i++)
                    {
                        if ((i + j) % 2 == 0)
                        {
                            c.Px(i, j, "2c1420");
                        }
                    }
                }

                c.Rect(x, 11, wide, 2, rose.Light);
            }

            c.Rect(7, 6, 2, 2, Gold.Mid).Px(7, 6, Gold.Light);
        });
    }

    // Animals that only live in the scenery: facing left, resting then on the move.
    private static void Wild(string id, Dictionary<char, Rgba> pal, string[] resting, string[] moving)
        => Add($"wild_{id}", Frames(16, 16, (c, f) =>
        {
            string[] rows = f == 0 ? resting : moving;
            c.Stamp(0, 15 - rows.Length, pal, rows).Outline();
        }));

    private static void Wildlife()
    {
        Wild("bird", With(('1', "5c8cd0"), ('2', "34549c"), ('3', "8cbcf0"), ('4', "f49048"), ('5', "f8dca8"), ('o', "f0b830"), ('k', "1c1424")),
            [
                ".....333........",
                "....31111.......",
                "...o1k111.......",
                "..oo411111......",
                "....4421112..2..",
                "....4442222122..",
                ".....5444222....",
                "......55552.....",
                ".......o.o......",
                "......oo.oo.....",
            ],
            [
                ".........33.....",
                "........3112....",
                ".......31122....",
                "....33.1122.....",
                "...31111122.....",
                "..o1k11112......",
                ".oo44111112222..",
                "....4442222.222.",
                ".....54455......",
                "................",
                "................",
                "................",
            ]);

        Wild("gull", With(('1', "ffffff"), ('2', "d4d8e4"), ('3', "8c94ac"), ('d', "4c5068"), ('o', "f4c030"), ('r', "e0602c"), ('k', "1c1424")),
            [
                "....111.........",
                "...11111........",
                "..o1k111........",
                ".ooo1111........",
                "...r.11111......",
                "....1113333.....",
                "....11333333dd..",
                "....11222222.dd.",
                ".....11222......",
                "......o..o......",
                ".....oo.oo......",
            ],
            [
                "..dd............",
                "..d33...........",
                "...333..........",
                "....3333........",
                "..111333........",
                ".o1k13333.......",
                "ooo1111111111...",
                "...111111111111.",
                ".....222222.111.",
                "................",
                "................",
                "................",
            ]);

        Wild("frog", With(('1', "5cb43c"), ('2', "34782c"), ('3', "a0dc58"), ('4', "e4ec9c"), ('E', "ffffff"), ('k', "1c1424")),
            [
                "...33...33......",
                "..3Ek3.3Ek3.....",
                "..3333133311....",
                ".111111111111...",
                ".2222111111122..",
                "..444441112221..",
                "..444441122112..",
                "..22.44.2211122.",
                ".222.22..222222.",
            ],
            [
                "..33.33.........",
                ".3Ek3Ek3........",
                ".33331331.......",
                "111111111111....",
                "222111111111....",
                ".44441111122....",
                "..444411112222..",
                "..22.222...2222.",
                ".22..........222",
                "22............22",
                "................",
                "................",
            ]);

        Wild("lizard", With(('1', "e0b468"), ('2', "a87438"), ('3', "f8e0a0"), ('4', "6c4424"), ('k', "1c1424")),
            [
                "..............1.",
                "...............1",
                "..333..........1",
                ".3k113.........1",
                "11111114......1.",
                "..33141114..11..",
                "....11111111....",
                "...2.....2......",
                "..22....22......",
            ],
            [
                "..333...........",
                ".3k113..........",
                "11111114........",
                "..33141114......",
                "....11111111....",
                "..22....2..111..",
                ".2.......2...111",
            ]);

        Wild("rabbit", With(('1', "a8744c"), ('2', "744830"), ('3', "d0a070"), ('4', "f8f0e4"), ('j', "e8869c"), ('k', "1c1424")),
            [
                "....33.33.......",
                "....3j33j3......",
                "....3j13j1......",
                ".....1111.......",
                "...3311111......",
                "..31k111111.....",
                "..j111111133....",
                "...4411111113...",
                "....44111111144.",
                "....44111112244.",
                "....33.2222224..",
                "...333...3333...",
            ],
            [
                "........3.......",
                ".......3j3.33...",
                ".......3j13j1...",
                "...333..1j11....",
                "..31k113111.....",
                "..j11111111333..",
                "...441111111113.",
                "....41111111124.",
                "....3.2222221144",
                "...33.......2214",
                "..33.........33.",
                "................",
                "................",
            ]);
    }

    private static void Travellers()
    {
        ExoticDecor();
        Wildlife();
    }
}

// Treasure maps, the spot they mark and the waystone.
static partial class Art
{
    // A parchment rolled at both ends, its way marked with dots to a red cross.
    private static void TreasureMapIcon() => Drawn("treasure_map", c =>
    {
        Ramp paper = new("a87c48", "ecd49c", "fff0c8");
        Part(c, l => l.Rect(3, 3, 10, 10, paper.Mid).Rect(3, 3, 10, 1, paper.Light).Rect(3, 12, 10, 1, paper.Dark), 0.65f);
        Part(c, l => l.Rect(1, 2, 3, 12, paper.Mid).Rect(1, 2, 1, 12, paper.Light).Rect(3, 3, 1, 10, paper.Dark).Rect(1, 2, 3, 1, paper.Dark), 0.65f);
        Part(c, l => l.Rect(12, 2, 3, 12, paper.Mid).Rect(12, 2, 1, 12, paper.Light).Rect(14, 3, 1, 10, paper.Dark).Rect(12, 13, 3, 1, paper.Dark), 0.65f);
        c.Px(5, 10, "7c5434").Px(6, 9, "7c5434").Px(6, 7, "7c5434").Px(7, 6, "7c5434");
        c.Line(8, 6, 11, 9, "cc2c2c").Line(11, 6, 8, 9, "cc2c2c").Px(8, 6, "ff6048").Px(11, 6, "ff6048");
    });

    // Flat paint on the ground, so it carries no outline.
    private static Canvas TreasureMark()
    {
        Canvas c = New(16, 16);
        for (int step = 0; step < 10; step++)
        {
            c.Rect(3 + step, 3 + step, 2, 1, "cc2c2c").Rect(12 - step, 3 + step, 2, 1, "cc2c2c");
        }

        c.Px(3, 3, "ee5440").Px(13, 3, "ee5440").Px(4, 12, "98202c").Px(12, 12, "98202c");
        return c;
    }

    private static Canvas Waystone()
    {
        Canvas c = New(16, 32);
        c.Ellipse(8, 14, 7.5f, 11, Rgba.Hex("5cc8ff", 45));
        Part(c, l => l.Poly(Stone.Mid, (5, 3), (11, 3), (13, 7), (13, 28), (3, 28), (3, 7))
            .Line(5, 4, 10, 4, Stone.Light).Line(3, 7, 3, 27, Stone.Light).Line(4, 6, 4, 27, Stone.Light).Line(12, 8, 12, 27, Stone.Dark).Line(11, 6, 11, 27, Stone.Dark), 0.65f);
        Part(c, l => l.Box(1, 27, 14, 4, Stone), 0.65f);

        // The rune, cut deep and lit from within.
        c.Line(8, 9, 8, 22, "48b4f0").Line(8, 9, 11, 12, "48b4f0").Line(11, 12, 8, 15, "48b4f0").Line(8, 17, 5, 20, "48b4f0").Line(5, 13, 8, 17, "48b4f0");
        c.Px(8, 9, "e0f8ff").Px(8, 15, "e0f8ff").Px(8, 16, "b0e8ff").Px(11, 12, "e0f8ff").Px(5, 20, "e0f8ff").Px(5, 13, "e0f8ff");
        c.Px(2, 30, "5c9434").Px(13, 30, "5c9434").Px(12, 29, "8ccc50");
        return c;
    }

    private static void Charting()
    {
        TreasureMapIcon();
        Add("treasure_mark", TreasureMark());
        Add("waystone", Waystone());
        Drawn("waystone", c =>
        {
            Part(c, l => l.Poly(Stone.Mid, (6, 1), (10, 1), (12, 4), (12, 12), (4, 12), (4, 4)).Line(4, 4, 4, 11, Stone.Light).Line(11, 4, 11, 11, Stone.Dark), 0.65f);
            Part(c, l => l.Box(2, 12, 12, 3, Stone), 0.65f);
            c.Line(8, 3, 8, 10, "48b4f0").Line(8, 3, 10, 5, "48b4f0").Line(10, 5, 8, 7, "48b4f0").Line(6, 6, 8, 8, "48b4f0").Px(8, 3, "e0f8ff").Px(10, 5, "e0f8ff").Px(8, 7, "e0f8ff");
        });
    }
}

// Gull Isle: the way there, what grows, swims, flies and roams there, and what is cooked from it.
static partial class Art
{
    private static void IsleForage()
    {
        Drawn("pineapple", c =>
        {
            Ramp rind = new("b8741c", "f0b428", "fce46c");
            Ramp leaf = new("2c6430", "4c9c3c", "8ccc50");
            Part(c, l => l.Poly(leaf.Mid, (6, 6), (3, 1), (7, 3), (8, 0), (9, 3), (13, 1), (10, 6)).Line(8, 1, 8, 5, leaf.Light).Line(4, 2, 7, 5, leaf.Dark), 0.6f);
            Part(c, l => l.Ball(8, 10.5f, 4.6f, 5.2f, rind), 0.65f);
            foreach ((int x, int y) in new[] { (6, 7), (9, 7), (4, 9), (7, 9), (10, 9), (6, 11), (9, 11), (5, 13), (8, 13), (11, 11) })
            {
                c.Px(x, y, rind.Dark).Px(x + 1, y + 1, rind.Dark).Px(x + 1, y, "fff4b0");
            }
        });
        Drawn("banana", c =>
        {
            Ramp skin = new("b88418", "f8cc30", "fff088");
            Part(c, l => l.Poly(skin.Dark, (11, 3), (14, 4), (14, 9), (10, 13), (4, 14), (4, 12), (9, 10), (11, 7)), 0.6f);
            Part(c, l =>
            {
                l.Poly(skin.Mid, (9, 2), (12, 3), (11, 8), (8, 11), (2, 12), (1, 9), (6, 8), (9, 5));
                l.Line(10, 4, 8, 8, skin.Light).Line(8, 8, 3, 10, skin.Light);
            }, 0.65f);
            c.Rect(10, 1, 2, 2, "6c4424").Px(1, 10, "6c4424").Px(4, 13, "6c4424");
        });
        Drawn("black_pearl", c =>
        {
            Ramp shell = new("a8607c", "e8a8b8", "fce0e4");
            Part(c, l => l.Poly(shell.Mid, (1, 10), (4, 7), (12, 7), (15, 10), (13, 13), (3, 13)).Line(4, 12, 6, 8, shell.Dark).Line(8, 13, 8, 8, shell.Dark).Line(12, 12, 10, 8, shell.Dark).Line(2, 10, 5, 8, shell.Light), 0.65f);
            Part(c, l => l.Ball(8, 7, 3.8f, 3.8f, new Ramp("141028", "342c50", "6c64a0")), 0.65f);
            c.Px(6, 5, "ffffff").Px(7, 5, "b8d8f0").Px(6, 6, "b8d8f0").Px(10, 8, "4c9c9c");
        });
        Drawn("tiki_charm", c =>
        {
            Ramp wood = new("5c3424", "9c6034", "cc9456");
            c.Line(4, 0, 7, 3, "d8c090").Line(12, 0, 9, 3, "d8c090");
            Part(c, l => l.Poly(wood.Mid, (5, 3), (11, 3), (13, 5), (12, 13), (10, 15), (6, 15), (4, 13), (3, 5)).Line(5, 4, 10, 4, wood.Light).Line(4, 6, 5, 12, wood.Light).Line(11, 6, 11, 12, wood.Dark), 0.65f);
            c.Rect(5, 6, 2, 2, "40d0c0").Rect(9, 6, 2, 2, "40d0c0").Rect(5, 5, 6, 1, wood.Dark).Px(8, 8, wood.Dark).Rect(6, 11, 4, 2, "3a2434").Px(6, 11, "f4ecd8").Px(8, 11, "f4ecd8").Px(9, 12, "f4ecd8");
        });
    }

    private static void IsleFish()
    {
        Dictionary<char, Rgba> Colors(Rgba belly, Rgba body, Rgba back, Rgba fin, Rgba mark) => With(('1', belly), ('2', body), ('3', back), ('4', fin), ('5', mark));
        Item("clownfish", Colors("fcb040", "f47c20", "c04c18", "34242c", "fffcf0"),
            "..............",
            "..............",
            ".....4444.....",
            "4...45332354..",
            "44.2252225522.",
            "422225222252k2",
            "42222522225222",
            "44.2252225522.",
            "4...15111511..",
            ".....44..44...",
            "..............",
            "..............",
            "..............",
            "..............");
        Item("parrotfish", Colors("b8f0a0", "30c4b0", "2468b0", "f06cb0", "fce060"),
            "..............",
            "......4444....",
            "....44444444..",
            "4..3353353333.",
            "44.3225225222k",
            "442225225222k2",
            ".4222222222255",
            "44222522522255",
            "44.1111111111.",
            "4...11111111..",
            ".....444444...",
            "......44......",
            "..............",
            "..............");
        Item("marlin", Colors("e8f0fc", "4c80d0", "24347c", "6cb4f0", "9cd4fc"),
            "..............",
            ".....4........",
            ".....444......",
            "4....444444...",
            "44...33333333.",
            ".4..352525233.",
            ".442222222k255",
            ".4..1111112...",
            "44...11111....",
            "4.....4.4.....",
            "..............",
            "..............",
            "..............",
            "..............");
        foreach (string fish in new[] { "clownfish", "parrotfish", "marlin" })
        {
            SmokedFish(fish);
        }

        Roe("clownfish", "f8943c", "34242c");
        Roe("parrotfish", "50d8b8", "d84c90");
        Roe("marlin", "6ca0e0", "24347c");
    }

    private static void IsleInsects()
    {
        Rgba leg = "2b1a2c";
        Dictionary<char, Rgba> morpho = With(('1', "70d8fc"), ('2', "2c8cec"), ('3', "1c3c9c"), ('d', "14142c"), ('4', "d8f8ff"));
        Critter("blue_morpho", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 3, morpho, "333.....", "34223...", "3112223.", ".311122d", "..31112d", "...2222d", "..32223d", "..3433..", "...33...");
            }
            else
            {
                Mirrored(c, 2, morpho, "....33..", "....342.", "....3113", ".....31d", ".....31d", "......2d", ".....32d", ".....343", "......3.");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 2 - f, leg);
            Pair(c, 5, 1 - f, leg);
        });
        Specimen("blue_morpho", c => Mirrored(c, 3, morpho, "333.....", "34223...", "3112223.", ".311122d", "..31112d", "...2222d", "..32223d", "..3433..", "...33..."), c =>
        {
            Pair(c, 6, 2, leg);
            Pair(c, 5, 1, leg);
        });

        Dictionary<char, Rgba> atlas = With(('1', "f0b060"), ('2', "b85c30"), ('3', "743020"), ('4', "f8e8c0"), ('d', "3c1c18"));
        Critter("atlas_moth", (c, f) =>
        {
            if (f == 0)
            {
                Mirrored(c, 3, atlas, "33......", "32233...", "3214223.", ".222422d", "..32221d", "...2221d", "..32423d", "..3223..", "...33...");
            }
            else
            {
                Mirrored(c, 2, atlas, "...33...", "...323..", "....3213", ".....24d", ".....22d", "......2d", ".....24d", ".....323", "......3.");
            }
        }, (c, f) =>
        {
            Pair(c, 6, 2 - f, leg);
            Pair(c, 5, 1 - f, leg);
            Pair(c, 4, 1 - f, leg);
        });
        Specimen("atlas_moth", c => Mirrored(c, 3, atlas, "33......", "32233...", "3214223.", ".222422d", "..32221d", "...2221d", "..32423d", "..3223..", "...33..."), c =>
        {
            Pair(c, 6, 2, leg);
            Pair(c, 5, 1, leg);
            Pair(c, 4, 1, leg);
        });
    }

    // A monkey facing the viewer; the second frame raises its arms and swings its tail.
    private static void Monkey(Canvas c, int f)
    {
        Ramp fur = new("4c2c20", "845030", "b47c48");
        Rgba face = "f4c898";

        // The tail curls up behind, to one side and then the other.
        if (f == 0)
        {
            c.Line(11, 19, 14, 17, fur.Mid).Line(14, 17, 15, 13, fur.Mid).Line(15, 13, 13, 11, fur.Mid);
        }
        else
        {
            c.Line(11, 19, 14, 19, fur.Mid).Line(14, 19, 15, 16, fur.Mid).Line(15, 16, 14, 14, fur.Mid);
        }

        Part(c, l => l.Rect(4, 19, 3, 4, fur.Mid).Rect(9, 19, 3, 4, fur.Mid).Rect(3, 22, 4, 2, face).Rect(9, 22, 4, 2, face), 0.6f);
        Part(c, l => l.Ball(8, 17, 4.4f, 4.4f, fur).Ellipse(8, 17.5f, 2.2f, 2.8f, face), 0.6f);
        if (f == 0)
        {
            Part(c, l => l.Line(4, 15, 2, 19, fur.Mid).Line(5, 15, 3, 19, fur.Mid).Rect(1, 19, 3, 2, face).Line(11, 15, 13, 19, fur.Mid).Line(12, 15, 14, 19, fur.Mid).Rect(12, 19, 3, 2, face), 0.55f);
        }
        else
        {
            Part(c, l => l.Line(4, 15, 1, 10, fur.Mid).Line(5, 15, 2, 10, fur.Mid).Rect(0, 8, 3, 2, face).Line(11, 15, 14, 10, fur.Mid).Line(12, 15, 15, 10, fur.Mid).Rect(13, 8, 3, 2, face), 0.55f);
        }

        Part(c, l => l.Ball(3, 8, 2.4f, 2.4f, fur).Ball(13, 8, 2.4f, 2.4f, fur).Px(3, 8, face).Px(12, 8, face), 0.6f);
        Part(c, l => l.Ball(8, 8.5f, 5, 5, fur), 0.65f);
        c.Ellipse(6.5f, 8.5f, 2, 2.2f, face).Ellipse(9.5f, 8.5f, 2, 2.2f, face).Ellipse(8, 11, 3.4f, 2.2f, face);
        c.Px(6, 8, "1c0c14").Px(9, 8, "1c0c14").Px(6, 7, "ffffff").Px(9, 7, "ffffff").Px(7, 10, "743c30").Px(8, 10, "743c30").Rect(6, 12, 4, 1, "743c30").Px(6, 11, "743c30");
        c.Rect(7, 3, 2, 2, fur.Light).Px(9, 3, fur.Mid);
        c.Outline(0.55f);
    }

    // A sailboat with its mast snapped and a hole stove in her side, hauled across the landing.
    private static Canvas Skiff()
    {
        Canvas c = New(48, 32);
        Ramp paint = new("2c5c88", "4488b4", "7cc0d8");
        Ramp canvas = new("b8a890", "e8dcc4", "fff8e8");

        // The broken mast, with what is left of the sail sagging from it.
        Part(c, l => l.Rect(21, 3, 3, 17, Wood.Mid).Rect(21, 3, 1, 17, Wood.Light).Poly(Wood.Dark, (21, 3), (22, 0), (23, 2), (24, 1), (24, 4)), 0.65f);
        Part(c, l => l.Poly(canvas.Mid, (24, 5), (37, 12), (34, 14), (38, 18), (31, 16), (29, 19), (24, 18)).Line(24, 6, 35, 12, canvas.Light).Line(26, 17, 30, 12, canvas.Dark).Line(31, 15, 33, 13, canvas.Dark), 0.65f);
        Part(c, l => l.Line(2, 14, 18, 6, Wood.Light).Line(2, 15, 18, 7, Wood.Dark), 0.55f);

        Part(c, l =>
        {
            l.Poly(PaleWood.Mid, (1, 20), (8, 17), (39, 17), (47, 19), (43, 23), (5, 23));
            l.Poly("5c3830", (6, 20), (10, 18), (37, 18), (42, 20), (39, 22), (9, 22));
        });
        Part(c, l =>
        {
            l.Poly(paint.Mid, (1, 21), (47, 20), (42, 28), (35, 31), (13, 31), (5, 28));
            l.Line(1, 21, 46, 20, PaleWood.Light).Line(2, 22, 45, 21, "f4ecd8");
            l.Line(6, 26, 43, 25, paint.Dark).Line(8, 28, 41, 27, paint.Light);
        });

        // The hole, its planks sprung.
        c.Poly("2b1a2c", (13, 23), (18, 24), (20, 23), (19, 28), (16, 27), (13, 28), (14, 26));
        c.Line(12, 23, 17, 26, PaleWood.Mid).Line(16, 29, 21, 27, PaleWood.Dark).Px(13, 23, PaleWood.Light);
        Part(c, l => l.Poly(PaleWood.Mid, (30, 27), (44, 29), (43, 31), (30, 30)).Line(30, 27, 43, 29, PaleWood.Light), 0.6f);
        return c;
    }

    // A broad-leaved banana plant with a hanging bunch.
    private static Canvas BananaPlant()
    {
        Canvas c = New(16, 32);
        Ramp leaf = new("24603c", "38984c", "78d060");
        Part(c, l => l.Rect(6, 13, 4, 18, "8c9c48").Rect(6, 13, 1, 18, "b8c468").Rect(9, 13, 1, 18, "5c6c30").Rect(5, 29, 6, 2, "5c6c30"), 0.65f);
        Part(c, l => l.Poly(leaf.Dark, (8, 14), (3, 2), (6, 1), (10, 6), (10, 13)).Line(8, 13, 5, 3, leaf.Mid), 0.6f);
        Part(c, l => l.Poly(leaf.Mid, (7, 13), (1, 10), (0, 18), (2, 22), (3, 16), (8, 15)).Line(7, 14, 2, 13, leaf.Light).Line(2, 13, 1, 19, leaf.Light), 0.6f);
        Part(c, l => l.Poly(leaf.Mid, (9, 13), (14, 9), (15, 16), (14, 21), (12, 15), (8, 15)).Line(9, 14, 13, 12, leaf.Light).Line(13, 12, 14, 18, leaf.Light), 0.6f);
        Part(c, l => l.Poly(leaf.Mid, (7, 13), (8, 4), (12, 1), (15, 4), (12, 9), (9, 14)).Line(8, 12, 12, 3, leaf.Light), 0.6f);
        Part(c, l => l.Rect(9, 16, 5, 2, "f8cc30").Rect(10, 18, 4, 2, "e8b020").Rect(10, 20, 3, 2, "f8cc30").Px(9, 16, "fff088").Px(10, 20, "fff088").Px(11, 22, "7c2c5c").Px(11, 23, "7c2c5c"), 0.55f);
        return c;
    }

    // A carved and painted post that has watched the shore for a long while.
    private static Canvas Tiki()
    {
        Canvas c = New(16, 32);
        Ramp wood = new("4c2c24", "845030", "b47c48");
        Part(c, l => l.Poly("38984c", (3, 8), (1, 1), (5, 3), (6, 0), (8, 3), (10, 0), (11, 3), (15, 1), (13, 8)).Line(2, 2, 6, 6, "78d060").Line(14, 2, 10, 6, "78d060"), 0.6f);
        Part(c, l => l.Rect(3, 7, 10, 23, wood.Mid).Rect(3, 7, 1, 23, wood.Light).Rect(12, 7, 1, 23, wood.Dark).Rect(2, 28, 12, 3, wood.Dark), 0.65f);
        c.Rect(3, 10, 10, 1, wood.Dark).Rect(4, 11, 3, 3, "40d0c0").Rect(9, 11, 3, 3, "40d0c0").Px(5, 12, "14342c").Px(10, 12, "14342c");
        c.Rect(7, 12, 2, 5, wood.Light).Rect(6, 16, 4, 1, wood.Dark).Rect(4, 18, 8, 5, "3a2434").Rect(5, 18, 2, 1, "f4ecd8").Rect(9, 18, 2, 1, "f4ecd8").Rect(6, 22, 2, 1, "f4ecd8").Rect(9, 22, 1, 1, "f4ecd8").Rect(6, 20, 4, 2, "cc463c");
        c.Rect(3, 24, 10, 1, wood.Dark).Rect(4, 25, 8, 1, "e8b434").Rect(5, 27, 2, 1, "cc463c").Rect(9, 27, 2, 1, "cc463c");
        return c;
    }

    private static void IsleDishes()
    {
        Drawn("banana_bread", c =>
        {
            Ramp crust = new("7c3c1c", "b46c2c", "e0a050");
            Part(c, l => l.Ellipse(7, 8, 6.5f, 4.5f, crust.Mid).Rect(1, 8, 13, 5, crust.Mid).Rect(1, 12, 13, 1, crust.Dark).Line(3, 5, 8, 4, crust.Light), 0.65f);
            Part(c, l => l.Ellipse(11.5f, 9.5f, 3.8f, 3.5f, crust.Dark).Rect(8, 9, 8, 5, crust.Dark).Ellipse(11.5f, 10, 2.8f, 2.6f, "f4d488").Rect(9, 10, 6, 3, "f4d488"), 0.6f);
            c.Px(10, 10, "845020").Px(13, 11, "845020").Px(11, 12, "845020").Px(5, 7, "fff0b0");
        });
        Drawn("pineapple_smoothie", c =>
        {
            Part(c, l => l.Poly("c8e0ec", (4, 5), (12, 5), (11, 15), (5, 15)).Poly("fcd440", (5, 7), (11, 7), (10, 14), (6, 14)).Line(5, 7, 10, 7, "fff4a0").Line(5, 6, 6, 13, "f0fcff"), 0.65f);
            Part(c, l => l.Line(9, 8, 12, 1, "e8486c").Line(10, 8, 13, 1, "ff90a8"), 0.5f);
            Part(c, l => l.Ball(4, 5, 2.8f, 2.8f, new Ramp("b8741c", "f0b428", "fce46c")).Poly("4c9c3c", (3, 3), (1, 0), (5, 2)), 0.6f);
        });
        Drawn("pineapple_rice", c =>
        {
            Ramp rind = new("b8741c", "f0b428", "fce46c");
            Part(c, l => l.Ellipse(8, 11.5f, 7.5f, 3.8f, rind.Mid).Rect(1, 9, 15, 3, rind.Mid).Line(2, 12, 5, 14, rind.Light).Line(11, 14, 14, 12, rind.Dark), 0.65f);
            foreach (int x in new[] { 3, 6, 9, 12 })
            {
                c.Px(x, 12, rind.Dark).Px(x + 1, 13, rind.Dark);
            }

            c.Ellipse(8, 9, 7, 3, "fce46c").Ellipse(8, 8, 5.8f, 3, "f4ecd8").Rect(4, 6, 5, 2, "fffcf0");
            c.Rect(9, 7, 2, 2, "fcd428").Px(6, 8, "cc463c").Px(11, 9, "cc463c").Px(5, 7, "4c9c3c").Px(9, 9, "4c9c3c").Px(8, 5, "4c9c3c");
            Part(c, l => l.Poly("4c9c3c", (12, 8), (13, 2), (14, 5), (16, 3), (14, 9)), 0.55f);
        });
    }

    private static void Isle()
    {
        Add("obstacle_skiff", Skiff());
        Add("banana_plant", BananaPlant());
        Add("tiki", Tiki());
        IsleForage();
        IsleFish();
        IsleInsects();
        IsleDishes();
        Add("enemy_monkey", Frames(16, 24, Monkey));
        Wild("parrot", With(('1', "e83c34"), ('2', "a81c2c"), ('3', "fc8058"), ('4', "2c80e0"), ('y', "fcd040"), ('w', "fcf4e8"), ('o', "e8c880"), ('k', "1c1424")),
            [
                "....333.........",
                "...31111........",
                "..owk111........",
                ".ooww111........",
                "..o.11111.......",
                "....11yy444.....",
                "....1yyy4444....",
                "....11114444....",
                ".....111.2244...",
                "......o.o..22...",
                ".....oo.oo...2..",
            ],
            [
                ".....44.........",
                ".....y44........",
                ".333.yy44.......",
                "31111.yy4.......",
                "owk1111y1.......",
                "oww111111111....",
                ".o.....11112244.",
                "........222..224",
                "................",
                "................",
                "................",
            ]);
    }
}

// The alpaca and the quail, what comes of them, and the floors and walls a home can be given.
static partial class Art
{
    private static void Alpaca(Canvas c, int f)
    {
        Ramp coat = new("a87850", "d8ac78", "f4d4a4");
        Ramp muzzle = new("c4a890", "f0dcc0", "fff4e0");
        Rgba hoof = "4c3030";
        int a = f;
        foreach ((int x, int lean, Rgba tone) in new[] { (4, -a, coat.Dark), (12, -a, coat.Dark), (7, a, coat.Mid), (15, a, coat.Mid) })
        {
            c.Line(x, 16, x + lean, 22, tone).Line(x + 1, 16, x + 1 + lean, 22, tone).Rect(x + lean, 22, 2, 1, hoof);
        }

        Part(c, l => l.Ball(2.5f, 13, 2, 2.4f, coat));
        Part(c, l =>
        {
            foreach ((float x, float y, float r) in new[] { (5f, 14f, 3.8f), (9f, 13f, 4.2f), (13f, 14f, 4f), (10f, 16f, 3.5f), (6f, 16f, 3f) })
            {
                l.Ball(x, y, r, r, coat);
            }

            foreach ((int x, int y) in new[] { (5, 13), (8, 15), (10, 11), (12, 16) })
            {
                l.Px(x, y, coat.Dark).Px(x + 1, y + 1, coat.Dark).Px(x, y - 1, coat.Light);
            }
        });
        Part(c, l =>
        {
            l.Rect(14, 6 + a, 4, 9 - a, coat.Mid).Rect(14, 6 + a, 1, 9 - a, coat.Light);
            l.Ball(16.5f, 6 + a, 3.2f, 3, coat);
        });
        Part(c, l => l.Poly(coat.Mid, (14, 4 + a), (14, a), (16, 3 + a)).Poly(coat.Dark, (17, 3 + a), (19, a), (19, 4 + a)), 0.6f);
        Part(c, l => l.Ball(19, 7.5f + a, 2.6f, 2.2f, muzzle), 0.55f);
        c.Ball(15.5f, 3.5f + a, 2.4f, 1.8f, muzzle);
        c.Rect(17, 5 + a, 1, 2, "1c101c").Px(21, 7 + a, "6c3c44").Px(20, 9 + a, "8c5c50");
        c.Outline();
    }

    private static void Quail(Canvas c, int f)
    {
        Ramp back = new("5c4034", "8c6448", "b89068");
        Ramp breast = new("8c6c70", "b4949c", "d8c0c0");
        Rgba leg = "d89048";
        int a = f;
        c.Line(7, 12, 7 - a, 14, leg).Line(9, 12, 9 + a, 14, leg).Px(8 - a, 14, leg).Px(10 + a, 14, leg);
        Part(c, l => l.Poly(back.Dark, (3, 10), (1, 8), (5, 8)).Ball(7.5f, 10, 4.6f, 3.4f, back));
        Part(c, l => l.Ball(10, 10.5f, 2.6f, 2.4f, breast), 0.4f);
        Part(c, l => l.Ball(10.5f, 6.5f + a, 2.6f, 2.6f, back), 0.55f);
        c.Px(10, 3 + a, "2b1a2c").Px(11, 2 + a, "2b1a2c").Px(12, 2 + a, "2b1a2c").Px(12, 3 + a, "2b1a2c");
        c.Line(9, 5 + a, 12, 5 + a, "f4e4c8").Px(11, 6 + a, "140c18").Rect(13, 7 + a, 2, 1, "6c5450").Line(9, 8 + a, 12, 8 + a, "f4e4c8");
        c.Px(5, 9, "f4e4c8").Px(7, 10, "f4e4c8").Px(6, 11, back.Dark).Px(4, 10, back.Light).Px(8, 8, back.Light);
        c.Outline();
    }

    // A home's floor of tiles four to the square, in one or two colors.
    private static Canvas FloorTiles(string name, Rgba first, Rgba second, Rgba grout)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16);
        for (int y = 0; y < 16; y += 8)
        {
            for (int x = 0; x < 16; x += 8)
            {
                Rgba tone = (x + y) % 16 == 0 ? first : second;
                c.Rect(x, y, 8, 8, tone).Rect(x, y, 8, 1, tone.Mix("fff1bd", 0.22f)).Rect(x, y, 1, 8, tone.Mix("fff1bd", 0.12f));
                c.Rect(x + 7, y, 1, 8, grout).Rect(x, y + 7, 8, 1, grout);
                for (int i = 0; i < 3; i++)
                {
                    c.Px(x + 1 + rng.Next(5), y + 1 + rng.Next(5), tone.Mix("3b2149", 0.1f));
                }
            }
        }

        return c;
    }

    // Short pale boards laid in squares that turn about.
    private static Canvas Parquet()
    {
        Rgba wood = "e4bc80";
        Rgba seam = "b08054";
        Canvas c = New(16, 16);
        for (int y = 0; y < 16; y += 8)
        {
            for (int x = 0; x < 16; x += 8)
            {
                bool across = (x + y) % 16 == 0;
                Rgba tone = across ? wood : wood.Mix("a86c40", 0.16f);
                c.Rect(x, y, 8, 8, tone);
                for (int board = 3; board < 8; board += 4)
                {
                    if (across)
                    {
                        c.Rect(x, y + board, 8, 1, seam).Rect(x, y + board - 3, 8, 1, tone.Mix("fff4d0", 0.35f));
                    }
                    else
                    {
                        c.Rect(x + board, y, 1, 8, seam).Rect(x + board - 3, y, 1, 8, tone.Mix("fff4d0", 0.35f));
                    }
                }
            }
        }

        return c;
    }

    private static Canvas Flagstones()
    {
        Random rng = Seeded("floor_slate");
        Rgba grout = "3c4050";
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, grout);
        foreach ((int x, int y, int w, int h) in new[] { (0, 0, 7, 9), (7, 0, 9, 5), (7, 5, 9, 7), (0, 9, 7, 7), (7, 12, 9, 4) })
        {
            Rgba tone = rng.Next(2) == 0 ? "6c7488" : "7c8294";
            c.Rect(x, y, w - 1, h - 1, tone).Rect(x, y, w - 1, 1, tone.Mix("ffffff", 0.16f));
            c.Px(x + 1 + rng.Next(w - 3), y + 1 + rng.Next(h - 3), tone.Mix("2b1a2c", 0.18f));
        }

        return c;
    }

    private static Canvas Plaster()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "e8dcc4");
        Speckle(c, Seeded("wall_plaster"), "ded0b6", 30);
        Speckle(c, Seeded("wall_plaster2"), "f4ead6", 24);
        c.Rect(0, 0, 2, 16, "7c5038").Rect(0, 0, 1, 16, "a2704a");
        return c;
    }

    private static Canvas Stripes()
    {
        Canvas c = New(16, 16);
        for (int x = 0; x < 16; x++)
        {
            c.Rect(x, 0, 1, 16, (x % 8) switch { < 4 => "7c9cc4", 4 or 7 => "f4ead8", _ => "dcd8d0" });
        }

        return c;
    }

    private static Canvas Roses()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "ecc4bc");
        foreach ((int x, int y) in new[] { (3, 3), (11, 11) })
        {
            c.Rect(x - 1, y - 1, 3, 3, "c4546c").Px(x, y, "f4a0ac").Px(x - 1, y - 1, "ecc4bc").Px(x + 1, y + 1, "9c3454");
            c.Px(x - 2, y + 2, "6c9c58").Px(x - 1, y + 2, "6c9c58").Px(x + 2, y - 1, "6c9c58");
        }

        foreach ((int x, int y) in new[] { (11, 3), (3, 11) })
        {
            c.Px(x, y, "fcf0e4").Px(x - 1, y + 1, "fcf0e4").Px(x + 1, y + 1, "fcf0e4").Px(x, y + 2, "fcf0e4");
        }

        return c;
    }

    private static Canvas Panels()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "5c8464");
        c.Rect(0, 0, 1, 16, "3c5c48").Rect(1, 0, 1, 16, "7ca880");
        c.Rect(4, 2, 9, 12, "4c7054").Rect(4, 2, 9, 1, "3c5c48").Rect(4, 2, 1, 12, "3c5c48").Rect(5, 13, 8, 1, "8cb890").Rect(12, 3, 1, 11, "8cb890");
        return c;
    }

    private static Canvas Bricks()
    {
        Random rng = Seeded("wall_brick");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "d4bca8");
        for (int row = 0; row < 4; row++)
        {
            for (int brick = -1; brick < 2; brick++)
            {
                int x = (brick * 8) + (row % 2 * 4);
                Rgba tone = rng.Next(3) == 0 ? "a04c3c" : "b45c44";
                for (int i = 0; i < 7; i++)
                {
                    c.Wrap(x + i + 16, row * 4, tone.Mix("fff1bd", 0.18f));
                    c.Wrap(x + i + 16, (row * 4) + 1, tone);
                    c.Wrap(x + i + 16, (row * 4) + 2, tone.Mix("3b2149", 0.14f));
                }
            }
        }

        return c;
    }

    // A weaving hung from a pole on two posts.
    private static Canvas Tapestry()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(1, 8, 2, 23, Wood.Mid).Rect(13, 8, 2, 23, Wood.Dark).Rect(0, 30, 4, 2, Wood.Dark).Rect(12, 30, 4, 2, Wood.Dark));
        Part(c, l =>
        {
            l.Rect(3, 10, 10, 17, "f0dcc0").Rect(3, 12, 10, 2, "b8485c").Rect(3, 23, 10, 2, "b8485c").Rect(3, 15, 10, 1, "2c8c8c").Rect(3, 21, 10, 1, "2c8c8c");
            l.Poly("e0a040", (8, 15), (11, 19), (8, 22), (5, 19)).Rect(7, 18, 2, 2, "7c2c48");
            for (int x = 3; x < 13; x += 2)
            {
                l.Rect(x, 27, 1, 2, "d8ac78");
            }
        });
        Part(c, l => l.Rect(0, 8, 16, 2, Wood.Light));
        return c;
    }

    private static void Homestead()
    {
        Add("animal_alpaca", Frames(24, 24, Alpaca));
        Add("animal_quail", Frames(16, 16, Quail));

        Drawn("quail_egg", c =>
        {
            Ramp shell = new("b4a488", "e8dcc0", "fff8e4");
            c.Ball(8, 9, 4, 5, shell);
            foreach ((int x, int y) in new[] { (7, 6), (9, 8), (6, 10), (8, 12), (10, 11), (7, 8) })
            {
                c.Px(x, y, "5c4030").Px(x + 1, y, "8c6c50");
            }
        });
        Drawn("fleece", c =>
        {
            Ramp wool = new("b08058", "dcb484", "f8dcb0");
            foreach ((float x, float y, float r) in new[] { (5f, 7f, 3.2f), (9f, 5.5f, 3.2f), (11.5f, 9f, 3.2f), (8f, 11f, 3.5f), (4.5f, 11f, 3f) })
            {
                c.Ball(x, y, r, r, wool);
            }

            c.Ellipse(8, 9, 3, 2.6f, wool.Mid).Line(6, 8, 8, 10, wool.Dark).Line(9, 7, 11, 9, wool.Dark).Line(6, 12, 9, 12, wool.Dark).Px(7, 6, wool.Light);
        });
        Drawn("alpaca_cloth", c =>
        {
            Ramp weave = new("c09468", "e8c89c", "fff0d4");
            c.Box(2, 3, 12, 9, weave).Rect(3, 5, 10, 1, "b8485c").Rect(3, 9, 10, 1, "b8485c");
            for (int x = 3; x < 13; x += 2)
            {
                c.Px(x, 7, "2c8c8c").Px(x + 1, 6, "2c8c8c").Px(x, 12, weave.Mid).Px(x, 13, weave.Dark);
            }
        });
        Drawn("deviled_eggs", c =>
        {
            c.Ellipse(8, 11, 7, 3.5f, "b8c0d4").Ellipse(8, 10.5f, 6, 2.8f, "eef2f8");
            foreach ((float x, float y) in new[] { (5f, 8.5f), (11f, 8.5f), (8f, 11f) })
            {
                c.Ellipse(x, y, 2.6f, 2.2f, "fffcf0").Ellipse(x, y - 0.5f, 1.3f, 1.2f, "f8c030").Px((int)x, (int)y - 2, "d84830");
            }
        });
        Drawn("nest_noodles", c =>
        {
            c.Poly("c86c44", (2, 8), (14, 8), (12, 14), (4, 14)).Rect(2, 8, 12, 1, "f0a070");
            c.Ellipse(8, 7.5f, 5.5f, 2.8f, "f8d878").Line(4, 7, 7, 6, "d8a840").Line(9, 9, 12, 7, "d8a840").Line(5, 9, 8, 8, "fff0b0");
            c.Ellipse(6, 7, 1.8f, 1.5f, "fffcf0").Px(6, 7, "f8a020").Ellipse(10, 7, 1.8f, 1.5f, "fffcf0").Px(10, 7, "f8a020").Px(8, 5, "8c6048").Px(9, 5, "b4886c");
        });

        Add("tapestry", Tapestry());
        Drawn("tapestry", c =>
        {
            c.Rect(3, 3, 10, 10, "f0dcc0").Rect(3, 4, 10, 1, "b8485c").Rect(3, 11, 10, 1, "b8485c").Rect(1, 1, 14, 2, Wood.Light);
            c.Poly("e0a040", (8, 5), (11, 8), (8, 11), (5, 8)).Rect(7, 7, 2, 2, "7c2c48");
            for (int x = 3; x < 13; x += 2)
            {
                c.Rect(x, 13, 1, 2, "d8ac78");
            }
        });

        AddBoards("floor_walnut", "7c4a34", "522f25");
        Add("floor_birch", Parquet());
        Add("floor_check", FloorTiles("floor_check", "ece4d4", "4c4458", "6c6474"));
        Add("floor_terracotta", FloorTiles("floor_terracotta", "c46c48", "b86040", "e0bc98"));
        Add("floor_slate", Flagstones());
        Add("wall_plaster", Plaster());
        Add("wall_stripes", Stripes());
        Add("wall_roses", Roses());
        Add("wall_panels", Panels());
        Add("wall_brick", Bricks());
    }
}

// Lemons, olives and tea, what is made of them, and the golden flower of the milestones.
static partial class Art
{
    // A low bush, picked clean or showing its pale new leaves.
    private static Canvas TeaBush(bool tips)
    {
        Random rng = Seeded("bush_tea");
        Canvas c = New(32, 32);
        Ramp leaf = new("1f5430", "33743a", "5c9c48");
        Part(c, l => l.Ellipse(16, 29.5f, 13, 2.5f, "8c5c3c").Ellipse(15, 29, 10, 1.4f, "a8744c"));
        Canvas mound = Crown(32, 32, [(16, 13, 10, 9), (8, 19, 8, 8), (24, 19, 8, 8), (16, 20, 12, 8)], leaf, rng, 2.4f);
        c.Blit(mound.Outline(0.6f), 0, 0);
        if (tips)
        {
            foreach ((int x, int y) in Spots(mound, rng, 9, 6, 3))
            {
                c.Px(x, y, "e4fc8c").Px(x - 1, y - 1, "b4e45c").Px(x + 1, y - 1, "b4e45c").Px(x, y - 2, "f4ffc0").Px(x, y + 1, "b4e45c");
            }
        }

        return c;
    }

    private static void Grove()
    {
        Add("tree_lemon", OrchardTree((c, x, y) =>
        {
            Part(c, l => l.Ball(x + 0.5f, y + 0.5f, 3f, 3.6f, new Ramp("c89c14", "f8dc30", "fff890")).Rect(x, y + 4, 2, 1, "c89c14"), 0.55f);
            c.Px(x - 1, y - 1, "fffcd0").Px(x - 1, y - 2, "fffcd0").Px(x + 1, y - 4, "8ccc50").Px(x + 2, y - 4, "8ccc50");
        }));
        Add("tree_olive", OrchardTree((c, x, y) =>
        {
            c.Line(x, y - 4, x - 2, y + 1, "6c3c28").Line(x, y - 4, x + 3, y, "6c3c28").Px(x - 2, y - 4, "b8d4a8").Px(x - 1, y - 4, "b8d4a8").Px(x + 2, y - 5, "b8d4a8").Px(x + 3, y - 5, "b8d4a8").Px(x + 3, y - 3, "b8d4a8").Px(x + 4, y - 3, "b8d4a8");
            Part(c, l => l.Ball(x - 1, y + 3, 2.4f, 3f, new Ramp("2c1c3c", "54345c", "906c98")).Ball(x + 3.5f, y + 2, 2.4f, 3f, new Ramp("48581c", "788c2c", "b4c454")), 0.55f);
        }));
        Add("tree_tea", TeaBush(true));
        Add("bush_tea", TeaBush(false));

        Drawn("lemon", c =>
        {
            Ramp rind = new("c89c14", "f8dc30", "fff890");
            Part(c, l => l.Ball(8, 9, 6, 4.6f, rind).Rect(1, 8, 2, 2, rind.Mid).Rect(13, 8, 2, 2, rind.Dark), 0.5f);
            c.Px(5, 7, "fffcd8").Px(6, 6, "fffcd8").Px(7, 6, "fffcd8");
            Part(c, l => l.Poly("4c9c3e", (8, 5), (10, 1), (13, 1), (12, 4)).Line(9, 4, 12, 2, "8ccc50"), 0.55f);
        });
        Drawn("olive", c =>
        {
            c.Line(8, 1, 6, 6, "6c3c28").Line(8, 1, 11, 7, "6c3c28");
            Part(c, l => l.Poly("789c6c", (8, 2), (12, 1), (15, 3), (11, 4)).Line(9, 2, 13, 2, "b8d4a8"), 0.55f);
            Part(c, l => l.Ball(5, 10, 3.2f, 4.2f, new Ramp("2c1c3c", "54345c", "906c98")), 0.55f);
            Part(c, l => l.Ball(11, 11, 3.2f, 4.2f, new Ramp("48581c", "788c2c", "b4c454")), 0.55f);
            c.Px(4, 8, "d4b8e0").Px(10, 9, "e8f4a0");
        });
        Drawn("tea", c =>
        {
            c.Line(8, 15, 8, 5, "6c7c34");
            Part(c, l => l.Poly("33743a", (8, 12), (2, 11), (1, 7), (5, 8)).Line(7, 11, 3, 8, "5c9c48"), 0.55f);
            Part(c, l => l.Poly("479440", (8, 10), (13, 9), (15, 5), (11, 6)).Line(9, 9, 13, 6, "78bc4c"), 0.55f);
            Part(c, l => l.Poly("9cd44c", (8, 6), (5, 5), (4, 1), (7, 2)).Poly("b4e45c", (8, 6), (11, 4), (11, 1), (9, 2)).Px(8, 1, "f4ffc0").Px(8, 2, "e4fc8c"), 0.55f);
        });
        Drawn("tea_sapling", c =>
        {
            Part(c, l => l.Poly("b86c40", (3, 11), (13, 11), (11, 15), (5, 15)).Rect(3, 11, 10, 1, "e09460"), 0.6f);
            Part(c, l => l.Ball(5, 8, 3, 3, "479440").Ball(11, 8, 3, 3, "479440").Ball(8, 6, 3.6f, 3.6f, "479440"), 0.6f);
            c.Px(6, 4, "e4fc8c").Px(10, 5, "e4fc8c").Px(8, 2, "f4ffc0").Px(4, 6, "b4e45c").Px(11, 7, "b4e45c");
        });
        Drawn("olive_oil", c =>
        {
            Part(c, l => l.Rect(6, 1, 4, 2, "8c5c3c").Rect(7, 3, 2, 3, "d8e8d0").Poly("d8e8d0", (6, 6), (10, 6), (12, 9), (12, 15), (4, 15), (4, 9)), 0.65f);
            c.Rect(5, 9, 6, 5, "b4a420").Rect(5, 9, 6, 1, "e8d840").Rect(5, 10, 1, 4, "e8d840").Rect(6, 11, 4, 3, "f0e4c0").Px(7, 12, "54345c").Px(8, 12, "788c2c").Px(7, 7, "ffffff");
        });
        Drawn("green_tea", c =>
        {
            c.Line(6, 1, 5, 3, "e8f0f4").Line(5, 3, 6, 4, "e8f0f4").Line(10, 1, 9, 3, "e8f0f4").Line(9, 3, 10, 4, "e8f0f4");
            Part(c, l => l.Poly("e8ecf0", (2, 6), (14, 6), (12, 13), (4, 13)).Rect(3, 13, 10, 1, "b8c0d4"), 0.65f);
            c.Ellipse(8, 7, 5, 1.6f, "9cbc3c").Ellipse(7, 6.8f, 2.5f, 0.8f, "c8e068").Rect(4, 10, 8, 1, "4878b8");
        });
        Drawn("lemonade", c =>
        {
            Part(c, l => l.Poly("e0f0f8", (3, 4), (12, 4), (11, 15), (4, 15)), 0.65f);
            c.Poly("f8e048", (4, 7), (11, 7), (10, 14), (5, 14)).Rect(4, 7, 7, 1, "fff8a0").Px(5, 9, "ffffff").Px(5, 10, "ffffff").Rect(7, 10, 2, 2, "fffcd8");
            Part(c, l => l.Line(10, 6, 13, 1, "e0584c"), 0.5f);
            Part(c, l => l.Ball(3.5f, 4, 2.8f, 2.8f, "f8dc30"), 0.5f);
            c.Px(3, 3, "fffcd8").Px(4, 4, "fff890").Px(2, 4, "fff890");
        });
        Drawn("lemon_tart", c =>
        {
            Part(c, l => l.Poly("c88c48", (1, 8), (15, 8), (13, 13), (3, 13)).Rect(1, 8, 14, 1, "e8b468"), 0.6f);
            Part(c, l => l.Ellipse(8, 8, 6.5f, 3, "f8dc30").Ellipse(7, 7.4f, 4, 1.6f, "fff078"), 0.45f);
            Part(c, l => l.Ball(9, 6.5f, 3, 2.4f, "fcec68"), 0.5f);
            c.Px(9, 6, "fffce8").Px(8, 6, "d8b424").Px(10, 6, "d8b424").Px(9, 5, "d8b424").Px(4, 8, "8ccc50").Px(5, 7, "4c9c3e");
        });
        Drawn("bruschetta", c =>
        {
            foreach ((int x, int y) in new[] { (1, 3), (6, 8) })
            {
                Part(c, l => l.Poly("d89c50", (x, y + 3), (x + 3, y), (x + 9, y + 1), (x + 8, y + 6), (x + 2, y + 6)), 0.6f);
                c.Rect(x + 2, y + 3, 6, 2, "f0c474").Rect(x + 3, y + 1, 2, 2, "e4402c").Rect(x + 5, y + 2, 2, 2, "c42c28").Px(x + 3, y + 1, "ff9078").Px(x + 5, y + 4, "479440").Px(x + 6, y + 1, "78bc4c").Px(x + 3, y + 4, "788c2c");
            }
        });
        Drawn("sunpetal", c =>
        {
            Ramp petal = new("d0841c", "fcc828", "fff078");
            foreach ((float x, float y) in new[] { (8f, 3.5f), (12f, 5f), (12.5f, 9.5f), (10f, 12f), (6f, 12f), (3.5f, 9.5f), (4f, 5f) })
            {
                Part(c, l => l.Ball(x, y, 2.6f, 2.6f, petal), 0.4f);
            }

            Part(c, l => l.Ball(8, 8, 3.2f, 3.2f, new Ramp("a8501c", "e8842c", "ffc464")), 0.55f);
            c.Px(7, 6, "fffce0").Px(2, 2, "fffcd0").Px(14, 2, "fffcd0").Px(14, 13, "fffcd0");
        });
    }
}

// The Sunken Barrow: sandstone halls under the dunes, their traps, what lives there and what is made of it.
static partial class Art
{
    private static readonly Ramp Sandstone = new("a87848", "c89c64", "e4c08c");
    private static readonly Ramp Linen = new("a89878", "d8ccac", "f4ecd4");
    private static readonly Ramp Gilt = new("a86c14", "e8b428", "fff078");

    private static Canvas Flags(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "b08a58");
        foreach ((int x, int y, int w, int h) in new[] { (0, 0, 9, 7), (10, 0, 5, 7), (0, 8, 5, 7), (6, 8, 9, 7) })
        {
            c.Rect(x, y, w, h, "c4a06c").Rect(x, y, w, 1, "d4b07c").Rect(x, y, 1, h, "d4b07c");
        }

        for (int speck = 0; speck < 9; speck++)
        {
            c.Px(rng.Next(16), rng.Next(16), rng.Next(2) == 0 ? "a8844c" : "dcbc8c");
        }

        return c;
    }

    private static Canvas BarrowWall(bool face)
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "4c3428");
        if (!face)
        {
            Random rng = Seeded("barrow_wall");
            Patches(c, rng, "4c3428", 0.07f, 2);
            Speckle(c, rng, "432e24", 24);
            Chips(c, rng, "6c4c38", "5c4030", "342218", 3);
            return c;
        }

        c.Rect(0, 0, 16, 3, "5c4030").Rect(0, 3, 16, 1, "e4c08c");
        for (int row = 0; row < 3; row++)
        {
            for (int x = -4 + (row % 2 * 4); x < 16; x += 8)
            {
                c.Rect(Math.Max(0, x), 4 + (row * 4), Math.Min(7, Math.Min(16 - x, x + 7)), 3, Sandstone.Mid).Rect(Math.Max(0, x), 4 + (row * 4), Math.Min(7, Math.Min(16 - x, x + 7)), 1, Sandstone.Light);
            }
        }

        return Ledge(c.Rect(0, 15, 16, 1, "6c4830"), "f4dcac", 3);
    }

    private static Canvas BarrowStair(bool up)
    {
        Canvas c = New(16, 16);
        c.Rect(1, 1, 14, 14, Sandstone.Dark).Rect(2, 2, 12, 12, "1c1020");
        for (int step = 0; step < 4; step++)
        {
            int shade = up ? 3 - step : step;
            Rgba tone = Sandstone.Light.Mix("1c1020", shade * 0.24f);
            c.Rect(2 + (step * (up ? 0 : 1)), 2 + (step * 3), 12 - (step * (up ? 0 : 2)), 2, tone);
        }

        if (up)
        {
            c.Poly("fff078", (8, 0), (12, 5), (4, 5)).Rect(7, 5, 2, 3, "fff078");
        }

        return c.Outline();
    }

    private static Canvas SpikeTrap(int phase)
    {
        Canvas c = New(16, 16);
        c.Rect(1, 1, 14, 14, "8c6c48").Rect(2, 2, 12, 12, "a88860").Rect(1, 1, 14, 1, "6c5034");
        foreach (int y in new[] { 4, 8, 12 })
        {
            foreach (int x in new[] { 4, 8, 12 })
            {
                c.Rect(x - 1, y, 3, 2, "2c1c18");
                if (phase == 1)
                {
                    c.Px(x, y, "d8dce8").Px(x, y - 1, "f8fcff");
                }
                else if (phase == 2)
                {
                    c.Rect(x - 1, y - 1, 3, 2, "9ca0b4").Px(x, y - 2, "d8dce8").Px(x, y - 3, "ffffff").Px(x - 1, y - 1, "d8dce8");
                }
            }
        }

        return c;
    }

    private static Canvas FlameTrap(int phase)
    {
        Canvas c = New(16, 16);
        c.Ellipse(8, 9, 7, 6, "7c5c40").Ellipse(8, 9, 5.5f, 4.6f, "4c342c").Ellipse(8, 9, 3.5f, 3, phase == 0 ? "1c1018" : "c8481c");
        c.Line(4, 9, 12, 9, "8c6c4c").Line(8, 5, 8, 13, "8c6c4c");
        if (phase == 1)
        {
            c.Ellipse(8, 9, 2, 1.6f, "f8a030").Px(8, 9, "fff078").Px(6, 6, "f8a030").Px(11, 5, "f87c1c");
        }
        else if (phase == 2)
        {
            c.Poly("e8481c", (2, 11), (4, 4), (6, 7), (8, 0), (10, 6), (12, 3), (14, 11), (11, 14), (5, 14)).Poly("f8a030", (4, 11), (5, 7), (7, 9), (8, 4), (10, 9), (11, 7), (12, 11), (10, 13), (6, 13)).Ellipse(8, 11, 2.4f, 2.2f, "fff078");
        }

        return c;
    }

    private static Canvas Urn()
    {
        Canvas c = New(16, 16);
        Part(c, l => l.Ball(8, 10, 5.6f, 5.2f, new Ramp("8c3c24", "c06434", "e89458")).Rect(6, 3, 4, 3, "c06434").Rect(4, 2, 8, 2, "d87c44").Rect(5, 14, 6, 1, "8c3c24"), 0.7f);
        c.Rect(3, 9, 10, 1, "3c2438").Rect(3, 12, 10, 1, "3c2438");
        foreach (int x in new[] { 4, 7, 10 })
        {
            c.Px(x, 11, "f0c474").Px(x + 1, 10, "f0c474");
        }

        return c;
    }

    private static Canvas Sarcophagus()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Poly(Sandstone.Mid, (3, 2), (13, 2), (15, 8), (13, 23), (3, 23), (1, 8)).Line(3, 3, 12, 3, Sandstone.Light).Line(2, 8, 4, 22, Sandstone.Light), 0.7f);
        c.Ellipse(8, 8, 3.4f, 3.6f, Gilt.Mid).Rect(4, 5, 8, 2, "2c5c9c").Px(6, 8, "2b1a2c").Px(9, 8, "2b1a2c").Rect(7, 11, 2, 2, Gilt.Dark);
        c.Line(4, 13, 11, 17, Gilt.Mid).Line(11, 13, 4, 17, Gilt.Mid).Rect(5, 19, 6, 1, "2c5c9c").Rect(5, 21, 6, 1, Gilt.Mid);
        return c;
    }

    private static Canvas Brazier()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(7, 15, 2, 7, "5c4434").Rect(4, 22, 8, 2, "5c4434").Poly("8c6440", (2, 11), (14, 11), (11, 16), (5, 16)).Rect(2, 11, 12, 1, Gilt.Mid), 0.65f);
        Part(c, l => l.Poly("e8481c", (4, 11), (3, 7), (6, 8), (7, 2), (10, 7), (12, 5), (12, 11)).Poly("f8a030", (5, 11), (6, 7), (8, 9), (9, 5), (11, 11)).Ellipse(8, 10, 2, 1.8f, "fff078"), 0.4f);
        return c;
    }

    // The doorway cut into a mound of sand and stone.
    private static Canvas BarrowGate()
    {
        Canvas c = New(80, 72);
        Part(c, l => l.Ball(40, 52, 39, 38, "d4a45c").Rect(1, 52, 78, 20, "d4a45c"), 0.55f);
        Random rng = Seeded("barrow_gate");
        for (int speck = 0; speck < 220; speck++)
        {
            int x = rng.Next(80);
            int y = rng.Next(72);
            if (c.Solid(x, y - 2) && c.Solid(x - 2, y) && c.Solid(x + 2, y))
            {
                c.Px(x, y, rng.Next(2) == 0 ? "b8884c" : "ecc47c").Px(x + 1, y, "b8884c");
            }
        }

        Part(c, l => l.Rect(23, 24, 34, 48, Sandstone.Mid).Rect(23, 24, 34, 1, Sandstone.Light), 0.7f);
        Part(c, l => l.Box(20, 17, 40, 8, Sandstone).Box(24, 13, 32, 5, Sandstone), 0.7f);
        Part(c, l => l.Box(22, 28, 8, 44, Sandstone).Box(50, 28, 8, 44, Sandstone), 0.7f);
        c.Rect(32, 35, 16, 37, "1c1020").Rect(34, 33, 12, 2, "1c1020").Rect(36, 68, 8, 1, "3c2c24").Rect(34, 71, 12, 1, "5c4434");
        c.Ellipse(40, 20.5f, 3.5f, 3, Gilt.Mid).Px(39, 20, "2b1a2c").Px(41, 20, "2b1a2c").Rect(28, 20, 8, 2, "2c5c9c").Rect(44, 20, 8, 2, "2c5c9c");
        foreach (int x in new[] { 25, 53 })
        {
            c.Rect(x, 36, 2, 2, "2c5c9c").Rect(x, 43, 2, 2, Gilt.Dark).Rect(x, 50, 2, 2, "2c5c9c").Rect(x, 57, 2, 2, Gilt.Dark).Rect(x, 64, 2, 2, "2c5c9c");
        }

        return c;
    }

    // Sand and a sealed slab in front of the doorway.
    private static Canvas BarrowSeal()
    {
        Canvas c = New(48, 46);
        Part(c, l => l.Box(15, 2, 18, 42, new Ramp("8c6c4c", "ac8c64", "ccac80")), 0.7f);
        c.Ellipse(24, 18, 4, 4, Gilt.Dark).Ellipse(24, 18, 2.5f, 2.5f, "ac8c64").Px(24, 18, Gilt.Light).Line(17, 29, 30, 29, "6c5038").Line(19, 33, 28, 33, "6c5038").Line(28, 3, 23, 13, "6c5038");
        Part(c, l => l.Ball(9, 43, 9, 6, "d4a45c").Ball(38, 43, 10, 7, "d4a45c").Ball(24, 46, 13, 5, "d4a45c"), 0.55f);
        c.Px(7, 40, "ecc47c").Px(36, 39, "ecc47c").Px(22, 43, "ecc47c").Px(27, 44, "b8884c");
        return c;
    }

    private static void Mummy(Canvas c, int f)
    {
        Part(c, l => l.Rect(4, 17, 3, 6 - f, Linen.Mid).Rect(9, 17, 3, 5 + f, Linen.Dark).Rect(4, 10, 8, 8, Linen.Mid).Ball(8, 6, 4.4f, 4.6f, Linen), 0.7f);
        c.Rect(5, 5, 6, 2, "2b1a2c").Px(6, 5, "7cf8c8").Px(9, 5, "7cf8c8");
        foreach (int y in new[] { 3, 8, 12, 15, 19 })
        {
            c.Line(4, y + 1, 11, y, Linen.Dark);
        }

        Part(c, l => l.Rect(1 + f, 11, 4, 2, Linen.Light).Rect(11 - f, 12, 4, 2, Linen.Mid), 0.6f);
        c.Line(12, 14, 14 - f, 18 + f, Linen.Light);
    }

    private static void ScarabSwarm(Canvas c, int f)
    {
        foreach ((int x, int y, int turn) in new[] { (4, 5, 0), (11, 4, 1), (8, 10, 0), (3, 12, 1), (13, 11, 0) })
        {
            int bob = (turn + f) % 2;
            Part(c, l => l.Ball(x, y + bob, 2.4f, 2.8f, new Ramp("0c4c48", "18847c", "6ce4cc")), 0.7f);
            c.Px(x, y - 2 + bob, Gilt.Mid).Px(x, y + 1 + bob, "0c2c30").Px(x - 3, y + bob - f, "2b1a2c").Px(x + 2, y + bob - f, "2b1a2c").Px(x - 3, y + 2 + bob - turn, "2b1a2c").Px(x + 2, y + 2 + bob - turn, "2b1a2c");
        }
    }

    private static void UrnSpirit(Canvas c, int f)
    {
        Ramp mist = new(Rgba.Hex("2c8c9c", 220), Rgba.Hex("54c4c8", 225), Rgba.Hex("c4fcf0", 235));
        Part(c, l => l.Ball(8, 8 + f, 5, 5.4f, mist).Poly(mist.Mid, (4, 10 + f), (12, 10 + f), (10, 16 + f), (6, 16)).Px(7 + (f * 2), 17 + f, mist.Light).Px(8, 18, mist.Mid), 0.5f);
        c.Rect(5, 6 + f, 2, 3, "10243c").Rect(9, 6 + f, 2, 3, "10243c").Px(5, 6 + f, "ffffff").Px(9, 6 + f, "ffffff").Rect(7, 11 + f, 2, 2, "10243c");
        Part(c, l => l.Poly("c06434", (3, 20), (13, 20), (11, 23), (5, 23)).Rect(3, 19, 10, 1, "e89458"), 0.65f);
        Part(c, l => l.Rect(1, 10 + f, 2, 2, mist.Light).Rect(13, 11 - f, 2, 2, mist.Mid), 0.5f);
    }

    private static void BarrowKing(Canvas c, int f)
    {
        Ramp robe = new("182c5c", "2c5c9c", "5c9cd8");
        Part(c, l => l.Poly(robe.Mid, (8, 13), (24, 13), (29, 31), (3, 31)).Poly(robe.Dark, (22, 13), (24, 13), (29, 31), (24, 31)), 0.7f);
        Part(c, l => l.Rect(11, 14, 10, 12, Linen.Mid).Rect(11, 26, 4, 5, Linen.Mid).Rect(17, 26, 4, 5, Linen.Dark), 0.7f);
        foreach (int y in new[] { 17, 21, 24, 28 })
        {
            c.Line(11, y + 1, 20, y, Linen.Dark);
        }

        c.Rect(10, 14, 12, 3, Gilt.Mid).Rect(10, 14, 12, 1, Gilt.Light).Px(16, 17, "e43444").Px(15, 17, "e43444").Rect(11, 25, 10, 1, Gilt.Mid);
        Part(c, l => l.Poly(Gilt.Mid, (9, 4), (23, 4), (26, 15), (21, 14), (11, 14), (6, 15)), 0.7f);
        foreach (int x in new[] { 8, 10, 21, 23 })
        {
            c.Line(x, 6, x - (x < 16 ? 1 : -1), 13, robe.Mid);
        }

        Part(c, l => l.Ball(16, 8.5f, 5, 5, Linen), 0.7f);
        c.Rect(12, 7, 8, 3, "2b1a2c").Rect(13, 8, 2, 1, f == 0 ? "f83c2c" : "fc9c3c").Rect(17, 8, 2, 1, f == 0 ? "f83c2c" : "fc9c3c").Line(13, 11, 19, 11, Linen.Dark);
        Part(c, l => l.Rect(10, 3, 12, 2, Gilt.Mid).Poly(Gilt.Light, (14, 3), (16, 0), (18, 3)), 0.6f);
        c.Px(16, 2, "20a868");
        Part(c, l => l.Rect(2 + f, 16, 7, 3, Linen.Light).Rect(23 - f, 16, 7, 3, Linen.Mid), 0.65f);
        Part(c, l => l.Rect(2 + f, 6, 2, 24, Gilt.Dark).Ball(3 + f, 5, 2.8f, 2.8f, new Ramp("0c4c48", "18847c", "6ce4cc")), 0.65f);
    }

    private static void Barrow()
    {
        Add("barrow_floor0", Flags("barrow_floor0"));
        Add("barrow_floor1", Flags("barrow_floor1"));
        Add("barrow_wall", BarrowWall(false));
        Add("barrow_face", BarrowWall(true));
        Add("barrow_stair", BarrowStair(false));
        Add("barrow_stair_up", BarrowStair(true));
        for (int phase = 0; phase < 3; phase++)
        {
            string suffix = phase switch { 1 => "_warn", 2 => "_up", _ => "" };
            Add("spike_trap" + suffix, SpikeTrap(phase));
            Add("flame_trap" + suffix, FlameTrap(phase));
        }

        Add("urn", Urn());
        Add("sarcophagus", Sarcophagus());
        Add("brazier", Brazier());
        Add("barrow_gate", BarrowGate());
        Add("obstacle_barrowdoor", BarrowSeal());
        Add("enemy_mummy", Frames(16, 24, Mummy));
        Add("enemy_scarab_swarm", Frames(16, 16, ScarabSwarm));
        Add("enemy_urn_spirit", Frames(16, 24, UrnSpirit));
        Add("enemy_barrow_king", Frames(32, 32, BarrowKing));

        Drawn("linen_wrap", c =>
        {
            Part(c, l => l.Ball(7, 9, 5.5f, 5.5f, Linen).Poly(Linen.Mid, (9, 11), (15, 12), (14, 15), (8, 14)), 0.65f);
            c.Line(2, 8, 11, 5, Linen.Dark).Line(2, 11, 12, 8, Linen.Dark).Line(4, 13, 12, 11, Linen.Dark).Line(9, 13, 14, 13, Linen.Light);
        });
        Drawn("scarab_shell", c =>
        {
            Part(c, l => l.Ball(8, 9, 5.5f, 6, new Ramp("0c4c48", "18847c", "6ce4cc")), 0.7f);
            c.Line(8, 5, 8, 14, "0c2c30").Rect(4, 5, 8, 1, Gilt.Mid).Rect(6, 3, 4, 2, Gilt.Mid).Px(5, 7, "e4fff4").Px(6, 7, "e4fff4");
        });
        Drawn("spirit_ash", c =>
        {
            Part(c, l => l.Poly("8c94a8", (1, 14), (5, 9), (8, 10), (11, 8), (15, 14)).Line(2, 13, 6, 10, "c4ccdc"), 0.6f);
            c.Px(8, 6, "c4fcf0").Px(8, 5, "54c4c8").Px(6, 3, "54c4c8").Px(10, 2, "c4fcf0").Px(11, 5, "54c4c8").Px(5, 12, "54c4c8").Px(10, 11, "c4fcf0");
        });
        Drawn("king_seal", c =>
        {
            Part(c, l => l.Ball(8, 8, 7, 7, Gilt), 0.7f);
            c.Ellipse(8, 8, 4.8f, 4.8f, Gilt.Dark).Ellipse(8, 8.5f, 2.2f, 3, "18847c").Rect(7, 4, 2, 2, "18847c").Line(4, 6, 6, 8, "6ce4cc").Line(12, 6, 10, 8, "6ce4cc").Line(4, 11, 6, 10, "6ce4cc").Line(12, 11, 10, 10, "6ce4cc");
        });
        Drawn("khopesh", c =>
        {
            Part(c, l => l.Line(2, 14, 5, 11, "5c3c28").Line(3, 14, 6, 11, "8c5c3c"), 0.6f);
            Part(c, l => l.Line(3, 10, 7, 14, Gilt.Mid), 0.6f);
            Part(c, l => l.Poly("c8d4e0", (5, 10), (8, 7), (7, 4), (9, 1), (14, 2), (15, 6), (12, 5), (10, 5), (10, 8), (7, 12)).Line(8, 2, 13, 2, "ffffff"), 0.7f);
            c.Line(6, 10, 9, 7, "8c9cb0").Px(4, 12, Gilt.Light);
        });
        Drawn("scarab_ring", c =>
        {
            Part(c, l => l.Ellipse(8, 10, 5.5f, 5, Gilt.Mid), 0.65f);
            for (int x = 5; x < 11; x++)
            {
                for (int y = 8; y < 13; y++)
                {
                    c.Clear(x, y);
                }
            }

            Part(c, l => l.Ball(8, 5, 3.2f, 3.4f, new Ramp("0c4c48", "18847c", "6ce4cc")), 0.65f);
            c.Line(8, 3, 8, 8, "0c2c30").Px(6, 4, "e4fff4");
        });
        Pair("linen_boots", With(('1', "f4ecd4"), ('2', "d8ccac"), ('3', "a89878"), ('4', "2c5c9c"), ('5', "7c5434")),
        [
            "444444..",
            "111111..",
            "22213...",
            "13222...",
            "22213...",
            "1322213.",
            "22213222",
            "13222213",
            "55555555",
        ]);

    }
}

static partial class Art
{
    // The dishes a practiced cook turns out.
    private static void KitchenDishes()
    {
        Item("ratatouille",
            "..............",
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...GyrhhrGy...",
            ".rrYYrGGhhrrr.",
            ".rhHrrYyrrGgr.",
            ".WrrrGgrrhhrv.",
            ".WWWWWWWWWWvv.",
            "..wWwwwwwwwv..",
            "...wwwwwwvv...",
            "....vvvvvv....",
            "..............");
        Item("mushroom_risotto",
            "..............",
            "..............",
            "......lLl.....",
            "..lL.lLLLl....",
            ".lLLl.eAeELl..",
            ".AeAEeEAeLLLl.",
            "AEeAELlEeEeAAA",
            "AEEAEEAGEEAEAa",
            ".bBBBBBBBBBBd.",
            ".bBbbbbbbbbbd.",
            "..bbbbbbbbbd..",
            "....dddddd....",
            "..............",
            "..............");
        Item("seafood_paella",
            "..............",
            "..............",
            ".....jJ.......",
            "....jJ.j.kt...",
            "..yYjyYyktyy..",
            ".tYYyGyyYykkt.",
            "ttyktYoRyjjyst",
            "sSkkyYyyyjyJSs",
            ".tsyyyGyyyyst.",
            "..tssssssssst.",
            "...tttttttt...",
            "..............",
            "..............",
            "..............");
        Item("blueberry_muffin",
            "..............",
            "..............",
            ".....OOOOo....",
            "...OObBOOOoo..",
            "..OOOddOObBoo.",
            ".OObBOOOOddop.",
            ".OOddOOObBoopp",
            ".ppppppppppppp",
            "..eceeceeceec.",
            "..eceeceecee..",
            "...ceeceecec..",
            "...cccccccc...",
            "..............",
            "..............");
        Item("beet_salad",
            "..............",
            "..............",
            "......G.......",
            "...G.gGG.hG...",
            "..GhhGeEhHhg..",
            ".GhHhiGghhiGG.",
            ".ghhiiGeEiGgg.",
            ".EEEEEEEEEEEc.",
            ".eEEEEEEEEeec.",
            "..eEEEeeeeec..",
            "...eeeeeeec...",
            "....cccccc....",
            "..............",
            "..............");
        Item("melon_sorbet",
            "........Gg....",
            ".....JJJg.....",
            "....JjjjJ.....",
            "..JJJjjjjAAa..",
            ".JjjjjJAOOOOa.",
            ".XXXXXXXXXXXx.",
            "..XeXXXXXXXx..",
            "...XeXXXXXx...",
            "....XXXXXx....",
            "......Xx......",
            "......Xx......",
            "....XXXXxx....",
            "..............",
            "..............");
    }
}

// The astronomer, the observatory they build, and what comes down from the sky.
static partial class Art
{
    private static void AstronomerShoulders(Canvas c)
    {
        Part(c, l => l.Poly("e8b434", (18, 37), (24, 43), (30, 37), (28, 36), (24, 40), (20, 36)), 0.55f);
        Part(c, l => l.Ellipse(24, 44, 3, 3, "dcdcec").Ellipse(25.5f, 43, 2.4f, 2.4f, "2c2c6c"), 0.55f);
        foreach ((int x, int y) in new[] { (11, 43), (15, 46), (34, 42), (38, 46), (31, 45) })
        {
            c.Px(x, y, "fce678").Px(x - 1, y, "a86c20").Px(x + 1, y, "a86c20").Px(x, y - 1, "a86c20").Px(x, y + 1, "a86c20");
        }
    }

    private static void AstronomerPortrait(Canvas c)
    {
        // A crescent pin and round lenses on a cord.
        Part(c, l => l.Ellipse(14, 11, 3.5f, 3.5f, "fce678").Ellipse(16, 10, 2.8f, 2.8f, "9090b4"), 0.5f);
        foreach (int x in new[] { 15, 26 })
        {
            c.Rect(x + 1, 19, 5, 1, "d8d8f0").Rect(x + 1, 26, 5, 1, "8c8cb0").Rect(x, 20, 1, 6, "d8d8f0").Rect(x + 6, 20, 1, 6, "8c8cb0");
        }

        c.Rect(22, 21, 4, 1, "b0b0d0").Line(14, 22, 11, 28, "e8b434");
    }

    // A copper dome with a spyglass poking out, a star over the door and star charts beside it.
    private static void ObservatoryDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = tier == 3 ? 28 : w / 2;
        (int domeY, int radius) = tier switch { 1 => (17, 9), 2 => (19, 11), _ => (21, 12) };
        int starY = frame.Emblem;
        Ramp copper = new("2c6c68", "48a490", "98dcc0");
        Part(c, l =>
        {
            for (int y = domeY - radius; y <= domeY; y++)
            {
                int half = (int)MathF.Round(MathF.Sqrt(Math.Max(0, (radius * radius) - ((y - domeY) * (y - domeY)))));
                l.Rect(center - half, y, half * 2, 1, copper.Mid).Rect(center - half, y, Math.Max(1, half / 2), 1, copper.Light).Rect(center + (half / 2), y, Math.Max(1, half - (half / 2)), 1, copper.Dark);
            }

            l.Rect(center - radius - 2, domeY, (radius * 2) + 4, 3, Gold.Mid).Rect(center - radius - 2, domeY, (radius * 2) + 4, 1, Gold.Light);
            l.Rect(center - 2, domeY - radius + 1, 4, radius - 1, "1c1c3c");
        });
        Part(c, l => l.Poly(Iron.Mid, (center - 1, domeY - 3), (center + radius, domeY - radius - 3), (center + radius + 3, domeY - radius + 1), (center + 1, domeY)).Line(center, domeY - 3, center + radius, domeY - radius - 2, Iron.Light).Rect(center + radius, domeY - radius - 3, 3, 4, Gold.Mid), 0.65f);
        Part(c, l => l.Ellipse(frame.Door, starY, 5, 5, "1c1c54"), 0.65f);
        c.Stamp(frame.Door - 3, starY - 3, With(('1', "fce678"), ('2', "fffbe0")),
            "..11..",
            "..11..",
            "112211",
            "112211",
            "..11..",
            "..11..");

        // A chart pinned up and a brass sphere on a stand.
        Part(c, l => l.Box(3, bottom - 14, 10, 12, new Ramp("a87c48", "ecd49c", "fff0c8")), 0.65f);
        c.Px(5, bottom - 11, "34347c").Px(9, bottom - 9, "34347c").Px(7, bottom - 6, "34347c").Px(10, bottom - 5, "34347c").Line(5, bottom - 11, 9, bottom - 9, "8c8cc0").Line(9, bottom - 9, 7, bottom - 6, "8c8cc0");
        Part(c, l => l.Rect(w - 10, bottom - 7, 2, 8, Wood.Mid).Rect(w - 13, bottom - 1, 8, 2, Wood.Dark).Ellipse(w - 9, bottom - 11, 5, 5, Gold.Dark).Ellipse(w - 9, bottom - 11, 3.5f, 3.5f, "34347c").Line(w - 14, bottom - 9, w - 4, bottom - 13, Gold.Light), 0.65f);
        if (tier > 1)
        {
            Lantern(c, frame.Door - 16, frame.DoorTop + 1);
            Lantern(c, frame.Door + 16, frame.DoorTop + 1);
        }
    }

    // A splinter of a star, pale gold at its heart and blue at its edges.
    private static void StarShard(Canvas c)
    {
        Part(c, l => l.Poly("5cb4fc", (8, 1), (10, 6), (15, 8), (10, 10), (8, 15), (6, 10), (1, 8), (6, 6)), 0.65f);
        c.Poly("fce678", (8, 4), (10, 7), (12, 8), (10, 9), (8, 12), (6, 9), (4, 8), (6, 7));
        c.Rect(7, 7, 2, 2, "fffbe0").Px(8, 2, "d8f0ff").Px(2, 8, "d8f0ff").Px(12, 3, "d8f0ff").Px(3, 12, "d8f0ff");
    }

    // A shard held in a glass lantern on a tall iron foot.
    private static Canvas StarLamp()
    {
        Canvas c = New(16, 32);
        c.Ellipse(8, 11, 7.5f, 9, Rgba.Hex("fce678", 50));
        Part(c, l => l.Rect(7, 17, 2, 12, Iron.Mid).Rect(7, 17, 1, 12, Iron.Light).Rect(4, 29, 8, 2, Iron.Mid).Rect(4, 29, 8, 1, Iron.Light), 0.65f);
        Part(c, l => l.Poly("34347c", (8, 2), (13, 7), (3, 7)).Rect(4, 7, 8, 10, "a8dcfc").Rect(3, 16, 10, 2, Gold.Mid).Rect(4, 7, 8, 1, Gold.Light), 0.65f);
        c.Poly("fce678", (8, 8), (9, 11), (11, 12), (9, 13), (8, 15), (7, 13), (5, 12), (7, 11)).Rect(7, 11, 2, 2, "fffbe0");
        c.Rect(4, 8, 1, 8, Gold.Dark).Rect(11, 8, 1, 8, Gold.Dark);
        return c;
    }

    // A brass tube on three legs, tipped up at the sky.
    private static Canvas Telescope()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Line(8, 18, 3, 30, Wood.Mid).Line(7, 18, 2, 30, Wood.Mid).Line(8, 18, 13, 30, Wood.Dark).Line(9, 18, 14, 30, Wood.Dark).Line(8, 18, 8, 30, Wood.Light), 0.65f);
        Part(c, l => l.Poly(Gold.Mid, (1, 18), (11, 5), (15, 9), (4, 21)).Line(2, 18, 11, 6, Gold.Light).Line(5, 20, 14, 10, Gold.Dark).Poly(Gold.Dark, (10, 4), (13, 2), (16, 7), (14, 9)), 0.65f);
        c.Line(6, 12, 9, 15, "34347c").Px(14, 4, "a8dcfc").Px(13, 3, "d8f0ff");
        Part(c, l => l.Ellipse(8, 17, 2, 2, Iron.Mid), 0.65f);
        return c;
    }

    private static void Stargazing()
    {
        Drawn("star_shard", StarShard);
        Drawn("star_ring", c =>
        {
            Part(c, l => l.Ellipse(8, 10, 5.5f, 5, Gold.Mid), 0.65f);
            for (int y = 7; y <= 13; y++)
            {
                for (int x = 5; x <= 10; x++)
                {
                    if (((x - 7.5f) * (x - 7.5f)) + ((y - 10) * (y - 10)) < 9)
                    {
                        c.Clear(x, y);
                    }
                }
            }

            c.Px(4, 8, Gold.Light).Px(3, 10, Gold.Light);
            Part(c, l => l.Poly("5cb4fc", (8, 1), (10, 4), (12, 5), (10, 6), (8, 9), (6, 6), (4, 5), (6, 4)), 0.65f);
            c.Rect(7, 4, 2, 2, "fffbe0");
        });

        Add("star_lamp", StarLamp());
        Drawn("star_lamp", c =>
        {
            Part(c, l => l.Poly("34347c", (8, 0), (13, 4), (3, 4)).Rect(4, 4, 8, 8, "a8dcfc").Rect(3, 11, 10, 2, Gold.Mid).Rect(7, 13, 2, 2, Iron.Mid).Rect(4, 14, 8, 2, Iron.Mid), 0.65f);
            c.Poly("fce678", (8, 5), (9, 7), (11, 8), (9, 9), (8, 11), (7, 9), (5, 8), (7, 7)).Rect(7, 7, 2, 2, "fffbe0");
        });

        Add("telescope", Telescope());
        Drawn("telescope", c =>
        {
            Part(c, l => l.Line(8, 9, 4, 15, Wood.Mid).Line(8, 9, 12, 15, Wood.Dark).Line(8, 9, 8, 15, Wood.Light), 0.65f);
            Part(c, l => l.Poly(Gold.Mid, (1, 9), (11, 1), (14, 5), (4, 12)).Line(2, 9, 11, 2, Gold.Light).Poly(Gold.Dark, (10, 1), (13, 0), (15, 4), (13, 6)), 0.65f);
            c.Px(13, 1, "d8f0ff").Line(6, 6, 8, 9, "34347c");
        });

        // The one that is seen coming down.
        Canvas falling = New(16, 16);
        falling.Line(15, 0, 6, 9, Rgba.Hex("a8dcfc", 150)).Line(14, 0, 6, 8, Rgba.Hex("d8f0ff", 110)).Line(15, 1, 7, 9, Rgba.Hex("d8f0ff", 110));
        falling.Poly("fce678", (5, 7), (6, 9), (9, 10), (6, 11), (5, 14), (4, 11), (1, 10), (4, 9)).Rect(4, 9, 2, 2, "fffbe0");
        Add("fx_star", falling);

    }
}

// The rabbit, parrot and turtle, and the bottle that comes up on a line.
static partial class Art
{
    private static void PetRabbit(Canvas c, int f)
    {
        Ramp coat = new("8a6a54", "c4a488", "ecd8bc");
        Rgba white = "fcf6ec";
        Part(c, l => l.Ellipse(3, 9 - f, 2, 2, white), 0.55f);
        Part(c, l => l.Ball(7, 10 - f, 4.5f, 3.4f, coat).Ellipse(5, 11 - f, 2.6f, 2.4f, coat.Mid));
        Part(c, l => l.Line(8 - f, 1 + f, 10, 6, coat.Mid).Line(9 - f, 1 + f, 11, 6, coat.Mid), 0.55f);
        Part(c, l => l.Line(11 + f, 1 + f, 11, 6, coat.Light).Line(12 + f, 1 + f, 12, 6, coat.Mid), 0.55f);
        Part(c, l => l.Ball(11, 8 - f, 3.2f, 2.8f, coat).Rect(12, 9 - f, 2, 2, white), 0.55f);
        c.Px(11 + f, 3 + f, "e8869c").Px(11, 4, "e8869c");
        c.Px(12, 7 - f, "2b1a2c").Px(14, 8 - f, "e8869c");
        c.Rect(f == 0 ? 3 : 1, 13, 4, 2, coat.Dark).Rect(f == 0 ? 10 : 11, 13, 2, 2, coat.Mid);
        c.Outline();
    }

    private static void PetParrot(Canvas c, int f)
    {
        Ramp body = new("a82830", "dc4038", "f47860");
        Ramp wing = new("24489c", "3e7ac2", "78b8ea");
        Part(c, l => l.Poly(wing.Mid, (6, 8), (1, 14), (3, 14), (8, 10)).Line(2, 13, 6, 9, "f0c638"), 0.55f);
        Part(c, l => l.Ball(8, 7, 3.4f, 3.6f, body));
        Part(c, l => l.Ball(10.5f, 4, 2.8f, 2.6f, body).Ellipse(11.5f, 4, 1.5f, 1.4f, "fcf6ec"), 0.55f);
        Part(c, l => l.Poly("f4c040", (12, 3), (15, 4), (14, 7), (12, 5)).Px(14, 6, "5c3c24"), 0.55f);
        c.Px(11, 3, "2b1a2c");

        // The wing is up on one beat and down on the next.
        if (f == 0)
        {
            Part(c, l => l.Poly(wing.Mid, (6, 6), (2, 1), (6, 2), (10, 6)).Line(3, 2, 8, 6, "4c9c3e").Line(2, 1, 5, 2, wing.Light), 0.6f);
        }
        else
        {
            Part(c, l => l.Poly(wing.Mid, (6, 6), (10, 7), (8, 12), (4, 13)).Line(7, 7, 6, 10, "4c9c3e").Line(8, 8, 6, 12, wing.Light), 0.6f);
        }

        c.Outline();
    }

    private static void PetTurtle(Canvas c, int f)
    {
        Ramp skin = new("3c7434", "64a444", "9cd064");
        Ramp shell = new("5c3c24", "8c6434", "bc9450");
        foreach ((int x, int lean) in new[] { (3, -f), (9, f) })
        {
            Part(c, l => l.Rect(x + lean, 11, 2, 3, skin.Mid).Px(x + lean + 1, 13, skin.Light), 0.55f);
        }

        c.Px(1, 11, skin.Mid).Px(2, 11, skin.Mid);
        Part(c, l => l.Ball(12.5f, 9 - f, 2.6f, 2.3f, skin), 0.55f);
        Part(c, l => l.Ball(7, 8.5f, 5.5f, 4, shell).Rect(1, 11, 13, 1, "d8b46c"), 0.65f);
        c.Line(4, 7, 6, 5, shell.Dark).Line(6, 5, 9, 5, shell.Dark).Line(9, 5, 11, 7, shell.Dark).Line(4, 7, 6, 10, shell.Dark).Line(11, 7, 9, 10, shell.Dark).Line(4, 7, 11, 7, shell.Dark);
        c.Px(13, 8 - f, "2b1a2c");
        c.Outline();
    }

    private static void Kennelmates()
    {
        Add("pet_rabbit", Frames(16, 16, PetRabbit));
        Add("pet_parrot", Frames(16, 16, PetParrot));
        Add("pet_turtle", Frames(16, 16, PetTurtle));
        Drawn("pet_rabbit", c =>
        {
            Ramp coat = new("8a6a54", "c4a488", "ecd8bc");
            Part(c, l => l.Ellipse(5, 4, 2, 4, coat.Mid).Ellipse(5, 4, 0.8f, 2.8f, "e8869c"), 0.6f);
            Part(c, l => l.Ellipse(11, 4, 2, 4, coat.Mid).Ellipse(11, 4, 0.8f, 2.8f, "e8869c"), 0.6f);
            Part(c, l => l.Ball(8, 10, 5.5f, 4.8f, coat), 0.6f);
            c.Ellipse(8, 12, 3, 2.2f, "fcf6ec").Rect(5, 9, 1, 2, "2b1a2c").Rect(10, 9, 1, 2, "2b1a2c").Rect(7, 11, 2, 1, "e8869c").Px(7, 13, "5c4858").Px(8, 12, "5c4858").Px(9, 13, "5c4858");
        });
        Drawn("pet_parrot", c =>
        {
            Ramp body = new("a82830", "dc4038", "f47860");
            c.Ball(8, 8, 5.8f, 6, body);
            c.Ellipse(8, 7, 5, 2.6f, "fcf6ec").Rect(7, 4, 2, 5, body.Mid);
            c.Rect(5, 6, 2, 2, "2b1a2c").Rect(10, 6, 2, 2, "2b1a2c").Px(5, 6, "ffffff").Px(10, 6, "ffffff");
            Part(c, l => l.Poly("f4c040", (6, 9), (10, 9), (9, 13), (7, 14), (7, 12)).Line(7, 11, 9, 11, "5c3c24"), 0.6f);
            c.Line(5, 2, 8, 1, "4c9c3e").Line(8, 1, 10, 2, "f0c638");
        });
        Drawn("pet_turtle", c =>
        {
            Ramp skin = new("3c7434", "64a444", "9cd064");
            c.Ball(8, 9, 6, 5, skin);
            Part(c, l => l.Ellipse(8, 3.5f, 4.5f, 2.2f, "8c6434").Line(5, 3, 11, 3, "5c3c24"), 0.6f);
            c.Rect(4, 7, 2, 3, "2b1a2c").Rect(10, 7, 2, 3, "2b1a2c").Px(4, 7, "ffffff").Px(10, 7, "ffffff");
            c.Line(6, 11, 7, 12, "2c5a28").Line(7, 12, 9, 12, "2c5a28").Line(9, 12, 10, 11, "2c5a28").Px(3, 10, "e8a070").Px(12, 10, "e8a070");
        });
        Item("message_bottle",
            "..........ll..",
            ".........lLl..",
            "........XXX...",
            ".......XEEX...",
            "......XEEXx...",
            ".....XEXXXx...",
            "....XEAAAXx...",
            "...XEAArAXx...",
            "..XEAArAXx....",
            "..XXArAXXx....",
            "..XXXXXXx.....",
            "...XXXXx......",
            "....xxx.......",
            "..............");
    }
}

// The stand at the edge of the farm where the neighbors buy.
static partial class Art
{
    private static void Stall()
    {
        Ramp apples = new("8c2430", "d43c3c", "fc8c6c");
        Ramp leaves = new("2c6430", "4c9c3c", "8ccc50");
        Ramp squash = new("c8641c", "fcc41c", "fff078");

        // A striped awning on two posts over a counter laid out with the day's goods.
        Canvas stand = New(16, 32);
        Part(stand, l => l.Rect(1, 15, 2, 16, Wood.Mid).Rect(13, 15, 2, 16, Wood.Dark), 0.65f);
        Part(stand, l =>
        {
            l.Poly("d43c3c", (0, 14), (2, 8), (14, 8), (16, 14));

            for (int x = 3; x < 14; x += 4)
            {
                l.Rect(x, 9, 2, 5, "f4ecd8");
            }

            for (int x = 0; x < 16; x += 4)
            {
                l.Rect(x, 14, 2, 2, "d43c3c").Rect(x + 2, 14, 2, 2, "f4ecd8");
            }
        }, 0.65f);
        Part(stand, l => l.Ball(4, 21, 2, 2, apples).Ball(8, 21, 2.4f, 2.2f, squash).Ball(12, 21, 2, 2, leaves), 0.6f);
        Part(stand, l => l.Box(0, 23, 16, 8, PaleWood).Rect(0, 23, 16, 2, Wood.Light).Rect(5, 26, 1, 4, PaleWood.Dark).Rect(10, 26, 1, 4, PaleWood.Dark), 0.65f);
        Add("farm_stand", stand);

        Drawn("farm_stand", c =>
        {
            Part(c, l => l.Rect(2, 5, 1, 9, Wood.Mid).Rect(13, 5, 1, 9, Wood.Dark), 0.65f);
            Part(c, l => l.Poly("d43c3c", (1, 5), (3, 1), (13, 1), (15, 5)).Rect(4, 2, 2, 3, "f4ecd8").Rect(10, 2, 2, 3, "f4ecd8").Rect(1, 5, 14, 1, "f4ecd8"), 0.65f);
            Part(c, l => l.Ball(5, 8.5f, 1.6f, 1.6f, apples).Ball(8, 8.5f, 1.8f, 1.7f, squash).Ball(11, 8.5f, 1.6f, 1.6f, leaves), 0.6f);
            Part(c, l => l.Box(1, 10, 14, 5, PaleWood).Rect(1, 10, 14, 1, Wood.Light), 0.65f);
        });
    }
}

// Frostpeak: the snowbound tiles, the frozen lake and hot spring, and what lives and lies up there.
static partial class Art
{
    private static Canvas SnowPath()
    {
        Random rng = Seeded("snow_path");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "ccd8e8");
        Mottle(c, rng, "ccd8e8", 0.05f, 3);
        Speckle(c, rng, "c0cede", 34);
        Speckle(c, rng, "d8e2f0", 26);

        // Boot prints trodden into it.
        foreach ((int x, int y) in new[] { (3, 2), (5, 7), (11, 10), (13, 15) })
        {
            c.Wrap(x, y, "a8b8d0");
            c.Wrap(x + 1, y, "a8b8d0");
            c.Wrap(x, y + 1, "a8b8d0");
            c.Wrap(x + 1, y + 1, "e4ecf6");
        }

        return c;
    }

    private static Canvas Ice(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "a8d4ec");
        Mottle(c, rng, "a8d4ec", 0.07f, 4);
        Speckle(c, rng, "a0cce8", 24);
        Speckle(c, rng, "b4dcf0", 18);
        int crack = rng.Next(6);
        for (int i = 0; i < 7; i++)
        {
            c.Wrap(3 + crack + i, 9 + (i / 2), "86b8d8");
            c.Wrap(3 + crack + i, 8 + (i / 2), "d8f0fc");
        }

        c.Wrap(5 + crack, 11, "86b8d8");
        c.Wrap(6 + crack, 12, "86b8d8");
        int shift = rng.Next(5);
        c.Wrap(2 + shift, 4, "e4f6ff");
        c.Wrap(3 + shift, 3, "e4f6ff");
        c.Wrap(4 + shift, 2, "cceaf8");
        c.Wrap(9 + shift, 12, "e4f6ff");
        c.Wrap(10 + shift, 11, "cceaf8");
        c.Wrap(12, 5 + shift, "88bcdc");
        c.Wrap(13, 6 + shift, "88bcdc");
        c.Wrap(13, 7 + shift, "88bcdc");
        return c;
    }

    private static Canvas SpringWater(int frame, bool bubbling = true)
    {
        Random rng = Seeded("spring");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "48acb4");
        Speckle(c, rng, "40a0ac", 28);
        Speckle(c, rng, "6cccc8", 18);

        if (!bubbling)
        {
            return c;
        }

        // Bubbles and wisps of steam that change from one beat to the next.
        foreach ((int x, int y) in frame == 0 ? new[] { (3, 4), (11, 11) } : [(8, 6), (13, 2)])
        {
            c.Wrap(x, y - 1, "e8fffc");
            c.Wrap(x - 1, y, "e8fffc");
            c.Wrap(x + 1, y, "e8fffc");
            c.Wrap(x, y + 1, "9ce4d8");
        }

        foreach ((int x, int y) in new[] { (5, 12), (6, 11), (6, 10), (7, 9) })
        {
            c.Wrap(x + (frame * 6), y - (frame * 3), Rgba.Hex("f4fcff", 150));
        }

        return c;
    }

    // A frozen fall, a wall of ice with hanging spikes.
    private static Canvas Icefall()
    {
        Canvas c = New(48, 32);
        Ramp ice = new("4c7cb4", "84bce4", "d4f0ff");
        Part(c, l => l.Poly(ice.Mid, (2, 31), (4, 12), (10, 5), (16, 9), (23, 2), (30, 7), (36, 3), (43, 11), (46, 31)));
        Part(c, l => l.Poly(ice.Dark, (27, 31), (30, 12), (36, 9), (43, 16), (45, 31)), 0.6f);
        Part(c, l => l.Poly(ice.Mid, (6, 31), (9, 14), (15, 12), (20, 18), (22, 31)), 0.6f);
        foreach ((int x, int top, int length) in new[] { (7, 9, 9), (13, 9, 14), (20, 6, 11), (25, 5, 18), (33, 8, 13), (39, 9, 10) })
        {
            Part(c, l => l.Poly(ice.Light, (x - 2, top), (x + 2, top), (x, top + length)), 0.55f);
        }

        c.Line(11, 18, 10, 27, ice.Light).Line(31, 16, 30, 28, ice.Light).Line(40, 18, 41, 26, ice.Light).Line(18, 22, 19, 28, ice.Light);
        Part(c, l => l.Ellipse(8, 29, 7, 3, "eef5fb").Ellipse(24, 30, 9, 2.5f, "eef5fb").Ellipse(40, 29, 7, 3, "bfd2e6"), 0.5f);
        return c;
    }

    private static void FrostWolf(Canvas c, int f)
    {
        Ramp coat = new("5c6c8c", "a8b8d0", "eef5fb");
        int a = f;
        foreach ((int x, int lean) in new[] { (5, -a), (8, a), (13, -a), (16, a) })
        {
            c.Line(x, 10, x + lean, 14, coat.Dark).Line(x + 1, 10, x + 1 + lean, 14, coat.Mid);
        }

        Part(c, l => l.Poly(coat.Mid, (5, 8), (1, 3 + a), (0, 5 + a), (3, 11)), 0.6f);
        Part(c, l => l.Ball(10, 9, 6.5f, 3.6f, coat));
        Part(c, l => l.Ball(17, 7 + a, 3.6f, 3.4f, coat).Rect(18, 8 + a, 5, 2, coat.Light).Px(22, 8 + a, "2b1a2c"), 0.6f);
        Part(c, l => l.Poly(coat.Mid, (15, 5 + a), (15, 1 + a), (17, 4 + a)).Poly(coat.Mid, (18, 4 + a), (20, 1 + a), (20, 5 + a)), 0.55f);
        c.Px(18, 6 + a, "40d0f0").Px(19, 6 + a, "40d0f0").Px(20, 10 + a, "eef5fb");
        c.Outline();
    }

    private static void Yeti(Canvas c, int f)
    {
        Ramp fur = new("8c9cbc", "dce6f4", "ffffff");
        int a = f;
        Part(c, l => l.Rect(6, 18, 4, 5 - a, fur.Mid).Rect(5, 22 - a, 5, 2, fur.Dark));
        Part(c, l => l.Rect(14, 18, 4, 4 + a, fur.Mid).Rect(14, 21 + a, 5, 2, fur.Dark));
        Part(c, l => l.Ball(12, 14, 7.5f, 7, fur));
        Part(c, l => l.Ball(12, 6 + a, 5.5f, 5, fur));
        Part(c, l => l.Ellipse(12, 7 + a, 3.5f, 3, "8c94c8"), 0.5f);
        c.Rect(10, 6 + a, 1, 2, "1c101c").Rect(14, 6 + a, 1, 2, "1c101c").Rect(11, 9 + a, 3, 1, "3a2434").Px(11, 10 + a, "ffffff").Px(13, 10 + a, "ffffff");
        c.Line(9, 4 + a, 11, 5 + a, "4c5c80").Line(15, 4 + a, 13, 5 + a, "4c5c80");
        Part(c, l => l.Ball(4, 14 + a, 3, 5, fur).Ellipse(4, 19 + a, 2.4f, 2, "8c94c8"), 0.6f);
        Part(c, l => l.Ball(20, 14 - a, 3, 5, fur).Ellipse(20, 19 - a, 2.4f, 2, "8c94c8"), 0.6f);
        c.Line(11, 13, 11, 15, fur.Dark).Line(13, 16, 13, 18, fur.Dark).Px(12, 1 + a, fur.Light);
        c.Outline();
    }

    // A clear block on a stone foot with a light inside.
    private static Canvas IceLantern()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(3, 20, 10, 3, "7c7484").Rect(3, 20, 10, 1, "a8a2ac"), 0.65f);
        Part(c, l => l.Box(3, 8, 10, 12, new Ramp("4c7cb4", "84bce4", "d4f0ff")), 0.65f);
        Part(c, l => l.Poly("eef5fb", (2, 8), (8, 3), (14, 8)), 0.65f);
        c.Ellipse(8, 14, 3, 4, "fce678").Rect(7, 13, 2, 4, "fffbe0").Line(4, 10, 4, 17, "d4f0ff");
        return c;
    }

    // A swan carved from clear ice.
    private static Canvas IceSculpture()
    {
        Canvas c = New(16, 24);
        Ramp ice = new("4c7cb4", "94c8ec", "e4f6ff");
        Part(c, l => l.Rect(2, 19, 12, 4, "7c7484").Rect(2, 19, 12, 1, "a8a2ac"), 0.65f);
        Part(c, l => l.Ball(8, 15, 6, 4, ice).Poly(ice.Mid, (11, 13), (15, 7), (14, 16)), 0.65f);
        Part(c, l => l.Poly(ice.Mid, (3, 15), (2, 8), (3, 4), (6, 3), (7, 5), (5, 6), (5, 9), (7, 13)).Px(8, 6, "f4b830").Px(7, 6, "f4b830"), 0.65f);
        c.Px(5, 4, "1c101c").Line(7, 14, 12, 12, ice.Light).Line(7, 16, 11, 15, ice.Light).Line(3, 7, 3, 11, ice.Light);
        return c;
    }

    private static void FrostGoods()
    {
        Item("frost_ore", With(('1', "e4faff"), ('2', "7cd4f4"), ('3', "3c8cc8"), ('4', "55495c"), ('5', "7c7280")),
            "..............",
            "......1.......",
            ".....123......",
            ".....1223..1..",
            "..1..1223.123.",
            ".123.12231223.",
            ".1223122312233",
            ".1223122312233",
            "..12231222233.",
            "..55555555554.",
            ".5555545555544",
            ".4444444444444",
            "..444444444...",
            "..............");
        Item("frostberry", With(('1', "e8f6ff"), ('2', "6c9ce8"), ('3', "34549c")),
            "..............",
            "......g.......",
            "....GGg.gGG...",
            "...GGGggGGG...",
            ".....g.g......",
            "...112..112...",
            "..12223.12223.",
            "..22223.22223.",
            "...2233..2233.",
            "......112.....",
            ".....12223....",
            ".....22223....",
            "......2233....",
            "..............");
        Item("pine_nut",
            "..............",
            "..............",
            "......lL......",
            ".....lLLl.....",
            "....llllll....",
            "...lLvLLvLl...",
            "...vllllllv...",
            "..lLvLLvLLvl..",
            "..vllllllllv..",
            "...vvvvvvvv.AA",
            ".AAvvvvvv..AAz",
            "AAAz...AAAz...",
            ".zz...AAAz....",
            ".......zz.....");
        Item("ice_bloom", With(('1', "ffffff"), ('2', "b8e8fc"), ('3', "5cacdc")),
            "..............",
            "......1.......",
            ".....121......",
            "..1..121..1...",
            "..121.2.121...",
            "...12131321...",
            "....31y13.....",
            "..1223yyy3221.",
            "....31y13.....",
            "...12131321...",
            "..121.f.121...",
            "..1...f...1...",
            "....GGfgG.....",
            "......f.......");
        Item("wolf_pelt", With(('1', "eef5fb"), ('2', "a8b8d0"), ('3', "5c6c8c")),
            "..............",
            ".33........33.",
            ".3223....3223.",
            "..322333322...",
            "...22222222...",
            "...22211222...",
            "...22111122...",
            "...22111122...",
            "..3221111223..",
            ".322221122223.",
            ".33..2222..33.",
            "......22......",
            "......33......",
            "..............");
        Item("yeti_fur", With(('1', "ffffff"), ('2', "dce6f4"), ('3', "8c9cbc")),
            "..............",
            "....1..1......",
            "...121121.1...",
            "..12222222121.",
            ".122122212221.",
            ".222222222222.",
            "12221222122221",
            ".222222222222.",
            ".322212221223.",
            "..3222222223..",
            "..232232232...",
            "...3..3..3....",
            "..............",
            "..............");
        Item("smelt", With(('1', "ffffff"), ('2', "b8d8e8"), ('3', "5c8cac"), ('4', "8cb0c8")),
            "..............",
            "..............",
            "..............",
            "..............",
            "4....3333.....",
            "44.33333333...",
            ".4422222222k3.",
            "442111111112..",
            "4....1111.....",
            ".......4......",
            "..............",
            "..............",
            "..............",
            "..............");
        Item("burbot", With(('1', "e8d8a8"), ('2', "9c8448"), ('3', "5c4c28"), ('4', "c4ac64"), ('5', "44341c")),
            "..............",
            "..............",
            "..............",
            "....333333....",
            "44..32323233..",
            "442252252222k.",
            ".4222222522222",
            "44221111111222",
            "44..4444444.5.",
            "............5.",
            "..............",
            "..............",
            "..............",
            "..............");
        Item("lake_trout", With(('1', "e4ecf4"), ('2', "64808c"), ('3', "34485c"), ('4', "e8a05c"), ('5', "d8ecd8")),
            "..............",
            "..............",
            ".......44.....",
            "......3333....",
            "4...33533533..",
            "44.33252525233",
            "4422522252252k",
            ".4422222222222",
            "442111111112..",
            "44..1111111...",
            "4....44..4....",
            "..............",
            "..............",
            "..............");
        foreach (string fish in new[] { "smelt", "burbot", "lake_trout" })
        {
            SmokedFish(fish);
        }

        Roe("smelt", "f8c850", "5c8cac");
        Roe("burbot", "e8b860", "5c4c28");
        Roe("lake_trout", "f4804c", "34485c");
    }

    private static void FrostDishes()
    {
        Item("frostberry_pie", With(('1', "6c9ce8"), ('2', "34549c")),
            "..............",
            "..............",
            "..............",
            "....AAAAAA....",
            "..AA1A21A1AA..",
            ".A1AAAAAAAA1A.",
            ".A2A11A2A11AA.",
            ".aAAAAAAAAAAa.",
            ".aaaaaaaaaaaa.",
            "..zaaaaaaaaz..",
            "...zzzzzzzz...",
            "..cccccccccc..",
            "..............",
            "..............");
        Item("smelt_fry", With(('1', "f4c058"), ('2', "c4842c"), ('3', "8c541c")),
            "..............",
            "..............",
            "...3.....3....",
            "...32...322...",
            "....222..2221.",
            "..3..22113.2..",
            "..322.2221....",
            "...22211221...",
            "....1.2.2211..",
            ".EEEEEEEEEEEE.",
            ".cEEEEEEEEEEc.",
            "..ccccccccccc.",
            "..............",
            "..............");
        Item("burbot_chowder", With(('1', "f8f0d8"), ('2', "e4d4a8")),
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...dddddddd...",
            ".dd11AA11g1dd.",
            ".b11g11AA111d.",
            ".bBd222222dbb.",
            ".bBBbbbbbbbbd.",
            "..bBbbbbbbbd..",
            "..bbbbbbbbdd..",
            "...bbbbbbdd...",
            "....dddddd....",
            "..............");
        Item("winter_tonic", With(('1', "e8fcff"), ('2', "7cd4f4"), ('3', "3c8cc8")),
            "..............",
            "......ll......",
            "......lL......",
            ".....cEEc.....",
            "......EE......",
            "......EE......",
            ".....E22E.....",
            "....E1222E....",
            "...E1222223...",
            "...E1221223...",
            "...E2222223...",
            "....E22233....",
            ".....cccc.....",
            "..............");
        Pair("fur_boots", With(('1', "bc8c5c"), ('2', "8c5c34"), ('3', "5c3c24"), ('4', "ffffff"), ('5', "3a2434"), ('6', "dce6f4")),
        [
            "6446446.",
            "4444444.",
            "6666666.",
            "12223...",
            "12423...",
            "1222233.",
            "12222223",
            "12222223",
            "55555555",
        ]);
    }

    private static void Frostpeak()
    {
        Add("snow_path", SnowPath());
        Add("ice0", Ice("ice0"));
        Add("ice1", Ice("ice1"));
        Add("spring0", SpringWater(0));
        Add("spring1", SpringWater(1));
        Add("spring_calm", SpringWater(0, false));
        Add("ore_frost", Ore("ore_frost", new Ramp("3c8cc8", "7cd4f4", "e4faff")));
        Add("obstacle_icefall", Icefall());
        Add("enemy_frost_wolf", Frames(24, 16, FrostWolf));
        Add("enemy_yeti", Frames(24, 24, Yeti));
        FrostGoods();
        FrostDishes();

        Add("ice_lantern", IceLantern());
        Drawn("ice_lantern", c =>
        {
            Part(c, l => l.Box(3, 5, 10, 9, new Ramp("4c7cb4", "84bce4", "d4f0ff")).Poly("eef5fb", (2, 5), (8, 0), (14, 5)).Rect(3, 13, 10, 2, "7c7484"), 0.65f);
            c.Ellipse(8, 9, 3, 3.5f, "fce678").Rect(7, 8, 2, 3, "fffbe0");
        });

        Add("ice_sculpture", IceSculpture());
        Drawn("ice_sculpture", c =>
        {
            Ramp ice = new("4c7cb4", "94c8ec", "e4f6ff");
            Part(c, l => l.Rect(2, 13, 12, 2, "7c7484"), 0.65f);
            Part(c, l => l.Ball(8, 10, 6, 3.5f, ice).Poly(ice.Mid, (11, 9), (15, 3), (14, 11)).Poly(ice.Mid, (3, 10), (2, 5), (3, 2), (6, 1), (7, 3), (5, 4), (5, 7), (6, 9)), 0.65f);
            c.Px(5, 2, "1c101c").Px(7, 3, "f4b830").Line(7, 10, 11, 9, ice.Light);
        });
    }
}

// Farming variety: more crops, the mill and what is baked from it, and the flowers that only cross-breeding brings.
static partial class Art
{
    // A bloom seen from above or in profile, a few pixels across.
    private static void PoppyHead(Canvas c, int x, int y, Ramp petal, Rgba heart) => Part(c, l => l.Rect(x - 2, y - 1, 5, 3, petal.Mid).Rect(x - 1, y - 2, 3, 1, petal.Light).Rect(x - 1, y + 2, 3, 1, petal.Dark).Px(x - 2, y - 1, petal.Light).Px(x + 2, y + 1, petal.Dark).Px(x, y, heart).Px(x - 1, y, heart.Mix(petal.Mid, 0.4f)).Px(x + 1, y, heart.Mix(petal.Mid, 0.4f)), 0.55f);

    private static void AsterHead(Canvas c, int x, int y, Ramp petal, Rgba heart) => Part(c, l => l.Line(x - 2, y - 2, x + 2, y + 2, petal.Mid).Line(x + 2, y - 2, x - 2, y + 2, petal.Mid).Line(x - 2, y, x + 2, y, petal.Light).Line(x, y - 2, x, y + 2, petal.Light).Rect(x - 1, y - 1, 3, 3, petal.Mid).Px(x, y, heart).Px(x - 1, y - 1, petal.Light).Px(x + 1, y + 1, petal.Dark), 0.5f);

    private static void PansyHead(Canvas c, int x, int y, Ramp upper, Ramp lower) => Part(c, l => l.Rect(x - 2, y - 2, 2, 3, upper.Mid).Rect(x + 1, y - 2, 2, 3, upper.Mid).Px(x - 2, y - 2, upper.Light).Px(x + 1, y - 2, upper.Light).Rect(x - 2, y, 5, 2, lower.Mid).Rect(x - 1, y + 2, 3, 1, lower.Dark).Px(x - 2, y, lower.Light).Px(x, y, "fdea80").Px(x - 1, y + 1, "3a2434").Px(x + 1, y + 1, "3a2434"), 0.55f);

    private static void SunHead(Canvas c, float x, float y, float r, Ramp petal, Rgba heart)
    {
        int cx = (int)x;
        int cy = (int)y;
        int reach = (int)r;
        Part(c, l => l.Ball(x, y, r, r, petal).Px(cx, cy - reach - 1, petal.Light).Px(cx, cy + reach + 1, petal.Dark).Px(cx - reach - 1, cy, petal.Light).Px(cx + reach + 1, cy, petal.Dark), 0.55f);
        c.Ellipse(x, y, r * 0.5f, r * 0.5f, heart).Px(cx - 1, cy - 1, heart.Mix("ffffff", 0.45f));
    }

    private static Canvas FieldCrop(string id, int stage)
    {
        if (stage == 0)
        {
            return Crop(id, 0);
        }

        Canvas c = New(16, 16);
        bool ripe = stage == 3;
        Ramp green = new("2e6c34", "4a9c38", "86cc4c");
        Ramp blue = new("2c5c5c", "48888c", "84c0b4");
        switch (id)
        {
            case "oats":
            case "rye":
                Ramp stalk = ripe ? (id == "oats" ? new Ramp("b8984c", "e4cc7c", "fff0b4") : new Ramp("7c6c4c", "b8a474", "e4d8a8")) : id == "oats" ? green : blue;
                (int X, int Top)[] stalks = stage == 1 ? [(5, 10), (8, 9), (11, 10)] : [(3, 6), (6, 3), (10, 3), (13, 6)];
                foreach ((int x, int top) in stalks)
                {
                    int foot = 8 + ((x - 8) / 2);
                    c.Line(foot, 14, x, top, stalk.Mid).Px(x, top, stalk.Light);
                    if (stage == 1)
                    {
                        continue;
                    }

                    if (id == "oats")
                    {
                        // Loose heads that hang their grains on little stems.
                        foreach ((int dx, int dy) in new[] { (-2, 2), (2, 1), (-1, 4), (1, 5) })
                        {
                            c.Px(x + (dx / 2), top + dy - 1, stalk.Dark).Rect(x + dx, top + dy, 1, 2, stalk.Light);
                        }
                    }
                    else
                    {
                        // Long bearded ears.
                        c.Rect(x - 1, top, 2, 6, stalk.Mid).Px(x - 1, top + 1, stalk.Light).Px(x, top + 2, stalk.Dark).Px(x - 1, top + 3, stalk.Light).Px(x, top + 4, stalk.Dark);
                        c.Line(x - 1, top + 1, x - 3, top - 2, stalk.Light).Line(x, top + 1, x + 2, top - 2, stalk.Mid);
                    }
                }

                Leaf(c, 8, 14, 3, 11, id == "oats" ? green : blue);
                Leaf(c, 8, 14, 13, 11, id == "oats" ? green : blue);
                break;
            case "cucumber":
                c.Rect(3, 2, 1, 13, Wood.Mid).Rect(12, 2, 1, 13, Wood.Mid).Rect(3, 4, 10, 1, Wood.Light);
                if (stage == 1)
                {
                    Leaf(c, 7, 13, 3, 10, green);
                    Leaf(c, 9, 13, 13, 10, green);
                    c.Line(8, 9, 8, 14, green.Dark).Px(8, 8, green.Light);
                    break;
                }

                c.Line(8, 14, 6, 9, green.Dark).Line(6, 9, 10, 5, green.Dark);
                c.Ball(5, 6, 3, 2.6f, green).Ball(11, 5, 3, 2.6f, green).Ball(8, 10, 3.5f, 3, green).Ball(4.5f, 12, 2.5f, 2.2f, green).Ball(11.5f, 12, 2.5f, 2.2f, green);
                foreach ((int x, int y) in new[] { (4, 8), (10, 8), (7, 5) })
                {
                    if (ripe)
                    {
                        Part(c, l => l.Rect(x, y, 3, 6, "4c8c2c").Rect(x, y, 1, 6, "94c85c").Rect(x + 2, y + 1, 1, 5, "2c5c24").Px(x + 1, y + 2, "cce490").Px(x + 1, y + 4, "cce490"), 0.65f);
                    }
                    else
                    {
                        c.Px(x + 1, y, "f8d830").Px(x, y + 1, "f8d830").Px(x + 2, y + 1, "d8a820").Px(x + 1, y + 1, "fdea80");
                    }
                }

                break;
            case "yam":
                Ramp vine = new("24583c", "388454", "70b870");
                if (stage == 1)
                {
                    c.Line(8, 10, 8, 14, "8c3c4c").Ball(6, 10, 2.5f, 2, vine).Ball(11, 9, 2.5f, 2, vine);
                    break;
                }

                c.Line(8, 6, 8, 14, "8c3c4c");
                c.Ball(5, 8, 3.2f, 2.8f, vine).Ball(11, 8, 3.2f, 2.8f, vine).Ball(8, 4.5f, 3, 2.8f, vine).Ball(8, 10, 3, 2.4f, vine);
                c.Px(5, 8, "8c3c4c").Px(11, 8, "8c3c4c").Px(8, 4, "8c3c4c");
                if (ripe)
                {
                    Ramp skin = new("782c34", "b8503c", "e48c5c");
                    Part(c, l => l.Ball(4.5f, 13, 3.5f, 2.4f, skin), 0.65f);
                    Part(c, l => l.Ball(11, 13.2f, 3.8f, 2.2f, skin), 0.65f);
                    c.Px(3, 12, skin.Light).Px(10, 12, skin.Light);
                }

                break;
            case "pansy":
                Leaf(c, 7, 14, 2, 11, green);
                Leaf(c, 9, 14, 14, 11, green);
                c.Ball(8, 12, 4.5f, 2.5f, green);
                if (stage == 1)
                {
                    c.Px(8, 9, green.Light).Px(7, 10, green.Light);
                    break;
                }

                foreach ((int x, int y) in new[] { (4, 8), (11, 7), (8, 11) })
                {
                    c.Line(8, 14, x, y + 1, green.Mid);
                    if (ripe)
                    {
                        PansyHead(c, x, y, new("4c2c8c", "7c4cc4", "b48cec"), new("b88420", "f4c830", "fdea80"));
                    }
                    else
                    {
                        c.Rect(x - 1, y, 2, 2, "7c4cc4").Px(x - 1, y, "b48cec");
                    }
                }

                break;
            default:
                // Flowers on upright stems: poppies and asters, and what they and others cross into.
                (int X, int Y)[] heads = stage == 1 ? [(6, 10), (10, 9)] : [(4, 7), (8, 3), (12, 6)];
                Ramp stem = id == "dusk_sunflower" ? new("24543c", "387c4c", "6cac60") : green;
                Leaf(c, 8, 14, 3, 11, stem);
                Leaf(c, 8, 14, 13, 11, stem);
                Leaf(c, 8, 12, 5, 9, stem);
                foreach ((int x, int y) in heads)
                {
                    c.Line(8 + ((x - 8) / 3), 14, x, y, stem.Mid);
                    if (stage == 1)
                    {
                        c.Px(x, y - 1, stem.Light);
                        continue;
                    }

                    if (stage == 2)
                    {
                        Rgba bud = id switch { "poppy" or "star_poppy" => "d8543c", "aster" or "moon_aster" => "8c6cc8", "flame_tulip" => "e87430", _ => "6c8c30" };
                        c.Rect(x - 1, y - 1, 2, 3, bud).Px(x - 1, y - 1, bud.Mix("ffffff", 0.35f)).Px(x - 1, y + 2, stem.Light).Px(x, y + 2, stem.Dark);
                        continue;
                    }

                    switch (id)
                    {
                        case "poppy":
                            PoppyHead(c, x, y, new("982430", "e43c30", "ff8460"), "2c1c2c");
                            break;
                        case "aster":
                            AsterHead(c, x, y, new("5c3c9c", "9464d4", "c8a4f4"), "f8d030");
                            break;
                        case "flame_tulip":
                            Part(c, l => l.Rect(x - 2, y - 1, 5, 3, "e42c2c").Rect(x - 1, y + 2, 3, 1, "b01c34").Px(x - 2, y - 2, "ffd830").Px(x, y - 3, "ffd830").Px(x + 2, y - 2, "ffd830").Px(x, y - 2, "fc8c24").Line(x - 1, y - 1, x - 1, y, "ffd830").Line(x + 1, y, x + 1, y + 1, "fc8c24"), 0.55f);
                            break;
                        case "star_poppy":
                            PoppyHead(c, x, y, new("c83c74", "fc7ca0", "ffd0d8"), "fff4a8");
                            c.Px(x, y - 3, "ffffff").Px(x - 3, y, "ffffff").Px(x + 3, y, "ffffff");
                            break;
                        case "moon_aster":
                            AsterHead(c, x, y, new("6c8cc4", "b4d4f4", "f4fcff"), "7c9cdc");
                            c.Px(x - 3, y - 3, "e8f8ff").Px(x + 3, y + 2, "e8f8ff");
                            break;
                    }
                }

                if (id == "dusk_sunflower" && stage > 1)
                {
                    c.Rect(8, 5, 1, 9, stem.Mid);
                    if (ripe)
                    {
                        SunHead(c, 8, 6, 4.5f, new("4c1c6c", "8c3c9c", "e884a8"), "3c2430");
                    }
                    else
                    {
                        c.Ball(8, 5, 3, 3, stem).Px(8, 3, "8c3c9c").Px(7, 4, "e884a8");
                    }
                }

                break;
        }

        return c.Outline(0.6f);
    }

    // A tied cloth sack with a heap of what was ground showing, and the grain it came from on its label.
    private static void Meal(string name, string color, string mark) => Drawn(name, c =>
    {
        Ramp cloth = new("a8845c", "d8b884", "f4dcac");
        Ramp meal = Ramp.Of(Rgba.Hex(color));
        Part(c, l => l.Ball(8, 10, 6, 5.3f, cloth), 0.65f);
        Part(c, l => l.Rect(3, 4, 10, 3, cloth.Mid).Rect(3, 4, 10, 1, cloth.Light), 0.55f);
        Part(c, l => l.Ball(8, 3.5f, 4, 2.2f, meal), 0.5f);
        c.Rect(5, 8, 6, 5, "fff4d8").Line(8, 9, 8, 12, mark).Px(7, 9, mark).Px(9, 9, mark).Px(6, 10, mark).Px(10, 10, mark).Px(7, 11, mark).Px(9, 11, mark);
    });

    // A rounded loaf seen from the side, with cuts across the top.
    private static void Loaf(Canvas c, Ramp crust, Rgba cut)
    {
        Part(c, l => l.Ball(8, 9, 6.5f, 4.5f, crust).Rect(2, 9, 12, 4, crust.Mid).Rect(2, 12, 12, 1, crust.Dark).Rect(2, 9, 1, 3, crust.Light), 0.65f);
        foreach (int x in new[] { 5, 8, 11 })
        {
            c.Line(x - 1, 8, x + 1, 6, cut);
        }
    }

    private static void FieldProduce()
    {
        Drawn("oats", c =>
        {
            Ramp straw = new("b8984c", "e4cc7c", "fff0b4");
            c.Line(7, 14, 4, 4, straw.Dark).Line(8, 14, 8, 2, straw.Mid).Line(9, 14, 12, 5, straw.Mid);
            foreach ((int x, int y) in new[] { (2, 5), (5, 3), (3, 8), (7, 2), (10, 4), (6, 6), (10, 8), (13, 6), (12, 3) })
            {
                c.Rect(x, y, 2, 3, straw.Mid).Px(x, y, straw.Light).Px(x + 1, y + 2, straw.Dark);
            }

            c.Rect(6, 11, 4, 2, "c8483c");
        });
        Drawn("rye", c =>
        {
            Ramp straw = new("7c6c4c", "b8a474", "e4d8a8");
            foreach ((int x, int lean) in new[] { (4, -1), (8, 0), (12, 1) })
            {
                c.Line(8 + ((x - 8) / 4), 14, x, 8, straw.Mid);
                c.Rect(x - 1, 3, 2, 6, straw.Mid).Px(x - 1, 4, straw.Light).Px(x, 5, straw.Dark).Px(x - 1, 6, straw.Light).Px(x, 7, straw.Dark);
                c.Line(x - 1, 3, x - 2 + lean, 1, straw.Light).Line(x, 3, x + 1 + lean, 1, straw.Light);
            }

            c.Rect(6, 11, 4, 2, "4c74b4");
        });
        Drawn("cucumber", c =>
        {
            Ramp skin = new("2c6024", "4c8c2c", "94c85c");
            Part(c, l => l.Ball(5.5f, 10.5f, 3, 3, skin).Ball(10.5f, 5.5f, 3, 3, skin).Poly(skin.Mid, (3, 9), (9, 3), (13, 7), (7, 13)).Line(4, 9, 9, 4, skin.Light).Line(8, 12, 12, 8, skin.Dark), 0.7f);
            c.Px(6, 9, "cce490").Px(8, 7, "cce490").Px(10, 5, "cce490").Px(8, 10, "cce490").Rect(12, 3, 2, 2, "8c6c30").Px(3, 12, "f8d830");
        });
        Drawn("yam", c =>
        {
            Ramp skin = new("782c34", "b8503c", "e48c5c");
            Part(c, l => l.Ball(6, 10, 4.5f, 3.8f, skin).Ball(10, 7, 4, 3.5f, skin), 0.7f);
            c.Line(12, 5, 14, 2, "a86c48").Line(3, 12, 1, 14, "a86c48").Px(6, 11, skin.Dark).Px(10, 8, skin.Dark).Px(8, 7, skin.Light).Px(5, 8, skin.Light);
        });
        Drawn("poppy", c =>
        {
            c.Line(8, 8, 7, 14, "3c8838").Line(7, 12, 4, 10, "4a9c38").Px(10, 12, "86cc4c").Px(9, 13, "4a9c38");
            Ramp petal = new("982430", "e43c30", "ff8460");
            Part(c, l => l.Ball(5, 5, 3.2f, 3, petal).Ball(11, 5, 3.2f, 3, petal).Ball(8, 7, 4.2f, 3, petal).Ball(8, 3.5f, 3, 2.5f, petal), 0.55f);
            c.Rect(7, 4, 3, 3, "2c1c2c").Px(8, 5, "6c8c4c").Px(6, 6, "2c1c2c").Px(10, 4, "2c1c2c");
        });
        Drawn("aster", c =>
        {
            c.Line(8, 8, 8, 14, "3c8838").Line(8, 12, 5, 10, "4a9c38").Line(8, 13, 11, 11, "4a9c38");
            Ramp petal = new("5c3c9c", "9464d4", "c8a4f4");
            foreach ((int x, int y) in new[] { (8, 1), (4, 3), (12, 3), (2, 6), (14, 6), (4, 9), (12, 9), (8, 11) })
            {
                c.Line(8, 6, x, y, petal.Mid).Px(x, y, petal.Light);
            }

            Part(c, l => l.Ball(8, 6, 4, 4, petal), 0.4f);
            c.Ellipse(8, 6, 2, 2, "f8d030").Px(7, 5, "fff4a8").Px(9, 7, "bc8a28");
        });
        Drawn("pansy", c =>
        {
            c.Line(8, 11, 8, 14, "3c8838").Line(8, 14, 5, 12, "4a9c38").Line(8, 14, 11, 12, "4a9c38");
            Ramp upper = new("4c2c8c", "7c4cc4", "b48cec");
            Ramp lower = new("b88420", "f4c830", "fdea80");
            Part(c, l => l.Ball(5, 5, 3.5f, 3.5f, upper).Ball(11, 5, 3.5f, 3.5f, upper), 0.55f);
            Part(c, l => l.Ball(4.5f, 9, 3, 2.8f, lower).Ball(11.5f, 9, 3, 2.8f, lower).Ball(8, 10, 3.5f, 3, lower), 0.5f);
            c.Rect(7, 7, 2, 2, "3a2434").Line(8, 9, 8, 11, "3a2434").Px(6, 8, "3a2434").Px(10, 8, "3a2434").Px(8, 7, "fdea80");
        });
        Drawn("flame_tulip", c =>
        {
            c.Line(8, 9, 8, 14, "3c8838").Line(8, 14, 4, 9, "489860").Line(8, 14, 12, 10, "489860");
            Part(c, l => l.Poly("e42c2c", (4, 3), (6, 5), (8, 1), (10, 5), (12, 3), (12, 8), (10, 10), (6, 10), (4, 8)), 0.65f);
            c.Line(5, 4, 5, 8, "ffd830").Line(8, 3, 8, 6, "ffd830").Line(11, 5, 11, 8, "fc8c24").Px(7, 7, "fc8c24").Px(9, 8, "fc8c24").Px(8, 9, "b01c34");
        });
        Drawn("dusk_sunflower", c =>
        {
            c.Line(8, 10, 8, 14, "387c4c").Line(8, 13, 4, 11, "387c4c").Line(8, 13, 12, 11, "6cac60");
            SunHead(c, 8, 6.5f, 5, new("4c1c6c", "8c3c9c", "e884a8"), "3c2430");
            c.Px(7, 6, "fcc450").Px(9, 8, "fcc450").Px(9, 5, "fcc450");
        });
        Drawn("star_poppy", c =>
        {
            c.Line(8, 9, 7, 14, "3c8838").Line(7, 12, 4, 10, "4a9c38");
            Part(c, l => l.Poly("fc7ca0", (8, 0), (10, 4), (15, 5), (11, 8), (12, 12), (8, 10), (4, 12), (5, 8), (1, 5), (6, 4)), 0.6f);
            c.Line(8, 2, 8, 5, "ffd0d8").Line(3, 5, 6, 6, "ffd0d8").Line(13, 5, 10, 6, "c83c74").Line(5, 10, 7, 8, "c83c74");
            c.Ellipse(8, 6.5f, 2, 2, "fff4a8").Px(8, 6, "d8883c");
        });
        Drawn("moon_aster", c =>
        {
            c.Line(8, 8, 8, 14, "387c4c").Line(8, 12, 5, 10, "6cac60").Line(8, 13, 11, 11, "6cac60");
            Ramp petal = new("6c8cc4", "b4d4f4", "f4fcff");
            foreach ((int x, int y) in new[] { (8, 1), (4, 3), (12, 3), (2, 6), (14, 6), (4, 9), (12, 9), (8, 11) })
            {
                c.Line(8, 6, x, y, petal.Mid).Px(x, y, petal.Light);
            }

            Part(c, l => l.Ball(8, 6, 3.8f, 3.8f, petal), 0.45f);
            c.Ellipse(8, 6, 2, 2, "5c74c4").Px(7, 5, "e8f8ff").Px(2, 2, "e8f8ff").Px(14, 11, "e8f8ff");
        });
    }

    private static void BakedGoods()
    {
        Meal("flour", "f8f4e8", "c89c34");
        Meal("cornmeal", "f8cc40", "d88c1c");
        Meal("rice_flour", "ffffff", "4c9c3e");
        Meal("rolled_oats", "e4cc90", "c8483c");
        Meal("rye_flour", "b49c7c", "4c74b4");

        Drawn("oat_cookies", c =>
        {
            Ramp dough = new("9c6430", "d09850", "f0c880");
            foreach ((float x, float y) in new[] { (5.5f, 6f), (10.5f, 7f), (7.5f, 11f) })
            {
                Part(c, l => l.Ball(x, y, 3.8f, 3.2f, dough), 0.65f);
            }

            c.Px(4, 5, "f8e0a8").Px(6, 7, "6c3c24").Px(10, 6, "f8e0a8").Px(12, 8, "6c3c24").Px(7, 10, "f8e0a8").Px(9, 12, "6c3c24").Px(5, 11, "f8e0a8");
        });
        Drawn("cornbread", c =>
        {
            Part(c, l => l.Rect(2, 11, 12, 3, "48465c").Rect(1, 10, 14, 2, "6c6c80"), 0.6f);
            Part(c, l => l.Rect(3, 4, 10, 7, "f0bc38").Rect(3, 4, 10, 2, "c8842c").Rect(3, 6, 1, 5, "fce478"), 0.65f);
            c.Line(8, 5, 8, 10, "b87420").Line(4, 8, 12, 8, "b87420").Px(5, 7, "fce478").Px(10, 7, "fce478").Px(6, 9, "fce478").Px(11, 10, "fce478");
        });
        Drawn("rye_bread", c =>
        {
            Loaf(c, new("4c2c24", "7c4c30", "b07c4c"), "d8ac74");
            c.Px(4, 10, "e4c890").Px(9, 11, "e4c890").Px(12, 9, "e4c890").Px(7, 9, "e4c890");
        });
        Drawn("poppy_cake", c =>
        {
            Part(c, l => l.Poly("f4d890", (2, 6), (11, 3), (14, 6), (14, 12), (2, 12)).Rect(2, 12, 13, 1, "b87c34").Poly("c8843c", (2, 6), (11, 3), (14, 6), (5, 8)), 0.65f);
            c.Line(3, 6, 10, 4, "e8ac5c");
            foreach ((int x, int y) in new[] { (4, 9), (6, 11), (8, 8), (9, 10), (11, 9), (12, 11), (5, 7), (10, 5), (7, 10) })
            {
                c.Px(x, y, "3c2c44");
            }
        });
        Drawn("rice_cakes", c =>
        {
            Part(c, l => l.Ellipse(8, 12, 7, 2.5f, "5c9cb0"), 0.6f);
            Ramp rice = new("c8bca8", "f4ecdc", "ffffff");
            foreach ((float x, float y) in new[] { (5f, 9f), (11f, 9f), (8f, 6f) })
            {
                Part(c, l => l.Ball(x, y, 3.2f, 2.8f, rice), 0.6f);
            }

            c.Rect(6, 4, 4, 2, "f4a824").Px(6, 6, "f4a824").Px(9, 6, "d8841c").Px(7, 4, "fce478");
        });
        Drawn("yam_pie", c =>
        {
            Part(c, l => l.Poly("c8843c", (1, 8), (15, 8), (12, 13), (4, 13)).Rect(1, 8, 14, 1, "e8ac5c"), 0.65f);
            Part(c, l => l.Ellipse(8, 7.5f, 6.5f, 2.8f, "d86438").Ellipse(7, 7, 4, 1.4f, "f08c4c"), 0.6f);
            foreach (int x in new[] { 2, 5, 8, 11, 13 })
            {
                c.Px(x, 9, "f4cc84");
            }

            c.Px(6, 7, "fff4d8").Px(7, 6, "fff4d8").Px(10, 7, "a8442c");
        });
        Drawn("cucumber_sandwich", c =>
        {
            Part(c, l => l.Poly("f8ecc8", (2, 5), (8, 2), (14, 5), (8, 8)).Line(2, 5, 8, 8, "c89458").Line(8, 8, 14, 5, "c89458"), 0.6f);
            Part(c, l => l.Poly("5c9c34", (2, 7), (8, 10), (14, 7), (14, 8), (8, 11), (2, 8)), 0.5f);
            Part(c, l => l.Poly("f4e0b0", (2, 9), (8, 12), (14, 9), (14, 11), (8, 14), (2, 11)).Line(2, 11, 8, 14, "c89458").Line(8, 14, 14, 11, "c89458"), 0.6f);
            c.Px(4, 8, "cce490").Px(11, 9, "cce490");
        });
    }

    // A pair of millstones in a frame, fed from a hopper and turned by a crank.
    private static Canvas Mill()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(2, 25, 3, 7, Wood.Dark).Rect(11, 25, 3, 7, Wood.Dark).Rect(1, 24, 14, 3, Wood.Mid).Rect(1, 24, 14, 1, Wood.Light));
        Part(c, l => l.Rect(2, 20, 12, 4, Stone.Mid).Rect(2, 20, 12, 1, Stone.Light).Rect(2, 23, 12, 1, Stone.Dark));
        Part(c, l => l.Rect(3, 16, 10, 4, Stone.Mid).Rect(3, 16, 10, 1, Stone.Light).Rect(3, 19, 10, 1, Stone.Dark));
        Part(c, l => l.Poly(PaleWood.Mid, (3, 7), (13, 7), (10, 15), (6, 15)).Rect(3, 7, 10, 1, PaleWood.Light).Line(11, 9, 9, 14, PaleWood.Dark));
        Part(c, l => l.Ellipse(8, 7, 4, 1.5f, "e8b434").Rect(6, 6, 4, 1, "fce478"));
        c.Rect(13, 14, 1, 6, Iron.Mid).Rect(13, 13, 3, 2, Wood.Light).Rect(3, 22, 2, 1, "f8f4e8").Rect(12, 22, 1, 1, "f8f4e8");
        Part(c, l => l.Ball(8, 29, 3.5f, 2.8f, new Ramp("a8845c", "d8b884", "f4dcac")).Rect(6, 26, 4, 1, "f8f4e8"), 0.6f);
        return c;
    }

    private static void Fields()
    {
        foreach (string id in new[] { "oats", "cucumber", "yam", "rye", "poppy", "aster", "pansy", "flame_tulip", "dusk_sunflower", "star_poppy", "moon_aster" })
        {
            for (int stage = 0; stage < 4; stage++)
            {
                Add($"crop_{id}_{stage}", TallCrop(id, stage) ?? FieldCrop(id, stage));
            }
        }

        SeedPacket("oats", ["..z...", ".zAzz.", "zAzzA.", ".zzAz.", "..z...", "..z..."]);
        SeedPacket("cucumber", ["....gf", "...GGf", "..GGf.", ".GGf..", "GGf...", ".f...."]);
        SeedPacket("yam", ["...g..", "..oOo.", ".oOOop", "oOOopp", ".oopp.", "..p..."]);
        SeedPacket("rye", [".z..z.", "zazzaz", ".azza.", "..zz..", ".azza.", "..zz.."]);
        SeedPacket("poppy", [".rRRr.", "rRttRr", "rrttrr", ".rrrr.", "..g...", "..g..."]);
        SeedPacket("aster", ["h.hh.h", ".hHHh.", "hHyyHh", ".hHHh.", "h.hh.h", "..g..."]);
        SeedPacket("pansy", [".hh.hh", "hHhhHh", ".hkkh.", "yykkyy", "yYyyYy", ".yyyy."]);

        FieldProduce();
        BakedGoods();
        Add("mill", Mill());

        // The icon is a squatter mill, so that the grain, the hopper and both stones fit.
        Drawn("mill", c =>
        {
            Part(c, l => l.Rect(2, 13, 2, 3, Wood.Dark).Rect(12, 13, 2, 3, Wood.Dark).Rect(1, 12, 14, 2, Wood.Mid).Rect(1, 12, 14, 1, Wood.Light));
            Part(c, l => l.Rect(2, 9, 12, 3, Stone.Mid).Rect(2, 9, 12, 1, Stone.Light));
            Part(c, l => l.Rect(3, 7, 10, 2, Stone.Mid).Rect(3, 7, 10, 1, Stone.Light));
            Part(c, l => l.Poly(PaleWood.Mid, (4, 3), (12, 3), (10, 6), (6, 6)).Rect(4, 3, 8, 1, PaleWood.Light));
            c.Rect(5, 1, 6, 2, "e8b434").Rect(6, 1, 3, 1, "fce478").Rect(13, 5, 1, 3, Iron.Mid).Rect(13, 4, 2, 2, Wood.Light);
        });
    }
}

// What the neighbors treasure and now and then lose.
static partial class Art
{
    private static void LostProperty()
    {
        Ramp leather = new("5c3020", "8c5030", "bc8050");
        Ramp rose = new("a82c5c", "e0548c", "fc9cbc");
        Ramp leaf = new("2c6430", "4c9c3c", "8ccc50");

        Drawn("keepsake_rowan", c =>
        {
            Part(c, l => l.Line(3, 12, 11, 4, "e8942c").Line(4, 13, 12, 5, "fcc41c").Line(5, 13, 12, 6, "e8942c"), 0.65f);
            c.Px(2, 13, "f4d8a8").Px(3, 14, "f4d8a8").Px(1, 14, "3a2434").Px(12, 4, "e0545c").Px(13, 5, "e0545c").Px(13, 3, "fc9cbc");
        });
        Drawn("keepsake_marigold", c =>
        {
            Part(c, l => l.Ball(8, 10, 5, 4.5f, new Ramp("8c6c3c", "c8a46c", "ecd49c")).Poly("c8a46c", (5, 6), (6, 2), (10, 2), (11, 6)), 0.65f);
            c.Rect(5, 6, 7, 1, rose.Mid).Px(7, 10, leaf.Mid).Px(8, 9, leaf.Light).Px(9, 11, leaf.Dark);
        });
        Drawn("keepsake_bram", c =>
        {
            Part(c, l => l.Box(3, 2, 10, 12, new Ramp("1c1c2c", "34343c", "54545c")), 0.65f);
            c.Rect(3, 2, 2, 12, "22222c").Rect(6, 5, 5, 1, "c8a46c").Rect(6, 7, 4, 1, "c8a46c").Rect(10, 2, 1, 14, "d43c3c");
        });
        Drawn("keepsake_sable", c =>
        {
            Part(c, l => l.Ellipse(8, 9, 6, 4.5f, "34347c"), 0.65f);
            for (int y = 7; y <= 11; y++)
            {
                for (int x = 4; x <= 11; x++)
                {
                    if (((x - 7.5f) * (x - 7.5f) / 16f) + ((y - 9) * (y - 9) / 6f) < 1)
                    {
                        c.Clear(x, y);
                    }
                }
            }

            c.Px(3, 7, "d43c3c").Px(5, 5, "fcc41c").Px(8, 4, "d43c3c").Px(11, 5, "fcc41c").Px(13, 9, "d43c3c").Px(10, 13, "fcc41c").Px(6, 13, "d43c3c").Px(2, 9, "fcc41c");
        });
        Drawn("keepsake_finn", c =>
        {
            Part(c, l => l.Ball(8, 7, 3, 5, new Ramp("b42c2c", "e0545c", "fc9c8c")), 0.65f);
            c.Rect(6, 8, 5, 2, "f4ecd8").Px(7, 4, "1c1c2c").Rect(8, 1, 1, 1, "c8c8d4").Px(8, 12, "c8c8d4").Px(8, 13, "c8c8d4").Px(9, 14, "c8c8d4").Px(10, 14, "c8c8d4").Px(11, 13, "c8c8d4").Px(11, 12, "c8c8d4");
        });
        Drawn("keepsake_elowen", c =>
        {
            Part(c, l => l.Box(3, 2, 10, 12, new Ramp("c8b88c", "ecdcb0", "fcf4d8")), 0.65f);
            c.Rect(8, 8, 1, 5, leaf.Dark).Px(7, 10, leaf.Mid).Px(9, 11, leaf.Mid).Rect(7, 4, 3, 3, rose.Mid).Px(8, 5, "fcec80").Px(6, 5, rose.Light).Px(10, 5, rose.Dark).Px(8, 3, rose.Light).Px(8, 7, rose.Dark);
        });
        Drawn("keepsake_juniper", c =>
        {
            Part(c, l => l.Box(2, 4, 12, 9, new Ramp("d8ccac", "f4ecd8", "fffbe0")), 0.65f);
            c.Rect(4, 6, 6, 1, "b42c2c").Rect(4, 8, 8, 1, "8c7c6c").Rect(4, 10, 7, 1, "8c7c6c").Px(11, 5, "e8942c").Px(12, 6, "e8942c");
        });
        Drawn("keepsake_cassius", c =>
        {
            Part(c, l => l.Ellipse(4.5f, 9, 3, 3, "c8e8fc").Ellipse(11.5f, 9, 3, 3, "c8e8fc"), 0.65f);
            c.Rect(7, 8, 2, 1, Gold.Mid).Line(1, 8, 3, 4, Gold.Mid).Line(14, 8, 12, 4, Gold.Mid).Px(3, 8, "fffbe0").Px(10, 8, "fffbe0");
        });
        Drawn("keepsake_hazel", c =>
        {
            Part(c, l => l.Rect(6, 1, 4, 3, leather.Mid).Poly(Gold.Mid, (5, 4), (11, 4), (13, 12), (3, 12)).Rect(3, 12, 11, 1, Gold.Dark), 0.65f);
            c.Line(6, 5, 5, 10, Gold.Light).Rect(7, 13, 2, 2, Iron.Mid);
        });
        Drawn("keepsake_tamsin", c =>
        {
            Part(c, l => l.Ellipse(8, 8, 4.5f, 4.5f, Gold.Mid).Rect(7, 1, 2, 3, Gold.Mid).Rect(7, 12, 2, 3, Gold.Mid).Rect(1, 7, 3, 2, Gold.Mid).Rect(12, 7, 3, 2, Gold.Mid)
                .Rect(3, 3, 2, 2, Gold.Dark).Rect(11, 3, 2, 2, Gold.Dark).Rect(3, 11, 2, 2, Gold.Dark).Rect(11, 11, 2, 2, Gold.Dark), 0.65f);
            c.Rect(7, 7, 2, 2, "3a2434").Px(6, 5, Gold.Light).Px(5, 6, Gold.Light);
        });
        Drawn("keepsake_wren", c =>
        {
            Part(c, l => l.Ball(10, 10, 3.5f, 3.5f, Iron).Rect(2, 7, 8, 3, Iron.Mid).Rect(2, 7, 8, 1, Iron.Light), 0.65f);
            c.Rect(10, 9, 2, 2, "3a2434").Px(12, 5, leather.Mid).Px(13, 4, leather.Mid).Px(12, 3, leather.Mid).Px(11, 4, leather.Mid).Px(11, 6, leather.Mid);
        });
        Drawn("keepsake_orrin", c =>
        {
            Part(c, l => l.Line(4, 4, 9, 9, Wood.Mid).Line(3, 4, 8, 9, Wood.Light).Line(5, 4, 9, 8, Wood.Dark).Line(9, 9, 13, 13, Iron.Mid).Line(10, 9, 13, 12, Iron.Light).Line(9, 10, 12, 13, Iron.Mid), 0.65f);
            c.Rect(2, 2, 3, 3, Wood.Dark).Px(14, 14, Iron.Light);
        });
        Drawn("keepsake_samira", c =>
        {
            Part(c, l => l.Ball(8, 8, 6, 6, Gold), 0.65f);
            Part(c, l => l.Ellipse(8, 8, 4, 4, "f4ecd8"), 0.65f);
            c.Line(8, 8, 10, 5, "d43c3c").Line(8, 8, 6, 11, "34347c").Px(8, 8, "3a2434");
        });
        Drawn("keepsake_ione", c =>
        {
            Part(c, l => l.Box(2, 3, 12, 10, new Ramp("1c1c4c", "34347c", "5c5cac")), 0.65f);
            c.Rect(7, 3, 1, 10, "22224c").Px(4, 5, "fffbe0").Px(5, 9, "fce678").Px(10, 6, "fce678").Px(12, 10, "fffbe0").Px(9, 11, "fffbe0").Line(4, 5, 5, 9, "8c8ccc").Line(10, 6, 12, 10, "8c8ccc");
        });
    }
}

// The minstrel, their house, their instruments and their songs.
static partial class Art
{
    private static void Minstrelsy()
    {
        Ramp plum = new("7c2450", "b83c7c", "e470a4");
        Ramp teal = new("1c5c60", "34908c", "70c4b4");
        Ramp maple = new("8c4424", "c4743c", "eca860");

        // A lute leaning on its stand.
        Canvas lute = New(16, 32);
        Part(lute, l => l.Line(4, 30, 7, 20, Wood.Mid).Line(12, 30, 9, 20, Wood.Dark).Rect(3, 30, 11, 1, Wood.Mid));
        Part(lute, l => l.Ellipse(8, 22, 5.5f, 6.5f, maple.Mid).Ellipse(6.5f, 20.5f, 2.5f, 3.5f, maple.Light).Rect(7, 6, 2, 12, Wood.Mid).Poly(Wood.Dark, (6, 3), (11, 3), (10, 7), (7, 7)));
        lute.Ellipse(8, 21, 1.8f, 1.8f, "341c28").Rect(6, 25, 4, 1, Wood.Dark).Line(7, 7, 7, 24, "f4e8c8").Line(9, 7, 9, 24, "d8c8a0").Px(5, 4, Gold.Mid).Px(11, 4, Gold.Mid).Px(5, 6, Gold.Mid).Px(11, 6, Gold.Mid);
        Add("lute", lute);
        Drawn("lute", c =>
        {
            Part(c, l => l.Ellipse(5.5f, 10.5f, 4.5f, 4.5f, maple.Mid).Ellipse(4.5f, 9.5f, 2, 2, maple.Light).Line(8, 8, 13, 3, Wood.Mid).Line(9, 8, 14, 3, Wood.Mid).Rect(12, 1, 3, 3, Wood.Dark), 0.65f);
            c.Ellipse(6, 10, 1.4f, 1.4f, "341c28").Line(3, 13, 13, 3, "f4e8c8");
        });

        Canvas harp = New(16, 32);
        Part(harp, l => l.Rect(3, 6, 2, 23, Gold.Mid).Rect(3, 6, 1, 23, Gold.Light).Line(4, 6, 8, 9, Gold.Mid).Line(8, 9, 13, 7, Gold.Mid).Line(4, 7, 8, 10, Gold.Dark).Line(8, 10, 13, 8, Gold.Dark).Line(13, 8, 6, 28, Gold.Mid).Line(14, 8, 7, 28, Gold.Dark).Rect(2, 28, 9, 3, Gold.Mid).Rect(2, 28, 9, 1, Gold.Light));
        foreach (int x in new[] { 6, 8, 10, 12 })
        {
            harp.Line(x, 10, x, x == 6 ? 25 : x == 8 ? 21 : x == 10 ? 16 : 11, "f4f0e0");
        }

        Part(harp, l => l.Ball(3.5f, 5, 2, 2, Gold), 0.6f);
        Add("harp", harp);
        Drawn("harp", c =>
        {
            Part(c, l => l.Rect(3, 2, 2, 12, Gold.Mid).Line(4, 2, 8, 4, Gold.Mid).Line(8, 4, 13, 3, Gold.Mid).Line(13, 3, 6, 14, Gold.Mid).Line(14, 3, 7, 14, Gold.Dark).Rect(2, 13, 7, 2, Gold.Dark), 0.65f);
            c.Line(6, 5, 6, 12, "f4f0e0").Line(8, 6, 8, 10, "f4f0e0").Line(10, 5, 10, 7, "f4f0e0");
        });

        Canvas box = New(16, 32);
        Part(box, l => l.Box(5, 24, 6, 7, Wood).Rect(3, 30, 10, 1, Wood.Dark));
        Part(box, l => l.Box(2, 16, 12, 9, teal).Rect(2, 20, 12, 1, Gold.Mid));
        Part(box, l => l.Poly(teal.Light, (2, 16), (4, 10), (14, 10), (14, 16)).Rect(5, 12, 8, 3, "5c2c48"));
        Part(box, l => l.Ball(8, 14, 1.5f, 2, new Ramp("c89cb4", "f4d0e0", "fff0f8")).Px(8, 17, Gold.Light), 0.6f);
        box.Rect(13, 19, 2, 1, Gold.Dark).Px(15, 18, Gold.Light);
        Add("music_box", box);
        Drawn("music_box", c =>
        {
            Part(c, l => l.Box(2, 8, 12, 6, teal).Rect(2, 10, 12, 1, Gold.Mid).Poly(teal.Light, (2, 8), (4, 3), (14, 3), (14, 8)).Rect(5, 4, 8, 3, "5c2c48"), 0.65f);
            c.Ellipse(8, 7, 1.4f, 1.8f, "f4d0e0").Px(12, 1, "fce678").Px(11, 2, "fce678");
        });

        Canvas stand = New(16, 32);
        Part(stand, l => l.Rect(7, 16, 2, 13, Iron.Mid).Rect(7, 16, 1, 13, Iron.Light).Line(8, 27, 3, 31, Iron.Mid).Line(8, 27, 13, 31, Iron.Dark));
        Part(stand, l => l.Poly(Wood.Mid, (2, 15), (4, 7), (13, 7), (15, 15)).Rect(2, 15, 14, 2, Wood.Dark));
        stand.Rect(5, 8, 7, 6, "f8f0dc").Rect(6, 9, 5, 1, "8c8494").Rect(6, 11, 5, 1, "8c8494").Px(7, 10, "341c28").Px(9, 12, "341c28").Px(10, 10, "341c28");
        Add("music_stand", stand);
        Drawn("music_stand", c =>
        {
            Part(c, l => l.Rect(7, 9, 2, 5, Iron.Mid).Rect(4, 14, 8, 1, Iron.Mid).Poly(Wood.Mid, (1, 9), (3, 1), (13, 1), (15, 9)), 0.65f);
            c.Rect(4, 2, 8, 6, "f8f0dc").Rect(5, 3, 6, 1, "8c8494").Rect(5, 5, 6, 1, "8c8494").Px(6, 4, "341c28").Px(9, 6, "341c28").Px(10, 4, "341c28");
        });

        Canvas drum = New(16, 32);
        Part(drum, l => l.Rect(2, 21, 12, 8, plum.Mid).Rect(2, 21, 3, 8, plum.Light).Rect(11, 21, 3, 8, plum.Dark).Ellipse(8, 28.5f, 6, 2.5f, plum.Dark).Rect(2, 28, 12, 1, Gold.Mid));
        Part(drum, l => l.Ellipse(8, 21, 6.5f, 3.5f, Gold.Mid).Ellipse(8, 20.5f, 5, 2.5f, "f4e0bc"));
        for (int x = 3; x < 13; x += 3)
        {
            drum.Line(x, 24, x + 1, 27, "f4e8c8").Line(x + 2, 24, x + 1, 27, "f4e8c8");
        }

        Add("hand_drum", drum);
        Drawn("hand_drum", c =>
        {
            Part(c, l => l.Rect(2, 6, 12, 7, plum.Mid).Ellipse(8, 12.5f, 6, 2, plum.Mid).Ellipse(8, 6, 6.5f, 3.5f, Gold.Mid).Ellipse(8, 5.5f, 5, 2.5f, "f4e0bc"), 0.65f);
            c.Line(3, 9, 5, 12, "f4e8c8").Line(7, 9, 5, 12, "f4e8c8").Line(9, 9, 11, 12, "f4e8c8").Line(13, 9, 11, 12, "f4e8c8");
        });

        Canvas chime = New(16, 32);
        Part(chime, l => l.Rect(2, 5, 2, 25, Wood.Mid).Rect(2, 5, 1, 25, Wood.Light).Rect(2, 4, 12, 2, Wood.Mid).Rect(1, 29, 5, 2, Stone.Mid));
        Part(chime, l => l.Ellipse(10, 9, 4, 2, teal.Mid), 0.65f);
        chime.Line(10, 6, 10, 8, "8c8494");
        foreach ((int x, int length) in new[] { (7, 8), (9, 11), (11, 9), (13, 7) })
        {
            chime.Line(x, 11, x, 13, "8c8494").Rect(x, 13, 1, length, Gold.Mid).Px(x, 13, Gold.Light);
        }

        Add("wind_chime", chime);
        Drawn("wind_chime", c =>
        {
            Part(c, l => l.Ellipse(8, 4, 6, 2.5f, teal.Mid).Rect(4, 8, 2, 6, Gold.Mid).Rect(7, 8, 2, 8, Gold.Mid).Rect(10, 8, 2, 5, Gold.Mid), 0.65f);
            c.Line(8, 0, 8, 2, "8c8494").Line(4, 6, 4, 8, "8c8494").Line(8, 6, 8, 8, "8c8494").Line(11, 6, 11, 8, "8c8494");
        });

        // A quaver, for the song page and for what drifts up from a song.
        Drawn("song", c => Quaver(c, 4, 2, "fce678", "e8b434"));
        Canvas drifting = New(8, 8);
        drifting.Rect(1, 5, 3, 2, "fce678").Rect(3, 1, 1, 5, "fce678").Rect(4, 1, 2, 1, "fce678").Rect(5, 2, 1, 2, "e8b434");
        Add("fx_note", drifting.Outline());

        Drawn("keepsake_lark", c =>
        {
            Part(c, l => l.Poly("c47830", (2, 4), (5, 2), (11, 2), (14, 4), (13, 8), (8, 14), (3, 8)), 0.65f);
            c.Poly("eca850", (4, 4), (6, 3), (10, 3), (6, 7)).Px(10, 5, "5c2c1c").Px(11, 7, "5c2c1c").Px(8, 8, "5c2c1c").Px(7, 11, "5c2c1c").Px(5, 4, "fcd888");
        });

    }

    private static void Quaver(Canvas c, int x, int y, Rgba light, Rgba dark)
        => c.Ellipse(x + 1.5f, y + 9, 2.8f, 2.2f, light).Rect(x + 3, y, 2, 9, light).Rect(x + 5, y, 3, 2, light).Rect(x + 7, y + 2, 2, 3, dark).Rect(x + 4, y + 3, 1, 6, dark);

    // A lute hung out as a sign, notes painted over the door and a ribboned post.
    private static void MinstrelDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int doorTop = frame.DoorTop;
        Ramp maple = new("8c4424", "c4743c", "eca860");
        Part(c, l => l.Box(center - 7, doorTop - 8, 14, 8, PaleWood), 0.65f);
        c.Rect(center - 5, doorTop - 3, 2, 2, "6c2c54").Rect(center - 4, doorTop - 7, 1, 5, "6c2c54").Rect(center - 3, doorTop - 7, 2, 1, "6c2c54");
        c.Rect(center + 1, doorTop - 4, 2, 2, "2c6c6c").Rect(center + 2, doorTop - 8 + 2, 1, 4, "2c6c6c").Rect(center + 3, doorTop - 6, 2, 1, "2c6c6c");

        Part(c, l => l.Ellipse(8, bottom - 8, 5, 6, maple.Mid).Ellipse(6.5f, bottom - 9.5f, 2, 3, maple.Light).Rect(7, bottom - 22, 2, 10, Wood.Mid).Rect(6, bottom - 24, 4, 3, Wood.Dark), 0.65f);
        c.Ellipse(8, bottom - 9, 1.6f, 1.6f, "341c28").Line(8, bottom - 21, 8, bottom - 5, "f4e8c8");

        Part(c, l => l.Rect(w - 8, bottom - 20, 2, 21, Wood.Mid).Rect(w - 10, bottom - 1, 6, 2, Wood.Dark), 0.65f);
        Part(c, l => l.Poly("b83c7c", (w - 6, bottom - 19), (w - 1, bottom - 15), (w - 6, bottom - 13)).Poly("34908c", (w - 8, bottom - 18), (w - 13, bottom - 12), (w - 8, bottom - 12)).Ball(w - 7, bottom - 21, 2, 2, Gold), 0.65f);
        if (tier > 1)
        {
            Lantern(c, center - 16, doorTop + 1);
            Lantern(c, center + 16, doorTop + 1);
        }
    }

    private static void MinstrelShoulders(Canvas c)
    {
        Part(c, l => l.Poly("34908c", (25, 38), (36, 36), (44, 40), (45, 47), (25, 47)), 0.55f);
        Part(c, l => l.Poly("f4f0e0", (17, 37), (20, 41), (22, 38), (24, 42), (26, 38), (28, 41), (31, 37), (24, 36)), 0.55f);
        Part(c, l => l.Line(13, 39, 33, 47, "e8b434").Line(13, 40, 33, 48, "a86c20"), 0.55f);
    }

    private static void MinstrelPortrait(Canvas c)
    {
        // A slouched cap with a long feather, and an earring.
        Part(c, l => l.Poly("b83c7c", (9, 13), (11, 7), (18, 3), (30, 3), (38, 7), (40, 13)).Rect(14, 4, 16, 2, "e470a4"), 0.6f);
        Part(c, l => l.Rect(8, 12, 33, 3, "34908c").Rect(8, 12, 33, 1, "70c4b4"), 0.6f);
        Part(c, l => l.Poly("70c4b4", (33, 11), (38, 3), (45, 0), (44, 4), (39, 9), (35, 13)).Line(34, 12, 44, 1, "f4f0e0"), 0.6f);
        Part(c, l => l.Ellipse(37, 30, 1.6f, 2, "f0c040"), 0.6f);
    }
}

// The alchemist, their house, the cauldron and what is bottled out of it.
static partial class Art
{
    private static void Alchemist()
    {
        Add("cauldron", Cauldron(false));
        Add("cauldron_brewing", Cauldron(true));
        Drawn("cauldron", c =>
        {
            Ramp pot = new("2c2c40", "46465e", "74748c");
            Part(c, l => l.Rect(3, 12, 2, 3, pot.Dark).Rect(11, 12, 2, 3, pot.Dark).Ellipse(8, 9, 6.5f, 5, pot.Mid).Ellipse(6, 8, 2, 2.5f, pot.Light).Rect(1, 4, 14, 2, pot.Light), 0.65f);
            c.Rect(3, 4, 10, 1, "5cc45c").Px(5, 2, "a4ec78").Px(9, 1, "a4ec78").Px(10, 2, "5cc45c");
        });

        Flask("wellspring_cordial", 0, "3cbc74", "b4fcc8");
        Flask("quicksilver_tonic", 2, "9ca8c8", "f4f8ff");
        Flask("stoneskin_brew", 3, "8c785c", "c8b898");
        Flask("lure_philtre", 1, "28a8a8", "98f0e0");
        Flask("gillwater", 2, "2c64c8", "8cc0fc");
        Flask("fortune_draught", 0, "e8ac20", "fcec80");
        Flask("coldfire_tonic", 1, "58c4f0", "e8fcff");
        Flask("ogre_brew", 3, "b43430", "f89070");
        Flask("murky_draught", 0, "5c543c", "847c58");

        // A rod of twisted glass.
        Drawn("keepsake_odile", c =>
        {
            Part(c, l => l.Line(3, 13, 12, 4, "a8dcfc").Line(4, 13, 13, 4, "78b4e0").Ellipse(3, 13, 1.8f, 1.8f, "a8dcfc").Ellipse(12.5f, 3.5f, 2.2f, 2.2f, "d8f0ff"), 0.65f);
            c.Px(5, 11, "ffffff").Px(8, 8, "ffffff").Px(12, 3, "ffffff");
        });

    }

    private static Canvas Cauldron(bool lit)
    {
        Canvas c = New(16, 24);
        Ramp pot = new("2c2c40", "46465e", "74748c");
        Part(c, l => l.Rect(3, 17, 2, 4, pot.Dark).Rect(11, 17, 2, 4, pot.Dark), 0.65f);

        if (lit)
        {
            Part(c, l => l.Poly("e8642c", (4, 21), (5, 16), (7, 20), (8, 15), (9, 20), (11, 16), (12, 21)).Rect(5, 19, 6, 2, "fcc848"), 0.65f);
        }
        else
        {
            Part(c, l => l.Rect(5, 19, 6, 2, Wood.Mid).Rect(6, 18, 4, 1, Wood.Dark), 0.65f);
        }

        Part(c, l => l.Ellipse(8, 13, 6, 5.5f, pot.Mid).Ellipse(6, 12, 2, 3, pot.Light).Rect(4, 16, 8, 2, pot.Dark), 0.65f);
        Part(c, l => l.Rect(2, 7, 12, 3, pot.Light).Rect(2, 9, 12, 1, pot.Mid), 0.65f);

        if (lit)
        {
            c.Rect(4, 7, 8, 2, "5cc45c").Rect(5, 7, 3, 1, "a4ec78");
            Part(c, l => l.Ellipse(6, 5, 2, 2, "5cc45c").Ellipse(10, 4, 1.6f, 1.6f, "a4ec78").Ellipse(8, 1.5f, 1.2f, 1.2f, "a4ec78"), 0.65f);
            c.Px(5, 4, "d8fcb0").Px(10, 3, "d8fcb0");
        }
        else
        {
            c.Rect(4, 7, 8, 2, "241c28").Rect(5, 8, 3, 1, "34383c");
        }

        return Grounded(c, 2, 2, 70);
    }

    // Four shapes of glass, so that brews are told apart by more than their color.
    private static void Flask(string id, int shape, Rgba liquid, Rgba shine)
        => Drawn(id, c =>
        {
            Rgba glass = "d8ecf4";

            switch (shape)
            {
                case 0:
                    Part(c, l => l.Rect(6, 3, 4, 5, glass).Ellipse(8, 10.5f, 5, 4.5f, glass), 0.65f);
                    c.Ellipse(8, 11, 4, 3.4f, liquid).Rect(7, 7, 2, 2, liquid);
                    break;
                case 1:
                    Part(c, l => l.Rect(6, 3, 4, 3, glass).Poly(glass, (6, 5), (10, 5), (14, 15), (2, 15)), 0.65f);
                    c.Poly(liquid, (6, 8), (10, 8), (13, 14), (3, 14));
                    break;
                case 2:
                    Part(c, l => l.Rect(6, 3, 4, 2, glass).Rect(5, 4, 6, 11, glass), 0.65f);
                    c.Rect(6, 7, 4, 7, liquid);
                    break;
                default:
                    Part(c, l => l.Rect(5, 3, 6, 4, glass).Rect(3, 6, 10, 9, glass), 0.65f);
                    c.Rect(4, 9, 8, 5, liquid);
                    break;
            }

            Part(c, l => l.Rect(6, 1, 4, 2, Wood.Mid), 0.65f);
            c.Rect(6, 10, 1, 3, shine).Px(7, 9, shine).Px(9, 12, shine);
        });

    // A flask hung out as a sign, a pot on the boil by the step and herbs and bottles on a rack.
    private static void AlchemistDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int doorTop = frame.DoorTop;
        Part(c, l => l.Box(center - 6, doorTop - 9, 12, 9, PaleWood), 0.65f);
        c.Rect(center - 1, doorTop - 8, 2, 3, "d8ecf4").Poly("d8ecf4", (center - 1, doorTop - 6), (center + 1, doorTop - 6), (center + 4, doorTop - 1), (center - 4, doorTop - 1)).Poly("3cbc74", (center - 2, doorTop - 4), (center + 2, doorTop - 4), (center + 3, doorTop - 2), (center - 3, doorTop - 2));
        c.Blit(Cauldron(true), 1, c.H - 25);

        Part(c, l => l.Rect(w - 13, bottom - 18, 2, 19, Wood.Mid).Rect(w - 3, bottom - 18, 2, 19, Wood.Mid).Rect(w - 13, bottom - 18, 12, 2, Wood.Dark).Rect(w - 13, bottom - 7, 12, 2, Wood.Dark), 0.65f);
        Part(c, l => l.Ellipse(w - 9, bottom - 12.5f, 1.6f, 3, "5c9c48").Ellipse(w - 5, bottom - 13, 1.4f, 2.5f, "a880c8"), 0.65f);
        Part(c, l => l.Rect(w - 10, bottom - 11, 3, 4, "e8ac20").Rect(w - 6, bottom - 10, 3, 3, "58c4f0"), 0.65f);

        if (tier > 1)
        {
            Lantern(c, center - 15, doorTop + 1);
            Lantern(c, center + 15, doorTop + 1);
        }
    }

    private static void AlchemistShoulders(Canvas c)
    {
        Part(c, l => l.Poly("8c5a38", (16, 40), (32, 40), (35, 47), (13, 47)).Line(16, 40, 14, 36, "5c3828").Line(32, 40, 34, 36, "5c3828"), 0.55f);
        Part(c, l => l.Line(12, 38, 36, 46, "5c3828").Line(12, 39, 36, 47, "5c3828"), 0.55f);
        Part(c, l => l.Rect(16, 39, 3, 5, "58c4f0").Rect(23, 41, 3, 5, "e8ac20").Rect(30, 43, 3, 4, "b43430"), 0.55f);
    }

    private static void AlchemistPortrait(Canvas c)
    {
        // Goggles pushed up, and a smudge of soot that never quite washes off.
        Part(c, l => l.Rect(7, 11, 35, 3, "5c3828"), 0.6f);
        Part(c, l => l.Ellipse(18, 12, 5, 4.4f, "e8b434").Ellipse(31, 12, 5, 4.4f, "e8b434"), 0.6f);
        c.Ellipse(18, 12, 3, 2.6f, "a8dcfc").Ellipse(31, 12, 3, 2.6f, "a8dcfc").Px(17, 11, "ffffff").Px(16, 12, "ffffff").Px(30, 11, "ffffff").Px(29, 12, "ffffff");
        c.Rect(33, 28, 3, 1, "7c5c60").Rect(34, 27, 3, 1, "7c5c60").Px(36, 29, "7c5c60");
    }
}

// The sunken reef: the sea floor, what grows and lies on it, what swims over it and the gear to get there.
static partial class Art
{
    // Pale sand rippled by the water, strewn here and there with bits of shell and green.
    private static Canvas Seabed(string name, Rgba floor, Rgba ripple, Rgba glint, bool strewn)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, floor);
        Speckle(c, rng, ripple, 22);
        Speckle(c, rng, glint, 12);

        foreach ((int x, int y) in new[] { (2, 4), (10, 11) })
        {
            int shift = rng.Next(3);
            c.Wrap(x + shift, y, ripple);
            c.Wrap(x + shift + 1, y - 1, ripple);
            c.Wrap(x + shift + 2, y - 1, ripple);
            c.Wrap(x + shift + 3, y, ripple);
            c.Wrap(x + shift + 1, y, glint);
            c.Wrap(x + shift + 2, y, glint);
        }

        if (strewn)
        {
            c.Wrap(5, 9, "f2d6a2");
            c.Wrap(6, 9, "e8869c");
            c.Wrap(12, 3, "4c9c3e");
            c.Wrap(12, 2, "8ccc50");
            c.Wrap(13, 4, "4c9c3e");
        }

        return c;
    }

    private static Canvas Chasm()
    {
        Random rng = Seeded("chasm");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "142a50");
        Speckle(c, rng, "102448", 40);
        Speckle(c, rng, "1c3866", 14);
        Speckle(c, rng, "3c78a4", 2);
        return c;
    }

    // A crack ringed with stones that breathes out air.
    private static Canvas Vent(int frame)
    {
        Canvas c = Seabed("vent", "8cb8a0", "76a494", "a8cca8", false);
        Ramp stone = new("38465c", "5c7080", "90a8a8");

        foreach ((float x, float y) in new[] { (4f, 6f), (11.5f, 5.5f), (3.5f, 11f), (12f, 11f), (8f, 13f), (8f, 3.5f) })
        {
            Part(c, l => l.Ball(x, y, 2.4f, 2, stone), 0.6f);
        }

        c.Ellipse(8, 8.5f, 3.6f, 3, "1c3058").Ellipse(8, 9, 2.2f, 1.8f, "10203c");
        Bubble(c, 7 + frame, 8 - frame, 1);
        Bubble(c, 10 - frame, 10 - (frame * 2), 0);
        return c;
    }

    private static void Bubble(Canvas c, int x, int y, int size)
    {
        if (size == 0)
        {
            c.Px(x, y, "e8fcff");
            return;
        }

        c.Px(x, y - 1, "e8fcff").Px(x + 1, y - 1, "c4f0fc").Px(x - 1, y, "e8fcff").Px(x + 2, y, "8cd0ec").Px(x - 1, y + 1, "c4f0fc").Px(x + 2, y + 1, "8cd0ec").Px(x, y + 2, "8cd0ec").Px(x + 1, y + 2, "8cd0ec");
        c.Px(x, y, "ffffff");

        if (size > 1)
        {
            c.Px(x + 1, y, Rgba.Hex("e8fcff", 90)).Px(x, y + 1, Rgba.Hex("e8fcff", 90));
        }
    }

    private static Canvas Bubbles(int frame)
    {
        Canvas c = New(16, 16);

        foreach ((int x, int y, int size) in frame == 0 ? new[] { (6, 11, 2), (9, 5, 1), (5, 2, 0), (11, 13, 0) } : [(8, 8, 2), (5, 4, 1), (10, 1, 0), (6, 14, 1)])
        {
            Bubble(c, x, y, size);
        }

        return c;
    }

    // The rope down from the surface, with a shaft of daylight about it.
    private static Canvas AnchorLine()
    {
        Canvas c = New(16, 16);
        c.Rect(3, 0, 10, 16, Rgba.Hex("e8fcff", 40)).Rect(5, 0, 6, 16, Rgba.Hex("e8fcff", 35));

        for (int y = 0; y < 16; y++)
        {
            c.Px(7, y, y % 4 < 2 ? "e4cc94" : "c4a468").Px(8, y, y % 4 < 2 ? "9c7c48" : "7c5c34");
        }

        c.Rect(6, 6, 4, 2, "cc463c").Rect(6, 6, 4, 1, "ee7a60");
        return c;
    }

    private static Canvas ReefRock()
    {
        Canvas c = New(16, 24);
        Ramp rock = new("2c3c54", "48606c", "6c8c88");
        Part(c, l => l.Poly(rock.Mid, (0, 23), (1, 11), (5, 6), (9, 8), (12, 4), (15, 10), (15, 23)), 0.7f);
        Part(c, l => l.Ball(5, 17, 5, 5.5f, rock), 0.6f);
        Part(c, l => l.Ball(11.5f, 19, 4, 4, rock), 0.6f);

        foreach ((int x, int y) in new[] { (4, 10), (11, 9), (12, 14), (3, 19) })
        {
            c.Px(x, y, "c4d8c4").Px(x + 1, y, "8ca8a0");
        }

        c.Line(8, 14, 9, 17, rock.Dark).Px(6, 13, "e8869c").Px(7, 13, "c4567c").Px(13, 18, "e2862c");
        return c;
    }

    private static Canvas BranchCoral()
    {
        Canvas c = New(16, 24);
        Ramp red = new("a03050", "e05868", "ffa090");
        Part(c, l => l.Rect(7, 12, 3, 11, red.Mid).Line(7, 17, 3, 13, red.Mid).Line(3, 13, 3, 7, red.Mid).Line(4, 13, 4, 8, red.Mid).Line(9, 15, 12, 12, red.Mid).Line(12, 12, 12, 5, red.Mid).Line(13, 12, 13, 6, red.Mid)
            .Line(8, 12, 8, 3, red.Mid).Line(7, 8, 6, 5, red.Mid).Line(12, 9, 14, 7, red.Mid).Line(3, 10, 1, 8, red.Mid), 0.65f);

        foreach ((int x, int y) in new[] { (3, 7), (8, 3), (12, 5), (6, 5), (1, 8), (14, 7) })
        {
            c.Px(x, y, red.Light);
        }

        c.Line(7, 13, 7, 21, red.Light).Line(9, 16, 9, 22, red.Dark);
        Part(c, l => l.Ellipse(8, 22.5f, 5, 1.6f, "48606c"), 0.5f);
        return c;
    }

    private static Canvas BrainCoral()
    {
        Canvas c = New(16, 16);
        Ramp gold = new("a8702c", "e0a83c", "fce07c");
        Part(c, l => l.Ball(8, 10, 7, 5.5f, gold).Rect(2, 12, 12, 3, gold.Dark), 0.7f);
        c.Line(3, 10, 5, 8, gold.Dark).Line(5, 8, 7, 10, gold.Dark).Line(7, 10, 10, 7, gold.Dark).Line(10, 7, 13, 10, gold.Dark).Line(5, 13, 7, 12, gold.Light).Line(8, 13, 11, 11, gold.Light).Px(6, 6, gold.Light).Px(9, 5, gold.Light);
        return c;
    }

    private static Canvas FanCoral()
    {
        Canvas c = New(16, 24);
        Ramp violet = new("5c3c90", "9460c4", "cc9ce8");
        Part(c, l => l.Ellipse(8, 11, 7.5f, 8.5f, violet.Mid), 0.7f);

        foreach ((int x, int y) in new[] { (2, 8), (4, 4), (8, 3), (12, 4), (14, 8), (3, 14), (13, 14) })
        {
            c.Line(8, 19, x, y, violet.Dark);
        }

        foreach ((int x, int y) in new[] { (5, 8), (10, 7), (7, 5), (11, 12), (5, 13), (8, 10) })
        {
            c.Px(x, y, violet.Light).Px(x + 1, y + 1, violet.Light);
        }

        c.Rect(7, 18, 3, 5, violet.Dark).Px(7, 18, violet.Mid);
        Part(c, l => l.Ellipse(8, 22.5f, 4.5f, 1.6f, "48606c"), 0.5f);
        return c;
    }

    private static Canvas GiantClam()
    {
        Canvas c = New(16, 16);
        Ramp shell = new("707898", "a8b4c8", "e4ecf4");
        Part(c, l => l.Poly(shell.Mid, (1, 9), (2, 4), (5, 2), (8, 4), (11, 2), (14, 4), (15, 9)), 0.65f);
        c.Line(5, 3, 7, 8, shell.Dark).Line(11, 3, 9, 8, shell.Dark).Line(2, 5, 4, 8, shell.Light);
        c.Rect(2, 9, 12, 2, "6c2c7c").Px(4, 9, "c46cd4").Px(8, 10, "46c4c0").Px(11, 9, "c46cd4");
        Part(c, l => l.Poly(shell.Mid, (0, 11), (4, 10), (8, 12), (12, 10), (16, 11), (13, 15), (3, 15)), 0.65f);
        c.Line(3, 12, 5, 14, shell.Dark).Line(12, 12, 10, 14, shell.Dark).Px(8, 9, "ffffff").Px(7, 9, "f2ecdc");
        return c;
    }

    private static Canvas KelpStand()
    {
        Canvas c = New(16, 24);
        Ramp weed = new("2c5c34", "4c8c3c", "8cbc4c");

        foreach ((int foot, int top, int sway) in new[] { (4, 5, 1), (9, 1, -1), (13, 8, 1) })
        {
            Part(c, l =>
            {
                for (int y = top; y < 23; y++)
                {
                    int x = foot + (((y - top) / 4 % 2 == 0 ? 0 : 1) * sway);
                    l.Px(x, y, weed.Mid).Px(x + 1, y, weed.Dark);

                    if ((y - top) % 4 == 1)
                    {
                        int side = (y - top) % 8 == 1 ? -1 : 2;
                        l.Px(x + side, y, weed.Light).Px(x + side + (side < 0 ? -1 : 1), y - 1, weed.Mid);
                    }
                }
            }, 0.6f);
        }

        return c;
    }

    // A raft of lashed logs with a ladder over the side and a diver's flag.
    private static Canvas DiveRaft()
    {
        Canvas c = New(32, 40);
        Part(c, l =>
        {
            l.Rect(1, 22, 30, 15, Wood.Mid);

            for (int x = 1; x < 31; x += 5)
            {
                l.Rect(x, 22, 1, 15, Wood.Dark).Rect(x + 1, 22, 1, 15, Wood.Light);
            }

            l.Rect(1, 24, 30, 2, "d8ae74").Rect(1, 33, 30, 2, "d8ae74").Rect(1, 36, 30, 2, Wood.Dark);
        });

        // The flag of a diver below.
        Part(c, l => l.Rect(24, 3, 2, 22, PaleWood.Mid));
        Part(c, l => l.Rect(11, 3, 13, 9, "cc463c").Line(11, 3, 22, 11, "ffffff").Line(12, 3, 23, 11, "ffffff").Line(11, 4, 22, 12, "ffffff"), 0.6f);
        Part(c, l => l.Ball(8, 21, 5, 6, Wood).Rect(4, 18, 9, 1, Iron.Mid).Rect(4, 23, 9, 1, Iron.Mid));
        Part(c, l => l.Ellipse(21, 29, 5, 3.4f, "e4cc94").Ellipse(21, 29, 2.4f, 1.4f, Wood.Dark), 0.6f);
        Part(c, l => l.Rect(2, 30, 2, 10, Iron.Light).Rect(8, 30, 2, 10, Iron.Light).Rect(2, 33, 8, 1, Iron.Mid).Rect(2, 37, 8, 1, Iron.Mid), 0.6f);
        return c;
    }

    // An old ship lying over on the sea floor, her ribs bare toward the bow.
    private static Canvas Wreck()
    {
        Canvas c = New(112, 80);
        Ramp hull = new("34283c", "5c4440", "846450");
        Ramp mast = new("3c2c34", "6c5040", "947458");

        // The mast, snapped and leaning, with what is left of a sail.
        Part(c, l => l.Poly(mast.Mid, (46, 40), (38, 2), (43, 1), (52, 40)));
        Part(c, l => l.Poly(mast.Mid, (24, 16), (62, 9), (63, 12), (25, 19)), 0.6f);
        Part(c, l => l.Poly("a8b4ac", (27, 19), (40, 17), (42, 34), (37, 29), (33, 35), (30, 27), (26, 31)), 0.6f);

        // The hull, high at the stern and broken open toward the bow.
        Part(c, l => l.Poly(hull.Mid, (4, 48), (8, 36), (30, 34), (34, 42), (62, 40), (66, 50), (62, 78), (20, 78), (8, 68)));
        Part(c, l => l.Poly(hull.Mid, (76, 52), (86, 46), (108, 44), (102, 66), (90, 76), (78, 77)));

        foreach (int y in new[] { 50, 58, 66, 72 })
        {
            c.Line(9, y, 62, y - 1, hull.Dark).Line(10, y + 1, 61, y, hull.Light);
            c.Line(79, y, 100 - ((y - 50) / 2), y - 3, hull.Dark);
        }

        // Ribs standing bare in the gap.
        foreach ((int x, int top) in new[] { (65, 44), (70, 50), (75, 55) })
        {
            Part(c, l => l.Poly(hull.Light, (x, top), (x + 3, top + 1), (x + 5, 77), (x + 1, 77)), 0.65f);
        }

        // The stern castle with its dark windows.
        Part(c, l => l.Poly(hull.Mid, (4, 48), (2, 24), (26, 22), (30, 38)));
        Part(c, l => l.Poly(hull.Light, (0, 22), (28, 19), (29, 24), (1, 27)), 0.65f);

        foreach (int x in new[] { 7, 15 })
        {
            c.Rect(x, 30, 6, 7, "d8ae74").Rect(x + 1, 31, 4, 5, "10203c").Px(x + 3, 31, "d8ae74").Px(x + 3, 32, "d8ae74").Px(x + 3, 33, "d8ae74").Px(x + 3, 34, "d8ae74").Px(x + 3, 35, "d8ae74");
        }

        // Portholes, and the hole that sank her.
        foreach ((int x, int y) in new[] { (16, 53), (30, 53), (88, 56) })
        {
            c.Ellipse(x, y, 3.6f, 3.6f, "b89448").Ellipse(x, y, 2.2f, 2.2f, "10203c").Px(x - 1, y - 1, "8cd0ec");
        }

        c.Poly("10203c", (40, 54), (47, 51), (51, 57), (57, 58), (52, 66), (54, 71), (45, 69), (39, 73), (41, 63));
        c.Line(40, 55, 36, 51, hull.Dark).Line(53, 71, 58, 76, hull.Dark);

        // Growth has taken hold wherever it could.
        Part(c, l => l.Ball(8, 74, 7, 5, new Ramp("a8702c", "e0a83c", "fce07c")), 0.6f);
        Part(c, l => l.Line(96, 77, 96, 66, "e05868").Line(96, 71, 92, 68, "e05868").Line(97, 73, 101, 69, "e05868").Line(95, 77, 95, 68, "e05868"), 0.65f);
        Part(c, l => l.Ellipse(104, 74, 6, 4, "9460c4"), 0.65f);

        foreach ((int x, int top) in new[] { (24, 60), (61, 62), (84, 68) })
        {
            for (int y = top; y < 78; y++)
            {
                c.Px(x + (y / 4 % 2), y, "4c8c3c").Px(x + 1 + (y / 4 % 2), y, "2c5c34");
            }
        }

        foreach ((int x, int y) in new[] { (12, 44), (22, 25), (57, 44), (95, 47), (35, 64) })
        {
            c.Px(x, y, "c4d8c4").Px(x + 1, y, "8ca8a0").Px(x, y + 1, "8ca8a0");
        }

        Part(c, l => l.Ellipse(34, 78, 30, 2.4f, "8cb8a0").Ellipse(88, 78, 18, 2.2f, "8cb8a0"), 0.4f);
        return c;
    }

    private static void Jellyfish(Canvas c, int f)
    {
        Ramp bell = new("9450a8", "d880d0", "ffc4ec");
        int a = f;

        foreach ((int x, int lean) in new[] { (4, -1), (7, 1), (9, -1), (12, 1) })
        {
            c.Line(x, 8 + a, x + (lean * a), 12, bell.Mid).Line(x + (lean * a), 12, x, 15 - a, bell.Light);
        }

        Part(c, l => l.Ball(8, 5 + a, 6.5f - a, 4.5f, bell).Rect(2 + a, 7 + a, 12 - (a * 2), 2, bell.Mid), 0.6f);
        c.Px(6, 6 + a, "3a2434").Px(10, 6 + a, "3a2434").Px(5, 3 + a, "ffffff").Px(6, 2 + a, "ffffff");
    }

    private static void Moray(Canvas c, int f)
    {
        Ramp skin = new("3c6c34", "6c9c3c", "b4cc5c");
        int a = f;
        Part(c, l => l.Ball(21, 10 - a, 3, 2.6f, skin).Ball(17, 11 + a, 3.4f, 2.8f, skin).Ball(13, 10 - a, 3.6f, 3, skin).Ball(9, 9 + a, 3.8f, 3.2f, skin), 0.55f);
        Part(c, l => l.Ball(5, 7, 4.4f, 3.8f, skin), 0.65f);
        c.Poly("2b1a2c", (0, 7), (5, 8), (0, 11 - a)).Px(1, 7, "ffffff").Px(3, 8, "ffffff").Px(1, 10 - a, "ffffff");
        c.Px(4, 5, "fdea80").Px(3, 5, "2b1a2c").Line(8, 5 + a, 13, 6 - a, skin.Light).Px(12, 11 - a, skin.Dark).Px(17, 12 + a, skin.Dark).Px(9, 11 + a, skin.Dark);
        c.Outline();
    }

    private static void Shark(Canvas c, int f)
    {
        Ramp skin = new("48607c", "7490a8", "a8c4d4");
        int a = f;
        Part(c, l => l.Poly(skin.Mid, (24, 10), (31, 3 + (a * 2)), (29, 11), (31, 17 - a), (23, 13)), 0.6f);
        Part(c, l => l.Ball(14, 11, 12, 5.2f, skin).Poly(skin.Mid, (3, 9), (0, 11), (4, 13)), 0.7f);
        Part(c, l => l.Poly(skin.Mid, (12, 7), (17, 0), (19, 7)), 0.6f);
        Part(c, l => l.Poly(skin.Dark, (11, 13), (18, 19 - a), (16, 13)), 0.6f);
        c.Ellipse(11, 14, 8, 2, "eef5fb").Px(5, 9, "1c101c").Px(5, 8, "1c101c").Rect(2, 13, 7, 1, "2b1a2c").Px(3, 13, "ffffff").Px(5, 13, "ffffff").Px(7, 13, "ffffff");
        c.Line(10, 9, 9, 12, skin.Dark).Line(12, 9, 11, 12, skin.Dark);
        c.Outline();
    }

    private static void SeaGoods()
    {
        Item("kelp", With(('1', "8cbc4c"), ('2', "4c8c3c"), ('3', "2c5c34")),
            "......12......",
            "..1...23..1...",
            "..21.12..12...",
            "...2123.122...",
            "...32231223...",
            ".1..23.22.....",
            ".21.22.23..1..",
            "..2123.22.12..",
            "..3223.23123..",
            "....22.22223..",
            "....23.2223...",
            ".....2223.....",
            ".....a22a.....",
            "..............");
        Item("sea_urchin", With(('1', "b878cc"), ('2', "7c48a0"), ('3', "4c2c6c")),
            "..............",
            "......3.......",
            "..3...3...3...",
            "...3..2..3....",
            "....22222.....",
            ".3.2112222.3..",
            "..32112222233.",
            "3322222222233.",
            "...222222222..",
            "..322222223...",
            ".3..322233.3..",
            "....3.3..3....",
            "...3..3...3...",
            "..............");
        Item("starfish", With(('1', "fcc060"), ('2', "ee8040"), ('3', "b04c28")),
            "..............",
            "......22......",
            "......21......",
            ".....2212.....",
            "2....2112....2",
            ".222221122222.",
            "..2211211122..",
            "...22112222...",
            "....211122....",
            "...22122122...",
            "...223.3222...",
            "..223....322..",
            "..33......33..",
            "..............");
        Item("pearl", With(('1', "ffffff"), ('2', "f4e4f0"), ('3', "c4a8cc"), ('4', "8c749c")),
            "..............",
            "..............",
            "..............",
            ".....2222.....",
            "....211222....",
            "...21122223...",
            "...21222223...",
            "...22222233...",
            "...22222333...",
            "....223334....",
            ".....3344.....",
            "..............",
            "..............",
            "..............");
        Item("doubloon", With(('1', "fff4b0"), ('2', "f0c638"), ('3', "bc8a28"), ('4', "7c5c24")),
            "..............",
            "..............",
            "....222222....",
            "...21111223...",
            "..2112442223..",
            "..2124224223..",
            "..2144444423..",
            "..2124224223..",
            "..2224224233..",
            "..3222442233..",
            "...32222333...",
            "....333333....",
            "..............",
            "..............");
        Item("glow_jelly", With(('1', "ffffff"), ('2', "fcb4ec"), ('3', "c868c8"), ('4', "8c3c9c")),
            "..............",
            "..............",
            ".....2222.....",
            "...22112222...",
            "..2111222223..",
            "..2122222233..",
            ".222222222333.",
            ".333333333344.",
            "..4.3..3..4...",
            "..3..4.4..3...",
            "...3.3..3.4...",
            "...4..4.4.....",
            "..............",
            "..............");
        Item("shark_tooth", With(('1', "ffffff"), ('2', "e8e4d4"), ('3', "b0a894"), ('4', "7c8498"), ('5', "586074")),
            "..............",
            "...44444444...",
            "..4444444445..",
            "..4455445555..",
            "...12222223...",
            "...12222233...",
            "....122223....",
            "....122233....",
            ".....1223.....",
            ".....1233.....",
            "......23......",
            "......3.......",
            "..............",
            "..............");
        Item("kelp_broth", With(('1', "c4e47c"), ('2', "6c9c3c")),
            "....c...c.....",
            ".....c...c....",
            "....c...c.....",
            "..............",
            "...vvvvvvvv...",
            ".vv11G221g1vv.",
            ".l22111G11221.",
            ".lLv222222vll.",
            ".lLLlllllllv..",
            "..lLllllllv...",
            "..llllllllv...",
            "...llllllv....",
            "....vvvvv.....",
            "..............");
        Item("urchin_roll", With(('1', "ffffff"), ('2', "f2ecdc"), ('3', "2c5c34"), ('4', "f8a838"), ('5', "d4702c")),
            "..............",
            "..............",
            "..............",
            "...44....44...",
            "..4554..4554..",
            "..1111..1111..",
            "..3333..3333..",
            "..3333..3333..",
            "..2222..2222..",
            ".zWWWWWWWWWWz.",
            ".wwwwwwwwwwww.",
            "..vvv....vvv..",
            "..............",
            "..............");
        Item("pearl_ring", With(('1', "ffffff"), ('2', "f4e4f0"), ('3', "c4a8cc")),
            "..............",
            "......22......",
            ".....2112.....",
            ".....2123.....",
            "......33......",
            ".....yyyy.....",
            "....yY..yy....",
            "...yY....yy...",
            "...y......y...",
            "...y......u...",
            "...yy....uu...",
            "....yy..uu....",
            ".....uuuu.....",
            "..............");
        Pair("flippers", With(('1', "5cd4c8"), ('2', "2c9ca4"), ('3', "1c6474"), ('4', "3a2434"), ('5', "aef4e4")),
        [
            "444.....",
            "4444....",
            "12224...",
            "122224..",
            "1222223.",
            "15151513",
            "12121213",
            "12121213",
            "33.33.33",
        ]);
    }

    // A copper diving helmet with a window for the face, drawn for each way a farmer can look.
    private static Canvas Helmet(int window, bool up)
    {
        Canvas c = New(16, 20);
        Ramp copper = new("8c4c30", "cc7c44", "f4b46c");
        Ramp brass = new("a86c20", "e8b434", "fce678");
        c.Ball(8, 10.8f, 5.8f, 6f, copper).Rect(3, 16, 10, 2, brass.Mid).Rect(3, 16, 10, 1, brass.Light).Rect(3, 18, 10, 1, brass.Dark).Rect(7, 3, 2, 2, brass.Mid).Px(7, 3, brass.Light);

        if (up)
        {
            c.Rect(7, 8, 2, 7, brass.Mid).Px(4, 9, brass.Light).Px(11, 9, brass.Light).Px(4, 13, brass.Dark).Px(11, 13, brass.Dark);
            return c.Outline(0.76f);
        }

        c.Ellipse(window, 11.5f, 4.3f, 4.3f, brass.Mid).Px(window - 3, 8, brass.Light).Outline(0.76f);

        // The glass is cut out after the outline, so the face shows through it.
        for (int y = 7; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float dx = x + 0.5f - window;
                float dy = y + 0.5f - 11.5f;

                if ((dx * dx) + (dy * dy) <= 10)
                {
                    c.Clear(x, y);
                    c.Px(x, y, Rgba.Hex("aee4f4", 40));
                }
            }
        }

        return c.Px(window - 2, 9, "ffffff").Px(window - 1, 9, Rgba.Hex("ffffff", 150));
    }

    private static void Landscaping()
    {
        Ramp leaf = new("2c6a34", "3c8c44", "5cb45c");
        Ramp rock = new("6c6670", "9c96a0", "c4bec8");
        Ramp clay = new("8c4c34", "b8744c", "d89c6c");

        // A flat tile is drawn as ground, and its icon is the same tile with the corners knocked off.
        void Flat(string name, Func<Canvas> draw)
        {
            Canvas tile = draw();
            Add(name, tile);
            Canvas icon = New(16, 16).Blit(tile, 0, 0);

            foreach ((int x, int y) in new[] { (0, 0), (1, 0), (0, 1), (15, 0), (14, 0), (15, 1), (0, 15), (1, 15), (0, 14), (15, 15), (14, 15), (15, 14) })
            {
                icon.Clear(x, y);
            }

            Add("item_" + name, icon.Outline());
        }

        // A standing piece's icon is a crop of its picture.
        void Standing(string name, Canvas sprite, int top)
        {
            Add(name, sprite);
            Add("item_" + name, New(16, 16).Blit(sprite, 0, -top).Outline());
        }

        int Hash(int x, int y, int salt)
            => (((x * 73856093) ^ (y * 19349663) ^ (salt * 83492791)) & 0x7fffffff) % 100;

        Flat("gravel_path", () =>
        {
            Canvas c = New(16, 16).Rect(0, 0, 16, 16, "b4a68c");

            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    int roll = Hash(x, y, 1);
                    c.Px(x, y, roll < 18 ? "d2c6aa" : roll < 36 ? "9a8c74" : roll < 42 ? "e8dcc0" : roll < 48 ? "7c705c" : "b4a68c");
                }
            }

            return c;
        });

        Flat("plank_path", () =>
        {
            Canvas c = New(16, 16);

            for (int row = 0; row < 4; row++)
            {
                string tone = row % 2 == 0 ? "b8804c" : "a87442";
                c.Rect(0, row * 4, 16, 4, tone).Rect(0, row * 4, 16, 1, "d4a468").Rect(0, (row * 4) + 3, 16, 1, "6e4030");
                c.Px(row % 2 == 0 ? 3 : 11, (row * 4) + 1, "6e4030").Px(row % 2 == 0 ? 3 : 11, (row * 4) + 2, "e8c088");
                c.Rect(row % 2 == 0 ? 9 : 5, row * 4, 1, 4, "7c4c30");
            }

            return c;
        });

        Flat("brick_path", () =>
        {
            Canvas c = New(16, 16).Rect(0, 0, 16, 16, "c8bca8");

            for (int row = 0; row < 4; row++)
            {
                for (int column = -1; column < 3; column++)
                {
                    int x = (column * 8) + (row % 2 == 0 ? 0 : 4);
                    string tone = Hash(column, row, 2) < 50 ? "a8483c" : "b85c48";
                    c.Rect(x + 1, (row * 4) + 1, 7, 3, tone).Rect(x + 1, (row * 4) + 1, 7, 1, "d07860").Rect(x + 1, (row * 4) + 3, 7, 1, "7c2c2c");
                }
            }

            return c.Rect(0, 0, 1, 16, "c8bca8").Rect(15, 0, 1, 16, "c8bca8");
        });

        Flat("mossy_path", () =>
        {
            Canvas c = PathStone();
            c.Rect(0, 0, 16, 16, "5c8c4c");
            (int X, int Y, int W, int H)[] stones = [(1, 1, 8, 6), (10, 3, 5, 5), (2, 9, 5, 5), (8, 9, 7, 6)];

            foreach ((int x, int y, int w, int h) in stones)
            {
                c.Rect(x + 1, y, w - 2, h, "a4a498").Rect(x, y + 1, w, h - 2, "a4a498").Rect(x + 1, y, w - 2, 1, "c4c4b4").Rect(x + 1, y + h - 1, w - 2, 1, "6c7468");

                for (int moss = 0; moss < 6; moss++)
                {
                    c.Px(x + (Hash(x, y, moss) % w), y + (Hash(y, x, moss + 9) % h), moss % 2 == 0 ? "4c8c3c" : "78b45c");
                }
            }

            return c;
        });

        Flat("picnic_blanket", () =>
        {
            Canvas c = New(16, 16).Rect(1, 1, 14, 14, "f4ecd8");

            for (int y = 1; y < 15; y++)
            {
                for (int x = 1; x < 15; x++)
                {
                    bool red = (((x - 1) / 3) + ((y - 1) / 3)) % 2 == 0;
                    c.Px(x, y, red ? "d8444c" : "f4ecd8");
                }
            }

            c.Rect(1, 1, 14, 1, "a8303c").Rect(1, 14, 14, 1, "a8303c").Rect(1, 1, 1, 14, "a8303c").Rect(14, 1, 1, 14, "a8303c");

            foreach ((int x, int y) in new[] { (0, 4), (0, 8), (0, 12), (15, 4), (15, 8), (15, 12) })
            {
                c.Px(x, y, "e8d8b0");
            }

            return c;
        });

        Canvas Hedge(bool flowers)
        {
            Canvas c = New(16, 16);
            c.Ball(8, 9.5f, 7.2f, 5.8f, leaf).Ball(5, 8, 3.5f, 3.2f, leaf).Ball(11, 8, 3.5f, 3.2f, leaf);

            foreach ((int x, int y) in new[] { (4, 7), (8, 6), (12, 8), (6, 11), (10, 11), (3, 10), (13, 11) })
            {
                c.Px(x, y, flowers ? (x % 2 == 0 ? "f8c8d8" : "fcec70") : "2c6a34");
            }

            return c.Outline();
        }

        Standing("hedge", Hedge(false), 0);
        Standing("flowering_hedge", Hedge(true), 0);

        Canvas topiary = New(16, 24);
        topiary.Box(4, 19, 8, 4, clay).Rect(3, 19, 10, 1, clay.Light).Rect(7, 15, 2, 4, "6e4030");
        topiary.Ball(8, 11.5f, 5.2f, 4.2f, leaf).Ball(8, 5, 3.4f, 3.4f, leaf).Px(7, 9, "78d078").Px(9, 12, "78d078").Px(7, 4, "78d078");
        Standing("topiary", topiary.Outline(), 6);

        Canvas wall = New(16, 16);

        for (int row = 0; row < 3; row++)
        {
            for (int column = -1; column < 2; column++)
            {
                int x = (column * 8) + (row % 2 == 0 ? 0 : 4);
                wall.Rect(x + 1, 5 + (row * 4), 7, 3, Hash(column, row, 3) < 50 ? "9c96a0" : "b0aab4").Rect(x + 1, 5 + (row * 4), 7, 1, "c4bec8").Rect(x + 1, 7 + (row * 4), 7, 1, "6c6670");
            }
        }

        wall.Rect(0, 3, 16, 2, "b0aab4").Rect(0, 3, 16, 1, "d0cad4").Rect(0, 4, 16, 1, "6c6670");
        Standing("stone_wall", wall.Outline(), 0);

        Standing("iron_fence", IronFence(10), 0);
        for (int mask = 0; mask < 16; mask++)
        {
            Add("iron_fence_" + mask, IronFence(mask));
        }

        Canvas lantern = New(16, 24);
        Part(lantern, l => l.Box(4, 20, 8, 3, rock).Rect(6, 12, 4, 8, rock.Mid).Rect(6, 12, 1, 8, rock.Light));
        Part(lantern, l => l.Box(3, 6, 10, 7, rock).Rect(5, 8, 6, 3, "f8d860").Rect(5, 8, 6, 1, "fff0a0").Rect(8, 8, 1, 3, rock.Dark));
        Part(lantern, l => l.Poly(rock.Mid, (1, 6), (8, 1), (15, 6)).Rect(1, 6, 14, 1, rock.Light).Px(8, 0, rock.Dark));
        Standing("stone_lantern", lantern, 4);

        Canvas arch = New(16, 24);
        Part(arch, l => l.Rect(0, 8, 3, 15, Wood.Mid).Rect(0, 8, 1, 15, Wood.Light).Rect(13, 8, 3, 15, Wood.Mid).Rect(13, 8, 1, 15, Wood.Light));
        Part(arch, l => l.Rect(0, 4, 16, 4, Wood.Mid).Rect(1, 3, 14, 1, Wood.Mid).Rect(3, 2, 10, 1, Wood.Mid).Rect(0, 4, 16, 1, Wood.Light));
        Part(arch, l =>
        {
            foreach ((int x, int y) in new[] { (1, 6), (3, 4), (6, 3), (9, 3), (12, 4), (14, 6), (0, 11), (2, 15), (14, 11), (13, 16), (5, 5), (11, 6) })
            {
                l.Rect(x, y, 2, 2, leaf.Mid).Px(x, y, leaf.Light);
            }

            foreach ((int x, int y) in new[] { (2, 5), (8, 3), (13, 5), (1, 13), (14, 14) })
            {
                l.Px(x, y, x % 2 == 0 ? "f8c8d8" : "fcec70");
            }
        });
        Standing("garden_arch", arch, 4);

        Canvas sundial = New(16, 16);
        Part(sundial, l => l.Box(5, 9, 6, 5, rock).Rect(4, 13, 8, 2, rock.Dark));
        Part(sundial, l => l.Ellipse(8, 8, 6.4f, 2.8f, rock.Light).Ellipse(8, 8, 5.2f, 2f, rock.Mid).Poly("b88a28", (8, 8), (8, 3), (11, 8)).Px(5, 8, rock.Dark).Px(11, 9, rock.Dark).Px(8, 10, rock.Dark));
        Standing("sundial", sundial, 0);

        Canvas lights = New(16, 24);
        Part(lights, l => l.Rect(1, 6, 2, 17, Wood.Mid).Rect(1, 6, 1, 17, Wood.Light).Rect(13, 6, 2, 17, Wood.Mid).Rect(13, 6, 1, 17, Wood.Light));
        lights.Line(2, 6, 4, 9, "3c3c48").Line(4, 9, 8, 10, "3c3c48").Line(8, 10, 12, 9, "3c3c48").Line(12, 9, 14, 6, "3c3c48");
        string[] bulbs = ["e84850", "fcd848", "58c860", "58a8f0", "e84850", "fcd848"];

        for (int index = 0; index < bulbs.Length; index++)
        {
            (int x, int y) = index switch { 0 => (3, 8), 1 => (5, 10), 2 => (8, 11), 3 => (11, 10), 4 => (13, 8), _ => (8, 12) };
            lights.Rect(x, y, 2, 2, bulbs[index]).Px(x, y, "ffffff");
        }

        Standing("string_lights", lights, 4);
    }

    private static void Pottery()
    {
        Ramp clay = new("8c5c3c", "b8845c", "dca87c");
        Ramp kaolin = new("a8a4a0", "dcd8d0", "f8f6f0");
        Ramp bisque = new("b8a488", "e4d8c0", "faf4e4");

        void Standing(string name, Canvas sprite, int top)
        {
            Add(name, sprite);
            Add("item_" + name, New(16, 16).Blit(sprite, 0, -top).Outline());
        }

        Add("item_clay", New(16, 16).Ball(8, 9, 5.6f, 4.4f, clay).Ball(5.5f, 6.5f, 2.6f, 2f, clay).Px(10, 8, "dca87c").Px(6, 11, "8c5c3c").Outline());
        Add("item_kaolin", New(16, 16).Ball(8, 9, 5.6f, 4.4f, kaolin).Ball(10.5f, 6.5f, 2.6f, 2f, kaolin).Px(6, 8, "ffffff").Px(9, 11, "a8a4a0").Outline());

        Canvas wheel = New(16, 32);
        Part(wheel, l => l.Rect(2, 18, 2, 14, Wood.Mid).Rect(12, 18, 2, 14, Wood.Mid).Rect(2, 18, 1, 14, Wood.Light).Rect(13, 18, 1, 14, Wood.Dark));
        Part(wheel, l => l.Box(1, 16, 14, 3, PaleWood));
        Part(wheel, l => l.Rect(7, 21, 2, 8, Iron.Mid).Rect(7, 21, 1, 8, Iron.Light));
        Part(wheel, l => l.Ellipse(8, 28, 6.4f, 1.8f, Wood.Mid).Ellipse(8, 27.5f, 5.6f, 1.3f, Wood.Light));
        Part(wheel, l => l.Ellipse(8, 14.5f, 4.2f, 1.6f, clay.Mid).Ball(8, 10, 3.2f, 4f, clay));
        wheel.Px(7, 8, "dca87c").Px(7, 9, "dca87c").Rect(5, 12, 6, 1, "8c5c3c");
        Add("potters_wheel", wheel);
        Add("item_potters_wheel", New(16, 16).Blit(wheel, 0, -6).Outline());

        Canvas pot = New(16, 16);
        Part(pot, l => l.Poly(bisque.Mid, (3, 6), (13, 6), (11, 14), (5, 14)).Rect(3, 6, 10, 1, bisque.Light).Rect(4, 9, 1, 4, bisque.Light).Rect(11, 9, 1, 5, bisque.Dark).Rect(5, 13, 6, 1, bisque.Dark));
        Part(pot, l => l.Rect(2, 4, 12, 3, bisque.Mid).Rect(2, 4, 12, 1, bisque.Light).Rect(2, 6, 12, 1, bisque.Dark));
        pot.Rect(4, 4, 8, 1, "5c4428");
        pot.Rect(4, 9, 8, 1, bisque.Dark).Px(6, 11, bisque.Dark).Px(9, 11, bisque.Dark);
        Standing("clay_pot", pot, 0);

        Canvas urn = New(16, 24);
        Part(urn, l => l.Ellipse(8, 21.5f, 4.4f, 2f, bisque.Dark).Rect(4, 21, 8, 2, bisque.Dark));
        Part(urn, l => l.Ball(8, 15, 6.4f, 6.6f, bisque));
        Part(urn, l => l.Rect(6, 6, 4, 4, bisque.Mid).Rect(6, 6, 1, 4, bisque.Light).Rect(5, 4, 6, 2, bisque.Mid).Rect(5, 4, 6, 1, bisque.Light));
        Part(urn, l => l.Rect(1, 11, 2, 6, bisque.Mid).Rect(13, 11, 2, 6, bisque.Dark));
        urn.Rect(3, 13, 10, 1, bisque.Dark).Rect(3, 17, 10, 1, bisque.Dark).Px(6, 15, bisque.Dark).Px(9, 15, bisque.Dark).Px(7, 5, "5c4428").Px(8, 5, "5c4428");
        Standing("garden_urn", urn, 6);

        Canvas tile = New(16, 16).Rect(0, 0, 16, 16, "b8643c");

        foreach ((int x, int y) in new[] { (0, 0), (8, 0), (0, 8), (8, 8) })
        {
            tile.Rect(x + 1, y + 1, 6, 6, "d4784c").Rect(x + 1, y + 1, 6, 1, "e89464").Rect(x + 1, y + 1, 1, 6, "e89464").Rect(x + 6, y + 1, 1, 6, "bc6840").Rect(x + 1, y + 6, 6, 1, "bc6840").Px(x + 4, y + 4, "c06c44");
        }

        Add("terracotta_tile", tile);
        Canvas tileIcon = New(16, 16).Blit(tile, 0, 0);

        foreach ((int x, int y) in new[] { (0, 0), (1, 0), (0, 1), (15, 0), (14, 0), (15, 1), (0, 15), (1, 15), (0, 14), (15, 15), (14, 15), (15, 14) })
        {
            tileIcon.Clear(x, y);
        }

        Add("item_terracotta_tile", tileIcon.Outline());

        Canvas tea = New(16, 16);
        Part(tea, l => l.Ball(6.5f, 9, 4.6f, 3.8f, new Ramp("5c7ca8", "e8eef8", "ffffff")).Rect(5, 4, 3, 2, "e8eef8").Rect(6, 3, 1, 1, "5c7ca8").Poly("e8eef8", (10, 8), (14, 6), (14, 7), (11, 10)).Rect(2, 8, 2, 1, "e8eef8").Rect(2, 7, 1, 2, "e8eef8"));
        Part(tea, l => l.Rect(10, 11, 5, 3, "e8eef8").Rect(10, 11, 5, 1, "5c7ca8").Rect(11, 14, 3, 1, "9cb4d8"));
        tea.Rect(3, 9, 7, 1, "5c7ca8").Px(5, 6, "5c7ca8").Px(7, 11, "9cb4d8");
        Add("item_tea_set", tea);
    }

    private static void Birdlife()
    {
        string[] plain =
        [
            "................", "................", "................", "................",
            "......HHHH......", ".....HHHHHH.....", ".....HHHEHHKK...", ".....HHHHHHK....",
            "....BBHHHbbb....", "...BBBBBBbbbb...", "..WWWBBBBbbbb...", ".TWWWWWBBbbb....",
            "TTTWWWWBbbb.....", ".TT..WWbbb......", ".....L..L.......", ".....L..L.......",
        ];
        string[] crested =
        [
            "................", "......H.........", ".....HH.........", ".....HHHH.......",
            "......HHHH......", ".....HHHHHH.....", ".....HHHEHHKK...", ".....HHHHHHK....",
            "....BBHHHbbb....", "...BBBBBBbbbb...", "..WWWBBBBbbbb...", ".TWWWWWBBbbb....",
            "TTTWWWWBbbb.....", ".TT..WWbbb......", ".....L..L.......", ".....L..L.......",
        ];
        string[] hover =
        [
            "................", "................", "................", "................",
            "................", ".....HHH........", "....HHHEKKKKK...", "....HHHH........",
            "..WW.BBBb.......", ".WWWWBBBbb......", "..WWWBBbbb......", "...WBBBbb.......",
            "....TBBb........", ".....TT.........", "................", "................",
        ];
        string[] upright =
        [
            "................", "....H......H....", "....HH....HH....", "...HHHHHHHHHH...",
            "...HHFFHHFFHH...", "...HHFEHHEFHH...", "....HHHKKHHH....", "...WWHbbbbHWW...",
            "..WWBBbbbbBBWW..", "..WWBBbBbBBBWW..", "..WWBBbbbbBBWW..", "...WBBBBBBBBW...",
            "....BBBBBBBB....", ".....TT..TT.....", ".....LL..LL.....", "................",
        ];
        string[] runner =
        [
            "................", ".....H..........", "....HHH.........", "....HHHHH.......",
            "....HHHEHKKK....", ".....HHHHK......", "...BBBHHb.......", "..WBBBBBbbb.....",
            ".TWWWBBBbbb.....", "TTWWWWBBbb......", "TT...WBbb.......", ".......L.L......",
            ".......L.L......", ".......L.L......", "......LL.LL.....", "................",
        ];

        // Head, back, belly, wing, tail, beak, legs and a dark eye.
        void Bird(string id, string[] shape, string head, string back, string belly, string wing, string tail, string beak, string legs = "7c6c5c")
        {
            Dictionary<char, Rgba> palette = new() { ['H'] = head, ['B'] = back, ['b'] = belly, ['W'] = wing, ['T'] = tail, ['K'] = beak, ['L'] = legs, ['E'] = "1c1820", ['F'] = "f0e0c0" };
            Add("bird_" + id, New(16, 16).Stamp(0, 0, palette, shape).Outline(0.8f));
        }

        Bird("sparrow", plain, "8c5c34", "9c6c3c", "e8dcc0", "6c4424", "6c4424", "d8a860");
        Bird("robin", plain, "5c4c44", "7c6c5c", "e8783c", "5c4c44", "5c4c44", "e8c040");
        Bird("chickadee", plain, "2c2c34", "8c9098", "f0ece0", "6c7078", "6c7078", "2c2c34", "3c3c44");
        Bird("goldfinch", plain, "f8d838", "f0cc30", "f8e060", "2c2c2c", "2c2c2c", "e89060");
        Bird("cardinal", crested, "d82c34", "c8242c", "e04048", "a01c24", "a01c24", "f09838");
        Bird("blue_jay", crested, "4c7cd8", "3c68c0", "e8ecf4", "2c58a8", "2c58a8", "2c2c34", "3c3c44");
        Bird("bluebird", plain, "3c7ce0", "3c7ce0", "e8884c", "2c64c4", "2c64c4", "2c2c34", "3c3c44");
        Bird("hummingbird", hover, "2c9c58", "3cb060", "e8f0e0", "2c8048", "2c8048", "2c2c34");
        Bird("oriole", plain, "f89c1c", "f89c1c", "ffc44c", "2c2c2c", "f8a020", "8c8c94");
        Bird("waxwing", crested, "b08860", "a07c54", "c8a878", "8c8c98", "f0d030", "2c2c34", "3c3c44");
        Bird("woodpecker", crested, "e83c3c", "2c2c34", "e8e4d8", "2c2c34", "2c2c34", "6c6c6c", "5c5c64");
        Bird("snow_bunting", plain, "f4f4f4", "d8d0c0", "ffffff", "3c3c44", "3c3c44", "e8c060", "3c3c44");
        Bird("gull", plain, "f4f4f4", "f4f4f4", "ffffff", "9cacbc", "ffffff", "f0b830", "f08848");
        Bird("parrot", crested, "e83030", "e83030", "e8483c", "3c78e8", "3c78e8", "f0e0c0", "7c7c7c");
        Bird("roadrunner", runner, "7c5c3c", "6c5030", "d8c8a0", "5c4428", "5c4428", "d8a050", "d8a050");
        Bird("owl", upright, "8c6c44", "a07c4c", "e8dcc0", "7c5c3c", "7c5c3c", "e8b040", "d8a050");

        Add("item_feather", New(16, 16).Stamp(0, 0, With(('a', "e8ecf4"), ('c', "9cb4d0"), ('d', "5c7494")),
            "................", ".............aa.", "...........aaac.", "..........aaacc.", ".........aaacc..", "........aaacc...",
            ".......aaacc....", "......aaacc.....", ".....aaacc......", "....adcc........", "...d.d..........", "..d.............", "................", "................", "................", "................").Outline());
        Add("item_birdseed", New(16, 16).Rect(3, 6, 10, 8, "c89c58").Rect(3, 6, 10, 2, "e0b870").Rect(5, 3, 6, 3, "e0b870").Px(5, 9, "f4e4b0").Px(8, 10, "5c3c24").Px(10, 9, "f4e4b0").Px(7, 12, "5c3c24").Outline());

        Drawn("bird_feeder", c =>
        {
            c.Rect(7, 9, 2, 6, Wood.Mid).Rect(2, 8, 12, 2, PaleWood.Mid).Rect(2, 8, 12, 1, PaleWood.Light);
            c.Poly("c84c3c", (1, 5), (8, 1), (15, 5)).Rect(3, 5, 1, 3, Wood.Dark).Rect(12, 5, 1, 3, Wood.Dark).Px(5, 7, "f4e4b0").Px(9, 7, "f4e4b0");
        });
        Canvas feeder = New(16, 24);
        Part(feeder, l => l.Rect(7, 14, 2, 9, Wood.Mid).Rect(7, 14, 1, 9, Wood.Light).Rect(5, 22, 6, 1, Wood.Dark));
        Part(feeder, l => l.Rect(2, 12, 12, 2, PaleWood.Mid).Rect(2, 12, 12, 1, PaleWood.Light).Rect(4, 11, 1, 1, "f4e4b0").Rect(8, 11, 2, 1, "f4e4b0").Rect(11, 11, 1, 1, "5c3c24"));
        Part(feeder, l => l.Poly("c84c3c", (1, 8), (8, 3), (15, 8)).Rect(3, 8, 1, 4, Wood.Dark).Rect(12, 8, 1, 4, Wood.Dark).Line(2, 8, 8, 4, "e8705c"));
        Add("bird_feeder", feeder);

    }

    private static void SnowAndSand()
    {
        Rgba snow = Rgba.Hex("f4f8fc");
        Rgba shade = Rgba.Hex("c4d4e8");
        Rgba coal = Rgba.Hex("3c3448");
        Rgba carrot = Rgba.Hex("f08830");
        Rgba twig = Rgba.Hex("7c5030");
        Rgba sand = Rgba.Hex("e8c478");
        Rgba damp = Rgba.Hex("c89c58");
        Rgba grain = Rgba.Hex("a87c40");

        // A snowman goes up a ball at a time.
        Canvas Figure(int stage)
        {
            Canvas c = New(16, 24);
            c.Ellipse(8, 18.5f, 6.2f, 5, shade).Ellipse(7.5f, 17.8f, 5.4f, 4.2f, snow);

            if (stage >= 2)
            {
                c.Ellipse(8, 11.5f, 4.6f, 3.8f, shade).Ellipse(7.5f, 11, 3.8f, 3.1f, snow);
            }

            if (stage >= 3)
            {
                c.Ellipse(8, 6, 3.6f, 3.3f, shade).Ellipse(7.6f, 5.6f, 3, 2.7f, snow);
                c.Px(6, 5, coal).Px(9, 5, coal).Rect(8, 6, 3, 1, carrot).Px(8, 11, coal).Px(8, 13, coal);
                c.Line(3, 11, 0, 8, twig).Line(12, 11, 15, 8, twig);
            }

            return c.Outline(0.8f);
        }

        // A castle goes up from a heap to walls to towers with a flag.
        Canvas Castle(int stage)
        {
            Canvas c = New(16, 24);
            c.Ellipse(8, 21, 7, 2.6f, damp).Ellipse(8, 20.4f, 6, 2, sand);

            if (stage >= 2)
            {
                c.Rect(3, 16, 10, 5, sand).Rect(3, 20, 10, 1, damp).Rect(3, 15, 2, 1, sand).Rect(7, 15, 2, 1, sand).Rect(11, 15, 2, 1, sand).Rect(7, 18, 2, 3, grain);
            }

            if (stage >= 3)
            {
                c.Rect(2, 11, 3, 10, sand).Rect(11, 11, 3, 10, sand).Rect(2, 10, 1, 1, sand).Rect(4, 10, 1, 1, sand).Rect(11, 10, 1, 1, sand).Rect(13, 10, 1, 1, sand);
                c.Rect(4, 12, 1, 9, damp).Rect(13, 12, 1, 9, damp).Px(3, 14, grain).Px(12, 14, grain).Rect(7, 7, 1, 8, twig).Rect(8, 7, 4, 3, "e84850");
            }

            return c.Outline();
        }

        for (int stage = 1; stage <= 3; stage++)
        {
            Add("snow_figure_" + stage, Figure(stage));
            Add("sand_castle_" + stage, Castle(stage));
        }

        Add("item_snowball", New(16, 16).Ellipse(8, 9, 5, 4.6f, shade).Ellipse(7.4f, 8.4f, 4, 3.6f, snow).Px(5, 7, "ffffff").Outline(0.8f));
        Add("item_wet_sand", New(16, 16).Ellipse(8, 11, 6, 3.4f, damp).Ellipse(7.6f, 9.6f, 4, 3, sand).Px(5, 11, grain).Px(10, 10, grain).Px(8, 8, grain).Outline());
        Add("fx_snow", New(6, 6).Ellipse(3, 3, 2.6f, 2.6f, shade).Ellipse(2.8f, 2.8f, 1.8f, 1.8f, snow));
        Add("fx_sand", New(5, 5).Ellipse(2.5f, 2.5f, 2.2f, 2.2f, damp).Ellipse(2.3f, 2.3f, 1.3f, 1.3f, sand));
    }

    private static void Books()
    {
        Canvas Volume(string cover, string spine, string pages, string mark)
        {
            Canvas c = New(16, 16);
            c.Rect(3, 3, 10, 11, cover).Rect(3, 3, 2, 11, spine).Rect(5, 12, 8, 1, pages).Rect(7, 5, 4, 1, mark).Rect(8, 7, 2, 2, mark);
            return c.Outline();
        }

        Add("icon_book", Volume("a8343c", "7c2430", "f4ecd8", "f0c638"));
        Add("icon_book_lost", Volume("5c5468", "3c3448", "8c8498", "78708c"));
    }

    private static void Rosette()
    {
        Canvas Ribbon()
        {
            Canvas c = New(16, 16);
            c.Poly("2c4a8a", (5, 8), (3, 15), (6, 13), (8, 15), (8, 9)).Poly("3e7ac2", (11, 8), (13, 15), (10, 13), (8, 15), (8, 9));
            c.Ellipse(8, 6, 5.5f, 5.5f, "cc463c");
            c.Ellipse(8, 6, 3.5f, 3.5f, Gold.Mid).Px(7, 5, Gold.Light).Px(8, 5, Gold.Light).Px(9, 8, Gold.Dark);
            return c.Outline();
        }

        Add("show_rosette", Ribbon());
        Add("item_show_rosette", Ribbon());
    }

    private static void Pedestal()
    {
        Canvas stand = New(16, 24);
        stand.Ellipse(8, 22, 7, 1.5f, Rgba.Hex("000000", 60));
        Part(stand, l => l.Box(3, 19, 10, 4, Stone));
        Part(stand, l => l.Rect(5, 12, 6, 7, Stone.Mid).Rect(5, 12, 1, 7, Stone.Light).Rect(10, 12, 1, 7, Stone.Dark));
        Part(stand, l => l.Box(2, 9, 12, 4, Stone));
        Part(stand, l => l.Rect(4, 9, 8, 1, "a8343c").Rect(4, 10, 8, 1, "7c2430"));
        Add("pedestal", stand);
        Drawn("pedestal", c =>
        {
            c.Box(4, 11, 8, 4, Stone).Rect(6, 7, 4, 4, Stone.Mid).Rect(6, 7, 1, 4, Stone.Light);
            c.Box(3, 3, 10, 4, Stone).Rect(5, 3, 6, 1, "a8343c");
        });
    }

    private static void Racing()
    {
        Canvas post = New(16, 24);
        Part(post, l => l.Rect(7, 4, 2, 19, Wood.Mid).Rect(7, 4, 1, 19, Wood.Light).Rect(5, 21, 6, 2, Stone.Mid));
        Part(post, l =>
        {
            l.Rect(9, 4, 6, 6, "f4ecd8");
            for (int cell = 0; cell < 9; cell += 2)
            {
                l.Rect(9 + (cell % 3 * 2), 4 + (cell / 3 * 2), 2, 2, "2c2430");
            }
        });
        Part(post, l => l.Ellipse(8, 3, 2, 2, Gold.Mid).Px(7, 2, Gold.Light));
        post.Px(4, 22, "6aaa45").Px(12, 22, "6aaa45");
        Add("race_post", post);
        Drawn("race_post", c =>
        {
            c.Rect(4, 2, 2, 12, Wood.Mid).Rect(4, 2, 1, 12, Wood.Light).Rect(2, 13, 6, 2, Stone.Mid);
            c.Rect(6, 3, 8, 6, "f4ecd8").Rect(6, 3, 2, 2, "2c2430").Rect(10, 3, 2, 2, "2c2430").Rect(8, 5, 2, 2, "2c2430").Rect(12, 5, 2, 2, "2c2430").Rect(6, 7, 2, 2, "2c2430").Rect(10, 7, 2, 2, "2c2430");
        });

        Canvas flag = New(16, 24);
        flag.Ellipse(8, 22, 5, 1.5f, Rgba.Hex("000000", 60));
        Part(flag, l => l.Rect(6, 5, 2, 17, PaleWood.Mid).Rect(6, 5, 1, 17, PaleWood.Light));
        Part(flag, l => l.Poly("cc463c", (8, 5), (15, 8), (8, 12)).Line(8, 6, 13, 8, "ee7a60").Line(8, 11, 12, 10, "98202c"));
        Part(flag, l => l.Ellipse(7, 4, 1.5f, 1.5f, Gold.Mid));
        Add("race_flag", flag);

        Canvas Cup()
        {
            Canvas c = New(16, 16);
            c.Poly(Gold.Mid, (4, 2), (12, 2), (11, 7), (9, 9), (7, 9), (5, 7)).Rect(4, 2, 8, 1, Gold.Light).Rect(5, 3, 1, 4, Gold.Light);
            c.Line(4, 3, 2, 4, Gold.Mid).Line(2, 4, 4, 6, Gold.Mid).Line(11, 3, 13, 4, Gold.Dark).Line(13, 4, 11, 6, Gold.Dark);
            c.Rect(7, 9, 2, 2, Gold.Dark).Rect(5, 11, 6, 1, Gold.Mid).Rect(4, 12, 8, 3, Wood.Mid).Rect(4, 12, 8, 1, Wood.Light).Rect(6, 13, 4, 1, Gold.Light);
            return c.Outline();
        }

        Add("racing_trophy", Cup());
        Add("item_racing_trophy", Cup());

        Canvas arrow = New(11, 11);
        arrow.Rect(1, 4, 5, 3, Gold.Mid).Poly(Gold.Mid, (5, 1), (10, 5), (5, 10)).Rect(1, 4, 5, 1, Gold.Light);
        Add("dash_arrow", arrow.Outline());
    }

    private static void Reef()
    {
        Add("seabed0", Seabed("seabed0", "8cb8a0", "76a494", "a8cca8", false));
        Add("seabed1", Seabed("seabed1", "8cb8a0", "76a494", "a8cca8", true));
        Add("seabed_sand", Seabed("seabed_sand", "ccd4a8", "b4c098", "e0e4bc", false));
        Add("chasm", Chasm());
        Add("vent0", Vent(0));
        Add("vent1", Vent(1));
        Add("bubbles0", Bubbles(0));
        Add("bubbles1", Bubbles(1));
        Add("anchor_line", AnchorLine());

        Add("reef_rock", ReefRock());
        Add("coral_red", BranchCoral());
        Add("coral_gold", BrainCoral());
        Add("coral_fan", FanCoral());
        Add("giant_clam", GiantClam());
        Add("kelp", KelpStand());
        Add("dive_raft", DiveRaft());
        Add("wreck", Wreck());

        Add("enemy_jellyfish", Frames(16, 16, Jellyfish));
        Add("enemy_moray", Frames(24, 16, Moray));
        Add("enemy_shark", Frames(32, 20, Shark));

        Wild("angelfish", With(('1', "fce678"), ('2', "e8b434"), ('3', "3a2434"), ('4', "ffffff")),
            [
                "......2.........",
                ".....213........",
                "....41313...2...",
                "...3113131.22...",
                "..4k131311322...",
                "...3113131.22...",
                "....41313...2...",
                ".....213........",
                "......2.........",
            ],
            [
                ".......2........",
                ".....213........",
                "....41313..2....",
                "...3113131.22...",
                "..4k13131132....",
                "...3113131.22...",
                "....41313..2....",
                ".....213........",
                ".......2........",
            ]);
        Wild("bluetang", With(('1', "5ca4f0"), ('2', "2c64c4"), ('3', "1c2c64"), ('4', "fce678"), ('k', "1c101c")),
            [
                ".....3333.......",
                "...22111122..4..",
                "..2k113311122444",
                "..2111133311244.",
                "..21111111112444",
                "...221111122..4.",
                ".....2222.......",
            ],
            [
                ".....3333.......",
                "...22111122.4...",
                "..2k11331112244.",
                "..2111133311244.",
                "..2111111111244.",
                "...22111112244..",
                ".....2222...4...",
            ]);
        Wild("seahorse", With(('1', "fcc060"), ('2', "ee8040"), ('3', "b04c28"), ('k', "1c101c")),
            [
                ".......3.3......",
                "......2222......",
                ".....2k122......",
                "...222.122......",
                ".........122....",
                "........11223...",
                ".......111223...",
                ".......11122....",
                "........122.....",
                ".......22.......",
                ".......2..22....",
                ".......22..2....",
                "........2222....",
            ],
            [
                "......3.3.......",
                ".....2222.......",
                "....2k122.......",
                "..222.122.......",
                "........122.....",
                ".......11223....",
                ".......111223...",
                ".......11122....",
                "........122.....",
                ".......22.......",
                "......22........",
                "......2..22.....",
                ".......222......",
            ]);
        Wild("turtle", With(('1', "9ccc6c"), ('2', "5c8c4c"), ('3', "8c6c3c"), ('4', "b89454"), ('5', "5c4428"), ('k', "1c101c")),
            [
                "..........11....",
                "......35533.....",
                "..11.3443443....",
                ".1k113543534511.",
                ".1111344344351..",
                "..1..55555555...",
                ".....12....12...",
                "....12......12..",
            ],
            [
                "................",
                "......35533.....",
                "..11.3443443....",
                ".1k113543534511.",
                ".11113443443511.",
                "..1..55555555...",
                "......12..12....",
                "......11...11...",
            ]);

        Canvas down = Helmet(8, false);
        Canvas left = Helmet(6, false);
        Canvas back = Helmet(8, true);
        Canvas sheet = New(64, 20);
        sheet.Blit(down, 0, 0).Blit(left, 16, 0).Blit(left.Flip(), 32, 0).Blit(back, 48, 0);
        Add("hat_diving_helmet", sheet);
        Drawn("diving_helmet", c =>
        {
            Ramp copper = new("8c4c30", "cc7c44", "f4b46c");
            Part(c, l => l.Ball(8, 8, 6, 6, copper).Rect(3, 12, 10, 2, Gold.Mid).Rect(3, 12, 10, 1, Gold.Light).Rect(2, 14, 12, 1, Gold.Dark).Rect(7, 0, 2, 2, Gold.Mid), 0.65f);
            c.Ellipse(8, 8, 3.6f, 3.6f, Gold.Mid).Ellipse(8, 8, 2.4f, 2.4f, "4c9cc4").Px(7, 7, "ffffff").Px(6, 8, "aee4f4");
        });

        SeaGoods();

        Canvas lamp = New(16, 24);
        Part(lamp, l => l.Rect(4, 20, 8, 3, "8c4c30").Rect(4, 20, 8, 1, "cc7c44"), 0.65f);
        Part(lamp, l => l.Ellipse(8, 13, 5.5f, 7, "9460c4").Ellipse(8, 13, 3.6f, 5, "fcb4ec").Ellipse(8, 12, 1.8f, 2.6f, "ffffff"), 0.6f);
        Part(lamp, l => l.Rect(5, 4, 6, 3, "cc7c44").Rect(7, 2, 2, 2, "f4b46c"), 0.65f);
        Add("jelly_lamp", lamp);
        Drawn("jelly_lamp", c =>
        {
            Part(c, l => l.Rect(4, 13, 8, 2, "cc7c44").Rect(5, 2, 6, 2, "cc7c44"), 0.65f);
            Part(c, l => l.Ellipse(8, 8.5f, 4.5f, 5, "9460c4").Ellipse(8, 8.5f, 3, 3.6f, "fcb4ec").Ellipse(8, 8, 1.4f, 2, "ffffff"), 0.6f);
        });

        Canvas wheel = New(16, 24);
        Part(wheel, l => l.Rect(7, 12, 3, 11, Wood.Mid).Rect(4, 21, 9, 2, Wood.Dark), 0.65f);
        Helm(wheel, 8, 10);
        Add("ships_wheel", wheel);
        Drawn("ships_wheel", c => Helm(c, 8, 8));
    }

    private static void Helm(Canvas c, int x, int y)
    {
        Part(c, l => l.Line(x - 7, y, x + 7, y, Wood.Light).Line(x, y - 7, x, y + 7, Wood.Light).Line(x - 5, y - 5, x + 5, y + 5, Wood.Mid).Line(x + 5, y - 5, x - 5, y + 5, Wood.Mid), 0.65f);

        for (int step = 0; step < 48; step++)
        {
            float angle = MathF.Tau * step / 48;
            c.Px(x + (int)MathF.Round(MathF.Cos(angle) * 5), y + (int)MathF.Round(MathF.Sin(angle) * 5), step is > 24 and < 42 ? Wood.Light : Wood.Dark);
        }

        c.Rect(x - 1, y - 1, 3, 3, Gold.Mid).Px(x - 1, y - 1, Gold.Light);
    }
}

// The volcano east of Gull Isle: its ash, cliffs and lava, what stands and prowls there and what is made of it.
static partial class Art
{
    private static Canvas Ash(string name, bool strewn)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "6e5c5e");
        Mottle(c, rng, "6e5c5e", 0.09f, 4);
        Speckle(c, rng, "625054", 26);
        Speckle(c, rng, "7c6a68", 18);
        Speckle(c, rng, "52424a", 5);

        if (strewn)
        {
            c.Wrap(4, 5, "403440");
            c.Wrap(5, 5, "544650");
            c.Wrap(11, 11, "403440");
            c.Wrap(11, 10, "968280");
            c.Wrap(8, 13, "d8c45c");
        }

        return c;
    }

    // Seen from above, a cliff is a jumble of dark facets.
    private static Canvas Cliff()
    {
        Random rng = Seeded("crag");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "3a262e");
        Patches(c, rng, "3a262e", 0.07f, 2);
        Speckle(c, rng, "4c3440", 18);
        Chips(c, rng, "5c404a", "4c3440", "281822", 4);
        return c;
    }

    private static Canvas CliffFace() => RockFace(Cliff(), "crag_face", new Ramp("2e1c26", "4c343e", "80606a"), "3a2630", "a07c88");

    // Slow bright rivers under a skin of darker crust.
    private static Canvas Molten(string name, int frame)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "e4581c");
        Speckle(c, rng, "d04414", 24);
        Speckle(c, rng, "f47824", 20);

        foreach ((int x, int y) in new[] { (2, 2), (10, 6), (4, 11) })
        {
            c.Wrap(x + frame, y, "a82c14");
            c.Wrap(x + frame + 1, y, "8c2414");
            c.Wrap(x + frame + 2, y, "a82c14");
            c.Wrap(x + frame + 1, y + 1, "a82c14");
        }

        foreach ((int x, int y) in new[] { (7, 3), (13, 12), (1, 8), (8, 14) })
        {
            c.Wrap(x - frame, y, "fcc030");
            c.Wrap(x - frame + 1, y, "fcec80");
            c.Wrap(x - frame + 2, y, "fcc030");
            c.Wrap(x - frame + 3, y - 1, "fc9c28");
        }

        return c;
    }

    private static Canvas Cooled(string name, bool glowing)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "3c3648");
        Mottle(c, rng, "3c3648", 0.1f, 3);
        Speckle(c, rng, "342e40", 24);
        Speckle(c, rng, "484256", 14);

        foreach ((int x0, int y0, int x1, int y1) in new[] { (0, 5, 5, 4), (5, 4, 8, 0), (5, 4, 7, 10), (7, 10, 15, 9), (7, 10, 4, 15), (11, 0, 12, 9) })
        {
            c.Line(x0, y0, x1, y1, "221c2c");
            c.Line(x0, y0 + 1, x1, y1 + 1, "5c5468");
        }

        if (glowing)
        {
            c.Px(6, 7, "c85420").Px(6, 8, "a83c18").Px(13, 9, "c85420");
        }

        return c;
    }

    // Boulders and a toppled column heaped across the causeway.
    private static Canvas CraterPath()
    {
        Canvas c = New(32, 44);
        Ramp rock = new("2c2030", "524050", "7c6870");
        Part(c, l => l.Ball(15, 12, 9, 8, rock), 0.65f);
        Part(c, l => l.Ball(9, 23, 8, 8, rock), 0.65f);
        Part(c, l => l.Ball(22, 24, 9, 9, rock), 0.65f);
        Part(c, l => l.Poly("443442", (3, 30), (26, 20), (30, 27), (7, 38)).Line(4, 31, 26, 21, "7c6870"), 0.65f);
        Part(c, l => l.Ball(11, 35, 8, 7.5f, rock), 0.65f);
        Part(c, l => l.Ball(23, 37, 6.5f, 6, rock), 0.65f);

        foreach ((int x, int y) in new[] { (13, 9), (21, 21), (8, 33), (24, 36), (7, 21) })
        {
            c.Px(x, y, "fc9c28").Px(x + 1, y + 1, "e4581c");
        }

        return c;
    }

    // A vent in the ground that smokes and glows.
    private static Canvas Fumarole()
    {
        Canvas c = New(16, 24);
        Ramp rock = new("2c2030", "524050", "7c6870");
        Part(c, l => l.Poly(rock.Mid, (1, 22), (5, 13), (11, 13), (15, 22), (12, 23), (4, 23)).Line(5, 14, 2, 21, rock.Light).Line(11, 14, 14, 21, rock.Dark), 0.65f);
        c.Ellipse(8, 13.5f, 3.2f, 1.6f, "fc9c28").Ellipse(8, 13.5f, 1.8f, 0.9f, "fcec80").Px(6, 18, "d8c45c").Px(11, 20, "d8c45c");
        c.Ellipse(8, 9, 2.6f, 2.2f, Rgba.Hex("d8d0d8", 170)).Ellipse(10, 5, 3, 2.6f, Rgba.Hex("c4bcc8", 130)).Ellipse(7, 2.5f, 2.4f, 2, Rgba.Hex("b4acbc", 90));
        return c;
    }

    // A cluster of the six-sided pillars that slow lava leaves behind.
    private static Canvas Columns()
    {
        Canvas c = New(16, 24);
        Ramp stone = new("28222e", "48404e", "726878");

        foreach ((int x, int top) in new[] { (5, 3), (1, 11), (10, 8), (6, 14) })
        {
            Part(c, l => l.Rect(x, top + 1, 5, 22 - top, stone.Mid).Rect(x, top + 1, 2, 22 - top, stone.Light).Rect(x + 4, top + 1, 1, 22 - top, stone.Dark).Rect(x + 1, top, 3, 2, stone.Light), 0.65f);
        }

        return c;
    }

    private static Canvas ObsidianOre()
    {
        Canvas c = Boulder("ore_obsidian", new Ramp("4c3c48", "6c5864", "907c84"));
        Part(c, l => l.Poly("1c1428", (3, 12), (5, 3), (8, 10), (7, 13)).Line(5, 4, 4, 11, "8c74d0"), 0.6f);
        Part(c, l => l.Poly("1c1428", (8, 12), (11, 1), (13, 12), (11, 14)).Line(11, 3, 10, 10, "8c74d0").Px(11, 4, "e8dcff"), 0.6f);
        return c;
    }

    private static Canvas OpalOre()
    {
        Canvas c = Boulder("ore_opal", new Ramp("4c3c48", "6c5864", "907c84"));

        foreach ((int x, int y) in new[] { (5, 8), (10, 6), (9, 11) })
        {
            Part(c, l => l.Ellipse(x, y, 2.4f, 2.2f, "f4642c"), 0.6f);
            c.Px(x - 1, y - 1, "fcec80").Px(x, y, "fcc030").Px(x + 1, y, "46c4c0");
        }

        return c;
    }

    private static void MagmaSlime(Canvas c, int f)
    {
        Ramp goo = new("8c2414", "e4581c", "fcc030");
        float rx = f == 0 ? 6 : 7;
        float ry = f == 0 ? 6 : 4.8f;
        float cy = 15 - ry;
        c.Ball(8, cy, rx, ry, goo).Rect((int)(8 - rx), (int)cy, (int)(rx * 2), (int)ry - 1, goo.Mid).Rect((int)(8 - rx) + 1, 13, (int)(rx * 2) - 2, 2, goo.Dark);
        int top = (int)(cy - ry);
        c.Rect(4, top + 1, 4, 2, "3c2830").Px(10, top + 2, "3c2830").Px(11, top + 3, "3c2830").Px(3, 12, "3c2830").Px(12, 11, "3c2830");
        int eye = (int)cy;
        c.Rect(5, eye, 2, 3, "2c1014").Rect(10, eye, 2, 3, "2c1014").Px(5, eye, "fcec80").Px(10, eye, "fcec80");
        c.Outline();
    }

    private static void CinderBat(Canvas c, int f)
    {
        Ramp fur = new("241620", "443040", "6c4c58");
        int tip = f == 0 ? 2 : 10;
        Part(c, l => l.Poly("a83818", (6, 7), (0, tip), (1, tip + 4), (3, tip + 2), (4, tip + 5), (6, 10)), 0.6f);
        Part(c, l => l.Poly("a83818", (10, 7), (15, tip), (14, tip + 4), (12, tip + 2), (11, tip + 5), (10, 10)), 0.6f);
        Part(c, l => l.Ball(8, 8, 3.6f, 4, fur).Poly(fur.Mid, (5, 5), (5, 1), (7, 4)).Poly(fur.Mid, (11, 5), (11, 1), (9, 4)), 0.6f);
        c.Px(6, 7, "fcec80").Px(9, 7, "fcec80").Px(7, 10, "fc9c28").Px(8, 10, "fc9c28").Px(7, 12, "fc9c28");
    }

    private static void Salamander(Canvas c, int f)
    {
        Ramp skin = new("7c1c20", "c83c24", "f47c34");
        int a = f;
        Part(c, l => l.Poly(skin.Mid, (16, 8), (23, 3 + (a * 2)), (22, 7 + a), (17, 12)), 0.6f);

        foreach ((int x, int lean) in new[] { (8, -1), (16, 1) })
        {
            Part(c, l => l.Line(x, 11, x + (lean * (a == 0 ? 2 : -1)), 14, skin.Dark).Line(x + 1, 11, x + 1 + (lean * (a == 0 ? 2 : -1)), 14, skin.Dark), 0.6f);
        }

        Part(c, l => l.Ball(13, 10, 6, 3.6f, skin), 0.65f);
        Part(c, l => l.Ball(5.5f, 8.5f, 4.4f, 3.8f, skin), 0.65f);
        c.Px(3, 7, "fcec80").Px(3, 8, "2b1a2c").Px(6, 6, "fcec80").Rect(2, 10, 4, 1, "5c1418");

        foreach ((int x, int y) in new[] { (9, 6), (12, 6), (15, 7) })
        {
            c.Px(x, y + a, "fcc030").Px(x + 1, y + 1, "fcec80");
        }

        c.Px(11, 10, "fcc030").Px(14, 11, "fcc030").Px(17, 10, "fcc030");
        c.Outline();
    }

    private static void Obelisk(Canvas c, int x, int foot, int height)
    {
        Ramp glass = new("100c1c", "2c2440", "6c5898");
        Part(c, l => l.Poly(glass.Mid, (x - 3, foot - 2), (x - 2, foot - height + 4), (x, foot - height), (x + 2, foot - height + 4), (x + 3, foot - 2)).Poly(glass.Dark, (x, foot - height), (x + 2, foot - height + 4), (x + 3, foot - 2), (x, foot - 2)), 0.65f);
        c.Line(x - 1, foot - height + 4, x - 2, foot - 4, glass.Light).Px(x - 1, foot - height + 5, "e8dcff").Px(x, foot - (height / 2), "fc9c28");
        Part(c, l => l.Rect(x - 5, foot - 2, 11, 3, Stone.Mid).Rect(x - 5, foot - 2, 11, 1, Stone.Light), 0.65f);
    }

    private static void LavaGlass(Canvas c, int x, int top)
    {
        Part(c, l => l.Rect(x - 3, top, 7, 2, Iron.Mid), 0.65f);
        Part(c, l => l.Poly("46304c", (x - 2, top + 2), (x + 3, top + 2), (x + 4, top + 11), (x - 3, top + 11)), 0.65f);
        c.Ellipse(x + 0.5f, top + 9, 2.6f, 2, "fc7c24").Ellipse(x, top + 5, 1.4f, 1.6f, "fcc030").Px(x + 1, top + 3, "fc9c28").Px(x - 1, top + 3, "a8cce8").Px(x - 2, top + 6, "a8cce8");
        Part(c, l => l.Rect(x - 4, top + 11, 9, 3, Iron.Mid).Rect(x - 4, top + 11, 9, 1, Iron.Light), 0.65f);
    }

    private static void VolcanoGoods()
    {
        Drawn("obsidian", c =>
        {
            Part(c, l => l.Poly("2c2440", (3, 11), (6, 2), (11, 4), (14, 9), (9, 14), (5, 14)).Poly("100c1c", (11, 4), (14, 9), (9, 14), (8, 9)), 0.6f);
            c.Line(6, 3, 4, 10, "8c74d0").Line(7, 4, 10, 5, "6c5898").Px(6, 4, "e8dcff");
        });
        Drawn("sulfur", c =>
        {
            Part(c, l => l.Ball(6, 11, 4, 3.4f, new Ramp("b89420", "ecd03c", "fcf490")), 0.65f);
            Part(c, l => l.Poly("ecd03c", (8, 12), (9, 4), (12, 3), (14, 11), (12, 14)).Line(9, 5, 9, 11, "fcf490").Line(12, 5, 13, 11, "b89420"), 0.65f);
            c.Px(5, 9, "fcf490").Px(10, 5, "ffffff");
        });
        Drawn("fire_opal", c =>
        {
            Part(c, l => l.Ellipse(8, 8, 5.5f, 6, "f4642c"), 0.6f);
            c.Ellipse(7, 9, 3, 3.4f, "fc9c28").Ellipse(10, 6, 1.6f, 2, "e8446c").Px(6, 5, "ffffff").Px(5, 6, "fcec80").Px(9, 11, "46c4c0").Px(10, 10, "aef4e4").Px(7, 7, "fcec80");
        });
        Drawn("salamander_hide", c =>
        {
            Part(c, l => l.Poly("c83c24", (3, 2), (6, 4), (10, 4), (13, 2), (12, 7), (14, 13), (10, 12), (8, 14), (6, 12), (2, 13), (4, 7)), 0.6f);

            foreach ((int x, int y) in new[] { (6, 6), (9, 7), (7, 9), (10, 10), (5, 10) })
            {
                c.Px(x, y, "fcc030").Px(x + 1, y, "f47c34");
            }
        });
        Drawn("obsidian_blade", c =>
        {
            Part(c, l => l.Poly("2c2440", (5, 9), (12, 1), (15, 1), (14, 5), (8, 12)).Line(6, 9, 13, 2, "8c74d0").Px(12, 3, "e8dcff"), 0.6f);
            Part(c, l => l.Line(3, 8, 9, 14, Gold.Mid).Line(4, 8, 9, 13, Gold.Light), 0.6f);
            Part(c, l => l.Line(2, 13, 5, 11, Wood.Mid).Line(3, 14, 5, 12, Wood.Dark).Rect(1, 13, 2, 2, Gold.Mid), 0.6f);
        });
        Drawn("fire_opal_ring", c =>
        {
            Part(c, l => l.Ellipse(8, 10, 5, 4.5f, Gold.Mid), 0.65f);
            c.Ellipse(8, 10.5f, 2.8f, 2.4f, default);

            for (int y = 8; y < 13; y++)
            {
                for (int x = 5; x < 11; x++)
                {
                    float dx = x + 0.5f - 8;
                    float dy = y + 0.5f - 10.5f;

                    if ((dx * dx / 7.8f) + (dy * dy / 5.8f) <= 1)
                    {
                        c.Clear(x, y);
                    }
                }
            }

            Part(c, l => l.Ellipse(8, 5, 2.8f, 2.6f, "f4642c"), 0.6f);
            c.Px(7, 4, "ffffff").Px(8, 5, "fcec80").Px(9, 6, "46c4c0");
        });
        Pair("salamander_boots", With(('1', "f47c34"), ('2', "c83c24"), ('3', "7c1c20"), ('4', "fcc030"), ('5', "3a2434")),
        [
            "444444..",
            "333333..",
            "12223...",
            "12423...",
            "12223...",
            "1242233.",
            "12242223",
            "12222423",
            "55555555",
        ]);

        Canvas lamp = New(16, 24);
        LavaGlass(lamp, 7, 8);
        Add("lava_lamp", lamp);
        Drawn("lava_lamp", c => LavaGlass(c, 7, 1));

        Canvas obelisk = New(16, 24);
        Obelisk(obelisk, 8, 22, 21);
        Add("obsidian_obelisk", obelisk);
        Drawn("obsidian_obelisk", c => Obelisk(c, 8, 14, 13));
    }

    private static void Volcano()
    {
        Add("ash0", Ash("ash0", false));
        Add("ash1", Ash("ash1", true));
        Add("crag", Cliff());
        Add("crag_face", CliffFace());
        Add("lava0", Molten("lava", 0));
        Add("lava1", Molten("lava", 1));
        Add("basalt0", Cooled("basalt0", false));
        Add("basalt1", Cooled("basalt1", true));

        Add("obstacle_craterpath", CraterPath());
        Add("fumarole", Fumarole());
        Add("basalt_columns", Columns());
        Add("ore_obsidian", ObsidianOre());
        Add("ore_opal", OpalOre());

        Add("enemy_magma_slime", Frames(16, 16, MagmaSlime));
        Add("enemy_cinder_bat", Frames(16, 16, CinderBat));
        Add("enemy_salamander", Frames(24, 16, Salamander));

        Canvas steam = New(16, 16);
        steam.Ellipse(6, 11, 4, 3.4f, Rgba.Hex("e8e4ec", 190)).Ellipse(10, 8, 4.4f, 3.8f, Rgba.Hex("ffffff", 170)).Ellipse(7, 4.5f, 3.2f, 2.8f, Rgba.Hex("e8e4ec", 130));
        Add("fx_steam", steam);

        VolcanoGoods();
    }
}

// Slime keeping: the colours that are kept, the jars, their jellies, what is made of them and the hutch.
static partial class Art
{
    private static void Slimekeeping()
    {
        (string Id, Ramp Goo, Rgba Shine, Rgba Ink)[] colours =
        [
            ("green", new("2c8c54", "52c45c", "a4ec78"), "d8fcb0", "1c3430"),
            ("blue", new("2c5ca4", "4c94dc", "94d0fc"), "d4f0ff", "14284c"),
            ("ember", new("a42c2c", "e05038", "fc9460"), "ffd0a4", "4c141c"),
            ("magma", new("3c2434", "6c3844", "a45850"), "fcb040", "180c14"),
            ("amber", new("b4701c", "e8a830", "fcd870"), "fff0b4", "4c2c0c"),
            ("violet", new("5c3488", "8c58bc", "c494ec"), "ecd4ff", "24103c"),
            ("pearl", new("a89cb8", "e0d8e8", "ffffff"), "ffffff", "3c3054"),
            ("prism", new("3c8cb4", "70d4c0", "fcf0a0"), "ffffff", "2c1c4c"),
        ];

        foreach ((string id, Ramp goo, Rgba shine, Rgba ink) in colours)
        {
            Add("slime_" + id, Frames(16, 16, (c, f) => Tame(c, f, id, goo, shine, ink)));
            Add("item_jar_" + id, Jar(id, goo, shine, ink));
        }

        // The wild ones of the mine scowl like their cousins above, in their own colour.
        Add("enemy_slime_blue", Frames(16, 16, (c, f) =>
        {
            Slime(c, f);
            for (int y = 0; y < c.H; y++)
            {
                for (int x = 0; x < c.W; x++)
                {
                    Rgba at = c.Get(x, y);
                    if (at.A > 0 && at.G > at.R + 30 && at.G > at.B)
                    {
                        c.Clear(x, y);
                        c.Px(x, y, new Rgba((byte)(at.R * 2 / 3), (byte)(at.B + 40), (byte)Math.Min(255, at.G + 30), at.A));
                    }
                }
            }
        }));
        Add("item_slime_jar", Jar(null, default, default, default));

        Jelly("dew_jelly", new("2c5ca4", "4c94dc", "94d0fc"), "d4f0ff");
        Jelly("ember_jelly", new("a42c2c", "e05038", "fc9460"), "ffd0a4");
        Jelly("magma_jelly", new("3c2434", "7c3c40", "c86040"), "fcc040");
        Jelly("amber_jelly", new("b4701c", "e8a830", "fcd870"), "fff0b4");
        Jelly("violet_jelly", new("5c3488", "8c58bc", "c494ec"), "ecd4ff");
        Jelly("pearl_jelly", new("a89cb8", "e0d8e8", "ffffff"), "ffffff");
        Jelly("prism_jelly", new("3c8cb4", "70d4c0", "fcf0a0"), "ffffff");

        Drawn("jelly_pudding", c =>
        {
            Part(c, l => l.Ellipse(8, 13, 7, 2.5f, "e0d8e8"), 0.6f);
            Part(c, l => l.Ball(8, 9, 5, 4.5f, new("2c5ca4", "4c94dc", "94d0fc")).Rect(3, 9, 10, 4, "4c94dc").Rect(4, 11, 8, 2, "2c5ca4"), 0.65f);
            Part(c, l => l.Ellipse(8, 4, 2, 1.8f, "cc463c"), 0.65f);
            c.Px(6, 7, "d4f0ff").Px(7, 6, "d4f0ff").Px(8, 2, "4c9c3e");
        });

        Drawn("gel_boots", c =>
        {
            foreach (int x in new[] { 1, 8 })
            {
                Part(c, l => l.Rect(x + 2, 3, 4, 8, "8c4c34").Rect(x + 2, 9, 5, 3, "8c4c34").Rect(x + 2, 3, 4, 1, "c89458"), 0.65f);
                Part(c, l => l.Rect(x + 1, 12, 7, 2, "e8a830").Rect(x + 1, 12, 7, 1, "c494ec"), 0.65f);
            }
        });

        Canvas lantern = New(16, 24);
        Part(lantern, l => l.Rect(7, 11, 2, 11, Iron.Mid).Rect(4, 21, 8, 2, Iron.Dark), 0.65f);
        Part(lantern, l => l.Ball(8, 8, 5, 5, new("a42c2c", "e05038", "fc9460")).Ellipse(8, 8, 2, 2.5f, "ffd0a4"), 0.6f);
        Part(lantern, l => l.Rect(5, 2, 6, 2, Iron.Mid).Rect(7, 0, 2, 2, Iron.Light), 0.65f);
        Add("jelly_lantern", lantern);
        Drawn("jelly_lantern", c =>
        {
            Part(c, l => l.Rect(7, 11, 2, 3, Iron.Mid).Rect(5, 13, 6, 2, Iron.Dark).Rect(5, 2, 6, 2, Iron.Mid), 0.65f);
            Part(c, l => l.Ball(8, 8, 4.5f, 4.5f, new("a42c2c", "e05038", "fc9460")).Ellipse(8, 8, 1.8f, 2.2f, "ffd0a4"), 0.6f);
        });

        Canvas statue = New(16, 24);
        statue.Ellipse(8, 22, 7, 1.5f, Rgba.Hex("000000", 60));
        Part(statue, l => l.Box(2, 17, 12, 6, Stone));
        Part(statue, l => l.Ball(8, 12, 6, 6, new("2c8c54", "52c45c", "a4ec78")).Rect(2, 12, 12, 5, "52c45c").Rect(3, 15, 10, 2, "2c8c54"), 0.65f);
        statue.Rect(5, 11, 2, 3, "1c3430").Rect(10, 11, 2, 3, "1c3430").Px(5, 11, "ffffff").Px(10, 11, "ffffff").Rect(7, 15, 3, 1, "1c3430").Px(5, 8, "d8fcb0").Px(6, 7, "d8fcb0");
        Add("slime_statue", statue);
        Drawn("slime_statue", c =>
        {
            Part(c, l => l.Box(3, 11, 10, 4, Stone));
            Part(c, l => l.Ball(8, 7, 5, 5, new("2c8c54", "52c45c", "a4ec78")).Rect(3, 7, 10, 4, "52c45c").Rect(4, 9, 8, 2, "2c8c54"), 0.65f);
            c.Rect(5, 6, 2, 2, "1c3430").Rect(9, 6, 2, 2, "1c3430").Px(5, 4, "d8fcb0");
        });

        Canvas prismLamp = New(16, 24);
        Part(prismLamp, l => l.Rect(4, 19, 8, 4, Gold.Mid).Rect(4, 19, 8, 1, Gold.Light).Rect(6, 16, 4, 3, Gold.Dark), 0.65f);
        Orb(prismLamp, 8, 10, 6.5f);
        Add("prism_lamp", prismLamp);
        Drawn("prism_lamp", c =>
        {
            Part(c, l => l.Rect(4, 12, 8, 3, Gold.Mid).Rect(4, 12, 8, 1, Gold.Light), 0.65f);
            Orb(c, 8, 7, 5.5f);
        });

        Canvas post = New(16, 16);
        post.Ellipse(8, 14, 4, 1.2f, Rgba.Hex("000000", 60));
        Part(post, l => l.Rect(7, 7, 3, 7, Wood.Mid).Rect(7, 7, 1, 7, Wood.Light), 0.65f);
        Part(post, l => l.Ball(8.5f, 6, 2.5f, 2.5f, new("2c8c54", "52c45c", "a4ec78")), 0.65f);
        Add("slime_post", post);

        Add("hutch", SlimeHutch());
    }

    // A kept slime: rounder than a wild one and smiling; the second frame is mid hop.
    private static void Tame(Canvas c, int f, string id, Ramp goo, Rgba shine, Rgba ink)
    {
        float rx = f == 0 ? 6 : 5;
        float ry = f == 0 ? 5 : 5.8f;
        float cy = (f == 0 ? 15 : 13) - ry;
        if (f == 1)
        {
            c.Ellipse(8, 15, 4, 1, Rgba.Hex("000000", 60));
        }

        Part(c, l => l.Ball(8, cy, rx, ry, goo).Rect((int)(8 - rx), (int)cy, (int)(rx * 2), (int)ry - 1, goo.Mid).Rect((int)(8 - rx) + 1, (int)(cy + ry) - 2, (int)(rx * 2) - 2, 1, goo.Dark));
        int eye = (int)cy;
        c.Rect(5, eye, 2, 2, ink).Rect(10, eye, 2, 2, ink).Px(5, eye, "ffffff").Px(10, eye, "ffffff");
        c.Px(7, eye + 3, ink).Px(8, eye + 4, ink).Px(9, eye + 3, ink);
        int top = (int)(cy - ry);
        c.Rect(5, top + 2, 2, 1, shine).Px(7, top + 1, shine);

        if (id == "magma")
        {
            c.Line(4, eye + 3, 6, eye + 2, "fc7c28").Line(11, eye - 2, 12, eye + 2, "fc7c28").Px(9, top + 2, "fcd040");
        }
        else if (id == "ember")
        {
            c.Px(8, top - 1, "fcd040").Px(9, top, "fc9460");
        }
        else if (id == "pearl")
        {
            c.Px(11, eye - 1, "f8c2ca").Px(4, eye + 2, "aee4f4").Px(10, top + 2, "aee4f4");
        }
        else if (id == "prism")
        {
            c.Px(4, eye, "ec7c98").Px(4, eye + 2, "bd8ade").Px(11, eye + 2, "ec7c98").Px(10, top + 2, "fcb4ec").Px(8, top, "ffffff");
        }
    }

    // A stoppered glass jar, empty or with a small slime sitting in it.
    private static Canvas Jar(string? id, Ramp goo, Rgba shine, Rgba ink)
    {
        Canvas c = New(16, 16);
        Part(c, l => l.Rect(5, 1, 6, 3, "a2683a").Rect(5, 1, 6, 1, "cc9456"), 0.65f);
        Part(c, l => l.Rect(3, 5, 10, 10, Rgba.Hex("b8e4f4", 120)).Rect(4, 4, 8, 1, Rgba.Hex("e4f8ff", 200)), 0.65f);

        if (id is not null)
        {
            c.Ball(8, 11.5f, 4, 3.5f, goo).Rect(4, 12, 8, 2, goo.Mid).Rect(5, 13, 6, 1, goo.Dark);
            c.Rect(6, 10, 1, 2, ink).Rect(9, 10, 1, 2, ink).Px(6, 9, shine).Px(7, 8, shine);

            if (id == "magma")
            {
                c.Line(5, 13, 7, 12, "fc7c28").Px(10, 9, "fc7c28");
            }
            else if (id == "prism")
            {
                c.Px(5, 11, "ec7c98").Px(11, 11, "bd8ade").Px(8, 13, "fcb4ec");
            }
        }

        c.Line(4, 6, 4, 12, Rgba.Hex("ffffff", 190));
        return c;
    }

    private static void Jelly(string name, Ramp goo, Rgba shine) => Drawn(name, c =>
    {
        Part(c, l => l.Ball(8, 10, 6, 5, goo).Rect(2, 10, 12, 3, goo.Mid).Rect(3, 13, 10, 1, goo.Dark), 0.65f);
        Part(c, l => l.Ball(8, 5, 3, 3, goo), 0.65f);
        c.Px(6, 4, shine).Rect(4, 8, 2, 2, shine).Px(6, 7, shine).Px(11, 11, shine);
    });

    // An orb banded in many colours.
    private static void Orb(Canvas c, int x, int y, float radius)
    {
        Rgba[] bands = ["ec7c98", "fcb040", "fcf0a0", "70d4c0", "4c94dc", "bd8ade"];
        Part(c, l =>
        {
            l.Ellipse(x, y, radius, radius, bands[0]);

            for (int row = 0; row < l.H; row++)
            {
                for (int column = 0; column < l.W; column++)
                {
                    if (l.Solid(column, row))
                    {
                        l.Px(column, row, bands[Math.Clamp((int)((column + row - x - y + (radius * 1.6f)) / (radius * 3.2f) * bands.Length), 0, bands.Length - 1)]);
                    }
                }
            }
        }, 0.65f);
        c.Px(x - 3, y - 2, "ffffff").Px(x - 2, y - 3, "ffffff").Px(x - 2, y - 2, "ffffff");
    }

    // A low stone house under a mossy dome, with a round window and a slime on the sign.
    private static Canvas SlimeHutch()
    {
        Canvas c = New(80, 72);
        Ramp moss = new("2c6a48", "4c9c60", "8cd084");
        Part(c, l =>
        {
            l.Rect(7, 30, 66, 40, Stone.Mid);
            for (int row = 0; row < 10; row++)
            {
                l.Rect(7, 33 + (row * 4), 66, 1, Stone.Dark);
                for (int x = 10 + (row % 2 * 5); x < 72; x += 11)
                {
                    l.Rect(x, 30 + (row * 4), 1, 3, Stone.Dark);
                }
            }

            l.Rect(7, 66, 66, 4, Wood.Mid).Rect(7, 66, 66, 1, Wood.Light);
        });
        Part(c, l =>
        {
            l.Ball(40, 32, 38, 20, moss);
            for (int y = 33; y < l.H; y++)
            {
                for (int x = 0; x < l.W; x++)
                {
                    l.Clear(x, y);
                }
            }

            l.Rect(3, 31, 74, 3, moss.Dark);
            for (int x = 8; x < 74; x += 7)
            {
                l.Ellipse(x, 34, 2.5f, 2.5f, moss.Mid).Px(x - 1, 33, moss.Light);
            }
        });
        Part(c, l => l.Ellipse(40, 12, 7, 3, Iron.Mid).Rect(37, 9, 6, 3, "aee4f4").Rect(37, 9, 6, 1, "ffffff"), 0.65f);

        // The door, with a flap at its foot for the dwellers.
        Part(c, l => l.Ellipse(40, 45, 9, 8, Wood.Light).Rect(31, 45, 18, 25, Wood.Light).Ellipse(40, 46, 7, 6, Wood.Dark).Rect(33, 46, 14, 24, Wood.Dark));
        Part(c, l => l.Rect(35, 60, 10, 10, "2b1a2c").Ellipse(40, 60, 5, 3, "2b1a2c"), 0.6f);
        c.Px(45, 53, Gold.Light).Px(45, 54, Gold.Dark);

        foreach (int x in new[] { 19, 61 })
        {
            Part(c, l => l.Ellipse(x, 50, 7, 7, Wood.Mid).Ellipse(x, 50, 5, 5, "4c9cc4").Rect(x - 5, 50, 10, 1, Wood.Mid).Rect(x, 45, 1, 10, Wood.Mid));
            c.Px(x - 3, 47, "ffffff").Px(x - 2, 46, "ffffff");
        }

        Part(c, l => l.Rect(30, 17, 20, 13, PaleWood.Mid).Rect(30, 17, 20, 1, PaleWood.Light).Rect(30, 29, 20, 1, PaleWood.Dark));
        Part(c, l => l.Ball(40, 24, 5, 4.5f, new("2c8c54", "52c45c", "a4ec78")).Rect(35, 24, 10, 3, "52c45c"), 0.65f);
        c.Rect(37, 23, 2, 2, "1c3430").Rect(42, 23, 2, 2, "1c3430").Px(37, 20, "d8fcb0");
        return c;
    }
}

// The warden's arena: its sand and walls, the gate in the forest, her beasts and what she hands out.
static partial class Art
{
    private static readonly Ramp PitStone = new("5c4448", "86665c", "b49478");
    private static readonly Ramp Bronze = new("7c4420", "c07c34", "f0b860");
    private static readonly Ramp Crimson = new("78182c", "b82c34", "e8604c");

    private static Canvas PitSand(string name, bool scuffed)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "c8a470");
        Mottle(c, rng, "c8a470", 0.05f, 3);
        Speckle(c, rng, "bc9864", 24);
        Speckle(c, rng, "d4b480", 18);
        Speckle(c, rng, "a8845c", 4);

        if (scuffed)
        {
            c.Wrap(3, 6, "a8845c");
            c.Wrap(4, 7, "a8845c");
            c.Wrap(5, 7, "a8845c");
            c.Wrap(10, 11, "8c6c50");
            c.Wrap(11, 11, "e4c894");
            c.Wrap(12, 4, "a8845c");
        }

        return c;
    }

    // Courses of dressed stone; the face shows where the wall drops to the sand.
    private static Canvas PitWall(bool face)
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, face ? "5c4448" : "463438");

        if (!face)
        {
            c.Rect(1, 1, 6, 6, "54403e").Rect(9, 1, 6, 6, "4e3a3c").Rect(0, 9, 3, 6, "4e3a3c").Rect(5, 9, 7, 6, "54403e").Rect(14, 9, 2, 6, "4e3a3c");
            return c;
        }

        c.Rect(0, 0, 16, 3, PitStone.Light).Rect(0, 2, 16, 1, PitStone.Dark);
        c.Box(0, 3, 9, 6, PitStone).Box(9, 3, 7, 6, PitStone).Box(0, 9, 4, 6, PitStone).Box(4, 9, 9, 6, PitStone).Box(13, 9, 3, 6, PitStone);
        c.Rect(0, 15, 16, 1, "2c1c24");
        return c;
    }

    private static Canvas PitPillar()
    {
        Canvas c = New(16, 28);
        Part(c, l => l.Box(2, 22, 12, 5, PitStone).Box(4, 5, 8, 17, PitStone).Box(2, 1, 12, 5, PitStone), 0.65f);
        c.Line(7, 7, 7, 20, PitStone.Dark).Line(5, 12, 6, 14, PitStone.Dark).Rect(4, 9, 8, 2, Bronze.Mid).Rect(4, 9, 8, 1, Bronze.Light);
        return c;
    }

    private static Canvas WarGong()
    {
        Canvas c = New(24, 28);
        Part(c, l => l.Rect(2, 4, 3, 23, Wood.Mid).Rect(19, 4, 3, 23, Wood.Mid).Rect(1, 2, 22, 3, Wood.Light).Rect(1, 25, 5, 3, Wood.Dark).Rect(18, 25, 5, 3, Wood.Dark), 0.65f);
        c.Line(8, 5, 8, 9, "3a2434").Line(15, 5, 15, 9, "3a2434");
        Part(c, l => l.Ball(12, 15, 7.5f, 7.5f, Bronze), 0.65f);
        c.Ellipse(12, 15, 4.5f, 4.5f, Bronze.Dark).Ellipse(12, 15, 3.4f, 3.4f, Bronze.Mid).Ellipse(12, 15, 1.6f, 1.6f, Bronze.Light);
        return c;
    }

    private static Canvas PrizeChest()
    {
        Canvas c = New(16, 20);
        Part(c, l => l.Ball(8, 8, 7, 5.5f, Wood).Box(1, 9, 14, 9, Wood), 0.65f);
        c.Rect(1, 9, 14, 2, "2b1a2c").Rect(2, 8, 12, 2, Gold.Mid);

        foreach ((int x, int y) in new[] { (3, 7), (6, 8), (9, 7), (12, 8) })
        {
            c.Px(x, y, Gold.Light).Px(x + 1, y, Gold.Mid);
        }

        c.Rect(3, 3, 2, 15, Iron.Mid).Rect(11, 3, 2, 15, Iron.Mid).Rect(7, 10, 3, 4, Gold.Mid).Px(7, 10, Gold.Light).Px(8, 12, "2b1a2c");
        return c;
    }

    private static Canvas Standard()
    {
        Canvas c = New(16, 28);
        Part(c, l => l.Rect(7, 3, 2, 22, Wood.Light).Rect(4, 25, 8, 2, Stone.Mid), 0.65f);
        Part(c, l => l.Poly(Crimson.Mid, (2, 6), (14, 6), (14, 19), (11, 16), (8, 19), (5, 16), (2, 19)).Rect(1, 5, 14, 2, Gold.Mid), 0.65f);
        c.Poly(Gold.Light, (5, 9), (6, 11), (8, 8), (10, 11), (11, 9), (11, 13), (5, 13)).Rect(7, 1, 2, 3, Gold.Mid).Px(7, 1, Gold.Light);
        return c;
    }

    // A walled gateway with its portcullis half raised, under the warden's colours.
    private static Canvas ArenaGate()
    {
        Canvas c = New(80, 80);
        Part(c, l => l.Box(2, 18, 76, 62, PitStone), 0.6f);

        for (int row = 24; row < 80; row += 9)
        {
            c.Line(3, row, 76, row, PitStone.Dark);

            for (int x = 8 + (row % 2 * 6); x < 76; x += 14)
            {
                c.Line(x, row + 1, x, Math.Min(79, row + 8), PitStone.Dark);
            }
        }

        // Merlons along the top and a tower at each end.
        for (int x = 16; x < 62; x += 10)
        {
            Part(c, l => l.Box(x, 12, 7, 7, PitStone), 0.65f);
        }

        foreach (int x in new[] { 1, 65 })
        {
            Part(c, l => l.Box(x, 10, 14, 70, PitStone).Box(x, 4, 4, 7, PitStone).Box(x + 5, 4, 4, 7, PitStone).Box(x + 10, 4, 4, 7, PitStone), 0.65f);
            c.Rect(x + 6, 16, 2, 8, "2b1a2c");
            Part(c, l => l.Poly(Crimson.Mid, (x + 3, 32), (x + 11, 32), (x + 11, 58), (x + 7, 53), (x + 3, 58)).Rect(x + 2, 30, 10, 2, Gold.Mid), 0.6f);
            c.Rect(x + 6, 37, 2, 10, Gold.Light);
        }

        Part(c, l => l.Ellipse(40, 46, 16, 16, PitStone.Light).Rect(24, 46, 32, 34, PitStone.Light), 0.65f);
        c.Ellipse(40, 47, 12, 13, "24141c").Rect(28, 47, 24, 33, "24141c").Rect(30, 75, 20, 5, "5c4430");

        for (int x = 31; x < 52; x += 5)
        {
            c.Rect(x, 36, 1, 30, Iron.Light).Px(x, 66, Iron.Mid);
        }

        c.Rect(29, 43, 23, 1, Iron.Mid).Rect(29, 51, 23, 1, Iron.Mid).Rect(29, 59, 23, 1, Iron.Mid);

        // Crossed blades over the arch.
        Part(c, l => l.Line(33, 24, 47, 10, "d0d4e0").Line(34, 24, 47, 11, "a0a4b8").Line(47, 24, 33, 10, "d0d4e0").Line(46, 24, 33, 11, "a0a4b8"), 0.6f);
        Part(c, l => l.Ball(40, 17, 5, 5, Bronze), 0.65f);
        c.Px(39, 16, "2b1a2c").Px(41, 16, "2b1a2c").Rect(38, 19, 5, 1, "2b1a2c");
        return c;
    }

    private static void PitHound(Canvas c, int f)
    {
        Ramp pelt = new("4c2428", "7c3c30", "ac6444");
        Part(c, l => l.Rect(5 + f, 11, 2, 4, pelt.Dark).Rect(9 - f, 11, 2, 4, pelt.Mid).Rect(14 + f, 11, 2, 4, pelt.Dark).Rect(17 - f, 11, 2, 4, pelt.Mid), 0.65f);
        Part(c, l => l.Ball(11, 9, 7, 4.2f, pelt).Line(4, 8, 1, 4 + f, pelt.Mid).Line(4, 9, 1, 5 + f, pelt.Mid), 0.65f);
        Part(c, l => l.Ball(18, 7, 4, 3.8f, pelt).Rect(20, 7, 4, 3, pelt.Mid).Poly(pelt.Dark, (15, 4), (16, 0), (18, 4)).Poly(pelt.Dark, (18, 4), (21, 1), (21, 5)), 0.65f);
        c.Px(19, 6, "fcec80").Px(23, 7, "2b1a2c").Rect(20, 10, 3, 1, "2b1a2c").Px(21, 10, "ffffff");
        c.Rect(15, 8, 2, 4, "3c3448").Px(15, 9, "d0d4e0").Px(16, 11, "d0d4e0");
    }

    private static void Gladiator(Canvas c, int f)
    {
        Part(c, l => l.Rect(4, 18, 3, 5 - f, Iron.Dark).Rect(9, 18, 3, 4 + f, Iron.Dark), 0.65f);
        Part(c, l => l.Rect(4, 11, 8, 8, Bronze.Mid).Rect(4, 11, 8, 1, Bronze.Light).Rect(4, 16, 8, 3, Crimson.Mid), 0.7f);
        c.Line(6, 16, 6, 18, Crimson.Dark).Line(9, 16, 9, 18, Crimson.Dark).Px(8, 13, Bronze.Dark);
        Part(c, l => l.Ball(8, 7, 4.5f, 4.5f, Bronze).Poly(Crimson.Mid, (5, 3), (8, 0), (12, 2), (11, 4), (8, 2)), 0.7f);
        c.Rect(5, 6, 6, 3, "24141c").Px(6, 7, "7cf8c8").Px(9, 7, "7cf8c8").Line(8, 6, 8, 9, Bronze.Mid);
        Part(c, l => l.Ball(3, 14 + f, 3.2f, 4, Crimson), 0.65f);
        c.Px(3, 14 + f, Gold.Light);
        Part(c, l => l.Line(13, 15 - f, 14, 6 - f, "d0d4e0").Rect(12, 15 - f, 4, 1, Gold.Mid).Rect(13, 16 - f, 1, 2, Wood.Mid), 0.6f);
    }

    private static void PitBrute(Canvas c, int f)
    {
        Ramp hide = new("48584c", "70886c", "a4bc94");
        Part(c, l => l.Rect(9, 25, 6, 7 - f, hide.Dark).Rect(18, 25, 6, 6 + f, hide.Dark), 0.65f);
        Part(c, l => l.Ball(16, 19, 10, 9, hide).Rect(9, 23, 14, 5, Wood.Dark), 0.65f);
        c.Line(9, 13, 21, 25, Wood.Mid).Line(10, 13, 22, 25, Wood.Mid).Rect(9, 23, 14, 1, Gold.Mid).Rect(15, 23, 3, 3, Gold.Light);
        Part(c, l => l.Ball(5, 18 + f, 3.8f, 6, hide).Ball(27, 18 - f, 3.8f, 6, hide), 0.65f);
        Part(c, l => l.Ball(16, 8, 6, 5.5f, hide).Poly("f4ecd4", (10, 6), (6, 1), (11, 3)).Poly("f4ecd4", (22, 6), (26, 1), (21, 3)), 0.65f);
        c.Rect(12, 7, 3, 2, "2b1a2c").Rect(18, 7, 3, 2, "2b1a2c").Px(13, 7, "f8503c").Px(19, 7, "f8503c").Rect(13, 11, 7, 1, "2b1a2c").Px(13, 10, "f4ecd4").Px(19, 10, "f4ecd4");
        Part(c, l => l.Line(27, 22 - f, 29, 7 - f, Wood.Mid).Line(28, 22 - f, 30, 7 - f, Wood.Mid).Ball(29, 6 - f, 2.8f, 4, Wood), 0.65f);
        c.Px(27, 4 - f, "d0d4e0").Px(31, 7 - f, "d0d4e0").Px(29, 2 - f, "d0d4e0");
    }

    private static void IronChampion(Canvas c, int f)
    {
        Part(c, l => l.Poly(Crimson.Mid, (8, 11), (24, 11), (28 + f, 29), (4 - f, 29)).Poly(Crimson.Dark, (22, 11), (24, 11), (28 + f, 29), (22, 29)), 0.7f);
        Part(c, l => l.Rect(10, 23, 5, 9 - f, Iron.Mid).Rect(17, 23, 5, 8 + f, Iron.Dark), 0.65f);
        Part(c, l => l.Box(9, 12, 14, 12, Iron).Rect(9, 22, 14, 2, Gold.Dark), 0.65f);
        c.Line(16, 13, 16, 21, Iron.Dark).Poly(Gold.Mid, (13, 15), (19, 15), (16, 19));
        Part(c, l => l.Ball(8, 13, 4.4f, 3.6f, Iron).Ball(24, 13, 4.4f, 3.6f, Iron), 0.65f);
        c.Px(8, 10, Gold.Light).Px(24, 10, Gold.Light);
        Part(c, l => l.Ball(16, 7, 5.4f, 5.6f, Iron).Poly(Crimson.Mid, (13, 2), (17, 0), (23, 3), (20, 5), (17, 2)), 0.65f);
        c.Rect(12, 6, 9, 2, "24141c").Px(14, 6, f == 0 ? "fc9c3c" : "f8503c").Px(18, 6, f == 0 ? "fc9c3c" : "f8503c").Line(16, 8, 16, 11, Iron.Dark);
        Part(c, l => l.Line(28, 20 - f, 29, 2 - f, "d0d4e0").Line(29, 20 - f, 30, 2 - f, "a0a4b8").Rect(25, 20 - f, 7, 2, Gold.Mid).Rect(28, 22 - f, 2, 4, Wood.Mid), 0.6f);
        Part(c, l => l.Poly(Iron.Mid, (1, 15 + f), (9, 15 + f), (9, 23 + f), (5, 27 + f), (1, 23 + f)), 0.65f);
        c.Rect(4, 18 + f, 3, 5, Crimson.Mid).Px(4, 18 + f, Gold.Light);
    }

    private static void ArenaGrounds()
    {
        Add("arena_sand0", PitSand("arena_sand0", false));
        Add("arena_sand1", PitSand("arena_sand1", true));
        Add("arena_wall", PitWall(false));
        Add("arena_face", PitWall(true));
        Add("arena_pillar", PitPillar());
        Add("war_gong", WarGong());
        Add("prize_chest", PrizeChest());
        Add("arena_gate", ArenaGate());
        Add("enemy_pit_hound", Frames(24, 16, PitHound));
        Add("enemy_gladiator", Frames(16, 24, Gladiator));
        Add("enemy_pit_brute", Frames(32, 32, PitBrute));
        Add("enemy_iron_champion", Frames(32, 32, IronChampion));

        Add("champion_standard", Standard());
        Drawn("champion_standard", c =>
        {
            Part(c, l => l.Rect(7, 2, 2, 13, Wood.Light), 0.65f);
            Part(c, l => l.Poly(Crimson.Mid, (3, 4), (13, 4), (13, 12), (11, 10), (8, 12), (5, 10), (3, 12)).Rect(2, 3, 12, 1, Gold.Mid), 0.65f);
            c.Poly(Gold.Light, (6, 6), (7, 7), (8, 5), (9, 7), (10, 6), (10, 9), (6, 9));
        });

        Drawn("gladius", c =>
        {
            Part(c, l => l.Poly("d8dce8", (14, 1), (14, 4), (7, 11), (5, 9), (11, 2)).Line(13, 2, 6, 9, "ffffff"), 0.7f);
            Part(c, l => l.Line(3, 8, 8, 13, Gold.Mid).Line(3, 9, 7, 13, Gold.Dark).Line(4, 12, 2, 14, Crimson.Mid).Ball(2.5f, 13.5f, 1.8f, 1.8f, Bronze), 0.65f);
        });

    }
}

static partial class Art
{
    // The tavern's dining room, the card over a diner's head and what a good supper earns.
    private static void SupperService()
    {
        Canvas table = New(16, 16);
        Part(table, l => l.Rect(3, 11, 2, 4, Wood.Dark).Rect(11, 11, 2, 4, Wood.Dark));
        Part(table, l => l.Rect(1, 4, 14, 8, "e8dcc0").Rect(1, 4, 14, 1, "fcf4e0").Rect(1, 11, 14, 1, "b8a88c")
            .Rect(1, 6, 14, 1, "cc463c").Rect(1, 9, 14, 1, "cc463c").Rect(4, 4, 1, 8, "cc463c").Rect(11, 4, 1, 8, "cc463c"));
        Part(table, l => l.Rect(7, 2, 2, 5, "f4ecd8").Px(7, 1, "fdea80").Px(8, 0, "f8b44a").Rect(6, 7, 4, 1, "bc8a28"));
        Add("tavern_table", table);

        Canvas stool = New(16, 16);
        Part(stool, l => l.Rect(4, 12, 2, 3, Wood.Dark).Rect(10, 12, 2, 3, Wood.Dark));
        Part(stool, l => l.Rect(3, 9, 10, 3, PaleWood.Mid).Rect(3, 9, 10, 1, PaleWood.Light).Rect(3, 11, 10, 1, Wood.Mid));
        Add("tavern_chair", stool);

        Canvas counter = New(16, 16);
        counter.Rect(0, 5, 16, 10, Wood.Mid).Rect(0, 14, 16, 1, Wood.Dark).Rect(3, 8, 1, 6, Wood.Dark).Rect(8, 8, 1, 6, Wood.Dark).Rect(13, 8, 1, 6, Wood.Dark);
        counter.Rect(0, 3, 16, 4, PaleWood.Mid).Rect(0, 3, 16, 1, PaleWood.Light).Rect(0, 7, 16, 1, "70422a");
        Add("tavern_counter", counter.Outline());

        foreach ((string name, Rgba frame) in new[] { ("order_card", Rgba.Hex("2b1a2c")), ("order_card_ready", Rgba.Hex("3c9c34")) })
        {
            Canvas card = New(20, 24);
            card.Rect(2, 0, 16, 20, frame).Rect(1, 1, 18, 18, frame).Rect(0, 2, 20, 16, frame);
            card.Rect(2, 1, 16, 18, "f8f0dc").Rect(1, 2, 18, 16, "f8f0dc");
            card.Rect(7, 19, 6, 2, frame).Rect(8, 21, 4, 1, frame).Rect(9, 22, 2, 1, frame);
            card.Rect(8, 18, 4, 2, "f8f0dc").Rect(9, 20, 2, 1, "f8f0dc");
            if (name == "order_card_ready")
            {
                card.Rect(2, 1, 16, 1, "8ccc50").Rect(1, 2, 1, 15, "8ccc50").Rect(18, 2, 1, 15, "8ccc50");
            }

            Add(name, card);
        }

        Item("hearth_pie",
            "..............",
            "......ee......",
            ".....e..e.....",
            "......ee......",
            "....AAAAAA....",
            "..AAaAAAAaAA..",
            ".AAAAaAAaAAAA.",
            ".AAAaAAAAaAAA.",
            "zaaaaaaaaaaaaz",
            ".zlLLlLLlLLlz.",
            "..zllllllllz..",
            "...zzzzzzzz...",
            "..............",
            "..............");

        Canvas board = New(16, 24);
        Part(board, l => l.Line(3, 10, 2, 22, Wood.Mid).Line(12, 10, 13, 22, Wood.Dark));
        Part(board, l => l.Rect(2, 4, 12, 14, PaleWood.Mid).Rect(2, 4, 12, 1, PaleWood.Light).Rect(4, 6, 8, 10, "3c4c48"));
        board.Rect(5, 7, 6, 1, "f2ecdc").Rect(5, 9, 4, 1, "c2b8b4").Rect(5, 11, 5, 1, "c2b8b4").Rect(5, 13, 3, 1, "fdea80");
        Add("supper_board", board);
        Drawn("supper_board", c =>
        {
            c.Rect(2, 2, 12, 11, PaleWood.Mid).Rect(4, 4, 8, 7, "3c4c48").Rect(5, 5, 6, 1, "f2ecdc").Rect(5, 7, 4, 1, "c2b8b4").Rect(5, 9, 5, 1, "fdea80");
            c.Rect(3, 13, 1, 2, Wood.Dark).Rect(12, 13, 1, 2, Wood.Dark);
        });

        Canvas candelabra = New(16, 24);
        Part(candelabra, l => l.Rect(7, 10, 2, 11, "bc8a28").Rect(4, 21, 8, 2, "bc8a28").Rect(7, 10, 1, 11, "f0c638"));
        Part(candelabra, l => l.Rect(3, 10, 10, 2, "bc8a28").Rect(2, 8, 2, 3, "f0c638").Rect(12, 8, 2, 3, "f0c638").Rect(3, 10, 10, 1, "f0c638"));
        Part(candelabra, l => l.Rect(2, 4, 2, 4, "f4ecd8").Rect(7, 4, 2, 6, "f4ecd8").Rect(12, 4, 2, 4, "f4ecd8"));
        foreach (int x in new[] { 2, 7, 12 })
        {
            candelabra.Rect(x, 2, 2, 2, "f8b44a").Px(x, 1, "fdea80").Px(x, 3, "fdea80");
        }

        Add("supper_candelabra", candelabra);
        Drawn("supper_candelabra", c =>
        {
            c.Rect(7, 8, 2, 6, "bc8a28").Rect(5, 14, 6, 1, "f0c638").Rect(3, 8, 10, 2, "f0c638");
            foreach (int x in new[] { 3, 7, 11 })
            {
                c.Rect(x, 4, 2, 4, "f4ecd8").Rect(x, 2, 2, 2, "f8b44a").Px(x, 1, "fdea80");
            }
        });

    }
}

// The tailor, their house, the dye vat and the cloth, rugs and hats that come of the dyes.
static partial class Art
{
    private static readonly (string Id, string Color)[] DyeColors =
    [
        ("red", "d8483c"), ("yellow", "f2d03c"), ("blue", "4a88d8"), ("green", "56ac48"), ("purple", "9456c4"),
        ("orange", "ee8a2c"), ("crimson", "b8203c"), ("indigo", "3c3c9c"), ("gold", "e8b82c"), ("silver", "bcc8e0"),
    ];

    private static void Tailor()
    {
        Add("dye_vat", DyeVat());
        Drawn("dye_vat", c =>
        {
            Part(c, l => l.Ellipse(8, 10, 6.5f, 3.5f, Wood.Mid).Rect(2, 10, 12, 4, Wood.Mid).Rect(2, 13, 12, 1, Wood.Dark).Rect(2, 10, 2, 4, Wood.Light), 0.65f);
            c.Ellipse(8, 9, 5, 2, "7c4c9c").Ellipse(6, 8.5f, 2, 1, "b48ce0");
            c.Line(12, 2, 9, 9, Wood.Mid).Line(13, 2, 10, 9, Wood.Light);
        });

        foreach ((string id, string color) in DyeColors)
        {
            Drawn($"dye_{id}", c =>
            {
                Ramp liquid = Ramp.Of(color);
                c.Rect(6, 1, 4, 2, "8c5a38").Rect(5, 3, 6, 2, "d8ecf4");
                Part(c, l => l.Rect(3, 5, 10, 9, "d8ecf4"), 0.65f);
                c.Rect(4, 7, 8, 6, liquid.Mid).Rect(4, 7, 8, 1, liquid.Light).Rect(4, 12, 8, 1, liquid.Dark).Px(4, 5, "ffffff").Px(4, 6, "ffffff");
            });
        }

        Drawn("linen_bolt", c =>
        {
            Part(c, l => l.Rect(3, 4, 11, 9, "efe6d0").Ellipse(4, 8.5f, 2.6f, 4.5f, "d8cdb0"), 0.65f);
            c.Rect(7, 4, 1, 9, "cbb998").Rect(11, 4, 1, 9, "cbb998").Rect(3, 8, 11, 1, "e2d6bc").Ellipse(4, 8.5f, 1, 1.5f, "8c6a48");
        });

        Add("woven_rug", WovenRug());
        Drawn("woven_rug", c =>
        {
            Part(c, l => l.Rect(1, 5, 14, 8, "f4eedc"), 0.65f);
            c.Rect(2, 6, 12, 6, "efe6d0").Rect(2, 8, 12, 1, "d8cdb0").Rect(2, 10, 12, 1, "d8cdb0").Rect(1, 5, 14, 1, "d8cdb0");

            foreach (int y in new[] { 6, 8, 10, 12 })
            {
                c.Px(0, y, "c8bca0").Px(15, y, "c8bca0");
            }
        });

        Add("flag_garland", Garland());
        Drawn("flag_garland", c =>
        {
            c.Rect(1, 3, 1, 11, Wood.Mid).Rect(14, 3, 1, 11, Wood.Mid).Line(2, 4, 8, 7, "8c7c68").Line(8, 7, 14, 4, "8c7c68");
            c.Poly("f6f0e0", (3, 5), (6, 6), (4, 10)).Poly("efe6d0", (7, 7), (10, 7), (8, 12)).Poly("f6f0e0", (10, 6), (13, 5), (12, 10));
        });

        Add("pennant", Pennant());
        Drawn("pennant", c =>
        {
            Part(c, l => l.Rect(7, 2, 2, 13, Wood.Mid), 0.6f);
            c.Poly("f6f0e0", (9, 2), (15, 2), (13, 5), (15, 8), (9, 8)).Rect(9, 2, 6, 1, "d8cdb0").Rect(5, 14, 6, 1, Stone.Mid);
        });

        Add("dress_form", DressForm());
        Drawn("dress_form", c =>
        {
            c.Rect(7, 9, 2, 5, Wood.Mid).Rect(4, 14, 8, 1, Wood.Dark).Ellipse(8, 2, 1.4f, 1.4f, Wood.Mid);
            Part(c, l => l.Poly("f6f0e0", (4, 3), (12, 3), (13, 6), (11, 10), (5, 10), (3, 6)), 0.65f);
            c.Line(8, 4, 8, 9, "d8cdb0").Px(6, 6, "d86450");
        });

        Drawn("keepsake_teasel", c =>
        {
            Part(c, l => l.Poly("d8dce8", (4, 13), (5, 5), (8, 3), (11, 5), (12, 13)).Rect(3, 12, 10, 2, "b4b8c8"), 0.65f);
            foreach ((int x, int y) in new[] { (6, 6), (9, 6), (7, 8), (10, 8), (6, 10), (9, 10) })
            {
                c.Px(x, y, "8c90a4");
            }

            c.Px(6, 5, "ffffff").Px(5, 8, "ffffff");
        });

    }

    // Cream cloth that a dye multiplies, so that every colour comes from one drawing.
    private static Canvas WovenRug()
    {
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "f4eedc");
        c.Rect(1, 1, 14, 14, "efe6d0").Rect(2, 2, 12, 12, "f8f4ea").Rect(0, 0, 16, 1, "d8cdb0").Rect(0, 15, 16, 1, "d8cdb0");

        foreach (int y in new[] { 5, 8, 11 })
        {
            c.Rect(2, y, 12, 1, "e2d6bc");
        }

        foreach (int y in new[] { 1, 3, 5, 7, 9, 11, 13 })
        {
            c.Px(0, y, "c8bca0").Px(15, y, "c8bca0");
        }

        return c;
    }

    private static Canvas Garland()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(0, 4, 2, 19, Wood.Mid).Rect(14, 4, 2, 19, Wood.Mid), 0.6f);
        c.Line(1, 5, 8, 9, "8c7c68").Line(8, 9, 15, 5, "8c7c68");
        c.Poly("f6f0e0", (2, 6), (6, 8), (3, 13)).Poly("efe6d0", (6, 9), (10, 9), (8, 15)).Poly("f6f0e0", (10, 8), (14, 6), (12, 13));
        c.Px(3, 7, "ffffff").Px(7, 10, "ffffff").Px(11, 8, "ffffff");
        return c;
    }

    private static Canvas Pennant()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(7, 2, 2, 28, Wood.Mid).Rect(5, 29, 6, 2, Stone.Mid), 0.6f);
        c.Poly("f6f0e0", (9, 3), (15, 3), (12, 8), (15, 13), (9, 13)).Rect(9, 3, 6, 1, "d8cdb0").Rect(9, 12, 6, 1, "d8cdb0").Px(10, 4, "ffffff");
        return c;
    }

    private static Canvas DressForm()
    {
        Canvas c = New(16, 32);
        Part(c, l => l.Rect(7, 22, 2, 8, Wood.Mid).Rect(3, 29, 10, 2, Wood.Dark).Rect(5, 28, 6, 1, Wood.Mid), 0.6f);
        Part(c, l => l.Poly("f6f0e0", (4, 8), (12, 8), (13, 13), (11, 22), (5, 22), (3, 13)), 0.65f);
        c.Rect(6, 5, 4, 3, "efe6d0").Ellipse(8, 4, 1.5f, 1.5f, Wood.Mid).Line(8, 9, 8, 21, "d8cdb0").Px(6, 12, "d86450").Px(10, 15, "d86450").Px(5, 9, "ffffff");
        return c;
    }

    private static Canvas DyeVat()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Rect(2, 21, 3, 2, Wood.Dark).Rect(11, 21, 3, 2, Wood.Dark), 0.6f);
        Part(c, l => l.Rect(1, 11, 14, 10, Wood.Mid).Rect(1, 11, 3, 10, Wood.Light).Rect(12, 11, 3, 10, Wood.Dark).Rect(1, 14, 14, 1, Iron.Mid).Rect(1, 19, 14, 1, Iron.Mid), 0.65f);
        Part(c, l => l.Ellipse(8, 11, 7, 3, Wood.Dark), 0.6f);
        c.Ellipse(8, 11, 5.5f, 2, "7c4c9c").Ellipse(6, 10.5f, 2.5f, 1, "b48ce0");
        Part(c, l => l.Line(11, 1, 8, 10, Wood.Mid).Line(12, 1, 9, 10, Wood.Light), 0.55f);
        return c;
    }

    // The tailor's house has a spool for a sign, bolts of dyed cloth drying on a frame and a tub of dye by the step.
    private static void TailorDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int doorTop = frame.DoorTop;
        Part(c, l => l.Box(center - 6, doorTop - 9, 12, 9, PaleWood), 0.65f);
        c.Rect(center - 3, doorTop - 8, 6, 1, "e8e0d0").Rect(center - 3, doorTop - 2, 6, 1, "e8e0d0").Rect(center - 2, doorTop - 7, 4, 5, "c8483c").Line(center - 2, doorTop - 6, center + 1, doorTop - 3, "f0d0c0");

        Part(c, l => l.Rect(w - 14, bottom - 20, 2, 21, Wood.Mid).Rect(w - 3, bottom - 20, 2, 21, Wood.Mid).Rect(w - 14, bottom - 20, 12, 2, Wood.Dark), 0.65f);
        c.Rect(w - 12, bottom - 18, 3, 9, "d8483c").Rect(w - 9, bottom - 18, 3, 11, "4a88d8").Rect(w - 6, bottom - 18, 3, 8, "f2d03c");
        c.Rect(w - 12, bottom - 18, 1, 9, "f08c78").Rect(w - 9, bottom - 18, 1, 11, "8cc0f4").Rect(w - 6, bottom - 18, 1, 8, "fcee90");

        Part(c, l => l.Rect(1, bottom - 8, 11, 9, Wood.Mid).Rect(1, bottom - 8, 2, 9, Wood.Light).Rect(1, bottom - 5, 11, 1, Iron.Mid), 0.65f);
        c.Rect(2, bottom - 8, 9, 2, "7c4c9c").Rect(3, bottom - 8, 3, 1, "b48ce0");

        if (tier > 1)
        {
            Lantern(c, center - 15, doorTop + 1);
            Lantern(c, center + 15, doorTop + 1);
        }
    }

    private static void TailorShoulders(Canvas c)
    {
        Part(c, l => l.Poly("f4f0e8", (18, 36), (30, 36), (26, 41), (24, 38), (22, 41)), 0.55f);
        Part(c, l => l.Rect(17, 37, 2, 11, "f0d878").Rect(29, 37, 2, 11, "f0d878"), 0.55f);
        c.Px(17, 41, "7c5c28").Px(17, 45, "7c5c28").Px(30, 43, "7c5c28");
    }

}

// Gannet Head: the heath and shingle of the headland, its lighthouse and what is found around it, the sea cave and the keeper.
static partial class Art
{
    private static void LanternNight()
    {
        Rgba paper = "e0402e";
        Rgba paperLight = "f87c44";
        Rgba rib = "9c2430";
        Rgba glowing = "ffe08a";
        Rgba cap = "5c3a28";

        Canvas Lantern(int x, int y, Rgba tone, Rgba light)
        {
            Canvas c = New(16, 24);
            c.Rect(x + 1, y, 1, 1, cap).Rect(x, y + 1, 3, 1, cap).Ellipse(x + 1.5f, y + 3.5f, 2, 2.2f, tone).Px(x + 1, y + 3, light).Px(x + 1, y + 4, glowing).Rect(x, y + 6, 3, 1, cap);
            return c;
        }

        Drawn("paper_lantern", c =>
        {
            c.Rect(7, 0, 2, 2, "3c3c48").Rect(5, 2, 6, 2, cap).Rect(5, 2, 6, 1, "8a5c40");
            c.Ellipse(8, 8.5f, 5.4f, 5, paper).Ellipse(7.2f, 7.6f, 3.6f, 3.4f, paperLight).Ellipse(8, 8.5f, 2.2f, 2.8f, glowing);
            c.Rect(3, 6, 10, 1, rib).Rect(3, 10, 10, 1, rib).Rect(5, 12, 6, 2, cap).Px(8, 14, "f4c840").Px(8, 15, "f4c840");
        });

        Canvas line = New(16, 24);
        Part(line, l => l.Rect(1, 5, 2, 18, Wood.Mid).Rect(1, 5, 1, 18, Wood.Light).Rect(13, 5, 2, 18, Wood.Mid).Rect(13, 5, 1, 18, Wood.Light));
        line.Line(2, 5, 4, 8, "3c3c48").Line(4, 8, 8, 9, "3c3c48").Line(8, 9, 12, 8, "3c3c48").Line(12, 8, 14, 5, "3c3c48");
        (int X, int Y, string Tone, string Light)[] hung = [(2, 8, "e0402e", "f87c44"), (5, 10, "f2a62c", "ffd060"), (8, 11, "e0402e", "f87c44"), (11, 10, "f2a62c", "ffd060"), (13, 8, "e0402e", "f87c44")];

        foreach ((int x, int y, string tone, string light) in hung)
        {
            line.Blit(Lantern(x - 1, y, tone, light), 0, 0);
        }

        Add("lantern_line", line);
        Add("item_lantern_line", New(16, 16).Blit(line, 0, -4).Outline());

        Canvas star = New(16, 24);
        Part(star, l => l.Rect(7, 14, 2, 9, Wood.Mid).Rect(7, 14, 1, 9, Wood.Light).Rect(5, 22, 6, 1, Wood.Dark));
        Part(star, l => l.Poly("f8d048", (8, 0), (10, 5), (15, 6), (11, 9), (12, 14), (8, 11), (4, 14), (5, 9), (1, 6), (6, 5)));
        star.Ellipse(8, 8, 2.6f, 2.8f, glowing).Px(8, 7, "ffffff").Px(7, 4, "fff0b0");
        Add("star_lantern", star);
        Add("item_star_lantern", New(16, 16).Blit(star, 0, -3).Outline());

        Drawn("firework", c =>
        {
            c.Poly("f4d860", (5, 5), (8, 1), (11, 5)).Rect(5, 5, 6, 8, "d8402c").Rect(5, 5, 1, 8, "f06c4c").Rect(5, 8, 6, 2, "f4d860").Rect(7, 13, 2, 3, Wood.Mid);
            c.Px(8, 0, "ffffff").Px(7, 0, "ffe08a").Px(9, 0, "ffe08a");
        });

        Canvas Kite(int width, int height)
        {
            Canvas c = New(width, height);
            int mid = width / 2;
            c.Poly("e04848", (mid, 0), (1, 7), (mid, 15)).Poly("f4c040", (mid, 0), (width - 2, 7), (mid, 15));
            c.Line(mid, 0, mid, 15, "7c4a2c").Line(1, 7, width - 2, 7, "7c4a2c").Px(mid, 7, "ffffff");
            c.Line(mid, 15, mid - 2, 17, "3c3c48").Line(mid - 2, 17, mid + 1, 19, "3c3c48");
            c.Rect(mid - 3, 17, 2, 1, "e04848").Rect(mid, 19, 2, 1, "f4c040");
            return c;
        }

        Add("fx_kite", Kite(16, 21).Outline());
        Drawn("kite", c =>
        {
            c.Poly("e04848", (8, 0), (1, 6), (8, 12)).Poly("f4c040", (8, 0), (14, 6), (8, 12)).Line(8, 0, 8, 12, "7c4a2c").Line(1, 6, 14, 6, "7c4a2c");
            c.Line(8, 12, 6, 14, "3c3c48").Line(6, 14, 9, 15, "3c3c48").Px(5, 13, "e04848").Px(10, 15, "f4c040");
        });
        Add("fx_lantern", New(10, 11).Rect(1, 9, 8, 2, "6c4a30").Rect(3, 1, 4, 1, cap).Ellipse(5, 5.5f, 4, 4, paper).Ellipse(4.6f, 5, 2.4f, 2.6f, glowing).Rect(1, 5, 8, 1, rib));
        Add("fx_rocket", New(4, 12).Rect(1, 0, 2, 4, "ffffff").Rect(1, 4, 2, 4, "ffd060").Rect(1, 8, 2, 2, "f08030").Px(1, 10, Rgba.Hex("f08030", 120)));
        Add("fx_spark", New(5, 5).Rect(2, 0, 1, 5, "ffffff").Rect(0, 2, 5, 1, "ffffff").Px(2, 2, "ffffff").Px(1, 1, Rgba.Hex("ffffff", 160)).Px(3, 1, Rgba.Hex("ffffff", 160)).Px(1, 3, Rgba.Hex("ffffff", 160)).Px(3, 3, Rgba.Hex("ffffff", 160)));
        Add("fx_flash", New(16, 16).Ellipse(8, 8, 7.5f, 7.5f, Rgba.Hex("ffffff", 70)).Ellipse(8, 8, 5, 5, Rgba.Hex("ffffff", 110)).Ellipse(8, 8, 2.4f, 2.4f, "ffffff"));

    }

    private static void Headland()
    {
        Add("heath0", Heath("heath0", false));
        Add("heath1", Heath("heath1", true));
        Add("shingle0", Shingle("shingle0"));
        Add("shingle1", Shingle("shingle1"));
        Add("cliff", SeaCliff());
        Add("cliff_face", SeaCliffFace());
        Add("sea_cave_mouth", SeaCaveMouth());
        Add("brine0", Brine("brine0", false));
        Add("brine1", Brine("brine1", true));

        Add("lighthouse", Lighthouse(false));
        Add("lighthouse_lit", Lighthouse(true));
        Add("lookout_glass", LookoutGlass());
        Add("obstacle_seastair", SeaStair());
        Add("ore_lodestone", LodestoneOre());
        Add("ore_moonstone", MoonstoneOre());

        Add("enemy_petrel", Frames(16, 16, Petrel));
        Add("enemy_drowned", Frames(16, 16, Drowned));
        Add("enemy_wrackling", Frames(16, 16, Wrackling));

        HeadlandGoods();
    }

    private static Canvas Heath(string name, bool bloom)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "5e7a4c");
        Mottle(c, rng, "5e7a4c", 0.07f, 4);
        Speckle(c, rng, "4c6840", 30);
        Speckle(c, rng, "7a9460", 20);
        Speckle(c, rng, "6a5a78", 6);

        if (bloom)
        {
            c.Wrap(3, 4, "b07cc0");
            c.Wrap(4, 4, "d0a4dc");
            c.Wrap(10, 10, "b07cc0");
            c.Wrap(12, 3, "f0d040");
            c.Wrap(6, 12, "f0d040");
            c.Wrap(13, 13, "d0a4dc");
        }

        return c;
    }

    private static Canvas Shingle(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "8a8c92");
        Mottle(c, rng, "8a8c92", 0.06f, 3);
        Speckle(c, rng, "767880", 30);
        Speckle(c, rng, "a4a6ac", 18);

        for (int i = 0; i < 7; i++)
        {
            int x = rng.Next(16);
            int y = rng.Next(16);
            c.Wrap(x, y, "b4b6bc");
            c.Wrap(x + 1, y, "a0a2a8");
            c.Wrap(x, y + 1, "626468");
            c.Wrap(x + 1, y + 1, "626468");
        }

        return c;
    }

    // Seen from above, a sea cliff is a grey, wet crown of rock streaked white by the birds.
    private static Canvas SeaCliff()
    {
        Random rng = Seeded("cliff");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "3c4650");
        Patches(c, rng, "3c4650", 0.07f, 2);
        Speckle(c, rng, "4c5862", 18);
        Chips(c, rng, "5c6874", "4c5862", "262e38", 4);
        c.Wrap(8, 5, "d8dcdc");
        c.Wrap(9, 6, "d8dcdc");
        return c;
    }

    private static Canvas SeaCliffFace()
    {
        Canvas c = RockFace(SeaCliff(), "cliff_face", new Ramp("26303a", "42505c", "7a8a98"), "323e4a", "aebcc8");
        foreach ((int x, int y) in new[] { (1, 15), (2, 15), (3, 14), (9, 15), (10, 14), (11, 15) })
        {
            c.Px(x, y, y == 14 ? "4c8458" : "2c4a44");
        }

        return c;
    }

    // The way into the sea cave, three tiles wide and two high with its foot on the bottom edge: a rounded dark opening with a wet
    // floor, hung with teeth of stone and ringed by boulders, with nothing round them so that the cliff shows.
    private static Canvas SeaCaveMouth()
    {
        Canvas c = New(48, 32);

        for (int y = 9; y < 32; y++)
        {
            for (int x = 8; x < 40; x++)
            {
                float across = (x + 0.5f - 24) / 16f;
                float up = MathF.Max(0, 23 - (y + 0.5f)) / 14f;
                float far = (across * across) + (up * up);

                if (far > 1)
                {
                    continue;
                }

                float depth = (across * across) + ((y - 19) * (y - 19) / 150f);
                c.Px(x, y, depth < 0.2f ? "07080e" : depth < 0.5f ? "0e141c" : across > 0 ? "2a3640" : "17202a");
            }
        }

        c.Rect(14, 27, 20, 1, "14262c").Rect(12, 28, 24, 2, "1e3a40").Rect(10, 30, 28, 2, "2c4e52");
        c.Rect(16, 29, 4, 1, "4c7c80").Rect(27, 30, 5, 1, "6ca0a4").Px(22, 31, "a8d4d8").Px(30, 28, "4c7c80").Px(14, 31, "4c7c80");

        foreach ((int x, int length) in new[] { (15, 4), (19, 2), (26, 5), (31, 3) })
        {
            c.Rect(x, 12, 2, length, "34404a").Rect(x, 12, 1, length + 1, "4c5a66");
        }

        Ramp rock = new("2c3640", "4c5a66", "7a8894");

        foreach ((float x, float y, float rx, float ry) in new[] { (3.5f, 29f, 3.5f, 3f), (44.5f, 29f, 3.5f, 3f), (7f, 26f, 4f, 6f), (41f, 26f, 4f, 6f), (8f, 17f, 4.5f, 5f), (40f, 17f, 4.5f, 5f), (14f, 10.5f, 5.5f, 4.5f), (34f, 10.5f, 5.5f, 4.5f), (24f, 7.5f, 6.5f, 4.5f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, rock), 0.65f);
        }

        foreach ((int x, int y) in new[] { (5, 23), (11, 9), (22, 5), (35, 9), (41, 24), (38, 15) })
        {
            c.Px(x, y, "aebcc8").Px(x + 1, y, "aebcc8");
        }

        c.Rect(4, 30, 4, 1, "4c8458").Px(5, 29, "4c8458").Rect(41, 31, 5, 1, "4c8458").Px(43, 30, "4c8458").Px(8, 20, "d8dcdc").Px(39, 27, "d8dcdc");
        return c;
    }

    private static Canvas Brine(string name, bool shine)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "2c4a54");
        Speckle(c, rng, "24404a", 26);
        Speckle(c, rng, "3c5c68", 20);

        if (shine)
        {
            c.Wrap(3, 4, "7cb4c0");
            c.Wrap(4, 4, "7cb4c0");
            c.Wrap(11, 10, "a4d4dc");
            c.Wrap(9, 13, "7cb4c0");
        }

        return c;
    }

    // A striped tower, a gallery and a lamp room under a red cap; it is drawn 32px taller than its footprint.
    private static Canvas Lighthouse(bool lit)
    {
        Canvas c = New(64, 128);
        Ramp wall = new("b4b0bc", "e8e4e0", "ffffff");
        Ramp red = new("8c2c34", "c8483c", "e8786c");

        if (lit)
        {
            c.Ellipse(38, 30, 15, 13, Rgba.Hex("fff0a0", 70)).Ellipse(38, 30, 10, 9, Rgba.Hex("fff4b8", 90));
        }

        Part(c, l => l.Rect(14, 120, 48, 8, Stone.Mid).Rect(14, 120, 48, 2, Stone.Light).Rect(14, 126, 48, 2, Stone.Dark), 0.65f);

        Part(c, l =>
        {
            for (int y = 44; y <= 124; y++)
            {
                int inset = (124 - y) * 7 / 80;
                int left = 18 + inset;
                int right = 58 - inset;
                bool band = (y is >= 96 and <= 108) || (y is >= 62 and <= 74);
                Ramp tone = band ? red : wall;
                l.Rect(left, y, right - left, 1, tone.Mid);
                l.Rect(left, y, 5, 1, tone.Light);
                l.Rect(right - 7, y, 7, 1, tone.Dark);
            }
        }, 0.7f);

        Rgba glass = lit ? "fcd870" : "35546c";
        c.Rect(36, 82, 4, 8, "2c2430").Rect(37, 83, 2, 6, glass);
        c.Rect(36, 50, 4, 7, "2c2430").Rect(37, 51, 2, 5, glass);

        Part(c, l => l.Rect(32, 100, 16, 24, "7a4c34").Rect(33, 101, 14, 23, "a2683a").Rect(33, 101, 2, 23, "cc9456").Rect(46, 101, 1, 23, "6e4030").Rect(39, 101, 1, 23, "6e4030").Rect(43, 113, 2, 2, "e8c040"), 0.65f);
        c.Rect(33, 99, 14, 2, "6c6c80");

        Part(c, l => l.Rect(21, 40, 34, 4, Iron.Mid).Rect(21, 40, 34, 1, Iron.Light), 0.65f);
        Part(c, l =>
        {
            for (int x = 22; x <= 54; x += 4)
            {
                l.Rect(x, 34, 1, 6, Iron.Mid);
            }

            l.Rect(21, 33, 34, 1, Iron.Light);
        }, 0.55f);

        Part(c, l => l.Rect(28, 20, 20, 20, "3c3c4c"), 0.65f);
        Rgba pane = lit ? "fff0a0" : "5c8098";
        c.Rect(30, 22, 16, 16, pane);

        if (lit)
        {
            c.Rect(34, 25, 8, 10, "ffffff").Rect(36, 27, 4, 6, "ffffe0");
        }
        else
        {
            c.Rect(31, 23, 3, 12, "9cc0d4").Rect(40, 28, 5, 7, "46687c");
        }

        c.Rect(37, 22, 2, 16, "3c3c4c").Rect(30, 29, 16, 1, "3c3c4c");

        Part(c, l => l.Poly(red.Mid, (26, 21), (50, 21), (46, 12), (38, 7), (30, 12)), 0.7f);
        c.Line(30, 13, 26, 21, red.Light).Line(46, 13, 50, 21, red.Dark).Rect(26, 20, 24, 2, red.Dark);
        Part(c, l => l.Rect(37, 1, 2, 7, Iron.Mid).Ellipse(38, 2, 2, 2, Iron.Light), 0.6f);
        return Grounded(c);
    }

    private static Canvas LookoutGlass()
    {
        Canvas c = New(16, 24);
        Part(c, l => l.Line(8, 12, 3, 22, Wood.Mid).Line(9, 12, 13, 22, Wood.Mid).Line(8, 12, 8, 22, Wood.Dark), 0.6f);
        Part(c, l => l.Poly("a87c2c", (2, 6), (4, 3), (12, 9), (10, 12)), 0.65f);
        c.Line(4, 4, 11, 9, "e8c458").Line(3, 6, 10, 11, "7c5418").Rect(2, 5, 2, 3, "d8e8f0").Px(3, 5, "ffffff");
        c.Rect(7, 11, 3, 2, Iron.Mid).Px(7, 11, Iron.Light);
        return c;
    }

    // A stair cut in the rock that the sea has torn open, with its steps still showing and kelp drying over the gap.
    private static Canvas SeaStair()
    {
        Canvas c = New(32, 40);
        Ramp rock = new("34404c", "566470", "8696a2");

        foreach ((int x, int y, float rx, float ry) in new[] { (8, 14, 8f, 8f), (22, 13, 9f, 8f), (15, 27, 10f, 8f), (6, 32, 6f, 6f), (26, 32, 7f, 6f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, rock), 0.65f);
        }

        foreach ((int y, int w) in new[] { (22, 14), (25, 18), (28, 20) })
        {
            Part(c, l => l.Rect(16 - (w / 2), y, w, 3, "9a9aa4").Rect(16 - (w / 2), y, w, 1, "c4c4cc").Rect(16 - (w / 2), y + 2, w, 1, "62626c"), 0.6f);
        }

        c.Line(9, 20, 12, 30, "3c6c48").Line(10, 20, 13, 31, "5c9c5c").Line(20, 22, 22, 33, "3c6c48").Line(23, 24, 25, 34, "5c9c5c");
        c.Px(5, 9, "d8dcdc").Px(6, 10, "d8dcdc").Px(24, 8, "d8dcdc").Px(14, 38, "a4d4dc").Px(15, 38, "ffffff");
        return c;
    }

    private static Canvas LodestoneOre()
    {
        Canvas c = Boulder("ore_lodestone", new Ramp("2c3440", "4c5868", "7c8ca0"));

        foreach ((int x, int y) in new[] { (5, 8), (10, 6), (9, 11) })
        {
            Part(c, l => l.Poly("1c242c", (x - 2, y + 1), (x, y - 2), (x + 2, y), (x + 1, y + 2)), 0.6f);
            c.Px(x, y - 1, "c8d8e8").Px(x + 1, y, "88a4bc");
        }

        c.Line(3, 13, 6, 14, "b4c4d4").Px(12, 12, "e8f0f8");
        return c;
    }

    private static Canvas MoonstoneOre()
    {
        Canvas c = Boulder("ore_moonstone", new Ramp("34404c", "566470", "8696a2"));

        foreach ((int x, int y) in new[] { (5, 8), (10, 6), (9, 11) })
        {
            Part(c, l => l.Ellipse(x, y, 2.4f, 2.2f, "c8d4f4"), 0.6f);
            c.Px(x - 1, y - 1, "ffffff").Px(x, y, "a4b8ec").Px(x + 1, y + 1, "7c98d8");
        }

        return c;
    }

    private static void Petrel(Canvas c, int f)
    {
        Ramp fur = new("2c2c38", "4c4c5c", "7c7c8c");
        int tip = f == 0 ? 3 : 10;
        Part(c, l => l.Poly("3c3c4c", (6, 8), (0, tip), (2, tip + 3), (4, tip + 2), (6, 11)), 0.6f);
        Part(c, l => l.Poly("3c3c4c", (10, 8), (15, tip), (13, tip + 3), (11, tip + 2), (10, 11)), 0.6f);
        Part(c, l => l.Ball(8, 9, 3.6f, 4.2f, fur), 0.6f);
        c.Rect(6, 10, 4, 3, "e8e4e0").Rect(7, 4, 2, 1, "e8e4e0").Px(6, 6, "f8f0a0").Px(9, 6, "f8f0a0").Px(7, 7, "e8a030").Px(8, 7, "e8a030").Px(7, 12, "e8a030").Px(8, 12, "e8a030");
        c.Outline();
    }

    private static void Drowned(Canvas c, int f)
    {
        Ramp skin = new("2c5c5c", "4c8c84", "88c4b4");
        Ramp rag = new("2c3c34", "4c6454", "7c9480");
        int sway = f == 0 ? 0 : 1;
        Part(c, l => l.Rect(4, 12, 3, 3, skin.Dark).Rect(9 + sway, 12, 3, 3, skin.Dark), 0.6f);
        Part(c, l => l.Poly(rag.Mid, (3, 6), (13, 6), (14, 13), (2, 13)), 0.65f);
        c.Line(4, 8, 3, 12, rag.Dark).Line(8, 8, 8, 13, rag.Dark).Line(12, 9, 13, 13, rag.Light).Rect(4, 7, 8, 1, rag.Light);
        Part(c, l => l.Ball(8, 4, 3.4f, 3.2f, skin).Rect(5, 7 + sway, 2, 3, skin.Mid).Rect(10, 7 - sway, 2, 3, skin.Mid), 0.6f);
        c.Px(6, 3, "f4f8a0").Px(10, 3, "f4f8a0").Rect(7, 5, 3, 1, "1c2c2c").Px(4, 1, "3c6c48").Px(11, 1, "3c6c48").Px(4, 2, "3c6c48");
        c.Px(3, 14, "7cb4c0").Px(12, 14, "7cb4c0");
        c.Outline();
    }

    private static void Wrackling(Canvas c, int f)
    {
        Ramp shell = new("4c2c3c", "8c5c5c", "c8947c");
        int lift = f == 0 ? 0 : 1;
        foreach (int x in new[] { 2, 4, 10, 12 })
        {
            Part(c, l => l.Line(x, 11, x + (x < 8 ? -2 : 2), 14 - lift, shell.Dark), 0.55f);
        }

        Part(c, l => l.Ball(8, 9, 6, 4.4f, shell), 0.65f);
        c.Rect(4, 8, 8, 1, shell.Dark).Rect(5, 11, 6, 1, shell.Dark).Px(6, 6, shell.Light).Px(9, 6, shell.Light).Px(11, 7, shell.Light);
        Part(c, l => l.Line(2, 8, 0, 6 + lift, shell.Mid).Line(2, 7, 0, 4 + lift, shell.Light).Line(14, 8, 15, 5 + lift, shell.Mid), 0.55f);
        c.Rect(6, 7, 2, 2, "1c1018").Rect(9, 7, 2, 2, "1c1018").Px(6, 7, "fcec80").Px(9, 7, "fcec80");
        c.Outline();
    }

    private static void HeadlandGoods()
    {
        Drawn("samphire", c =>
        {
            foreach ((int x, int h) in new[] { (4, 8), (7, 11), (10, 9), (12, 6) })
            {
                c.Line(x, 14, x, 14 - h, "4c9c58").Line(x + 1, 14, x + 1, 14 - h + 1, "8cd070");
                c.Px(x - 1, 13 - (h / 2), "4c9c58").Px(x + 2, 12 - (h / 2), "8cd070").Px(x, 14 - h, "b4e890");
            }

            c.Rect(3, 14, 10, 1, "7c6850");
        });

        Drawn("sea_thrift", c =>
        {
            c.Line(8, 15, 8, 8, "4c9c58").Line(5, 15, 5, 10, "4c9c58").Line(11, 15, 11, 10, "4c9c58");
            foreach ((int x, int y) in new[] { (8, 6), (5, 8), (11, 8) })
            {
                c.Ellipse(x, y, 2.3f, 2.3f, "e87cb0").Px(x - 1, y - 1, "fcc0dc").Px(x + 1, y + 1, "b84c84");
            }

            c.Rect(3, 14, 3, 2, "6c9c58").Rect(10, 14, 4, 2, "6c9c58");
        });

        Drawn("limpet", c =>
        {
            Part(c, l => l.Poly("a8a49c", (2, 12), (5, 6), (8, 3), (11, 6), (14, 12)).Rect(2, 11, 12, 2, "8c8880"), 0.65f);
            c.Line(8, 4, 5, 11, "c8c4bc").Line(8, 4, 8, 11, "7c786c").Line(8, 4, 11, 11, "c8c4bc").Px(8, 3, "e8e4dc").Rect(3, 12, 10, 1, "5c584c");
        });

        Drawn("gannet_egg", c =>
        {
            Part(c, l => l.Ellipse(8, 8.5f, 4.6f, 5.6f, "e4e8d4"), 0.65f);
            c.Ellipse(6.5f, 6, 1.8f, 2.4f, "f8fcec").Px(9, 10, "a89c6c").Px(10, 7, "a89c6c").Px(7, 12, "a89c6c").Px(11, 11, "88805c").Rect(5, 13, 6, 1, "b8bca4");
        });

        Drawn("sea_salt", c =>
        {
            Part(c, l => l.Poly("e8ecf0", (2, 13), (4, 8), (8, 5), (12, 8), (14, 13)), 0.65f);
            c.Rect(2, 12, 12, 2, "c4ccd8").Px(6, 8, "ffffff").Px(7, 7, "ffffff").Px(9, 9, "ffffff").Px(5, 11, "ffffff").Px(10, 11, "a4b0c4").Px(8, 10, "b4c0d0");
        });

        Drawn("barnacle", c =>
        {
            Part(c, l => l.Ellipse(8, 11, 7, 3.4f, "5c6068"), 0.65f);

            foreach ((int x, int y, int h) in new[] { (4, 9, 4), (7, 7, 6), (10, 8, 5), (12, 10, 3), (5, 12, 3), (9, 12, 3) })
            {
                Part(c, l => l.Poly("d8d4cc", (x - 1, y + h), (x, y), (x + 1, y + h)).Rect(x - 1, y + h - 1, 3, 1, "a8a49c"), 0.55f);
                c.Px(x, y, "2c2c34");
            }
        });

        Drawn("petrel_feather", c =>
        {
            Part(c, l => l.Poly("3c3c4c", (3, 14), (4, 8), (8, 2), (12, 1), (12, 5), (9, 11)), 0.65f);
            c.Line(3, 14, 12, 1, "c8c8d4").Line(5, 10, 8, 9, "5c5c70").Line(6, 7, 9, 6, "5c5c70").Line(8, 4, 11, 4, "5c5c70").Px(12, 2, "ffffff").Px(11, 2, "e8e4e0").Px(12, 3, "e8e4e0");
        });

        Drawn("lodestone", c =>
        {
            Part(c, l => l.Poly("4c5868", (2, 12), (3, 6), (8, 3), (13, 6), (14, 12), (10, 14), (4, 14)), 0.65f);
            c.Poly("7c8ca0", (3, 7), (8, 4), (10, 5), (6, 8), (3, 10)).Rect(11, 8, 3, 4, "2c3440").Px(6, 6, "e8f0f8").Px(9, 5, "c8d8e8");
            c.Line(4, 11, 6, 12, "c8d8e8").Px(2, 13, "b4c4d4").Px(13, 13, "b4c4d4").Px(8, 11, "28303c");
        });

        Drawn("moonstone", c =>
        {
            Part(c, l => l.Ellipse(8, 8.5f, 5.4f, 5, "c8d4f4"), 0.65f);
            c.Ellipse(8, 9, 4, 3.6f, "dce4fc").Ellipse(6.5f, 6.5f, 2.2f, 1.6f, "ffffff").Ellipse(9.5f, 10.5f, 2.2f, 1.6f, "a4b8ec").Px(11, 8, "8cb0f0").Px(10, 7, "bcd0fc");
        });

        string[] fish =
        [
            "..............",
            "..............",
            "..............",
            ".......44.....",
            "4....33344....",
            "44..3333333...",
            "442322222223..",
            ".4422522522k2.",
            ".442222222222.",
            "442111111112..",
            "44..1111411...",
            "4.....44......",
            "..............",
            "..............",
        ];
        Item("blenny", With(('1', "e8d8a0"), ('2', "88a064"), ('3', "587040"), ('4', "a8883c"), ('5', "d8c868")),
            "..............",
            "..............",
            "..............",
            "..............",
            "........33....",
            "4...3333333...",
            "444322222223..",
            ".4422522522k2.",
            ".442222222222.",
            "4421111111112.",
            "44..1111111...",
            "4.............",
            "..............",
            "..............");
        Item("wrasse", With(('1', "e8c898"), ('2', "58a468"), ('3', "2c6c48"), ('4', "e87c40"), ('5', "f8d878")), fish);
        Item("cod", With(('1', "f0ecd8"), ('2', "a8985c"), ('3', "6c6034"), ('4', "8c8048"), ('5', "d8c890")), fish);
        Item("conger", With(('1', "bcc4cc"), ('2', "5c6c7c"), ('3', "34404c"), ('4', "4c5c6c"), ('5', "8c9cac")),
            "..............",
            ".........3333.",
            "........33222.",
            "........322k2.",
            "........2222..",
            "........221...",
            "..333...221...",
            ".33223..221...",
            ".322223.221...",
            ".221.222221...",
            "42....2211....",
            "44.....11.....",
            "4.............",
            "..............");

        foreach (string kind in new[] { "blenny", "wrasse", "cod", "conger" })
        {
            SmokedFish(kind);
        }

        Roe("blenny", "e8b848", "587040");
        Roe("wrasse", "e87c40", "2c6c48");
        Roe("cod", "d8c890", "6c6034");
        Roe("conger", "dce4e8", "34404c");

        Drawn("lamp_oil", c =>
        {
            Part(c, l => l.Rect(4, 5, 8, 9, "d8ecf4").Rect(6, 3, 4, 3, "d8ecf4"), 0.65f);
            c.Rect(6, 1, 4, 2, "8c5a38").Rect(5, 8, 6, 5, "e8a830").Rect(5, 8, 6, 1, "fcd870").Rect(5, 12, 6, 1, "b4701c").Px(5, 5, "ffffff").Px(5, 6, "ffffff");
        });

        Drawn("ship_biscuit", c =>
        {
            Part(c, l => l.Ellipse(8, 8.5f, 6.2f, 5.4f, "d8b078"), 0.65f);
            c.Ellipse(8, 8, 5, 4, "e8c898").Rect(4, 11, 8, 1, "a87c48");

            foreach ((int x, int y) in new[] { (5, 6), (8, 5), (11, 6), (6, 9), (10, 9), (8, 8) })
            {
                c.Px(x, y, "7c5428");
            }
        });

        Drawn("samphire_salad", c =>
        {
            Part(c, l => l.Ellipse(8, 11, 7, 3.4f, "e8e0d0").Rect(1, 9, 14, 3, "e8e0d0"), 0.65f);
            c.Rect(2, 11, 12, 1, "b8ac98").Ellipse(8, 9, 5.6f, 2.4f, "4c9c58");

            foreach ((int x, int y) in new[] { (4, 8), (6, 6), (9, 6), (11, 8), (8, 8) })
            {
                c.Line(x, y + 1, x + 1, y - 1, "8cd070");
            }

            c.Px(6, 9, "e8c030").Px(10, 9, "e8c030").Px(8, 10, "d84c3c");
        });

        Drawn("cod_stew", c =>
        {
            Part(c, l => l.Ellipse(8, 11, 7, 3.4f, "7c6c7c").Rect(1, 9, 14, 3, "7c6c7c"), 0.65f);
            c.Rect(2, 11, 12, 1, "4c3c4c").Ellipse(8, 9, 5.6f, 2.4f, "e8d8b0");
            c.Rect(5, 8, 3, 2, "f8f4e8").Rect(9, 9, 2, 1, "f8f4e8").Px(7, 9, "e87c40").Px(10, 8, "4c9c58").Px(5, 10, "c8a048");
            c.Px(6, 4, "e8e4ec").Px(7, 3, "d8d4dc").Px(10, 5, "e8e4ec").Px(9, 2, "d8d4dc");
        });

        Drawn("sea_boots", c =>
        {
            foreach (int x in new[] { 1, 8 })
            {
                Part(c, l => l.Rect(x + 2, 3, 4, 8, "2c5c74").Rect(x + 2, 9, 5, 3, "2c5c74").Rect(x + 2, 3, 4, 1, "4c8cac"), 0.65f);
                c.Rect(x + 2, 5, 4, 1, "f0c030");
                Part(c, l => l.Rect(x + 1, 12, 7, 2, "1c3444").Rect(x + 1, 12, 7, 1, "6cb0cc"), 0.65f);
            }
        });

        Canvas lamp = New(16, 24);
        Part(lamp, l => l.Rect(7, 8, 2, 14, Iron.Mid).Rect(4, 21, 8, 2, Iron.Dark), 0.65f);
        Part(lamp, l => l.Rect(4, 2, 8, 8, "35546c").Rect(5, 3, 6, 6, "fcc848").Rect(6, 4, 4, 4, "fff4b0").Rect(3, 1, 10, 2, "a22c34").Rect(7, 0, 2, 1, Iron.Light), 0.65f);
        lamp.Rect(7, 3, 2, 6, "35546c");
        Add("harbor_lamp", lamp);
        Drawn("harbor_lamp", c =>
        {
            Part(c, l => l.Rect(7, 8, 2, 6, Iron.Mid).Rect(4, 14, 8, 1, Iron.Dark), 0.65f);
            Part(c, l => l.Rect(4, 2, 8, 7, "35546c").Rect(5, 3, 6, 5, "fcc848").Rect(6, 4, 4, 3, "fff4b0").Rect(3, 1, 10, 2, "a22c34"), 0.65f);
        });

        Canvas buoy = New(16, 16);
        Part(buoy, l => l.Ellipse(8, 10, 5.4f, 5, "e8e4e0").Rect(3, 8, 10, 2, "d8483c").Rect(4, 12, 8, 2, "d8483c").Rect(7, 1, 2, 5, Iron.Mid), 0.65f);
        buoy.Ellipse(8, 10, 5.4f, 1.1f, "c8483c").Px(5, 7, "ffffff").Px(6, 6, "ffffff").Ellipse(8, 2, 1.6f, 1.6f, "e8c040").Px(11, 11, "b4b0bc");
        Add("buoy", buoy);
        Add("item_buoy", buoy.Outline());

        Canvas anchor = New(16, 24);
        Part(anchor, l => l.Rect(7, 4, 2, 15, Iron.Mid).Rect(7, 4, 1, 15, Iron.Light).Rect(4, 7, 8, 2, Iron.Mid).Line(2, 14, 4, 20, Iron.Mid).Line(14, 14, 12, 20, Iron.Mid).Line(3, 20, 8, 22, Iron.Mid).Line(13, 20, 8, 22, Iron.Mid), 0.65f);
        anchor.Ellipse(8, 3, 2.2f, 2.2f, Iron.Mid).Ellipse(8, 3, 1, 1, "2c2c3c").Px(2, 14, Iron.Light).Px(14, 14, Iron.Light).Line(10, 3, 13, 6, "a87c48");
        Add("anchor", anchor);
        Drawn("anchor", c =>
        {
            Part(c, l => l.Rect(7, 2, 2, 11, Iron.Mid).Rect(4, 5, 8, 2, Iron.Mid).Line(2, 10, 4, 14, Iron.Mid).Line(14, 10, 12, 14, Iron.Mid).Line(3, 14, 8, 15, Iron.Mid).Line(13, 14, 8, 15, Iron.Mid), 0.65f);
            c.Ellipse(8, 2, 1.6f, 1.6f, Iron.Light);
        });

        Drawn("keepsake_halvard", c =>
        {
            Part(c, l => l.Ellipse(4.5f, 5, 3.4f, 3.4f, "d8a830").Rect(7, 4, 7, 2, "d8a830").Rect(11, 6, 2, 3, "d8a830").Rect(13, 6, 1, 2, "d8a830"), 0.65f);
            c.Ellipse(4.5f, 5, 1.4f, 1.4f, "2c2430").Px(3, 3, "fcec80").Line(8, 4, 12, 4, "fcec80").Px(11, 9, "a87c1c");
        });
    }

    private static void HalvardDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int doorTop = frame.DoorTop;
        Part(c, l => l.Box(center - 6, doorTop - 9, 12, 9, PaleWood), 0.65f);
        c.Rect(center - 3, doorTop - 8, 6, 1, "e8e0d0").Rect(center - 3, doorTop - 2, 6, 1, "e8e0d0").Ellipse(center, doorTop - 5, 2.6f, 2.6f, "fcd860").Ellipse(center, doorTop - 5, 1.4f, 1.4f, "fff4b0");

        Part(c, l => l.Ellipse(w - 8, bottom - 6, 6, 6, "e8e4e0").Rect(w - 14, bottom - 7, 12, 2, "d8483c").Ellipse(w - 8, bottom - 6, 2.4f, 2.4f, "5c4c3c"), 0.65f);
        Part(c, l => l.Rect(2, bottom - 9, 9, 10, Wood.Mid).Rect(2, bottom - 9, 2, 10, Wood.Light).Rect(2, bottom - 6, 9, 1, Iron.Mid), 0.65f);
        c.Rect(3, bottom - 9, 7, 2, "3c3028").Px(5, bottom - 9, "a8a090");

        if (tier > 1)
        {
            Lantern(c, center - 15, doorTop + 1);
            Lantern(c, center + 15, doorTop + 1);
        }
    }

    private static void HalvardShoulders(Canvas c)
    {
        Part(c, l => l.Rect(17, 36, 14, 3, "2c4c74").Rect(15, 37, 2, 4, "e8c040").Rect(31, 37, 2, 4, "e8c040"), 0.55f);
        c.Px(15, 41, "a87c1c").Px(32, 41, "a87c1c").Rect(18, 37, 12, 1, "e8e4e0");
    }

    private static void HalvardPortrait(Canvas c)
    {
        Rgba beard = "d4d0d8";
        Part(c, l => l.Poly(beard, (14, 26), (20, 31), (24, 35), (28, 31), (34, 26), (33, 34), (28, 40), (20, 40), (15, 34)), 0.6f);
        c.Rect(21, 27, 6, 1, "a4a0ac").Rect(22, 30, 4, 1, "e8a888").Rect(14, 14, 20, 2, "1c3050").Rect(16, 12, 16, 2, "2c4c74").Px(24, 12, "e8c040").Px(23, 12, "e8c040");
    }
}

// The Steaming Hollow: warm rock, hot pools and the snow that lies round them, the bathhouse, what grows and lives there, and the keeper.
static partial class Art
{
    private static void Hollow()
    {
        Add("tuff0", Tuff("tuff0", false));
        Add("tuff1", Tuff("tuff1", true));
        Add("tuff_wet0", TuffWet("tuff_wet0"));
        Add("tuff_wet1", TuffWet("tuff_wet1"));
        Add("tuff_snow0", TuffSnow("tuff_snow0"));
        Add("tuff_snow1", TuffSnow("tuff_snow1"));
        Add("onsen0", OnsenWater(0));
        Add("onsen1", OnsenWater(1));

        Add("bluff", Bluff());
        Add("bluff_face", BluffFace());
        Add("bathhouse", Bathhouse());
        Add("bamboo", BambooClump());
        Add("ore_sulphur", SulphurOre());
        Add("ore_saltcrust", SaltCrustOre());
        Add("obstacle_hollowfall", HollowFall());
        Add("soak_ripple", SoakRipple());
        Add("enemy_vapor_wisp", Frames(16, 16, VaporWisp));
        Add("enemy_tuskhog", Frames(24, 16, Tuskhog));
        HollowGoods();
    }

    private static Canvas Tuff(string name, bool moss)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "b8a28e");
        Mottle(c, rng, "b8a28e", 0.06f, 3);
        Speckle(c, rng, "a8927e", 34);
        Speckle(c, rng, "c9b6a2", 24);
        Speckle(c, rng, "d6aa80", 7);

        for (int i = 0; i < 5; i++)
        {
            int x = rng.Next(16);
            int y = rng.Next(16);
            c.Wrap(x, y, "8a7664");
            c.Wrap(x + 1, y + 1, "d4c4b0");
        }

        if (moss)
        {
            c.Wrap(3, 4, "7c9c58");
            c.Wrap(4, 4, "98b872");
            c.Wrap(3, 5, "5c7c44");
            c.Wrap(11, 11, "7c9c58");
            c.Wrap(12, 11, "98b872");
            c.Wrap(12, 12, "5c7c44");
        }

        return c;
    }

    private static Canvas TuffWet(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "8e7a6c");
        Mottle(c, rng, "8e7a6c", 0.07f, 3);
        Speckle(c, rng, "7c6a5e", 34);
        Speckle(c, rng, "a49080", 20);

        foreach ((int x, int y) in new[] { (3, 3), (10, 7), (5, 12) })
        {
            c.Wrap(x, y, "b4c8cc");
            c.Wrap(x + 1, y, "d8eaec");
            c.Wrap(x + 2, y, "b4c8cc");
        }

        return c;
    }

    private static Canvas TuffSnow(string name)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "eef2f8");
        Speckle(c, rng, "d6dfee", 30);
        Speckle(c, rng, "ffffff", 20);
        Speckle(c, rng, "b8c8de", 10);
        c.Wrap(4, 10, "a89484");
        c.Wrap(5, 10, "c4b4a4");
        c.Wrap(12, 4, "a89484");
        return c;
    }

    private static Canvas OnsenWater(int frame)
    {
        Random rng = Seeded("onsen");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "62c4c0");
        Speckle(c, rng, "56b8b8", 30);
        Speckle(c, rng, "84dcd4", 22);
        Speckle(c, rng, "b8ece0", 8);

        foreach ((int x, int y) in frame == 0 ? new[] { (2, 3), (9, 10), (13, 5) } : [(6, 6), (12, 13), (3, 11)])
        {
            c.Wrap(x, y, "d8fff4");
            c.Wrap(x + 1, y, "f4fffc");
            c.Wrap(x + 2, y, "d8fff4");
            c.Wrap(x + 1, y + 1, "7cd0c8");
        }

        foreach ((int x, int y) in new[] { (5, 12), (6, 11), (7, 10) })
        {
            c.Wrap(x + (frame * 5), y - (frame * 4), Rgba.Hex("f4fcff", 150));
        }

        return c;
    }

    private static Canvas Bluff()
    {
        Random rng = Seeded("bluff");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "5e443e");
        Patches(c, rng, "5e443e", 0.07f, 2);
        Speckle(c, rng, "6c4e44", 18);
        Chips(c, rng, "7c5a4c", "6c4e44", "382620", 4);
        c.Wrap(8, 5, "d8a448");
        c.Wrap(9, 6, "e8c460");
        c.Wrap(4, 12, "d8a448");
        return c;
    }

    private static Canvas BluffFace()
    {
        Canvas c = RockFace(Bluff(), "bluff_face", new Ramp("3c2a26", "5c443c", "906e5c"), "4c3630", "bc9680");
        return c.Px(12, 12, "e8c460").Px(11, 13, "c89438");
    }

    private static Canvas SoakRipple()
    {
        Canvas c = New(22, 8);
        c.Ellipse(11, 4.5f, 10.5f, 3.4f, Rgba.Hex("62c4c0", 200)).Ellipse(11, 4.5f, 8, 2.2f, Rgba.Hex("84dcd4", 220));
        c.Line(3, 4, 7, 4, "d8fff4").Line(13, 5, 18, 5, "d8fff4").Px(10, 3, "ffffff").Px(15, 3, "ffffff");
        return c;
    }

    // A bank of rust-stained rock with a pale crust of mineral salts, fallen across the way into the hollow.
    private static Canvas HollowFall()
    {
        Canvas c = New(32, 40);
        Ramp rock = new("3c2a26", "6c4c42", "9a7462");

        foreach ((int x, int y, float rx, float ry) in new[] { (8, 14, 8f, 8f), (22, 13, 9f, 8f), (15, 27, 10f, 8f), (6, 32, 6f, 6f), (26, 32, 7f, 6f) })
        {
            Part(c, l => l.Ball(x, y, rx, ry, rock), 0.65f);
        }

        foreach ((int y, int w) in new[] { (22, 14), (25, 18), (28, 20) })
        {
            Part(c, l => l.Rect(16 - (w / 2), y, w, 3, "a8947c").Rect(16 - (w / 2), y, w, 1, "d4c4a8").Rect(16 - (w / 2), y + 2, w, 1, "6c5c4c"), 0.6f);
        }

        c.Line(9, 20, 12, 30, "d8a448").Line(10, 20, 13, 31, "f0cc60").Line(20, 22, 22, 33, "d8a448").Line(23, 24, 25, 34, "f0cc60");
        c.Px(5, 9, "f4ecd8").Px(6, 10, "f4ecd8").Px(24, 8, "f4ecd8").Px(14, 38, "e8f4f0").Px(15, 38, "ffffff");

        foreach ((int x, int y) in new[] { (10, 4), (19, 2), (27, 5) })
        {
            c.Px(x, y, Rgba.Hex("ffffff", 170)).Px(x + 1, y - 1, Rgba.Hex("ffffff", 120));
        }

        return c;
    }

    private static Canvas BambooClump()
    {
        Canvas c = New(16, 32);
        Ramp cane = new("3c6c34", "6cb048", "b4e07c");

        foreach ((int x, int top) in new[] { (4, 3), (8, 0), (11, 6) })
        {
            Part(c, l => l.Rect(x, top, 3, 30 - top, cane.Mid).Rect(x, top, 1, 30 - top, cane.Light).Rect(x + 2, top, 1, 30 - top, cane.Dark), 0.6f);

            for (int y = top + 5; y < 29; y += 7)
            {
                c.Rect(x - 1, y, 5, 1, cane.Dark).Px(x - 1, y, "d8f0a0");
            }

            c.Line(x + 2, top + 6, x + 6, top + 4, cane.Mid).Line(x, top + 13, x - 4, top + 11, cane.Mid);
            c.Rect(x + 5, top + 3, 3, 1, cane.Light).Rect(x - 5, top + 10, 3, 1, cane.Light);
        }

        c.Rect(2, 29, 12, 2, "6c5c4c").Rect(3, 28, 4, 1, "5c9c48").Rect(9, 28, 4, 1, "5c9c48");
        return c;
    }

    private static Canvas SulphurOre()
    {
        Canvas c = Boulder("ore_sulphur", new Ramp("5c4c44", "8c7468", "b8a090"));

        foreach ((int x, int y) in new[] { (5, 8), (10, 6), (9, 11), (6, 12) })
        {
            Part(c, l => l.Ellipse(x, y, 2.2f, 1.9f, "e8d030"), 0.6f);
            c.Px(x - 1, y - 1, "fff890").Px(x, y, "f4e458").Px(x + 1, y + 1, "b89c18");
        }

        return c;
    }

    private static Canvas SaltCrustOre()
    {
        Canvas c = Boulder("ore_saltcrust", new Ramp("6c6460", "a49c94", "d8d0c8"));

        foreach ((int x, int y) in new[] { (5, 8), (10, 6), (9, 11) })
        {
            Part(c, l => l.Poly("f4f4f0", (x - 2, y + 1), (x - 1, y - 2), (x + 1, y - 2), (x + 2, y + 1)), 0.6f);
            c.Px(x, y - 1, "ffffff").Px(x + 1, y, "d8e4ec").Px(x - 1, y, "c8d8e4");
        }

        c.Px(3, 12, "ffffff").Px(12, 12, "e8f0f4");
        return c;
    }

    private static void VaporWisp(Canvas c, int f)
    {
        int rise = f == 0 ? 0 : 1;
        Part(c, l => l.Ellipse(8, 8 - rise, 5.4f, 5.6f, Rgba.Hex("e8f6f4", 235)), 0.5f);
        Part(c, l => l.Poly(Rgba.Hex("e8f6f4", 235), (4, 11 - rise), (2, 14), (5, 13), (7, 15), (9, 13), (12, 15), (13, 12 - rise)), 0.5f);
        c.Ellipse(8, 9 - rise, 3.6f, 3.2f, Rgba.Hex("c8e6e4", 200)).Ellipse(6.5f, 6 - rise, 2f, 1.6f, "ffffff");
        c.Rect(5, 7 - rise, 2, 2, "3c5c6c").Rect(9, 7 - rise, 2, 2, "3c5c6c").Px(5, 7 - rise, "f4ffb0").Px(9, 7 - rise, "f4ffb0").Rect(7, 11 - rise, 3, 1, "3c5c6c");
        c.Px(3, 3 + rise, Rgba.Hex("ffffff", 160)).Px(12, 2 + rise, Rgba.Hex("ffffff", 160)).Px(13, 4, Rgba.Hex("ffffff", 120));
    }

    private static void Tuskhog(Canvas c, int f)
    {
        Ramp fur = new("4c3c38", "7c665c", "ac9484");
        int bob = f;
        int a = f == 0 ? 0 : 1;

        foreach ((int x, int lean) in new[] { (4, -a), (8, a), (13, -a), (16, a) })
        {
            c.Line(x, 11, x + lean, 14, fur.Dark).Line(x + 1, 11, x + 1 + lean, 14, fur.Dark).Rect(x + lean, 14, 2, 1, "2c1c20");
        }

        c.Ball(10, 8 + bob, 8, 5, fur);
        c.Ball(17, 9 + bob, 4.5f, 4, fur);
        c.Line(5, 3 + bob, 14, 3 + bob, "3c2c28");

        foreach (int x in new[] { 6, 8, 10, 12, 14 })
        {
            c.Px(x, 2 + bob, "3c2c28").Px(x - 1, 4 + bob, "3c2c28");
        }

        c.Rect(19, 9 + bob, 3, 4, "c88078").Rect(19, 9 + bob, 3, 1, "e4a498").Px(21, 11 + bob, "6c3438");
        c.Poly(fur.Dark, (14, 5 + bob), (14, 1 + bob), (18, 5 + bob));
        c.Line(2, 7 + bob, 1, 5 + bob, fur.Mid);
        c.Ellipse(8, 7 + bob, 3, 2, Rgba.Hex("e8d030", 120));
        c.Outline();
        c.Rect(17, 7 + bob, 1, 2, "1c0c14").Px(17, 7 + bob, "ffb030");
        c.Px(18, 12 + bob, "f8f0dc").Px(18, 13 + bob, "f8f0dc").Px(19, 13 + bob, "f8f0dc").Px(20, 13 + bob, "f8f0dc").Px(21, 12 + bob, "f8f0dc").Px(21, 11 + bob, "f8f0dc");
        c.Px(6, 0 + bob, Rgba.Hex("ffffff", 150)).Px(10, 0, Rgba.Hex("ffffff", 120));
    }

    // A wooden bathhouse with a blue curtain over its door, a tiled roof and lanterns.
    private static Canvas Bathhouse()
    {
        Canvas c = New(116, 112);
        Ramp roof = new("34485c", "5c7c98", "8cacc4");
        Ramp timber = new("3c2820", "5c4030", "7c5c44");
        Ramp plaster = new("c8bca4", "f0e8d8", "fffcf0");

        Part(c, l => l.Rect(4, 102, 108, 10, "9c8a78").Rect(4, 102, 108, 2, "c4b4a0").Rect(4, 110, 108, 2, "6c5c50"), 0.65f);
        Part(c, l => l.Rect(10, 56, 96, 48, plaster.Mid), 0.65f);
        c.Rect(10, 62, 96, 3, plaster.Dark);

        foreach (int x in new[] { 10, 32, 46, 68, 92, 103 })
        {
            Part(c, l => l.Rect(x, 56, 3, 48, timber.Mid).Rect(x, 56, 1, 48, timber.Light).Rect(x + 2, 56, 1, 48, timber.Dark), 0.6f);
        }

        Part(c, l => l.Rect(10, 80, 96, 3, timber.Mid).Rect(10, 80, 96, 1, timber.Light), 0.6f);
        foreach (int x in new[] { 30, 60, 84 })
        {
            Part(c, l => l.Rect(x, 2, 6, 20, "8c7a6c").Rect(x, 2, 6, 2, "bcaa98"), 0.6f);
        }

        Roof(c, roof, (1, 62), (18, 16), (98, 16), (115, 62));
        Part(c, l => l.Rect(16, 12, 84, 4, timber.Mid).Rect(16, 12, 84, 1, timber.Light), 0.6f);
        Roof(c, roof, (36, 64), (58, 30), (80, 64));
        Part(c, l => l.Poly(plaster.Mid, (42, 62), (58, 40), (74, 62)).Ellipse(58, 53, 5, 5, timber.Mid).Ellipse(58, 53, 3.4f, 3.4f, "7cb4c4").Line(58, 49, 58, 57, timber.Mid).Line(54, 53, 62, 53, timber.Mid));

        c.Px(33, 2, Rgba.Hex("ffffff", 200)).Px(63, 3, Rgba.Hex("ffffff", 160));

        Door(c, 58, 103, 18, 28, new Ramp("3c2820", "6c4a36", "9c7458"));
        Part(c, l => l.Rect(47, 70, 22, 16, "2c5c9c").Rect(47, 70, 22, 1, "4c84c8"), 0.6f);
        c.Rect(57, 70, 1, 16, "1c3c6c").Rect(58, 70, 1, 16, "1c3c6c").Px(51, 76, "f4f4ff").Px(52, 77, "f4f4ff").Px(53, 76, "f4f4ff").Px(63, 76, "f4f4ff").Px(64, 77, "f4f4ff").Px(65, 76, "f4f4ff");

        foreach (int x in new[] { 18, 88 })
        {
            Part(c, l => l.Ellipse(x + 5, 92, 6.5f, 6.5f, timber.Mid), 0.6f);
            c.Ellipse(x + 5, 92, 4.8f, 4.8f, "7cb4c4").Line(x + 1, 92, x + 9, 92, timber.Mid).Line(x + 5, 88, x + 5, 96, timber.Mid).Px(x + 3, 90, "d8f0f4");
        }

        Lantern(c, 40, 86);
        Lantern(c, 76, 86);
        Part(c, l => l.Rect(16, 68, 14, 9, "a2683a").Rect(16, 68, 14, 1, "cc9456"), 0.6f);
        c.Line(18, 70, 20, 74, "f4f4ff").Line(20, 74, 22, 70, "f4f4ff").Line(22, 70, 24, 74, "f4f4ff").Line(24, 74, 26, 70, "f4f4ff");
        Part(c, l => l.Rect(96, 96, 12, 7, Wood.Mid).Rect(96, 96, 12, 1, Wood.Light).Rect(96, 99, 12, 1, Iron.Mid), 0.6f);
        c.Rect(97, 96, 10, 2, "62c4c0");
        return Grounded(c);
    }

    private static void HollowGoods()
    {
        Drawn("steam_fern", c =>
        {
            foreach ((int x, int tip) in new[] { (3, 3), (6, 1), (9, 2), (12, 4) })
            {
                c.Line(8, 15, x, tip, "3c8c4c");

                for (int y = tip + 2; y < 13; y += 3)
                {
                    int t = 8 + ((x - 8) * (15 - y) / (15 - tip));
                    c.Px(t - 1, y, "6cc468").Px(t + 1, y, "6cc468").Px(t - 2, y + 1, "a4e48c").Px(t + 2, y + 1, "a4e48c");
                }
            }

            c.Rect(5, 14, 6, 2, "7c6850").Px(7, 15, "5c4c38");
        });

        Drawn("yuzu", c =>
        {
            Part(c, l => l.Ellipse(8, 9.5f, 5.6f, 5.2f, "f0c830"), 0.65f);
            c.Ellipse(6.5f, 7.5f, 2.4f, 1.8f, "fce87c").Px(10, 12, "c89c18").Px(11, 10, "d8ac20").Px(6, 11, "d8ac20");
            c.Rect(7, 3, 2, 2, "5c3c24").Poly("4c9c48", (9, 3), (14, 1), (13, 5)).Px(12, 2, "8cd070");
        });

        Drawn("onsen_cress", c =>
        {
            foreach ((int x, int y) in new[] { (4, 8), (8, 5), (11, 9), (6, 11), (10, 12) })
            {
                c.Ellipse(x, y, 2.4f, 2.2f, "58b048").Px(x - 1, y - 1, "98e080").Px(x + 1, y + 1, "38783c");
                c.Line(x, y + 2, 8, 15, "3c783c");
            }

            c.Rect(5, 14, 6, 2, "7c6850");
        });

        Drawn("mineral_salts", c =>
        {
            Part(c, l => l.Rect(2, 8, 12, 6, "e8e4dc").Rect(4, 5, 8, 4, "f4f2ec"), 0.65f);
            c.Rect(2, 12, 12, 2, "c4bcb0").Rect(4, 5, 8, 1, "ffffff").Px(5, 9, "ffffff").Px(9, 10, "ffffff").Px(11, 7, "d4e4ec").Px(7, 7, "d4e4ec").Px(6, 12, "a89c90").Px(10, 11, "f0d890");
        });

        string[] fish =
        [
            "..............",
            "..............",
            "..............",
            ".......44.....",
            "4....33344....",
            "44..3333333...",
            "442322222223..",
            ".4422522522k2.",
            ".442222222222.",
            "442111111112..",
            "44..1111411...",
            "4.....44......",
            "..............",
            "..............",
        ];
        Item("steam_loach", With(('1', "ecdcb0"), ('2', "b89c6c"), ('3', "7c6444"), ('4', "98743c"), ('5', "e0c898")),
            "..............",
            "..............",
            "..............",
            "..............",
            "..............",
            ".4..333333....",
            "4443222222233.",
            ".4425222225k2.",
            ".4422222222223",
            "..421111111121",
            "..4..1111111..",
            "..............",
            "..............",
            "..............");
        Item("copper_koi", With(('1', "f8ecd8"), ('2', "e0742c"), ('3', "a8481c"), ('4', "f09c48"), ('5', "fcd0a0")), fish);
        Item("hollow_catfish", With(('1', "b0a8b4"), ('2', "6c6478"), ('3', "403c4c"), ('4', "58506a"), ('5', "9c94a8")),
            "..............",
            "..............",
            "..............",
            "..3...........",
            "..33.3333.....",
            ".4.3322222333.",
            "44432222222223",
            ".44252225k2222",
            ".4422222222222",
            ".4421111111112",
            "...41111111...",
            "......4..4....",
            "..............",
            "..............");

        foreach (string kind in new[] { "steam_loach", "copper_koi", "hollow_catfish" })
        {
            SmokedFish(kind);
        }

        Roe("steam_loach", "d8a850", "8c7c4c");
        Roe("copper_koi", "f0742c", "a8481c");
        Roe("hollow_catfish", "c0b8cc", "58506a");

        Drawn("onsen_egg", c =>
        {
            Part(c, l => l.Ellipse(8, 9.5f, 4.6f, 5.4f, "f4e8d0"), 0.65f);
            c.Ellipse(6.5f, 7, 1.8f, 2.4f, "fffaf0").Px(10, 11, "d8c4a0").Px(9, 13, "c8b490");
            c.Ellipse(8, 14, 6, 1.6f, Rgba.Hex("c8dcdc", 220)).Px(4, 13, "e8f4f0").Px(12, 14, "e8f4f0");
            c.Px(5, 1, Rgba.Hex("ffffff", 170)).Px(6, 2, Rgba.Hex("ffffff", 130)).Px(10, 0, Rgba.Hex("ffffff", 140));
        });

        Drawn("steamed_bun", c =>
        {
            Part(c, l => l.Ellipse(8, 9.5f, 6.4f, 5, "fcf4e4").Rect(2, 12, 12, 3, "d8b078"), 0.65f);
            c.Ellipse(6.5f, 7, 3, 1.8f, "ffffff").Rect(3, 13, 10, 1, "b88c54").Px(9, 9, "e8dcc4").Px(11, 10, "e8dcc4").Rect(7, 11, 2, 1, "e8dcc4");
            c.Px(4, 2, Rgba.Hex("ffffff", 170)).Px(5, 1, Rgba.Hex("ffffff", 130)).Px(11, 1, Rgba.Hex("ffffff", 140));
        });

        Drawn("yuzu_tea", c =>
        {
            Part(c, l => l.Rect(3, 6, 9, 8, "f4f0e8").Rect(11, 8, 3, 3, "f4f0e8"), 0.65f);
            c.Rect(4, 7, 7, 3, "e8b838").Rect(4, 7, 7, 1, "f8d870").Rect(3, 13, 9, 1, "c8c0b4").Rect(12, 9, 1, 1, "bcb4a8").Px(9, 6, "f0c830").Px(8, 6, "fce87c");
            c.Px(6, 2, Rgba.Hex("ffffff", 170)).Px(7, 3, Rgba.Hex("ffffff", 130)).Px(9, 1, Rgba.Hex("ffffff", 140));
        });

        Canvas steamer = New(16, 24);
        Part(steamer, l => l.Rect(1, 14, 14, 9, "9c8a78").Rect(1, 14, 14, 2, "c4b4a0").Rect(1, 21, 14, 2, "6c5c50"), 0.65f);
        Part(steamer, l => l.Rect(3, 7, 10, 8, "d8b070").Rect(3, 7, 10, 1, "ecca8c").Rect(2, 5, 12, 3, "c89850").Rect(2, 5, 12, 1, "ecca8c"), 0.65f);

        foreach (int x in new[] { 5, 8, 11 })
        {
            steamer.Rect(x, 9, 1, 5, "a07c3c");
        }

        steamer.Rect(3, 17, 10, 3, "3c3c48").Rect(4, 18, 8, 1, Rgba.Hex("fff0a0", 230)).Px(8, 3, Rgba.Hex("ffffff", 180)).Px(7, 2, Rgba.Hex("ffffff", 130)).Px(9, 1, Rgba.Hex("ffffff", 140));
        Add("steam_cooker", steamer);
        Drawn("steam_cooker", c =>
        {
            Part(c, l => l.Rect(2, 9, 12, 5, "9c8a78").Rect(2, 9, 12, 1, "c4b4a0"), 0.65f);
            Part(c, l => l.Rect(3, 4, 10, 6, "d8b070").Rect(3, 4, 10, 1, "ecca8c").Rect(2, 2, 12, 3, "c89850"), 0.65f);
            c.Px(7, 0, Rgba.Hex("ffffff", 170)).Px(9, 1, Rgba.Hex("ffffff", 130));
        });

        Canvas tub = New(16, 16);
        Part(tub, l => l.Ellipse(8, 9, 7.4f, 5.4f, "a2683a").Rect(1, 9, 14, 5, "a2683a"), 0.65f);
        tub.Ellipse(8, 8, 6, 3.8f, "62c4c0").Ellipse(8, 8, 4.4f, 2.6f, "84dcd4").Rect(1, 9, 14, 1, "cc9456").Rect(1, 12, 14, 1, "6e4030").Px(4, 7, "f4fffc").Px(10, 9, "f4fffc");
        tub.Line(3, 10, 3, 14, "6e4030").Line(8, 11, 8, 14, "6e4030").Line(13, 10, 13, 14, "6e4030").Px(6, 3, Rgba.Hex("ffffff", 170)).Px(10, 2, Rgba.Hex("ffffff", 130));
        Add("bath_tub", tub);
        Add("item_bath_tub", tub.Outline());

        Canvas screen = New(16, 24);

        foreach (int x in new[] { 2, 5, 8, 11 })
        {
            Part(screen, l => l.Rect(x, 1, 3, 20, "6cb048").Rect(x, 1, 1, 20, "b4e07c").Rect(x + 2, 1, 1, 20, "3c6c34"), 0.6f);
        }

        screen.Rect(1, 5, 14, 2, "a2683a").Rect(1, 14, 14, 2, "a2683a").Rect(1, 5, 14, 1, "cc9456").Rect(1, 14, 14, 1, "cc9456");
        Grounded(screen, 1, 2, 70);
        Add("bamboo_screen", screen);
        Add("item_bamboo_screen", New(16, 16).Blit(screen, 0, -4).Outline());

        Canvas bucket = New(16, 16);
        Part(bucket, l => l.Poly("a2683a", (3, 6), (13, 6), (12, 14), (4, 14)).Rect(3, 5, 10, 2, "cc9456"), 0.65f);
        bucket.Rect(4, 7, 8, 2, "62c4c0").Rect(3, 10, 10, 1, "6e4030").Rect(4, 13, 8, 1, "6e4030").Line(3, 5, 8, 1, Iron.Mid).Line(13, 5, 8, 1, Iron.Mid).Px(5, 8, "d8fff4").Px(9, 7, "f4fffc");
        Add("wooden_bucket", bucket);
        Add("item_wooden_bucket", bucket.Outline());

        Drawn("keepsake_yarrow", c =>
        {
            Part(c, l => l.Ellipse(8, 6, 4.4f, 3.4f, "c89850").Rect(7, 8, 3, 7, "a2683a"), 0.65f);
            c.Ellipse(8, 5.5f, 3.2f, 2.4f, "e8c47c").Rect(7, 8, 1, 7, "cc9456").Px(6, 4, "fff0c8").Px(10, 7, "7c5030").Line(7, 14, 9, 14, "6e4030");
        });
    }

    private static void YarrowDetail(Canvas c, int tier)
    {
        int w = c.W;
        int bottom = c.H - 1;
        HouseFrame frame = FrameOf(c, tier);
        int center = frame.Door;
        int doorTop = frame.DoorTop;
        Part(c, l => l.Rect(center - 7, doorTop - 10, 14, 7, "2c5c9c").Rect(center - 7, doorTop - 10, 14, 1, "4c84c8"), 0.65f);
        c.Rect(center - 1, doorTop - 9, 1, 6, "1c3c6c").Px(center - 4, doorTop - 7, "f4f4ff").Px(center - 3, doorTop - 6, "f4f4ff").Px(center - 2, doorTop - 7, "f4f4ff").Px(center + 2, doorTop - 7, "f4f4ff").Px(center + 3, doorTop - 6, "f4f4ff").Px(center + 4, doorTop - 7, "f4f4ff");

        Part(c, l => l.Poly("a2683a", (w - 14, bottom - 9), (w - 4, bottom - 9), (w - 5, bottom - 1), (w - 13, bottom - 1)), 0.65f);
        c.Rect(w - 13, bottom - 8, 8, 2, "62c4c0").Rect(w - 14, bottom - 4, 10, 1, "6e4030").Px(w - 11, bottom - 7, "d8fff4");

        foreach (int x in new[] { 3, 7 })
        {
            Part(c, l => l.Rect(x, bottom - 17, 3, 18, "6cb048").Rect(x, bottom - 17, 1, 18, "b4e07c").Rect(x + 2, bottom - 17, 1, 18, "3c6c34"), 0.6f);
            c.Rect(x - 1, bottom - 8, 5, 1, "3c6c34");
        }

        if (tier > 1)
        {
            Lantern(c, center - 15, doorTop + 1);
            Lantern(c, center + 15, doorTop + 1);
        }
    }

    private static void YarrowShoulders(Canvas c)
    {
        Part(c, l => l.Poly("f6f2ea", (17, 36), (31, 36), (26, 44), (24, 40), (22, 44)), 0.55f);
        c.Rect(15, 45, 18, 3, "c8483c").Rect(15, 45, 18, 1, "e8786c");
    }

    private static void YarrowPortrait(Canvas c)
    {
        Part(c, l => l.Rect(14, 8, 20, 5, "f6f2ea").Rect(16, 5, 16, 4, "f6f2ea"), 0.6f);
        c.Rect(14, 12, 20, 2, "e8808c").Rect(14, 14, 20, 1, "a8a090").Rect(16, 7, 12, 1, "d8d0c2").Px(24, 2, Rgba.Hex("ffffff", 170)).Px(25, 1, Rgba.Hex("ffffff", 130)).Px(22, 3, Rgba.Hex("ffffff", 140));
    }

    private static void PedlarShoulders(Canvas c)
    {
        Part(c, l => l.Poly("8c5c34", (13, 37), (17, 36), (38, 48), (31, 48)).Line(15, 37, 34, 48, "b4804c").Rect(29, 43, 4, 4, "d8b040").Rect(30, 44, 2, 2, "8c5c34").Px(29, 43, "fce478"), 0.6f);
        Part(c, l => l.Poly("c8483c", (18, 36), (30, 36), (27, 42), (24, 45), (21, 42)).Line(19, 37, 24, 43, "ec7464").Line(29, 37, 25, 42, "8c2c34"), 0.6f);
        Part(c, l => l.Ellipse(9, 44, 4.5f, 4, "6c5034").Line(6, 42, 12, 46, "8c6c48").Line(6, 45, 12, 42, "4c3824"), 0.6f);
    }

    private static void PedlarPortrait(Canvas c, Ramp hair)
    {
        Part(c, l => l.Poly(hair.Mid.Mix(hair.Dark, 0.5f), (16, 30), (19, 27), (24, 28), (29, 27), (32, 30), (29, 29), (24, 29), (19, 29)).Line(19, 27, 24, 28, hair.Light), 0.4f);

        Part(c, l =>
        {
            l.Ellipse(24, 8, 14.5f, 6, "7c5a34").Rect(11, 10, 26, 4, "7c5a34");
            l.Poly("5c3e22", (10, 13), (38, 13), (42, 15), (6, 15));
            l.Ellipse(20, 7, 8, 3, "a4804c").Line(12, 11, 36, 11, "b48c54").Rect(34, 8, 3, 4, "5c3e22");
            l.Rect(22, 9, 5, 3, "d8b040").Px(22, 9, "fce478");
        }, 0.65f);
    }

    private static void PilgrimShoulders(Canvas c)
    {
        Part(c, l =>
        {
            l.Poly("847864", (15, 36), (33, 36), (40, 40), (42, 48), (6, 48), (8, 40));
            l.Poly("a49880", (15, 36), (20, 38), (14, 41), (9, 40), (8, 48), (6, 48), (8, 40));
            l.Poly("5c5444", (33, 36), (40, 40), (42, 48), (37, 48), (36, 41));
            l.Poly("c8bea4", (18, 36), (30, 36), (24, 40));
        }, 0.6f);
        Part(c, l => l.Poly("e8dcc0", (21, 41), (27, 41), (28, 44), (26, 47), (22, 47), (20, 44)).Line(21, 42, 22, 46, "bcae90").Line(24, 42, 24, 46, "bcae90").Line(27, 42, 26, 46, "bcae90").Rect(22, 41, 4, 1, "fffaf0"), 0.55f);
        c.Line(18, 37, 22, 41, "6c4c30").Line(30, 37, 26, 41, "6c4c30");
        foreach ((int x, int y) in new[] { (18, 38), (19, 39), (20, 40), (30, 38), (29, 39), (28, 40) })
        {
            c.Px(x, y, "a4743c");
        }
    }

    private static void PilgrimPortrait(Canvas c)
    {
        Part(c, l =>
        {
            l.Ellipse(24, 9, 15, 6, "847864").Rect(8, 12, 6, 14, "847864").Rect(34, 12, 6, 14, "847864");
            l.Ellipse(22, 8, 9, 3, "a49880").Rect(8, 14, 2, 10, "a49880").Rect(37, 14, 2, 10, "5c5444");
            l.Poly("d8d0be", (13, 14), (35, 14), (35, 12), (13, 12));
        }, 0.65f);
        c.Line(14, 15, 18, 13, "b8b4bc").Line(34, 15, 30, 13, "b8b4bc");
    }

    private static void BargeeShoulders(Canvas c)
    {
        Part(c, l =>
        {
            l.Poly("6c4430", (17, 37), (21, 36), (23, 48), (15, 48), (13, 40)).Poly("6c4430", (31, 37), (27, 36), (25, 48), (33, 48), (35, 40));
            l.Line(18, 37, 16, 47, "8c5c3c").Line(30, 37, 32, 47, "5c3828").Rect(15, 42, 5, 2, "d8b040").Rect(29, 42, 5, 2, "d8b040");
        }, 0.6f);
        Part(c, l => l.Poly("d8c8a0", (21, 36), (27, 36), (24, 41)).Line(22, 37, 24, 40, "a48c68"), 0.5f);
        Part(c, l => l.Ellipse(41, 43, 4, 4.5f, "c8a468").Ellipse(41, 43, 2, 2.5f, "8c6c40").Line(38, 41, 44, 45, "e4c888").Line(38, 45, 44, 41, "a48448"), 0.6f);
    }

    private static void BargeePortrait(Canvas c)
    {
        foreach ((int x, int y) in new[] { (15, 31), (17, 34), (20, 35), (23, 35), (26, 35), (29, 34), (31, 31), (18, 32), (28, 32), (24, 33) })
        {
            c.Px(x, y, "3c2c2c");
        }

        Part(c, l =>
        {
            l.Ellipse(24, 8, 14.5f, 6.5f, "2c4468").Rect(10, 10, 28, 4, "2c4468");
            l.Ellipse(20, 6, 8, 3, "4c6c98").Line(11, 9, 37, 9, "5c7ca8");
            l.Rect(9, 12, 30, 3, "3c5c88").Rect(9, 12, 30, 1, "6c8cb8");
            for (int x = 10; x < 38; x += 3)
            {
                l.Line(x, 12, x, 14, "28405c");
            }

            l.Ball(24, 3, 2.5f, 2.5f, "c8483c");
        }, 0.65f);
        c.Px(12, 27, "e4c050").Px(12, 28, "b48830");
    }

    private static void CourierShoulders(Canvas c)
    {
        Part(c, l => l.Poly("7c4c2c", (14, 36), (19, 36), (38, 48), (32, 48)).Line(16, 37, 34, 48, "a46c3c").Rect(27, 42, 4, 4, "d8b040").Rect(28, 43, 2, 2, "7c4c2c").Px(27, 42, "fce478"), 0.6f);
        Part(c, l => l.Rect(28, 45, 12, 3, "8c5c34").Rect(28, 45, 12, 1, "b4804c").Poly("fff4dc", (31, 40), (40, 40), (40, 46), (31, 46)).Line(31, 40, 35, 43, "d8c8a4").Line(40, 40, 36, 43, "d8c8a4").Rect(35, 43, 2, 2, "c8483c"), 0.6f);
        Part(c, l => l.Poly("e8d8b8", (19, 36), (29, 36), (27, 40), (24, 42), (21, 40)), 0.5f);
    }

    private static void CourierPortrait(Canvas c)
    {
        Part(c, l =>
        {
            l.Ellipse(24, 8, 14.5f, 6, "8c2c3c").Rect(10, 10, 28, 4, "8c2c3c");
            l.Ellipse(20, 7, 8, 3, "b4485a").Line(12, 11, 36, 11, "c8647a");
            l.Poly("5c1c2c", (9, 13), (39, 13), (43, 15), (5, 15));
            l.Rect(22, 5, 5, 5, "e8b840").Rect(22, 5, 5, 1, "fce478").Rect(23, 7, 3, 1, "8c2c3c");
            l.Line(19, 4, 14, 1, "f6f2e4").Line(19, 5, 14, 3, "d8d0bc");
        }, 0.65f);
    }
}

// Nine-patch frames and small widgets of the interface: wood, parchment and inset slots in one warm palette.
static partial class Art
{
    private static void Interface()
    {
        Rgba outline = "5b2b0c";
        Rgba[] wood = ["e8a458", "b86a2c", "c8742f", "8a4418"];
        Add("ui_panel", Framed(16, outline, [("f2b05a", "c4672a"), ("d9863a", "b4561f"), ("d9863a", "b4561f"), ("7a3e12", "7a3e12"), ("dca25e", "fbe3b0")], "f9d398"));
        Add("ui_plank", Framed(14, outline, [(wood[0], wood[1]), (wood[2], wood[3]), ("b8662a", "93491b")], "a05424"));
        Add("ui_well", Framed(8, "3a1b07", [("5a2c0e", "c47a3a")], "6e3813"));
        Add("ui_button", Framed(10, outline, [("e8a458", "7e3b14"), ("c4702e", "8e4518")], "a8561f"));
        Add("ui_button_hover", Framed(10, outline, [("f4bb6c", "7e3b14"), ("d98536", "a05020")], "bc6a2a"));
        Add("ui_button_pressed", Framed(10, outline, [("5e2c0c", "d9863a"), ("7a3a12", "b4561f")], "8a4418"));
        Add("ui_button_disabled", Framed(10, "6e5a46", [("a89479", "6e5a46"), ("94805f", "7a6650")], "86735a"));
        Add("ui_slot", Framed(10, outline, [("b8803f", "f6d596")], "e6b86f"));
        Add("ui_slot_hover", Framed(10, outline, [("b8803f", "f6d596")], "f4cd88"));
        Add("ui_slot_pressed", Framed(10, outline, [("a06a30", "ecc682")], "d6a45a"));
        Add("ui_slot_selected", Framed(12, outline, [("ff8c1a", "ff8c1a"), ("fff3c4", "fff3c4")], "e6b86f"));
        Add("ui_tooltip", Framed(8, outline, [("d9a45e", "d9a45e")], "fdeabb"));
        Add("ui_field", Framed(8, outline, [("c9944f", "fff4d6")], "ffefc9"));
        Add("ui_bar", Framed(8, outline, [("e8a458", "b86a2c"), ("c8742f", "8a4418")], "2a1608"));
        Add("ui_check", Check(false));
        Add("ui_checked", Check(true));
        Add("ui_tab", Framed(10, outline, [("b8662a", "7e3b14"), ("a8561f", "8e4518")], "93491b"));
        Add("ui_tab_hover", Framed(10, outline, [("d98536", "7e3b14"), ("c4702e", "8e4518")], "a8561f"));
        Add("ui_tab_selected", Framed(10, outline, [("ffd98a", "e0a450"), ("fbe3b0", "f2c880")], "fbe3b0"));
        Add("ui_row", Framed(8, "a8793c", [("fff0c8", "e0b068")], "fbe3b0"));
        Add("ui_row_hover", Framed(8, "c4672a", [("fff4c0", "f2c060")], "ffe29a"));
        Add("ui_day_today", Framed(8, "c4672a", [("ff8c1a", "ff8c1a")], "ffe29a"));
        Add("ui_logo", Logo());
        Add("ui_coin", Coin());
        Add("ui_toast", Framed(8, outline, [("d9863a", "a05020")], "7a3e12"));
        Add("ui_sun", Sun());
        Add("ui_dusk", Dusk());
        Add("ui_cloud", Weather(false, null));
        Add("ui_rain", Weather(false, "6cb4f0"));
        Add("ui_storm", Weather(true, "f8d838"));
        Add("ui_snow", Weather(false, "ffffff"));
        Add("ui_energy", Bolt());
        Add("ui_fern", Fern());
        Add("ui_cork", Cork());
        Add("ui_note", Note());
        Add("ui_pin_red", Pin("d8341f", "ff9a82"));
        Add("ui_pin_blue", Pin("2f6fd0", "9cc4ff"));
        Add("ui_pin_gold", Pin("e8a420", "fff0a0"));
    }

    private static Canvas Sun()
    {
        Canvas c = New(10, 10);
        foreach ((int x, int y) in new[] { (4, 0), (5, 0), (4, 9), (5, 9), (0, 4), (0, 5), (9, 4), (9, 5), (1, 1), (8, 1), (1, 8), (8, 8) })
        {
            c.Px(x, y, "f4a41c");
        }

        c.Ellipse(5, 5, 3.4f, 3.4f, "f8c830").Ellipse(5, 5, 2.2f, 2.2f, "fce87a").Px(4, 3, "fffbd0");
        return c;
    }

    private static Canvas Dusk()
    {
        Canvas c = New(10, 10);
        c.Ellipse(5, 6, 3.6f, 3.6f, "f08430").Ellipse(5, 6, 2.4f, 2.4f, "f8b04c");
        for (int y = 7; y < 10; y++)
        {
            for (int x = 0; x < 10; x++)
            {
                c.Clear(x, y);
            }
        }

        c.Rect(0, 7, 10, 1, "7c3a50").Rect(1, 8, 8, 1, "4c2a44");
        foreach ((int x, int y) in new[] { (5, 0), (1, 2), (9, 2), (2, 4), (8, 4) })
        {
            c.Px(x, y, "e8782c");
        }

        return c;
    }

    private static Canvas Weather(bool storm, Rgba? drops)
    {
        Canvas c = New(10, 10);
        Rgba cloud = storm ? "7c829c" : "dce4f0";
        Rgba shade = storm ? "565a74" : "a8b4cc";
        c.Ellipse(3.5f, 4.5f, 2.6f, 2.6f, cloud).Ellipse(6.5f, 3.8f, 3f, 3f, cloud).Ellipse(5, 5.5f, 4f, 2f, cloud).Rect(1, 6, 8, 1, shade);
        c.Outline();

        if (drops is { } tint)
        {
            if (storm)
            {
                c.Px(5, 7, tint).Px(4, 8, tint).Px(5, 8, tint).Px(4, 9, tint);
            }
            else
            {
                foreach ((int x, int y) in new[] { (2, 8), (5, 9), (7, 8), (4, 8) })
                {
                    c.Px(x, y, tint);
                }
            }
        }

        return c;
    }

    private static Canvas Bolt()
    {
        Canvas c = New(10, 10);
        c.Poly("f8d838", (6, 1), (2, 5), (4, 5), (3, 9), (8, 4), (5, 4), (7, 1));
        return c.Outline().Px(4, 4, "fff4a0").Px(5, 2, "fff4a0");
    }

    // An arching frond that curls over at its tip, with a pair of two pixel thick leaflets at every step of the stem, longest at the middle and tapering to both ends.
    private static Canvas Fern()
    {
        Canvas c = New(28, 28);
        Rgba stem = "2f6b24";
        (float X, float Y) start = (5, 26);
        (float X, float Y) bend = (3, 5);
        (float X, float Y) end = (24, 9);
        (float X, float Y) Stem(float t)
            => (((1 - t) * (1 - t) * start.X) + (2 * (1 - t) * t * bend.X) + (t * t * end.X), ((1 - t) * (1 - t) * start.Y) + (2 * (1 - t) * t * bend.Y) + (t * t * end.Y));
        for (int pair = 1; pair <= 9; pair++)
        {
            float t = pair / 10.4f;
            (float x, float y) = Stem(t);
            (float ax, float ay) = Stem(t + 0.03f);
            (float bx, float by) = Stem(t - 0.03f);
            float dx = ax - bx;
            float dy = ay - by;
            float length = MathF.Sqrt((dx * dx) + (dy * dy));
            dx /= length;
            dy /= length;
            float reach = 2.5f + (4f * MathF.Sin(MathF.PI * Math.Min(1f, t + 0.1f)));
            foreach ((int side, Rgba body, Rgba edge) in new[] { (-1, (Rgba)"86cc5c", (Rgba)"b4e684"), (1, (Rgba)"4f9438", (Rgba)"6bb04a") })
            {
                int tipX = (int)MathF.Round(x + (side * -dy * reach) + (dx * 2));
                int tipY = (int)MathF.Round(y + (side * dx * reach) + (dy * 2));
                int rootX = (int)MathF.Round(x);
                int rootY = (int)MathF.Round(y);
                c.Line(rootX, rootY, tipX, tipY, body).Line(rootX + (int)MathF.Round(dx), rootY + (int)MathF.Round(dy), tipX, tipY, body).Px(tipX, tipY, edge);
            }
        }

        for (int step = 0; step <= 30; step++)
        {
            (float x, float y) = Stem(step / 30f);
            c.Px((int)MathF.Round(x), (int)MathF.Round(y), stem);
        }

        (float tx, float ty) = Stem(1);
        int cx = (int)MathF.Round(tx);
        int cy = (int)MathF.Round(ty);
        c.Px(cx + 1, cy + 1, "86cc5c").Px(cx + 1, cy + 2, "4f9438").Px(cx, cy + 3, stem).Px(cx, cy + 2, stem);
        return c.Outline(0.85f);
    }

    // The title: ten thick wooden letters, each a little off its neighbors' line as if painted by hand, outlined in dark brown with a drop shadow, over a vine of leaves with a sun rising behind its middle.
    private static Canvas Logo()
    {
        Canvas c = New(176, 50);
        int[] rise = [0, -1, 0, 1, 0, -1, 1, 0, -1, 0];
        Canvas mask = New(176, 50);
        int x = 7;
        for (int index = 0; index < 10; index++)
        {
            x += Glyph(mask, "FERNHOLLOW"[index], x, 5 + rise[index]) + 3;
        }

        for (int ray = 0; ray < 13; ray++)
        {
            float angle = MathF.PI + (ray * MathF.PI / 12);
            float far = ray % 2 == 0 ? 20f : 17f;
            (int X, int Y) from = ((int)MathF.Round(88 + (MathF.Cos(angle) * 14f)), (int)MathF.Round(41 + (MathF.Sin(angle) * 14f)));
            (int X, int Y) to = ((int)MathF.Round(88 + (MathF.Cos(angle) * far)), (int)MathF.Round(41 + (MathF.Sin(angle) * far)));
            c.Line(from.X, from.Y, to.X, to.Y, "4a2008").Line(from.X + 1, from.Y, to.X + 1, to.Y, "f4a41c");
        }

        c.Ellipse(88, 41, 13.5f, 13.5f, "4a2008").Ellipse(88, 41, 12, 12, "e8941c").Ellipse(88, 42, 10.5f, 10.5f, "f8c830").Ellipse(88, 43, 7.5f, 7.5f, "fce87a").Px(82, 33, "fffbd0").Px(83, 32, "fffbd0").Px(81, 34, "fffbd0").Px(82, 32, "fffbd0");

        for (int y = 46; y < 50; y++)
        {
            for (int px = 0; px < 176; px++)
            {
                c.Clear(px, y);
            }
        }

        Rgba[] leaves = ["2f6b24", "4f9438", "86cc5c"];
        for (int step = 4; step <= 171; step++)
        {
            int y = 41 + (int)MathF.Round(MathF.Sin(step / 9f) * 1.6f);
            c.Px(step, y - 1, "6bb04a").Px(step, y, "2f6b24").Px(step, y + 1, "2f6b24");
            c.Px(step, y + 2, "4a2008");
        }

        for (int leaf = 0; leaf < 17; leaf++)
        {
            int lx = 10 + (leaf * 9);
            int ly = 41 + (int)MathF.Round(MathF.Sin(lx / 9f) * 1.6f);
            bool up = leaf % 2 == 0;
            int dir = up ? -1 : 1;
            Rgba body = leaves[1 + (leaf % 2)];
            c.Ellipse(lx + 2, ly + (dir * 3), 4.4f, 2.6f, "2f6b24").Ellipse(lx + 2, ly + (dir * 3), 3.6f, 1.9f, body);
            c.Px(lx + 1, ly + (dir * 3), leaves[2]).Px(lx + 2, ly + (dir * 3), leaves[2]).Px(lx, ly + dir, "2f6b24").Px(lx + 1, ly + (dir * 2), "2f6b24");
        }

        List<(int X, int Y)> halo = [];
        for (int dy = -2; dy <= 2; dy++)
        {
            for (int dx = -2; dx <= 2; dx++)
            {
                if ((dx * dx) + (dy * dy) <= 5)
                {
                    halo.Add((dx, dy));
                }
            }
        }

        Rgba shadow = Rgba.Hex("2a1408", 150);
        for (int y = 0; y < 50; y++)
        {
            for (int px = 0; px < 176; px++)
            {
                if (mask.Solid(px, y))
                {
                    foreach ((int dx, int dy) in halo)
                    {
                        c.Px(px + dx + 1, y + dy + 2, shadow);
                    }
                }
            }
        }

        for (int y = 0; y < 50; y++)
        {
            for (int px = 0; px < 176; px++)
            {
                if (mask.Solid(px, y))
                {
                    foreach ((int dx, int dy) in halo)
                    {
                        c.Px(px + dx, y + dy, "4a2008");
                    }
                }
            }
        }

        for (int y = 0; y < 50; y++)
        {
            for (int px = 0; px < 176; px++)
            {
                if (!mask.Solid(px, y))
                {
                    continue;
                }

                bool top = !mask.Solid(px, y - 1);
                bool left = !mask.Solid(px - 1, y);
                bool bottom = !mask.Solid(px, y + 1);
                bool right = !mask.Solid(px + 1, y);
                Rgba tone = top || left ? "ffe2a0"
                    : bottom || right ? "9a4a18"
                    : !mask.Solid(px, y - 2) || !mask.Solid(px - 2, y) ? "f4bb6c"
                    : (y + (px / 7)) % 4 == 0 ? "d68c3a"
                    : "e8a458";
                c.Px(px, y, tone);
            }
        }

        return c;
    }

    // One chunky capital, sixteen rows tall with strokes four wide, drawn white into a mask; returns its width.
    private static int Glyph(Canvas mask, char letter, int x, int y)
    {
        Rgba w = "ffffff";
        switch (letter)
        {
            case 'F':
                mask.Rect(x, y, 4, 16, w).Rect(x, y, 11, 4, w).Rect(x, y + 6, 8, 4, w);
                return 11;
            case 'E':
                mask.Rect(x, y, 4, 16, w).Rect(x, y, 11, 4, w).Rect(x, y + 6, 8, 4, w).Rect(x, y + 12, 11, 4, w);
                return 11;
            case 'L':
                mask.Rect(x, y, 4, 16, w).Rect(x, y + 12, 10, 4, w);
                return 10;
            case 'H':
                mask.Rect(x, y, 4, 16, w).Rect(x + 9, y, 4, 16, w).Rect(x, y + 6, 13, 4, w);
                return 13;
            case 'N':
                mask.Rect(x, y, 4, 16, w).Rect(x + 10, y, 4, 16, w).Poly(w, (x, y), (x + 4, y), (x + 14, y + 16), (x + 10, y + 16));
                return 14;
            case 'O':
                mask.Rect(x, y + 2, 14, 12, w).Rect(x + 2, y, 10, 16, w);
                for (int j = 4; j < 12; j++)
                {
                    for (int i = 4; i < 10; i++)
                    {
                        mask.Clear(x + i, y + j);
                    }
                }

                return 14;
            case 'R':
                mask.Rect(x, y, 4, 16, w).Rect(x, y, 11, 4, w).Rect(x + 9, y + 1, 4, 8, w).Rect(x, y + 6, 11, 4, w).Poly(w, (x + 5, y + 9), (x + 9, y + 9), (x + 14, y + 16), (x + 10, y + 16));
                return 14;
            default:
                mask.Poly(w, (x, y), (x + 4, y), (x + 9, y + 16), (x + 5, y + 16)).Poly(w, (x + 5, y + 16), (x + 9, y + 16), (x + 14, y + 2), (x + 10, y + 2)).Poly(w, (x + 10, y + 2), (x + 14, y + 2), (x + 19, y + 16), (x + 15, y + 16)).Poly(w, (x + 15, y + 16), (x + 19, y + 16), (x + 24, y), (x + 20, y));
                return 24;
        }
    }

    // A wooden frame around speckled cork; the cork tiles, so it is drawn wide enough for its flecks not to repeat in rows.
    private static Canvas Cork()
    {
        Random rng = Seeded("ui_cork");
        Canvas c = New(26, 26);
        for (int y = 0; y < 26; y++)
        {
            for (int x = 0; x < 26; x++)
            {
                int ring = Math.Min(Math.Min(x, y), Math.Min(25 - x, 25 - y));
                bool lit = Math.Min(x, y) < Math.Min(25 - x, 25 - y);
                Rgba tone = ring switch
                {
                    0 => "4a2008",
                    1 => lit ? "e8a458" : "a85a22",
                    2 or 3 => lit ? "c8742f" : "8a4418",
                    4 => lit ? "5c3414" : "d9a86a",
                    _ => "c8935a",
                };
                c.Px(x, y, tone);
            }
        }

        for (int fleck = 0; fleck < 70; fleck++)
        {
            int x = 5 + rng.Next(16);
            int y = 5 + rng.Next(16);
            Rgba tone = rng.Next(4) switch { 0 => "dcaa72", 1 => "b27c47", 2 => "a87240", _ => "d4a068" };
            c.Px(x, y, tone);

            if (rng.Next(3) == 0)
            {
                c.Px(x + 1, y, tone);
            }
        }

        for (int hole = 0; hole < 6; hole++)
        {
            c.Px(5 + rng.Next(16), 5 + rng.Next(16), "8a5a30");
        }

        foreach ((int x, int y) in new[] { (0, 0), (25, 0), (0, 25), (25, 25) })
        {
            c.Clear(x, y);
            c.Px(x == 0 ? 1 : 24, y == 0 ? 1 : 24, "4a2008");
        }

        return c;
    }

    // A sheet of paper with a soft shadow along its right and bottom edges.
    private static Canvas Note()
    {
        Canvas c = New(12, 12);
        c.Rect(1, 1, 11, 11, Rgba.Hex("3a1b07", 70));
        c.Rect(0, 0, 11, 11, "a8793c").Rect(1, 1, 9, 9, "fff3d2").Rect(1, 9, 9, 1, "ecd09a").Rect(9, 1, 1, 9, "ecd09a");
        c.Clear(0, 0);
        c.Clear(10, 0);
        c.Clear(0, 10);
        c.Clear(10, 10);
        return c;
    }

    // A round pin head with a glint, and the shadow of its needle on the paper.
    private static Canvas Pin(Rgba head, Rgba glint)
    {
        Canvas c = New(9, 10);
        c.Ellipse(4.5f, 6.5f, 3f, 1.4f, Rgba.Hex("3a1b07", 90));
        c.Ellipse(4, 3.5f, 3.2f, 3.2f, head).Ellipse(4.6f, 4.3f, 2.2f, 2.2f, head.Mix("2b1a2c", 0.3f)).Ellipse(3.6f, 3.2f, 2.2f, 2.2f, head);
        c.Outline(0.8f);
        c.Px(2, 2, glint).Px(3, 2, glint).Px(2, 3, glint);
        return c;
    }

    private static Canvas Coin()
    {
        Canvas c = New(8, 8);
        c.Ellipse(4, 4, 3.4f, 3.4f, "f0b82c").Ellipse(4, 4, 2.2f, 2.2f, "fcd860").Rect(3, 2, 1, 2, "fff4b0").Rect(4, 5, 2, 1, "d89418").Rect(4, 3, 1, 3, "d89418");
        return c.Outline();
    }

    // A square nine-patch: a one pixel outline with rounded corners, then rings of (lit, shaded) bevel pairs and a flat fill.
    private static Canvas Framed(int size, Rgba outline, (Rgba Lit, Rgba Shade)[] rings, Rgba fill)
    {
        Canvas c = New(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int near = Math.Min(x, y);
                int far = Math.Min(size - 1 - x, size - 1 - y);
                int ring = Math.Min(near, far);
                if (ring == 0)
                {
                    c.Px(x, y, outline);
                }
                else if (ring <= rings.Length)
                {
                    (Rgba lit, Rgba shade) = rings[ring - 1];
                    c.Px(x, y, near < far ? lit : near > far ? shade : lit.Mix(shade, 0.5f));
                }
                else
                {
                    c.Px(x, y, fill);
                }
            }
        }

        foreach ((int x, int y) in new[] { (0, 0), (size - 1, 0), (0, size - 1), (size - 1, size - 1) })
        {
            c.Clear(x, y);
            c.Px(x == 0 ? 1 : size - 2, y == 0 ? 1 : size - 2, outline);
        }

        return c;
    }

    private static Canvas Check(bool on)
    {
        Canvas c = Framed(10, "5b2b0c", [("c9944f", "fff4d6")], "ffefc9");
        if (on)
        {
            c.Px(2, 5, "3c7a1c").Px(3, 6, "3c7a1c").Px(4, 7, "3c7a1c").Px(5, 6, "3c7a1c").Px(6, 5, "3c7a1c").Px(7, 4, "3c7a1c").Px(8, 3, "3c7a1c");
            c.Px(2, 4, "6cb048").Px(3, 5, "6cb048").Px(4, 6, "6cb048").Px(5, 5, "6cb048").Px(6, 4, "6cb048").Px(7, 3, "6cb048");
        }

        return c;
    }
}

static partial class Art
{
    // Soft patches of a lighter and a darker tone over a flat base, as the grass and soil are mottled, so that a plain floor does not read as noise.
    private static void Mottle(Canvas c, Random rng, Rgba tone, float amount = 0.08f, int patches = 3)
    {
        for (int i = 0; i < patches; i++)
        {
            Blob(c, rng, rng.Next(16), rng.Next(16), 2 + (rng.NextSingle() * 1.8f), 1.4f + (rng.NextSingle() * 1.2f), tone.Mix("3b2149", amount));
            Blob(c, rng, rng.Next(16), rng.Next(16), 1.6f + (rng.NextSingle() * 1.4f), 1.2f + (rng.NextSingle() * 0.9f), tone.Mix("fff1bd", amount * 1.2f));
        }
    }

    // Layers the edge of a cliff or wall face: the top surface catches the light along its brink, a jagged lit lip hangs over the face, the lip's shadow runs down the face and the foot sinks into darkness.
    private static Canvas Ledge(Canvas c, Rgba lip, int row = 4)
    {
        Rgba shadow = "1c1018";
        for (int x = 0; x < 16; x++)
        {
            bool chip = ((x * 5) + (x / 3)) % 7 is 0 or 3;
            c.Px(x, row - 1, c.Get(x, row - 1).Mix(lip, 0.4f).WithAlpha(255));
            c.Px(x, row, lip);
            if (chip)
            {
                c.Px(x, row + 1, lip.Mix(c.Get(x, row + 2), 0.45f).WithAlpha(255));
            }

            for (int d = 0; d < 3; d++)
            {
                int y = row + 1 + d + (chip ? 1 : 0);
                c.Px(x, y, c.Get(x, y).Mix(shadow, 0.4f - (d * 0.13f)).WithAlpha(255));
            }

            c.Px(x, 14, c.Get(x, 14).Mix(shadow, 0.18f).WithAlpha(255));
            c.Px(x, 15, c.Get(x, 15).Mix(shadow, 0.5f).WithAlpha(255));
        }

        return c;
    }

    // A rock face seen from the front: two courses of rounded stones of uneven size, each lit along its top and left and dark underneath, wrapped so that a run of cliff shows no seam.
    private static Canvas RockFace(Canvas top, string name, Ramp rock, Rgba face, Rgba lip)
    {
        Random rng = Seeded(name);
        Canvas c = New(16, 16);
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                c.Px(x, y, top.Get(x, y));
            }
        }

        c.Rect(0, 5, 16, 11, face.Mix("0c0810", 0.4f));
        foreach ((int course, int[] widths) in new (int, int[])[] { (6, [9, 7]), (11, [5, 6, 5]) })
        {
            int left = rng.Next(16);
            foreach (int width in widths)
            {
                int y = course - rng.Next(2);
                int height = course + 4 - y;
                Rgba tone = face.Mix(rock.Light, 0.35f + (rng.NextSingle() * 0.35f));
                for (int j = 0; j < height; j++)
                {
                    for (int i = 0; i < width - 1; i++)
                    {
                        if ((i == 0 || i == width - 2) && (j == 0 || j == height - 1))
                        {
                            continue;
                        }

                        Rgba color = j == 0 ? tone.Mix(rock.Light, 0.85f) : j == height - 1 || i == width - 2 ? tone.Mix("0c0810", 0.3f) : i == 0 ? tone.Mix(rock.Light, 0.4f) : tone;
                        c.Wrap(left + i, y + j, color);
                    }
                }

                c.Wrap(left + 1 + rng.Next(width - 3), y + 2, tone.Mix("0c0810", 0.25f));
                left += width;
            }
        }

        return Ledge(c, lip);
    }

    private static Canvas Sand()
    {
        Random rng = Seeded("sand");
        Canvas c = New(16, 16).Rect(0, 0, 16, 16, "e6cc8c");
        Mottle(c, rng, "e6cc8c", 0.07f, 4);
        foreach ((int x, int y, int run) in new[] { (1, 3, 6), (8, 8, 5), (2, 13, 6) })
        {
            for (int i = 0; i < run; i++)
            {
                int dip = i is 0 or 1 ? 0 : i >= run - 2 ? 1 : 0;
                c.Wrap(x + i, y + dip, "f2deaa");
                c.Wrap(x + i, y + dip + 1, "d2b676");
            }
        }

        Speckle(c, rng, "dcc282", 14);
        Speckle(c, rng, "efd9a0", 10);
        Scatter(rng, 3, (x, y) =>
        {
            if (rng.Next(9) >= 2)
            {
                return;
            }

            c.Wrap(x, y, "f6e6bc");
            c.Wrap(x + 1, y, "e8d094");
            c.Wrap(x, y + 1, "b99a5e");
            c.Wrap(x + 1, y + 1, "b99a5e");
        });
        return c;
    }

    // A taller bunch of blades for the lush parts of a meadow; drawn in greens that the season's grass tint multiplies.
    private static Canvas Clump(int variant)
    {
        Random rng = Seeded("decor_clump" + variant);
        Canvas c = New(16, 16);
        int x = 5 + rng.Next(6);
        int y = 11 + rng.Next(3);
        c.Px(x - 2, y + 1, Rgba.Hex("2c5a28", 50)).Px(x - 1, y + 1, Rgba.Hex("2c5a28", 80)).Px(x, y + 1, Rgba.Hex("2c5a28", 80)).Px(x + 1, y + 1, Rgba.Hex("2c5a28", 80)).Px(x + 2, y + 1, Rgba.Hex("2c5a28", 50));
        for (int b = 0; b < 6; b++)
        {
            int bx = x - 2 + b;
            int height = 4 + rng.Next(4) + (b is 2 or 3 ? 1 : 0);
            int lean = (b - 2) / 2 + rng.Next(2) - 1;
            for (int h = 0; h < height; h++)
            {
                int ox = h >= 3 ? lean : 0;
                c.Px(bx + ox, y - h, h == 0 ? "3a8a26" : h == height - 1 ? "b4ea60" : h < 3 ? "4aa02c" : "66bc38");
            }
        }

        return c;
    }

    // A small flower patch: three blooms of one colour, so a cluster of cells reads as a drift of wild flowers rather than lone ones.
    private static Canvas Posy(int colour, int layout)
    {
        Canvas c = New(16, 16);
        Rgba petal = colour switch { 0 => "f6f0de", 1 => "f3d24a", 2 => "ec92b0", _ => "8fb4ec" };
        Rgba heart = colour switch { 0 => "f0b830", 1 => "c87a28", 2 => "fbe27a", _ => "f6f0de" };
        (int X, int Y)[] spots = layout == 0 ? [(4, 6), (10, 4), (8, 10)] : [(11, 7), (5, 10), (9, 3)];
        foreach ((int x, int y) in spots)
        {
            c.Px(x, y + 3, Rgba.Hex("2c5a28", 60));
            c.Px(x, y + 1, "3f7c36").Px(x, y + 2, "34682e").Px(x - 1, y + 2, "5aa040");
            c.Px(x - 1, y, petal).Px(x + 1, y, petal.Mix("5a6a40", 0.2f)).Px(x, y - 1, petal.Mix("ffffff", 0.4f)).Px(x, y, heart);
        }

        return c;
    }

    // A fallen twig, brown and forked at one end, with the faint shadow it casts.
    private static Canvas Twig(int variant)
    {
        Random rng = Seeded("decor_twig" + variant);
        Canvas c = New(16, 16);
        int x = 3 + rng.Next(5);
        int y = 8 + rng.Next(5);
        int length = 5 + variant;
        int slope = variant == 1 ? 1 : variant == 2 ? -1 : 0;
        c.Line(x + 1, y + 2, x + length + 1, y + 2 + slope, Rgba.Hex("2c3a28", 50));
        c.Line(x, y, x + length, y + slope, "7a5630");
        c.Line(x, y - 1, x + length - 1, y - 1 + slope, "a07a46");
        c.Px(x + length - 2, y + slope + 1, "5e4024").Px(x + length - 1, y + slope + 2, "5e4024");
        c.Px(x + 1, y - 2, "7a5630").Px(x + 2, y - 3, "a07a46");
        return c;
    }

    // A small stone lying in the dirt: tan and grey, lit from the top left, with its shadow.
    private static Canvas DirtStone(int variant)
    {
        Random rng = Seeded("decor_dirtstone" + variant);
        Canvas c = New(16, 16);
        int x = 3 + rng.Next(9);
        int y = 5 + rng.Next(7);
        c.Px(x + 1, y + 2, Rgba.Hex("5a3a1a", 90)).Px(x + 2, y + 2, Rgba.Hex("5a3a1a", 70)).Px(x + 3, y + 2, Rgba.Hex("5a3a1a", 40));
        c.Px(x, y, "b4a48c").Px(x + 1, y, "9a8a74").Px(x + 2, y, "7e705c").Px(x, y - 1, "d8c8ae").Px(x + 1, y - 1, "b4a48c").Px(x + 1, y + 1, "6e6250").Px(x + 2, y + 1, "6e6250");
        if (variant == 1)
        {
            c.Px(x + 3, y, "6e6250").Px(x + 2, y - 1, "9a8a74");
        }
        else if (variant == 2)
        {
            c.Px(x - 3, y + 2, "9a8a74").Px(x - 2, y + 2, "7e705c").Px(x - 3, y + 1, "b4a48c").Px(x - 2, y + 3, Rgba.Hex("5a3a1a", 60));
        }

        return c;
    }

    // A pair of footprints pressed into the earth, the toes toward the way they point (0 up, 1 right, 2 down, 3 left).
    private static Canvas Prints(int facing)
    {
        Random rng = Seeded("decor_print" + facing);
        Canvas c = New(16, 16);
        (int dx, int dy) = facing switch { 0 => (0, -1), 1 => (1, 0), 2 => (0, 1), _ => (-1, 0) };
        (int px, int py) = (-dy, dx);
        int x = 5 + rng.Next(5);
        int y = 5 + rng.Next(5);
        Rgba dent = Rgba.Hex("6a4218", 120);
        Rgba rim = Rgba.Hex("f0cc78", 90);
        for (int foot = 0; foot < 2; foot++)
        {
            int ox = x + (dx * foot * 4) + (px * foot * 3);
            int oy = y + (dy * foot * 4) + (py * foot * 3);
            foreach ((int along, int across) in new[] { (0, 0), (0, 1), (1, 0), (1, 1), (-2, 0), (-2, 1) })
            {
                int fx = ox + (dx * along) + (px * across);
                int fy = oy + (dy * along) + (py * across);
                c.Px(fx, fy, dent);
                c.Px(fx + 1, fy + 1, rim);
            }
        }

        return c;
    }

    // A darker patch of damp earth, soft at the edge.
    private static Canvas Damp(int variant)
    {
        Random rng = Seeded("decor_damp" + variant);
        Canvas c = New(16, 16);
        float cx = 7 + rng.Next(3);
        float cy = 7 + rng.Next(3);
        float rx = 4.5f + rng.Next(3) + (variant * 0.4f);
        float ry = 3f + rng.Next(3);
        c.Ellipse(cx, cy, rx, ry, Rgba.Hex("7a4a14", 38)).Ellipse(cx + 0.5f, cy, rx - 1.4f, ry - 1, Rgba.Hex("6a3e10", 46)).Ellipse(cx + 1, cy + 0.5f, rx - 2.8f, ry - 1.8f, Rgba.Hex("5e340c", 52));
        c.Px((int)cx - 2, (int)cy - 1, Rgba.Hex("e8c070", 60));
        return c;
    }

    // A tuft of blades, a seedy weed or a pebble that is scattered over grass; drawn in greens that the season's grass tint multiplies.
    private static Canvas Tuft16(int variant)
    {
        Random rng = Seeded("decor_grass" + variant);
        Canvas c = New(16, 16);
        int x = 4 + rng.Next(8);
        int y = 9 + rng.Next(5);
        int blades = 2 + (variant % 3);
        c.Px(x, y + 1, Rgba.Hex("2c5a28", 70));
        c.Px(x + 1, y + 1, Rgba.Hex("2c5a28", 40));
        for (int b = 0; b < blades; b++)
        {
            int bx = x + (b * 2) - blades + 1;
            int height = 2 + rng.Next(3);
            int lean = rng.Next(3) - 1;
            for (int h = 0; h < height; h++)
            {
                int ox = h >= 2 ? lean : 0;
                c.Px(bx + ox, y - h, h == 0 ? "3a8a26" : h == height - 1 ? "a4e050" : h == 1 ? "4aa02c" : "66bc38");
            }
        }

        return c;
    }

    private static Canvas Weed(int variant)
    {
        Random rng = Seeded("decor_weed" + variant);
        Canvas c = New(16, 16);
        int x = 5 + rng.Next(6);
        int y = 12;
        c.Px(x - 1, y + 1, Rgba.Hex("2c5a28", 60));
        c.Px(x, y + 1, Rgba.Hex("2c5a28", 80));
        for (int h = 0; h < 6; h++)
        {
            c.Px(x, y - h, h < 2 ? "3f7a34" : "569a3c");
        }

        c.Px(x - 1, y - 1, "4a8a38").Px(x - 2, y - 2, "62a844").Px(x - 3, y - 2, "62a844").Px(x - 3, y - 3, "62a844").Px(x - 4, y - 3, "9ad465");
        c.Px(x + 1, y - 1, "4a8a38").Px(x + 2, y - 2, "62a844").Px(x + 3, y - 2, "62a844").Px(x + 3, y - 3, "62a844").Px(x + 4, y - 3, "9ad465");
        c.Px(x - 1, y - 3, "62a844").Px(x + 1, y - 4, "62a844").Px(x - 1, y - 4, "9ad465");
        if (variant == 0)
        {
            c.Px(x, y - 6, "b89a48").Px(x, y - 7, "d8be66").Px(x - 1, y - 6, "8a7236");
        }
        else
        {
            c.Px(x - 1, y - 6, "c8a8d8").Px(x + 1, y - 6, "c8a8d8").Px(x, y - 7, "e4d0ee").Px(x, y - 6, "f0d860");
        }

        return c;
    }

    private static Canvas Wildflower(int variant)
    {
        Random rng = Seeded("decor_flower" + variant);
        Canvas c = New(16, 16);
        Rgba petal = variant switch { 0 => "f6f0de", 1 => "f3d24a", 2 => "ec92b0", _ => "8fb4ec" };
        Rgba heart = variant switch { 0 => "f0b830", 1 => "c87a28", 2 => "fbe27a", _ => "f6f0de" };
        int x = 4 + rng.Next(8);
        int y = 7 + rng.Next(4);
        c.Px(x, y + 5, Rgba.Hex("2c5a28", 70));
        c.Px(x, y + 1, "3f7c36").Px(x, y + 2, "3f7c36").Px(x, y + 3, "3f7c36").Px(x, y + 4, "34682e");
        c.Px(x - 1, y + 3, "5aa040").Px(x - 2, y + 2, "7cc055").Px(x + 1, y + 2, "5aa040").Px(x + 2, y + 1, "7cc055");
        c.Px(x - 1, y - 1, petal.Mix("ffffff", 0.4f)).Px(x + 1, y - 1, petal).Px(x - 1, y + 1, petal.Mix("5a6a40", 0.15f)).Px(x + 1, y + 1, petal.Mix("5a6a40", 0.3f));
        c.Px(x - 1, y, petal).Px(x + 1, y, petal).Px(x, y - 1, petal).Px(x, y + 1, petal.Mix("5a6a40", 0.25f)).Px(x, y, heart);
        return c;
    }

    // A few dry stalks and a cap of snow where a tuft of grass pokes through the winter.
    private static Canvas Stalks(int variant)
    {
        Random rng = Seeded("decor_dry" + variant);
        Canvas c = New(16, 16);
        int x = 4 + rng.Next(8);
        int y = 10 + rng.Next(4);
        c.Px(x - 1, y + 1, Rgba.Hex("7a8cb0", 90)).Px(x, y + 1, Rgba.Hex("7a8cb0", 110)).Px(x + 1, y + 1, Rgba.Hex("7a8cb0", 70));
        for (int b = 0; b < 3; b++)
        {
            int bx = x + b - 1;
            int height = 2 + rng.Next(3);
            int lean = rng.Next(3) - 1;
            for (int h = 0; h < height; h++)
            {
                c.Px(bx + (h >= 2 ? lean : 0), y - h, h == height - 1 ? "c8a860" : "8a6a3c");
            }
        }

        c.Px(x, y - 1, "f4f9fd").Px(x - 1, y, "f4f9fd").Px(x + 1, y, "e2ebf6");
        return c;
    }

    private static Canvas Pebble(int variant)
    {
        Random rng = Seeded("decor_pebble" + variant);
        Canvas c = New(16, 16);
        int x = 4 + rng.Next(8);
        int y = 8 + rng.Next(5);
        c.Px(x + 1, y + 2, Rgba.Hex("2c3a28", 80)).Px(x + 2, y + 2, Rgba.Hex("2c3a28", 60));
        c.Px(x, y, "a6a2a4").Px(x + 1, y, "8a868e").Px(x, y - 1, "c8c4c4").Px(x + 1, y - 1, "a6a2a4").Px(x, y + 1, "6c6874").Px(x + 1, y + 1, "6c6874");
        if (variant == 1)
        {
            c.Px(x + 2, y, "8a868e").Px(x + 2, y - 1, "a6a2a4").Px(x + 3, y, "6c6874");
        }

        return c;
    }

    private static Canvas Clod(int variant)
    {
        Random rng = Seeded("decor_clod" + variant);
        Canvas c = New(16, 16);

        for (int i = 0; i < 2 + variant; i++)
        {
            int x = 2 + rng.Next(11);
            int y = 3 + rng.Next(10);
            c.Px(x, y + 1, Rgba.Hex("5a3a2a", 90)).Px(x + 1, y + 1, Rgba.Hex("5a3a2a", 70));
            c.Px(x, y, "8a5a24").Px(x + 1, y, "744a1c").Px(x, y - 1, "dcaa4c").Px(x + 1, y - 1, "b88434");
        }

        if (variant == 1)
        {
            int x = 3 + rng.Next(6);
            int y = 7 + rng.Next(5);
            c.Line(x, y, x + 4, y - 1, "6a4a30").Px(x + 1, y + 1, Rgba.Hex("5a3a2a", 70));
        }

        return c;
    }

    // A scallop, a cone shell, a starfish or a flat sand coloured stone, each with the little shadow it casts on the sand.
    private static Canvas Shell(int variant)
    {
        Random rng = Seeded("decor_shell" + variant);
        Canvas c = New(16, 16);
        int x = 4 + rng.Next(7);
        int y = 7 + rng.Next(6);
        Rgba cast = Rgba.Hex("8a6a3c", 70);
        switch (variant)
        {
            case 0:
                c.Px(x + 1, y + 2, cast).Px(x + 2, y + 2, cast).Px(x + 3, y + 2, Rgba.Hex("8a6a3c", 40));
                c.Px(x, y, "d98a7c").Px(x + 1, y - 1, "f4c4b4").Px(x + 2, y - 1, "f4c4b4").Px(x + 3, y, "d98a7c");
                c.Px(x + 1, y, "e8a496").Px(x + 2, y, "e8a496").Px(x + 1, y + 1, "b86a60").Px(x + 2, y + 1, "b86a60");
                break;
            case 1:
                c.Px(x + 1, y + 2, cast).Px(x + 2, y + 2, cast).Px(x + 3, y + 2, Rgba.Hex("8a6a3c", 40));
                c.Px(x, y, "f6ecd2").Px(x + 1, y, "e6d4aa").Px(x + 2, y, "c8a878").Px(x, y + 1, "d8c498").Px(x + 1, y + 1, "b89868").Px(x + 2, y + 1, "98784c").Px(x + 1, y - 1, "f6ecd2");
                break;
            case 2:
                c.Px(x + 1, y + 2, cast).Px(x + 2, y + 2, cast);
                c.Px(x + 1, y - 1, "e8884a").Px(x, y, "e8884a").Px(x + 1, y, "f4a868").Px(x + 2, y, "e8884a").Px(x + 3, y, "e8884a").Px(x + 1, y + 1, "c86a38").Px(x + 2, y + 1, "c86a38");
                c.Px(x + 2, y - 1, "d4703a").Px(x, y + 1, "d4703a").Px(x + 3, y + 1, "b85a30");
                break;
            default:
                c.Px(x + 1, y + 2, cast).Px(x + 2, y + 2, cast);
                c.Px(x, y, "e6d8b6").Px(x + 1, y, "c8b88e").Px(x + 2, y, "a89870").Px(x, y - 1, "f4ead0").Px(x + 1, y - 1, "e6d8b6").Px(x + 1, y + 1, "8c7c58").Px(x + 2, y + 1, "8c7c58");
                break;
        }

        return c;
    }

    // Small things lying on a cave floor: stones, cracks, bones, mushrooms, puddles with a glint and shards of glowing crystal and patches of moss, each placed where the seeded dice put it.
    private static Canvas CaveDecor(string kind, int variant)
    {
        Random rng = Seeded($"decor_cave{kind}{variant}");
        Canvas c = New(16, 16);
        int x = 3 + rng.Next(8);
        int y = 5 + rng.Next(6);
        Rgba cast = Rgba.Hex("0c0614", 90);
        switch (kind)
        {
            case "stone":
                for (int stone = 0; stone < 2 + variant; stone++)
                {
                    int sx = 2 + rng.Next(11);
                    int sy = 4 + rng.Next(9);
                    c.Px(sx + 1, sy + 1, cast).Px(sx + 2, sy + 1, Rgba.Hex("0c0614", 55));
                    c.Px(sx, sy, "a89eb4").Px(sx + 1, sy, "7c7488").Px(sx, sy - 1, "cac2d2").Px(sx + 1, sy - 1, "a89eb4").Px(sx, sy + 1, "4c4458");
                }

                break;
            case "crack":
                int cx = x;
                int cy = y;
                for (int step = 0; step < 6 + variant * 2; step++)
                {
                    c.Px(cx + 1, cy, Rgba.Hex("8a7a94", 110)).Px(cx, cy, "0e0812");
                    cx += rng.Next(3) == 0 ? -1 : 1;
                    cy += rng.Next(3) == 0 ? 0 : 1;
                    cy = Math.Min(cy, 14);
                    cx = Math.Clamp(cx, 1, 13);
                }

                break;
            case "bones":
                c.Px(x + 1, y + 2, cast).Px(x + 2, y + 2, cast).Px(x + 3, y + 2, Rgba.Hex("0c0614", 55));
                if (variant == 0)
                {
                    c.Line(x, y, x + 4, y + 1, "dcd2b8").Line(x, y + 1, x + 4, y + 2, "9a8e76");
                    c.Px(x - 1, y - 1, "f2ead2").Px(x - 1, y + 1, "dcd2b8").Px(x + 5, y, "f2ead2").Px(x + 5, y + 2, "dcd2b8");
                }
                else
                {
                    c.Rect(x, y - 1, 4, 3, "e6dcc2").Rect(x, y - 1, 4, 1, "f6eed8").Rect(x + 1, y + 2, 2, 1, "b8ac92");
                    c.Px(x, y, "1a1220").Px(x + 2, y, "1a1220").Px(x + 3, y + 1, "9a8e76");
                }

                break;
            case "shroom":
                bool glow = variant == 1;
                Rgba cap = glow ? Rgba.Hex("48d4c0") : Rgba.Hex("c4586c");
                Rgba lit = glow ? Rgba.Hex("b8fff0") : Rgba.Hex("f08c9c");
                Rgba under = glow ? Rgba.Hex("208c88") : Rgba.Hex("7c2c48");
                foreach ((int dx, int dy, int size) in new[] { (0, 0, 3), (4, 2, 2), (-3, 3, 2) })
                {
                    int mx = x + dx;
                    int my = y + dy;
                    c.Px(mx + 1, my + 2, "e6dcc8").Px(mx + 1, my + 3, "a89c88");
                    c.Rect(mx - (size == 3 ? 1 : 0), my, size + (size == 3 ? 2 : 1), 1, cap).Rect(mx - (size == 3 ? 1 : 0), my + 1, size + (size == 3 ? 2 : 1), 1, under);
                    c.Px(mx, my, lit);
                }

                break;
            case "moss":
                Rgba mossDeep = variant % 2 == 0 ? Rgba.Hex("3c7a3c") : Rgba.Hex("2a7a72");
                Rgba mossMid = variant % 2 == 0 ? Rgba.Hex("62b44c") : Rgba.Hex("40b8a4");
                Rgba mossLit = variant % 2 == 0 ? Rgba.Hex("c4f478") : Rgba.Hex("a4f8e4");
                Rgba spore = variant % 2 == 0 ? Rgba.Hex("f4ffb4", 190) : Rgba.Hex("d8fff4", 190);
                if (variant < 2)
                {
                    for (int blob = 0; blob < 3; blob++)
                    {
                        float bx = 4 + rng.Next(8);
                        float by = 6 + rng.Next(6);
                        float rx = 2.6f + (rng.NextSingle() * 2.2f);
                        float ry = 1.7f + (rng.NextSingle() * 1.3f);
                        c.Ellipse(bx, by + 0.6f, rx, ry, Rgba.Hex("0c1a10", 90)).Ellipse(bx, by, rx, ry, mossDeep.WithAlpha(215)).Ellipse(bx - 0.4f, by - 0.5f, rx * 0.7f, ry * 0.65f, mossMid.WithAlpha(235));
                    }

                    for (int speck = 0; speck < 22; speck++)
                    {
                        int mx = 2 + rng.Next(12);
                        int my = 4 + rng.Next(9);
                        if (c.Get(mx, my).A > 150)
                        {
                            c.Px(mx, my, speck % 2 == 0 ? mossLit : mossMid);
                        }
                    }

                    for (int tuft = 0; tuft < 3; tuft++)
                    {
                        int tx = 3 + rng.Next(10);
                        int ty = 5 + rng.Next(7);
                        c.Px(tx, ty - 1, mossLit).Px(tx + (tuft % 2 == 0 ? 1 : -1), ty - 2, spore);
                        c.Px(tx + 3 - (tuft * 3), ty - 3 - tuft, spore);
                    }
                }
                else
                {
                    foreach (int start in new[] { 1 + rng.Next(4), 9 + rng.Next(4) })
                    {
                        int span = 4 + rng.Next(2);
                        for (int dx = 0; dx < span; dx++)
                        {
                            int length = 1 + (int)(3 * MathF.Sin(MathF.PI * (dx + 0.5f) / span)) + rng.Next(2);
                            for (int dy = 0; dy < length; dy++)
                            {
                                c.Px(start + dx, 5 + dy, dy == 0 ? mossLit : dy < length - 1 ? mossMid : mossDeep);
                            }

                            c.Px(start + dx, 5 + length, Rgba.Hex("0c1a10", 70));

                            if (dx == span / 2)
                            {
                                c.Px(start + dx, 7 + length, spore);
                            }
                        }
                    }
                }

                break;
            case "puddle":
                c.Ellipse(8, 9.5f, 5.6f + variant, 2.8f, Rgba.Hex("0c0818", 150)).Ellipse(8, 9.2f, 5f + variant, 2.3f, Rgba.Hex("1c2a52", 215));
                c.Ellipse(7.2f, 8.9f, 3.4f + variant, 1.1f, Rgba.Hex("34558c", 190)).Px(3 - variant, 9, Rgba.Hex("0c0818", 150)).Px(13 + variant, 10, Rgba.Hex("1c2a52", 200)).Px(9, 7, Rgba.Hex("1c2a52", 200));
                c.Px(5, 9, "dff4ff").Px(6, 9, "8cbce8").Px(10 + variant, 10, "ffffff").Px(9 + variant, 10, "8cbce8");
                break;
            default:
                Rgba body = variant == 0 ? Rgba.Hex("8a62c4") : Rgba.Hex("3cb4d8");
                Rgba shine = variant == 0 ? Rgba.Hex("d8b8ff") : Rgba.Hex("b8f4ff");
                c.Ellipse(x + 2, y + 3, 4.4f, 2.4f, body.WithAlpha(40));
                c.Poly(body, (x, y + 4), (x + 1, y), (x + 2, y + 4)).Poly(shine, (x + 1, y), (x + 1, y + 4), (x, y + 4));
                c.Poly(body, (x + 2, y + 4), (x + 4, y + 1), (x + 5, y + 4)).Px(x + 4, y + 1, "ffffff").Px(x + 1, y, "ffffff");
                c.Rect(x, y + 4, 6, 1, Rgba.Hex("1a1030", 140));
                break;
        }

        return c;
    }

    // The things that dress a room: a window, pictures, a shelf, a hanging pot and a lamp on the wall, the glow before a hearth, a mat, rugs by the sides that end them, and the beam of daylight through a window.
    private static void RoomDecor()
    {
        Canvas window = New(16, 16);
        window.Rect(2, 3, 12, 10, "4a2c28").Rect(3, 4, 10, 8, "e8bc7c");
        string[] dusk = ["a8d8f4", "bce4f8", "d4eefc", "e8f0f0", "f6ecc8", "f8dca0", "f0c880", "e8b868"];
        for (int row = 0; row < dusk.Length; row++)
        {
            window.Rect(3, 4 + row, 10, 1, dusk[row]);
        }

        window.Rect(7, 4, 2, 8, "e8bc7c").Rect(8, 4, 1, 8, "b8844c").Rect(3, 7, 10, 1, "e8bc7c").Rect(3, 8, 10, 1, "b8844c");
        window.Px(4, 5, "ffffff").Px(5, 6, "ffffff").Px(10, 10, "fff4d0").Px(11, 9, "fff4d0");
        for (int y = 4; y < 12; y++)
        {
            int w = y < 6 ? 3 : 2;
            window.Rect(2, y, w, 1, "b4443c").Rect(14 - w, y, w, 1, "8a2c34");
            window.Px(2, y, y % 3 == 0 ? "d8645c" : "b4443c").Px(13, y, y % 3 == 1 ? "a03438" : "6c2028");
        }

        window.Rect(2, 6, 2, 1, "e8bc7c").Rect(12, 6, 2, 1, "c89860");
        window.Rect(0, 1, 16, 2, "b4443c").Rect(0, 1, 16, 1, "d8645c").Rect(0, 3, 16, 1, "8a2c34");
        for (int x = 1; x < 16; x += 4)
        {
            window.Rect(x, 4, 2, 1, "8a2c34");
        }

        window.Rect(0, 0, 16, 1, "e8bc7c").Px(0, 0, "8a5634").Px(15, 0, "8a5634");
        window.Rect(0, 13, 16, 1, "e8bc7c").Rect(0, 14, 16, 1, "c89860").Rect(0, 15, 16, 1, "8a5634");
        Add("decor_window", window);

        foreach ((int i, string sky, string ground, string figure) in new[] { (0, "9cd0e8", "58a048", "fce678"), (1, "d8c8a0", "5c7ca8", "e8b890"), (2, "e8d8b0", "5c94c4", "e2542c") })
        {
            Canvas frame = New(16, 16);
            frame.Rect(3, 5, 10, 8, "4a2c28").Rect(4, 6, 8, 6, Wood.Light).Rect(5, 7, 6, 4, sky).Px(13, 8, Rgba.Hex("180c20", 50)).Rect(4, 13, 9, 1, Rgba.Hex("180c20", 50));
            if (i == 0)
            {
                frame.Rect(5, 9, 6, 2, ground).Px(6, 9, "7cc060").Px(9, 8, figure).Px(10, 8, figure);
            }
            else if (i == 1)
            {
                frame.Rect(6, 9, 4, 2, ground).Rect(7, 7, 2, 2, figure).Px(7, 7, "6c4430");
            }
            else
            {
                frame.Rect(7, 9, 2, 2, ground).Px(7, 8, figure).Px(9, 8, "fde060").Px(8, 7, "58a048");
            }

            Add("decor_frame" + i, frame);
        }

        Canvas shelf = New(16, 16);
        shelf.Rect(2, 10, 12, 2, Wood.Mid).Rect(2, 10, 12, 1, Wood.Light).Rect(2, 12, 12, 1, "4a2c28").Rect(3, 13, 1, 1, "4a2c28").Rect(12, 13, 1, 1, "4a2c28").Rect(3, 12, 10, 1, Rgba.Hex("180c20", 90));
        shelf.Rect(3, 6, 2, 4, "b4443c").Rect(5, 7, 2, 3, "3c7c9c").Px(3, 6, "d8645c").Px(5, 7, "5cb4d4").Rect(10, 6, 3, 4, "d4eefc").Rect(10, 6, 3, 1, "86bce0").Px(11, 8, "f6c428");
        Add("decor_wallshelf", shelf);

        Canvas hang = New(16, 16);
        hang.Rect(8, 3, 1, 3, "4a2c28").Rect(5, 7, 6, 4, "b8845c").Rect(5, 7, 6, 1, "dca87c").Rect(5, 10, 6, 1, "8c5c3c").Rect(4, 6, 8, 1, "dca87c");
        hang.Rect(5, 4, 6, 2, "3c7c34").Px(6, 4, "58a048").Px(9, 4, "58a048").Px(7, 3, "58a048");
        foreach ((int x, int y) in new[] { (5, 11), (4, 12), (5, 13), (4, 14), (10, 11), (11, 12), (10, 13), (11, 14), (8, 11), (8, 12) })
        {
            hang.Px(x, y, (x + y) % 2 == 0 ? "3c7c34" : "58a048");
        }

        Add("decor_hangpot", hang);

        Canvas sconce = New(16, 16);
        sconce.Ellipse(8, 5, 6, 5.5f, Rgba.Hex("ffd890", 46)).Ellipse(8, 5, 3.6f, 3.4f, Rgba.Hex("ffe8a8", 56));
        sconce.Rect(6, 7, 4, 2, "4a2c28").Rect(7, 8, 2, 2, "6c6c80").Rect(7, 5, 2, 3, "f4ecd8").Px(7, 5, "ffffff");
        sconce.Px(8, 4, "fffbd0").Px(8, 3, "fde060").Px(7, 4, "f89a30").Px(9, 4, "f89a30").Px(8, 2, "e2542c");
        Add("decor_sconce", sconce);

        Canvas hearth = New(16, 16);
        hearth.Ellipse(8, 7, 8, 7, Rgba.Hex("ff9a30", 26)).Ellipse(8, 7, 6, 5, Rgba.Hex("ffb450", 30)).Ellipse(8, 6, 3.6f, 3, Rgba.Hex("ffd890", 34));
        Add("decor_hearth", hearth);

        Canvas mat = New(16, 16);
        mat.Rect(0, 5, 16, 7, "6c4e32").Rect(0, 6, 16, 5, "b49a6c").Rect(0, 8, 16, 1, "8a6a44").Rect(0, 6, 16, 1, "d0b884").Rect(0, 11, 16, 1, Rgba.Hex("180c20", 60));
        foreach (int x in new[] { 2, 6, 10, 14 })
        {
            mat.Px(x, 7, "8a6a44").Px(x + 1, 9, "d0b884");
        }
        Add("decor_mat", mat);

        for (int edges = 0; edges < 16; edges++)
        {
            Canvas rug = New(16, 16);
            rug.Rect(0, 0, 16, 16, "86303c").Rect(6, 6, 4, 4, "a84c50").Px(7, 7, "d89888").Px(8, 8, "5c1424");
            for (int x = 1; x < 16; x += 4)
            {
                rug.Px(x, 3, "9a3c48").Px(x + 2, 12, "9a3c48");
            }

            Rgba[] hem = ["4a1424", "e8d8b0", "7c1c2c"];
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    int depth = Math.Min(Math.Min((edges & 1) != 0 ? y : 16, (edges & 2) != 0 ? 15 - x : 16), Math.Min((edges & 4) != 0 ? 15 - y : 16, (edges & 8) != 0 ? x : 16));
                    if (depth < hem.Length)
                    {
                        rug.Px(x, y, hem[depth]);
                    }
                }
            }

            foreach ((int sides, int x, int y) in new[] { (9, 0, 0), (3, 15, 0), (6, 15, 15), (12, 0, 15) })
            {
                if ((edges & sides) == sides)
                {
                    rug.Clear(x, y);
                    rug.Px(x == 0 ? 1 : 14, y == 0 ? 1 : 14, hem[0]);
                }
            }

            Add("decor_rug_" + edges, rug);
        }

        Canvas beam = New(24, 40);
        for (int y = 0; y < 40; y++)
        {
            int alpha = Math.Max(10, 64 - (y * 3 / 2));
            int x0 = 2 + (y * 3 / 10);
            beam.Rect(x0, y, 14, 1, Rgba.Hex("fff4c8", alpha));
            beam.Rect(x0 + 6, y, 2, 1, Rgba.Hex("fff4c8", alpha / 3));
            if (y is >= 17 and <= 18)
            {
                beam.Rect(x0, y, 14, 1, Rgba.Hex("fff4c8", alpha / 3));
            }
        }

        Add("decor_beam", beam);
    }

    // The soft shade a wall casts on the floor below it, deepest under the brink, or on the floor to its right.
    private static Canvas WallShade(bool below)
    {
        Canvas c = New(16, 16);
        int[] alpha = below ? [100, 70, 44, 22, 8] : [64, 34, 12];
        for (int d = 0; d < alpha.Length; d++)
        {
            for (int i = 0; i < 16; i++)
            {
                int fade = i % 5 == 2 && d > 0 ? 8 : 0;
                c.Px(below ? i : d, below ? d : i, Rgba.Hex("1c1030", Math.Max(0, alpha[d] - fade)));
            }
        }

        return c;
    }

    // The skirting a room's wall ends in and the rail it is capped with.
    private static Canvas Skirting(bool cap)
    {
        Canvas c = New(16, 16);
        if (cap)
        {
            c.Rect(0, 0, 16, 1, "3a2434").Rect(0, 1, 16, 1, "e0b676").Rect(0, 2, 16, 1, "8a5634").Rect(0, 3, 16, 1, Rgba.Hex("3a2434", 90)).Rect(0, 4, 16, 1, Rgba.Hex("3a2434", 40));
            return c;
        }

        c.Rect(0, 11, 16, 1, Rgba.Hex("3a2434", 70)).Rect(0, 12, 16, 1, "dcaa6c").Rect(0, 13, 16, 2, "a46c40").Rect(0, 15, 16, 1, "5a3424");
        for (int x = 3; x < 16; x += 8)
        {
            c.Px(x, 13, "6e4430").Px(x, 14, "6e4430");
        }

        return c;
    }

    private static void Terrain()
    {
        Add("cave_face", RockFace(CaveWall(), "cave_face", new Ramp("3a2b37", "6c5662", "a8929a"), "46343f", "c8b0b6"));
        Add("deep_face", RockFace(DeepWall(), "deep_face", new Ramp("261c30", "4c3c60", "827098"), "2e2238", "a08cb4"));
        Add("wallshade_n", WallShade(true));
        Add("wallshade_w", WallShade(false));
        Add("wallbase", Skirting(false));
        Add("wallcap", Skirting(true));
        for (int i = 0; i < 6; i++)
        {
            Add("decor_grass" + i, Tuft16(i));
        }

        for (int i = 0; i < 2; i++)
        {
            Add("decor_weed" + i, Weed(i));
            Add("decor_pebble" + i, Pebble(i));
            Add("decor_clod" + i, Clod(i));
        }

        for (int i = 0; i < 4; i++)
        {
            Add("decor_flower" + i, Wildflower(i));
        }

        for (int i = 0; i < 3; i++)
        {
            Add("decor_dry" + i, Stalks(i));
        }

        for (int i = 0; i < 4; i++)
        {
            Add("decor_shell" + i, Shell(i));
            Add("decor_print" + i, Prints(i));
            Add($"decor_posy{i}0", Posy(i, 0));
            Add($"decor_posy{i}1", Posy(i, 1));
        }

        for (int i = 0; i < 3; i++)
        {
            Add("decor_clump" + i, Clump(i));
            Add("decor_twig" + i, Twig(i));
            Add("decor_dirtstone" + i, DirtStone(i));
            Add("decor_damp" + i, Damp(i));
        }

        foreach ((string kind, int count) in new[] { ("stone", 3), ("crack", 3), ("bones", 2), ("shroom", 2), ("puddle", 2), ("crystal", 2), ("moss", 4) })
        {
            for (int i = 0; i < count; i++)
            {
                Add($"decor_cave{kind}{i}", CaveDecor(kind, i));
            }
        }

        RoomDecor();
    }
}

// Soft effects that only make the world feel alive: smoke, dust, ripples, drifting petals and leaves, and drops of water. They are drawn pale and tinted at run time.
static partial class Art
{
    private static void Ambience()
    {
        Canvas puff = New(8, 8);
        puff.Ellipse(4, 4, 3.8f, 3.6f, Rgba.Hex("d8d4dc", 90)).Ellipse(4, 4, 3, 2.8f, Rgba.Hex("e8e4ec", 120)).Ellipse(3.6f, 3.6f, 1.9f, 1.8f, Rgba.Hex("f8f6fa", 140));
        Add("fx_puff", puff);

        Canvas dust = New(6, 5);
        dust.Ellipse(3, 2.5f, 2.9f, 2.3f, Rgba.Hex("ffffff", 100)).Ellipse(3, 2.5f, 1.9f, 1.5f, Rgba.Hex("ffffff", 160)).Px(2, 1, Rgba.Hex("ffffff", 210));
        Add("fx_dust", dust);

        Canvas ripple = New(12, 6);
        for (int y = 0; y < 6; y++)
        {
            for (int x = 0; x < 12; x++)
            {
                float dx = (x + 0.5f - 6) / 5.6f;
                float dy = (y + 0.5f - 3) / 2.6f;
                float d = (dx * dx) + (dy * dy);
                if (d is <= 1.05f and >= 0.5f)
                {
                    ripple.Px(x, y, Rgba.Hex("ffffff", d > 0.8f ? 210 : 140));
                }
            }
        }

        Add("fx_ripple", ripple);
        Add("fx_petal", New(3, 3).Px(1, 0, "fff4f8").Px(0, 1, "ffcad8").Px(1, 1, "fff8fa").Px(2, 1, "ffb4c8").Px(1, 2, "ffcad8"));
        Add("fx_fall_leaf", New(4, 3).Px(1, 0, "fff0c8").Px(2, 0, "ffdc98").Rect(0, 1, 4, 1, "ffe8b0").Px(1, 2, "d8b070").Px(2, 2, "f4cc84"));
        Add("fx_drop", New(2, 3).Rect(0, 1, 2, 2, "5aa8f0").Px(0, 0, "b8e4ff").Px(1, 1, "b8e4ff"));
    }
}

// Autotiling: a tile at the rim of water, tilled soil, lava, a chasm or a cliff is drawn as four 8 by 8 quarters, each picked by the
// three neighbours beside it, so that patches have rounded outer and inner corners and uneven sides.
static partial class Art
{
    // Where the ground beside a patch shows in the top left quarter of a tile: how many pixels along an open side, from the tile's corner
    // (first) to its middle (last); how many from the corner by row for a rounded outer corner; and the nub at an inner corner. Every
    // table ends each side at the same depth, so that neighbouring quarters join up.
    private sealed record Contour(int[] Side, int[] Outer, int[] Inner);

    private static readonly Contour Shore = new([1, 1, 1, 1, 2, 2, 1, 1], [8, 5, 3, 2, 2, 1, 1, 1], [2, 1]);
    private static readonly Contour Furrows = new([1, 1, 1, 1, 2, 1, 1, 1], [8, 4, 3, 2, 1, 1, 1, 1], [2, 1]);

    private static readonly string[] Pieces = ["first", "second", "outer", "inner"];

    private static void Autotiles()
    {
        foreach (int frame in new[] { 0, 1 })
        {
            Quarters($"water{frame}", Water(frame), piece => Banked(piece, ["a98550", "6e5030", "d2eff8", Rgba.Hex("96d2ec", 160), Rgba.Hex("6eb4e0", 80)], frame: frame));
            Quarters($"ice_water{frame}", Water(frame), piece => Banked(piece, ["e4f6ff", "b4dcf0", "6c9cc4", "2c5c8c"]));
            Quarters($"spring{frame}", SpringWater(frame), piece => Stones(piece, new Ramp("4c4458", "7c7484", "a8a2ac"), false, ["5c5468", "2c6c7c"]));
            Quarters($"onsen{frame}", OnsenWater(frame), piece => Stones(piece, new Ramp("8c7c70", "c4b4a0", "e8dcc8"), false, ["9c8c80", "3c8c8c"]));
            Quarters($"snow_onsen{frame}", OnsenWater(frame), piece => Stones(piece, new Ramp("8c7c70", "c4b4a0", "e8dcc8"), true, ["9c8c80", "3c8c8c"]));
            Quarters($"lava{frame}", Molten("lava", frame), piece => Banked(piece, ["8c746c", "3c2830", "6c2418", Rgba.Hex("fcc030", 200)]));
        }

        Quarters("chasm", Chasm(), piece => Banked(piece, ["a8c4a4", "4c6c6c", "4c6c6c", "2c4058", Rgba.Hex("1c2c4c", 150)]));
        foreach (string name in new[] { "ice0", "ice1" })
        {
            Quarters(name, Ice(name), piece => Banked(piece, ["7cacd4", Rgba.Hex("e4f6ff", 170)]));
        }

        Rgba rim = "3a2216";
        Quarters("tilled", Tilled("tilled", false), piece => Banked(piece, [rim, rim.WithAlpha(120)], Furrows, shadow: rim.WithAlpha(60)));
        Quarters("tilled_wet", Tilled("tilled_wet", true), piece => Banked(piece, [rim.WithAlpha(230), rim.WithAlpha(100)], Furrows));

        foreach ((string name, Canvas top, Canvas face, Rgba light) in new[] { ("crag", Cliff(), CliffFace(), (Rgba)"a07c88"), ("cliff", SeaCliff(), SeaCliffFace(), (Rgba)"aebcc8"), ("bluff", Bluff(), BluffFace(), (Rgba)"bc9680") })
        {
            Quarters(name, top, piece => Banked(piece, ["1c1018", light, light.WithAlpha(120)]));
            Quarters(name + "_face", face, piece => Banked(piece, ["1c1018"]));
        }
    }

    // Cuts the four quarters of a tile into every shape. The shape is made for the top left quarter and turned for the others, while the
    // texture is cut where it lies, so that furrows and ripples keep their direction and run on across the tile.
    private static void Quarters(string name, Canvas tile, Func<string, (Canvas Ground, Canvas Over)> shape)
    {
        foreach (string piece in Pieces)
        {
            (Canvas ground, Canvas over) = shape(piece);

            for (int quarter = 0; quarter < 4; quarter++)
            {
                int left = quarter is 1 or 2 ? 8 : 0;
                int top = quarter >= 2 ? 8 : 0;
                Canvas c = New(8, 8);

                for (int y = 0; y < 8; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        if (!ground.Solid(x, y))
                        {
                            c.Px(x, y, tile.Get(left + x, top + y));
                        }
                    }
                }

                c.Blit(over, 0, 0);
                Add($"{name}_{piece}{quarter}", c);
                ground = ground.Rotate();
                over = over.Rotate();
            }
        }
    }

    // Whether a pixel of the top left quarter of a shape, or just beyond it, is the ground beside the patch.
    private static bool Outside(Contour shape, string piece, int x, int y)
    {
        int Deep(int along) => shape.Side[Math.Clamp(along, 0, 7)];

        if (x < 0 || y < 0)
        {
            return piece switch
            {
                "first" => y < 0 || x < 0 && y < Deep(-1 - x) - 2,
                "second" => x < 0 || y < 0 && x < Deep(-1 - y) - 2,
                "outer" => true,
                _ => x < 0 && y < 0 || (x < 0 ? y < Deep(-1 - x) : x < Deep(-1 - y)),
            };
        }

        return piece switch
        {
            "first" => y < Deep(x),
            "second" => x < Deep(y),
            "outer" => x < (y < 8 ? shape.Outer[y] : 1) || y < 1,
            _ => y < shape.Inner.Length && x < shape.Inner[y],
        };
    }

    // How far a pixel inside a patch lies from the ground beside it, 0 for the pixels that touch it.
    private static int Inward(Contour shape, string piece, int x, int y)
    {
        float best = 64;

        for (int j = -8; j < 16; j++)
        {
            for (int i = -8; i < 16; i++)
            {
                if (Outside(shape, piece, i, j))
                {
                    best = MathF.Min(best, ((x - i) * (x - i)) + ((y - j) * (y - j)));
                }
            }
        }

        return (int)MathF.Round(MathF.Sqrt(best)) - 1;
    }

    // A rim that follows the shape, one colour to each pixel of depth, with lapping flecks on water and a faint shadow on the ground around soil.
    private static (Canvas Ground, Canvas Over) Banked(string piece, Rgba[] rim, Contour? contour = null, int frame = 0, Rgba shadow = default)
    {
        Contour shape = contour ?? Shore;
        Canvas ground = New(8, 8);
        Canvas over = New(8, 8);

        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                if (Outside(shape, piece, x, y))
                {
                    ground.Px(x, y, "ffffff");

                    if (!Outside(shape, piece, x + 1, y) || !Outside(shape, piece, x, y + 1) || !Outside(shape, piece, x - 1, y) || !Outside(shape, piece, x, y - 1))
                    {
                        over.Px(x, y, shadow);
                    }

                    continue;
                }

                int depth = Inward(shape, piece, x, y);

                if (depth < rim.Length)
                {
                    over.Px(x, y, rim[Math.Max(depth, 0)]);
                }
                else if (rim.Length == 5 && depth == rim.Length && (x + y + (frame * 3)) % 7 == 0)
                {
                    over.Px(x, y, Rgba.Hex("b4e4f6", 130));
                }
            }
        }

        return (ground, over);
    }

    // A ring of stones along the rim of a warm pool, capped with snow in winter.
    private static (Canvas Ground, Canvas Over) Stones(string piece, Ramp stone, bool snow, Rgba[] rim)
    {
        (Canvas ground, Canvas under) = Banked(piece, [rim[0], rim[0], rim[1].WithAlpha(170)]);
        (float X, float Y)[] spots = piece switch
        {
            "first" => [(2, 2.4f), (6, 2.2f)],
            "second" => [(2.4f, 2), (2.2f, 6)],
            "outer" => [(6.4f, 2.4f), (3.6f, 3.6f), (2.4f, 6.4f)],
            _ => [(1.2f, 1.2f)],
        };

        foreach ((float x, float y) in spots)
        {
            float radius = piece == "inner" ? 1.8f : 2.1f;
            Part(under, l => l.Ball(x, y, radius, radius - 0.2f, stone));

            if (snow)
            {
                under.Ellipse(x, y - 1, radius, 1.1f, "f4f8fc").Px((int)x, (int)y - 1, "ffffff");
            }
            else
            {
                under.Px((int)x - 1, (int)y - 1, "ffffff");
            }
        }

        return (ground, under);
    }
}

// The edges between grounds, the corners of walls, rooms, rugs and laid paving.
static partial class Art
{
    private static readonly Contour Boulders = new([1, 1, 2, 2, 1, 2, 1, 1], [8, 5, 3, 2, 2, 1, 1, 1], [3, 2, 1]);
    private static readonly Contour Brickwork = new([1, 1, 1, 1, 1, 1, 1, 1], [5, 3, 2, 1, 1, 1, 1, 1], [2, 1]);
    private static readonly Contour Weave = new([1, 1, 1, 1, 1, 1, 1, 1], [3, 2, 1, 1, 1, 1, 1, 1], [1]);

    private static void Edges()
    {
        GroundLips();

        foreach ((string tile, Contour contour, Rgba light) in new (string, Contour, Rgba)[] { ("cave_wall", Boulders, "b49ca4"), ("deep_wall", Boulders, "82709a"), ("barrow_wall", Brickwork, "d8b47c"), ("arena_wall", Brickwork, "a88c88") })
        {
            Quarters(tile, Made(tile), piece => Banked(piece, ["1c1018", light, light.WithAlpha(110)], contour));
        }

        foreach ((string tile, Contour contour) in new[] { ("cave_face", Boulders), ("deep_face", Boulders), ("barrow_face", Brickwork), ("arena_face", Brickwork) })
        {
            Quarters(tile, Made(tile), piece => Banked(piece, ["1c1018"], contour));
        }

        Quarters("rug", Made("rug"), piece => Banked(piece, ["4c1826", "e8c070", "7c2434"], Weave));

        foreach (string paving in new[] { "plank_path", "brick_path", "terracotta_tile" })
        {
            Quarters(paving, Made(paving), RoundedCorner);
        }

        Quarters("roomframe", New(16, 16), Beam);
        Quarters("bedframe", Made("dirt"), Bed);
    }

    // The board round a raised bed, inside each open side of the soil: a dark edge, a lit top, its side and the shadow it drops on
    // the soil. An outer corner is rounded, and the floor shows past it.
    private static (Canvas Ground, Canvas Over) Bed(string piece)
    {
        Rgba[] wood = ["3a2218", "f0c888", "d09c5c", "8c5a34", "4c2c1c", Rgba.Hex("3a2216", 90)];
        Canvas ground = New(8, 8);
        Canvas over = New(8, 8);

        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                float round = x < 6 && y < 6 ? 6 - MathF.Sqrt(((5.5f - x) * (5.5f - x)) + ((5.5f - y) * (5.5f - y))) : Math.Min(x, y);
                int depth = piece switch
                {
                    "first" => y,
                    "second" => x,
                    "outer" => (int)MathF.Floor(round),
                    _ => Math.Max(x, y),
                };

                if (depth < 0)
                {
                    ground.Px(x, y, "ffffff");
                }
                else if (depth < wood.Length)
                {
                    over.Px(x, y, wood[depth]);
                }
            }
        }

        return (ground, over);
    }

    private static Canvas Made(string name) => Sprites.First(sprite => sprite.Name == name).Image;

    // The lips of the grounds that hang over lower ones beside them. Each is cut from the ground's own tile so that it matches it, with a darker
    // rim; the grass, alpine grass, snow and sand lips of PaintedLips are painted instead.
    private static void GroundLips()
    {
        Rgba body = "010101";
        Rgba rim = "020202";

        foreach ((string kind, string source) in new[] { ("stone", "stone_floor"), ("basalt", "basalt0"), ("brine", "brine0"), ("dirt", "dirt"), ("snow_dirt", "snow_dirt"), ("mud", "mud0"), ("scree", "scree"), ("dune", "dune0"), ("ash", "ash0"), ("shingle", "shingle0"), ("seabed", "seabed0"), ("tuff_wet", "tuff_wet0"), ("tuff", "tuff0"), ("heath", "heath0"), ("tuff_snow", "tuff_snow0") })
        {
            Canvas tile = Made(source);

            Canvas Textured(Canvas mask)
            {
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        Rgba found = mask.Get(x, y);

                        if (found == body || found == rim)
                        {
                            mask.Clear(x, y);
                            mask.Px(x, y, found == rim ? tile.Get(x, y).Mix("2b1a2c", 0.36f) : tile.Get(x, y));
                        }
                    }
                }

                return mask;
            }

            Rgba shade = kind == "tuff_snow" ? "3a4a78" : "3a2420";

            for (int sides = 1; sides < 16; sides++)
            {
                for (int variant = 0; variant < 2; variant++)
                {
                    string name = $"edge_{kind}{sides}_{variant}";
                    Add(name, Textured(SideLip(name, sides, body, body, body, rim, shade)));
                }
            }

            for (int corner = 0; corner < 4; corner++)
            {
                string name = $"edge_{kind}_notch{corner}";
                Add(name, Textured(CornerLip(name, corner, body, body, body, rim, shade)));
                string joint = $"edge_{kind}_fillet{corner}";
                Add(joint, Textured(Fillet(joint, corner, body, body, body, rim, shade)));
            }
        }
    }

    // Laid paving loses the tip of an outer corner, with a dark edge along the cut; its other quarters stay whole.
    private static (Canvas Ground, Canvas Over) RoundedCorner(string piece)
    {
        Canvas ground = New(8, 8);
        Canvas over = New(8, 8);

        if (piece == "outer")
        {
            int[] cut = [4, 2, 1, 1];

            for (int y = 0; y < cut.Length; y++)
            {
                ground.Rect(0, y, cut[y], 1, "ffffff");
                over.Px(cut[y], y, Rgba.Hex("2b1a2c", 130));
            }

            over.Px(0, cut.Length, Rgba.Hex("2b1a2c", 130));
        }

        return (ground, over);
    }

    // The wooden frame of a room, drawn on the dark beside it: a beam along each side that the room lies on, joined at outer corners and
    // squared off at inner ones. The shape is that of the top left quarter.
    private static (Canvas Ground, Canvas Over) Beam(string piece)
    {
        Rgba[] wood = ["3a2434", "dcaa6c", "a46c40", "5a3424"];
        Canvas over = New(8, 8);

        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                int depth = piece switch
                {
                    "first" => y,
                    "second" => x,
                    "outer" => Math.Min(x, y),
                    _ => Math.Max(x, y),
                };

                if (depth < wood.Length)
                {
                    over.Px(x, y, wood[depth]);
                }
            }
        }

        return (New(8, 8), over);
    }
}

// Farm animals and pets seen head on and from behind, for when they walk toward or away from the screen. Each has two frames that step
// in turn, like the side views.
static partial class Art
{
    // Two feet under a body. The first frame stands; the second lifts the left one.
    private static void Feet(Canvas c, int f, int left, int right, int top, int bottom, Rgba leg, Rgba foot)
    {
        c.Rect(left, top, 2, bottom - top - f, leg).Rect(left, bottom - f, 2, 1, foot);
        c.Rect(right, top, 2, bottom - top, leg).Rect(right, bottom, 2, 1, foot);
    }

    private static void Eyes(Canvas c, int left, int right, int y)
        => c.Rect(left, y, 1, 2, "1c101c").Rect(right, y, 1, 2, "1c101c").Px(left, y, "4c3450").Px(right, y, "4c3450");

    private static void ChickenFacing(Canvas c, int f, bool back)
    {
        Ramp white = new("c4b4c0", "f4eee4", "ffffff");
        Feet(c, f, 5, 9, 12, 14, "e8962c", "e8962c");
        if (back)
        {
            Part(c, l => l.Ball(8, 5.5f, 2.8f, 3, white).Rect(7, 1, 2, 2, "d83c38"), 0.55f);
            Part(c, l => l.Ball(8, 9.5f, 5, 4, white));
            Part(c, l => l.Poly(white.Mid, (5, 9), (6, 4), (8, 7), (10, 4), (11, 9)).Line(6, 5, 7, 8, white.Dark).Line(10, 5, 9, 8, white.Dark), 0.55f);
        }
        else
        {
            Part(c, l => l.Ball(8, 10, 4.8f, 3.8f, white));
            c.Line(4, 9, 5, 11, white.Dark).Line(12, 9, 11, 11, white.Dark);
            Part(c, l => l.Rect(7, 1, 2, 2, "d83c38").Ball(8, 5.5f, 3.2f, 3.2f, white), 0.55f);
            Eyes(c, 6, 9, 4);
            c.Rect(7, 6, 2, 2, "f4ac30").Rect(7, 7, 2, 1, "c87820").Rect(7, 8, 2, 1, "d83c38");
        }

        c.Outline();
    }

    private static void DuckFacing(Canvas c, int f, bool back)
    {
        Ramp body = new("6c4434", "a07048", "cc9c68");
        Ramp head = new("1c4c40", "2c8058", "5cbc78");
        Feet(c, f, 5, 9, 12, 14, "ee8428", "ee8428");
        if (back)
        {
            Part(c, l => l.Ball(8, 5.5f, 2.8f, 2.8f, head), 0.55f);
            Part(c, l => l.Ball(8, 10, 5.2f, 3.8f, body));
            Part(c, l => l.Poly(body.Dark, (6, 9), (8, 5), (10, 9)).Px(8, 6, "f4eee4"), 0.55f);
            c.Line(4, 9, 6, 11, body.Dark).Line(12, 9, 10, 11, body.Dark);
        }
        else
        {
            Part(c, l => l.Ball(8, 10, 5.2f, 3.8f, body).Ellipse(8, 11.5f, 3, 1.8f, body.Light));
            c.Line(3, 9, 5, 11, body.Dark).Line(13, 9, 11, 11, body.Dark);
            Part(c, l => l.Ball(8, 5, 3.2f, 3.2f, head).Rect(6, 8, 4, 1, "f4eee4"), 0.55f);
            Eyes(c, 6, 9, 3);
            c.Rect(6, 6, 4, 2, "f4b030").Rect(6, 7, 4, 1, "d08420");
        }

        c.Outline();
    }

    private static void CowFacing(Canvas c, int f, bool back)
    {
        Ramp hide = new("bcacb4", "f2ece0", "ffffff");
        Rgba patch = "4c3038";
        Feet(c, f, 7, 15, 14, 18, hide.Dark, "5c3c34");
        if (back)
        {
            Part(c, l => l.Ball(12, 5.5f, 3.6f, 3.4f, hide).Ellipse(7.5f, 5, 2, 1.2f, patch).Ellipse(16.5f, 5, 2, 1.2f, patch), 0.55f);
            c.Px(9, 2, "e8c888").Px(14, 2, "e8c888");
            Part(c, l => l.Ball(12, 11.5f, 7, 5.8f, hide).Ellipse(16, 11, 3.4f, 3.8f, patch).Ellipse(7, 14, 1.8f, 1.6f, patch));
            Part(c, l => l.Ellipse(12, 16, 2.6f, 1.4f, "f09ca8"), 0.55f);
            Part(c, l => l.Rect(11, 6, 1, 7, hide.Mid).Rect(12, 6, 1, 7, hide.Dark).Rect(10, 12, 3, 3, patch), 0.6f);
        }
        else
        {
            Part(c, l => l.Ball(12, 11.5f, 7.2f, 5.6f, hide).Ellipse(7, 11, 2.4f, 3, patch).Ellipse(17, 13, 2, 2.2f, patch));
            Part(c, l => l.Poly("a86c70", (6, 5), (8, 6), (7, 8)).Poly("a86c70", (18, 5), (16, 6), (17, 8)), 0.55f);
            Part(c, l => l.Ball(12, 7.5f, 4.6f, 4.8f, hide).Ellipse(9.5f, 5.5f, 2, 2.4f, patch), 0.55f);
            c.Px(8, 3, "e8c888").Px(7, 2, "fce4a8").Px(15, 3, "e8c888").Px(16, 2, "fce4a8");
            Eyes(c, 9, 14, 6);
            Part(c, l => l.Rect(9, 9, 6, 4, "f0a4a8").Rect(9, 9, 6, 1, "fcc4c4"), 0.6f);
            c.Px(10, 11, "8c3c4c").Px(13, 11, "8c3c4c");
        }

        c.Outline();
    }

    private static void SheepFacing(Canvas c, int f, bool back)
    {
        Ramp wool = new("c0acac", "f0e6d4", "fffaec");
        Ramp face = new("2c2030", "50404c", "74606c");
        Feet(c, f, 7, 15, 14, 18, face.Mid, face.Dark);

        void Fleece() => Part(c, l =>
        {
            foreach ((float x, float y, float r) in new[] { (7.5f, 10f, 3.5f), (12f, 8f, 4f), (16.5f, 10f, 3.5f), (16f, 13.5f, 3.5f), (12f, 14f, 3.8f), (8f, 13.5f, 3.5f) })
            {
                l.Ball(x, y, r, r, wool);
            }

            l.Ellipse(12, 11.5f, 5.5f, 4, wool.Mid);
            foreach ((int x, int y) in new[] { (8, 10), (12, 8), (15, 12), (10, 14) })
            {
                l.Line(x, y, x + 1, y + 1, wool.Dark).Px(x - 1, y, wool.Light);
            }
        });

        if (back)
        {
            Part(c, l => l.Ball(12, 5.5f, 3.2f, 3, face).Poly(face.Mid, (7, 5), (10, 4), (9, 7)).Poly(face.Mid, (17, 5), (14, 4), (15, 7)), 0.55f);
            Fleece();
            Part(c, l => l.Ball(12, 14.5f, 1.6f, 2.4f, new Ramp("a8949c", "dccfc0", "fffaec")), 0.55f);
        }
        else
        {
            Fleece();
            Part(c, l => l.Poly(face.Mid, (6, 7), (9, 7), (9, 10)).Poly(face.Mid, (18, 7), (15, 7), (15, 10)).Ball(12, 9, 3.6f, 4.4f, face), 0.55f);
            Part(c, l => l.Ball(12, 4.8f, 3.2f, 2, wool), 0.55f);
            c.Px(10, 8, "ffffff").Px(10, 9, "100810").Px(13, 8, "ffffff").Px(13, 9, "100810").Rect(11, 12, 2, 1, "e89ca4");
        }

        c.Outline();
    }

    private static void GoatFacing(Canvas c, int f, bool back)
    {
        Ramp coat = new("a48468", "dcc4a0", "f8ecd4");
        Rgba patch = "8c5834";
        Feet(c, f, 8, 14, 14, 18, coat.Dark, "3c2830");

        void Horns() => Part(c, l => l.Line(9, 4, 7, 1, "c8a46c").Line(10, 4, 8, 1, "c8a46c").Line(14, 4, 16, 1, "c8a46c").Line(13, 4, 15, 1, "c8a46c"), 0.6f);

        if (back)
        {
            Horns();
            Part(c, l => l.Ball(12, 6, 3.4f, 3.2f, coat).Poly(patch, (6, 5), (9, 5), (8, 8)).Poly(patch, (18, 5), (15, 5), (16, 8)), 0.55f);
            Part(c, l => l.Ball(12, 11.5f, 6, 5, coat).Ellipse(10, 10, 2.6f, 2.2f, patch));
            Part(c, l => l.Poly(coat.Mid, (10, 10), (12, 5), (14, 10)).Px(12, 6, coat.Light), 0.55f);
        }
        else
        {
            Part(c, l => l.Ball(12, 12, 6, 4.8f, coat).Ellipse(15, 13, 2.2f, 2, patch));
            Horns();
            Part(c, l => l.Poly(patch, (5, 6), (8, 6), (8, 9)).Poly(patch, (19, 6), (16, 6), (16, 9)), 0.55f);
            Part(c, l => l.Ball(12, 7.5f, 3.8f, 4.4f, coat), 0.55f);
            c.Rect(9, 6, 1, 2, "1c101c").Px(9, 6, "f4b830").Rect(14, 6, 1, 2, "1c101c").Px(14, 6, "f4b830");
            Part(c, l => l.Rect(10, 9, 4, 3, coat.Light), 0.6f);
            c.Px(10, 10, "6c3438").Px(13, 10, "6c3438").Rect(11, 12, 2, 3, coat.Light).Px(12, 14, coat.Dark);
        }

        c.Outline();
    }

    private static void PigFacing(Canvas c, int f, bool back)
    {
        Ramp skin = new("c4707c", "f09ca4", "fcc8c4");
        Feet(c, f, 7, 15, 14, 18, skin.Dark, "6c3c44");

        void Ears() => Part(c, l => l.Poly(skin.Mid, (6, 8), (6, 3), (10, 6)).Poly(skin.Mid, (18, 8), (18, 3), (14, 6)), 0.65f);

        if (back)
        {
            Ears();
            Part(c, l => l.Ball(12, 8, 4.4f, 4, skin), 0.55f);
            Part(c, l => l.Ball(12, 12, 7.2f, 5.4f, skin));
            c.Px(12, 9, skin.Dark).Px(13, 8, skin.Dark).Px(12, 7, skin.Dark).Px(11, 8, skin.Dark).Px(11, 9, skin.Light).Line(12, 14, 12, 16, skin.Dark);
        }
        else
        {
            Part(c, l => l.Ball(12, 12.5f, 7, 5, skin));
            Ears();
            Part(c, l => l.Ball(12, 9.5f, 5, 4.6f, skin), 0.55f);
            Eyes(c, 9, 14, 7);
            Part(c, l => l.Ellipse(12, 11.5f, 3, 2.2f, "f8b0b0").Px(11, 10, "ffd4cc"), 0.6f);
            c.Rect(10, 11, 1, 2, "8c3c4c").Rect(13, 11, 1, 2, "8c3c4c");
        }

        c.Outline();
    }

    private static void RabbitFacing(Canvas c, int f, bool back, Ramp fur, Rgba tail)
    {
        Part(c, l => l.Rect(4, 13 - f, 3, 2, fur.Mid).Rect(9, 13, 3, 2, fur.Mid), 0.6f);

        void Ears(bool inner) => Part(c, l =>
        {
            l.Rect(5, 1 + f, 2, 6 - f, fur.Mid).Rect(9, 1 + f, 2, 6 - f, fur.Mid);
            if (inner)
            {
                l.Rect(6, 2 + f, 1, 4 - f, "f4a0ac").Rect(9, 2 + f, 1, 4 - f, "f4a0ac");
            }
        }, 0.6f);

        if (back)
        {
            Ears(false);
            Part(c, l => l.Ball(8, 7 - f, 3, 2.8f, fur), 0.55f);
            Part(c, l => l.Ball(8, 10.5f - f, 4.8f, 3.8f, fur));
            Part(c, l => l.Ball(8, 11.5f - f, 2, 2, Ramp.Of(tail)), 0.55f);
        }
        else
        {
            Part(c, l => l.Ball(8, 11 - f, 4.6f, 3.4f, fur));
            Ears(true);
            Part(c, l => l.Ball(8, 8 - f, 3.6f, 3.2f, fur), 0.55f);
            Eyes(c, 6, 9, 7 - f);
            c.Rect(7, 9 - f, 2, 1, "e87890").Px(8, 10 - f, "f8c0c4");
        }

        c.Outline();
    }

    private static void AlpacaFacing(Canvas c, int f, bool back)
    {
        Ramp coat = new("a87850", "d8ac78", "f4d4a4");
        Ramp muzzle = new("c4a890", "f0dcc0", "fff4e0");
        Feet(c, f, 8, 14, 17, 22, coat.Mid, "4c3030");

        void Ears() => Part(c, l => l.Poly(coat.Mid, (8, 4), (8, 0), (11, 3)).Poly(coat.Mid, (16, 4), (16, 0), (13, 3)), 0.6f);

        void Fleece() => Part(c, l =>
        {
            foreach ((float x, float y, float r) in new[] { (8f, 15f, 3.8f), (12f, 14f, 4.2f), (16f, 15f, 3.8f), (10f, 17f, 3.4f), (14f, 17f, 3.4f) })
            {
                l.Ball(x, y, r, r, coat);
            }

            foreach ((int x, int y) in new[] { (8, 14), (12, 16), (15, 13) })
            {
                l.Px(x, y, coat.Dark).Px(x + 1, y + 1, coat.Dark).Px(x, y - 1, coat.Light);
            }
        });

        void Neck() => Part(c, l => l.Rect(10, 7, 4, 8, coat.Mid).Rect(10, 7, 1, 8, coat.Light), 0.55f);

        Ears();
        if (back)
        {
            Neck();
            Part(c, l => l.Ball(12, 6, 3.4f, 3.4f, coat), 0.55f);
            Fleece();
            Part(c, l => l.Ball(12, 17.5f, 1.6f, 2.4f, new Ramp("8c603c", "bc8c60", "f4d4a4")), 0.55f);
        }
        else
        {
            Fleece();
            Neck();
            Part(c, l => l.Ball(12, 6, 3.6f, 3.6f, coat), 0.55f);
            c.Ball(12, 3, 2.6f, 1.8f, muzzle);
            Eyes(c, 10, 13, 5);
            Part(c, l => l.Ball(12, 8.5f, 2.4f, 2, muzzle), 0.55f);
            c.Px(11, 8, "6c3c44").Px(12, 8, "6c3c44").Px(11, 9, "8c5c50");
        }

        c.Outline();
    }

    private static void QuailFacing(Canvas c, int f, bool back)
    {
        Ramp plumage = new("5c4034", "8c6448", "b89068");
        Ramp breast = new("8c6c70", "b4949c", "d8c0c0");
        Feet(c, f, 5, 9, 12, 14, "d89048", "d89048");

        void Knot() => c.Line(8, 3, 8, 2, "2b1a2c").Rect(8, 1, 2, 1, "2b1a2c");

        if (back)
        {
            Part(c, l => l.Ball(8, 6.5f, 2.6f, 2.6f, plumage), 0.55f);
            Knot();
            Part(c, l => l.Ball(8, 10, 4.6f, 3.6f, plumage));
            Part(c, l => l.Poly(plumage.Dark, (6, 9), (8, 6), (10, 9)), 0.55f);
            c.Px(6, 10, "f4e4c8").Px(10, 10, "f4e4c8").Px(8, 12, "f4e4c8");
        }
        else
        {
            Part(c, l => l.Ball(8, 10, 4.6f, 3.6f, plumage).Ellipse(8, 10.5f, 2.8f, 2.6f, breast.Mid));
            Part(c, l => l.Ball(8, 6.5f, 3, 2.8f, plumage), 0.55f);
            Knot();
            c.Rect(5, 5, 6, 1, "f4e4c8").Rect(6, 8, 4, 1, "f4e4c8");
            Eyes(c, 6, 9, 6);
            c.Rect(7, 7, 2, 1, "6c5450");
        }

        c.Outline();
    }

    private static void DogFacing(Canvas c, int f, bool back)
    {
        Ramp coat = new("8c5030", "c8823c", "ecb068");
        Rgba cream = "f8e4c0";
        Feet(c, f, 5, 9, 11, 14, coat.Mid, cream);

        void Ears() => Part(c, l => l.Poly("6c3828", (3, 4), (6, 3), (5, 9), (3, 8)).Poly("6c3828", (13, 4), (10, 3), (11, 9), (13, 8)), 0.55f);

        if (back)
        {
            Part(c, l => l.Ball(8, 6, 3.4f, 3.2f, coat), 0.55f);
            Ears();
            Part(c, l => l.Ball(8, 10, 4.4f, 3.4f, coat));
            Part(c, l => l.Line(8, 9, 8 + f, 4, coat.Mid).Line(7, 9, 7 + f, 4, coat.Mid).Px(8 + f, 3, cream).Px(7 + f, 3, cream), 0.55f);
        }
        else
        {
            Part(c, l => l.Ball(8, 10.5f, 4.4f, 3.2f, coat).Ellipse(8, 11.5f, 2.2f, 1.8f, cream));
            Part(c, l => l.Ball(8, 6.5f, 3.8f, 3.6f, coat), 0.55f);
            Ears();
            Eyes(c, 6, 9, 5);
            Part(c, l => l.Rect(6, 7, 4, 3, cream), 0.6f);
            c.Rect(7, 7, 2, 1, "2b1a2c").Px(8, 9, "e86c80").Rect(6, 10, 4, 1, "d8443c");
        }

        c.Outline();
    }

    private static void CatFacing(Canvas c, int f, bool back)
    {
        Ramp coat = new("4c4860", "7c7a8c", "aca8b0");
        Rgba stripe = "46405a";
        Rgba white = "f4f0ec";
        Feet(c, f, 5, 9, 11, 14, coat.Mid, white);

        void Head() => Part(c, l => l.Ball(8, 7, 3.8f, 3.2f, coat).Poly(coat.Mid, (4, 6), (4, 1), (8, 4)).Poly(coat.Mid, (12, 6), (12, 1), (8, 4)), 0.55f);

        if (back)
        {
            Head();
            c.Line(8, 4, 8, 6, stripe).Px(6, 5, stripe).Px(10, 5, stripe);
            Part(c, l => l.Ball(8, 10.5f, 4, 3.2f, coat).Line(5, 10, 11, 10, stripe).Line(5, 12, 11, 12, stripe));
            Part(c, l => l.Line(8, 10, 8, 4, coat.Mid).Line(9, 10, 9, 4, coat.Mid).Px(9 + f, 3, coat.Mid).Px(8 + f, 3, coat.Mid).Px(8, 7, stripe).Px(9, 5, stripe), 0.55f);
        }
        else
        {
            Part(c, l => l.Ball(8, 10.5f, 4, 3.2f, coat).Ellipse(8, 11, 2, 2.2f, white));
            Head();
            c.Px(5, 3, "e8869c").Px(11, 3, "e8869c").Line(8, 4, 8, 5, stripe);
            c.Px(6, 6, "a4e450").Px(6, 7, "2b1a2c").Px(9, 6, "a4e450").Px(9, 7, "2b1a2c").Rect(7, 8, 2, 1, "e8869c").Rect(6, 9, 4, 1, white);
        }

        c.Outline();
    }

    private static void ParrotFacing(Canvas c, int f, bool back)
    {
        Ramp body = new("a82830", "dc4038", "f47860");
        Ramp wing = new("24489c", "3e7ac2", "78b8ea");

        // The wings are up on one beat and folded on the next.
        if (f == 0)
        {
            Part(c, l => l.Poly(wing.Mid, (5, 7), (1, 2), (3, 8), (5, 10)).Poly(wing.Mid, (11, 7), (15, 2), (13, 8), (11, 10)).Px(2, 3, "4c9c3e").Px(14, 3, "4c9c3e"), 0.6f);
        }

        Part(c, l => l.Poly(wing.Mid, (6, 10), (8, 15), (10, 10)).Px(8, 12, "f0c638"), 0.55f);
        Part(c, l => l.Ball(8, 8.5f, 3.4f, 3.8f, body));
        if (f != 0)
        {
            Part(c, l => l.Poly(wing.Mid, (4, 6), (6, 7), (5, 12), (3, 10)).Poly(wing.Mid, (12, 6), (10, 7), (11, 12), (13, 10)).Px(4, 9, "4c9c3e").Px(12, 9, "4c9c3e"), 0.6f);
        }

        Part(c, l => l.Ball(8, 4.5f, 3, 2.8f, body), 0.55f);
        if (!back)
        {
            c.Ellipse(6, 4.5f, 1.3f, 1.3f, "fcf6ec").Ellipse(10, 4.5f, 1.3f, 1.3f, "fcf6ec").Px(6, 4, "2b1a2c").Px(10, 4, "2b1a2c");
            Part(c, l => l.Poly("f4c040", (7, 5), (9, 5), (8, 8)).Px(8, 7, "5c3c24"), 0.55f);
        }

        c.Outline();
    }

    private static void TurtleFacing(Canvas c, int f, bool back)
    {
        Ramp skin = new("3c7434", "64a444", "9cd064");
        Ramp shell = new("5c3c24", "8c6434", "bc9450");
        Part(c, l => l.Rect(2, 11 - f, 3, 3, skin.Mid).Rect(11, 11, 3, 3, skin.Mid), 0.55f);

        if (back)
        {
            Part(c, l => l.Ball(8, 5, 2.6f, 2.4f, skin), 0.55f);
            Part(c, l => l.Ball(8, 9.5f, 6, 4.2f, shell).Rect(2, 12, 12, 1, "d8b46c"), 0.65f);
            c.Px(8, 14, skin.Mid);
        }
        else
        {
            Part(c, l => l.Ball(8, 8.5f, 6, 4.2f, shell).Rect(2, 11, 12, 1, "d8b46c"), 0.65f);
            Part(c, l => l.Ball(8, 11, 3, 2.8f, skin), 0.55f);
            c.Px(6, 10, "2b1a2c").Px(9, 10, "2b1a2c").Rect(7, 12, 2, 1, skin.Dark);
        }

        c.Line(5, 7, 7, 5, shell.Dark).Line(7, 5, 9, 5, shell.Dark).Line(9, 5, 11, 7, shell.Dark).Line(5, 7, 11, 7, shell.Dark);
        c.Outline();
    }

    private static void Facings()
    {
        void Both(string name, int width, int height, Action<Canvas, int, bool> draw)
        {
            Add(name + "_down", Frames(width, height, (c, f) => draw(c, f, false)));
            Add(name + "_up", Frames(width, height, (c, f) => draw(c, f, true)));
        }

        Both("animal_chicken", 16, 16, ChickenFacing);
        Both("animal_duck", 16, 16, DuckFacing);
        Both("animal_cow", 24, 20, CowFacing);
        Both("animal_sheep", 24, 20, SheepFacing);
        Both("animal_goat", 24, 20, GoatFacing);
        Both("animal_pig", 24, 20, PigFacing);
        Both("animal_rabbit", 16, 16, (c, f, back) => RabbitFacing(c, f, back, new Ramp("b0a0ac", "ece4e0", "ffffff"), "ffffff"));
        Both("animal_alpaca", 24, 24, AlpacaFacing);
        Both("animal_quail", 16, 16, QuailFacing);
        Both("pet_dog", 16, 16, DogFacing);
        Both("pet_cat", 16, 16, CatFacing);
        Both("pet_rabbit", 16, 16, (c, f, back) => RabbitFacing(c, f, back, new Ramp("8a6a54", "c4a488", "ecd8bc"), "fcf6ec"));
        Both("pet_parrot", 16, 16, ParrotFacing);
        Both("pet_turtle", 16, 16, TurtleFacing);
    }
}
