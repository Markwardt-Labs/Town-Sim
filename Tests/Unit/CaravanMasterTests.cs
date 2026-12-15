namespace Markwardt.TownSim;

/// <summary>Tests of Samira, the caravan master who moves in once the road to the desert is open.</summary>
internal sealed class CaravanMasterTests(Node testScene) : TestClass(testScene)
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

    /// <summary>She waits for the caravan road to be dug out, and arrives the morning after she notices.</summary>
    [Test]
    public void ShePitchesUpOnceTheRoadIsOpen()
    {
        game.Services.Settlement.IsEligible(game.Context, "samira").ShouldBeFalse();

        game.World.Cleared.Add("dunegate");
        game.Services.Settlement.IsEligible(game.Context, "samira").ShouldBeTrue();
        game.Services.Settlement.CheckArrivals(game.Context);
        game.State.Villagers["samira"].Arrived.ShouldBeFalse();

        game.World.Day++;
        game.Services.Settlement.CheckArrivals(game.Context);

        game.State.Villagers["samira"].Arrived.ShouldBeTrue();
        game.Farm.Buildings.ShouldContain(building => building.Id == "house_samira");
        game.World.Letters.ShouldContain(letter => letter.From == "Samira");
    }

    /// <summary>A save from before her gains her, her places and a cleared plot to camp on.</summary>
    [Test]
    public void AnOlderSaveGainsHer()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        MapState farm = state.Maps["settlement"];
        Cell door = game.Services.Generator.DoorOf("samira");
        state.Villagers.Remove("samira");
        farm.Places.Remove("door_samira");
        farm.Places.Remove("work_samira");
        farm.Objects[farm.Index(door)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };

        game.Services.Upgrade.Apply(state);

        state.Villagers["samira"].Arrived.ShouldBeFalse();
        farm.Places["door_samira"].ShouldBe(new Cell(door.X, door.Y + 1));
        farm.Places.ShouldContainKey("work_samira");
        farm.ObjectAt(door).ShouldBeNull();
    }

    /// <summary>Whatever the seed, her house stands clear of the others and can be walked to once wild growth is cleared.</summary>
    [Test]
    public void HerHouseCanAlwaysBeReached()
    {
        IMapGenerator generator = game.Services.Generator;
        Pathfinder pathfinder = new();
        BuildingState hers = generator.House("house_samira", "house_samira", 3, generator.DoorOf("samira"));

        for (int seed = 0; seed < 100; seed++)
        {
            MapState map = generator.Settlement(seed);

            foreach (Cell cell in from y in Enumerable.Range(hers.Y, hers.Height + 1) from x in Enumerable.Range(hers.X, hers.Width) select new Cell(x, y))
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

            map.Buildings.Where(building => building.Id != hers.Id).ShouldAllBe(building => building.X >= hers.X + hers.Width || building.X + building.Width <= hers.X
                || building.Y >= hers.Y + hers.Height || building.Y + building.Height <= hers.Y, $"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["door_samira"]).ShouldNotBeEmpty($"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["work_samira"]).ShouldNotBeEmpty($"seed {seed}");
        }
    }

    /// <summary>She sells coffee and desert goods at her prices.</summary>
    [Test]
    public void SheSellsDesertGoods()
    {
        game.Meet(player, "samira");
        game.World.Money = 2000;

        foreach (string item in (string[])["coffee_cup", "coconut", "desert_rose", "cloth"])
        {
            game.Send(player, CommandKind.Buy, text: item, target: "samira");
            player.Inventory.CountOf(item).ShouldBe(1, item);
        }

        game.World.Money.ShouldBe(2000 - 320 - 140 - 280 - 750);
    }

    /// <summary>Nothing she sells fetches more than it cost, as it is or after crafting, with every bonus to sales.</summary>
    [Test]
    public void HerWaresAreNoWayToPrintMoney()
    {
        Catalog catalog = game.Services.Catalog;
        game.World.Projects.Add("market");
        game.World.Boons.Add("plenty");

        foreach (ShopItem offer in catalog.Villager("samira")!.Stock)
        {
            game.World.SaleOf(catalog.Items[offer.Item].Price).ShouldBeLessThan(offer.Price, offer.Item);
            catalog.Machines.ShouldNotContain(recipe => recipe.Input == offer.Item && game.World.SaleOf(catalog.Items[recipe.Output].Price * recipe.Count) >= offer.Price * recipe.InputCount, offer.Item);

            foreach (RecipeInfo recipe in catalog.Recipes.Where(recipe => recipe.Ingredients.ContainsKey(offer.Item)))
            {
                game.World.SaleOf(catalog.Items[recipe.Output].Price * recipe.Count).ShouldBeLessThan(offer.Price * recipe.Ingredients[offer.Item], recipe.Output);
            }
        }
    }

    /// <summary>A friend of two hearts and then of seven is told something.</summary>
    [Test]
    public void SheConfidesInFriends()
    {
        List<SceneInfo> scenes = [.. game.Services.Catalog.Scenes.Where(scene => scene.Villager == "samira")];
        Cell cell = game.Meet(player, "samira");
        player.Relationship("samira").Points = 480;

        game.Send(player, CommandKind.Interact, cell);

        player.Conversation!.Line.ShouldBe(scenes[0].Line);
        player.Conversation.Scene.ShouldBe(2);

        game.Send(player, CommandKind.Reply, text: scenes[0].Warm);
        game.Send(player, CommandKind.EndTalk);
        player.Relationship("samira").Points = 1750;
        game.Send(player, CommandKind.Interact, cell);

        player.Conversation!.Line.ShouldBe(scenes[1].Line);
        player.Conversation.Scene.ShouldBe(7);
    }

    /// <summary>Her errand is paid with a silk turban.</summary>
    [Test]
    public void HerErrandEarnsTheSilkTurban()
    {
        game.Meet(player, "samira");
        player.Relationship("samira").Points = 1000;

        foreach ((string item, int count) in game.Services.Catalog.Errands.Single(errand => errand.Villager == "samira").Needs)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Send(player, CommandKind.Errand, text: "samira");

        player.Errands.ShouldContain("samira");
        player.Inventory.CountOf("silk_turban").ShouldBe(1);
        game.Services.Catalog.Items["silk_turban"].Name.ShouldBe("Silk Turban");
    }
}
