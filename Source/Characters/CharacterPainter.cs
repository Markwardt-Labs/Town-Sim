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
    /// <param name="dye">A hex colour that replaces the outfit's first colour, or null.</param>
    /// <param name="tool">A tool or weapon held, whose prop is painted on the strip's tool sheet, or null.</param>
    /// <returns>The strip.</returns>
    CharacterStrip Paint(Appearance appearance, string animation, string? dye = null, string? tool = null);

    /// <summary>Paints only the first frame of standing still as seen from the front, which is all a portrait takes of a character. A whole animation costs many times as much.</summary>
    /// <param name="appearance">Who to paint.</param>
    /// <param name="dye">A hex colour that replaces the outfit's first colour, or null.</param>
    /// <returns>The pixels, 16 wide and 32 high: the same as the first cell of the idle strip's.</returns>
    byte[] Front(Appearance appearance, string? dye = null);

    /// <summary>Tells whether a held item is painted as a prop beside the figure rather than shown as its icon.</summary>
    /// <param name="item">The item's identifier.</param>
    /// <returns>True for a tool or weapon with a prop.</returns>
    bool HasProp(string item);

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
    private readonly HeadBook heads = new();
    private readonly FacePainter face = new();
    private readonly HairPainter hair = new();
    private readonly TopPainter tops = new();
    private readonly LegPainter legs = new();
    private readonly DetailPainter details = new();
    private readonly GripTable grips = new();
    private readonly ToolPainter toolPainter = new();

    /// <inheritdoc />
    public IReadOnlyList<AnimationInfo> Animations => table.All;

    /// <inheritdoc />
    public AnimationInfo? Find(string name)
        => table.Find(name);

    /// <inheritdoc />
    public CharacterStrip Paint(Appearance appearance, string animation, string? dye = null, string? tool = null)
    {
        IReadOnlyList<Pose>? frames = poses.Frames(animation);
        AnimationInfo info = frames is null ? table.Find("idle")! : table.Find(animation)!;

        frames ??= poses.Frames("idle")!;

        Figure figure = new(dye, appearance, heads, face, hair, tops, legs, new ArmPainter(tops), details);
        Pixmap sheet = new(info.Frames * CharacterStrip.CellWidth, 128);
        Pixmap bare = new(info.Frames * 16, 128);
        FrameAnchors[] anchors = new FrameAnchors[4 * info.Frames];
        Pixmap? held = toolPainter.Has(tool) ? new Pixmap(info.Frames * toolPainter.CellWidth, 4 * toolPainter.CellHeight) : null;
        (float X, float Y)[]? tips = held is null ? null : new (float X, float Y)[4 * info.Frames];

        for (int f = 0; f < info.Frames; f++)
        {
            Pose pose = frames[Math.Min(f, frames.Count - 1)];
            FigureFrame front = figure.Draw(pose, Facing.Front, held is null ? null : tool);
            FigureFrame side = figure.Draw(pose, Facing.Side, held is null ? null : tool);
            // Facing left is facing right turned around, but for hair, a hair accessory or clothes that differ from side to side, which show their other side.
            FigureFrame left = (appearance.Helmet == 0 && (hair.Sided(appearance) || details.Sided(appearance))) || tops.Sided(appearance) ? figure.Draw(pose, Facing.Side, held is null ? null : tool, true) : side;
            FigureFrame back = figure.Draw(pose, Facing.Back, held is null ? null : tool);
            front.Image.CopyTo(sheet, f * CharacterStrip.CellWidth, 0);
            left.Image.Mirrored().CopyTo(sheet, f * CharacterStrip.CellWidth, 32);
            side.Image.CopyTo(sheet, f * CharacterStrip.CellWidth, 64);
            back.Image.CopyTo(sheet, f * CharacterStrip.CellWidth, 96);
            front.Image.Cropped(CharacterStrip.Margin, 16).CopyTo(bare, f * 16, 0);
            left.Image.Mirrored().Cropped(CharacterStrip.Margin, 16).CopyTo(bare, f * 16, 32);
            side.Image.Cropped(CharacterStrip.Margin, 16).CopyTo(bare, f * 16, 64);
            back.Image.Cropped(CharacterStrip.Margin, 16).CopyTo(bare, f * 16, 96);
            int cw = toolPainter.CellWidth;
            int ch = toolPainter.CellHeight;
            front.Tool?.CopyTo(held!, f * cw, 0);
            left.Tool?.Mirrored().CopyTo(held!, f * cw, ch);
            side.Tool?.CopyTo(held!, f * cw, 2 * ch);
            back.Tool?.CopyTo(held!, f * cw, 3 * ch);
            anchors[((int)Direction.Down * info.Frames) + f] = Anchor(front, pose, false);
            anchors[((int)Direction.Left * info.Frames) + f] = Anchor(left, pose, true);
            anchors[((int)Direction.Right * info.Frames) + f] = Anchor(side, pose, false);
            anchors[((int)Direction.Up * info.Frames) + f] = Anchor(back, pose.FromBehind ?? pose, false, true);

            if (tips is not null)
            {
                tips[((int)Direction.Down * info.Frames) + f] = front.Tip;
                tips[((int)Direction.Left * info.Frames) + f] = (cw - left.Tip.X, left.Tip.Y);
                tips[((int)Direction.Right * info.Frames) + f] = side.Tip;
                tips[((int)Direction.Up * info.Frames) + f] = back.Tip;
            }
        }

        return new CharacterStrip { Info = info, Pixels = bare.Pixels, Wide = sheet.Pixels, Tools = held?.Pixels, Tips = tips, ToolWidth = toolPainter.CellWidth, ToolHeight = toolPainter.CellHeight, Anchors = anchors };
    }

    /// <inheritdoc />
    public byte[] Front(Appearance appearance, string? dye = null)
    {
        Figure figure = new(dye, appearance, heads, face, hair, tops, legs, new ArmPainter(tops), details);
        return figure.Draw(poses.Frames("idle")![0], Facing.Front, null).Image.Cropped(CharacterStrip.Margin, 16).Pixels;
    }

    /// <inheritdoc />
    public ToolGrip Grip(string item)
        => grips.Get(item);

    /// <inheritdoc />
    public bool HasProp(string item)
        => toolPainter.Has(item);

    private static FrameAnchors Anchor(FigureFrame frame, Pose pose, bool mirrored, bool fromBehind = false)
    {
        float alpha = mirrored ? -frame.ToolAlpha : frame.ToolAlpha;
        float angle = alpha - 45f;
        angle = ((angle + 540f) % 360f) - 180f;

        return new FrameAnchors(
            mirrored ? 16 - frame.HeadX : frame.HeadX,
            frame.HeadY,
            Math.Clamp(mirrored ? 15 - frame.HandX : frame.HandX, 0, 15),
            Math.Clamp(frame.HandY, 0, 31),
            angle,
            pose.ToolVisible,
            pose.ToolBehind || (fromBehind && (pose.Ahead || (pose.HandR.F >= 2f && pose.ToolDir.F >= 0.7f && pose.ToolDir.U < 0.6f))));
    }
}
