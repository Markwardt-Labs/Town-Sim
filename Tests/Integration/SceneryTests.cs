#if DEBUG
namespace Markwardt.TownSim;

/// <summary>Tests of the scenery that moves and of the bits that fly from a tool.</summary>
internal sealed class SceneryTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private WorldView world = null!;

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
        world = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a new game.</summary>
    /// <returns>A task for the frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        game.World.Weather = Weather.Sunny;
        world = new WorldView(screens.Art, screens.Catalog, screens.Characters);
        TestScene.AddChild(world);
        await TestScene.Frames();
    }

    /// <summary>Takes the view down.</summary>
    /// <returns>A task for the frames.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        world.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A boat on the sand only flies its pennant, and one on water rides it.</summary>
    [Test]
    public void ABoatOnWaterRidesIt()
    {
        MapState farm = game.Farm;
        Cell sand = TestAt.Of("settlement", 30, 27);
        game.Clear(farm, sand, 2);
        farm.Objects[farm.Index(sand)] = new MapObject { Kind = ObjectKind.Scenery, Item = "boat", Health = 1 };
        game.Stand(game.Player, new Cell(sand.X - 2, sand.Y));

        string[] beached = ["boat", "boat_1", "boat_2"];
        string[] afloat = ["boat_afloat", "boat_afloat_1", "boat_afloat_2", "boat_afloat_3"];
        Watch(1, beached, sand).Count.ShouldBeGreaterThan(1);
        afloat.Sum(name => Seen(name, sand)).ShouldBe(0);

        farm.SetGround(sand, Ground.Water);
        Watch(2, afloat, sand).Count.ShouldBeGreaterThan(1);
        beached.Sum(name => Seen(name, sand)).ShouldBe(0);
    }

    /// <summary>The well's bucket, the notice board's papers and a lamp's glow are never quite still.</summary>
    [Test]
    public void TheTownsFixturesStir()
    {
        game.Arrive("rowan");
        game.World.Money = 100000;
        game.Player.Inventory[0] = new ItemStack { Item = "wood", Count = 500 };
        game.Player.Inventory[1] = new ItemStack { Item = "stone", Count = 500 };
        game.Services.Settlement.Begin(game.Context, "well");
        game.Services.Settlement.Contribute(game.Context, game.Player, "well");
        game.Farm.Buildings.ShouldContain(building => building.Id == "well");
        Cell post = TestAt.Of("settlement", 30, 30);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "lamp_post" };
        game.Stand(game.Player, TestAt.Of("settlement", 30, 28));

        Watch(2, ["well", "well_1", "well_2", "well_3"]).Count.ShouldBeGreaterThan(2);
        Watch(1, ["lamp_post", "lamp_post_1", "lamp_post_2"]).Count.ShouldBe(3);
        Watch(2, ["quest_board", "quest_board_1", "quest_board_2"]).Count.ShouldBeGreaterThan(1);
    }

    /// <summary>Each thing that is struck or picked throws its own bits.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ToolsAndPickingThrowScraps()
    {
        game.Stand(game.Player, TestAt.Of("settlement", 18, 18));
        world.Refresh(game.State, game.Player.Id, 1, 0.1f);

        foreach ((string effect, string piece) in ((string, string)[])[("leaf", "fx_leaf"), ("chip", "fx_chip"), ("splinter", "fx_splinter"), ("cut", "fx_blade"), ("harvest", "fx_clod"), ("pluck", "fx_sparkle"), ("glitter", "fx_sparkle"), ("clods", "fx_clod")])
        {
            world.Spark(effect, 18, 18);
            world.All<Effect>().ShouldContain(thrown => thrown.Texture == screens.Art.Get(piece), effect);
            await Settle();
        }
    }

    /// <summary>What shakes down from a tree goes with the season: green leaves, turned ones, and in winter the snow off bare boughs.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WhatFallsFromATreeGoesWithTheSeason()
    {
        game.Stand(game.Player, TestAt.Of("settlement", 18, 18));

        foreach ((int day, string piece) in ((int, string)[])[(1, "fx_leaf"), (60, "fx_fall_leaf"), (90, "fx_snow")])
        {
            game.World.Day = day;
            world.Refresh(game.State, game.Player.Id, 1, 0.1f);
            await Settle();
            world.Spark("leaf", 18, 18);
            world.All<Effect>().ShouldContain(thrown => thrown.Texture == screens.Art.Get(piece), piece);

            if (piece != "fx_leaf")
            {
                world.All<Effect>().ShouldNotContain(thrown => thrown.Texture == screens.Art.Get("fx_leaf"), piece);
            }

            await Settle();
        }
    }

    /// <summary>Nothing is strewn in the gap of a mine's way out, though the roll of its tile would put something there.</summary>
    [Test]
    public void TheWayOutOfAMineIsBare()
    {
        GroundLayer layer = new(screens.Art, screens.Catalog);
        MapState mine = game.Services.Generator.Mine(1, 3);
        List<Cell> exits = [.. mine.Warps.Select(warp => warp.From)];
        exits.ShouldNotBeEmpty();
        exits.ShouldAllBe(cell => layer.Litter(mine, cell) == null);
        mine.Warps.Clear();
        exits.ShouldContain(cell => layer.Litter(mine, cell) != null);
        layer.Free();
    }

    private HashSet<string> Watch(int revision, string[] frames, Cell? near = null)
    {
        HashSet<string> shown = [];

        for (int step = 0; step < 80; step++)
        {
            world.Refresh(game.State, game.Player.Id, revision, 0.1f);
            shown.UnionWith(frames.Where(frame => Seen(frame, near) > 0));
        }

        return shown;
    }

    private async Task Settle()
    {
        foreach (Effect effect in world.All<Effect>().ToList())
        {
            effect.QueueFree();
        }

        await TestScene.Frames();
    }

    private int Seen(string name, Cell? near = null)
        => world.All<Sprite2D>().Count(sprite => sprite.IsVisibleInTree() && sprite.Texture == screens.Art.Get(name) && (near is not { } cell || sprite.Position.DistanceTo(new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 8)) < 48));
}
#endif
