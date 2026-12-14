namespace Markwardt.TownSim;

/// <summary>Tests that asking after anything ends, even where one thing is made from another that is made from it.</summary>
internal sealed class ProvisionLoopTests(Node testScene) : TestClass(testScene)
{
    /// <summary>With every machine set up, any thing at all can be asked after in any season.</summary>
    [Test]
    public void AskingAfterAnythingEnds()
    {
        TestGame game = new();
        game.Arrive([.. game.Services.Catalog.Villagers.Select(villager => villager.Id)]);
        MapState farm = game.Farm;
        int column = 2;

        foreach (string machine in game.Services.Catalog.Machines.Select(recipe => recipe.Machine).Distinct())
        {
            farm.Objects[farm.Index(new Cell(column++, 2))] = new MapObject { Kind = ObjectKind.Placed, Item = machine, Health = 1 };
        }

        int answered = 0;

        for (int season = 0; season < 4; season++)
        {
            game.World.Day = (season * 28) + 1;

            foreach (string item in game.Services.Catalog.Items.Keys)
            {
                answered += game.Services.Provisions.Requestable(game.Context, item) ? 1 : 0;
                answered += game.Services.Provisions.Obtainable(game.Context, item, true) ? 1 : 0;
            }
        }

        answered.ShouldBeGreaterThan(0);
    }
}
