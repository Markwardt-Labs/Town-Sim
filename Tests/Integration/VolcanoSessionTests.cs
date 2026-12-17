namespace Markwardt.TownSim;

/// <summary>Tests that a joined player sees the lava that is quenched.</summary>
internal sealed class VolcanoSessionTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private TempFolder folder = null!;
    private HostSession host = null!;
    private ClientSession client = null!;

    /// <summary>Hosts a game and joins it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Simulation.Leave("ada");
        folder = new TempFolder();
        FakeNetwork network = new();
        IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        host = new HostSession(game.Simulation, director, network.Host, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "coop", "Ada", "ada-key");
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
        Pump(4);
    }

    /// <summary>Closes both.</summary>
    [Cleanup]
    public async Task Cleanup()
    {
        await client.DisposeAsync();
        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>A joined player quenches lava through the host, sees the stone it leaves and sees it molten again next day.</summary>
    [Test]
    public void TheClientSeesQuenchedLava()
    {
        Cell bank = TestAt.Of("volcano", 13, 10);
        Cell lava = TestAt.Of("volcano", 14, 10);
        PlayerState bo = host.State.Players["bo"];
        game.Clear(host.State.MapOf("volcano")!, bank, 5);
        game.Stand(bo, bank, "volcano");
        game.Hold(bo, "watering_can");
        Pump(4);

        client.Send(new PlayerCommand { Kind = CommandKind.Use, X = lava.X, Y = lava.Y });
        Pump(6);

        host.State.MapOf("volcano")!.GroundAt(lava).ShouldBe(Ground.Basalt);
        client.State!.MapOf("volcano")!.GroundAt(lava).ShouldBe(Ground.Basalt);

        host.State.Phase = DayPhase.Evening;

        foreach (PlayerState sleeper in host.State.Players.Values)
        {
            sleeper.Activity = PlayerActivity.Sleeping;
        }

        Pump(6);

        host.State.MapOf("volcano")!.GroundAt(lava).ShouldBe(Ground.Lava);
        client.State!.Players["bo"].Map.ShouldBe("home");
        client.State.Maps.ShouldNotContainKey("volcano");

        game.Stand(bo, bank, "volcano");
        Pump(4);

        client.State.MapOf("volcano")!.GroundAt(lava).ShouldBe(Ground.Lava);
    }

    private void Pump(int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            host.Update(0.1f);
            client.Update(0.1f);
        }
    }
}
