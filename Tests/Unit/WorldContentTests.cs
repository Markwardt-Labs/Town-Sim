namespace Markwardt.TownSim;

/// <summary>Tests of the festivals, multi-day events, puzzles and new dungeon beasts: that every name they use exists, and that a stage, a lever or a dial works.</summary>
internal sealed class WorldContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Each season has at least three festival days of the new kind, each with its two prep activities, and each new happening names only things that exist.</summary>
    [Test]
    public void FestivalsAndHappeningsAreWhole()
    {
        List<string> problems = [];
        foreach (Season season in Enum.GetValues<Season>())
        {
            season.MoreGatherings.Count.ShouldBeGreaterThanOrEqualTo(5, season.ToString());

            foreach ((int day, string name) in season.MoreGatherings)
            {
                string id = name.ToLowerInvariant().Replace(' ', '_');

                if (!catalog.Gatherings.Any(found => found.Name == name))
                {
                    problems.Add(name + " has no gathering");
                }

                foreach (string prep in (ReadOnlySpan<string>)[$"prep_{id}", $"prep_{id}_evening"])
                {
                    if (!catalog.Activities.Any(activity => activity.Id == prep))
                    {
                        problems.Add($"{name} lacks {prep}");
                    }
                }
            }
        }

        foreach (Season season in Enum.GetValues<Season>())
        {
            int sky = catalog.Happenings.Count(found => found.Seasons.Contains(season) && found.Weathers.Count > 0);
            sky.ShouldBeGreaterThanOrEqualTo(2, season.ToString());
        }

        catalog.Happenings.Select(found => found.Id).ShouldBeUnique();

        foreach (HappeningInfo found in catalog.Happenings)
        {
            if (found.Text.Contains('\u2014'))
            {
                problems.Add(found.Id + " has an em dash");
            }

            foreach (HappeningSpawn spawn in found.Spawns.Where(spawn => spawn.Kind != ObjectKind.Ore && spawn.Kind != ObjectKind.DigSpot))
            {
                problems.AddRange(spawn.Items.Where(item => !catalog.Items.ContainsKey(item)).Select(item => $"{found.Id} spawns unknown {item}"));
            }

            problems.AddRange(found.Beasts.Where(beast => !catalog.Enemies.ContainsKey(beast.Kind)).Select(beast => $"{found.Id} has unknown beast {beast.Kind}"));

            if (found.Parcel?.Gift is { } gift && !catalog.Items.ContainsKey(gift))
            {
                problems.Add($"{found.Id} sends unknown {gift}");
            }

            if (found.Voice is { } voice && !catalog.Villagers.Any(villager => villager.Id == voice.Villager))
            {
                problems.Add($"{found.Id} has unknown voice {voice.Villager}");
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>Every multi-day event runs two or three stages, names what exists, and has a journal page.</summary>
    [Test]
    public void EpisodesAreWhole()
    {
        List<string> problems = [];
        catalog.Episodes.Count.ShouldBeGreaterThanOrEqualTo(10);
        catalog.Episodes.Select(found => found.Id).ShouldBeUnique();

        foreach (EpisodeInfo found in catalog.Episodes)
        {
            if (found.Stages.Count is < 2 or > 3)
            {
                problems.Add($"{found.Id} has {found.Stages.Count} stages");
            }

            if (!catalog.Chronicle.Any(page => page.Id == "ep_" + found.Id))
            {
                problems.Add(found.Id + " has no page");
            }

            foreach (EpisodeStage stage in found.Stages)
            {
                if (stage.Text.Length < 10 || stage.Text.Contains('\u2014'))
                {
                    problems.Add(found.Id + " has a poor stage text");
                }

                foreach (HappeningSpawn spawn in stage.Spawns.Where(spawn => spawn.Kind != ObjectKind.Ore && spawn.Kind != ObjectKind.DigSpot))
                {
                    problems.AddRange(spawn.Items.Where(item => !catalog.Items.ContainsKey(item)).Select(item => $"{found.Id} spawns unknown {item}"));
                }

                problems.AddRange(stage.Beasts.Where(beast => !catalog.Enemies.ContainsKey(beast.Kind)).Select(beast => $"{found.Id} has unknown beast {beast.Kind}"));

                if (stage.Parcel?.Gift is { } gift && !catalog.Items.ContainsKey(gift))
                {
                    problems.Add($"{found.Id} sends unknown {gift}");
                }

                if (stage.Voice is { } voice && !catalog.Villagers.Any(villager => villager.Id == voice.Villager))
                {
                    problems.Add($"{found.Id} has unknown voice {voice.Villager}");
                }
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>A multi-day event begins on its day, lays its next stage each morning, and ends by writing its page.</summary>
    [Test]
    public void AnEpisodeRunsItsStages()
    {
        TestGame game = new();
        EpisodeInfo? chosen = null;

        foreach (EpisodeInfo found in catalog.Episodes)
        {
            game.World.Day = ((found.Seasons.Count > 0 ? (int)found.Seasons[0] : 0) * 28) + 10;
            game.World.Weather = found.Weathers.Count > 0 ? found.Weathers[0] : Weather.Sunny;

            if (game.Services.Episodes.Options(game.Context).Any(option => option.Id == found.Id))
            {
                chosen = found;
                break;
            }
        }

        chosen.ShouldNotBeNull();
        game.Services.Episodes.Start(game.Context, chosen.Id).ShouldBeTrue();
        game.World.Episode.ShouldBe(chosen.Id);
        game.Services.Episodes.Options(game.Context).ShouldBeEmpty("one runs at a time");
        game.Services.Episodes.Start(game.Context, chosen.Id).ShouldBeFalse();

        for (int day = 1; day < chosen.Stages.Count + 1 && game.World.Episode.Length > 0; day++)
        {
            game.Services.Episodes.NewDay(game.Context);
        }

        game.World.Episode.ShouldBe("");
        game.World.Lore.ShouldContain("ep_" + chosen.Id);
        game.World.Total("episodes").ShouldBe(1);
    }

    /// <summary>Every puzzle names real parts, an answer in range, a page and clue, and a prize that exists.</summary>
    [Test]
    public void PuzzlesAreWhole()
    {
        List<string> problems = [];
        catalog.Puzzles.Count.ShouldBeGreaterThanOrEqualTo(12);
        catalog.Puzzles.Select(found => found.Id).ShouldBeUnique();

        foreach (PuzzleInfo found in catalog.Puzzles)
        {
            int parts = found.Parts.Count;

            if (found.Kind == PuzzleKind.Sequence)
            {
                if (found.Answer.Count != parts || found.Answer.Distinct().Count() != parts || found.Answer.Any(position => position < 0 || position >= parts))
                {
                    problems.Add(found.Id + " has a broken order");
                }

                foreach (string part in found.Parts)
                {
                    if (!art.Has($"fixture_puzzle_{part}") || !art.Has($"fixture_puzzle_{part}_lit"))
                    {
                        problems.Add($"{found.Id} lacks art for {part}");
                    }
                }
            }
            else if (found.Answer.Count != parts || found.Answer.Any(turn => turn is < 0 or > 3))
            {
                problems.Add(found.Id + " has a broken dial setting");
            }

            if (!catalog.Chronicle.Any(page => page.Id == "puzzle_" + found.Id))
            {
                problems.Add(found.Id + " has no page");
            }

            if (!catalog.Inscriptions.Any(inscription => inscription.Id == "puzzle_" + found.Id))
            {
                problems.Add(found.Id + " has no clue");
            }

            if (found.Item is not null && !catalog.Items.ContainsKey(found.Item))
            {
                problems.Add($"{found.Id} gives unknown {found.Item}");
            }

            if (found.Area is not null && !catalog.Regions.Any(region => region.Area == found.Area) && !catalog.Islands.Any(island => island.Id == found.Area))
            {
                problems.Add($"{found.Id} is in no area {found.Area}");
            }
        }

        foreach (FloorEventInfo found in catalog.FloorEvents.Where(room => room.Puzzle is not null))
        {
            if (!catalog.Puzzles.Any(puzzle => puzzle.Id == found.Puzzle && puzzle.Area is null))
            {
                problems.Add($"{found.Id} has unknown puzzle {found.Puzzle}");
            }
        }

        foreach (PuzzleInfo found in catalog.Puzzles.Where(puzzle => puzzle.Area is null))
        {
            if (!catalog.FloorEvents.Any(room => room.Puzzle == found.Id))
            {
                problems.Add($"{found.Id} is in no room");
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>A wrong brazier stings the hale, but never mends a farmer already worse off than it would leave them.</summary>
    [Test]
    public void AWrongBrazierNeverMends()
    {
        TestGame game = new();
        Zone zone = game.State.Zones().First();
        PuzzleInfo sequence = catalog.Puzzles.First(found => found.Kind == PuzzleKind.Sequence);
        game.Services.Puzzles.Lay(game.Context, zone, sequence).ShouldBeTrue();
        int wrong = Enumerable.Range(0, sequence.Parts.Count).First(index => index != sequence.Answer[0]);
        KeyValuePair<int, MapObject> brazier = zone.Map.Objects.First(pair => pair.Value.Text == $"{sequence.Id}|{wrong}");
        game.Player.Health = 3;

        game.Services.Puzzles.Use(game.Context, game.Player, zone.Map, zone.Map.CellAt(brazier.Key), brazier.Value);

        game.Player.Health.ShouldBe(3);
    }

    /// <summary>A lit order opens a sequence puzzle, a wrong brazier puts them all out, and a dial puzzle opens once every dial faces its answer.</summary>
    [Test]
    public void PuzzlesSolveOnTheirAnswer()
    {
        TestGame game = new();
        Zone zone = game.State.Zones().First();
        PuzzleInfo sequence = catalog.Puzzles.First(found => found.Kind == PuzzleKind.Sequence);
        game.Services.Puzzles.Lay(game.Context, zone, sequence).ShouldBeTrue();
        MapState map = zone.Map;
        List<(Cell Cell, MapObject Piece)> pieces = [.. map.Objects.Where(pair => pair.Value.Text?.StartsWith(sequence.Id + "|", StringComparison.Ordinal) == true).Select(pair => (map.CellAt(pair.Key), pair.Value))];
        pieces.Count.ShouldBe(sequence.Parts.Count);
        (Cell Cell, MapObject Piece) At(int index) => pieces.First(piece => piece.Piece.Text == $"{sequence.Id}|{index}");

        int wrong = Enumerable.Range(0, sequence.Parts.Count).First(index => index != sequence.Answer[0]);
        game.Player.Health = 100;
        game.Services.Puzzles.Use(game.Context, game.Player, map, At(wrong).Cell, At(wrong).Piece);
        game.Player.Health.ShouldBeLessThan(100);
        pieces.ShouldAllBe(piece => piece.Piece.Health == 1);

        foreach (int index in sequence.Answer)
        {
            game.Services.Puzzles.Solved(map, sequence).ShouldBeFalse();
            game.Services.Puzzles.Use(game.Context, game.Player, map, At(index).Cell, At(index).Piece);
        }

        game.Services.Puzzles.Solved(map, sequence).ShouldBeTrue();
        game.World.Lore.ShouldContain("puzzle_" + sequence.Id);
        game.World.Total("puzzles").ShouldBe(1);

        PuzzleInfo dials = catalog.Puzzles.First(found => found.Kind == PuzzleKind.Dials);
        game.Services.Puzzles.Lay(game.Context, zone, dials).ShouldBeTrue();
        List<(Cell Cell, MapObject Piece)> wheels = [.. map.Objects.Where(pair => pair.Value.Text?.StartsWith(dials.Id + "|", StringComparison.Ordinal) == true).Select(pair => (map.CellAt(pair.Key), pair.Value))];
        wheels.Count.ShouldBe(dials.Parts.Count);
        game.Services.Puzzles.Solved(map, dials).ShouldBeFalse();

        foreach ((Cell cell, MapObject piece) in wheels)
        {
            int index = int.Parse(piece.Text!.Split('|')[1], System.Globalization.CultureInfo.InvariantCulture);
            piece.Look = (dials.Answer[index] + 3) % 4;
        }

        foreach ((Cell cell, MapObject piece) in wheels)
        {
            game.Services.Puzzles.Use(game.Context, game.Player, map, cell, piece);
        }

        game.Services.Puzzles.Solved(map, dials).ShouldBeTrue();
        game.World.Lore.ShouldContain("puzzle_" + dials.Id);
    }

    /// <summary>Every new beast is drawn, its calls, shots and drops exist, and its floors and delves name only real kinds.</summary>
    [Test]
    public void DungeonBeastsAreWhole()
    {
        List<string> problems = [];
        string[] fresh = ["bone_lobber", "tallow_slime", "rock_borer", "lode_golem", "crystal_weaver", "lamp_moth", "spore_mother", "gloom_hound", "tomb_sentinel", "rime_wight", "ember_imp", "basalt_ram", "lost_prospector", "cog_hound", "brine_lurker", "vault_warden", "grave_mite", "pit_foreman", "frozen_prospector", "deep_choir", "grave_marshal", "boiler_baron"];

        foreach (string kind in fresh)
        {
            if (!catalog.Enemies.TryGetValue(kind, out EnemyInfo? enemy))
            {
                problems.Add(kind + " is missing");
                continue;
            }

            if (!art.Has("enemy_" + kind))
            {
                problems.Add(kind + " is not drawn");
            }

            if (enemy.Calls is not null && !catalog.Enemies.ContainsKey(enemy.Calls))
            {
                problems.Add($"{kind} calls unknown {enemy.Calls}");
            }

            problems.AddRange(enemy.Drops.Keys.Where(item => !catalog.Items.ContainsKey(item)).Select(item => $"{kind} drops unknown {item}"));
        }

        catalog.Enemies.Keys.Intersect(fresh).Count().ShouldBe(fresh.Length);

        foreach (BossInfo master in catalog.MiniBosses)
        {
            if (!catalog.Enemies.ContainsKey(master.Kind) || !catalog.Items.ContainsKey(master.Trophy) || !art.Has("item_" + master.Trophy))
            {
                problems.Add(master.Kind + " lacks its trophy");
            }
        }

        foreach (DelveInfo delve in catalog.Delves)
        {
            problems.AddRange(delve.Beasts.Where(beast => !catalog.Enemies.ContainsKey(beast.Kind)).Select(beast => $"{delve.Id} has unknown beast {beast.Kind}"));
        }

        foreach (MineTier tier in catalog.MineTiers)
        {
            problems.AddRange(tier.Kinds.Keys.Where(kind => !catalog.Enemies.ContainsKey(kind)).Select(kind => $"a band has unknown kind {kind}"));
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
        catalog.Delves.Count.ShouldBeGreaterThanOrEqualTo(14);
        catalog.MiniBosses.Count.ShouldBeGreaterThanOrEqualTo(8);
    }

    /// <summary>The new hidden things are twenty or more, every chain leads back to something real, and their prizes exist and their kinds are drawn.</summary>
    [Test]
    public void HiddenThingsAreWhole()
    {
        List<string> problems = [];
        List<SecretInfo> fresh = [.. catalog.Secrets.Skip(24)];
        fresh.Count.ShouldBeGreaterThanOrEqualTo(20);
        catalog.Secrets.Select(secret => secret.Id).ShouldBeUnique();

        foreach (SecretInfo secret in fresh)
        {
            if (secret.After is not null && !catalog.Secrets.Any(known => known.Id == secret.After))
            {
                problems.Add($"{secret.Id} follows unknown {secret.After}");
            }

            if (secret.Item is not null && !catalog.Items.ContainsKey(secret.Item))
            {
                problems.Add($"{secret.Id} gives unknown {secret.Item}");
            }

            if (secret.Gives is not null && !catalog.Items.ContainsKey(secret.Gives))
            {
                problems.Add($"{secret.Id} asks unknown {secret.Gives}");
            }

            if (!catalog.Regions.Any(region => region.Area == secret.Area) && !catalog.Islands.Any(island => island.Id == secret.Area))
            {
                problems.Add($"{secret.Id} lies in no area {secret.Area}");
            }

            if (secret.Page.Contains('\u2014') || secret.Shut.Contains('\u2014'))
            {
                problems.Add(secret.Id + " has an em dash");
            }
        }

        foreach (SecretKind kind in Enum.GetValues<SecretKind>())
        {
            if (!art.Has("fixture_secret_" + kind.ToString().ToLowerInvariant()))
            {
                problems.Add(kind + " is not drawn");
            }
        }

        fresh.Count(secret => secret.Moons.Count > 0).ShouldBeGreaterThanOrEqualTo(3);
        fresh.Count(secret => secret.Kind == SecretKind.Tablet).ShouldBeGreaterThanOrEqualTo(4);
        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>A hidden thing that follows another is not laid, and does not open, until the first is found.</summary>
    [Test]
    public void AChainShowsOneLinkAtATime()
    {
        TestGame game = new();
        SecretInfo second = catalog.Secrets.First(secret => secret.Id == "ferry_tablet_2");
        game.World.Lore.Remove("secret_ferry_tablet_1");

        for (int again = 0; again < 2; again++)
        {
            game.Services.Secrets.NewDay(game.Context);
        }

        game.State.Maps.Values.SelectMany(map => map.Objects.Values).Count(found => found.Text == "ferry_tablet_2").ShouldBe(0);
        game.Services.Secrets.Opens(game.Context, game.Player, second).ShouldBeFalse();

        game.World.Lore.Add("secret_ferry_tablet_1");
        game.Services.Secrets.NewDay(game.Context);
        game.State.Maps.Values.SelectMany(map => map.Objects.Values).Count(found => found.Text == "ferry_tablet_2").ShouldBe(1);
    }

    /// <summary>The new birds and insects are drawn, eat and sell things that exist, and are about in the places and seasons they name.</summary>
    [Test]
    public void WildlifeIsWhole()
    {
        List<string> problems = [];
        string[] birds = ["wood_pigeon", "curlew", "storm_petrel", "grey_goose", "little_owl", "steam_wagtail", "wheatear", "crossbill", "lapwing", "avocet"];
        string[] bugs = ["leafcutter_bee", "scarlet_tiger", "water_boatman", "rove_beetle", "bog_skipper", "frost_midge"];

        foreach (string id in birds)
        {
            BirdInfo? bird = catalog.Birds.FirstOrDefault(known => known.Id == id);

            if (bird is null || !art.Has("bird_" + id) || !art.Has($"bird_{id}_peck") || bird.Diet.Any(item => !catalog.Items.ContainsKey(item)) || bird.Seasons.Count == 0 || bird.Maps.Count == 0)
            {
                problems.Add(id + " is not whole");
            }
        }

        foreach (string id in bugs)
        {
            CritterInfo? critter = catalog.Critters.FirstOrDefault(known => known.Id == id);

            if (critter is null || !catalog.Items.ContainsKey(id) || !art.Has("item_" + id) || !art.Has("tank_" + id) || critter.Seasons.Count == 0 || critter.Maps.Count == 0)
            {
                problems.Add(id + " is not whole");
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>Every other way past an obstacle names items, tasks and friends that exist, and a good share of obstacles have more than the helper's way.</summary>
    [Test]
    public void ObstaclesHaveOtherWays()
    {
        List<string> problems = [];
        catalog.Obstacles.Count(obstacle => obstacle.Ways.Count > 0).ShouldBeGreaterThanOrEqualTo(15);
        catalog.Obstacles.SelectMany(obstacle => obstacle.Ways).Select(way => way.Kind).Distinct().Count().ShouldBe(Enum.GetValues<WayKind>().Length);

        foreach (ObstacleInfo obstacle in catalog.Obstacles)
        {
            foreach (ObstacleWay way in obstacle.Ways)
            {
                problems.AddRange(way.Materials.Keys.Where(item => !catalog.Items.ContainsKey(item)).Select(item => $"{obstacle.Id} asks unknown {item}"));

                if (way.Tool is not null && !catalog.Items.ContainsKey(way.Tool))
                {
                    problems.Add($"{obstacle.Id} asks unknown tool {way.Tool}");
                }

                if (way.Task is not null && catalog.Task(way.Task) is null)
                {
                    problems.Add($"{obstacle.Id} asks unknown favor {way.Task}");
                }

                if (way.Kind == WayKind.Companion && !catalog.Companions.Any(companion => companion.Knack == way.Knack))
                {
                    problems.Add($"{obstacle.Id} asks for a friend nobody is");
                }

                if (way.Text.Contains('\u2014'))
                {
                    problems.Add(obstacle.Id + " has an em dash");
                }
            }
        }

        catalog.Puzzles.Count(puzzle => puzzle.Item == "gate_key").ShouldBeGreaterThan(0);
        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>A key opens an obstacle when its helper is absent, a held tool of enough grade does too, and a short tool or a missing key does nothing.</summary>
    [Test]
    public void AKeyOrAToolClearsAnObstacle()
    {
        TestGame game = new();
        game.State.Villagers["orrin"].Arrived = false;
        game.State.Villagers["cassius"].Arrived = false;

        game.Services.Settlement.Clear(game.Context, game.Player, "dunegate");
        game.World.Cleared.ShouldNotContain("dunegate");

        game.Hold(game.Player, "gate_key");
        game.Services.Settlement.Clear(game.Context, game.Player, "dunegate");
        game.World.Cleared.ShouldContain("dunegate");
        game.Player.Inventory.CountOf("gate_key").ShouldBe(0);

        game.Hold(game.Player, "pickaxe_1");
        game.Services.Settlement.Clear(game.Context, game.Player, "rockfall");
        game.World.Cleared.ShouldNotContain("rockfall");

        game.Hold(game.Player, "pickaxe_3");
        game.Services.Settlement.Clear(game.Context, game.Player, "rockfall");
        game.World.Cleared.ShouldContain("rockfall");
        game.Player.Inventory.CountOf("pickaxe_3").ShouldBe(1);
    }

    /// <summary>A challenge area is laid shut, a way in opens it and sends out its guardians, and once they are down it pays out and writes its page.</summary>
    [Test]
    public void AChallengeAreaOpensAndPaysOut()
    {
        TestGame game = new();
        ChallengeInfo challenge = game.Context.Catalog.Challenges.First(found => found.Id == "high_ledge");
        catalog.Challenges.Count.ShouldBe(3);
        catalog.Challenges.ShouldAllBe(found => found.Ways.Count >= 3 && found.Guards.All(guard => catalog.Enemies.ContainsKey(guard.Kind)) && (found.Item == null || catalog.Items.ContainsKey(found.Item)) && art.Has("fixture_" + found.Look) && catalog.Chronicle.Any(page => page.Id == "chal_" + found.Id));

        foreach (ObstacleInfo obstacle in game.Context.Catalog.Obstacles.Where(obstacle => obstacle.Area == challenge.Area))
        {
            game.World.Cleared.Add(obstacle.Id);
        }

        game.Services.Challenges.NewDay(game.Context);
        (MapState map, int index, MapObject fixture) = game.State.Maps.Values.SelectMany(floor => floor.Objects.Where(pair => pair.Value.Text == challenge.Id).Select(pair => (floor, pair.Key, pair.Value))).Single();
        Cell cell = map.CellAt(index);

        game.Services.Challenges.Use(game.Context, game.Player, map, cell, fixture);
        fixture.Age.ShouldBe(0);

        game.Hold(game.Player, "rope", 12);
        game.Services.Challenges.Use(game.Context, game.Player, map, cell, fixture);
        fixture.Age.ShouldBe(1);
        game.State.Enemies.Count(enemy => enemy.Champion && challenge.Guards.Any(guard => guard.Kind == enemy.Kind)).ShouldBeGreaterThan(0);

        game.Services.Challenges.Use(game.Context, game.Player, map, cell, fixture);
        game.World.Lore.ShouldNotContain("chal_" + challenge.Id);

        game.State.Enemies.RemoveAll(enemy => challenge.Guards.Any(guard => guard.Kind == enemy.Kind));
        long money = game.World.Money;
        game.Services.Challenges.Use(game.Context, game.Player, map, cell, fixture);
        game.World.Lore.ShouldContain("chal_" + challenge.Id);
        (game.World.Money - money).ShouldBe(challenge.Money);
        fixture.Health.ShouldBe(0);
    }

    /// <summary>A lesser master with a second phase calls its helpers once, when it falls to half its health.</summary>
    [Test]
    public void AMasterCallsHelpersAtHalfHealth()
    {
        TestGame game = new();
        BossInfo lair = game.Context.Catalog.MiniBosses.First(found => found.Phase is not null);
        game.State.Enemies.Clear();
        MapState floor = game.Services.Actions.Map(game.Context, lair.Place);
        EnemyState master = game.State.Enemies.First(enemy => enemy.Map == lair.Place && enemy.Kind == lair.Kind);
        int before = game.State.Enemies.Count(enemy => enemy.Map == lair.Place);
        game.Stand(game.Player, new Cell((int)master.X - 2, (int)master.Y), lair.Place);

        game.Services.Combat.Wound(game.Context, game.Player, master, 10);
        master.Phased.ShouldBeFalse();

        for (int blow = 0; blow < 200 && !master.Phased && master.Health > 0; blow++)
        {
            game.Services.Combat.Wound(game.Context, game.Player, master, 20);
        }

        master.Phased.ShouldBeTrue();
        game.State.Enemies.Count(enemy => enemy.Map == lair.Place && enemy.Kind == lair.Phase).ShouldBeGreaterThanOrEqualTo(3);
        int after = game.State.Enemies.Count(enemy => enemy.Map == lair.Place);

        game.Services.Combat.Wound(game.Context, game.Player, master, 10);
        game.State.Enemies.Count(enemy => enemy.Map == lair.Place).ShouldBe(after);
        after.ShouldBeGreaterThan(before);
        floor.Id.ShouldBe(lair.Place);
    }
}
