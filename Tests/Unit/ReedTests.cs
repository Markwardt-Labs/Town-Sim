namespace Markwardt.TownSim;

/// <summary>Tests of the marsh reeds, which can be cut so they never wall anything in.</summary>
internal sealed class ReedTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();

    /// <summary>A new marsh grows reeds as weeds.</summary>
    [Test]
    public void ReedsAreWeeds()
    {
        MapState marsh = services.Generator.Marsh(5);

        List<MapObject> reeds = [.. marsh.Objects.Values.Where(found => found.Item == "reeds")];

        reeds.ShouldNotBeEmpty();
        reeds.ShouldAllBe(found => found.Kind == ObjectKind.Weed);
    }

    /// <summary>A swing of the sword or the axe clears a reed.</summary>
    [Test]
    public void ReedsCanBeCut()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        MapState marsh = game.State.MapOf("marsh")!;
        int index = marsh.Objects.First(pair => pair.Value.Item == "reeds").Key;
        Cell at = marsh.CellAt(index);
        game.Stand(player, new Cell(at.X - 1, at.Y), "marsh");
        game.State.Enemies.Clear();
        game.Hold(player, "sword");

        game.Use(player, at);

        marsh.ObjectAt(at).ShouldBeNull();
    }
}
