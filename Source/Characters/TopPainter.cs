namespace Markwardt.TownSim;

/// <summary>Paints the cuts of top that outfits are made from: the torso with its collar, trim and hem, and how far its sleeves reach down the arm. The cuts are the shirt, blouse, waistcoat, hoodie, button-up, tank, sweater, apron, tunic, overalls, jacket, dress, sailor's top and coat, and then the turtleneck, polo, suit jacket, bodice, doublet, wrapped jacket, wrapped robe, smock and track jacket.</summary>
internal sealed class TopPainter
{
    private readonly float[] sleeves = [2f, 5.5f, 5.5f, 5.5f, 5.5f, 0f, 5.5f, 2f, 2.5f, 2f, 5.5f, 1.5f, 5.5f, 5.5f, 5.5f, 2f, 5.5f, 2f, 5.5f, 3.5f, 5.5f, 5.5f, 5.5f];
    private readonly bool[] paleSleeves = [false, false, true, false, false, false, false, true, false, true, false, false, false, false, false, false, false, true, false, false, false, false, false];
    private readonly int[] hems = [0, 0, 0, 1, 0, 0, 1, 0, 2, 0, 1, 3, 0, 3, 0, 0, 1, 0, 1, 1, 3, 2, 1];

    // How wide each top opens to the skin below the neck in profile, row by row: half of what it shows from the front.
    private readonly int[][] openings = [[2], [4, 2], [2], [2], [2], [4, 2], [2], [2], [2], [2], [], [4], [4, 2], [], [], [2], [2], [4], [], [2], [2], [2], []];

    /// <summary>Gets the number of cuts.</summary>
    public int Cuts => sleeves.Length;

    /// <summary>Gets how far down the arm the sleeve reaches, in pixels from the shoulder.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The length, 0 for bare arms.</returns>
    public float SleeveLength(Scene s)
        => Sleeved(s) ? 5.5f : s.Clothes.Sleeve switch
        {
            SleeveCut.None => 0f,
            SleeveCut.Short => 2f,
            SleeveCut.Puffed => 3f,
            SleeveCut.Elbow or SleeveCut.Rolled => 3.5f,
            SleeveCut.Long or SleeveCut.Cuffed => 5.5f,
            _ => sleeves[s.Clothes.Top],
        };

    /// <summary>Gets the colours of the band at the end of a sleeve, which a rolled or cuffed sleeve or a sleeve band is made in.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The ramp, or null when the cuff is a darker tone of the sleeve.</returns>
    public Ramp? CuffRamp(Scene s)
        => s.Clothes.Sleeve == SleeveCut.Cuffed || (s.Clothes.Sleeve is SleeveCut.Rolled or SleeveCut.Puffed && !Sleeved(s)) ? s.Palette.Under : s.Clothes.Graphic == ShirtGraphic.SleeveBands ? s.Palette.Print : null;

    /// <summary>Gets the colours a sleeve is made of.</summary>
    /// <param name="s">The scene.</param>
    /// <param name="left">Whether it is the sleeve of the wearer's left arm, which a top in halves has in its other colour.</param>
    /// <returns>The sleeve ramp.</returns>
    public Ramp SleeveRamp(Scene s, bool left)
        => Sleeved(s) ? s.Palette.Over : paleSleeves[s.Clothes.Top] ? s.Palette.Under : left && Halved(s) ? s.Palette.Print : s.Palette.Top;

    /// <summary>Tells whether a character's clothes differ from side to side, so that facing left must be painted on its own rather than as facing right turned around.</summary>
    /// <param name="appearance">Who is drawn.</param>
    /// <returns>True for a top in halves and for a watch, which is on one wrist.</returns>
    public bool Sided(Appearance appearance)
        => appearance.Clothes.Graphic == ShirtGraphic.Halves || appearance.Clothes.Wrists == Wristwear.Watch;

    // A top in halves shows its other colour unless what is worn over it covers every print.
    private bool Halved(Scene s)
        => s.Clothes.Graphic == ShirtGraphic.Halves && s.Clothes.Over is not (Overwear.Tabard or Overwear.Mail or Overwear.Brigandine or Overwear.Plate or Overwear.Scales);

    /// <summary>Tells whether the sleeves are those of a garment worn over the top: a cardigan, a coat or a jacket.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>True when the arms are in the garment's sleeves.</returns>
    public bool Sleeved(Scene s)
        => s.Clothes.Over is Overwear.Cardigan or Overwear.Coat or Overwear.Jacket;

    /// <summary>Tells whether the short sleeve is a puffed one, which is drawn in the lit tone of its cloth above its band.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>True for a puffed sleeve that shows.</returns>
    public bool Puffed(Scene s)
        => s.Clothes.Sleeve == SleeveCut.Puffed && !Sleeved(s);

    /// <summary>Gets how many rows the top hangs below the pelvis.</summary>
    /// <param name="a">The appearance.</param>
    /// <returns>The number of rows.</returns>
    public int HemRows(Appearance a)
        => hems[a.Clothes.Top];

    /// <summary>Gets how many rows of the top hang below the pelvis in one frame. A hem ends at the same height from every side, so it is a row longer below a profile's higher hips: always on a dress and on a top that hangs a single row, and on a longer top where the legs are long. On the shorter legs of a feminine body or a child that row of the profile is the only place where the cut of the bottoms still shows between a top that hangs two or three rows and tall boots, so there such a top leaves it free. A crouch lowers the hips but not the hem, or the cloth would swallow the feet, and seated in profile the skirt of a dress lies over the lap, where the legs paint it as they do a skirt, so none of it hangs from the hips.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The number of rows.</returns>
    public int Hanging(Scene s)
    {
        int top = s.Clothes.Top;
        int hem = hems[top];
        bool seated = s.Pose.Mode == BodyMode.Sitting;

        if (hem == 0 || (seated && s.View == Facing.Side && top == 11))
        {
            return 0;
        }

        if (seated)
        {
            return hem;
        }

        int rise = top == 11 || hem == 1 || s.Rig.FootY - s.Rig.HipY >= 8 ? s.Rig.TorsoRows - s.TorsoRows : 0;

        return Math.Max(0, Math.Min(hem + rise, s.Rig.HipY + hem - s.HipRow));
    }

    /// <summary>Tells whether a skirt worn below would hang from the torso's last row as one cloth with it: under a top that ends at the waist, whose pelvis row is the skirt's own or its belt, and as the lap of a dress seated in profile.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>True where the torso and a skirt below it are not to be parted by a line.</returns>
    public bool Joined(Scene s)
        => s.Clothes.Top == 11 ? Hanging(s) == 0 : hems[s.Clothes.Top] == 0;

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

        int rise = s.Rig.TorsoRows - rows;
        int hemRows = Hanging(s);

        // Leaning away from the viewer lifts the torso off the hips. A top that hangs below them reaches down to them all the same, or the legs would show as a band across it.
        for (int y = s.TorsoTop + rows; hem > 0 && y <= s.HipRow; y++)
        {
            (int x, int w) = s.TorsoSpan(rows - 1);
            l.Row(y, s.BackX(rows - 1), x + w - 1, baseMat);
        }

        for (int h = 1; h <= hemRows; h++)
        {
            (int x, int w) = s.TorsoSpan(rows - 1);
            int flare = dress ? Math.Max(0, h - rise) : 0;
            int extra = s.View == Facing.Side ? flare : flare * 2 / 2;
            int xx = x - (s.View == Facing.Side ? 0 : extra);
            int ww = w + (s.View == Facing.Side ? extra : extra * 2);
            l.Row(s.HipRow + h, xx, xx + ww - 1, baseMat);
        }

        NeckAndDetail(l, s, top, skin, main, pale, l.Register(p.Belt), l.Register(p.Waist));

        if (top is 6 or 22)
        {
            Ribbed(l, main, s.HipRow + Math.Max(1, hemRows));
        }

        Bust(l, s, skin);
        Graphic(l, s, skin, l.Register(p.Print), l.Register(p.Under));

        // Fronts, laces and bands are drawn for a grown figure standing. What they put below the top's own last row goes: on a child's shorter torso, and wherever a crouch or a seat leaves the hem shorter.
        for (int y = Math.Max(s.TorsoTop + rows - 1, s.HipRow + hemRows) + 1; y < l.Height; y++)
        {
            for (int x = -CharacterStrip.Margin; x < l.Width + CharacterStrip.Margin; x++)
            {
                l.Erase(x, y);
            }
        }

        if (Belted(s))
        {
            Belt(l, s);
        }

        if (top == 2 && s.View == Facing.Front)
        {
            // The two points of a waistcoat hang over the belt, which shows between them.
            (int x, int w) = s.TorsoSpan(rows - 1);
            l.Row(s.TorsoTop + rows - 1, x, 6, main);
            l.Row(s.TorsoTop + rows - 1, 9, x + w - 1, main);
        }

        // What trims a hem lies on the row the hem ends at, which a crouch does not move: once the crouch has taken up all of the hem, that is the row of the hips. The lap of a dress seated in profile is the legs' to paint, and leaves no hem here to trim.
        bool lap = hem > 0 && hemRows == 0 && s.Pose.Mode == BodyMode.Sitting;
        Trimmed(l, s, skin, lap ? null : hem > 0 ? s.HipRow + hemRows : Math.Min(s.TorsoTop + rows - 2, s.HipRow));

        if (s.Clothes.Over == Overwear.Jacket)
        {
            Jacket(l, s, skin, l.Register(p.Over));
        }
        else if (s.View != Facing.Front && Sleeved(s))
        {
            Covered(l, s, skin, l.Register(p.Over), rows, false);
        }

        return l;
    }

    // A short jacket is made of the torso itself rather than laid over it, so that no line of its own dims the little of the top that shows: a collar that stands at the neck, a front that falls open over the chest and closes toward a waistband, and the top below that. Its sleeves are the arms'.
    private void Jacket(Layer l, Scene s, int skin, int over)
    {
        int last = s.TorsoRows - 2;
        int lapels = s.TorsoRows >= 8 ? 3 : 2;

        if (s.View != Facing.Front)
        {
            Covered(l, s, skin, over, last + 1, s.View == Facing.Side);
        }

        for (int row = 0; row <= last; row++)
        {
            (int x, int w) = s.TorsoSpan(row);
            int y = s.TorsoTop + row;

            switch (s.View)
            {
                case Facing.Front:
                    int gap = row >= 2 && row <= lapels ? 2 : 1;

                    for (int at = x; at < x + w; at++)
                    {
                        if (at < 8 - gap || at > 7 + gap)
                        {
                            l.Set(at, y, over, row == last ? Tone.Dark : row <= 1 && at is 6 or 9 ? Tone.Light : Tone.Mid);
                        }
                    }

                    break;
                case Facing.Back when row == 1:
                    l.Row(y, x, x + w - 1, over, Tone.Light);
                    break;
                case Facing.Back or Facing.Side when row == last:
                    l.Row(y, x, x + w - (s.View == Facing.Side ? 2 : 1), over, Tone.Dark);
                    break;
            }
        }
    }

    // Seen from the side or behind, a cardigan, a coat or a jacket covers the whole of the top as far down as it reaches, so the torso is made of the garment there. Its first row and the line round it would otherwise be the top's: a stripe of another colour along the shoulders, behind the neck of a body that leans, and down the sides under a raised arm. An open jacket leaves the top its column down the chest in profile.
    private void Covered(Layer l, Scene s, int skin, int over, int reach, bool open)
    {
        for (int y = s.TorsoTop; y < s.TorsoTop + reach; y++)
        {
            (int x0, int w) = s.TorsoSpan(y - s.TorsoTop);
            int front = open && y >= s.TorsoTop + 2 ? x0 + w - 1 : 16;

            for (int x = 0; x < front; x++)
            {
                if (l.Has(x, y) && l.At(x, y) != skin)
                {
                    l.Set(x, y, over, Tone.Mid);
                }
            }
        }
    }

    /// <summary>Tells whether the top is one that a belt closes at the waist, rather than one that hangs over it.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>True for a top tucked in at the waist.</returns>
    public bool Belted(Scene s)
        => hems[s.Clothes.Top] == 0 && s.Clothes.Top != 11;

    /// <summary>Paints what is worn at the waist over the pelvis row of a layer: the torso's own, or that of a garment that hangs over it and is belted.</summary>
    /// <param name="l">The layer.</param>
    /// <param name="s">The scene.</param>
    public void Belt(Layer l, Scene s)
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
            case Waistwear.ToolBelt:
                // A pouch hangs below the belt at each hip, or at the back of the hip in profile.
                int pouch = l.Register(p.Waist);
                l.Row(row, x, right, pouch, Tone.Mid);

                if (side)
                {
                    l.Row(row + 1, x, x + 1, pouch, Tone.Light);
                    l.Row(row + 2, x, x + 1, pouch, Tone.Dark);
                    l.Set(right, row, brass, Tone.Mid);
                }
                else
                {
                    l.Row(row + 1, x, x + 1, pouch, Tone.Light);
                    l.Row(row + 1, right - 1, right, pouch, Tone.Light);
                    l.Row(row + 2, x, x + 1, pouch, Tone.Dark);
                    l.Row(row + 2, right - 1, right, pouch, Tone.Dark);

                    if (front)
                    {
                        l.Row(row, 7, 8, brass, Tone.Mid);
                    }
                }

                break;
            case Waistwear.Chain:
                int links = l.Register(p.Gold);

                for (int at = x; at <= right; at += 2)
                {
                    l.Set(at, row, links, Tone.Light);
                    l.Set(Math.Min(at + 1, right), row, links, Tone.Dark);
                }

                if (front)
                {
                    l.Set(8, row + 1, links, Tone.Light);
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

    private void Trimmed(Layer l, Scene s, int skin, int? edge)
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
            case Trimming.Lace or Trimming.Piping when edge is { } low:
                for (int at = 0; at < 16; at++)
                {
                    if (l.Has(at, low))
                    {
                        Mark(at, low, trim == Trimming.Piping || (at + low) % 2 == 0 ? Tone.Light : Tone.Mid);
                    }
                }

                break;
            case Trimming.Fringe when edge is { } low:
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

    private void NeckAndDetail(Layer l, Scene s, int top, int skin, int main, int pale, int belt, int sash)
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
                    break;
                case 14:
                    l.Row(y0, front - 1, front, main, Tone.Light);
                    break;
                case 16:
                    l.Column(front, y0 + 2, y0 + 3, pale);
                    break;
                case 17:
                    l.Row(y0 + 2, front - 1, front, pale, Tone.Light);
                    break;
                case 18:
                    l.Set(front - 1, y0, main, Tone.Light);
                    l.Set(front, y0 + 2, pale, Tone.Light);
                    l.Set(front, y0 + 4, pale, Tone.Light);
                    break;
                case 19:
                case 20:
                    l.Column(front, y0 + 2, y0 + 4, pale);
                    break;
                case 21:
                    l.Set(front, y0 + 3, main, Tone.Dark);
                    break;
                case 22:
                    l.Set(front - 1, y0, main, Tone.Dark);
                    l.Column(front, y0 + 1, y0 + rows - 1, pale, Tone.Light);
                    break;
            }

            if (top is 8 or 11 or 19 or 20)
            {
                (int bx, int bw) = s.TorsoSpan(5);
                l.Row(y0 + 5, s.BackX(5), bx + bw - 1, top == 11 ? pale : top == 8 ? belt : sash, Tone.Mid);
            }

            return;
        }

        l.Row(y0, 6, 9, skin);

        if (s.View == Facing.Back)
        {
            Fall(l, s, top, main);
            Behind(l, s, top, main, pale, sash);
            return;
        }

        switch (top)
        {
            case 0:
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(6, y0 + 1, main, Tone.Light);
                l.Set(9, y0 + 1, main, Tone.Light);
                l.Row(y0 + 2, 7, 8, main, Tone.Dark);
                SideShade(l, s, main);
                break;
            case 1:
                l.Row(y0 + 1, 6, 9, skin);
                l.Row(y0 + 2, 7, 8, skin);
                l.Set(6, y0 + 2, main, Tone.Light);
                l.Set(9, y0 + 2, main, Tone.Light);
                SideShade(l, s, main);
                break;
            case 2:
                // The waistcoat's two fronts close below a V of the shirt, whose collar points show above them.
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Row(y0 + 2, 7, 8, pale);
                l.Set(7, y0 + 3, pale);
                l.Column(8, y0 + 3, y0 + rows - 2, main, Tone.Dark);
                break;
            case 3:
                // A hood's rim round the neck, two cords, and the pouch as a lit patch under a dark opening.
                l.Row(y0 + 1, 5, 10, main, Tone.Dark);
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(6, y0 + 2, pale, Tone.Light);
                l.Set(9, y0 + 2, pale, Tone.Light);
                Pouch(l, s, main);
                break;
            case 4:
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Column(7, y0 + 2, y0 + rows - 2, main, Tone.Dark);
                break;
            case 5:
                l.Row(y0 + 1, left, right, skin);
                l.Row(y0 + 1, 5, 6, main);
                l.Row(y0 + 1, 9, 10, main);
                l.Row(y0 + 2, 7, 8, skin);
                l.Row(y0 + 3, 7, 8, main, Tone.Dark);
                SideShade(l, s, main);
                break;
            case 6:
                // A shirt's collar points over a crew neck, and a ribbed hem.
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Row(y0 + 2, 7, 8, main, Tone.Dark);
                SideShade(l, s, main);
                break;
            case 7:
                l.Rect(left + 1, y0 + 2, w1 - 2, rows - 2, main);
                l.Row(y0 + 1, left + 1, left + 1, main);
                l.Row(y0 + 1, right - 1, right - 1, main);
                l.Row(y0 + 1, 7, 8, skin);
                l.Row(y0 + rows - 4, left + 1, right - 1, main, Tone.Dark);
                break;
            case 8:
                l.Row(y0 + 1, 7, 8, skin);
                l.Column(7, y0 + 2, y0 + 3, pale, Tone.Light);
                Band(l, s, 5, belt, Tone.Mid);
                l.Row(y0 + 5, 7, 8, pale, Tone.Light);
                break;
            case 9:
                // A bib on two straps, with a button at each of its corners.
                l.Rect(left + 1, y0 + 3, w1 - 2, rows - 3, main);
                l.Column(left + 1, y0 + 1, y0 + 2, main);
                l.Column(right - 1, y0 + 1, y0 + 2, main);
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(left + 1, y0 + 3, pale, Tone.Light);
                l.Set(right - 1, y0 + 3, pale, Tone.Light);
                l.Row(y0 + 3, left + 2, right - 2, main, Tone.Light);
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
                // Lapels turned out over a front that closes in one line.
                l.Row(y0 + 1, 5, 6, main, Tone.Light);
                l.Row(y0 + 1, 9, 10, main, Tone.Light);
                l.Column(7, y0 + 2, y0 + rows - 1 + hems[top], main, Tone.Dark);
                break;
            case 14:
                // The roll of a turtleneck covers the neck.
                l.Row(y0, 6, 9, main, Tone.Light);
                l.Row(y0 + 1, 7, 8, main, Tone.Dark);
                SideShade(l, s, main);
                break;
            case 15:
                // A polo's collar lies open over a short placket.
                l.Row(y0 + 1, 5, 10, main, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Column(7, y0 + 2, y0 + 3, main, Tone.Dark);
                SideShade(l, s, main);
                break;
            case 16:
                // A suit jacket: the shirt in a V between two lapels, which close in one line below it.
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Rect(7, y0 + 2, 2, 2, pale);
                l.Column(6, y0 + 2, y0 + 3, main, Tone.Dark);
                l.Column(9, y0 + 2, y0 + 3, main, Tone.Dark);
                l.Row(y0 + 4, 7, 8, main, Tone.Dark);
                l.Column(7, y0 + 5, y0 + rows - 1 + hems[top], main, Tone.Dark);
                break;
            case 17:
                // A bodice: a square neck edged by the chemise under it, and two laces across the front.
                l.Row(y0 + 1, 6, 9, skin);
                l.Row(y0 + 2, 6, 9, pale, Tone.Light);
                l.Row(y0 + 4, 7, 8, pale, Tone.Light);
                l.Row(y0 + 6, 7, 8, pale, Tone.Light);
                break;
            case 18:
                // A doublet: a standing collar, a row of buttons, and a seam at the waist over its skirts.
                l.Set(6, y0, main, Tone.Light);
                l.Set(9, y0, main, Tone.Light);
                l.Set(7, y0 + 2, pale, Tone.Light);
                l.Set(7, y0 + 4, pale, Tone.Light);
                Band(l, s, rows - 2, main, Tone.Dark);
                l.Set(7, y0 + rows - 2, pale, Tone.Light);
                break;
            case 19:
            case 20:
                // A wrapped front: the band of one side crosses over the other, down to the sash that holds it.
                l.Row(y0 + 1, 6, 9, pale);
                l.Row(y0 + 1, 7, 8, skin);
                l.Set(7, y0 + 2, pale);
                l.Set(8, y0 + 2, skin);
                l.Set(9, y0 + 2, pale);
                l.Set(8, y0 + 3, pale);
                l.Set(9, y0 + 4, pale);
                Band(l, s, 5, sash, Tone.Mid);
                l.Set(6, y0 + 5, sash, Tone.Dark);
                break;
            case 21:
                // A smock: a flat collar and a yoke over a loose body.
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                l.Row(y0 + 1, 7, 8, skin);
                l.Row(y0 + 3, left + 1, right - 1, main, Tone.Dark);
                break;
            case 22:
                // A track jacket zipped up to its collar.
                l.Set(6, y0, main, Tone.Dark);
                l.Set(9, y0, main, Tone.Dark);
                l.Column(7, y0 + 1, y0 + rows - 1, pale, Tone.Light);
                break;
        }
    }

    // The back of each cut: what hangs behind the neck, and the straps of what is only a front.
    private void Behind(Layer l, Scene s, int top, int main, int pale, int sash)
    {
        int y0 = s.TorsoTop;
        int rows = s.TorsoRows;
        (int x1, int w1) = s.TorsoSpan(1);
        int left = x1;
        int right = x1 + w1 - 1;

        switch (top)
        {
            case 2:
                l.Row(y0 + rows - 4, 7, 8, main, Tone.Dark);
                break;

            // The hood hangs down the back in a point.
            case 3:
                l.Row(y0, 6, 9, main, Tone.Dark);
                l.Row(y0 + 1, 5, 10, main, Tone.Dark);
                l.Row(y0 + 1, 6, 9, main, Tone.Light);
                l.Row(y0 + 2, 6, 9, main, Tone.Dark);
                l.Row(y0 + 2, 7, 8, main, Tone.Light);
                l.Row(y0 + 3, 7, 8, main, Tone.Dark);
                break;
            case 4:
            case 6:
            case 10:
            case 15:
                l.Row(y0 + 1, 5, 10, main, Tone.Light);
                break;

            // An apron's straps cross between the shoulders and its strings tie in a bow at the waist.
            case 7:
                for (int row = 1; row <= 3; row++)
                {
                    l.Set(Math.Min(left + row, 7), y0 + row, main);
                    l.Set(Math.Max(right - row, 8), y0 + row, main);
                }

                Band(l, s, rows - 5, main, Tone.Mid);
                l.Row(y0 + rows - 5, 7, 8, main, Tone.Dark);
                l.Row(y0 + rows - 4, 7, 8, main, Tone.Light);
                break;

            // The straps of overalls run in to the high back of the trousers.
            case 9:
                for (int row = 1; row <= 3; row++)
                {
                    l.Set(Math.Min(left + row, 7), y0 + row, main);
                    l.Set(Math.Max(right - row, 8), y0 + row, main);
                }

                for (int row = 4; row < rows; row++)
                {
                    Band(l, s, row, main, Tone.Auto);
                }

                l.Row(y0 + 4, 7, 8, main, Tone.Light);
                break;
            case 12:
                l.Rect(5, y0, 6, 4, pale, Tone.Mid);
                l.Row(y0 + 3, 5, 10, pale, Tone.Dark);
                break;
            case 13:
                l.Row(y0 + 1, 5, 10, main, Tone.Light);
                l.Column(7, y0 + rows - 3, y0 + rows - 1 + hems[top], main, Tone.Dark);
                break;
            case 14:
                l.Row(y0, 6, 9, main, Tone.Light);
                break;
            case 16:
                l.Row(y0 + 1, 5, 10, main, Tone.Light);
                l.Column(7, y0 + rows - 2, y0 + rows - 1 + hems[top], main, Tone.Dark);
                break;
            case 17:
                l.Row(y0 + 1, 6, 9, pale, Tone.Light);
                break;
            case 18:
                l.Row(y0, 6, 9, main, Tone.Light);
                Band(l, s, rows - 2, main, Tone.Dark);
                break;
            case 19:
            case 20:
                l.Row(y0, 6, 9, pale);
                Band(l, s, 5, sash, Tone.Mid);
                l.Row(y0 + 5, 7, 8, sash, Tone.Dark);
                break;
            case 21:
                l.Row(y0 + 3, left + 1, right - 1, main, Tone.Dark);
                break;
            case 22:
                l.Row(y0, 6, 9, main, Tone.Dark);
                break;
        }
    }

    // All the modelling a plain top needs: one column of shade below the chest on the side away from the light, or under a bust the waist drawn in at both sides. Lights and creases make a pattern of so small a chest.
    private void SideShade(Layer l, Scene s, int main)
    {
        int rows = s.TorsoRows;
        (int x, int w) = s.TorsoSpan(rows - 1);

        void Mark(int at, int row)
        {
            if (l.At(at, s.TorsoTop + row) == main)
            {
                l.Set(at, s.TorsoTop + row, main, Tone.Dark);
            }
        }

        if (s.Rig.Bust)
        {
            Mark(6, 4);
            Mark(6, 5);
            Mark(9, 4);
            Mark(9, 5);
            return;
        }

        for (int row = rows >= 8 ? 4 : 3; row <= rows - 2; row++)
        {
            Mark(x + w - 2, row);
        }
    }

    // The pouch of a hoodie shows as the arch of its top edge.
    private void Pouch(Layer l, Scene s, int main)
    {
        int at = s.TorsoTop + Math.Max(3, s.TorsoRows - 4);
        l.Row(at, 7, 8, main, Tone.Dark);
        l.Set(6, at + 1, main, Tone.Dark);
        l.Set(9, at + 1, main, Tone.Dark);
    }

    // The hem of a knitted top is a band of ribs, one pixel dark and the next not.
    private void Ribbed(Layer l, int main, int row)
    {
        for (int at = 0; at < 16; at++)
        {
            if (l.Has(at, row) && l.At(at, row) == main)
            {
                l.Set(at, row, main, at % 2 == 0 ? Tone.Dark : Tone.Mid);
            }
        }
    }

    private void Band(Layer l, Scene s, int row, int material, Tone tone)
    {
        (int x, int w) = s.TorsoSpan(row);
        l.Row(s.TorsoTop + row, x, x + w - 1, material, tone);
    }

    // The back of a shirt hangs in a fold above the belt.
    private void Fall(Layer l, Scene s, int top, int main)
    {
        if (hems[top] != 0 || top is not (0 or 1 or 4 or 5 or 12 or 14 or 15 or 17))
        {
            return;
        }

        int rows = s.TorsoRows;
        (int x, int w) = s.TorsoSpan(rows - 2);
        l.Row(s.TorsoTop + rows - 2, x + 1, x + w - 2, main, Tone.Dark);
    }

    // In profile a bust is the chest standing forward, which the rig's depths draw, with its front lit. From the front a plain top draws the waist in beneath it.
    private void Bust(Layer l, Scene s, int skin)
    {
        if (!s.Rig.Bust || s.View != Facing.Side)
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

        // The line under and before the chest is all the shade it needs: any more makes a dark blot of two rows this small.
        (int x, int w) = s.TorsoSpan(2);
        Shade(x + w - 1, y0 + 2, Tone.Light);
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
                // The wearer's left half: the right of the screen from the front, the left of it from behind, and all of the side that shows when facing left.
                for (int row = 1; row < rows; row++)
                {
                    (int x, int w) = s.TorsoSpan(row);

                    for (int at = x; at < x + w; at++)
                    {
                        if (s.View switch { Facing.Front => at >= 8, Facing.Back => at <= 7, _ => s.Turned })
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
                Stamp(Print, y0 + 3, ".##.", "####", ".##.", ".##.");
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
