namespace Markwardt.TownSim;

/// <summary>Tests of what the wind moves, how forage lies and how a beast's head stays in its picture as it walks.</summary>
internal sealed class WindAndForageTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 45, 36);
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

    /// <summary>Each moving picture is the size of the still one and differs from it.</summary>
    [Test]
    public void MovingPicturesMatchTheStillOne()
    {
        foreach (string name in (string[])["weathervane", "bunting", "lantern_line", "string_lights"])
        {
            byte[] still = Pixels(name).GetData();

            foreach (string moved in (string[])[name + "_1", name + "_2"])
            {
                screens.Art.Region(moved).Size.ShouldBe(screens.Art.Region(name).Size, moved);
                Pixels(moved).GetData().ShouldNotBe(still, moved);
            }
        }
    }

    /// <summary>A beast whose horns or ears reach the top of its picture dips on its second step, head on and from behind, rather than rising out of it.</summary>
    [Test]
    public void ATallHeadDipsRatherThanBeingCutOff()
    {
        foreach (string sheet in (string[])["animal_goat_down", "animal_goat_up", "animal_alpaca_down", "animal_alpaca_up"])
        {
            Image image = Pixels(sheet);
            Top(image, 0).ShouldBe(0, sheet);
            Top(image, 1).ShouldBe(1, sheet);
        }
    }

    /// <summary>The weathervane holds still in a calm, swings round in a breeze and spins through every side in a gale.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheVaneTurnsWithTheWind()
    {
        TestGame game = new();
        game.Clear(game.Farm, spot, 6);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "weathervane" };
        game.Stand(game.Player, new Cell(spot.X - 2, spot.Y));

        game.World.Weather = Weather.Snow;
        (await Seen(game, "weathervane", "weathervane_1", "weathervane_2")).ShouldBe(["weathervane"]);

        game.World.Weather = Weather.Storm;
        (await Seen(game, "weathervane", "weathervane_1", "weathervane_2")).Count.ShouldBe(3);

        game.World.Weather = Weather.Sunny;

        while (game.World.Wind != Wind.Breezy)
        {
            game.World.Day++;
        }

        (await Seen(game, "weathervane", "weathervane_1", "weathervane_2")).Count.ShouldBe(3);
    }

    /// <summary>Forage lies with a shadow of its own, and a patch of one kind is turned both ways.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ForageLiesOnTheGroundTurnedEitherWay()
    {
        TestGame game = new();
        game.Clear(game.Farm, spot, 6);
        game.Stand(game.Player, new Cell(spot.X - 2, spot.Y));
        game.World.Weather = Weather.Sunny;

        for (int x = 0; x < 6; x++)
        {
            game.Farm.SetGround(new Cell(spot.X + x, spot.Y + 2), Ground.Grass);
        }

        GameScreen screen = await Show(game);
        int bare = screen.All<ShadowLayer>().Single(found => found.Name != "HinterShadows").Count;
        screen.QueueFree();

        for (int x = 0; x < 6; x++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(spot.X + x, spot.Y + 2))] = new MapObject { Kind = ObjectKind.Forage, Item = "coconut", Health = 1 };
        }

        screen = await Show(game);
        screen.All<ShadowLayer>().Single(found => found.Name != "HinterShadows").Count.ShouldBe(bare + 6);
        Texture2D coconut = screens.Art.Get("item_coconut");
        screen.All<Sprite2D>().Where(sprite => sprite.Texture == coconut).Select(sprite => sprite.FlipH).Distinct().Count().ShouldBe(2);

        screen.QueueFree();
        await TestScene.Frames();
    }

    private async Task<GameScreen> Show(TestGame game)
    {
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();
        return screen;
    }

    private async Task<List<string>> Seen(TestGame game, params string[] names)
    {
        GameScreen screen = await Show(game);
        HashSet<string> seen = [];

        for (int step = 0; step < 80; step++)
        {
            screen._Process(0.1);

            if (step % 2 == 0)
            {
                HashSet<Texture2D> drawn = [.. screen.All<Sprite2D>().Select(sprite => sprite.Texture)];
                seen.UnionWith(names.Where(name => drawn.Contains(screens.Art.Get(name))));
            }
        }

        screen.QueueFree();
        await TestScene.Frames();
        return [.. seen.Order(StringComparer.Ordinal)];
    }

    private Image Pixels(string name)
        => screens.Art.Sheet.GetImage().GetRegion((Rect2I)screens.Art.Region(name));

    private int Top(Image image, int frame)
    {
        int wide = image.GetWidth() / 2;
        return Enumerable.Range(0, image.GetHeight()).First(y => Enumerable.Range(frame * wide, wide).Any(x => image.GetPixel(x, y).A > 0));
    }
}
