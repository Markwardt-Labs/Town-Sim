namespace Markwardt.TownSim;

/// <summary>Tests of things whose foot is wider than a tile: they take, block and give up every tile of it.</summary>
internal sealed class WideObjectTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 30, 30);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with a farmer west of an empty patch.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Stand(player, East(-1));
    }

    /// <summary>A hammock set down takes three tiles reaching away from whoever sets it, and comes up whole from any of them.</summary>
    [Test]
    public void AWideThingIsSetDownAndTakenUpWhole()
    {
        game.Hold(player, "hammock");
        game.Use(player, spot);

        game.Farm.Objects[game.Farm.Index(spot)].Item.ShouldBe("hammock");

        foreach (int step in (int[])[0, 1, 2])
        {
            game.Farm.ObjectAt(East(step))!.Item.ShouldBe("hammock");
            game.Farm.IsBlocked(East(step)).ShouldBeTrue();
        }

        game.Stand(player, East(3));
        game.Hold(player, "axe");
        game.Use(player, East(2));

        foreach (int step in (int[])[0, 1, 2])
        {
            game.Farm.ObjectAt(East(step)).ShouldBeNull();
        }
    }

    /// <summary>One set down to the west reaches further west, clear of whoever sets it.</summary>
    [Test]
    public void AWideThingReachesAwayFromItsSetter()
    {
        game.Stand(player, East(1));
        game.Hold(player, "bench");
        game.Use(player, spot);

        game.Farm.Objects[game.Farm.Index(East(-1))].Item.ShouldBe("bench");
        game.Farm.ObjectAt(East(1)).ShouldBeNull();
    }

    /// <summary>Nothing is set down where only some of its tiles are open, and the farmer is told how many it takes.</summary>
    [Test]
    public void AWideThingNeedsEveryTile()
    {
        game.Farm.Objects[game.Farm.Index(East(1))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        game.Hold(player, "bench");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("bench").ShouldBe(1);
        game.Messages.ShouldContain("That needs two open tiles.");
    }

    /// <summary>A bench is one seat, whichever of its tiles is reached for.</summary>
    [Test]
    public void AWideSeatIsSatOnFromEitherTile()
    {
        game.Farm.SetDown(spot, new MapObject { Kind = ObjectKind.Placed, Item = "bench", Health = 1 });
        PlayerState other = game.State.Players.Values.Last();
        game.Stand(player, East(2));
        game.Stand(other, East(-1));

        game.Send(player, CommandKind.Interact, East(1));
        player.Seat.ShouldBe(spot);
        game.Run(0.2f);
        player.Activity.ShouldBe(PlayerActivity.Sitting);

        game.Send(other, CommandKind.Interact, spot);
        other.Activity.ShouldBe(PlayerActivity.Idle);
        game.Messages.ShouldContain("Somebody is sitting there.");
    }

    /// <summary>Setting a thing down takes away what stood on any tile it takes, another wide thing that reached there included.</summary>
    [Test]
    public void SettingDownClearsEveryTile()
    {
        game.Farm.SetDown(East(-1), new MapObject { Kind = ObjectKind.Scenery, Item = "bench" });
        game.Farm.SetDown(East(2), new MapObject { Kind = ObjectKind.Scenery, Item = "driftwood" });
        game.Farm.SetDown(spot, new MapObject { Kind = ObjectKind.Scenery, Item = "ship_wreck" });

        game.Farm.ObjectAt(East(-1)).ShouldBeNull();

        foreach (int step in (int[])[0, 1, 2])
        {
            game.Farm.Anchor(East(step)).ShouldBe(spot);
        }
    }

    /// <summary>No map is laid out with anything, or any building, on a tile that something wide reaches over.</summary>
    [Test]
    public void GeneratedWideThingsOverlapNothing()
    {
        IMapGenerator generator = game.Services.Generator;
        List<MapState> maps = [generator.Overworld(3), generator.Isles(3), generator.SeaCave(3), generator.Arena(), generator.TavernRoom(default), generator.Sea(3), generator.Interior("home", 3, default), generator.Interior("house_finn", 3, default)];
        maps.AddRange(game.Services.Catalog.Islands.Select(island => generator.Island(island, 3)));

        foreach (MapState map in maps)
        {
            foreach ((int index, MapObject thing) in map.Objects.Where(pair => pair.Value.IsWide))
            {
                Cell at = map.CellAt(index);

                foreach (Cell part in Enumerable.Range(1, thing.Width - 1).Select(step => at with { X = at.X + step }))
                {
                    string where = $"{map.Id}: {thing.Item} at {at}";
                    map.Contains(part).ShouldBeTrue(where);
                    map.Objects.ContainsKey(map.Index(part)).ShouldBeFalse(where);
                    map.BuildingAt(part).ShouldBeNull(where);
                }
            }
        }
    }

    private Cell East(int steps)
        => spot with { X = spot.X + steps };
}
