namespace Markwardt.TownSim;

/// <summary>Tests that a joined player sees the bubbling water come and go as the host does.</summary>
internal sealed class ShoalSessionTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A patch that stirs or settles after joining is passed on.</summary>
    [Test]
    public void TheClientSeesTheWaterStir()
    {
        host.State.Shoals["river"] = new ShoalState { X = 5, Y = 6, Left = 2 };
        Pump(4);

        client.State!.Shoals["river"].X.ShouldBe(5);
        client.State.Shoals["river"].Left.ShouldBe(2);

        host.State.Shoals.Remove("river");
        Pump(4);

        client.State.Shoals.ShouldNotContainKey("river");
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
