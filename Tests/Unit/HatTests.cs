namespace Markwardt.TownSim;

/// <summary>Tests of wearing hats and where each one comes from.</summary>
internal sealed class HatTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A hat is worn from the pack, swapped for another and taken off again.</summary>
    [Test]
    public void AHatIsWornSwappedAndTakenOff()
    {
        player.Inventory[15] = new ItemStack { Item = "straw_hat", Count = 1 };
        player.Inventory[16] = new ItemStack { Item = "crown", Count = 1 };

        Equip(15);
        player.Hat.ShouldBe("straw_hat");
        player.Inventory[15].ShouldBeNull();

        Equip(16);
        player.Hat.ShouldBe("crown");
        player.Inventory[16]!.Item.ShouldBe("straw_hat");

        Equip(-2);
        player.Hat.ShouldBeNull();
        player.Inventory.CountOf("crown").ShouldBe(1);

        Equip(-2);
        player.Inventory.CountOf("crown").ShouldBe(1);
    }

    /// <summary>A hat and a ring are worn together, and each is taken off by its own number.</summary>
    [Test]
    public void AHatAndARingAreWornTogether()
    {
        player.Inventory[15] = new ItemStack { Item = "straw_hat", Count = 1 };
        player.Inventory[16] = new ItemStack { Item = "ruby_ring", Count = 1 };

        Equip(15);
        Equip(16);
        player.Hat.ShouldBe("straw_hat");
        player.Ring.ShouldBe("ruby_ring");

        Equip(-1);
        player.Ring.ShouldBeNull();
        player.Hat.ShouldBe("straw_hat");

        Equip(player.Inventory.FindIndex(stack => stack?.Item == "ruby_ring"));
        Equip(-2);
        player.Hat.ShouldBeNull();
        player.Ring.ShouldBe("ruby_ring");
    }

    /// <summary>With a full pack a worn hat stays on, but one carried can still be swapped for it.</summary>
    [Test]
    public void AFullPackKeepsTheHatOn()
    {
        player.Hat = "crown";

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "axe", Count = 1 };
        }

        Equip(-2);
        player.Hat.ShouldBe("crown");
        game.Messages.ShouldContain("Your pack is full.");

        player.Inventory[15] = new ItemStack { Item = "straw_hat", Count = 1 };
        Equip(15);
        player.Hat.ShouldBe("straw_hat");
        player.Inventory[15]!.Item.ShouldBe("crown");
    }

    /// <summary>A hat cannot be stacked, given, sold, shipped or thrown away.</summary>
    [Test]
    public void AHatIsOnlyForWearing()
    {
        ItemInfo hat = game.Services.Catalog.Items["straw_hat"];
        hat.Stacks.ShouldBeFalse();
        hat.IsGift.ShouldBeFalse();
        hat.Price.ShouldBe(0);

        player.Inventory.Add(hat);
        player.Inventory.Add(hat);
        player.Inventory.Count(slot => slot?.Item == "straw_hat").ShouldBe(2);

        game.Arrive("marigold");
        game.Hold(player, "straw_hat");
        int money = game.World.Money;

        game.Services.Social.Give(game.Context, player, "marigold").ShouldBeFalse();
        game.Send(player, CommandKind.Sell, number: 11, other: 1);
        game.Send(player, CommandKind.Trash, number: 11);

        game.World.Money.ShouldBe(money);
        player.Inventory[11]!.Item.ShouldBe("straw_hat");

        Cell bin = game.Farm.CellAt(game.Farm.Objects.First(pair => pair.Value.Kind == ObjectKind.ShippingBin).Key);
        game.Stand(player, new Cell(bin.X, bin.Y + 1));
        game.Send(player, CommandKind.Interact, bin);

        player.Inventory[11]!.Item.ShouldBe("straw_hat");
        game.Messages.ShouldContain("Nobody will buy that.");
    }

    /// <summary>Juniper sells a party hat, and the merchant's calendar knows the two it carries.</summary>
    [Test]
    public void SomeHatsAreBought()
    {
        game.Arrive("juniper");
        game.World.Money = 1000;

        game.Send(player, CommandKind.Buy, text: "party_hat", target: "juniper");

        player.Inventory.CountOf("party_hat").ShouldBe(1);
        game.World.Money.ShouldBe(700);
        game.Services.Merchant.PriceOf("top_hat").ShouldBe(3000);
        game.Services.Merchant.PriceOf("bandana").ShouldBe(400);

        game.World.Money = 400;
        game.World.Wares.Add(new ShopItem { Item = "bandana", Price = 400 });
        game.Send(player, CommandKind.Buy, text: "bandana", target: "merchant");
        player.Inventory.CountOf("bandana").ShouldBe(1);
        game.World.Money.ShouldBe(0);
    }

    /// <summary>Every hat can be had one way: an errand, a shop, the merchant, a tally, a recipe, a deed or a contest.</summary>
    [Test]
    public void EveryHatCanBeHad()
    {
        Catalog catalog = game.Services.Catalog;
        List<string> hats = [.. catalog.Items.Values.Where(item => item.Kind == ItemKind.Hat).Select(item => item.Id)];
        List<string> sources =
        [
            .. catalog.Errands.Select(errand => errand.Hat),
            .. catalog.Villagers.SelectMany(villager => villager.Stock).Select(offer => offer.Item).Where(hats.Contains),
            .. hats.Where(hat => game.Services.Merchant.PriceOf(hat) is not null),
            .. catalog.Hunts.Select(hunt => hunt.Gift).Where(hats.Contains),
            .. catalog.Recipes.Select(recipe => recipe.Output).Where(hats.Contains),
            .. catalog.SupperRanks.Select(rank => rank.Hat ?? "").Where(hats.Contains),
            "crown", "horned_helm", "barrow_crown", "pirate_hat", "bunny_ears", "witch_hat", "champion_helm", "lantern_hat",
        ];

        hats.Count.ShouldBe(41);
        sources.ShouldBe(hats, ignoreOrder: true);
    }

    /// <summary>What is worn survives being written out and read back, as saves and the network do.</summary>
    [Test]
    public void AHatAndErrandsAreKept()
    {
        player.Hat = "crown";
        player.Errands.Add("rowan");

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.Players[player.Id].Hat.ShouldBe("crown");
        read.Players[player.Id].Errands.ShouldBe(["rowan"]);
    }

    private void Equip(int slot)
        => game.Send(player, CommandKind.Equip, number: slot);
}
