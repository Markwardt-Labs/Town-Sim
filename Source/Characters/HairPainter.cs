namespace Markwardt.TownSim;

/// <summary>Paints every hairstyle in the wardrobe, as a layer behind the body and a layer over the head, from a small description of each style: a crown, a fringe, hair beside and behind the head, and tied or plaited parts.</summary>
internal sealed class HairPainter
{
    private readonly int canvas = 32;
    private readonly int margin = 8;
    private readonly HairSpec[] styles =
    [
        new() { Back = 0 },
        new() { Rise = 0, Fringe = 2, Back = 8, Thin = true },
        new() { Rise = 0, Fringe = 3, Back = 9 },
        new() { Rise = 1, Fringe = 4, Kind = HairKind.SideSwept, Back = 9, Volume = 1 },
        new() { Rise = 2, Fringe = 4, Kind = HairKind.Ragged, Sides = 5, Back = 10, Volume = 2, Flip = 1 },
        new() { Rise = 0, Fringe = 2, Kind = HairKind.Spiky, Back = 8 },
        new() { Rise = 2, Fringe = 2, Kind = HairKind.Slick, Back = 10 },
        new() { Rise = 1, Fringe = 4, Sides = 5, Back = 9, Volume = 1 },
        new() { Rise = 1, Fringe = 5, Kind = HairKind.Ragged, Sides = 8, Back = 11, Volume = 1, Flip = 2 },
        new() { Rise = 1, Fringe = 4, Sides = 12, Back = 12, Volume = 1, Flip = 1 },
        new() { Rise = 1, Fringe = 3, Kind = HairKind.Ragged, Sides = 4, Back = 8 },
        new() { Rise = 1, Fringe = 3, Sides = 14, Back = 16, Volume = 1, Parted = true },
        new() { Rise = 1, Fringe = 3, Kind = HairKind.Wavy, Sides = 15, Back = 17, Volume = 1, Parted = true, Flip = 1 },
        new() { Rise = 1, Fringe = 3, Kind = HairKind.SideSwept, Back = 9, Tail = HairTail.Pony },
        new() { Rise = 1, Fringe = 3, Sides = 5, Back = 9, Tail = HairTail.Twin, Parted = true },
        new() { Rise = 0, Fringe = 2, Kind = HairKind.Slick, Back = 9, Tail = HairTail.Bun },
        new() { Rise = 1, Fringe = 3, Kind = HairKind.SideSwept, Sides = 6, Back = 9, Tail = HairTail.Braid },
        new() { Rise = 2, Fringe = 3, Kind = HairKind.Curly, Sides = 7, Back = 10, Volume = 1 },
    ];

    /// <summary>Paints the part of the hair that hangs behind the body, such as a tail or the length of long hair seen from the side.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer on the finished head, or null when there is none.</returns>
    public Layer? Behind(Scene s)
    {
        if (s.Appearance.Hair == 0)
        {
            return null;
        }

        HairSpec spec = Spec(s);
        Layer d = new(canvas, 32);
        int hair = d.Register(s.Palette.Hair);

        Layer l = s.Compact(d, margin);
        Hanging(l, hair, s, spec);
        Fit(l);

        if (l.Count() == 0)
        {
            return null;
        }

        Texture(l, hair, -1, spec, s.HeadY, s.View, true);

        return l;
    }

    /// <summary>Paints the hair over the head: the crown and fringe, the sides, and what hangs in front or over the back.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer on the finished head, or null when there is none.</returns>
    public Layer? Over(Scene s)
    {
        if (s.Appearance.Hair == 0)
        {
            return null;
        }

        HairSpec spec = Spec(s);
        Layer d = new(canvas, 32);
        int hair = d.Register(s.Palette.Hair);
        int accent = d.Register(Ramp.From(Wardrobe.ClothColors[s.Appearance.TopColor]));
        int shine = d.Register(Ramp.Flat(s.Palette.HairHighlight));
        int x0 = s.HeadX + margin;
        int y0 = s.HeadY;
        IEnumerable<HairSpan> spans = s.View switch
        {
            Facing.Front => FrontSpans(spec),
            Facing.Side => SideSpans(spec),
            _ => BackSpans(spec),
        };
        int limit = s.View == Facing.Side && spec.Back >= 12 ? 9 : 99;
        float sway = s.Pose.Sway;

        foreach (HairSpan span in spans)
        {
            for (int y = Math.Max(span.Top, 1 - y0); y <= Math.Min(span.Bottom, limit); y++)
            {
                int shift = s.View == Facing.Back ? Shift(sway, y, spec.Back) : 0;
                d.Set(x0 + span.Column + shift, y0 + y, hair);
            }
        }

        Layer l = s.Compact(d, margin);
        Tails(l, hair, accent, s, spec);

        Fit(l);

        Texture(l, hair, shine, spec, y0, s.View, false);

        return l;
    }

    private static int Shift(float sway, int row, int back)
        => row <= 6 ? 0 : (int)MathF.Round(sway * (row - 6) / Math.Max(1f, back - 6));

    private HairSpec Spec(Scene s)
        => styles[Math.Clamp(s.Appearance.Hair, 0, styles.Length - 1)];

    private int Fringe(HairSpec spec, int c)
        => Math.Min(3, RawFringe(spec, c));

    private int RawFringe(HairSpec spec, int c)
    {
        int f = spec.Fringe;

        if (spec.Parted)
        {
            return 2 + Math.Min(2, (int)MathF.Round(MathF.Abs(c - 5.5f) / 2.2f));
        }

        return spec.Kind switch
        {
            HairKind.SideSwept => Math.Max(1, f + 1 - (Math.Clamp(c, 0, 11) / 3)),
            HairKind.Ragged => f + new[] { 0, 2, -1, 1, 2, -1, 0, 1, 2, 0, -1, 1 }[Math.Clamp(c, 0, 11)] - 1,
            HairKind.Spiky => f + (c % 3 == 1 ? 1 : 0),
            HairKind.Slick => Math.Max(1, f - 1),
            HairKind.Wavy => f + (c % 4 < 2 ? 1 : 0),
            HairKind.Curly => f + (c % 2 == 0 ? 1 : 0),
            _ => f,
        };
    }

    private int CapTop(HairSpec spec, int c, int volume, float centre = 6f, bool quiff = true)
    {
        float ry = 5f + spec.Rise;
        float rx = 6.5f + volume;
        float u = (c + 0.5f - centre) / rx;

        if (MathF.Abs(u) > 1f)
        {
            return int.MaxValue;
        }

        int top = (int)MathF.Ceiling(5f - (ry * MathF.Sqrt(1f - (u * u))) - 0.5f);

        if (quiff && spec.Kind == HairKind.SideSwept && c is >= 2 and <= 6)
        {
            top--;
        }
        else if (quiff && spec.Kind == HairKind.Slick && c is >= 3 and <= 8)
        {
            top--;
        }

        if (spec.Kind == HairKind.Spiky && c % 3 == 1)
        {
            top--;
        }
        else if (spec.Kind == HairKind.Ragged && c % 4 == 2)
        {
            top--;
        }
        else if (spec.Kind == HairKind.Curly && c % 2 == 0)
        {
            top--;
        }

        return Math.Min(top, 9);
    }

    private IEnumerable<HairSpan> FrontSpans(HairSpec spec)
    {
        int vol = spec.Volume + 1;
        int sideEnd = spec.Sides > 0 ? spec.Sides : Math.Min(5, spec.Fringe + 2);

        for (int c = -1 - vol; c <= 12 + vol; c++)
        {
            int top = CapTop(spec, c, vol);

            if (top == int.MaxValue)
            {
                continue;
            }

            int bottom = c is >= 0 and <= 11 ? Fringe(spec, c) - 1 : -100;
            int outer = c < 0 ? -c : c > 11 ? c - 11 : 0;
            bool edge = c <= 0 || c >= 11;
            bool strip = edge && spec.Sides > 0;

            if (strip)
            {
                int end = sideEnd - 1;

                if (spec.Sides >= 12)
                {
                    end -= outer == 2 ? 1 : 0;
                    end -= spec.Kind is HairKind.Wavy or HairKind.Curly && c % 2 == 0 ? 1 : 0;
                }

                bottom = Math.Max(bottom, c is 0 or 11 ? Math.Min(end, 3) : end);
            }
            else if (outer > 0)
            {
                bottom = spec.Sides > 0 ? Math.Min(sideEnd - 1, 7 + (outer == 2 ? 0 : 1)) : 6;
            }

            if (bottom >= top)
            {
                yield return new HairSpan(c, top, bottom);
            }
        }
    }

    private IEnumerable<HairSpan> SideSpans(HairSpec spec)
    {
        int vol = Math.Max(0, spec.Volume - 1);
        int hang = Math.Max(spec.Back, spec.Sides);
        bool longHair = hang >= 12;

        for (int c = -vol - 1; c <= 9; c++)
        {
            int top = CapTop(spec, c + 1, vol, 5f);

            if (top == int.MaxValue)
            {
                continue;
            }

            int bottom;

            if (c <= 4)
            {
                bottom = longHair ? hang - 1 - (c < 0 ? 1 : 0) : spec.Back - 1 - (c < 0 ? 1 : 0);
                bottom -= spec.Kind is HairKind.Wavy or HairKind.Curly && c % 2 == 0 ? 1 : 0;
            }
            else if (c <= 6)
            {
                bottom = longHair ? 9 : Math.Max(spec.Sides, Math.Min(5, spec.Fringe + 2)) - 1;
            }
            else
            {
                bottom = Fringe(spec, c + 2) - 1;
            }

            if (bottom >= top)
            {
                yield return new HairSpan(c, top, bottom);
            }
        }
    }

    private IEnumerable<HairSpan> BackSpans(HairSpec spec)
    {
        int vol = spec.Volume + 1;
        int extra = spec.Back >= 12 ? 1 : 0;

        for (int c = -vol - extra; c <= 11 + vol + extra; c++)
        {
            int top = CapTop(spec, c, vol + extra, 6f, false);

            if (top == int.MaxValue)
            {
                continue;
            }

            int outer = c < 0 ? -c : c > 11 ? c - 11 : 0;
            int bottom = spec.Back - 1;

            if (spec.Back < 12)
            {
                bottom -= c is <= 0 or >= 11 ? 1 : 0;
            }
            else
            {
                bottom = outer >= 1 ? Math.Min(bottom, 13) : bottom - (c is <= 1 or >= 10 ? 2 : 0);
                bottom -= spec.Kind is HairKind.Wavy or HairKind.Curly && c % 3 == 0 ? 1 : 0;
                bottom -= ((c * 5) + 11) % 4 == 0 ? 1 : 0;
            }

            if (spec.Kind == HairKind.Spiky)
            {
                bottom -= c % 3 == 1 ? 0 : 1;
            }

            if (bottom >= top)
            {
                yield return new HairSpan(c, top, bottom);
            }
        }
    }

    private void Tails(Layer l, int hair, int accent, Scene s, HairSpec spec)
    {
        int fx = s.HeadX + 2;
        int fy = s.HeadY;
        float sway = s.Pose.Sway;

        Flare(l, hair, s, spec);
        Crown(l, hair, s, spec);

        switch (spec.Tail)
        {
            case HairTail.Pony when s.View == Facing.Back:
                for (int y = fy + 1; y <= fy + 12; y++)
                {
                    float t = (y - fy - 1) / 11f;
                    int left = fx + 2 + (int)MathF.Round(sway * 0.9f * t);
                    l.Row(y, left, left + (y == fy + 12 ? 2 : y > fy + 8 ? 3 : 4) - 1, hair);
                }

                l.Row(fy + 2, fx + 2, fx + 5, accent, Tone.Mid);
                break;
            case HairTail.Pony when s.View == Facing.Front:
                for (int y = fy + 7; y <= fy + 12; y++)
                {
                    int from = fx + 8 + (y >= fy + 11 ? 1 : 0);
                    l.Row(y, from, from + (y == fy + 12 ? 0 : 1), hair);
                }

                break;
            case HairTail.Pony when s.View == Facing.Side:
                l.Set(fx, fy + 2, accent, Tone.Mid);
                l.Set(fx, fy + 3, accent, Tone.Mid);
                break;
            case HairTail.Twin when s.View != Facing.Side:
                for (int side = 0; side < 2; side++)
                {
                    int dir = side == 0 ? -1 : 1;
                    int inner = side == 0 ? fx - 1 : fx + 8;

                    for (int y = fy + 3; y <= fy + 12; y++)
                    {
                        float t = (y - fy - 3) / 9f;
                        int flick = y >= fy + 11 ? 1 : 0;
                        int shift = (int)MathF.Round(sway * 0.5f * t * -dir) + (dir * flick);
                        int width = y == fy + 12 ? 2 : 3;
                        int from = dir < 0 ? inner - width + 1 : inner;
                        l.Row(y, from + shift, from + width - 1 + shift, hair);
                    }

                    l.Row(fy + 3, dir < 0 ? inner - 2 : inner, dir < 0 ? inner : inner + 2, accent, Tone.Mid);
                }

                break;
            case HairTail.Twin:
                for (int y = fy + 3; y <= fy + 11; y++)
                {
                    int shift = (int)MathF.Round(sway * 0.6f * (y - fy - 3) / 8f);
                    l.Row(y, fx + shift, fx + (y == fy + 11 ? 1 : 2) + shift, hair);
                }

                l.Row(fy + 3, fx, fx + 2, accent, Tone.Mid);
                break;
            case HairTail.Bun:
                Knot(l, hair, accent, fx, fy, s.View == Facing.Side);
                break;
            case HairTail.Braid when s.View == Facing.Back:
                for (int y = fy + 5; y <= fy + 16; y++)
                {
                    int shift = Shift(sway, y - fy + 4, 20);
                    l.Row(y, fx + 3 + shift, fx + 4 + shift, hair);
                }

                l.Row(fy + 17, fx + 3 + Shift(sway, 21, 20), fx + 4 + Shift(sway, 21, 20), accent, Tone.Mid);
                break;
            case HairTail.Braid when s.View == Facing.Front:
                for (int y = fy + 8; y <= fy + 15; y++)
                {
                    l.Row(y, fx, fx + 1, hair);
                }

                l.Row(fy + 16, fx, fx + 1, accent, Tone.Mid);
                break;
        }
    }

    private void Hanging(Layer l, int hair, Scene s, HairSpec spec)
    {
        int fx = s.HeadX + 2;
        int fy = s.HeadY;
        float sway = s.Pose.Sway;

        if (s.View == Facing.Side && spec.Back >= 12)
        {
            int last = fy + spec.Back - 3;
            int wide = spec.Kind == HairKind.Wavy ? 3 : 2;

            for (int y = fy + 5; y <= last; y++)
            {
                int shift = Shift(sway, y - fy + 3, spec.Back);
                int flick = y >= last - 1 ? 1 : 0;
                int rag = spec.Kind == HairKind.Wavy && y >= last - 2 && y % 2 == 0 ? 1 : 0;
                l.Row(y, fx - wide - flick + shift, fx + 1 - rag, hair);
            }
        }

        switch (spec.Tail)
        {
            case HairTail.Pony when s.View == Facing.Side:
                l.Stroke(fx + 0.5f, fy + 2.5f, fx - 1.5f, fy + 6f, 3, (d, e) => hair);
                l.Stroke(fx - 1.5f, fy + 6f, fx - 1.5f + sway, fy + 12.5f, 3, (d, e) => e < 0.8f ? 0 : hair);
                break;
            case HairTail.Twin when s.View == Facing.Side:
                l.Stroke(fx - 0.5f, fy + 3.5f, fx - 2f + sway, fy + 12f, 3, (d, e) => e < 0.8f ? 0 : hair);
                break;
            case HairTail.Braid when s.View == Facing.Side:
                l.Stroke(fx - 0.5f, fy + 5f, fx - 2f + sway, fy + 15f, 2, (d, e) => hair);
                break;
        }
    }

    private void Knot(Layer l, int hair, int accent, int fx, int fy, bool side)
    {
        int height = Math.Min(fy - 1, 4);
        int left = side ? fx : fx + 1;
        int right = side ? fx + 4 : fx + 6;

        for (int i = 0; i < height; i++)
        {
            int trim = i == height - 1 ? 1 : 0;
            l.Row(fy - 1 - i, left + trim, right - trim, hair);
        }

        l.Row(fy - 1, (left + right) / 2 - 1, (left + right + 1) / 2 + 1 - (side ? 1 : 0), accent, Tone.Mid);
    }

    private void Crown(Layer l, int hair, Scene s, HairSpec spec)
    {
        int fx = s.HeadX + 2;
        int fy = s.HeadY;
        bool side = s.View == Facing.Side;
        int[] extra = (spec.Kind, side) switch
        {
            (HairKind.Spiky, false) => [1, 3, 1, 1, 3, 1, 1, 3, 1, 0],
            (HairKind.Spiky, true) => [1, 3, 1, 1, 3, 1, 1, 2, 0],
            (HairKind.Ragged, false) when spec.Volume == 2 => [1, 0, 2, 1, 0, 2, 1, 2, 0, 1],
            (HairKind.Ragged, true) when spec.Volume == 2 => [1, 2, 0, 1, 2, 0, 1, 0, 0],
            (HairKind.Slick, false) => [0, 0, 0, 0, 1, 1, 0, 0, 0, 0],
            (HairKind.Slick, true) => [0, 0, 0, 1, 1, 0, 0, 0, 0],
            _ => [],
        };
        int from = -1;

        for (int i = 0; i < extra.Length; i++)
        {
            int x = fx + from + i;
            int top = -1;

            for (int y = 0; y < 32 && top < 0; y++)
            {
                top = l.At(x, y) == hair ? y : -1;
            }

            if (top < 0)
            {
                continue;
            }

            for (int y = Math.Max(1, top - extra[i]); y < top; y++)
            {
                l.Set(x, y, hair);
            }
        }
    }

    private void Flare(Layer l, int hair, Scene s, HairSpec spec)
    {
        if (spec.Flip == 0 || s.View == Facing.Side)
        {
            return;
        }

        int fx = s.HeadX + 2;
        int fy = s.HeadY;

        for (int dir = -1; dir <= 1; dir += 2)
        {
            int lo = dir < 0 ? 0 : fx + 5;
            int hi = dir < 0 ? fx + 2 : 15;
            int bottom = -1;

            for (int y = fy + 4; y < 32; y++)
            {
                for (int x = lo; x <= hi; x++)
                {
                    if (l.At(x, y) == hair)
                    {
                        bottom = y;
                    }
                }
            }

            if (bottom < 0)
            {
                continue;
            }

            for (int r = 0; r < 2; r++)
            {
                int y = bottom - r;
                int amount = r == 0 ? spec.Flip : (spec.Flip + 1) / 2;
                List<int> xs = [.. Enumerable.Range(lo, hi - lo + 1).Where(x => l.At(x, y) == hair)];

                foreach (int x in dir < 0 ? xs : xs.AsEnumerable().Reverse())
                {
                    l.Erase(x, y);
                }

                foreach (int x in xs)
                {
                    l.Set(Math.Clamp(x + (dir * amount), 1, 14), y, hair);
                }
            }
        }
    }

    private void Fit(Layer l)
    {
        for (int y = 0; y < l.Height; y++)
        {
            l.Erase(0, y);
            l.Erase(l.Width - 1, y);
        }

        for (int x = 0; x < l.Width; x++)
        {
            l.Erase(x, 0);
        }
    }

    private int Run(Layer l, int hair, int x, int y, int dx, int dy)
    {
        int n = 0;

        while (n < 8 && l.At(x + ((n + 1) * dx), y + ((n + 1) * dy)) == hair)
        {
            n++;
        }

        return n;
    }

    private void Texture(Layer l, int hair, int shine, HairSpec spec, int y0, Facing view, bool behind)
    {
        List<(int X, int Y)> shines = [];

        for (int y = Math.Max(0, y0 - 5); y < 32; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (l.At(x, y) != hair)
                {
                    continue;
                }

                if (spec.Thin)
                {
                    l.Set(x, y, hair, (x + y) % 2 == 0 ? Tone.Mid : Tone.Dark);
                    continue;
                }

                int row = y - y0;
                int up = Run(l, hair, x, y, 0, -1);
                int down = Run(l, hair, x, y, 0, 1);
                int left = Run(l, hair, x, y, -1, 0);
                int right = Run(l, hair, x, y, 1, 0);
                float rel = (left + 0.5f) / (left + right + 1f);
                bool crown = row < 3;
                Tone tone = Tone.Mid;

                if (down == 0 && !(crown && right > 0 && l.At(x + 1, y + 1) == hair))
                {
                    tone = Tone.Dark;
                }
                else if (right == 0 && left >= 1 && row >= 1)
                {
                    tone = Tone.Dark;
                }
                else if (left == 0 && up >= 1 && down >= 2 && row >= 2 && view != Facing.Side && (y + row) % 3 == 0)
                {
                    shines.Add((x, y));
                }
                else if (up == 0)
                {
                    tone = rel < 0.7f ? Tone.Light : Tone.Mid;

                    if (crown && left >= 1 && rel is >= 0.15f and < 0.6f && (x + y) % 2 == 0)
                    {
                        shines.Add((x, y));
                    }
                }
                else if (up <= 2 && rel < 0.65f && (x + (2 * y)) % 5 == 0)
                {
                    tone = Tone.Light;

                    if (up == 1)
                    {
                        shines.Add((x, y));
                    }
                }
                else if (!crown && down >= 2 && up >= 1)
                {
                    int strand = ((x * 2) + (row / 5)) % 5;

                    if (strand == 0)
                    {
                        tone = Tone.Dark;
                    }
                    else if (strand == 1 && rel < 0.7f && view != Facing.Side)
                    {
                        tone = Tone.Light;

                        if (y % 2 == 0)
                        {
                            shines.Add((x, y));
                        }
                    }
                    else if (row >= 9 && down == 1)
                    {
                        tone = Tone.Dark;
                    }
                }

                if (behind)
                {
                    tone = tone == Tone.Light ? Tone.Mid : Tone.Dark;
                }

                l.Set(x, y, hair, tone);
            }
        }

        if (shine > 0)
        {
            foreach ((int x, int y) in shines)
            {
                l.Set(x, y, shine, Tone.Mid);
            }
        }
    }
}
