namespace Markwardt.TownSim;

/// <summary>Tests of a storyteller's chest on a floor that has one of its own.</summary>
internal sealed class StrayChestTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Opening it does not use up the floor's weekly chest.</summary>
    [Test]
    public void AStrayChestLeavesTheFloorsOwn()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.World.Cleared.Add("rockslide");
        MapState floor = game.Services.Actions.Map(game.Context, "mine5");
        Cell here = floor.Places["spawn"];
        Cell chest = new(here.X + 1, here.Y);
        game.Stand(player, here, "mine5");
        floor.Objects[floor.Index(chest)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 2 };

        game.Send(player, CommandKind.Interact, chest);

        floor.ObjectAt(chest).ShouldBeNull();
        game.World.Total("looted_5").ShouldBe(0);

        floor.Objects[floor.Index(chest)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1 };
        game.Send(player, CommandKind.Interact, chest);
        game.World.Total("looted_5").ShouldBe(game.World.Day);
    }
}
