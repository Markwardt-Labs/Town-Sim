#if DEBUG
namespace Markwardt.TownSim;

/// <summary>Tests of what moves and changes about a room, the mailbox, the monsters and the bursts of effects.</summary>
internal sealed class PolishTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private WorldView world = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Shows a new game.</summary>
    /// <returns>A task for the frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        game.World.Weather = Weather.Sunny;
        world = new WorldView(screens.Art, screens.Catalog, screens.Characters);
        TestScene.AddChild(world);
        await TestScene.Frames();
    }

    /// <summary>Takes the view down.</summary>
    /// <returns>A task for the frames.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        world.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The windows of a room show the morning, the night, rain and snow, and on a fine afternoon are as painted.</summary>
    [Test]
    public void WindowsLookOutOnTheDay()
    {
        game.Stand(game.Player, new Cell(9, 11), "tavern_room");
        int windows = game.State.Maps["tavern_room"].Furnishings().Count(piece => piece.Sprite == "decor_window");
        windows.ShouldBeGreaterThan(2);

        Show(DayPhase.Morning, Weather.Sunny);
        Seen("window_morning").ShouldBe(windows);

        Show(DayPhase.Evening, Weather.Sunny);
        (Seen("window_evening") + Seen("window_evening_1")).ShouldBe(windows);

        Show(DayPhase.Afternoon, Weather.Storm);
        (Seen("window_rain") + Seen("window_rain_1")).ShouldBe(windows);

        Show(DayPhase.Morning, Weather.Snow);
        (Seen("window_snow") + Seen("window_snow_1")).ShouldBe(windows);

        Show(DayPhase.Afternoon, Weather.Sunny);
        string[] outside = ["window_morning", "window_evening", "window_evening_1", "window_rain", "window_rain_1", "window_snow", "window_snow_1"];
        outside.Sum(Seen).ShouldBe(0);
    }

    /// <summary>A flame burns over each sconce, going through its pictures.</summary>
    [Test]
    public void SconcesFlicker()
    {
        game.Stand(game.Player, new Cell(9, 11), "tavern_room");
        int sconces = game.State.Maps["tavern_room"].Furnishings().Count(piece => piece.Sprite == "decor_sconce");
        sconces.ShouldBeGreaterThan(0);
        HashSet<string> shown = [];

        for (int step = 0; step < 12; step++)
        {
            world.Refresh(game.State, game.Player.Id, 1, 0.15f);
            string[] frames = ["decor_sconce", "decor_sconce_1", "decor_sconce_2"];
            frames.Sum(Seen).ShouldBe(sconces);
            shown.UnionWith(frames.Where(frame => Seen(frame) > 0));
        }

        shown.Count.ShouldBeGreaterThan(1);
    }

    /// <summary>The flag of the mailbox is up only while there is a letter for this player to read.</summary>
    [Test]
    public void TheMailboxFlagStandsForUnreadMail()
    {
        game.Stand(game.Player, TestAt.Of("settlement", 18, 18));
        game.World.Letters.Clear();
        game.World.Letters.Add(new Letter { Id = 900, From = "a neighbor", Text = "Hello.", To = "somebody else" });

        Show(DayPhase.Morning, Weather.Sunny);
        (Seen("mailbox"), Seen("mailbox_empty")).ShouldBe((0, 1));

        game.World.Letters.Add(new Letter { Id = 901, From = "a neighbor", Text = "Hello." });
        Show(DayPhase.Morning, Weather.Sunny);
        (Seen("mailbox"), Seen("mailbox_empty")).ShouldBe((1, 0));
    }

    /// <summary>A blow opens and flies apart, and a fallen monster goes up in a puff.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EffectsGoThroughTheirPictures()
    {
        game.Stand(game.Player, new Cell(18, 18));
        Show(DayPhase.Morning, Weather.Sunny);

        foreach ((string name, int pictures) in ((string, int)[])[("hit", 3), ("slash", 3), ("blast", 3), ("defeat", 4), ("levelup", 4)])
        {
            world.Spark(name, 18, 18);
            Effect effect = world.All<Effect>().Last();
            effect.Frames.Count.ShouldBe(pictures, name);
            effect._Process(effect.Life * 0.9f);
            effect.Texture.ShouldBe(effect.Frames[^1], name);
            effect.QueueFree();
            await TestScene.Frames();
        }
    }

    private void Show(DayPhase phase, Weather weather)
    {
        game.State.Phase = phase;
        game.World.Weather = weather;
        world.Refresh(game.State, game.Player.Id, 1, 0.1f);
    }

    private int Seen(string name)
        => world.All<Sprite2D>().Count(sprite => sprite.IsVisibleInTree() && sprite.Texture == screens.Art.Get(name));
}
#endif
