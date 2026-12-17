namespace Markwardt.TownSim;

/// <summary>Smoke test of asking a favor from a talk.</summary>
internal sealed class NeighborScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A talk with a close friend offers their favor until it has been asked.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOffersTheFavorOnce()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Arrive("rowan");
        player.Relationship("rowan").Points = 2000;
        player.Relationship("rowan").Level = 4;
        player.Conversation = new Conversation { Villager = "rowan", Line = "Friend.", Ticket = 1 };
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.05);
        await TestScene.Frames();
        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        panel.Press("Ask a kindness: Spare lumber");
        session.Sent.ShouldContain(command => command.Kind == CommandKind.Kindness && command.Text == "rowan");

        player.Kindnesses["rowan"] = game.World.Day;
        screen._Process(0.05);
        await TestScene.Frames();
        panel.Buttons("Ask a kindness: Spare lumber").ShouldBeEmpty();
        screen.QueueFree();
        await TestScene.Frames();
    }
}
