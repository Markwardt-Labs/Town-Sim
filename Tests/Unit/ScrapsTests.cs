#if DEBUG
namespace Markwardt.TownSim;

/// <summary>Tests of what the game says flies from a tool or from what is picked.</summary>
internal sealed class ScrapsTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 45, 36);
    private TestGame game = null!;

    /// <summary>Starts a game with a clear patch beside the farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Clear(game.Farm, spot, 3);
        game.Stand(game.Player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A tree sheds and splinters under the axe, and a stump only splinters.</summary>
    [Test]
    public void TheAxeThrowsSplinters()
    {
        game.Hold(game.Player, "axe");
        Put(ObjectKind.Tree, "tree_oak", 20);
        game.Use(game.Player, spot);
        Thrown().ShouldBe(["leaf", "splinter"], ignoreOrder: true);

        Put(ObjectKind.Stump, "stump", 20);
        game.Context.Events.Clear();
        game.Use(game.Player, spot);
        Thrown().ShouldBe(["splinter"]);
    }

    /// <summary>A weed is cut into blades.</summary>
    [Test]
    public void AWeedIsCut()
    {
        game.Hold(game.Player, "axe");
        Put(ObjectKind.Weed, "weed", 1);
        game.Use(game.Player, spot);
        Thrown().ShouldContain("cut");
    }

    /// <summary>A ripe crop and a wild thing each have their own flourish as they are picked.</summary>
    [Test]
    public void PickingHasAFlourish()
    {
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState { Crop = "parsnip", Days = 99 };
        game.Send(game.Player, CommandKind.Interact, spot);
        Thrown().ShouldContain("harvest");

        game.Clear(game.Farm, spot, 3);
        Put(ObjectKind.Forage, "daffodil", 1);
        game.Context.Events.Clear();
        game.Send(game.Player, CommandKind.Interact, spot);
        Thrown().ShouldContain("pluck");
    }

    /// <summary>A crop tugged at with the pickaxe throws up earth, not stone.</summary>
    [Test]
    public void PullingACropThrowsEarth()
    {
        game.Hold(game.Player, "pickaxe");
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState { Crop = "parsnip" };
        game.Use(game.Player, spot);
        Thrown().ShouldBe(["clods"]);
    }

    private void Put(ObjectKind kind, string item, int health)
        => game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = kind, Item = item, Health = health };

    private List<string> Thrown()
        => [.. game.Context.Events.Where(happened => happened.Kind == SimEventKind.Effect && happened.Text != "heart" && happened.Text != "levelup").Select(happened => happened.Text)];
}
#endif
