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
        foreach ((string map, Cell cell) in new (string, Cell)[] { ("settlement", new(22, 17)), ("forest", new(45, 20)), ("settlement", new(31, 3)), ("dunes", new(35, 6)) })
        {
            Ready(map, cell, "chest");

            game.Use(player, cell);

            game.State.Maps[map].ObjectAt(cell).ShouldBeNull($"{map} {cell}");
            player.Inventory.CountOf("chest").ShouldBe(1);
        }

        Ready("settlement", new Cell(22, 17), "torch");
        game.Use(player, new Cell(22, 17));
        game.Farm.ObjectAt(new Cell(22, 17))!.Item.ShouldBe("torch");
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
            Ready("settlement", front, item);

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
