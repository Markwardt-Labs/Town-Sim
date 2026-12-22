namespace Markwardt.TownSim;

/// <summary>Tests that the ground is drawn again only when something it shows has changed.</summary>
internal sealed class GroundLayerTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 40, 36);
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private GroundLayer layer = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        game = null!;
        layer = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a layer showing the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Clear(game.Farm, field, 2);
        layer = new GroundLayer(screens.Art, screens.Catalog);
        TestScene.AddChild(layer);
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
    }

    /// <summary>Removes the layer.</summary>
    [Cleanup]
    public void Cleanup()
        => layer.QueueFree();

    /// <summary>A building raised, or a way out moved, is drawn again even where no tile changed.</summary>
    [Test]
    public void BuildingsAndWaysOutAreNoticed()
    {
        game.Farm.Buildings.Add(new BuildingState { Id = "shed", Sprite = "shed", X = 3, Y = 3, Width = 2, Height = 2 });
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeFalse();

        game.Farm.Warps[0].From = new Cell(game.Farm.Warps[0].From.X + 1, game.Farm.Warps[0].From.Y);
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
    }

    /// <summary>A large map is drawn only around the view, and again once the view nears the edge of what is drawn.</summary>
    [Test]
    public void ALargeMapIsDrawnAroundTheView()
    {
        layer.Window.Size.ShouldBe(new Vector2I(game.Farm.Width, game.Farm.Height));

        layer.Follow(new Rect2(100 * 16, 100 * 16, 480, 270));
        Rect2I window = layer.Window;
        window.Size.X.ShouldBeLessThan(game.Farm.Width / 2);
        window.Size.Y.ShouldBeLessThan(game.Farm.Height / 2);
        window.HasPoint(new Vector2I(100, 100)).ShouldBeTrue();
        window.HasPoint(new Vector2I(130, 117)).ShouldBeTrue();

        layer.Follow(new Rect2((100 * 16) + 40, (100 * 16) + 40, 480, 270));
        layer.Window.ShouldBe(window);

        layer.Follow(new Rect2(10 * 16, 10 * 16, 480, 270));
        layer.Window.ShouldNotBe(window);
        layer.Window.HasPoint(new Vector2I(10, 10)).ShouldBeTrue();
    }

    /// <summary>Once the view is drawn nothing is drawn again as the water shimmers, though the picture shown swaps.</summary>
    [Test]
    public void TheShimmerOfWaterDrawsNothing()
    {
        game.Farm.SetGround(new Cell(field.X + 1, field.Y), Ground.Water);
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
        layer.Follow(new Rect2((field.X - 10) * 16, (field.Y - 8) * 16, 480, 270));
        Settle();

        int drawn = layer.Builds;
        int showing = layer.Showing;
        drawn.ShouldBeGreaterThan(0);

        for (int step = 0; step < 10; step++)
        {
            layer._Process(0.05);
        }

        layer.Builds.ShouldBe(drawn);
        layer.Showing.ShouldNotBe(showing);
    }

    /// <summary>A change on the ground draws again only the chunks near it, not the whole window.</summary>
    [Test]
    public void AChangeDrawsOnlyTheChunksNearIt()
    {
        layer.Follow(new Rect2((field.X - 10) * 16, (field.Y - 8) * 16, 480, 270));
        Settle();

        int drawn = layer.Builds;
        game.Farm.Soil[game.Farm.Index(field)] = new SoilState();
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
        Settle();

        (layer.Builds - drawn).ShouldBeInRange(1, 8);
    }

    /// <summary>What hangs on a back wall is drawn clear of the rail above and the skirting below, pictures level with the windows.</summary>
    [Test]
    public void WallPiecesHangWithinTheWall()
    {
        foreach (string sprite in (string[])["decor_window", "decor_frame0", "decor_wallshelf", "decor_trade_rowan"])
        {
            layer.Hung(sprite).ShouldBeInRange(4, 8, sprite);
        }

        foreach (string sprite in (string[])["decor_hangpot", "decor_sconce", "decor_mat", "decor_hearth"])
        {
            layer.Hung(sprite).ShouldBe(0, sprite);
        }
    }

    /// <summary>A change that is not on the ground, such as a machine at work, a tree felled or a bird, does not draw it again.</summary>
    [Test]
    public void ChangesOffTheGroundLeaveItBe()
    {
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeFalse();

        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Placed, Item = "furnace", Making = "copper_bar", Age = 2 };
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeFalse();

        game.Farm.Objects[game.Farm.Index(field)].Age = 1;
        game.Farm.Objects.Remove(game.Farm.Index(field));
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeFalse();
    }

    /// <summary>Soil, crops, flat things, the ground itself, the season and the home's decor each draw it again.</summary>
    [Test]
    public void ChangesOnTheGroundDrawItAgain()
    {
        int index = game.Farm.Index(field);
        game.Farm.Soil[index] = new SoilState();
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();

        game.Farm.Soil[index].Watered = true;
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();

        game.Farm.Soil[index].Crop = "parsnip";
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();

        game.Farm.Soil[index].Days = 2;
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeFalse();

        game.Farm.Soil.Remove(index);
        game.Farm.Objects[index] = new MapObject { Kind = ObjectKind.Placed, Item = "woven_rug", Dye = "red" };
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();

        game.Farm.Objects[index].Dye = "blue";
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();

        game.Farm.SetGround(new Cell(field.X + 1, field.Y), Ground.Water);
        layer.Show(game.Farm, Season.Spring, (0, 0)).ShouldBeTrue();
        layer.Show(game.Farm, Season.Winter, (0, 0)).ShouldBeTrue();
        game.State.Maps["home"].Tent = false;
        layer.Show(game.State.Maps["home"], Season.Winter, (0, 0)).ShouldBeTrue();
        layer.Show(game.State.Maps["home"], Season.Winter, (1, 1)).ShouldBeTrue();
        layer.Show(game.State.Maps["home"], Season.Winter, (1, 1)).ShouldBeFalse();
    }

    /// <summary>Each quarter of a tile takes its shape from the two sides and the diagonal beside it.</summary>
    [Test]
    public void QuartersAreShapedByTheirNeighbours()
    {
        for (int quarter = 0; quarter < 4; quarter++)
        {
            int first = 1 << (quarter * 2);
            int second = 1 << (((quarter * 2) + 6) % 8);
            int between = 1 << (((quarter * 2) + 7) % 8);

            layer.Piece(255, quarter).ShouldBeNull();
            layer.Piece(first | second | between, quarter).ShouldBeNull();
            layer.Piece(0, quarter).ShouldBe("outer");
            layer.Piece(between, quarter).ShouldBe("outer");
            layer.Piece(255 & ~first, quarter).ShouldBe("first");
            layer.Piece(255 & ~second, quarter).ShouldBe("second");
            layer.Piece(255 & ~between, quarter).ShouldBe("inner");
            layer.Piece(255 & ~(first | second), quarter).ShouldBe("outer");
        }
    }

    /// <summary>Neighbours are counted clockwise from north, and the ground past a rim is that of the neighbour beside it.</summary>
    [Test]
    public void TheGroundPastARimComesFromTheNeighbourBesideIt()
    {
        layer.Joined(field, beside => beside == new Cell(field.X, field.Y - 1)).ShouldBe(1);
        layer.Joined(field, beside => beside == new Cell(field.X + 1, field.Y)).ShouldBe(4);
        layer.Joined(field, beside => beside == new Cell(field.X - 1, field.Y - 1)).ShouldBe(128);
        layer.Joined(field, _ => true).ShouldBe(255);

        Cell north = new(field.X, field.Y - 1);
        Cell west = new(field.X - 1, field.Y);
        Cell corner = new(field.X - 1, field.Y - 1);
        layer.Beneath(game.Farm, field, 0, "first").ShouldBe(north);
        layer.Beneath(game.Farm, field, 0, "second").ShouldBe(west);
        layer.Beneath(game.Farm, field, 0, "inner").ShouldBe(corner);
        layer.Beneath(game.Farm, field, 1, "second").ShouldBe(north);

        game.Farm.SetGround(north, Ground.Sand);
        game.Farm.SetGround(west, Ground.Path);
        game.Farm.SetGround(corner, Ground.Path);
        layer.Beneath(game.Farm, field, 0, "outer").ShouldBe(corner);
        game.Farm.SetGround(corner, Ground.Water);
        layer.Beneath(game.Farm, field, 0, "outer").ShouldBe(north);
        game.Farm.SetGround(west, Ground.Sand);
        game.Farm.SetGround(corner, Ground.Path);
        layer.Beneath(game.Farm, field, 0, "outer").ShouldBe(north);
    }

    /// <summary>Grass strays onto sand from each side a meadow lies on, but not under snow.</summary>
    [Test]
    public void GrassStraysOntoSand()
    {
        Cell west = new(field.X - 1, field.Y);
        Cell north = new(field.X, field.Y - 1);
        game.Farm.SetGround(field, Ground.Sand);
        game.Farm.SetGround(west, Ground.Grass);
        game.Farm.SetGround(north, Ground.Grass);
        game.Farm.SetGround(new Cell(field.X + 1, field.Y), Ground.Sand);
        game.Farm.SetGround(new Cell(field.X, field.Y + 1), Ground.Path);

        layer.Show(game.Farm, Season.Summer, (0, 0));
        string[] strays = [.. layer.Strays(field)];
        strays.Length.ShouldBe(2);
        strays[0].ShouldStartWith("decor_fringe_w");
        strays[1].ShouldStartWith("decor_fringe_n");
        strays.ShouldAllBe(name => screens.Art.Has(name));
        layer.Strays(west).ShouldBeEmpty();

        layer.Show(game.Farm, Season.Winter, (0, 0));
        layer.Strays(field).ShouldBeEmpty();
    }

    /// <summary>The reef's floor, the sea cave and the volcano are each strewn with pictures of their own, and most tiles lie bare.</summary>
    [Test]
    public void BareFloorsAreStrewn()
    {
        foreach (Ground ground in (Ground[])[Ground.Seabed, Ground.Brine, Ground.Ash])
        {
            string?[] tiles = [.. Enumerable.Range(0, 1000).Select(roll => layer.FloorLitter(ground, roll))];
            tiles.Count(tile => tile is null).ShouldBeGreaterThan(700, $"{ground}");
            tiles.OfType<string>().Distinct().Count().ShouldBeGreaterThanOrEqualTo(5, $"{ground}");
            tiles.OfType<string>().ShouldAllBe(tile => screens.Art.Has(tile));
        }
    }

    /// <summary>Ponds, soil, ice, lava, the deep and cliffs draw with their rounded rims in every season.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(60000)]
    public async Task RoundedRimsDraw()
    {
        MapGenerator generator = game.Services.Generator;
        game.Farm.SetGround(field, Ground.Water);
        game.Farm.Soil[game.Farm.Index(new Cell(field.X + 2, field.Y))] = new SoilState { Watered = true };
        game.Farm.Soil[game.Farm.Index(new Cell(field.X + 2, field.Y + 1))] = new SoilState();
        List<MapState> maps = [game.Farm, generator.Frostpeak(3), generator.Headland(3), generator.Hollow(3), generator.Reef(3), generator.Volcano(3), generator.Ruins(3), generator.Highlands(3)];

        foreach (Season season in (Season[])[Season.Spring, Season.Winter])
        {
            foreach (MapState map in maps)
            {
                layer.Show(map, season, (0, 0)).ShouldBeTrue();
                await TestScene.Frames(2);
            }
        }
    }

    /// <summary>Higher ground hangs over lower ground beside it, lowest first, with a notch where it is only diagonal, and nothing hangs over higher ground or water.</summary>
    [Test]
    public void HigherGroundHangsOverLower()
    {
        Cell north = new(field.X, field.Y - 1);
        Cell east = new(field.X + 1, field.Y);
        Cell corner = new(field.X + 1, field.Y - 1);
        layer.Lips(field).ShouldBeEmpty();

        game.Farm.SetGround(field, Ground.Path);
        game.Farm.SetGround(north, Ground.Grass);
        game.Farm.SetGround(east, Ground.Heath);
        game.Farm.SetGround(new Cell(field.X - 1, field.Y), Ground.Path);
        game.Farm.SetGround(new Cell(field.X, field.Y + 1), Ground.Path);
        game.Farm.SetGround(new Cell(field.X - 1, field.Y - 1), Ground.Path);
        game.Farm.SetGround(new Cell(field.X - 1, field.Y + 1), Ground.Path);
        game.Farm.SetGround(corner, Ground.Path);
        game.Farm.SetGround(new Cell(field.X + 1, field.Y + 1), Ground.Snow);
        string[] lips = [.. layer.Lips(field)];
        lips.Length.ShouldBe(4);
        lips[0].ShouldStartWith("edge_heath2_");
        lips[1].ShouldStartWith("edge_grass1_");
        lips[2].ShouldBe("edge_grass_fillet1");
        lips[3].ShouldBe("edge_snow_notch2");
        screens.Art.Has("edge_grass_fillet1").ShouldBeTrue();
        screens.Art.Has("edge_tuff_fillet3").ShouldBeTrue();

        game.Farm.SetGround(east, Ground.Path);
        game.Farm.SetGround(north, Ground.Path);
        game.Farm.SetGround(corner, Ground.Scree);
        layer.Lips(field).ShouldBe(["edge_scree_notch1", "edge_snow_notch2"]);

        game.Farm.SetGround(field, Ground.Snow);
        layer.Lips(field).ShouldBeEmpty();
        game.Farm.SetGround(field, Ground.Water);
        layer.Surface(field).ShouldBeNull();
        layer.Lips(field).ShouldBeEmpty();
    }

    /// <summary>Higher ground beside the lower ground shown past a water rim hangs over it there too, whether it lies beside the tile or across the diagonal.</summary>
    [Test]
    public void LipsCarryOnPastARim()
    {
        Cell north = new(field.X, field.Y - 1);
        Cell east = new(field.X + 1, field.Y);
        Cell corner = new(field.X + 1, field.Y - 1);
        game.Farm.SetGround(field, Ground.Water);
        game.Farm.SetGround(north, Ground.Grass);
        game.Farm.SetGround(east, Ground.Path);
        game.Farm.SetGround(corner, Ground.Path);
        layer.Show(game.Farm, Season.Spring, (0, 0));

        // An outer corner with grass to the north and path to the east and across the diagonal.
        layer.RimLips(field, 1, "outer").ShouldHaveSingleItem().ShouldStartWith("edge_grass1_");
        layer.RimLips(field, 1, "inner").ShouldBeEmpty();

        // An open side to the east, water to the north and grass across the diagonal.
        game.Farm.SetGround(north, Ground.Water);
        game.Farm.SetGround(corner, Ground.Grass);
        layer.RimLips(field, 1, "first").ShouldHaveSingleItem().ShouldStartWith("edge_grass1_");

        // Where the two sides differ, the higher one hangs over the ground of the lower one shown past the corner.
        game.Farm.SetGround(north, Ground.Grass);
        game.Farm.SetGround(east, Ground.Heath);
        game.Farm.SetGround(corner, Ground.Path);
        layer.RimLips(field, 1, "outer").ShouldHaveSingleItem().ShouldStartWith("edge_grass1_");

        // Nothing hangs over water or from ground no higher than what is shown.
        game.Farm.SetGround(north, Ground.Path);
        game.Farm.SetGround(east, Ground.Path);
        game.Farm.SetGround(corner, Ground.Path);
        layer.RimLips(field, 1, "outer").ShouldBeEmpty();
        game.Farm.SetGround(north, Ground.Water);
        game.Farm.SetGround(east, Ground.Water);
        layer.RimLips(field, 1, "first").ShouldBeEmpty();
    }

    /// <summary>The headland's sea cave mouth is drawn as the cliff it is cut into, so no lip of its wet floor hangs over the path before it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheSeaCaveMouthIsSetIntoTheCliff()
    {
        MapState headland = game.State.MapOf("headland")!;
        Cell mouth = headland.Warps.First(warp => warp.Map == "seacave").From;
        headland.GroundAt(mouth).ShouldBe(Ground.Brine);
        layer.Show(headland, Season.Spring, (0, 0));
        layer.Surface(mouth).ShouldBeNull();
        layer.Lips(new Cell(mouth.X, mouth.Y + 1)).ShouldNotContain(lip => lip.StartsWith("edge_brine", StringComparison.Ordinal));
        screens.Art.Region("sea_cave_mouth").Size.ShouldBe(new Vector2(48, 32));
        await TestScene.Frames(2);

        MapState piece = game.Services.Generator.Headland(3);
        Cell inPiece = piece.Warps.First(warp => warp.Map == "seacave").From;
        layer.Show(piece, Season.Spring, (0, 0));
        layer.Surface(inPiece).ShouldNotBeNull();
    }

    /// <summary>A patch of higher ground turns an outer corner where it alone of the four tiles meeting is higher, and the others are of one kind with no loose paving among them.</summary>
    [Test]
    public void PatchesTurnTheirOuterCorners()
    {
        Cell west = new(field.X - 1, field.Y);
        Cell north = new(field.X, field.Y - 1);
        Cell corner = new(field.X - 1, field.Y - 1);

        foreach (Cell cell in (Cell[])[field, west, north, corner])
        {
            game.Farm.SetGround(cell, Ground.Path);
        }

        layer.Turn(field, 0).ShouldBeNull("one kind of ground");

        game.Farm.SetGround(field, Ground.Grass);
        layer.Turn(field, 0).ShouldBe(field);
        layer.Turn(west, 1).ShouldBe(field, "the tile beside the patch rounds the lips over it");
        layer.Turn(corner, 2).ShouldBe(field);

        game.Farm.SetGround(west, Ground.Grass);
        layer.Turn(field, 0).ShouldBeNull("the patch runs straight on");
        game.Farm.SetGround(west, Ground.Sand);
        layer.Turn(field, 0).ShouldBeNull("the lower kinds differ");
        game.Farm.SetGround(west, Ground.Water);
        layer.Turn(field, 0).ShouldBeNull();

        game.Farm.SetGround(west, Ground.Path);
        game.Farm.Objects[game.Farm.Index(west)] = new MapObject { Kind = ObjectKind.Placed, Item = "gravel_path" };
        layer.Turn(field, 0).ShouldBeNull("loose paving is drawn with its tile");
    }

    /// <summary>The kind of ground on a tile follows the season, the home's floor and loose paving.</summary>
    [Test]
    public void GroundKindsFollowWhatIsSeen()
    {
        layer.Surface(new Cell(-1, 0)).ShouldBeNull();
        layer.Surface(field).ShouldBe("grass");

        (Ground Ground, string? Kind)[] kinds =
        [
            (Ground.Path, "path"), (Ground.Stone, "stone"), (Ground.Basalt, "basalt"), (Ground.Brine, "brine"), (Ground.Dirt, "dirt"), (Ground.Mud, "mud"),
            (Ground.Scree, "scree"), (Ground.Sand, "sand"), (Ground.Dune, "dune"), (Ground.Ash, "ash"), (Ground.Shingle, "shingle"), (Ground.Seabed, "seabed"),
            (Ground.Tuff, "tuff"), (Ground.Heath, "heath"), (Ground.Alpine, "alpine"), (Ground.Snow, "snow"), (Ground.Bridge, null), (Ground.Wall, null),
        ];

        foreach ((Ground ground, string? kind) in kinds)
        {
            game.Farm.SetGround(field, ground);
            layer.Surface(field).ShouldBe(kind, ground.ToString());
        }

        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Placed, Item = "gravel_path" };
        layer.Surface(field).ShouldBe("path");
        game.Farm.Objects.Remove(game.Farm.Index(field));

        layer.Show(game.Farm, Season.Winter, (0, 0));

        foreach ((Ground ground, string kind) in ((Ground, string)[])[(Ground.Grass, "snow"), (Ground.Alpine, "snow"), (Ground.Heath, "heath_snow"), (Ground.Tuff, "tuff_snow")])
        {
            game.Farm.SetGround(field, ground);
            layer.Surface(field).ShouldBe(kind, ground.ToString());
        }

        game.Farm.SetGround(field, Ground.Tuff);
        game.Farm.SetGround(new Cell(field.X + 1, field.Y), Ground.Onsen);
        layer.Surface(field).ShouldBe("tuff_snow", "the thawed stone is a sheet over the snow");

        MapState home = game.State.Maps["home"];
        home.Tent = false;
        Cell bed = new(3, 4);
        home.SetGround(bed, Ground.Dirt);
        layer.Show(home, Season.Spring, (0, 0));
        layer.Surface(bed).ShouldBe("dirt");
        layer.Show(home, Season.Spring, (1, 0));
        layer.Surface(bed).ShouldBeNull();
    }

    /// <summary>Walls of caves, barrows and the arena, the frames of rooms, rugs and laid paving all draw with their corners.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task CornersOfWallsRoomsAndPavingDraw()
    {
        MapGenerator generator = game.Services.Generator;
        string[] paving = ["plank_path", "brick_path", "terracotta_tile", "gravel_path", "mossy_path", "path_stone"];

        for (int i = 0; i < paving.Length; i++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(field.X - 2 + i, field.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = paving[i] };
        }

        foreach (MapState map in (MapState[])[game.Farm, generator.Mine(1, 3), generator.Barrow(1, 3), generator.Arena(), generator.Interior("home", 3, default), generator.TavernRoom(default), generator.Greenhouse(default)])
        {
            layer.Show(map, Season.Spring, (0, 0)).ShouldBeTrue();
            await TestScene.Frames(2);
        }
    }

    /// <summary>A cave floor is mostly bare, and the rest is a crack, stone, puddle, bones, mushroom or crystal by the roll of its tile.</summary>
    [Test]
    public void CaveFloorsAreLitteredByTheRoll()
    {
        layer.CaveDecor(0).ShouldBe("decor_cavecrack0");
        layer.CaveDecor(3 + 100).ShouldBe("decor_cavecrack1");
        layer.CaveDecor(4).ShouldBe("decor_cavestone0");
        layer.CaveDecor(9 + 200).ShouldBe("decor_cavepuddle0");
        layer.CaveDecor(11 + 100).ShouldBe("decor_cavebones1");
        layer.CaveDecor(12).ShouldBe("decor_caveshroom0");
        layer.CaveDecor(14 + 100).ShouldBe("decor_cavecrystal1");
        layer.CaveDecor(15).ShouldBeNull();
        layer.CaveDecor(99 + 6400).ShouldBeNull();
        Enumerable.Range(0, 20000).Count(roll => layer.CaveDecor(roll * 7919) is not null).ShouldBeInRange(2400, 3600);
    }

    /// <summary>Moss grows on a few bare cave floors and on a few wall faces, from a part of the hash that the litter does not use.</summary>
    [Test]
    public void MossGrowsRarelyInCaves()
    {
        layer.CaveMoss(0, false).ShouldBe("decor_cavemoss0");
        layer.CaveMoss(6400 + 640000, false).ShouldBe("decor_cavemoss1");
        layer.CaveMoss(6400 * 4, false).ShouldBeNull();
        layer.CaveMoss(0, true).ShouldBe("decor_cavemoss2");
        layer.CaveMoss((6400 * 19) + 640000, true).ShouldBe("decor_cavemoss3");
        layer.CaveMoss(6400 * 20, true).ShouldBeNull();
        Enumerable.Range(0, 20000).Count(roll => layer.CaveMoss(roll * 7919, false) is not null).ShouldBeInRange(400, 1200);
        Enumerable.Range(0, 20000).Count(roll => layer.CaveMoss(roll * 7919, true) is not null).ShouldBeInRange(3000, 5000);
        screens.Art.Has("decor_cavemoss0").ShouldBeTrue();
        screens.Art.Has("decor_cavemoss3").ShouldBeTrue();
    }

    /// <summary>Furniture that moves a window or a rug draws a room again, and a rug under a table appears with the table.</summary>
    [Test]
    public void FurnishingChangesDrawARoomAgain()
    {
        MapState tavern = game.Services.Generator.TavernRoom(default);
        layer.Show(tavern, Season.Spring, (0, 0)).ShouldBeTrue();
        layer.Show(tavern, Season.Spring, (0, 0)).ShouldBeFalse();

        tavern.Objects.Remove(tavern.Index(new Cell(4, 5)));
        layer.Show(tavern, Season.Spring, (0, 0)).ShouldBeTrue();
    }

    /// <summary>The meadow's tint stays within ten percent, changes only a little from one cell to the next, repeats for the same map and differs between maps.</summary>
    [Test]
    public void GrassBrightnessIsSoftAndSteady()
    {
        float lightest = 1;
        float darkest = 1;
        float steepest = 0;

        for (int y = 0; y < 60; y++)
        {
            for (int x = 0; x < 60; x++)
            {
                float here = layer.Brightness(x, y);
                lightest = Math.Max(lightest, here);
                darkest = Math.Min(darkest, here);
                steepest = Math.Max(steepest, Math.Abs(here - layer.Brightness(x + 1, y)));
                layer.Lushness(x, y).ShouldBeInRange(0f, 1f);
                layer.Bloom(x, y).ShouldBeInRange(0f, 1f);
            }
        }

        lightest.ShouldBeInRange(1.04f, 1.1001f);
        darkest.ShouldBeInRange(0.8999f, 0.96f);
        steepest.ShouldBeLessThan(0.05f);

        float[] farm = [.. Enumerable.Range(0, 40).Select(step => layer.Lushness(step * 3.5f, step))];
        layer.Show(game.Farm, Season.Summer, (0, 0));
        farm.ShouldBe([.. Enumerable.Range(0, 40).Select(step => layer.Lushness(step * 3.5f, step))]);

        layer.Show(game.State.Maps["home"], Season.Spring, (0, 0));
        farm.ShouldNotBe([.. Enumerable.Range(0, 40).Select(step => layer.Lushness(step * 3.5f, step))]);
    }

    /// <summary>Lush meadow gets clumps, dry meadow gets twigs and stones, drifts of flowers keep to one colour, and fall has none.</summary>
    [Test]
    public void GrassDetailFollowsTheMeadow()
    {
        layer.GrassDecor(5, 0.8f, 0.1f, 0, false).ShouldBe("decor_clump0");
        layer.GrassDecor(12 + 100, 0.8f, 0.1f, 0, false).ShouldBe("decor_grass1");
        layer.GrassDecor(23, 0.8f, 0.1f, 0, false).ShouldBe("decor_weed0");
        layer.GrassDecor(26 + 100, 0.8f, 0.1f, 0, false).ShouldBe("decor_pebble1");
        layer.GrassDecor(60, 0.8f, 0.1f, 0, false).ShouldBeNull();

        layer.GrassDecor(2, 0.2f, 0.1f, 0, false).ShouldBe("decor_grass0");
        layer.GrassDecor(9, 0.2f, 0.1f, 0, false).ShouldBe("decor_pebble0");
        layer.GrassDecor(13 + 200, 0.2f, 0.1f, 0, false).ShouldBe("decor_twig2");
        layer.GrassDecor(15, 0.2f, 0.1f, 0, false).ShouldBe("decor_weed0");
        layer.GrassDecor(50, 0.2f, 0.1f, 0, false).ShouldBeNull();

        layer.GrassDecor(3, 0.5f, 0.1f, 0, false).ShouldBe("decor_grass0");
        layer.GrassDecor(15, 0.5f, 0.1f, 0, false).ShouldBe("decor_weed0");
        layer.GrassDecor(17, 0.5f, 0.1f, 0, false).ShouldBe("decor_pebble0");
        layer.GrassDecor(19 + 100, 0.5f, 0.1f, 0, false).ShouldBe("decor_twig1");
        layer.GrassDecor(21 + 300, 0.5f, 0.1f, 0, false).ShouldBe("decor_flower3");
        layer.GrassDecor(21, 0.5f, 0.1f, 0, true).ShouldBeNull();
        layer.GrassDecor(40, 0.5f, 0.1f, 0, false).ShouldBeNull();

        layer.GrassDecor(10, 0.5f, 0.9f, 2, false).ShouldBe("decor_posy20");
        layer.GrassDecor(10 + 100, 0.5f, 0.9f, 6, false).ShouldBe("decor_posy21");
        layer.GrassDecor(50, 0.5f, 0.9f, 2, false).ShouldBeNull();
        layer.GrassDecor(10, 0.5f, 0.9f, 2, true).ShouldBe("decor_grass0");

        Enumerable.Range(0, 5000).Count(roll => layer.GrassDecor(roll * 7919, 0.5f, 0.9f, 1, false)?.StartsWith("decor_posy1", StringComparison.Ordinal) == true).ShouldBeInRange(1500, 2100);
    }

    /// <summary>A path with water on both its sides is kerbed along them, and one that only runs along a shore is not.</summary>
    [Test]
    public void OnlyCausewaysAreKerbed()
    {
        MapState map = Drawn(
            "~~PP~~",
            "~~PPPP",
            "~~~~~~");
        layer.Show(map, Season.Spring, (0, 0));

        layer.Kerbed(new Cell(2, 0), -1).ShouldBeTrue();
        layer.Kerbed(new Cell(3, 0), 1).ShouldBeTrue();
        layer.Kerbed(new Cell(2, 0), 1).ShouldBeFalse();
        layer.Kerbed(new Cell(2, 1), -1).ShouldBeFalse();
    }

    /// <summary>A deck runs the way more of it carries on, with beams on its open sides but none where deck or a path leads onto it.</summary>
    [Test]
    public void DecksRunTheirLengthAndAreRailedWhereOpen()
    {
        MapState map = game.Farm;

        for (int y = field.Y - 2; y <= field.Y + 2; y++)
        {
            for (int x = field.X - 2; x <= field.X + 2; x++)
            {
                map.SetGround(new Cell(x, y), Ground.Water);
            }
        }

        for (int step = -2; step <= 2; step++)
        {
            map.SetGround(new Cell(field.X, field.Y + step), Ground.Bridge);
            map.SetGround(new Cell(field.X + 1, field.Y + step), Ground.Bridge);
        }

        layer.Show(map, Season.Spring, (0, 0)).ShouldBeTrue();
        layer.DeckTile(field).ShouldBe("bridge_v1");
        layer.DeckTile(new Cell(field.X + 1, field.Y)).ShouldBe("bridge_v2");

        map.SetGround(new Cell(field.X - 1, field.Y), Ground.Path);
        layer.DeckTile(field).ShouldBe("bridge_v0");

        Cell across = new(field.X - 1, field.Y + 2);

        for (int x = field.X - 2; x <= field.X + 2; x++)
        {
            map.SetGround(new Cell(x, across.Y), Ground.Bridge);
        }

        layer.DeckTile(across).ShouldBe("bridge_h3");
    }

    /// <summary>Bare earth is scuffed and littered, and a path carries prints, stones and clods.</summary>
    [Test]
    public void EarthAndPathsCarryTheirMarks()
    {
        layer.DirtDecor(3 + 100).ShouldBe("decor_clod1");
        layer.DirtDecor(10).ShouldBe("decor_pebble0");
        layer.DirtDecor(13 + 200).ShouldBe("decor_dirtstone2");
        layer.DirtDecor(16 + 300).ShouldBe("decor_print3");
        layer.DirtDecor(19 + 100).ShouldBe("decor_twig1");
        layer.DirtDecor(20 + 100).ShouldBe("decor_gravel1");
        layer.DirtDecor(25 + 200).ShouldBe("decor_dirttuft2");
        ((string[])["dirt1", "dirt2", "dirt3", "decor_gravel2", "decor_dirttuft2"]).ShouldAllBe(name => screens.Art.Has(name));
        layer.DirtDecor(50).ShouldBeNull();

        layer.PathDecor(1 + 300).ShouldBe("decor_print3");
        layer.PathDecor(4 + 200).ShouldBe("decor_dirtstone2");
        layer.PathDecor(7).ShouldBe("decor_clod0");
        layer.PathDecor(50).ShouldBeNull();
    }

    /// <summary>Caves with their faces, rooms with their skirting, grass with its scattered details and water all draw in every season.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(60000)]
    public async Task WallsFacesAndDetailsDraw()
    {
        MapGenerator generator = game.Services.Generator;
        List<MapState> maps = [game.Farm, game.State.Maps["home"], generator.Mine(1, 3), generator.Mine(12, 3), generator.Arena(), generator.Volcano(3), generator.Coast(3)];

        foreach (Season season in Enum.GetValues<Season>())
        {
            foreach (MapState map in maps)
            {
                layer.Show(map, season, (0, 0));
                await TestScene.Frames(2);
            }
        }

        layer.Window.Size.ShouldBe(new Vector2I(maps[^1].Width, maps[^1].Height));
    }

    /// <summary>A plain lake, drawn over several beats of its animation, shows no near white pixel: ordinary water never sparkles. This needs a real renderer, so it does nothing under a headless engine.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    [Timeout(60000)]
    public async Task APlainLakeShowsNoWhitePixels()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        MapState lake = new() { Id = "overworld", Width = 40, Height = 30, Tiles = new byte[40 * 30] };
        Array.Fill(lake.Tiles, (byte)Ground.Water);
        GroundLayer water = new(screens.Art, screens.Catalog);
        Camera2D camera = new() { Position = new Vector2(320, 240) };
        TestScene.AddChild(water);
        TestScene.AddChild(camera);
        camera.MakeCurrent();
        water.Show(lake, Season.Summer, (0, 0));
        int bright = 0;

        try
        {
            for (int beat = 0; beat < 12; beat++)
            {
                water._Process(0.5);
                await TestScene.Frames(2);
                using Image picture = TestScene.GetViewport().GetTexture().GetImage();
                picture.Convert(Image.Format.Rgb8);
                ReadOnlySpan<byte> data = picture.GetData();

                for (int at = 0; at < data.Length; at += 3)
                {
                    if (Math.Min(data[at], Math.Min(data[at + 1], data[at + 2])) > 170)
                    {
                        bright++;
                    }
                }
            }
        }
        finally
        {
            water.QueueFree();
            camera.QueueFree();
        }

        bright.ShouldBe(0);
    }

    /// <summary>A plain stretch of dirt, drawn with all its litter, has no soft dark blotch: no 8 by 8 patch of it is much darker, by its median, than the patches just beside it, which the broad light and dark tints of the earth never are, and which a small crisp twig or print never is. This needs a real renderer, so it does nothing under a headless engine.</summary>
    /// <returns>A task for the picture.</returns>
    [Test]
    [Timeout(60000)]
    public async Task DirtShowsNoDarkBlotches()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        MapState dirt = new() { Id = "overworld", Width = 60, Height = 40, Tiles = new byte[60 * 40] };
        Array.Fill(dirt.Tiles, (byte)Ground.Dirt);
        GroundLayer ground = new(screens.Art, screens.Catalog);
        Camera2D camera = new() { Position = new Vector2(480, 320) };
        TestScene.AddChild(ground);
        TestScene.AddChild(camera);
        camera.MakeCurrent();
        ground.Show(dirt, Season.Summer, (0, 0));
        Window window = TestScene.GetWindow();
        (Vector2I size, float factor) = (window.Size, window.ContentScaleFactor);
        float deepest = 0;

        try
        {
            window.Size = new Vector2I(960, 540);
            window.ContentScaleFactor = 1;
            await TestScene.Frames(2);
            using Image picture = TestScene.GetViewport().GetTexture().GetImage();
            picture.Convert(Image.Format.Rgb8);
            int width = picture.GetWidth() / 2;
            int height = picture.GetHeight() / 2;
            float[,] light = new float[width, height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color color = picture.GetPixel(x * 2, y * 2);
                    light[x, y] = (0.299f * color.R) + (0.587f * color.G) + (0.114f * color.B);
                }
            }

            // The window is twice the game's 480 by 270 view, so every other pixel is one game pixel.
            // The median, unlike the mean, is not moved by a twig, a stone or a print, which cover only a few of a patch's pixels, but a soft smudge darkens most of them.
            float Median(int x, int y)
            {
                Span<float> values = stackalloc float[64];

                for (int at = 0; at < 64; at++)
                {
                    values[at] = light[x + (at % 8), y + (at / 8)];
                }

                values.Sort();
                return values[32];
            }

            for (int y = 10; y + 18 <= height; y += 2)
            {
                for (int x = 10; x + 18 <= width; x += 2)
                {
                    float around = (Median(x - 10, y) + Median(x + 10, y) + Median(x, y - 10) + Median(x, y + 10)) / 4;
                    deepest = Math.Max(deepest, around - Median(x, y));
                }
            }
        }
        finally
        {
            window.Size = size;
            window.ContentScaleFactor = factor;
            ground.QueueFree();
            camera.QueueFree();
        }

        deepest.ShouldBeLessThan(0.05f);
    }

    /// <summary>The open water of a pool stops at its painted bank, well inside the tiles of water that meet the land, and no water shows under a deck.</summary>
    [Test]
    public void OpenWaterStopsAtTheBank()
    {
        for (int y = -3; y <= 3; y++)
        {
            for (int x = -3; x <= 3; x++)
            {
                game.Farm.SetGround(new Cell(field.X + x, field.Y + y), Math.Abs(x) <= 2 && Math.Abs(y) <= 2 ? Ground.Water : Ground.Grass);
            }
        }

        game.Farm.SetGround(new Cell(field.X + 1, field.Y), Ground.Bridge);
        layer.Show(game.Farm, Season.Spring, (0, 0));
        float Depth(int x, int y, int across, int down) => layer.Depth(new Vector2(((field.X + x) * 16) + across, ((field.Y + y) * 16) + down));

        Depth(0, 0, 8, 8).ShouldBeGreaterThan(16);
        Depth(3, 0, 12, 8).ShouldBeLessThan(0);
        Depth(1, 0, 8, 8).ShouldBeLessThan(0);
        // The corner of a pool is rounded off, so the corner of its corner tile is bank or land.
        Depth(-2, -2, 1, 1).ShouldBeLessThan(0);
        layer.Depth(new Vector2(-40, -40)).ShouldBeLessThan(0);
    }

    /// <summary>For every one of the 256 sets of neighbours, each quarter of a tile of a patch, wall or cliff gets the one piece its two sides and its corner call for: a rounded corner when both sides are open, the open side's edge when one is, a nub when only the corner is, and nothing inside the patch, so that a closed side never has a rim and an open one always does.</summary>
    [Test]
    public void EveryNeighbourhoodHasAPieceForEachQuarter()
    {
        for (int joined = 0; joined < 256; joined++)
        {
            for (int quarter = 0; quarter < 4; quarter++)
            {
                bool first = (joined & (1 << (quarter * 2))) != 0;
                bool second = (joined & (1 << (((quarter * 2) + 6) % 8))) != 0;
                bool between = (joined & (1 << (((quarter * 2) + 7) % 8))) != 0;
                string? expected = (first, second, between) switch
                {
                    (false, false, _) => "outer",
                    (false, true, _) => "first",
                    (true, false, _) => "second",
                    (true, true, false) => "inner",
                    _ => null,
                };

                layer.Piece(joined, quarter).ShouldBe(expected, $"mask {joined} quarter {quarter}");
            }
        }
    }

    /// <summary>Every tile of rock that stands over open ground shows its face, a single one at a step too, and rock that carries on to the south shows none.</summary>
    [Test]
    public void RockOverOpenGroundAlwaysShowsItsFace()
    {
        MapState map = Drawn(
            "..........",
            ".RRRRRRR..",
            ".RRRRRRR..",
            ".RRRRRR...",
            "..........");
        layer.Show(map, Season.Spring, (0, 0));

        layer.Faces(new Cell(7, 2), Ground.Cliff).ShouldBeTrue();
        layer.Faces(new Cell(1, 3), Ground.Cliff).ShouldBeTrue();
        layer.Faces(new Cell(6, 3), Ground.Cliff).ShouldBeTrue();
        layer.Faces(new Cell(6, 2), Ground.Cliff).ShouldBeFalse();
        layer.Faces(new Cell(7, 1), Ground.Cliff).ShouldBeFalse();
        layer.Returns(new Cell(6, 2), 1).ShouldBeTrue();
    }

    /// <summary>A large mountain rises in terraces, each with its own wall over the ledge below, its own rim and its shade, while a small rise has one level only.</summary>
    [Test]
    public void LargeMountainsRiseInTerraces()
    {
        string[] rows = [.. Enumerable.Range(0, 26).Select(y => new string([.. Enumerable.Range(0, 40).Select(x => (x is >= 2 and < 22 && y is >= 2 and < 22) || (x is >= 28 and < 34 && y is >= 2 and < 8) ? 'R' : '.')]))];
        layer.Show(Drawn(rows), Season.Spring, (0, 0));

        layer.Height(new Cell(0, 0)).ShouldBe(0);
        layer.Height(new Cell(2, 12)).ShouldBe(1);
        layer.Height(new Cell(12, 12)).ShouldBeGreaterThanOrEqualTo(3);
        layer.Height(new Cell(31, 5)).ShouldBe(1);

        Cell brink = Enumerable.Range(12, 10).Select(y => new Cell(12, y)).First(cell => layer.Height(new Cell(cell.X, cell.Y + 1)) < layer.Height(cell));
        Cell below = new(brink.X, brink.Y + 1);
        layer.Faces(brink, Ground.Cliff).ShouldBeTrue();
        layer.Faces(below, Ground.Cliff).ShouldBeFalse();
        (layer.Continuing(brink, Ground.Cliff) & (1 << 4)).ShouldBe(0);
        layer.Shadow(below, 8, 0).ShouldBeGreaterThan(0);
        layer.Shadow(brink, 8, 8).ShouldBe(0);
    }

    /// <summary>Where a face ends against rock that comes forward, that rock turns the corner for it, on whichever side the face is, and no other tile does.</summary>
    [Test]
    public void RockThatComesForwardTurnsTheCornerOfAFace()
    {
        MapState map = Drawn(
            "..........",
            ".RRRRRRRR.",
            "...RRRR...",
            "..........");
        layer.Show(map, Season.Spring, (0, 0));

        List<(int X, int Y, int Side)> turns = [];

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                turns.AddRange(((int[])[-1, 1]).Where(side => layer.Returns(new Cell(x, y), side)).Select(side => (x, y, side)));
            }
        }

        turns.ShouldBe([(3, 1, -1), (6, 1, 1)]);
    }

    /// <summary>The shadow of a wall face is a faint shade, at most twelve percent, that fades smoothly with distance over eight pixels below the face and a few past its ends, with no jump between pixels or across the edge between two tiles, and falls nowhere else.</summary>
    [Test]
    public void WallShadowsAreFaintAndFadeWithoutSteps()
    {
        MapState map = Drawn(
            "..........",
            ".RRRR.....",
            ".RRRR.....",
            "..........",
            "..........");
        layer.Show(map, Season.Spring, (0, 0));
        float Shade(int x, int y) => layer.Shadow(new Cell(x / 16, y / 16), x % 16, y % 16);
        float most = 0;

        for (int y = 0; y < 5 * 16; y++)
        {
            for (int x = 0; x < 10 * 16; x++)
            {
                most = Math.Max(most, Shade(x, y));
                Shade(x, y).ShouldBeInRange(0, 0.12f);

                if (y < 3 * 16)
                {
                    Shade(x, y).ShouldBe(0, $"above the face at {x},{y}");
                }

                if (x > 0)
                {
                    Math.Abs(Shade(x, y) - Shade(x - 1, y)).ShouldBeLessThan(0.04f, $"across at {x},{y}");
                }

                if (y > 3 * 16)
                {
                    Math.Abs(Shade(x, y) - Shade(x, y - 1)).ShouldBeLessThan(0.04f, $"down at {x},{y}");
                }
            }
        }

        most.ShouldBeGreaterThan(0.1f);

        for (int y = (3 * 16) + 1; y < (3 * 16) + 8; y++)
        {
            Shade(2 * 16, y).ShouldBeLessThanOrEqualTo(Shade(2 * 16, y - 1));
        }

        Shade(2 * 16, (3 * 16) + 8).ShouldBe(0);
        Shade(2 * 16, (3 * 16) + 15).ShouldBe(0);
        Shade(2 * 16, 4 * 16).ShouldBe(0);
        Shade((5 * 16) + 1, (3 * 16) + 1).ShouldBeGreaterThan(0);
        Shade((5 * 16) + 1, (3 * 16) + 1).ShouldBeLessThan(Shade(2 * 16, 3 * 16));
        Shade((5 * 16) + 7, (3 * 16) + 1).ShouldBe(0);
        Shade((1 * 16) - 1, (3 * 16) + 1).ShouldBeGreaterThan(0);
        Shade((1 * 16) - 6, (3 * 16) + 1).ShouldBe(0);
        Shade((5 * 16) + 1, (2 * 16) + 8).ShouldBe(0);
        Shade((1 * 16) - 1, (2 * 16) + 8).ShouldBe(0);
    }

    /// <summary>Only a wall that shows a face shades the ground: not the flank of a block, and an inner corner is shaded below the face beside it alone.</summary>
    [Test]
    public void OnlyFacesCastShadows()
    {
        MapState map = Drawn(
            "..........",
            ".RRRRRR...",
            ".RRRRRR...",
            ".RR.......",
            ".RR.......",
            "..........");
        layer.Show(map, Season.Spring, (0, 0));
        float Shade(int x, int y) => layer.Shadow(new Cell(x / 16, y / 16), x % 16, y % 16);

        Shade((3 * 16) + 8, 3 * 16).ShouldBeGreaterThan(0.1f);
        Shade((3 * 16) + 8, (3 * 16) + 9).ShouldBe(0);
        Shade((3 * 16) + 1, (4 * 16) + 1).ShouldBe(0);
        Shade((3 * 16) + 8, (4 * 16) + 8).ShouldBe(0);
        Shade((1 * 16) + 8, 5 * 16).ShouldBeGreaterThan(0.1f);
        Shade((3 * 16) + 1, (5 * 16) + 1).ShouldBeGreaterThan(0);
        Shade((7 * 16) + 8, (1 * 16) + 8).ShouldBe(0);
        Shade((3 * 16) + 8, 16 + 8).ShouldBe(0);
    }

    /// <summary>Water that meets rock cliff runs square up to it, its bank straight along the cliff, while the bank beside open ground keeps its natural curve.</summary>
    [Test]
    public void WaterIsSquareAgainstCliffAndNaturalAgainstGround()
    {
        string[] rows = [.. Enumerable.Range(0, 9).Select(row => row is >= 2 and <= 6 ? "..~~~~~RRR.." : "............")];
        MapState cliff = Drawn(rows);
        MapState ground = Drawn([.. rows.Select(row => row.Replace('R', '.'))]);
        float Edge(MapState map, int y)
        {
            layer.Show(map, Season.Spring, (0, 0));
            return Enumerable.Range(0, 16).Min(down => layer.Depth(new Vector2((6 * 16) + 15.5f, (y * 16) + down + 0.5f)));
        }

        Edge(cliff, 4).ShouldBeGreaterThan(40);
        Edge(cliff, 3).ShouldBeGreaterThan(40);
        Edge(ground, 4).ShouldBeLessThan(8);
        Edge(ground, 3).ShouldBeLessThan(8);

        MapState corner = Drawn([.. rows.Select((row, y) => y == 2 ? "..~~~~~....." : row)]);
        layer.Show(corner, Season.Spring, (0, 0));
        layer.Depth(new Vector2((6 * 16) + 15.5f, (3 * 16) + 8.5f)).ShouldBeGreaterThan(8);
        layer.Depth(new Vector2((6 * 16) + 8.5f, (2 * 16) + 0.5f)).ShouldBeLessThan(0);
    }

    /// <summary>Rock cliff draws the same rim, outline and corner pieces against liquid as against grass, on every side and corner and for every set of neighbours, while a wall still runs square into liquid.</summary>
    [Test]
    public void RockHasItsRimAgainstLiquid()
    {
        (int X, int Y)[] sides = [(0, -1), (1, -1), (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1)];

        MapState Around(Ground centre, Ground rest, int open, Ground other)
        {
            MapState map = new() { Id = "overworld", Width = 3, Height = 3, Tiles = new byte[9] };
            Array.Fill(map.Tiles, (byte)rest);
            map.Tiles[4] = (byte)centre;

            for (int bit = 0; bit < 8; bit++)
            {
                map.Tiles[((1 + sides[bit].Y) * 3) + 1 + sides[bit].X] = (byte)((open & (1 << bit)) != 0 ? other : rest);
            }

            return map;
        }

        foreach (Ground rock in (Ground[])[Ground.Cliff, Ground.Crag, Ground.Bluff])
        {
            foreach (Ground liquid in (Ground[])[Ground.Water, Ground.Lava, Ground.Chasm, Ground.Spring, Ground.Onsen])
            {
                for (int open = 0; open < 256; open++)
                {
                    layer.Show(Around(rock, rock, open, Ground.Grass), Season.Spring, (0, 0));
                    int beside = layer.Continuing(new Cell(1, 1), rock);
                    layer.Show(Around(rock, rock, open, liquid), Season.Spring, (0, 0));
                    int against = layer.Continuing(new Cell(1, 1), rock);

                    against.ShouldBe(beside, $"{rock} beside {liquid}, open {open}");
                    against.ShouldBe(255 & ~open, $"{rock} beside {liquid}, open {open}");

                    for (int quarter = 0; quarter < 4; quarter++)
                    {
                        layer.Piece(against, quarter).ShouldBe(layer.Piece(beside, quarter));
                    }
                }
            }
        }

        layer.Show(Around(Ground.Wall, Ground.Water, 255, Ground.Water), Season.Spring, (0, 0));
        layer.Continuing(new Cell(1, 1), Ground.Wall).ShouldBe(255);
    }

    /// <summary>A face stands in the water below it, and no shade falls on liquid.</summary>
    [Test]
    public void FacesStandInWaterAndShadeNoLiquid()
    {
        MapState map = Drawn(
            ".RRRR.",
            ".RRRR.",
            ".~~~~.",
            ".~~~~.");
        layer.Show(map, Season.Spring, (0, 0));

        layer.Faces(new Cell(2, 1), Ground.Cliff).ShouldBeTrue();

        for (int y = 0; y < 16; y++)
        {
            layer.Shadow(new Cell(2, 2), 8, y).ShouldBe(0);
        }
    }

    /// <summary>The rim of rock cliff is drawn over the edge of the water beside it: the pixels of the rock's outer columns are the same beside water as beside grass, and include the dark outline. This needs a real renderer, so it does nothing under a headless engine.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    [Timeout(60000)]
    public async Task TheRimOfRockIsNotCoveredByWater()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        string[] rows = ["RRR...", "RRR...", "RRR...", "RRR..."];
        Window window = TestScene.GetWindow();
        (Vector2I size, float factor) = (window.Size, window.ContentScaleFactor);
        Camera2D camera = new();
        layer.Visible = false;
        TestScene.AddChild(camera);
        camera.MakeCurrent();

        async Task<Image> Render(char beside)
        {
            GroundLayer drawn = new(screens.Art, screens.Catalog);
            TestScene.AddChild(drawn);
            drawn.Show(Drawn([.. rows.Select(row => row.Replace('.', beside))]), Season.Spring, (0, 0));
            window.ContentScaleFactor = 1;
            window.Size = new Vector2I(96, 64);
            await TestScene.Frames();
            camera.Position = TestScene.GetViewport().GetVisibleRect().Size / 2;
            await TestScene.Frames();
            await TestScene.Frames();
            Image picture = TestScene.GetViewport().GetTexture().GetImage();
            picture.Convert(Image.Format.Rgba8);
            drawn.QueueFree();
            return picture;
        }

        try
        {
            using Image water = await Render('~');
            using Image grass = await Render('.');

            for (int y = 16; y < 48; y++)
            {
                for (int x = 40; x < 48; x++)
                {
                    Color pixel = water.GetPixel(x, y);
                    pixel.ShouldBe(grass.GetPixel(x, y), $"pixel {x},{y}");
                }

            }

            Enumerable.Range(16, 32).Count(y => Math.Max(water.GetPixel(47, y).R, Math.Max(water.GetPixel(47, y).G, water.GetPixel(47, y).B)) < 0.2f).ShouldBeGreaterThan(8);
        }
        finally
        {
            window.Size = size;
            window.ContentScaleFactor = factor;
            camera.QueueFree();
        }
    }

    /// <summary>The terraces kept for a map that was walked out of are used again only while its ground is as it was.</summary>
    [Test]
    public void KeptTerracesAreForgottenOnceTheGroundChanges()
    {
        MapState mountain = Drawn(".....", ".RRR.", ".RRR.", ".....");
        MapState meadow = Drawn(".....");
        meadow.Id = "meadow";

        layer.Show(mountain, Season.Spring, (0, 0));
        layer.Height(new Cell(2, 1)).ShouldBe(1);
        layer.Show(meadow, Season.Spring, (0, 0));
        layer.Show(mountain, Season.Spring, (0, 0));
        layer.Height(new Cell(2, 1)).ShouldBe(1);

        layer.Show(meadow, Season.Spring, (0, 0));
        mountain.SetGround(new Cell(2, 1), Ground.Grass);
        layer.Show(mountain, Season.Spring, (0, 0));
        layer.Height(new Cell(2, 1)).ShouldBe(0);
    }

    private MapState Drawn(params string[] rows)
    {
        MapState map = new() { Id = "overworld", Width = rows[0].Length, Height = rows.Length, Tiles = new byte[rows[0].Length * rows.Length] };

        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                map.Tiles[(y * map.Width) + x] = (byte)(rows[y][x] switch { 'R' => Ground.Cliff, '~' => Ground.Water, 'P' => Ground.Path, _ => Ground.Grass });
            }
        }

        return map;
    }

    private void Settle()
    {
        for (int step = 0; step < 400; step++)
        {
            layer._Process(0.001);
        }
    }
}
