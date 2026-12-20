namespace Markwardt.TownSim;

/// <summary>Tests of the real ENet connection over the loopback address.</summary>
internal sealed class EnetTests(Node testScene) : TestClass(testScene)
{
    private readonly ITransport.Factory transports = new();

    /// <summary>Two players share a world over a real connection, and a rejoin keeps the character.</summary>
    [Test]
    public async Task AGameIsSharedOverTheLoopback()
    {
        TestGame game = new();
        game.Simulation.Leave("ada");
        using TempFolder folder = new();
        (ITransport listening, int port) = Listen();
        FakeDirector director = new();
        HostSession host = new(game.Simulation, director, listening, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "net", "Ada", "ada-key");
        ClientSession client = new(transports.Join("127.0.0.1", port)!, game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
        List<SimEvent> heard = [];

        await Until(host, client, heard, () => client.State is not null);
        client.PlayerId.ShouldBe("bo");

        client.Send(new PlayerCommand { Kind = CommandKind.Chat, Text = "over the wire" });
        await Until(host, client, heard, () => heard.Any(happened => happened.Text == "Bo: over the wire"));

        host.State.World.Money = 1234;
        host.Send(new PlayerCommand { Kind = CommandKind.Chat, Text = "rich" });
        await Until(host, client, heard, () => client.State!.World.Money == 1234);

        host.State.Players["bo"].Fullness = 99;
        await Until(host, client, heard, () => client.State!.Players["bo"].Fullness == 99);

        host.State.Players["bo"].Inventory.Add(game.Services.Catalog.Items["crystal"], 2);
        await client.DisposeAsync();
        await Until(host, null, heard, () => !host.State.Players["bo"].Connected);

        ClientSession again = new(transports.Join("127.0.0.1", port)!, game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
        await Until(host, again, heard, () => again.State is not null);
        again.State!.Players["bo"].Inventory.CountOf("crystal").ShouldBe(2);

        await host.DisposeAsync();
        await Until(null, again, heard, () => again.Failure is not null);
        again.Failure.ShouldBe("The connection to the host was lost.");
        await again.DisposeAsync();
    }

    /// <summary>One turned away is told why and then let go, so as not to hold a place.</summary>
    [Test]
    public async Task ARejectedPlayerIsDisconnected()
    {
        TestGame game = new();
        game.Simulation.Leave("ada");
        using TempFolder folder = new();
        (ITransport listening, int port) = Listen();
        HostSession host = new(game.Simulation, new FakeDirector(), listening, game.Services.Wire, game.Services.Json, new SaveStore(game.Services.Json, folder.Data), "net", "Ada", "ada-key");
        ITransport stranger = transports.Join("127.0.0.1", port)!;
        List<TransportEvent> happened = [];

        await Until(host, null, [], () =>
        {
            foreach (TransportEvent next in stranger.Poll())
            {
                happened.Add(next);

                if (next.Kind == TransportEventKind.Connected)
                {
                    stranger.Send(1, game.Services.Wire.Pack(new NetMessage { Version = "TownSim/0", Name = "Old" }));
                }
            }

            return happened.Any(next => next.Kind == TransportEventKind.Disconnected);
        });

        TransportEvent told = happened.First(next => next.Kind == TransportEventKind.Data);
        game.Services.Wire.Unpack(told.Data, 1000)!.Rejected.ShouldNotBeNull().ShouldContain("different version");
        stranger.Dispose();
        await host.DisposeAsync();
    }

    /// <summary>A port in use or an unusable address gives no connection, and a closed one is silent.</summary>
    [Test]
    public void ImpossibleConnectionsAreRefused()
    {
        (ITransport listening, int port) = Listen();

        transports.Host(port).ShouldBeNull();
        transports.Join("127.0.0.1", 0).ShouldBeNull();

        listening.Send(55, [1, 2]);
        listening.Dispose();
        listening.Dispose();
        listening.Poll().ShouldBeEmpty();
        listening.Send(1, [1]);
    }

    private (ITransport Transport, int Port) Listen()
    {
        for (int port = 38611; port < 38711; port++)
        {
            if (transports.Host(port) is { } listening)
            {
                return (listening, port);
            }
        }

        throw new InvalidOperationException("No free test port.");
    }

    private async Task Until(IGameSession? host, IGameSession? client, List<SimEvent> heard, Func<bool> done)
    {
        for (int attempt = 0; attempt < 1000; attempt++)
        {
            host?.Update(0.02f);

            if (client is not null)
            {
                heard.AddRange(client.Update(0.005f));
            }

            if (done())
            {
                return;
            }

            await Task.Delay(5);
        }

        throw new TimeoutException("The connection never got there.");
    }
}
