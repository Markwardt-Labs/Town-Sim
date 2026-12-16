namespace Markwardt.TownSim;

/// <summary>Tests of tall grass: how it is cut and how it comes back.</summary>
internal sealed class TallGrassTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 45, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player before cleared ground with three tufts abreast.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Stand(player, new Cell(spot.X, spot.Y - 1));
        player.Facing = Direction.Down;

        for (int x = -1; x <= 1; x++)
        {
            Plant(new Cell(spot.X + x, spot.Y));
        }
    }

    /// <summary>A tool cuts the one tuft it falls on, which is a bundle of hay.</summary>
    [Test]
    public void AToolCutsOneTuftForHay()
    {
        game.Hold(player, "axe");
        game.Use(player, spot);
        game.Run(1);

        Abreast().ShouldBe(2);
        Hay().ShouldBe(1);
    }

    /// <summary>A sword mows the tufts to either side in the same sweep.</summary>
    [Test]
    public void ASwordMowsThreeAbreast()
    {
        game.Hold(player, "sword");
        game.Use(player, spot);
        game.Run(1);

        Abreast().ShouldBe(0);
        Hay().ShouldBe(3);
        game.World.Total("mown").ShouldBe(3);
    }

    /// <summary>It is walked through, not round.</summary>
    [Test]
    public void ItBlocksNoWay()
        => game.Farm.IsBlocked(spot).ShouldBeFalse();

    /// <summary>A new world has patches of it on the farm and in the woods.</summary>
    [Test]
    public void ANewWorldHasPatches()
    {
        TestGame fresh = new();

        Tufts(fresh.Farm, "settlement").ShouldBeGreaterThan(5);
        Tufts(fresh.Farm, "forest").ShouldBeGreaterThan(20);
    }

    /// <summary>It creeps overnight in the warm months, up to a limit, and not at all in winter.</summary>
    [Test]
    public void ItSpreadsOvernightButNotInWinter()
    {
        game.World.Day = 90;
        int before = Tufts();
        game.Services.Days.Advance(game.Context);
        Tufts().ShouldBe(before);

        game.World.Day = 2;

        for (int night = 0; night < 40; night++)
        {
            game.World.Day = 2;
            game.Services.Days.Advance(game.Context);
        }

        Tufts().ShouldBeGreaterThan(before);
        Tufts().ShouldBeLessThanOrEqualTo(60 + 9);
        game.Farm.Objects.Where(pair => pair.Value.Item == "tall_grass" && game.Farm.AreaAt(game.Farm.CellAt(pair.Key)) == "settlement").ShouldAllBe(pair => game.Farm.GroundAt(game.Farm.CellAt(pair.Key)) == Ground.Grass);
    }

    /// <summary>A farm mown bare, or one from an older save, gets new patches in a night.</summary>
    [Test]
    public void AMownFarmGrowsBack()
    {
        foreach (int index in game.Farm.Objects.Where(pair => pair.Value.Item == "tall_grass" && game.Farm.AreaAt(game.Farm.CellAt(pair.Key)) == "settlement").Select(pair => pair.Key).ToList())
        {
            game.Farm.Objects.Remove(index);
        }

        game.World.Day = 2;
        game.Services.Days.Advance(game.Context);

        Tufts().ShouldBeGreaterThan(0);
    }

    private void Plant(Cell cell)
        => game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Weed, Item = "tall_grass", Health = 1 };

    private int Abreast()
        => Enumerable.Range(-1, 3).Count(x => game.Farm.ObjectAt(new Cell(spot.X + x, spot.Y)) is { Item: "tall_grass" });

    private int Tufts()
        => Tufts(game.Farm, "settlement");

    private int Tufts(MapState map, string area)
        => map.Objects.Count(pair => pair.Value.Item == "tall_grass" && map.AreaAt(map.CellAt(pair.Key)) == area);

    private int Hay()
        => player.Inventory.CountOf("hay") + game.State.Drops.Where(drop => drop.Item == "hay").Sum(drop => drop.Count);
}
