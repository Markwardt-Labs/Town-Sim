namespace Markwardt.TownSim;

/// <summary>Tests of waystones raised in a neighbor's room.</summary>
internal sealed class WaystoneRoomTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private GameMenu menu = null!;
    private TestGame game = null!;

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
        menu = null!;
        game = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a town and its menu.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        menu = new GameMenu(screens, _ => { }) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
    }

    /// <summary>Removes the menu.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A stone in a neighbor's home is listed under their name.</summary>
    [Test]
    public void ARoomIsNamedForItsOwner()
    {
        game.Arrive("rowan");
        MapState room = game.Services.Actions.Map(game.Context, "house_rowan");
        room.Objects[room.Index(TestAt.Of("settlement", 4, 4))] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };

        // The list is read at a stone, and shuts where there is none.
        Cell here = TestAt.Of("settlement", 30, 24);
        game.Farm.Objects[game.Farm.Index(here)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };
        menu.Open(MenuPage.Travel, "", here);
        menu.Refresh(game.State, game.Player, "A test status.");

        menu.Words().ShouldContain("Rowan's home");
        menu.Words().ShouldNotContain("house_rowan");
    }

    /// <summary>A stone on an island is listed under the island's name, not the word the game knows it by.</summary>
    [Test]
    public void AnIslandIsNamedInFull()
    {
        MapState island = game.Services.Actions.Map(game.Context, "corsair");
        Cell ashore = island.Places["spawn"];
        island.Objects[island.Index(ashore)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };
        island.AreaAt(ashore).ShouldBe("corsair");

        Cell here = TestAt.Of("settlement", 30, 24);
        game.Farm.Objects[game.Farm.Index(here)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };
        menu.Open(MenuPage.Travel, "", here);
        menu.Refresh(game.State, game.Player, "A test status.");

        menu.Words().ShouldContain("Corsair Cove");
        menu.Words().ShouldNotContain("The corsair");
    }
}
