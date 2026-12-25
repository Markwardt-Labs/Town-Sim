namespace Markwardt.TownSim;

/// <summary>Tests of tilling, planting, watering, growth and harvest through player commands.</summary>
internal sealed class FarmingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell plot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, plot);
        game.Stand(player, new Cell(plot.X - 1, plot.Y));
    }

    /// <summary>A parsnip is tilled, planted, watered for three days and picked.</summary>
    [Test]
    public void ACropGrowsOnlyWhenWateredAndCanBeHarvested()
    {
        Till();
        Plant("parsnip");
        game.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
        player.Inventory.CountOf("parsnip_seeds").ShouldBe(15);
        game.World.Total("planted").ShouldBe(1);

        // A dry day adds nothing.
        Night();
        game.Farm.SoilAt(plot)!.Days.ShouldBe(0);

        for (int day = 1; day <= 3; day++)
        {
            game.Stand(player, new Cell(plot.X - 1, plot.Y));
            Water();
            game.Farm.SoilAt(plot)!.Watered.ShouldBeTrue();
            Night();
            game.Farm.SoilAt(plot)!.Days.ShouldBe(day);
            game.Farm.SoilAt(plot)!.Watered.ShouldBeFalse();
        }

        game.Stand(player, new Cell(plot.X - 1, plot.Y));
        game.Send(player, CommandKind.Interact, plot);

        player.Inventory.CountOf("parsnip").ShouldBe(1);
        game.Farm.SoilAt(plot)!.Crop.ShouldBeNull();
        game.World.Total("harvest").ShouldBe(1);
    }

    /// <summary>A crop that is not ripe cannot be picked.</summary>
    [Test]
    public void AnUnripeCropStays()
    {
        Till();
        Plant("parsnip");

        game.Send(player, CommandKind.Interact, plot);

        game.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
        player.Inventory.CountOf("parsnip").ShouldBe(0);
    }

    /// <summary>A strawberry plant stays and bears again after its regrow days.</summary>
    [Test]
    public void ARegrowingCropBearsAgain()
    {
        Till();
        Plant("strawberry");
        game.Farm.SoilAt(plot)!.Days = 6;
        game.Send(player, CommandKind.Interact, plot);

        SoilState soil = game.Farm.SoilAt(plot)!;
        soil.Crop.ShouldBe("strawberry");
        soil.Harvested.ShouldBeTrue();
        soil.Days.ShouldBe(0);

        soil.Days = 3;
        game.Send(player, CommandKind.Interact, plot);
        player.Inventory.CountOf("strawberry").ShouldBe(2);
    }

    /// <summary>Seeds out of season are refused and not used up.</summary>
    [Test]
    public void SeedsOnlyGrowInTheirSeason()
    {
        Till();
        Plant("pumpkin");

        game.Farm.SoilAt(plot)!.Crop.ShouldBeNull();
        player.Held.ShouldBe("pumpkin_seeds");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "Pumpkin will not grow in spring.");
    }

    /// <summary>A change of season does not kill what cannot grow through it: the crop rests where it stands, and carries on when its season returns.</summary>
    [Test]
    public void CropsRestWhenTheirSeasonEnds()
    {
        Till();
        Plant("parsnip");
        game.Farm.SoilAt(plot)!.Days = 1;
        game.World.Day = 28;

        Night();

        game.World.Season.ShouldBe(Season.Summer);
        game.Messages.ShouldContain(message => message.Contains("resting out of season"));
        game.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
        game.Farm.SoilAt(plot)!.Days.ShouldBe(1);

        game.Farm.SoilAt(plot)!.Watered = true;
        game.Services.Days.Advance(game.Context);
        game.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
        game.Farm.SoilAt(plot)!.Days.ShouldBe(1, "nothing grows out of season");

        game.World.Day = 112;
        game.Farm.SoilAt(plot)!.Watered = true;
        game.Services.Days.Advance(game.Context);
        game.World.Season.ShouldBe(Season.Spring);
        game.Farm.SoilAt(plot)!.Days.ShouldBe(2, "it grows again once its season is back");
    }

    /// <summary>Tilled soil stays tilled however long it lies empty.</summary>
    [Test]
    public void EmptyBedsStayTilled()
    {
        Till();

        for (int night = 0; night < 12; night++)
        {
            Night();
        }

        game.Farm.SoilAt(plot).ShouldNotBeNull();
    }

    /// <summary>Rain waters the fields in the morning, and tilling in the rain leaves wet soil.</summary>
    [Test]
    public void RainWatersTheFields()
    {
        Till();
        Plant("parsnip");
        game.World.Forecast = Weather.Rain;
        game.Sleep();

        game.Farm.SoilAt(plot)!.Watered.ShouldBeTrue();

        game.Farm.Soil.Remove(game.Farm.Index(plot));
        game.Stand(player, new Cell(plot.X - 1, plot.Y));
        Till();
        game.Farm.SoilAt(plot)!.Watered.ShouldBeTrue();
    }

    /// <summary>A sprinkler waters the soil around it every morning.</summary>
    [Test]
    public void SprinklersWaterTheirNeighbors()
    {
        Till();
        Plant("parsnip");
        game.Hold(player, "sprinkler");
        game.Stand(player, new Cell(plot.X, plot.Y + 2));
        game.Use(player, new Cell(plot.X, plot.Y + 1));
        game.Farm.ObjectAt(new Cell(plot.X, plot.Y + 1))!.Item.ShouldBe("sprinkler");

        Night();

        game.Farm.SoilAt(plot)!.Watered.ShouldBeTrue();
    }

    /// <summary>Married players get help watering.</summary>
    [Test]
    public void ASpouseWatersSomePlants()
    {
        Till();
        Plant("parsnip");
        player.Relationship("rowan").Status = RelationshipStatus.Married;

        Night();

        game.Farm.SoilAt(plot)!.Watered.ShouldBeTrue();
    }

    /// <summary>An iron can waters a line of three tiles.</summary>
    [Test]
    public void ABetterCanReachesFarther()
    {
        for (int step = 0; step < 3; step++)
        {
            game.Farm.Soil[game.Farm.Index(new Cell(plot.X + step, plot.Y))] = new SoilState();
        }

        game.Hold(player, "watering_can_2");
        game.Use(player, plot);

        game.Farm.Soil.Values.ShouldAllBe(soil => soil.Watered);
        player.Fullness.ShouldBe(player.MaxFullness - 2);
    }

    /// <summary>The pickaxe removes empty tilled soil but never a crop.</summary>
    [Test]
    public void ThePickaxeFillsEmptySoil()
    {
        Till();
        game.Hold(player, "pickaxe");
        game.Use(player, plot);
        game.Farm.SoilAt(plot).ShouldBeNull();

        Till();
        Plant("parsnip");
        game.Hold(player, "pickaxe");
        game.Use(player, plot);
        game.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
    }

    /// <summary>A harvest waits when there is no room for it.</summary>
    [Test]
    public void AFullPackKeepsTheCropInTheGround()
    {
        Till();
        Plant("parsnip");
        game.Farm.SoilAt(plot)!.Days = 3;
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => new ItemStack { Item = "hoe", Count = 1 })];

        game.Send(player, CommandKind.Interact, plot);

        game.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "Your pack is full.");
    }

    /// <summary>A starving farmer still works, with the swing taking half as long again.</summary>
    [Test]
    public void AnEmptyStomachStillWorks()
    {
        player.Fullness = 0;
        game.Hold(player, "hoe");
        game.Services.Actions.Use(game.Context, player, plot);

        game.Farm.SoilAt(plot).ShouldNotBeNull();
        player.Fullness.ShouldBe(0);
        player.ActivitySeconds.ShouldBe(0.48f, 0.001f);
    }

    /// <summary>A ripe fruit on a plant that keeps bearing is not lost to the pickaxe.</summary>
    [Test]
    public void ThePickaxeSparesARipeRegrownCrop()
    {
        CropInfo crop = game.Services.Catalog.Crops["tomato"];
        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState { Crop = crop.Id, Days = 100, Harvested = true };
        game.Farm.SoilAt(plot)!.Ripe(crop).ShouldBeTrue();
        game.Hold(player, "pickaxe");

        game.Use(player, plot);

        game.Farm.SoilAt(plot)!.Crop.ShouldBe(crop.Id);
    }

    /// <summary>A flower bred from two others has no seed to leave behind, whatever luck a found book brings to a harvest.</summary>
    [Test]
    public void ABredFlowerLeavesNoSeed()
    {
        game.World.Books.Add("heirloom_ledger");
        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState { Crop = "flame_tulip", Days = 99 };
        SimContext lucky = new(game.State, game.Services.Catalog, new RiggedRandom(0));

        game.Services.Actions.Interact(lucky, player, plot);

        player.Inventory.CountOf("flame_tulip").ShouldBeGreaterThan(0);
        game.Farm.SoilAt(plot)!.Crop.ShouldBeNull();

        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState { Crop = "parsnip", Days = 99 };
        player.Act = PlayerAct.None;
        game.Services.Actions.Interact(lucky, player, plot);

        player.Inventory.CountOf("parsnip_seeds").ShouldBe(16);
    }

    private void Till()
    {
        game.Hold(player, "hoe");
        game.Use(player, plot);
    }

    private void Plant(string crop)
    {
        game.Hold(player, crop + "_seeds");
        player.Inventory.Add(game.Services.Catalog.Items[crop + "_seeds"], 0);
        game.Use(player, plot);
    }

    private void Water()
    {
        game.Hold(player, "watering_can");
        game.Use(player, plot);
    }

    private void Night()
    {
        game.World.Forecast = Weather.Sunny;
        game.Sleep();
    }

    /// <summary>A crop still growing comes up only at the third swing of the pickaxe, and leaves its soil behind.</summary>
    [Test]
    public void AGrowingCropTakesThreeSwingsToPullUp()
    {
        TestGame pulling = new();
        PlayerState farmer = pulling.Player;
        Cell plot = TestAt.Of("settlement", 14, 34);
        pulling.Clear(pulling.Farm, plot);
        pulling.Stand(farmer, new Cell(plot.X - 1, plot.Y));
        pulling.Farm.Soil[pulling.Farm.Index(plot)] = new SoilState { Crop = "parsnip", Days = 1, Fertilized = true };
        pulling.Hold(farmer, "pickaxe");

        pulling.Use(farmer, plot);
        pulling.Messages.ShouldContain("Keep at it to pull up the parsnip.");
        pulling.Use(farmer, plot);
        pulling.Farm.SoilAt(plot)!.Crop.ShouldBe("parsnip");
        pulling.Use(farmer, plot);

        pulling.Farm.SoilAt(plot)!.Crop.ShouldBeNull();
        pulling.Farm.SoilAt(plot)!.Fertilized.ShouldBeTrue();
    }
}
