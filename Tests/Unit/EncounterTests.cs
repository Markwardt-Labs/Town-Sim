namespace Markwardt.TownSim;

/// <summary>Tests of the wayfarers of the open country: that the catalog is whole, and that a talk with one validates, charges and rewards.</summary>
internal sealed class EncounterTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Every outdoor area has a pool of six to ten distinct wayfarers, with their journal lines, and every name they use exists.</summary>
    [Test]
    public void EveryAreaHasAWholePool()
    {
        Catalog catalog = new();
        List<string> problems = [];

        foreach (IGrouping<string, EncounterInfo> area in catalog.Encounters.GroupBy(found => found.Area))
        {
            if (area.Count() is < 6 or > 10 || area.Select(found => found.Kind).Distinct().Count() < 5)
            {
                problems.Add($"{area.Key} has {area.Count()} wayfarers of {area.Select(found => found.Kind).Distinct().Count()} kinds");
            }
        }

        catalog.Encounters.Select(found => found.Id).Distinct().Count().ShouldBe(catalog.Encounters.Count);
        catalog.Encounters.Select(found => found.Area).Distinct().Count().ShouldBeGreaterThanOrEqualTo(13);

        foreach (EncounterInfo found in catalog.Encounters)
        {
            if (!catalog.Chronicle.Any(page => page.Id == "enc_" + found.Id))
            {
                problems.Add(found.Id + " has no journal page");
            }

            if (found.Lines.Count < 2 || found.Options.Count is < 2 or > 3 || found.Options.Select(option => option.Label).Distinct().Count() != found.Options.Count)
            {
                problems.Add(found.Id + " has too few lines or odd choices");
            }

            if (!catalog.Regions.Any(region => region.Area == found.Area) && !catalog.Islands.Any(island => island.Id == found.Area))
            {
                problems.Add(found.Id + " is in no area");
            }

            foreach (string need in found.Needs)
            {
                string[] parts = need.Split(':');

                if (parts[0] is not ("cleared" or "day" or "lore" or "total") || (parts[0] == "cleared" && !catalog.Obstacles.Any(obstacle => obstacle.Id == parts[1])))
                {
                    problems.Add($"{found.Id} needs {need}");
                }
            }

            foreach (EncounterOption option in found.Options)
            {
                if (option.Item is { } item && !catalog.Items.ContainsKey(item))
                {
                    problems.Add($"{found.Id} asks for {item}");
                }

                problems.AddRange(option.Outcomes.Where(outcome => !Valid(catalog, outcome)).Select(outcome => $"{found.Id}: {outcome}"));
            }

            string text = string.Concat(found.Lines) + string.Concat(found.Options.Select(option => option.Label + option.Reply)) + found.Note;

            if (text.Contains('\u2014'))
            {
                problems.Add(found.Id + " has a long dash");
            }
        }

        problems.ShouldBeEmpty(string.Join("\n", problems));
    }

    /// <summary>A day lays at most one wayfarer in an area, and a new day sweeps yesterday's away.</summary>
    [Test]
    public void ADayLaysOneToAnAreaAndSweepsTheLast()
    {
        TestGame game = new();
        game.World.Day = 30;
        int laid = 0;

        for (int again = 0; again < 12; again++)
        {
            game.Services.Encounters.NewDay(game.Context);

            foreach (Zone zone in game.State.Zones())
            {
                int here = zone.Objects.Count(pair => pair.Value.Item.StartsWith("encounter_", StringComparison.Ordinal));
                here.ShouldBeLessThanOrEqualTo(1, zone.Id);
                laid += here;
            }
        }

        laid.ShouldBeGreaterThan(0);
    }

    /// <summary>What a talk offers is only taken if the player can pay, a wrong text does nothing, and a decided talk puts the wayfarer away and writes the journal.</summary>
    [Test]
    public void AnAnswerChargesRewardsAndPutsTheWayfarerAway()
    {
        TestGame game = new();
        game.World.Day = 30;
        game.State.Minutes = 700;
        EncounterInfo found = game.Context.Catalog.Encounters.First(known => known.Id == "home_tinker_cart");
        game.Services.Encounters.Send(game.Context, found.Id).ShouldBeTrue();
        (int index, MapObject fixture) = game.Farm.Objects.Where(pair => pair.Value.Text == found.Id).Select(pair => (pair.Key, pair.Value)).Single();
        Cell cell = game.Farm.CellAt(index);
        game.Services.Encounters.Use(game.Context, game.Player, game.Farm, cell, fixture);
        game.Player.Conversation.ShouldNotBeNull();
        game.Player.Conversation!.Choices.Count.ShouldBe(found.Options.Count + 1);

        game.Services.Encounters.Answer(game.Context, game.Player, "Hand me everything");
        game.Player.Conversation.Closing.ShouldBeFalse();

        long money = game.World.Money = 500;
        string rope = game.Player.Conversation.Choices[0];
        rope.ShouldContain("90g");
        game.Services.Encounters.Answer(game.Context, game.Player, rope);
        ((long)game.World.Money).ShouldBe(money - 90);
        ((long)game.Player.Inventory.CountOf("rope")).ShouldBe(1);
        game.Player.Conversation!.Closing.ShouldBeTrue();
        game.Farm.ObjectAt(cell).ShouldNotBeNull("a purchase leaves the peddler");

        game.Services.Encounters.Answer(game.Context, game.Player, game.Player.Conversation.Choices[0]);
        game.Player.Conversation.ShouldBeNull();

        game.Services.Encounters.Use(game.Context, game.Player, game.Farm, cell, fixture);
        game.World.Money = 10;
        game.Services.Encounters.Answer(game.Context, game.Player, game.Player.Conversation!.Choices[0]);
        game.Player.Conversation.Closing.ShouldBeFalse("too poor");
        ((long)game.World.Money).ShouldBe(10);

        game.Hold(game.Player, "copper_bar");
        game.Services.Encounters.Answer(game.Context, game.Player, game.Player.Conversation.Choices[2]);
        ((long)game.Player.Inventory.CountOf("iron_bar")).ShouldBe(2);
        game.Farm.ObjectAt(cell).ShouldBeNull("the trade ended it");
        game.World.Lore.ShouldContain("enc_" + found.Id);
        game.World.Happened.ShouldContainKey("enc_" + found.Id);
    }

    /// <summary>A pack outcome brings enemies with a champion, a wrong riddle answer keeps its item and the wayfarer, and a right one takes it.</summary>
    [Test]
    public void FightsAndRiddlesWork()
    {
        TestGame game = new();
        game.World.Day = 30;
        EncounterInfo ambush = game.Context.Catalog.Encounters.First(known => known.Id == "wood_toll_ambush");
        game.World.Cleared.Add("log");
        game.Services.Encounters.Send(game.Context, "wood_toll_ambush").ShouldBeFalse("not at this hour");
        game.State.Minutes = 700;
        game.Services.Encounters.Send(game.Context, ambush.Id).ShouldBeTrue();
        MapState forest = game.State.MapOf("forest")!;
        (int index, MapObject fixture) = forest.Objects.Where(pair => pair.Value.Text == ambush.Id).Select(pair => (pair.Key, pair.Value)).Single();
        game.Services.Encounters.Use(game.Context, game.Player, forest, forest.CellAt(index), fixture);
        int enemies = game.State.Enemies.Count;
        game.Services.Encounters.Answer(game.Context, game.Player, "Stand and fight");
        game.State.Enemies.Count.ShouldBe(enemies + 3);
        game.State.Enemies.Skip(enemies).Count(enemy => enemy.Champion).ShouldBe(1);

        game.Player.Conversation = null;
        game.World.Day = 40;
        game.State.Minutes = 1100;
        game.Services.Encounters.Send(game.Context, "wood_pine_hermit").ShouldBeTrue();
        (int spot, MapObject hermit) = forest.Objects.Where(pair => pair.Value.Text == "wood_pine_hermit").Select(pair => (pair.Key, pair.Value)).Single();
        game.Hold(game.Player, "feather");
        game.Services.Encounters.Use(game.Context, game.Player, forest, forest.CellAt(spot), hermit);
        game.Services.Encounters.Answer(game.Context, game.Player, game.Player.Conversation!.Choices.First(choice => choice.Contains("feather")));
        game.Player.Inventory.CountOf("feather").ShouldBe(1);
        forest.ObjectAt(forest.CellAt(spot)).ShouldNotBeNull();
        game.Services.Encounters.Answer(game.Context, game.Player, "Continue");
        game.Player.Conversation.ShouldBeNull();
        game.Hold(game.Player, "honey");
        game.Services.Encounters.Use(game.Context, game.Player, forest, forest.CellAt(spot), hermit);
        game.Services.Encounters.Answer(game.Context, game.Player, game.Player.Conversation!.Choices.First(choice => choice.Contains("honey")));
        game.Player.Inventory.CountOf("honey").ShouldBe(0);
        forest.ObjectAt(forest.CellAt(spot)).ShouldBeNull();
    }

    private bool Valid(Catalog catalog, string outcome)
    {
        string[] parts = outcome.Split(':');
        bool Number(int at)
            => parts.Length > at && int.TryParse(parts[at], out int _);

        return parts[0] switch
        {
            "item" => catalog.Items.ContainsKey(parts[1]) && (parts.Length == 2 || Number(2)),
            "gold" or "lose" or "heal" or "hurt" => Number(1),
            "feed" => Enum.TryParse(parts[1], true, out BuffKind _) && Number(2),
            "points" => catalog.Villager(parts[1]) is not null && Number(2),
            "skill" => Enum.TryParse(parts[1], true, out SkillKind _) && Number(2),
            "letter" => parts.Length >= 3 && catalog.Items.ContainsKey(parts[2]),
            "count" => parts.Length == 2,
            "fight" => catalog.Enemies.ContainsKey(parts[1]) && Number(2) && (parts.Length == 3 || parts[3] == "champion"),
            "lore" => catalog.Chronicle.Any(page => page.Id == parts[1]),
            _ => false,
        };
    }
}
