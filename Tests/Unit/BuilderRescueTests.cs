namespace Markwardt.TownSim;

/// <summary>Tests of what builders save of the crops in their way, and where a spouse wakes.</summary>
internal sealed class BuilderRescueTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Planted ground is never built over: the building goes beside it and the crops stay.</summary>
    [Test]
    public void PlantedGroundIsNotBuiltOver()
    {
        Cell ripe = TestAt.Of("settlement", 27, 26);
        Cell young = TestAt.Of("settlement", 28, 27);
        game.Farm.Soil[game.Farm.Index(ripe)] = new SoilState { Crop = "parsnip", Days = game.Services.Catalog.Crops["parsnip"].Days };
        game.Farm.Soil[game.Farm.Index(young)] = new SoilState { Crop = "pumpkin", Days = 1 };

        Build("well");

        game.Farm.SoilAt(ripe)!.Crop.ShouldBe("parsnip");
        game.Farm.SoilAt(young)!.Crop.ShouldBe("pumpkin");
        game.State.Drops.ShouldBeEmpty();
        game.Farm.Buildings.ShouldNotContain(building => building.Covers(ripe) || building.Covers(young));
    }

    /// <summary>A married villager starts the day inside the home, not at their old door.</summary>
    [Test]
    public void ASpouseWakesIndoors()
    {
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Partner = player.Id;
        player.Relationship("rowan").Status = RelationshipStatus.Married;

        game.Sleep();

        MapState home = game.State.Maps["home"];
        rowan.Map.ShouldBe("home");
        rowan.X.ShouldBe(home.Places["middle"].X + 0.5f);
        rowan.Y.ShouldBe(home.Places["middle"].Y + 0.6f);
    }

    /// <summary>An unmarried villager does not.</summary>
    [Test]
    public void ANeighborDoesNotWakeInYourHome()
    {
        game.Arrive("rowan");

        game.Sleep();

        game.State.Villagers["rowan"].Map.ShouldNotBe("home");
    }

    private void Build(string project)
    {
        ProjectInfo info = game.Services.Catalog.Projects.Single(known => known.Id == project);

        if (info.Needs is not null)
        {
            game.Arrive(info.Needs);
        }

        foreach (VillagerInfo villager in game.Services.Catalog.Villagers.Take(4))
        {
            game.Arrive(villager.Id);
        }

        game.World.Money = 1_000_000;

        foreach ((string item, int count) in info.Materials)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Services.Settlement.Begin(game.Context, project);
        game.Services.Settlement.Contribute(game.Context, player, project);
        game.World.Projects.ShouldContain(project);
    }

    private int Dropped(string item)
        => game.State.Drops.Where(drop => drop.Item == item).Sum(drop => drop.Count);
}
