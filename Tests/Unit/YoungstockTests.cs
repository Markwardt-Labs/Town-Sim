namespace Markwardt.TownSim;

/// <summary>Tests of young farm animals and of champion monsters.</summary>
internal sealed class YoungstockTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell yard = TestAt.Of("settlement", 55, 43);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player by two grown hens.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, yard, 8);
        game.Stand(player, new Cell(yard.X - 1, yard.Y));
        game.World.Projects.Add("coop");
        game.State.Animals.Add(new AnimalState { Id = 901, Kind = "chicken", Name = "Clover", X = yard.X + 0.5f, Y = yard.Y + 0.6f, Affection = 120 });
        game.State.Animals.Add(new AnimalState { Id = 902, Kind = "chicken", Name = "Biscuit", X = yard.X + 4.5f, Y = yard.Y + 0.6f });
    }

    /// <summary>A fond hen given sweet mash has a chick by morning, which takes after it and lays nothing until grown.</summary>
    [Test]
    public void SweetMashBringsAYoungOne()
    {
        AnimalState hen = game.State.Animals[0];
        game.Hold(player, "sweet_mash", 2);
        Interact();
        hen.Expecting.ShouldBeTrue();
        player.Inventory.CountOf("sweet_mash").ShouldBe(1);
        game.Services.Ranch.Taken(game.State.Animals, game.Context.Catalog, "coop").ShouldBe(3);

        hen.Munching = 0;
        Interact();
        player.Inventory.CountOf("sweet_mash").ShouldBe(1);

        game.World.Day++;
        game.Services.Ranch.NewDay(game.Context);

        hen.Expecting.ShouldBeFalse();
        game.State.Animals.Count.ShouldBe(3);
        AnimalState chick = game.State.Animals[2];
        (chick.Kind, chick.Look, chick.IsYoung(game.World.Day), chick.Ready).ShouldBe(("chicken", 901, true, false));
        game.World.Total("births").ShouldBe(1);

        game.World.Day += 4;
        game.Services.Ranch.NewDay(game.Context);
        chick.IsYoung(game.World.Day).ShouldBeTrue();
        chick.Ready.ShouldBeFalse();

        game.World.Day++;
        game.Services.Ranch.NewDay(game.Context);
        chick.IsYoung(game.World.Day).ShouldBeFalse();
        chick.Ready.ShouldBeTrue();
    }

    /// <summary>A shy animal, one with no other of its kind, or one in a full coop keeps the mash in the farmer's hand.</summary>
    [Test]
    public void SweetMashWaitsUntilAllIsRight()
    {
        AnimalState hen = game.State.Animals[0];
        game.Hold(player, "sweet_mash");

        hen.Affection = 20;
        Interact();
        hen.Affection = 120;

        AnimalState other = game.State.Animals[1];
        other.Kind = "duck";
        Interact();
        other.Kind = "chicken";

        for (int id = 903; id <= 906; id++)
        {
            game.State.Animals.Add(new AnimalState { Id = id, Kind = "duck", Name = "Pip", X = 1, Y = 1, Map = "coop" });
        }

        Interact();

        hen.Expecting.ShouldBeFalse();
        player.Inventory.CountOf("sweet_mash").ShouldBe(1);
    }

    /// <summary>A champion is tougher and hits harder than its kind, and leaves a purse behind.</summary>
    [Test]
    public void ChampionsAreToughAndPayWell()
    {
        for (int tries = 0; tries < 100 && !game.State.Enemies.Any(enemy => enemy.Champion); tries++)
        {
            game.State.Enemies.Clear();
            game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(yard.X + 1, yard.Y - 1));
            game.Services.Combat.Crown(game.Context, game.Farm);
        }

        EnemyState champion = game.State.Enemies.Single();
        champion.Champion.ShouldBeTrue();
        champion.Health.ShouldBeGreaterThan(game.Context.Catalog.Enemies["slime"].Health * 2);
        champion.Fierce.ShouldBe(25);

        int before = game.World.Money;
        champion.Health = 1;
        champion.X = player.X + 1;
        champion.Y = player.Y;
        player.Facing = Direction.Right;
        game.Services.Combat.Strike(game.Context, player, 50);

        game.State.Enemies.ShouldBeEmpty();
        game.World.Money.ShouldBeGreaterThanOrEqualTo(before + 50);
        game.World.Total("champions").ShouldBe(1);
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, yard);
}
