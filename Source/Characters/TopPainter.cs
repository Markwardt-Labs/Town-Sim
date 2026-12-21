namespace Markwardt.TownSim;

/// <summary>Paints the fourteen cuts of top that outfits are made from: the torso with its collar, trim and hem, and how far its sleeves reach down the arm.</summary>
internal sealed class TopPainter
{
    private readonly float[] sleeves = [2f, 5.5f, 0f, 5.5f, 5.5f, 0f, 5.5f, 2f, 2.5f, 2f, 5.5f, 1.5f, 5.5f, 5.5f];
    private readonly bool[] paleSleeves = [false, false, true, false, false, false, false, true, false, true, false, false, false, false];
    private readonly int[] hems = [0, 0, 0, 1, 0, 0, 1, 0, 2, 0, 1, 3, 0, 3];

    // How wide each top opens to the skin below the neck from the front, row by row.
    private readonly int[][] openings = [[2], [4, 2], [2], [2], [2], [4, 2], [2], [2], [2], [2], [], [4], [4, 2], []];

    /// <summary>Gets how far down the arm the sleeve reaches, in pixels from the shoulder.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The length, 0 for bare arms.</returns>
    public float SleeveLength(Scene s)
        => s.Clothes.Over is Overwear.Cardigan or Overwear.Coat ? 5.5f : s.Clothes.Sleeve switch
        {
            SleeveCut.None => 0f,
            SleeveCut.Short => 2f,
            SleeveCut.Elbow or SleeveCut.Rolled => 3.5f,
            SleeveCut.Long or SleeveCut.Cuffed => 5.5f,
            _ => sleeves[s.Clothes.Top],
        };

    /// <summary>Gets the colours of the band at the end of a sleeve, which a rolled or cuffed sleeve or a sleeve band is made in.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The ramp, or null when the cuff is a darker tone of the sleeve.</returns>
    public Ramp? CuffRamp(Scene s)
        => s.Clothes.Sleeve is SleeveCut.Rolled or SleeveCut.Cuffed ? s.Palette.Under : s.Clothes.Graphic == ShirtGraphic.SleeveBands ? s.Palette.Print : null;

    /// <summary>Gets the colours the sleeves are made of.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The sleeve ramp.</returns>
    public Ramp SleeveRamp(Scene s)
        => s.Clothes.Over is Overwear.Cardigan or Overwear.Coat ? s.Palette.Over : paleSleeves[s.Clothes.Top] ? s.Palette.Under : s.Palette.Top;

    /// <summary>Gets how many rows the top hangs below the pelvis.</summary>
    /// <param name="a">The appearance.</param>
    /// <returns>The number of rows.</returns>
    public int HemRows(Appearance a)
        => hems[a.Clothes.Top];

    /// <summary>Paints the torso with the neck, the top and the pelvis row in the bottom's colour.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The torso layer.</returns>
    public Layer Torso(Scene s)
    {
        Palette p = s.Palette;
        Layer l = new(16, 32, CharacterStrip.Margin);
        int top = s.Clothes.Top;
        int skin = l.Register(p.Skin);
        int main = l.Register(p.Top);
        int pale = l.Register(p.Under);
        int bottom = l.Register(p.Bottom);
        int rows = s.TorsoRows;
        int hem = hems[top];
        bool dress = top == 11;
        int baseMat = top is 7 or 9 ? pale : main;
        int pelvis = dress || hem > 0 ? baseMat : bottom;

        for (int r = 0; r < rows; r++)
        {
            (int x, int w) = s.TorsoSpan(r);
            l.Row(s.TorsoTop + r, s.BackX(r), x + w - 1, r == rows - 1 ? pelvis : baseMat);
        }

        // A dress ends at the same height from every side, so it is longer below a profile's higher hips.
        int rise = s.Rig.TorsoRows - rows;

        // A crouch lowers the hips but not the hem, or the cloth would swallow the feet.
        int hemRows = dress ? hem + rise : hem;
        hemRows = s.Pose.Mode == BodyMode.Sitting ? hemRows : Math.Min(hemRows, s.Rig.HipY + hem - s.HipRow);

        for (int h = 1; h <= hemRows; h++)
        {
            (int x, int w) = s.TorsoSpan(rows - 1);
            int flare = dress ? Math.Max(0, h - rise) : 0;
            int extra = s.View == Facing.Side ? flare : flare * 2 / 2;
            int xx = x - (s.View == Facing.Side ? 0 : extra);
            int ww = w + (s.View == Facing.Side ? extra : extra * 2);
            l.Row(s.HipRow + h, xx, xx + ww - 1, baseMat);
        }

        NeckAndDetail(l, s, top, skin, main, pale, l.Register(p.Belt));
        Bust(l, s, skin);
        Graphic(l, s, skin, l.Register(p.Print), l.Register(p.Under));

        if (hem == 0 && !dress)
        {
            Belt(l, s);
        }

        Trimmed(l, s, skin, hem + (dress ? rise : 0));

        return l;
    }

    private void Belt(Layer l, Scene s)
    {
        Waistwear waist = s.Clothes.Waist;

        if (waist == Waistwear.None)
        {
            return;
        }

        Palette p = s.Palette;
        int row = s.TorsoTop + s.TorsoRows - 1;
        (int x, int w) = s.TorsoSpan(s.TorsoRows - 1);
        int right = x + w - 1;
        bool front = s.View == Facing.Front;
        bool side = s.View == Facing.Side;
        int leather = l.Register(Ramp.Flat(p.Belt.Mid));
        int brass = l.Register(Ramp.Flat(Rgba.Parse("e4bc4c")));

        switch (waist)
        {
            case Waistwear.Rope:
                int hemp = l.Register(p.Hemp);
                l.Row(row, x, right, hemp, Tone.Mid);

                for (int at = x + 1; at <= right; at += 2)
                {
                    l.Set(at, row, hemp, Tone.Dark);
                }

                if (!s.Pose.Gait || s.Pose.Mode == BodyMode.Sitting)
                {
                    l.Set(side ? right : right - 1, row + 1, hemp, Tone.Dark);
                }

                break;
            case Waistwear.Sash:
                int cloth = l.Register(p.Waist);
                l.Row(row - 1, x, right, cloth, Tone.Light);
                l.Row(row, x, right, cloth, Tone.Mid);

                if (!side)
                {
                    int knot = front ? right - 1 : 7;
                    l.Set(knot, row, cloth, Tone.Dark);
                    l.Set(knot + 1, row, cloth, Tone.Dark);
                }

                break;
            case Waistwear.Obi:
                int obi = l.Register(p.Waist);
                l.Row(row - 2, x, right, obi, Tone.Light);
                l.Row(row - 1, x, right, obi, Tone.Mid);
                l.Row(row, x, right, obi, Tone.Dark);

                if (s.View == Facing.Back)
                {
                    l.Row(row - 2, 6, 9, obi, Tone.Dark);
                    l.Row(row - 1, 6, 9, obi, Tone.Light);
                }
                else if (front)
                {
                    l.Set(7, row - 1, obi, Tone.Dark);
                    l.Set(8, row - 1, obi, Tone.Dark);
                }

                break;
            case Waistwear.Studded:
                l.Row(row, x, right, leather, Tone.Mid);

                for (int at = x; at <= right; at += 2)
                {
                    l.Set(at, row, l.Register(p.Silver), Tone.Light);
                }

                break;
            default:
                l.Row(row, x, right, leather, Tone.Mid);

                if (front)
                {
                    l.Row(row, 7, 8, brass, Tone.Mid);
                }
                else if (side)
                {
                    l.Set(right, row, brass, Tone.Mid);
                }

                break;
        }
    }

    private void Trimmed(Layer l, Scene s, int skin, int hemBelow)
    {
        Trimming trim = s.Clothes.Trim;

        if (trim == Trimming.None)
        {
            return;
        }

        int ink = l.Register(s.Palette.Trim);
        int y0 = s.TorsoTop;
        int rows = s.TorsoRows;
        (int x, int w) = s.TorsoSpan(rows - 1);
        bool front = s.View == Facing.Front;
        int hemRow = hemBelow > 0 ? s.HipRow + hemBelow : y0 + rows - 2;
        int low = Math.Min(hemRow, s.HipRow + hemBelow);

        void Mark(int px, int py, Tone tone)
        {
            if (l.Has(px, py) && l.At(px, py) != skin)
            {
                l.Set(px, py, ink, tone);
            }
        }

        switch (trim)
        {
            case Trimming.Pockets when front:
                Mark(x + 1, y0 + rows - 4, Tone.Light);
                Mark(x + 1, y0 + rows - 3, Tone.Dark);
                Mark(x + w - 2, y0 + rows - 4, Tone.Light);
                Mark(x + w - 2, y0 + rows - 3, Tone.Dark);
                break;
            case Trimming.Pockets when s.View == Facing.Back:
                Mark(x + 1, y0 + rows - 4, Tone.Dark);
                Mark(x + w - 2, y0 + rows - 4, Tone.Dark);
                break;
            case Trimming.Buttons when front:
                for (int row = 2; row < rows - 1; row += 2)
                {
                    Mark(8, y0 + row, Tone.Light);
                }

                break;
            case Trimming.Buttons when s.View == Facing.Side:
                for (int row = 2; row < rows - 1; row += 2)
                {
                    (int fx, int fw) = s.TorsoSpan(row);
                    Mark(fx + fw - 1, y0 + row, Tone.Light);
                }

                break;
            case Trimming.Embroidery:
                for (int at = x; at < x + w; at += 2)
                {
                    Mark(at + 1, y0 + 2, Tone.Light);
                    Mark(at, y0 + 3, Tone.Mid);
                }

                break;
            case Trimming.Lace:
            case Trimming.Piping:
                for (int at = 0; at < 16; at++)
                {
                    if (l.Has(at, low))
                    {
                        Mark(at, low, trim == Trimming.Piping || (at + low) % 2 == 0 ? Tone.Light : Tone.Mid);
                    }
                }

                break;
            case Trimming.Fringe:
                for (int at = 0; at < 16; at++)
                {
                    if (l.Has(at, low) && at % 2 == 0)
                    {
                        l.Set(at, low + 1, ink, Tone.Mid);
                    }
                }

                break;
        }
    }

    private void NeckAndDetail(Layer l, Scene s, int top, int skin, int main, int pale, int belt)
    {
        int y0 = s.TorsoTop;
        int rows = s.TorsoRows;
        (int x1, int w1) = s.TorsoSpan(1);
        int left = x1;
        int right = x1 + w1 - 1;

        if (s.View == Facing.Side)
        {
            (int fx, int fw) = s.TorsoSpan(1);
            int front = fx + fw - 1;

            // The opening of the collar is on the front of the chest, so in profile it is the front edge itself, with no cloth ahead of it, half as wide as it is seen from the front. The neck above rises from just behind it.
            l.Row(y0, front - 1, front, skin);

            for (int row = 0; row < openings[top].Length; row++)
            {
                l.Row(y0 + 1 + row, openings[top][row] >= 4 ? front - 1 : front, front, skin);
            }

            switch (top)
            {
                case 2:
                    l.Column(front, y0 + 1, y0 + rows - 3, pale);
                    break;

                // The hood lies flat at the back of the collar, inside the line of the back.
                case 3:
                    l.Row(y0, fx, fx + 1, main, Tone.Dark);
                    break;
                case 7:
                case 9:
                    l.Column(front, y0 + 2, y0 + rows - 2, main);
                    break;
                case 10:
                    l.Column(front, y0 + 1, y0 + rows - 2, pale);
                    break;

                // The sailor's flap lies over the shoulder, and its knot hangs at the front.
                case 12:
                    l.Row(y0 + 1, fx, fx + 2, pale);
                    l.Row(y0 + 2, fx, fx + 2, pale);
                    l.Row(y0 + 3, fx, fx + 1, pale, Tone.Dark);
                    l.Set(front, y0 + 3, pale, Tone.Dark);
                    break;
                case 13:
                    l.Row(y0, fx, fx + 1, main, Tone.Light);
                    l.Column(front, y0 + 2, y0 + rows - 2, main, Tone.Dark);
                    l.Set(front, y0 + 3, pale);
                    l.Set(front, y0 + 6, pale);
                    break;
            }

            if (top is 8 or 11)
            {
                (int bx, int bw) = s.TorsoSpan(5);
                l.Row(y0 + 5, bx, bx + bw - 1, top == 11 ? pale : belt, Tone.Mid);
            }

            return;
        }

        l.Row(y0, 6, 9, skin);

        if (s.View == Facing.Back)
        {
            Fall(l, s, top, main);

            if (top == 3)
            {
                l.Row(y0, 5, 10, main, Tone.Dark);
                l.Row(y0 + 1, 5, 10, main, Tone.Dark);
            }
            else if (top == 12)
            {
                l.Rect(5, y0, 6, 4, pale, Tone.Mid);
                l.Row(y0 + 3, 5, 10, pale, Tone.Dark);
            }
            else if (top == 13)
            {
                l.Row(y0 + 1, 5, 10, main, Tone.Light);
                l.Column(7, y0 + rows - 3, y0 + rows - 1, main, Tone.Dark);
            }
            else if (top is 4 or 10 or 6)
            {
                l.Row(y0 + 1, 5, 10, main, Tone.Light);
            }
            else if (top is 7 or 9)
            {
                l.Set(7, y0 + 5, main, Tone.Light);
                l.Set(8, y0 + 5, main, Tone.Light);
                l.Set(6, y0 + 6, main, Tone.Dark);
                l.Set(9, y0 + 6, main, Tone.Dark);
            }

            return;
        }

        switch (top)
        {
            case 0:
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(6, y0 + 1, main, Tone.Light);
                l.Set(9, y0 + 1, main, Tone.Light);
                break;
            case 1:
                l.Row(y0 + 1, 6, 9, skin);
                l.Row(y0 + 2, 7, 8, skin);
                break;
            case 2:
                // The waistcoat's two fronts close over a strip of the shirt, whose collar points show above them.
                l.Rect(7, y0 + 1, 2, rows - 3, pale);
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(6, y0 + 1, pale, Tone.Light);
                l.Set(9, y0 + 1, pale, Tone.Light);
                l.Set(6, y0 + 4, main, Tone.Light);
                l.Set(6, y0 + 6, main, Tone.Light);
                break;
            case 3:
                l.Row(y0 + 1, 5, 10, main, Tone.Dark);
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(6, y0 + 2, pale, Tone.Light);
                l.Set(9, y0 + 2, pale, Tone.Light);
                l.Set(6, y0 + 3, pale, Tone.Light);
                l.Set(9, y0 + 3, pale, Tone.Light);
                l.Row(y0 + 5, 5, 10, main, Tone.Dark);
                l.Column(7, y0 + 6, y0 + Math.Min(7, rows - 1 + hems[top]), main, Tone.Dark);
                break;
            case 4:
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Column(7, y0 + 2, y0 + rows - 2, main, Tone.Dark);
                l.Set(8, y0 + 3, pale, Tone.Light);
                l.Set(8, y0 + 5, pale, Tone.Light);
                break;
            case 5:
                l.Row(y0 + 1, left, right, skin);
                l.Row(y0 + 1, 5, 6, main);
                l.Row(y0 + 1, 9, 10, main);
                l.Row(y0 + 2, 7, 8, skin);
                break;
            case 6:
                l.Row(y0 + 1, 5, 10, pale, Tone.Mid);
                l.Row(y0 + 1, 7, 8, skin);
                l.Row(y0 + 3, left + 1, right - 1, main, Tone.Light);
                Band(l, s, rows - 2, pale, Tone.Mid);
                break;
            case 7:
                l.Rect(left + 1, y0 + 2, w1 - 2, rows - 2, main);
                l.Row(y0 + 1, left + 1, left + 1, main);
                l.Row(y0 + 1, right - 1, right - 1, main);
                l.Row(y0 + 1, 7, 8, skin);
                l.Row(y0 + 5, 6, 9, main, Tone.Dark);
                break;
            case 8:
                l.Row(y0 + 1, 7, 8, skin);
                l.Column(7, y0 + 2, y0 + 3, pale, Tone.Light);
                Band(l, s, 5, belt, Tone.Mid);
                l.Set(8, y0 + 5, pale, Tone.Light);
                break;
            case 9:
                l.Rect(left + 1, y0 + 3, w1 - 2, rows - 3, main);
                l.Column(left + 1, y0 + 1, y0 + 2, main);
                l.Column(right - 1, y0 + 1, y0 + 2, main);
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(left + 1, y0 + 3, pale, Tone.Light);
                l.Set(right - 1, y0 + 3, pale, Tone.Light);
                break;
            case 10:
                l.Row(y0 + 1, 7, 8, pale);
                l.Rect(7, y0 + 2, 2, rows - 3, pale, Tone.Mid);
                l.Set(5, y0 + 1, main, Tone.Light);
                l.Set(10, y0 + 1, main, Tone.Light);
                l.Column(6, y0 + 2, y0 + rows - 2, main, Tone.Dark);
                l.Column(9, y0 + 2, y0 + rows - 2, main, Tone.Dark);
                break;
            case 11:
                l.Row(y0 + 1, 6, 9, skin);
                Band(l, s, 5, pale, Tone.Mid);
                break;
            case 12:
                // A broad collar runs down in a V to a knotted neckerchief.
                l.Row(y0 + 1, 5, 10, pale);
                l.Row(y0 + 1, 6, 9, skin);
                l.Row(y0 + 2, 5, 10, pale);
                l.Row(y0 + 2, 7, 8, skin);
                l.Row(y0 + 3, 6, 9, pale);
                l.Row(y0 + 4, 7, 8, pale, Tone.Dark);
                break;
            case 13:
                // Lapels turned out, then a closed front with two brass buttons.
                l.Row(y0 + 1, 5, 6, main, Tone.Light);
                l.Row(y0 + 1, 9, 10, main, Tone.Light);
                l.Column(7, y0 + 1, y0 + rows - 1, main, Tone.Dark);
                l.Set(8, y0 + 3, pale);
                l.Set(8, y0 + 6, pale);
                Band(l, s, rows - 2, main, Tone.Dark);
                break;
        }

        Details(l, s, top, main, pale);
    }

    private void Band(Layer l, Scene s, int row, int material, Tone tone)
    {
        (int x, int w) = s.TorsoSpan(row);
        l.Row(s.TorsoTop + row, x, x + w - 1, material, tone);
    }

    // The back of a shirt hangs in a fold above the belt.
    private void Fall(Layer l, Scene s, int top, int main)
    {
        if (hems[top] != 0 || top is not (0 or 1 or 3 or 4 or 5 or 6 or 10 or 12))
        {
            return;
        }

        int rows = s.TorsoRows;
        (int x, int w) = s.TorsoSpan(rows - 2);
        l.Row(s.TorsoTop + rows - 2, x + 1, x + w - 2, main, Tone.Dark);
    }

    private void Details(Layer l, Scene s, int top, int main, int pale)
    {
        int y0 = s.TorsoTop;
        int rows = s.TorsoRows;
        (int x, int w) = s.TorsoSpan(rows - 1);
        int last = y0 + rows - 2;

        if (hems[top] == 0 && top is 0 or 1 or 3 or 4 or 5 or 6 or 10 or 12)
        {
            l.Row(last, x + 1, x + w - 2, main, Tone.Dark);
        }

        if (top is 0 or 1 or 5 or 6)
        {
            l.Set(x + 2, last - 1, main, Tone.Dark);
            l.Set(x + w - 3, last - 2, main, Tone.Dark);
            l.Set(x + 2, y0 + 3, main, Tone.Light);
        }

        switch (top)
        {
            case 0:
                l.Row(y0 + 2, 7, 8, main, Tone.Dark);
                break;
            case 1:
                l.Row(y0 + 4, x + w - 3, x + w - 2, main, Tone.Dark);
                break;
            case 2:
                l.Row(last - 1, x + 1, Math.Min(x + 2, 6), main, Tone.Dark);
                l.Row(last - 1, Math.Max(x + w - 3, 9), x + w - 2, main, Tone.Dark);
                break;
            case 5:
                l.Row(y0 + 3, 7, 8, main, Tone.Dark);
                break;
            case 7:
                l.Row(last - 1, x + 2, x + w - 3, main, Tone.Dark);
                l.Set(x + 2, last, main, Tone.Dark);
                l.Set(x + w - 3, last, main, Tone.Dark);
                break;
            case 4:
                l.Row(y0 + 4, 5, 6, main, Tone.Dark);
                l.Set(5, y0 + 5, main, Tone.Dark);
                break;
            case 9:
                l.Row(y0 + 5, 6, 9, main, Tone.Dark);
                l.Set(6, y0 + Math.Min(6, rows - 1), main, Tone.Dark);
                l.Set(9, y0 + Math.Min(6, rows - 1), main, Tone.Dark);
                break;
            case 10:
                l.Set(5, last - 1, main, Tone.Dark);
                l.Set(10, last - 1, main, Tone.Dark);
                l.Set(6, y0 + 4, pale, Tone.Dark);
                break;
            case 8:
                l.Set(7, y0 + 5, pale, Tone.Dark);
                l.Set(9, y0 + 5, pale, Tone.Light);
                break;
        }
    }

    // A bust shows from the front as a lit curve with a shade beneath it, and in profile as the chest standing forward, which the rig's depths draw, with a shade under it.
    private void Bust(Layer l, Scene s, int skin)
    {
        if (!s.Rig.Bust || s.View == Facing.Back)
        {
            return;
        }

        int y0 = s.TorsoTop;

        void Shade(int x, int y, Tone tone)
        {
            if (l.Has(x, y) && l.At(x, y) != skin)
            {
                l.Set(x, y, l.At(x, y), tone);
            }
        }

        if (s.View == Facing.Side)
        {
            (int x, int w) = s.TorsoSpan(3);
            Shade(x + w - 1, y0 + 3, Tone.Dark);
            Shade(x + w - 2, y0 + 4, Tone.Dark);
            Shade(x + w - 1, y0 + 2, Tone.Light);
            return;
        }

        Shade(6, y0 + 2, Tone.Light);
        Shade(9, y0 + 2, Tone.Light);
        Shade(7, y0 + 3, Tone.Dark);
        Shade(8, y0 + 3, Tone.Dark);
        Shade(6, y0 + 4, Tone.Dark);
        Shade(9, y0 + 4, Tone.Dark);

        // The waist is drawn in by shade at its sides, as narrowing the outline would part the arms from the body.
        Shade(5, y0 + 5, Tone.Dark);
        Shade(10, y0 + 5, Tone.Dark);
    }

    // A print goes over the cloth only, never over skin showing at a collar. Stripes and a band go all round; a picture is on the front alone.
    private void Graphic(Layer l, Scene s, int skin, int print, int under)
    {
        ShirtGraphic graphic = s.Clothes.Graphic;
        int y0 = s.TorsoTop;
        int rows = s.TorsoRows;

        void Print(int x, int y)
        {
            if (l.Has(x, y) && l.At(x, y) != skin)
            {
                l.Set(x, y, print, Tone.Mid);
            }
        }

        void Across(int row)
        {
            (int x, int w) = s.TorsoSpan(row);

            for (int at = x; at < x + w; at++)
            {
                Print(at, y0 + row);
            }
        }

        switch (graphic)
        {
            case ShirtGraphic.Stripes:
                for (int row = 2; row < rows - 2; row += 2)
                {
                    Across(row);
                }

                break;
            case ShirtGraphic.Check:
                for (int row = 2; row < rows - 1; row++)
                {
                    (int x, int w) = s.TorsoSpan(row);

                    for (int at = x; at < x + w; at++)
                    {
                        if (row % 3 == 0 || at % 3 == 0)
                        {
                            Print(at, y0 + row);
                        }
                    }
                }

                break;
            case ShirtGraphic.Band:
                Across(3);
                Across(4);
                break;
            case ShirtGraphic.Star when s.View == Facing.Front:
                Stamp(Print, y0 + 3, ".##.", "####", ".##.", "#..#");
                break;
            case ShirtGraphic.Heart when s.View == Facing.Front:
                Stamp(Print, y0 + 3, "#..#", "####", "####", ".##.");
                break;
            case ShirtGraphic.VStripes:
                Weave(l, s, skin, print, (at, row) => at % 2 == 0, 1);
                break;
            case ShirtGraphic.Dots:
                Weave(l, s, skin, print, (at, row) => row % 2 == 0 && at % 3 == (row / 2 % 2 == 0 ? 0 : 1), 1);
                break;
            case ShirtGraphic.Plaid:
                Weave(l, s, skin, print, (at, row) => row % 4 == 2 || at % 4 == 1, 1);
                break;
            case ShirtGraphic.Diamonds:
                Weave(l, s, skin, print, (at, row) => (at + row) % 4 == 0 || (at - row + 16) % 4 == 0, 2);
                break;
            case ShirtGraphic.Chevrons:
                Weave(l, s, skin, print, (at, row) => (Math.Abs(at - 7) + row) % 3 == 0, 2);
                break;
            case ShirtGraphic.Gradient:
                for (int step = 1; step <= 3; step++)
                {
                    (int x, int w) = s.TorsoSpan(rows - 1 - step);

                    for (int at = x; at < x + w; at++)
                    {
                        if (step == 1 || (step == 2 && (at + rows) % 2 == 0) || (step == 3 && (at + rows) % 4 == 0))
                        {
                            Print(at, y0 + rows - 1 - step);
                        }
                    }
                }

                break;
            case ShirtGraphic.HemBand:
                Across(rows - 3);
                Across(rows - 2);
                break;
            case ShirtGraphic.Halves:
                for (int row = 1; row < rows; row++)
                {
                    (int x, int w) = s.TorsoSpan(row);

                    for (int at = Math.Max(x, 8); at < x + w; at++)
                    {
                        if (s.View != Facing.Side)
                        {
                            Print(at, y0 + row);
                        }
                    }
                }

                break;
            case ShirtGraphic.Patches:
                if (s.View != Facing.Side)
                {
                    Print(9, y0 + 2);
                    Print(10, y0 + 2);
                    Print(9, y0 + 3);
                    Print(10, y0 + 3);
                    Print(5, y0 + rows - 4);
                    Print(6, y0 + rows - 4);
                    Print(5, y0 + rows - 3);
                    Print(6, y0 + rows - 3);
                }

                break;
            case ShirtGraphic.Sun when s.View == Facing.Front:
                Stamp(Print, y0 + 3, "#..#", ".##.", ".##.", "#..#");
                break;
            case ShirtGraphic.Moon when s.View == Facing.Front:
                Stamp(Print, y0 + 3, ".##.", "##..", "##..", ".##.");
                break;
            case ShirtGraphic.Leaf when s.View == Facing.Front:
                Stamp(Print, y0 + 3, "..##", ".###", "###.", "#...");
                break;
            case ShirtGraphic.Fish when s.View == Facing.Front:
                Stamp(Print, 5, y0 + 3, ".##..#", "######", ".##..#");
                l.Set(6, y0 + 4, under, Tone.Light);
                break;
            case ShirtGraphic.Paw when s.View == Facing.Front:
                Stamp(Print, 5, y0 + 2, "#.##.#", ".####.", ".####.", "..##..");
                break;
            case ShirtGraphic.Anchor when s.View == Facing.Front:
                Stamp(Print, y0 + 3, ".##.", "..#.", "#.##", ".##.");
                break;
            case ShirtGraphic.Letters when s.View == Facing.Front:
                Stamp(Print, 5, y0 + 3, "##.#.#", "#.##.#");
                Stamp(Print, 5, y0 + 5, ".#.##.");
                break;
            case ShirtGraphic.Emblem when s.View == Facing.Front:
                Stamp(Print, y0 + 3, "####", "####", ".##.", "..#.");
                break;
            case ShirtGraphic.Flower when s.View == Facing.Front:
                Stamp(Print, y0 + 3, ".##.", "####", "####", ".##.");
                l.Set(7, y0 + 4, under, Tone.Light);
                l.Set(8, y0 + 4, under, Tone.Light);
                break;
            case ShirtGraphic.Cross when s.View == Facing.Front:
                Stamp(Print, y0 + 3, ".##.", ".##.", "####", ".##.");
                break;
        }
    }

    private void Weave(Layer l, Scene s, int skin, int print, Func<int, int, bool> picks, int from)
    {
        for (int row = from + 1; row < s.TorsoRows - 1; row++)
        {
            (int x, int w) = s.TorsoSpan(row);

            for (int at = x; at < x + w; at++)
            {
                if (picks(at, row) && l.Has(at, s.TorsoTop + row) && l.At(at, s.TorsoTop + row) != skin)
                {
                    l.Set(at, s.TorsoTop + row, print, Tone.Mid);
                }
            }
        }
    }

    private void Stamp(Action<int, int> print, int x, int top, params string[] rows)
    {
        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 0; c < rows[r].Length; c++)
            {
                if (rows[r][c] == '#')
                {
                    print(x + c, top + r);
                }
            }
        }
    }

    private void Stamp(Action<int, int> print, int top, params string[] rows)
        => Stamp(print, 6, top, rows);
}
