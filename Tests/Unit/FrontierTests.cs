namespace Markwardt.TownSim;

/// <summary>Tests of prey, the causeway to the coast, the animal buildings and the newest neighbors.</summary>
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

    /// <summary>Only monsters that live somewhere the players can get to are prey.</summary>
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

    /// <summary>The fisher helps clear the causeway, which opens the coast and its fishing.</summary>
    [Test]
    public void TheCausewayOpensTheCoast()
    {
        MapState river = game.State.MapOf("river")!;
        river.IsBlocked(TestAt.Edge("river", 46, 10)).ShouldBeTrue();
        river.IsBlocked(TestAt.Edge("river", 46, 11)).ShouldBeTrue();
        game.Stand(player, TestAt.Edge("river", 45, 10), "river");

        game.Send(player, CommandKind.Interact, TestAt.Edge("river", 46, 10));
        game.Messages.ShouldContain("Washed-out Causeway. You will need a fisher for this.");
        game.Services.Director.Encounter(game.Context, "forage", "coast", 1, "x").ShouldBe("The coast is still cut off.");

        game.Arrive("finn");
        game.World.Money = 1000;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 60 };
        player.Inventory[21] = new ItemStack { Item = "stone", Count = 30 };
        player.Inventory[22] = new ItemStack { Item = "copper_bar", Count = 2 };
        game.Send(player, CommandKind.Interact, TestAt.Edge("river", 46, 10));

        game.World.Cleared.ShouldContain("causeway");
        game.World.Money.ShouldBe(700);
        river.IsBlocked(TestAt.Edge("river", 46, 10)).ShouldBeFalse();
        river.IsBlocked(TestAt.Edge("river", 46, 11)).ShouldBeFalse();
        game.Services.Director.Encounter(game.Context, "forage", "coast", 1, "x").ShouldBe("It happened.");

        game.State.Enemies.Clear();
        game.Walk(player, 1, 0);

        for (int step = 0; step < 600 && game.State.AreaOf(player) != "coast"; step++)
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
        game.World.Projects.ShouldNotContain("coop");

        game.Arrive("hazel");
        game.Send(player, CommandKind.Build, text: "barn");
        game.World.Projects.ShouldNotContain("barn");

        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 52, 43))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 60, 44))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        game.Send(player, CommandKind.Build, text: "coop");
        game.Send(player, CommandKind.Build, text: "barn");

        game.Farm.Buildings.ShouldContain(building => building.Id == "coop");
        game.Farm.Buildings.ShouldContain(building => building.Id == "barn");
        game.Farm.ObjectAt(TestAt.Of("settlement", 52, 43))!.Item.ShouldBe("rock");
        game.Farm.ObjectAt(TestAt.Of("settlement", 60, 44))!.Item.ShouldBe("chest");
        game.Farm.Buildings.ShouldNotContain(building => building.Covers(TestAt.Of("settlement", 52, 43)) || building.Covers(TestAt.Of("settlement", 60, 44)));
    }

    /// <summary>The rancher comes after the seed merchant, the tinker after the smith.</summary>
    [Test]
    public void TheNewestNeighborsHaveTheirConditions()
    {
        Eligible("hazel", false);
        Eligible("tamsin", false);

        game.Arrive("marigold", "bram");
        Eligible("hazel", true);
        Eligible("tamsin", true);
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
}
