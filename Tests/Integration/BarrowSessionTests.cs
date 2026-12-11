namespace Markwardt.TownSim;

/// <summary>Tests that a joined player is given the barrow's floors and sees what becomes of them.</summary>
internal sealed class BarrowSessionTests(Node testScene) : TestClass(testScene)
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
        SaveStore saves = new(game.Services.Json, folder.Data);
        FakeNetwork network = new();
        IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        host = new HostSession(game.Simulation, director, network.Host, game.Services.Wire, game.Services.Json, saves, "coop", "Ada", "ada-key");
        client = new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
        Pump();
    }

    /// <summary>Closes both.</summary>
    [Cleanup]
    public async Task Cleanup()
    {
        await client.DisposeAsync();
        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>A floor, its traps and its broken urns reach the client, and the day's end takes the floor away.</summary>
    [Test]
    public void FloorsAreMirrored()
    {
        PlayerState bo = host.State.Players["bo"];
        game.Services.Actions.Travel(game.Context, bo, "barrow1", null);
        Pump();

        MapState map = host.State.Maps["barrow1"];
        MapState seen = client.State!.Maps["barrow1"];
        client.State.Players["bo"].Map.ShouldBe("barrow1");
        seen.Tiles.ShouldBe(map.Tiles);
        seen.Objects.Count(pair => pair.Value.Kind == ObjectKind.Trap).ShouldBe(map.Objects.Count(pair => pair.Value.Kind == ObjectKind.Trap));

        Cell urn = map.CellAt(map.Objects.First(pair => pair.Value.Kind == ObjectKind.Urn).Key);
        game.Services.Combat.Smash(game.Context, bo, map, urn);
        Pump();
        client.State.Maps["barrow1"].ObjectAt(urn).ShouldBeNull();

        game.Services.Days.Advance(game.Context, false);
        Pump();
        client.State.Maps.ShouldNotContainKey("barrow1");
    }

    private void Pump(int steps = 4)
    {
        for (int step = 0; step < steps; step++)
        {
            host.Update(0.1f);
            client.Update(0.1f);
        }
    }
}
