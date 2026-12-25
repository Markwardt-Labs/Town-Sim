namespace Markwardt.TownSim;

/// <summary>Tests of arrivals, obstacles, projects, tiers and home growth.</summary>
internal sealed class SettlementTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    private IEnumerable<BuildingState> Village
        => game.Farm.Buildings.Where(building => game.Farm.AreaAt(new Cell(building.X, building.Y)) == "settlement");

    private IEnumerable<KeyValuePair<int, MapObject>> Standing
        => game.Farm.Objects.Where(pair => game.Farm.AreaAt(game.Farm.CellAt(pair.Key)) == "settlement");

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Nobody is there to start with: the carpenter and the seed merchant can be recruited at once, and everyone else waits for the neighbors who come before them.</summary>
    [Test]
    public void TheCarpenterAndTheSeedMerchantAreListedFromTheStart()
    {
        game.State.Villagers.Values.ShouldAllBe(villager => !villager.Arrived);
        Eligible("rowan", true);
        Eligible("marigold", true);
        Eligible("pell", false);
        Eligible("bram", false);
        Eligible("hazel", false);
        game.Services.Catalog.Recruits.Where(recruit => recruit.After.Count == 0 && game.Services.Catalog.Villager(recruit.Villager)!.Island is null).Select(recruit => recruit.Villager).ShouldBe(["rowan", "marigold"]);
    }

    /// <summary>Everyone but the first two is listed once the neighbors who come before them live here, and each of those is a real, earlier villager.</summary>
    [Test]
    public void AVillagerIsListedWhenThoseBeforeThemLiveHere()
    {
        ISettlement settlement = game.Services.Settlement;
        HashSet<string> reached = [];

        while (game.Services.Catalog.Recruits.Where(recruit => !reached.Contains(recruit.Villager) && recruit.After.All(reached.Contains)).Select(recruit => recruit.Villager).ToList() is { Count: > 0 } next)
        {
            reached.UnionWith(next);
        }

        reached.Count.ShouldBe(game.Services.Catalog.Recruits.Count, "everyone can be reached from the first two");

        settlement.IsListed(game.Context, "bram").ShouldBeFalse();
        game.Arrive("rowan");
        settlement.IsListed(game.Context, "bram").ShouldBeTrue();
        settlement.IsListed(game.Context, "sable").ShouldBeFalse();
        game.Arrive("bram");
        settlement.IsListed(game.Context, "sable").ShouldBeTrue();
        settlement.IsListed(game.Context, "nobody-id-that-is-not-listed").ShouldBeFalse();
    }

    /// <summary>A listed villager can have a tent put up at once, but is not asked to move in until what they ask for has happened, which is on the sign.</summary>
    [Test]
    public void AListedVillagerMayWaitToMoveIn()
    {
        ISettlement settlement = game.Services.Settlement;
        game.Arrive("rowan", "bram");
        settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "tent_sable");
        settlement.CanMoveIn(game.Context, "sable").ShouldBeFalse();
        settlement.Plots(game.Context).Single(plot => plot.Id == "tent_sable").Requirements.ShouldContain(requirement => !requirement.Met && game.Services.Catalog.Villager("sable")!.ArrivalCondition!.StartsWith(requirement.Text, StringComparison.Ordinal));

        game.Farm.Buildings.Add(new BuildingState { Id = "house_sable", Sprite = "house_sable", X = 1, Y = 1, Width = 2, Height = 2 });
        settlement.CheckArrivals(game.Context);
        game.World.Recruits.ShouldBeEmpty();

        game.World.Cleared.Add("log");
        settlement.CanMoveIn(game.Context, "sable").ShouldBeTrue();
        settlement.CheckArrivals(game.Context);
        game.World.Recruits.ShouldContain("sable");
    }

    /// <summary>A tent filled before the last condition is met has its villager asked the day it is, so that they arrive the next morning.</summary>
    [Test]
    public void AWaitingTentIsFilledTheNightAfterTheLastCondition()
    {
        TestGame game = new();
        ISettlement settlement = game.Services.Settlement;
        game.Arrive("rowan", "bram");
        game.Farm.Buildings.Add(new BuildingState { Id = "house_sable", Sprite = "house_sable", X = 1, Y = 1, Width = 2, Height = 2 });
        settlement.Advance(game.Context);
        game.World.Recruits.ShouldNotContain("sable");

        game.World.Cleared.Add("log");
        settlement.Advance(game.Context);
        game.World.Recruits.ShouldContain("sable");
        settlement.CheckArrivals(game.Context);

        game.State.Villagers["sable"].Arrived.ShouldBeTrue();
    }

    /// <summary>A villager is listed as soon as the one before them lives here, with their task on the sign as something still to do, and they do not move in until it is.</summary>
    [Test]
    public void AListedVillagerWaitsForTheirTask()
    {
        ISettlement settlement = game.Services.Settlement;
        game.Arrive("rowan");
        game.World.Tasks.Remove("rowan_forge");
        settlement.IsListed(game.Context, "bram").ShouldBeTrue();
        settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "tent_bram");
        settlement.Requirements(game.Context, "bram").ShouldContain(requirement => !requirement.Met && requirement.Text.Contains("Rowan", StringComparison.Ordinal));
        settlement.CanMoveIn(game.Context, "bram").ShouldBeFalse();
        settlement.Asked(game.Context, "rowan").ShouldContain(task => task.Id == "rowan_forge");

        game.World.Tasks.Add("rowan_forge");
        settlement.Requirements(game.Context, "bram").ShouldAllBe(requirement => requirement.Met);
        settlement.CanMoveIn(game.Context, "bram").ShouldBeTrue();
    }

    /// <summary>A task is not asked while what it opens cannot be used yet, such as a building that needs another first.</summary>
    [Test]
    public void ATaskIsNotAskedBeforeWhatItOpensCanBeUsed()
    {
        ISettlement settlement = game.Services.Settlement;
        game.Arrive("rowan");
        game.World.Tasks.Remove("rowan_tavern");
        settlement.Asked(game.Context, "rowan").ShouldNotContain(task => task.Id == "rowan_tavern");

        game.World.Projects.Add("well");
        settlement.Asked(game.Context, "rowan").ShouldContain(task => task.Id == "rowan_tavern");
    }

    /// <summary>Whoever is not listed is not offered a tent and cannot be recruited, and the listing is announced once.</summary>
    [Test]
    public void SomeoneWhoIsNotListedCannotBeRecruited()
    {
        game.Services.Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "tent_bram");

        game.Arrive("rowan");
        game.Context.Events.Clear();
        game.Services.Settlement.Advance(game.Context);
        game.Services.Settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "tent_bram");
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Announce && happened.Text.Contains("Bram")).ShouldBe(1);
        game.Services.Settlement.Advance(game.Context);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Announce && happened.Text.Contains("Bram")).ShouldBe(1);
    }

    /// <summary>The smith needs the carpenter.</summary>
    [Test]
    public void TheSmithFollowsTheCarpenter()
    {
        Eligible("bram", false);
        game.Arrive("rowan");
        Eligible("bram", true);
    }

    /// <summary>The warden, fisher and herbalist wait for ways to be opened.</summary>
    [Test]
    public void SomeWaitForOpenedAreas()
    {
        game.Arrive("rowan", "marigold", "bram", "pell");
        Eligible("sable", false);
        Eligible("finn", false);
        Eligible("elowen", false);
        game.World.Cleared.Add("log");
        game.World.Cleared.Add("bridge");

        Eligible("sable", true);
        Eligible("finn", true);
        Eligible("elowen", true);
    }

    /// <summary>The innkeeper wants a village and the scholar a deep mine.</summary>
    [Test]
    public void TheLastNeighborsWantMore()
    {
        Eligible("juniper", false);
        game.Arrive("rowan", "marigold", "hazel");
        Eligible("juniper", false);
        game.Arrive("bram");
        Eligible("juniper", false);
        game.World.Projects.Add("well");
        Eligible("juniper", true);

        game.Arrive("elowen");
        game.World.Count("depth", 4);
        Eligible("cassius", false);
        game.World.Count("depth");
        Eligible("cassius", true);
        Eligible("nobody-id-that-is-not-listed", false);
    }

    /// <summary>A sign goes up only when construction is started, by the carpenter for a building and at the board for a villager's home, and its screen opens when it is looked at.</summary>
    [Test]
    public void SignsGoUpWhenConstructionStarts()
    {
        ISettlement settlement = game.Services.Settlement;
        game.World.Projects.Remove("well");
        game.Arrive("rowan");
        List<PlotInfo> before = [.. settlement.Plots(game.Context)];
        before.ShouldNotContain(plot => plot.Started && plot.Id != "board" && plot.Id != "tent_pell", "no sign stands before it is asked for");
        PlotInfo well = before.Single(plot => plot.Id == "well");
        well.Started.ShouldBeFalse();

        game.Send(player, CommandKind.Begin, text: "well");

        game.World.Sites.ShouldContainKey("well");
        game.World.Sites["well"].Delivered.ShouldBeEmpty("starting costs nothing");
        PlotInfo started = settlement.Plots(game.Context).Single(plot => plot.Id == "well");
        started.Started.ShouldBeTrue();
        started.Stocked.ShouldBeFalse();

        game.Stand(player, new Cell(started.Site.X, started.Site.Y + 1));
        game.Context.Events.Clear();
        game.Send(player, CommandKind.Interact, started.Site);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenSite && happened.Text == "well");
        player.Visiting.ShouldBe("site");
    }

    /// <summary>A tent is put up plot by plot with the supplies, which recruit its villager, who moves in the next day.</summary>
    [Test]
    public void AVillagerIsRecruitedIntoTheirTent()
    {
        ISettlement settlement = game.Services.Settlement;
        game.Arrive("rowan");
        RecruitInfo pell = game.Services.Catalog.Recruits.Single(recruit => recruit.Villager == "pell");

        player.Inventory.Add(game.Services.Catalog.Items["wood"], 4);
        player.Visiting = "rowan";
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Begin, Text = "tent_pell" });
        settlement.Plots(game.Context).Single(plot => plot.Id == "tent_pell").Started.ShouldBeFalse("a tent is only started from the message board");
        player.Visiting = "site";
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Deposit, Text = "tent_pell", Target = "wood" });
        player.Inventory.CountOf("wood").ShouldBe(4, "nothing is brought to a sign that is not up");

        game.Send(player, CommandKind.Begin, text: "tent_pell");
        settlement.Plots(game.Context).Single(plot => plot.Id == "tent_pell").Started.ShouldBeTrue();
        game.Build(player, "tent_pell");
        game.Messages.ShouldContain("Tent for Pell still needs wood x6, fiber x5, blackberry x4.");
        game.Farm.Buildings.ShouldNotContain(building => building.Id == "house_pell");

        player.Inventory.Add(game.Services.Catalog.Items["wood"], 6);
        player.Inventory.Add(game.Services.Catalog.Items["fiber"], 5);
        player.Inventory.Remove("blackberry", player.Inventory.CountOf("blackberry"));
        game.Build(player, "tent_pell");
        game.Messages.ShouldContain("Tent for Pell still needs blackberry x4.");
        game.Farm.Buildings.ShouldNotContain(building => building.Id == "house_pell");

        player.Inventory.Add(game.Services.Catalog.Items["blackberry"], 4);
        game.Build(player, "tent_pell");
        game.Farm.Buildings.ShouldContain(building => building.Id == "house_pell");
        player.Visiting = null;
        game.World.Total("tents").ShouldBe(1);
        settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "tent_pell");
        game.World.Recruits.ShouldBe(["pell"]);
        player.Inventory.CountOf("blackberry").ShouldBe(0, "the supplies are put into the site");
        pell.Supplies.ShouldContainKey("blackberry");

        game.State.Villagers["pell"].Arrived.ShouldBeFalse();
        game.Sleep();
        game.State.Villagers["pell"].Arrived.ShouldBeTrue();
        game.World.Recruits.ShouldBeEmpty();
        game.Farm.Buildings.Count(building => building.Id == "house_pell").ShouldBe(1);
        game.World.Letters.ShouldContain(letter => letter.From == "Pell");
        game.Messages.ShouldContain(message => message.Contains("has moved to"));
        game.Services.Settlement.Welcome(game.Context, "pell").ShouldBeFalse();
    }

    /// <summary>The message board stands in the square from the first day, so what it opens up is offered at once and it is never a plot.</summary>
    [Test]
    public void TheBoardStandsFromTheStart()
    {
        GameState fresh = new TestServices().Simulations.NewWorld(5);
        MapState farm = fresh.MapOf("settlement")!;
        farm.Objects[farm.Index(farm.At("settlement", 35, 21))].Kind.ShouldBe(ObjectKind.Board);
        fresh.World.Projects.ShouldNotContain("board");

        game.World.Mission = 0;
        ISettlement settlement = game.Services.Settlement;
        List<string> offered = [.. settlement.Plots(game.Context).Select(plot => plot.Id)];
        offered.ShouldNotContain("board");
        offered.ShouldContain("tent_rowan");
        offered.ShouldContain("tent_marigold");
        offered.ShouldNotContain("well", "the well waits for a favor");
        offered.ShouldNotContain("tent_pell");
        offered.ShouldNotContain("tent_bram");
        offered.ShouldNotContain("tavern");

        game.Arrive("rowan");
        offered = [.. settlement.Plots(game.Context).Select(plot => plot.Id)];
        offered.ShouldContain("tent_pell");
        offered.ShouldContain("tent_bram");
        offered.ShouldContain("well");
    }

    /// <summary>The first neighbors ask only for what can be gathered at the start: wood, stone, fiber and blackberries, with no crop at all.</summary>
    [Test]
    public void TheFirstNeighborsAskForWhatTheStartSupplies()
    {
        IEnumerable<RecruitInfo> first = game.Services.Catalog.Recruits.Where(recruit => recruit.Villager is "rowan" or "marigold" or "pell");

        first.SelectMany(recruit => recruit.Supplies.Keys.Concat(recruit.Tent.Keys)).Distinct().ShouldBeSubsetOf(["wood", "stone", "fiber", "blackberry"]);
        first.ShouldAllBe(recruit => recruit.Supplies.ContainsKey("blackberry"));

        IEnumerable<string> lineage = ["rowan", "pell", "marigold", "bram", "sable", "finn", "tamsin", "orrin", "samira", "halvard", "yarrow", "teasel"];
        game.Services.Catalog.Recruits.Where(recruit => lineage.Contains(recruit.Villager)).ShouldAllBe(recruit => !recruit.Supplies.ContainsKey("bread") && !recruit.Supplies.ContainsKey("parsnip"), "nothing before Marigold needs a farmed food");
    }

    /// <summary>Using the message board counts as reading it, which is the first mission.</summary>
    [Test]
    public void ReadingTheBoardIsCounted()
    {
        Cell board = game.Farm.At("settlement", 35, 21);
        game.Stand(player, new Cell(board.X, board.Y + 1));
        game.World.Total("board_read").ShouldBe(0);

        game.Send(player, CommandKind.Interact, board);

        game.World.Total("board_read").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenBoard);
    }

    /// <summary>The board lists later villagers only as the neighbors who come before them move in.</summary>
    [Test]
    public void TheBoardListsVillagersAsTheirPredecessorsMoveIn()
    {
        ISettlement settlement = game.Services.Settlement;
        game.Services.Catalog.Recruits.Where(recruit => settlement.IsListed(game.Context, recruit.Villager)).Select(recruit => recruit.Villager).ShouldBe(["rowan", "marigold"]);

        game.Arrive("rowan");
        game.Services.Catalog.Recruits.Where(recruit => settlement.IsListed(game.Context, recruit.Villager)).Select(recruit => recruit.Villager).ShouldBe(["pell", "rowan", "marigold", "bram"]);
        game.Arrive("marigold");
        settlement.IsListed(game.Context, "hazel").ShouldBeTrue();
        settlement.IsListed(game.Context, "elowen").ShouldBeTrue();
    }

    /// <summary>Someone who has not eaten is hungry, then unhappy and not helping out, and a meal sets it right.</summary>
    [Test]
    public void NeighborsNeedAMealADay()
    {
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.FedDay = 0;

        game.Sleep();
        rowan.Neglect.ShouldBe(1);
        rowan.Mood.ShouldBe("hungry");
        game.Sleep();
        game.Sleep();
        rowan.Unhappy.ShouldBeTrue();
        rowan.Mood.ShouldBe("unhappy");
        game.Messages.ShouldContain(message => message.Contains("not helping out"));

        player.Visiting = "rowan";
        string ware = game.Services.Catalog.Villager("rowan")!.Stock[0].Item;
        int money = game.World.Money;
        game.Send(player, CommandKind.Buy, text: ware, target: "rowan");
        game.World.Money.ShouldBe(money, "an unhappy shopkeeper sells nothing");

        player.Visiting = "board";
        player.Inventory.Remove("bread", player.Inventory.CountOf("bread"));
        game.Send(player, CommandKind.Feed, text: "rowan");
        rowan.Unhappy.ShouldBeTrue("there is nothing to feed them");

        player.Inventory.Add(game.Services.Catalog.Items["bread"], 1);
        game.Send(player, CommandKind.Feed, text: "rowan");
        rowan.Unhappy.ShouldBeFalse();
        rowan.Mood.ShouldNotBe("unhappy", "the bubble goes as soon as they have eaten");
        rowan.FedDay.ShouldBe(game.World.Day);
        game.Send(player, CommandKind.Feed, text: "rowan");
        game.Messages.ShouldContain("Rowan has eaten today.");
    }

    /// <summary>The missions go on past the first neighbors, following the town as it grows: homes, meals, the tavern and every villager.</summary>
    [Test]
    public void TheLaterMissionsFollowTheTown()
    {
        IReadOnlyList<MissionInfo> missions = game.Services.Catalog.Missions;
        int better = missions.ToList().FindIndex(mission => mission.Counter == "upgrades");
        better.ShouldBeGreaterThan(7);
        missions.Select(mission => mission.Counter).ShouldContain("built_market");
        missions.First(mission => mission.Counter == "upgrades" && mission.Target == 5).ShouldNotBeNull();
        missions[^1].Counter.ShouldBe("residents");
        missions[^1].Target.ShouldBe(game.Services.Catalog.Villagers.Count(villager => villager.Island is null));

        game.World.Mission = better;
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(better, "no home has been improved yet");

        game.Arrive("rowan");
        game.Upgrade("rowan");
        game.Build(player, "upgrade_rowan");
        game.World.Total("upgrades").ShouldBe(1);
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(better + 1);
    }

    /// <summary>A neighbor fed something they like or love is warmer to the farmer for it, and a favourite is chosen over the cheapest meal.</summary>
    [Test]
    public void AFavouriteMealWarmsANeighbor()
    {
        game.Arrive("rowan");
        game.State.Villagers["rowan"].FedDay = 0;
        player.Visiting = "board";
        player.Inventory.Remove("bread", player.Inventory.CountOf("bread"));
        player.Inventory.Add(game.Services.Catalog.Items["carrot"], 1);
        int points = player.Relationship("rowan").Points;
        game.Send(player, CommandKind.Feed, text: "rowan");
        player.Relationship("rowan").Points.ShouldBe(points, "a meal that is not a favorite only feeds");
        game.State.Villagers["rowan"].Mood.ShouldBe("content");

        game.State.Villagers["rowan"].FedDay = 0;
        player.Inventory.Add(game.Services.Catalog.Items["bread"], 1);
        player.Inventory.Add(game.Services.Catalog.Items["carrot"], 1);
        game.Send(player, CommandKind.Feed, text: "rowan");
        player.Relationship("rowan").Points.ShouldBe(points + 6);
        game.Messages.ShouldContain(message => message.Contains("liked the bread"));
        game.State.Villagers["rowan"].Mood.ShouldBe("delighted");
        player.Inventory.CountOf("carrot").ShouldBe(1, "the liked dish went first");
    }

    /// <summary>A neighbor still delighted by a favourite meal is warmer to the first word of the day.</summary>
    [Test]
    public void ADelightedNeighborIsWarmerToTalkTo()
    {
        game.Arrive("rowan", "bram");
        game.State.Villagers["rowan"].Mood = "delighted";
        int rowan = player.Relationship("rowan").Points;
        int bram = player.Relationship("bram").Points;

        game.Services.Social.Talk(game.Context, player, "rowan");
        game.Services.Social.Talk(game.Context, player, "bram");

        (player.Relationship("rowan").Points - rowan).ShouldBe(30);
        (player.Relationship("bram").Points - bram).ShouldBe(20);
    }

    /// <summary>A neighbor craves one of the dishes they like each day, it changes from day to day, and giving it is worth more than any other favourite.</summary>
    [Test]
    public void ANeighborCravesADishEachDay()
    {
        game.Arrive("rowan");
        VillagerInfo rowan = game.Services.Catalog.Villager("rowan")!;
        HashSet<string> cravings = [];

        for (int day = 1; day <= 12; day++)
        {
            game.World.Day = day;
            string craving = game.Services.Settlement.Craving(game.Context, "rowan").ShouldNotBeNull();
            (rowan.Loved.Contains(craving) || rowan.Liked.Contains(craving)).ShouldBeTrue(craving);
            game.Services.Catalog.Items[craving].Kind.ShouldBe(ItemKind.Food);
            cravings.Add(craving);
        }

        cravings.Count.ShouldBeGreaterThan(1);

        game.World.Day = 5;
        string wanted = game.Services.Settlement.Craving(game.Context, "rowan")!;
        game.State.Villagers["rowan"].FedDay = 0;
        player.Visiting = "board";
        player.Inventory.Remove("bread", player.Inventory.CountOf("bread"));
        player.Inventory.Add(game.Services.Catalog.Items[wanted], 1);
        int points = player.Relationship("rowan").Points;

        game.Send(player, CommandKind.Feed, text: "rowan");

        game.Messages.ShouldContain(message => message.Contains("was craving"));
        player.Relationship("rowan").Points.ShouldBe(points + (rowan.Loved.Contains(wanted) ? 25 : 16));
    }

    /// <summary>A neighbor who went to bed delighted leaves a small thank-you in the post, and one who did not leaves none.</summary>
    [Test]
    public void ADelightedNeighborSendsThanks()
    {
        ICatalog catalog = game.Services.Catalog;
        string[] kept = [.. catalog.Villagers.Where(info => info.Loved.Any(id => catalog.Items.TryGetValue(id, out ItemInfo? item) && item.Kind is ItemKind.Forage or ItemKind.Produce && item.Price <= 200)).Select(info => info.Id).Take(2)];
        kept.Length.ShouldBe(2);
        game.Arrive(kept);
        game.World.Day = 9;

        game.State.Villagers[kept[0]].Mood = "delighted";
        game.State.Villagers[kept[1]].Mood = "content";
        int letters = game.World.Letters.Count;
        game.Services.Settlement.Nightfall(game.Context);

        game.World.Letters.Count.ShouldBe(letters + 1);
        Letter thanks = game.World.Letters[^1];
        thanks.From.ShouldBe(catalog.Villager(kept[0])!.Name);
        thanks.Gift.ShouldNotBeNull();
        catalog.Villager(kept[0])!.Loved.ShouldContain(thanks.Gift!);
    }

    /// <summary>A better home asks for finer meals and widens what the villager sells.</summary>
    [Test]
    public void AnUpgradedHomeBringsMoreAndAsksMore()
    {
        game.Arrive("rowan", "bram");
        game.Services.Settlement.Meal(game.Context, "bram").ShouldBe(1);

        game.Upgrade("bram");
        VillagerState bram = game.State.Villagers["bram"];
        bram.HomeTier.ShouldBe(1);
        game.Farm.Buildings.ShouldContain(building => building.Sprite == "house_bram_1");
        game.Services.Settlement.Meal(game.Context, "bram").ShouldBe(game.Services.Catalog.Upgrades[0].Meal);
        game.Fulfil("bram");
        game.Services.Settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "upgrade_bram" && plot.Name.Contains("house"));

        bram.Neglect = VillagerState.UnhappyAfter;
        game.Services.Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "upgrade_bram");
    }

    /// <summary>Blackberries gathered, from the ground or a briar, are counted for the mission, and the square grows more every morning, winter included.</summary>
    [Test]
    public void BerriesAreCountedAndAlwaysComeUp()
    {
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        game.Context.Drop("blackberry", 2, player.Map, player.X, player.Y);
        game.Run(0.5f);
        game.World.Total("berries").ShouldBe(2);

        game.World.Day = 84;
        game.Sleep();

        game.World.Season.ShouldBe(Season.Winter);
        game.Farm.Objects.Values.Count(found => found is { Kind: ObjectKind.Forage, Item: "blackberry" }).ShouldBeGreaterThanOrEqualTo(2);
    }

    /// <summary>A bush gives berries by hand once a day outside winter and stays standing, where the axe takes it down.</summary>
    [Test]
    public void ABushIsPickedByHandOnceADay()
    {
        Cell bush = TestAt.Of("settlement", 20, 21);
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        game.Farm.Objects[game.Farm.Index(bush)] = new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 };
        int before = player.Inventory.CountOf("blackberry");

        game.Send(player, CommandKind.Interact, bush);
        int picked = player.Inventory.CountOf("blackberry") - before;

        picked.ShouldBeInRange(2, 3);
        game.Farm.ObjectAt(bush).ShouldNotBeNull();
        game.World.Total("berries").ShouldBe(picked);

        game.Run(1);
        game.Send(player, CommandKind.Interact, bush);
        player.Inventory.CountOf("blackberry").ShouldBe(before + picked, "once a day");

        game.World.Day = 85;
        game.Send(player, CommandKind.Interact, bush);
        player.Inventory.CountOf("blackberry").ShouldBe(before + picked, "none in winter");

        game.World.Day = 2;
        game.Send(player, CommandKind.Interact, bush);
        player.Inventory.CountOf("blackberry").ShouldBeGreaterThan(before + picked);
    }

    /// <summary>The hoe and the watering can are Marigold's to teach, so no farming starts before she lives here.</summary>
    [Test]
    public void FarmingWaitsForMarigold()
    {
        RecipeInfo hoe = game.Services.Catalog.Recipes.Single(recipe => recipe.Output == "hoe");
        hoe.Taught(game.State).ShouldBeFalse();
        game.Services.Catalog.Recipes.Single(recipe => recipe.Output == "watering_can").Taught(game.State).ShouldBeFalse();

        game.Arrive("marigold");

        hoe.Taught(game.State).ShouldBeTrue();
        game.Simulation.Join("Cy").Inventory.CountOf("parsnip_seeds").ShouldBe(0, "the seeds come with Marigold");
    }

    /// <summary>The first steps are completed by doing them, in order, and open the tabs as they go.</summary>
    [Test]
    public void MissionsGuideTheFirstSteps()
    {
        IReadOnlyList<MissionInfo> missions = game.Services.Catalog.Missions;
        missions.Take(12).Select(mission => mission.Counter).ShouldBe(["board_read", "wood", "stone", "fiber", "tents", "berries", "recruited", "here_marigold", "crafted_hoe", "crafted_watering_can", "planted", "harvest"]);

        game.World.Mission = 0;
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(0, "the board has not been read");

        game.World.Count("board_read");
        game.World.Count("wood", 20);
        game.World.Count("stone", 15);
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(3);

        game.World.Count("fiber", 10);
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(4, "the tent is next");

        game.World.Count("tents");
        game.World.Count("berries", 6);
        game.World.Count("recruited");
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(7, "farming waits for Marigold");

        game.Arrive("pell", "rowan");
        game.Services.Settlement.Advance(game.Context);
        game.World.Mission.ShouldBe(7, "a neighbor other than Marigold does not bring it");

        game.Arrive("marigold");
        game.World.Count("crafted_hoe");
        game.World.Count("crafted_watering_can");
        game.World.Count("planted", 6);
        game.World.Count("harvest", 6);
        game.Services.Settlement.Advance(game.Context);
        int thriving = missions.ToList().FindIndex(mission => mission.Counter == "residents" && mission.Target == 8);
        game.World.Mission.ShouldBe(thriving);
    }

    /// <summary>Clearing an obstacle needs its helper and the materials of everyone playing.</summary>
    [Test]
    public void ObstaclesAreClearedTogether()
    {
        Cell bridge = TestAt.Edge("settlement", 31, 46);
        game.Stand(player, TestAt.Edge("settlement", 31, 45));
        game.Send(player, CommandKind.Interact, bridge);
        game.Messages.ShouldContain(message => message.Contains("You will need a carpenter"));

        game.Arrive("rowan");
        game.State.Villagers["rowan"].Map = "overworld";
        game.Send(player, CommandKind.Interact, bridge);
        game.Messages.ShouldContain("Rowan needs wood x50, stone x15.");

        PlayerState friend = game.Simulation.Join("Bo");
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 30);
        friend.Inventory.Add(game.Services.Catalog.Items["wood"], 25);
        friend.Inventory.Add(game.Services.Catalog.Items["stone"], 15);
        game.Send(player, CommandKind.Interact, bridge);

        game.World.Cleared.ShouldContain("bridge");
        game.Farm.Objects.Values.ShouldNotContain(found => found.Item == "bridge");
        player.Inventory.CountOf("wood").ShouldBe(0);
        friend.Inventory.CountOf("wood").ShouldBe(5);
        friend.Inventory.CountOf("stone").ShouldBe(0);
    }

    /// <summary>Projects are paid for a little at a time, and wait for what comes before them.</summary>
    [Test]
    public void ProjectsAreBuiltInOrder()
    {
        game.World.Tasks.UnionWith(["rowan_well", "rowan_tavern", "rowan_market"]);
        Supply();
        game.World.Money = 10;
        game.Build(player, "well");
        game.World.Projects.ShouldNotContain("well");
        game.Messages.ShouldContain("Village Well still needs 590g.");
        player.Inventory.CountOf("stone").ShouldBe(140);
        game.World.Money.ShouldBe(0);

        game.World.Money = 100000;
        game.Build(player, "tavern");
        game.World.Projects.ShouldNotContain("tavern");
        game.Services.Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "tavern");

        foreach (string project in (string[])["well", "tavern", "market", "home_1", "home_2", "home_3"])
        {
            Supply();
            game.Build(player, project);
            game.World.Projects.ShouldContain(project);
        }

        int money = game.World.Money;
        game.Build(player, "well");
        game.Build(player, "castle");
        game.World.Money.ShouldBe(money);
        game.World.HomeTier.ShouldBe(3);
        Village.Select(building => building.Id).ShouldBe(["home", "well", "tavern", "market_a", "market_b"], true);
        Village.Single(building => building.Id == "home").Sprite.ShouldBe("house_player_3");
    }

    /// <summary>No two buildings share ground however far the town grows, and nothing it needs is built over.</summary>
    [Test]
    public void AFullyGrownTownKeepsItsFixturesAndNoOverlaps()
    {
        BuildEverything();

        List<(string, string)> overlaps = [.. game.Farm.Buildings.SelectMany(first => game.Farm.Buildings
            .Where(second => string.CompareOrdinal(first.Id, second.Id) < 0
                && first.X < second.X + second.Width && second.X < first.X + first.Width && first.Y < second.Y + second.Height && second.Y < first.Y + first.Height)
            .Select(second => (first.Id, second.Id)))];
        overlaps.ShouldBeEmpty();
        game.Farm.Objects.Values.ShouldNotContain(found => found.Item == "mailbox");
        game.Farm.Objects.Values.ShouldContain(found => found.Kind == ObjectKind.Board);

        foreach ((string place, Cell cell) in game.Farm.Places.Where(pair => pair.Key.StartsWith("settlement:", StringComparison.Ordinal)))
        {
            game.Farm.BuildingAt(cell).ShouldBeNull(place);
        }
    }

    /// <summary>A house that grows past the aether lamps beside it leaves them standing.</summary>
    [Test]
    public void AGrowingHouseLeavesTheAetherLamps()
    {
        game.Arrive("tamsin");
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 10))] = new MapObject { Kind = ObjectKind.Scenery, Item = "aether_lamp" };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 6))] = new MapObject { Kind = ObjectKind.Scenery, Item = "aether_lamp" };

        for (int level = 0; level < 3; level++)
        {
            game.Upgrade("tamsin");
        }

        game.State.Villagers["tamsin"].HomeTier.ShouldBe(3);
        game.Farm.Objects.Values.Count(found => found.Item == "aether_lamp").ShouldBe(2);
    }

    /// <summary>The settlement grows from camp to town, while neighbors' homes stay as they are until upgraded.</summary>
    [Test]
    public void TiersFollowWhatHasBeenAchieved()
    {
        game.World.Tier.ShouldBe(1);
        game.World.HomeTier = 1;
        game.Arrive("rowan", "marigold");
        game.Services.Settlement.Grow(game.Context);
        game.World.Tier.ShouldBe(2);
        game.World.Day += 5;
        game.Services.Settlement.Grow(game.Context);
        game.State.Villagers["rowan"].HomeTier.ShouldBe(0, "homes are only raised by upgrading them");

        game.Arrive("bram", "sable");
        game.World.Projects.Add("well");
        game.Services.Settlement.Grow(game.Context);
        game.World.Tier.ShouldBe(3);

        game.Arrive("finn", "elowen");
        game.World.Projects.Add("market");
        game.Services.Settlement.Grow(game.Context);
        game.World.Tier.ShouldBe(4);
        game.Messages.ShouldContain("Fernhollow has grown into a town!");
        game.Farm.Objects.Values.ShouldContain(found => found.Item == "bench");
        game.Farm.Objects.Values.Count(found => found.Item == "flower_pot").ShouldBe(4, "the village's pair and the town's");
    }

    /// <summary>Building the cabin moves the home into a bigger room with what was put in the tent, and gives it its chest.</summary>
    [Test]
    public void AHomeUpgradeKeepsWhatWasPutThere()
    {
        game.Arrive("rowan");
        MapState home = game.State.Maps["home"];
        home.Objects.Values.Any(found => found.Contents is not null).ShouldBeFalse("a tent has no chest");
        MapObject second = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "stone", Count = 4 }] };
        home.Objects[home.Index(new Cell(3, 4))] = second;
        home.Objects[home.Index(new Cell(1, 3))] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        game.Stand(player, new Cell(2, 4), "home");
        Supply();

        game.Build(player, "home_1");

        MapState fresh = game.State.Maps["home"];
        fresh.Width.ShouldBe(12);
        List<MapObject> chests = [.. fresh.Objects.Values.Where(found => found.Item == "chest")];
        chests.Count.ShouldBe(2);
        chests.Sum(chest => chest.Contents!.CountOf("stone")).ShouldBe(4);
        fresh.Objects.Values.ShouldContain(found => found.Item == "torch");
        new Cell((int)player.X, (int)player.Y).ShouldBe(fresh.Places["spawn"]);
    }

    /// <summary>An empty starting chest does not turn into two.</summary>
    [Test]
    public void AHomeUpgradeDoesNotCopyTheEmptyChest()
    {
        game.Arrive("rowan");

        foreach (string project in (string[])["home_1", "home_2", "home_3"])
        {
            Supply();
            game.World.Money = 100000;
            game.Build(player, project);
            game.State.Maps["home"].Objects.Values.Count(found => found.Item == "chest").ShouldBe(1, project);
            game.Farm.Objects.Values.ShouldContain(found => found.Item == "workbench", $"the bench by the tent stays when {project} goes up");
        }
    }

    /// <summary>A villager's house that grows while someone is inside puts them, and what was placed there, outside.</summary>
    [Test]
    public void AHouseThatGrowsPutsVisitorsAndTheirThingsOutside()
    {
        game.Arrive("rowan", "marigold");
        game.Stand(player, new Cell(4, 4), "house_rowan");
        MapState inside = game.State.Maps["house_rowan"];
        inside.Objects[inside.Index(new Cell(3, 4))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 6 }] };

        game.Upgrade("rowan");

        game.State.Villagers["rowan"].HomeTier.ShouldBe(1);
        game.State.Maps.ShouldNotContainKey("house_rowan");
        game.State.AreaOf(player).ShouldBe("settlement");
        Standing.Select(pair => pair.Value).Single(found => found.Item == "chest").Contents!.CountOf("coal").ShouldBe(6);
        Should.NotThrow(() => game.Run(1));
        game.Services.Actions.Map(game.Context, "house_rowan").Width.ShouldBe(12);
    }

    /// <summary>A chest on ground a house is built over moves aside with what is in it, even overnight.</summary>
    [Test]
    public void BuildingNeverDestroysAChest()
    {
        game.Arrive("rowan");
        Cell site = new(game.Services.Generator.DoorOf("rowan").X, game.Services.Generator.DoorOf("rowan").Y - 1);
        game.Farm.Objects[game.Farm.Index(site)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 2 }] };

        game.Upgrade("rowan");

        game.Farm.BuildingAt(site).ShouldNotBeNull();
        (int index, MapObject chest) = Standing.Single(pair => pair.Value.Item == "chest");
        game.Farm.BuildingAt(game.Farm.CellAt(index)).ShouldBeNull();
        chest.Contents!.CountOf("coal").ShouldBe(2);
    }

    /// <summary>What lies on the floor of a house that is built up is carried out to the door.</summary>
    [Test]
    public void WhatLiesInAVacatedHouseComesOutside()
    {
        game.Arrive("rowan");
        game.Services.Actions.Map(game.Context, "house_rowan");
        game.Context.Drop("wood", 3, "house_rowan", 4.5f, 4.5f);

        game.Upgrade("rowan");

        game.State.Maps.ContainsKey("house_rowan").ShouldBeFalse();
        DropState drop = game.State.Drops.Single(found => found.Item == "wood");
        game.State.AreaOf(drop).ShouldBe("settlement");
        drop.Count.ShouldBe(3);
        game.Farm.IsBlocked(new Cell((int)drop.X, (int)drop.Y)).ShouldBeFalse();
    }

    /// <summary>Nothing is built on the ground a home's largest form takes.</summary>
    [Test]
    public void GroundIsKeptForAHomeToGrow()
    {
        BuildingState home = game.Farm.Buildings.First(building => building.Id == "home");
        Cell beside = new(home.Door.X - 3, home.Door.Y - 2);
        home.Covers(beside).ShouldBeFalse();

        PlacementInfo layout = game.Services.Settlement.Layout(game.Context, "well", beside).ShouldNotBeNull();

        layout.Blocked.ShouldContain(beside);
    }

    /// <summary>A great work whose spot has been built on goes up beside it rather than through it.</summary>
    [Test]
    public void AGreatWorkDoesNotStandThroughABuilding()
    {
        Cell spot = TestAt.Of("settlement", 34, 3);
        game.Farm.Buildings.Add(new BuildingState { Id = "well", Sprite = "well", X = spot.X, Y = spot.Y, Width = 2, Height = 2 });

        game.Services.Settlement.Erect(game.Context, game.Farm, new BuildingState { Id = "work_drill", Sprite = "steam_drill", X = spot.X, Y = spot.Y, Width = 3, Height = 2 });

        BuildingState drill = game.Farm.Buildings.First(building => building.Id == "work_drill");
        BuildingState well = game.Farm.Buildings.First(building => building.Id == "well");
        Enumerable.Range(drill.Y, drill.Height).SelectMany(y => Enumerable.Range(drill.X, drill.Width).Select(x => new Cell(x, y))).ShouldNotContain(cell => well.Covers(cell));
    }

    private void Eligible(string villager, bool expected)
        => game.Services.Settlement.IsEligible(game.Context, villager).ShouldBe(expected, villager);

    private void Supply()
    {
        foreach ((string item, int count) in (ReadOnlySpan<(string, int)>)[("wood", 300), ("stone", 200), ("iron_bar", 10), ("gold_bar", 10), ("plank", 300), ("brick", 300), ("hardwood", 100), ("granite", 100), ("steel_bar", 10), ("rope", 20), ("beam", 100), ("slab", 100), ("steel_plate", 10)])
        {
            player.Inventory.Remove(item, player.Inventory.CountOf(item));
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }
    }

    /// <summary>A sapling somebody sowed is never built over: the building goes elsewhere and the tree stays.</summary>
    [Test]
    public void BuildingKeepsAwayFromSownSaplings()
    {
        game.Arrive("rowan", "hazel");
        game.World.Money = 100_000;
        game.Player.Inventory[20] = new ItemStack { Item = "wood", Count = 999 };
        game.Player.Inventory[21] = new ItemStack { Item = "stone", Count = 999 };
        MapState farm = game.Farm;
        Cell sapling = TestAt.Of("settlement", 52, 40);
        farm.Objects[farm.Index(sapling)] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Yield = 2 };
        game.State.Drops.Clear();

        game.Build(game.Player, "coop");

        game.World.Projects.ShouldContain("coop");
        farm.ObjectAt(sapling)!.Kind.ShouldBe(ObjectKind.Sapling);
        farm.Buildings.ShouldNotContain(building => building.Covers(sapling));
        game.State.Drops.ShouldBeEmpty();
    }

    private void BuildEverything()
    {
        game.Arrive("rowan", "marigold", "bram", "sable", "finn", "elowen", "juniper", "cassius", "hazel", "tamsin", "wren", "orrin", "samira", "ione", "lark", "odile", "teasel", "halvard", "yarrow", "pell", "ansel", "linden", "dace", "rue");
        game.Arrive([.. game.Services.Catalog.TownDoors.Keys]);

        foreach (VillagerState villager in game.State.Villagers.Values.Where(villager => game.Services.Catalog.Villagers.First(info => info.Id == villager.Id).Island is null))
        {
            Cell door = game.Services.Generator.DoorOf(villager.Id);
            game.Farm.Buildings.Add(game.Services.Generator.House("house_" + villager.Id, "house_" + villager.Id, 0, door));
        }

        game.World.Money = 1000000;

        foreach (string project in (string[])["home_1", "home_2", "home_3", "well", "tavern", "market", "coop", "barn"])
        {
            Supply();
            game.Build(player, project);
        }

        foreach (VillagerState villager in game.State.Villagers.Values.Where(villager => game.Services.Catalog.Villagers.First(info => info.Id == villager.Id).Island is null))
        {
            while (villager.HomeTier < 3)
            {
                game.Upgrade(villager.Id);
            }
        }

        game.World.Tier.ShouldBe(4);
    }
}
