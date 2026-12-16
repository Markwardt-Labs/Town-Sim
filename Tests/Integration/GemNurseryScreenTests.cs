namespace Markwardt.TownSim;

/// <summary>Tests that a gem nursery shows what it holds.</summary>
internal sealed class GemNurseryScreenTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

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
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Every gem a nursery takes has its looks, growing and grown.</summary>
    [Test]
    public void EveryGemHasItsLooks()
        => screens.Catalog.Machines.Where(recipe => recipe.Machine == "gem_nursery").SelectMany(recipe => (string[])[$"gem_nursery_{recipe.Input}", $"gem_nursery_ready_{recipe.Input}"]).Where(name => !screens.Art.Has(name)).ShouldBeEmpty();

    /// <summary>An empty, a growing and a ready nursery look different, and only those holding a gem twinkle.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANurseryShowsItsGem()
    {
        TestGame game = new();
        MapState farm = game.Farm;
        game.Clear(farm, TestAt.Of("settlement", 56, 44));
        game.Stand(game.Player, TestAt.Of("settlement", 56, 46));
        farm.Objects[farm.Index(TestAt.Of("settlement", 55, 44))] = new MapObject { Kind = ObjectKind.Placed, Item = "gem_nursery" };
        farm.Objects[farm.Index(TestAt.Of("settlement", 56, 44))] = new MapObject { Kind = ObjectKind.Placed, Item = "gem_nursery", Making = "emerald", Age = 2 };
        farm.Objects[farm.Index(TestAt.Of("settlement", 57, 44))] = new MapObject { Kind = ObjectKind.Placed, Item = "gem_nursery", Making = "ruby" };
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.05);

        Drawn(screen, "gem_nursery").ShouldBe(1);
        Enumerable.Range(0, 3).Sum(frame => Drawn(screen, "gem_nursery_emerald_work" + frame)).ShouldBe(1, "a growing gem is drawn at its work");
        Drawn(screen, "gem_nursery_ready_ruby").ShouldBe(1);
        Drawn(screen, "item_ruby").ShouldBe(1);
        Enumerable.Range(0, 12).Sum(frame => Drawn(screen, "fx_twinkle_" + frame)).ShouldBe(2);

        screen.QueueFree();
        await TestScene.Frames();
    }

    private int Drawn(GameScreen screen, string sprite)
        => screen.All<Sprite2D>().Count(node => node.Texture is AtlasTexture cut && cut.Region == screens.Art.Region(sprite));
}
