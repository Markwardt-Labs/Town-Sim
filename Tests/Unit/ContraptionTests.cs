namespace Markwardt.TownSim;

/// <summary>Tests of the lightning rod, the windcatcher, the great sprinkler and the auto petter.</summary>
internal sealed class ContraptionTests(Node testScene) : TestClass(testScene)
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
        game.Clear(game.Farm, spot, 4);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>Only a dawn after a storm starts a rod, and the battery is ready the next day.</summary>
    [Test]
    public void ARodIsStruckByAStormAndReadyNextDay()
    {
        MapObject rod = Put(game.Farm, spot, "lightning_rod");

        game.World.Weather = Weather.Rain;
        NewDay();
        rod.Making.ShouldBeNull();

        game.World.Weather = Weather.Storm;
        Interact();
        rod.Making.ShouldBeNull("touching it in a storm does nothing");
        game.Messages.ShouldContain("The rod is waiting for a storm.");

        NewDay();
        rod.Making.ShouldBe("battery");
        rod.Age.ShouldBe(1);

        game.World.Weather = Weather.Sunny;
        NewDay();
        rod.Age.ShouldBe(0);
    }

    /// <summary>Emptying a rod in a storm does not fill it again.</summary>
    [Test]
    public void EmptyingARodInAStormDoesNotRefillIt()
    {
        MapObject rod = Put(game.Farm, spot, "lightning_rod");
        rod.Making = "battery";
        rod.Yield = 1;
        game.World.Weather = Weather.Storm;

        Interact();

        player.Inventory.CountOf("battery").ShouldBe(1);
        rod.Making.ShouldBeNull();
    }

    /// <summary>A rod indoors is never struck.</summary>
    [Test]
    public void ARodIndoorsIsNeverStruck()
    {
        MapState home = game.Services.Actions.Map(game.Context, "home");
        MapObject rod = Put(home, TestAt.Of("settlement", 4, 5), "lightning_rod");
        game.World.Weather = Weather.Storm;

        NewDay();

        rod.Making.ShouldBeNull();
    }

    /// <summary>A windcatcher holds a battery once the wind has blown enough, a gale counting for two days of breeze.</summary>
    [Test]
    public void AWindcatcherChargesOnWindyDays()
    {
        MapObject sails = Put(game.Farm, spot, "windcatcher");
        NewDay();
        sails.Making.ShouldBe("battery");
        int needed = sails.Age;

        game.Services.Machines.NewDay(game.Context, Weather.Rain);
        sails.Age.ShouldBe(needed, "a wet day is calm");

        game.Services.Machines.NewDay(game.Context, Weather.Storm);
        sails.Age.ShouldBe(needed - 2);

        game.Services.Machines.NewDay(game.Context, Weather.Storm);
        sails.Age.ShouldBe(0);
    }

    /// <summary>A windcatcher under a roof gathers nothing.</summary>
    [Test]
    public void AWindcatcherIndoorsNeverStarts()
    {
        MapState home = game.Services.Actions.Map(game.Context, "home");
        MapObject sails = Put(home, TestAt.Of("settlement", 4, 5), "windcatcher");

        game.Services.Machines.NewDay(game.Context, Weather.Storm);

        sails.Making.ShouldBeNull();
    }

    /// <summary>A great sprinkler waters five tiles square, where a plain one waters three.</summary>
    [Test]
    public void AGreatSprinklerWatersFiveBySeveral()
    {
        foreach ((string item, int reach) in (ReadOnlySpan<(string, int)>)[("sprinkler", 1), ("great_sprinkler", 2)])
        {
            game = new TestGame();
            game.Clear(game.Farm, spot, 4);

            for (int y = -3; y <= 3; y++)
            {
                for (int x = -3; x <= 3; x++)
                {
                    if (x != 0 || y != 0)
                    {
                        game.Farm.Soil[game.Farm.Index(new Cell(spot.X + x, spot.Y + y))] = new SoilState { Crop = "parsnip" };
                    }
                }
            }

            Put(game.Farm, spot, item);
            game.World.Forecast = Weather.Sunny;

            game.Sleep();

            for (int y = -3; y <= 3; y++)
            {
                for (int x = -3; x <= 3; x++)
                {
                    if (game.Farm.SoilAt(new Cell(spot.X + x, spot.Y + y)) is { } soil)
                    {
                        soil.Watered.ShouldBe(Math.Abs(x) <= reach && Math.Abs(y) <= reach, $"{item} at {x},{y}");
                    }
                }
            }
        }
    }

    /// <summary>An auto petter anywhere raises fed animals by four each dawn, up to the limit.</summary>
    [Test]
    public void AnAutoPetterContentsFedAnimals()
    {
        AnimalState hen = new() { Id = 1, Kind = "chicken", Name = "Clover", Affection = 20, X = TestAt.Of("settlement", 55, 43).X, Y = TestAt.Of("settlement", 55, 43).Y };
        game.State.Animals.Add(hen);
        game.World.Weather = Weather.Sunny;

        game.Services.Ranch.NewDay(game.Context);
        hen.Affection.ShouldBe(20);

        Put(game.Farm, spot, "auto_petter");
        game.Services.Ranch.NewDay(game.Context);
        hen.Affection.ShouldBe(24);

        hen.Affection = 198;
        game.Services.Ranch.NewDay(game.Context);
        hen.Affection.ShouldBe(200);

        hen.Affection = 50;
        game.World.Weather = Weather.Rain;
        game.World.Totals.Remove("hay");
        game.Services.Ranch.NewDay(game.Context);
        hen.Affection.ShouldBe(50, "an animal waiting for hay neither gains nor loses trust");
    }

    /// <summary>The three are crafted at the workbench once taught by the smith.</summary>
    [Test]
    public void TheSmithTeachesThem()
    {
        foreach (string item in (string[])["lightning_rod", "great_sprinkler", "auto_petter"])
        {
            RecipeInfo recipe = game.Services.Catalog.Recipes.Single(recipe => recipe.Output == item);
            game.Services.Catalog.StationOf(recipe).ShouldBe("workbench");
            recipe.Teacher.ShouldBe("tamsin");
        }
    }

    private MapObject Put(MapState map, Cell at, string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        map.Objects[map.Index(at)] = placed;
        return placed;
    }

    private void NewDay()
        => game.Services.Machines.NewDay(game.Context);

    private void Interact()
    {
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, spot);
    }
}
