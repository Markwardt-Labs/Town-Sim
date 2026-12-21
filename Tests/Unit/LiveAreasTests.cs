namespace Markwardt.TownSim;

/// <summary>Tests that the areas the world is live in are worked out again only when someone changes area or the world changes shape.</summary>
internal sealed class LiveAreasTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Stepping with everyone where they were keeps the very same set, and a player who moves to another area brings a new one.</summary>
    [Test]
    public void TheLiveAreasAreKeptWhileNobodyChangesArea()
    {
        TestGame game = new();
        game.Stand(game.Player, new Cell(30, 30), "overworld");
        IReadOnlySet<string> first = game.Context.Live;

        game.Context.Rouse();
        game.Context.Live.ShouldBeSameAs(first);

        game.Stand(game.Player, new Cell(3, 3), "home");
        game.Context.Rouse();
        game.Context.Live.ShouldNotBeSameAs(first);
        game.Context.Live.ShouldContain(game.State.AreaOf(game.Player));
    }
}
