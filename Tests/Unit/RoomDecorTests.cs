namespace Markwardt.TownSim;

/// <summary>Tests of the cosmetic decor chosen from a map's layout: joined fences and the furnishings of rooms.</summary>
internal sealed class RoomDecorTests(Node testScene) : TestClass(testScene)
{
    private readonly MapGenerator generator = new(new Catalog(), new MapStitcher(new Catalog(), new MapGrower(new Catalog())));
    private IArt art = null!;
    private MapState field = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Makes an open field.</summary>
    [Setup]
    public void Setup()
        => field = new MapState { Id = "test", Width = 10, Height = 10, Tiles = new byte[100] };

    /// <summary>A lone fence joins to nothing, and a tile without one reports no joins.</summary>
    [Test]
    public void ALoneFenceJoinsToNothing()
    {
        Put(4, 4, "fence");

        field.Joined(new Cell(4, 4)).ShouldBe(0);
        field.Joined(new Cell(5, 4)).ShouldBe(0);
    }

    /// <summary>Each neighbour that is the same fence sets its own bit: north 1, east 2, south 4, west 8.</summary>
    [Test]
    public void NeighboursSetTheirBits()
    {
        Put(4, 4, "fence");
        Put(4, 3, "fence");
        field.Joined(new Cell(4, 4)).ShouldBe(1);

        Put(5, 4, "fence");
        field.Joined(new Cell(4, 4)).ShouldBe(3);

        Put(4, 5, "fence");
        Put(3, 4, "fence");
        field.Joined(new Cell(4, 4)).ShouldBe(15);
        field.Joined(new Cell(4, 3)).ShouldBe(4);
        field.Joined(new Cell(3, 4)).ShouldBe(2);
    }

    /// <summary>A run, a corner and a T junction pick the joins a player expects.</summary>
    [Test]
    public void RunsCornersAndJunctionsAreTold()
    {
        foreach (int x in Enumerable.Range(2, 5))
        {
            Put(x, 5, "fence");
        }

        Put(4, 6, "fence");
        Put(4, 7, "fence");

        field.Joined(new Cell(2, 5)).ShouldBe(2);
        field.Joined(new Cell(3, 5)).ShouldBe(10);
        field.Joined(new Cell(4, 5)).ShouldBe(14);
        field.Joined(new Cell(6, 5)).ShouldBe(8);
        field.Joined(new Cell(4, 7)).ShouldBe(1);
        field.Joined(new Cell(4, 6)).ShouldBe(5);
    }

    /// <summary>Wooden and iron fences stand apart, and other things placed beside a fence do not join it.</summary>
    [Test]
    public void OnlyTheSameFenceJoins()
    {
        Put(4, 4, "fence");
        Put(5, 4, "iron_fence");
        Put(3, 4, "chest");
        field.Objects[field.Index(new Cell(4, 3))] = new MapObject { Kind = ObjectKind.Scenery, Item = "fence" };

        field.Joined(new Cell(4, 4)).ShouldBe(0);
        field.Joined(new Cell(5, 4)).ShouldBe(0);
        field.Joined(new Cell(3, 4)).ShouldBe(0);
        field.Joined(new Cell(0, 0)).ShouldBe(0);
    }

    /// <summary>A fence on the map's edge has no neighbour past it.</summary>
    [Test]
    public void TheEdgeOfTheMapHasNoNeighbour()
    {
        Put(0, 0, "fence");
        Put(1, 0, "fence");

        field.Joined(new Cell(0, 0)).ShouldBe(2);
    }

    /// <summary>Hedges and stone walls join their own kind as fences do, and not one another.</summary>
    [Test]
    public void HedgesAndWallsJoinTheirOwnKind()
    {
        Put(4, 4, "hedge");
        Put(5, 4, "hedge");
        Put(3, 4, "flowering_hedge");
        Put(4, 5, "stone_wall");
        Put(4, 6, "stone_wall");

        field.Joined(new Cell(4, 4)).ShouldBe(2);
        field.Joined(new Cell(4, 5)).ShouldBe(4);
        field.Joined(new Cell(4, 6)).ShouldBe(1);
    }

    /// <summary>Every join has a sprite of its own, a tile in size, for everything that joins, and the plain name stays.</summary>
    [Test]
    public void EveryJoinHasASprite()
    {
        foreach (string item in (string[])["fence", "iron_fence", "hedge", "flowering_hedge", "stone_wall"])
        {
            art.Has(item).ShouldBeTrue();

            for (int mask = 0; mask < 16; mask++)
            {
                art.Has($"{item}_{mask}").ShouldBeTrue($"{item}_{mask}");
                art.Region($"{item}_{mask}").Size.ShouldBe(new Vector2(16, 16));
            }
        }
    }

    /// <summary>Only rooms are furnished, a tent is only its canvas, and every sprite chosen exists.</summary>
    [Test]
    public void OnlyRoomsAreFurnished()
    {
        field.Furnishings().ShouldBeEmpty();
        generator.Mine(3, 1).Furnishings().ShouldBeEmpty();
        generator.Arena().Furnishings().ShouldBeEmpty();
        generator.Interior("home", 0, default).Furnishings().ShouldBeEmpty();
        generator.Interior("house_finn", 0, default).Furnishings().ShouldBeEmpty();

        List<MapState> rooms = [generator.TavernRoom(default)];
        rooms.AddRange(Enumerable.Range(1, 3).SelectMany(tier => (MapState[])[generator.Interior("home", tier, default), generator.Interior("house_finn", tier, default)]));

        foreach (MapState room in rooms)
        {
            room.Furnishings().ShouldNotBeEmpty(room.Id);
            room.Furnishings().Select(piece => piece.Sprite).Where(name => !art.Has(name)).ShouldBeEmpty();
        }
    }

    /// <summary>Windows hang on the back wall and nothing hangs where furniture stands before it, so a picture is never half hidden.</summary>
    [Test]
    public void WallPiecesKeepClearOfFurniture()
    {
        foreach (MapState room in (MapState[])[generator.TavernRoom(default), generator.Interior("home", 3, default), generator.Interior("house_finn", 1, default)])
        {
            IEnumerable<Furnishing> hung = room.Furnishings().Where(piece => piece.Cell.Y <= 1);

            hung.ShouldContain(piece => piece.Sprite == "decor_window");

            foreach (Furnishing piece in hung)
            {
                room.GroundAt(piece.Cell).ShouldBe(Ground.Wall, room.Id);
                room.ObjectAt(new Cell(piece.Cell.X, 2)).ShouldBeNull(room.Id);
            }
        }
    }

    /// <summary>A fireplace is two tiles wide, so nothing hangs over either of them, and the window that would have moves along instead.</summary>
    [Test]
    public void WallPiecesKeepClearOfTheWideFireplace()
    {
        foreach (MapState room in (MapState[])[generator.TavernRoom(default), generator.Interior("home", 2, default), generator.Interior("home", 3, default), generator.Interior("house_finn", 2, default), generator.Interior("house_finn", 3, default)])
        {
            int[] hearths = [.. room.Objects.Where(pair => pair.Value.Item == "fireplace").Select(pair => room.CellAt(pair.Key).X)];
            Furnishing[] hung = [.. room.Furnishings().Where(piece => piece.Cell.Y <= 1)];

            hearths.ShouldNotBeEmpty(room.Id);
            hung.ShouldContain(piece => piece.Sprite == "decor_window", room.Id);
            hung.ShouldNotContain(piece => hearths.Any(hearth => piece.Cell.X == hearth || piece.Cell.X == hearth + 1), room.Id);
        }
    }

    /// <summary>A room is furnished the same way every time, so that every player sees the same one.</summary>
    [Test]
    public void FurnishingsAreDeterministic()
        => generator.TavernRoom(default).Furnishings().ShouldBe(generator.TavernRoom(default).Furnishings());

    /// <summary>Each tavern table, the game table among them, gets a rug of three by two tiles with its borders on the outer sides, and a hearth gets its glow before it.</summary>
    [Test]
    public void TablesGetRugsAndHearthsAGlow()
    {
        MapState tavern = generator.TavernRoom(default);
        IReadOnlyList<Furnishing> pieces = tavern.Furnishings();

        pieces.Count(piece => piece.Sprite.StartsWith("decor_rug_", StringComparison.Ordinal)).ShouldBe(7 * 6);
        pieces.ShouldContain(new Furnishing { Cell = new Cell(4, 5), Sprite = "decor_rug_1" });
        pieces.ShouldContain(new Furnishing { Cell = new Cell(3, 5), Sprite = "decor_rug_9" });
        pieces.ShouldContain(new Furnishing { Cell = new Cell(5, 6), Sprite = "decor_rug_6" });
        pieces.ShouldContain(new Furnishing { Cell = new Cell(2, 3), Sprite = "decor_hearth" });
        pieces.ShouldContain(new Furnishing { Cell = new Cell(3, 3), Sprite = "decor_hearth_east" });
    }

    /// <summary>No table or chair stands between the tavern's door and its counter.</summary>
    [Test]
    public void TheWayFromTheTavernDoorToTheCounterIsOpen()
    {
        MapState tavern = generator.TavernRoom(default);

        Enumerable.Range(4, 8).SelectMany(row => (Cell[])[new(9, row), new(10, row)]).Where(tavern.IsBlocked).ShouldBeEmpty();
    }

    /// <summary>A mat lies at every way out of a room.</summary>
    [Test]
    public void ADoorGetsAMat()
    {
        MapState home = generator.Interior("home", 1, new Cell(22, 17));

        home.Furnishings().ShouldContain(new Furnishing { Cell = home.Warps[0].From, Sprite = "decor_mat" });
    }

    /// <summary>The cave floor's litter and the rock's glints exist on the sheet.</summary>
    [Test]
    public void TheCaveLitterHasPictures()
    {
        foreach ((string kind, int count) in (ReadOnlySpan<(string, int)>)[("stone", 3), ("crack", 3), ("bones", 2), ("shroom", 2), ("puddle", 2), ("crystal", 2)])
        {
            for (int variant = 0; variant < count; variant++)
            {
                art.Has($"decor_cave{kind}{variant}").ShouldBeTrue($"{kind}{variant}");
            }
        }

        art.Region("rock").Size.ShouldBe(new Vector2(16, 16));
        art.Has("decor_beam").ShouldBeTrue();
    }

    private void Put(int x, int y, string item)
        => field.Objects[field.Index(new Cell(x, y))] = new MapObject { Kind = ObjectKind.Placed, Item = item };
}
