namespace Markwardt.TownSim;

/// <summary>The valley painted behind the title screen and the character creator, with petals drifting over it.</summary>
/// <param name="picture">The painting, larger than the game's window.</param>
internal sealed partial class TitleBackdrop(Texture2D picture) : Control
{
    private readonly Color[] petals = [new("ffe6f0"), new("ffd0e0"), new("fff4c0"), new("fffbe8")];
    private readonly int petalCount = 26;
    private float time;

    /// <summary>Gets where the painting is drawn: whole pixels, centred on the bottom edge and large enough to cover the screen.</summary>
    public Rect2 Area
    {
        get
        {
            Vector2 painted = picture.GetSize();
            float scale = MathF.Max(1, MathF.Ceiling(MathF.Max(Size.X / painted.X, Size.Y / painted.Y)));
            Vector2 size = painted * scale;
            return new Rect2(MathF.Floor((Size.X - size.X) / 2), Size.Y - size.Y, size.X, size.Y);
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        ClipContents = true;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        time += (float)delta;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        DrawTextureRect(picture, Area, false);

        // Each petal falls and sways on a course of its own, worked out from its number so that nothing is kept.
        for (int petal = 0; petal < petalCount; petal++)
        {
            float fall = 9 + (petal * 7 % 11);
            float x = ((petal * 97) + (time * (5 + (petal % 4))) + (MathF.Sin((time * 0.9f) + petal) * 9)) % MathF.Max(1, Size.X);
            float y = ((petal * 53) + (time * fall)) % MathF.Max(1, Size.Y);
            bool turned = MathF.Sin((time * 3) + (petal * 2)) > 0;
            DrawRect(new Rect2(MathF.Floor(x), MathF.Floor(y), turned ? 2 : 1, turned ? 1 : 2), petals[petal % petals.Length]);
        }
    }
}
