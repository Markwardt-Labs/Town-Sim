namespace Markwardt.TownSim;

/// <summary>Tests of the bosses, the heat and the cold, the outposts and their residents, the open sea, the fleet and the deep lift.</summary>
internal sealed class ExpansionTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Every boss is a catalogued enemy with a trophy, and lairs on an island or a floor of the mine.</summary>
    [Test]
    public void EveryBossIsCatalogued()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Bosses.Count.ShouldBeGreaterThanOrEqualTo(10);
        catalog.Bosses.All(boss => catalog.Enemies.ContainsKey(boss.Kind) && catalog.Items.ContainsKey(boss.Trophy) && (catalog.Islands.Any(island => island.Id == boss.Place) || boss.Place.IsMine || boss.Place is "frostpeak" or "volcano" or "sea" or "forest" or "ruins" or "river" or "coast" or "highlands" or "marsh" or "dunes" or "headland" or "hollow")).ShouldBeTrue();
        catalog.Trophies.Values.Concat(["sentinel_eye", "hoarfang_pelt", "drake_fang", "leviathan_tooth"]).Order().ShouldBe(catalog.Bosses.Take(10).Select(boss => boss.Trophy).Order());
        catalog.Bosses.Select(boss => boss.Trophy).ShouldBeUnique();
    }

    /// <summary>A boss lairs at the far end of its island and on its floor of the mine.</summary>
    [Test]
    public void BossesLairWhereTheyBelong()
    {
        MapState island = game.Services.Actions.Map(game.Context, "corsair");
        EnemyState captain = game.State.Enemies.Single(enemy => enemy.Map == "corsair" && enemy.Kind == "corsair_captain");
        new Cell((int)captain.X, (int)captain.Y).ShouldBe(island.Places["boss"]);

        game.Services.Actions.Map(game.Context, "mine25");
        game.State.Enemies.Count(enemy => enemy.Map == "mine25" && enemy.Kind == "ember_colossus").ShouldBe(1);
    }

    /// <summary>A fallen boss pays its purse and leaves its trophy once to everyone there, and is back a week later.</summary>
    [Test]
    public void AFallenBossLeavesATrophy()
    {
        PlayerState player = game.Player;
        game.Services.Actions.Travel(game.Context, player, "corsair", null);
        EnemyState captain = game.State.Enemies.Single(enemy => enemy.Map == "corsair" && enemy.Kind == "corsair_captain");
        (captain.X, captain.Y) = (player.X + 1, player.Y);
        int before = game.World.Money;

        game.Services.Combat.Wound(game.Context, player, captain, 100000);

        game.State.Enemies.ShouldNotContain(captain);
        game.World.Money.ShouldBe(before + game.Services.Catalog.Bosses.Single(boss => boss.Kind == "corsair_captain").Purse);
        player.Inventory.CountOf("captains_spyglass").ShouldBe(1);
        game.World.Total("bosses").ShouldBe(1);

        game.Services.Islands.Guard(game.Context, game.State.MapOf("corsair")!);
        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == "corsair_captain");

        game.World.Day += 7;
        game.Services.Islands.Guard(game.Context, game.State.MapOf("corsair")!);
        game.State.Enemies.ShouldContain(enemy => enemy.Kind == "corsair_captain");
    }

    /// <summary>A mythril tool needs a boss's trophy as well as the bars and the gold.</summary>
    [Test]
    public void MythrilToolsNeedATrophy()
    {
        PlayerState player = game.Player;
        game.Arrive("bram");
        game.Hold(player, "pickaxe_3");
        game.World.Money = 20000;
        player.Inventory.Add(game.Services.Catalog.Items["mythril_bar"], 5);

        game.Send(player, CommandKind.Upgrade, number: 11);
        player.Held.ShouldBe("pickaxe_3");

        player.Inventory.Add(game.Services.Catalog.Items["colossus_core"], 1);
        game.Send(player, CommandKind.Upgrade, number: 11);
        player.Held.ShouldBe("pickaxe_4");
        game.World.Money.ShouldBe(5000);
        game.World.Total("mythril_tools").ShouldBe(1);
    }

    /// <summary>The far places wear a farmer down, unless the right ring is worn.</summary>
    [Test]
    public void TheHazardsNeedTheirRings()
    {
        IWards wards = game.Services.Wards;
        IExposure exposure = game.Services.Exposure;
        wards.HazardOf("cinder").ShouldBe("heat");
        wards.HazardOf("mine25").ShouldBe("heat");
        wards.HazardOf("glacier").ShouldBe("cold");
        wards.HazardOf("mine35").ShouldBe("cold");
        wards.HazardOf("mine45").ShouldBe("dark");
        wards.HazardOf("mine15").ShouldBe("");
        wards.HazardOf("settlement").ShouldBe("");

        PlayerState player = game.Player;
        player.Map = "cinder";
        int fullness = player.Fullness;
        exposure.Update(game.Context, [player], 4.5f);
        player.Fullness.ShouldBe(fullness - 40);

        player.Ring = "ember_ring";
        fullness = player.Fullness;
        exposure.Update(game.Context, [player], 40f);
        player.Fullness.ShouldBe(fullness);

        player.Ring = "frost_ring";
        player.Fullness = 0;
        exposure.Update(game.Context, [player], 4.5f);
        player.Health.ShouldBeLessThan(100);
    }

    /// <summary>Each level of an island's outpost takes its materials and gold, and raises a camp, then a hut, then a hall.</summary>
    [Test]
    public void AnOutpostRisesInThreeLevels()
    {
        IslandInfo island = game.Services.Catalog.Islands[0];
        MapState map = game.Services.Actions.Map(game.Context, island.Id);
        Cell site = map.Places["camp"];
        PlayerState player = game.Player;
        int purse = game.World.Money;

        game.Services.Islands.Raise(game.Context, player, map, site);
        game.World.Total("outpost_" + island.Id).ShouldBe(0);

        foreach (Cell spot in (Cell[])[new(site.X, site.Y + 1), map.Places["hut"]])
        {
            map.Objects[map.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1, Contents = [new ItemStack { Item = "diamond", Count = 1 }] };
        }

        foreach (OutpostInfo level in island.Outpost)
        {
            foreach ((string item, int count) in level.Materials)
            {
                player.Inventory.Add(game.Services.Catalog.Items[item], count);
            }

            game.World.Money += level.Gold;
            game.Services.Islands.Raise(game.Context, player, map, site);
        }

        map.ObjectAt(site)!.Item.ShouldBe("camp_site");
        map.ObjectAt(new Cell(site.X, site.Y + 1))!.Item.ShouldBe("waystone");
        map.ObjectAt(new Cell(site.X, site.Y - 1))!.Item.ShouldBe("campfire");
        map.Objects.Values.Sum(found => found.Contents?.CountOf("diamond") ?? 0).ShouldBe(2, "what was set down where the outpost rises is moved, not lost");
        map.Buildings.ShouldContain(building => building.Id == "outpost_hut");
        map.Buildings.ShouldContain(building => building.Id == "outpost_hall");
        game.World.Total("outpost_" + island.Id).ShouldBe(3);
        game.World.Total("outposts").ShouldBe(1);
        game.World.Money.ShouldBe(purse);
    }

    /// <summary>No island has a trader's stall, every outpost level is made of real goods, and each island has three people waiting at their own places on it.</summary>
    [Test]
    public void IslandsAreBuiltUpNotTradedAt()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (IslandInfo island in catalog.Islands)
        {
            MapState map = game.Services.Generator.Island(island, 7);
            map.Buildings.ShouldNotContain(building => building.Id == "stall", island.Id);
            island.Outpost.Select(level => level.Level).ShouldBe([1, 2, 3]);
            island.Outpost.All(level => level.Gold > 0 && level.Materials.Keys.All(catalog.Items.ContainsKey)).ShouldBeTrue(island.Id);
            catalog.Villagers.Where(villager => villager.Island == island.Id).Select(villager => villager.IslandLevel).Order().ShouldBe([1, 2, 3]);

            foreach (string place in (string[])["hut", "hall", "res0", "res1", "res2"])
            {
                map.ObjectAt(map.Places[place]).ShouldBeNull(island.Id + place);
            }
        }

        catalog.Villagers.Count(villager => villager.Island is not null).ShouldBe(12);
        catalog.Villagers.Where(villager => villager.Island is not null).All(villager => catalog.Islands.Any(island => island.Id == villager.Island)
            && villager.ArrivalCondition is not null && villager.Pitch?.Length > 0
            && catalog.Recruits.Any(recruit => recruit.Villager == villager.Id && recruit.After.Count == 0)).ShouldBeTrue();
    }

    /// <summary>The first islander is there from the start, the next ones appear as the outpost is built, and each can be asked to come only once the outpost reaches their level.</summary>
    [Test]
    public void IslandersAppearWithTheOutpostAndAreAsked()
    {
        VillagerInfo first = game.Services.Catalog.Villagers.First(villager => villager.Island is not null && villager.IslandLevel == 1);
        VillagerInfo second = game.Services.Catalog.Villagers.First(villager => villager.Island == first.Island && villager.IslandLevel == 2);
        PlayerState player = game.Player;
        game.Services.Actions.Map(game.Context, first.Island!);

        game.Services.Residents.Present(game.Context, first.Island!).ShouldBe([first]);
        game.Services.Settlement.IsListed(game.Context, first.Id).ShouldBeFalse();

        game.Services.Residents.Invite(game.Context, player, first.Id);
        game.World.Total("resident_" + first.Id).ShouldBe(0);

        game.World.Count("outpost_" + first.Island);
        game.Services.Residents.Present(game.Context, first.Island!).ShouldBe([first, second]);
        game.Services.Residents.Invite(game.Context, player, second.Id);
        game.World.Total("resident_" + second.Id).ShouldBe(0);

        game.Services.Residents.Invite(game.Context, player, first.Id);
        game.World.Total("resident_" + first.Id).ShouldBe(1);
        game.Services.Settlement.IsListed(game.Context, first.Id).ShouldBeTrue();
    }

    /// <summary>Someone asked to come is on the board and can move in once their tent is up, and then leaves the outpost and counts toward the islanders.</summary>
    [Test]
    public void AnAskedIslanderMovesIn()
    {
        VillagerInfo first = game.Services.Catalog.Villagers.First(villager => villager.Island is not null && villager.IslandLevel == 1);
        game.World.Count("resident_" + first.Id);

        game.Services.Settlement.CanMoveIn(game.Context, first.Id).ShouldBeTrue();
        game.Services.Settlement.Welcome(game.Context, first.Id).ShouldBeTrue();

        game.World.Total("islanders").ShouldBe(1);
        game.Services.Residents.Present(game.Context, first.Island!).ShouldNotContain(first);
        game.State.MapOf("settlement")!.PlaceOf("settlement", "door_" + first.Id).ShouldNotBe(default);
    }

    /// <summary>Everyone from the islands has a place for a tent that is real ground.</summary>
    [Test]
    public void IslanderTentsHaveGroundToStandOn()
    {
        MapState farm = game.State.MapOf("settlement")!;

        foreach (VillagerInfo islander in game.Services.Catalog.Villagers.Where(villager => villager.Island is not null))
        {
            Cell door = farm.PlaceOf("settlement", "door_" + islander.Id);
            farm.AreaAt(door).ShouldBe("settlement", islander.Id);
            game.Services.Generator.House("t", "t", 0, new Cell(door.X, door.Y - 1)).ShouldNotBeNull();

            for (int x = door.X - 4; x <= door.X + 4; x++)
            {
                for (int y = door.Y - 4; y <= door.Y; y++)
                {
                    farm.GroundAt(new Cell(x, y)).ShouldBeOneOf([Ground.Grass, Ground.Dirt, Ground.Path], $"{islander.Id} at {x},{y}");
                }
            }
        }
    }

    /// <summary>Word comes from an island once someone from it lives in the valley, and not often.</summary>
    [Test]
    public void WordComesFromTheIslands()
    {
        game.Services.Director.IslanderLetter(game.Context, "").ShouldContain("Nobody");

        VillagerInfo writer = game.Services.Catalog.Villagers.First(villager => villager.Island is not null);
        game.Arrive(writer.Id);
        int before = game.World.Letters.Count;

        game.Services.Director.IslanderLetter(game.Context, "").ShouldContain(writer.Name);
        game.World.Letters.Count.ShouldBe(before + 1);
        game.Services.Director.IslanderLetter(game.Context, "").ShouldContain("not long ago");
    }

    /// <summary>The sea is laid out with a dock before every island and the serpents and raiders keep to the water.</summary>
    [Test]
    public void TheSeaHasDocksAndSailors()
    {
        MapState sea = game.Services.Actions.Map(game.Context, "sea");

        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            sea.Places.ShouldContainKey("dock_" + island.Id);
            Cell spawn = island.Spawn;
            sea.Warps.ShouldContain(warp => warp.Map == island.Id && warp.To == spawn);
            sea.GroundAt(island.Dock).ShouldBe(Ground.Bridge);
        }

        sea.Warps.ShouldContain(warp => warp.Map == "overworld");
        sea.GroundAt(sea.Places["spawn"]).ShouldNotBe(Ground.Water);

        List<EnemyState> sailors = [.. game.State.Enemies.Where(enemy => enemy.Map == "sea")];
        sailors.ShouldContain(enemy => enemy.Kind == "sea_serpent");
        sailors.ShouldContain(enemy => enemy.Kind == "raider");
        sailors.All(enemy => sea.GroundAt(new Cell((int)enemy.X, (int)enemy.Y)) == Ground.Water).ShouldBeTrue();

        for (int turns = 0; turns < 40; turns++)
        {
            game.Run(0.5f);
        }

        game.State.Enemies.Where(enemy => enemy.Map == "sea").All(enemy => sea.GroundAt(new Cell((int)enemy.X, (int)enemy.Y)) == Ground.Water).ShouldBeTrue();
    }

    /// <summary>A drift isle rises on the sea each week, somewhere new, with its chests and a champion raider on guard.</summary>
    [Test]
    public void ADriftIsleRisesEachWeek()
    {
        MapState sea = game.Services.Actions.Map(game.Context, "sea");
        Cell first = sea.Places["drift"];
        sea.GroundAt(first).ShouldBe(Ground.Sand);
        sea.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure && found.Item == "chest").ShouldBeGreaterThanOrEqualTo(3);
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "sea" && enemy.Champion && enemy.Kind == "raider" && Math.Abs(enemy.Y - first.Y) < 8);

        game.Services.Islands.Populate(game.Context);
        sea.Places["drift"].ShouldBe(first);
        game.State.Enemies.Count(enemy => enemy.Map == "sea" && enemy.Champion && enemy.Kind == "raider" && Math.Abs(enemy.Y - first.Y) < 8 && Math.Abs(enemy.X - first.X) < 8).ShouldBe(1);

        game.World.Day += 7;
        game.Services.Islands.Populate(game.Context);
        sea.Places["drift"].ShouldNotBe(first);
        sea.GroundAt(first).ShouldBe(Ground.Water);
        game.State.Enemies.Where(enemy => enemy.Map == "sea").ShouldAllBe(enemy => sea.GroundAt(new Cell((int)enemy.X, (int)enemy.Y)) == Ground.Water, "the sailors put out after the isle has risen");
    }

    /// <summary>The director can have a ship pass once an island's dock has been reached, and only once in ten days.</summary>
    [Test]
    public void ASailIsSightedOnlyAfterADock()
    {
        game.Services.Director.Sighting(game.Context, "A sail!").ShouldContain("No ship");

        game.World.Count("dock_corsair");
        int letters = game.World.Letters.Count;
        game.Services.Director.Sighting(game.Context, "A sail!").ShouldContain("passed");
        game.World.Letters.Count.ShouldBe(letters + 1);

        game.Services.Director.Sighting(game.Context, "A sail!").ShouldContain("not long ago");
    }

    /// <summary>Landing at an island dock from the sea counts the visit, the dock and the landing once.</summary>
    [Test]
    public void ArrivalsAreCounted()
    {
        IslandInfo island = game.Services.Catalog.Islands[1];
        game.Services.Actions.Travel(game.Context, game.Player, "sea", null);
        game.Services.Actions.Travel(game.Context, game.Player, island.Id, null);

        game.World.Total("islands").ShouldBe(1);
        game.World.Total("docks").ShouldBe(1);
        game.World.Total("landings").ShouldBe(1);
        game.World.Total("dock_" + island.Id).ShouldBe(1);

        game.Services.Actions.Travel(game.Context, game.Player, "sea", null);
        game.Services.Actions.Travel(game.Context, game.Player, island.Id, null);
        game.World.Total("islands").ShouldBe(1);
        game.World.Total("docks").ShouldBe(1);
        game.World.Total("landings").ShouldBe(2);
    }

    /// <summary>A refit takes its price and raises the ships a level, which the harbor office must stand to do.</summary>
    [Test]
    public void ShipsAreRefitted()
    {
        PlayerState player = game.Player;
        RefitInfo refit = game.Services.Catalog.Refits[0];

        game.Services.Fleet.Refit(game.Context, player);
        game.Services.Fleet.Level(game.Context).ShouldBe(0);

        game.World.Works.Add("harbor");
        game.Services.Fleet.Refit(game.Context, player);
        game.Services.Fleet.Level(game.Context).ShouldBe(0);

        foreach ((string item, int count) in refit.Materials)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.World.Money += refit.Gold;
        int money = game.World.Money;
        game.Services.Fleet.Refit(game.Context, player);

        game.Services.Fleet.Level(game.Context).ShouldBe(1);
        game.World.Money.ShouldBe(money - refit.Gold);
    }

    /// <summary>A trade run needs the harbor office and a reached dock, takes a captain and provisions, and comes home with gold and a letter.</summary>
    [Test]
    public void ATradeRunComesHome()
    {
        PlayerState player = game.Player;
        IslandInfo island = game.Services.Catalog.Islands[0];
        game.Services.Fleet.Refusal(game.Context, island.Id).ShouldNotBeNull();

        game.World.Works.Add("harbor");
        game.Services.Fleet.Refusal(game.Context, island.Id).ShouldBe("No dock there yet.");

        game.World.Count("dock_" + island.Id);
        game.Arrive("rowan");
        game.World.Money = 1000;
        game.Services.Fleet.Dispatch(game.Context, player, island.Id);

        game.World.Runs.Count.ShouldBe(1);
        game.World.Money.ShouldBe(700);
        game.Services.Fleet.Refusal(game.Context, island.Id).ShouldNotBeNull();

        int letters = game.World.Letters.Count;
        game.World.Day += 1;
        game.Services.Fleet.NewDay(game.Context);
        game.World.Runs.Count.ShouldBe(1);

        game.World.Day += 1;
        game.Services.Fleet.NewDay(game.Context);
        game.World.Runs.ShouldBeEmpty();
        game.World.Letters.Count.ShouldBeGreaterThan(letters);
        game.World.Money.ShouldBeGreaterThan(700);
        game.World.Total("runs").ShouldBe(1);
    }

    /// <summary>The week's three bounties pay once their deed is done, and only once.</summary>
    [Test]
    public void BountiesPayOnce()
    {
        PlayerState player = game.Player;
        game.Services.Fleet.NewDay(game.Context);
        IReadOnlyList<BountyInfo> posted = game.World.Posted(game.Services.Catalog);
        posted.Count.ShouldBe(3);
        BountyInfo bounty = posted[0];
        game.World.Progress(bounty).ShouldBe(0);

        game.Services.Fleet.Claim(game.Context, player, bounty.Id);
        game.World.Total("bounties").ShouldBe(0);

        game.World.Count(bounty.Total, bounty.Goal);
        game.World.Progress(bounty).ShouldBe(bounty.Goal);
        int money = game.World.Money;
        game.Services.Fleet.Claim(game.Context, player, bounty.Id);
        game.Services.Fleet.Claim(game.Context, player, bounty.Id);

        game.World.Money.ShouldBe(money + bounty.Gold);
        game.World.Total("bounties").ShouldBe(1);
        game.World.Paid(bounty).ShouldBeTrue();

        game.World.Day += 7;
        game.Services.Fleet.NewDay(game.Context);
        game.World.Paid(bounty).ShouldBeFalse();
        game.World.Progress(bounty).ShouldBe(0);
    }

    /// <summary>Every bounty counts a total that something in the game raises.</summary>
    [Test]
    public void EveryBountyIsCatalogued()
    {
        game.Services.Catalog.Bounties.Select(bounty => bounty.Id).ShouldBeUnique();
        game.Services.Catalog.Bounties.ShouldAllBe(bounty => bounty.Goal > 0 && bounty.Gold > 0 && (bounty.Item == null || game.Services.Catalog.Items.ContainsKey(bounty.Item)));
        game.Services.Catalog.Refits.Select(refit => refit.Level).ShouldBe([1, 2, 3, 4]);
    }

    /// <summary>The deep lift stops only at the fifth floors a farmer has already reached, and only once it is built.</summary>
    [Test]
    public void TheLiftStopsAtReachedFloors()
    {
        PlayerState player = game.Player;
        game.World.Count("depth", 12);
        game.Services.Islands.Lower(game.Context, player, 10).ShouldBeFalse();

        game.World.Works.Add("lift");
        game.Services.Islands.Lower(game.Context, player, 10).ShouldBeTrue();
        game.Services.Islands.Lower(game.Context, player, 15).ShouldBeFalse();
        game.Services.Islands.Lower(game.Context, player, 7).ShouldBeFalse();
        game.Services.Islands.Lower(game.Context, player, 0).ShouldBeFalse();

        game.Send(player, CommandKind.Lower, number: 10);
        player.Map.ShouldBe("mine10");
    }
}
