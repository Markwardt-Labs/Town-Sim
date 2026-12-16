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

    /// <summary>The carpenter comes for wood and the seed merchant for a harvest.</summary>
    [Test]
    public void TheFirstNeighborsComeForWoodAndCrops()
    {
        Eligible("rowan", false);
        game.World.Count("wood", 19);
        Eligible("rowan", false);
        game.World.Count("wood");
        Eligible("rowan", true);

        game.World.Count("harvest", 3);
        Eligible("marigold", false);
        game.World.Count("harvest");
        Eligible("marigold", true);
    }

    /// <summary>The smith needs the carpenter and stone.</summary>
    [Test]
    public void TheSmithFollowsTheCarpenter()
    {
        game.World.Count("stone", 40);
        Eligible("bram", false);
        game.Arrive("rowan");
        Eligible("bram", true);
    }

    /// <summary>The warden, fisher and herbalist wait for ways to be opened.</summary>
    [Test]
    public void SomeWaitForOpenedAreas()
    {
        Eligible("sable", false);
        Eligible("finn", false);
        game.World.Count("forage", 8);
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
        game.World.Projects.Add("well");
        Eligible("juniper", false);
        game.Arrive("rowan", "marigold", "bram", "sable");
        Eligible("juniper", true);

        game.World.Count("depth", 4);
        Eligible("cassius", false);
        game.World.Count("depth");
        Eligible("cassius", true);
        Eligible("nobody-id-that-is-not-listed", false);
    }

    /// <summary>A villager arrives the day after they could, one a day, with a tent and a letter.</summary>
    [Test]
    public void OneVillagerArrivesADay()
    {
        game.World.Count("wood", 20);
        game.World.Count("harvest", 4);

        game.Sleep();
        game.State.Villagers.Values.ShouldNotContain(villager => villager.Arrived);
        game.Sleep();
        game.State.Villagers["rowan"].Arrived.ShouldBeTrue();
        game.State.Villagers["marigold"].Arrived.ShouldBeFalse();
        game.Farm.Buildings.ShouldContain(building => building.Sprite == "house_rowan_0");
        game.World.Letters.ShouldContain(letter => letter.From == "Rowan");
        game.Messages.ShouldContain(message => message.Contains("has moved to"));

        game.Sleep();
        game.State.Villagers["marigold"].Arrived.ShouldBeTrue();

        game.Services.Settlement.Welcome(game.Context, "rowan").ShouldBeFalse();
        game.Services.Settlement.Welcome(game.Context, "finn").ShouldBeFalse();
        game.Services.Settlement.Welcome(game.Context, "nobody").ShouldBeFalse();
    }

    /// <summary>Clearing an obstacle needs its helper and the materials of everyone playing.</summary>
    [Test]
    public void ObstaclesAreClearedTogether()
    {
        Cell bridge = TestAt.Of("settlement", 31, 46);
        game.Stand(player, TestAt.Of("settlement", 31, 45));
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

    /// <summary>Projects need a carpenter, materials, money and what comes before them.</summary>
    [Test]
    public void ProjectsAreBuiltInOrder()
    {
        Supply();
        game.Send(player, CommandKind.Build, text: "well");
        game.World.Projects.ShouldBeEmpty();

        game.Arrive("rowan");
        game.World.Money = 10;
        game.Send(player, CommandKind.Build, text: "well");
        game.Messages.ShouldContain("You need stone x60, wood x20, 600g.");

        game.World.Money = 100000;
        game.Send(player, CommandKind.Build, text: "tavern");
        game.Messages.ShouldContain("Build the village well first.");

        foreach (string project in (string[])["well", "tavern", "market", "home_1", "home_2", "home_3"])
        {
            Supply();
            game.Send(player, CommandKind.Build, text: project);
            game.World.Projects.ShouldContain(project);
        }

        int money = game.World.Money;
        game.Send(player, CommandKind.Build, text: "well");
        game.Send(player, CommandKind.Build, text: "castle");
        game.World.Money.ShouldBe(money);
        game.World.HomeTier.ShouldBe(3);
        Village.Select(building => building.Id).ShouldBe(["home", "well", "tavern", "market35", "market38"], true);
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
        game.World.Tier = 4;
        game.World.Day += 3;
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 10))] = new MapObject { Kind = ObjectKind.Scenery, Item = "aether_lamp" };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 6))] = new MapObject { Kind = ObjectKind.Scenery, Item = "aether_lamp" };

        game.Services.Settlement.Grow(game.Context);

        game.State.Villagers["tamsin"].HomeTier.ShouldBe(3);
        game.Farm.Objects.Values.Count(found => found.Item == "aether_lamp").ShouldBe(2);
    }

    /// <summary>The settlement grows from camp to town, with homes growing a couple of days behind.</summary>
    [Test]
    public void TiersFollowWhatHasBeenAchieved()
    {
        game.World.Tier.ShouldBe(1);
        game.World.HomeTier = 1;
        game.Arrive("rowan", "marigold");
        game.Services.Settlement.Grow(game.Context);
        game.World.Tier.ShouldBe(2);
        game.State.Villagers["rowan"].HomeTier.ShouldBe(0, "a newcomer stays in a tent at first");

        game.World.Day += 2;
        game.Services.Settlement.Grow(game.Context);
        game.State.Villagers["rowan"].HomeTier.ShouldBe(1);
        game.Farm.Buildings.ShouldContain(building => building.Sprite == "house_rowan_1");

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

    /// <summary>Building the cabin moves the home into a bigger room with its chest and what is in it.</summary>
    [Test]
    public void AHomeUpgradeKeepsWhatWasPutThere()
    {
        game.Arrive("rowan");
        MapState home = game.State.Maps["home"];
        MapObject starter = home.Objects.Values.Single(found => found.Contents is not null);
        starter.Contents![0] = new ItemStack { Item = "wood", Count = 9 };
        MapObject second = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "stone", Count = 4 }] };
        home.Objects[home.Index(new Cell(4, 4))] = second;
        home.Objects[home.Index(new Cell(5, 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        game.Stand(player, new Cell(3, 3), "home");
        Supply();

        game.Send(player, CommandKind.Build, text: "home_1");

        MapState fresh = game.State.Maps["home"];
        fresh.Width.ShouldBe(12);
        List<MapObject> chests = [.. fresh.Objects.Values.Where(found => found.Item == "chest")];
        chests.Count.ShouldBe(2);
        chests.Sum(chest => chest.Contents!.CountOf("wood")).ShouldBe(9);
        chests.Sum(chest => chest.Contents!.CountOf("stone")).ShouldBe(4);
        fresh.Objects.Values.ShouldContain(found => found.Item == "torch", "a thing where furniture now stands moves aside");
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
            game.Send(player, CommandKind.Build, text: project);
            game.State.Maps["home"].Objects.Values.Count(found => found.Item == "chest").ShouldBe(1, project);
        }
    }

    /// <summary>A villager's house that grows while someone is inside puts them, and what was placed there, outside.</summary>
    [Test]
    public void AHouseThatGrowsPutsVisitorsAndTheirThingsOutside()
    {
        game.Arrive("rowan", "marigold");
        game.World.Day += 2;
        game.Stand(player, new Cell(4, 4), "house_rowan");
        MapState inside = game.State.Maps["house_rowan"];
        inside.Objects[inside.Index(new Cell(3, 4))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 6 }] };
        game.World.HomeTier = 1;

        game.Services.Settlement.Grow(game.Context);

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
        game.State.Villagers["rowan"].ArrivalDay = -5;
        game.World.HomeTier = 1;
        game.Arrive("marigold");
        game.Farm.Objects[game.Farm.Index(site)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "coal", Count = 2 }] };

        game.Sleep();

        game.Farm.BuildingAt(site).ShouldNotBeNull();
        (int index, MapObject chest) = Standing.Single(pair => pair.Value.Item == "chest");
        game.Farm.BuildingAt(game.Farm.CellAt(index)).ShouldBeNull();
        chest.Contents!.CountOf("coal").ShouldBe(2);
    }

    /// <summary>Goals name the next newcomer, what blocks the way and the next project.</summary>
    [Test]
    public void GoalsPointTheWay()
    {
        IReadOnlyList<string> first = game.Services.Settlement.Goals(game.Context);
        first.Count.ShouldBe(3);
        first[0].ShouldStartWith("Carpenter:");

        game.World.Count("wood", 20);
        game.Services.Settlement.Goals(game.Context)[0].ShouldBe("A carpenter is on the way.");

        game.Arrive("rowan");
        IReadOnlyList<string> later = game.Services.Settlement.Goals(game.Context);
        later.ShouldContain(goal => goal.StartsWith("Deal with the broken bridge", StringComparison.Ordinal));
        later.ShouldContain(goal => goal.StartsWith("Build the cabin", StringComparison.Ordinal));
    }

    /// <summary>What lies on the floor of a house that is built up is carried out to the door.</summary>
    [Test]
    public void WhatLiesInAVacatedHouseComesOutside()
    {
        game.Arrive("rowan");
        game.World.Tier = 2;
        game.World.Day += 5;
        game.Services.Actions.Map(game.Context, "house_rowan");
        game.Context.Drop("wood", 3, "house_rowan", 4.5f, 4.5f);

        game.Services.Settlement.Grow(game.Context);

        game.State.Maps.ContainsKey("house_rowan").ShouldBeFalse();
        DropState drop = game.State.Drops.Single(found => found.Item == "wood");
        game.State.AreaOf(drop).ShouldBe("settlement");
        drop.Count.ShouldBe(3);
        game.Farm.IsBlocked(new Cell((int)drop.X, (int)drop.Y)).ShouldBeFalse();
    }

    private void Eligible(string villager, bool expected)
        => game.Services.Settlement.IsEligible(game.Context, villager).ShouldBe(expected, villager);

    private void Supply()
    {
        foreach ((string item, int count) in (ReadOnlySpan<(string, int)>)[("wood", 300), ("stone", 200), ("iron_bar", 5), ("gold_bar", 5)])
        {
            player.Inventory.Remove(item, player.Inventory.CountOf(item));
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }
    }

    /// <summary>A sapling somebody sowed gives its seed back when a building goes up over it; a wild one does not.</summary>
    [Test]
    public void BuildingOverASownSaplingGivesTheSeedBack()
    {
        game.Arrive("rowan", "hazel");
        game.World.Money = 100_000;
        game.Player.Inventory[20] = new ItemStack { Item = "wood", Count = 999 };
        game.Player.Inventory[21] = new ItemStack { Item = "stone", Count = 999 };
        MapState farm = game.Farm;
        farm.Objects[farm.Index(TestAt.Of("settlement", 52, 40))] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Yield = 2 };
        farm.Objects[farm.Index(TestAt.Of("settlement", 55, 44))] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Yield = 1 };
        farm.Objects[farm.Index(TestAt.Of("settlement", 57, 44))] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1 };
        game.State.Drops.Clear();

        game.Send(game.Player, CommandKind.Build, text: "coop");

        game.World.Projects.ShouldContain("coop");
        game.State.Drops.Select(drop => drop.Item).Order().ShouldBe(["acorn", "pinecone"]);
    }

    private void BuildEverything()
    {
        game.Arrive("rowan", "marigold", "bram", "sable", "finn", "elowen", "juniper", "cassius", "hazel", "tamsin", "wren", "orrin", "samira", "ione", "lark", "odile", "teasel", "halvard", "yarrow", "pell");

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            Cell door = game.Services.Generator.DoorOf(villager.Id);
            game.Farm.Buildings.Add(game.Services.Generator.House("house_" + villager.Id, "house_" + villager.Id, 0, door));
        }

        game.World.Day += 5;
        game.World.Money = 1000000;

        foreach (string project in (string[])["home_1", "home_2", "home_3", "well", "tavern", "market", "coop", "barn"])
        {
            Supply();
            game.Send(player, CommandKind.Build, text: project);
        }

        game.World.Tier.ShouldBe(4);
        game.State.Villagers.Values.ShouldAllBe(villager => villager.HomeTier == 3);
    }
}
