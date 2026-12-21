namespace Markwardt.TownSim;

/// <summary>Shows and plays the reeling contest.</summary>
internal sealed partial class FishingPanel(IUiKit ui) : Control
{
    private readonly StyleBox plank = ui.Theme.GetStylebox("panel", "Plank");
    private readonly StyleBox well = ui.Theme.GetStylebox("panel", "Well");
    private FishingGame? game;
    private Action<bool, bool>? done;
    private readonly float height = 130;
    private float grace;

    /// <summary>Gets a value indicating whether a fish is being reeled in.</summary>
    public bool IsPlaying => game is not null;

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets or sets a value indicating whether the gauge stands left of the middle, out of the way of a farmer who is right of it, as one is where the camera stops at the edge of a map.</summary>
    public bool Aside { get; set; }

    /// <summary>Gets where the gauge stands.</summary>
    public Rect2 Gauge => new(Origin + new Vector2(-8, -8), new Vector2(42, height + 16));

    /// <summary>Gets the words that say how to reel.</summary>
    public string Instruction => Pad ? "Hold A or X to reel" : "Hold Space or X to reel";

    /// <summary>Gets the contest being played, or null.</summary>
    public FishingGame? Game => game;

    private Vector2 Origin => new((Size.X / 2) + (Aside ? -62 : 36), (Size.Y / 2) - 80);

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>Starts a contest.</summary>
    /// <param name="difficulty">How hard the fish fights.</param>
    /// <param name="chest">Whether a sunken chest came up with the bite.</param>
    /// <param name="finished">Receives whether the fish was landed, and whether the chest was hooked.</param>
    /// <param name="behavior">How the fish moves.</param>
    /// <param name="barBonus">How much larger the rod and tackle make the catch bar, as a fraction.</param>
    /// <param name="lift">How quickly the rod answers.</param>
    public void Start(int difficulty, bool chest, Action<bool, bool> finished, FishBehavior behavior = FishBehavior.Steady, float barBonus = 0, float lift = 1)
    {
        game = new FishingGame(difficulty, Random.Shared.Next(), chest, behavior, barBonus, lift);
        done = finished;
        grace = 0.8f;
        QueueRedraw();
    }

    /// <summary>Drops the contest without an outcome.</summary>
    public void Cancel()
    {
        game = null;
        QueueRedraw();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (game is null)
        {
            return;
        }

        QueueRedraw();

        // A moment to notice the bite before the fight starts.
        grace -= (float)delta;

        if (grace > 0)
        {
            return;
        }

        game.Step((float)delta, Input.IsActionPressed("use_tool") || Input.IsActionPressed("interact"));

        if (game.Landed is { } landed)
        {
            bool looted = game.Looted;
            game = null;
            done?.Invoke(landed, looted);
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (game is null)
        {
            return;
        }

        Vector2 origin = Origin;
        Font font = ui.Theme.DefaultFont;
        int size = ui.Theme.DefaultFontSize;
        float wave = Time.GetTicksMsec() / 1000f;

        DrawStyleBox(plank, Gauge);
        DrawStyleBox(well, new Rect2(origin + new Vector2(-2, -2), new Vector2(22, height + 4)));
        DrawRect(new Rect2(origin, new Vector2(18, height)), new Color(0.2f, 0.45f, 0.72f));
        DrawRect(new Rect2(origin, new Vector2(18, 3)), new Color(0.15f, 0.36f, 0.62f));

        for (int line = 0; line < 14; line++)
        {
            float y = origin.Y + ((((line * 9.5f) + (wave * 5)) % height));
            DrawRect(new Rect2(origin.X + 2 + ((line * 5) % 9), y, 5, 1), new Color(0.5f, 0.76f, 0.95f, 0.55f));
        }

        Rect2 zone = new(origin + new Vector2(0, height * (1 - game.Bar - game.BarSize)), new Vector2(18, height * game.BarSize));
        DrawRect(zone, new Color(0.42f, 0.8f, 0.3f, 0.92f));
        DrawRect(new Rect2(zone.Position, new Vector2(18, 1)), new Color(0.82f, 1, 0.6f));
        DrawRect(new Rect2(zone.Position + new Vector2(0, 1), new Vector2(1, zone.Size.Y - 2)), new Color(0.62f, 0.93f, 0.45f));
        DrawRect(new Rect2(zone.Position + new Vector2(17, 1), new Vector2(1, zone.Size.Y - 2)), new Color(0.22f, 0.55f, 0.2f));
        DrawRect(new Rect2(zone.Position + new Vector2(0, zone.Size.Y - 1), new Vector2(18, 1)), new Color(0.2f, 0.5f, 0.18f));

        float fish = origin.Y + (height * (1 - game.Fish));
        Color dark = new(0.45f, 0.2f, 0.08f);
        Color body = new(1, 0.68f, 0.28f);
        DrawColoredPolygon([new Vector2(origin.X + 10, fish), new Vector2(origin.X + 18, fish - 5), new Vector2(origin.X + 18, fish + 5)], dark);
        DrawColoredPolygon([new Vector2(origin.X + 11.5f, fish), new Vector2(origin.X + 17, fish - 3.5f), new Vector2(origin.X + 17, fish + 3.5f)], body);
        DrawCircle(new Vector2(origin.X + 8, fish), 5.5f, dark);
        DrawCircle(new Vector2(origin.X + 8, fish), 4.5f, body);
        DrawCircle(new Vector2(origin.X + 7, fish - 1.5f), 1.5f, new Color(1, 0.88f, 0.6f));
        DrawRect(new Rect2(origin.X + 4, fish - 1, 1, 1), new Color(0.15f, 0.08f, 0.05f));

        if (game.Chest is { } sunk)
        {
            float y = origin.Y + (height * (1 - sunk));
            Chest(new Vector2(origin.X + 4, y - 5));

            if (game.ChestProgress > 0)
            {
                DrawRect(new Rect2(origin.X + 3, y + 5, 12, 2), new Color(0.15f, 0.08f, 0.05f));
                DrawRect(new Rect2(origin.X + 3, y + 5, 12 * game.ChestProgress, 2), ui.Gold);
            }
        }
        else if (game.Looted)
        {
            // Hooked: it rides at the top of the line until the fish is in.
            Chest(origin + new Vector2(4, -15));
        }

        DrawStyleBox(well, new Rect2(origin + new Vector2(22, -2), new Vector2(8, height + 4)));
        float filled = height * game.Progress;
        DrawRect(new Rect2(origin + new Vector2(24, height - filled), new Vector2(4, filled)), ui.Gold);
        DrawRect(new Rect2(origin + new Vector2(24, height - filled), new Vector2(1, filled)), new Color(1, 0.96f, 0.7f));

        Rect2 hint = new(origin + new Vector2(-43, height + 12), new Vector2(112, 15));
        DrawStyleBox(plank, hint);
        DrawString(font, hint.Position + new Vector2(0, 11), Instruction, HorizontalAlignment.Center, hint.Size.X, size, ui.Light);

        if (grace > 0)
        {
            DrawStringOutline(font, origin + new Vector2(-37, -14), "A bite!", HorizontalAlignment.Center, 100, size, 3, new Color(0.3f, 0.12f, 0.02f));
            DrawString(font, origin + new Vector2(-37, -14), "A bite!", HorizontalAlignment.Center, 100, size, ui.Gold);
        }
    }

    private void Chest(Vector2 at)
    {
        Color dark = new(0.3f, 0.14f, 0.05f);
        DrawRect(new Rect2(at, new Vector2(10, 9)), dark);
        DrawRect(new Rect2(at + new Vector2(1, 1), new Vector2(8, 3)), new Color(0.76f, 0.46f, 0.2f));
        DrawRect(new Rect2(at + new Vector2(1, 5), new Vector2(8, 3)), new Color(0.6f, 0.33f, 0.13f));
        DrawRect(new Rect2(at + new Vector2(1, 4), new Vector2(8, 1)), ui.Gold);
        DrawRect(new Rect2(at + new Vector2(4, 3), new Vector2(2, 3)), new Color(1, 0.93f, 0.6f));
    }
}
