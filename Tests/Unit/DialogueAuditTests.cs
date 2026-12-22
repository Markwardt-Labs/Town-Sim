namespace Markwardt.TownSim;

/// <summary>Tests of the written dialogue as a whole: that no phrasing is repeated across speakers, that every line fits its balloon and its place, that every token is one the game fills in and that every condition names something real.</summary>
internal sealed class DialogueAuditTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    private readonly string[] tokens = ["name", "host", "year", "season", "remedy", "player", "pet", "meal", "kin", "item", "held", "hat", "doing", "count", "company", "companion", "place"];

    private IEnumerable<(string Where, string Text)> Said
        => catalog.Tales.Voices.Select(line => ($"voice {line.Villager}", line.Text))
            .Concat(catalog.Plays.SelectMany(play => play.Beats.Where(beat => beat.Kind == BeatKind.Say).Select(beat => ($"play {play.Id}", beat.Text))));

    /// <summary>Every line is short enough for the balloon it is shown in, trimmed, and free of dashes, quotation marks and stray markup.</summary>
    [Test]
    public void EveryLineFitsItsBalloon()
    {
        List<string> faults = [];

        foreach (VoiceLine line in catalog.Tales.Voices)
        {
            if (line.Text.Length > 140)
            {
                faults.Add($"{line.Villager} {line.Kind} is {line.Text.Length} long: {line.Text}");
            }
        }

        foreach ((string where, string text) in Said)
        {
            if (text.Length > 230 || text != text.Trim() || text.Contains('\u2014') || text.Contains('"') || text.Contains("  ", StringComparison.Ordinal))
            {
                faults.Add($"{where}: {text}");
            }
        }

        foreach (TownEventInfo found in catalog.TownEvents)
        {
            foreach (TownEventStage stage in found.Stages.Where(stage => stage.Text.Length > 200 || stage.Text != stage.Text.Trim()))
            {
                faults.Add($"event {found.Id} day {stage.Day}: {stage.Text}");
            }
        }

        faults.ShouldBeEmpty();
    }

    /// <summary>A number of things is said in the plural, except of what is not counted.</summary>
    [Test]
    public void CountedThingsAreSaidInTheirNumber()
        => new[] { "parsnip", "wild mushroom", "blueberry", "peach", "baked potato", "bolt of linen", "goat milk", "pine nuts", "carp" }.Select(name => name.Counted(5))
            .ShouldBe(["parsnips", "wild mushrooms", "blueberries", "peaches", "baked potatoes", "bolts of linen", "goat milk", "pine nuts", "carp"]);

    /// <summary>Every {token} in a line is one the game fills in.</summary>
    [Test]
    public void EveryTokenIsKnown()
    {
        System.Text.RegularExpressions.Regex pattern = new(@"\{([a-z_]+)\}");
        Said.SelectMany(said => pattern.Matches(said.Text).Select(match => (said.Where, Token: match.Groups[1].Value))).Where(found => !tokens.Contains(found.Token)).ShouldBeEmpty();
    }

    /// <summary>A line is told by one voice only: no line of a neighbor's voice is spoken in any play, and no two plays share one.</summary>
    [Test]
    public void NoLineIsToldTwice()
    {
        List<string> voices = [.. catalog.Tales.Voices.Select(line => line.Text)];
        List<string> spoken = [.. catalog.Plays.Where(play => !play.Id.StartsWith("birthday_", StringComparison.Ordinal)).SelectMany(play => play.Beats.Where(beat => beat.Kind == BeatKind.Say).Select(beat => beat.Text))];
        voices.Intersect(spoken).ShouldBeEmpty();
        spoken.GroupBy(text => text).Where(group => group.Count() > 1 && group.Key.Length > 24).Select(group => group.Key).ShouldBeEmpty();
    }

    /// <summary>No neighbor opens more than a few of their lines of one kind with the same three words, which reads as a tic.</summary>
    [Test]
    public void NoVoiceRepeatsItsOpening()
    {
        List<string> faults = [];

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            foreach (VoiceKind kind in Enum.GetValues<VoiceKind>())
            {
                foreach (IGrouping<string, VoiceLine> group in catalog.Tales.Lines(villager.Id, kind).GroupBy(line => string.Join(' ', line.Text.Split(' ').Take(3)).ToLowerInvariant()))
                {
                    if (group.Count() > 4)
                    {
                        faults.Add($"{villager.Id} {kind} opens {group.Count()} times with: {group.Key}");
                    }
                }
            }
        }

        faults.ShouldBeEmpty();
    }

    /// <summary>No more than three neighbors open a talk line with the same four words, unless it speaks to something the farmer has done.</summary>
    [Test]
    public void NoOpeningIsSharedByMany()
    {
        catalog.Tales.Voices.Where(line => line.Kind == VoiceKind.Talk && !line.Text.StartsWith("You", StringComparison.Ordinal))
            .GroupBy(line => string.Join(' ', line.Text.Split(' ').Take(4)).ToLowerInvariant())
            .Where(group => group.Select(line => line.Villager).Distinct().Count() > 3)
            .Select(group => group.Key).ShouldBeEmpty();
    }

    /// <summary>A line about a season is only told in that season, and a line that holds a condition that names something names one that exists, so that none can never be told.</summary>
    [Test]
    public void NoLineIsUnreachable()
    {
        string[] seasons = ["spring", "summer", "fall", "winter"];
        List<string> faults = [];

        foreach (VoiceLine line in catalog.Tales.Voices)
        {
            string first = line.Text.Split(' ', 2)[0].Trim('!', '.', ',', ':', ';').ToLowerInvariant();

            if (line.Kind == VoiceKind.Talk && seasons.Contains(first) && !line.Needs.Any(need => need.StartsWith("season:", StringComparison.Ordinal)))
            {
                faults.Add($"{line.Villager} talks of {first} in any season: {line.Text}");
            }

            foreach (string need in line.Needs)
            {
                string[] parts = need.Split(':');

                bool real = parts[0] switch
                {
                    "project" => catalog.Projects.Any(project => project.Id == parts[1]),
                    "villager" => catalog.Villager(parts[1]) is not null,
                    "rep" => catalog.Standings.Any(standing => standing.Id == parts[1]) && int.TryParse(parts[2], out int level) && level is >= 1 and <= 5,
                    "unlock" => catalog.Unlocks.Any(unlock => unlock.Id == parts[1]),
                    "hearts" => catalog.Villager(parts[1]) is not null,
                    _ => true,
                };

                if (!real)
                {
                    faults.Add($"{line.Villager} needs {need}");
                }
            }
        }

        faults.ShouldBeEmpty();
    }
}
