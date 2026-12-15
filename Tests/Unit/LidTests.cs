#if DEBUG
namespace Markwardt.TownSim;

/// <summary>The lids of chests and the shipping bin go up when something goes in or is looked for.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class LidTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a new world for each test.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Selling into the bin lifts its lid, and offering it what nobody buys does not.</summary>
    [Test]
    public void TheBinOpensForWhatItTakes()
    {
        PlayerState player = game.Player;
        Cell bin = game.Farm.CellAt(game.Farm.Objects.First(pair => pair.Value.Kind == ObjectKind.ShippingBin).Key);
        game.Stand(player, new Cell(bin.X, bin.Y + 1));

        game.Hold(player, "axe");
        game.Send(player, CommandKind.Interact, bin);
        game.Context.Events.ShouldNotContain(happened => happened.Text == "lid");

        game.Hold(player, "wood", 3);
        game.Send(player, CommandKind.Interact, bin);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "lid");
    }

    /// <summary>A chest that is looked into lifts its lid.</summary>
    [Test]
    public void AChestOpensWhenLookedInto()
    {
        PlayerState player = game.Player;
        MapState home = game.State.Maps["home"];
        (int index, MapObject _) = home.Objects.First(pair => pair.Value.Item == "chest");
        Cell chest = home.CellAt(index);
        game.Stand(player, new Cell(chest.X, chest.Y + 1), "home");

        game.Send(player, CommandKind.Interact, chest);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "lid" && happened.X == chest.X && happened.Y == chest.Y);
    }

    /// <summary>A treasure chest, which is gone once looted, is sent as looted so that it can be seen opening.</summary>
    [Test]
    public void ATreasureChestIsSeenToOpen()
    {
        PlayerState player = game.Player;
        Cell chest = new(30, 30);
        game.Clear(game.Farm, chest);
        game.Farm.Objects[game.Farm.Index(chest)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 2 };
        game.Stand(player, new Cell(chest.X, chest.Y + 1));

        game.Send(player, CommandKind.Interact, chest);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "looted");
        game.Farm.ObjectAt(chest).ShouldBeNull();
    }
}
#endif
