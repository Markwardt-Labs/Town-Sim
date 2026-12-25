namespace Markwardt.TownSim;

/// <summary>Tests that what a fight shows and leaves behind agrees with what its blows did.</summary>
internal sealed class FightFeelTests(Node testScene) : TestClass(testScene)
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
        game.Clear(game.Farm, here, 7);
        game.Stand(player, here);
        player.Facing = Direction.Right;
    }

    /// <summary>A bite that was rolled through leaves no poison, and the slip is shown once for the roll.</summary>
    [Test]
    public void ARolledBiteLeavesNothingAndShowsOnce()
    {
        Foe("spider", 0.4f);
        player.Rolling = 100;

        game.Run(5);

        player.Health.ShouldBe(player.MaxHealth);
        player.Ailments.ShouldBeEmpty();
        Effects("dodge").ShouldBe(1);
    }

    /// <summary>A beast leaning on a raised shield is met once, not at every moment, so the guard is not worn away at once.</summary>
    [Test]
    public void ALeaningBeastDoesNotEatTheGuard()
    {
        Foe("slime", 0.4f);
        game.Hold(player, "tower_shield");
        game.Services.Combat.Hold(game.Context, player, true);
        player.GuardSeconds = 1;
        int guard = player.GuardLeft;
        guard.ShouldBe(90);

        game.Run(0.4f);

        player.GuardLeft.ShouldBeGreaterThan(guard - 20);
        player.Guarding.ShouldBeTrue();
        Effects("block").ShouldBe(1);
    }

    /// <summary>Raising a guard that was just broken says why nothing happens.</summary>
    [Test]
    public void ABrokenGuardSaysSo()
    {
        game.Hold(player, "buckler");
        player.GuardBroken = 1;

        game.Services.Combat.Hold(game.Context, player, true);

        game.Messages.ShouldContain("Your guard is broken.");
    }

    /// <summary>A slow weapon's trail comes with its blow, and carries the ground the blow covers.</summary>
    [Test]
    public void ASlowWeaponsTrailComesWithItsBlow()
    {
        game.Hold(player, "bone_mace");
        WeaponInfo mace = game.Services.Catalog.WeaponOf("bone_mace")!;

        game.Services.Combat.Wield(game.Context, player, mace);

        Effects("swing_slam").ShouldBe(0);
        Effects("reach").ShouldBe(0);
        game.Run(0.5f);
        Effects("swing_slam").ShouldBe(1);
        SweepArea area = SweepArea.Unpack(game.Context.Events.Single(happened => happened.Text == "reach").Value);
        area.ShouldBe(new SweepArea(Direction.Right, 2.1f, -1));
    }

    /// <summary>A lash draws nothing in onto water it could not stand in.</summary>
    [Test]
    public void ALashDrawsNothingIntoWater()
    {
        game.Farm.SetGround(new Cell(here.X + 1, here.Y), Ground.Water);
        EnemyState foe = Foe("slime", 3);
        game.Hold(player, "rope_whip");
        game.Services.Combat.Hold(game.Context, player, true);
        player.Charge = 5;

        game.Services.Combat.Hold(game.Context, player, false);

        foe.Health.ShouldBeLessThan(foe.Vigor);
        foe.X.ShouldBe(player.X + 3);
    }

    /// <summary>An arrow goes by a rock in the row above, since it is over the ground of the archer's own row.</summary>
    [Test]
    public void AnArrowPassesUnderTheRowAbove()
    {
        player.Y = here.Y + 0.1f;
        game.Farm.Objects[game.Farm.Index(new Cell(here.X + 2, here.Y - 1))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        EnemyState foe = Foe("slime", 5);
        foe.Y = player.Y;
        game.Context.Give(player, "arrow");

        game.Services.Archery.Loose(game.Context, player, new Cell(here.X + 1, here.Y));
        for (int step = 0; step < 6; step++)
        {
            game.Services.Archery.Update(game.Context, 0.1f);
        }

        foe.Health.ShouldBeLessThan(foe.Vigor);
    }

    /// <summary>What a great beast marked on the ground goes when it falls.</summary>
    [Test]
    public void AFallenGreatBeastTakesItsMarksWithIt()
    {
        EnemyState golem = Foe("golem", 4);
        game.State.Zones.Add(new ZoneState { Id = 1, Map = player.Map, X = player.X, Y = player.Y, Delay = 1, Power = 30, Kind = "rocks" });

        game.Services.Combat.Wound(game.Context, player, golem, golem.Health);

        game.State.Zones.ShouldBeEmpty();
    }

    /// <summary>Whoever comes round at home has left what ailed them behind.</summary>
    [Test]
    public void ComingRoundCuresAilments()
    {
        game.Services.Combat.Afflict(game.Context, player, "poison", 100);
        player.Activity = PlayerActivity.Downed;
        player.Health = 0;

        game.Run(0.2f);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Ailments.ShouldBeEmpty();
    }

    private int Effects(string name)
        => game.Context.Events.Count(happened => happened.Kind == SimEventKind.Effect && happened.Text == name);

    private EnemyState Foe(string kind, float ahead)
    {
        game.Services.Combat.Spawn(game.Context, kind, game.Farm, here);
        EnemyState foe = game.State.Enemies[^1];
        (foe.X, foe.Y) = (player.X + ahead, player.Y);
        return foe;
    }
}
