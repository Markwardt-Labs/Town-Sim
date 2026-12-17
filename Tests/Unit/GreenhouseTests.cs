namespace Markwardt.TownSim;

/// <summary>Tests of the greenhouse: building it, going in, and growing there.</summary>
internal sealed class GreenhouseTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell bed = new(5, 5);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Prepares a settlement that can afford one.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan");
        game.World.Money = 10_000;
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 120 };
        player.Inventory[21] = new ItemStack { Item = "stone", Count = 100 };
    }

    /// <summary>The project waits for the seed merchant.</summary>
    [Test]
    public void ItNeedsMarigold()
    {
        Build();

        game.World.Projects.ShouldNotContain("greenhouse");
        game.World.Money.ShouldBe(10_000);

        game.Arrive("marigold");
        Build();

        game.World.Projects.ShouldContain("greenhouse");
        game.World.Money.ShouldBe(7000);
        game.Farm.Buildings.ShouldContain(building => building.Id == "greenhouse");
    }

    /// <summary>The door leads into the greenhouse and its own door leads back out.</summary>
    [Test]
    public void TheDoorLeadsInAndOut()
    {
        BuildingState building = Raise();
        game.Stand(player, new Cell(building.Door.X, building.Door.Y + 1));
        player.Facing = Direction.Up;

        game.Send(player, CommandKind.Interact, building.Door);

        player.Map.ShouldBe("greenhouse");
        game.State.Maps["greenhouse"].IsIndoors.ShouldBeTrue();

        game.Walk(player, 0, 1);

        for (int step = 0; step < 20 && player.Map == "greenhouse"; step++)
        {
            game.Run(0.1f);
        }

        game.State.AreaOf(player).ShouldBe("settlement");
        ((int)player.X, (int)player.Y).ShouldBe((building.Door.X, building.Door.Y + 1));
    }

    /// <summary>Walking up into the door goes in too.</summary>
    [Test]
    public void WalkingIntoTheDoorEnters()
    {
        BuildingState building = Raise();
        game.Stand(player, new Cell(building.Door.X, building.Door.Y + 1));

        game.Walk(player, 0, -1);
        game.Run(0.6f);

        player.Map.ShouldBe("greenhouse");
    }

    /// <summary>Any crop can be hoed in and planted in any season, and winter does not take it.</summary>
    [Test]
    public void CropsGrowInAnySeason()
    {
        MapState glass = Enter();
        game.World.Day = 100;
        game.World.Season.ShouldBe(Season.Winter);

        game.Hold(player, "hoe");
        game.Use(player, bed);
        glass.SoilAt(bed).ShouldNotBeNull();
        game.Hold(player, "melon_seeds", 2);
        game.Use(player, bed);

        glass.SoilAt(bed)!.Crop.ShouldBe("melon");

        game.World.Day = 112;
        glass.SoilAt(bed)!.Watered = true;
        game.Services.Days.Advance(game.Context);

        game.World.Season.ShouldBe(Season.Spring);
        glass.SoilAt(bed)!.Crop.ShouldBe("melon");
        glass.SoilAt(bed)!.Days.ShouldBeGreaterThan(0);
    }

    /// <summary>Rain does not reach inside, and a sprinkler does.</summary>
    [Test]
    public void OnlySprinklersWaterInside()
    {
        MapState glass = Enter();
        game.World.Weather = Weather.Rain;
        game.Hold(player, "hoe");
        game.Use(player, bed);
        glass.SoilAt(bed)!.Watered.ShouldBeFalse();

        Cell dry = new(10, 5);

        for (int x = 3; x <= 13; x++)
        {
            for (int y = 7; y <= 8; y++)
            {
                glass.Soil[glass.Index(new Cell(x, y))] = new SoilState { Crop = "parsnip" };
            }
        }

        glass.Soil[glass.Index(dry)] = new SoilState();
        glass.Objects[glass.Index(new Cell(bed.X + 1, bed.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "sprinkler", Health = 1 };

        for (int night = 0; night < 12; night++)
        {
            game.World.Forecast = Weather.Rain;
            game.Services.Days.Advance(game.Context);
        }

        game.World.Weather.ShouldBe(Weather.Rain);
        glass.SoilAt(bed)!.Watered.ShouldBeTrue();
        glass.SoilAt(dry)!.Watered.ShouldBeFalse();
        glass.Soil.Values.Count(soil => soil.Crop == "parsnip").ShouldBe(22);
    }

    /// <summary>The greenhouse's area is cleared of wild growth, and what was placed just outside it stays.</summary>
    [Test]
    public void TheYardIsSwept()
    {
        game.Arrive("marigold");
        Cell at = game.Services.Settlement.Suggest(game.Context, "greenhouse")!.Value;
        Cell weed = new(at.X + 1, at.Y + 3);
        Cell chest = new(at.X + 1, at.Y + 4);
        game.Farm.Objects[game.Farm.Index(weed)] = new MapObject { Kind = ObjectKind.Weed, Item = "weed" };
        game.Farm.Objects[game.Farm.Index(chest)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };

        Raise();

        game.Farm.ObjectAt(weed).ShouldBeNull();
        game.Farm.ObjectAt(chest)!.Item.ShouldBe("chest");
    }

    private void Build()
        => game.Send(player, CommandKind.Build, text: "greenhouse");

    private BuildingState Raise()
    {
        game.Arrive("marigold");
        Build();
        return game.Farm.Buildings.Single(building => building.Id == "greenhouse");
    }

    private MapState Enter()
    {
        BuildingState building = Raise();
        game.Services.Actions.Enter(game.Context, player, building.Door);
        game.Stand(player, new Cell(bed.X - 1, bed.Y), "greenhouse");
        return game.State.Maps["greenhouse"];
    }
}
