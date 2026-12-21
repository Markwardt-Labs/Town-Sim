namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screens of the shrine, the perks, the field guide, the bow and the insects.</summary>
internal sealed class ValleyScreensTests(Node testScene) : TestClass(testScene)
{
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
        Input.ActionRelease("use_tool");
        menu.QueueFree();
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The shrine page shows what is still wanted and offers only when something carried helps.</summary>
    [Test]
    public void TheShrinePageTakesOfferings()
    {
        menu.Open(MenuPage.Shrine);
        Refresh();

        menu.Words().ShouldContain("Offering of Seeds");
        menu.Words().ShouldContain("Parsnip 0/5");
        menu.Words().ShouldNotContain("you carry");
        menu.Buttons("Offer what you carry").Count.ShouldBe(6);
        menu.Buttons("Offer what you carry").ShouldAllBe(button => button.Disabled);

        player.Inventory[20] = new ItemStack { Item = "parsnip", Count = 3 };
        Refresh();
        menu.Words().ShouldContain("Parsnip 0/5 (you carry 3)");
        menu.Buttons("Offer what you carry").Count(button => !button.Disabled).ShouldBe(1);
        menu.Press("Offer what you carry");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.Offer, Text = "verdant" });

        game.World.Count("offer_verdant_parsnip", 5);
        Refresh();
        menu.Words().ShouldContain("Parsnip 5/5");
        menu.Buttons("Offer what you carry").ShouldAllBe(button => button.Disabled, "what is full wants no more");

        game.World.Boons.Add("verdant");
        Refresh();
        menu.Words().ShouldNotContain("Parsnip");
        menu.Words().ShouldContain("Crops sometimes grow two days in one.");
        menu.Buttons("Offer what you carry").Count.ShouldBe(5);
    }

    /// <summary>The self page offers both perks of a skill at level five, and then names the one taken.</summary>
    [Test]
    public void ThePerksAreOffered()
    {
        player.Practice[SkillKind.Farming] = 1;
        menu.Open(MenuPage.Self);
        Refresh();
        menu.Buttons("Take").ShouldBeEmpty();

        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            player.Practice[skill] = 750;
        }

        Refresh();
        int offered = menu.Buttons("Take").Count;
        offered.ShouldBeGreaterThanOrEqualTo(12);
        menu.Words().ShouldContain("Farming: Grower. Harvests double more often.");
        menu.Press("Take");
        sent.ShouldHaveSingleItem().ShouldBe(new PlayerCommand { Kind = CommandKind.ChoosePerk, Text = "grower" });

        player.Perks.Add("grower");
        Refresh();
        menu.Buttons("Take").Count.ShouldBeLessThan(offered);
        menu.Words().ShouldContain("* Grower: Harvests double more often.");
        menu.Words().ShouldNotContain("Farming: Rancher");
    }

    /// <summary>The field guide hides the names of insects not yet netted.</summary>
    [Test]
    public void TheJournalKeepsAFieldGuide()
    {
        menu.Open(MenuPage.Journal);
        Refresh();
        menu.Words().ShouldNotContain("Insects");

        game.World.Insects.Add("white_butterfly");
        Refresh();

        menu.Words().ShouldContain($"Insects 1/{game.Services.Catalog.Critters.Count}");
        menu.Words().ShouldContain("White Butterfly: farm, forest");
        menu.Words().ShouldContain("???: mine; Spring/Summer/Fall/Winter, all day");
    }

    /// <summary>A bundle in a shop says how many it is.</summary>
    [Test]
    public void ShopsShowBundles()
    {
        VillagerInfo seller = game.Services.Catalog.Villagers.Single(villager => villager.Stock.Any(offer => offer.Item == "arrow"));
        game.Arrive(seller.Id);

        menu.Open(MenuPage.Shop, seller.Id);
        Refresh();

        menu.Words().ShouldContain("Arrow x10");
        menu.Words().ShouldContain("Bow");
        menu.Words().ShouldContain("600");
    }

    /// <summary>The prompt before the shrine asks for an offering, and its page opens when the host says so.</summary>
    [Test]
    public void TheShrineIsOfferedOnScreen()
    {
        game.Stand(player, TestAt.Of("forest", 11, 10), "forest");
        player.Facing = Direction.Up;
        game.Hold(player, null);
        Tick();

        screen.Offered.ShouldContain("E: Make an offering");

        session.Pending.Add(new SimEvent { Kind = SimEventKind.OpenShrine });
        Tick();
        screen.Menu.IsOpen.ShouldBeTrue();
        screen.Menu.Page.ShouldBe(MenuPage.Shrine);
        screen.Words().ShouldContain("Offering of Seeds");
    }

    /// <summary>A tool goes where the farmer faces, whatever the mouse does. A blade strikes toward the mouse, an arrow or snowball goes to it, and what is set down goes under it as near as can be reached, until a gamepad is used and all of them go where faced.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ToolsGoWhereFacedAndWeaponsWhereTheMousePoints()
    {
        Cell stand = TestAt.Of("settlement", 14, 34);
        game.Stand(player, stand);
        player.Facing = Direction.Up;
        Cell ahead = TestAt.Of("settlement", 14, 33);

        foreach (string held in (string[])["bow", "snowball", "hoe", "sword", "fence"])
        {
            game.Hold(player, held);
            await Settle();
            session.Sent.Clear();
            screen._UnhandledInput(new InputEventAction { Action = "use_tool", Pressed = true });
            session.Sent.Last(command => command.Kind == CommandKind.Use).Cell.ShouldBe(ahead, held + " with no mouse");
        }

        Vector2 corner = screen.All<WorldView>().Single().Corner;
        screen._Input(new InputEventMouseMotion { Position = (new Vector2(stand.X + 6.5f, stand.Y + 0.5f) * 16) - corner });

        foreach ((string held, Cell expected) in new (string, Cell)[] { ("hoe", ahead), ("watering_can", ahead), ("bow", new Cell(stand.X + 6, stand.Y)), ("snowball", new Cell(stand.X + 6, stand.Y)), ("sword", new Cell(stand.X + 1, stand.Y)), ("fence", new Cell(stand.X + 1, stand.Y)) })
        {
            game.Hold(player, held);
            await Settle();
            session.Sent.Clear();
            screen._UnhandledInput(new InputEventAction { Action = "use_tool", Pressed = true });
            session.Sent.Last(command => command.Kind == CommandKind.Use).Cell.ShouldBe(expected, held + " with the mouse to the right");
        }

        screen._Input(new InputEventMouseMotion { Position = (new Vector2(stand.X - 0.5f, stand.Y + 1.5f) * 16) - corner });
        game.Hold(player, "fence");
        await Settle();
        session.Sent.Clear();
        screen._UnhandledInput(new InputEventAction { Action = "use_tool", Pressed = true });
        session.Sent.Last(command => command.Kind == CommandKind.Use).Cell.ShouldBe(new Cell(stand.X - 1, stand.Y + 1), "a placeable under a mouse in reach");

        screen._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        session.Sent.Clear();
        screen._UnhandledInput(new InputEventAction { Action = "use_tool", Pressed = true });
        session.Sent.Last(command => command.Kind == CommandKind.Use).Cell.ShouldBe(ahead, "a gamepad faces");
    }

    /// <summary>Insects and arrows are drawn where they are and glow if they can. An insect that comes out in sight flies in from beyond the edge of the screen and one that goes flies off out of sight first, while an arrow goes when it goes.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task InsectsAndArrowsAreDrawn()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        await Settle();
        int sprites = Sprites();
        int lights = screen.All<PointLight2D>().Count();

        CritterState firefly = new() { Id = 500, Kind = "firefly", Map = "overworld", X = Spot(15, 34).X, Y = Spot(15, 34).Y, DriftX = -1 };
        game.State.Critters.Add(firefly);
        game.State.Critters.Add(new CritterState { Id = 501, Kind = "ladybug", Map = "overworld", X = Spot(16, 34).X, Y = Spot(16, 34).Y });
        game.State.Critters.Add(new CritterState { Id = 502, Kind = "ladybug", Map = "home", X = 16, Y = 34 });
        game.State.Arrows.Add(new ArrowState { Id = 503, Map = "overworld", X = Spot(15, 33).X, Y = Spot(15, 33).Y, DriftX = 0, DriftY = 13 });
        game.State.Arrows.Add(new ArrowState { Id = 504, Map = "home", X = 15, Y = 33 });
        game.State.Phase = DayPhase.Evening;
        await Settle();

        Sprites().ShouldBe(sprites + 3);
        screen.All<PointLight2D>().Count().ShouldBe(lights + 1);
        PointLight2D glow = screen.All<PointLight2D>().Single(light => light.TextureScale < 0.5f);
        Sprite2D fly = glow.GetParent<Sprite2D>();
        Vector2 perch = Spot(15, 34) * 16;
        fly.Position.DistanceTo(perch).ShouldBeGreaterThan(48, "the map was already in sight, so it flies in");
        float gap = fly.Position.DistanceTo(perch);
        Tick();
        fly.Position.DistanceTo(perch).ShouldBeLessThan(gap);

        for (int tick = 0; tick < 300 && fly.Position.DistanceTo(perch) > 2; tick++)
        {
            Tick();
        }

        // Come in, it flutters about as the host has it.
        Tick();

        glow.Energy.ShouldBeGreaterThan(0);
        glow.GetParent<Sprite2D>().FlipH.ShouldBeTrue();
        Sprite2D arrow = screen.All<Sprite2D>().Single(sprite => MathF.Abs(sprite.Rotation - (MathF.PI / 2)) < 0.001f);
        arrow.Position.ShouldBe(Spot(15, 33) * 16);

        firefly.X = Spot(17, 34).X;
        float before = glow.GetParent<Sprite2D>().Position.X;
        game.State.Arrows[0].Y = Spot(15, 34).Y;
        Tick();
        glow.GetParent<Sprite2D>().Position.X.ShouldBeGreaterThan(before);
        arrow.Position.ShouldBe(Spot(15, 34) * 16);

        game.State.Critters.Clear();
        game.State.Arrows.Clear();
        await Settle();
        Sprites().ShouldBe(sprites + 2, "the insects fly off, still in sight");

        for (int tick = 0; tick < 400 && Sprites() > sprites; tick++)
        {
            Tick();
        }

        await Settle();
        Sprites().ShouldBe(sprites);
        screen.All<PointLight2D>().Count().ShouldBe(lights);
    }

    /// <summary>An insect netted goes into the net at once.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANettedInsectGoesAtOnce()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        player.Inventory[0] = new ItemStack { Item = "net", Count = 1 };
        player.Selected = 0;
        player.Stowed = false;
        game.State.Critters.Add(new CritterState { Id = 600, Kind = "ladybug", Map = "overworld", X = Spot(15.5f, 34.5f).X, Y = Spot(15.5f, 34.5f).Y });
        await Settle();
        int sprites = Sprites();

        for (int tick = 0; tick < 300; tick++)
        {
            Tick();
        }

        game.State.Critters.Clear();
        await Settle();
        Sprites().ShouldBe(sprites - 1);
    }

    /// <summary>A beast walking toward or away from the screen is shown head on or from behind, keeps that way while it stands, and is flipped only when seen from the side.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task BeastsTurnTheWayTheyWalk()
    {
        AnimalState cow = new() { Id = 900, Kind = "cow", Name = "Clover", X = Spot(16, 34).X, Y = Spot(16, 34).Y, FacingLeft = true };
        game.State.Animals.Add(cow);
        await Settle();

        Shows("animal_cow", true);

        cow.Y += 0.5f;
        await Settle();
        Shows("animal_cow_down", false);
        await Settle();
        Shows("animal_cow_down", false);

        cow.Y -= 0.5f;
        await Settle();
        Shows("animal_cow_up", false);

        cow.X -= 0.5f;
        await Settle();
        Shows("animal_cow", true);
    }

    /// <summary>A beast standing about blinks and stirs now and then, and does neither while it walks.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task StandingBeastsBlinkAndStir()
    {
        AnimalState cow = new() { Id = 900, Kind = "cow", Name = "Clover", X = Spot(16, 34).X, Y = Spot(16, 34).Y };
        game.State.Animals.Add(cow);
        // In rain nothing grazes, which would hide the standing picture.
        game.World.Weather = Weather.Rain;
        game.State.Phase = DayPhase.Morning;
        await Settle();
        Rect2 idle = screens.Art.Region(screens.Art.Coat("animal_cow", cow.Id) + "_idle");

        IReadOnlyList<int> Fidgets()
        {
            HashSet<int> shown = [];

            for (int tick = 0; tick < 130; tick++)
            {
                Tick();

                foreach (Sprite2D sprite in screen.All<Sprite2D>().Where(sprite => sprite.RegionEnabled && idle.HasPoint(sprite.RegionRect.Position)))
                {
                    shown.Add((int)((sprite.RegionRect.Position.X - idle.Position.X) / (idle.Size.X / 2)));
                }
            }

            return [.. shown.Order()];
        }

        Fidgets().ShouldBe([0, 1]);

        cow.Moving = true;
        Fidgets().ShouldBeEmpty();
    }

    /// <summary>A monster drawn in profile turns to face the way it goes, whichever way it was drawn, and a blow that throws it back does not turn it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task MonstersTurnToFaceTheirWay()
    {
        EnemyState boar = new() { Id = 910, Kind = "boar", Map = "overworld", X = Spot(16, 34).X, Y = Spot(16, 34).Y, Health = 10 };
        EnemyState shark = new() { Id = 920, Kind = "shark", Map = "overworld", X = Spot(22, 34).X, Y = Spot(22, 34).Y, Health = 10 };
        game.State.Enemies.Clear();
        game.State.Enemies.AddRange([boar, shark]);
        await Settle();

        bool Flipped(EnemyState enemy)
        {
            Rect2 region = screens.Art.Region(screens.Art.Coat("enemy_" + enemy.Kind, enemy.Id));
            return screen.All<Sprite2D>().Single(sprite => sprite.RegionEnabled && region.HasPoint(sprite.RegionRect.Position)).FlipH;
        }

        boar.X -= 0.5f;
        shark.X -= 0.5f;
        await Settle();
        Flipped(boar).ShouldBeTrue();
        Flipped(shark).ShouldBeFalse();

        boar.X += 0.5f;
        shark.X += 0.5f;
        await Settle();
        Flipped(boar).ShouldBeFalse();
        Flipped(shark).ShouldBeTrue();

        boar.Hurt = 1;
        boar.X -= 0.5f;
        await Settle();
        Flipped(boar).ShouldBeFalse();
    }

    /// <summary>A standing beast puts its head down to feed now and then on a fine day, and it and a pet at home doze off in the evening.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task BeastsGrazeByDayAndDozeAtEvening()
    {
        // Each feeds in its own time, so of a small flock some have their heads down whenever one looks.
        game.State.Animals.AddRange(Enumerable.Range(0, 7).Select(index => new AnimalState { Id = 900 + index, Kind = "sheep", Name = "Bramble", X = Spot(12 + index, 34).X, Y = Spot(12 + index, 34).Y }));
        PetState dog = new() { Id = 950, Kind = "dog", Name = "Biscuit", X = Spot(20, 34).X, Y = Spot(20, 34).Y };
        game.State.Pets.Add(dog);
        game.World.Weather = Weather.Sunny;
        game.State.Phase = DayPhase.Morning;
        await Settle();

        Drawn("animal_sheep_graze").ShouldBeTrue();
        Drawn("animal_sheep").ShouldBeTrue();
        Drawn("pet_dog_sleep").ShouldBeFalse();

        game.World.Weather = Weather.Rain;
        await Settle();
        Drawn("animal_sheep_graze").ShouldBeFalse();

        game.State.Phase = DayPhase.Evening;
        await Settle();
        Drawn("animal_sheep_sleep").ShouldBeTrue();
        Drawn("pet_dog_sleep").ShouldBeTrue();
        Drawn("snooze").ShouldBeTrue();

        dog.Follows = player.Id;
        await Settle();
        Drawn("pet_dog_sleep").ShouldBeFalse();
    }

    /// <summary>A house has the season set out by its door and a wreath on it in winter, and a pet that has stood a moment sits.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task DoorstepsFollowTheSeasonAndRestingPetsSit()
    {
        game.Stand(player, TestAt.Of("settlement", 20, 34));
        BuildingState home = game.Farm.Buildings.Single(building => building.Id == "home");
        (home.Sprite, home.Width, home.Height) = ("house_player_1", 4, 3);
        game.State.Pets.Add(new PetState { Id = 950, Kind = "dog", Name = "Biscuit", X = player.X + 1, Y = player.Y, Follows = player.Id });
        game.World.Day = 60;
        session.MapRevision++;
        await Settle();

        Dressed("step_fall_1").ShouldBeTrue();
        Drawn("pet_dog_sit").ShouldBeFalse();

        foreach (int frame in Enumerable.Range(0, 32))
        {
            screen._Process(0.1);
        }

        Drawn("pet_dog_sit").ShouldBeTrue();

        game.World.Day = 87;
        session.MapRevision++;
        await Settle();
        Dressed("door_wreath_1").ShouldBeTrue();
        Dressed("step_fall_1").ShouldBeFalse();
    }

    private bool Dressed(string picture)
        => screen.All<Sprite2D>().Any(sprite => !sprite.IsQueuedForDeletion() && screens.Art.IsLookOf(sprite.Texture, picture));

    /// <summary>A tree on the southern edge stands below the map, each to its own depth so that the crowns are not a ruled hedge, and a farmer down there finds the toolbar moved out of the way to the top.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheFootOfAMapIsKeptClear()
    {
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        await Settle();
        Hud hud = screen.All<Hud>().Single();
        hud.Raised.ShouldBeFalse();
        int column = TestAt.Of("settlement", 20, 0).X;

        foreach (int x in Enumerable.Range(column - 8, 17))
        {
            game.Farm.Objects[game.Farm.Index(new Cell(x, game.Farm.Height - 1))] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_oak", Health = 1 };
        }

        session.MapRevision++;
        await Settle();
        screen.All<Sprite2D>().ShouldNotContain(sprite => sprite.Position.Y == (game.Farm.Height * 16) - 3 && sprite.Position.X == (column * 16) + 8);

        game.Stand(player, new Cell(column, game.Farm.Height - 2));

        for (int beat = 0; beat < 20 && !hud.Raised; beat++)
        {
            await Settle();
        }

        hud.Raised.ShouldBeTrue();
        List<float> sunk = [.. screen.All<Sprite2D>().Select(sprite => sprite.Position.Y - (game.Farm.Height * 16)).Where(depth => depth is >= 35 and <= 45)];
        sunk.ShouldNotBeEmpty("the border stands below the map");
        sunk.Distinct().Count().ShouldBeGreaterThan(2);

        menu = screen.All<GameMenu>().Single(found => found != menu);
        menu.Open(MenuPage.Pack);
        await Settle();
        hud.Raised.ShouldBeFalse();
    }

    /// <summary>A tree on the northern edge shows its crown, hung over the edge, rather than a bare trunk.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheHeadOfAMapShowsCrownsAndNotTrunks()
    {
        game.Stand(player, TestAt.Of("settlement", 20, 4));
        await Settle();

        List<Sprite2D> crowns = screen.All<Sprite2D>().Where(sprite => sprite.Texture is AtlasTexture && sprite.Position.Y <= 25).ToList();
        crowns.ShouldNotBeEmpty();
        crowns.ShouldAllBe(sprite => ((AtlasTexture)sprite.Texture).Region.Size.Y < 80);
        crowns.Select(sprite => sprite.Position.Y).Distinct().Count().ShouldBeGreaterThan(2, "the crowns hang raggedly");
    }

    /// <summary>A wall of woods with a tree in every row of a column draws only every third, from the foot up, so that each crown shows whole rather than running into the next.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AWallOfWoodsShowsSeparateCrowns()
    {
        MapState farm = game.Farm;
        game.Clear(farm, TestAt.Of("settlement", 20, 27), 7);
        game.Stand(player, TestAt.Of("settlement", 24, 28));

        Cell wall = TestAt.Of("settlement", 20, 0);

        foreach (int y in Enumerable.Range(22, 9))
        {
            farm.Objects[farm.Index(new Cell(wall.X, wall.Y + y))] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_oak", Health = 1 };
        }

        session.MapRevision++;
        await Settle();

        int[] drawn = [.. Enumerable.Range(22, 9).Where(y => screen.All<Sprite2D>().Any(sprite => sprite.Position == new Vector2((wall.X * 16) + 8, ((wall.Y + y + 1) * 16) - 3)))];
        drawn.ShouldBe([24, 27, 30]);
    }

    /// <summary>Beside a way out over the northern edge the crowns hang back from the road, rather than over it behind whatever blocks it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task CrownsHangBackFromAWayOut()
    {
        MapState farm = game.Farm;
        game.Stand(player, new Cell(30, 6));
        game.Clear(farm, new Cell(30, 1), 1);
        farm.Warps.Add(new Warp { From = new Cell(30, 0), Map = "isles", To = new Cell(20, 20) });
        farm.Objects[farm.Index(new Cell(29, 0))] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_oak", Health = 1 };
        farm.Objects[farm.Index(new Cell(31, 0))] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_oak", Health = 1 };
        session.MapRevision++;
        await Settle();

        List<Sprite2D> crowns = [.. screen.All<Sprite2D>().Where(sprite => sprite.Texture is AtlasTexture && sprite.Position.Y <= 25)];
        crowns.ShouldContain(sprite => sprite.Position.X == (29 * 16) + 8 - 16);
        crowns.ShouldContain(sprite => sprite.Position.X == (31 * 16) + 8 + 16);
    }

    /// <summary>The forest walling a map turns with the year, as the trees within it do.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBorderForestFollowsTheSeasons()
    {
        game.Stand(player, TestAt.Of("settlement", 20, 4));

        foreach ((int day, string tree) in (ValueTuple<int, string>[])[(3, "tree_oak"), (87, "tree_oak_winter")])
        {
            game.World.Day = day;
            session.MapRevision++;
            await Settle();

            screen.All<Sprite2D>().ShouldContain(sprite => screens.Art.IsCutFrom(sprite.Texture, tree));
        }
    }

    /// <summary>The oaks of a wood are drawn in several looks of the one tree, picked by their tiles, and stand bare in winter rather than turning into another tree.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AWoodIsDrawnInSeveralLooksOfOneTree()
    {
        MapState farm = game.Farm;
        game.Clear(farm, TestAt.Of("settlement", 24, 28), 6);
        game.Stand(player, TestAt.Of("settlement", 24, 32));

        foreach (int x in Enumerable.Range(19, 11))
        {
            farm.Objects[farm.Index(TestAt.Of("settlement", x, 26 + (x % 2 * 3)))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        }

        foreach ((int day, string look) in (ValueTuple<int, string>[])[(3, "tree_oak"), (87, "tree_oak_winter")])
        {
            game.World.Day = day;
            session.MapRevision++;
            await Settle();

            List<Texture2D> drawn = [.. screen.All<Sprite2D>().Where(sprite => screens.Art.IsLookOf(sprite.Texture, look)).Select(sprite => sprite.Texture)];
            drawn.Count.ShouldBeGreaterThanOrEqualTo(11, look);
            drawn.Distinct().Count().ShouldBeGreaterThan(1, look);
        }
    }

    // A beast counts whichever of its coats it is drawn in.
    private bool Drawn(string picture)
    {
        string pose = ((string[])["_graze", "_sleep", "_down_sit", "_sit", "_down", "_up"]).FirstOrDefault(end => picture.EndsWith(end, StringComparison.Ordinal)) ?? "";
        Rect2[] regions = [.. Enumerable.Range(0, 4).SelectMany(id => Standing(screens.Art.Coat(picture[..^pose.Length], id) + pose))];
        return screen.All<Sprite2D>().Any(sprite => sprite.Visible && sprite.RegionEnabled && regions.Any(region => region.HasPoint(sprite.RegionRect.Position)));
    }

    // The one sprite drawn from a picture, its two frames side by side, and whether it is mirrored.
    private void Shows(string picture, bool flipped)
    {
        Rect2[] regions = [.. Standing(picture)];
        screen.All<Sprite2D>().Single(sprite => sprite.RegionEnabled && regions.Any(region => region.HasPoint(sprite.RegionRect.Position))).FlipH.ShouldBe(flipped, picture);
    }

    // A beast standing about shows its blinks and twitches from a sheet of their own.
    private IEnumerable<Rect2> Standing(string picture)
        => ((string[])[picture, picture + "_idle"]).Where(screens.Art.Has).Select(screens.Art.Region);

    /// <summary>A rug lies on the ground and a floor lamp gives light.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task FurnitureIsDrawn()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        game.Clear(game.Farm, TestAt.Of("settlement", 17, 34), 1);
        await Settle();
        int sprites = Sprites();
        int lights = screen.All<PointLight2D>().Count();

        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 16, 34))] = new MapObject { Kind = ObjectKind.Placed, Item = "red_rug" };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 17, 34))] = new MapObject { Kind = ObjectKind.Placed, Item = "floor_lamp" };
        session.MapRevision++;
        await Settle();

        Sprites().ShouldBe(sprites + 1, "the rug is part of the ground");
        screen.All<PointLight2D>().Count().ShouldBe(lights + 1);
    }

    private Vector2 Spot(float x, float y)
        => new(game.Farm.Origin("settlement").X + x, game.Farm.Origin("settlement").Y + y);

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    private void Tick()
        => screen._Process(0.05);

    private async Task Settle()
    {
        player.Activity = PlayerActivity.Idle;
        Tick();
        await TestScene.Frames(3);
        Tick();
    }

    // The press reaches both the screen and the engine's record of which buttons are down.
    private void Click(bool down)
    {
        InputEventMouseButton click = new() { ButtonIndex = MouseButton.Left, Pressed = down };
        Input.ParseInputEvent(click);
        Input.FlushBufferedEvents();

        if (down)
        {
            Input.ActionPress("use_tool");
            screen._UnhandledInput(click);
        }
        else
        {
            Input.ActionRelease("use_tool");
        }
    }

    private int Sprites()
        => screen.All<Sprite2D>().Count(sprite => sprite is not Effect && sprite.IsVisibleInTree() && sprite.GetParent().Name != "Wildlife" && sprite.Name != "WildShadow");
}
