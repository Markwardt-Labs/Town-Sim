namespace Markwardt.TownSim;

/// <summary>Tests that what a joined player has open keeps up with what the others do.</summary>
internal sealed class SharedMenuTests(Node testScene) : TestClass(testScene)
{
    private readonly List<PlayerCommand> sent = [];
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private TempFolder folder = null!;
    private FakeNetwork network = null!;
    private HostSession host = null!;
    private ClientSession client = null!;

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
        folder = null!;
        network = null!;
        host = null!;
        client = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Hosts a game and joins it.</summary>
    [Setup]
    public void Setup()
    {
        sent.Clear();
        game = new TestGame();
        game.Simulation.Leave("ada");
        folder = new TempFolder();
        network = new FakeNetwork();
        IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        host = new HostSession(game.Simulation, director, network.Host, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "coop", "Ada", "ada-key");
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
        Pump();
    }

    /// <summary>Closes both.</summary>
    /// <returns>A task for the closing.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        await client.DisposeAsync();
        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>A dish the others' suppers earn the settlement shows on an open craft page.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCraftPageShowsADishNewlyEarned()
    {
        game.Arrive("juniper");

        host.State.World.Lessons["juniper"] = int.MaxValue;

        foreach (PlayerState known in host.State.Players.Values)
        {
            known.Seen.UnionWith(game.Services.Catalog.Items.Keys);
        }

        Pump();
        GameMenu menu = await Show(MenuPage.Craft);
        menu.All<SlotButton>().ShouldNotContain(slot => slot.Name == "hearth_pie");

        host.State.World.Count("supper_renown", 60);
        Pump();
        await Draw(menu);

        menu.All<SlotButton>().ShouldContain(slot => slot.Name == "hearth_pie");
        await Remove(menu);
    }

    /// <summary>A shape another makes out in the sky, and a beacon another lights, show in an open journal.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheJournalShowsWhatAnotherSeesAndLights()
    {
        host.State.World.Cleared.Add("seastair");
        Pump();
        GameMenu menu = await Show(MenuPage.Journal);
        DaydreamInfo shape = game.Services.Catalog.Daydreams[0];
        menu.Words().ShouldContain("lighthouse is dark");
        menu.Words().ShouldNotContain(shape.Name);

        host.State.World.Daydreams.Add(shape.Id);
        Pump();
        await Draw(menu);
        menu.Words().ShouldContain(shape.Name);

        host.State.World.Kindle();
        Pump();
        await Draw(menu);
        menu.Words().ShouldContain("lighthouse burns tonight");
        await Remove(menu);
    }

    /// <summary>A neighbor who gets up from another's table can be asked to a game in a talk already open.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkOffersAGameOnceTheNeighborIsFree()
    {
        game.Arrive("marigold");
        host.State.Matches.Add(new MatchState { Player = "ada", Map = game.Farm.Id, Neighbor = "marigold" });
        host.State.Villagers["marigold"].Map = "overworld";
        host.State.Players["ada"].Map = "overworld";
        host.State.Players["ada"].X = host.State.Villagers["marigold"].X;
        host.State.Players["ada"].Y = host.State.Villagers["marigold"].Y;
        host.State.Players["bo"].Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Ticket = 2 };
        Pump();
        DialoguePanel panel = new(screens, sent.Add);
        TestScene.AddChild(panel);
        await TestScene.Frames();
        panel.Refresh(client.State!, client.State!.Players["bo"]);
        await TestScene.Frames();
        panel.Buttons("Play a table game").ShouldBeEmpty();

        host.Send(new PlayerCommand { Kind = CommandKind.LeaveTable });
        Pump();
        client.State.Matches.ShouldBeEmpty();
        panel.Refresh(client.State, client.State.Players["bo"]);
        await TestScene.Frames();

        panel.Buttons("Play a table game").ShouldNotBeEmpty();
        panel.QueueFree();
        await TestScene.Frames();
    }

    private async Task<GameMenu> Show(MenuPage page)
    {
        GameMenu menu = new(screens, sent.Add);
        TestScene.AddChild(menu);
        await TestScene.Frames();
        menu.Open(page);
        await Draw(menu);
        return menu;
    }

    private async Task Draw(GameMenu menu)
    {
        menu.Refresh(client.State!, client.State!.Players["bo"], client.Status);
        await TestScene.Frames();
    }

    private async Task Remove(Node node)
    {
        node.QueueFree();
        await TestScene.Frames();
    }

    private void Pump(int steps = 3)
    {
        for (int step = 0; step < steps; step++)
        {
            host.Update(0.1f);
            client.Update(0.1f);
        }
    }
}
