namespace Markwardt.TownSim;

/// <summary>Tests of the reward for a whole collection when it has since grown.</summary>
internal sealed class CollectionRewardTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A save that finished the collection before it grew is not paid for it again.</summary>
    [Test]
    public void AnOlderCompletionIsNotPaidTwice()
    {
        TestGame game = new();
        game.World.Collection.UnionWith(game.Services.Catalog.Collectibles.Where(item => item != "star_shard"));
        game.State.Villagers.Remove("ione");
        game.Services.Upgrade.Apply(game.State);

        Donate(game).ShouldBe(0);
    }

    /// <summary>A collection finished now pays, though it was loaded with only the star shard missing.</summary>
    [Test]
    public void ACurrentCompletionIsStillPaid()
    {
        TestGame game = new();
        game.World.Collection.UnionWith(game.Services.Catalog.Collectibles.Where(item => item != "star_shard"));
        game.Services.Upgrade.Apply(game.State);

        Donate(game).ShouldBe(5000);
    }

    private int Donate(TestGame game)
    {
        game.Arrive("cassius");
        game.Player.Inventory[0] = new ItemStack { Item = "star_shard", Count = 1 };
        int money = game.World.Money;
        game.Send(game.Player, CommandKind.Donate, number: 0);
        game.World.Collection.ShouldContain("star_shard");
        return game.World.Money - money;
    }
}
