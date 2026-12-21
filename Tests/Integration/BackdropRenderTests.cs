namespace Markwardt.TownSim;

/// <summary>Tests that what is drawn beyond the land of a map out of doors is country and never the dark or the frame of a room. These need a real renderer, so they do nothing under a headless engine.</summary>
internal sealed class BackdropRenderTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The dark past the land of an outdoor map is drawn exactly as the grass it stands for would be, with no frame and no black.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    [Timeout(60000)]
    public async Task OutdoorsTheDarkIsDrawnAsCountry()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        using Image dark = await Render(Strip("overworld", Ground.Grass, Ground.Void));
        using Image country = await Render(Strip("overworld", Ground.Grass, Ground.Grass));
        Differences(dark, country).ShouldBe(0);
    }

    /// <summary>A room keeps the dark and the frame beside its floor.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    [Timeout(60000)]
    public async Task IndoorsTheDarkKeepsItsFrame()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        using Image dark = await Render(Strip("tavern_room", Ground.Floor, Ground.Void));
        using Image floor = await Render(Strip("tavern_room", Ground.Floor, Ground.Floor));
        Differences(dark, floor).ShouldBeGreaterThan(200);
    }

    /// <summary>The areas a joined player does not hold show country where they lie, with no dark and no frame.</summary>
    /// <returns>A task for the picture.</returns>
    [Test]
    [Timeout(60000)]
    public async Task AreasNotHeldAreShownAsCountry()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        TestGame game = new();
        MapState slice = game.Farm.Slice(["settlement"]);
        Cell deep = Enumerable.Range(0, slice.Width * slice.Height).Select(slice.CellAt).First(cell => cell.X > 12 && cell.Y > 8 && cell.X < slice.Width - 12 && cell.Y < slice.Height - 8 && Hollow(slice, cell));
        using Image picture = await Render(slice, deep);
        picture.Convert(Image.Format.Rgba8);
        int dark = 0;

        for (int y = 0; y < picture.GetHeight(); y++)
        {
            for (int x = 0; x < picture.GetWidth(); x++)
            {
                Color pixel = picture.GetPixel(x, y);
                dark += Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) < 0.1f ? 1 : 0;
            }
        }

        dark.ShouldBeLessThan(picture.GetWidth() * picture.GetHeight() / 50);
    }

    /// <summary>The woods that wall a place in go on past the land in the view, as trees standing on the dark tiles, and only round the view.</summary>
    /// <returns>A task for the screen.</returns>
    [Test]
    [Timeout(60000)]
    public async Task TheWoodsGoOnPastTheLand()
    {
        TestGame game = new();
        MapState map = game.Farm;
        Cell rim = Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).First(cell => map.ObjectAt(cell) is { Item: "tree_oak" } && cell.X > 20 && cell.Y > 12 && Enumerable.Range(0, 9).All(step => map.GroundAt(new Cell(cell.X + 2 + step, cell.Y)) == Ground.Void));
        game.Stand(game.Player, rim, "overworld");
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.05);
        await TestScene.Frames();
        screen._Process(0.05);

        Texture2D oak = screens.Art.Get("tree_oak");
        List<Sprite2D> trees = [.. screen.All<Sprite2D>().Where(sprite => sprite.Texture == oak || sprite.Texture is AtlasTexture)];
        List<Sprite2D> beyond = [.. trees.Where(sprite => sprite.Position.X > 32 && map.GroundAt(new Cell((int)(sprite.Position.X / 16), (int)((sprite.Position.Y - 1) / 16))) == Ground.Void)];

        beyond.Count.ShouldBeGreaterThan(10);
        screen.All<ShadowLayer>().Single(layer => layer.Name == "HinterShadows").Count.ShouldBeGreaterThan(10);
        beyond.Count(sprite => Math.Abs(sprite.Position.X - (game.Player.X * 16)) > 600 && sprite.Position.X > 32).ShouldBe(0);
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>At the land's four extremes of the open sea, the sky island and the isles the screen shows water, sky or country right out to its edges: nothing is black.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    [Timeout(300000)]
    public async Task TheEdgesOfTheSeaTheSkyAndTheIslesShowNoDark()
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

        foreach (string id in (string[])["sea", "skyholm", .. game.Services.Catalog.Islands.Select(island => island.Id)])
        {
            MapState map = game.Services.Actions.Map(game.Context, id);
            List<Cell> land = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) != Ground.Void && !map.IsBlocked(cell))];
            Cell[] probes = [land.MinBy(cell => (cell.X * 1000) + cell.Y), land.MaxBy(cell => (cell.X * 1000) - cell.Y), land.MinBy(cell => (cell.Y * 1000) + cell.X), land.MaxBy(cell => (cell.Y * 1000) - cell.X)];

            foreach (Cell probe in probes)
            {
                game.Services.Actions.Travel(game.Context, game.Player, id, probe);

                for (int frame = 0; frame < 6; frame++)
                {
                    await TestScene.Frames();
                    screen._Process(0.5);
                }

                await TestScene.Frames();
                using Image shot = TestScene.GetViewport().GetTexture().GetImage();
                shot.Convert(Image.Format.Rgba8);
                int dark = 0;
                int count = 0;

                for (int y = 0; y < shot.GetHeight() - 100; y += 4)
                {
                    for (int x = 0; x < shot.GetWidth(); x += 4)
                    {
                        Color pixel = shot.GetPixel(x, y);
                        dark += Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) < 0.08f ? 1 : 0;
                        count++;
                    }
                }

                dark.ShouldBeLessThan(count / 50, $"{id} at {probe.X},{probe.Y}");
            }
        }

        screen.QueueFree();
        await TestScene.Frames();
    }

    private bool Hollow(MapState map, Cell cell)
        => Enumerable.Range(-9, 19).All(dx => Enumerable.Range(-6, 13).All(dy => map.GroundAt(new Cell(cell.X + dx, cell.Y + dy)) == Ground.Void));

    private int Differences(Image one, Image other)
    {
        int count = 0;

        for (int y = 16; y < 112; y++)
        {
            for (int x = 128; x < 192; x++)
            {
                count += one.GetPixel(x, y) != other.GetPixel(x, y) ? 1 : 0;
            }
        }

        return count;
    }

    private MapState Strip(string id, Ground land, Ground beyond)
    {
        MapState map = new() { Id = id, Width = 12, Height = 8, Tiles = new byte[96] };

        for (int index = 0; index < map.Tiles.Length; index++)
        {
            map.Tiles[index] = (byte)(index % 12 < 6 ? land : beyond);
        }

        return map;
    }

    private async Task<Image> Render(MapState map, Cell? at = null)
    {
        Window window = TestScene.GetWindow();
        (Vector2I size, float factor) = (window.Size, window.ContentScaleFactor);
        GroundLayer layer = new(screens.Art, screens.Catalog);
        Camera2D camera = new();
        TestScene.AddChild(layer);
        TestScene.AddChild(camera);
        camera.MakeCurrent();

        try
        {
            layer.Show(map, Season.Summer, (0, 0));
            layer.Follow(new Rect2((at?.X ?? 6) * 16 - 96, (at?.Y ?? 4) * 16 - 64, 192, 128));
            window.ContentScaleFactor = 1;
            window.Size = new Vector2I(192, 128);
            await TestScene.Frames();
            camera.Position = at is { } cell ? new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 8) : new Vector2(96, 64);
            await TestScene.Frames();
            await TestScene.Frames();
            Image picture = TestScene.GetViewport().GetTexture().GetImage();
            picture.Convert(Image.Format.Rgba8);
            return picture;
        }
        finally
        {
            window.Size = size;
            window.ContentScaleFactor = factor;
            layer.QueueFree();
            camera.QueueFree();
        }
    }
}
