namespace Markwardt.TownSim;

/// <summary>Tests of choosing the floor and walls of the players' home.</summary>
internal sealed class DecorTests(Node testScene) : TestClass(testScene)
{
    /// <summary>The home is decorated from inside, with a floor and walls from the catalog, for everyone.</summary>
    [Test]
    public void TheHomeIsDecoratedFromInside()
    {
        TestGame game = new();
        PlayerState player = game.Player;

        game.Stand(player, new Cell(14, 34));
        game.Send(player, CommandKind.Decorate, number: 2, text: "floor");
        game.World.FloorStyle.ShouldBe(0);

        game.Stand(player, new Cell(5, 5), "home");
        game.World.Money = 0;
        game.Send(player, CommandKind.Decorate, number: 2, text: "floor");
        game.Send(player, CommandKind.Decorate, number: 5, text: "wall");

        foreach ((string part, int style) in (ReadOnlySpan<(string, int)>)[("floor", -1), ("floor", 22), ("wall", -1), ("wall", 22), ("roof", 1), ("", 1)])
        {
            game.Send(player, CommandKind.Decorate, number: style, text: part);
        }

        game.World.FloorStyle.ShouldBe(2);
        game.World.WallStyle.ShouldBe(5);
        game.World.Money.ShouldBe(0);
    }

    /// <summary>There are twenty-two of each, each with its own tile.</summary>
    /// <returns>A task for the loading.</returns>
    [Test]
    public async Task EveryStyleHasATile()
    {
        TestServices services = new();
        IArt art = (await TestScreens.Load()).Art;
        List<StyleInfo> styles = [.. services.Catalog.Floors, .. services.Catalog.Walls];

        services.Catalog.Floors.Count.ShouldBe(22);
        services.Catalog.Walls.Count.ShouldBe(22);
        styles.Select(style => style.Id).ShouldBeUnique();
        styles.ShouldAllBe(style => art.Has(style.Id));
    }
}
