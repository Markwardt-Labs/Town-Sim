namespace Markwardt.TownSim;

/// <summary>Tests that doors, and the tiles the ways between maps let out on, are left open.</summary>
internal sealed class DoorwayTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Nothing solid can be put before a door or where a way lets out, though something walked over can.</summary>
    [Test]
    public void NothingSolidIsPutWhereOneComesThrough()
    {
        List<(string Map, Cell Cell)> places = [(game.Farm.Id, TestAt.Of("settlement", 22, 17)), .. game.State.Maps.Values.SelectMany(map => map.Warps).Where(warp => game.State.Maps.ContainsKey(warp.Map)).Select(warp => (warp.Map, warp.To)).Distinct()];

        places.Count.ShouldBeGreaterThan(3);

        foreach ((string map, Cell cell) in places)
        {
            Ready(map, cell, "chest");

            game.Use(player, cell);

            game.State.Maps[map].ObjectAt(cell).ShouldBeNull($"{map} {cell}");
            player.Inventory.CountOf("chest").ShouldBe(1);
        }

        Ready(game.Farm.Id, TestAt.Of("settlement", 22, 17), "torch");
        game.Use(player, TestAt.Of("settlement", 22, 17));
        game.Farm.ObjectAt(TestAt.Of("settlement", 22, 17))!.Item.ShouldBe("torch");
    }

    /// <summary>No tree is planted or sown before a door.</summary>
    [Test]
    public void NoTreeGrowsInADoorway()
    {
        Cell door = game.Services.Generator.DoorOf("rowan");
        game.Farm.Buildings.Add(game.Services.Generator.House("house_rowan", "house_rowan", 0, door));
        Cell front = new(door.X, door.Y + 1);
        game.Farm.SetGround(front, Ground.Grass);

        foreach (string item in new[] { "apple_sapling", "acorn" })
        {
            Ready(game.Farm.Id, front, item);

            game.Use(player, front);

            game.Farm.ObjectAt(front).ShouldBeNull(item);
            player.Inventory.CountOf(item).ShouldBe(1);
        }
    }

    /// <summary>What was set down where a new neighbor's door will be is moved out of the way when the home goes up.</summary>
    [Test]
    public void ANewHomeHasAClearDoorway()
    {
        game.Arrive("juniper");
        game.World.Projects.Add("tavern");
        Cell door = game.Services.Generator.DoorOf("lark");
        Cell front = new(door.X, door.Y + 1);
        game.Farm.Objects[game.Farm.Index(front)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1 };

        game.Services.Settlement.Welcome(game.Context, "lark").ShouldBeTrue();

        game.Farm.ObjectAt(front).ShouldBeNull();
        game.Farm.Objects.Values.ShouldContain(found => found.Item == "chest");
    }

    private void Ready(string map, Cell cell, string item)
    {
        MapState area = game.State.Maps[map];
        game.Clear(area, cell, 2);
        game.Stand(player, new Cell(cell.X - 1, cell.Y), map);
        game.Hold(player, item);
    }
}
