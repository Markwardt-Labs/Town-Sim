namespace Markwardt.TownSim;

/// <summary>Tests the tavern's supper service: when it opens, who sits down, what serving pays and how it ends.</summary>
internal sealed class SupperTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    private SupperState Supper => game.State.Supper;

    private MapState Room => game.State.Maps["tavern_room"];

    private Cell Door => game.Farm.Places["tavern"];

    /// <summary>Starts a world with the tavern standing, salad on the board and a farmer at its door in the evening.</summary>
    [Setup]
    public void Start()
        => Open("Ada");

    /// <summary>The service wants a tavern, the evening, the farmer at the door, and no festival.</summary>
    [Test]
    public void ItOpensOnlyWhenAndWhereItShould()
    {
        game.State.Phase = DayPhase.Afternoon;
        Ring();
        Supper.Running.ShouldBeFalse();
        game.Messages.ShouldContain("Supper is served in the evening.");

        game.State.Phase = DayPhase.Evening;
        game.Stand(player, new Cell(Door.X + 10, Door.Y));
        Ring();
        Supper.Running.ShouldBeFalse();
        game.Messages.ShouldContain("Go to the tavern to open the supper.");

        game.Stand(player, Door);
        game.World.Festival = "Potluck";
        Ring();
        Supper.Running.ShouldBeFalse();

        game.World.Festival = "";
        game.World.Projects.Remove("tavern");
        Ring();
        Supper.Running.ShouldBeFalse();

        game.World.Projects.Add("tavern");
        Ring();
        Supper.Running.ShouldBeTrue();
        player.Map.ShouldBe("tavern_room");
        game.State.Villagers["juniper"].Map.ShouldBe("tavern_room");
    }

    /// <summary>A game Juniper is playing ends when the supper calls her in, and whoever she played is told.</summary>
    [Test]
    public void AGameWithJuniperEndsWithAWord()
    {
        game.State.Phase = DayPhase.Evening;
        game.State.Matches.Add(new MatchState { Player = player.Id, Map = "settlement", Neighbor = "juniper" });
        game.Stand(player, Door);

        Ring();

        Supper.Running.ShouldBeTrue();
        game.State.Matches.ShouldBeEmpty();
        game.Messages.ShouldContain("Juniper leaves your game to cook the supper.");
    }

    /// <summary>A day has one service, also for a game saved and loaded again.</summary>
    [Test]
    public void ItIsServedOnceADay()
    {
        Ring();
        game.Services.Supper.Close(game.Context);
        Supper.Running.ShouldBeFalse();

        game.Stand(player, Door);
        Ring();
        Supper.Running.ShouldBeFalse();

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State))!;
        loaded.Supper.Day.ShouldBe(loaded.World.Day);
        loaded.Supper.Menu.ShouldBe(["salad"]);

        game.Sleep();
        game.State.Phase = DayPhase.Evening;
        game.Stand(player, Door);
        Ring();
        Supper.Running.ShouldBeTrue();
    }

    /// <summary>Juniper out with a farmer is called home to cook when the supper opens.</summary>
    [Test]
    public void ItCallsJuniperHomeFromAnOuting()
    {
        VillagerState juniper = game.State.Villagers["juniper"];
        juniper.Following = player.Id;
        juniper.Map = "forest";
        Ring();

        Supper.Running.ShouldBeTrue();
        juniper.Following.ShouldBeNull();
        juniper.Map.ShouldBe("tavern_room");
        game.Messages.ShouldContain("Juniper heads home.");
    }

    /// <summary>A diner takes a seat and asks for what is on the board; serving it pays and tips, once.</summary>
    [Test]
    public void ServingPaysTheSaleAndATip()
    {
        DinerState diner = FirstDiner();
        diner.Dish.ShouldBe("salad");

        Beside(diner);
        game.Send(player, CommandKind.Interact, Seat(diner));
        diner.Waiting.ShouldBeTrue();
        game.Messages.ShouldContain($"{diner.Name} would like Spring Salad.");

        player.Inventory.Add(game.Services.Catalog.Items["salad"], 2);
        int money = game.World.Money;
        game.Send(player, CommandKind.Interact, Seat(diner));

        diner.Waiting.ShouldBeFalse();
        player.Inventory.CountOf("salad").ShouldBe(1);
        Supper.Takings.ShouldBe(90);
        Supper.Tips.ShouldBe(17);
        game.World.Money.ShouldBe(money + 107);
        game.Messages.ShouldContain($"{player.Name} served {diner.Name}: 90g, plus 17g in tips.");
        game.World.Total("supper_served").ShouldBe(1);
        game.World.Total("supper_renown").ShouldBe(2);

        game.Send(player, CommandKind.Interact, Seat(diner));
        game.World.Money.ShouldBe(money + 107);
        player.Inventory.CountOf("salad").ShouldBe(1);

        game.Run(4.5f);
        Supper.Diners.ShouldNotContain(diner);
    }

    /// <summary>A diner waits as long as it takes: nobody leaves unserved, however slow the service.</summary>
    [Test]
    public void DinersWaitComfortably()
    {
        DinerState diner = FirstDiner();
        int money = game.World.Money;

        game.Run(300);

        Supper.Diners.ShouldContain(diner);
        diner.Waiting.ShouldBeTrue();
        Supper.Missed.ShouldBe(0);
        game.World.Money.ShouldBe(money);
        game.Messages.ShouldNotContain(message => message.Contains("gave up", StringComparison.Ordinal));
    }

    /// <summary>Diners may be served in any order, and the dish that is not the first asked for waits its turn.</summary>
    [Test]
    public void OrdersCanBeServedInAnyOrder()
    {
        FirstDiner();
        game.Run(12);
        List<DinerState> diners = [.. Supper.Diners];
        diners.Count.ShouldBeGreaterThan(1);
        player.Inventory.Add(game.Services.Catalog.Items["salad"], 3);

        foreach (DinerState diner in Enumerable.Reverse(diners))
        {
            Beside(diner);
            game.Send(player, CommandKind.Interact, Seat(diner));
            diner.Waiting.ShouldBeFalse();
        }

        Supper.Served.ShouldBe(diners.Count);
    }

    /// <summary>A dish a neighbor dislikes counts as a missed supper, and a service with one missed is not flawless.</summary>
    [Test]
    public void ADislikedDishIsAMiss()
    {
        DinerState diner = FirstDiner();
        diner.Villager.ShouldNotBeNull();
        string disliked = game.Services.Catalog.Villager(diner.Villager!)!.Disliked.First();
        diner.Dish = disliked;
        player.Inventory.Add(game.Services.Catalog.Items[disliked]);
        Beside(diner);

        game.Send(player, CommandKind.Interact, Seat(diner));

        Supper.Missed.ShouldBe(1);
        Supper.Served.ShouldBe(1);
        game.State.Villagers[diner.Villager!].Bubble.ShouldBe("Oh. Well. Thank you.");
    }

    /// <summary>Closing the service early sends the waiting home without harm, but is not a flawless night.</summary>
    [Test]
    public void ClosingEarlyIsNotFlawless()
    {
        DinerState diner = FirstDiner();
        int money = game.World.Money;

        game.Services.Supper.Close(game.Context);

        Supper.Running.ShouldBeFalse();
        Supper.Diners.ShouldBeEmpty();
        Supper.Missed.ShouldBe(1);
        game.World.Money.ShouldBe(money);
        game.World.Total("supper_flawless").ShouldBe(0);
        game.Messages.ShouldContain(message => message.StartsWith("Supper is over: 0 fed, 1 went away unhappy", StringComparison.Ordinal));
    }

    /// <summary>Whatever money alone can get, serving it never pays more than it costs.</summary>
    [Test]
    public void BoughtFoodMakesNoProfit()
    {
        game.Arrive("marigold", "bram", "sable", "finn", "elowen", "hazel");
        game.World.Tier = 4;
        game.World.Boons.Add("plenty");
        game.World.Projects.Add("market");
        player.Perks.Add("caterer");
        DinerState diner = FirstDiner();
        Beside(diner);
        int checkedDishes = 0;

        foreach (RecipeInfo recipe in game.Services.Catalog.Recipes.Where(recipe => game.Services.Catalog.Items[recipe.Output].Kind == ItemKind.Food))
        {
            if (game.Services.Stand.Cost(game.Context, recipe.Output) is not { } cost)
            {
                continue;
            }

            diner.Dish = recipe.Output;
            diner.Eating = 0;
            Supper.Tips = 0;
            player.Inventory.Add(game.Services.Catalog.Items[recipe.Output]);
            int money = game.World.Money;
            game.Send(player, CommandKind.Interact, Seat(diner));

            diner.Waiting.ShouldBeFalse(recipe.Output);
            (game.World.Money - money).ShouldBeLessThanOrEqualTo(cost, recipe.Output);
            checkedDishes++;
        }

        checkedDishes.ShouldBeGreaterThan(2);
    }

    /// <summary>A night's tips stop when the jar is full, though dishes are still paid for.</summary>
    [Test]
    public void TheTipJarHasAnEnd()
    {
        DinerState diner = FirstDiner();
        Beside(diner);
        player.Inventory.Add(game.Services.Catalog.Items["salad"], 30);

        for (int round = 0; round < 9; round++)
        {
            diner.Eating = 0;
            game.Send(player, CommandKind.Interact, Seat(diner));
        }

        Supper.Tips.ShouldBe(120);
        Supper.Takings.ShouldBe(9 * 90);
    }

    /// <summary>Villagers leave their plans to sit down, are friendlier for being served and go home after.</summary>
    [Test]
    public void NeighborsDine()
    {
        DinerState diner = FirstDiner();
        diner.Villager.ShouldNotBeNull();
        VillagerState villager = game.State.Villagers[diner.Villager!];
        villager.Map.ShouldBe("tavern_room");
        game.Run(2);
        villager.Map.ShouldBe("tavern_room");

        Beside(diner);
        player.Inventory.Add(game.Services.Catalog.Items["salad"]);
        int points = player.Relationship(villager.Id).Points;
        game.Send(player, CommandKind.Interact, Seat(diner));

        player.Relationship(villager.Id).Points.ShouldBeGreaterThanOrEqualTo(points + 30);
        player.Conversation.ShouldBeNull();
        villager.Memories.Last().ShouldContain("Spring Salad");

        game.Run(4.5f);
        villager.Map.ShouldBe("settlement");
        Supper.Dined.ShouldContain(villager.Id);
    }

    /// <summary>Once everyone has been and gone the service ends, and a full one with nobody missed counts.</summary>
    [Test]
    public void AFullHouseFedEndsTheNight()
    {
        player.Inventory.Add(game.Services.Catalog.Items["salad"], 10);
        Ring();

        for (int step = 0; step < 600 && Supper.Running; step++)
        {
            game.Run(0.5f);

            foreach (DinerState diner in Supper.Diners.Where(diner => diner.Waiting).ToList())
            {
                Beside(diner);
                game.Send(player, CommandKind.Interact, Seat(diner));
            }
        }

        Supper.Running.ShouldBeFalse();
        Supper.Served.ShouldBe(6);
        Supper.Missed.ShouldBe(0);
        game.World.Total("supper_flawless").ShouldBe(1);
        game.World.Achievements.ShouldContain("supper_flawless");
        game.State.Villagers["juniper"].Map.ShouldBe("settlement");
        game.State.Villagers.Values.ShouldAllBe(villager => villager.Map != "tavern_room");
    }

    /// <summary>The day's end clears the tables, keeping what was earned.</summary>
    [Test]
    public void TheDayEndsTheService()
    {
        DinerState diner = FirstDiner();
        Beside(diner);
        player.Inventory.Add(game.Services.Catalog.Items["salad"]);
        game.Send(player, CommandKind.Interact, Seat(diner));
        int money = game.World.Money;

        game.Send(player, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);

        Supper.Running.ShouldBeFalse();
        Supper.Diners.ShouldBeEmpty();
        game.World.Money.ShouldBeGreaterThanOrEqualTo(money - 500);
        game.State.Villagers.Values.ShouldAllBe(villager => villager.Map != "tavern_room");
    }

    /// <summary>With nobody in the room the service holds still, and carries on when somebody is back.</summary>
    [Test]
    public void AnEmptyRoomHoldsTheServiceStill()
    {
        DinerState diner = FirstDiner();
        game.Stand(player, Door);
        game.Run(60);

        Supper.Running.ShouldBeTrue();
        Supper.Diners.ShouldHaveSingleItem().ShouldBe(diner);
        Supper.Arrived.ShouldBe(1);

        Beside(diner);
        game.Run(12);

        Supper.Arrived.ShouldBeGreaterThan(1);
        Supper.Running.ShouldBeTrue();
    }

    /// <summary>A neighbor at a game with another farmer is not sat down to supper out of it.</summary>
    [Test]
    public void ANeighborAtPlayIsNotSeated()
    {
        Open("Ada", "Bo");
        PlayerState friend = game.State.Players.Values.Last();
        Cell table = new(30, 30);
        game.Clear(game.Farm, table);
        game.Farm.Objects[game.Farm.Index(table)] = new MapObject { Kind = ObjectKind.Placed, Item = "game_table", Health = 1 };
        game.Stand(friend, new Cell(table.X - 1, table.Y));
        VillagerState rowan = game.State.Villagers["rowan"];
        (rowan.Map, rowan.X, rowan.Y) = ("settlement", friend.X, friend.Y + 1);
        game.Services.Social.Talk(game.Context, friend, "rowan");
        game.Send(friend, CommandKind.Challenge, text: "rowan");

        DinerState diner = FirstDiner();

        diner.Villager.ShouldBeNull();
        rowan.Map.ShouldBe("settlement");
        game.State.Matches.ShouldHaveSingleItem().Neighbor.ShouldBe("rowan");
    }

    /// <summary>The door leads to the tables while a service is on, and to the counter otherwise.</summary>
    [Test]
    public void FriendsComeInAtTheDoor()
    {
        Open("Ada", "Bo");
        PlayerState friend = game.State.Players.Values.Last();
        Cell door = game.Farm.Buildings.Single(building => building.Id == "tavern").Door;
        game.Stand(friend, Door);

        game.Send(friend, CommandKind.Interact, door);
        friend.Map.ShouldBe("settlement");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "juniper");

        Ring();
        game.Send(friend, CommandKind.Interact, door);
        friend.Map.ShouldBe("tavern_room");
    }

    /// <summary>More hands in the room bring more diners, and one who leaves takes theirs along.</summary>
    [Test]
    public void TheCrowdFollowsTheHands()
    {
        Open("A", "B", "C", "D", "E", "F", "G", "H");
        Ring();

        foreach (PlayerState other in game.Context.Active)
        {
            game.Stand(other, new Cell(9, 11), "tavern_room");
        }

        game.Run(0.1f);
        Supper.Covers.ShouldBe(6 + (7 * 3));

        game.Run(40);
        Supper.Diners.Count.ShouldBe(10);
        Supper.Diners.Select(diner => diner.Seat).ShouldBeUnique();

        foreach (PlayerState other in game.Context.Active.Skip(1).ToList())
        {
            game.Simulation.Leave(other.Id);
        }

        game.Run(0.1f);
        Supper.Running.ShouldBeTrue();
        Supper.Covers.ShouldBe(Math.Max(Supper.Arrived, 6));
    }

    /// <summary>Renown brings a board, then a hat and a recipe, and each is handed over once.</summary>
    [Test]
    public void RenownEarnsRewards()
    {
        player.Inventory.Add(game.Services.Catalog.Items["salad"], 4);
        DinerState diner = FirstDiner();
        Beside(diner);

        game.World.Count("supper_renown", 19);
        Serve(diner);
        player.Inventory.CountOf("supper_board").ShouldBe(1);
        game.Services.Supper.Rank(game.Context).ShouldBe(2);
        player.Inventory.CountOf("maitre_cap").ShouldBe(0);

        game.Stand(player, new Cell(3, 3), "tavern_room");
        player.Inventory.Add(game.Services.Catalog.Items["wheat"], 4);
        player.Inventory.Add(game.Services.Catalog.Items["wild_mushroom"], 4);
        player.Inventory.Add(game.Services.Catalog.Items["egg"], 2);
        game.Send(player, CommandKind.Craft, text: "hearth_pie");
        player.Inventory.CountOf("hearth_pie").ShouldBe(0);

        game.World.Count("supper_renown", 59 - game.World.Total("supper_renown"));
        Beside(diner);
        Serve(diner);
        player.Inventory.CountOf("maitre_cap").ShouldBe(1);
        Serve(diner);
        player.Inventory.CountOf("maitre_cap").ShouldBe(1);

        game.Stand(player, new Cell(2, 3), "tavern_room");
        game.Send(player, CommandKind.Craft, text: "hearth_pie");
        player.Inventory.CountOf("hearth_pie").ShouldBeGreaterThan(0);
    }

    /// <summary>The board holds only what the settlement can come by.</summary>
    [Test]
    public void TheBoardAsksOnlyForWhatCanBeMade()
    {
        player.Inventory = [.. Enumerable.Repeat<ItemStack?>(null, 36)];
        IReadOnlyList<string> bare = game.Services.Supper.Choices(game.Context, false);
        bare.ShouldContain("mushroom_soup");
        bare.ShouldNotContain("salad");
        bare.ShouldNotContain("pumpkin_pie");
        bare.ShouldNotContain("hearth_pie");

        player.Inventory.Add(game.Services.Catalog.Items["parsnip"]);
        game.Services.Supper.Choices(game.Context, false).ShouldContain("salad");

        Supper.MenuDay = 0;
        game.Run(0.1f);
        Supper.Menu.ShouldNotBeEmpty();
        Supper.Menu.ShouldBeSubsetOf(game.Services.Supper.Choices(game.Context, false));
    }

    /// <summary>Nothing is swung or set down among the tables.</summary>
    [Test]
    public void NothingIsPlacedInTheRoom()
    {
        game.Stand(player, new Cell(9, 11), "tavern_room");
        game.Hold(player, "chest");
        game.Use(player, new Cell(10, 11));

        Room.ObjectAt(new Cell(10, 11)).ShouldBeNull();
        player.Inventory.CountOf("chest").ShouldBe(1);
    }

    /// <summary>A save from before the supper gains the dining room.</summary>
    [Test]
    public void OlderSavesGetTheRoom()
    {
        game.State.Maps.Remove("tavern_room");
        game.Services.Upgrade.Apply(game.State);

        Room.Places.ShouldContainKey("seat_11");
        Room.Warps.ShouldAllBe(warp => warp.To == Door);
    }

    /// <summary>A larder that was bare in the morning and has since been stocked lets the supper open.</summary>
    [Test]
    public void ALateStockedLarderOpens()
    {
        Supper.Menu = [];
        Supper.MenuDay = game.World.Day;

        game.Services.Supper.Refusal(game.Context, player).ShouldBeNull();
        Ring();

        Supper.Running.ShouldBeTrue();
        Supper.Menu.ShouldNotBeEmpty();
    }

    /// <summary>What the supper earns is never left on the floor for want of room, and comes with a later dish.</summary>
    [Test]
    public void RewardsWaitForRoom()
    {
        DinerState diner = FirstDiner();
        Beside(diner);
        game.World.Count("supper_renown", 59);
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => new ItemStack { Item = "wood", Count = 1 })];
        player.Inventory[0] = new ItemStack { Item = "salad", Count = 3 };

        Serve(diner);

        game.State.Drops.ShouldBeEmpty();
        player.Honors.ShouldNotContain("maitre_cap");
        game.World.Total("supper_gift_supper_board").ShouldBe(0);

        player.Inventory[1] = null;
        player.Inventory[2] = null;
        Serve(diner);

        player.Inventory.CountOf("supper_board").ShouldBe(1);
        player.Inventory.CountOf("maitre_cap").ShouldBe(1);
    }

    /// <summary>A tile no farmer could reach, as another machine might send, is no seat.</summary>
    [Test]
    public void AnAbsurdTileIsNoSeat()
    {
        DinerState diner = FirstDiner();
        Beside(diner);
        Cell seat = Seat(diner);

        Should.NotThrow(() => game.Send(player, CommandKind.Interact, new Cell(unchecked(seat.X + int.MinValue), seat.Y)));
        Should.NotThrow(() => game.Send(player, CommandKind.Interact, new Cell(seat.X, unchecked(seat.Y + int.MinValue))));
    }

    /// <summary>A neighbor at table is only served: they cannot be drawn into a talk and asked away.</summary>
    [Test]
    public void ADinerIsNotTalkedAwayFromTheTable()
    {
        DinerState diner = FirstDiner();
        diner.Villager.ShouldNotBeNull();
        Beside(diner);
        // Near enough to talk to someone, though too far to set a plate down.
        player.Y = Seat(diner).Y + 2.9f;

        game.Send(player, CommandKind.Interact, Seat(diner));

        player.Conversation.ShouldBeNull();
    }

    private void Open(params string[] names)
    {
        game = new TestGame(7, names);
        player = game.Player;
        game.Arrive("rowan", "juniper");
        game.World.Projects.Add("well");
        game.World.Money = 5000;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 160);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 80);
        game.Send(player, CommandKind.Build, text: "tavern");
        game.World.Projects.ShouldContain("tavern");
        game.State.Phase = DayPhase.Evening;
        game.State.Enemies.Clear();
        Supper.MenuDay = game.World.Day;
        Supper.Menu = ["salad"];
        game.Stand(player, Door);
        game.Context.Events.Clear();
    }

    private void Ring()
        => game.Send(player, CommandKind.Supper);

    private DinerState FirstDiner()
    {
        Ring();
        game.Run(3.5f);
        return Supper.Diners.ShouldHaveSingleItem();
    }

    private Cell Seat(DinerState diner)
        => Room.Places["seat_" + diner.Seat];

    private void Beside(DinerState diner)
        => game.Stand(player, new Cell(Seat(diner).X, Seat(diner).Y + 1), "tavern_room");

    private void Serve(DinerState diner)
    {
        diner.Eating = 0;
        game.Send(player, CommandKind.Interact, Seat(diner));
    }
}
