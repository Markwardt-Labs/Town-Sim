namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of waystones, treasure marks and crafting several at once.</summary>
internal sealed class WaystoneScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell near = TestAt.Of("settlement", 15, 34);
    private readonly Cell far = TestAt.Of("settlement", 25, 34);
    private readonly List<PlayerCommand> sent = [];
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private GameMenu menu = null!;
    private FakeSession session = null!;
    private GameScreen screen = null!;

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
        player = null!;
        menu = null!;
        session = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a town, its menu and its screen.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, near, 2);
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        menu = new GameMenu(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
    }

    /// <summary>Removes them.</summary>
    /// <returns>A task for their removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        menu.QueueFree();
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The page of a stone lists the others, and none when it stands alone.</summary>
    [Test]
    public void AStoneListsTheOthers()
    {
        Raise(game.Farm, near);
        menu.Open(MenuPage.Travel, "", near);
        Refresh();
        menu.Words().ShouldContain("nowhere to send you yet");
        menu.Buttons("Go").ShouldBeEmpty();

        Raise(game.Farm, far);
        Raise(game.State.MapOf("forest")!, TestAt.Of("forest", 20, 20));
        Refresh();
        menu.Buttons("Go").Count.ShouldBe(2);
        menu.Words().ShouldContain($"{game.World.Name} (2)");
        menu.Words().ShouldContain("The forest");

        menu.Press("Go");
        sent.ShouldHaveSingleItem().Kind.ShouldBe(CommandKind.Waystone);
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The craft page offers five at once only when there is enough for more than one.</summary>
    [Test]
    public void CraftingOffersAHandful()
    {
        menu.Open(MenuPage.Craft);
        Refresh();
        menu.Buttons("x5").ShouldHaveSingleItem().Disabled.ShouldBeTrue();

        RecipeInfo recipe = screens.Catalog.Recipes.First(known => known.Teacher is null);

        foreach ((string item, int count) in recipe.Ingredients)
        {
            player.Inventory.Add(screens.Catalog.Items[item], count * 2);
        }

        Refresh();
        menu.Buttons("x5").ShouldHaveSingleItem().Disabled.ShouldBeFalse();
        menu.Press("x5");
        sent.ShouldHaveSingleItem().Number.ShouldBe(5);
    }

    /// <summary>A hunted treasure is marked on the ground and goes when it is dug.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATreasureIsMarked()
    {
        player.Treasure = new TreasureState { Map = "overworld", X = near.X, Y = near.Y };
        screen._Process(0.05);
        await TestScene.Frames();
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.GetParent().Name == "Marks");

        screen.Menu.Open(MenuPage.Map);
        screen._Process(0.05);
        await TestScene.Frames();

        player.Treasure = null;
        screen._Process(0.05);
        await TestScene.Frames();
        screen.All<Sprite2D>().ShouldNotContain(sprite => sprite.GetParent().Name == "Marks");
    }

    private void Raise(MapState map, Cell cell)
        => map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
