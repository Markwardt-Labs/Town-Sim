namespace Markwardt.TownSim;

/// <summary>Tests of mulch and bone meal.</summary>
internal sealed class SoilCareTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;
    private SoilState soil = null!;

    /// <summary>Stands a player beside a planted tile on a dry, fair day.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        soil = new SoilState { Crop = "parsnip" };
        game.Farm.Soil[game.Farm.Index(spot)] = soil;
        game.World.Forecast = Weather.Sunny;
    }

    /// <summary>Mulch goes into tilled ground once.</summary>
    [Test]
    public void MulchIsSpreadOnce()
    {
        game.Hold(player, "mulch", 3);

        game.Use(player, spot);
        game.Use(player, spot);
        game.Use(player, new Cell(spot.X, spot.Y + 1));

        soil.Mulched.ShouldBeTrue();
        player.Inventory.CountOf("mulch").ShouldBe(2);
    }

    /// <summary>Damp mulched ground stays damp on a lucky night; dry or bare ground does not.</summary>
    [Test]
    public void MulchHoldsTheWaterHalfTheTime()
    {
        soil.Mulched = true;
        soil.Watered = true;
        Night(0);
        soil.Watered.ShouldBeTrue();

        Night(1);
        soil.Watered.ShouldBeFalse();

        Night(0);
        soil.Watered.ShouldBeFalse("mulch brings no water of its own");

        soil.Mulched = false;
        soil.Watered = true;
        Night(0);
        soil.Watered.ShouldBeFalse();
    }

    /// <summary>Bone meal brings a planting on by a day, once.</summary>
    [Test]
    public void BoneMealWorksOncePerPlanting()
    {
        game.Hold(player, "bone_meal", 3);

        game.Use(player, spot);
        game.Use(player, spot);

        soil.Days.ShouldBe(1);
        soil.Fed.ShouldBeTrue();
        player.Inventory.CountOf("bone_meal").ShouldBe(2);
    }

    /// <summary>It is not spent on bare soil or on what is already ripe.</summary>
    [Test]
    public void BoneMealIsNotWasted()
    {
        game.Hold(player, "bone_meal", 3);
        soil.Days = game.Services.Catalog.Crops["parsnip"].Days;
        game.Use(player, spot);
        soil.Fed.ShouldBeFalse();

        soil.Crop = null;
        soil.Days = 0;
        game.Use(player, spot);

        soil.Fed.ShouldBeFalse();
        player.Inventory.CountOf("bone_meal").ShouldBe(3);
    }

    /// <summary>Picking a plant that is done with clears both; one that grows again keeps them.</summary>
    [Test]
    public void HarvestEndsThemWithThePlant()
    {
        game.Hold(player, null);
        Dress("parsnip", 40);
        game.Send(player, CommandKind.Interact, spot);
        soil.Crop.ShouldBeNull();
        soil.Mulched.ShouldBeFalse();
        soil.Fed.ShouldBeFalse();

        Dress("lavender", 40);
        game.Send(player, CommandKind.Interact, spot);
        soil.Crop.ShouldBe("lavender");
        soil.Mulched.ShouldBeTrue();
        soil.Fed.ShouldBeTrue();
    }

    /// <summary>A plant resting out of season keeps them until its own season comes round.</summary>
    [Test]
    public void TheSeasonLeavesThemBe()
    {
        game.World.Day = 28;
        Dress("parsnip", 1);

        Night(1);

        soil.Crop.ShouldBe("parsnip");
        soil.Mulched.ShouldBeTrue();
        soil.Fed.ShouldBeTrue();
    }

    /// <summary>The shop sells both and both can be made.</summary>
    [Test]
    public void BothCanBeBoughtOrMade()
    {
        Catalog catalog = game.Services.Catalog;

        catalog.Villager("marigold")!.Stock.Select(sale => sale.Item).ShouldBeSubsetOf(catalog.Items.Keys);
        catalog.Villager("marigold")!.Stock.Select(sale => sale.Item).ShouldContain("mulch");
        catalog.Villager("marigold")!.Stock.Select(sale => sale.Item).ShouldContain("bone_meal");
        catalog.Recipes.Single(recipe => recipe.Output == "mulch").Count.ShouldBe(3);
        catalog.Recipes.Single(recipe => recipe.Output == "bone_meal").Count.ShouldBe(2);
    }

    /// <summary>Both are kept in the save.</summary>
    [Test]
    public void BothAreSaved()
    {
        Dress("parsnip", 1);

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        SoilState kept = read.MapOf("settlement")!.SoilAt(spot)!;
        kept.Mulched.ShouldBeTrue();
        kept.Fed.ShouldBeTrue();
    }

    private void Dress(string crop, int days)
    {
        soil.Crop = crop;
        soil.Days = days;
        soil.Mulched = true;
        soil.Fed = true;
    }

    private void Night(int roll)
    {
        game.World.Forecast = Weather.Sunny;
        game.Services.Days.Advance(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)));
    }
}
