namespace Markwardt.TownSim;

/// <summary>Tests of the letters the settlement's newest neighbors, beasts, islanders, honors, books, songs and gatherings bring, and of the happenings for the newest beasts and crops.</summary>
internal sealed class StoryReactivityTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private TestGame game = null!;

    /// <summary>Starts a game with every area open, on a bare spring day.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada");
        game.World.Cleared.UnionWith(catalog.Obstacles.Select(obstacle => obstacle.Id));
        game.World.Day = 3;
        game.World.Weather = Weather.Sunny;
    }

    /// <summary>The rumors are all different and plain, the added ones are many, and everything they name is real.</summary>
    [Test]
    public void TheRumorsAreUniqueAndNameRealThings()
    {
        catalog.Rumors.Count.ShouldBeGreaterThanOrEqualTo(55);
        AddedRumors().Count.ShouldBeGreaterThanOrEqualTo(30);
        catalog.Rumors.Select(rumor => rumor.Id).ShouldBeUnique();
        catalog.Rumors.Select(rumor => rumor.Text).ShouldBeUnique();
        catalog.Rumors.Count(rumor => rumor.Alongside is not null).ShouldBeGreaterThanOrEqualTo(6);

        foreach (RumorInfo rumor in catalog.Rumors)
        {
            rumor.Text.Length.ShouldBeInRange(40, 500, rumor.Id);
            rumor.Text.Contains('\u2014').ShouldBeFalse(rumor.Id);
            rumor.Text.Contains("  ", StringComparison.Ordinal).ShouldBeFalse(rumor.Id);
            char.IsUpper(rumor.Text[0]).ShouldBeTrue(rumor.Id);
            "?!.".ShouldContain(rumor.Text[^1], rumor.Id);

            foreach (string? villager in new[] { rumor.Resident, rumor.Alongside })
            {
                if (villager is not null)
                {
                    catalog.Villager(villager).ShouldNotBeNull(rumor.Id);
                }
            }

            if (rumor.Gift is not null && AddedRumors().Contains(rumor))
            {
                game.Services.Director.Giftable(game.Context, rumor.Gift).ShouldBeTrue(rumor.Id);
            }

            if (rumor.Alongside is not null)
            {
                rumor.Resident.ShouldNotBeNull(rumor.Id);
                rumor.Alongside.ShouldNotBe(rumor.Resident, rumor.Id);
            }

            foreach (string? boss in new[] { rumor.Boss, rumor.Unfelled })
            {
                if (boss is not null)
                {
                    catalog.Bosses.ShouldContain(known => known.Kind == boss, rumor.Id);
                }
            }

            if (rumor.Song is not null)
            {
                catalog.Songs.ShouldContain(song => song.Id == rumor.Song, rumor.Id);
            }

            if (rumor.Boon is not null)
            {
                catalog.Offerings.ShouldContain(offering => offering.Id == rumor.Boon, rumor.Id);
            }

            if (rumor.Perk is not null)
            {
                catalog.Perks.ShouldContain(perk => perk.Id == rumor.Perk, rumor.Id);
            }
        }
    }

    /// <summary>The newest neighbors, each great beast, the islanders, honors, books, songs, gatherings and weather each have a letter.</summary>
    [Test]
    public void TheNewestContentHasLettersOfItsOwn()
    {
        foreach (string villager in new[] { "ansel", "linden", "dace", "rue" })
        {
            catalog.Rumors.Count(rumor => rumor.Resident == villager || rumor.Alongside == villager).ShouldBeGreaterThanOrEqualTo(2, villager);
        }

        foreach (string boss in new[] { "hoarfang", "caldera_drake", "leviathan" })
        {
            catalog.Rumors.Any(rumor => rumor.Boss == boss).ShouldBeTrue(boss);
            catalog.Rumors.Any(rumor => rumor.Unfelled == boss).ShouldBeTrue(boss);
        }

        foreach (string islander in new[] { "mags", "soot", "brisa" })
        {
            catalog.Rumors.Any(rumor => rumor.Resident == islander).ShouldBeTrue(islander);
        }

        catalog.Rumors.Any(rumor => rumor.Perk is not null).ShouldBeTrue();
        catalog.Rumors.Any(rumor => rumor.Books > 0).ShouldBeTrue();
        catalog.Rumors.Any(rumor => rumor.Song is not null).ShouldBeTrue();
        catalog.Rumors.Any(rumor => rumor.Festivals > 0).ShouldBeTrue();
        catalog.Rumors.Any(rumor => rumor.Boon is not null).ShouldBeTrue();
        catalog.Rumors.Any(rumor => rumor.Outposts > 0).ShouldBeTrue();
        catalog.Rumors.Count(rumor => rumor.Season is not null && rumor.Weather is not null).ShouldBeGreaterThanOrEqualTo(6);
    }

    /// <summary>Every rumor fits a settlement built to match it, and one that asks for more than a season or weather does not fit a bare one.</summary>
    [Test]
    public void EveryRumorCanBeSatisfied()
    {
        foreach (RumorInfo rumor in catalog.Rumors)
        {
            Reset();

            if (Asks(rumor))
            {
                game.Services.Scripted.Fits(game.Context, rumor).ShouldBeFalse(rumor.Id);
            }

            Match(rumor);

            game.Services.Scripted.Fits(game.Context, rumor).ShouldBeTrue(rumor.Id);
        }
    }

    /// <summary>A beast that has been felled stops being the subject of the letter about it still standing, and starts the other.</summary>
    [Test]
    public void AFelledBeastChangesTheLetter()
    {
        RumorInfo loose = catalog.Rumors.First(rumor => rumor.Id == "leviathan_deep");
        RumorInfo gone = catalog.Rumors.First(rumor => rumor.Id == "leviathan_shallows");
        game.Arrive("finn", "dace");
        game.World.Count("ship_level", 1);

        game.Services.Scripted.Fits(game.Context, loose).ShouldBeTrue();
        game.Services.Scripted.Fits(game.Context, gone).ShouldBeFalse();

        game.World.Count("boss_day_leviathan", 5);

        game.Services.Scripted.Fits(game.Context, loose).ShouldBeFalse();
        game.Services.Scripted.Fits(game.Context, gone).ShouldBeTrue();
    }

    /// <summary>Two neighbors need both to live here, and an honor, a song or a boon needs the world to hold it.</summary>
    [Test]
    public void PairsHonorsAndSongsNeedTheirSubjects()
    {
        RumorInfo pair = catalog.Rumors.First(rumor => rumor.Id == "dace_finn");
        RumorInfo honor = catalog.Rumors.First(rumor => rumor.Id == "honor_oldsalt");
        RumorInfo song = catalog.Rumors.First(rumor => rumor.Id == "song_lullaby");
        RumorInfo boon = catalog.Rumors.First(rumor => rumor.Id == "boon_plenty");
        game.Arrive("dace", "finn", "wren", "samira");

        game.Services.Scripted.Fits(game.Context, pair).ShouldBeTrue();
        game.Services.Scripted.Fits(game.Context, honor).ShouldBeFalse();
        game.Services.Scripted.Fits(game.Context, song).ShouldBeFalse();
        game.Services.Scripted.Fits(game.Context, boon).ShouldBeFalse();

        game.Player.Perks.Add("oldsalt");
        game.World.Songs.Add("lullaby");
        game.World.Boons.Add("plenty");

        game.Services.Scripted.Fits(game.Context, honor).ShouldBeTrue();
        game.Services.Scripted.Fits(game.Context, song).ShouldBeTrue();
        game.Services.Scripted.Fits(game.Context, boon).ShouldBeTrue();

        game.State.Villagers["finn"].Arrived = false;

        game.Services.Scripted.Fits(game.Context, pair).ShouldBeFalse();
    }

    /// <summary>The authored storyteller sends the letters about the newest neighbors once they live here, and not the ones about what has not happened.</summary>
    [Test]
    public void TheStorytellerSendsThem()
    {
        game.Arrive("dace", "finn", "halvard", "ansel", "linden", "orrin", "rue");
        game.World.Weather = Weather.Rain;

        for (int day = 0; day < 400; day++)
        {
            game.World.LettersToday = 0;
            game.World.EncountersToday = 0;
            game.World.Day++;
            game.Services.Scripted.PlanDay(game.Context);
        }

        string[] told = [.. game.World.Letters.Select(letter => letter.Text)];
        told.ShouldContain(text => text.Contains("Marsh of Probably", StringComparison.Ordinal));
        told.ShouldContain(text => text.Contains("sloop or a ferry", StringComparison.Ordinal));
        told.ShouldContain(text => text.Contains("little bell", StringComparison.Ordinal));
        told.ShouldContain(text => text.Contains("handle shaped", StringComparison.Ordinal));
        told.ShouldContain(text => text.Contains("Cross Ones", StringComparison.Ordinal));
        told.ShouldNotContain(text => text.Contains("four far shores", StringComparison.Ordinal));
        told.ShouldNotContain(text => text.Contains("Frostpeak road", StringComparison.Ordinal), "its writer does not live here");
    }

    /// <summary>The added happenings are all different, plain and made of real beasts, items and villagers, and some are rare, some linger and some are rare to come again.</summary>
    [Test]
    public void TheHappeningsAreUniqueAndReal()
    {
        Added().Count.ShouldBeGreaterThanOrEqualTo(30);
        Added().Count(happening => happening.Weight == 1).ShouldBeGreaterThanOrEqualTo(6);
        Added().Count(happening => happening.Lingers > 0).ShouldBeGreaterThanOrEqualTo(5);
        Added().Count(happening => happening.Rest == 40).ShouldBeGreaterThanOrEqualTo(6);
        catalog.Happenings.Select(happening => happening.Id).ShouldBeUnique();

        List<string> texts = [.. catalog.Happenings.Select(happening => happening.Text), .. catalog.Happenings.Select(happening => happening.Lingering).OfType<string>()];
        texts.ShouldBeUnique();

        foreach (HappeningInfo happening in catalog.Happenings)
        {
            happening.Text.EndsWith('.').ShouldBeTrue(happening.Id);
            char.IsUpper(happening.Text[0]).ShouldBeTrue(happening.Id);
            (happening.Lingers > 0).ShouldBe(happening.Lingering is not null, happening.Id);
            (happening.Spawns.Count + happening.Beasts.Count > 0 || happening.Parcel is not null).ShouldBeTrue(happening.Id);

            if (happening.Voice is not null)
            {
                catalog.Villager(happening.Voice.Villager).ShouldNotBeNull(happening.Id);
                happening.Voice.Text.Contains('\u2014').ShouldBeFalse(happening.Id);
            }

            if (happening.Parcel is not null)
            {
                catalog.Items.ShouldContainKey(happening.Parcel.Gift);
            }
        }
    }

    /// <summary>The newest beasts turn up in more places and weathers, the newer crops run wild round the farm, and the sea cave and every far island gained their own.</summary>
    [Test]
    public void TheNewestContentTurnsUpInMorePlaces()
    {
        foreach (string kind in new[] { "spine_urchin", "steam_newt", "lantern_eel", "icicle_stag", "coconut_crab", "cliff_lynx", "dune_jackal", "reed_piper", "stag_beetle", "sand_skipper" })
        {
            catalog.Happenings.Where(happening => happening.Beasts.Any(beast => beast.Kind == kind)).Select(happening => happening.Area).Distinct().Count().ShouldBeGreaterThanOrEqualTo(kind == "spine_urchin" ? 3 : 2, kind);
        }

        foreach (string crop in new[] { "okra", "passionfruit", "gooseberry", "butternut", "winter_melon", "chicory" })
        {
            catalog.Happenings.Any(happening => happening.Area == "settlement" && (happening.Spawns.Any(spawn => spawn.Items.Contains(crop)) || (happening.Parcel is not null && happening.Parcel.Gift == crop))).ShouldBeTrue(crop);
        }

        foreach (string place in new[] { "seacave", "corsair", "mangrove", "cinder", "glacier" })
        {
            catalog.Happenings.Count(happening => happening.Area == place).ShouldBeGreaterThanOrEqualTo(place == "seacave" ? 10 : 5, place);
        }

        catalog.Happenings.Where(happening => happening.Voice?.Villager is "dace" or "rue" or "ansel" or "linden").Count().ShouldBeGreaterThanOrEqualTo(4);
    }

    /// <summary>Each added happening can take place in an open game in its own season and weather, and leaves something to find.</summary>
    [Test]
    public void EveryAddedHappeningTakesPlace()
    {
        foreach (HappeningInfo happening in Added())
        {
            game.World.Day = 3 + (28 * (happening.Seasons.Count == 0 ? 0 : (int)happening.Seasons[0]));
            game.World.Weather = happening.Weathers.Count == 0 ? Weather.Sunny : happening.Weathers[0];
            game.World.Happened.Clear();
            game.World.EncountersToday = 0;
            game.World.MomentsToday = 0;
            game.World.LettersToday = 0;
            game.State.Enemies.Clear();
            game.State.Tell(happening.From == 0 ? 360 : happening.From);

            if (happening.Area is "corsair" or "mangrove" or "cinder" or "glacier")
            {
                game.Services.Actions.Map(game.Context, happening.Area);
            }

            if (Sender(happening) is { } sender)
            {
                game.Arrive(sender);
            }

            game.Services.Happenings.Options(game.Context).ShouldContain(option => option.Id == happening.Id, happening.Id);
            game.Services.Happenings.Run(game.Context, happening.Id).ShouldBeTrue(happening.Id);

            foreach (HappeningBeast beast in happening.Beasts)
            {
                game.State.Enemies.ShouldContain(enemy => enemy.Kind == beast.Kind, happening.Id);
            }
        }
    }

    /// <summary>A happening with a gift signed by a neighbor waits until that neighbor lives here.</summary>
    [Test]
    public void NoGiftComesFromANeighborNotYetHere()
    {
        Reset();
        List<HappeningInfo> signed = [.. catalog.Happenings.Where(happening => Sender(happening) is not null)];
        signed.ShouldNotBeEmpty();

        game.Services.Happenings.Options(game.Context).ShouldNotContain(option => signed.Contains(option));
    }

    private string? Sender(HappeningInfo happening)
        => catalog.Villagers.FirstOrDefault(villager => villager.Name == happening.Parcel?.From)?.Id;

    private void Reset()
    {
        game.World.Totals.Clear();
        game.World.Songs.Clear();
        game.World.Boons.Clear();
        game.Player.Perks.Clear();
        game.Player.Armor = null;

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            villager.Arrived = false;
        }
    }

    private List<RumorInfo> AddedRumors()
        => [.. catalog.Rumors.SkipWhile(rumor => rumor.Id != "two_docks").Skip(1)];

    private List<HappeningInfo> Added()
        => [.. catalog.Happenings.SkipWhile(happening => happening.Id != "stag_crossing").Skip(1)];

    private bool Asks(RumorInfo rumor)
        => rumor.Resident is not null || rumor.Island is not null || rumor.Boss is not null || rumor.Song is not null || rumor.Boon is not null || rumor.Perk is not null || rumor.Armored
            || rumor.Ships > 0 || rumor.Bosses > 0 || rumor.Docks > 0 || rumor.Outposts > 0 || rumor.Books > 0 || rumor.Festivals > 0 || rumor.Residents > 0 || rumor.Islanders > 0;

    private void Match(RumorInfo rumor)
    {
        WorldFacts world = game.World;
        List<string> living = [.. new[] { rumor.Resident, rumor.Alongside }.OfType<string>()];
        living.AddRange(catalog.Villagers.Where(villager => villager.Island is not null).Select(villager => villager.Id).Take(rumor.Islanders));
        game.Arrive([.. living]);
        world.Day = 3 + (28 * (int)(rumor.Season ?? Season.Spring));
        world.Weather = rumor.Weather ?? Weather.Sunny;

        if (rumor.Island is not null)
        {
            world.Count("outpost_" + rumor.Island, rumor.Level);
        }

        if (rumor.Boss is not null)
        {
            world.Count("boss_day_" + rumor.Boss, 2);
        }

        if (rumor.Song is not null)
        {
            world.Songs.Add(rumor.Song);
        }

        if (rumor.Boon is not null)
        {
            world.Boons.Add(rumor.Boon);
        }

        if (rumor.Perk is not null)
        {
            game.Player.Perks.Add(rumor.Perk);
        }

        if (rumor.Armored)
        {
            game.Player.Armor = "buccaneer_coat";
        }

        world.Count("ship_level", rumor.Ships);
        world.Count("bosses", rumor.Bosses);
        world.Count("docks", rumor.Docks);
        world.Count("outposts", rumor.Outposts);
        world.Count("books", rumor.Books);
        world.Count("festivals", rumor.Festivals);

        foreach (VillagerState waiting in game.State.Villagers.Values.Where(villager => !villager.Arrived).Take(Math.Max(0, rumor.Residents - game.State.Villagers.Values.Count(villager => villager.Arrived))))
        {
            waiting.Arrived = true;
        }
    }
}
