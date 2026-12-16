namespace Markwardt.TownSim;

/// <summary>Tests of what is said of the sky and what its shards leave room for.</summary>
internal sealed class SkyUpkeepTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A telescope speaks in whole sentences, of a quiet sky as of any other.</summary>
    [Test]
    public void ATelescopeReadsAQuietSky()
    {
        Cell stand = TestAt.Of("settlement", 14, 34);
        Cell spot = TestAt.Of("settlement", 15, 34);
        game.Clear(game.Farm, stand, 3);
        game.Stand(player, stand);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "telescope", Health = 1 };
        game.World.SkyTomorrow = SkyEvent.None;

        game.Send(player, CommandKind.Interact, spot);

        game.Messages.ShouldContain("Through the glass you read the sky. Tomorrow, a quiet sky, with nothing to mark.");
    }

    /// <summary>A voiced neighbor knows today's sky, and only the astronomer knows tomorrow's.</summary>
    [Test]
    public void VoicesKnowTheSky()
    {
        game.Arrive("ione", "rowan");
        game.World.Sky = SkyEvent.Fog;
        game.World.SkyTomorrow = SkyEvent.Aurora;

        string theirs = Heard("ione");
        string other = Heard("rowan");

        theirs.ShouldContain(SkyEvent.Fog.Omen);
        theirs.ShouldContain(SkyEvent.Aurora.Omen);
        other.ShouldContain(SkyEvent.Fog.Omen);
        other.ShouldNotContain(SkyEvent.Aurora.Omen);
    }

    /// <summary>Shards still lying from the night take no room from the morning's wild finds.</summary>
    [Test]
    public void LyingShardsDoNotCrowdOutWildFinds()
    {
        foreach (int index in game.Farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.Forage).Select(pair => pair.Key).ToList())
        {
            game.Farm.Objects.Remove(index);
        }

        // As much lying about as the farm has room for, all of it fallen from the sky.
        foreach (int index in Enumerable.Range(0, game.Farm.Width * game.Farm.Height).Where(index => !game.Farm.Objects.ContainsKey(index)).Take(12).ToList())
        {
            game.Farm.Objects[index] = new MapObject { Kind = ObjectKind.Forage, Item = "star_shard", Health = 1 };
        }

        game.Sleep();

        game.Farm.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Forage && found.Item != "star_shard" && found.Item != "painted_egg");
    }

    private string Heard(string villager)
        => JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = villager, Said = "What of the sky?", Ticket = 1 }));
}
