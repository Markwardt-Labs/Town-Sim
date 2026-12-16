namespace Markwardt.TownSim;

/// <summary>Tests of the goose and the yak and what is made of what they give.</summary>
internal sealed class GooseAndYakTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm, with the rancher moved in and both buildings up.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Arrive("hazel");
        game.World.Projects.Add("coop");
        game.World.Projects.Add("barn");
        game.World.Money = 10_000;
    }

    /// <summary>A goose is kept in the coop and a yak in the barn, each giving its goods every second fed day.</summary>
    [Test]
    public void TheGooseAndYakAreKept()
    {
        game.Send(player, CommandKind.BuyAnimal, text: "goose");
        game.Send(player, CommandKind.BuyAnimal, text: "yak");
        game.World.Money.ShouldBe(10_000 - 1500 - 2800);
        game.World.Count("hay", 10);
        game.World.Weather = Weather.Rain;
        AnimalState goose = game.State.Animals.Single(animal => animal.Kind == "goose");
        AnimalState yak = game.State.Animals.Single(animal => animal.Kind == "yak");
        game.Services.Catalog.Animals["goose"].Home.ShouldBe("coop");
        game.Services.Catalog.Animals["yak"].Home.ShouldBe("barn");

        game.Services.Ranch.NewDay(game.Context);
        goose.Ready.ShouldBeFalse();
        yak.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        goose.Ready.ShouldBeTrue();
        yak.Ready.ShouldBeTrue();
    }

    /// <summary>The churn takes goose eggs, the press yak milk and the cask the cheese that comes of it.</summary>
    [Test]
    public void MachinesTakeWhatTheyGive()
    {
        (string Machine, string Input, string Output, int Days)[] cases = [("mayo_maker", "goose_egg", "goose_mayonnaise", 1), ("cheese_press", "yak_milk", "yak_cheese", 1), ("cask", "yak_cheese", "aged_yak_cheese", 7)];

        foreach ((string machine, string input, string output, int days) in cases)
        {
            MapObject placed = new() { Kind = ObjectKind.Placed, Item = machine, Health = 1 };
            game.Farm.Objects[game.Farm.Index(spot)] = placed;
            game.Hold(player, input);

            game.Send(player, CommandKind.Interact, spot);

            placed.Making.ShouldBe(output);
            placed.Age.ShouldBe(days);
        }
    }

    /// <summary>The new things are taught by neighbors, liked by some of them and worth more cooked than raw.</summary>
    [Test]
    public void TheyHaveTeachersAndAdmirers()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach ((string output, string teacher) in (ReadOnlySpan<(string, string)>)[("frittata", "hazel"), ("butter_tea", "orrin")])
        {
            RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == output);
            recipe.Teacher.ShouldBe(teacher, output);
            catalog.Items[output].Price.ShouldBeGreaterThan(recipe.Ingredients.Sum(part => catalog.Items[part.Key].Price * part.Value), output);
        }

        foreach (string item in (string[])["goose_egg", "yak_milk", "yak_cheese", "goose_mayonnaise", "frittata", "butter_tea"])
        {
            catalog.Villagers.ShouldContain(villager => villager.Liked.Contains(item), item);
        }
    }

    /// <summary>A goose and a yak come back from a save as they were.</summary>
    [Test]
    public void TheyComeBackFromASave()
    {
        game.Send(player, CommandKind.BuyAnimal, text: "goose");
        game.Send(player, CommandKind.BuyAnimal, text: "yak");
        GameJson json = new();

        GameState loaded = json.Read<GameState>(json.Write(game.State))!;

        loaded.Animals.Select(animal => animal.Kind).ShouldBe(["goose", "yak"]);
    }
}
