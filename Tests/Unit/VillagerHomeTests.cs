namespace Markwardt.TownSim;

/// <summary>Tests of what furnishes a villager's home.</summary>
internal sealed class VillagerHomeTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>A home of any size holds its owner's most telling piece, more of them the larger it is, and leaves all of its floor within reach.</summary>
    [Test]
    public void EveryHomeIsFurnishedAndCanStillBeWalked()
    {
        foreach (VillagerInfo info in game.Services.Catalog.Villagers)
        {
            int before = 0;

            for (int tier = 0; tier < 4; tier++)
            {
                MapState room = game.Services.Generator.Interior("house_" + info.Id, tier, new Cell(5, 5));
                game.Services.Generator.Furnish(room, info.Furniture, _ => true);
                List<string> pieces = [.. room.Objects.Values.Where(found => found.Kind == ObjectKind.Scenery).Select(found => found.Item)];

                pieces.ShouldContain(info.Furniture[0], info.Id);
                pieces.Count.ShouldBeGreaterThanOrEqualTo(Math.Max(3, before), $"{info.Id} at tier {tier}");
                room.IsBlocked(room.Places["spawn"]).ShouldBeFalse();
                room.IsBlocked(room.Places["middle"]).ShouldBeFalse();
                Reached(room).Count.ShouldBe(Open(room).Count, $"{info.Id} at tier {tier} walls off some floor");
                before = pieces.Count;
            }
        }
    }

    /// <summary>The largest home has room for every piece its owner keeps, besides the crate and shelf it is built with.</summary>
    [Test]
    public void TheLargestHomeHoldsAllItsFurniture()
    {
        foreach (VillagerInfo info in game.Services.Catalog.Villagers)
        {
            MapState room = game.Services.Generator.Interior("house_" + info.Id, 3, new Cell(5, 5));
            int built = room.Objects.Values.Count(found => found.Kind == ObjectKind.Scenery);
            game.Services.Generator.Furnish(room, info.Furniture, _ => true);

            (room.Objects.Values.Count(found => found.Kind == ObjectKind.Scenery) - built).ShouldBe(info.Furniture.Count, info.Id);
        }
    }

    /// <summary>No two neighbors keep the same home.</summary>
    [Test]
    public void NoTwoHomesAreAlike()
        => game.Services.Catalog.Villagers.Select(info => string.Join(',', info.Furniture)).Distinct().Count().ShouldBe(game.Services.Catalog.Villagers.Count);

    /// <summary>A home is furnished the first time it is entered.</summary>
    [Test]
    public void AVisitedHomeIsFurnished()
    {
        game.Arrive("bram");

        MapState room = game.Services.Actions.Map(game.Context, "house_bram");

        room.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Scenery && found.Item == "furnace");
    }

    /// <summary>A home saved before homes were furnished is furnished once, around whoever stands in it.</summary>
    [Test]
    public void AnOlderHomeIsFurnishedOnceAroundWhoeverIsIn()
    {
        game.Arrive("bram");
        MapState room = game.State.Maps["house_bram"] = game.Services.Generator.Interior("house_bram", 0, new Cell(5, 5));
        Cell taken = new(room.Width - 2, 2);
        game.Stand(game.Player, taken, room.Id);

        game.Services.Upgrade.Apply(game.State);
        int furnished = room.Objects.Count;
        game.Services.Upgrade.Apply(game.State);

        room.Objects.Values.ShouldContain(found => found.Item == "furnace");
        room.ObjectAt(taken).ShouldBeNull();
        room.Objects.Count.ShouldBe(furnished);
    }

    /// <summary>A tent has a mat in the middle of it, where a house has a rug of its own.</summary>
    [Test]
    public void ATentHasAMat()
    {
        MapState tent = game.Services.Generator.Interior("house_bram", 0, new Cell(5, 5));
        MapState house = game.Services.Generator.Interior("house_bram", 1, new Cell(5, 5));

        tent.Furnishings().Count(furnishing => furnishing.Sprite.StartsWith("decor_rug_", StringComparison.Ordinal)).ShouldBe(6);
        house.Furnishings().ShouldNotContain(furnishing => furnishing.Sprite.StartsWith("decor_rug_", StringComparison.Ordinal));
    }

    private List<Cell> Open(MapState room)
        => [.. Enumerable.Range(0, room.Width * room.Height).Select(room.CellAt).Where(cell => !room.IsBlocked(cell) && room.GroundAt(cell) != Ground.Void)];

    private HashSet<Cell> Reached(MapState room)
    {
        HashSet<Cell> seen = [room.Places["spawn"]];
        Queue<Cell> next = new(seen);

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell cell in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (room.Contains(cell) && !room.IsBlocked(cell) && room.GroundAt(cell) != Ground.Void && seen.Add(cell))
                {
                    next.Enqueue(cell);
                }
            }
        }

        return seen;
    }
}
