namespace Markwardt.TownSim;

/// <summary>One part of the figure being painted: a grid of material numbers that is shaded, outlined and put onto the canvas as a whole, so every part gets the same lighting and a one pixel line around it.</summary>
/// <param name="width">The width in pixels, the same as the canvas.</param>
/// <param name="height">The height in pixels, the same as the canvas.</param>
/// <param name="margin">How many columns the part may reach past each side of its width, which the canvas has room for too: its width is the part's plus twice this.</param>
internal sealed class Layer(int width, int height, int margin = 0)
{
    private readonly List<Ramp> ramps = [default];
    private readonly int stride = width + (2 * margin);
    private readonly byte[] material = new byte[(width + (2 * margin)) * height];
    private readonly sbyte[] tone = new sbyte[(width + (2 * margin)) * height];
    private int minX = width + (2 * margin);
    private int maxX = -1;
    private int minY = height;
    private int maxY = -1;

    /// <summary>Gets the width in pixels, not counting the margins.</summary>
    public int Width { get; } = width;

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; } = height;

    /// <summary>Gets or sets a row the outline leaves out, where the part grows out of another, as an arm does from the shoulder.</summary>
    public int? Seam { get; set; }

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
        => Covers(x + margin, y);

    /// <summary>Gets the material at a pixel.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The material number, 0 when there is none.</returns>
    public int At(int x, int y)
        => Material(x + margin, y);

    /// <summary>Paints one pixel.</summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="mat">The material.</param>
    /// <param name="pixelTone">The tone, or <see cref="Tone.Auto" /> to shade it by its place.</param>
    public void Set(int x, int y, int mat, Tone pixelTone = Tone.Auto)
    {
        x += margin;

        if (x < 0 || y < 0 || x >= stride || y >= Height)
        {
            return;
        }

        material[(y * stride) + x] = (byte)mat;
        tone[(y * stride) + x] = (sbyte)pixelTone;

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

    /// <summary>Paints a thick straight line one pixel at a time along its longer axis, so that it steps evenly and stays one thickness throughout, as a straight limb does.</summary>
    /// <param name="x0">The start column, in pixel edges.</param>
    /// <param name="y0">The start row, in pixel edges.</param>
    /// <param name="x1">The end column.</param>
    /// <param name="y1">The end row.</param>
    /// <param name="thickness">The thickness in pixels.</param>
    /// <param name="pick">Given the distance from the start, the material to paint, or 0 for none.</param>
    public void Line(float x0, float y0, float x1, float y1, int thickness, Func<float, int> pick)
    {
        float length = MathF.Sqrt(((x1 - x0) * (x1 - x0)) + ((y1 - y0) * (y1 - y0)));
        bool steep = MathF.Abs(y1 - y0) >= MathF.Abs(x1 - x0);
        (float from, float to) = steep ? (y0, y1) : (x0, x1);
        int first = (int)MathF.Floor(MathF.Min(from, to));
        int last = (int)MathF.Floor(MathF.Max(from, to));

        for (int i = first; i <= last; i++)
        {
            float t = to == from ? 0f : Math.Clamp((i + 0.5f - from) / (to - from), 0f, 1f);
            int mat = pick(length * t);

            if (mat == 0)
            {
                continue;
            }

            if (steep)
            {
                int left = (int)MathF.Floor(x0 + ((x1 - x0) * t) - (thickness / 2f) + 0.5f);
                Row(i, left, left + thickness - 1, mat);
            }
            else
            {
                int upper = (int)MathF.Floor(y0 + ((y1 - y0) * t) - (thickness / 2f) + 0.5f);
                Column(i, upper, upper + thickness - 1, mat);
            }
        }
    }

    /// <summary>Paints a small drawing written as rows of letters, where a dot leaves the pixel alone.</summary>
    /// <param name="rows">The rows of the drawing, top first.</param>
    /// <param name="x">The column of the drawing's left edge.</param>
    /// <param name="y">The row of the drawing's top edge.</param>
    /// <param name="ink">The material and tone each letter stands for.</param>
    public void Stamp(IReadOnlyList<string> rows, int x, int y, Func<char, (int Material, Tone Tone)> ink)
    {
        for (int j = 0; j < rows.Count; j++)
        {
            for (int i = 0; i < rows[j].Length; i++)
            {
                if (rows[j][i] != '.')
                {
                    (int mat, Tone pixelTone) = ink(rows[j][i]);
                    Set(x + i, y + j, mat, pixelTone);
                }
            }
        }
    }

    /// <summary>Counts the painted pixels.</summary>
    /// <returns>The number of pixels the part covers.</returns>
    public int Count()
        => material.Count(m => m != 0);

    /// <summary>Gets the pixels of the layer that lie beside something on a picture it has not yet been committed to.</summary>
    /// <param name="target">The picture.</param>
    /// <param name="beside">Tells whether a colour of the picture is what is looked for.</param>
    /// <returns>The pixels, in the picture's own columns and rows.</returns>
    public IReadOnlyList<(int X, int Y)> Border(Pixmap target, Func<Rgba, bool> beside)
    {
        List<(int X, int Y)> border = [];
        bool Found(int x, int y)
            => !Covers(x, y) && beside(target.Get(x, y));


        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (Covers(x, y) && (Found(x - 1, y) || Found(x + 1, y) || Found(x, y - 1) || Found(x, y + 1)))
                {
                    border.Add((x, y));
                }
            }
        }

        return border;
    }

    /// <summary>Shades the part, draws a line around it and puts it onto the canvas. Unless a colour is given, each pixel of the line is a darker shade of the material it borders, gentler on the lit top and left than on the shaded bottom and right. The line is solid against empty canvas and a darkened blend over what is already drawn, so parts read as separate without the figure looking boxed in.</summary>
    /// <param name="target">The canvas.</param>
    /// <param name="line">The line colour, or null for the materials' own.</param>
    /// <param name="bevel">Whether to light the top and left edges and shade the bottom and right ones.</param>
    /// <param name="outline">Whether to draw the line.</param>
    /// <param name="over">How far the line covers what is already drawn under it, from 0 to 1.</param>
    /// <param name="unlined">Tells whether a pixel is left without a line, as where the part lies on another that it belongs to, or null for a line all round.</param>
    public void Commit(Pixmap target, Rgba? line = null, bool bevel = true, bool outline = true, float over = 0.62f, Func<int, int, bool>? unlined = null)
    {
        if (maxX < 0)
        {
            return;
        }

        if (outline)
        {
            for (int y = Math.Max(0, minY - 1); y <= Math.Min(Height - 1, maxY + 1); y++)
            {
                for (int x = Math.Max(0, minX - 1); x <= Math.Min(stride - 1, maxX + 1); x++)
                {
                    if (y == Seam || Covers(x, y) || !(Covers(x - 1, y) || Covers(x + 1, y) || Covers(x, y - 1) || Covers(x, y + 1)) || unlined?.Invoke(x - margin, y) == true)
                    {
                        continue;
                    }

                    Rgba edge = line ?? EdgeAt(x, y);
                    Rgba under = target.Get(x, y);
                    target.Set(x, y, under.IsClear ? edge : Rgba.Mix(under, edge, over));
                }
            }
        }

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                int mat = material[(y * stride) + x];

                if (mat == 0)
                {
                    continue;
                }

                Tone pixelTone = (Tone)tone[(y * stride) + x];

                if (pixelTone == Tone.Auto)
                {
                    bool lit = !Covers(x - 1, y) || !Covers(x, y - 1);
                    bool shaded = !Covers(x + 1, y) || !Covers(x, y + 1);
                    pixelTone = !bevel || lit == shaded ? Tone.Mid : lit ? Tone.Light : Tone.Dark;
                }

                target.Set(x, y, ramps[mat].Get(pixelTone));
            }
        }
    }

    private bool Covers(int x, int y)
        => Material(x, y) != 0;

    private int Material(int x, int y)
        => x >= 0 && y >= 0 && x < stride && y < Height ? material[(y * stride) + x] : 0;

    private Rgba EdgeAt(int x, int y)
    {
        int shaded = Covers(x, y - 1) ? Material(x, y - 1) : Material(x - 1, y);

        return shaded != 0 ? ramps[shaded].Line : ramps[Covers(x, y + 1) ? Material(x, y + 1) : Material(x + 1, y)].Soft;
    }
}
