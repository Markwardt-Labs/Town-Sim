namespace Markwardt.TownSim;

/// <summary>A character standing over grass, facing the viewer unless turned, blinking now and then, at the size they have in the game (one art pixel to one world pixel) or a whole number of times as large, for a screen that shows how someone looks or where they choose it.</summary>
internal sealed partial class CharacterPreview(ScreenServices services) : Control
{
    private readonly float turnSeconds = 1.5f;
    private readonly IReadOnlyList<Direction> turns = [Direction.Down, Direction.Left, Direction.Up, Direction.Right];
    private float time;
    private float held;
    private int turned;

    /// <summary>Gets or sets how the character looks.</summary>
    public Appearance Look { get; set; } = Appearances.Plain;

    /// <summary>Gets or sets the colour, as a hex code, the clothes are dyed, or null as they came.</summary>
    public string? Dye { get; set; }

    /// <summary>Gets or sets a value indicating whether the character turns round by itself, a quarter at a time.</summary>
    public bool Turning { get; set; }

    /// <summary>Gets the way the character faces.</summary>
    public Direction Facing => turns[turned];

    /// <summary>Gets the frame of the idle animation being shown.</summary>
    public int Frame { get; private set; }

    /// <summary>Gets the part of the idle sheet being drawn: the whole cell of the frame, with the margin either side of the figure that an arm or a pose may reach into.</summary>
    public Rect2 Cell { get; private set; }

    /// <summary>Gets how many times as large as in the game the character and the grass are drawn, a whole number so that every art pixel stays a square: 1 beside a page of facts, 2 where a look is chosen, so that a wrist piece, a print or a shoe can be judged.</summary>
    public int Zoom { get; init; } = 1;

    /// <summary>Gets where in the preview the cell is drawn: <see cref="Zoom" /> times its size, on whole pixels.</summary>
    public Rect2 Figure { get; private set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(80, (32 * Zoom) + 16);
        TextureFilter = TextureFilterEnum.Nearest;
        MouseFilter = MouseFilterEnum.Ignore;
        ClipContents = true;
    }

    /// <summary>Turns the character a quarter round, and holds it there for a whole turn's time.</summary>
    /// <param name="by">1 to go on from the front to the left side, the back and the right side, -1 to go the other way.</param>
    public void Rotate(int by)
    {
        turned = (((turned + by) % turns.Count) + turns.Count) % turns.Count;
        held = 0;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        time += (float)delta;

        if (Turning)
        {
            held += (float)delta;

            if (held >= turnSeconds)
            {
                Rotate(1);
            }
        }

        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        Texture2D strip = services.Characters.Strip(Look, "idle", out CharacterStrip data, Dye);
        Frame = (int)(time * data.Info.Fps) % data.Frames;
        Cell = new Rect2(Frame * CharacterStrip.CellWidth, (int)Facing * 32, CharacterStrip.CellWidth, 32);

        Vector2 origin = new(MathF.Floor((Size.X - (16 * Zoom)) / 2), MathF.Floor((Size.Y - (32 * Zoom)) / 2));
        Figure = new Rect2(origin - new Vector2(CharacterStrip.Margin * Zoom, 0), new Vector2(CharacterStrip.CellWidth, 32) * Zoom);
        Ground();
        DrawSetTransform(origin + (new Vector2(8, 30.5f) * Zoom), 0, new Vector2(1, 0.3f) * Zoom);
        DrawCircle(Vector2.Zero, 6.5f, new Color(0, 0, 0, 0.28f));
        DrawSetTransform(Vector2.Zero, 0, Vector2.One);
        DrawTextureRectRegion(strip, Figure, Cell);
    }

    private void Ground()
    {
        if (!services.Art.Has("grass0"))
        {
            return;
        }

        Texture2D tile = services.Art.Get("grass0");
        int side = 16 * Zoom;

        for (int y = 0; y < Size.Y; y += side)
        {
            for (int x = 0; x < Size.X; x += side)
            {
                DrawTextureRect(tile, new Rect2(x, y, side, side), false);
            }
        }
    }
}
