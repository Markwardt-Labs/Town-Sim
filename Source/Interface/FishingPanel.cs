namespace Markwardt.TownSim;

/// <summary>Shows and plays the reeling contest.</summary>
internal sealed partial class FishingPanel(IUiKit ui) : Control
{
    private readonly StyleBox plank = ui.Theme.GetStylebox("panel", "Plank");
    private readonly StyleBox well = ui.Theme.GetStylebox("panel", "Well");
    private FishingGame? game;
    private Action<bool>? done;
    private float grace;

    /// <summary>Gets a value indicating whether a fish is being reeled in.</summary>
    public bool IsPlaying => game is not null;

    /// <summary>Gets the contest being played, or null.</summary>
    public FishingGame? Game => game;

    /// <inheritdoc />
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
    }

    /// <summary>Starts a contest.</summary>
    /// <param name="difficulty">How hard the fish fights.</param>
    /// <param name="finished">Receives whether it was landed.</param>
    public void Start(int difficulty, Action<bool> finished)
    {
        game = new FishingGame(difficulty, Random.Shared.Next());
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
            game = null;
            done?.Invoke(landed);
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (game is null)
        {
            return;
        }

        Vector2 origin = new((Size.X / 2) + 36, (Size.Y / 2) - 80);
        float height = 130;
        Font font = GetThemeDefaultFont();
        float wave = Time.GetTicksMsec() / 1000f;

        DrawStyleBox(plank, new Rect2(origin + new Vector2(-8, -8), new Vector2(42, height + 16)));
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

        DrawStyleBox(well, new Rect2(origin + new Vector2(22, -2), new Vector2(8, height + 4)));
        float filled = height * game.Progress;
        DrawRect(new Rect2(origin + new Vector2(24, height - filled), new Vector2(4, filled)), ui.Gold);
        DrawRect(new Rect2(origin + new Vector2(24, height - filled), new Vector2(1, filled)), new Color(1, 0.96f, 0.7f));

        Rect2 hint = new(origin + new Vector2(-37, height + 12), new Vector2(100, 15));
        DrawStyleBox(plank, hint);
        DrawString(font, hint.Position + new Vector2(0, 10.5f), "Hold Space or X to reel", HorizontalAlignment.Center, hint.Size.X, 7, ui.Light);

        if (grace > 0)
        {
            DrawStringOutline(font, origin + new Vector2(-37, -14), "A bite!", HorizontalAlignment.Center, 100, 8, 3, new Color(0.3f, 0.12f, 0.02f));
            DrawString(font, origin + new Vector2(-37, -14), "A bite!", HorizontalAlignment.Center, 100, 8, ui.Gold);
        }
    }
}
