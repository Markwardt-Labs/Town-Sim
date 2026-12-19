namespace Markwardt.TownSim;

/// <summary>Tests of the three chores each villager's child does in turn.</summary>
internal sealed class DutyVarietyTests(Node testScene) : TestClass(testScene)
{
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

    /// <summary>Every villager has three chores, each told differently, and everything they may bring exists.</summary>
    [Test]
    public void EveryVillagerHasThreeChores()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            List<ChoreInfo> chores = [.. catalog.Chores.Where(chore => chore.Villager == villager.Id)];
            chores.Count.ShouldBe(3, villager.Id);
            chores.Select(chore => chore.Deed).ShouldBeUnique(villager.Id);
            chores.ShouldAllBe(chore => chore.Kind != ChoreKind.Fetch || chore.Money > 0 || chore.Finds.Count > 0, villager.Id);
        }

        catalog.Chores.SelectMany(chore => chore.Finds).ShouldAllBe(item => catalog.Items.ContainsKey(item));
        catalog.Chores.Select(chore => chore.Deed).ShouldBeUnique();
        catalog.Chores.ShouldAllBe(chore => chore.Chance > 0 && chore.Chance <= 100 && chore.Count > 0);
    }

    /// <summary>A child's mornings of helping go round their villager parent's three chores in catalog order, and start over.</summary>
    [Test]
    public void ChoresGoRoundInTurn()
    {
        List<ChoreInfo> rowan = [.. game.Services.Catalog.Chores.Where(chore => chore.Villager == "rowan")];
        ChildState child = Born("rowan");

        for (int morning = 0; morning < 4; morning++)
        {
            ChoreInfo chore = rowan[morning % 3];
            int before = chore.Finds.Sum(item => player.Inventory.CountOf(item));
            child.Played.Add(player.Id);
            Dawn();
            game.Messages.ShouldContain(m => m.StartsWith($"{child.Name} {chore.Deed}"), $"morning {morning}");
            chore.Finds.Sum(item => player.Inventory.CountOf(item)).ShouldBeGreaterThan(before);
        }

        child.Helped.ShouldBe(4);
    }

    /// <summary>A morning with no one played with does not use up a chore, and each child has their own turn.</summary>
    [Test]
    public void OnlyHelpingMorningsCountAndEachChildHasTheirOwn()
    {
        ChildState first = Born("rowan");
        ChildState second = Born("rowan");
        Dawn();
        first.Helped.ShouldBe(0);

        first.Played.Add(player.Id);
        Dawn();

        first.Helped.ShouldBe(1);
        second.Helped.ShouldBe(0);
    }

    /// <summary>A chore that brings nothing on the morning still takes its turn.</summary>
    [Test]
    public void AMissedMorningStillMovesOn()
    {
        ChildState child = Born("cassius");
        child.Played.Add(player.Id);
        game.Services.Catalog.Chores.First(chore => chore.Villager == "cassius").Chance.ShouldBe(25);

        Dawn();

        child.Helped.ShouldBe(1);
    }

    /// <summary>Money chores pay the shared purse.</summary>
    [Test]
    public void ALaterChoreMayPayMoney()
    {
        ChildState child = Born("samira");
        child.Helped = 1;
        child.Played.Add(player.Id);
        int money = game.World.Money;

        Dawn();

        game.World.Money.ShouldBe(money + 90);
    }

    private ChildState Born(string villager)
    {
        ChildState child = new() { Id = game.World.NextId++, Name = "Poppy", Player = player.Id, Villager = villager, Born = game.World.Day - 30 };
        game.World.Children.Add(child);
        return child;
    }

    private void Dawn()
        => game.Services.Family.NewDay(game.Context, game.Services.Actions.Map(game.Context, "home"));
}
