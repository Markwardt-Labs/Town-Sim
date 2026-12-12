namespace Markwardt.TownSim;

/// <summary>Tests that the ground is drawn again only when something it shows has changed.</summary>
internal sealed class GroundLayerTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = new(40, 36);
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private GroundLayer layer = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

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
        layer.Show(game.State.Maps["home"], Season.Winter, (0, 0)).ShouldBeTrue();
        layer.Show(game.State.Maps["home"], Season.Winter, (1, 1)).ShouldBeTrue();
        layer.Show(game.State.Maps["home"], Season.Winter, (1, 1)).ShouldBeFalse();
    }

    /// <summary>Caves with their faces, rooms with their skirting, grass with its scattered details and water with its glints all draw in every season.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WallsFacesDetailsAndGlintsDraw()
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

        layer.GetChildCount().ShouldBeGreaterThan(0);
    }
}
