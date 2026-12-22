namespace Markwardt.TownSim;

/// <summary>Tests of choosing where a construction goes on the screen, and of the fenced area and sign it leaves.</summary>
internal sealed class PlacementScreenTests(Node testScene) : TestClass(testScene)
{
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

    /// <summary>While a place is chosen the area is held in front of the farmer, red where something is in the way, and the interact key puts it down only where it is free.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePlaceIsChosenInFrontOfTheFarmer()
    {
        TestGame game = new();
        game.Arrive("rowan", "marigold");
        Cell at = screens.Settlement.Suggest(game.Context, "greenhouse")!.Value;
        ProjectInfo project = screens.Catalog.Projects.Single(known => known.Id == "greenhouse");
        game.Stand(game.Player, new Cell(at.X + (project.AreaWidth / 2), at.Y + project.AreaHeight));
        game.Player.Facing = Direction.Up;
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Place, Player = game.Player.Id, Map = game.Player.Map, Text = "greenhouse" });
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);
        PlacementOverlay overlay = screen.All<PlacementOverlay>().Single();

        overlay.Visible.ShouldBeTrue();

        screen._UnhandledInput(new InputEventAction { Action = "interact", Pressed = true });
        PlayerCommand begin = session.Sent.Single(command => command.Kind == CommandKind.Begin);
        begin.Text.ShouldBe("greenhouse");
        begin.Other.ShouldBe(1);
        (begin.X, begin.Y).ShouldBe((at.X, at.Y));
        await TestScene.Frames(2);
        overlay.Visible.ShouldBeFalse("the place is chosen");

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>With the ground just ahead taken, the area starts on free ground close by, so it can be put down at once.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheAreaStartsOnFreeGround()
    {
        TestGame game = new();
        game.Arrive("rowan", "marigold");
        Cell at = screens.Settlement.Suggest(game.Context, "greenhouse")!.Value;
        ProjectInfo project = screens.Catalog.Projects.Single(known => known.Id == "greenhouse");
        game.Stand(game.Player, new Cell(at.X + (project.AreaWidth / 2), at.Y + project.AreaHeight));
        game.Player.Facing = Direction.Up;
        game.Farm.Objects[game.Farm.Index(at)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Place, Player = game.Player.Id, Map = game.Player.Map, Text = "greenhouse" });
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);

        screen._UnhandledInput(new InputEventAction { Action = "interact", Pressed = true });

        PlayerCommand begin = session.Sent.Single(command => command.Kind == CommandKind.Begin);
        screens.Settlement.Layout(game.Context, "greenhouse", new Cell((int)begin.X, (int)begin.Y))!.Valid.ShouldBeTrue();

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>With the mouse in use the area is held centered on the tile under it, wherever the farmer faces.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePlaceFollowsTheMouse()
    {
        TestGame game = new();
        game.Arrive("rowan", "marigold");
        Cell at = screens.Settlement.Suggest(game.Context, "greenhouse")!.Value;
        ProjectInfo project = screens.Catalog.Projects.Single(known => known.Id == "greenhouse");
        game.Stand(game.Player, new Cell(at.X + (project.AreaWidth / 2), at.Y + project.AreaHeight + 5));
        game.Player.Facing = Direction.Down;
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Place, Player = game.Player.Id, Map = game.Player.Map, Text = "greenhouse" });
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);
        WorldView world = screen.All<WorldView>().Single();
        Vector2 center = new((at.X + (project.AreaWidth / 2) + 0.5f) * 16, (at.Y + (project.AreaHeight / 2) + 0.5f) * 16);

        screen._Input(new InputEventMouseMotion { Position = center - world.Corner });
        await TestScene.Frames(2);
        screen._UnhandledInput(new InputEventAction { Action = "interact", Pressed = true });

        PlayerCommand begin = session.Sent.Single(command => command.Kind == CommandKind.Begin);
        (begin.X, begin.Y).ShouldBe((at.X, at.Y));

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Ground that is not free is not put down on, and the escape key gives the choosing up.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task BlockedGroundCannotBeChosenAndEscapeCancels()
    {
        TestGame game = new();
        game.Arrive("rowan", "marigold");
        Cell at = screens.Settlement.Suggest(game.Context, "greenhouse")!.Value;
        ProjectInfo project = screens.Catalog.Projects.Single(known => known.Id == "greenhouse");
        game.Farm.Objects[game.Farm.Index(at)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        game.Stand(game.Player, new Cell(at.X + (project.AreaWidth / 2), at.Y + project.AreaHeight));
        game.Player.Facing = Direction.Up;
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Place, Player = game.Player.Id, Map = game.Player.Map, Text = "greenhouse" });
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);

        WorldView world = screen.All<WorldView>().Single();
        screen._Input(new InputEventMouseMotion { Position = (new Vector2(at.X + (project.AreaWidth / 2) + 0.5f, at.Y + (project.AreaHeight / 2) + 0.5f) * 16) - world.Corner });
        await TestScene.Frames(2);

        screen._UnhandledInput(new InputEventAction { Action = "interact", Pressed = true });
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Begin);
        screen.Words().ShouldContain("That ground is not free.");

        screen._UnhandledInput(new InputEventAction { Action = "menu_close", Pressed = true });
        session.Sent.Last().Kind.ShouldBe(CommandKind.Plan);
        session.Sent.Last().Text.ShouldBeEmpty();
        screen.All<PlacementOverlay>().Single().Visible.ShouldBeFalse();

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Gone indoors, where no area is shown, the interact key does what it always does.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task IndoorsTheKeysAreNotTakenByThePlacement()
    {
        TestGame game = new();
        game.Stand(game.Player, new Cell(2, 3), "home");
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Place, Player = game.Player.Id, Map = game.Player.Map, Text = "greenhouse" });
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);

        screen._UnhandledInput(new InputEventAction { Action = "interact", Pressed = true });

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Interact);

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A home's sign and a supply box that are faced are answered before a fire beside the farmer.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ASignOrSupplyBoxFacedComesBeforeAFireBeside()
    {
        TestGame game = new();
        screens.Settlement.Begin(game.Context, "home_1").ShouldBeTrue();
        SiteState site = game.World.Sites["home_1"];
        Cell sign = new(site.X, site.Y);
        Cell stand = new(sign.X, sign.Y + 1);
        game.Clear(game.Farm, stand, 1);
        game.Farm.Objects[game.Farm.Index(new Cell(stand.X + 1, stand.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        game.Stand(game.Player, stand);
        game.Player.Facing = Direction.Up;
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);

        screen.Offered.ShouldBe("E: Look at the sign");

        game.Farm.Buildings.RemoveAll(building => building.Id == "site_home_1");
        game.Farm.Objects[game.Farm.Index(sign)] = new MapObject { Kind = ObjectKind.Supplies, Item = "supply_box", Text = "rowan", Health = 1 };
        await TestScene.Frames(3);

        screen.Offered.ShouldBe("E: Look in the supply box");

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A started construction is drawn with a fence round its area and the sign in the middle of the front.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AStartedConstructionIsFencedOff()
    {
        TestGame game = new();
        game.Arrive("rowan", "marigold");
        screens.Settlement.Begin(game.Context, "greenhouse");
        Footprint area = new(game.World.Sites["greenhouse"].X, game.World.Sites["greenhouse"].Y, game.World.Sites["greenhouse"].Width, game.World.Sites["greenhouse"].Height);
        game.Stand(game.Player, new Cell(area.Sign.X, area.Sign.Y + 3));
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames(3);
        int perimeter = (2 * (area.Width + area.Height)) - 4 - 1;

        HashSet<Texture2D> fences = [.. Enumerable.Range(0, 16).Select(mask => screens.Art.Get("fence_" + mask))];

        screen.All<Sprite2D>().Count(sprite => sprite.Texture is { } texture && fences.Contains(texture)).ShouldBeGreaterThanOrEqualTo(perimeter);
        screen.All<Sprite2D>().Count(sprite => sprite.Texture == screens.Art.Get("plot_sign")).ShouldBe(1);

        screen.QueueFree();
        await TestScene.Frames();
    }
}
