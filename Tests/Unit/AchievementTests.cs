namespace Markwardt.TownSim;

/// <summary>Tests of the settlement's milestones.</summary>
internal sealed class AchievementTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a settlement.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Reaching a goal pays and announces once, however long it stays reached.</summary>
    [Test]
    public void AGoalPaysOnce()
    {
        int money = game.World.Money;
        game.World.Count("harvest", 49);
        game.Run(0.6f);
        game.World.Achievements.ShouldBeEmpty();
        game.Context.Events.Clear();

        game.World.Count("harvest");
        game.Run(0.5f);
        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldBe(["harvest"]);
        game.World.Money.ShouldBe(money + 300);
        game.Messages.ShouldHaveSingleItem().ShouldBe("Achievement: Green Thumb! Harvest 50 crops. (300g)");
        game.World.Journal[^1].ShouldContain("Green Thumb");
    }

    /// <summary>Goals passed together are all paid, and one total may serve two goals.</summary>
    [Test]
    public void EveryGoalPassedIsPaid()
    {
        int money = game.World.Money;
        game.World.Count("harvest", 600);

        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldBe(["harvest", "harvest_big"], true);
        game.World.Money.ShouldBe(money + 2300);
    }

    /// <summary>Welcoming, housing and feeding neighbors each have a goal of their own.</summary>
    [Test]
    public void TheSettlementHasItsOwnGoals()
    {
        game.World.Count("recruited", 10);
        game.World.Count("upgrades", 5);
        game.World.Count("fed", 100);

        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldBe(["recruits", "homes", "hosting"], true);
    }

    /// <summary>The check runs even while the clock stands still.</summary>
    [Test]
    public void AGoalPaysWhilePaused()
    {
        game.Player.InMenu = true;
        game.World.Count("slain_wyrm");

        game.Run(0.1f);

        game.World.Achievements.ShouldContain("wyrm");
    }

    /// <summary>Selling counts toward the merchant's goal.</summary>
    [Test]
    public void SellingCounts()
    {
        PlayerState player = game.Player;
        game.World.Count("sold", 999);
        player.Inventory[15] = new ItemStack { Item = "wood", Count = 2 };

        game.Send(player, CommandKind.Sell, number: 15, other: 2);
        game.Run(0.1f);

        game.World.Achievements.ShouldContain("sold");
    }
}
