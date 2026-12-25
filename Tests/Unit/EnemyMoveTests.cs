namespace Markwardt.TownSim;

/// <summary>Tests of the charges, pounces, spitting, slams and calling of monsters.</summary>
internal sealed class EnemyMoveTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell lair = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Clears the ground about where a monster is put.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, lair, 8);
        game.Stand(player, new Cell(lair.X - 4, lair.Y));
    }

    private EnemyState Foe => game.State.Enemies[^1];

    /// <summary>A boar gathers itself where it stands before it charges, which is the time to get out of the way.</summary>
    [Test]
    public void ABoarGathersItselfFirst()
    {
        Put("boar", lair);
        float x = Foe.X;

        game.Run(0.4f);

        Foe.Act.ShouldBe(EnemyAct.Winding);
        Foe.X.ShouldBe(x);
        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>Two on one spot ease apart rather than hide each other, and neither is pushed into a wall.</summary>
    [Test]
    public void TwoOnOneSpotEaseApart()
    {
        game.Stand(player, new Cell(lair.X - 30, lair.Y));
        Put("slime", lair);
        Put("slime", lair);
        EnemyState first = game.State.Enemies[^2];
        EnemyState second = game.State.Enemies[^1];
        game.Farm.Objects[game.Farm.Index(new Cell(lair.X - 1, lair.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };

        for (int step = 0; step < 20; step++)
        {
            new EnemyMoves(game.Services.Movement).Part(game.Context, 0.1f, (map, enemy, x, y) => (enemy.X, enemy.Y) = game.Services.Movement.Move(map, enemy.X, enemy.Y, x, y));
        }

        MathF.Abs(second.X - first.X).ShouldBeInRange(0.3f, 0.6f);
        game.Farm.IsBlocked(new Cell((int)first.X, (int)first.Y)).ShouldBeFalse();
        game.Farm.IsBlocked(new Cell((int)second.X, (int)second.Y)).ShouldBeFalse();
    }

    /// <summary>Its charge runs down whoever stands in its way, far sooner than it could walk there.</summary>
    [Test]
    public void ItsChargeRunsDownWhoeverStays()
    {
        Put("boar", lair);

        game.Run(1.4f);

        player.Health.ShouldBeLessThan(player.MaxHealth);
    }

    /// <summary>One who steps aside once the aim is set is run past.</summary>
    [Test]
    public void SteppingAsideDodgesIt()
    {
        Put("boar", lair);
        game.Run(0.55f);
        game.Stand(player, new Cell(lair.X - 4, lair.Y - 3));

        game.Run(0.9f);

        player.Health.ShouldBe(player.MaxHealth);
        Foe.X.ShouldBeLessThan(lair.X - 3);
    }

    /// <summary>A charge that ends against something leaves it dazed, harming nobody for a while.</summary>
    [Test]
    public void ACollisionDazesIt()
    {
        Put("boar", lair);
        game.Run(0.55f);
        game.Stand(player, new Cell(lair.X - 4, lair.Y - 3));
        game.Farm.Objects[game.Farm.Index(new Cell(lair.X - 2, lair.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };

        game.Run(0.6f);

        Foe.Act.ShouldBe(EnemyAct.Dazed);
        game.Stand(player, new Cell((int)Foe.X, (int)Foe.Y));
        game.Run(0.5f);
        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>A blow while it gathers itself breaks the charge off.</summary>
    [Test]
    public void ABlowBreaksItOff()
    {
        Put("boar", lair);
        game.Run(0.4f);

        game.Services.Combat.Wound(game.Context, player, Foe, 1);
        game.Run(0.1f);

        Foe.Act.ShouldBe(EnemyAct.None);
        Foe.Rest.ShouldBeGreaterThan(0);
    }

    /// <summary>Nothing charges through a wall of rock: it walks round like any other.</summary>
    [Test]
    public void ItNeedsAClearRun()
    {
        game.Farm.Objects[game.Farm.Index(new Cell(lair.X - 2, lair.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        Put("boar", lair);

        game.Run(0.1f);

        Foe.Act.ShouldBe(EnemyAct.None);
    }

    /// <summary>A sporeling spits from a way off, and what it spits hurts whoever it meets and then is gone.</summary>
    [Test]
    public void ASporelingSpits()
    {
        Put("sporeling", lair);
        bool flew = false;

        for (int moment = 0; moment < 40 && player.Health == player.MaxHealth; moment++)
        {
            game.Run(0.05f);
            flew |= game.State.Shots.Count > 0;
        }

        flew.ShouldBeTrue();
        player.Health.ShouldBeLessThan(player.MaxHealth);
        game.State.Shots.ShouldBeEmpty();
        (player.MaxHealth - player.Health).ShouldBeLessThan(game.Services.Catalog.Enemies["sporeling"].Damage);
    }

    /// <summary>A rock stops what is spat.</summary>
    [Test]
    public void ARockStopsWhatIsSpat()
    {
        Put("sporeling", lair);
        game.Run(0.6f);
        game.Farm.Objects[game.Farm.Index(new Cell(lair.X - 2, lair.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };

        game.Run(1);

        game.State.Shots.ShouldBeEmpty();
        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>A golem rears up and brings its weight down on whoever stays in its reach.</summary>
    [Test]
    public void AGolemSlamsWhoeverStays()
    {
        game.Stand(player, new Cell(lair.X - 2, lair.Y));
        Put("golem", lair);

        game.Run(0.5f);
        Foe.Act.ShouldBe(EnemyAct.Winding);
        player.Health.ShouldBe(player.MaxHealth);

        game.Run(0.7f);

        (player.MaxHealth - player.Health).ShouldBeGreaterThan(game.Services.Catalog.Enemies["golem"].Damage);
    }

    /// <summary>One who steps out of the ring before it lands is not touched.</summary>
    [Test]
    public void SteppingOutOfTheRingEscapesASlam()
    {
        game.Stand(player, new Cell(lair.X - 2, lair.Y));
        Put("golem", lair);
        game.Run(0.5f);
        game.Stand(player, new Cell(lair.X - 5, lair.Y));

        game.Run(0.6f);

        Foe.Act.ShouldBe(EnemyAct.None);
        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>A wyrm spits three at once, fanned out.</summary>
    [Test]
    public void AWyrmFansItsFire()
    {
        Put("wyrm", lair);

        game.Run(0.85f);

        game.State.Shots.Count.ShouldBe(3);
        game.State.Shots.Select(shot => shot.DriftY).Distinct().Count().ShouldBe(3);
    }

    /// <summary>The Barrow King calls scarabs to his side, but only a few times and never while plenty are about.</summary>
    [Test]
    public void TheKingCallsOnlySoOften()
    {
        Put("barrow_king", lair);
        EnemyState king = Foe;
        player.Invulnerable = 1000;

        game.Run(1.3f);

        Swarms().ShouldBe(2);
        king.Called.ShouldBe(1);

        for (int time = 0; time < 8; time++)
        {
            game.State.Enemies.RemoveAll(enemy => enemy.Kind == "scarab_swarm");
            king.Rest = 0;
            game.Run(1.3f);
        }

        king.Called.ShouldBe(3);
        king.Rest = 0;
        game.Run(1.3f);
        Swarms().ShouldBe(0);
    }

    private int Swarms()
        => game.State.Enemies.Count(enemy => enemy.Kind == "scarab_swarm" && game.State.AreaOf(enemy) == "settlement");

    /// <summary>Every kind that spits says what, and nothing else does.</summary>
    [Test]
    public void OnlySpittersHaveShots()
    {
        foreach (EnemyInfo info in game.Services.Catalog.Enemies.Values)
        {
            (info.Shot is not null).ShouldBe(info.Move == EnemyMove.Spit, info.Id);
            (info.Calls is not null).ShouldBe(info.Move == EnemyMove.Call, info.Id);
        }
    }

    private void Put(string kind, Cell cell)
        => game.Services.Combat.Spawn(game.Context, kind, game.Farm, cell);
}
