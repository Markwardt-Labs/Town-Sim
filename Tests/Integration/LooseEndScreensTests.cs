namespace Markwardt.TownSim;

/// <summary>Smoke tests of winter foliage, talk, the craft card, the mail box, the build list, the skills, the hotbar and the bubbling water.</summary>
internal sealed class LooseEndScreensTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The card over the craft grid says what is picked, what is carried of what goes into it and what must be stood by.</summary>
    [Test]
    public void ThePickedRecipeIsLaidOut()
    {
        RecipeInfo chest = screens.Catalog.Recipes.Single(recipe => recipe.Output == "chest");
        RecipeInfo cooked = screens.Catalog.Recipes.First(recipe => recipe.Output == "bread");
        game.Arrive("rowan", "marigold");
        player.Inventory.Add(screens.Catalog.Items["wood"], 7);
        menu.Open(MenuPage.Craft, "workbench");
        Refresh();

        List<SlotButton> grid = [.. menu.All<SlotButton>()];
        grid.Count.ShouldBeGreaterThan(5);
        grid.ShouldNotContain(slot => slot.Name == cooked.Output, "a workbench does not cook");

        grid.Single(slot => slot.Name == chest.Output).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Words().ShouldContain("Wood 7/30");
        menu.Buttons("Make").ShouldHaveSingleItem().Disabled.ShouldBeTrue();

        menu.Open(MenuPage.Craft, "campfire");
        Refresh();
        screens.Catalog.Items[menu.All<SlotButton>().First().Name.ToString()].Kind.ShouldBe(ItemKind.Food, "the kitchen comes first");
        menu.All<SlotButton>().Single(slot => slot.Name == cooked.Output).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Words().ShouldContain("Not yet in the cookbook.");
    }

    /// <summary>A letter that drops in while the post is open is read there and then.</summary>
    [Test]
    public void ALetterArrivingWhileThePostIsOpenIsRead()
    {
        game.World.Letters.Add(new Letter { Id = 3, From = "Marigold", Text = "First.", Day = 1 });
        menu.Open(MenuPage.Post, "pell");
        Refresh();
        Refresh();
        sent.Count.ShouldBe(1);

        game.World.Letters.Add(new Letter { Id = 4, From = "Marigold", Text = "Second.", Gift = "bread", Day = 1 });
        Refresh();
        Refresh();

        sent.Count.ShouldBe(2);
        sent.ShouldAllBe(command => command.Kind == CommandKind.ReadMail);
    }

    /// <summary>With another farmer about, the post offers to send them a note and what is held, at the fare, and a farmer alone is offered nothing of the sort.</summary>
    [Test]
    public void TheCourierOffersToSendAFarmerGoods()
    {
        game.Arrive("pell");
        menu.Open(MenuPage.Post, "pell");
        Refresh();
        menu.Words().ShouldNotContain("Write to another farmer", Case.Insensitive);

        PlayerState friend = game.Simulation.Join("Bo");
        game.Hold(player, "iron_bar", 3);
        game.World.Money = 500;
        sent.Clear();
        menu.Open(MenuPage.Post, "pell");
        Refresh();

        menu.Words().ShouldContain($"with your iron bar x3 ({screens.Catalog.Freight}g)");
        menu.Buttons("Bo").ShouldHaveSingleItem().EmitSignal(BaseButton.SignalName.Pressed);

        sent.ShouldContain(command => command.Kind == CommandKind.SendCargo && command.Target == friend.Id);

        game.World.Money = 0;
        Refresh();
        Refresh();
        menu.Buttons("Bo").ShouldHaveSingleItem().Disabled.ShouldBeTrue();
    }

    /// <summary>A building that waits on another is not offered until the other stands.</summary>
    [Test]
    public void ABuildingSaysWhatMustComeFirst()
    {
        ProjectInfo later = screens.Catalog.Projects.First(project => project.Requires is not null);
        ProjectInfo earlier = screens.Catalog.Projects.Single(project => project.Id == later.Requires);
        game.Arrive("rowan");
        menu.Open(MenuPage.Shop, "rowan");
        Refresh();
        menu.Words().ShouldNotContain(later.Name);

        game.World.Projects.Add(earlier.Id);
        Refresh();
        menu.Words().ShouldContain(later.Name);
    }

    /// <summary>Each skill is shown as a row of rungs.</summary>
    [Test]
    public void SkillsAreShownAsRungs()
    {
        player.Practice[SkillKind.Fishing] = 100;
        menu.Open(MenuPage.Self);
        Refresh();

        player.Level(SkillKind.Fishing).ShouldBe(1);
        player.Toward(SkillKind.Fishing).ShouldBe(0.5f);
        player.Practice[SkillKind.Fishing] = 9999;
        player.Toward(SkillKind.Fishing).ShouldBe(1f);
        menu.All<GridContainer>().ShouldContain(grid => grid.Columns == 4);
    }

    /// <summary>The pack page counts whoever is ready to move on, the sleepers among them, and tells what boosts are running.</summary>
    [Test]
    public void ThePackPageTellsWhoIsReadyAndWhatIsAtWork()
    {
        player.Activity = PlayerActivity.Sleeping;
        player.Buff = BuffKind.Speed;
        player.BuffUntil = game.State.Phase.BoostEnds;
        menu.Open(MenuPage.Pack);
        Refresh();

        menu.Words().ShouldContain("Ready: 1/1.");

        menu.Open(MenuPage.Self);
        Refresh();
        menu.Words().ShouldContain("Quickens your step until the evening.");
    }

    /// <summary>The hotbar is put away under a menu.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheHudGivesWay()
    {
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, player, "");

        hud.Covered = true;
        hud._Process(0.05);
        hud.GetChildren().OfType<PanelContainer>().ShouldContain(panel => !panel.Visible);
        hud.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Bubbling water is drawn on the map it is in, and goes when it settles.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task BubblingWaterIsDrawn()
    {
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        game.State.Shoals.Clear();
        screen._Process(0.05);
        await TestScene.Frames();
        int before = screen.All<Sprite2D>().Count(sprite => sprite is not Effect);

        game.State.Shoals[game.State.AreaOf(player)] = new ShoalState { X = (int)player.X, Y = (int)player.Y, Left = 3 };
        screen._Process(0.05);
        await TestScene.Frames();
        screen.All<Sprite2D>().Count(sprite => sprite is not Effect).ShouldBe(before + 1);

        game.State.Shoals.Clear();
        screen._Process(0.05);
        await TestScene.Frames();
        screen.All<Sprite2D>().Count(sprite => sprite is not Effect).ShouldBe(before);
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A talk puts the hotbar away and lays what can be done with a villager two abreast.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkShowsEverythingThereIsToDo()
    {
        game.Arrive("marigold");
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        screen._Process(0.05);
        await TestScene.Frames(5);

        screen.All<Hud>().Single().Covered.ShouldBeTrue();
        DialoguePanel talk = screen.All<DialoguePanel>().Single();
        GridContainer deeds = talk.All<GridContainer>().Single(grid => grid.Columns == 2);
        deeds.All<Button>().Select(button => button.Text).ShouldContain("Browse wares");
        ScrollContainer scroll = talk.All<ScrollContainer>().Single();
        scroll.GetVScrollBar().Visible.ShouldBeFalse();

        player.Conversation = null;
        screen._Process(0.05);
        screen.All<Hud>().Single().Covered.ShouldBeFalse();
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>In winter the low green things show their snowy selves, and in spring their green ones again.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WinterWeedsAndBushesAreSnowy()
    {
        Cell weed = new((int)player.X + 2, (int)player.Y);
        game.Clear(game.Farm, weed, 1);
        game.Farm.Objects[game.Farm.Index(weed)] = new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 };
        game.Farm.Objects[game.Farm.Index(new Cell(weed.X + 1, weed.Y))] = new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 };
        game.World.Day = 90;
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.05);
        await TestScene.Frames();

        screen.All<Sprite2D>().ShouldContain(sprite => screens.Art.IsLookOf(sprite.Texture, "weed_snow"));
        screen.All<Sprite2D>().ShouldContain(sprite => screens.Art.IsLookOf(sprite.Texture, "bush_snow"));

        game.World.Day = 10;
        session.MapRevision++;
        screen._Process(0.05);
        await TestScene.Frames();

        screen.All<Sprite2D>().ShouldNotContain(sprite => screens.Art.IsLookOf(sprite.Texture, "weed_snow") && !sprite.IsQueuedForDeletion());
        screen.QueueFree();
        await TestScene.Frames();
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");
}
