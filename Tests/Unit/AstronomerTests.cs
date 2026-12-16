namespace Markwardt.TownSim;

/// <summary>Tests of Ione, the astronomer who comes once a village has a scholar to write to them.</summary>
internal sealed class AstronomerTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Both a village and a scholar are needed, and the astronomer arrives the morning after.</summary>
    [Test]
    public void TheyComeToAVillageWithAScholar()
    {
        game.World.Tier = 3;
        game.Services.Settlement.IsEligible(game.Context, "ione").ShouldBeFalse();
        game.World.Tier = 2;
        game.Arrive("cassius");
        game.Services.Settlement.IsEligible(game.Context, "ione").ShouldBeFalse();

        game.World.Tier = 3;
        game.Services.Settlement.IsEligible(game.Context, "ione").ShouldBeTrue();
        game.Services.Settlement.CheckArrivals(game.Context);
        game.World.Day++;
        game.State.Villagers.Values.Where(villager => villager.Id != "ione").ToList().ForEach(villager => villager.EligibleDay = 0);
        game.Services.Settlement.Welcome(game.Context, "ione").ShouldBeTrue();

        game.Farm.Buildings.ShouldContain(building => building.Id == "house_ione");
        game.World.Letters.ShouldContain(letter => letter.From == "Ione");
    }

    /// <summary>A save from before the astronomer gains them, their places and a cleared plot to camp on.</summary>
    [Test]
    public void AnOlderSaveGainsThem()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        MapState farm = state.Maps["settlement"];
        Cell door = game.Services.Generator.DoorOf("ione");
        state.Villagers.Remove("ione");
        farm.Places.Remove("door_ione");
        farm.Places.Remove("work_ione");
        farm.Objects[farm.Index(door)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };

        game.Services.Upgrade.Apply(state);

        state.Villagers["ione"].Arrived.ShouldBeFalse();
        farm.Places["door_ione"].ShouldBe(new Cell(door.X, door.Y + 1));
        farm.Places.ShouldContainKey("work_ione");
        farm.ObjectAt(door).ShouldBeNull();
    }

    /// <summary>Whatever the seed, the house stands clear of the others and can be walked to once wild growth is cleared.</summary>
    [Test]
    public void TheHouseCanAlwaysBeReached()
    {
        IMapGenerator generator = game.Services.Generator;
        Pathfinder pathfinder = new();
        BuildingState theirs = generator.House("house_ione", "house_ione", 3, generator.DoorOf("ione"));

        for (int seed = 0; seed < 100; seed++)
        {
            MapState map = generator.Settlement(seed);

            foreach (Cell cell in from y in Enumerable.Range(theirs.Y, theirs.Height + 1) from x in Enumerable.Range(theirs.X, theirs.Width) select new Cell(x, y))
            {
                map.GroundAt(cell).ShouldBe(Ground.Grass, $"seed {seed} {cell}");
            }

            foreach (VillagerInfo info in game.Services.Catalog.Villagers)
            {
                map.Buildings.Add(generator.House("house_" + info.Id, "house_" + info.Id, 3, generator.DoorOf(info.Id)));
            }

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Bush or ObjectKind.Weed).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            map.Buildings.Where(building => building.Id != theirs.Id).ShouldAllBe(building => building.X >= theirs.X + theirs.Width || building.X + building.Width <= theirs.X
                || building.Y >= theirs.Y + theirs.Height || building.Y + building.Height <= theirs.Y, $"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["door_ione"]).ShouldNotBeEmpty($"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["work_ione"]).ShouldNotBeEmpty($"seed {seed}");
        }
    }

    /// <summary>Star things are sold, for more than they could be sold back for, and she teaches the star recipes, the sundial and the kite.</summary>
    [Test]
    public void TheyTradeInStarThings()
    {
        Catalog catalog = game.Services.Catalog;
        game.Meet(player, "ione");
        game.World.Money = 3000;
        game.World.Projects.Add("market");
        game.World.Boons.Add("plenty");

        foreach (ShopItem offer in catalog.Villager("ione")!.Stock)
        {
            game.Send(player, CommandKind.Buy, text: offer.Item, target: "ione");
            player.Inventory.CountOf(offer.Item).ShouldBe(1, offer.Item);
            game.World.SaleOf(catalog.Items[offer.Item].Price * 2).ShouldBeLessThan(offer.Price, offer.Item);
        }

        game.World.Money.ShouldBe(3000 - 450 - 900 - 1200 - 90);
        catalog.Recipes.Where(recipe => recipe.Teacher == "ione").Select(recipe => recipe.Output).ShouldBe(["star_lamp", "star_ring", "sundial", "moon_dial", "kite", "whale_vane"], ignoreOrder: true);
    }

    /// <summary>Their errand is paid with a stargazer's hat.</summary>
    [Test]
    public void TheirErrandEarnsTheHat()
    {
        game.Meet(player, "ione");
        player.Relationship("ione").Points = 1000;

        foreach ((string item, int count) in game.Services.Catalog.Errands.Single(errand => errand.Villager == "ione").Needs)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Send(player, CommandKind.Errand, text: "ione");

        player.Errands.ShouldContain("ione");
        player.Inventory.CountOf("stargazer_hat").ShouldBe(1);
    }

    /// <summary>A friend of two hearts and then of seven is told something.</summary>
    [Test]
    public void TheyConfideInFriends()
    {
        List<SceneInfo> scenes = [.. game.Services.Catalog.Scenes.Where(scene => scene.Villager == "ione")];
        Cell cell = game.Meet(player, "ione");
        player.Relationship("ione").Points = 480;

        game.Send(player, CommandKind.Interact, cell);

        player.Conversation!.Line.ShouldBe(scenes[0].Line);

        game.Send(player, CommandKind.Reply, text: scenes[0].Warm);
        game.Send(player, CommandKind.EndTalk);
        player.Relationship("ione").Points = 1750;
        game.Send(player, CommandKind.Interact, cell);

        player.Conversation!.Line.ShouldBe(scenes[1].Line);
    }
}
