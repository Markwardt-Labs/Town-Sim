namespace Markwardt.TownSim;

/// <summary>Tests of the festival day scenes, the mornings after, the year review and the seasonal letters.</summary>
internal sealed class FestivalContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every festival of the calendar has a scene on its day and one the next morning, held on the right weekday of the right season, which the host plays.</summary>
    [Test]
    public void EveryFestivalHasADayAndAMorningAfter()
    {
        foreach (Season season in Enum.GetValues<Season>())
        {
            for (int day = 1; day <= 28; day++)
            {
                if (season.FestivalOn(day) is not { } name)
                {
                    continue;
                }

                string id = "fest_" + name.ToLowerInvariant().Replace(' ', '_');
                OccasionInfo held = catalog.Folk.Occasions.First(info => info.Id == id);
                OccasionInfo then = catalog.Folk.Occasions.First(info => info.Id == id + "_after");

                held.Weekdays.ShouldBe([day % 7], name);
                held.Seasons.ShouldBe([season], name);
                held.To.ShouldBeLessThanOrEqualTo(DayPhase.Evening.Begins, name);
                held.Needs.ShouldContain($"dayofseason:{day}");
                then.Weekdays.ShouldBe([(day + 1) % 7], name);
                then.Needs.ShouldContain($"dayofseason:{day + 1}");
                catalog.Play(id)!.Villager.ShouldBe(held.Host);
                catalog.Play(id + "_after")!.Villager.ShouldBe(then.Host);
            }
        }
    }

    /// <summary>Whatever a morning-after scene asks of the day before is set by one of that day's answers or by the festival's own record.</summary>
    [Test]
    public void TheMorningAfterAsksOnlyForWhatWasSet()
    {
        HashSet<string> set = [.. catalog.Plays.SelectMany(play => play.Beats.SelectMany(beat => beat.Options.SelectMany(option => (option.Outcome ?? "").Split(';'))).Where(outcome => outcome.StartsWith("fact:", StringComparison.Ordinal)).Select(outcome => outcome[5..]))];
        List<string> missing = [];

        foreach (PlayInfo play in catalog.Plays.Where(play => play.Id.StartsWith("fest_", StringComparison.Ordinal) || play.Id.StartsWith("talent_", StringComparison.Ordinal) || play.Id.StartsWith("year_", StringComparison.Ordinal)))
        {
            foreach (string need in play.Beats.SelectMany(beat => beat.Needs).Where(need => need.StartsWith("fact:", StringComparison.Ordinal)).Select(need => need[5..]))
            {
                if (!set.Contains(need) && !need.StartsWith("fest_", StringComparison.Ordinal))
                {
                    missing.Add($"{play.Id}: {need}");
                }
            }
        }

        missing.ShouldBeEmpty(string.Join("\n", missing));
    }

    /// <summary>A festival that ends is remembered, and whether anyone took part is told apart.</summary>
    [Test]
    public void AFestivalIsRemembered()
    {
        TestGame game = new(7, "Ada");

        game.Context.Remember("Egg Hunt", false);
        game.Context.Holds(game.Player, null, "fact:fest_egg_hunt").ShouldBeTrue();
        game.Context.Holds(game.Player, null, "fact:fest_egg_hunt_played").ShouldBeFalse();
        game.Context.Remember("Egg Hunt", true);
        game.Context.Holds(game.Player, null, "fact:fest_egg_hunt_played").ShouldBeTrue();
        game.World.Total("fest_egg_hunt").ShouldBe(2);
        game.Context.Remember(null, true);
    }

    /// <summary>The words of a review of the year are filled from the counts of the world.</summary>
    [Test]
    public void TheYearIsSpokenFromWhatHappened()
    {
        TestGame game = new(7, "Ada");

        game.World.Count("harvest", 12);
        game.Context.Fill("Year {year}: {total:harvest} pulled.", game.Player, null).ShouldBe("Year 1: 12 pulled.");
        game.World.Day = 28 + 28 + 28 + 26;
        game.Context.Holds(game.Player, null, "dayofseason:26").ShouldBeTrue();
        game.Context.Holds(game.Player, null, "dayofseason:25").ShouldBeFalse();
    }

    /// <summary>Villagers write once in each season, every letter has a different sender and season, and each is sent once a year to a world that has the writer in it.</summary>
    [Test]
    public void SeasonLettersArePostedOnceAYear()
    {
        catalog.Tales.Letters.Count.ShouldBeGreaterThanOrEqualTo(36);
        catalog.Tales.Letters.Select(letter => letter.Id).Distinct().Count().ShouldBe(catalog.Tales.Letters.Count);

        foreach (LetterInfo letter in catalog.Tales.Letters)
        {
            catalog.Villager(letter.From).ShouldNotBeNull(letter.Id);
            letter.Day.ShouldBeInRange(1, 28);
            letter.Text.ShouldNotContain('\u2014');
            letter.Text.ShouldNotContain('"');
            (letter.Gift is null || catalog.Items.ContainsKey(letter.Gift)).ShouldBeTrue(letter.Id);
        }

        Enum.GetValues<Season>().ShouldAllBe(season => catalog.Tales.Letters.Count(letter => letter.Season == season) >= 8);

        TestGame game = new(7, "Ada");
        LetterInfo first = catalog.Tales.Letters.First(letter => letter.Needs.Count == 0);
        game.Arrive(first.From);
        game.World.Day = (int)first.Season * 28 + first.Day;
        game.Context.PostSeasonLetters();
        game.World.Letters.Count(letter => letter.From == catalog.Villager(first.From)!.Name).ShouldBe(1);
        game.Context.PostSeasonLetters();
        game.World.Letters.Count(letter => letter.From == catalog.Villager(first.From)!.Name).ShouldBe(1);
    }
}
