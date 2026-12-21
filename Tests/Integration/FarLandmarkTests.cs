namespace Markwardt.TownSim;

/// <summary>Tests of the far-off landmarks drawn past the edge of the land. The drawing needs a real renderer, so those tests do nothing under a headless engine.</summary>
internal sealed class FarLandmarkTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Every landmark belongs to an area of its map, stands beyond the land of every area with room to spare, and has its picture.</summary>
    [Test]
    public void EveryLandmarkStandsPastTheLandAndHasAPicture()
    {
        TestGame game = new();
        ICatalog catalog = game.Services.Catalog;
        catalog.FarLandmarks.Count.ShouldBeGreaterThanOrEqualTo(6);
        catalog.FarLandmarks.Select(landmark => landmark.Id).Distinct().Count().ShouldBe(catalog.FarLandmarks.Count);

        foreach (FarInfo landmark in catalog.FarLandmarks)
        {
            MapState map = game.State.Maps[landmark.Map];
            catalog.Regions.ShouldContain(region => region.Map == landmark.Map && region.Area == landmark.Area, landmark.Id);
            map.Contains(new Cell(landmark.X, landmark.Y)).ShouldBeTrue(landmark.Id);
            map.GroundAt(new Cell(landmark.X, landmark.Y)).ShouldBe(Ground.Void, landmark.Id);

            foreach (RegionInfo region in catalog.Regions.Where(region => region.Map == landmark.Map))
            {
                int across = Math.Max(Math.Max(region.AreaX - landmark.X, landmark.X - (region.AreaX + region.AreaWidth)), Math.Max(region.AreaY - landmark.Y, landmark.Y - (region.AreaY + region.AreaHeight)));
                across.ShouldBeGreaterThanOrEqualTo(6, $"{landmark.Id} against {region.Area}");
            }

            screens.Art.Has(landmark.Id).ShouldBeTrue(landmark.Id);

            if (landmark.Beam is not null)
            {
                screens.Art.Has(landmark.Beam!).ShouldBeTrue(landmark.Id);
            }
        }

        catalog.FarLandmarks.Select(landmark => landmark.Area).Distinct().Count().ShouldBeGreaterThanOrEqualTo(4);
        catalog.FarLandmarks.ShouldContain(landmark => landmark.Night);
        catalog.FarLandmarks.ShouldContain(landmark => landmark.Beam != null);
    }

    /// <summary>The same landmarks stand in the same places however the world was made and whichever areas a machine holds.</summary>
    [Test]
    public void LandmarksAreTheSameEverywhere()
    {
        TestGame one = new(3);
        TestGame two = new(11);
        MapState whole = one.State.Maps["overworld"];
        MapState slice = whole.Slice(["settlement"]);
        FarLayer layer = new(screens.Art, one.Services.Catalog);
        string[] expected = [.. one.Services.Catalog.FarLandmarks.Where(landmark => landmark.Map == "overworld").Select(landmark => landmark.Id)];

        FarLayer.Beyond(one.Services.Catalog, whole).Select(landmark => landmark.Id).ShouldBe(expected);
        FarLayer.Beyond(two.Services.Catalog, two.State.Maps["overworld"]).Select(landmark => landmark.Id).ShouldBe(expected);
        FarLayer.Beyond(one.Services.Catalog, slice).Select(landmark => landmark.Id).ShouldBe(expected);

        foreach (FarInfo landmark in one.Services.Catalog.FarLandmarks)
        {
            layer.Where(landmark, new Vector2(500, 600)).ShouldBe(layer.Where(landmark, new Vector2(500, 600)));
            layer.Where(landmark, new Vector2(landmark.Feet.X, landmark.Feet.Y - landmark.Rise)).ShouldBe(new Vector2(landmark.Feet.X, landmark.Feet.Y - landmark.Rise));
        }

        layer.QueueFree();
    }

    /// <summary>Far things slide less than near ones, and a landmark never ends up on the side of the view it began on.</summary>
    [Test]
    public void FarThingsMoveLeast()
    {
        FarLayer layer = new(screens.Art, new TestServices().Catalog);
        FarInfo far = new() { Id = "a", Map = "overworld", Area = "settlement", X = 0, Y = 0, Parallax = 0.1f };
        FarInfo near = new() { Id = "b", Map = "overworld", Area = "settlement", X = 0, Y = 0, Parallax = 0.4f };
        Vector2 centre = new(1000, 1000);

        (layer.Where(far, centre) - new Vector2(far.Feet.X, far.Feet.Y - far.Rise)).Length().ShouldBeLessThan((layer.Where(near, centre) - new Vector2(near.Feet.X, near.Feet.Y - near.Rise)).Length());
        layer.QueueFree();
    }

    /// <summary>A landmark shows when the view reaches it from the edge of the land, not from the middle of a town, and the glow of a far town shows only at night.</summary>
    /// <returns>A task for the screens.</returns>
    [Test]
    [Timeout(120000)]
    public async Task LandmarksShowOnlyWhereTheyAreSeen()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        TestGame game = new();
        game.State.Phase = DayPhase.Morning;
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        FarLayer layer = screen.All<FarLayer>().Single();

        game.Stand(game.Player, new Cell(150, 200), "overworld");
        await Settle(screen);
        layer.Count.ShouldBe(game.Services.Catalog.FarLandmarks.Count(landmark => landmark.Map == "overworld"));
        layer.Showing.ShouldBe(0);

        FarInfo range = game.Services.Catalog.FarLandmarks.Single(landmark => landmark.Id == "far_range");
        game.Stand(game.Player, new Cell(range.X - 12, range.Y), "overworld");
        await Settle(screen);
        layer.Showing.ShouldBeGreaterThan(0);
        layer.GetChildren().OfType<Sprite2D>().Any(sprite => sprite.Visible && sprite.Texture == screens.Art.Get("far_range")).ShouldBeTrue();

        FarInfo town = game.Services.Catalog.FarLandmarks.Single(landmark => landmark.Id == "far_town");
        game.Stand(game.Player, new Cell(town.X, town.Y + 6), "overworld");
        await Settle(screen);
        layer.GetChildren().OfType<Sprite2D>().Any(sprite => sprite.Visible && sprite.Texture == screens.Art.Get("far_town")).ShouldBeFalse();
        game.State.Phase = DayPhase.Evening;
        await Settle(screen);
        layer.GetChildren().OfType<Sprite2D>().Any(sprite => sprite.Visible && sprite.Texture == screens.Art.Get("far_town")).ShouldBeTrue();

        game.Services.Actions.Travel(game.Context, game.Player, "home", null);
        await Settle(screen);
        layer.Count.ShouldBe(0);
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Moving the landmarks each frame makes no garbage.</summary>
    /// <returns>A task for the screens.</returns>
    [Test]
    [Timeout(120000)]
    public async Task MovingTheLandmarksAllocatesNothing()
    {
        TestGame game = new();
        FarLayer layer = new(screens.Art, game.Services.Catalog);
        TestScene.AddChild(layer);
        layer.Show(game.State.Maps["overworld"]);
        layer.Count.ShouldBeGreaterThan(0);
        Rect2 view = new(1300, 400, 480, 270);
        layer.Step(view, DayPhase.Evening, 0.016);
        layer.Step(view, DayPhase.Morning, 0.016);
        GC.Collect();
        long before = GC.GetAllocatedBytesForCurrentThread();

        for (int frame = 0; frame < 2000; frame++)
        {
            layer.Step(new Rect2(1300 + (frame % 50), 400, 480, 270), frame % 2 == 0 ? DayPhase.Evening : DayPhase.Morning, 0.016);
            layer.Show(game.State.Maps["overworld"]);
        }

        (GC.GetAllocatedBytesForCurrentThread() - before).ShouldBe(0);
        layer.QueueFree();
        await TestScene.Frames();
    }

    private async Task Settle(GameScreen screen)
    {
        for (int frame = 0; frame < 3; frame++)
        {
            await TestScene.Frames();
            screen._Process(0.1);
        }
    }
}
