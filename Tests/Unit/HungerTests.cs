namespace Markwardt.TownSim;

/// <summary>Tests of fullness, hunger, what drains and fills it, and the meal effects that stack.</summary>
internal sealed class HungerTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell plot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a full farmer beside a clear patch.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, plot);
        game.Stand(player, new Cell(plot.X - 1, plot.Y));
    }

    /// <summary>A new character is full, and nothing in the character is called energy.</summary>
    [Test]
    public void ANewFarmerIsFullAndHasNoEnergy()
    {
        player.Fullness.ShouldBe(1000);
        player.MaxFullness.ShouldBe(1000);
        player.Hunger.ShouldBe(Hunger.Fed);
        typeof(PlayerState).GetProperty("Energy").ShouldBeNull();
        typeof(PlayerState).GetProperty("MaxEnergy").ShouldBeNull();
        typeof(ItemInfo).GetProperty("Energy").ShouldBeNull();
    }

    /// <summary>Each part of the day costs 120 and waking costs 100.</summary>
    [Test]
    public void TimeEmptiesTheStomach()
    {
        game.Services.Days.NextPhase(game.Context);
        player.Fullness.ShouldBe(880);

        game.Sleep();
        player.Fullness.ShouldBe(780);
    }

    /// <summary>Hunger is told by a quarter and by nothing.</summary>
    [Test]
    public void HungerHasTwoThresholds()
    {
        player.Fullness = 250;
        player.Hunger.ShouldBe(Hunger.Fed);
        player.Fullness = 249;
        player.Hunger.ShouldBe(Hunger.Hungry);
        player.Hunger.Word.ShouldBe("Hungry");
        player.Fullness = 0;
        player.Hunger.ShouldBe(Hunger.Starving);
        player.Hunger.Word.ShouldBe("Starving");
    }

    /// <summary>A swing costs twice what it once did, weapons and the net cost nothing, and an empty stomach does not refuse the work.</summary>
    [Test]
    public void SwingsCostFullness()
    {
        game.Hold(player, "hoe");
        game.Use(player, plot);
        player.Fullness.ShouldBe(994);

        game.Hold(player, "sword");
        player.Activity = PlayerActivity.Idle;
        game.Use(player, plot);
        player.Fullness.ShouldBe(994);

        player.Fullness = 3;
        game.Hold(player, "axe");
        player.Activity = PlayerActivity.Idle;
        game.Use(player, plot);
        player.Fullness.ShouldBe(0);
    }

    /// <summary>Eating fills the stomach up to its limit and no further.</summary>
    [Test]
    public void EatingFillsAndCaps()
    {
        ItemInfo bread = game.Services.Catalog.Items["bread"];
        player.Fullness = 100;
        game.Hold(player, "bread");
        game.Send(player, CommandKind.Eat, number: player.Selected);
        player.Fullness.ShouldBe(100 + bread.Fill);

        player.Fullness = player.MaxFullness - 5;
        game.Hold(player, "bread");
        game.Send(player, CommandKind.Eat, number: player.Selected);
        player.Fullness.ShouldBe(player.MaxFullness);
    }

    /// <summary>Being hungry slows the walk a little, and starving a good deal more, but not on a horse.</summary>
    [Test]
    public void HungerSlowsTheWalk()
    {
        float minutes = game.State.Minutes;
        player.Speed(minutes).ShouldBe(5f);

        player.Fullness = 100;
        player.Speed(minutes).ShouldBe(4.6f, 0.001f);

        player.Fullness = 0;
        player.Speed(minutes).ShouldBe(3.8f, 0.001f);

        player.Mounted = true;
        player.Speed(minutes).ShouldBe(8f);
    }

    /// <summary>A starving farmer hits for seven tenths and swings half as long again.</summary>
    [Test]
    public void StarvingWeakensBlowsAndSlowsSwings()
    {
        player.Blow(100).ShouldBe(100);
        player.Fullness = 100;
        player.Blow(100).ShouldBe(100);
        player.Fullness = 0;
        player.Blow(100).ShouldBe(70);

        game.Hold(player, "hoe");
        game.Services.Actions.Use(game.Context, player, plot);
        player.ActivitySeconds.ShouldBe(0.48f, 0.001f);
    }

    /// <summary>A starving farmer's blow at a rock glances off one time in three.</summary>
    [Test]
    public void StarvingSlowsTheMining()
    {
        player.Fullness = 0;
        game.Hold(player, "pickaxe");
        MapObject rock = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 50 };
        game.Farm.Objects[game.Farm.Index(plot)] = rock;

        for (int swing = 0; swing < 6; swing++)
        {
            player.Activity = PlayerActivity.Idle;
            game.Use(player, plot);
        }

        rock.Health.ShouldBe(46);
    }

    /// <summary>Health comes back at a turn of the day and in sleep only while the stomach is not empty.</summary>
    [Test]
    public void StarvingStopsHealing()
    {
        player.Health = 10;
        player.Fullness = 0;
        game.Services.Days.NextPhase(game.Context);
        player.Health.ShouldBe(10);

        game.Sleep();
        player.Health.ShouldBe(10);
        player.Fullness.ShouldBe(0);

        player.Fullness = 50;
        game.Services.Days.NextPhase(game.Context);
        player.Health.ShouldBe(10 + (player.MaxHealth / 3));
    }

    /// <summary>A meal's effects are kept apart by kind, the stronger and later of two of a kind staying.</summary>
    [Test]
    public void BuffsStackByKind()
    {
        float now = game.State.Minutes;
        player.Feed(BuffKind.Might, 2, 1000, now);
        player.Feed(BuffKind.Speed, 1, 1000, now);
        player.Feed(BuffKind.Might, 1, 1500, now);

        player.Potency(BuffKind.Might, now).ShouldBe(2);
        player.BuffEnds(BuffKind.Might).ShouldBe(1500);
        player.Potency(BuffKind.Speed, now).ShouldBe(1);
        player.ActiveBuffs(now).Count().ShouldBe(2);

        player.Feed(BuffKind.Might, 3, 900, now);
        player.Potency(BuffKind.Might, now).ShouldBe(3);
        player.BuffEnds(BuffKind.Might).ShouldBe(1500);

        player.Potency(BuffKind.Speed, 1000).ShouldBe(0);
        player.Feed(BuffKind.Speed, 1, 1100, 1000);
        player.Potency(BuffKind.Speed, 1000).ShouldBe(1);
    }

    /// <summary>A dish with two effects gives both when eaten, to the end of the next part of the day.</summary>
    [Test]
    public void AMealGivesAllItsBuffs()
    {
        ItemInfo feast = new() { Id = "feast", Name = "Feast", Kind = ItemKind.Food, Fill = 300, Buffs = [new MealBuff(BuffKind.Speed, 2), new MealBuff(BuffKind.Hearty, 1)] };
        player.Fullness = 100;

        game.Services.Eating.Swallow(game.Context, player, feast);

        player.Fullness.ShouldBe(400);
        player.Potency(BuffKind.Speed, game.State.Minutes).ShouldBe(2);
        player.Potency(BuffKind.Hearty, game.State.Minutes).ShouldBe(1);
        player.BuffEnds(BuffKind.Hearty).ShouldBe(game.State.Phase.BoostEnds);
        feast.Buff.ShouldBe(BuffKind.Speed);
        game.Messages.ShouldContain("You feel light on your feet.");
        game.Messages.ShouldContain("You feel well fed.");
    }

    /// <summary>Potency raises speed and might by a quarter of the bonus for each step.</summary>
    [Test]
    public void PotencyStrengthensTheOldEffects()
    {
        float now = game.State.Minutes;
        player.Feed(BuffKind.Speed, 1, 2000, now);
        player.Speed(now).ShouldBe(6.5f, 0.001f);
        player.Feed(BuffKind.Speed, 3, 2000, now);
        player.Speed(now).ShouldBe(7.25f, 0.001f);

        player.Might(now).ShouldBe(0);
        player.Feed(BuffKind.Might, 1, 2000, now);
        player.Might(now).ShouldBe(6);
        player.Feed(BuffKind.Might, 2, 2000, now);
        player.Might(now).ShouldBe(7);
        player.Feed(BuffKind.Might, 3, 2000, now);
        player.Might(now).ShouldBe(9);
    }

    /// <summary>Guard turns hurts aside, by more at each potency.</summary>
    [Test]
    public void GuardLightensHurts()
    {
        float now = game.State.Minutes;
        int Lost()
        {
            player.Health = player.MaxHealth;
            player.Invulnerable = 0;
            game.Services.Combat.Blast(game.Context, null, player.Map, player.X, player.Y, 2);
            return player.MaxHealth - player.Health;
        }

        int bare = Lost();
        bare.ShouldBeGreaterThan(0);
        player.Warding(now).ShouldBe(0);

        player.Feed(BuffKind.Guard, 1, 2000, now);
        player.Warding(now).ShouldBe(10);
        int light = Lost();
        light.ShouldBeLessThan(bare);

        player.Feed(BuffKind.Guard, 3, 2000, now);
        player.Warding(now).ShouldBe(25);
        Lost().ShouldBeLessThan(light);
    }

    /// <summary>Vigor knits a point of health at a time, faster at higher potency, and not for the downed.</summary>
    [Test]
    public void VigorMends()
    {
        float now = game.State.Minutes;
        player.Health = 10;
        player.Feed(BuffKind.Vigor, 1, 2000, now);
        game.Run(3.1f);
        player.Health.ShouldBe(11);

        player.Health = 10;
        player.Feed(BuffKind.Vigor, 3, 2000, now);
        game.Run(6.1f);
        player.Health.ShouldBeGreaterThanOrEqualTo(14);

        TestGame crew = new(7, "Ada", "Bo");
        PlayerState fallen = crew.State.Players["bo"];
        fallen.Health = 10;
        fallen.Feed(BuffKind.Vigor, 1, 2000, now);
        fallen.Activity = PlayerActivity.Downed;
        fallen.ActivitySeconds = 100;
        crew.Run(6);
        fallen.Health.ShouldBe(10);
    }

    /// <summary>Hearty slows every drain by a quarter, two fifths or more than half.</summary>
    [Test]
    public void HeartySlowsTheDrain()
    {
        float now = game.State.Minutes;
        player.Burn(100, now);
        player.Fullness.ShouldBe(900);

        foreach ((int potency, int drained) in (ReadOnlySpan<(int, int)>)[(1, 75), (2, 60), (3, 45)])
        {
            player.Fullness = 1000;
            player.Feed(BuffKind.Hearty, potency, 2000, now);
            player.Burn(100, now);
            player.Fullness.ShouldBe(1000 - drained);
        }
    }

    /// <summary>Fortune adds a little to the odds of rare finds, and nothing when absent.</summary>
    [Test]
    public void FortuneAddsALittle()
    {
        float now = game.State.Minutes;
        player.Luck(now).ShouldBe(0);
        player.Feed(BuffKind.Fortune, 3, 2000, now);
        player.Luck(now).ShouldBeInRange(1, 10);
    }

    /// <summary>Heat, cold and dark without the ring empty the stomach, and past empty wear down health but never below ten.</summary>
    [Test]
    public void ExposureDrainsFullness()
    {
        player.Map = "cinder";
        game.Services.Exposure.Update(game.Context, [player], 4.1f);
        player.Fullness.ShouldBe(960);

        player.Fullness = 0;
        player.Health = 11;
        game.Services.Exposure.Update(game.Context, [player], 4.1f);
        game.Services.Exposure.Update(game.Context, [player], 4.1f);
        player.Health.ShouldBe(10);
    }

    /// <summary>Fullness and active meal effects survive saving and sending.</summary>
    [Test]
    public void FullnessAndBuffsRoundTrip()
    {
        player.Fullness = 321;
        player.MaxFullness = 1050;
        player.Feed(BuffKind.Guard, 2, 1100, 0);
        player.Feed(BuffKind.Hearty, 3, 1300, 0);

        PlayerState read = game.Services.Json.Read<PlayerState>(game.Services.Json.Write(player));

        read.Fullness.ShouldBe(321);
        read.MaxFullness.ShouldBe(1050);
        read.Potency(BuffKind.Guard, 1000).ShouldBe(2);
        read.BuffEnds(BuffKind.Hearty).ShouldBe(1300);
        read.Hunger.ShouldBe(Hunger.Fed);
    }

    /// <summary>Every kind of meal effect says what it does and what it feels like.</summary>
    [Test]
    public void EveryBuffKindHasWords()
    {
        foreach (BuffKind kind in Enum.GetValues<BuffKind>().Where(kind => kind != BuffKind.None))
        {
            kind.Telling.ShouldNotBeEmpty(kind.ToString());
            kind.Feeling.ShouldNotBeEmpty(kind.ToString());
        }

        new MealBuff(BuffKind.Guard, 3).Telling.ShouldBe("Blows hurt less III");
    }
}
