namespace Markwardt.TownSim;

/// <summary>Tests of mends to what neighbors ask for and give.</summary>
internal sealed class NeighborMendTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>The caravan master asks in words for the chitin the errand takes, not for the river shells it does not.</summary>
    [Test]
    public void TheCaravanErrandNamesWhatItTakes()
    {
        ErrandInfo errand = game.Services.Catalog.Errands.Single(known => known.Villager == "samira");

        errand.Needs.Keys.ShouldContain("chitin");
        errand.Ask.ShouldContain("chitin");
        errand.Ask.ShouldNotContain("shell");
    }

    /// <summary>Someone crowned before a new neighbor came is not handed a second crown for that errand.</summary>
    [Test]
    public void ASecondCrownIsNotGiven()
    {
        PlayerState player = game.Player;
        game.Arrive("samira");
        player.Hat = "crown";
        player.Errands.UnionWith(game.Services.Catalog.Errands.Select(errand => errand.Villager).Where(villager => villager != "samira"));
        player.Relationship("samira").Points = 1000;
        player.Relationship("samira").Level = 2;
        int slot = 20;

        foreach ((string item, int count) in game.Services.Catalog.Errands.Single(errand => errand.Villager == "samira").Needs)
        {
            player.Inventory[slot++] = new ItemStack { Item = item, Count = count };
        }

        game.Send(player, CommandKind.Errand, text: "samira");

        player.Errands.ShouldContain("samira");
        player.Inventory.CountOf("silk_turban").ShouldBe(1);
        player.Inventory.CountOf("crown").ShouldBe(0);
    }
}
