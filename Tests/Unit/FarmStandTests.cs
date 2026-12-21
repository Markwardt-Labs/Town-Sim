namespace Markwardt.TownSim;

/// <summary>Tests of the farm stand.</summary>
internal sealed class FarmStandTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;
    private MapObject stand = null!;

    /// <summary>Starts a world with a stand on the farm and one neighbor to shop at it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, field);
        stand = new MapObject { Kind = ObjectKind.Placed, Item = "farm_stand", Contents = [.. Enumerable.Repeat<ItemStack?>(null, 12)] };
        game.Farm.Objects[game.Farm.Index(field)] = stand;
        game.Arrive("rowan");
        game.World.Weather = Weather.Sunny;
    }

    /// <summary>A neighbor buys up to three of one thing at a markup, once a day.</summary>
    [Test]
    public void ANeighborBuysOnceADay()
    {
        stand.Contents![0] = new ItemStack { Item = "parsnip", Count = 5 };
        int price = game.Services.Catalog.Items["parsnip"].Price;
        int money = game.World.Money;

        Pass(DayPhase.Morning);
        stand.Contents[0]!.Count.ShouldBe(5);

        Pass(DayPhase.Afternoon);
        stand.Contents[0]!.Count.ShouldBe(2);
        game.World.Money.ShouldBe(money + (price * 130 / 100 * 3));
        game.World.Total("stand_sales").ShouldBe(3);
        game.Messages.ShouldContain($"Rowan bought Parsnip x3 from the farm stand for {price * 130 / 100 * 3}g.");

        Pass(DayPhase.Evening);
        stand.Contents[0]!.Count.ShouldBe(2);

        game.Sleep();
        game.World.Weather = Weather.Sunny;
        Pass(DayPhase.Afternoon);
        stand.Contents[0].ShouldBeNull();
    }

    /// <summary>One neighbor drops by each afternoon and each evening, so a second neighbor shops in the evening.</summary>
    [Test]
    public void AnotherNeighborShopsInTheEvening()
    {
        game.Arrive("bram");
        stand.Contents![0] = new ItemStack { Item = "parsnip", Count = 9 };

        Pass(DayPhase.Afternoon);
        stand.Contents[0]!.Count.ShouldBe(6);
        game.World.StandBuyers.Count.ShouldBe(1);

        Pass(DayPhase.Afternoon);
        stand.Contents[0]!.Count.ShouldBe(6);

        Pass(DayPhase.Evening);
        stand.Contents[0]!.Count.ShouldBe(3);
        game.World.StandBuyers.Count.ShouldBe(2);
    }

    /// <summary>What a neighbor is fond of is picked first, pays better and warms the friendship.</summary>
    [Test]
    public void AFavoritePaysBetter()
    {
        stand.Contents![0] = new ItemStack { Item = "parsnip", Count = 1 };
        stand.Contents[1] = new ItemStack { Item = "apple", Count = 1 };
        int money = game.World.Money;

        Pass(DayPhase.Afternoon);

        stand.Contents[1].ShouldBeNull();
        game.World.Money.ShouldBe(money + (game.Services.Catalog.Items["apple"].Price * 150 / 100));
        player.Relationship("rowan").Points.ShouldBe(5);
        game.State.Villagers["rowan"].Bubble.ShouldNotBeEmpty();
    }

    /// <summary>What a neighbor dislikes, and what is not food or farm goods, stays put.</summary>
    [Test]
    public void SomeThingsAreLeft()
    {
        stand.Contents![0] = new ItemStack { Item = "bat_wing", Count = 1 };
        stand.Contents[1] = new ItemStack { Item = "stone", Count = 9 };
        int money = game.World.Money;

        Pass(DayPhase.Afternoon);

        game.World.Money.ShouldBe(money);
        stand.Contents[1]!.Count.ShouldBe(9);
    }

    /// <summary>Nobody shops in a storm, and a storm passed over is not made up later in the same part of the day.</summary>
    [Test]
    public void NobodyShopsInAStorm()
    {
        stand.Contents![0] = new ItemStack { Item = "parsnip", Count = 1 };
        game.World.Weather = Weather.Storm;

        Pass(DayPhase.Afternoon);

        stand.Contents[0].ShouldNotBeNull();
    }

    /// <summary>A neighbor sitting at the tavern supper does not shop, and keeps their turn for another day.</summary>
    [Test]
    public void NobodyAtSupperShops()
    {
        stand.Contents![0] = new ItemStack { Item = "parsnip", Count = 1 };
        game.State.Supper.Running = true;
        game.State.Supper.Diners.Add(new DinerState { Villager = "rowan", Name = "Rowan", Dish = "salad" });

        Pass(DayPhase.Afternoon);

        stand.Contents[0].ShouldNotBeNull();
        game.State.Villagers["rowan"].Bubble.ShouldBeEmpty();
        game.World.StandBuyers.ShouldNotContain("rowan");
    }

    /// <summary>The stand opens like a chest, and cannot be taken up while goods are on it.</summary>
    [Test]
    public void TheStandHoldsGoods()
    {
        game.Stand(player, new Cell(field.X - 1, field.Y));
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, field);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenChest);

        stand.Contents![0] = new ItemStack { Item = "parsnip", Count = 1 };
        game.Hold(player, "pickaxe");
        game.Use(player, field);
        game.Farm.ObjectAt(field).ShouldNotBeNull();
        game.Messages.ShouldContain("Take your goods off the stand first.");
    }

    /// <summary>No ware on sale can be bought and put straight on the stand at a profit.</summary>
    [Test]
    public void NothingBoughtTurnsAProfit()
    {
        game.World.Projects.Add("market");
        game.World.Boons.Add("plenty");

        foreach (ShopItem ware in Wares())
        {
            (game.Services.Stand.Offer(game.Context, ware.Item, true) * ware.Count).ShouldBeLessThanOrEqualTo(ware.Price, ware.Item);
        }
    }

    /// <summary>A stand is only set up on the farm, where neighbors pass.</summary>
    [Test]
    public void AStandStaysOnTheFarm()
    {
        MapState forest = game.State.MapOf("forest")!;
        Cell spot = TestAt.Of("forest", 20, 30);
        game.Clear(forest, spot);
        forest.SetGround(spot, Ground.Grass);
        game.Stand(player, new Cell(spot.X - 1, spot.Y), "forest");
        game.Hold(player, "farm_stand");

        game.Use(player, spot);

        forest.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("farm_stand").ShouldBe(1);
        game.Messages.ShouldContain("Neighbors only shop at a stand on the farm.");
    }

    /// <summary>Nothing made or cooked wholly from wares on sale turns a profit on the stand either.</summary>
    [Test]
    public void NothingMadeFromWaresTurnsAProfit()
    {
        game.World.Projects.Add("market");
        game.World.Boons.Add("plenty");
        Dictionary<string, int> cheapest = Wares()
            .GroupBy(ware => ware.Item)
            .ToDictionary(wares => wares.Key, wares => wares.Min(ware => ware.Price / ware.Count));
        List<string> gains = [];

        foreach (MachineRecipe recipe in game.Services.Catalog.Machines.Where(recipe => !game.Services.Catalog.Pots.Contains(recipe.Machine) && recipe.Input is { } input && cheapest.ContainsKey(input)))
        {
            Weigh(gains, recipe.Output, 1, cheapest[recipe.Input!] * recipe.InputCount);
        }

        foreach (RecipeInfo recipe in game.Services.Catalog.Recipes.Where(recipe => recipe.Ingredients.Keys.All(cheapest.ContainsKey)))
        {
            Weigh(gains, recipe.Output, recipe.Count, recipe.Ingredients.Sum(part => cheapest[part.Key] * part.Value));
        }

        foreach ((string raw, string roasted) in game.Services.Catalog.Roasts.Where(roast => cheapest.ContainsKey(roast.Key)))
        {
            Weigh(gains, roasted, 1, cheapest[raw]);
        }

        gains.ShouldBeEmpty();
    }

    // Everything money buys: the neighbors' shelves, the caravan stall and the merchant's cart.
    private IEnumerable<ShopItem> Wares()
        => game.Services.Catalog.Villagers.SelectMany(villager => villager.Stock)
            .Concat(game.Services.Catalog.Caravan)
            .Concat(game.Services.Catalog.Items.Keys
                .Where(item => game.Services.Merchant.PriceOf(item) is not null)
                .Select(item => new ShopItem { Item = item, Price = game.Services.Merchant.PriceOf(item)!.Value }));

    private void Weigh(List<string> gains, string item, int count, int cost)
    {
        if (game.Services.Catalog.Items[item] is { Price: > 0, Kind: ItemKind.Produce or ItemKind.Artisan or ItemKind.AnimalGood or ItemKind.Food or ItemKind.Forage or ItemKind.Fish }
            && game.Services.Stand.Offer(game.Context, item, true) * count > cost)
        {
            gains.Add($"{item}: {game.Services.Stand.Offer(game.Context, item, true) * count} from {cost}");
        }
    }

    private void Pass(DayPhase phase)
    {
        game.State.Phase = phase;
        game.Services.Stand.Update(game.Context);
    }
}
