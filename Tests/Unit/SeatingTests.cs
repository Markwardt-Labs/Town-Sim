namespace Markwardt.TownSim;

/// <summary>Tests of sitting down, shaking trees, the numbers that blows and meals send up, and the tally of a day.</summary>
internal sealed class SeatingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell seat = TestAt.Of("settlement", 30, 30);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with a farmer beside an empty patch.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        game.Clear(game.Farm, seat);
        game.Stand(player, new Cell(seat.X, seat.Y + 1));
    }

    /// <summary>Every kind of seat can be sat on, and walking gets the sitter up where they stood.</summary>
    [Test]
    public void AFarmerSitsAndGetsUpAgain()
    {
        foreach (string item in (string[])["bench", "armchair", "picnic_blanket", "rocking_chair", "log_stool", "deck_chair", "garden_swing", "hammock"])
        {
            item.IsSeat.ShouldBeTrue(item);
            Place(item);
            (float x, float y) = (player.X, player.Y);
            game.Send(player, CommandKind.Interact, seat);

            player.Activity.ShouldBe(PlayerActivity.Sitting, item);
            player.Seat.ShouldBe(seat);
            (player.X, player.Y).ShouldBe((x, y));

            game.Walk(player, 0, 1);
            player.Activity.ShouldBe(PlayerActivity.Idle, item);
            player.Seat.ShouldBeNull();
            game.Walk(player, 0, 0);
            game.Stand(player, new Cell(seat.X, seat.Y + 1));
        }
    }

    /// <summary>Using a tool or interacting while sitting only gets the farmer up, and so does the seat being taken away.</summary>
    [Test]
    public void AnyActionGetsTheSitterUp()
    {
        Place("bench");

        foreach (CommandKind kind in (CommandKind[])[CommandKind.Use, CommandKind.Interact])
        {
            game.Send(player, CommandKind.Interact, seat);
            game.Send(player, kind, seat);
            player.Activity.ShouldBe(PlayerActivity.Idle);
            game.Farm.ObjectAt(seat).ShouldNotBeNull();
        }

        game.Send(player, CommandKind.Interact, seat);
        game.Farm.Objects.Remove(game.Farm.Index(seat));
        game.Run(0.2f);
        player.Activity.ShouldBe(PlayerActivity.Idle);

        Place("bench");
        game.Send(player, CommandKind.Interact, seat);
        game.Stand(player, TestAt.Of("settlement", 10, 30));
        game.Run(0.2f);
        player.Activity.ShouldBe(PlayerActivity.Idle);
    }

    /// <summary>A seat holds one farmer at a time.</summary>
    [Test]
    public void ASeatHoldsOne()
    {
        Place("armchair");
        PlayerState other = game.State.Players.Values.Last();
        game.Stand(other, new Cell(seat.X - 1, seat.Y));
        game.Send(player, CommandKind.Interact, seat);
        game.Send(other, CommandKind.Interact, seat);

        other.Activity.ShouldBe(PlayerActivity.Idle);
        game.Messages.ShouldContain("Somebody is sitting there.");
    }

    /// <summary>A sit of a few seconds rests a tired farmer once in each part of a day.</summary>
    [Test]
    public void ASitRestsOnceInEachPartOfTheDay()
    {
        Place("log_stool");
        player.Health = 50;
        game.Send(player, CommandKind.Interact, seat);
        game.Run(4);
        player.Health.ShouldBe(50);
        game.Run(2);
        player.Health.ShouldBe(60);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "mend" && happened.Value == 10);

        game.Run(10);
        game.Send(player, CommandKind.Use, seat);
        game.Send(player, CommandKind.Interact, seat);
        game.Run(10);
        player.Health.ShouldBe(60);

        game.State.Phase = DayPhase.Afternoon;
        game.Run(0.2f);
        player.Health.ShouldBe(70);
        player.Fullness.ShouldBe(player.MaxFullness);
    }

    /// <summary>A rested farmer uses up no rest, and a blow knocks a sitter out of their seat.</summary>
    [Test]
    public void AFullFarmerKeepsTheRestForLater()
    {
        Place("deck_chair");
        game.Send(player, CommandKind.Interact, seat);
        game.Run(8);
        player.Rested.ShouldBe(0);

        game.Services.Combat.Blast(game.Context, null, player.Map, player.X, player.Y, 2);
        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Context.Events.ShouldContain(happened => happened.Text == "harm" && happened.Value == player.MaxHealth - player.Health);
    }

    /// <summary>A blow tells how hard it landed, and a meal how much it gave back.</summary>
    [Test]
    public void BlowsAndMealsSendUpNumbers()
    {
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, seat);
        EnemyState slime = game.State.Enemies[^1];
        int health = slime.Health;
        game.Services.Combat.Wound(game.Context, player, slime, 7);

        slime.Health.ShouldBe(health - 7);
        game.Context.Events.ShouldContain(happened => happened.Text == "damage" && happened.Value == 7);

        player.Fullness = player.MaxFullness - 5;
        player.Inventory[11] = new ItemStack { Item = "bread", Count = 2 };
        game.Send(player, CommandKind.Eat, number: 11);
        game.Context.Events.ShouldContain(happened => happened.Text == "mend" && happened.Value == 5);
    }

    /// <summary>A tree drops something now and then when shaken, but only the first time each day.</summary>
    [Test]
    public void ATreeIsShakenOnceADay()
    {
        HashSet<string> fallen = [];

        for (int day = 0; day < 60; day++)
        {
            game.World.Day = day + 1;
            game.State.Drops.Clear();
            MapObject tree = new() { Kind = ObjectKind.Tree, Item = day % 2 == 0 ? "tree_oak" : "tree_pine", Health = 6 };
            game.Farm.Objects[game.Farm.Index(seat)] = tree;
            game.Send(player, CommandKind.Interact, seat);
            fallen.UnionWith(game.State.Drops.Select(drop => drop.Item));
            int count = game.State.Drops.Count;
            tree.Yield.ShouldBe(day + 1);
            game.Run(0.5f);
            game.Send(player, CommandKind.Interact, seat);
            game.State.Drops.Count.ShouldBeLessThanOrEqualTo(count);
            tree.Health.ShouldBe(6);
        }

        fallen.ShouldContain("sap");
        fallen.ShouldContain("acorn");
        fallen.ShouldContain("pinecone");
    }

    /// <summary>The tally lists what changed since the morning, and starts again once closed.</summary>
    [Test]
    public void TheTallyListsWhatTheDayDid()
    {
        IReadOnlyList<FarmTroubleInfo> troubles = game.Services.Catalog.FarmTroubles;
        DayTally tally = new(troubles);
        tally.Close().ShouldBeEmpty();
        tally.Watch(game.World);
        tally.Close().ShouldBeEmpty();

        game.World.Count("harvest", 3);
        game.World.Count("fish");
        game.World.Count("errands");
        game.World.Money += 1200;
        tally.Watch(game.World);

        tally.Close().Select(line => line.Text).ShouldBe(["+1,200g in the purse", "3 crops harvested", "1 fish landed", "1 neighbor helped"]);

        game.World.Money -= 40;
        tally.Watch(game.World);
        tally.Close().Select(line => line.Text).ShouldBe(["40g spent"]);

        game.World.Money += 500 - 40;
        game.World.Count("achievement_gold", 500);
        tally.Watch(game.World);
        tally.Close().Select(line => line.Text).ShouldBe(["40g spent", "+500g from achievements"]);

        // What a trouble did to the fields overnight is told the morning after, which nothing else on screen does.
        game.World.Count(troubles.First(trouble => trouble.Id == "crows").Total, 3);
        tally.Watch(game.World);
        tally.Close().Select(line => line.Text).ShouldBe(["Crows: 3 crops lost"]);

        game.World.Count(troubles.First(trouble => trouble.Id == "frost_snap").Total);
        game.World.Count(troubles.First(trouble => trouble.Id == "heat_wave").Total, 2);
        tally.Watch(game.World);
        tally.Close().Select(line => line.Text).ShouldBe(["Heat wave: 2 beds dried", "Frost snap: 1 crop set back"]);
    }

    private void Place(string item)
        => game.Farm.Objects[game.Farm.Index(seat)] = new MapObject { Kind = ObjectKind.Placed, Item = item, Health = 1 };
}
