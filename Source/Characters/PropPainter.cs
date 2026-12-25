namespace Markwardt.TownSim;

/// <summary>Paints the objects that are part of a pose, such as the lute of a musician or the bow of an archer.</summary>
internal sealed class PropPainter(ArmPainter arms)
{
    private readonly ArmPainter arms = arms;

    /// <summary>Paints the prop of a pose, which sits over the torso and under the arms.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the pose has no prop in this view.</returns>
    public Layer? Paint(Scene s)
        => s.Pose.Prop switch
        {
            Prop.Lute when s.View != Facing.Back => Lute(s),
            Prop.Pan when s.View != Facing.Back => Pan(s),
            Prop.Mug when s.Pose.Phase == 0f && s.View != Facing.Back => Mug(s),
            Prop.Palette when s.View != Facing.Back => Palette(s),
            _ => null,
        };

    /// <summary>Paints the part of a prop that lies over the arms, which is the bow an archer holds out, with a gap where the hand grips it.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Over(Scene s)
        => s.Pose.Prop switch
        {
            Prop.Bow => Bow(s),
            Prop.Palette => Brush(s),
            _ => null,
        };

    /// <summary>Paints the part of a prop that lies over everything, which is a mug tipped up before the face.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Front(Scene s)
        => s.Pose.Prop == Prop.Mug && s.Pose.Phase > 0f && s.View != Facing.Back ? (s.View == Facing.Front ? Tipped(s) : TippedAside(s)) : null;

    /// <summary>Paints the part of a prop that lies behind the body, which is what is held before it by someone seen from behind.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Behind(Scene s)
        => s.Pose.Prop switch
        {
            // As in Stardew Valley, the pan shows from behind too, or a farmer panning away from the viewer would only shuffle: held before them it is beyond the body, so it is swilled out past the right hip, where half of it shows.
            Prop.Pan when s.View == Facing.Back => Pan(s),
            Prop.Mug when s.Pose.Phase == 0f && s.View == Facing.Back => Mug(s),
            // Held before the painter, the palette only peeks out past them from behind.
            Prop.Palette when s.View == Facing.Back => Palette(s),
            _ => null,
        };

    // A thin board with its blobs of colour, resting on the left hand.
    private Layer Palette(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wood = l.Register(Ramp.From("d8a868"));
        int red = l.Register(Ramp.Flat(Rgba.Parse("d8403c")));
        int blue = l.Register(Ramp.Flat(Rgba.Parse("3c78d0")));
        int yellow = l.Register(Ramp.Flat(Rgba.Parse("f4d040")));
        int white = l.Register(Ramp.Flat(Rgba.Parse("fff8ec")));
        (_, (float hx, float hy)) = arms.Points(s, false);
        int x = Math.Clamp((int)MathF.Round(hx) + (s.View == Facing.Side ? 1 : s.View == Facing.Front ? 1 : -2), 3, 12);
        // From behind it hangs a little low, so that its edge shows under the hand that holds it.
        int y = (int)MathF.Round(hy) + (s.View == Facing.Back ? 2 : 0);
        l.Ellipse(x, y, 3.4f, 2.4f, wood);
        l.Set(x - 2, y, red, Tone.Mid);
        l.Set(x - 1, y - 1, yellow, Tone.Mid);
        l.Set(x + 1, y - 1, blue, Tone.Mid);
        l.Set(x + 1, y + 1, white, Tone.Mid);

        return l;
    }

    // The brush stands up out of the right hand toward the canvas, a dab of a new colour on it now and then.
    private Layer Brush(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int handle = l.Register(Ramp.Flat(Rgba.Parse("8a5430")));
        int band = l.Register(Ramp.Flat(Rgba.Parse("c4c8d4")));
        string[] paints = ["d8403c", "3c78d0", "f4d040", "4ca048"];
        int tip = l.Register(Ramp.Flat(Rgba.Parse(paints[(int)s.Pose.Phase % paints.Length])));
        (_, (float hx, float hy)) = arms.Points(s, true);
        int x = (int)MathF.Round(hx);
        int y = (int)MathF.Round(hy);
        // It leans the way the painter faces in profile, in toward the middle seen from before, and out past the head seen from behind.
        int lean = s.View == Facing.Side || (s.View == Facing.Front) == (x < 8) ? 1 : -1;

        for (int step = 1; step <= 3; step++)
        {
            l.Set(Math.Clamp(x + (lean * step), 0, 15), y - step, step == 3 ? band : handle, Tone.Mid);
        }

        l.Set(Math.Clamp(x + (lean * 4), 0, 15), y - 4, tip, Tone.Mid);
        l.Set(Math.Clamp(x + (lean * 4), 0, 15), y - 5, tip, Tone.Mid);

        return l;
    }

    private static Layer Lute(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wood = l.Register(Ramp.From("b0743c"));
        int neck = l.Register(Ramp.From("6c4428"));
        int hole = l.Register(Ramp.Flat(Rgba.Parse("3a2018")));
        int y = s.TorsoTop;

        if (s.View == Facing.Front)
        {
            l.Stroke(11f, y + 3.5f, 14.5f, y - 1.5f, 1, (d, e) => neck);
            l.Ellipse(9.5f, y + 5f, 3.6f, 2.9f, wood);
            l.Set(9, y + 5, hole, Tone.Mid);
            l.Set(10, y + 5, hole, Tone.Mid);
        }
        else
        {
            l.Stroke(12f, y + 3.5f, 15f, y - 0.5f, 1, (d, e) => neck);
            l.Ellipse(11f, y + 5f, 2.8f, 2.9f, wood);
            l.Set(11, y + 5, hole, Tone.Mid);
        }

        return l;
    }

    // Held upright in the right hand, which grips its outer side: a small wooden tankard with froth at the brim and a band under it.
    private Layer Mug(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wood = l.Register(Ramp.From("a85c30"));
        int band = l.Register(Ramp.Flat(Rgba.Parse("e8943c")));
        int froth = l.Register(Ramp.Flat(Rgba.Parse("fff6e0")));
        (_, (float hx, float hy)) = arms.Points(s, true);
        int rows = s.Rig.Child ? 4 : 5;
        int left = (int)MathF.Round(hx) - (s.View == Facing.Back ? 3 : 0);
        int top = (int)MathF.Round(hy) - rows + 2;
        l.Rect(left, top, 4, rows, wood);
        l.Row(top, left, left + 3, froth, Tone.Mid);
        l.Row(top + 1, left, left + 3, band, Tone.Mid);

        return l;
    }

    // Tipped back at the mouth, so that the viewer sees up to its foot: it covers the mouth and the chin and leaves the eyes clear, and shows more of the foot the further it is tipped.
    private Layer Tipped(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wood = l.Register(Ramp.From("a85c30"));
        int foot = l.Register(Ramp.Flat(Rgba.Parse("6c3018")));
        float y = s.HeadY + s.Rig.MouthRow + 2f;
        l.Ellipse(8, y, 1.9f, 1.7f, wood);
        l.Ellipse(8, y + (s.Pose.Phase > 1f ? 0f : 0.5f), s.Pose.Phase > 1f ? 1.2f : 0.9f, s.Pose.Phase > 1f ? 1f : 0.6f, foot);

        return l;
    }

    // In profile the mouth end is at the lips and the foot goes up and away as it tips.
    private Layer TippedAside(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wood = l.Register(Ramp.From("a85c30"));
        int band = l.Register(Ramp.Flat(Rgba.Parse("e8943c")));
        int foot = l.Register(Ramp.Flat(Rgba.Parse("6c3018")));
        int x = s.HeadX + 10;
        int y = s.HeadY + s.Rig.MouthRow - (int)(s.Pose.Phase - 1f);
        l.Row(y, x, x + 1, wood);
        l.Row(y - 1, x, x + 3, wood);
        l.Row(y - 2, x + 1, x + 4, band, Tone.Mid);
        l.Row(y - 3, x + 2, x + 4, foot, Tone.Mid);

        return l;
    }

    // The pan goes round as it is swilled, which the pose's phase says how far.
    private Layer Pan(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int rim = l.Register(Ramp.From("e0a830"));
        int bed = l.Register(Ramp.Flat(Rgba.Parse("8c5418")));
        int water = l.Register(Ramp.Flat(Rgba.Parse("3c90d0")));
        int glint = l.Register(Ramp.Flat(Rgba.Parse("a0e0e8")));
        (_, (float _, float hy)) = arms.Points(s, true);
        float turn = s.Pose.Phase * MathF.PI / 2f;
        bool side = s.View == Facing.Side;
        int x = (side ? 12 : s.View == Facing.Back ? 14 : 8) + (int)MathF.Round(MathF.Cos(turn));
        // In profile it rides a row below the hand, so that the arm coming down to it does not cover the water.
        int y = (int)MathF.Round(hy + (0.5f * MathF.Sin(turn))) + (side ? 1 : 0);
        l.Ellipse(x, y, side ? 3.8f : 4.6f, 2.8f, rim);
        l.Ellipse(x, y, side ? 2.6f : 3.3f, 1.6f, bed);
        // The water shows from the far edge of the hand's reach in profile, and in the middle otherwise.
        int wet = side ? x : x - 1;
        l.Row(y, wet, wet + 2, water, Tone.Mid);
        l.Set(wet + ((int)s.Pose.Phase % 3 == 2 ? 0 : (int)s.Pose.Phase % 3), y, glint, Tone.Mid);

        return l;
    }

    private static void Strand(Layer l, int x0, int y0, int x1, int y1, int mat, int shade)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
        List<(int X, int Y)> cells = [];

        for (int i = 0; i <= steps; i++)
        {
            float t = steps == 0 ? 0f : i / (float)steps;
            (int x, int y) = ((int)MathF.Round(x0 + ((x1 - x0) * t)), (int)MathF.Round(y0 + ((y1 - y0) * t)));
            l.Set(x, y, mat, Tone.Mid);
            cells.Add((x, y));
        }

        // A one pixel string vanishes against a shirt at one to one, so it carries a dark pixel of shadow beside it.
        foreach ((int x, int y) in cells.Where(cell => !l.Has(cell.X + 1, cell.Y)))
        {
            l.Set(x + 1, y, shade, Tone.Mid);
        }
    }

    private Layer Bow(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wood = l.Register(Ramp.Flat(Rgba.Parse("c87a2c")));
        int rim = l.Register(Ramp.Flat(Rgba.Parse("6a3c24")));
        int cord = l.Register(Ramp.Flat(Rgba.Parse("fff6e0")));
        int shaft = l.Register(Ramp.Flat(Rgba.Parse("8a5c30")));
        int head = l.Register(Ramp.Flat(Rgba.Parse("c4c8d4")));
        int fletch = l.Register(Ramp.Flat(Rgba.Parse("d8505c")));
        int shade = l.Register(Ramp.Flat(Rgba.Parse("5a3a2c")));
        (_, (float hx, float hy)) = arms.Points(s, true);
        int ix = (int)MathF.Round(hx);
        int iy = (int)MathF.Round(hy);
        int draw = (int)MathF.Round(s.Pose.Draw);
        // How far each limb has curved back toward the archer, by how far along it is from the grip.
        int[] curve = s.Rig.Child ? [0, 0, 1, 1, 2] : [0, 0, 1, 1, 2, 2, 3];
        int half = curve.Length - 1;

        // In profile the bow stands upright in the hand that holds it out. Aimed away from the viewer it does the same, past the right shoulder where the body does not hide it: the string is drawn toward the chest, which the body covers, so only the bow and the ends of its string show, and the arrow not at all.
        if (s.View != Facing.Front)
        {
            bool away = s.View == Facing.Back;
            int bx = ix + 2;

            for (int dy = -half; dy <= half; dy++)
            {
                if (dy != 0)
                {
                    l.Set(bx - curve[Math.Abs(dy)], iy + dy, Math.Abs(dy) == half ? rim : wood, Tone.Mid);
                }
            }

            int nock = away ? bx - curve[half] - Math.Min(2, draw) : ix - draw;
            Strand(l, bx - curve[half], iy - half, nock, iy, cord, shade);
            Strand(l, nock, iy, bx - curve[half], iy + half, cord, shade);

            if (s.Pose.Arrow && !away)
            {
                l.Row(iy, nock, bx + 1, shaft, Tone.Mid);
                l.Set(bx + 2, iy, head, Tone.Mid);
                l.Set(nock, iy, fletch, Tone.Mid);
                l.Set(nock + 1, iy, fletch, Tone.Mid);
            }

            return l;
        }

        // Aimed at the viewer the bow is seen from above, as the ground is: a crescent lying across the way it points, its limbs curving back toward the archer, the string drawn after them and the arrow lying along the aim. It is held low before the belly, where neither arm has to cross the chest to reach it.
        int toward = -1;
        int span = curve.Length;
        int[] bend = s.Rig.Child ? [0, 0, 0, 1, 2, 3] : [0, 0, 0, 1, 1, 2, 3, 4];
        int middle = 8;
        int limb = Math.Min(27, iy + 1);
        int tips = limb + (toward * bend[span]);
        int nocked = tips + (toward * (int)MathF.Round(draw / 2f));

        for (int dx = -span; dx <= span; dx++)
        {
            int y = limb + (toward * bend[Math.Abs(dx)]);
            l.Set(middle + dx, y, Math.Abs(dx) == span ? rim : wood, Tone.Mid);

            if (Math.Abs(dx) < span)
            {
                l.Set(middle + dx, y - toward, rim, Tone.Mid);
            }
        }

        Strand(l, middle - span, tips, middle, nocked, cord, shade);
        Strand(l, middle, nocked, middle + span - 1, tips, cord, shade);

        if (s.Pose.Arrow)
        {
            int point = limb - (toward * 3);

            for (int y = Math.Min(point, nocked); y <= Math.Max(point, nocked); y++)
            {
                l.Set(middle, y, shaft, Tone.Mid);
            }

            l.Set(middle, point, head, Tone.Mid);
            l.Set(middle, nocked, fletch, Tone.Mid);
            l.Set(middle - 1, nocked + toward, fletch, Tone.Mid);
            l.Set(middle + 1, nocked + toward, fletch, Tone.Mid);
        }

        return l;
    }
}
