namespace Markwardt.TownSim;

/// <summary>Plays scripted fights against the real rules, to keep fighting "not too challenging but not super easy".</summary>
internal sealed class CombatBalanceTests(Node testScene) : TestClass(testScene)
{
    private readonly int trials = 4;

    /// <summary>Starter gear wins the single fights of the early game, taking some damage and never falling.</summary>
    [Test]
    public void AStarterWinsEarlySingleFights()
    {
        float total = 0;

        foreach (string kind in (string[])["slime", "bat", "crab", "boar"])
        {
            (float damage, float falls, float _, float _) = Fight(kind, "starter", 1, 1, false);
            falls.ShouldBe(0, kind);
            damage.ShouldBeLessThan(60, kind);
            total += damage;
        }

        (total / 4).ShouldBeInRange(5, 40);
    }

    /// <summary>A group of three is dangerous on starter gear, and manageable with food and the sense to back away.</summary>
    [Test]
    public void AGroupOfThreeIsDangerousButManageable()
    {
        (float careless, float carelessFalls, float _, float _) = Fight("boar", "starter", 1, 3, false);
        (float careful, float carefulFalls, float _, float _) = Fight("boar", "starter", 1, 3, true);

        careless.ShouldBeGreaterThan(60);
        carelessFalls.ShouldBeGreaterThan(10);
        carefulFalls.ShouldBeLessThan(15);
        careful.ShouldBeGreaterThan(30);
    }

    /// <summary>Late gear makes the ordinary single enemy easy, but a group of the harder ones still takes a bite.</summary>
    [Test]
    public void LateGearIsEasyButNeverTrivial()
    {
        (float single, float singleFalls, float _, float _) = Fight("boar", "late", 1, 1, false);
        (float group, float groupFalls, float _, float _) = Fight("tuskhog", "late", 1, 3, false);

        single.ShouldBeLessThan(10);
        singleFalls.ShouldBe(0);
        group.ShouldBeInRange(8, 60);
        groupFalls.ShouldBe(0);
    }

    /// <summary>The first boss needs preparation: gear and food, or a quick fall.</summary>
    [Test]
    public void TheGolemNeedsPreparation()
    {
        (float _, float starterFalls, float _, float _) = Fight("golem", "starter", 1, 1, false);
        (float _, float unpreparedFalls, float _, float _) = Fight("golem", "mid", 1, 1, false);
        (float prepared, float preparedFalls, float _, float _) = Fight("golem", "mid", 1, 1, true);

        starterFalls.ShouldBe(100);
        unpreparedFalls.ShouldBeGreaterThan(50);
        preparedFalls.ShouldBe(0);
        prepared.ShouldBeGreaterThan(60);
    }

    /// <summary>The great bosses can still be beaten by one farmer in late gear, and still hurt.</summary>
    [Test]
    public void LateGearBeatsTheGreatBossesAlone()
    {
        foreach (string boss in (string[])["wyrm", "barrow_king"])
        {
            (float damage, float falls, float _, float seconds) = Fight(boss, "late", 1, 1, true);
            falls.ShouldBe(0, boss);
            damage.ShouldBeInRange(30, 200, boss);
            seconds.ShouldBeLessThan(120, boss);
        }
    }

    /// <summary>More players share a boss's blows, but a crowd of them does not make it a pushover.</summary>
    [Test]
    public void BossesScaleWithTheGroup()
    {
        (float alone, float _, float _, float _) = Fight("wyrm", "late", 1, 1, true);
        (float four, float _, float _, float _) = Fight("wyrm", "late", 4, 1, true);
        (float eight, float _, float _, float _) = Fight("wyrm", "late", 8, 1, true);

        four.ShouldBeLessThan(alone);
        eight.ShouldBeLessThan(four);
        eight.ShouldBeGreaterThan(1);
        four.ShouldBeGreaterThan(5);
    }

    /// <summary>Each floor of the mine below the tenth is a little harder than the last, and there is no cliff between them.</summary>
    [Test]
    public void TheMineGetsHarderWithoutCliffs()
    {
        int[] floors = [1, 3, 5, 8, 10, 12, 16, 20, 25, 30, 40, 50, 60];
        float[] threats = [.. floors.Select(Threat)];

        for (int index = 1; index < floors.Length; index++)
        {
            threats[index].ShouldBeGreaterThanOrEqualTo(threats[index - 1] * 0.8f, $"floor {floors[index]}");
            threats[index].ShouldBeLessThan(threats[index - 1] * 3f, $"floor {floors[index]}");
        }

        threats[^1].ShouldBeGreaterThan(threats[4] * 4);
    }

    /// <summary>Everything met on a deep floor is tougher than the same kind met on the tenth.</summary>
    [Test]
    public void DeepFloorsScaleTheirMonsters()
    {
        TestGame game = new();
        game.Services.Actions.Map(game.Context, "mine10");
        EnemyState shallow = game.State.Enemies.First(enemy => enemy.Map == "mine10" && !enemy.Champion);
        shallow.Fierce.ShouldBe(0);

        game.Services.Actions.Map(game.Context, "mine40");
        List<EnemyState> deep = [.. game.State.Enemies.Where(enemy => enemy.Map == "mine40" && !enemy.Champion)];
        deep.ShouldNotBeEmpty();
        deep.ShouldAllBe(enemy => enemy.Fierce == 60);
        deep.ShouldAllBe(enemy => enemy.Health >= game.Services.Catalog.Enemies[enemy.Kind].Health * 19 / 10);
    }

    /// <summary>Being knocked out costs nothing: the money and the pack stay as they were.</summary>
    [Test]
    public void FallingCostsNothing()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Hold(player, "sword");
        int money = game.World.Money;
        int sword = player.Inventory.CountOf("sword");
        player.Health = 1;
        player.Activity = PlayerActivity.Downed;
        player.Health = 0;
        player.ActivitySeconds = 0.1f;

        game.Run(0.5f);

        player.Map.ShouldBe("home");
        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Health.ShouldBe(player.MaxHealth / 2);
        game.World.Money.ShouldBe(money);
        player.Inventory.CountOf("sword").ShouldBe(sword);
    }

    /// <summary>A passing part of the day gives back a third of health and empties the stomach a little, so healing is never far off.</summary>
    [Test]
    public void ThePhasesHeal()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        player.Health = 10;
        player.Fullness = 500;

        game.Services.Days.NextPhase(game.Context);

        player.Health.ShouldBe(10 + (player.MaxHealth / 3));
        player.Fullness.ShouldBe(380);
    }

    // The average strength of what a floor holds, over a dozen days of layouts: health times a touch's damage.
    private float Threat(int floor)
    {
        List<float> found = [];

        for (int day = 1; day <= 12; day++)
        {
            TestGame game = new(30 + day);
            game.World.Day = day;
            game.Services.Actions.Map(game.Context, "mine" + floor);

            foreach (EnemyState enemy in game.State.Enemies.Where(enemy => enemy.Map == "mine" + floor && enemy.Kind != "wyrm" && game.Services.Catalog.Bosses.All(boss => boss.Kind != enemy.Kind) && game.Services.Catalog.MiniBosses.All(boss => boss.Kind != enemy.Kind)))
            {
                found.Add(enemy.Health * game.Services.Catalog.Enemies[enemy.Kind].Damage * (100 + enemy.Fierce) / 100f);
            }
        }

        return found.Average();
    }

    // Plays out trials of one fight and averages them: the share of health lost, how often everyone fell, how often anyone did, and the seconds it took.
    private (float Damage, float Falls, float AnyFall, float Seconds) Fight(string kind, string profile, int players, int count, bool careful)
    {
        List<float> damage = [];
        List<float> seconds = [];
        int everyone = 0;
        int anyone = 0;

        for (int trial = 0; trial < trials; trial++)
        {
            TestGame game = new(100 + trial, [.. Enumerable.Range(0, players).Select(index => "P" + index)]);
            MapState map = game.Farm;
            Cell middle = TestAt.Of("settlement", 14, 34);
            game.Clear(map, middle, 14);
            Random random = new(1000 + trial);
            List<FightBot> bots = [];

            foreach (PlayerState player in game.State.Players.Values)
            {
                Equip(game, player, profile);
                game.Stand(player, new Cell(middle.X + bots.Count, middle.Y));
                bots.Add(new FightBot(player, random, careful));
            }

            for (int each = 0; each < count; each++)
            {
                double angle = (Math.PI * 2 * each / count) + 0.4;
                game.Services.Combat.Spawn(game.Context, kind, map, new Cell(middle.X + (int)Math.Round(Math.Cos(angle) * 6.5), middle.Y + (int)Math.Round(Math.Sin(angle) * 6.5)));
            }

            float time = 0;

            while (time < 180 && game.State.Enemies.Any(enemy => game.State.AreaOf(enemy) == "settlement") && !bots.All(bot => bot.Player.Activity == PlayerActivity.Downed))
            {
                foreach (FightBot bot in bots)
                {
                    bot.Act(game, 0.05f);
                }

                game.Simulation.Step(0.05f);
                time += 0.05f;
            }

            bots.ForEach(bot => bot.Finish());
            seconds.Add(time);
            damage.Add(bots.Average(bot => bot.Taken * 100f / bot.Player.MaxHealth));
            everyone += bots.All(bot => bot.Fell) ? 1 : 0;
            anyone += bots.Any(bot => bot.Fell) ? 1 : 0;
        }

        return (damage.Average(), everyone * 100f / trials, anyone * 100f / trials, seconds.Average());
    }

    // Starter is the sword the game starts with, mid an iron sword at combat level 5 in leather boots, and late the best blade with every boon.
    private void Equip(TestGame game, PlayerState player, string profile)
    {
        if (profile == "starter")
        {
            game.Hold(player, "sword");
        }
        else if (profile == "mid")
        {
            game.Hold(player, "sword_2");
            player.Practice[SkillKind.Combat] = 750;
            player.Boots = "leather_boots";
        }
        else
        {
            game.Hold(player, "obsidian_blade");
            player.Practice[SkillKind.Combat] = 3300;
            player.Ring = "ruby_ring";
            player.Perks.Add("fighter");
            player.Perks.Add("guardian");
            game.World.Boons.Add("heart");
            player.Boots = "wyrmscale_boots";
        }

        game.Services.Skills.Refit(game.Context, player);
        player.Health = player.MaxHealth;
        player.Fullness = player.MaxFullness;
    }
}
