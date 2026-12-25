namespace Markwardt.TownSim;

/// <summary>Tests of the deep strata of the mine: the shafts that bar them, their beasts and their mythril.</summary>
internal sealed class DeepShaftTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Each stratum starts behind a shaft whose obstacle is that floor, and the strata run in order.</summary>
    [Test]
    public void EveryStratumHasAShaft()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (DepthInfo depth in catalog.Depths)
        {
            catalog.Obstacles.Count(obstacle => obstacle.Area == $"mine{depth.From}").ShouldBe(1, depth.Id);
            depth.Beasts.ShouldAllBe(kind => catalog.Enemies.ContainsKey(kind));
        }

        catalog.Depths.Select(depth => depth.From).ShouldBe(catalog.Depths.Select(depth => depth.From).Order());
    }

    /// <summary>The ladder from floor 19 stays shut until the shaft below it is cleared and paid for.</summary>
    [Test]
    public void TheShaftBarsTheWayDown()
    {
        PlayerState player = game.Player;
        game.Services.Actions.Travel(game.Context, player, "mine19", null);
        game.Services.Actions.Descend(game.Context, player, "mine19");
        player.Map.ShouldBe("mine19");

        game.State.Villagers["bram"].Arrived = true;
        game.World.Money += game.Services.Catalog.Obstacles.Single(obstacle => obstacle.Id == "shaft20").Gold;
        game.Stock(player, "shaft20");
        game.Services.Actions.Descend(game.Context, player, "mine19");

        game.World.Cleared.ShouldContain("shaft20");
        player.Map.ShouldBe("mine20");
        game.Services.Actions.Descend(game.Context, player, "mine20");
        player.Map.ShouldBe("mine21");
    }

    /// <summary>Walking onto a shut ladder spends nothing and says nothing; only the interact key opens it, or says what is missing.</summary>
    [Test]
    public void AShutLadderOpensOnlyByHand()
    {
        PlayerState player = game.Player;
        MapState floor = game.Services.Actions.Map(game.Context, "mine19");
        Cell start = floor.Places["spawn"];
        Cell ladder = new(start.X + 1, start.Y);
        floor.Objects[floor.Index(ladder)] = new MapObject { Kind = ObjectKind.LadderDown, Item = "ladder_down", Health = 1 };
        floor.SetGround(ladder, Ground.Cave);
        game.State.Enemies.Clear();
        game.Stand(player, start, "mine19");
        game.State.Villagers["bram"].Arrived = true;
        game.Walk(player, 1, 0);
        game.Run(0.2f);
        game.Walk(player, 0, 0);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.OpenNeeds || happened.Kind == SimEventKind.Refused);

        game.Send(player, CommandKind.Interact, ladder);
        game.Context.Events.Single(happened => happened.Kind == SimEventKind.Refused).Text.ShouldStartWith("Bram needs ");

        game.Stand(player, start, "mine19");
        game.World.Money += game.Services.Catalog.Obstacles.Single(obstacle => obstacle.Id == "shaft20").Gold;
        game.Stock(player, "shaft20");
        int held = player.Inventory.OfType<ItemStack>().Sum(stack => stack.Count);
        game.Walk(player, 1, 0);
        game.Run(0.2f);
        game.Walk(player, 0, 0);
        game.World.Cleared.ShouldNotContain("shaft20");
        player.Inventory.OfType<ItemStack>().Sum(stack => stack.Count).ShouldBe(held);

        game.Send(player, CommandKind.Interact, ladder);
        player.Map.ShouldBe("mine20");
    }

    /// <summary>Floors above the first shaft know nothing of mythril, and deeper ones hold it.</summary>
    [Test]
    public void MythrilLiesOnlyInTheDeeps()
    {
        Mythril(15).ShouldBe(0);
        Mythril(25).ShouldBeGreaterThan(0);
        Mythril(45).ShouldBeGreaterThan(Mythril(25));
    }

    /// <summary>Each stratum pools its own liquid and sets its own beasts about.</summary>
    [Test]
    public void StrataLookAndBiteAlike()
    {
        MapState embers = game.Services.Actions.Map(game.Context, "mine22");
        Enumerable.Range(0, embers.Tiles.Length).Any(index => (Ground)embers.Tiles[index] == Ground.Lava).ShouldBeTrue();
        string[] allowed = [.. game.Services.Catalog.Depths[0].Beasts, "mimic", "cog_beetle", .. game.Services.Catalog.MiniBosses.Where(boss => boss.Place == "mine22").Select(boss => boss.Kind), .. game.Services.FloorEvents.Rolled(game.Context, embers)?.Beasts.Select(beast => beast.Kind) ?? []];
        game.State.Enemies.Where(enemy => enemy.Map == "mine22").ShouldAllBe(enemy => allowed.Contains(enemy.Kind));
        game.State.Enemies.Count(enemy => enemy.Map == "mine22").ShouldBeGreaterThan(0);

        MapState rime = game.Services.Actions.Map(game.Context, "mine33");
        Enumerable.Range(0, rime.Tiles.Length).Any(index => (Ground)rime.Tiles[index] == Ground.Lava).ShouldBeFalse();
    }

    /// <summary>Mythril is smelted only with a core from the cinder isles, and its plate with a bar of frost.</summary>
    [Test]
    public void MythrilNeedsTheFarIslands()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Recipes.Single(recipe => recipe.Output == "mythril_bar").Ingredients.ShouldContainKey("cinder_core");
        catalog.Recipes.Single(recipe => recipe.Output == "mythril_plate").Ingredients.ShouldContainKey("frost_plate");
        catalog.StationOf(catalog.Recipes.Single(recipe => recipe.Output == "mythril_plate")).ShouldBe("furnace");
    }

    private int Mythril(int floor)
    {
        int found = 0;

        for (int seed = 0; seed < 20; seed++)
        {
            found += game.Services.Generator.Mine(floor, seed).Objects.Values.Count(rock => rock.Item == "ore_mythril");
        }

        return found;
    }
}
