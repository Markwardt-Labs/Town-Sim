namespace Markwardt.TownSim;

/// <summary>Tests of the alpaca and the quail and what is made of what they give.</summary>
internal sealed class HerdTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A quail is bought into the coop and lays daily; an alpaca into the barn, shorn every third day.</summary>
    [Test]
    public void TheAlpacaAndQuailAreKept()
    {
        game.Arrive("hazel");
        game.World.Projects.Add("coop");
        game.World.Projects.Add("barn");
        game.World.Money = 10_000;
        game.Send(player, CommandKind.BuyAnimal, text: "quail");
        game.Send(player, CommandKind.BuyAnimal, text: "alpaca");
        game.World.Money.ShouldBe(10_000 - 600 - 2600);
        game.World.Count("hay", 10);
        game.World.Weather = Weather.Rain;
        AnimalState quail = game.State.Animals.Single(animal => animal.Kind == "quail");
        AnimalState alpaca = game.State.Animals.Single(animal => animal.Kind == "alpaca");

        game.Services.Ranch.NewDay(game.Context);
        quail.Ready.ShouldBeTrue();
        game.Services.Ranch.NewDay(game.Context);
        alpaca.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        alpaca.Ready.ShouldBeTrue();
    }

    /// <summary>The churn takes quail eggs and the loom weaves fleece.</summary>
    [Test]
    public void MachinesTakeWhatTheyGive()
    {
        (string Machine, string Input, string Output, int Days)[] cases = [("mayo_maker", "quail_egg", "mayonnaise", 1), ("loom", "fleece", "alpaca_cloth", 2)];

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

    /// <summary>Nothing they give is on any shelf, and every new recipe wants some of it, so none can be bought and sold back.</summary>
    [Test]
    public void NothingOfTheirsCanBeBoughtAndSoldBack()
    {
        string[] theirs = ["quail_egg", "fleece", "alpaca_cloth"];
        IEnumerable<string> sold = game.Services.Catalog.Villagers.SelectMany(villager => villager.Stock).Concat(game.Services.Catalog.Caravan).Select(offer => offer.Item);

        sold.Intersect([.. theirs, "deviled_eggs", "nest_noodles", "tapestry"]).ShouldBeEmpty();
        game.Services.Merchant.PriceOf("quail_egg").ShouldBeNull();
        game.Services.Merchant.PriceOf("fleece").ShouldBeNull();

        foreach (string output in (string[])["deviled_eggs", "nest_noodles", "tapestry"])
        {
            game.Services.Catalog.Recipes.Single(recipe => recipe.Output == output).Ingredients.Keys.Intersect(theirs).ShouldNotBeEmpty(output);
        }
    }

    /// <summary>Each animal gives a product that sells for something, so it pays for itself in some finite time.</summary>
    [Test]
    public void TheyPayForThemselvesLikeTheRest()
    {
        foreach (AnimalInfo animal in game.Services.Catalog.Animals.Values)
        {
            float days = (float)animal.Price * animal.Days / game.Services.Catalog.Items[animal.Product].Price;

            float.IsFinite(days).ShouldBeTrue(animal.Id);
            days.ShouldBeGreaterThan(0, animal.Id);
        }
    }

    /// <summary>The new things are taught by neighbors and liked by some of them.</summary>
    [Test]
    public void TheyHaveTeachersAndAdmirers()
    {
        foreach ((string output, string teacher) in (ReadOnlySpan<(string, string)>)[("deviled_eggs", "hazel"), ("nest_noodles", "juniper"), ("tapestry", "samira")])
        {
            game.Services.Catalog.Recipes.Single(recipe => recipe.Output == output).Teacher.ShouldBe(teacher, output);
        }

        foreach (string item in (string[])["quail_egg", "fleece", "alpaca_cloth", "deviled_eggs", "nest_noodles"])
        {
            game.Services.Catalog.Villagers.ShouldContain(villager => villager.Liked.Contains(item), item);
        }
    }
}
