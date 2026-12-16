namespace Markwardt.TownSim;

/// <summary>Tests of fighting, being downed and being helped up.</summary>
internal sealed class CombatTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
    }

    /// <summary>Sword blows wear an enemy down and its death is counted and rewarded.</summary>
    [Test]
    public void ASwordDefeatsEnemies()
    {
        game.Hold(player, "sword");
        EnemyState slime = Spawn("slime", new Cell(here.X + 1, here.Y));

        for (int blow = 0; blow < 3; blow++)
        {
            slime.X = player.X + 1;
            slime.Y = player.Y;
            player.Invulnerable = 100;
            game.Use(player, new Cell(here.X + 1, here.Y));
        }

        game.State.Enemies.ShouldNotContain(slime);
        game.World.Total("slain").ShouldBe(1);
        game.World.Total("slain_slime").ShouldBe(1);
        player.Energy.ShouldBe(player.MaxEnergy);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "defeat");
    }

    /// <summary>A blow misses what is behind or far away, and knocks back what it hits.</summary>
    [Test]
    public void BlowsOnlyLandAhead()
    {
        player.Facing = Direction.Right;
        EnemyState behind = Spawn("slime", new Cell(here.X - 1, here.Y));
        EnemyState far = Spawn("slime", new Cell(here.X + 4, here.Y));
        EnemyState ahead = Spawn("slime", new Cell(here.X + 1, here.Y));

        game.Services.Combat.Strike(game.Context, player, 8);

        behind.Health.ShouldBe(24);
        far.Health.ShouldBe(24);
        ahead.Health.ShouldBe(16);
        float x = ahead.X;
        game.Services.Combat.Update(game.Context, 0.1f);
        ahead.X.ShouldBeGreaterThan(x);
    }

    /// <summary>Enemies are sturdier with more players about, by three quarters for each one more.</summary>
    [Test]
    public void EnemiesGrowWithThePlayers()
    {
        game.Simulation.Join("Bo");

        Spawn("slime", here).Health.ShouldBe(42);
    }

    /// <summary>Enemies near a player chase them.</summary>
    [Test]
    public void EnemiesChase()
    {
        EnemyState slime = Spawn("slime", new Cell(here.X + 4, here.Y));
        EnemyState bat = Spawn("bat", new Cell(here.X - 4, here.Y));
        float slimeX = slime.X;
        float batX = bat.X;

        game.Services.Combat.Update(game.Context, 0.5f);

        slime.X.ShouldBeLessThan(slimeX);
        bat.X.ShouldBeGreaterThan(batX);
    }

    /// <summary>Alone, falling means waking at home, a little sore and with nothing lost.</summary>
    [Test]
    public void ALonePlayerWakesAtHome()
    {
        player.Stowed = false;
        player.Health = 1;
        Spawn("slime", here);
        game.Simulation.Step(0.1f);
        player.Activity.ShouldBe(PlayerActivity.Downed);

        game.Walk(player, 1, 0);
        game.Simulation.Step(0.1f);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Map.ShouldBe("home");
        player.Health.ShouldBe(50);
        player.Held.ShouldBeNull("nobody comes round with a tool still in hand");
        game.World.Money.ShouldBe(500);
        game.Messages.ShouldContain("You woke up at home, a little sore and none the poorer. Nothing was lost.");
    }

    /// <summary>With a friend near, the fallen are helped up where they lie.</summary>
    [Test]
    public void AFriendHelpsTheDownedUp()
    {
        PlayerState friend = game.Simulation.Join("Bo");
        game.Stand(friend, new Cell(here.X + 8, here.Y));
        player.Health = 1;
        Spawn("slime", here);
        game.Simulation.Step(0.1f);
        player.Activity.ShouldBe(PlayerActivity.Downed);
        player.Health.ShouldBe(0);
        game.State.Enemies.Clear();

        // The downed can talk but not act.
        float x = player.X;
        game.Walk(player, 1, 0);
        game.Run(0.2f);
        player.X.ShouldBe(x);
        game.Send(player, CommandKind.Chat, text: "help");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Chat);

        game.Stand(friend, new Cell(here.X + 1, here.Y));
        game.Send(friend, CommandKind.Interact, here);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Health.ShouldBe(50);
        game.State.AreaOf(player).ShouldBe("settlement");
        game.World.Money.ShouldBe(500);
    }

    /// <summary>Nobody coming within the time sends the fallen home.</summary>
    [Test]
    public void TheDownedGoHomeInTime()
    {
        PlayerState friend = game.Simulation.Join("Bo");
        game.Stand(friend, TestAt.Of("settlement", 40, 20));
        game.State.Enemies.Clear();
        player.Activity = PlayerActivity.Downed;
        player.ActivitySeconds = 25;

        game.Run(24);
        player.Activity.ShouldBe(PlayerActivity.Downed);
        game.Run(2);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Map.ShouldBe("home");
    }

    /// <summary>The golem's fall is announced and remembered, and it only returns a week later.</summary>
    [Test]
    public void TheGolemReturnsAfterAWeek()
    {
        EnemyState golem = Spawn("golem", new Cell(here.X + 1, here.Y));
        golem.Health = 1;
        player.Facing = Direction.Right;

        game.Services.Combat.Strike(game.Context, player, 8);

        game.World.Total("golem_day").ShouldBe(1);
        game.Messages.ShouldContain("The Ruin Golem has fallen!");
        game.State.Drops.Select(drop => drop.Item).ShouldContain("golem_core");

        game.Sleep();
        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == "golem");
        game.World.Day = 7;
        game.Sleep();
        game.State.Enemies.ShouldContain(enemy => enemy.Kind == "golem");
    }

    /// <summary>Without a warden a slime or two creep in of an evening, never more than two in a night, and with one they stay away.</summary>
    [Test]
    public void EveningsBringAFewSlimesWithoutAWarden()
    {
        game.World.Day = 2;
        game.State.Phase = DayPhase.Evening;
        game.Run(100);
        game.State.Enemies.Count(enemy => game.State.AreaOf(enemy) == "settlement").ShouldBe(2);

        game.State.Enemies.Clear();
        game.Run(100);
        game.State.Enemies.ShouldNotContain(enemy => game.State.AreaOf(enemy) == "settlement");

        game.State.Enemies.Clear();
        game.Arrive("sable");
        game.World.Day = 3;
        game.Run(60);
        game.State.Enemies.ShouldNotContain(enemy => game.State.AreaOf(enemy) == "settlement");
    }

    /// <summary>Saving and loading does not let an evening's slimes call again, nor start the wait for them over.</summary>
    [Test]
    public void ALoadedEveningRemembersItsSlimes()
    {
        game.World.Day = 2;
        game.State.Phase = DayPhase.Evening;
        game.Run(25);
        game.State.SlimeVisits.ShouldBe(1);
        float wait = game.State.SlimeSeconds;

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        loaded.SlimeSeconds.ShouldBe(wait);
        loaded.SlimeVisits = 2;
        loaded.Enemies.Clear();
        ISimulation again = game.Services.Simulations.Create(loaded);
        again.Join(player.Name);

        for (int second = 0; second < 100; second++)
        {
            again.Step(1);
        }

        loaded.Enemies.ShouldNotContain(enemy => game.State.AreaOf(enemy) == "settlement");
    }

    /// <summary>The morning and afternoon, and any festival day, are free of slimes.</summary>
    [Test]
    public void OtherTimesAreSafe()
    {
        game.World.Day = 2;

        foreach (DayPhase phase in (DayPhase[])[DayPhase.Morning, DayPhase.Afternoon])
        {
            game.State.Phase = phase;
            game.Run(60);
            game.State.Enemies.ShouldNotContain(enemy => game.State.AreaOf(enemy) == "settlement");
        }

        game.State.Phase = DayPhase.Evening;
        game.World.Festival = "Harvest Fair";
        game.Run(60);
        game.State.Enemies.ShouldNotContain(enemy => game.State.AreaOf(enemy) == "settlement");
    }

    private EnemyState Spawn(string kind, Cell cell)
    {
        game.Services.Combat.Spawn(game.Context, kind, game.Farm, cell);
        return game.State.Enemies[^1];
    }
}
