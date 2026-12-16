namespace Markwardt.TownSim;

/// <summary>Tests of the travelling merchant's cart and wares.</summary>
internal sealed class MerchantTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell[] pitches = [TestAt.Of("settlement", 27, 18), TestAt.Of("settlement", 23, 19), TestAt.Of("settlement", 34, 18)];
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world on a market day with a neighbor and clear pitches.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan");

        foreach (Cell pitch in pitches)
        {
            game.Clear(game.Farm, new Cell(pitch.X + 1, pitch.Y + 1), 1);
        }

        game.World.Day = 5;
    }

    /// <summary>The cart is due on the fifth and sixth day of each week.</summary>
    [Test]
    public void CallsTwoDaysAWeek()
    {
        int[] days = [.. Enumerable.Range(1, 21).Where(game.Services.Merchant.Calls)];

        days.ShouldBe([5, 6, 12, 13, 19, 20]);
    }

    /// <summary>On a market day six different wares are set out beside a cart.</summary>
    [Test]
    public void SetsOutACartWithOneOfEachWare()
    {
        Open();

        BuildingState cart = Cart()!;
        cart.Sprite.ShouldBe("merchant_cart");
        (cart.X, cart.Y, cart.Width, cart.Height).ShouldBe((pitches[0].X, pitches[0].Y, 3, 2));
        game.World.Wares.Count.ShouldBe(6);
        game.World.Wares.Select(ware => ware.Item).Distinct().Count().ShouldBe(6);
        game.World.Wares.ShouldAllBe(ware => ware.Price > 0 && game.Services.Catalog.Items.ContainsKey(ware.Item));
        game.Messages.ShouldContain("The traveling merchant has set up on the plaza.");
        game.Context.ChangedMaps.ShouldContain(game.Farm.Id);
    }

    /// <summary>No cart comes on other days or to an empty valley.</summary>
    [Test]
    public void StaysAwayOtherwise()
    {
        game.World.Day = 4;
        Open();
        Cart().ShouldBeNull();

        game.World.Day = 5;
        game.State.Villagers["rowan"].Arrived = false;
        Open();
        Cart().ShouldBeNull();
        game.World.Wares.ShouldBeEmpty();
    }

    /// <summary>The cart stays for the second day with new wares and is gone the day after.</summary>
    [Test]
    public void PacksUpWhenTheDaysAreOver()
    {
        Open();
        game.World.Day = 6;
        Open();
        game.Farm.Buildings.Count(building => building.Id == "merchant").ShouldBe(1);
        game.World.Wares.Count.ShouldBe(6);

        game.World.Day = 7;
        game.Context.ChangedMaps.Clear();
        Open();

        Cart().ShouldBeNull();
        game.World.Wares.ShouldBeEmpty();
        game.Context.ChangedMaps.ShouldContain(game.Farm.Id);
    }

    /// <summary>The day rollover brings and takes the cart.</summary>
    [Test]
    public void TheDayCycleBringsTheCart()
    {
        game.World.Day = 4;
        game.Sleep();
        Cart().ShouldNotBeNull();
        game.Sleep();
        game.Sleep();
        Cart().ShouldBeNull();
    }

    /// <summary>The cart moves on past occupied ground and disturbs nothing.</summary>
    [Test]
    public void PlacementAvoidsOccupiedGround()
    {
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest" };
        int inFront = game.Farm.Index(new Cell(pitches[0].X + 1, pitches[0].Y + 2));
        game.Farm.Objects[inFront] = chest;
        int tilled = game.Farm.Index(pitches[1]);
        SoilState soil = new() { Crop = "parsnip" };
        game.Farm.Soil[tilled] = soil;
        int objects = game.Farm.Objects.Count;

        Open();

        (Cart()!.X, Cart()!.Y).ShouldBe((pitches[2].X, pitches[2].Y));
        game.Farm.Objects[inFront].ShouldBeSameAs(chest);
        game.Farm.Soil[tilled].ShouldBeSameAs(soil);
        game.Farm.Objects.Count.ShouldBe(objects);
    }

    /// <summary>The cart is not set down in water.</summary>
    [Test]
    public void PlacementAvoidsWater()
    {
        game.Farm.SetGround(new Cell(pitches[0].X + 2, pitches[0].Y + 1), Ground.Water);

        Open();

        (Cart()!.X, Cart()!.Y).ShouldBe((pitches[1].X, pitches[1].Y));
    }

    /// <summary>With every pitch taken there is no cart and nothing for sale.</summary>
    [Test]
    public void NoRoomMeansNoCart()
    {
        foreach (Cell pitch in pitches)
        {
            game.Farm.Objects[game.Farm.Index(pitch)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        }

        int objects = game.Farm.Objects.Count;
        Open();

        Cart().ShouldBeNull();
        game.World.Wares.ShouldBeEmpty();
        game.Farm.Objects.Count.ShouldBe(objects);
    }

    /// <summary>Interacting with the cart opens its shop.</summary>
    [Test]
    public void TheCartOpensAShop()
    {
        Open();
        Cell front = new(pitches[0].X + 1, pitches[0].Y + 1);
        game.Stand(player, new Cell(front.X, front.Y + 1));

        game.Send(player, CommandKind.Interact, front);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "merchant" && happened.Player == player.Id);
    }

    /// <summary>What one farmer buys is gone for everyone.</summary>
    [Test]
    public void EachWareIsSoldOnce()
    {
        Open();
        ShopItem ware = game.World.Wares[0];
        game.World.Money = 10000;
        int held = player.Inventory.CountOf(ware.Item);

        Buy(ware.Item);
        Buy(ware.Item);

        player.Inventory.CountOf(ware.Item).ShouldBe(held + 1);
        game.World.Money.ShouldBe(10000 - ware.Price);
        game.World.Wares.Count.ShouldBe(5);
        game.World.Wares.ShouldNotContain(ware);
    }

    /// <summary>A ware stays on the cart when it cannot be paid for or carried.</summary>
    [Test]
    public void AWareNeedsMoneyAndRoom()
    {
        Open();
        ShopItem ware = game.World.Wares[0];
        game.World.Money = ware.Price - 1;
        Buy(ware.Item);
        game.Messages.ShouldContain("Not enough money.");

        game.World.Money = ware.Price;
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => (ItemStack?)new ItemStack { Item = "hoe", Count = 1 })];
        Buy(ware.Item);
        game.Messages.ShouldContain("Your pack is full.");

        game.World.Wares.Count.ShouldBe(6);
        game.World.Money.ShouldBe(ware.Price);
        Buy("golem_core");
        game.World.Money.ShouldBe(ware.Price);
    }

    /// <summary>Nothing cooked wholly from the cart's wares sells for more than they cost, whatever the bonuses.</summary>
    [Test]
    public void CookingTheCartsWaresTurnsNoProfit()
    {
        game.World.Projects.Add("market");
        game.World.Boons.Add("plenty");
        player.Perks.Add("caterer");

        foreach (RecipeInfo recipe in game.Services.Catalog.Recipes.Where(recipe => recipe.Ingredients.Keys.All(item => game.Services.Merchant.PriceOf(item) is not null)))
        {
            int cost = recipe.Ingredients.Sum(part => game.Services.Merchant.PriceOf(part.Key)!.Value * part.Value);
            (game.Services.Economy.ValueOf(game.Context, player, recipe.Output) * recipe.Count).ShouldBeLessThanOrEqualTo(cost, recipe.Output);
        }
    }

    private void Open()
        => game.Services.Merchant.NewDay(game.Context);

    private BuildingState? Cart()
        => game.Farm.Buildings.SingleOrDefault(building => building.Id == "merchant");

    private void Buy(string item)
        => game.Send(player, CommandKind.Buy, target: "merchant", text: item);
}
