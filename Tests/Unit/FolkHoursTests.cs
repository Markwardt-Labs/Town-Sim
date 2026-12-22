namespace Markwardt.TownSim;

/// <summary>Tests of shop hours, what is sold only at certain hours, who turns up at certain hours, the occasions that need a player there, and finding people.</summary>
internal sealed class FolkHoursTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private ITimetable timetable = null!;

    /// <summary>Starts a world with every villager living in it and the shop hours kept.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive([.. game.State.Villagers.Keys]);
        game.State.Enemies.Clear();
        timetable = game.Services.Timetable;
        timetable.Enforced = true;
    }

    /// <summary>A shop is open when its keeper is at their post in an opening part of the day, on the road with a pack when they are at a road place, and shut otherwise.</summary>
    [Test]
    public void AShopIsOpenOnlyWhereAndWhenTheKeeperIs()
    {
        VillagerState marigold = game.State.Villagers["marigold"];
        game.State.Phase = DayPhase.Morning;

        Put(marigold, "market");
        timetable.Standing(game.Context, "marigold").ShouldBe(ShopStanding.Open);
        Put(marigold, "home");
        timetable.Standing(game.Context, "marigold").ShouldBe(ShopStanding.Closed);
        Put(marigold, "well");
        timetable.Standing(game.Context, "marigold").ShouldBe(ShopStanding.Road);

        game.State.Phase = DayPhase.Evening;
        Put(marigold, "market");
        timetable.Standing(game.Context, "marigold").ShouldBe(ShopStanding.Closed);

        timetable.Standing(game.Context, "rue").ShouldBe(ShopStanding.Open);
        timetable.Enforced = false;
        timetable.Standing(game.Context, "marigold").ShouldBe(ShopStanding.Open);
    }

    /// <summary>The flags that clients read follow the keeper through the day.</summary>
    [Test]
    public void TheClosedAndRoadFlagsFollowTheDay()
    {
        VillagerState marigold = game.State.Villagers["marigold"];
        game.State.Phase = DayPhase.Morning;
        Put(marigold, "home");
        timetable.NextPhase(game.Context);

        marigold.Closed.ShouldBeTrue();
        marigold.Road.ShouldBeFalse();

        Put(marigold, "well");
        timetable.NextPhase(game.Context);

        marigold.Closed.ShouldBeFalse();
        marigold.Road.ShouldBeTrue();

        Put(marigold, "market");
        timetable.NextPhase(game.Context);

        (marigold.Closed, marigold.Road).ShouldBe((false, false));
    }

    /// <summary>Nothing is bought from a shut shop, and the same thing is bought once it opens.</summary>
    [Test]
    public void AShutShopDoesNoTrade()
    {
        VillagerState marigold = game.State.Villagers["marigold"];
        game.State.Phase = DayPhase.Morning;
        game.World.Money = 1000;
        int held = game.Player.Inventory.CountOf("parsnip_seeds");
        Put(marigold, "home");
        timetable.NextPhase(game.Context);

        game.Send(game.Player, CommandKind.Buy, text: "parsnip_seeds", target: "marigold");

        game.World.Money.ShouldBe(1000);
        game.Player.Inventory.CountOf("parsnip_seeds").ShouldBe(held);

        Put(marigold, "market");
        timetable.NextPhase(game.Context);
        game.Send(game.Player, CommandKind.Buy, text: "parsnip_seeds", target: "marigold");

        game.Player.Inventory.CountOf("parsnip_seeds").ShouldBe(held + 1);
    }

    /// <summary>A keeper out on the road sells only what is small enough to carry.</summary>
    [Test]
    public void AKeeperOnTheRoadCarriesOnlyAPack()
    {
        VillagerState marigold = game.State.Villagers["marigold"];
        VillagerInfo info = game.Services.Catalog.Villager("marigold")!;
        game.State.Phase = DayPhase.Morning;
        Put(marigold, "market");
        timetable.NextPhase(game.Context);
        int shelf = game.Services.Catalog.Wares(game.State, info).Count;
        Put(marigold, "well");
        timetable.NextPhase(game.Context);
        IReadOnlyList<ShopItem> pack = game.Services.Catalog.Wares(game.State, info);

        pack.ShouldNotBeEmpty();
        pack.Count.ShouldBeLessThan(shelf);
        pack.ShouldAllBe(ware => ware.Price <= game.Services.Catalog.Folk.HoursOf("marigold")!.Pocket);
    }

    /// <summary>Fresh bread is sold in the morning only, and lunch in the afternoon only.</summary>
    [Test]
    public void SomeWaresAreSoldOnlyInTheirPartOfTheDay()
    {
        VillagerInfo juniper = game.Services.Catalog.Villager("juniper")!;
        game.State.Phase = DayPhase.Morning;
        game.Services.Catalog.Wares(game.State, juniper).Select(ware => ware.Item).ShouldContain("bread");
        game.Services.Catalog.Wares(game.State, juniper).Select(ware => ware.Item).ShouldNotContain("fish_stew");

        game.State.Phase = DayPhase.Afternoon;
        game.Services.Catalog.Wares(game.State, juniper).Select(ware => ware.Item).ShouldContain("fish_stew");
        game.Services.Catalog.Wares(game.State, juniper).Select(ware => ware.Item).ShouldNotContain("bread");
    }

    /// <summary>What a shelf also sells fresh at this time of day is listed once, at the lower price, so that it can be bought at it.</summary>
    [Test]
    public void AFreshPriceReplacesTheShelfPrice()
    {
        VillagerInfo hazel = game.Services.Catalog.Villager("hazel")!;
        game.State.Phase = DayPhase.Morning;

        IReadOnlyList<ShopItem> wares = game.Services.Catalog.Wares(game.State, hazel);

        wares.Select(ware => ware.Item).ShouldBeUnique();
        wares.Single(ware => ware.Item == "milk").Price.ShouldBe(60);
    }

    /// <summary>A visiting merchant keeps to the parts of the day set for them, and the cart is taken in and set out as the day moves.</summary>
    [Test]
    public void AVisitingMerchantKeepsToTheirPartOfTheDay()
    {
        VisitorInfo fenwick = game.Services.Catalog.Visitors.First(visitor => visitor.Id == "fenwick");
        fenwick.Phases.ShouldBe([DayPhase.Morning]);
        game.World.Day = Enumerable.Range(1, 400).First(day => game.Services.Catalog.Visitor(day)?.Id == "fenwick");
        game.State.Phase = DayPhase.Morning;
        game.Services.Merchant.NewDay(game.Context);
        game.Farm.Buildings.Count(building => building.Id == "visitor").ShouldBe(1);

        game.State.Phase = DayPhase.Afternoon;
        game.Services.Merchant.NextPhase(game.Context);

        game.Farm.Buildings.Count(building => building.Id == "visitor").ShouldBe(0);
    }

    /// <summary>A villager turns up where the catalog sets them, in the window set for them, and nowhere else at that time.</summary>
    [Test]
    public void AVillagerTurnsUpAtTheirHour()
    {
        AppearanceInfo first = game.Services.Catalog.Folk.Appearances.First(appearance => appearance.Id == "finn_first_light");
        game.World.Day = 3;
        game.Services.Catalog.Folk.Appearances.Where(appearance => appearance.Villager == "finn").ShouldNotBeEmpty();
        timetable.Open(game.Context);

        ScheduleEntry? entry = game.State.Villagers["finn"].Doing(first.From + 5);

        entry.ShouldNotBeNull();
        entry.Place.ShouldBe("pond");
        entry.Activity.ShouldBe(first.Doing);
        game.State.Villagers["finn"].Doing(first.To + 5)!.Activity.ShouldNotBe(first.Doing);
    }

    /// <summary>A birthday is a party at the door of the one whose day it is, with the friends they have, and joining it plays a scene once.</summary>
    [Test]
    public void ABirthdayIsAPartyAtTheirDoor()
    {
        VillagerInfo rowan = game.Services.Catalog.Villager("rowan")!;
        game.World.Day = ((int)rowan.BirthSeason * 28) + rowan.BirthDay;
        game.Services.Bonds.Seed(game.Context);
        timetable.Open(game.Context);

        OccasionState held = game.State.Folk.Occasions.Where(occasion => occasion.Host == "rowan").ShouldHaveSingleItem();
        held.Id.ShouldBe("birthday");
        held.Guests.ShouldNotBeEmpty();
        game.State.Villagers["rowan"].Doing(910)!.Place.ShouldBe("door_rowan");
        game.State.Villagers[held.Guests[0]].Doing(910)!.Place.ShouldBe("door_rowan");
        timetable.Notices(game.Context).ShouldContain(notice => notice.Contains("Rowan", StringComparison.Ordinal));

        PlayerState player = game.Player;
        game.Meet(player, "rowan");
        game.State.Minutes = 900;
        game.State.Villagers["rowan"].Doing(900)!.Place.ShouldBe("door_rowan");
        player.Conversation = new Conversation { Villager = "rowan" };

        timetable.Joinable(game.Context, player, "rowan").ShouldNotBeNull();
        timetable.Attend(game.Context, player, "birthday");

        game.State.Scene.ShouldNotBeNull();
        game.State.Scene.Kind.ShouldBe(SceneKind.Occasion);
        held.Attended.ShouldContain(player.Id);
        game.World.Total("occasions").ShouldBe(1);
        timetable.Joinable(game.Context, player, "rowan").ShouldBeNull();
    }

    /// <summary>An occasion that was missed is told of the next day, once, and warms the host a little.</summary>
    [Test]
    public void AMissedOccasionIsToldOfOnce()
    {
        game.State.Folk.Occasions.Add(new OccasionState { Id = "campfire_tales", Day = game.World.Day - 1, Host = "cassius" });
        PlayerState player = game.Player;
        game.Meet(player, "cassius");
        player.Conversation = new Conversation { Villager = "cassius" };

        timetable.Missed(game.Context, player, "cassius").ShouldNotBeNull();
        int before = player.Relationship("cassius").Points;
        timetable.Attend(game.Context, player, "recap:campfire_tales");

        player.Conversation!.Line.ShouldContain("tale");
        player.Relationship("cassius").Points.ShouldBeGreaterThan(before);
        timetable.Missed(game.Context, player, "cassius").ShouldBeNull();
    }

    /// <summary>Attending something that is not on, or is on somewhere else, does nothing.</summary>
    [Test]
    public void AnOccasionNotOnCannotBeJoined()
    {
        PlayerState player = game.Player;
        game.Meet(player, "cassius");
        player.Conversation = new Conversation { Villager = "cassius" };

        timetable.Attend(game.Context, player, "campfire_tales");
        timetable.Attend(game.Context, player, "nonsense");
        timetable.Attend(game.Context, player, "recap:nonsense");
        timetable.Attend(game.Context, player, "");

        game.State.Scene.ShouldBeNull();
        game.World.Total("occasions").ShouldBe(0);
    }

    /// <summary>What a player can tell of where a villager is grows with how well they know them.</summary>
    [Test]
    public void RoutineKnowledgeGrowsWithFriendship()
    {
        PlayerState player = game.Player;
        game.State.Whereabouts(game.Services.Catalog, player, "rowan").ShouldBeEmpty();

        game.Befriend(player, "rowan", 1);
        int acquaintance = game.State.Whereabouts(game.Services.Catalog, player, "rowan").Count;
        game.Befriend(player, "rowan", 2);
        int friend = game.State.Whereabouts(game.Services.Catalog, player, "rowan").Count;
        game.Befriend(player, "rowan", 3);
        int close = game.State.Whereabouts(game.Services.Catalog, player, "rowan").Count;

        acquaintance.ShouldBeGreaterThan(0);
        friend.ShouldBeGreaterThan(acquaintance);
        close.ShouldBeGreaterThan(friend);
    }

    /// <summary>The closing words give the hours and the place, as plain facts.</summary>
    [Test]
    public void ClosingWordsStateTheHours()
    {
        string words = game.Services.Catalog.Closing("juniper");

        words.ShouldStartWith("Closed.");
        words.ShouldContain("mornings");
        words.ShouldNotContain('\u2014');
        game.Services.Catalog.Closing("nobody").ShouldBe("Closed.");
    }

    /// <summary>A shop keeper greeting a player at a shut shop says it is shut, and says nothing of it once the shop is open.</summary>
    [Test]
    public void AShutKeeperSaysSo()
    {
        VillagerState marigold = game.State.Villagers["marigold"];
        game.State.Phase = DayPhase.Morning;
        PlayerState player = game.Player;
        Put(marigold, "home");
        timetable.NextPhase(game.Context);

        game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "marigold", Ticket = 1 }).Line.ShouldStartWith("Closed.");

        Put(marigold, "market");
        timetable.NextPhase(game.Context);

        game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "marigold", Ticket = 2 }).Line.ShouldNotStartWith("Closed.");
    }

    private void Put(VillagerState villager, string place)
        => villager.Schedule = [new ScheduleEntry { Start = 0, End = 1440, Place = place, Activity = "somewhere" }];
}
