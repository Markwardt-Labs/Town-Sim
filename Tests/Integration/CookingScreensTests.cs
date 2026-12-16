namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens where cooking shows.</summary>
internal sealed class CookingScreensTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private GameMenu menu = null!;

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
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Makes a town and its menu.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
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

    /// <summary>A cooking perk is offered under a loaf, not under a weapon.</summary>
    [Test]
    public void CookingPerksShowFood()
    {
        player.Practice[SkillKind.Cooking] = 750;

        menu.Open(MenuPage.Journal);
        menu.Refresh(game.State, player, "");

        // The pictures beside the perks themselves, not the emblem of every skill above them.
        List<Texture2D> pictures = [.. menu.All<Button>().Where(button => button.Text == "Take" && !button.IsQueuedForDeletion())
            .SelectMany(button => button.GetParent().All<TextureRect>()).Select(picture => picture.Texture)];
        pictures.ShouldContain(screens.Art.Get("item_bread"));
        pictures.ShouldNotContain(screens.Art.Get("item_sword"));
    }

    /// <summary>The diamond ring says that its luck reaches the cooking pot too.</summary>
    [Test]
    public void TheDiamondRingMentionsCooking()
    {
        player.Ring = "diamond_ring";

        menu.Open(MenuPage.Pack);
        menu.Refresh(game.State, player, "");

        menu.Words().ShouldContain("harvest, forage, ore and cooking");
    }
}
