namespace Markwardt.TownSim;

/// <summary>Tests the pools the tide leaves along the shores.</summary>
internal sealed class TidePoolTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>A fresh game each time.</summary>
    [Setup]
    public void Start()
    {
        game = new();
        player = game.Player;
    }

    /// <summary>Each morning leaves pools on the shores, a different creature in each on a map, and washes the old ones away.</summary>
    [Test]
    public void TheTideLeavesPools()
    {
        game.Services.TidePools.NewDay(game.Context);
        game.Services.TidePools.NewDay(game.Context);

        Pools("coast").Count.ShouldBe(3);
        Pools("isle").Count.ShouldBe(2);
        Pools("headland").Count.ShouldBe(2);
        Pools("settlement").ShouldBeEmpty();
        Pools("coast").Select(pair => pair.Value.Item).ShouldBeUnique();
    }

    /// <summary>The first look at a kind of creature is news and goes in the journal.</summary>
    [Test]
    public void PeeringNotesTheCreature()
    {
        Cell pool = Pool("anemone");

        game.Send(player, CommandKind.Interact, pool);
        game.Send(player, CommandKind.Interact, pool);

        game.World.TideFinds.ShouldBe(["anemone"]);
        game.World.Total("tide_kinds").ShouldBe(1);
        game.Messages.Count(message => message.EndsWith("found a beadlet anemone in a tide pool!", StringComparison.Ordinal)).ShouldBe(1);
    }

    /// <summary>A hermit crab takes a shell held out to it, once, and leaves something for it.</summary>
    [Test]
    public void AHermitCrabTakesANewShell()
    {
        Cell pool = Pool("hermit");
        game.Hold(player, "shell", 2);

        game.Send(player, CommandKind.Interact, pool);
        game.Send(player, CommandKind.Interact, pool);

        player.Inventory.CountOf("shell").ShouldBe(1);
        game.World.Total("hermits").ShouldBe(1);
        game.State.MapOf("coast")!.ObjectAt(pool)!.Item.ShouldBe("hermit_moved");
        (player.Inventory.CountOf("pearl") + player.Inventory.CountOf("sea_glass") + player.Inventory.CountOf("coral")).ShouldBe(1);
    }

    private Dictionary<int, MapObject> Pools(string area)
    {
        MapState map = game.State.MapOf(area)!;
        return map.Objects.Where(pair => pair.Value.Kind == ObjectKind.TidePool && map.AreaAt(map.CellAt(pair.Key)) == area).ToDictionary();
    }

    // A pool with a given creature in it, with the farmer standing just above.
    private Cell Pool(string creature)
    {
        game.Services.TidePools.NewDay(game.Context);
        MapState coast = game.State.MapOf("coast")!;
        KeyValuePair<int, MapObject> found = Pools("coast").First();
        found.Value.Item = creature;
        Cell cell = coast.CellAt(found.Key);
        game.Stand(player, new Cell(cell.X, cell.Y - 1), "coast");
        return cell;
    }
}
