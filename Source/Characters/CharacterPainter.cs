namespace Markwardt.TownSim;

/// <summary>Paints characters from an appearance and an animation name, with no engine types: the same input always gives the same pixels.</summary>
internal interface ICharacterPainter
{
    /// <summary>Gets every animation a character has.</summary>
    IReadOnlyList<AnimationInfo> Animations { get; }

    /// <summary>Finds an animation by name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The animation, or null when there is none of that name.</returns>
    AnimationInfo? Find(string name);

    /// <summary>Paints one animation of a character in all four directions.</summary>
    /// <param name="appearance">Who to paint.</param>
    /// <param name="animation">The animation's name; an unknown or undrawn one is painted as idle.</param>
    /// <param name="dye">A hex colour that replaces the top's own, or null.</param>
    /// <returns>The strip.</returns>
    CharacterStrip Paint(Appearance appearance, string animation, string? dye = null);

    /// <summary>Tells how an item's icon is held in a hand.</summary>
    /// <param name="item">The item's identifier.</param>
    /// <returns>Where the hand grips the icon and which way it points.</returns>
    ToolGrip Grip(string item);
}

/// <inheritdoc />
internal sealed class CharacterPainter : ICharacterPainter
{
    private readonly AnimationTable table = new();
    private readonly PoseBook poses = new();
    private readonly FacePainter face = new();
    private readonly HairPainter hair = new();
    private readonly TopPainter tops = new();
    private readonly LegPainter legs = new();
    private readonly DetailPainter details = new();
    private readonly GripTable grips = new();

    /// <inheritdoc />
    public IReadOnlyList<AnimationInfo> Animations => table.All;

    /// <inheritdoc />
    public AnimationInfo? Find(string name)
        => table.Find(name);

    /// <inheritdoc />
    public CharacterStrip Paint(Appearance appearance, string animation, string? dye = null)
    {
        IReadOnlyList<Pose>? frames = poses.Frames(animation);
        AnimationInfo info = frames is null ? table.Find("idle")! : table.Find(animation)!;

        frames ??= poses.Frames("idle")!;

        Figure figure = new(dye, appearance, face, hair, tops, legs, new ArmPainter(tops), details);
        Pixmap sheet = new(info.Frames * 16, 128);
        FrameAnchors[] anchors = new FrameAnchors[4 * info.Frames];

        for (int f = 0; f < info.Frames; f++)
        {
            Pose pose = frames[Math.Min(f, frames.Count - 1)];
            FigureFrame front = figure.Draw(pose, Facing.Front);
            FigureFrame side = figure.Draw(pose, Facing.Side);
            FigureFrame back = figure.Draw(pose, Facing.Back);
            front.Image.CopyTo(sheet, f * 16, 0);
            side.Image.Mirrored().CopyTo(sheet, f * 16, 32);
            side.Image.CopyTo(sheet, f * 16, 64);
            back.Image.CopyTo(sheet, f * 16, 96);
            anchors[((int)Direction.Down * info.Frames) + f] = Anchor(front, pose, false);
            anchors[((int)Direction.Left * info.Frames) + f] = Anchor(side, pose, true);
            anchors[((int)Direction.Right * info.Frames) + f] = Anchor(side, pose, false);
            anchors[((int)Direction.Up * info.Frames) + f] = Anchor(back, pose, false, true);
        }

        return new CharacterStrip { Info = info, Pixels = sheet.Pixels, Anchors = anchors };
    }

    /// <inheritdoc />
    public ToolGrip Grip(string item)
        => grips.Get(item);

    private static FrameAnchors Anchor(FigureFrame frame, Pose pose, bool mirrored, bool fromBehind = false)
    {
        float alpha = mirrored ? -frame.ToolAlpha : frame.ToolAlpha;
        float angle = alpha - 45f;
        angle = ((angle + 540f) % 360f) - 180f;

        return new FrameAnchors(
            mirrored ? 15 - frame.HeadX : frame.HeadX,
            frame.HeadY,
            Math.Clamp(mirrored ? 15 - frame.HandX : frame.HandX, 0, 15),
            Math.Clamp(frame.HandY, 0, 31),
            angle,
            pose.ToolVisible,
            pose.ToolBehind || (fromBehind && (pose.Ahead || (pose.HandR.F >= 2f && pose.ToolDir.F >= 0.7f && pose.ToolDir.U < 0.6f))));
    }
}
