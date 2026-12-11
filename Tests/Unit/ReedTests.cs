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

    /// <summary>An older save has its standing reeds made cuttable.</summary>
    [Test]
    public void OldReedsAreMadeCuttable()
    {
        GameState state = services.Simulations.NewWorld(5);
        List<MapObject> reeds = [.. state.Maps["marsh"].Objects.Values.Where(found => found.Item == "reeds")];

        foreach (MapObject found in reeds)
        {
            found.Kind = ObjectKind.Scenery;
        }

        services.Upgrade.Apply(state);

        reeds.ShouldNotBeEmpty();
        reeds.ShouldAllBe(found => found.Kind == ObjectKind.Weed);
    }

    /// <summary>A swing of the sword or the axe clears a reed.</summary>
    [Test]
    public void ReedsCanBeCut()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        MapState marsh = game.State.Maps["marsh"];
        int index = marsh.Objects.First(pair => pair.Value.Item == "reeds").Key;
        Cell at = marsh.CellAt(index);
        game.Stand(player, new Cell(at.X - 1, at.Y), "marsh");
        game.State.Enemies.Clear();
        game.Hold(player, "sword");

        game.Use(player, at);

        marsh.ObjectAt(at).ShouldBeNull();
    }
}
