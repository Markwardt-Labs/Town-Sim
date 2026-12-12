namespace Markwardt.TownSim;

/// <summary>Paints one character in a pose and view, by putting the parts on the canvas in the order that suits the view: in profile the far limbs go behind the torso and the near ones in front, from the front the arms hang over the torso, and from behind long hair falls over it.</summary>
internal sealed class Figure
{
    private readonly Appearance appearance;
    private readonly Rig rig;
    private readonly Palette palette;
    private readonly FacePainter face;
    private readonly HairPainter hair;
    private readonly TopPainter tops;
    private readonly LegPainter legs;
    private readonly ArmPainter arms;
    private readonly DetailPainter details;
    private readonly PropPainter props;
    private readonly ToolPainter tools = new();

    /// <summary>Prepares to paint a character.</summary>
    /// <param name="appearance">Who to paint.</param>
    /// <param name="face">The face painter.</param>
    /// <param name="hair">The hair painter.</param>
    /// <param name="tops">The top painter.</param>
    /// <param name="legs">The leg painter.</param>
    /// <param name="arms">The arm painter.</param>
    /// <param name="details">The beard and accessory painter.</param>
    /// <param name="dye">A hex colour that replaces the top's own, or null.</param>
    public Figure(string? dye, Appearance appearance, FacePainter face, HairPainter hair, TopPainter tops, LegPainter legs, ArmPainter arms, DetailPainter details)
    {
        this.appearance = appearance;
        this.face = face;
        this.hair = hair;
        this.tops = tops;
        this.legs = legs;
        this.arms = arms;
        this.details = details;
        props = new PropPainter(arms);
        rig = Rig.For(appearance);
        palette = new Palette(appearance, dye);
    }

    /// <summary>Paints one view of one pose.</summary>
    /// <param name="pose">The posture.</param>
    /// <param name="view">The view.</param>
    /// <param name="tool">The tool or weapon held, which is painted as a prop beside the figure, or null.</param>
    /// <returns>The picture and its anchors.</returns>
    public FigureFrame Draw(Pose pose, Facing view, string? tool = null)
    {
        Scene s = new(appearance, rig, palette, pose, view);
        Pixmap canvas = new(16, 32);
        bool side = view == Facing.Side;
        bool back = view == Facing.Back;

        if (!back)
        {
            hair.Behind(s)?.Commit(canvas, palette.Hair.Line);
        }

        if (back)
        {
            props.Behind(s)?.Commit(canvas, null, false, false);
        }

        if (side)
        {
            arms.Arm(s, false, true).Commit(canvas);
        }

        legs.Leg(s, false, side).Commit(canvas);
        legs.Leg(s, true, false).Commit(canvas);
        legs.Skirt(s)?.Commit(canvas);
        tops.Torso(s).Commit(canvas);
        details.Neckwear(s)?.Commit(canvas);
        props.Paint(s)?.Commit(canvas, null, pose.Prop == Prop.Lute, pose.Prop == Prop.Lute);
        bool over = pose.ArmOver;

        if (back)
        {
            hair.Behind(s)?.Commit(canvas, palette.Hair.Line);
        }

        if (!over)
        {
            PaintArms(canvas, s, side);
        }

        props.Over(s)?.Commit(canvas, null, false, false);

        face.Head(s).Commit(canvas, null, false);
        details.Beard(s)?.Commit(canvas, null, false, false);
        hair.Over(s)?.Commit(canvas, palette.Hair.Line);
        details.Face(s)?.Commit(canvas, null, false, false);
        s.Compact(details.Headwear(s))?.Commit(canvas, null, false, true);

        if (over)
        {
            PaintArms(canvas, s, side);
        }

        if (pose.Mode is BodyMode.Soaking or BodyMode.Swimming)
        {
            Submerge(canvas, s.TorsoTop + 4);

            if (pose.Mode == BodyMode.Swimming && pose.Phase % 2 == 1)
            {
                Splash(canvas, s);
            }
        }

        (_, (float hx, float hy)) = arms.Points(s, true);
        (float tx, float ty) = arms.Project(view, pose.ToolDir, arms.Sign(view, true));
        float alpha = MathF.Abs(tx) + MathF.Abs(ty) < 0.01f ? 45f : MathF.Atan2(tx, -ty) * 180f / MathF.PI;

        (Pixmap? prop, (float X, float Y) tip) = tool is not null && pose.ToolVisible && tools.Has(tool) ? HeldTool(s, canvas, tool, hx, hy) : default;
        return new FigureFrame(canvas, s.HeadX + (side ? 5 : 6), s.HeadY, (int)MathF.Floor(hx), (int)MathF.Floor(hy - 0.6f), alpha, prop, tip);
    }

    private (Pixmap Cell, (float X, float Y) Tip) HeldTool(Scene s, Pixmap canvas, string tool, float hx, float hy)
    {
        Pixmap cell = new(tools.CellWidth, tools.CellHeight);
        (float tx, float ty) = arms.Project(s.View, s.Pose.ToolDir, arms.Sign(s.View, true));
        Vec3 d = s.Pose.ToolDir;
        float full = MathF.Sqrt((d.F * d.F) + (d.U * d.U) + (s.View == Facing.Side ? 0f : d.S * d.S));
        float reach = full < 0.01f ? 0.45f : MathF.Sqrt((tx * tx) + (ty * ty)) / full;
        (float X, float Y) tip = tools.Paint(s, tool, (hx, hy), (tx, ty), reach, cell);

        if (!s.Pose.ToolBehind)
        {
            int fx = (int)MathF.Floor(hx - 0.5f);
            int fy = (int)MathF.Floor(hy - 0.5f);

            for (int y = fy; y <= fy + 1; y++)
            {
                for (int x = fx; x <= fx + 1; x++)
                {
                    Rgba fist = canvas.Get(x, y);

                    if (!fist.IsClear)
                    {
                        cell.Set(x + tools.Margin, y + tools.Margin, fist);
                    }
                }
            }
        }

        return (cell, tip);
    }

    private void PaintArms(Pixmap canvas, Scene s, bool side)
    {
        if (!side)
        {
            arms.Arm(s, false, false).Commit(canvas);
        }

        arms.Arm(s, true, false).Commit(canvas);
    }

    private void Splash(Pixmap canvas, Scene s)
    {
        Rgba foam = new(226, 246, 255);

        foreach (bool right in new[] { true, false })
        {
            (_, (float hx, float hy)) = arms.Points(s, right);
            int x = (int)MathF.Floor(hx);
            int y = Math.Min(s.TorsoTop + 2, (int)MathF.Floor(hy));

            foreach ((int dx, int dy) in new[] { (-1, 0), (2, 0), (0, -1) })
            {
                if (canvas.Get(x + dx, y + dy).IsClear)
                {
                    canvas.Set(x + dx, y + dy, foam);
                }
            }
        }
    }

    private static void Submerge(Pixmap canvas, int waterRow)
    {
        Rgba water = new(70, 120, 170);

        for (int y = waterRow; y < canvas.Height; y++)
        {
            for (int x = 0; x < canvas.Width; x++)
            {
                canvas.Set(x, y, Rgba.Clear);
            }
        }

        for (int x = 0; x < canvas.Width; x++)
        {
            Rgba c = canvas.Get(x, waterRow - 1);

            if (!c.IsClear)
            {
                canvas.Set(x, waterRow - 1, Rgba.Mix(c, water, 0.4f));
            }
        }
    }
}
