namespace Markwardt.TownSim;

/// <summary>Tests of acorns and pinecones: dropped by felled trees and sown for new ones.</summary>
internal sealed class SeedTreeTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>One felled oak or pine in five leaves its seed.</summary>
    [Test]
    public void FelledTreesSometimesLeaveSeed()
    {
        Fell("tree_oak", 19).ShouldContain("acorn");
        Fell("tree_pine", 19).ShouldContain("pinecone");
        Fell("tree_oak", 20).ShouldNotContain("acorn");
        Fell("tree_pine", 20).ShouldNotContain("pinecone");
    }

    /// <summary>A sown seed comes up on the fourth dawn as the tree it came from.</summary>
    [Test]
    public void SeedGrowsTrueToItsKind()
    {
        foreach ((string seed, string tree, int roll) in (ReadOnlySpan<(string, string, int)>)[("acorn", "tree_oak", 0), ("pinecone", "tree_pine", 1)])
        {
            Setup();
            Sow(seed, spot);
            MapObject sapling = game.Farm.ObjectAt(spot)!;
            sapling.Kind.ShouldBe(ObjectKind.Sapling);
            player.Inventory.CountOf(seed).ShouldBe(1);

            for (int night = 0; night < 4; night++)
            {
                sapling.Kind.ShouldBe(ObjectKind.Sapling);
                game.Services.Days.Advance(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)));
            }

            sapling.Kind.ShouldBe(ObjectKind.Tree);
            sapling.Item.ShouldBe(tree);
            sapling.Yield.ShouldBe(0);
            sapling.Health.ShouldBe(6);
        }
    }

    /// <summary>Seed is not spent on tilled ground, on someone's feet or away from the settlement.</summary>
    [Test]
    public void SeedNeedsFreeGround()
    {
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState();
        Sow("acorn", spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("acorn").ShouldBe(2);

        Cell under = new(spot.X - 1, spot.Y);
        Sow("acorn", under);
        game.Farm.ObjectAt(under).ShouldBeNull();
        player.Inventory.CountOf("acorn").ShouldBe(2);

        game.Stand(player, new Cell(2, 4), "home");
        Sow("acorn", TestAt.Of("settlement", 3, 4));
        game.State.Maps["home"].ObjectAt(new Cell(3, 4)).ShouldBeNull();
        player.Inventory.CountOf("acorn").ShouldBe(2);
    }

    private void Sow(string seed, Cell cell)
    {
        game.Hold(player, seed, 2);
        game.Use(player, cell);
    }

    private List<string> Fell(string tree, int roll)
    {
        game.State.Drops.Clear();
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Tree, Item = tree, Health = 1 };
        game.Hold(player, "axe");
        player.Activity = PlayerActivity.Idle;
        game.Services.Actions.Use(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)), player, spot);
        game.Farm.ObjectAt(spot)!.Kind.ShouldBe(ObjectKind.Stump);
        return [.. game.State.Drops.Select(drop => drop.Item)];
    }
}
