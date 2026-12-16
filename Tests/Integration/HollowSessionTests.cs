namespace Markwardt.TownSim;

/// <summary>Tests that a joined player soaks in a pool through the host and keeps the glow it leaves.</summary>
internal sealed class HollowSessionTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A joined player asks to soak, is seen soaking, mends, and is seen glowing after the soak.</summary>
    [Test]
    public void TheClientSoaksAndGlows()
    {
        MapState hollow = host.State.MapOf("hollow")!;
        Cell pool = Enumerable.Range(0, hollow.Width * hollow.Height).Select(hollow.CellAt)
            .First(cell => hollow.GroundAt(cell) == Ground.Onsen && hollow.GroundAt(new Cell(cell.X, cell.Y - 1)) == Ground.Tuff && hollow.ObjectAt(cell) is null);
        PlayerState bo = host.State.Players["bo"];
        host.State.Enemies.Clear();
        game.Stand(bo, new Cell(pool.X, pool.Y - 1), "hollow");
        bo.Energy = 5;
        Pump(4);

        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = pool.X, Y = pool.Y });
        Pump(10);

        client.State!.Players["bo"].Activity.ShouldBe(PlayerActivity.Soaking);
        client.State.Players["bo"].Energy.ShouldBeGreaterThan(5);

        Pump((int)(game.Services.Bathhouse.SoakSeconds * 10) + 20);

        client.State.Players["bo"].Activity.ShouldNotBe(PlayerActivity.Soaking);
        client.State.Players["bo"].Mellow(client.State.Minutes).ShouldBeTrue();
        client.State.World.Total("soaks").ShouldBe(1);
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
