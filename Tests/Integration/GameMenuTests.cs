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
        game.World.Requests.Add(new RequestState { Id = 4, Villager = "rowan", Item = "wood", Count = 5, Reward = 60, Text = "Planks, please." });
        game.World.Letters.Add(new Letter { Id = 9, From = "Marigold", Text = "A little something.", Gift = "bread", Day = 1 });
        player.Relationship("rowan").Points = 600;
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

    /// <summary>The open pack keeps count of who is ready to move on as friends go to bed and leave.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePackFollowsWhoIsReady()
    {
        PlayerState friend = game.Simulation.Join("Friend");
        menu.Open(MenuPage.Pack);
        Refresh();
        await TestScene.Frames(1);
        menu.Words().ShouldNotContain("Ready:");

        friend.Activity = PlayerActivity.Sleeping;
        Refresh();
        await TestScene.Frames(1);
        menu.Words().ShouldContain("Ready: 1/2.");

        friend.Connected = false;
        Refresh();
        await TestScene.Frames(1);
        menu.Words().ShouldNotContain("Ready:");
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
            (MenuPage.Pack, "", "Pack"),
            (MenuPage.Craft, "", "Craft"),
            (MenuPage.Journal, "", "Mission"),
            (MenuPage.Workshop, "", "Great works"),
            (MenuPage.Shop, "rowan", "Rowan's wares"),
            (MenuPage.Shop, "marigold", "Marigold's wares"),
            (MenuPage.Shop, "bram", "Tool upgrades"),
            (MenuPage.Board, "", "Planks, please."),
            (MenuPage.Post, "pell", "A little something."),
            (MenuPage.Pause, "", "A test status."),
        ];

        foreach ((MenuPage page, string subject, string expected) in pages)
        {
            menu.Open(page, subject);
            Refresh();

            if (page == MenuPage.Board)
            {
                menu.Press("Requests");
                Refresh();
            }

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
        menu.Press("Throw away");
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

    /// <summary>The pack page asks to move the day on, and then to wait a little longer, with the words following the part of the day and the vote.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePackMovesTheDayOn()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        await TestScene.Frames(1);
        menu.All<Button>().ShouldContain(button => button.Text == "Move on");
        menu.Words().ShouldContain("until everyone is ready for the afternoon");
        menu.Press("Move on");
        sent.Last().ShouldBeEquivalentTo(new PlayerCommand { Kind = CommandKind.MoveOn, Number = 1 });

        player.ReadyToMoveOn = true;
        Refresh();
        await TestScene.Frames(1);
        menu.All<Button>().ShouldContain(button => button.Text == "Wait a little longer");
        menu.Press("Wait a little longer");
        sent.Last().Number.ShouldBe(0);

        player.ReadyToMoveOn = false;
        game.State.Phase = DayPhase.Evening;
        Refresh();
        await TestScene.Frames(1);
        menu.All<Button>().ShouldContain(button => button.Text == "Go to bed");
        menu.Words().ShouldContain("until everyone is ready for bed");
    }

    /// <summary>With a gamepad the move on button can be focused like any other.</summary>
    [Test]
    public void AGamepadReachesTheMoveOnButton()
    {
        menu.Pad = true;
        menu.Open(MenuPage.Pack);
        Refresh();

        menu.All<Button>().Where(button => button.Text == "Move on").ShouldAllBe(button => button.FocusMode == Control.FocusModeEnum.All);
        menu.All<Button>().Count(button => button.Text == "Move on").ShouldBe(1);
    }

    /// <summary>Bram's upgrade header shows only while something in the pack can be upgraded.</summary>
    [Test]
    public void BramHeadsTheUpgradesOnlyWhenThereAreSome()
    {
        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Words().ShouldContain("Tool upgrades (5 bars each)");

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            if (player.Inventory[slot] is { } stack && game.Services.Economy.UpgradeOf(stack.Item) is not null)
            {
                player.Inventory[slot] = null;
            }
        }

        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Words().ShouldNotContain("Tool upgrades (5 bars each)");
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

        view._GetTooltip(new Vector2(30, 30)).ShouldBe("Rowan");
        view._GetTooltip(new Vector2(120, 90)).ShouldBe(player.Name);
        view._GetTooltip(new Vector2(70, 120)).ShouldBeEmpty();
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

        view._GetTooltip(new Vector2((rainbow.X + 0.5f) * 3, (rainbow.Y + 0.5f) * 3)).ShouldBe("Rainbow's end");
        view._GetTooltip(new Vector2((ring.X + 0.5f) * 3, (ring.Y + 0.5f) * 3)).ShouldBe("Fairy ring");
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
        List<Vector2> points = [.. Enumerable.Range(0, 80).SelectMany(x => Enumerable.Range(0, 80).Select(y => new Vector2(20 + x, 20 + y)))];

        // A face not covered by any other answers over its whole 12 by 12.
        List<int> shown = [.. points.Select(view._GetTooltip).Where(name => name.Length > 0).CountBy(name => name).Select(face => face.Value)];
        shown.Count.ShouldBeGreaterThanOrEqualTo(4);
        shown.ShouldAllBe(area => area == 144);
        view._GetTooltip(new Vector2(60, 60)).ShouldBe(player.Name);
        view.Free();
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

        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Requests");
        Refresh();
        menu.Press("Deliver");

        sent.Select(command => command.Kind).ShouldBe([CommandKind.Buy, CommandKind.Sell, CommandKind.Sell, CommandKind.Upgrade, CommandKind.Craft, CommandKind.Deposit, CommandKind.Fulfill]);
        sent.Last().Number.ShouldBe(4);
    }

    /// <summary>The page is redrawn when what it shows changes.</summary>
    [Test]
    public void ThePageFollowsTheGame()
    {
        game.World.Requests.Clear();
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Requests");
        Refresh();
        menu.Words().ShouldContain("Nothing pinned up today.");

        game.World.Requests.Add(new RequestState { Id = 8, Villager = "bram", Item = "coal", Count = 2, Text = "Coal!" });
        Refresh();

        menu.Words().ShouldContain("Coal!");
        menu.Words().ShouldNotContain("Nothing pinned up today.");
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
        menu.Words().ShouldContain("Needs: Stone x60, Wood x20, 600g");
        menu.Buttons("Build").ShouldNotBeEmpty();
        game.World.Sites.ShouldBeEmpty();

        menu.Buttons("Build").First().EmitSignal(BaseButton.SignalName.Pressed);
        sent.Last().Kind.ShouldBe(CommandKind.Plan);
        sent.Last().Text.ShouldNotBeEmpty();
        menu.IsOpen.ShouldBeFalse();
        menu.Words().ShouldNotContain("Barn");
        menu.Words().ShouldNotContain("Manor");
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
        menu.Press("X");
        menu.IsOpen.ShouldBeFalse();

        menu.Open(MenuPage.Pause);
        Refresh();
        menu.Press("Save and quit to the main menu");
        menu.Press("Resume");

        quits.ShouldBe(1);
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The pause page switches music and effects, each leaving the other alone.</summary>
    [Test]
    public void SoundCanBeSwitchedFromThePausePage()
    {
        List<(bool Music, bool Effects)> heard = [];
        menu.Heard = (music, effects) => heard.Add((music, effects));
        menu.Open(MenuPage.Pause);
        Refresh();

        menu.All<CheckBox>().Single(box => box.Text == "Music").ButtonPressed = false;
        menu.All<CheckBox>().Single(box => box.Text == "Sound effects").ButtonPressed = false;

        heard.ShouldBe([(false, true), (false, false)]);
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
            menu.Words().ShouldContain("Map");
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
        menu.Words().ShouldContain("The collection: 0/19");

        player.Inventory[22] = new ItemStack { Item = "ruby", Count = 1 };
        player.Inventory[23] = new ItemStack { Item = "ruby", Count = 1 };
        Refresh();
        menu.Buttons("Donate").Count.ShouldBe(1);
        menu.Press("Donate");
        sent.ShouldContain(command => command.Kind == CommandKind.Donate && command.Number == 22);

        game.World.Collection.Add("ruby");
        Refresh();
        menu.Buttons("Donate").ShouldBeEmpty();
        menu.Words().ShouldContain("The collection: 1/19");

        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldContain("Collection 1: Ruby");
    }

    /// <summary>A board with nothing pinned is still a board of cork, not a single note on bare parchment.</summary>
    [Test]
    public void AnEmptyBoardStillFillsWithCork()
    {
        game.World.Requests.Clear();
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Requests");
        Refresh();

        menu.Words().ShouldContain("Nothing pinned up today.");
        PanelContainer cork = menu.All<PanelContainer>().First(panel => panel.ThemeTypeVariation == "Cork");
        cork.CustomMinimumSize.Y.ShouldBeGreaterThanOrEqualTo(150f);
    }

    /// <summary>A bounty is claimed from the board once it is filled.</summary>
    [Test]
    public void ABountyIsClaimedOnTheBoard()
    {
        game.World.Requests.Clear();
        RequestState bounty = new() { Id = 12, Villager = "rowan", Enemy = "slime", Count = 3, Reward = 144, Text = "Slimes!" };
        game.World.Requests.Add(bounty);
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Requests");
        Refresh();
        menu.Words().ShouldContain("Bounty on Slime (0/3)");
        menu.Words().ShouldContain("144");
        menu.Buttons("Claim").Single().Disabled.ShouldBeTrue();

        bounty.Progress = 3;
        Refresh();
        Button claim = menu.Buttons("Claim").Single();
        claim.Disabled.ShouldBeFalse();
        claim.EmitSignal(BaseButton.SignalName.Pressed);

        sent.ShouldContain(command => command.Kind == CommandKind.Fulfill && command.Number == 12);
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
        menu.Words().ShouldContain("Read the message board (0/1)");
        menu.Words().ShouldContain("Walk to the message board in the square");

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
    }

    /// <summary>The map shows the settlement and each area whose obstacle has been cleared, and nothing else.</summary>
    [Test]
    public void TheMapShowsOnlyOpenedAreas()
    {
        MapState overworld = game.State.Maps["overworld"];
        MapView view = new(game.State, player, screens);
        player.Map = "overworld";
        player.X = 70;
        player.Y = 100;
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
        menu.All<SlotButton>().ShouldAllBe(slot => slot.Name.ToString().EndsWith("_bar", StringComparison.Ordinal));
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
        menu.Open(MenuPage.Relationships);
        Refresh();

        menu.Words().ShouldContain("Rowan");
        menu.Words().ShouldNotContain("Bram");
        menu.Words().ShouldNotContain("???");
        menu.Words().ShouldNotContain("Achievements");
        menu.Words().ShouldNotContain("Skills");
        menu.Words().ShouldNotContain("Sunpetals");
    }

    /// <summary>The board's first tab lists the neighbors who could join once those before them live here, and asks for them to be recruited and fed.</summary>
    [Test]
    public void TheBoardRecruitsAndFeedsNeighbors()
    {
        game.State.Villagers["bram"].Arrived = false;
        player.Inventory.Add(game.Services.Catalog.Items["bread"], 2);
        menu.Open(MenuPage.Board);
        Refresh();

        menu.Words().ShouldNotContain("Sable", Case.Sensitive, "nobody is listed before the neighbors who come before them live here");
        menu.Words().ShouldContain("Pell");
        game.State.Villagers["bram"].Arrived = true;
        Refresh();

        menu.Words().ShouldContain("Sable");
        menu.Words().ShouldContain("Tent needs: Wood x20");
        menu.Words().ShouldContain("Needs: Ancient fallen log cleared.");
        menu.Words().ShouldNotContain("Juniper", Case.Sensitive, "later villagers are not listed yet");
        menu.Buttons("Build tent").ShouldNotBeEmpty();
        menu.Buttons("Recruit").ShouldBeEmpty("a villager is recruited once their tent stands");
        menu.Words().ShouldContain("Your neighbors");

        player.Visiting = "board";
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 20);
        player.Inventory.Add(game.Services.Catalog.Items["fiber"], 10);
        game.Send(player, CommandKind.Build, text: "tent_sable");
        game.Farm.Buildings.ShouldContain(building => building.Id == "house_sable");
        Refresh();
        menu.Buttons("Recruit").ShouldNotBeEmpty();
        menu.Buttons("Recruit").ShouldAllBe(button => button.Disabled);

        game.World.Cleared.Add("log");
        Refresh();
        menu.Words().ShouldNotContain("Needs: Ancient fallen log cleared.");

        menu.Press("Feed");
        sent.ShouldContain(command => command.Kind == CommandKind.Feed && command.Text == "rowan");
    }

    /// <summary>The board puts the neighbors still to come above those who live here, and shows what each resident asks before their home is raised.</summary>
    [Test]
    public void TheBoardTracksEachNeighborsRequest()
    {
        game.State.Villagers["bram"].Arrived = false;
        game.World.Cleared.Add("log");
        VillagerRequestInfo request = game.Services.Catalog.VillagerRequests.First(known => known.Villager == "rowan" && known.Level == 0);
        string asked = game.Services.Catalog.Items[request.Item].Name;
        player.Inventory.Remove(request.Item, player.Inventory.CountOf(request.Item));
        menu.Open(MenuPage.Board);
        Refresh();

        string words = menu.Words();
        words.ShouldContain($"Request: {asked} 0/{request.Count}");
        words.IndexOf("Looking for a home", StringComparison.Ordinal).ShouldBeLessThan(words.IndexOf("Your neighbors", StringComparison.Ordinal));
        menu.Buttons("Deliver").ShouldAllBe(button => button.Disabled);

        player.Inventory.Add(game.Services.Catalog.Items[request.Item], 1);
        Refresh();
        menu.Press("Deliver");
        sent.ShouldContain(command => command.Kind == CommandKind.Provide && command.Text == "rowan");

        game.State.Villagers["rowan"].RequestGiven = request.Count;
        Refresh();
        menu.Words().ShouldNotContain("Request: " + asked);
    }

    /// <summary>The relationships tab lists every neighbor with their hearts, puts those with something to teach first, and says what it is.</summary>
    [Test]
    public void TheRelationshipsTabShowsWhoHasSomethingToTeach()
    {
        foreach (VillagerState known in game.State.Villagers.Values)
        {
            known.Arrived = false;
        }

        menu.Open(MenuPage.Relationships);
        Refresh();
        menu.Words().ShouldContain("Nobody has moved in yet.");

        game.Arrive("rowan", "odile");
        player.Lessons.Remove("odile");
        player.Relationship("odile").Points = 2500;
        menu.Open(MenuPage.Relationships);
        Refresh();

        string words = menu.Words();
        words.ShouldContain("Odile");
        words.ShouldContain("Rowan");
        words.ShouldContain("Can teach: ");
        words.IndexOf("Odile", StringComparison.Ordinal).ShouldBeLessThan(words.IndexOf("Rowan", StringComparison.Ordinal));
        words.Split("Can teach").Length.ShouldBe(2, "only the one with a lesson is marked");

        player.Lessons["odile"] = 1;
        Refresh();
        menu.Words().ShouldNotContain("Can teach");
    }

    private void Slot(int index)
        => menu.All<SlotButton>().ElementAt(index).EmitSignal(BaseButton.SignalName.Pressed);
}
