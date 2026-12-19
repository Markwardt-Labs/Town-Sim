namespace Markwardt.TownSim;

/// <summary>Tests of grown children helping around the farm.</summary>
internal sealed class ChoreTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world on a day well into the year.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.World.Day = 40;
    }

    /// <summary>A child helps only once old enough, and only after a day on which someone played with them.</summary>
    [Test]
    public void OnlyAGrownAndHappyChildHelps()
    {
        ChildState child = Born("rowan", 10);
        child.Played.Add(player.Id);
        Dawn();
        player.Inventory.CountOf("wood").ShouldBe(0);

        child.Born = game.World.Day - 30;
        Dawn();
        player.Inventory.CountOf("wood").ShouldBe(0);

        child.Played.Add(player.Id);
        Dawn();
        player.Inventory.CountOf("wood").ShouldBe(8);
        child.Played.ShouldBeEmpty();
        game.Messages.ShouldContain($"{child.Name} stacked offcuts from the workshop: Wood x8.");
    }

    /// <summary>The day a child becomes old enough is announced.</summary>
    [Test]
    public void ComingOfAgeIsAnnounced()
    {
        Born("rowan", 28);
        Dawn();

        game.Messages.ShouldContain("Poppy is old enough to help out now.");
    }

    /// <summary>A gardener's child waters dry crops, a rancher's child pets the animals and a trader's brings money.</summary>
    [Test]
    public void EachTakesAfterTheirParent()
    {
        game.Clear(game.Farm, field);
        game.Farm.Soil[game.Farm.Index(field)] = new SoilState { Crop = "tomato" };
        game.State.Animals.Add(new AnimalState { Id = 1, Kind = "chicken", Name = "Pip" });
        Born("marigold", 30).Played.Add(player.Id);
        Born("hazel", 30).Played.Add(player.Id);
        Born("samira", 30).Played.Add(player.Id);
        int money = game.World.Money;

        Dawn();

        game.Farm.SoilAt(field)!.Watered.ShouldBeTrue();
        game.State.Animals[0].Petted.ShouldBeTrue();
        game.State.Animals[0].Affection.ShouldBe(10);
        game.World.Money.ShouldBe(money + 60);
    }

    /// <summary>Every villager's child has chores, and whatever they may bring exists.</summary>
    [Test]
    public void EveryChildHasAChore()
    {
        Catalog catalog = game.Services.Catalog;
        catalog.Chores.Select(chore => chore.Villager).Distinct().ShouldBe(catalog.Villagers.Select(villager => villager.Id), ignoreOrder: true);
        catalog.Chores.SelectMany(chore => chore.Finds).ShouldAllBe(item => catalog.Items.ContainsKey(item));
        catalog.Chores.ShouldAllBe(chore => chore.Kind != ChoreKind.Fetch || chore.Money > 0 || chore.Finds.Count > 0);

        foreach (string villager in catalog.Chores.Select(chore => chore.Villager).Distinct())
        {
            Born(villager, 30).Played.Add(player.Id);
        }

        Dawn();
    }

    private ChildState Born(string villager, int age)
    {
        ChildState child = new() { Id = game.World.NextId++, Name = "Poppy", Player = player.Id, Villager = villager, Born = game.World.Day - age };
        game.World.Children.Add(child);
        return child;
    }

    private void Dawn()
        => game.Services.Family.NewDay(game.Context, game.Services.Actions.Map(game.Context, "home"));
}
