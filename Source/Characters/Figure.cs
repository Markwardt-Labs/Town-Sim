namespace Markwardt.TownSim;

/// <summary>Paints one character in a pose and view, by putting the parts on the canvas in the order that suits the view: in profile the far limbs go behind the torso and the near ones in front, from the front the arms hang over the torso, and from behind hanging arms lie over its edges, while arms reaching for something are beyond it, so the torso covers them.</summary>
internal sealed class Figure
{
    private readonly Appearance appearance;
    private readonly Rig rig;
    private readonly Palette palette;
    private readonly HeadBook heads;
    private readonly FacePainter face;
    private readonly HairPainter hair;
    private readonly TopPainter tops;
    private readonly LegPainter legs;
    private readonly ArmPainter arms;
    private readonly DetailPainter details;
    private readonly HelmetPainter helmets = new();
    private readonly PropPainter props;
    private readonly OverPainter overs = new();
    private readonly ToolPainter tools = new();

    /// <summary>Prepares to paint a character.</summary>
    /// <param name="appearance">Who to paint.</param>
    /// <param name="heads">The head shapes.</param>
    /// <param name="face">The face painter.</param>
    /// <param name="hair">The hair painter.</param>
    /// <param name="tops">The top painter.</param>
    /// <param name="legs">The leg painter.</param>
    /// <param name="arms">The arm painter.</param>
    /// <param name="details">The beard and accessory painter.</param>
    /// <param name="dye">A hex colour that replaces the outfit's first colour, or null.</param>
    public Figure(string? dye, Appearance appearance, HeadBook heads, FacePainter face, HairPainter hair, TopPainter tops, LegPainter legs, ArmPainter arms, DetailPainter details)
    {
        this.appearance = appearance;
        this.heads = heads;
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
    /// <param name="turned">Whether a profile is for facing left, painted facing right to be turned around afterward.</param>
    /// <returns>The picture and its anchors.</returns>
    public FigureFrame Draw(Pose pose, Facing view, string? tool = null, bool turned = false)
    {
        Scene s = new(appearance, rig, palette, pose, view, heads, turned);
        Pixmap canvas = new(CharacterStrip.CellWidth, 32);
        bool side = view == Facing.Side;
        bool back = view == Facing.Back;

        if (!s.Helmeted)
        {
            hair.Behind(s)?.Commit(canvas, null, false);
        }

        if (back)
        {
            // The palette shows only as a corner past the body, which without a line reads as a flat patch.
            props.Behind(s)?.Commit(canvas, null, false, pose.Prop == Prop.Palette);
        }

        // A raised arm goes over the head, except one reaching to the face seen from behind, which the head hides, and a sweep over the head seen in profile, which passes behind it to leave the face clear. Arms that carry always do, or long hair would swallow them.
        bool over = pose.Carry || (pose.ArmOver && !(back && pose.HandR.S < 0f) && !(side && pose.ArmBehindHead));

        if (side)
        {
            arms.Arm(s, false, true).Commit(canvas, null, false);
        }
        else if (back && !over)
        {
            // Seen from behind every arm is on the far side of the body, so the torso covers all but what swings past its edge.
            PaintArms(canvas, s, side, _ => true);
        }

        legs.Leg(s, false, side).Commit(canvas, null, false);
        legs.Leg(s, true, false).Commit(canvas, null, false);
        legs.Skirt(s)?.Commit(canvas);
        tops.Torso(s).Commit(canvas, null, false);
        legs.Leg(s, false, side, true).Commit(canvas, null, false);
        legs.Leg(s, true, false, true).Commit(canvas, null, false);
        overs.Paint(s)?.Commit(canvas);
        details.Neckwear(s)?.Commit(canvas);
        bool solid = pose.Prop is Prop.Lute or Prop.Pan or Prop.Mug or Prop.Palette;
        props.Paint(s)?.Commit(canvas, null, solid, solid);

        if (!over)
        {
            PaintArms(canvas, s, side, _ => !back);
        }

        props.Over(s)?.Commit(canvas, null, false, false);

        face.Head(s).Commit(canvas, null, false);

        if (s.Helmeted)
        {
            if (!s.FaceCovered)
            {
                details.Beard(s)?.Commit(canvas, null, false, false);
                face.Eyes(s)?.Commit(canvas, null, false, false);
            }

            helmets.Paint(s)?.Commit(canvas, null, true, true);
        }
        else
        {
            details.Beard(s)?.Commit(canvas, null, false, false);
            hair.Over(s)?.Commit(canvas, null, false);
            face.Eyes(s)?.Commit(canvas, null, false, false);
            details.Face(s)?.Commit(canvas, null, false, false);
            details.Headwear(s)?.Commit(canvas, null, false, true);
        }

        if (over)
        {
            PaintArms(canvas, s, side, _ => true);
        }

        props.Front(s)?.Commit(canvas, null, false, true, 1f);

        if (pose.Mode == BodyMode.Soaking)
        {
            Submerge(canvas, s.TorsoTop + 4);
        }

        (_, (float hx, float hy)) = arms.Points(s, true);
        (float tx, float ty) = arms.Project(view, pose.ToolDir, arms.Sign(view, true));
        float alpha = MathF.Abs(tx) + MathF.Abs(ty) < 0.01f ? 45f : MathF.Atan2(tx, -ty) * 180f / MathF.PI;

        (Pixmap? prop, (float X, float Y) tip) = tool is not null && pose.ToolVisible && tools.Has(tool) ? HeldTool(s, canvas, tool, hx, hy) : default;
        return new FigureFrame(canvas, s.HeadX + 8, s.HeadY + s.Head.Top, (int)MathF.Floor(hx), (int)MathF.Floor(hy - 0.6f), alpha, prop, tip);
    }

    private (Pixmap Cell, (float X, float Y) Tip) HeldTool(Scene s, Pixmap canvas, string tool, float hx, float hy)
    {
        Pixmap cell = new(tools.CellWidth, tools.CellHeight);
        (float tx, float ty) = arms.Project(s.View, s.Pose.ToolDir, arms.Sign(s.View, true));
        Vec3 d = s.Pose.ToolDir;
        float full = MathF.Sqrt((d.F * d.F) + (d.U * d.U) + (s.View == Facing.Side ? 0f : d.S * d.S));
        float reach = (s.View == Facing.Side ? null : s.Pose.Extend) ?? (full < 0.01f ? 0.45f : MathF.Sqrt((tx * tx) + (ty * ty)) / full);
        (float X, float Y) tip = tools.Paint(s, tool, (hx, hy), (tx, ty), reach, Across(s, tool), cell);

        if (!s.Pose.ToolBehind)
        {
            int fx = (int)MathF.Floor(hx - 0.5f);
            int fy = (int)MathF.Floor(hy - 0.5f);

            for (int y = fy; y <= fy + 1; y++)
            {
                for (int x = fx; x <= fx + 1; x++)
                {
                    Rgba fist = canvas.Get(x + CharacterStrip.Margin, y);

                    if (!fist.IsClear)
                    {
                        cell.Set(x + tools.Margin, y + tools.Margin, fist);
                    }
                }
            }
        }

        return (cell, tip);
    }

    // The head of a pick or an axe lies in the plane of the swing, so from the front or behind its spikes point at the viewer or away, which on the screen is down or up, never across the body as in profile.
    private (float X, float Y)? Across(Scene s, string tool)
    {
        Vec3 d = s.Pose.ToolDir;
        float length = MathF.Sqrt((d.F * d.F) + (d.U * d.U));

        if (s.View == Facing.Side || !tools.Headed(tool) || length < 0.01f)
        {
            return null;
        }

        float shown = MathF.Abs(d.F + (s.View == Facing.Front ? 0.5f : -0.5f) * d.U) / length;
        float foreshort = Math.Max(0.5f, shown);

        return (0f, s.View == Facing.Front ? foreshort : -foreshort);
    }

    // An arm over the torso takes a firm line, to stand out from a shirt or skin of much the same colour. In profile only the near one is painted here.
    private void PaintArms(Pixmap canvas, Scene s, bool side, Func<bool, bool> wanted)
    {
        if (!side && wanted(false))
        {
            arms.Arm(s, false, false).Commit(canvas, null, false, true, 0.85f);
        }

        if (side || wanted(true))
        {
            arms.Arm(s, true, false).Commit(canvas, null, false, true, 0.85f);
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
