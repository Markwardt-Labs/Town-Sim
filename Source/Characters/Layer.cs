namespace Markwardt.TownSim;

/// <summary>One part of the figure being painted: a grid of material numbers that is shaded, outlined and put onto the canvas as a whole, so every part gets the same lighting and a one pixel line around it.</summary>
/// <param name="width">The width in pixels, the same as the canvas.</param>
/// <param name="height">The height in pixels, the same as the canvas.</param>
internal sealed class Layer(int width, int height)
{
    private readonly List<Ramp> ramps = [default];
    private readonly byte[] material = new byte[width * height];
    private readonly sbyte[] tone = new sbyte[width * height];
    private int minX = width;
    private int maxX = -1;
    private int minY = height;
    private int maxY = -1;

    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; } = width;

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; } = height;

    /// <summary>Gets or sets the colour of the outline this layer is committed with when none is given, which lets each material be edged by a darker shade of itself, as in the reference art, rather than by one colour for the whole figure.</summary>
    public Rgba? Edge { get; set; }


    /// <summary>Adds a material to the part.</summary>
    /// <param name="ramp">The tones the material is shaded with.</param>
    /// <returns>The material's number, to paint with.</returns>
    public int Register(Ramp ramp)
    {
        int found = ramps.IndexOf(ramp);

        if (found > 0)
        {
            return found;
        }

        ramps.Add(ramp);

        return ramps.Count - 1;
    }

    /// <summary>Tells whether a pixel has been painted.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>True when the part covers it.</returns>
    public bool Has(int x, int y)
        => x >= 0 && y >= 0 && x < Width && y < Height && material[(y * Width) + x] != 0;

    /// <summary>Gets the material at a pixel.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The material number, 0 when there is none.</returns>
    public int At(int x, int y)
        => x >= 0 && y >= 0 && x < Width && y < Height ? material[(y * Width) + x] : 0;

    /// <summary>Paints one pixel.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone, or <see cref="Tone.Auto" /> to shade it by its place.</param>
    public void Set(int x, int y, int mat, Tone pixelTone = Tone.Auto)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return;
        }

        material[(y * Width) + x] = (byte)mat;
        tone[(y * Width) + x] = (sbyte)pixelTone;

        if (mat != 0)
        {
            minX = Math.Min(minX, x);
            maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y);
            maxY = Math.Max(maxY, y);
        }
    }

    /// <summary>Removes one pixel.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    public void Erase(int x, int y)
        => Set(x, y, 0);

    /// <summary>Paints a rectangle.</summary>
    /// <param name="x">The left column.</param>
    /// <param name="y">The top row.</param>
    /// <param name="w">The width.</param>
    /// <param name="h">The height.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone.</param>
    public void Rect(int x, int y, int w, int h, int mat, Tone pixelTone = Tone.Auto)
    {
        for (int j = 0; j < h; j++)
        {
            for (int i = 0; i < w; i++)
            {
                Set(x + i, y + j, mat, pixelTone);
            }
        }
    }

    /// <summary>Paints a run of pixels along a row.</summary>
    /// <param name="y">The row.</param>
    /// <param name="from">The first column.</param>
    /// <param name="to">The last column, inclusive.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone.</param>
    public void Row(int y, int from, int to, int mat, Tone pixelTone = Tone.Auto)
    {
        for (int x = from; x <= to; x++)
        {
            Set(x, y, mat, pixelTone);
        }
    }

    /// <summary>Paints a run of pixels down a column.</summary>
    /// <param name="x">The column.</param>
    /// <param name="from">The first row.</param>
    /// <param name="to">The last row, inclusive.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone.</param>
    public void Column(int x, int from, int to, int mat, Tone pixelTone = Tone.Auto)
    {
        for (int y = from; y <= to; y++)
        {
            Set(x, y, mat, pixelTone);
        }
    }

    /// <summary>Paints a filled ellipse by pixel centres.</summary>
    /// <param name="cx">The centre column, in pixel edges.</param>
    /// <param name="cy">The centre row, in pixel edges.</param>
    /// <param name="rx">The horizontal radius.</param>
    /// <param name="ry">The vertical radius.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone.</param>
    public void Ellipse(float cx, float cy, float rx, float ry, int mat, Tone pixelTone = Tone.Auto)
    {
        for (int y = (int)MathF.Floor(cy - ry); y <= (int)MathF.Ceiling(cy + ry); y++)
        {
            for (int x = (int)MathF.Floor(cx - rx); x <= (int)MathF.Ceiling(cx + rx); x++)
            {
                float dx = (x + 0.5f - cx) / rx;
                float dy = (y + 0.5f - cy) / ry;

                if ((dx * dx) + (dy * dy) <= 1f)
                {
                    Set(x, y, mat, pixelTone);
                }
            }
        }
    }

    /// <summary>Paints a filled polygon by pixel centres.</summary>
    /// <param name="points">The corners, in pixel edges.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone.</param>
    public void Polygon(IReadOnlyList<(float X, float Y)> points, int mat, Tone pixelTone = Tone.Auto)
    {
        int top = (int)MathF.Floor(points.Min(p => p.Y));
        int bottom = (int)MathF.Ceiling(points.Max(p => p.Y));

        for (int y = top; y <= bottom; y++)
        {
            float cy = y + 0.5f;
            List<float> hits = [];

            for (int i = 0; i < points.Count; i++)
            {
                (float x0, float y0) = points[i];
                (float x1, float y1) = points[(i + 1) % points.Count];

                if ((y0 <= cy && y1 > cy) || (y1 <= cy && y0 > cy))
                {
                    hits.Add(x0 + ((cy - y0) / (y1 - y0) * (x1 - x0)));
                }
            }

            hits.Sort();

            for (int i = 0; i + 1 < hits.Count; i += 2)
            {
                for (int x = (int)MathF.Ceiling(hits[i] - 0.5f); x + 0.5f < hits[i + 1]; x++)
                {
                    Set(x, y, mat, pixelTone);
                }
            }
        }
    }

    /// <summary>Paints a thick line, such as a limb, choosing the material by how far along it each pixel is.</summary>
    /// <param name="x0">The start column, in pixel edges.</param>
    /// <param name="y0">The start row, in pixel edges.</param>
    /// <param name="x1">The end column.</param>
    /// <param name="y1">The end row.</param>
    /// <param name="thickness">The thickness in pixels.</param>
    /// <param name="pick">Given the distance from the start and the distance to the end, the material to paint, or 0 for none.</param>
    public void Stroke(float x0, float y0, float x1, float y1, int thickness, Func<float, float, int> pick)
    {
        float length = MathF.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));
        int steps = Math.Max(1, (int)MathF.Ceiling(length * 3f));
        bool steep = MathF.Abs(y1 - y0) >= MathF.Abs(x1 - x0);

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            float x = x0 + ((x1 - x0) * t);
            float y = y0 + ((y1 - y0) * t);
            int mat = pick(length * t, length * (1f - t));

            if (mat == 0)
            {
                continue;
            }

            if (steep)
            {
                int left = (int)MathF.Floor(x - (thickness / 2f) + 0.5f);
                Row((int)MathF.Floor(y), left, left + thickness - 1, mat);
            }
            else
            {
                int upper = (int)MathF.Floor(y - (thickness / 2f) + 0.5f);
                Column((int)MathF.Floor(x), upper, upper + thickness - 1, mat);
            }
        }
    }

    /// <summary>Makes a copy with some columns and rows taken out, so that a part drawn on a roomy grid closes up without being redrawn: every cell moves left by the number of dropped columns before it (plus a fixed shift) and up by the number of dropped rows before it.</summary>
    /// <param name="columns">The columns to remove.</param>
    /// <param name="rows">The rows to remove.</param>
    /// <param name="shift">The number of columns every cell moves right afterwards, which may be negative.</param>
    /// <param name="width">The width of the copy, or null for this layer's own; cells that land outside it are dropped.</param>
    /// <returns>The closed-up copy.</returns>
    public Layer Collapse(IReadOnlyCollection<int> columns, IReadOnlyCollection<int> rows, int shift, int? width = null)
    {
        Layer result = new(width ?? Width, Height) { Edge = Edge };
        result.ramps.Clear();
        result.ramps.AddRange(ramps);

        for (int y = 0; y < Height; y++)
        {
            if (rows.Contains(y))
            {
                continue;
            }

            int ny = y - rows.Count(row => row < y);

            for (int x = 0; x < Width; x++)
            {
                int mat = material[(y * Width) + x];

                if (mat == 0 || columns.Contains(x))
                {
                    continue;
                }

                result.Set(x - columns.Count(column => column < x) + shift, ny, mat, (Tone)tone[(y * Width) + x]);
            }
        }

        return result;
    }

    /// <summary>Counts the painted pixels.</summary>
    /// <returns>The number of pixels the part covers.</returns>
    public int Count()
        => material.Count(m => m != 0);

    /// <summary>Shades the part, draws a line around it and puts it onto the canvas. The line is solid against empty canvas and a darkened blend over what is already drawn, so parts read as separate without the figure looking boxed in.</summary>
    /// <param name="target">The canvas.</param>
    /// <param name="line">The line colour, or null for the figure's own.</param>
    /// <param name="bevel">Whether to light the top and left edges and shade the bottom and right ones.</param>
    /// <param name="outline">Whether to draw the line.</param>
    public void Commit(Pixmap target, Rgba? line = null, bool bevel = true, bool outline = true)
    {
        Rgba edge = line ?? Edge ?? Ramp.Outline;

        if (maxX < 0)
        {
            return;
        }

        if (outline)
        {
            for (int y = Math.Max(0, minY - 1); y <= Math.Min(Height - 1, maxY + 1); y++)
            {
                for (int x = Math.Max(0, minX - 1); x <= Math.Min(Width - 1, maxX + 1); x++)
                {
                    if (Has(x, y) || !(Has(x - 1, y) || Has(x + 1, y) || Has(x, y - 1) || Has(x, y + 1)))
                    {
                        continue;
                    }

                    Rgba under = target.Get(x, y);
                    target.Set(x, y, under.IsClear ? edge : Rgba.Mix(under, edge, 0.62f));
                }
            }
        }

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int mat = material[(y * Width) + x];

                if (mat == 0)
                {
                    continue;
                }

                Tone pixelTone = (Tone)tone[(y * Width) + x];

                if (pixelTone == Tone.Auto)
                {
                    bool lit = !Has(x - 1, y) || !Has(x, y - 1);
                    bool shaded = !Has(x + 1, y) || !Has(x, y + 1);
                    pixelTone = !bevel || lit == shaded ? Tone.Mid : lit ? Tone.Light : Tone.Dark;
                }

                target.Set(x, y, ramps[mat].Get(pixelTone));
            }
        }
    }
}
