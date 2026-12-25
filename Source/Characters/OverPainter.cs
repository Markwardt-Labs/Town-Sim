namespace Markwardt.TownSim;

/// <summary>Paints the garments worn over the top: vests, aprons, cardigans, capes, cloaks, ponchos, tabards, shawls, sashes, braces, long coats, short jackets and mantles of fur, and the armour. They lie over the torso and under the arms, except that one draped from the shoulders covers the arms that hang at the sides where it falls over them.</summary>
internal sealed class OverPainter
{
    private readonly TopPainter tops = new();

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
            Overwear.Mail or Overwear.Scales => 1,
            _ => 0,
        };

    /// <summary>Tells whether the garment has sleeves of its own, which the arms are then drawn in.</summary>
    /// <param name="over">The garment.</param>
    /// <returns>True for a cardigan, a coat and a jacket.</returns>
    public bool Sleeved(Overwear over)
        => over is Overwear.Cardigan or Overwear.Coat or Overwear.Jacket;

    /// <summary>Tells whether the garment hangs from the shoulders over the arms, so that from behind it covers them.</summary>
    /// <param name="over">The garment.</param>
    /// <returns>True for a cape, cloak, poncho, shawl and mantle of fur.</returns>
    public bool Draped(Overwear over)
        => over is Overwear.Cape or Overwear.Cloak or Overwear.Poncho or Overwear.Shawl or Overwear.Mantle;

    /// <summary>Tells whether the garment goes round the shoulders, so that in profile too it lies over the arm that hangs down the middle of the body, rather than only down the back behind it.</summary>
    /// <param name="over">The garment.</param>
    /// <returns>True for a poncho, a shawl and a mantle of fur.</returns>
    public bool Wraps(Overwear over)
        => over is Overwear.Poncho or Overwear.Shawl or Overwear.Mantle;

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

        // What hangs below the hips ends at the same height from every side, so it is a row longer below a profile's higher hips. A crouch lowers the hips but not the hem, and a lean away from the viewer lifts the torso off the hips but not the hem either, so there it is as much longer.
        hang = s.Pose.Mode == BodyMode.Sitting || hang == 0 ? hang : Math.Min(hang + s.Rig.TorsoRows - rows, s.Rig.HipY + hang - s.HipRow) + Math.Max(0, s.HipRow - (y0 + rows - 1));
        hang = Math.Max(0, Math.Min(hang, s.Rig.FootY - 5 - (y0 + rows - 1)));
        bool side = s.View == Facing.Side;

        (int X, int Right) Span(int row)
        {
            (int x, int w) = s.TorsoSpan(Math.Min(row, rows - 1));

            return (s.BackX(Math.Min(row, rows - 1)), x + w - 1);
        }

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
                // A cape is as long from every side, so its length goes by the body and not by a profile's shorter torso.
                Cape(l, s, ink, y0, rows, over == Overwear.Cloak ? rows - 1 + hang : Math.Min(5, s.Rig.TorsoRows - 2), Span, over == Overwear.Cloak);
                break;
            case Overwear.Poncho:
                Poncho(l, s, ink, y0, Span);
                break;
            case Overwear.Tabard:
                Tabard(l, s, ink, y0, rows, hang, Span);
                Belted(l, s);
                break;
            case Overwear.Shawl:
                Shawl(l, s, ink, y0, Span);
                break;
            case Overwear.ShoulderSash:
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
                Belted(l, s);
                break;
            case Overwear.Pauldrons:
                Shoulders(l, s, ink, y0, Span);
                break;
            case Overwear.Scales:
                Scales(l, s, ink, y0, rows, hang, Span);
                Belted(l, s);
                break;
            case Overwear.Mantle:
                Mantle(l, s, ink, y0, Span);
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
            // The straps cross between the shoulders and the strings tie in a bow at the waist.
            (int sx, int sr) = span(1);

            for (int row = 1; row < waist; row++)
            {
                l.Set(Math.Min(sx + row, 7), y0 + row, ink.Cloth, Tone.Mid);
                l.Set(Math.Max(sr - row, 8), y0 + row, ink.Cloth, Tone.Mid);
            }

            l.Row(y0 + waist, span(waist).X, span(waist).Right, ink.Cloth, Tone.Mid);
            l.Row(y0 + waist, 7, 8, ink.Cloth, Tone.Dark);
            l.Row(y0 + waist + 1, 7, 8, ink.Cloth, Tone.Light);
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

        // The pocket lies between the waist and the hem. A child's apron has one row there, which the hem closes.
        int end = rows + hang - 1;
        int pocket = Math.Min(waist + 2, end - 1);
        l.Rect(6, y0 + pocket, 2, Math.Min(2, end - pocket), ink.Cloth, Tone.Light);

        if (pocket + 1 < end)
        {
            l.Row(y0 + pocket + 1, 6, 7, ink.Cloth, Tone.Dark);
        }
    }

    private void Opened(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span, bool coat)
    {
        for (int row = 1; row < rows + hang; row++)
        {
            (int x, int right) = span(row);
            bool hem = row == rows + hang - 1;

            switch (s.View)
            {
                case Facing.Front:
                    int gap = row == 1 ? 2 : 1;
                    int fromLeft = row >= rows ? Math.Min(x, 5) : x;
                    int toRight = row >= rows ? Math.Max(right, 10) : right;
                    Tone tone = hem ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto;
                    l.Row(y0 + row, fromLeft, 7 - gap, ink.Cloth, tone);
                    l.Row(y0 + row, 8 + gap, toRight, ink.Cloth, tone);

                    // The two edges of the opening are in the garment's own shade: a brighter line down each reads as a pair of stripes.
                    if (row >= 2)
                    {
                        l.Set(7 - gap, y0 + row, ink.Cloth, Tone.Dark);
                        l.Set(8 + gap, y0 + row, ink.Cloth, Tone.Dark);
                    }

                    break;
                case Facing.Back:
                    l.Row(y0 + row, row >= rows ? Math.Min(x, 5) : x, row >= rows ? Math.Max(right, 10) : right, ink.Cloth, hem ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto);
                    break;

                // In profile the cloth is one flat tone: lit at the back it would be a bright column behind the arm.
                default:
                    l.Row(y0 + row, x, right, ink.Cloth, hem ? Tone.Dark : Tone.Mid);
                    break;
            }
        }

        if (s.View == Facing.Front && !coat)
        {
            l.Set(6, y0 + 3, ink.Trim, Tone.Light);
            l.Set(6, y0 + rows - 4, ink.Trim, Tone.Light);
        }
        else if (s.View == Facing.Back && coat)
        {
            l.Column(7, y0 + rows - 2, y0 + rows + hang - 2, ink.Cloth, Tone.Dark);
        }
    }

    // A cape hangs from the shoulders down the back. From the front its mantle lies across the shoulders, open over the chest, and its edges show beyond the arms, and below the hands when it is a long cloak; the arms take its colour over their shoulders.
    private void Cape(Layer l, Scene s, Ink ink, int y0, int rows, int last, Func<int, (int X, int Right)> span, bool cloak)
    {
        (int x, int right) = span(1);

        switch (s.View)
        {
            case Facing.Front:
                l.Row(y0 + 1, x, right, ink.Cloth, Tone.Light);
                l.Row(y0 + 2, x, 6, ink.Cloth, Tone.Mid);
                l.Row(y0 + 2, 9, right, ink.Cloth, Tone.Mid);
                l.Row(y0 + 3, x, 5, ink.Cloth, Tone.Dark);
                l.Row(y0 + 3, 10, right, ink.Cloth, Tone.Dark);
                l.Row(y0 + 1, 7, 8, ink.Gold, Tone.Light);

                for (int row = 1; row <= last; row++)
                {
                    bool below = cloak && row >= rows - 1;
                    bool end = row == last;
                    l.Row(y0 + row, x - 2 + (end ? 1 : 0), below ? 4 : x - 2, ink.Cloth, end ? Tone.Dark : Tone.Mid);
                    l.Row(y0 + row, below ? 11 : right + 2, right + 2 - (end ? 1 : 0), ink.Cloth, end ? Tone.Dark : Tone.Mid);
                }

                break;
            case Facing.Back:
                for (int row = 1; row <= last; row++)
                {
                    int inset = row == 1 || row == last ? 1 : 0;
                    l.Row(y0 + row, x - 2 + inset, right + 2 - inset, ink.Cloth, row == last ? Tone.Dark : row == 1 ? Tone.Light : Tone.Auto);
                }

                if (cloak)
                {
                    l.Column(7, y0 + 3, y0 + last - 1, ink.Cloth, Tone.Dark);
                }

                break;

            // In profile it starts on the line of the back at the shoulder, and hangs a column behind it from there down.
            default:
                l.Row(y0 + 1, x, x + 1, ink.Cloth, Tone.Light);

                for (int row = 2; row <= last; row++)
                {
                    int back = span(row).X;
                    l.Row(y0 + row, back - 1, back + 1, ink.Cloth, row == last ? Tone.Dark : Tone.Mid);
                }

                break;
        }
    }

    // A poncho lies over the shoulders and the upper arms, which take its colour, and hangs in a point before and behind.
    private void Poncho(Layer l, Scene s, Ink ink, int y0, Func<int, (int X, int Right)> span)
    {
        (int x, int right) = span(1);

        // As long from every side: a profile's torso is a row shorter, which on a child would take a row off the poncho too.
        int rows = Math.Min(6, s.Rig.TorsoRows - 1);

        if (s.View == Facing.Side)
        {
            for (int row = 1; row <= rows; row++)
            {
                (int back, int front) = span(row);
                Tone tone = row == rows ? Tone.Dark : Tone.Mid;

                if (row <= rows - 2)
                {
                    l.Row(y0 + row, back, front, ink.Cloth, tone);
                }
                else
                {
                    int reach = row == rows ? 0 : 1;
                    l.Row(y0 + row, back, back + reach, ink.Cloth, tone);
                    l.Row(y0 + row, front - reach, front, ink.Cloth, tone);
                }
            }

            l.Row(y0 + 2, span(2).X, span(2).Right, ink.Trim, Tone.Mid);
            return;
        }

        bool behind = s.View == Facing.Back;

        for (int row = 1; row <= rows; row++)
        {
            int narrow = Math.Max(0, row - (rows - 3));
            int from = row <= rows - 3 ? (behind ? x - 1 : x) : 4 + narrow;
            int to = row <= rows - 3 ? (behind ? right + 1 : right) : 11 - narrow;
            l.Row(y0 + row, from, to, row == 2 ? ink.Trim : ink.Cloth, row == rows ? Tone.Dark : row == 2 ? Tone.Mid : row == 1 ? Tone.Light : Tone.Auto);
        }

        if (!behind)
        {
            l.Row(y0 + 1, 7, 8, ink.Gold, Tone.Light);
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
            // It lies round the shoulders within the line of the back, with a point down the back and its ends at the chest.
            for (int row = 1; row <= 4; row++)
            {
                (int x, int right) = span(row);
                Tone tone = row == 4 ? Tone.Dark : Tone.Mid;

                if (row <= 2)
                {
                    l.Row(y0 + row, x, right, ink.Cloth, tone);
                }
                else
                {
                    l.Row(y0 + row, x, x + (4 - row), ink.Cloth, tone);

                    if (row == 3)
                    {
                        l.Set(right, y0 + row, ink.Cloth, Tone.Dark);
                    }
                }
            }

            return;
        }

        bool back = s.View == Facing.Back;
        (int sx, int sr) = span(1);
        int[][] shape = back ? [[sx - 1, sr + 1], [sx - 1, sr + 1], [5, 10], [5, 10], [6, 9], [7, 8]] : [[sx, 6, 9, sr], [sx, sr], [5, 10], [6, 9], [7, 8]];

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

        // The sash crosses the chest and no farther: on a short torso its steps are longer, and the last of them would carry it off the hip.
        int At(int row)
        {
            (int x, int right) = span(row);

            return s.View switch
            {
                Facing.Side => x + Math.Min(right - x - 1, (row - 1) * (right - x - 1) / Math.Max(1, steps - 1)),
                Facing.Front => 5 + Math.Min(4, (row - 1) * 4 / Math.Max(1, steps - 1)),
                _ => 9 - Math.Min(4, (row - 1) * 4 / Math.Max(1, steps - 1)),
            };
        }

        for (int row = 1; row <= rows - 2; row++)
        {
            int at = At(row);
            l.Row(y0 + row, at, at + 1, ink.Cloth, Tone.Mid);
            l.Set(at, y0 + row, ink.Cloth, Tone.Light);
        }

        int mid = (rows - 2 + 1) / 2;
        int center = At(mid);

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

    // A shirt of mail: rows of rings, each a dark pixel with a plain one beside it under a plain row, the next row of them half a ring along. A checker of every pixel shimmers when the figure moves.
    private void Mail(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span)
    {
        for (int row = 1; row < rows + hang; row++)
        {
            (int x, int right) = span(row);

            for (int col = x; col <= right; col++)
            {
                bool ring = row % 2 == 0 && (col + row / 2) % 2 == 0;
                l.Set(col, y0 + row, ink.Cloth, row == rows + hang - 1 ? Tone.Dark : ring ? Tone.Dark : row == 1 ? Tone.Light : Tone.Mid);
            }
        }
    }

    // A coat of scales: bands of small upright plates, lit and plain by turns and each band half a plate along from the one above, over the dark line of the band beneath.
    private void Scales(Layer l, Scene s, Ink ink, int y0, int rows, int hang, Func<int, (int X, int Right)> span)
    {
        int hem = rows + hang - 1;

        for (int row = 1; row <= hem; row++)
        {
            (int x, int right) = span(row);
            bool under = row % 3 == 0 || row == hem;

            for (int col = x; col <= right; col++)
            {
                l.Set(col, y0 + row, ink.Cloth, under ? Tone.Dark : (col + (row / 3)) % 2 == 0 ? Tone.Light : Tone.Mid);
            }
        }
    }

    // A mantle of fur lies over the shoulders and the tops of the arms, open at the throat, with a ragged lower edge.
    private void Mantle(Layer l, Scene s, Ink ink, int y0, Func<int, (int X, int Right)> span)
    {
        (int x, int right) = span(1);

        switch (s.View)
        {
            case Facing.Front:
                l.Row(y0 + 1, x, 6, ink.Cloth, Tone.Light);
                l.Row(y0 + 1, 9, right, ink.Cloth, Tone.Light);
                l.Row(y0 + 2, x, 6, ink.Cloth, Tone.Mid);
                l.Row(y0 + 2, 9, right, ink.Cloth, Tone.Mid);
                l.Set(Math.Min(x + 1, 6), y0 + 3, ink.Cloth, Tone.Dark);
                l.Set(Math.Max(right - 1, 9), y0 + 3, ink.Cloth, Tone.Dark);
                break;
            case Facing.Back:
                l.Row(y0 + 1, x - 1, right + 1, ink.Cloth, Tone.Light);
                l.Row(y0 + 2, x - 1, right + 1, ink.Cloth, Tone.Mid);

                for (int col = x; col <= right; col += 2)
                {
                    l.Set(col, y0 + 3, ink.Cloth, Tone.Dark);
                }

                break;
            default:
                l.Row(y0 + 1, span(1).X, span(1).Right, ink.Cloth, Tone.Light);
                l.Row(y0 + 2, span(2).X, span(2).Right, ink.Cloth, Tone.Mid);
                l.Set(span(3).X, y0 + 3, ink.Cloth, Tone.Dark);
                l.Set(span(3).X + 2, y0 + 3, ink.Cloth, Tone.Dark);
                break;
        }
    }

    // A belt is buckled over a tabard or a shirt of mail, where the top beneath is one that takes a belt.
    private void Belted(Layer l, Scene s)
    {
        if (tops.Belted(s))
        {
            tops.Belt(l, s);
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
