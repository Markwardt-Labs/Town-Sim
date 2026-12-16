namespace Markwardt.TownSim;

/// <summary>Tests of the item pickup popups and the banner board.</summary>
internal sealed class PickupScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Whatever is gained shows as a pickup with its picture, and the first look shows nothing.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task GainedItemsPopUp()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, player, "");
        hud.Words().ShouldNotContain("+");

        player.Inventory[20] = new ItemStack { Item = "wood", Count = 3 };
        hud.Refresh(game.State, player, "");
        hud.Words().ShouldContain("+3 Wood");

        player.Inventory[20] = new ItemStack { Item = "wood", Count = 5 };
        hud.Refresh(game.State, player, "");
        hud.Words().ShouldContain("+5 Wood");
        hud.All<Label>().Count(label => label.Text.EndsWith("Wood", StringComparison.Ordinal)).ShouldBe(1, "one board for one item");

        player.Inventory[20] = new ItemStack { Item = "wood", Count = 1 };
        hud.Refresh(game.State, player, "");
        hud.Words().ShouldContain("+5 Wood", Case.Sensitive, "losing items shows nothing");
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A pickup does not peek out from behind a talk, and is still there to be seen once it is over.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task APickupWaitsOutATalk()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, player, "");
        hud.Talking = true;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 3 };
        hud.Refresh(game.State, player, "");
        hud._Process(10);
        Label pickup = hud.All<Label>().Single(label => label.Text == "+3 Wood");
        pickup.IsVisibleInTree().ShouldBeFalse();

        hud.Talking = false;
        hud._Process(0.05);
        pickup.IsVisibleInTree().ShouldBeTrue();
        hud.Words().ShouldContain("+3 Wood");

        hud._Process(10);
        await TestScene.Frames();
        hud.Words().ShouldNotContain("+3 Wood");
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The banner board is as wide as its words need and stays on the screen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBannerFitsItsWords()
    {
        TestGame game = new();
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Announce("Rain");
        hud.Announce("The Anglers' Cup is on today: land the best catch today and win the prize!");
        hud._Process(0.05);
        await TestScene.Frames(3);

        Label banner = hud.GetChildren().OfType<Label>().Single(label => label.Text.StartsWith("The Anglers", StringComparison.Ordinal));
        banner.GetGlobalRect().Position.X.ShouldBeGreaterThanOrEqualTo(0f);
        banner.GetGlobalRect().End.X.ShouldBeLessThanOrEqualTo(hud.Size.X);
        banner.Size.X.ShouldBeLessThanOrEqualTo(320f);
        hud.QueueFree();
        await TestScene.Frames();
    }
}
