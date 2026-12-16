#if DEBUG
namespace Markwardt.TownSim;

/// <summary>Tests that the prompt on screen says what interacting or using would really do.</summary>
internal sealed class PromptScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 30, 30);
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

    /// <summary>Shows two farmers on cleared ground.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.State.Pets.Clear();
        game.Stand(player, new Cell(spot.X, spot.Y - 1));
        game.Stand(game.State.Players.Values.Last(), TestAt.Of("settlement", 10, 10));
        player.Facing = Direction.Down;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        await Show();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A neighbor on the bank is not offered a talk from a boat, since interacting would only step ashore.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task ABoatOffersOnlyTheBank()
    {
        Cell cell = game.Meet(player, "marigold");
        player.Facing = Direction.Right;
        await Show();
        screen.Words().ShouldContain("E: Talk to Marigold");

        player.Afloat = true;
        await Show();

        screen.Words().ShouldNotContain("Talk to Marigold");
        screen.Words().ShouldContain("E: Step ashore");
        game.Send(player, CommandKind.Interact, cell);
        game.State.Players[player.Id].Conversation.ShouldBeNull();
    }

    /// <summary>A fairy ring is told of from outside, asks for a dance from inside until it has had one, and the foot of a rainbow is offered beside it.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task PassingSightsSayWhatToDo()
    {
        Cell ring = new(spot.X, spot.Y + 1);
        game.Farm.Objects[game.Farm.Index(ring)] = new MapObject { Kind = ObjectKind.FairyRing, Health = 1 };
        game.Stand(player, new Cell(ring.X, ring.Y - 2));
        session.MapRevision++;
        await Show();
        screen.Words().ShouldNotContain("Dance in the ring");

        game.Stand(player, new Cell(ring.X, ring.Y - 1));
        await Show();
        screen.Words().ShouldContain("F5: Dance in the ring");

        player.RingDay = game.World.Day;
        await Show();
        screen.Words().ShouldContain("E: Look at the toadstools");

        game.Farm.Objects[game.Farm.Index(ring)] = new MapObject { Kind = ObjectKind.RainbowEnd, Health = 1 };
        session.MapRevision++;
        await Show();
        screen.Words().ShouldContain("E: Reach into the light");
    }

    /// <summary>Bubbles are offered out of doors and not among the tavern's tables, where the wand does nothing.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task NoBubblesAreOfferedInTheTavern()
    {
        game.Hold(player, "bubble_wand");
        await Show();
        screen.Words().ShouldContain("Space: Blow bubbles");

        MapState tavern = game.Services.Actions.Map(game.Context, "tavern_room");
        game.Stand(player, tavern.Places["spawn"], "tavern_room");
        await Show();

        screen.Words().ShouldNotContain("Blow bubbles");
    }

    /// <summary>A friend on a rug is offered what is held, which is what interacting does, and not a look at the rug.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AFriendOnARugIsOfferedTheStack()
    {
        Lay("woven_rug");
        PlayerState friend = game.State.Players.Values.Last();
        game.Stand(friend, spot);
        game.Hold(player, "wood", 3);
        await Show();

        screen.Words().ShouldContain("E: Give wood to Bo");
        game.Send(player, CommandKind.Interact, spot);
        friend.Inventory.CountOf("wood").ShouldBeGreaterThanOrEqualTo(3);
        player.Held.ShouldBeNull();
    }

    /// <summary>A pet on a chair is reached before the chair, and the prompt says so.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task APetOnAChairIsOfferedFirst()
    {
        Lay("armchair");
        game.Hold(player, null);
        await Show();
        screen.Words().ShouldContain("E: Sit down");

        game.State.Pets.Add(new PetState { Kind = "cat", Name = "Soot", Map = game.Farm.Id, X = spot.X + 0.5f, Y = spot.Y + 0.6f });
        await Show();

        screen.Words().ShouldContain("E: Pet Soot");
        game.Send(player, CommandKind.Interact, spot);
        game.State.Pets[0].Petted.ShouldBeTrue();
        player.Activity.ShouldBe(PlayerActivity.Idle);
    }

    private void Lay(string item)
        => game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = item, Health = 1 };

    private async Task Show()
    {
        session.MapRevision++;
        await TestScene.Frames(5);
    }
}
#endif
