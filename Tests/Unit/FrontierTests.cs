namespace Markwardt.TownSim;

/// <summary>Tests of bounties, the causeway to the coast, the animal buildings and the newest neighbors.</summary>
internal sealed class FrontierTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A bounty needs a resident, a real monster and room on the board.</summary>
    [Test]
    public void BountiesArePostedWithLimits()
    {
        IDirectorActions actions = game.Services.Director;
        actions.PostBounty(game.Context, "sable", "slime", 3, "x").ShouldBe("No such villager lives here.");
        game.Arrive("sable", "rowan", "marigold", "bram", "finn");
        actions.PostBounty(game.Context, "sable", "golem", 1, "x").ShouldStartWith("There is no bounty on that.");
        actions.PostBounty(game.Context, "sable", "dragon", 1, "x").ShouldStartWith("There is no bounty on that.");
        actions.PostBounty(game.Context, "sable", "slime", 99, "x").ShouldBe("Posted.");
        RequestState bounty = game.World.Requests.ShouldHaveSingleItem();
        bounty.Count.ShouldBe(8);
        bounty.Reward.ShouldBe(24 * 8 * 2);
        actions.PostBounty(game.Context, "sable", "slime", 1, "x").ShouldStartWith("The board is full");

        foreach (string villager in (string[])["rowan", "marigold", "bram"])
        {
            actions.PostBounty(game.Context, villager, "slime", 0, "x").ShouldBe("Posted.");
        }

        game.World.Requests[^1].Count.ShouldBe(1);
        game.World.Requests[^1].Reward.ShouldBe(100);
        actions.PostBounty(game.Context, "finn", "slime", 1, "x").ShouldStartWith("The board is full");
    }

    /// <summary>Bounties only name monsters that live somewhere the players can get to.</summary>
    [Test]
    public void PreyFollowsTheWaysOpened()
    {
        IReadOnlyList<string> Prey() => game.Services.Director.Prey(game.Context);

        Prey().ShouldBe(["slime"]);
        game.World.Cleared.Add("log");
        Prey().ShouldBe(["slime", "boar", "sporeling"], true);
        game.World.Cleared.Add("rockslide");
        Prey().ShouldContain("bat");
        Prey().ShouldNotContain("spider");
        game.World.Count("depth", 3);
        Prey().ShouldContain("spider");
        game.World.Cleared.UnionWith(["bramble", "causeway"]);
        Prey().ShouldBe(["slime", "boar", "sporeling", "bat", "spider", "wisp", "skeleton", "ghost", "crab"], true);
    }

    /// <summary>Felling the monsters fills a bounty, which is then claimed at the board without items.</summary>
    [Test]
    public void ABountyIsFilledAndClaimed()
    {
        game.Arrive("sable");
        game.Services.Director.PostBounty(game.Context, "sable", "slime", 2, "Slimes!");
        RequestState bounty = game.World.Requests[0];
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34));
        game.Stand(player, TestAt.Of("settlement", 13, 34));
        player.Facing = Direction.Right;

        game.Send(player, CommandKind.Fulfill, number: bounty.Id);
        game.Messages.ShouldContain("Still to fell: slime x2.");

        for (int number = 0; number < 3; number++)
        {
            Fell("slime");
        }

        Fell("bat");
        bounty.Progress.ShouldBe(2);
        game.Messages.Count(message => message == "A bounty is done. Claim it at the board.").ShouldBe(1);
        int money = game.World.Money;

        game.Send(player, CommandKind.Fulfill, number: bounty.Id);

        game.World.Requests.ShouldBeEmpty();
        game.World.Money.ShouldBe(money + bounty.Reward);
        game.World.Total("requests").ShouldBe(1);
        player.Relationship("sable").Points.ShouldBe(150);
        game.Messages.ShouldContain($"Ada claimed Sable's bounty ({bounty.Reward}g).");
        game.State.Villagers["sable"].Memories.ShouldContain("Day 1: Ada claimed my bounty on slimes.");
    }

    /// <summary>The authored story pins one bounty at a time for the warden.</summary>
    [Test]
    public void TheWardenPostsBounties()
    {
        game.Arrive("sable");
        game.World.Cleared.UnionWith(["rockslide", "log", "bramble", "causeway"]);
        HashSet<string> hunted = [];

        for (int day = 0; day < 200; day++)
        {
            game.Services.Scripted.PlanDay(game.Context);
            game.World.Requests.Count(request => request.Enemy is not null).ShouldBeLessThanOrEqualTo(1);

            foreach (RequestState bounty in game.World.Requests.Where(request => request.Enemy is not null))
            {
                hunted.Add(bounty.Enemy!);
            }

            game.World.Requests.Clear();
        }

        hunted.ShouldContain("crab");
        hunted.ShouldContain("skeleton");
        hunted.ShouldNotContain("golem");
    }

    /// <summary>Before the ways are opened no bounty names what lives beyond them.</summary>
    [Test]
    public void BountiesStayWithinReach()
    {
        game.Arrive("sable");
        game.World.Cleared.Add("log");

        for (int day = 0; day < 200; day++)
        {
            game.Services.Scripted.PlanDay(game.Context);

            foreach (RequestState bounty in game.World.Requests.Where(request => request.Enemy is not null))
            {
                bounty.Enemy.ShouldBeOneOf("slime", "boar", "sporeling");
            }

            game.World.Requests.Clear();
        }
    }

    /// <summary>The fisher helps clear the causeway, which opens the coast and its fishing.</summary>
    [Test]
    public void TheCausewayOpensTheCoast()
    {
        MapState river = game.State.MapOf("river")!;
        river.IsBlocked(TestAt.Of("river", 46, 10)).ShouldBeTrue();
        river.IsBlocked(TestAt.Of("river", 46, 11)).ShouldBeTrue();
        game.Stand(player, TestAt.Of("river", 45, 10), "river");

        game.Send(player, CommandKind.Interact, TestAt.Of("river", 46, 10));
        game.Messages.ShouldContain("Washed-out Causeway. You will need a fisher for this.");
        game.Services.Director.Encounter(game.Context, "forage", "coast", 1, "x").ShouldBe("The coast is still cut off.");

        game.Arrive("finn");
        game.Services.Settlement.Goals(game.Context).ShouldContain(goal => goal.StartsWith("Deal with the washed-out causeway", StringComparison.Ordinal));
        game.World.Money = 1000;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 60 };
        player.Inventory[21] = new ItemStack { Item = "stone", Count = 30 };
        player.Inventory[22] = new ItemStack { Item = "copper_bar", Count = 2 };
        game.Send(player, CommandKind.Interact, TestAt.Of("river", 46, 10));

        game.World.Cleared.ShouldContain("causeway");
        game.World.Money.ShouldBe(700);
        river.IsBlocked(TestAt.Of("river", 46, 10)).ShouldBeFalse();
        river.IsBlocked(TestAt.Of("river", 46, 11)).ShouldBeFalse();
        game.Services.Director.Encounter(game.Context, "forage", "coast", 1, "x").ShouldBe("It happened.");

        game.State.Enemies.Clear();
        game.Walk(player, 1, 0);

        for (int step = 0; step < 100 && game.State.AreaOf(player) != "coast"; step++)
        {
            game.Run(0.1f);
        }

        game.Walk(player, 0, 0);
        game.State.AreaOf(player).ShouldBe("coast");

        game.State.MapOf("coast")!.GroundAt(TestAt.Of("coast", 10, 22)).ShouldBe(Ground.Water);
        game.State.Enemies.Clear();
        game.Stand(player, TestAt.Of("coast", 10, 21), "coast");
        player.Activity = PlayerActivity.Casting;
        player.ActivitySeconds = 0;
        game.Services.Fishing.Update(game.Context, player, 0.1f);
        game.Services.Catalog.Fish.First(fish => fish.Id == player.Hooked).Waters.ShouldContain("coast");
    }

    /// <summary>The coop and barn wait for the rancher, and clear their yard when built.</summary>
    [Test]
    public void AnimalBuildingsNeedTheRancher()
    {
        game.Arrive("rowan");
        game.World.Money = 100_000;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 500 };
        player.Inventory[21] = new ItemStack { Item = "stone", Count = 500 };

        game.Send(player, CommandKind.Build, text: "coop");
        game.Messages.ShouldContain("That has to wait for a rancher.");

        game.Arrive("hazel");
        game.Send(player, CommandKind.Build, text: "barn");
        game.Messages.ShouldContain("Build the coop first.");

        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 52, 43))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 60, 44))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        game.Send(player, CommandKind.Build, text: "coop");
        game.Send(player, CommandKind.Build, text: "barn");

        game.Farm.Buildings.ShouldContain(building => building.Id == "coop");
        game.Farm.Buildings.ShouldContain(building => building.Id == "barn");
        game.Farm.ObjectAt(TestAt.Of("settlement", 52, 43)).ShouldBeNull();
        game.Farm.ObjectAt(TestAt.Of("settlement", 60, 44))!.Item.ShouldBe("chest");
    }

    /// <summary>The rancher comes after the seed merchant and harvests, the tinker after the smith and bars.</summary>
    [Test]
    public void TheNewestNeighborsHaveTheirConditions()
    {
        game.World.Count("harvest", 12);
        game.World.Count("bars", 3);
        Eligible("hazel", false);
        Eligible("tamsin", false);

        game.Arrive("marigold", "bram");
        Eligible("hazel", true);
        Eligible("tamsin", true);

        game.World.Count("harvest", -1);
        game.World.Count("bars", -1);
        Eligible("hazel", false);
        Eligible("tamsin", false);
    }

    /// <summary>The new neighbors' lessons and wares can be had once they live here.</summary>
    [Test]
    public void TheNewNeighborsTrade()
    {
        game.World.Money = 1000;
        game.Arrive("hazel", "tamsin");
        game.Send(player, CommandKind.Buy, target: "hazel", text: "hay");
        game.Send(player, CommandKind.Buy, target: "tamsin", text: "coal");
        player.Inventory.CountOf("hay").ShouldBe(1);
        player.Inventory.CountOf("coal").ShouldBe(1);

        player.Inventory[20] = new ItemStack { Item = "fiber", Count = 5 };
        game.Send(player, CommandKind.Craft, text: "hay");
        player.Inventory.CountOf("hay").ShouldBe(4);

        game.Services.Social.Give(game.Context, player, "hazel").ShouldBeFalse();
        game.Hold(player, "hay");
        game.Services.Social.Give(game.Context, player, "hazel").ShouldBeFalse("supplies are no present");
        game.Hold(player, "cherry_sapling");
        game.Services.Social.Give(game.Context, player, "hazel").ShouldBeFalse();
    }

    private void Eligible(string villager, bool expected)
        => game.Services.Settlement.IsEligible(game.Context, villager).ShouldBe(expected, villager);

    private void Fell(string kind)
    {
        game.State.Enemies.Clear();
        game.Services.Combat.Spawn(game.Context, kind, game.Farm, TestAt.Of("settlement", 14, 34));
        EnemyState enemy = game.State.Enemies[0];
        enemy.X = player.X + 1;
        enemy.Y = player.Y;
        game.Services.Combat.Strike(game.Context, player, 999);
    }
}
