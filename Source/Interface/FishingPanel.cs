namespace Markwardt.TownSim;

/// <summary>Shows and plays the reeling contest.</summary>
internal sealed partial class FishingPanel : Control
{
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
        DrawRect(new Rect2(origin - new Vector2(6, 16), new Vector2(40, height + 32)), new Color(0.24f, 0.16f, 0.12f, 0.95f));
        DrawRect(new Rect2(origin, new Vector2(18, height)), new Color(0.2f, 0.45f, 0.7f));
        DrawRect(new Rect2(origin + new Vector2(0, height * (1 - game.Bar - game.BarSize)), new Vector2(18, height * game.BarSize)), new Color(0.5f, 0.85f, 0.35f, 0.85f));
        float fish = origin.Y + (height * (1 - game.Fish));
        DrawCircle(new Vector2(origin.X + 9, fish), 4, new Color(1, 0.65f, 0.25f));
        DrawColoredPolygon([new Vector2(origin.X + 11, fish), new Vector2(origin.X + 17, fish - 4), new Vector2(origin.X + 17, fish + 4)], new Color(1, 0.65f, 0.25f));
        DrawRect(new Rect2(origin + new Vector2(22, 0), new Vector2(6, height)), new Color(0.1f, 0.07f, 0.07f));
        DrawRect(new Rect2(origin + new Vector2(22, height * (1 - game.Progress)), new Vector2(6, height * game.Progress)), Colors.Gold);
        DrawString(GetThemeDefaultFont(), origin + new Vector2(-30, height + 12), "Hold Space or X to reel", HorizontalAlignment.Center, 80, 7);
        DrawString(GetThemeDefaultFont(), origin + new Vector2(-30, -5), grace > 0 ? "A bite!" : "", HorizontalAlignment.Center, 80, 8, Colors.Yellow);
    }
}
