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

    /// <summary>A ripe crop under a new building comes up as produce and a young one as seed, beside the door.</summary>
    [Test]
    public void BuildersRescueCrops()
    {
        Cell ripe = TestAt.Of("settlement", 27, 26);
        Cell young = TestAt.Of("settlement", 28, 27);
        game.Farm.Soil[game.Farm.Index(ripe)] = new SoilState { Crop = "parsnip", Days = game.Services.Catalog.Crops["parsnip"].Days };
        game.Farm.Soil[game.Farm.Index(young)] = new SoilState { Crop = "pumpkin", Days = 1 };

        Build("well");

        game.Farm.SoilAt(ripe).ShouldBeNull();
        game.Farm.SoilAt(young).ShouldBeNull();
        Dropped("parsnip").ShouldBe(1);
        Dropped("pumpkin_seeds").ShouldBe(1);
        Dropped("pumpkin").ShouldBe(0);
        game.State.Drops.Where(drop => drop.Item == "parsnip" || drop.Item == "pumpkin_seeds").ShouldAllBe(drop => game.State.AreaOf(drop) == "settlement" && drop.Y > 28);
        game.Messages.ShouldContain("The builders dug up what was planted in their way and left it by the door.");
    }

    /// <summary>A regrowing plant that has already paid out gives no seed back to the builders.</summary>
    [Test]
    public void APlantThatHasAlreadyYieldedGivesNoSeedBack()
    {
        Cell spent = TestAt.Of("settlement", 28, 27);
        game.Farm.Soil[game.Farm.Index(spent)] = new SoilState { Crop = "pumpkin", Days = 1, Harvested = true };

        Build("well");

        game.Farm.SoilAt(spent).ShouldBeNull();
        Dropped("pumpkin_seeds").ShouldBe(0);
    }

    /// <summary>A young cross-bred flower has no seed to give back.</summary>
    [Test]
    public void AYoungCrossBredFlowerHasNoSeedToGiveBack()
    {
        CropInfo hybrid = game.Services.Catalog.Crops.Values.First(crop => crop.IsHybrid);
        Cell young = TestAt.Of("settlement", 28, 27);
        game.Farm.Soil[game.Farm.Index(young)] = new SoilState { Crop = hybrid.Id, Days = 1 };

        Build("well");

        game.Farm.SoilAt(young).ShouldBeNull();
        game.State.Drops.ShouldNotContain(drop => drop.Item == hybrid.Id + "_seeds");
    }

    [Test]
    public void EmptyBedsAreNotMentioned()
    {
        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 27, 26))] = new SoilState();

        Build("well");

        game.Messages.ShouldNotContain(message => message.Contains("dug up"));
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
