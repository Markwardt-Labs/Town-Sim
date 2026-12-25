namespace Markwardt.TownSim;

/// <summary>Tests of a host and a joined player over a connection held in memory.</summary>
internal sealed class SessionTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell plot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private TempFolder folder = null!;
    private SaveStore saves = null!;
    private FakeNetwork network = null!;
    private HostSession host = null!;
    private ClientSession client = null!;
    private FakeTransport clientEnd = null!;
    private List<SimEvent> hostEvents = null!;
    private List<SimEvent> clientEvents = null!;

    /// <summary>Hosts a game and joins it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Simulation.Leave("ada");
        folder = new TempFolder();
        saves = new SaveStore(game.Services.Json, folder.Data);
        network = new FakeNetwork();
        IStoryDirector director = new IStoryDirector.Factory(game.Services.Scripted, game.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), game.Services.Director, game.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        host = new HostSession(game.Simulation, director, network.Host, game.Services.Wire, game.Services.Json, saves, "coop", "Ada", "ada-key", storytellers: Storyteller);
        hostEvents = [];
        clientEvents = [];
        game.Clear(game.Farm, plot, 4);
        Join();
        Pump();

        foreach (PlayerState known in game.State.Players.Values)
        {
            game.Equip(known);
        }
    }

    /// <summary>Closes both.</summary>
    [Cleanup]
    public async Task Cleanup()
    {
        await client.DisposeAsync();
        await host.DisposeAsync();
        folder.Dispose();
    }

    /// <summary>The joined player is given the whole game and a character the host sees.</summary>
    [Test]
    public void JoiningGivesTheWholeGame()
    {
        client.PlayerId.ShouldBe("bo");
        client.IsHost.ShouldBeFalse();
        client.Failure.ShouldBeNull();
        client.Status.ShouldBe("Joined a friend's game.");
        Held(client.State!).ShouldBe(new Areas().Loaded(host.State, ["settlement"]), true);
        client.MapRevision.ShouldBeGreaterThan(0);
        host.IsHost.ShouldBeTrue();
        host.Failure.ShouldBeNull();
        host.PlayerId.ShouldBe("ada");
        host.State.Players["bo"].Connected.ShouldBeTrue();
        host.Status.ShouldStartWith("Hosting, 1 joined.");
        clientEvents.ShouldContain(happened => happened.Kind == SimEventKind.Toast || happened.Kind == SimEventKind.Announce);
    }

    /// <summary>A joined player holds only the area they stand in and those it leads to, so the rest of the world costs them nothing until they come near.</summary>
    [Test]
    public void AJoinedPlayerHoldsOnlyTheAreasNearThem()
    {
        host.State.MapOf("frostpeak").ShouldNotBeNull();
        Held(client.State!).ShouldContain("settlement");
        Held(client.State!).ShouldNotContain("frostpeak");
        MapState mine = client.State!.Maps["overworld"];
        MapState theirs = host.State.Maps["overworld"];
        mine.Held.Count.ShouldBeLessThan(mine.Areas.Count);
        Cell far = theirs.PlaceOf("frostpeak", "spawn");
        mine.GroundAt(far).ShouldBe(Ground.Void);
        mine.GroundAt(plot).ShouldBe(theirs.GroundAt(plot));
        mine.Objects.Keys.ShouldAllBe(index => mine.HoldsArea(mine.AreaAt(mine.CellAt(index))));
        mine.SoilAt(plot).ShouldBe(theirs.SoilAt(plot));
        client.State.Maps.Values.All(map => map.IsWhole).ShouldBeTrue();
    }

    /// <summary>Walking to the next area finds it already held, and the areas left behind are let go, so travel needs no wait however far it goes.</summary>
    [Test]
    public void TravelFindsTheNextAreaWaiting()
    {
        string next = host.State.Maps["overworld"].BordersOf("settlement").First(area => host.State.Maps["overworld"].Places.ContainsKey($"{area}:spawn"));
        Held(client.State!).ShouldContain(next);

        Stand("bo", host.State.Maps["overworld"].PlaceOf(next, "spawn"), next);

        host.State.AreaOf(host.State.Players["bo"]).ShouldBe(next);
        Held(client.State!).ShouldBe(new Areas().Loaded(host.State, [next]), true);

        Stand("bo", host.State.MapOf("frostpeak")!.PlaceOf("frostpeak", "spawn"), "frostpeak");

        client.State!.Maps["overworld"].HoldsArea("frostpeak").ShouldBeTrue();
        Held(client.State!).ShouldNotContain("settlement");
        Held(client.State!).ShouldBe(new Areas().Loaded(host.State, ["frostpeak"]), true);
    }

    /// <summary>What changes on a map nobody near holds is not sent, and the map comes whole, up to date, when its turn comes.</summary>
    [Test]
    public void AMapComesBackAsItNowStands()
    {
        Stand("bo", host.State.MapOf("frostpeak")!.PlaceOf("frostpeak", "spawn"), "frostpeak");
        Held(client.State!).ShouldNotContain("settlement");
        host.State.MapOf("settlement")!.Tiles[host.State.MapOf("settlement")!.Index(plot)] = (byte)Ground.Water;
        game.Context.Touch(host.State.MapOf("settlement")!, plot);
        Pump();

        Held(client.State!).ShouldNotContain("settlement");
        client.State!.MapOf("settlement")!.GroundAt(plot).ShouldBe(Ground.Void);

        Stand("bo", plot, "settlement");

        client.State!.MapOf("settlement")!.Tiles[client.State!.MapOf("settlement")!.Index(plot)].ShouldBe((byte)Ground.Water);
    }

    /// <summary>A joined player sees another's statuses, charge and guard, and the boss ground that is marked on their map.</summary>
    [Test]
    public void AJoinedPlayerSeesStatusesAndBossGround()
    {
        PlayerState ada = host.State.Players["ada"];
        ada.Ailments["burn"] = new AilmentState { Seconds = 6, Power = 2 };
        game.Hold(ada, "buckler");
        ada.Guarding = true;
        ada.GuardLeft = 10;
        host.State.Zones.Add(new ZoneState { Id = 77, Map = ada.Map, X = ada.X, Y = ada.Y, Radius = 2, Delay = 5, Life = 4, Power = 5, Kind = "bog" });
        Pump();

        client.State!.Players["ada"].Ailments.ShouldContainKey("burn");
        client.State.Players["ada"].Ailments["burn"].Power.ShouldBe(2);
        client.State.Players["ada"].Guarding.ShouldBeTrue();
        client.State.Zones.ShouldContain(zone => zone.Id == 77 && zone.Kind == "bog");
    }

    /// <summary>The creatures and drops of a map a player does not hold are not sent to them either.</summary>
    [Test]
    public void ThingsOnFarMapsAreNotSent()
    {
        Cell far = game.At("frostpeak", 5, 5);
        Cell near = game.At("settlement", 5, 5);
        host.State.Drops.Add(new DropState { Map = "overworld", Item = "stone", Count = 1, X = far.X, Y = far.Y });
        host.State.Drops.Add(new DropState { Map = "overworld", Item = "stone", Count = 1, X = near.X, Y = near.Y });
        Pump();

        client.State!.Drops.ShouldAllBe(drop => game.State.AreaOf(drop) != "frostpeak");
        client.State.Drops.ShouldContain(drop => game.State.AreaOf(drop) == "settlement");
    }

    /// <summary>Farm animals and pets stay on the roster of a player who is far from them, since the menus list them all.</summary>
    [Test]
    public void TheRosterIncludesAnimalsOnFarMaps()
    {
        host.State.Animals.Add(new AnimalState { Id = 701, Kind = "chicken", Name = "Far", Map = "overworld", X = TestAt.Of("frostpeak", 5, 5).X, Y = TestAt.Of("frostpeak", 5, 5).Y });
        Pump();

        client.State!.Animals.ShouldContain(animal => animal.Name == "Far");
    }

    /// <summary>Each sees the other walk, and the walker is predicted on their own screen.</summary>
    [Test]
    public void WalkingIsSeenOnBothSides()
    {
        Stand("bo", plot);
        float start = host.State.Players["bo"].X;
        client.Send(new PlayerCommand { Kind = CommandKind.Move, X = 1 });
        client.Update(0.1f);
        client.State!.Players["bo"].X.ShouldBeGreaterThan(start, "predicted before the host answers");
        Pump(5);
        client.Send(new PlayerCommand { Kind = CommandKind.Move });
        Pump(30);

        host.State.Players["bo"].X.ShouldBeGreaterThan(start + 1);
        client.State!.Players["bo"].X.ShouldBe(host.State.Players["bo"].X, 0.1f);
        client.State.Players["bo"].Facing.ShouldBe(Direction.Right);
        client.State.Players["bo"].Moving.ShouldBeFalse();

        Cell lane = TestAt.Of("settlement", 16, 36);
        Stand("ada", lane);
        host.Send(new PlayerCommand { Kind = CommandKind.Move, X = -1 });
        Pump(5);
        client.State.Players["ada"].X.ShouldBeLessThan(lane.X + 0.4f);
        client.State.Players["ada"].Moving.ShouldBeTrue();
    }

    /// <summary>A joined player on an island, who holds no map with the town on it, can open a waystone's list, the town's included.</summary>
    [Test]
    public void AFarPlayerListsEveryWaystone()
    {
        Cell stone = TestAt.Of("settlement", 14, 33);
        MapState farm = host.State.MapOf("settlement")!;
        farm.Objects[farm.Index(stone)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };
        game.Context.Touch(farm, stone);
        string island = game.Services.Catalog.Islands[0].Id;
        MapState shore = game.Services.Actions.Map(game.Context, island);
        Stand("bo", shore.Places["spawn"], island);
        Pump(15);

        client.State!.MapOf("settlement").ShouldBeNull();
        client.State!.Waystones().ShouldContain(("overworld", stone));
        client.State!.StoneArea("overworld", stone).ShouldBe("settlement");
        Should.NotThrow(() => game.Services.Settlement.Plots(new SimContext(client.State!, game.Services.Catalog, new Random(1))));
    }

    /// <summary>A lunge or roll the host makes is taken at once on the roller's own screen, short as it may be of what walking is allowed to stray.</summary>
    [Test]
    public void ALeapIsNotSmoothedAway()
    {
        Stand("bo", plot);
        client.Send(new PlayerCommand { Kind = CommandKind.Move, X = 1 });
        Pump(3);
        host.State.Players["bo"].X += 1.5f;
        Pump(1);

        // The client has taken its next step already by the time the leap is read.
        client.State!.Players["bo"].X.ShouldBe(host.State.Players["bo"].X, 0.6f);
    }

    /// <summary>A joined player walked by a staged scene is seen walking, not sliding.</summary>
    [Test]
    public void AStagedWalkIsSeenAsWalking()
    {
        Stand("bo", plot);
        PlayerState bo = host.State.Players["bo"];
        game.Arrive("rowan");
        VillagerState rowan = host.State.Villagers["rowan"];
        (rowan.Map, rowan.X, rowan.Y) = (bo.Map, bo.X + 1, bo.Y);
        game.Services.Cinema.Begin(game.Context, bo, new SceneRun { Play = "rowan_intro", Kind = SceneKind.Lesson, Villager = "rowan", Personal = true });
        bool walked = false;

        for (int step = 0; step < 100 && !walked; step++)
        {
            Pump(1);
            walked = bo.Moving && client.State!.Players["bo"].Moving;
        }

        walked.ShouldBeTrue();
    }

    /// <summary>A sprint is predicted on the runner's own screen and seen on the other.</summary>
    [Test]
    public void SprintingIsSeenOnBothSides()
    {
        Stand("bo", plot);
        client.Send(new PlayerCommand { Kind = CommandKind.Move, X = 1, Number = 1 });
        client.Update(0.1f);
        client.State!.Players["bo"].Sprinting.ShouldBeTrue("predicted before the host answers");
        Pump(5);
        host.State.Players["bo"].Sprinting.ShouldBeTrue();
        client.Send(new PlayerCommand { Kind = CommandKind.Move });
        Pump(30);
        client.State.Players["bo"].Sprinting.ShouldBeFalse();

        Stand("ada", TestAt.Of("settlement", 16, 36));
        host.Send(new PlayerCommand { Kind = CommandKind.Move, X = -1, Number = 1 });
        Pump(5);
        client.State.Players["ada"].Sprinting.ShouldBeTrue();
    }

    /// <summary>The client's work changes the host's world, and the client sees what the host did.</summary>
    [Test]
    public void ChangesTravelBothWays()
    {
        Stand("bo", new Cell(plot.X - 1, plot.Y));
        // Everyone comes into a game with empty hands, so the hoe in the first slot is taken out first.
        client.Send(new PlayerCommand { Kind = CommandKind.Select, Number = 0 });
        client.Send(new PlayerCommand { Kind = CommandKind.Use, X = plot.X, Y = plot.Y });
        Pump(10);
        host.State.MapOf("settlement")!.SoilAt(plot).ShouldNotBeNull();
        client.State!.MapOf("settlement")!.SoilAt(plot).ShouldNotBeNull();

        Stand("ada", new Cell(plot.X - 1, plot.Y + 1));
        host.Send(new PlayerCommand { Kind = CommandKind.Select, Number = 0 });
        host.Send(new PlayerCommand { Kind = CommandKind.Use, X = plot.X, Y = plot.Y + 1 });
        int revision = client.MapRevision;
        Pump(10);
        client.State!.MapOf("settlement")!.SoilAt(new Cell(plot.X, plot.Y + 1)).ShouldNotBeNull();
        client.MapRevision.ShouldBeGreaterThan(revision);

        host.State.MapOf("settlement")!.Soil.Remove(host.State.MapOf("settlement")!.Index(plot));
        host.State.MapOf("settlement")!.Objects[host.State.MapOf("settlement")!.Index(plot)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        game.Context.Touch(game.Farm, plot);
        Pump();
        client.State!.MapOf("settlement")!.SoilAt(plot).ShouldBeNull();
        client.State!.MapOf("settlement")!.ObjectAt(plot)!.Kind.ShouldBe(ObjectKind.Rock);
    }

    /// <summary>A new part of the day is told before the maps it altered, over one channel that keeps the order.</summary>
    [Test]
    public void TheHourArrivesBeforeWhatItChanged()
    {
        network.Host.Sent.Clear();
        game.Services.Days.NextPhase(game.Context);
        game.Context.Touch(game.Farm, plot);

        host.Update(0.05f);

        List<NetMessage> sent = [.. network.Host.Sent.Select(packet => game.Services.Wire.Unpack(packet.Data, 8_000_000)!)];
        int hour = sent.FindIndex(message => message.Minutes == host.State.Minutes);
        int changed = sent.FindIndex(message => message.Cells is not null || message.Map is not null);
        hour.ShouldBeGreaterThanOrEqualTo(0);
        changed.ShouldBeGreaterThan(hour);

        Pump();
        client.State!.Phase.ShouldBe(host.State.Phase);
    }

    /// <summary>A joined player reads the same time of day as the host while the clock runs, and the part of the day changes with it.</summary>
    [Test]
    public void TheClientReadsTheHostsClock()
    {
        game.Services.Days.Pace = null;
        host.State.Tell(700);
        Pump();

        client.State!.Minutes.ShouldBe(host.State.Minutes, 0.001f);
        client.State.Phase.ShouldBe(DayPhase.Morning);

        for (int step = 0; step < 6; step++)
        {
            hostEvents.AddRange(host.Update(5));
            clientEvents.AddRange(client.Update(0.05f));
        }

        host.State.Phase.ShouldBe(DayPhase.Afternoon);
        host.State.Minutes.ShouldBeGreaterThan(720);
        client.State.Minutes.ShouldBe(host.State.Minutes, 0.001f);
        client.State.Phase.ShouldBe(DayPhase.Afternoon);
        client.State.Time.ShouldBe(host.State.Time);
        hostEvents.Count(happened => happened.Kind == SimEventKind.PhaseChanged).ShouldBe(1);
    }

    /// <summary>What a harvest golem gathers on the host is seen by the client, who can take it out.</summary>
    [Test]
    public void TheGolemsPickingTravels()
    {
        Cell post = new(plot.X + 1, plot.Y);
        MapState farm = host.State.MapOf("settlement")!;
        farm.Objects[farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Health = 1 };
        farm.Soil[farm.Index(plot)] = new SoilState { Crop = "parsnip", Days = 30 };
        game.Context.Touch(farm, post);
        game.Context.Touch(farm, plot);
        Stand("bo", new Cell(post.X + 1, post.Y));
        client.State!.MapOf("settlement")!.SoilAt(plot)!.Crop.ShouldBe("parsnip");

        game.Services.Farmhands.NewDay(game.Context);
        Pump();

        client.State!.MapOf("settlement")!.SoilAt(plot)!.Crop.ShouldBeNull();
        client.State!.MapOf("settlement")!.ObjectAt(post)!.Contents!.CountOf("parsnip").ShouldBe(1);

        client.Send(new PlayerCommand { Kind = CommandKind.ChestTake, X = post.X, Y = post.Y });
        Pump(5);

        host.State.Players["bo"].Inventory.CountOf("parsnip").ShouldBe(1);
        client.State!.MapOf("settlement")!.ObjectAt(post)!.Contents!.CountOf("parsnip").ShouldBe(0);
    }

    /// <summary>A joined player is shown a new golem's empty basket, and asking for a slot it does not have does the host no harm.</summary>
    [Test]
    public void TheClientOpensAnEmptyBasket()
    {
        Cell post = new(plot.X + 1, plot.Y);
        MapState farm = host.State.MapOf("settlement")!;
        farm.Objects[farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Health = 1 };
        game.Context.Touch(farm, post);
        Stand("bo", new Cell(post.X + 1, post.Y));
        clientEvents.Clear();

        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = post.X, Y = post.Y });
        Pump(5);

        clientEvents.ShouldContain(happened => happened.Kind == SimEventKind.OpenChest);
        client.State!.MapOf("settlement")!.ObjectAt(post)!.Contents!.Count.ShouldBe(12);

        client.Send(new PlayerCommand { Kind = CommandKind.ChestTake, X = post.X, Y = post.Y, Number = 12 });
        client.Send(new PlayerCommand { Kind = CommandKind.ChestTake, X = post.X, Y = post.Y, Number = 35 });
        Should.NotThrow(() => Pump(5));
    }

    /// <summary>A joined player buys at the caravan stall from the shared purse.</summary>
    [Test]
    public void TheClientTradesAtTheCaravan()
    {
        host.State.Villagers["samira"].Arrived = true;
        host.State.World.Money = 500;
        Pump();

        host.State.Players["bo"].Visiting = "caravan";
        client.Send(new PlayerCommand { Kind = CommandKind.Buy, Target = "caravan", Text = "sunfruit_seeds" });
        Pump(5);

        host.State.Players["bo"].Inventory.CountOf("sunfruit_seeds").ShouldBe(1);
        client.State!.Players["bo"].Inventory.CountOf("sunfruit_seeds").ShouldBe(1);
        client.State.World.Money.ShouldBe(300);
    }

    /// <summary>A joined player lets a jarred slime into the hutch, and both see it and the record.</summary>
    [Test]
    public void TheClientKeepsASlime()
    {
        host.State.World.Projects.Add("hutch");
        game.Clear(game.Farm, TestAt.Of("settlement", 36, 35), 5);
        Stand("bo", TestAt.Of("settlement", 35, 35));
        host.State.Players["bo"].Inventory[11] = new ItemStack { Item = "jar_green", Count = 1 };
        client.Send(new PlayerCommand { Kind = CommandKind.Select, Number = 11 });
        client.Send(new PlayerCommand { Kind = CommandKind.Use, X = TestAt.Of("settlement", 36, 35).X, Y = TestAt.Of("settlement", 36, 35).Y });
        Pump(10);

        host.State.Slimes.Count.ShouldBe(1);
        SlimeState seen = client.State!.Slimes.ShouldHaveSingleItem();
        seen.Colour.ShouldBe("green");
        client.State.World.SlimeColours.ShouldContain("green");
        client.State.Players["bo"].Inventory.CountOf("slime_jar").ShouldBe(1);
    }

    /// <summary>The purse is shared: what one earns or spends both see.</summary>
    [Test]
    public void MoneyIsShared()
    {
        game.Arrive("marigold");
        host.State.Players["bo"].Inventory[11] = new ItemStack { Item = "wood", Count = 10 };
        host.State.Players["bo"].Visiting = "marigold";
        client.Send(new PlayerCommand { Kind = CommandKind.Sell, Number = 11, Other = 10 });
        Pump(5);
        host.State.World.Money.ShouldBe(520);
        client.State!.World.Money.ShouldBe(520);

        game.Arrive("rowan");
        host.State.Players["ada"].Visiting = "rowan";
        host.Send(new PlayerCommand { Kind = CommandKind.Buy, Target = "rowan", Text = "wood" });
        Pump(5);
        client.State.World.Money.ShouldBe(510);
        client.State.Players["ada"].Inventory.CountOf("wood").ShouldBe(1);
        client.State.Villagers["rowan"].Arrived.ShouldBeTrue();
    }

    /// <summary>Messages for one player reach only them, and chat reaches both.</summary>
    [Test]
    public void EventsGoWhereTheyBelong()
    {
        hostEvents.Clear();
        clientEvents.Clear();
        Stand("bo", TestAt.Of("settlement", 35, 22));
        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = TestAt.Of("settlement", 35, 21).X, Y = TestAt.Of("settlement", 35, 21).Y });
        client.Send(new PlayerCommand { Kind = CommandKind.Chat, Text = "hi" });
        Pump(5);

        clientEvents.ShouldContain(happened => happened.Kind == SimEventKind.OpenBoard);
        hostEvents.ShouldNotContain(happened => happened.Kind == SimEventKind.OpenBoard);
        clientEvents.ShouldContain(happened => happened.Text == "Bo: hi");
        hostEvents.ShouldContain(happened => happened.Text == "Bo: hi");
    }

    /// <summary>A new building and the enemies and drops about reach the client.</summary>
    [Test]
    public void TheClientSeesBuildingsAndCreatures()
    {
        game.Context.Drop("wood", 1, "forest", 5, 5);
        game.State.Enemies.Add(new EnemyState { Id = 4242, Kind = "slime", Map = "overworld", X = TestAt.Of("river", 3, 3).X, Y = TestAt.Of("river", 3, 3).Y, Health = 5 });
        game.Arrive("rowan");
        host.State.Players["ada"].Inventory.Add(game.Services.Catalog.Items["stone"], 60);
        host.State.Players["ada"].Inventory.Add(game.Services.Catalog.Items["wood"], 20);
        game.World.Money = 1000;
        game.Services.Settlement.Begin(game.Context, "well");
        host.State.Players["ada"].Visiting = "site";

        foreach (string item in game.Services.Catalog.Projects.Single(project => project.Id == "well").Materials.Keys.Append("gold"))
        {
            host.Send(new PlayerCommand { Kind = CommandKind.Deposit, Text = "well", Target = item });
        }

        Pump(10);

        client.State!.MapOf("settlement")!.Buildings.ShouldContain(building => building.Id == "well");
        client.State!.World.Projects.ShouldContain("well");
        client.State.Enemies.ShouldContain(enemy => enemy.Id == 4242);
        client.State.Drops.ShouldContain(drop => drop.Item == "wood" && game.State.AreaOf(drop) == "forest");
    }

    /// <summary>Both sleeping turns the day, which is saved and seen by the client.</summary>
    [Test]
    public void BothSleepingEndsTheDayAndSaves()
    {
        saves.List().ShouldBeEmpty();
        Stand("ada", new Cell(2, 3), "home");
        Stand("bo", new Cell(2, 3), "home");
        host.Send(new PlayerCommand { Kind = CommandKind.Interact, X = 2, Y = 2 });
        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = 2, Y = 2 });
        Pump(4);
        host.Send(new PlayerCommand { Kind = CommandKind.Sleep });
        client.Send(new PlayerCommand { Kind = CommandKind.Sleep });
        Pump(10);

        host.State.World.Day.ShouldBe(2);
        client.State!.World.Day.ShouldBe(2);
        client.State.Players["bo"].Map.ShouldBe("home");
        clientEvents.ShouldContain(happened => happened.Kind == SimEventKind.DayStarted);
        saves.Load("coop")!.World.Day.ShouldBe(2);
    }

    /// <summary>A rider's prediction is allowed to run further ahead of the host than a walker's.</summary>
    [Test]
    public void ARiderMayRunFurtherAheadOfTheHost()
    {
        Stand("bo", plot);
        PlayerState seen = client.State!.Players["bo"];
        float truth = host.State.Players["bo"].X;

        seen.X = truth + 2;
        Pump(1);
        seen = client.State.Players["bo"];
        seen.X.ShouldBe(truth, 0.1f, "too far for someone on foot");

        host.State.Players["bo"].Mounted = true;
        Pump(4);
        client.State.Players["bo"].X = truth + 2;
        Pump(1);

        client.State.Players["bo"].X.ShouldBeGreaterThan(truth + 1);
    }

    /// <summary>Leaving keeps the character, and coming back with the name returns it.</summary>
    [Test]
    public async Task RejoiningKeepsTheCharacter()
    {
        host.State.Players["bo"].Inventory.Add(game.Services.Catalog.Items["crystal"], 3);
        await client.DisposeAsync();
        Pump();
        host.State.Players["bo"].Connected.ShouldBeFalse();
        host.Status.ShouldStartWith("Hosting, 0 joined.");

        Join();
        Pump();

        client.PlayerId.ShouldBe("bo");
        client.State!.Players["bo"].Inventory.CountOf("crystal").ShouldBe(3);
        client.State.Players["bo"].Connected.ShouldBeTrue();
        host.State.Players.Count.ShouldBe(2);
    }

    /// <summary>A second machine with a taken name gets a character of its own and sees the first.</summary>
    [Test]
    public async Task TwoOfTheSameNameAreToldApart()
    {
        ClientSession other = new(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "other-key");

        for (int step = 0; step < 5; step++)
        {
            host.Update(0.1f);
            client.Update(0.1f);
            other.Update(0.1f);
        }

        other.PlayerId.ShouldBe("bo 2");
        client.State!.Players.ShouldContainKey("bo 2");
        await other.DisposeAsync();
        Pump();
        client.State.Players["bo 2"].Connected.ShouldBeFalse();
    }

    /// <summary>A machine that comes back before it was missed takes its character up again.</summary>
    [Test]
    public async Task ComingBackBeforeBeingMissedKeepsTheCharacter()
    {
        ClientSession again = new(network.Connect(), game.Services.Wire, game.Services.Movement, "Bo", "bo-key");

        for (int step = 0; step < 5; step++)
        {
            host.Update(0.1f);
            client.Update(0.1f);
            again.Update(0.1f);
        }

        again.PlayerId.ShouldBe("bo");
        host.State.Players.Count.ShouldBe(2);
        host.State.Players["bo"].Connected.ShouldBeTrue();
        client.Failure.ShouldBe("You joined again from this computer.");
        host.Status.ShouldStartWith("Hosting, 1 joined.");
        await again.DisposeAsync();
    }

    /// <summary>Hostile requests neither stop the host nor change what they should not.</summary>
    [Test]
    public void HostileRequestsDoNotBreakTheHost()
    {
        byte[] Raw(string text) => [0, .. Encoding.UTF8.GetBytes(text)];

        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Chat\",\"Text\":null}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Reply\",\"Text\":null}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Craft\",\"Text\":null}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Buy\",\"Target\":null,\"Text\":null}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Build\",\"Text\":null}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Use\",\"X\":1e38,\"Y\":-1e38}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Interact\",\"X\":1e38,\"Y\":1e38}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"ChestTake\",\"X\":1e38,\"Number\":-5}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":999}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Swap\",\"Number\":-1,\"Other\":999}}"));
        clientEnd.Send(1, Raw("{\"Command\":{\"Kind\":\"Move\",\"X\":1e39,\"Y\":-1e39}}"));
        clientEnd.Send(1, Raw("garbage"));
        clientEnd.Send(1, new byte[100_000]);

        Should.NotThrow(() => Pump());

        host.State.World.Money.ShouldBe(500);
        host.State.Players["bo"].Connected.ShouldBeTrue();
        float.IsFinite(host.State.Players["bo"].X).ShouldBeTrue();
    }

    /// <summary>A different version is turned away with the reason.</summary>
    [Test]
    public void OtherVersionsAreRejected()
    {
        FakeTransport stranger = network.Connect();
        stranger.Send(1, game.Services.Wire.Pack(new NetMessage { Version = "TownSim/0", Name = "Old" }));
        stranger.Send(1, game.Services.Wire.Pack(new NetMessage { Command = new PlayerCommand { Kind = CommandKind.Chat, Text = "hi" } }));
        Pump();

        host.State.Players.ShouldNotContainKey("old");
        IReadOnlyList<TransportEvent> heard = stranger.Poll();
        NetMessage answer = game.Services.Wire.Unpack(heard.First(happened => happened.Kind == TransportEventKind.Data).Data, 1000)!;
        answer.Rejected.ShouldNotBeNull().ShouldContain("different version");
        heard.ShouldContain(happened => happened.Kind == TransportEventKind.Disconnected);
        network.Host.Links.Count.ShouldBe(1);
    }

    /// <summary>A game with a password turns away whoever does not give it, and takes in whoever does.</summary>
    [Test]
    public void APasswordKeepsOutThoseWhoLackIt()
    {
        host.Share(24680, "kettle").ShouldBeNull();

        FakeTransport wrong = network.Connect();
        ClientSession lost = new(wrong, game.Services.Wire, game.Services.Movement, "Cy", "cy-key", null, "pot");
        FakeTransport right = network.Connect();
        ClientSession found = new(right, game.Services.Wire, game.Services.Movement, "Di", "di-key", null, "kettle");

        for (int step = 0; step < 4; step++)
        {
            host.Update(0.1f);
            lost.Update(0.1f);
            found.Update(0.1f);
        }

        lost.Failure.ShouldBe("That password is not right.");
        found.Failure.ShouldBeNull();
        host.State.Players.ShouldContainKey("di");
        host.State.Players.ShouldNotContainKey("cy");
    }

    /// <summary>Whoever comes when every place is taken is told that the town is full.</summary>
    [Test]
    public void AFullTownSaysSo()
    {
        List<ClientSession> more = [];

        for (int number = 1; number <= HostSession.Places; number++)
        {
            more.Add(new ClientSession(network.Connect(), game.Services.Wire, game.Services.Movement, $"Cy{number}", $"cy-key{number}"));

            for (int step = 0; step < 4; step++)
            {
                host.Update(0.1f);
                more[^1].Update(0.1f);
            }
        }

        more.Take(HostSession.Places - 1).ShouldAllBe(joined => joined.Failure == null);
        more[^1].Failure.ShouldBe("The town is full.");
    }

    /// <summary>The host can send a joined player away, and stop letting players join, which sends the rest away.</summary>
    [Test]
    public void TheHostSendsPlayersAway()
    {
        host.Kick("nobody");
        Pump();
        client.Failure.ShouldBeNull();

        host.Kick("bo");
        Pump();
        client.Failure.ShouldBe("The host sent you away.");
        host.State.Players["bo"].Connected.ShouldBeFalse();

        host.IsShared.ShouldBeTrue();
        host.Unshare();
        host.IsShared.ShouldBeFalse();
        host.Status.ShouldStartWith("Playing alone");
        host.Share(24680, "").ShouldBe("This game cannot be shared.");
    }

    /// <summary>Closing the host saves the game and tells the joined player.</summary>
    [Test]
    public async Task ClosingTheHostSavesAndDisconnects()
    {
        await host.DisposeAsync();
        client.Update(0.1f);

        client.Failure.ShouldBe("The connection to the host was lost.");
        network.Host.Closed.ShouldBeTrue();
        saves.Load("coop")!.Players["bo"].Connected.ShouldBeFalse();
    }

    /// <summary>A joined player sees how long someone cannot be hurt, and the farm's animals.</summary>
    [Test]
    public void TheClientSeesInvulnerabilityAndAnimals()
    {
        host.State.Players["bo"].Invulnerable = 30;
        game.State.Animals.Add(new AnimalState { Id = 700, Kind = "chicken", Name = "Clover", X = TestAt.Of("settlement", 55, 43).X + 0.5f, Y = TestAt.Of("settlement", 55, 43).Y + 0.6f });

        Pump();

        client.State!.Players["bo"].Invulnerable.ShouldBeInRange(29, 30);
        client.State.Animals.ShouldHaveSingleItem().Name.ShouldBe("Clover");

        host.State.Players["bo"].Invulnerable = 0;
        Pump();
        client.State.Players["bo"].Invulnerable.ShouldBe(0);
    }

    /// <summary>The farm's commands travel from a joined player.</summary>
    [Test]
    public void TheClientCanBuyAndDonate()
    {
        game.Arrive("hazel", "cassius");
        game.World.Projects.Add("coop");
        game.World.Money = 1000;
        host.State.Players["bo"].Inventory[20] = new ItemStack { Item = "ruby", Count = 1 };

        host.State.Players["bo"].Visiting = "hazel";
        client.Send(new PlayerCommand { Kind = CommandKind.BuyAnimal, Text = "chicken" });
        Pump(5);
        host.State.Players["bo"].Visiting = "cassius";
        client.Send(new PlayerCommand { Kind = CommandKind.Donate, Number = 20 });
        Pump(5);

        client.State!.Animals.ShouldHaveSingleItem().Kind.ShouldBe("chicken");
        client.State.World.Collection.ShouldBe(["ruby"]);
        client.State.World.Money.ShouldBe(600);
    }

    /// <summary>The joined player sees the insects about and the arrows in flight, and may give to the shrine.</summary>
    [Test]
    public void InsectsArrowsAndOfferingsTravel()
    {
        host.State.Critters.Add(new CritterState { Id = 700, Kind = "ladybug", Map = "overworld", X = TestAt.Of("settlement", 20, 34).X, Y = TestAt.Of("settlement", 20, 34).Y });
        host.State.Arrows.Add(new ArrowState { Id = 701, Map = "overworld", X = TestAt.Of("settlement", 20, 34).X, Y = TestAt.Of("settlement", 20, 34).Y, Life = 100, Owner = "bo" });
        Pump(4);

        client.State!.Critters.ShouldContain(critter => critter.Id == 700 && critter.Kind == "ladybug");
        client.State.Arrows.ShouldContain(arrow => arrow.Id == 701);

        Stand("bo", TestAt.Of("forest", 11, 10), "forest");
        host.State.Players["bo"].Inventory[20] = new ItemStack { Item = "parsnip", Count = 5 };
        client.Send(new PlayerCommand { Kind = CommandKind.Offer, Text = "verdant" });
        Pump(10);

        game.Services.Shrine.Given(client.State.World, "verdant", "parsnip").ShouldBe(5);
    }

    /// <summary>What turns back to how it was last sent still reaches one who joined while it was otherwise.</summary>
    [Test]
    public async Task ARejoinedPlayerHearsOfAChangeBack()
    {
        VillagerState villager = host.State.Villagers["rowan"];
        game.Arrive("rowan");
        villager.Schedule = [new ScheduleEntry { Phase = DayPhase.Morning, Place = "plaza", Activity = "waiting" }];
        Pump();
        await client.DisposeAsync();
        Pump();
        villager.Bubble = "Back soon.";
        // Runs out in the very update that hands the newcomer the game.
        villager.BubbleSeconds = 0.15f;
        Join();
        Pump();

        villager.Bubble.ShouldBe("");
        client.State!.Villagers["rowan"].Bubble.ShouldBe("");
    }

    /// <summary>A joined runner sees their course and clock, which does not have the whole character sent again.</summary>
    [Test]
    public void ARunnersClockTravelsWithTheirPosition()
    {
        Cell post = TestAt.Of("settlement", 32, 24);
        game.Clear(host.State.MapOf("settlement")!, post);
        host.State.MapOf("settlement")!.Objects[host.State.MapOf("settlement")!.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "race_post" };
        Stand("bo", new Cell(post.X - 1, post.Y));
        Pump();
        client.Send(new PlayerCommand { Kind = CommandKind.Interact, X = post.X, Y = post.Y });
        Pump();
        PlayerState bo = host.State.Players["bo"];
        client.State!.Players["bo"].Dash!.Flags.ShouldBe(bo.Dash!.Flags);

        bo.Dash.Running = true;
        Pump();
        string before = game.Services.Json.Fingerprint(bo);
        Pump(10);

        client.State.Players["bo"].DashSeconds.ShouldBe(bo.DashSeconds, 0.2f);
        bo.DashSeconds.ShouldBeGreaterThan(1);
        game.Services.Json.Fingerprint(bo).ShouldBe(before);
    }

    /// <summary>What a joined player writes on a signpost is read by both sides.</summary>
    [Test]
    public void AJoinedPlayerWritesOnASignpost()
    {
        Cell post = TestAt.Of("settlement", 32, 24);
        MapState farm = host.State.MapOf("settlement")!;
        game.Clear(farm, post);
        farm.Objects[farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "signpost" };
        Stand("bo", new Cell(post.X - 1, post.Y));
        Pump();

        client.Send(new PlayerCommand { Kind = CommandKind.Write, X = post.X, Y = post.Y, Text = "Back at noon" });
        Pump();

        farm.ObjectAt(post)!.Text.ShouldBe("Back at noon");
        client.State!.MapOf("settlement")!.ObjectAt(post)!.Text.ShouldBe("Back at noon");
    }

    /// <summary>A joined player eats and keeps a better meal through commands, and sees the day's meal on both sides.</summary>
    [Test]
    public void AJoinedPlayerSeesTheDaysMeal()
    {
        PlayerState bo = host.State.Players["bo"];
        ItemInfo food = game.Services.Catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Tier == 2);
        bo.Fullness = 100;
        bo.Inventory[20] = new ItemStack { Item = food.Id, Count = 1 };
        client.Send(new PlayerCommand { Kind = CommandKind.KeepMeal, Number = 1 });
        client.Send(new PlayerCommand { Kind = CommandKind.Eat, Number = 20 });
        Pump(8);

        host.State.Players["bo"].Meal.ShouldBe(food.Id);
        client.State!.Players["bo"].Meal.ShouldBe(food.Id);
        client.State.Players["bo"].KeepMeal.ShouldBeTrue();
        client.State.Players["bo"].Buffs.Keys.ShouldBe(food.Buffs.Select(buff => buff.Kind), ignoreOrder: true);
        client.State.Players["bo"].MealTier.ShouldBe(2);

        game.Sleep();
        Pump(8);
        client.State.Players["bo"].Buffs.ShouldBeEmpty();
    }

    /// <summary>A talk the old storyteller never answered is answered by the one the host changes to.</summary>
    [Test]
    public void ATalkOutlivesAChangeOfStoryteller()
    {
        game.Arrive("rowan");
        host.Retell(new AiSettings { Provider = AiProvider.Claude });
        game.Services.Social.Talk(game.Context, host.State.Players["bo"], "rowan");
        Pump();
        client.State!.Players["bo"].Conversation!.Thinking.ShouldBeTrue();

        host.Retell(new AiSettings { Provider = AiProvider.Off });
        Pump();

        client.State!.Players["bo"].Conversation!.Thinking.ShouldBeFalse();
        client.State.Players["bo"].Conversation!.Line.ShouldNotBeEmpty();
    }

    /// <summary>A player who joins while the day is waiting to be moved on is asked too.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task AJoinerIsAskedToMoveTheDayOn()
    {
        host.Kick("bo");
        Pump();
        await client.DisposeAsync();
        game.Simulation.Join("Cy");
        host.Send(new PlayerCommand { Kind = CommandKind.MoveOn, Number = 1 });
        Pump();
        clientEvents.Clear();
        Join();
        Pump();

        clientEvents.ShouldContain(happened => happened.Kind == SimEventKind.AskMoveOn && happened.Player == "bo");
    }

    // Off is the authored storyteller; anything else is an AI that is asked and never answers.
    private IStoryDirector Storyteller(AiSettings choice)
        => new StoryDirector(game.Services.Scripted, game.Services.Social, new StoryWorld(), choice.Provider == AiProvider.Off ? null : new SilentStoryteller());

    private void Join()
    {
        clientEnd = network.Connect();
        client = new ClientSession(clientEnd, game.Services.Wire, game.Services.Movement, "Bo", "bo-key");
    }

    /// <summary>A joined player is sent each villager's plan and where they are in it, and sees them walk on when the day moves to its next part.</summary>
    [Test]
    public void AJoinedPlayerSeesTheVillagersDay()
    {
        game.Arrive("rowan");
        VillagerState rowan = host.State.Villagers["rowan"];
        rowan.Schedule =
        [
            new() { Start = 360, End = 600, Place = "plaza", Activity = "a", Companions = ["finn"] },
            new() { Start = 600, End = 720, Place = "pond", Activity = "b" },
            new() { Start = 720, End = 1440, Place = "well", Activity = "c" },
        ];
        host.State.Tell(400);
        Pump(5);

        client.State!.Villagers["rowan"].Schedule.Select(entry => (entry.Start, entry.Place, string.Join(',', entry.Companions))).ShouldBe([(360, "plaza", "finn"), (600, "pond", ""), (720, "well", "")]);

        Pump(1500);

        client.State.Villagers["rowan"].Doing(client.State.Minutes)!.Place.ShouldBe(rowan.Doing(host.State.Minutes)!.Place);

        host.State.Tell(800);
        Pump(800);

        client.State.Phase.ShouldBe(DayPhase.Afternoon);
        client.State.Villagers["rowan"].Doing(client.State.Minutes)!.Place.ShouldBe("well");
        Cell well = host.State.MapOf("settlement")!.PlaceOf("settlement", "well");
        MathF.Abs(rowan.X - well.X).ShouldBeLessThan(5);
        MathF.Abs(client.State.Villagers["rowan"].X - rowan.X).ShouldBeLessThan(0.5f);
        MathF.Abs(client.State.Villagers["rowan"].Y - rowan.Y).ShouldBeLessThan(0.5f);
    }

    private void Pump(int steps = 3)
    {
        for (int step = 0; step < steps; step++)
        {
            hostEvents.AddRange(host.Update(0.1f));
            clientEvents.AddRange(client.Update(0.1f));
        }
    }

    private HashSet<string> Held(GameState state)
        => [.. state.Maps.Values.SelectMany(map => map.Areas.Count == 0 ? [map.Id] : map.Held)];

    private void Stand(string player, Cell cell, string map = "settlement")
    {
        game.Stand(host.State.Players[player], cell, map);
        Pump(4);
    }

    /// <summary>A joined player is told which shops are shut, what the neighbors are to one another, the rumors that go round and the occasions of the day, and is told again as they change.</summary>
    [Test]
    public void AJoinedPlayerSeesTheNeighborsLives()
    {
        game.Arrive("rowan", "marigold");
        game.Services.Bonds.Seed(game.Context);
        host.State.Villagers["marigold"].Closed = true;
        host.State.Folk.Tie("bram", "sable")!.Strength = -44;
        host.State.Folk.Occasions.Add(new OccasionState { Id = "birthday", Day = host.State.World.Day, Host = "rowan", Guests = ["marigold"] });
        host.State.Folk.Rumors.Add(new RumorState { Id = "news_star", Born = 1, Knowers = new() { ["rowan"] = 1 } });
        host.State.Tell(400);
        Pump(5);

        client.State!.Villagers["marigold"].Closed.ShouldBeTrue();
        client.State.Folk.Tie("bram", "sable")!.Strength.ShouldBe(-44);
        client.State.Folk.Occasions.ShouldHaveSingleItem().Guests.ShouldBe(["marigold"]);
        client.State.Folk.Rumor("news_star")!.Knowers["rowan"].ShouldBe(1);

        host.State.Folk.Tie("bram", "sable")!.Strength = 12;
        host.State.Villagers["marigold"].Closed = false;
        Pump(5);

        client.State.Folk.Tie("bram", "sable")!.Strength.ShouldBe(12);
        client.State.Villagers["marigold"].Closed.ShouldBeFalse();
    }
}
