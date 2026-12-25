namespace Markwardt.TownSim;

/// <summary>Smoke tests of every page of the menu with a town that has something on each.</summary>
internal sealed class GameMenuTests(Node testScene) : TestClass(testScene)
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
        game.Arrive("rowan", "marigold", "bram");
        game.World.Money = 100_000;
        game.World.Tier = 3;
        game.World.Letters.Add(new Letter { Id = 9, From = "Marigold", Text = "A little something.", Gift = "bread", Day = 1 });
        player.Relationship("rowan").Points = 600;
        player.Relationship("rowan").Level = 1;
        player.Relationship("rowan").Status = RelationshipStatus.Married;
        game.State.Villagers["marigold"].Partner = "bo";
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 9 };
        player.Inventory[21] = new ItemStack { Item = "bread", Count = 2 };
        menu = new GameMenu(screens, sent.Add) { IsHost = true, IsShared = true };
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

    /// <summary>Nothing is drawn while the menu is shut.</summary>
    [Test]
    public void AClosedMenuStaysClosed()
    {
        Refresh();

        menu.IsOpen.ShouldBeFalse();
        menu.Words().ShouldNotContain("Mission");
    }

    /// <summary>Every page shows what it is about.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryPageCanBeShown()
    {
        (MenuPage Page, string Subject, string Expected)[] pages =
        [
            (MenuPage.Pack, "", "100,000"),
            (MenuPage.Craft, "", "Kitchen"),
            (MenuPage.Journal, "", "Nothing recorded yet."),
            (MenuPage.Workshop, "", "Great Works"),
            (MenuPage.Shop, "rowan", "Fence"),
            (MenuPage.Shop, "marigold", "Seeds"),
            (MenuPage.Shop, "bram", "Tool Upgrades"),
            (MenuPage.Board, "", "Courier"),
            (MenuPage.Town, "", "Hospitality: None"),
            (MenuPage.Post, "pell", "A little something."),
            (MenuPage.Multiplayer, "", "A test status."),
        ];

        foreach ((MenuPage page, string subject, string expected) in pages)
        {
            menu.Open(page, subject);
            Refresh();

            await TestScene.Frames(1);
            menu.Words().ShouldContain(expected, Case.Sensitive, page.ToString());
        }

        foreach (VillagerInfo info in game.Services.Catalog.Villagers.Where(info => info.Stock.Count > 0))
        {
            menu.Open(MenuPage.Shop, info.Id);
            Should.NotThrow(Refresh, info.Id);
        }
    }

    /// <summary>The self page follows the pack and shows the farmer, their look with a button to change it, what they wear and their skills.</summary>
    [Test]
    public void TheSelfPageShowsTheFarmer()
    {
        player.Practice[SkillKind.Farming] = 150;
        player.Hat = "straw_hat";
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Turn(1);
        Refresh();

        menu.Page.ShouldBe(MenuPage.Self);
        menu.Words().ShouldContain(player.Name);
        menu.Words().ShouldContain($"Health {player.Health}/{player.MaxHealth}");
        menu.Words().ShouldContain("Wearing the straw hat.");
        menu.Words().ShouldContain("Skills");
        menu.All<CharacterPreview>().ShouldHaveSingleItem().Look.ShouldBe(player.Appearance);

        menu.Press("Customize");
        menu.Page.ShouldBe(MenuPage.Wardrobe);
    }

    /// <summary>An item picked in the pack can be moved, eaten or thrown away.</summary>
    [Test]
    public void TheGridMovesAndUsesItems()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        Slot(21);
        Refresh();
        menu.Press("Eat");
        menu.Press("Throw Away");
        Slot(30);

        sent.ShouldContain(command => command.Kind == CommandKind.Eat && command.Number == 21);
        sent.ShouldContain(command => command.Kind == CommandKind.Trash && command.Number == 21);
        sent.ShouldContain(command => command.Kind == CommandKind.Swap && command.Number == 21 && command.Other == 30);

        sent.Clear();
        Refresh();
        Slot(35);
        Slot(34);
        sent.ShouldBeEmpty("empty slots cannot be picked");
    }

    /// <summary>The pack lists the gold, and has no button for moving the day on.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePackListsTheGoldAndHasNoClock()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        await TestScene.Frames(1);
        menu.Buttons("Move on").ShouldBeEmpty();
        menu.Buttons("Go to bed").ShouldBeEmpty();
        menu.Words().ShouldNotContain("until everyone is ready");
        menu.Words().ShouldContain("100,000");
    }

    /// <summary>Bram's upgrade header shows only while something in the pack can be upgraded.</summary>
    [Test]
    public void BramHeadsTheUpgradesOnlyWhenThereAreSome()
    {
        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Words().ShouldContain("Tool Upgrades");

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            if (player.Inventory[slot] is { } stack && game.Services.Economy.UpgradeOf(stack.Item) is not null)
            {
                player.Inventory[slot] = null;
            }
        }

        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Words().ShouldNotContain("Tool Upgrades");
    }

    /// <summary>A map label and its outline stay inside the picture, even beside an edge.</summary>
    [Test]
    public void MapLabelsStayInsideTheView()
    {
        MapView view = new(game.State, player, screens) { Size = new Vector2(100, 80) };
        Vector2 top = view.Place(new Vector2(1, 1), 30, 6, 2);
        Vector2 bottom = view.Place(new Vector2(99, 79), 30, 6, 2);

        top.X.ShouldBeGreaterThanOrEqualTo(3);
        (top.Y - 6).ShouldBeGreaterThanOrEqualTo(3);
        (bottom.X + 30).ShouldBeLessThanOrEqualTo(97);
        (bottom.Y + 2).ShouldBeLessThanOrEqualTo(77);
        view.Free();
    }

    /// <summary>The map shows whose face is where, and names them when pointed at.</summary>
    [Test]
    public void TheMapNamesTheFacesOnIt()
    {
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        (rowan.X, rowan.Y, player.X, player.Y) = (10, 10, 40, 30);
        MapView view = new(game.State, player, screens) { Size = new Vector2(game.Farm.Width * 3, game.Farm.Height * 3) };

        view._GetTooltip(view.Locate(10, 10)).ShouldBe("Rowan");
        view._GetTooltip(view.Locate(40, 30)).ShouldBe(player.Name);
        view._GetTooltip(view.Locate(23, 40)).ShouldBeEmpty();
        view.Free();
    }

    /// <summary>The map marks where the rainbow comes down and where a fairy ring is up, and names each when pointed at.</summary>
    [Test]
    public void TheMapMarksPassingSights()
    {
        (player.X, player.Y) = (40, 30);
        Cell rainbow = TestAt.Of("settlement", 10, 10);
        Cell ring = TestAt.Of("settlement", 20, 10);
        game.Farm.Objects[game.Farm.Index(rainbow)] = new MapObject { Kind = ObjectKind.RainbowEnd };
        game.Farm.Objects[game.Farm.Index(ring)] = new MapObject { Kind = ObjectKind.FairyRing };
        MapView view = new(game.State, player, screens) { Size = new Vector2(game.Farm.Width * 3, game.Farm.Height * 3) };

        view._GetTooltip(view.Locate(rainbow.X + 0.5f, rainbow.Y + 0.5f)).ShouldBe("Rainbow's end");
        view._GetTooltip(view.Locate(ring.X + 0.5f, ring.Y + 0.5f)).ShouldBe("Fairy ring");
        view.Free();
    }

    /// <summary>Those standing in one place are moved apart, so that each face can be seen and named.</summary>
    [Test]
    public void TheMapPartsFacesThatWouldCover()
    {
        game.Arrive("rowan", "bram", "finn");

        foreach (string id in (string[])["rowan", "bram", "finn"])
        {
            (game.State.Villagers[id].X, game.State.Villagers[id].Y) = (20, 20);
        }

        (player.X, player.Y) = (20, 20);
        MapView view = new(game.State, player, screens) { Size = new Vector2(game.Farm.Width * 3, game.Farm.Height * 3) };
        Vector2 spot = view.Locate(20, 20);
        List<Vector2> points = [.. Enumerable.Range(-40, 80).SelectMany(x => Enumerable.Range(-40, 80).Select(y => spot + new Vector2(x, y)))];

        // A face not covered by any other answers over its whole 12 by 12.
        List<int> shown = [.. points.Select(view._GetTooltip).Where(name => name.Length > 0).CountBy(name => name).Select(face => face.Value)];
        shown.Count.ShouldBeGreaterThanOrEqualTo(4);
        shown.ShouldAllBe(area => area == 144);
        view._GetTooltip(spot).ShouldBe(player.Name);
        // With a gap between their frames, no face runs straight into another.
        points.Where(point => view._GetTooltip(point) is { Length: > 0 } name && ((Vector2[])[Vector2.Right, Vector2.Down]).Any(step => view._GetTooltip(point + step) is { Length: > 0 } next && next != name)).ShouldBeEmpty();
        view.Free();
    }

    /// <summary>A count of three figures stands within its slot, low enough to leave the picture showing.</summary>
    [Test]
    public void ACountOfThreeFiguresFitsItsSlot()
    {
        SlotButton slot = new();
        slot.Show(new ItemStack { Item = "wood", Count = 999 }, screens.Catalog, screens.Art, false);
        Label count = slot.GetChildren().OfType<Label>().Single();

        count.Text.ShouldBe("999");
        count.GetMinimumSize().X.ShouldBeLessThanOrEqualTo(slot.Side);
        count.Position.Y.ShouldBeGreaterThanOrEqualTo(slot.Side - 7);
        slot.Free();
    }

    /// <summary>The buttons of each page ask the host for what they say.</summary>
    [Test]
    public void ButtonsAskTheHost()
    {
        menu.Open(MenuPage.Shop, "rowan");
        Refresh();
        menu.Press("Buy");
        menu.Buttons("1").ShouldBeEmpty("only the merchant buys");

        menu.Open(MenuPage.Shop, "marigold");
        Refresh();
        menu.Press("1");
        menu.Press("All");

        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Press("Upgrade");

        menu.Open(MenuPage.Craft);
        Refresh();
        menu.Press("Make");

        game.Services.Settlement.Begin(game.Context, "well");
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 5);
        menu.Open(MenuPage.Site, "well");
        Refresh();
        menu.Buttons("All").Last().EmitSignal(BaseButton.SignalName.Pressed);

        sent.Select(command => command.Kind).ShouldBe([CommandKind.Buy, CommandKind.Sell, CommandKind.Sell, CommandKind.Upgrade, CommandKind.Craft, CommandKind.Deposit]);
    }

    /// <summary>The page is redrawn when what it shows changes.</summary>
    [Test]
    public void ThePageFollowsTheGame()
    {
        game.State.Villagers["bram"].Arrived = false;
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Words().ShouldNotContain("Sable", Case.Sensitive);

        game.State.Villagers["bram"].Arrived = true;
        Refresh();

        menu.Words().ShouldContain("Sable");
    }

    /// <summary>A pick is dropped once its slot is emptied, so the next click selects rather than moves.</summary>
    [Test]
    public void AnEmptiedSlotIsNoLongerPicked()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.FindChildren("*", "", true, false).OfType<SlotButton>().Where(button => !button.IsQueuedForDeletion()).ElementAt(21).EmitSignal(BaseButton.SignalName.Pressed);
        Refresh();
        menu.Buttons("Eat").ShouldNotBeEmpty();

        player.Inventory[21] = null;
        Refresh();
        sent.Clear();
        menu.FindChildren("*", "", true, false).OfType<SlotButton>().Where(button => !button.IsQueuedForDeletion()).ElementAt(20).EmitSignal(BaseButton.SignalName.Pressed);

        sent.ShouldNotContain(command => command.Kind == CommandKind.Swap);
    }

    /// <summary>Picking up a gamepad does not draw the wardrobe anew, which would undo the choices being made.</summary>
    [Test]
    public void ChangingDeviceKeepsTheWardrobe()
    {
        menu.Open(MenuPage.Wardrobe);
        Refresh();
        AppearanceEditor before = menu.FindChildren("*", "", true, false).OfType<AppearanceEditor>().Single();

        menu.Pad = true;
        Refresh();

        menu.FindChildren("*", "", true, false).OfType<AppearanceEditor>().Single().ShouldBeSameAs(before);
        before.IsQueuedForDeletion().ShouldBeFalse();
    }

    /// <summary>The calendar promises no market days before anyone has moved in.</summary>
    [Test]
    public void AnEmptyValleyHasNoMarketDays()
    {
        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            villager.Arrived = false;
        }

        menu.Open(MenuPage.Calendar);
        Refresh();

        menu.Words().ShouldNotContain("calls two days a week");
    }

    /// <summary>The carpenter offers only what can be built now, each with what it needs, and building one has the farmer choose its place.</summary>
    [Test]
    public void BuildingOffersOnlyWhatIsAvailable()
    {
        menu.Open(MenuPage.Shop, "rowan");
        Refresh();

        menu.Words().ShouldContain("Village Well");
        menu.Words().ShouldContain("Needs: Stone x60, Wood x20\n600");
        menu.Buttons("Build").ShouldNotBeEmpty();
        game.World.Sites.ShouldBeEmpty();

        menu.Buttons("Build").Last().EmitSignal(BaseButton.SignalName.Pressed);
        sent.Last().Kind.ShouldBe(CommandKind.Plan);
        sent.Last().Text.ShouldNotBeEmpty();
        menu.IsOpen.ShouldBeFalse();
        menu.Words().ShouldNotContain("Barn");
        menu.Words().ShouldNotContain("Manor");
    }

    /// <summary>A way that stays shut opens a page with what it wants: the helper's kind first, then the materials and gold.</summary>
    [Test]
    public void ABlockedWaySaysWhatItWants()
    {
        game.Services.Settlement.Clear(game.Context, player, "hollowfall");
        game.Context.Events.Last(happened => happened.Kind == SimEventKind.OpenNeeds).Text.ShouldBe("hollowfall");

        menu.Open(MenuPage.Needs, "hollowfall");
        Refresh();
        menu.Words().ShouldContain("Needs: a stonemason");
        menu.Words().ShouldNotContain("Gold");

        game.Arrive("orrin");
        game.World.Cleared.Add("rockfall");
        Refresh();
        menu.Words().ShouldContain("Gold");
        menu.Buttons("All").ShouldBeEmpty();

        game.World.Cleared.Add("hollowfall");
        Refresh();
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A home has no place to choose, so building one puts its sign up straight away.</summary>
    [Test]
    public void BuildingAHomeStartsItWhereItStands()
    {
        game.World.Projects.UnionWith(screens.Catalog.Projects.Where(known => known.Site is not null).Select(known => known.Id));
        menu.Open(MenuPage.Shop, "rowan");
        Refresh();

        menu.Buttons("Build").Single().EmitSignal(BaseButton.SignalName.Pressed);

        (sent.Last().Kind, sent.Last().Text).ShouldBe((CommandKind.Begin, "home_1"));
        player.Visiting = "rowan";
        game.Simulation.Apply(player.Id, sent.Last());
        game.World.Sites.ShouldContainKey("home_1");
    }

    /// <summary>The sign shows a card for each thing wanted with what is in and what is carried, drops what is carried into it, and shows nothing it cannot take.</summary>
    [Test]
    public void TheSignShowsACardForEachNeed()
    {
        game.Services.Settlement.Begin(game.Context, "well");
        player.Inventory.Remove("wood", player.Inventory.CountOf("wood"));
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 30);
        game.World.Money = 250;
        game.World.Sites["well"].Delivered["stone"] = 20;
        menu.Open(MenuPage.Site, "well");
        Refresh();

        menu.Words().ShouldContain("Village Well");
        menu.Words().ShouldContain("20/60");
        menu.Words().ShouldContain("0/20");
        menu.Words().ShouldContain("0/600");
        menu.Words().ShouldContain("Pack 30");
        menu.Words().ShouldContain("Purse 250");
        menu.Buttons("All").Count().ShouldBe(3);
        menu.Buttons("All").Count(button => !button.Disabled).ShouldBe(2, "there is no wood in the pack");

        menu.Buttons("10").First().EmitSignal(BaseButton.SignalName.Pressed);
        CommandKind.Deposit.ShouldBe(sent.Last().Kind);
        (sent.Last().Text, sent.Last().Target, sent.Last().Number).ShouldBe(("well", "stone", 10));
    }

    /// <summary>A construction's sign has an icon button that has the player choose a new place for its area.</summary>
    [Test]
    public void ASignOffersToMoveTheConstruction()
    {
        game.Services.Settlement.Begin(game.Context, "well");
        menu.Open(MenuPage.Site, "well");
        Refresh();

        Button move = menu.All<Button>().Single(button => button.TooltipText == "Move");
        move.Icon.ShouldNotBeNull();
        move.Text.ShouldBeEmpty();
        move.EmitSignal(BaseButton.SignalName.Pressed);
        sent.Last().Kind.ShouldBe(CommandKind.Plan);
        sent.Last().Text.ShouldBe("move:well");
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The carpenter offers to move a construction that has begun and a building that stands.</summary>
    [Test]
    public void TheCarpenterMovesWhatIsBuilt()
    {
        game.Services.Settlement.Begin(game.Context, "well");
        menu.Open(MenuPage.Shop, "rowan");
        Refresh();

        menu.Buttons("Move").ShouldNotBeEmpty();
        menu.Buttons("Move").First().EmitSignal(BaseButton.SignalName.Pressed);
        sent.Last().Kind.ShouldBe(CommandKind.Plan);
        sent.Last().Text.ShouldBe("move:well");
    }

    /// <summary>A chest gives and takes, and closes when it is gone.</summary>
    [Test]
    public void AChestGivesAndTakes()
    {
        MapState home = game.Cottage();
        (int index, MapObject chest) = home.Objects.First(pair => pair.Value.Contents is not null);
        chest.Contents![0] = new ItemStack { Item = "coal", Count = 3 };
        game.Stand(player, new Cell(3, 4), "home");
        menu.Open(MenuPage.Chest, "", home.CellAt(index));
        Refresh();

        Slot(0);
        menu.All<SlotButton>().ElementAt(chest.Contents.Count + 20).EmitSignal(BaseButton.SignalName.Pressed);

        sent.ShouldContain(command => command.Kind == CommandKind.ChestTake && command.Number == 0);
        sent.ShouldContain(command => command.Kind == CommandKind.ChestPut && command.Number == 20 && command.Cell == home.CellAt(index));

        home.Objects.Remove(index);
        Refresh();
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The tabs, the close button and the pause buttons work.</summary>
    [Test]
    public void TheMenuCanBeLeft()
    {
        int quits = 0;
        menu.Quit = () => quits++;
        menu.Open(MenuPage.Pack);
        menu.Press("Journal");
        menu.Page.ShouldBe(MenuPage.Journal);
        menu.Press("Close");
        menu.IsOpen.ShouldBeFalse();

        menu.Open(MenuPage.Pause);
        Refresh();
        menu.Press("Save and Quit");
        quits.ShouldBe(0);
        Refresh();
        menu.Press("Back");
        Refresh();
        menu.Page.ShouldBe(MenuPage.Pause);
        menu.Press("Resume");

        quits.ShouldBe(0);
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>Going back from a page opened from another returns to it, and from any other shuts the menu.</summary>
    [Test]
    public void GoingBackReturnsToThePageItCameFrom()
    {
        menu.Open(MenuPage.Pause);
        menu.Open(MenuPage.Settings);
        menu.Back();
        menu.Page.ShouldBe(MenuPage.Pause);
        menu.Back();
        menu.IsOpen.ShouldBeFalse();

        menu.Open(MenuPage.Journal);
        menu.Open(MenuPage.Songs);
        menu.Back();
        menu.Page.ShouldBe(MenuPage.Journal);

        menu.Close();
        menu.Open(MenuPage.Songs);
        menu.Back();
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A greyed button says what stops it where it is pointed at.</summary>
    [Test]
    public void GreyedButtonsSayWhy()
    {
        SongInfo song = game.Services.Catalog.Songs[0];
        game.World.Songs.Add(song.Id);
        player.Sung[song.Id] = game.World.Day;
        menu.Open(MenuPage.Songs);
        Refresh();
        menu.Buttons("Played").Single().TooltipText.ShouldBe("Played already today.");

        game.World.Projects.Add("stable");
        game.World.Vehicles.Add("tractor");
        menu.Open(MenuPage.Self);
        Refresh();
        PaintInfo dyed = game.Services.Catalog.Paints("tractor").First(paint => paint.Dye is not null);
        ItemInfo pot = game.Services.Catalog.Items[game.Services.Catalog.Dyes.First(dye => dye.Id == dyed.Dye).Item];
        menu.Buttons($"{dyed.Name} (1 dye)").First().TooltipText.ShouldBe($"Needs a pot of {pot.Name.InSentence}.");

        menu.Open(MenuPage.Resident, "hilde");
        Refresh();
        menu.Buttons("Ask Them to Come").Single().TooltipText.ShouldBe("Needs outpost level 3.");
    }

    /// <summary>Back on the page a sub-page was opened from, the button that opened it has the focus again.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task GoingBackFocusesTheButtonThatOpened()
    {
        menu.Pad = true;

        foreach ((string opener, MenuPage opened) in new[] { ("Settings", MenuPage.Settings), ("Multiplayer", MenuPage.Multiplayer), ("Save and Quit", MenuPage.Leave) })
        {
            menu.Open(MenuPage.Pause);
            Refresh();
            menu.Buttons(opener).Single().GrabFocus();
            menu.Press(opener);
            Refresh();
            menu.Page.ShouldBe(opened);
            menu.Back();
            Refresh();
            await TestScene.Frames();

            (TestScene.GetViewport().GuiGetFocusOwner() as Button).ShouldNotBeNull().Text.ShouldBe(opener);
            menu.Close();
        }
    }

    /// <summary>At the largest text the cards of a neighbor's supplies wrap their words rather than run off the side of the page.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task SupplyCardsStayOnThePageAtLargeText()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        player.Inventory[22] = new ItemStack { Item = "pumpkin_pie", Count = 999 };
        player.Inventory[23] = new ItemStack { Item = "yak_toastie", Count = 999 };
        player.Inventory[24] = new ItemStack { Item = "grape_plate", Count = 999 };
        menu.Open(MenuPage.Supplies, "rowan");
        Refresh();
        await TestScene.Frames(3);
        screens.Art.Access.Apply(new Settings());

        ScrollContainer scroll = menu.All<ScrollContainer>().First();
        List<Button> give = [.. menu.Buttons("Give")];
        give.ShouldNotBeEmpty();
        give.ShouldAllBe(button => button.GetGlobalRect().End.X <= scroll.GetGlobalRect().End.X);
    }

    /// <summary>The pause page is four buttons, and saving and quitting asks whether to go to the main menu or the desktop.</summary>
    [Test]
    public void SavingAndQuittingAsksWhereTo()
    {
        int quits = 0;
        int exits = 0;
        menu.Quit = () => quits++;
        menu.Exit = () => exits++;
        menu.Open(MenuPage.Pause);
        Refresh();

        Offered().ShouldBe(["Resume", "Multiplayer", "Settings", "Save and Quit"]);
        menu.Words().ShouldNotContain("A test status.", Case.Sensitive);
        menu.Buttons("Close").ShouldAllBe(button => !button.IsVisibleInTree());

        menu.Press("Save and Quit");
        Refresh();
        Offered().ShouldBe(["Back", "Main Menu", "Desktop"]);

        menu.Press("Main Menu");
        menu.Press("Desktop");

        (quits, exits).ShouldBe((1, 1));
    }

    /// <summary>Moving on offers only the parts of the day still ahead, never tomorrow, and the one chosen sends how many parts that is.</summary>
    [Test]
    public void MovingOnOffersWhatIsAhead()
    {
        game.State.Phase = DayPhase.Morning;
        menu.Open(MenuPage.MoveOn);
        Refresh();

        Offered().Where(words => words.Length > 0).ShouldBe(["Afternoon", "Evening"]);
        menu.Words().Split('\n', StringSplitOptions.RemoveEmptyEntries).ShouldBe(["Morning"]);

        game.State.Phase = DayPhase.Afternoon;
        menu.Open(MenuPage.MoveOn);
        Refresh();
        Offered().Where(words => words.Length > 0).ShouldBe(["Evening"]);
        menu.Words().Split('\n', StringSplitOptions.RemoveEmptyEntries).ShouldBe(["Afternoon"]);
        sent.ShouldNotContain(command => command.Kind == CommandKind.MoveOn);

        menu.Press("Evening");
        menu.IsOpen.ShouldBeFalse();
        sent.Single().Number.ShouldBe(1);

        sent.Clear();
        game.State.Phase = DayPhase.Morning;
        menu.Open(MenuPage.MoveOn);
        Refresh();
        menu.Press("Evening");
        sent.Single().Number.ShouldBe(2);
    }

    /// <summary>The popup opened from the corner names the current part of the day first, ahead of the later parts it offers.</summary>
    [Test]
    public void MovingOnNamesTheCurrentPartFirst()
    {
        game.State.Phase = DayPhase.Morning;
        menu.Open(MenuPage.MoveOn);
        Refresh();

        Label heading = menu.All<Label>().First(label => label.Text.Length > 0);
        heading.Text.ShouldBe("Morning");
        Button first = menu.All<Button>().First(button => button.Text is "Afternoon" or "Evening");
        heading.GetIndex().ShouldBeLessThan(first.GetIndex());
        heading.GetParent().ShouldBe(first.GetParent());
        menu.Buttons("Morning").ShouldBeEmpty();
        menu.Press("Afternoon");
        sent.Single().Number.ShouldBe(1);
    }

    /// <summary>Being asked to move on shows who asked and the part of the day, and answering sends the vote; putting it away is a refusal.</summary>
    [Test]
    public void BeingAskedToMoveOnIsAnswered()
    {
        menu.Open(MenuPage.Agree, "Bo|Evening");
        Refresh();
        menu.Words().ShouldContain("Bo: Evening");
        menu.Buttons("Close").ShouldAllBe(button => !button.Visible);

        menu.Press("Accept");
        sent.Single().ShouldBe(new PlayerCommand { Kind = CommandKind.Vote, Number = 1 });
        menu.IsOpen.ShouldBeFalse();

        sent.Clear();
        menu.Open(MenuPage.Agree, "Bo|Evening");
        Refresh();
        menu.Press("Decline");
        sent.Single().Number.ShouldBe(0);

        sent.Clear();
        menu.Open(MenuPage.Agree, "Bo|Evening");
        Refresh();
        menu.Close();
        sent.Single().ShouldBe(new PlayerCommand { Kind = CommandKind.Vote, Number = 0 });

        sent.Clear();
        menu.Open(MenuPage.Agree, "Bo|Evening");
        Refresh();
        menu.Withdraw();
        sent.ShouldBeEmpty();
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A bed offers sleeping and resting, and the choice is sent.</summary>
    [Test]
    public void ABedOffersSleepAndRest()
    {
        menu.Open(MenuPage.Bed);
        Refresh();
        Offered().Where(words => words.Length > 0).ShouldBe(["Sleep", "Rest"]);

        menu.Press("Rest");
        sent.Single().ShouldBe(new PlayerCommand { Kind = CommandKind.Sleep, Number = 1 });
        menu.IsOpen.ShouldBeFalse();

        sent.Clear();
        menu.Open(MenuPage.Bed);
        Refresh();
        menu.Press("Sleep");
        sent.Single().Number.ShouldBe(0);
    }

    /// <summary>A joined player has no multiplayer page, and leaves rather than saves.</summary>
    [Test]
    public void AJoinedPlayerCanOnlyLeave()
    {
        menu.QueueFree();
        menu = new GameMenu(screens, sent.Add);
        TestScene.AddChild(menu);
        menu.Open(MenuPage.Pause);
        Refresh();

        Offered().ShouldBe(["Resume", "Settings", "Leave"]);
    }

    /// <summary>The settings page shows the title screen's settings, and what is changed is told when it is left.</summary>
    [Test]
    public void SettingsAreTheTitleScreensAndAreToldOnLeaving()
    {
        List<Settings> told = [];
        menu.Configured = told.Add;
        menu.Preferences = new Settings { Music = true, Sounds = true };
        menu.Open(MenuPage.Pause);
        Refresh();
        menu.Press("Settings");
        Refresh();

        menu.Buttons("AI Storyteller: Claude").ShouldHaveSingleItem();
        menu.All<CheckBox>().Select(box => box.Text).ShouldBe(["Music", "Sounds", "Ambience", "Fullscreen", "Reduced Motion"]);
        menu.All<CheckBox>().Single(box => box.Text == "Music").ButtonPressed = false;
        told.Last().Music.ShouldBeFalse();

        menu.Press("Back");
        Refresh();

        menu.Page.ShouldBe(MenuPage.Pause);
        told.Last().ShouldBe(new Settings { Music = false, Sounds = true });
        menu.Preferences.Music.ShouldBeFalse();
    }

    /// <summary>The host lets players join on a port with a password, sees who has joined and sends them away.</summary>
    [Test]
    public void TheHostManagesPlayersFromTheMultiplayerPage()
    {
        (int Port, string Password) shared = default;
        List<string> kicked = [];
        bool stopped = false;
        menu.IsShared = false;
        menu.Share = (port, password) =>
        {
            shared = (port, password);
            return port == 1 ? "Port 1 is in use." : null;
        };
        menu.Unshare = () => stopped = true;
        menu.Kick = kicked.Add;
        PlayerState guest = game.Simulation.Join("Bo");
        guest.Connected = true;
        menu.Open(MenuPage.Pause);
        Refresh();
        menu.Press("Multiplayer");
        Refresh();

        menu.All<LineEdit>().Select(field => field.Text).ShouldBe(["24680", ""]);
        menu.All<LineEdit>().Last().Text = "kettle";
        menu.All<LineEdit>().Last().EmitSignal(LineEdit.SignalName.TextChanged, "kettle");
        menu.All<LineEdit>().First().EmitSignal(LineEdit.SignalName.TextChanged, "1");
        menu.Press("Let Players Join");
        Refresh();
        menu.Words().ShouldContain("Port 1 is in use.");
        menu.IsShared.ShouldBeFalse();

        menu.All<LineEdit>().First().EmitSignal(LineEdit.SignalName.TextChanged, "9000");
        menu.Press("Let Players Join");
        shared.ShouldBe((9000, "kettle"));
        menu.IsShared.ShouldBeTrue();
        Refresh();

        menu.Words().ShouldContain("Bo");
        menu.Press("Send Away");
        kicked.ShouldBe([guest.Id]);

        menu.Press("Stop Letting Players Join");
        stopped.ShouldBeTrue();
        menu.IsShared.ShouldBeFalse();
    }

    /// <summary>The map page draws every kind of area and follows who is on it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheMapIsDrawn()
    {
        game.State.Animals.Add(new AnimalState { Id = 700, Kind = "cow", Name = "Maple", X = 55, Y = 43 });
        game.Simulation.Join("Bo");
        game.Services.Actions.Map(game.Context, "mine1");
        menu.Open(MenuPage.Map);

        foreach (string map in (string[])["settlement", "forest", "river", "ruins", "coast", "mine1", "home"])
        {
            player.Map = map;
            game.State.Players["bo"].Map = map;
            Refresh();
            await TestScene.Frames();
            menu.All<MapView>().ShouldHaveSingleItem();
        }

        player.Map = "overworld";
        Refresh();
        MapView before = menu.All<MapView>().Single();
        Refresh();
        menu.All<MapView>().Single().ShouldBeSameAs(before);
        player.X += 2;
        Refresh();
        menu.All<MapView>().Single().ShouldNotBeSameAs(before);

        player.Map = "nowhere";
        Refresh();
        await TestScene.Frames();
    }

    /// <summary>The rancher sells animals into buildings that stand and have room.</summary>
    [Test]
    public void TheRancherSellsAnimals()
    {
        game.Arrive("hazel");
        menu.Open(MenuPage.Shop, "hazel");
        Refresh();
        menu.Words().ShouldContain("Chicken, gives egg (needs a coop)");
        menu.Words().ShouldContain("400");
        Buys().ShouldAllBe(button => button.Disabled);

        game.World.Projects.Add("coop");

        for (int number = 0; number < 5; number++)
        {
            game.State.Animals.Add(new AnimalState { Id = 700 + number, Kind = "chicken", Name = "Hen" + number });
        }

        Refresh();
        menu.Words().ShouldContain("(5/6 in the coop)");
        Button chicken = Row("Chicken, ").All<Button>().Single();
        chicken.Disabled.ShouldBeFalse();
        chicken.EmitSignal(BaseButton.SignalName.Pressed);
        sent.ShouldContain(command => command.Kind == CommandKind.BuyAnimal && command.Text == "chicken");

        game.State.Animals.Add(new AnimalState { Id = 706, Kind = "duck", Name = "Duck" });
        Refresh();
        Row("Chicken, ").All<Button>().Single().Disabled.ShouldBeTrue();
        Row("Duck, ").All<Button>().Single().Disabled.ShouldBeTrue();
    }

    /// <summary>The scholar's shop takes the pieces the collection lacks.</summary>
    [Test]
    public void TheScholarTakesPieces()
    {
        game.Arrive("cassius");
        menu.Open(MenuPage.Shop, "cassius");
        Refresh();
        menu.Words().ShouldContain($"Collection 0/{screens.Catalog.Collectibles.Count}");

        player.Inventory[22] = new ItemStack { Item = "ruby", Count = 1 };
        player.Inventory[23] = new ItemStack { Item = "ruby", Count = 1 };
        Refresh();
        menu.Buttons("Donate").Count.ShouldBe(1);
        menu.Press("Donate");
        sent.ShouldContain(command => command.Kind == CommandKind.Donate && command.Number == 22);

        game.World.Collection.Add("ruby");
        Refresh();
        menu.Buttons("Donate").ShouldBeEmpty();
        menu.Words().ShouldContain($"Collection 1/{screens.Catalog.Collectibles.Count}");

        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldContain("Collection 1: Ruby");
    }

    /// <summary>The journal tells of skills and animals.</summary>
    [Test]
    public void TheJournalTellsOfSkillsAndAnimals()
    {
        player.Practice[SkillKind.Mining] = 150;
        game.State.Animals.Add(new AnimalState { Id = 700, Kind = "cow", Name = "Maple", Affection = 100 });
        game.State.Animals.Add(new AnimalState { Id = 701, Kind = "chicken", Name = "Poppy", Affection = 40 });
        game.State.Animals.Add(new AnimalState { Id = 702, Kind = "duck", Name = "Olive", Fed = false });
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Words().ShouldContain("Mining\n2");

        menu.Open(MenuPage.Journal);
        Refresh();

        string words = menu.Words();
        words.ShouldContain("Maple the cow, very fond of you");
        words.ShouldContain("Poppy the chicken, friendly");
        words.ShouldContain("Olive the duck, still shy, waiting for hay");
        words.ShouldContain("Hay in store: 0");
    }

    /// <summary>The tabs turn round, and a page without a tab does not.</summary>
    [Test]
    public void TabsTurnRound()
    {
        menu.Open(MenuPage.Pack);
        menu.Turn(-1);
        menu.Page.ShouldBe(MenuPage.Map);
        menu.Turn(1);
        menu.Page.ShouldBe(MenuPage.Pack);

        menu.Open(MenuPage.Board);
        menu.Turn(1);
        menu.Page.ShouldBe(MenuPage.Board);
    }

    /// <summary>A tab is reached by its position in the row, among the tabs that are shown, and a page without tabs has none.</summary>
    [Test]
    public void TabsAreReachedByNumber()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        MenuPage[] shown = [.. menu.All<Button>().Where(button => button.Visible && button.ThemeTypeVariation.ToString() is "Tab" or "TabSelected").Select(button => Enum.Parse<MenuPage>(button.Text))];
        shown.Length.ShouldBeGreaterThan(2);

        menu.Go(2).ShouldBeTrue();
        menu.Page.ShouldBe(shown[2]);
        menu.Go(0).ShouldBeTrue();
        menu.Page.ShouldBe(MenuPage.Pack);
        menu.Go(shown.Length).ShouldBeFalse();
        menu.Page.ShouldBe(MenuPage.Pack);

        menu.Open(MenuPage.Pause);
        menu.Go(0).ShouldBeFalse();
        menu.Page.ShouldBe(MenuPage.Pause);
    }

    /// <summary>The board's Villagers, Tasks, Crew and Notices tabs are the first four.</summary>
    [Test]
    public void TheBoardsTabsAreReachedByNumber()
    {
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Go(1).ShouldBeTrue();
        Refresh();
        menu.All<Button>().Single(button => button.Text == "Tasks").ThemeTypeVariation.ToString().ShouldBe("TabSelected");

        menu.Go(0).ShouldBeTrue();
        Refresh();
        menu.All<Button>().Single(button => button.Text == "Villagers").ThemeTypeVariation.ToString().ShouldBe("TabSelected");

        menu.Go(2).ShouldBeTrue();
        Refresh();
        menu.All<Button>().Single(button => button.Text == "Crew").ThemeTypeVariation.ToString().ShouldBe("TabSelected");
        menu.Go(3).ShouldBeTrue();
        Refresh();
        menu.All<Button>().Single(button => button.Text == "Notices").ThemeTypeVariation.ToString().ShouldBe("TabSelected");
        menu.Go(4).ShouldBeFalse();
    }

    /// <summary>The board's Notices tab lists what neighbors have pinned, with a way to take up a notice that counts deeds and to hand one in.</summary>
    [Test]
    public void TheBoardListsNotices()
    {
        NoticeInfo deed = game.Services.Catalog.Tales.Notices.First(notice => notice.Total is not null);
        NoticeInfo items = game.Services.Catalog.Tales.Notices.First(notice => notice.Total is null && notice.Id.Sum(letter => letter) % 3 == deed.Id.Sum(letter => letter) % 3);
        game.Arrive(deed.Villager, items.Villager);
        game.World.Day = Enumerable.Range(1, 40).First(day => deed.Week(day) && items.Week(day));
        game.Hold(game.Player, items.Needs.Keys.First(), items.Needs.Values.First());
        game.Player.Arcs.Clear();

        menu.Open(MenuPage.Board);
        Refresh();
        menu.Go(3).ShouldBeTrue();
        Refresh();

        menu.Buttons("Take").Count.ShouldBeGreaterThanOrEqualTo(1);
        menu.All<Label>().ShouldContain(label => label.Text == deed.Title);
    }

    /// <summary>With a gamepad a button has the focus and keeps it as the page is redrawn.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGamepadKeepsItsPlace()
    {
        menu.Pad = true;
        menu.Open(MenuPage.Shop, "marigold");
        Refresh();
        await TestScene.Frames();
        Button all = menu.Buttons("All")[0];
        all.GrabFocus();
        int place = screens.Ui.Focused(menu);
        place.ShouldBeGreaterThanOrEqualTo(0);

        game.World.Money--;
        Refresh();
        await TestScene.Frames();

        screens.Ui.Focused(menu).ShouldBe(place);

        menu.Pad = false;
        Refresh();
        await TestScene.Frames();
        screens.Ui.Focused(menu).ShouldBe(-1);
        menu.All<Button>().ShouldAllBe(button => button.FocusMode == Control.FocusModeEnum.None);
    }

    private List<Button> Buys()
        => [.. new[] { "Chicken, ", "Duck, ", "Cow, ", "Sheep, " }.SelectMany(name => Row(name).All<Button>())];

    /// <summary>A page without tabs is as tall as what is on it, and a tabbed one keeps its size.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AShortPageLeavesNoEmptyPanel()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        await TestScene.Frames(4);
        float tabbed = menu.All<PanelContainer>().First().Size.Y;

        menu.Open(MenuPage.Bottle);
        Refresh();
        await TestScene.Frames(4);
        menu.All<PanelContainer>().First().Size.Y.ShouldBeLessThan(tabbed / 2);

        menu.Open(MenuPage.Pack);
        Refresh();
        await TestScene.Frames(4);
        menu.All<PanelContainer>().First().Size.Y.ShouldBe(tabbed);
    }

    private HBoxContainer Row(string start)
        => menu.All<HBoxContainer>().First(row => row.All<Label>().Any(label => label.Text.StartsWith(start, StringComparison.Ordinal)));

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    /// <summary>Only the Pack and the Journal are there at the start, and the rest come with the first steps.</summary>
    [Test]
    public void TabsOpenAsTheFirstStepsAreDone()
    {
        game.World.Mission = 0;
        menu.Open(MenuPage.Pack);
        Refresh();
        menu.Open(MenuPage.Map);
        menu.Page.ShouldBe(MenuPage.Pack);

        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("Read the message board");

        menu.Buttons("Build").ShouldBeEmpty("building has no tab");

        game.World.Mission = screens.Catalog.Missions.ToList().FindIndex(mission => mission.Counter == "recruited");
        Refresh();
        menu.Open(MenuPage.Map);
        menu.Page.ShouldBe(MenuPage.Journal);

        game.World.Mission++;
        Refresh();
        menu.Open(MenuPage.Calendar);
        menu.Page.ShouldBe(MenuPage.Calendar);
        menu.Open(MenuPage.Map);
        menu.Page.ShouldBe(MenuPage.Calendar, "the map waits for the first obstacle to be cleared");

        game.World.Cleared.Add("bridge");
        Refresh();
        menu.Open(MenuPage.Map);
        menu.Page.ShouldBe(MenuPage.Map);

        // The keys ask with every page shut, after what they ask for has opened or before it has.
        menu.Close();
        game.World.Cleared.Clear();
        Refresh();
        menu.Open(MenuPage.Map);
        menu.IsOpen.ShouldBeFalse();

        game.World.Cleared.Add("bridge");
        Refresh();
        menu.Open(MenuPage.Map);
        menu.IsOpen.ShouldBeTrue();
    }

    /// <summary>The map shows the settlement and each area whose obstacle has been cleared, and nothing else.</summary>
    [Test]
    public void TheMapShowsOnlyOpenedAreas()
    {
        MapState overworld = game.State.Maps["overworld"];
        MapView view = new(game.State, player, screens);
        player.Map = "overworld";
        player.X = TestAt.Of("settlement", 20, 20).X;
        player.Y = TestAt.Of("settlement", 20, 20).Y;
        game.World.Cleared.Clear();

        HashSet<string> open = view.Opened(overworld);
        open.ShouldContain("settlement");
        open.ShouldNotContain("forest");
        open.ShouldNotContain("river");
        open.ShouldNotContain("highlands");

        game.World.Cleared.Add("bridge");
        game.World.Cleared.Add("log");
        open = view.Opened(overworld);
        open.ShouldContain("river");
        open.ShouldContain("forest");
        open.ShouldNotContain("coast");
    }

    /// <summary>Crafting has no tab, and a station's page lists only what is made there.</summary>
    [Test]
    public void EachStationListsItsOwnRecipes()
    {
        player.Seen.UnionWith(["wood", "stone", "copper_ore", "wheat", "flour", "egg", "milk"]);
        menu.Buttons("Craft").ShouldBeEmpty("crafting has no tab");
        menu.Open(MenuPage.Craft, "furnace");
        Refresh();
        menu.All<SlotButton>().ShouldAllBe(slot => game.Services.Catalog.Recipes.Any(recipe => recipe.Output == slot.Name.ToString() && game.Services.Catalog.StationOf(recipe) == "furnace"));
        menu.All<SlotButton>().ShouldContain(slot => slot.Name == "copper_bar");

        menu.Open(MenuPage.Craft, "workbench");
        Refresh();
        menu.All<SlotButton>().ShouldContain(slot => slot.Name == "hoe");
        menu.All<SlotButton>().ShouldNotContain(slot => slot.Name == "copper_bar");
    }

    /// <summary>A recipe is listed only once everything in it has been held.</summary>
    [Test]
    public void CraftingListsWhatHasBeenSeen()
    {
        game.Arrive("finn");
        player.Seen.Clear();
        player.Seen.UnionWith(["wood", "stone"]);
        menu.Open(MenuPage.Craft, "workbench");
        Refresh();
        menu.All<SlotButton>().ShouldContain(slot => slot.Name == "hoe");
        menu.All<SlotButton>().ShouldContain(slot => slot.Name == "workbench");
        menu.All<SlotButton>().ShouldNotContain(slot => slot.Name == "rod", "fiber has not been held");

        player.Seen.Add("fiber");
        Refresh();
        menu.All<SlotButton>().ShouldContain(slot => slot.Name == "rod");
    }

    /// <summary>The journal shows only what has been found, and no neighbor who has not come.</summary>
    [Test]
    public void TheJournalHidesWhatIsUndiscovered()
    {
        game.State.Villagers["bram"].Arrived = false;
        menu.Open(MenuPage.People);
        Refresh();

        menu.Words().ShouldContain("Rowan");
        menu.Words().ShouldNotContain("Bram");
        menu.Words().ShouldNotContain("???");
        menu.Words().ShouldNotContain("Achievements");
        menu.Words().ShouldNotContain("Skills");
        menu.Words().ShouldNotContain("Sunpetals");
    }

    /// <summary>The board lists the neighbors who could join once those before them live here, each as a large flyer with a face, name, role and a self written introduction, and a flyer gives way to a notice for the neighbor once its construction area is placed.</summary>
    [Test]
    public void TheBoardOffersHomesToNeighbors()
    {
        game.State.Villagers["bram"].Arrived = false;
        menu.Open(MenuPage.Board);
        Refresh();

        menu.Words().ShouldNotContain("Sable", Case.Sensitive, "nobody is listed before the neighbors who come before them live here");
        menu.Words().ShouldContain("Pell");
        game.State.Villagers["bram"].Arrived = true;
        Refresh();

        menu.Words().ShouldContain("Sable");
        menu.Words().ShouldContain("Warden");
        menu.Words().ShouldContain(game.Services.Catalog.Recruits.First(known => known.Villager == "sable").Intro, Case.Sensitive);
        menu.Words().ShouldNotContain("Juniper", Case.Sensitive, "later villagers are not listed yet");
        menu.Buttons("Build Home").ShouldBeEmpty();
        menu.Buttons("Feed").ShouldBeEmpty();
        menu.Buttons("Recruit").ShouldBeEmpty();

        player.Visiting = "board";
        game.Send(player, CommandKind.Begin, text: "tent_sable");
        game.World.Sites.ShouldContainKey("tent_sable");
        Refresh();
        menu.Words().ShouldContain("Pell");
        menu.Words().ShouldNotContain(game.Services.Catalog.Recruits.First(known => known.Villager == "sable").Intro, Case.Sensitive, "a neighbor with a home underway shows notices rather than an introduction");
    }

    /// <summary>The tabs of the board only appear once somebody has moved in, and until then it is only flyers.</summary>
    [Test]
    public void TheBoardTabsWaitForTheFirstNeighbor()
    {
        foreach (VillagerState known in game.State.Villagers.Values)
        {
            known.Arrived = false;
        }

        menu.Open(MenuPage.Board);
        Refresh();
        menu.Buttons("Tasks").ShouldBeEmpty();
        menu.Buttons("Villagers").ShouldBeEmpty();
        menu.Buttons("Crew").ShouldBeEmpty();

        game.Arrive("rowan");
        Refresh();
        menu.Buttons("Tasks").ShouldNotBeEmpty();
        menu.Buttons("Villagers").ShouldNotBeEmpty();
        menu.Buttons("Crew").ShouldNotBeEmpty();
    }

    /// <summary>A task is a compact flyer naming what it unlocks and what it needs as pictures with the names on hover, and pressing it opens its page, where it is handed over.</summary>
    [Test]
    public void TheBoardShowsEachTaskAsAFlyer()
    {
        game.Arrive("rowan");
        TaskInfo task = game.Services.Catalog.Task("rowan_bridge")!;
        game.World.Tasks.Remove(task.Id);
        game.World.Ready.Remove(task.Id);
        foreach (string item in task.Needs.Keys)
        {
            player.Inventory.Remove(item, player.Inventory.CountOf(item));
        }

        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Tasks");
        Refresh();

        string words = menu.Words();
        words.ShouldContain(game.Services.Settlement.Unlocks(game.Context, task)[0]);
        words.ShouldNotContain(task.Title);
        words.ShouldContain($"0/{task.Needs.Values.First()}");
        menu.Buttons("Deliver").ShouldBeEmpty();
        menu.All<HBoxContainer>().ShouldContain(need => need.TooltipText == game.Services.Catalog.Items[task.Needs.Keys.First()].Name);

        menu.All<Button>().Where(button => button.ThemeTypeVariation == "Cover").ShouldNotBeEmpty();
        Button cover = menu.All<Button>().First(button => button.ThemeTypeVariation == "Cover");
        cover.TooltipText.ShouldNotBeEmpty();
        cover.GetParent<PanelContainer>().GetThemeStylebox("panel").GetContentMargin(Side.Left).ShouldBe(0);
        menu.Open(MenuPage.Task, task.Id);
        Refresh();
        menu.Words().ShouldContain(game.Services.Settlement.Unlocks(game.Context, task)[0]);

        game.World.Ready.Add(task.Id);
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Tasks");
        Refresh();
        menu.Words().ShouldContain("Talk to Rowan");
    }

    /// <summary>Pressing a recruit's flyer asks to place their construction area.</summary>
    [Test]
    public void PressingAFlyerAsksForAPlace()
    {
        game.State.Villagers["bram"].Arrived = false;
        menu.Open(MenuPage.Board);
        Refresh();
        menu.All<Button>().First(button => button.ThemeTypeVariation == "Cover").EmitSignal(BaseButton.SignalName.Pressed);
        sent.ShouldContain(command => command.Kind == CommandKind.Plan && command.Text.StartsWith("tent_", StringComparison.Ordinal));
    }

    /// <summary>The relationships tab lists every neighbor with a colored label for how well they know the player, and what a personal task asks.</summary>
    [Test]
    public void ThePeopleTabShowsHowWellEachIsKnown()
    {
        foreach (VillagerState known in game.State.Villagers.Values)
        {
            known.Arrived = false;
        }

        menu.Open(MenuPage.People);
        Refresh();
        menu.Words().ShouldContain("Nobody has moved in yet.");

        game.World.Lessons.Remove("odile");
        game.Arrive("rowan", "odile");
        game.World.Lessons.Remove("odile");
        player.Relationship("odile").Level = 3;
        menu.Open(MenuPage.People);
        Refresh();

        string words = menu.Words();
        words.ShouldContain("Odile");
        words.ShouldContain("Rowan");
        words.ShouldContain("Acquaintance");
        words.ShouldContain("Good friend");
        words.ShouldNotContain("Can teach");

        player.Relationship("rowan").Task = new PersonalTask { Item = "wood", Count = 4 };
        Refresh();
        menu.Words().ShouldContain("Wants 4 wood from you.");
    }

    /// <summary>A keeper's page lists what the level of their home lets them sell, which is what the host sells.</summary>
    [Test]
    public void AShopListsWhatTheKeepersHomeAllows()
    {
        string ore = game.Services.Catalog.Items["iron_ore"].Name;
        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Words().ShouldNotContain(ore, customMessage: "his home is still a tent");

        game.State.Villagers["bram"].HomeTier = 2;
        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Words().ShouldContain(ore);
    }

    private void Slot(int index)
        => menu.All<SlotButton>().ElementAt(index).EmitSignal(BaseButton.SignalName.Pressed);

    private IEnumerable<string> Offered()
        => menu.All<Button>().Where(button => button.IsVisibleInTree()).Select(button => button.Text);
}
