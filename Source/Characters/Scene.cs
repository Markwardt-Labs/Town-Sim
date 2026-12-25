namespace Markwardt.TownSim;

/// <summary>Everything the part painters need to know about one frame of one view: the body's measurements, the colours, the pose, and where the pose puts the head, torso and hips on the canvas.</summary>
internal sealed class Scene
{
    /// <summary>Builds the scene of one frame.</summary>
    /// <param name="appearance">Who is drawn.</param>
    /// <param name="rig">Their body.</param>
    /// <param name="palette">Their colours.</param>
    /// <param name="pose">The posture.</param>
    /// <param name="view">The view.</param>
    /// <param name="heads">The head shapes.</param>
    /// <param name="turned">Whether a profile is the one facing left, painted facing right and then turned around.</param>
    public Scene(Appearance appearance, Rig rig, Palette palette, Pose pose, Facing view, HeadBook heads, bool turned = false)
    {
        Turned = turned && view == Facing.Side;
        Heads = heads;
        Head = heads.For(rig.Head);
        Appearance = appearance;
        OutfitVariant clothes = appearance.Clothes;
        Clothes = appearance.Wrapped && clothes.Neck == Neckwear.None ? clothes with { Neck = Neckwear.Muffler } : clothes;
        Hairdo = appearance.HairShown;
        Helmet = appearance.Helmeted;
        HeadCover = Helmeted ? HeadCover.None : appearance.HeadCover;
        Rig = rig;
        Palette = palette;
        pose = view == Facing.Back ? pose.FromBehind ?? pose : pose;
        Pose = pose;
        View = view;
        Crouch = (int)MathF.Round((view == Facing.Side ? pose.ProfileCrouch : null) ?? pose.Crouch);
        Crouch = pose.Gait && pose.Mode != BodyMode.Sitting ? Math.Min(Crouch, 0) : Crouch;
        float depth = view switch { Facing.Front => 0.5f, Facing.Back => -0.5f, _ => 0f };
        // A profile's legs are longer than a front view's. A sitter's hips stay on the seat, so there the upper body comes down instead.
        int rise = view == Facing.Side ? rig.ProfileRise : 0;
        bool seated = pose.Mode == BodyMode.Sitting;
        Dy = Crouch + (int)MathF.Round(depth * pose.Lean) + (seated ? rise : 0);
        TorsoTop = rig.ShoulderY + Dy;
        TorsoRows = rig.TorsoRows - rise;
        HipRow = rig.HipY + Crouch - (seated ? 0 : rise);
        float lean = pose.ProfileLean ?? pose.Lean;
        Lean = view == Facing.Side ? (int)MathF.Round(lean) : 0;
        HeadX = view == Facing.Side ? Math.Clamp((int)MathF.Round(lean + pose.HeadF), -2, 2) : 0;
        HeadY = rig.HeadTop + Dy - (int)MathF.Round(pose.HeadU);
    }

    /// <summary>Gets who is drawn.</summary>
    public Appearance Appearance { get; }

    /// <summary>Gets what is worn below the neck, with a muffler added for a villager wrapped up against the snow.</summary>
    public OutfitVariant Clothes { get; }

    /// <summary>Gets the way the hair is drawn: as it is worn, without what the rules say is hidden.</summary>
    public HairVariant Hairdo { get; }

    /// <summary>Gets the helmet worn and how.</summary>
    public HelmetVariant Helmet { get; }

    /// <summary>Gets a value indicating whether a helmet is worn, which hides the hair and what is worn in it.</summary>
    public bool Helmeted => Helmet.Style != HelmetStyle.None;

    /// <summary>Gets how much of the head a hat covers, which the hair gives way to; nothing under a helmet, which takes the place of both.</summary>
    public HeadCover HeadCover { get; }

    /// <summary>Gets the last row, counted from <see cref="HeadY" />, down to which a hat lies on the head, so that no hair shows there but what lies on the skull: the top row of the skull under a hat on the crown, two rows lower under one pulled down to the brow, and every row under what takes all of the hair in. It lies above the whole picture when no hat covers the head.</summary>
    public int CoveredTo => HeadCover switch
    {
        HeadCover.Crown => Head.Top,
        HeadCover.Brow => Head.Top + 2,
        HeadCover.Whole => 32,
        _ => -64,
    };

    /// <summary>Gets the last row, counted from <see cref="HeadY" />, down to which a hat presses the hair in to the head: the brow under any hat, since what stands out beside the head higher than that would stand out beside the hat. It lies above the whole picture when no hat covers the head.</summary>
    public int PressedTo => HeadCover == HeadCover.None ? -64 : Math.Max(CoveredTo, Head.Top + 2);

    /// <summary>Gets a value indicating whether the helmet closes over the whole face, which hides the face, the facial hair and the eyes.</summary>
    public bool FaceCovered => Helmeted && Appearance.Helm.CoversFace && Helmet.Face != HelmetFace.Raised;

    /// <summary>Gets which of the wearer's eyes their hair hangs over, as it is worn.</summary>
    public EyeCover Covered => Hairdo.Mirrored ? Hairdo.Cover switch { EyeCover.Left => EyeCover.Right, EyeCover.Right => EyeCover.Left, _ => EyeCover.None } : Hairdo.Cover;

    /// <summary>Gets their body.</summary>
    public Rig Rig { get; }

    /// <summary>Gets their colours.</summary>
    public Palette Palette { get; }

    /// <summary>Gets the posture.</summary>
    public Pose Pose { get; }

    /// <summary>Gets the view.</summary>
    public Facing View { get; }

    /// <summary>Gets the direction the held tool's business end is shown pointing in this view.</summary>
    public Vec3 ToolDir => View == Facing.Front ? Pose.FrontTool ?? Pose.ToolDir : Pose.ToolDir;

    /// <summary>Gets a value indicating whether this is the profile facing left, which shows the character's left side and is painted facing right before it is turned around.</summary>
    public bool Turned { get; }

    /// <summary>Gets how many rows the hips are lowered.</summary>
    public int Crouch { get; }

    /// <summary>Gets how many rows everything above the hips is lowered.</summary>
    public int Dy { get; }

    /// <summary>Gets the first row of the torso.</summary>
    public int TorsoTop { get; }

    /// <summary>Gets the last row of the torso.</summary>
    public int HipRow { get; }

    /// <summary>Gets the number of torso rows drawn in this view.</summary>
    public int TorsoRows { get; }

    /// <summary>Gets how far the top of the torso leans forward in profile, in pixels.</summary>
    public int Lean { get; }

    /// <summary>Gets how far the head's drawings are shifted from where they are designed, which is forward in profile when leaning.</summary>
    public int HeadX { get; }

    /// <summary>Gets the top row of the head.</summary>
    public int HeadY { get; }

    /// <summary>Gets the head shapes.</summary>
    public HeadBook Heads { get; }

    /// <summary>Gets the outline of their head.</summary>
    public HeadArt Head { get; }

    /// <summary>Gets the pixels of the eyebrows, which face the viewer above each eye; none from behind.</summary>
    public IReadOnlyList<(int X, int Y)> Brows
    {
        get
        {
            if (View == Facing.Back)
            {
                return [];
            }

            int y = HeadY + Rig.EyeRow - 1;
            bool side = View == Facing.Side;
            List<(int X, int Y)> pixels = side ? [(HeadX + 8, y), (HeadX + 9, y)] : [(HeadX + 5, y), (HeadX + 6, y), (HeadX + 9, y), (HeadX + 10, y)];

            if (Appearance.Body == BodyType.Feminine)
            {
                pixels.AddRange(side ? [(HeadX + 7, y + 1)] : [(HeadX + 4, y + 1), (HeadX + 11, y + 1)]);
            }

            return pixels;
        }
    }

    /// <summary>Gets how far a torso row is shifted forward in profile by the lean.</summary>
    /// <param name="row">The row, 0 at the top of the torso.</param>
    /// <returns>The shift in pixels.</returns>
    public int Shear(int row)
        => TorsoRows <= 1 ? 0 : (int)MathF.Round(Lean * Math.Max(0, TorsoRows - 1 - row) / (float)(TorsoRows - 1));

    /// <summary>Gets the first column of the cloth of a torso row below the neck: in profile the back is one straight line from the shoulder blades to the hips, wherever the lean puts the chest, so the cloth reaches back to the body's own back.</summary>
    /// <param name="row">The row, 0 at the top of the torso.</param>
    /// <returns>The column.</returns>
    public int BackX(int row)
        => View == Facing.Side && row > 0 ? Math.Min(TorsoSpan(row).X, Rig.Depth(row).Left) : TorsoSpan(row).X;

    /// <summary>Gets the left column of a torso row, and its width.</summary>
    /// <param name="row">The row, 0 at the top of the torso.</param>
    /// <returns>The first column and the width in pixels.</returns>
    public (int X, int Width) TorsoSpan(int row)
    {
        if (View == Facing.Side)
        {
            (int left, int depth) = Rig.Depth(row);

            return (left + Shear(row), depth);
        }

        int width = Rig.Width(row);

        return (8 - (width / 2), width);
    }
}
