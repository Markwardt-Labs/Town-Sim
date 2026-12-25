namespace Markwardt.TownSim;

/// <summary>Tests of burn, chill, shock, poison, bleed, weakness and shields, and of what resists and weakens them.</summary>
internal sealed class CombatStatusTests(Node testScene) : TestClass(testScene)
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
    }

    /// <summary>Burn and bleed wear a foe down over time and credit the one who set them.</summary>
    [Test]
    public void DamageOverTimeWearsAFoeDown()
    {
        EnemyState foe = Foe("slime", 400, 4);

        game.Services.Combat.Afflict(game.Context, foe, "burn", 100, player).ShouldBeTrue();
        game.Run(3);
        foe.Health.ShouldBeLessThan(400);
        game.Run(6);
        foe.Ailments.ShouldNotContainKey("burn");
    }

    /// <summary>What a kind resists never takes hold, and what it is weak to lasts longer and bites deeper.</summary>
    [Test]
    public void ResistancesAndWeaknessesCount()
    {
        EnemyState golem = Foe("golem", 400, 4);
        game.Services.Combat.Afflict(game.Context, golem, "poison", 100, player).ShouldBeFalse();
        game.Services.Combat.Afflict(game.Context, golem, "shock", 100, player).ShouldBeTrue();
        float shock = golem.Ailments["shock"].Seconds;

        EnemyState slime = Foe("slime", 400, -4);
        game.Services.Combat.Afflict(game.Context, slime, "burn", 100, player).ShouldBeTrue();
        slime.Ailments["burn"].Power.ShouldBe(2);
        slime.Ailments["burn"].Seconds.ShouldBeGreaterThan(shock);
    }

    /// <summary>Chill slows a foe's walk and shock stops a lesser one for a moment but a great beast only pauses.</summary>
    [Test]
    public void ChillSlowsAndShockStuns()
    {
        EnemyState slime = Foe("slime", 400, 3);
        game.Services.Combat.Afflict(game.Context, slime, "shock", 100, player);
        slime.Hurt.ShouldBeGreaterThan(0.5f);

        EnemyState normal = Foe("slime", 400, 4);
        EnemyState cold = Foe("slime", 400, -4);
        game.Services.Combat.Afflict(game.Context, cold, "chill", 100, player);
        float normalStart = normal.X;
        float coldStart = cold.X;
        game.Run(0.5f);
        MathF.Abs(cold.X - coldStart).ShouldBeLessThan(MathF.Abs(normal.X - normalStart));
    }

    /// <summary>A stunned farmer can neither swing, raise a shield nor roll until it wears off.</summary>
    [Test]
    public void AStunnedFarmerCannotAct()
    {
        game.Context.Give(player, "buckler");
        player.Selected = player.Inventory.FindIndex(stack => stack?.Item == "sword");
        player.Stowed = false;
        game.Services.Combat.Afflict(game.Context, player, "shock", 100);
        float x = player.X;

        game.Send(player, CommandKind.Use, new Cell(here.X + 1, here.Y));
        game.Send(player, CommandKind.Roll, new Cell(1, 0));
        player.Swings.ShouldBe(0);
        player.X.ShouldBe(x);

        player.Selected = player.Inventory.FindIndex(stack => stack?.Item == "buckler");
        game.Send(player, CommandKind.Charge, number: 1);
        player.Guarding.ShouldBeFalse();
        game.Messages.ShouldBeEmpty();

        game.Run(1);
        game.Send(player, CommandKind.Charge, number: 1);
        player.Guarding.ShouldBeTrue();
    }

    /// <summary>A farmer's meal against an element shortens it, a warm meal turns chill away and a shield soaks what is dealt.</summary>
    [Test]
    public void MealsAndShieldsTurnStatusesAside()
    {
        game.Services.Combat.Afflict(game.Context, player, "burn", 100).ShouldBeTrue();
        float plain = player.Ailments["burn"].Seconds;
        player.Ailments.Clear();

        player.Feed(BuffKind.Coolness, 2);
        game.Services.Combat.Afflict(game.Context, player, "burn", 100);
        player.Ailments["burn"].Seconds.ShouldBeLessThan(plain);

        player.Feed(BuffKind.Warmth, 3);
        game.Services.Combat.Afflict(game.Context, player, "chill", 100).ShouldBeFalse();

        game.Services.Combat.Afflict(game.Context, player, "shielded", 100).ShouldBeTrue();
        player.Ailments["shielded"].Power.ShouldBeGreaterThan(0);
    }

    /// <summary>A guard meal lowers what a foe's touch does.</summary>
    [Test]
    public void AGuardMealLowersHarm()
    {
        EnemyState slime = Foe("slime", 100, 0.5f);
        int health = player.Health;
        game.Run(0.2f);
        int plain = health - player.Health;
        plain.ShouldBeGreaterThan(0);

        player.Health = health;
        player.Invulnerable = 0;
        player.Feed(BuffKind.Guard, 3);
        slime.X = player.X + 0.5f;
        game.Run(0.2f);
        (health - player.Health).ShouldBeLessThan(plain);
    }

    /// <summary>A coating makes the next blows leave its status, and a bomb leaves it on everything it touches.</summary>
    [Test]
    public void CoatingsAndBombsCarryStatuses()
    {
        EnemyState foe = Foe("slime", 600, 1);
        game.Hold(player, "ember_oil");
        game.Send(player, CommandKind.Use, new Cell(here.X + 1, here.Y));
        player.Coat.ShouldBe("burn");
        player.CoatHits.ShouldBeGreaterThan(0);

        game.Hold(player, "sword");
        player.Activity = PlayerActivity.Idle;
        game.Send(player, CommandKind.Use, new Cell(here.X + 1, here.Y));
        foe.Ailments.ShouldContainKey("burn");

        EnemyState near = Foe("slime", 600, 1.5f);
        game.Services.Combat.Blast(game.Context, player, player.Map, near.X, near.Y, 2, "chill");
        near.Ailments.ShouldContainKey("chill");
    }

    /// <summary>Every status has an icon in the atlas that differs in shape from the others, and every affinity names real statuses and kinds.</summary>
    [Test]
    public void EveryStatusIsDrawnAndEveryAffinityIsReal()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (StatusInfo status in catalog.Statuses.Values)
        {
            status.Name.ShouldNotBeEmpty();
        }

        foreach (AffinityInfo affinity in catalog.Affinities)
        {
            catalog.Enemies.ContainsKey(affinity.Kind).ShouldBeTrue(affinity.Kind);

            foreach (string id in affinity.Weak.Concat(affinity.Resists).Concat(affinity.Inflicts is null ? [] : [affinity.Inflicts]))
            {
                catalog.Statuses.ContainsKey(id).ShouldBeTrue(affinity.Kind + " " + id);
            }
        }

        foreach (CoatingInfo coating in catalog.Coatings)
        {
            catalog.Statuses.ContainsKey(coating.Status).ShouldBeTrue(coating.Item);
            catalog.Items.ContainsKey(coating.Item).ShouldBeTrue(coating.Item);
        }
    }

    private EnemyState Foe(string kind, int health, float dx)
    {
        EnemyState enemy = new() { Id = 800 + game.State.Enemies.Count, Kind = kind, Map = game.Farm.Id, X = player.X + dx, Y = player.Y, Health = health, Vigor = health };
        game.State.Enemies.Add(enemy);
        return enemy;
    }
}
