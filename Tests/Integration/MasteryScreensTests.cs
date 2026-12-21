namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens for level ten perks and the golem's basket.</summary>
internal sealed class MasteryScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly List<PlayerCommand> sent = [];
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
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        menu = new GameMenu(screens, sent.Add) { IsHost = true };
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

    /// <summary>The self page offers each tier a skill has reached, and marks what was taken.</summary>
    [Test]
    public void ThePerksShowBothTiers()
    {
        player.Practice[SkillKind.Farming] = 750;
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Words().ShouldContain("Farming: Grower.");
        menu.Words().ShouldNotContain("Seed Saver");

        player.Practice[SkillKind.Farming] = 3300;
        Refresh();
        string words = menu.Words();
        words.ShouldContain("Farming: Grower.");
        words.ShouldContain("Farming: Rancher.");
        words.ShouldContain("Farming: Seed Saver.");
        words.ShouldContain("Farming: Orchardist.");
        int offered = menu.Buttons("Take").Count;
        offered.ShouldBeGreaterThanOrEqualTo(4);

        player.Perks.Add("orchardist");
        Refresh();
        words = menu.Words();
        words.ShouldContain("* Orchardist:");
        words.ShouldContain("Farming: Grower.");
        words.ShouldNotContain("Seed Saver");
        int later = menu.Buttons("Take").Count;
        later.ShouldBeLessThan(offered);

        player.Perks.Add("grower");
        Refresh();
        menu.Words().ShouldContain("* Grower:");
        menu.Words().ShouldContain("* Orchardist:");
        menu.Buttons("Take").Count.ShouldBeLessThan(later);
    }

    /// <summary>The golem's basket is named as such and gives up what is clicked.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBasketIsShownAsTheGolems()
    {
        Cell post = TestAt.Of("settlement", 15, 34);
        game.Clear(game.Farm, post, 2);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Health = 1, Contents = [new ItemStack { Item = "parsnip", Count = 4 }, null] };

        menu.Open(MenuPage.Chest, "", post);
        Refresh();
        await TestScene.Frames();

        menu.Words().ShouldContain("The golem's basket");
        menu.All<SlotButton>().First().EmitSignal(BaseButton.SignalName.Pressed);
        sent.ShouldContain(command => command.Kind == CommandKind.ChestTake && command.Cell == post && command.Number == 0);
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
