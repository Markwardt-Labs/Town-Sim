namespace Markwardt.TownSim;

/// <summary>Tests of how snow play shows.</summary>
internal sealed class PastimeScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 40, 36);
    private ScreenServices screens = null!;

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
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Gathering is offered over snowy ground, and a snowman shows its hat and offers it back.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task SnowAndSnowmenShow()
    {
        TestGame game = new();
        game.World.Day = 85;
        game.Clear(game.Farm, spot, 4);
        game.Stand(game.Player, new Cell(spot.X - 1, spot.Y));
        game.Player.Facing = Direction.Right;
        game.Hold(game.Player, null);
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();
        screen.Words().ShouldContain("E: Gather snow");

        MapObject figure = new() { Kind = ObjectKind.Figure, Item = "snow_figure", Health = 3, Text = "straw_hat" };
        game.Farm.Objects[game.Farm.Index(spot)] = figure;
        game.Context.Touch(game.Farm, spot);
        session.MapRevision++;
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Words().ShouldContain($"E: Take back the {game.Services.Catalog.Items["straw_hat"].Name.ToLowerInvariant()}");
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.RegionEnabled && sprite.RegionRect.Position == screens.Art.Region("hat_straw_hat").Position && sprite.Visible);

        // A scarecrow wears a lent hat on its bare head, rather than showing it over itself as a pedestal would.
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "scarecrow", Health = 1, Text = "top_hat" };
        game.Context.Touch(game.Farm, spot);
        session.MapRevision++;
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Words().ShouldContain($"E: Take back the {game.Services.Catalog.Items["top_hat"].Name.ToLowerInvariant()}");
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.Texture == screens.Art.Get("scarecrow_bare_snowcap"));
        screen.All<Sprite2D>().Count(sprite => sprite.RegionEnabled && sprite.RegionRect.Position == screens.Art.Region("hat_top_hat").Position).ShouldBe(1);
        screen.All<Sprite2D>().ShouldNotContain(sprite => sprite.Texture == screens.Art.Get("item_top_hat") && sprite.Scale.X < 1);

        screen.QueueFree();
        await TestScene.Frames();
    }
}
