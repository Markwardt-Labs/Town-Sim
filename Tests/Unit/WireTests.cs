namespace Markwardt.TownSim;

/// <summary>Tests of packing messages, including packets that are not messages at all.</summary>
internal sealed class WireTests(Node testScene) : TestClass(testScene)
{
    private readonly Wire wire = new(new GameJson());

    /// <summary>A small message goes as it is, a large one compressed, and both come back.</summary>
    [Test]
    public void MessagesRoundTrip()
    {
        byte[] small = wire.Pack(new NetMessage { Command = new PlayerCommand { Kind = CommandKind.Chat, Text = "hi", X = 1.5f } });
        small[0].ShouldBe((byte)0);
        PlayerCommand command = wire.Unpack(small, 16384)!.Command!;
        command.Text.ShouldBe("hi");
        command.Cell.ShouldBe(new Cell(1, 0));

        GameState state = new TestServices().Simulations.NewWorld(5);
        byte[] large = wire.Pack(new NetMessage { PlayerId = "a", State = state });
        large[0].ShouldBe((byte)1);
        large.Length.ShouldBeLessThan(new GameJson().Write(state).Length);
        wire.Unpack(large, 8_000_000)!.State!.MapOf("forest")!.Tiles.ShouldBe(state.MapOf("forest")!.Tiles);
    }

    /// <summary>Garbage, truncation, bombs and oversize are refused without an exception.</summary>
    [Test]
    public void HostilePacketsAreRefused()
    {
        wire.Unpack([], 100).ShouldBeNull();
        wire.Unpack([0], 100).ShouldBeNull();
        wire.Unpack(new byte[200], 100).ShouldBeNull();
        wire.Unpack([0, (byte)'x'], 100).ShouldBeNull();
        wire.Unpack([1, 255, 255, 255, 255], 100).ShouldBeNull();
        wire.Unpack(Raw("null"), 100).ShouldBeNull();
        wire.Unpack(Raw("[1,2]"), 100).ShouldBeNull();
        wire.Unpack(Raw("{\"Command\":{}}"), 100).ShouldBeNull();
        wire.Unpack(Raw("{\"Command\":{\"Kind\":\"Explode\"}}"), 100).ShouldBeNull();
        wire.Unpack(Raw("{\"Version\":12}"), 100).ShouldBeNull();
        wire.Unpack(Raw("{\"State\":" + new string('[', 5000)), 16384).ShouldBeNull();

        byte[] bomb = wire.Pack(new NetMessage { Name = new string('a', 100_000) });
        bomb.Length.ShouldBeLessThan(16384);
        wire.Unpack(bomb, 16384).ShouldBeNull();
        wire.Unpack(bomb, 200_000).ShouldNotBeNull();

        byte[] whole = wire.Pack(new NetMessage { Name = new string('a', 5000) });
        wire.Unpack(whole[..(whole.Length / 2)], 16384).ShouldBeNull();
    }

    /// <summary>Random bytes never throw.</summary>
    [Test]
    public void RandomBytesNeverThrow()
    {
        Random random = new(11);

        for (int attempt = 0; attempt < 2000; attempt++)
        {
            byte[] packet = new byte[random.Next(0, 64)];
            random.NextBytes(packet);

            if (packet.Length > 0)
            {
                packet[0] = (byte)(attempt % 2);
            }

            Should.NotThrow(() => wire.Unpack(packet, 16384));
        }
    }

    /// <summary>Words left out of a request, or sent as null, arrive as empty words.</summary>
    [Test]
    public void NullWordsBecomeEmpty()
    {
        PlayerCommand command = wire.Unpack(Raw("{\"Command\":{\"Kind\":\"Chat\",\"Text\":null,\"Target\":null}}"), 100)!.Command!;

        command.Text.ShouldBe("");
        command.Target.ShouldBe("");
    }

    private byte[] Raw(string text)
        => [0, .. Encoding.UTF8.GetBytes(text)];
}
