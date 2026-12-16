namespace Markwardt.TownSim;

/// <summary>Tests of playing fetch with the dog.</summary>
internal sealed class FetchTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private PetState dog = null!;

    /// <summary>Starts a game with a dog beside the player on open ground.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Stand(player, game.Farm.PlaceOf("settlement", "plaza"));
        player.Facing = Direction.Right;
        dog = new PetState { Id = 700, Kind = "dog", Name = "Biscuit", Map = game.Farm.Id, X = player.X - 1, Y = player.Y, Follows = player.Id, Affection = 20 };
        game.State.Pets.Add(dog);
        game.Hold(player, "toy_ball");
    }

    /// <summary>The dog runs the ball down and back, growing fonder the first time each day only.</summary>
    [Test]
    public void TheDogBringsTheBallBack()
    {
        Throw();

        dog.Fetching.ShouldBe(player.Id);
        dog.BallX.ShouldBeGreaterThan(player.X + 3);

        game.Run(1.7f);
        dog.Carrying.ShouldBeTrue();

        game.Run(3);

        dog.Fetching.ShouldBeNull();
        dog.Carrying.ShouldBeFalse();
        dog.Affection.ShouldBe(25);
        player.Inventory.CountOf("toy_ball").ShouldBe(1);

        Throw();
        game.Run(4);

        dog.Fetching.ShouldBeNull();
        dog.Affection.ShouldBe(25);
    }

    /// <summary>A dog left at home plays too, but there is no second ball to throw while it is out.</summary>
    [Test]
    public void ADogAtHomePlaysAndThereIsOnlyOneBall()
    {
        dog.Follows = null;
        Throw();
        float landed = dog.BallX;
        game.Run(0.5f);
        player.Facing = Direction.Left;
        Throw();

        dog.BallX.ShouldBe(landed);
        game.Run(3);
        dog.Fetching.ShouldBeNull();
        dog.Affection.ShouldBe(25);
    }

    /// <summary>With no dog about, or a wall in the way, the ball stays in the hand.</summary>
    [Test]
    public void TheBallIsNotThrownForNobody()
    {
        dog.Kind = "cat";
        Throw();
        dog.Fetching.ShouldBeNull();

        dog.Kind = "dog";
        game.Farm.Objects[game.Farm.Index(new Cell((int)player.X + 1, (int)player.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        player.Facing = Direction.Right;
        Throw();
        dog.Fetching.ShouldBeNull();
    }

    /// <summary>The game is given up when whoever threw goes elsewhere.</summary>
    [Test]
    public void WalkingOffEndsTheGame()
    {
        Throw();
        game.Stand(player, new Cell(3, 3), "home");
        game.Run(0.2f);

        dog.Fetching.ShouldBeNull();
        game.State.AreaOf(dog).ShouldBe("home");
    }

    private void Throw()
    {
        player.ActSeconds = 0;
        game.Use(player, new Cell((int)player.X + (player.Facing == Direction.Left ? -1 : 1), (int)player.Y));
    }
}
