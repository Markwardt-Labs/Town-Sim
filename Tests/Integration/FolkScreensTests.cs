namespace Markwardt.TownSim;

/// <summary>Smoke tests of the talk offering what shop hours, occasions and neighbors' news ask of it.</summary>
internal sealed class FolkScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A shut shop's keeper offers no wares, only a plain "Closed", and one who is open offers them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AShutShopOffersNoWares()
    {
        (TestGame game, FakeSession session, GameScreen screen) = await Open("marigold");
        DialoguePanel panel = screen.All<DialoguePanel>().Single();

        panel.Buttons("Browse wares").ShouldNotBeEmpty();
        panel.Buttons("Closed").ShouldBeEmpty();

        game.State.Villagers["marigold"].Closed = true;
        screen._Process(0.05);
        await TestScene.Frames();

        panel.Buttons("Browse wares").ShouldBeEmpty();
        panel.Buttons("Closed").ShouldHaveSingleItem().Disabled.ShouldBeTrue();
        session.Sent.ShouldBeEmpty();
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A neighbor with news offers it, and the choice is sent as a social command.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANeighborOffersTheirNews()
    {
        TestGame game = new();
        game.Arrive("ione");
        game.Services.Gossip.Start(game.Context, "news_star", "ione");
        (_, FakeSession session, GameScreen screen) = await Open("ione", game);
        DialoguePanel panel = screen.All<DialoguePanel>().Single();

        panel.Press("What is the news?");

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Folk && command.Text == "ask");
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A host who has something on offers to take the player along, and one whose occasion was missed offers to tell how it went.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AHostOffersTheOccasion()
    {
        TestGame game = new();
        game.Arrive("cassius");
        game.State.Folk.Occasions.Add(new OccasionState { Id = "campfire_tales", Day = game.World.Day - 1, Host = "cassius" });
        (_, FakeSession session, GameScreen screen) = await Open("cassius", game);
        DialoguePanel panel = screen.All<DialoguePanel>().Single();

        panel.Press("Hear how Campfire tales went");

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Occasion && command.Text == "recap:campfire_tales");
        screen.QueueFree();
        await TestScene.Frames();
    }

    private async Task<(TestGame Game, FakeSession Session, GameScreen Screen)> Open(string villager, TestGame? known = null)
    {
        TestGame game = known ?? new();
        PlayerState player = game.Player;
        game.Arrive(villager);
        player.Relationship(villager).Points = 600;
        player.Relationship(villager).Level = 2;
        player.Conversation = new Conversation { Villager = villager, Line = "Hello.", Ticket = 1 };
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.05);
        await TestScene.Frames();
        return (game, session, screen);
    }
}
