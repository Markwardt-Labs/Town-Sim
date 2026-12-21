namespace Markwardt.TownSim;

/// <summary>Tests of giving gems and relics to the collection.</summary>
internal sealed class MuseumTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Only the scholar takes pieces, each kind once, and only gems and relics.</summary>
    [Test]
    public void OnlyNewPiecesAreTaken()
    {
        player.Inventory[20] = new ItemStack { Item = "ruby", Count = 2 };
        Donate(20);
        game.World.Collection.ShouldBeEmpty("there is no scholar yet");

        game.Arrive("cassius");
        player.Inventory[21] = new ItemStack { Item = "wood", Count = 2 };
        Donate(21);
        Donate(35);
        Donate(-1);
        Donate(99);
        game.World.Collection.ShouldBeEmpty();

        Donate(20);
        game.World.Collection.ShouldBe(["ruby"]);
        player.Inventory.CountOf("ruby").ShouldBe(1);
        player.Relationship("cassius").Points.ShouldBe(100);
        game.Messages.ShouldContain($"Ada added the ruby to the collection (1/{game.Services.Catalog.Collectibles.Count}).");

        Donate(20);
        player.Inventory.CountOf("ruby").ShouldBe(1);
        player.Relationship("cassius").Points.ShouldBe(100);
    }

    /// <summary>Every third piece pays, and the last pays most.</summary>
    [Test]
    public void TheCollectionPaysAsItFills()
    {
        game.Arrive("cassius");
        game.World.Money = 0;
        List<int> purses = [];

        foreach (string piece in game.Services.Catalog.Collectibles)
        {
            player.Inventory[20] = new ItemStack { Item = piece, Count = 1 };
            Donate(20);
            player.Inventory[20].ShouldBeNull(piece);
            purses.Add(game.World.Money);
        }

        int pieces = game.Services.Catalog.Collectibles.Count;
        int paid = 0;
        List<int> expected = [];

        for (int piece = 1; piece <= pieces; piece++)
        {
            paid += piece == pieces ? 5000 : piece % 3 == 0 ? piece * 250 : 0;
            expected.Add(paid);
        }

        purses.Last().ShouldBeGreaterThanOrEqualTo(expected.Last());
        purses.Zip(expected, (purse, due) => purse >= due).ShouldAllBe(enough => enough);
        game.Messages.ShouldContain("The collection is complete! A grateful academy sends 5000g.");
        game.Messages.ShouldContain("A patron admires the collection and sends 750g.");
    }

    private void Donate(int slot)
        => game.Send(player, CommandKind.Donate, number: slot);
}
