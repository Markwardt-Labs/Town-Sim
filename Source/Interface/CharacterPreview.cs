namespace Markwardt.TownSim;

/// <summary>A character standing and facing the viewer, blinking now and then, at the size they have in the game (one art pixel to one world pixel, over grass), for a screen where someone chooses how they look.</summary>
internal sealed partial class CharacterPreview(ScreenServices services) : Control
{
    private float time;

    /// <summary>Gets or sets how the character looks.</summary>
    public Appearance Look { get; set; } = Appearances.Plain;

    /// <summary>Gets or sets the colour, as a hex code, the clothes are dyed, or null as they came.</summary>
    public string? Dye { get; set; }

    /// <summary>Gets the frame of the idle animation being shown.</summary>
    public int Frame { get; private set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(80, 48);
        TextureFilter = TextureFilterEnum.Nearest;
        MouseFilter = MouseFilterEnum.Ignore;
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
        Texture2D strip = services.Characters.Strip(Look, "idle", out CharacterStrip data, Dye);
        Frame = (int)(time * data.Info.Fps) % data.Frames;

        Vector2 origin = new(MathF.Floor((Size.X - 16) / 2), MathF.Floor((Size.Y - 32) / 2));
        Ground();
        DrawSetTransform(origin + new Vector2(8, 30.5f), 0, new Vector2(1, 0.3f));
        DrawCircle(Vector2.Zero, 6.5f, new Color(0, 0, 0, 0.28f));
        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        DrawTextureRectRegion(strip, new Rect2(origin, new Vector2(16, 32)), new Rect2(Frame * 16, (int)Direction.Down * 32, 16, 32));
    }

    private void Ground()
    {
        if (!services.Art.Has("grass0"))
        {
            return;
        }

        Texture2D tile = services.Art.Get("grass0");

        for (int y = 0; y < Size.Y; y += 16)
        {
            for (int x = 0; x < Size.X; x += 16)
            {
                DrawTexture(tile, new Vector2(x, y));
            }
        }
    }
}
