namespace Markwardt.TownSim;

/// <summary>Tests of watering at the turn of a season, of who shops and when, of a thrifty cook with a full pack and of the worn ruins.</summary>
internal sealed class SeasonTurnTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with a cleared patch beside the farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 3);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A watering on the last day of a season is not lost.</summary>
    [Test]
    public void TheLastWateringCounts()
    {
        game.World.Day = 28;
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState { Crop = "parsnip", Days = 1, Watered = true };

        game.Services.Days.Advance(game.Context);

        game.Farm.SoilAt(spot)!.Days.ShouldBeGreaterThan(1);
    }

    /// <summary>A neighbor still calls at the stand when everyone is in a menu, and one out walking with a farmer does not.</summary>
    [Test]
    public void TheStandIsVisitedByWhoeverIsFree()
    {
        MapObject stand = new() { Kind = ObjectKind.Placed, Item = "farm_stand", Contents = [new ItemStack { Item = "parsnip", Count = 9 }] };
        game.Farm.Objects[game.Farm.Index(spot)] = stand;
        game.Arrive("rowan");
        game.State.Villagers["rowan"].Following = player.Id;
        game.State.Phase = DayPhase.Afternoon;
        player.InMenu = true;

        game.Simulation.Step(0.1f);
        game.World.StandBuyers.ShouldBeEmpty();

        game.State.Villagers["rowan"].Following = null;
        game.State.Phase = DayPhase.Evening;
        game.Simulation.Step(0.1f);
        game.World.StandBuyers.ShouldBe(["rowan"]);
    }

    /// <summary>When only using up the makings frees a slot, even a thrifty cook uses them, and so gets the dish.</summary>
    [Test]
    public void AThriftyCookWithAFullPackStillGetsTheDish()
    {
        RecipeInfo bread = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher is null && game.Services.Catalog.Items[recipe.Output].Kind == ItemKind.Food);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        player.Perks.Add("thrifty");

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "hoe", Count = 1 };
        }

        int at = 0;

        foreach ((string item, int count) in bread.Ingredients)
        {
            player.Inventory[at++] = new ItemStack { Item = item, Count = count };
        }

        SimContext lucky = new(game.State, game.Services.Catalog, new RiggedRandom(0));
        game.Services.Economy.Craft(lucky, player, bread.Output, 1);

        player.Inventory.CountOf(bread.Output).ShouldBeGreaterThan(0);
    }

    /// <summary>The old floor of the ruins has a broken edge, and the way in off the path is whole.</summary>
    [Test]
    public void TheRuinsFloorIsWornAtTheEdges()
    {
        MapState ruins = game.State.MapOf("ruins")!;

        Enumerable.Range(7, 18).Select(y => ruins.GroundAt(TestAt.Of("ruins", 19, y))).Where(ground => ground != Ground.Path).Distinct().Count().ShouldBeGreaterThan(1);
        Enumerable.Range(22, 13).Select(x => ruins.GroundAt(TestAt.Of("ruins", x, 6))).Distinct().Count().ShouldBeGreaterThan(1);
        ruins.GroundAt(TestAt.Of("ruins", 19, 15)).ShouldBe(Ground.Path);
        ruins.GroundAt(TestAt.Of("ruins", 20, 15)).ShouldBe(Ground.Stone);
    }
}
