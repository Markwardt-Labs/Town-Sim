namespace Markwardt.TownSim;

/// <summary>Tests of the reeling contest.</summary>
internal sealed class FishingGameTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Keeping the bar on the fish lands it.</summary>
    [Test]
    public void FollowingTheFishLandsIt()
    {
        foreach (int difficulty in (int[])[5, 25, 45])
        {
            FishingGame game = new(difficulty, 3);
            float last = game.Bar;

            for (int frame = 0; frame < 3000 && game.Landed is null; frame++)
            {
                float speed = (game.Bar - last) * 60;
                last = game.Bar;
                game.Step(1f / 60, game.Bar + (game.BarSize / 2) + (speed * 0.25f) < game.Fish);
                game.Bar.ShouldBeInRange(0, 1 - game.BarSize);
                game.Fish.ShouldBeInRange(0, 1);
            }

            game.Landed.ShouldBe(true, $"difficulty {difficulty}");
            game.Progress.ShouldBe(1);
        }
    }

    /// <summary>However well it is played, a catch takes long enough that the host, which refuses one reported at once, never refuses an honest one.</summary>
    [Test]
    public void NoCatchIsQuickerThanTheHostAllows()
    {
        foreach (int seed in Enumerable.Range(1, 20))
        {
            FishingGame game = new(5, seed);
            float last = game.Bar;
            float passed = 0;

            while (game.Landed is null && passed < 60)
            {
                float speed = (game.Bar - last) * 60;
                last = game.Bar;
                game.Step(1f / 60, game.Bar + (game.BarSize / 2) + (speed * 0.25f) < game.Fish);
                passed += 1f / 60;
            }

            passed.ShouldBeGreaterThan(2.3f, $"seed {seed}");
        }
    }

    /// <summary>Pulling without looking loses a hard fish, and the outcome is final.</summary>
    [Test]
    public void IgnoringTheFishLosesIt()
    {
        FishingGame game = new(90, 3);

        for (int frame = 0; frame < 3000 && game.Landed is null; frame++)
        {
            game.Step(1f / 60, true);
        }

        game.Landed.ShouldBe(false);
        float fish = game.Fish;
        game.Step(1, false);
        game.Fish.ShouldBe(fish);
    }

    /// <summary>A snagged chest turns up a moment in, and holding the bar over it hooks it.</summary>
    [Test]
    public void ASunkenChestCanBeHooked()
    {
        FishingGame game = new(5, 3, true);
        game.Chest.ShouldBeNull();
        float last = game.Bar;

        for (int frame = 0; frame < 3000 && game.Landed is null; frame++)
        {
            float speed = (game.Bar - last) * 60;
            last = game.Bar;
            float aim = game.Chest ?? game.Fish;
            game.Step(1f / 60, game.Bar + (game.BarSize / 2) + (speed * 0.25f) < aim);
        }

        game.Looted.ShouldBeTrue();
        game.Chest.ShouldBeNull();
        game.Landed.ShouldBe(true);
        new FishingGame(5, 3).Looted.ShouldBeFalse();
    }

    /// <summary>A harder fish gets a smaller bar, and the same seed plays the same.</summary>
    [Test]
    public void DifficultyAndSeedDecideTheContest()
    {
        new FishingGame(90, 1).BarSize.ShouldBeLessThan(new FishingGame(10, 1).BarSize);
        FishingGame first = new(50, 5);
        FishingGame second = new(50, 5);

        for (int frame = 0; frame < 120; frame++)
        {
            first.Step(1f / 60, frame % 20 < 10);
            second.Step(1f / 60, frame % 20 < 10);
        }

        first.Fish.ShouldBe(second.Fish);
        first.Bar.ShouldBe(second.Bar);
    }
}
