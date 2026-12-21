namespace Markwardt.TownSim;

/// <summary>Tests of how a map shows its machines at work and the moon on its water.</summary>
internal sealed class AtWorkTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private WorldView world = null!;
    private Node2D layer = null!;
    private int revision;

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
        layer = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a new game on a sunny morning.</summary>
    /// <returns>A task for the frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        game.State.Phase = DayPhase.Morning;
        game.World.Weather = Weather.Sunny;
        world = new WorldView(screens.Art, screens.Catalog, screens.Characters);
        layer = new Node2D();
        TestScene.AddChild(world);
        TestScene.AddChild(layer);
        await TestScene.Frames();
    }

    /// <summary>Takes the view down.</summary>
    /// <returns>A task for the frames.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        world.QueueFree();
        layer.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A keg with something in it works away, and stands still when empty and again once the drink is ready.</summary>
    [Test]
    public void AMachineMovesOnlyWhileItWorks()
    {
        Cell cell = TestAt.Of("settlement", 20, 20);
        game.Stand(game.Player, TestAt.Of("settlement", 20, 22));
        MapObject keg = new() { Kind = ObjectKind.Placed, Item = "keg" };
        game.Farm.Objects[game.Farm.Index(cell)] = keg;

        Seen("keg", 30).ShouldBe(["keg"]);

        keg.Making = "wine";
        keg.Age = 2;
        Seen("keg", 30).Order().ShouldBe(["keg_work0", "keg_work1", "keg_work2"]);

        keg.Age = 0;
        Seen("keg", 30).ShouldBe(["keg"]);
    }

    /// <summary>A fountain runs whether or not anyone has given it anything.</summary>
    [Test]
    public void AFountainAlwaysRuns()
    {
        game.Stand(game.Player, TestAt.Of("settlement", 20, 22));
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 20, 20))] = new MapObject { Kind = ObjectKind.Placed, Item = "fountain" };

        Seen("fountain", 30).Order().ShouldBe(["fountain_work0", "fountain_work1", "fountain_work2"]);
    }

    /// <summary>Open water does not sparkle in any weather or at any hour of an ordinary day.</summary>
    [Test]
    public void OrdinaryWaterDoesNotSparkle()
    {
        Sparkles sparkles = new(screens.Art);
        Waters open = new(_ => 16);
        Cell pool = TestAt.Of("settlement", 20, 20);
        Rect2 view = new(pool.X * 16, pool.Y * 16, 16, 16);
        game.Farm.SetGround(pool, Ground.Water);

        foreach (int day in (ReadOnlySpan<int>)[19, 20])
        {
            game.World.Day = day;

            foreach (DayPhase phase in Enum.GetValues<DayPhase>().Where(phase => day == 19 || phase != DayPhase.Evening))
            {
                foreach (Weather weather in Enum.GetValues<Weather>())
                {
                    game.State.Phase = phase;
                    game.World.Weather = weather;

                    for (int step = 0; step < 20; step++)
                    {
                        sparkles.Step(layer, game.State, game.Farm, "settlement", open, view, 1);
                    }
                }
            }
        }

        layer.GetChildCount().ShouldBe(0);
    }

    /// <summary>The full moon makes the water glint silver in the evening, and no other evening does.</summary>
    [Test]
    public void MoonlitWaterGlintsSilver()
    {
        Sparkles sparkles = new(screens.Art);
        Waters open = new(_ => 16);
        Cell pool = TestAt.Of("settlement", 20, 20);
        Rect2 view = new(pool.X * 16, pool.Y * 16, 16, 16);
        game.Farm.SetGround(pool, Ground.Water);
        game.State.Phase = DayPhase.Evening;
        game.World.Day = 19;

        sparkles.Step(layer, game.State, game.Farm, "settlement", open, view, 1);
        layer.GetChildCount().ShouldBe(0);

        game.World.Day = 20;
        sparkles.Step(layer, game.State, game.Farm, "settlement", open, view, 1);

        layer.GetChildCount().ShouldBe(1);
        layer.GetChild<Effect>(0).Modulate.B.ShouldBeGreaterThan(layer.GetChild<Effect>(0).Modulate.R);

        game.Farm.SetGround(pool, Ground.Grass);
        layer.GetChild<Effect>(0).QueueFree();
        sparkles.Step(layer, game.State, game.Farm, "settlement", open, view, 1);
        layer.GetChildCount().ShouldBe(1);
    }

    /// <summary>Lava bubbles at any hour, but only well inside a pool, and nothing else does.</summary>
    [Test]
    public void LavaBubblesWellInsideAPool()
    {
        Sparkles sparkles = new(screens.Art);
        Waters none = new(_ => 0);
        Cell pool = TestAt.Of("settlement", 20, 20);
        Rect2 view = new(pool.X * 16, pool.Y * 16, 16, 16);
        game.State.Phase = DayPhase.Evening;
        game.Farm.SetGround(pool, Ground.Lava);

        sparkles.Step(layer, game.State, game.Farm, "settlement", none, view, 1);
        layer.GetChildCount().ShouldBe(0);

        foreach (Cell side in (Cell[])[new(pool.X - 1, pool.Y), new(pool.X + 1, pool.Y), new(pool.X, pool.Y - 1), new(pool.X, pool.Y + 1)])
        {
            game.Farm.SetGround(side, Ground.Lava);
        }

        sparkles.Step(layer, game.State, game.Farm, "settlement", none, view, 1);
        layer.GetChildCount().ShouldBe(1);
        layer.GetChild<Effect>(0).Frames.Count.ShouldBe(4);
    }

    // The pictures the one thing of its sort on the map is drawn with over a couple of seconds.
    private List<string> Seen(string sprite, int looks)
    {
        string[] names = [sprite, sprite + "_work0", sprite + "_work1", sprite + "_work2"];
        Dictionary<Rect2, string> regions = names.ToDictionary(screens.Art.Region);
        HashSet<string> seen = [];
        revision++;

        for (int look = 0; look < looks; look++)
        {
            world.Refresh(game.State, game.Player.Id, revision, 0.1f);

            foreach (Sprite2D node in world.All<Sprite2D>().Where(node => !node.IsQueuedForDeletion()))
            {
                if (node.Texture is AtlasTexture picture && regions.TryGetValue(picture.Region, out string? name))
                {
                    seen.Add(name);
                }
            }
        }

        return [.. seen];
    }
}
