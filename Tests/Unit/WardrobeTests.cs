namespace Markwardt.TownSim;

/// <summary>Tests of the looks farmers start with and change at home.</summary>
internal sealed class WardrobeTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Each new farmer gets a look nobody else wears, while there is one.</summary>
    [Test]
    public void NewFarmersLookDifferent()
    {
        TestGame game = new(7, "A", "B", "C", "D", "E", "F", "G", "H");

        game.State.Players.Values.Select(player => player.Look).ShouldBe(Enumerable.Range(0, 8), ignoreOrder: true);

        game.Simulation.Join("I");
        game.State.Players.Values.Last().Look.ShouldBeInRange(0, 7);
    }

    /// <summary>A look someone else changed out of is free for the next to join.</summary>
    [Test]
    public void AFreedLookIsGivenAgain()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState ada = game.Player;
        game.Stand(ada, new Cell(5, 5), "home");
        game.Send(ada, CommandKind.Dress, number: 5);

        game.Simulation.Join("Cy");

        game.State.Players.Values.Last().Look.ShouldBe(0);
    }

    /// <summary>Clothes are changed at home, to one of the eight looks.</summary>
    [Test]
    public void ClothesAreChangedAtHome()
    {
        TestGame game = new();
        PlayerState player = game.Player;

        game.Stand(player, new Cell(14, 34));
        game.Send(player, CommandKind.Dress, number: 3);
        player.Look.ShouldBe(0);

        game.Stand(player, new Cell(5, 5), "home");
        game.Send(player, CommandKind.Dress, number: 7);
        player.Look.ShouldBe(7);
        game.Send(player, CommandKind.Dress, number: 8);
        game.Send(player, CommandKind.Dress, number: -1);
        player.Look.ShouldBe(7);
    }
}
