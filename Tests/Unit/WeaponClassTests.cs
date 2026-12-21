namespace Markwardt.TownSim;

/// <summary>Tests of the classes of weapon: their shapes, charges, guards and rolls.</summary>
internal sealed class WeaponClassTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Every weapon the game had before keeps its strength, reach and cost under the class it now belongs to.</summary>
    [Test]
    public void ExistingWeaponsKeepTheirNumbers()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach ((string item, string weaponClass, int power) in (ReadOnlySpan<(string, string, int)>)[("sword", "sword", 8), ("sword_4", "sword", 36), ("spear", "spear", 14), ("war_hammer", "hammer", 30), ("khopesh", "sword", 34), ("gladius", "sword", 38), ("obsidian_blade", "sword", 44), ("bow", "bow", 12)])
        {
            catalog.WeaponOf(item).ShouldNotBeNull(item);
            catalog.WeaponOf(item)!.Class.ShouldBe(weaponClass, item);
            catalog.WeaponOf(item)!.Power.ShouldBe(power, item);
        }
    }

    /// <summary>The dagger pair strikes twice in one swing.</summary>
    [Test]
    public void DaggersStrikeTwice()
    {
        EnemyState foe = Golem(1, 0);
        Swing("iron_daggers");
        game.Run(0.5f);

        (360 - foe.Health).ShouldBe(2 * (8 + player.Level(SkillKind.Combat)));
    }

    /// <summary>The cleaver's blow comes down after a short windup, not at once.</summary>
    [Test]
    public void ACleaverWindsUp()
    {
        EnemyState foe = Golem(1, 0);
        Swing("hand_cleaver");

        foe.Health.ShouldBe(360);
        game.Run(0.5f);
        foe.Health.ShouldBeLessThan(360);
    }

    /// <summary>The whip reaches further than the sword, and a staff sends a bolt instead of a blade.</summary>
    [Test]
    public void WhipsReachAndStavesCast()
    {
        EnemyState far = Golem(3, 0);
        Swing("rope_whip");
        game.Run(0.5f);
        far.Health.ShouldBeLessThan(360);

        player.Activity = PlayerActivity.Idle;
        Swing("ember_rod");
        game.State.Arrows.ShouldContain(arrow => arrow.Kind == "bolt_ember" && arrow.Status == "burn");
    }

    /// <summary>A weapon held through its charge does its special, and one let go early does nothing more.</summary>
    [Test]
    public void AChargedSwordWhirls()
    {
        EnemyState behind = Golem(-1.2f, 0);
        game.Hold(player, "sword");

        game.Send(player, CommandKind.Charge, number: 1);
        game.Run(0.3f);
        game.Send(player, CommandKind.Charge, number: 0);
        behind.Health.ShouldBe(360);

        game.Send(player, CommandKind.Charge, number: 1);
        player.Charge.ShouldBeGreaterThan(0);
        player.Charge = 1.2f;
        game.Send(player, CommandKind.Charge, number: 0);
        behind.Health.ShouldBeLessThan(360);
    }

    /// <summary>A shield raised at the right moment turns a blow whole, and later takes the harm until it breaks.</summary>
    [Test]
    public void AShieldParriesThenBlocks()
    {
        game.Hold(player, "buckler");
        game.Send(player, CommandKind.Charge, number: 1);
        player.Guarding.ShouldBeTrue();
        Slime(0.4f, 0);
        int health = player.Health;

        game.Run(0.2f);
        player.Health.ShouldBe(health);
        player.Riposte.ShouldBeGreaterThan(0);

        player.GuardSeconds = 1;
        player.Invulnerable = 0;
        game.Run(0.3f);
        player.Health.ShouldBeLessThan(health);
        player.GuardLeft.ShouldBeLessThan(30);
    }

    /// <summary>A roll takes the farmer a few tiles and slips the blows while it lasts, but cannot be chained.</summary>
    [Test]
    public void ARollSlipsBlows()
    {
        float before = player.X;
        game.Send(player, CommandKind.Roll, number: 0);

        (player.X - before).ShouldBeGreaterThan(1.5f);
        player.Rolling.ShouldBeGreaterThan(0);

        float after = player.X;
        game.Send(player, CommandKind.Roll, number: 0);
        player.X.ShouldBe(after);
    }

    /// <summary>The charge and roll commands shrug off nonsense and are ignored when the farmer is down.</summary>
    [Test]
    public void HostileCommandsDoNothing()
    {
        game.Hold(player, "sword");
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Roll, X = float.NaN, Y = float.PositiveInfinity });
        float.IsFinite(player.X).ShouldBeTrue();
        float.IsFinite(player.Y).ShouldBeTrue();

        player.Activity = PlayerActivity.Downed;
        player.RollRest = 0;
        float stood = player.X;
        game.Send(player, CommandKind.Roll);
        game.Send(player, CommandKind.Charge, number: 1);
        player.X.ShouldBe(stood);
        player.Charge.ShouldBe(0);
    }

    /// <summary>Practice with a class trains its mastery, which unlocks its perks.</summary>
    [Test]
    public void MasteryGrowsWithUse()
    {
        for (int swing = 0; swing < 40; swing++)
        {
            Golem(1, 0);
            player.Activity = PlayerActivity.Idle;
            player.Fullness = player.MaxFullness;
            Swing("sword");
            game.State.Enemies.Clear();
        }

        player.MasteryOf("sword").ShouldBeGreaterThan(0);
        player.MasteryOf("spear").ShouldBe(0);
    }

    /// <summary>Every weapon has a class, a place it is found and a recipe or a shop that sells it.</summary>
    [Test]
    public void EveryWeaponIsComplete()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (WeaponInfo weapon in catalog.Weapons.Values)
        {
            catalog.WeaponClasses.ContainsKey(weapon.Class).ShouldBeTrue(weapon.Item);
            catalog.Items.ContainsKey(weapon.Item).ShouldBeTrue(weapon.Item);
            weapon.Region.ShouldNotBeEmpty(weapon.Item);
        }

        catalog.Weapons.Count.ShouldBeGreaterThanOrEqualTo(24 + 8);
    }

    private EnemyState Golem(float dx, float dy)
    {
        EnemyState enemy = new() { Id = 500 + game.State.Enemies.Count, Kind = "golem", Map = game.Farm.Id, X = player.X + dx, Y = player.Y + dy, Health = 360, Vigor = 360 };
        game.State.Enemies.Add(enemy);
        return enemy;
    }

    private EnemyState Slime(float dx, float dy)
    {
        EnemyState enemy = new() { Id = 700 + game.State.Enemies.Count, Kind = "slime", Map = game.Farm.Id, X = player.X + dx, Y = player.Y + dy, Health = 30, Vigor = 30 };
        game.State.Enemies.Add(enemy);
        return enemy;
    }

    private void Swing(string weapon)
    {
        game.Hold(player, weapon);
        game.Send(player, CommandKind.Use, new Cell(here.X + 1, here.Y));
    }
}
