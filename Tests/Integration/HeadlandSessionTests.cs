namespace Markwardt.TownSim;

/// <summary>Tests that a joined player sees the beacon of the lighthouse burn.</summary>
internal sealed class HeadlandSessionTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A joined player lights the beacon through the host, and sees it burn tonight and guide the fishing tomorrow.</summary>
    [Test]
    public void TheClientSeesTheBeacon()
    {
        BuildingState lighthouse = host.State.MapOf("headland")!.Buildings.Single(building => building.Id == "lighthouse");
        PlayerState bo = host.State.Players["bo"];
        game.State.Enemies.Clear();
        game.Stand(bo, new Cell(lighthouse.Door.X, lighthouse.Door.Y + 1), "headland");
        host.State.Phase = DayPhase.Evening;
        bo.Inventory.Add(game.Services.Catalog.Items["lamp_oil"], 2);
        Pump(4);

        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = lighthouse.Door.X, Y = lighthouse.Door.Y });
        Pump(6);

        host.State.World.BeaconLit.ShouldBeTrue();
        client.State!.World.BeaconLit.ShouldBeTrue();
        client.State.World.BeaconDay.ShouldBe(host.State.World.Day);

        host.State.World.Day++;
        Pump(4);

        client.State.World.Guided.ShouldBeTrue();
        client.State.World.BeaconLit.ShouldBeFalse();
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
