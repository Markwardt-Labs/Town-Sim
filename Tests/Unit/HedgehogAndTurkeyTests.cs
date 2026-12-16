namespace Markwardt.TownSim;

/// <summary>Tests of the hedgehog and the turkey and what comes of them.</summary>
internal sealed class HedgehogAndTurkeyTests(Node testScene) : TestClass(testScene)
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
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A fond hedgehog at its farmer's side takes some of the sting out of a blow.</summary>
    [Test]
    public void AFondHedgehogBluntsBlows()
    {
        PetState hedgehog = Adopt();
        int bare = Blasted();

        hedgehog.Follows = player.Id;
        hedgehog.Map = player.Map;
        hedgehog.Affection = 59;
        Blasted().ShouldBe(bare);

        hedgehog.Affection = 60;
        Blasted().ShouldBe(bare * 85 / 100);

        hedgehog.Map = "mine";
        Blasted().ShouldBe(bare);

        hedgehog.Map = player.Map;
        hedgehog.Follows = null;
        Blasted().ShouldBe(bare);
    }

    /// <summary>A turkey is bought into the coop and lays every second fed day.</summary>
    [Test]
    public void TheTurkeyIsKept()
    {
        game.Arrive("hazel");
        game.World.Projects.Add("coop");
        game.World.Money = 10_000;
        game.Send(player, CommandKind.BuyAnimal, text: "turkey");
        game.World.Money.ShouldBe(10_000 - 1800);
        game.World.Count("hay", 10);
        game.World.Weather = Weather.Rain;
        AnimalState turkey = game.State.Animals.Single();

        game.Services.Ranch.NewDay(game.Context);
        turkey.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        turkey.Ready.ShouldBeTrue();
    }

    /// <summary>The churn takes a turkey egg and makes three jars of it.</summary>
    [Test]
    public void TheChurnTakesTurkeyEggs()
    {
        MapObject churn = new() { Kind = ObjectKind.Placed, Item = "mayo_maker", Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = churn;
        game.Hold(player, "turkey_egg");

        game.Send(player, CommandKind.Interact, spot);

        churn.Making.ShouldBe("mayonnaise");
        game.Services.Catalog.Machines.Single(recipe => recipe.Input == "turkey_egg").Count.ShouldBe(3);
    }

    /// <summary>The egg and its dishes are taught by neighbors and liked by some of them.</summary>
    [Test]
    public void TheyHaveTeachersAndAdmirers()
    {
        foreach ((string output, string teacher) in (ReadOnlySpan<(string, string)>)[("maple_custard", "hazel"), ("cheese_souffle", "juniper")])
        {
            RecipeInfo recipe = game.Services.Catalog.Recipes.Single(recipe => recipe.Output == output);

            recipe.Teacher.ShouldBe(teacher, output);
            recipe.Ingredients.Keys.ShouldContain("turkey_egg", output);
        }

        foreach (string item in (string[])["turkey_egg", "maple_custard", "cheese_souffle"])
        {
            game.Services.Catalog.Villagers.ShouldContain(villager => villager.Liked.Contains(item), item);
        }
    }

    private PetState Adopt()
    {
        game.Arrive("wren");
        game.World.Money = 900;
        game.Send(player, CommandKind.AdoptPet, text: "hedgehog");
        game.World.Money.ShouldBe(0);
        return game.State.Pets.Single();
    }

    private int Blasted()
    {
        player.Health = 100;
        player.Invulnerable = 0;
        game.Services.Combat.Blast(game.Context, null, "settlement", player.X, player.Y, 3);
        return 100 - player.Health;
    }
}
