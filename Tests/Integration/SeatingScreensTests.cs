namespace Markwardt.TownSim;

/// <summary>Tests of how sitting, shaking, floating numbers, the dawn and the day's tally look on screen.</summary>
internal sealed class SeatingScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell seat = TestAt.Of("settlement", 30, 30);
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private GameScreen screen = null!;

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
        session = null!;
        player = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a game with a farmer facing an empty patch.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, seat);
        game.Stand(player, new Cell(seat.X, seat.Y - 1));
        player.Facing = Direction.Down;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A seat is offered, the sitter is offered getting up, and a chair's arms are drawn over them until they do.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ASitterIsDrawnInTheirChair()
    {
        foreach (string item in (string[])["armchair", "rocking_chair", "deck_chair", "bench"])
        {
            game.Farm.Objects[game.Farm.Index(seat)] = new MapObject { Kind = ObjectKind.Placed, Item = item, Health = 1 };
            session.MapRevision++;
            await TestScene.Frames(3);
            screen.Offered.ShouldContain("E: Sit down");
            int before = Pictures();

            game.Services.Seating.Sit(game.Context, player, game.Farm, seat).ShouldBeTrue();
            await TestScene.Frames(10);

            screen.Offered.ShouldContain("E: Get up");
            Pictures().ShouldBe(before + (item == "bench" ? 0 : 1), item);
            screen.FindChildren("*", "", true, false).OfType<ActorSprite>().ShouldContain(actor => actor.Animation == "sit");

            game.Services.Seating.Rise(player);
            await TestScene.Frames(3);
            Pictures().ShouldBe(before, item);
        }
    }

    /// <summary>A swing's seat and ropes hang apart from its frame and swing while someone sits there, and hang still again after.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ASwingSwingsUnderItsFrame()
    {
        IArt art = screens.Art;
        int Shown(string sprite)
            => screen.FindChildren("*", "Sprite2D", true, false).OfType<Sprite2D>().Count(picture => picture.Texture == art.Get(sprite));

        game.Farm.Objects[game.Farm.Index(seat)] = new MapObject { Kind = ObjectKind.Placed, Item = "garden_swing", Health = 1 };
        session.MapRevision++;
        await TestScene.Frames(3);
        Shown("garden_swing").ShouldBe(1);

        game.Services.Seating.Sit(game.Context, player, game.Farm, seat).ShouldBeTrue();
        await TestScene.Frames(20);

        Shown("garden_swing").ShouldBe(0);
        Shown("garden_swing_frame").ShouldBe(1);
        Sprite2D hanging = screen.FindChildren("*", "Sprite2D", true, false).OfType<Sprite2D>().Single(picture => picture.Texture == art.Get("garden_swing_seat"));
        hanging.Rotation.ShouldNotBe(0);
        Shown("garden_swing_ropes").ShouldBe(1);

        game.Services.Seating.Rise(player);
        await TestScene.Frames(3);
        Shown("garden_swing").ShouldBe(1);
        Shown("garden_swing_seat").ShouldBe(0);
        Shown("garden_swing_ropes").ShouldBe(0);
    }

    /// <summary>A swing swapped for a hammock, or the other way, while someone is on it is drawn anew.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ASeatSwappedUnderItsSitterIsDrawnAnew()
    {
        IArt art = screens.Art;
        int Shown(string sprite)
            => screen.FindChildren("*", "Sprite2D", true, false).OfType<Sprite2D>().Count(picture => picture.Texture == art.Get(sprite));

        async Task Put(string item)
        {
            game.Farm.Objects[game.Farm.Index(seat)] = new MapObject { Kind = ObjectKind.Placed, Item = item, Health = 1 };
            session.MapRevision++;
            await TestScene.Frames(3);
        }

        await Put("garden_swing");
        game.Services.Seating.Sit(game.Context, player, game.Farm, seat).ShouldBeTrue();
        await TestScene.Frames(3);

        await Put("hammock");
        Shown("hammock_posts").ShouldBe(1);
        Shown("hammock_edge").ShouldBe(1);
        Shown("garden_swing_ropes").ShouldBe(0);

        await Put("garden_swing");
        Shown("garden_swing_frame").ShouldBe(1);
        Shown("garden_swing_ropes").ShouldBe(1);
        Shown("hammock_edge").ShouldBe(0);
    }

    /// <summary>A hammock is lain in: its cloth hangs apart from its posts, and the one in it is drawn asleep.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AHammockIsLainIn()
    {
        IArt art = screens.Art;
        int Shown(string sprite)
            => screen.FindChildren("*", "Sprite2D", true, false).OfType<Sprite2D>().Count(picture => picture.Texture == art.Get(sprite));

        game.Farm.Objects[game.Farm.Index(seat)] = new MapObject { Kind = ObjectKind.Placed, Item = "hammock", Health = 1 };
        session.MapRevision++;
        await TestScene.Frames(3);
        screen.Offered.ShouldContain("E: Lie in the hammock");

        game.Services.Seating.Sit(game.Context, player, game.Farm, seat).ShouldBeTrue();
        await TestScene.Frames(10);

        Shown("hammock_posts").ShouldBe(1);
        Shown("hammock_bed").ShouldBe(1);
        Shown("hammock_edge").ShouldBe(1);
        screen.FindChildren("*", "", true, false).OfType<ActorSprite>().ShouldContain(actor => actor.Animation == "sleep");

        game.Services.Seating.Rise(player);
        await TestScene.Frames(3);
        Shown("hammock").ShouldBe(1);
        Shown("hammock_bed").ShouldBe(0);
        Shown("hammock_edge").ShouldBe(0);
    }

    /// <summary>A tree faced is offered for shaking until it has been shaken that day.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ATreeIsOfferedForShaking()
    {
        MapObject tree = new() { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        game.Farm.Objects[game.Farm.Index(seat)] = tree;
        session.MapRevision++;
        await TestScene.Frames(3);
        screen.Offered.ShouldContain("E: Shake the tree");

        tree.Yield = game.World.Day;
        await TestScene.Frames(3);
        screen.Offered.ShouldNotContain("E: Shake the tree");
    }

    /// <summary>Numbers rise from blows and meals, and a new day opens with the tally of the last.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task NumbersRiseAndTheDayIsTallied()
    {
        foreach ((string kind, int amount) in ((string, int)[])[("damage", 14), ("harm", 8), ("mend", 25)])
        {
            session.Pending.Add(new SimEvent { Kind = SimEventKind.Effect, Text = kind, Map = game.Farm.Id, X = seat.X, Y = seat.Y, Value = amount });
        }

        await TestScene.Frames(3);
        string words = screen.Words();
        words.ShouldContain("14");
        words.ShouldContain("+25");

        game.World.Count("harvest", 3);
        await TestScene.Frames(3);
        session.Pending.Add(new SimEvent { Kind = SimEventKind.DayStarted, Value = 2, Text = "Day 2 of Spring" });
        await TestScene.Frames(3);

        screen.Words().ShouldContain("Yesterday");
        screen.Words().ShouldContain("3 crops harvested");
        // The new day comes up out of the dark.
        screen.FindChildren("*", "ColorRect", true, false).OfType<ColorRect>().ShouldContain(curtain => curtain.Visible && curtain.Color.A > 0);
    }

    private int Pictures()
        => screen.FindChildren("*", "Sprite2D", true, false).Count(node => !node.IsQueuedForDeletion() && node is Sprite2D { Texture: AtlasTexture, Centered: false });
}
