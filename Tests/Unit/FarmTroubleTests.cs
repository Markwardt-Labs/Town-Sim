namespace Markwardt.TownSim;

/// <summary>Tests of the troubles that strike planted fields and the wards that turn them away.</summary>
internal sealed class FarmTroubleTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private FarmTroubleInfo trouble = null!;

    /// <summary>Plants a bed of crops on a day when a trouble is certain.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        trouble = game.Services.Catalog.FarmTroubles[0];
        game.World.Day = ((int)trouble.Seasons[0] * 28) + 8;
        game.World.Weather = trouble.Weathers.Count == 0 ? Weather.Sunny : trouble.Weathers[0];
        game.Clear(game.Farm, TestAt.Of("settlement", 30, 30), 4);

        for (int x = 28; x < 32; x++)
        {
            Cell cell = TestAt.Of("settlement", x, 30);
            string crop = game.Services.Catalog.Crops.Values.First(known => known.Seasons.Contains(game.World.Season)).Id;
            game.Farm.Soil[game.Farm.Index(cell)] = new SoilState { Crop = crop, Days = 1 };
        }
    }

    /// <summary>Without a ward the crops are lost and counted; with one close by they are turned away.</summary>
    [Test]
    public void AWardTurnsATroubleAway()
    {
        FarmTroubles troubles = new();
        SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(0));
        trouble.Wards.Any(ward => !ward.StartsWith("pet:", StringComparison.Ordinal)).ShouldBeTrue();

        troubles.NewDay(context);
        game.World.Total("trouble_hits").ShouldBe(4);
        game.World.Total(trouble.Total).ShouldBe(4);
        game.World.Total("troubles_turned").ShouldBe(0);

        for (int x = 28; x < 32; x++)
        {
            game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", x, 30))] = new SoilState { Crop = "parsnip", Days = 1 };
        }

        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 31))] = new MapObject { Kind = ObjectKind.Placed, Item = trouble.Wards.First(ward => !ward.StartsWith("pet:", StringComparison.Ordinal)), Health = 1 };
        troubles.NewDay(context);

        game.World.Total("troubles_turned").ShouldBe(1);
        game.World.Total("trouble_hits").ShouldBe(4);
    }
}
