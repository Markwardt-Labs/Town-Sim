namespace Markwardt.TownSim;

/// <summary>Paints the garments worn over the top: vests, aprons, cardigans, capes, cloaks, ponchos, tabards, shawls, sashes, braces and long coats. They lie over the torso and under the arms.</summary>
internal sealed class OverPainter
{
    /// <summary>Gets how many rows a garment hangs below the pelvis.</summary>
    /// <param name="over">The garment.</param>
    /// <returns>The number of rows, 0 for one that ends at the waist.</returns>
    public int Hang(Overwear over)
        => over switch
        {
            Overwear.Apron or Overwear.Tabard => 2,
            Overwear.Cardigan => 1,
            Overwear.Coat => 3,
            Overwear.Cloak => 3,
            Overwear.Mail => 1,
            _ => 0,
        };

    /// <summary>Tells whether the garment has sleeves of its own, which the arms are then drawn in.</summary>
    /// <param name="over">The garment.</param>
    /// <returns>True for a cardigan and a coat.</returns>
    public bool Sleeved(Overwear over)
        => over is Overwear.Cardigan or Overwear.Coat;

    /// <summary>Paints the garment.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when nothing is worn over the top.</returns>
    public Layer? Paint(Scene s)
    {
        Overwear over = s.Clothes.Over;

        if (over == Overwear.None)
        {
            return null;
        }

        Palette p = s.Palette;
        Layer l = new(16, 32, CharacterStrip.Margin);
        Ink ink = new(l.Register(p.Over), l.Register(p.Trim), l.Register(p.Gold));
        int y0 = s.TorsoTop;
        int rows = s.TorsoRows;
        int hang = Hang(over);
        hang = s.Pose.Mode == BodyMode.Sitting ? hang : Math.Min(hang, s.Rig.HipY + hang - s.HipRow);
        hang = Math.Max(0, Math.Min(hang, s.Rig.FootY - 5 - (y0 + rows - 1)));
        bool side = s.View == Facing.Side;

        (int X, int Right) Span(int row)
        {
            (int x, int w) = s.TorsoSpan(Math.Min(row, rows - 1));

            return (s.BackX(Math.Min(row, rows - 1)), x + w - 1);
        }

        void Fill(int row, int from, int to, Tone tone = Tone.Auto, int material = -1)
            => l.Row(y0 + row, from, to, material < 0 ? ink.Cloth : material, tone);

        switch (over)
        {
            case Overwear.Vest:
                Vest(l, s, ink, y0, rows, Span);
                break;
            case Overwear.Apron:
                Apron(l, s, ink, y0, rows, hang, Span);
                break;
            case Overwear.Cardigan:
            case Overwear.Coat:
                Opened(l, s, ink, y0, rows, hang, Span, over == Overwear.Coat);
                break;
            case Overwear.Cape:
            case Overwear.Cloak:
                Cape(l, s, ink, y0, rows, Math.Min(rows, over == Overwear.Cloak ? rows + hang - 3 : 5), Span);
                break;
            case Overwear.Poncho:
                for (int row = 1; row <= Math.Min(6, rows); row++)
                {
                    (int x, int r) = Span(row);
                    int flare = row == 1 ? 1 : row <= 3 ? 2 : row == 4 ? 1 : 0;
                    int pull = row == 6 ? 1 : 0;
                    Fill(row, side ? x : 5 - flare + pull, side ? r : 10 + flare - pull, row == 6 ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto);
                }

                if (!side)
                {
                    for (int at = 4; at < 12; at++)
                    {
                        if (l.Has(at, y0 + 3))
                        {
                            l.Set(at, y0 + 3, ink.Trim, Tone.Mid);
                        }
                    }
                }

                if (s.View == Facing.Front)
                {
                    l.Row(y0 + 1, 7, 8, ink.Gold, Tone.Light);
                }

                break;
            case Overwear.Tabard:
                Tabard(l, s, ink, y0, rows, hang, Span);
                break;
            case Overwear.Shawl:
                Shawl(l, s, ink, y0, Span);
                break;
            case Overwear.Sash:
                Sash(l, s, ink, y0, rows, Span);
                break;
            case Overwear.Braces:
                Braces(l, s, ink, y0, rows, Span);
                break;
            case Overwear.Plate:
                Cuirass(l, s, ink, y0, rows, Span, false);
                Shoulders(l, s, ink, y0, Span);
                break;
            case Overwear.Brigandine:
                Cuirass(l, s, ink, y0, rows, Span, true);
                break;
            case Overwear.Mail:
                Mail(l, s, ink, y0, rows, hang, Span);
                break;
            case Overwear.Pauldrons:
                Shoulders(l, s, ink, y0, Span);
                break;
        }

        return l;
    }

    private void Vest(Layer l, Scene s, Ink ink, int y0, int rows, Func<int, (int X, int Right)> span)
    {
        for (int row = 1; row <= rows - 2; row++)
        {
            (int x, int right) = span(row);
            Tone tone = row == rows - 2 ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto;

            switch (s.View)
            {
                case Facing.Front:
                    int gap = row == 1 ? 2 : 1;
                    l.Row(y0 + row, x, 7 - gap, ink.Cloth, tone);
                    l.Row(y0 + row, 8 + gap, right, ink.Cloth, tone);
                    break;
                case Facing.Back:
                    l.Row(y0 + row, x, right, ink.Cloth, tone);
                    break;
                default:
                    l.Row(y0 + row, x, right - (row >= 2 ? 1 : 0), ink.Cloth, tone);
                    break;
            }
        }

        if (s.View == Facing.Front)
        {
            l.Set(6, y0 + 2, ink.Cloth, Tone.Dark);
            l.Set(9, y0 + 2, ink.Cloth, Tone.Dark);
            l.Set(6, y0 + 4, ink.Gold, Tone.Light);
            l.Set(6, y0 + rows - 3, ink.Gold, Tone.Light);
        }
    }

    private void Apron(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span)
    {
        int waist = 4;

        if (s.View == Facing.Side)
        {
            for (int row = 2; row < rows + hang; row++)
            {
                (int x, int right) = span(row);
                l.Row(y0 + row, right - 1, right, ink.Cloth, row == waist ? Tone.Dark : Tone.Auto);
            }

            l.Set(span(1).X + 1, y0 + 1, ink.Cloth, Tone.Dark);
            return;
        }

        bool back = s.View == Facing.Back;

        if (back)
        {
            l.Set(6, y0 + 1, ink.Cloth, Tone.Light);
            l.Set(9, y0 + 1, ink.Cloth, Tone.Light);
            l.Set(7, y0 + 2, ink.Cloth, Tone.Mid);
            l.Set(8, y0 + 2, ink.Cloth, Tone.Mid);
            l.Row(y0 + waist, 5, 10, ink.Cloth, Tone.Mid);
            l.Row(y0 + waist + 1, 7, 8, ink.Cloth, Tone.Dark);
            l.Row(y0 + waist + 2, 7, 8, ink.Cloth, Tone.Dark);
            return;
        }

        l.Set(6, y0 + 1, ink.Cloth, Tone.Light);
        l.Set(9, y0 + 1, ink.Cloth, Tone.Light);

        for (int row = 2; row < rows + hang; row++)
        {
            (int x, int right) = span(row);
            int from = row < waist ? 6 : Math.Min(x, 5);
            int to = row < waist ? 9 : Math.Max(right, 10);
            l.Row(y0 + row, from, to, ink.Cloth, row == waist ? Tone.Dark : row == rows + hang - 1 ? Tone.Dark : Tone.Auto);
        }

        l.Rect(6, y0 + waist + 2, 2, 2, ink.Cloth, Tone.Light);
        l.Row(y0 + waist + 3, 6, 7, ink.Cloth, Tone.Dark);
    }

    private void Opened(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span, bool coat)
    {
        for (int row = 1; row < rows + hang; row++)
        {
            (int x, int right) = span(row);
            Tone tone = row == rows + hang - 1 ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto;

            switch (s.View)
            {
                case Facing.Front:
                    int gap = row == 1 ? 2 : 1;
                    int fromLeft = row >= rows ? Math.Min(x, 5) : x;
                    int toRight = row >= rows ? Math.Max(right, 10) : right;
                    l.Row(y0 + row, fromLeft, 7 - gap, ink.Cloth, tone);
                    l.Row(y0 + row, 8 + gap, toRight, ink.Cloth, tone);

                    if (row >= 2)
                    {
                        l.Set(7 - gap, y0 + row, ink.Trim, Tone.Light);
                        l.Set(8 + gap, y0 + row, ink.Trim, Tone.Light);
                    }

                    break;
                case Facing.Back:
                    l.Row(y0 + row, row >= rows ? Math.Min(x, 5) : x, row >= rows ? Math.Max(right, 10) : right, ink.Cloth, tone);
                    break;
                default:
                    l.Row(y0 + row, x, right, ink.Cloth, tone);
                    break;
            }
        }

        if (s.View == Facing.Front && coat)
        {
            l.Set(5, y0 + rows - 3, ink.Cloth, Tone.Dark);
            l.Set(10, y0 + rows - 3, ink.Cloth, Tone.Dark);
            l.Set(5, y0 + rows - 4, ink.Cloth, Tone.Dark);
            l.Set(10, y0 + rows - 4, ink.Cloth, Tone.Dark);
        }
    }

    private void Cape(Layer l, Scene s, Ink ink, int y0, int rows, int last, Func<int, (int X, int Right)> span)
    {
        bool long_ = last > 5;

        for (int row = 1; row <= last; row++)
        {
            (int x, int right) = span(row);
            int grow = row <= 2 ? 2 : row == 3 ? 1 : 0;
            Tone tone = row == last ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto;

            switch (s.View)
            {
                case Facing.Front:
                    int flare = long_ ? Math.Max(1, (row + 1) / 3) : grow;
                    l.Row(y0 + row, x - flare, right + flare, ink.Cloth, tone);
                    break;
                case Facing.Back:
                    flare = long_ ? Math.Max(1, (row + 1) / 3) : grow;
                    l.Row(y0 + row, x - flare, right + flare, ink.Cloth, tone);
                    break;
                default:
                    l.Row(y0 + row, x - (row <= 2 ? 2 : row == 3 ? 1 : 0), x + 1, ink.Cloth, tone);
                    break;
            }
        }

        if (s.View == Facing.Front)
        {
            l.Row(y0 + 1, 7, 8, ink.Gold, Tone.Light);

            if (long_)
            {
                l.Column(7, y0 + 2, y0 + last - 1, ink.Cloth, Tone.Dark);
            }
        }
        else if (s.View == Facing.Back && long_)
        {
            l.Column(7, y0 + 2, y0 + last - 1, ink.Cloth, Tone.Dark);
        }
    }

    private void Tabard(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span)
    {
        for (int row = 1; row < rows + hang; row++)
        {
            (int x, int right) = span(row);
            Tone tone = row == rows + hang - 1 ? Tone.Dark : Tone.Auto;

            switch (s.View)
            {
                case Facing.Side:
                    l.Row(y0 + row, right - 1, right, ink.Cloth, tone);
                    l.Row(y0 + row, x, x + 1, ink.Cloth, tone);
                    break;
                default:
                    l.Row(y0 + row, row == 1 ? x + 1 : 5, row == 1 ? right - 1 : 10, ink.Cloth, row == 1 ? Tone.Light : tone);
                    break;
            }
        }

        if (s.View == Facing.Front)
        {
            l.Row(y0 + rows + hang - 1, 5, 10, ink.Trim, Tone.Mid);
            l.Column(5, y0 + 2, y0 + rows + hang - 2, ink.Trim, Tone.Light);
            l.Column(10, y0 + 2, y0 + rows + hang - 2, ink.Trim, Tone.Light);
            l.Rect(7, y0 + 3, 2, 2, ink.Trim, Tone.Light);
        }
        else if (s.View == Facing.Back)
        {
            l.Row(y0 + rows + hang - 1, 5, 10, ink.Trim, Tone.Mid);
        }
    }

    private void Shawl(Layer l, Scene s, Ink ink, int y0, Func<int, (int X, int Right)> span)
    {
        if (s.View == Facing.Side)
        {
            for (int row = 1; row <= 4; row++)
            {
                (int x, int right) = span(row);
                l.Row(y0 + row, x - 1, x + 2 - (row / 3), ink.Cloth, row == 4 ? Tone.Dark : Tone.Auto);
            }

            return;
        }

        bool back = s.View == Facing.Back;
        int[][] shape = back ? [[4, 11], [4, 11], [5, 10], [5, 10], [6, 9], [7, 8]] : [[4, 6, 9, 11], [4, 11], [5, 10], [6, 9], [7, 8]];

        for (int row = 0; row < shape.Length; row++)
        {
            Tone tone = row == shape.Length - 1 ? Tone.Dark : row == 0 ? Tone.Light : Tone.Auto;
            l.Row(y0 + 1 + row, shape[row][0], shape[row][1], ink.Cloth, tone);

            if (shape[row].Length > 2)
            {
                l.Row(y0 + 1 + row, shape[row][2], shape[row][3], ink.Cloth, tone);
                l.Row(y0 + 1 + row, shape[row][1] + 1, shape[row][2] - 1, 0);
            }
        }

        l.Row(y0 + 1 + shape.Length, 7, 8, ink.Trim, Tone.Mid);

        if (!back)
        {
            l.Set(8, y0 + 1 + shape.Length, ink.Trim, Tone.Dark);
        }
    }

    private void Sash(Layer l, Scene s, Ink ink, int y0, int rows, Func<int, (int X, int Right)> span)
    {
        int steps = rows - 3;

        for (int row = 1; row <= rows - 2; row++)
        {
            (int x, int right) = span(row);
            int at = s.View == Facing.Side ? x + ((row - 1) * (right - x - 1) / Math.Max(1, steps - 1)) : (s.View == Facing.Front ? 5 + ((row - 1) * 4 / Math.Max(1, steps - 1)) : 10 - ((row - 1) * 4 / Math.Max(1, steps - 1)) - 1);
            l.Row(y0 + row, at, at + 1, ink.Cloth, Tone.Mid);
            l.Set(at, y0 + row, ink.Cloth, Tone.Light);
        }

        int mid = (rows - 2 + 1) / 2;
        (int mx, int mr) = span(mid);
        int center = s.View == Facing.Side ? mx + ((mid - 1) * (mr - mx - 1) / Math.Max(1, steps - 1)) : (s.View == Facing.Front ? 5 + ((mid - 1) * 4 / Math.Max(1, steps - 1)) : 10 - ((mid - 1) * 4 / Math.Max(1, steps - 1)) - 1);

        if (s.View != Facing.Back)
        {
            l.Set(center, y0 + mid, ink.Gold, Tone.Light);
        }
    }

    private void Braces(Layer l, Scene s, Ink ink, int y0, int rows, Func<int, (int X, int Right)> span)
    {
        switch (s.View)
        {
            case Facing.Front:
                l.Column(6, y0 + 1, y0 + rows - 1, ink.Cloth, Tone.Mid);
                l.Column(9, y0 + 1, y0 + rows - 1, ink.Cloth, Tone.Mid);
                l.Set(6, y0 + rows - 1, ink.Gold, Tone.Light);
                l.Set(9, y0 + rows - 1, ink.Gold, Tone.Light);
                break;
            case Facing.Back:
                l.Set(6, y0 + 1, ink.Cloth, Tone.Mid);
                l.Set(9, y0 + 1, ink.Cloth, Tone.Mid);
                l.Set(7, y0 + 2, ink.Cloth, Tone.Mid);
                l.Set(8, y0 + 2, ink.Cloth, Tone.Mid);
                l.Column(7, y0 + 3, y0 + rows - 1, ink.Cloth, Tone.Mid);
                l.Column(8, y0 + 3, y0 + rows - 1, ink.Cloth, Tone.Mid);
                break;
            default:
                (int x, int right) = span(1);
                int at = x + ((right - x) / 2);
                l.Column(at, y0 + 1, y0 + rows - 1, ink.Cloth, Tone.Mid);
                l.Set(at, y0 + rows - 1, ink.Gold, Tone.Light);
                break;
        }
    }

    // A breastplate, or a jerkin of leather studded with gold, to a hand's width over the belt.
    private void Cuirass(Layer l, Scene s, Ink ink, int y0, int rows, Func<int, (int X, int Right)> span, bool studded)
    {
        for (int row = 1; row <= rows - 2; row++)
        {
            (int x, int right) = span(row);
            Tone tone = row == rows - 2 ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto;
            l.Row(y0 + row, x, right, ink.Cloth, tone);

            if (studded && row >= 2 && row % 2 == 0)
            {
                for (int col = x + 1; col < right; col += 2)
                {
                    l.Set(col, y0 + row, ink.Gold, Tone.Mid);
                }
            }
        }

        if (s.View == Facing.Front)
        {
            l.Column(7, y0 + 1, y0 + rows - 3, ink.Cloth, Tone.Light);
            l.Column(8, y0 + 1, y0 + rows - 3, ink.Cloth, Tone.Dark);
        }
        else if (s.View == Facing.Back)
        {
            l.Column(7, y0 + 1, y0 + rows - 3, ink.Cloth, Tone.Dark);
            l.Column(8, y0 + 1, y0 + rows - 3, ink.Cloth, Tone.Light);
        }

        l.Row(y0 + rows - 2, span(rows - 2).X, span(rows - 2).Right, ink.Trim, Tone.Dark);
    }

    // A shirt of mail: every pixel one of two tones, in a checker.
    private void Mail(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span)
    {
        for (int row = 1; row < rows + hang; row++)
        {
            (int x, int right) = span(row);

            for (int col = x; col <= right; col++)
            {
                l.Set(col, y0 + row, ink.Cloth, (col + row) % 2 == 0 ? Tone.Mid : Tone.Dark);
            }
        }
    }

    // Plates over the points of the shoulders, reaching a pixel past the torso on each side.
    private void Shoulders(Layer l, Scene s, Ink ink, int y0, Func<int, (int X, int Right)> span)
    {
        (int x, int right) = span(1);

        if (s.View == Facing.Side)
        {
            l.Rect(x, y0 + 1, 3, 3, ink.Cloth);
            l.Row(y0 + 3, x, x + 2, ink.Cloth, Tone.Dark);
            return;
        }

        foreach ((int from, int to) in ((int, int)[])[(x - 1, x + 1), (right - 1, right + 1)])
        {
            l.Row(y0 + 1, from, to, ink.Cloth, Tone.Light);
            l.Row(y0 + 2, from, to, ink.Cloth, Tone.Mid);
            l.Row(y0 + 3, from, to, ink.Cloth, Tone.Dark);
        }
    }

    private readonly record struct Ink(int Cloth, int Trim, int Gold);
}
