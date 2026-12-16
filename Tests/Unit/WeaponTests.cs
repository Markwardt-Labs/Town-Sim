namespace Markwardt.TownSim;

/// <summary>Tests of the spear and the war hammer.</summary>
internal sealed class WeaponTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The spear reaches far ahead in a narrow line and costs no energy.</summary>
    [Test]
    public void ASpearReachesFarInALine()
    {
        EnemyState far = Golem(2.7f, 0);
        EnemyState beyond = Golem(3.2f, 0);
        EnemyState aside = Golem(1.2f, 1.2f);
        EnemyState behind = Golem(-1.5f, 0);

        Swing("spear");

        (360 - far.Health).ShouldBe(14);
        beyond.Health.ShouldBe(360);
        aside.Health.ShouldBe(360);
        behind.Health.ShouldBe(360);
        player.Energy.ShouldBe(player.MaxEnergy);
    }

    /// <summary>The hammer hits all around, hard, slowly and at a cost.</summary>
    [Test]
    public void AHammerHitsAllAround()
    {
        EnemyState ahead = Golem(1.8f, 0);
        EnemyState behind = Golem(-1.8f, 0);
        EnemyState above = Golem(0, -1.8f);
        EnemyState beyond = Golem(2.5f, 0);
        game.Hold(player, "war_hammer");

        game.Send(player, CommandKind.Use, new Cell(here.X + 1, here.Y));

        (360 - ahead.Health).ShouldBe(30);
        (360 - behind.Health).ShouldBe(30);
        (360 - above.Health).ShouldBe(30);
        beyond.Health.ShouldBe(360);
        player.Energy.ShouldBe(player.MaxEnergy - 4);
        player.ActivitySeconds.ShouldBe(0.7f);
    }

    /// <summary>A farmer too tired cannot lift the hammer.</summary>
    [Test]
    public void ATiredFarmerCannotSwingTheHammer()
    {
        EnemyState ahead = Golem(1, 0);
        player.Energy = 3;

        Swing("war_hammer");

        ahead.Health.ShouldBe(360);
        player.Energy.ShouldBe(3);
        game.Messages.ShouldContain("You are too tired just now. Rest, eat something, or let the day move on.");
    }

    /// <summary>Combat level, a ruby ring, the fighter's perk and might all add to every weapon.</summary>
    [Test]
    public void BoonsAddToEveryWeapon()
    {
        player.Ring = "ruby_ring";
        player.Perks.Add("fighter");
        player.Buff = BuffKind.Might;
        player.BuffUntil = game.State.Minutes + 600;
        player.Practice[SkillKind.Combat] = 100;
        int extra = 5 + 6 + 6 + player.Level(SkillKind.Combat);

        foreach ((string weapon, int power) in (ReadOnlySpan<(string, int)>)[("spear", 14), ("war_hammer", 30), ("sword", 8), ("sword_2", 22)])
        {
            game.State.Enemies.Clear();
            player.Energy = player.MaxEnergy;
            player.Activity = PlayerActivity.Idle;
            EnemyState enemy = Golem(1, 0);

            Swing(weapon);

            (360 - enemy.Health).ShouldBe(power + extra, weapon);
        }
    }

    /// <summary>Either weapon cuts the weeds it is swung at.</summary>
    [Test]
    public void WeaponsCutWeeds()
    {
        Cell ahead = new(here.X + 1, here.Y);

        foreach (string weapon in (string[])["spear", "war_hammer"])
        {
            game.Farm.Objects[game.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Weed, Item = "weed" };
            player.Activity = PlayerActivity.Idle;

            Swing(weapon);

            game.Farm.ObjectAt(ahead).ShouldBeNull(weapon);
        }

        game.State.Drops.Count(drop => drop.Item == "fiber").ShouldBe(2);
    }

    /// <summary>Sable sells the spear and Bram the hammer, one of each to a farmer.</summary>
    [Test]
    public void WeaponsAreBought()
    {
        game.Arrive("sable", "bram");
        game.World.Money = 5000;

        game.Send(player, CommandKind.Buy, text: "spear", target: "sable");
        game.Send(player, CommandKind.Buy, text: "war_hammer", target: "bram");
        game.Send(player, CommandKind.Buy, text: "spear", target: "sable");

        player.Inventory.CountOf("spear").ShouldBe(1);
        player.Inventory.CountOf("war_hammer").ShouldBe(1);
        game.World.Money.ShouldBe(5000 - 900 - 1500);
        game.Messages.ShouldContain("You already carry one.");
        game.Services.Economy.UpgradeOf("spear").ShouldBeNull();
        game.Services.Economy.UpgradeOf("war_hammer").ShouldBeNull();
    }

    private EnemyState Golem(float dx, float dy)
    {
        EnemyState enemy = new() { Id = 500 + game.State.Enemies.Count, Kind = "golem", Map = game.Farm.Id, X = player.X + dx, Y = player.Y + dy, Health = 360 };
        game.State.Enemies.Add(enemy);
        return enemy;
    }

    private void Swing(string weapon)
    {
        game.Hold(player, weapon);
        game.Send(player, CommandKind.Use, new Cell(here.X + 1, here.Y));
    }
}
