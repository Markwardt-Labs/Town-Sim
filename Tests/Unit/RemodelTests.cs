namespace Markwardt.TownSim;

/// <summary>Tests that those indoors are not left standing in new furniture when the house grows.</summary>
internal sealed class RemodelTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A husband or wife moves to the middle of the room and a child out of the way.</summary>
    [Test]
    public void ThoseIndoorsAreMovedClear()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Arrive("rowan");
        game.Services.Actions.Map(game.Context, "home");
        VillagerState spouse = game.State.Villagers["rowan"];
        spouse.Map = "home";
        spouse.X = 0.5f;
        spouse.Y = 0.6f;
        ChildState child = new() { Id = 1, Name = "Pip", Player = player.Id, Villager = "rowan", X = 0.5f, Y = 0.6f };
        game.World.Children.Add(child);
        ProjectInfo home = game.Services.Catalog.Projects.Single(project => project.Id == "home_1");
        game.World.Money = 100000;
        int slot = 20;

        foreach ((string item, int count) in home.Materials)
        {
            player.Inventory[slot++] = new ItemStack { Item = item, Count = count };
        }

        game.Send(player, CommandKind.Build, text: "home_1");

        game.World.HomeTier.ShouldBe(1);
        MapState fresh = game.State.Maps["home"];
        spouse.X.ShouldBe(fresh.Places["middle"].X + 0.5f);
        spouse.Y.ShouldBe(fresh.Places["middle"].Y + 0.6f);
        fresh.IsBlocked(new Cell((int)spouse.X, (int)spouse.Y)).ShouldBeFalse();
        fresh.IsBlocked(new Cell((int)child.X, (int)child.Y)).ShouldBeFalse();
    }
}
