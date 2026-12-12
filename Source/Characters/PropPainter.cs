namespace Markwardt.TownSim;

/// <summary>Paints the objects that are part of a pose, such as the lute of a musician or the bow of an archer.</summary>
internal sealed class PropPainter(ArmPainter arms)
{
    private readonly ArmPainter arms = arms;

    /// <summary>Paints the prop of a pose, which sits over the torso and under the arms.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the pose has no prop in this view.</returns>
    public Layer? Paint(Scene s)
        => s.Pose.Prop == Prop.Lute && s.View != Facing.Back ? Lute(s) : null;

    /// <summary>Paints the part of a prop that lies over the arms, which is the bow an archer holds out, with a gap where the hand grips it.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Over(Scene s)
        => s.Pose.Prop == Prop.Bow && s.View != Facing.Back ? Bow(s) : null;

    /// <summary>Paints the part of a prop that lies behind the body, which is the bow an archer aims away from the viewer.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Behind(Scene s)
        => s.Pose.Prop == Prop.Bow && s.View == Facing.Back ? Bow(s) : null;

    private static Layer Lute(Scene s)
    {
        Layer l = new(16, 32);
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
        Layer l = new(16, 32);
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
        int half = s.Rig.Child ? 3 : 5;
        int draw = (int)MathF.Round(s.Pose.Draw);
        bool gripped = s.View != Facing.Back;

        if (s.View == Facing.Side)
        {
            int bx = Math.Min(15, ix + 3);

            for (int dy = -half; dy <= half; dy++)
            {
                int x = bx - (Math.Abs(dy) <= 1 ? 0 : Math.Abs(dy) < half ? 1 : 2);

                if (dy != 0 || !gripped)
                {
                    l.Set(x, iy + dy, Math.Abs(dy) == half ? rim : wood, Tone.Mid);
                }
            }

            int nock = ix - draw;
            Strand(l, bx - 2, iy - half, nock, iy, cord, shade);
            Strand(l, nock, iy, bx - 2, iy + half, cord, shade);

            if (s.Pose.Arrow)
            {
                l.Row(iy, nock, bx - 1, shaft, Tone.Mid);
                l.Set(bx, iy, head, Tone.Mid);
                l.Set(nock, iy, fletch, Tone.Mid);
                l.Set(nock + 1, iy, fletch, Tone.Mid);
            }

            return l;
        }

        // Aimed at the viewer or away from them, the bow lies across the body, its limbs curving back toward the archer and the string drawn after them.
        bool back = s.View == Facing.Back;
        int toward = back ? 1 : -1;
        int span = s.Rig.Child ? 5 : 7;
        int middle = Math.Clamp(ix + (back ? -2 : 2), span, 15 - span);
        int limb = Math.Min(30, iy + 1);
        int nocked = limb + (toward * (2 + (int)MathF.Round(draw / 2f)));

        for (int dx = -span; dx <= span; dx++)
        {
            int y = limb + (Math.Abs(dx) <= 2 ? 0 : toward * (Math.Abs(dx) < span - 1 ? 1 : 2));
            l.Set(middle + dx, y, Math.Abs(dx) == span ? rim : wood, Tone.Mid);
            l.Set(middle + dx, y - toward, rim, Tone.Mid);
        }

        Strand(l, middle - span, limb + (toward * 2), middle, nocked, cord, shade);
        Strand(l, middle, nocked, middle + span - 1, limb + (toward * 2), cord, shade);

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
