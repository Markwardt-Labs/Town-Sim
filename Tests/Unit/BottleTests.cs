namespace Markwardt.TownSim;

/// <summary>Tests of the messages in bottles.</summary>
internal sealed class BottleTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Bottles come up now and then, and never more than there are notes left.</summary>
    [Test]
    public void BottlesStopAtTheLastNote()
    {
        for (int cast = 0; cast < 2000; cast++)
        {
            game.Services.Bottles.Find(game.Context, player);
        }

        player.Inventory.CountOf("message_bottle").ShouldBe(game.Services.Catalog.Bottles.Count);
    }

    /// <summary>Using a held bottle reads the next note and hands over what came with it.</summary>
    [Test]
    public void ReadingGoesInOrderWithPresents()
    {
        game.Hold(player, "message_bottle", 3);
        game.Use(player, new Cell((int)player.X, (int)player.Y));
        game.Use(player, new Cell((int)player.X, (int)player.Y));

        game.World.Bottles.ShouldBe(2);
        game.World.Total("bottles").ShouldBe(2);
        player.Inventory.CountOf("message_bottle").ShouldBe(1);
        player.Inventory.CountOf("bait").ShouldBe(10);
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.OpenBottle).Select(happened => (int)happened.X).ShouldBe([0, 1]);
    }

    /// <summary>A bottle left over once every note is read holds nothing.</summary>
    [Test]
    public void ASpareBottleIsPulp()
    {
        game.World.Bottles = game.Services.Catalog.Bottles.Count;
        game.Hold(player, "message_bottle");
        game.Use(player, new Cell((int)player.X, (int)player.Y));

        player.Inventory.CountOf("message_bottle").ShouldBe(0);
        game.Messages.ShouldContain("The paper inside has gone to pulp.");
    }

    /// <summary>Every present in a bottle is a real item.</summary>
    [Test]
    public void PresentsAreReal()
        => game.Services.Catalog.Bottles.ShouldAllBe(note => note.Count > 0 && (note.Gift == null || game.Services.Catalog.Items.ContainsKey(note.Gift)));
}
