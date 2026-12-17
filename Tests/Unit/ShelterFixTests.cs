namespace Markwardt.TownSim;

/// <summary>Regression tests for what reaches farm animals once they have gone indoors.</summary>
internal sealed class ShelterFixTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell yard = TestAt.Of("settlement", 55, 43);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Builds a coop on a wet day, with a rancher to sell for it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, yard, 8);
        game.Farm.Buildings.Add(new BuildingState { Id = "coop", Sprite = "coop", X = 51, Y = 39, Width = 4, Height = 3 });
        game.World.Projects.Add("coop");
        game.World.Money = 100_000;
        game.World.Weather = Weather.Rain;
        game.Arrive("hazel");
        game.Stand(player, yard);
    }

    /// <summary>An animal bought on a wet day goes straight indoors, and is still heard by whoever bought it.</summary>
    [Test]
    public void ABuyerHearsAnAnimalThatGoesStraightIndoors()
    {
        game.Send(player, CommandKind.BuyAnimal, text: "chicken");

        game.State.Animals.ShouldHaveSingleItem().Map.ShouldBe("coop");
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.Sound).ShouldHaveSingleItem().Map.ShouldBe(player.Map);
    }

    /// <summary>The herding tune shows its hearts where each animal is, not at the same spot of the farmer's map.</summary>
    [Test]
    public void TheHerdingTuneShowsHeartsWhereTheAnimalsAre()
    {
        AnimalState hen = Sheltered();

        Play();

        hen.Petted.ShouldBeTrue();
        game.Context.Events.Where(happened => happened.Text == "heart").ShouldHaveSingleItem().Map.ShouldBe("coop");
    }

    /// <summary>The herding tune is heard by animals the farmer stands among indoors.</summary>
    [Test]
    public void TheHerdingTuneCanBePlayedInsideTheCoop()
    {
        AnimalState hen = Sheltered();
        game.Stand(player, new Cell(5, 6), "coop");

        Play();

        hen.Petted.ShouldBeTrue();
    }

    private AnimalState Sheltered()
    {
        game.Send(player, CommandKind.BuyAnimal, text: "chicken");
        game.Context.Events.Clear();
        return game.State.Animals.ShouldHaveSingleItem();
    }

    private void Play()
    {
        game.World.Songs.Add("herding");
        game.Send(player, CommandKind.PlaySong, text: "herding");
    }
}
