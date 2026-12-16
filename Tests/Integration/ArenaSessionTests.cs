namespace Markwardt.TownSim;

/// <summary>Tests that a joined player fights in the arena through the host and sees all of the bout.</summary>
internal sealed class ArenaSessionTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private TempFolder folder = null!;
    private HostSession host = null!;
    private ClientSession client = null!;

    /// <summary>Hosts a game with a warden and joins it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive("sable");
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

    /// <summary>A joined player strikes the gong, sees the wave, its foes and the pot, and takes the winnings.</summary>
    [Test]
    public void TheClientSeesTheBout()
    {
        Cell gong = new(10, 4);
        Cell chest = new(15, 4);
        PlayerState bo = host.State.Players["bo"];
        game.Stand(bo, new Cell(gong.X, gong.Y + 1), "arena");
        Pump(4);

        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = gong.X, Y = gong.Y });
        Pump(4);
        client.State!.Arena.Running.ShouldBeTrue();

        for (int step = 0; step < 80 && !host.State.Arena.Fighting; step++)
        {
            Pump(1);
        }

        Pump(2);
        client.State.Arena.Wave.ShouldBe(1);
        client.State.Arena.Fighting.ShouldBeTrue();
        client.State.Enemies.Count(enemy => enemy.Map == "arena").ShouldBe(host.State.Enemies.Count(enemy => enemy.Map == "arena"));
        client.State.Players["bo"].Map.ShouldBe("arena");

        foreach (EnemyState foe in host.State.Enemies.Where(enemy => enemy.Map == "arena").ToList())
        {
            game.Services.Combat.Wound(game.Context, bo, foe, 100000);
        }

        Pump(4);
        client.State.Arena.Pot.ShouldBe(40);
        client.State.Arena.Fighting.ShouldBeFalse();

        game.Stand(bo, new Cell(chest.X, chest.Y + 1), "arena");
        Pump(4);
        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = chest.X, Y = chest.Y });
        Pump(4);

        host.State.World.Money.ShouldBe(540);
        client.State.World.Money.ShouldBe(540);
        client.State.World.Total("arena_best").ShouldBe(1);
        client.State.Arena.Running.ShouldBeFalse();
    }

    /// <summary>A joined player who drops out mid-wave leaves no bout running behind them.</summary>
    [Test]
    public async Task ADroppedClientEndsTheBout()
    {
        PlayerState bo = host.State.Players["bo"];
        game.Stand(bo, new Cell(10, 5), "arena");
        Pump(4);
        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = 10, Y = 4 });

        for (int step = 0; step < 80 && !host.State.Arena.Fighting; step++)
        {
            Pump(1);
        }

        await client.DisposeAsync();
        Pump(4);

        host.State.Arena.Running.ShouldBeFalse();
        host.State.Enemies.ShouldNotContain(enemy => enemy.Map == "arena");
        game.State.AreaOf(bo).ShouldBe("forest");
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
