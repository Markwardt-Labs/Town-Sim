#if DEBUG
namespace Markwardt.TownSim;

/// <summary>Tests of what moves and changes about a room, the monsters and the bursts of effects.</summary>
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

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        game = null!;
        world = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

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

    /// <summary>A sign stands on every plot that can be built, and shows once anything has been brought to it; away from the settlement there are none.</summary>
    [Test]
    public void PlotsAreMarkedWithSigns()
    {
        world.Plotter = state => screens.Settlement.Plots(new SimContext(state, screens.Catalog, new Random(1)));
        game.World.Tasks.Add("rowan_well");
        int plots = screens.Settlement.Plots(game.Context).Count(plot => plot.Group == "Buildings");
        plots.ShouldBeGreaterThan(1);

        Show(DayPhase.Morning, Weather.Sunny);
        Seen("plot_sign").ShouldBe(0, "no sign stands until construction is started");

        string[] offered = [.. screens.Settlement.Plots(game.Context).Where(plot => plot.Group == "Buildings").Select(plot => plot.Id)];
        game.World.Sites[offered[0]] = new SiteState();
        game.World.Sites[offered[1]] = new SiteState();
        world.Refresh(game.State, game.Player.Id, 1, 0.6f);
        Seen("plot_sign").ShouldBe(2);
        Seen("plot_sign_1").ShouldBe(0);

        game.World.Sites[offered[0]] = new SiteState { Delivered = { ["stone"] = 5 } };
        world.Refresh(game.State, game.Player.Id, 1, 0.6f);
        Seen("plot_sign").ShouldBe(1);
        Seen("plot_sign_1").ShouldBe(1);

        game.World.Day = 91;
        game.World.Season.ShouldBe(Season.Winter);
        world.Refresh(game.State, game.Player.Id, 1, 0.6f);
        Seen("plot_sign").ShouldBe(0);
        Seen("plot_sign_snowcap").ShouldBe(1);
        Seen("plot_sign_1_snowcap").ShouldBe(1);

        game.World.Day = 1;
        game.Stand(game.Player, new Cell(9, 11), "tavern_room");
        world.Refresh(game.State, game.Player.Id, 1, 0.6f);
        Seen("plot_sign").ShouldBe(0);
        Seen("plot_sign_1").ShouldBe(0);
    }

    /// <summary>A tent's plot and a home upgrade's plot carry signs of their own.</summary>
    [Test]
    public void TentsAndHomesHaveTheirOwnSigns()
    {
        world.Plotter = state => screens.Settlement.Plots(new SimContext(state, screens.Catalog, new Random(1)));
        game.Arrive("rowan");
        game.World.Totals["wood"] = 20;
        game.Fulfil("rowan");
        IReadOnlyList<PlotInfo> plots = screens.Settlement.Plots(game.Context);
        game.Services.Settlement.Begin(game.Context, "upgrade_rowan");
        game.Services.Settlement.Begin(game.Context, plots.First(plot => plot.Group == "Tents").Id);
        Show(DayPhase.Morning, Weather.Sunny);

        Seen("plot_sign_home").ShouldBe(1);
        Seen("plot_sign_tent").ShouldBe(1);
    }

    /// <summary>A neighbor who is hungry or unhappy carries a bubble that says so, a favourite meal gives a heart, and the bubble goes once they are fed.</summary>
    [Test]
    public void HungryNeighborsCarryABubble()
    {
        game.Arrive("rowan", "bram");
        game.State.Villagers["rowan"].Map = game.Player.Map;
        game.State.Villagers["bram"].Map = game.Player.Map;
        Show(DayPhase.Morning, Weather.Sunny);
        Seen("mood_hungry").ShouldBe(0);
        Seen("mood_unhappy").ShouldBe(0);

        game.State.Villagers["rowan"].Mood = "hungry";
        game.State.Villagers["bram"].Mood = "unhappy";
        Show(DayPhase.Morning, Weather.Sunny);
        Seen("mood_hungry").ShouldBe(1);
        Seen("mood_unhappy").ShouldBe(1);

        game.State.Villagers["rowan"].Mood = "delighted";
        Show(DayPhase.Morning, Weather.Sunny);
        Seen("mood_hungry").ShouldBe(0);
        Seen("mood_delighted").ShouldBe(1);

        game.State.Villagers["rowan"].Mood = "playful";
        Show(DayPhase.Morning, Weather.Sunny);
        Seen("mood_playful").ShouldBe(1);

        game.State.Villagers["rowan"].Mood = "content";
        Show(DayPhase.Morning, Weather.Sunny);
        Seen("mood_delighted").ShouldBe(0);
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
