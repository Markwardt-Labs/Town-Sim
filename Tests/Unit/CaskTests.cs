namespace Markwardt.TownSim;

/// <summary>Tests of ageing drinks and cheese in a cask.</summary>
internal sealed class CaskTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;
    private MapObject cask = null!;

    /// <summary>Sets a cask down beside a player.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Hold(player, "cask");
        game.Send(player, CommandKind.Use, spot);
        cask = game.Farm.ObjectAt(spot)!;
        game.Run(0.4f);
    }

    /// <summary>Every wine, both cheeses and both ales age a week into something worth twice as much.</summary>
    [Test]
    public void EveryDrinkAndCheeseHasAnAgedForm()
    {
        IReadOnlyDictionary<string, ItemInfo> items = game.Services.Catalog.Items;
        List<MachineRecipe> recipes = [.. game.Services.Catalog.Machines.Where(recipe => recipe.Machine == "cask")];
        List<string> young = [.. items.Keys.Where(id => id.StartsWith("wine_", StringComparison.Ordinal)), "cheese", "goat_cheese", "yak_cheese", "ale", "pale_ale"];

        young.Count.ShouldBeGreaterThan(4);
        recipes.Select(recipe => recipe.Input!).ShouldBe(young, ignoreOrder: true);

        foreach (MachineRecipe recipe in recipes)
        {
            recipe.Output.ShouldBe("aged_" + recipe.Input);
            recipe.Days.ShouldBe(7);
            recipe.InputCount.ShouldBe(1);
            recipe.Count.ShouldBe(1);
            items[recipe.Output].Price.ShouldBe(items[recipe.Input!].Price * 2, recipe.Output);
            items[recipe.Output].Price.ShouldBePositive(recipe.Output);
            items[recipe.Output].Name.ShouldBe("Aged " + items[recipe.Input!].Name);
            items[recipe.Output].Kind.ShouldBe(ItemKind.Artisan);
        }
    }

    /// <summary>A cheese put in comes out aged after seven nights, and not before.</summary>
    [Test]
    public void ACheeseAgesAWeek()
    {
        game.Hold(player, "cheese", 2);
        Interact();
        cask.Making.ShouldBe("aged_cheese");
        cask.Age.ShouldBe(7);
        player.Inventory.CountOf("cheese").ShouldBe(1);

        for (int night = 0; night < 6; night++)
        {
            game.Services.Machines.NewDay(game.Context);
        }

        game.Hold(player, null);
        Interact();
        game.Messages.ShouldContain("The cask needs 1 more day.");
        player.Inventory.CountOf("aged_cheese").ShouldBe(0);

        game.Services.Machines.NewDay(game.Context);
        game.Hold(player, null);
        Interact();

        player.Inventory.CountOf("aged_cheese").ShouldBe(1);
        cask.Making.ShouldBeNull();
        game.World.Total("artisan").ShouldBe(1);
    }

    /// <summary>Something that will not age is refused with a word about what will, and an empty cask stays empty.</summary>
    [Test]
    public void OtherThingsAreRefused()
    {
        game.Hold(player, "parsnip");
        Interact();
        game.Services.Machines.NewDay(game.Context);

        cask.Making.ShouldBeNull();
        player.Inventory.CountOf("parsnip").ShouldBe(1);
        game.Messages.ShouldContain("Hold a wine, ale or cheese to put in the cask.");
    }

    /// <summary>Tamsin teaches the cask.</summary>
    [Test]
    public void TheCaskCanBeCrafted()
        => game.Services.Catalog.Recipes.Single(recipe => recipe.Output == "cask").Teacher.ShouldBe("tamsin");

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);
}
