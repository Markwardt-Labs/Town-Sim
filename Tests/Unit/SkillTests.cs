namespace Markwardt.TownSim;

/// <summary>Tests of practice, levels and what levels are worth.</summary>
internal sealed class SkillTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell plot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, plot);
        game.Stand(player, new Cell(plot.X - 1, plot.Y));
    }

    /// <summary>Practice raises levels, each told once, and negative practice is ignored.</summary>
    [Test]
    public void PracticeRaisesLevels()
    {
        game.Services.Skills.Practice(game.Context, player, SkillKind.Farming, 49);
        player.Level(SkillKind.Farming).ShouldBe(0);
        game.Messages.ShouldBeEmpty();

        game.Services.Skills.Practice(game.Context, player, SkillKind.Farming, 1);
        player.Level(SkillKind.Farming).ShouldBe(1);
        game.Messages.ShouldBe(["Farming is now level 1!"]);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Text == "level");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "levelup");
        player.MaxHealth.ShouldBe(100);

        game.Services.Skills.Practice(game.Context, player, SkillKind.Farming, -500);
        player.Practice[SkillKind.Farming].ShouldBe(50);

        game.Services.Skills.Practice(game.Context, player, SkillKind.Farming, 100000);
        player.Level(SkillKind.Farming).ShouldBe(10);
    }

    /// <summary>Combat levels raise the most health and heal by what was gained.</summary>
    [Test]
    public void CombatLevelsRaiseHealth()
    {
        player.Health = 40;

        game.Services.Skills.Practice(game.Context, player, SkillKind.Combat, 300);

        player.MaxHealth.ShouldBe(115);
        player.Health.ShouldBe(55);
    }

    /// <summary>There is no luck without a level, and certain luck once the chance is whole.</summary>
    [Test]
    public void LuckGrowsWithLevel()
    {
        Enumerable.Range(0, 200).Any(_ => game.Services.Skills.Lucky(game.Context, player, SkillKind.Mining, 10)).ShouldBeFalse();

        player.Practice[SkillKind.Mining] = 3300;

        Enumerable.Range(0, 200).All(_ => game.Services.Skills.Lucky(game.Context, player, SkillKind.Mining, 10)).ShouldBeTrue();
    }

    /// <summary>A tool costs one less energy from the fifth level of its trade, never less than one.</summary>
    [Test]
    public void PractisedHandsTireLess()
    {
        game.Hold(player, "hoe");
        Spent().ShouldBe(3);

        player.Practice[SkillKind.Farming] = 750;
        game.Farm.Soil.Remove(game.Farm.Index(plot));
        Spent().ShouldBe(2);

        game.Hold(player, "watering_can_2");
        Spent().ShouldBe(1);
    }

    /// <summary>The sword hits harder with every combat level, and more after a hearty meal.</summary>
    [Test]
    public void TheSwordGrowsWithPracticeAndMight()
    {
        game.Hold(player, "sword");
        Blow().ShouldBe(8);

        player.Practice[SkillKind.Combat] = 300;
        Blow().ShouldBe(11);

        player.Buff = BuffKind.Might;
        player.BuffUntil = game.State.Minutes + 60;
        Blow().ShouldBe(17);
    }

    /// <summary>Harvesting, foraging and felling a monster are practice in their trades.</summary>
    [Test]
    public void WorkIsPractice()
    {
        game.Farm.Objects[game.Farm.Index(plot)] = new MapObject { Kind = ObjectKind.Forage, Item = "daffodil" };
        game.Send(player, CommandKind.Interact, plot);
        player.Practice[SkillKind.Foraging].ShouldBe(7);

        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState { Crop = "parsnip", Days = 3 };
        game.Send(player, CommandKind.Interact, plot);
        player.Practice[SkillKind.Farming].ShouldBe(8);

        player.Facing = Direction.Right;
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, plot);
        EnemyState slime = game.State.Enemies[^1];
        slime.X = player.X + 1;
        slime.Y = player.Y;
        game.Services.Combat.Strike(game.Context, player, 999);
        player.Practice[SkillKind.Combat].ShouldBe(Math.Max(2, game.Services.Catalog.Enemies["slime"].Health / 5));
    }

    /// <summary>Landing a fish is practice, a boot is not, and practice calms the fish.</summary>
    [Test]
    public void FishingIsPractice()
    {
        Land("old_boot");
        player.Practice.GetValueOrDefault(SkillKind.Fishing).ShouldBe(0);
        game.World.Total("fish").ShouldBe(0, "a boot is not one of the fish the achievements count");

        Land("carp");
        player.Practice[SkillKind.Fishing].ShouldBe((25 / 3) + 3);
        game.World.Total("fish").ShouldBe(1);

        int plain = Difficulty(0, BuffKind.None);
        Difficulty(300, BuffKind.None).ShouldBe(Math.Max(5, plain - 9));
        Difficulty(0, BuffKind.Angler).ShouldBe(Math.Max(5, plain - 15));
    }

    private int Spent()
    {
        player.Activity = PlayerActivity.Idle;
        player.Energy = player.MaxEnergy;
        game.Send(player, CommandKind.Use, plot);
        return player.MaxEnergy - player.Energy;
    }

    private int Blow()
    {
        game.State.Enemies.Clear();
        game.Services.Combat.Spawn(game.Context, "golem", game.Farm, plot);
        EnemyState golem = game.State.Enemies[^1];
        golem.X = player.X + 1;
        golem.Y = player.Y;
        int before = golem.Health;
        player.Activity = PlayerActivity.Idle;
        game.Send(player, CommandKind.Use, plot);
        return before - golem.Health;
    }

    private void Land(string fish)
    {
        player.Activity = PlayerActivity.Reeling;
        player.Hooked = fish;
        game.Send(player, CommandKind.FishDone, number: 1);
    }

    private int Difficulty(int practice, BuffKind buff)
    {
        TestGame other = new();
        other.Player.Practice[SkillKind.Fishing] = practice;
        other.Player.Buff = buff;
        other.Player.BuffUntil = 1000;
        other.Stand(other.Player, TestAt.Of("settlement", 35, 41));
        other.Player.Activity = PlayerActivity.Casting;
        other.Player.ActivitySeconds = 0.01f;
        other.Services.Fishing.Update(other.Context, other.Player, 0.1f);
        return other.Context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
    }
}
