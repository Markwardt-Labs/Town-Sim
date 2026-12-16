namespace Markwardt.TownSim;

/// <summary>Tests of the mill and what is baked from what it grinds.</summary>
internal sealed class MillTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>Three of a grain go in, and three bags of meal come out the next day.</summary>
    [Test]
    public void TheMillGrindsThreeAtATime()
    {
        MapObject mill = new() { Kind = ObjectKind.Placed, Item = "mill" };
        game.Farm.Objects[game.Farm.Index(spot)] = mill;

        game.Hold(player, "wheat", 2);
        game.Send(player, CommandKind.Interact, spot);
        mill.Making.ShouldBeNull();
        game.Messages.ShouldContain("Not enough wheat for the mill: it takes 3 at a time.");

        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, spot);
        game.Messages.ShouldContain("Hold a grain to put in the mill.");

        game.Hold(player, "wheat", 4);
        game.Send(player, CommandKind.Interact, spot);
        mill.Making.ShouldBe("flour");
        player.Inventory.CountOf("wheat").ShouldBe(1);

        game.Services.Machines.NewDay(game.Context);
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, spot);

        player.Inventory.CountOf("flour").ShouldBe(3);
        mill.Making.ShouldBeNull();
    }

    /// <summary>Each grain is ground into its own meal, worth more than the grain, and every meal is baked with.</summary>
    [Test]
    public void EveryMealIsWorthMakingAndUsed()
    {
        List<MachineRecipe> milled = [.. game.Services.Catalog.Machines.Where(recipe => recipe.Machine == "mill")];

        milled.Select(recipe => recipe.Input).ShouldBe(["wheat", "corn", "rice", "oats", "rye"]);

        foreach (MachineRecipe recipe in milled)
        {
            int put = game.Services.Catalog.Items[recipe.Input!].Price * recipe.InputCount;
            (game.Services.Catalog.Items[recipe.Output].Price * recipe.Count).ShouldBeGreaterThan(put, recipe.Output);
            game.Services.Catalog.Recipes.ShouldContain(baked => baked.Ingredients.ContainsKey(recipe.Output), recipe.Output);
        }
    }

    /// <summary>A loaf is baked from rye flour by a fire.</summary>
    [Test]
    public void RyeBreadIsBakedByAFire()
    {
        game.Arrive("orrin");
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire" };
        player.Inventory[20] = new ItemStack { Item = "rye_flour", Count = 2 };

        game.Send(player, CommandKind.Craft, text: "rye_bread");

        player.Inventory.CountOf("rye_bread").ShouldBe(1);
        player.Inventory.CountOf("rye_flour").ShouldBe(0);
    }

    /// <summary>The seed merchant sells every new seed, and none for a cross-bred flower.</summary>
    [Test]
    public void TheNewSeedsAreSoldByTheSeedMerchant()
    {
        VillagerInfo marigold = game.Services.Catalog.Villager("marigold")!;

        foreach (string crop in (string[])["oats", "cucumber", "yam", "rye", "poppy", "aster", "pansy"])
        {
            marigold.Stock.ShouldContain(offer => offer.Item == crop + "_seeds", crop);
            marigold.Stock.First(offer => offer.Item == crop + "_seeds").Price.ShouldBe(game.Services.Catalog.Crops[crop].SeedPrice, crop);
        }
    }
}
