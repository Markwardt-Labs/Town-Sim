namespace Markwardt.TownSim;

/// <summary>Tests of the four-leaf clover in the tall grass.</summary>
internal sealed class CloverTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell tuft = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;

    /// <summary>Clears a patch of the farm to grow tufts on.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Clear(game.Farm, tuft, 4);
    }

    /// <summary>Cutting enough grass turns one up outside winter, and never in winter.</summary>
    [Test]
    public void GrassHidesOneNowAndThen()
    {
        game.World.Day = 1;
        Mow(600);
        Found().ShouldBeGreaterThan(0);
        Found().ShouldBeLessThan(40);

        game.State.Drops.Clear();
        game.Player.Inventory.Remove("four_leaf_clover", Found());
        game.World.Day = 85;
        game.World.Season.ShouldBe(Season.Winter);
        Mow(600);
        Found().ShouldBe(0);
    }

    /// <summary>Every villager is as glad of one as of anything they like, and nobody is ever asked to find one.</summary>
    [Test]
    public void EveryoneIsGladOfOne()
    {
        game.Services.Catalog.Items["four_leaf_clover"].Price.ShouldBeGreaterThan(0);
        new Provisions().Requestable(game.Context, "four_leaf_clover").ShouldBeFalse();

        foreach (VillagerInfo villager in game.Services.Catalog.Villagers)
        {
            villager.Welcomes("four_leaf_clover").ShouldBeTrue(villager.Id);
            game.Services.Social.Appeal(game.Context, villager.Id, "four_leaf_clover").ShouldBe(45, villager.Id);
        }
    }

    private int Found()
        => game.Player.Inventory.CountOf("four_leaf_clover") + game.State.Drops.Where(drop => drop.Item == "four_leaf_clover").Sum(drop => drop.Count);

    private void Mow(int tufts)
    {
        PlayerState player = game.Player;
        game.Stand(player, new Cell(tuft.X - 1, tuft.Y));
        game.Hold(player, "sword");

        for (int cut = 0; cut < tufts; cut++)
        {
            game.Farm.Objects[game.Farm.Index(tuft)] = new MapObject { Kind = ObjectKind.Weed, Item = "tall_grass", Health = 1 };
            game.Use(player, tuft);
        }
    }
}
