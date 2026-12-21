namespace Markwardt.TownSim;

/// <summary>Tests that look over every scene a villager plays out for what is missing, malformed or thin.</summary>
internal sealed class PlayContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly string[] emotes = ["wave", "heart", "laugh", "lookout", "dance"];

    private IEnumerable<PlayInfo> Authored
        => catalog.Plays.Where(play => play.Id.StartsWith(play.Villager + "_", StringComparison.Ordinal) || catalog.Task(play.Id) is not null);

    /// <summary>Each villager has an introduction and five steps of knowing them, and three scenes of their own story and those of its second act, and each task its end, and nothing else.</summary>
    [Test]
    public void EveryVillagerAndTaskHasItsScenes()
    {
        List<string> expected = [.. catalog.Villagers.SelectMany(villager => new[] { $"{villager.Id}_intro" }.Concat(Enumerable.Range(1, 5).Select(level => $"{villager.Id}_bond{level}")).Concat(Enumerable.Range(1, 5).Select(level => $"{villager.Id}_ask{level}")).Concat(Enumerable.Range(1, 3).Select(number => $"{villager.Id}_arc{number}"))), .. catalog.Tasks.Select(task => task.Id)];
        expected = [.. expected.Union(catalog.Arcs.SelectMany(arc => arc.Scenes).Select(scene => scene.Id))];

        Authored.Select(play => play.Id).Order().ToList().ShouldBe([.. expected.Order()]);
        Authored.ShouldAllBe(play => play.Id.StartsWith(play.Villager + "_", StringComparison.Ordinal) || catalog.Task(play.Id)!.Villager == play.Villager);
    }

    /// <summary>Every beat is well formed: real people, real gestures, short lines and walks that stay near.</summary>
    [Test]
    public void EveryBeatIsWellFormed()
    {
        List<string> faults = [];
        string[] people = [.. catalog.Villagers.Select(villager => villager.Id)];

        foreach (PlayInfo play in Authored)
        {
            Check(play, play.Beats, people, faults, false);
        }

        faults.ShouldBeEmpty();
    }

    /// <summary>A scene has enough in it to be a scene: its length, the villager doing most of the talking, and no more happening than the words call for.</summary>
    [Test]
    public void EveryScenePlaysOutRichly()
    {
        List<string> faults = [];
        HashSet<string> told = [.. catalog.Arcs.SelectMany(arc => arc.Scenes).Select(scene => scene.Id)];

        foreach (PlayInfo play in Authored.Where(play => !play.Id.Contains("_ask", StringComparison.Ordinal)))
        {
            bool arc = told.Contains(play.Id);
            bool intro = play.Id.EndsWith("_intro", StringComparison.Ordinal);
            bool bond = play.Id.Contains("_bond", StringComparison.Ordinal);
            int most = bond ? 24 : 16;
            int least = intro || bond ? 6 : 4;
            IEnumerable<BeatInfo> all = Flatten(play.Beats);
            int says = all.Count(beat => beat.Kind == BeatKind.Say);
            int own = all.Count(beat => beat.Kind == BeatKind.Say && beat.Who == play.Villager);
            int acting = play.Beats.Count(beat => beat.Kind is BeatKind.Emote or BeatKind.Walk or BeatKind.Face or BeatKind.Pause or BeatKind.Spark);
            int gestures = play.Beats.Count(beat => beat.Kind == BeatKind.Emote);

            if (play.Beats.Count < least || play.Beats.Count > most)
            {
                faults.Add($"{play.Id}: {play.Beats.Count} beats");
            }

            if (own * 2 < says)
            {
                faults.Add($"{play.Id}: the villager says {own} of {says} lines");
            }

            if (acting * 5 > says * 3)
            {
                faults.Add($"{play.Id}: {acting} beats of acting between {says} lines");
            }

            if (gestures * 5 > says * 2)
            {
                faults.Add($"{play.Id}: {gestures} gestures between {says} lines");
            }

            if (play.Beats.FirstOrDefault(beat => beat.Kind is BeatKind.Say or BeatKind.Teach)?.Who is { } first && first != play.Villager)
            {
                faults.Add($"{play.Id}: starts with {first}");
            }

            if (intro != play.Beats.Any(beat => beat.Kind == BeatKind.Teach) || play.Beats.Count(beat => beat.Kind == BeatKind.Teach) > 1)
            {
                faults.Add($"{play.Id}: teach beats");
            }

            if (play.Beats.Count(beat => beat.Kind == BeatKind.Result) > (intro || bond || arc ? 0 : 1))
            {
                faults.Add($"{play.Id}: result beats");
            }

            if (!bond && !arc && play.Beats.Any(beat => beat.Kind == BeatKind.Ask))
            {
                faults.Add($"{play.Id}: asks");
            }

            if (arc && play.Beats.Count(beat => beat.Kind == BeatKind.Ask) != 1)
            {
                faults.Add($"{play.Id}: does not ask once");
            }

            if (bond && !play.Beats.Any(beat => beat.Kind == BeatKind.Ask))
            {
                faults.Add($"{play.Id}: never asks for a gesture");
            }
        }

        faults.ShouldBeEmpty();
    }

    /// <summary>Whoever teaches recipes names what they teach in a word for the notice and a few general words for the telling.</summary>
    [Test]
    public void EveryTeacherSaysInGeneralWhatTheyTeach()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            villager.Craft.ShouldNotBeEmpty(villager.Id);
            villager.Lesson.ShouldNotBeEmpty(villager.Id);
            villager.Lesson.Contains(',').ShouldBeFalse($"{villager.Id} lists rather than mentions");
        }
    }

    /// <summary>Every request for a personal task is one line in the villager's voice, which names the number and the thing wanted.</summary>
    [Test]
    public void EveryRequestNamesWhatIsWanted()
    {
        foreach (PlayInfo play in Authored.Where(play => play.Id.Contains("_ask", StringComparison.Ordinal)))
        {
            play.Beats.Count.ShouldBe(1, play.Id);
            play.Beats[0].Kind.ShouldBe(BeatKind.Say, play.Id);
            play.Beats[0].Who.ShouldBe(play.Villager, play.Id);
            play.Beats[0].Text.Split("{count}").Length.ShouldBe(2, play.Id);
            play.Beats[0].Text.Split("{item}").Length.ShouldBe(2, play.Id);
            play.Beats[0].Text.Length.ShouldBeInRange(60, 230, play.Id);
        }
    }

    /// <summary>No line is told twice, so each villager and each step reads as its own.</summary>
    [Test]
    public void NoLineIsRepeated()
    {
        List<string> lines = [.. Authored.SelectMany(play => Flatten(play.Beats)).Where(beat => beat.Kind == BeatKind.Say).Select(beat => beat.Text)];

        lines.GroupBy(line => line).Where(group => group.Count() > 1).Select(group => group.Key).ShouldBeEmpty();
    }

    private IEnumerable<BeatInfo> Flatten(IEnumerable<BeatInfo> beats)
        => beats.SelectMany(beat => new[] { beat }.Concat(Flatten(beat.Options.SelectMany(option => option.Then))));

    private void Check(PlayInfo play, IReadOnlyList<BeatInfo> beats, string[] people, List<string> faults, bool nested)
    {
        foreach (BeatInfo beat in beats)
        {
            string at = $"{play.Id} {beat.Kind}";
            bool known = people.Contains(beat.Who) || (beat.Who == "you" && beat.Kind is not BeatKind.Say);

            switch (beat.Kind)
            {
                case BeatKind.Say:
                    if (!people.Contains(beat.Who) || beat.Text.Length is 0 or > 230 || beat.Text.Contains('\u2014') || beat.Text.Contains('"') || beat.Text != beat.Text.Trim())
                    {
                        faults.Add($"{at}: {beat.Who} {beat.Text}");
                    }

                    break;
                case BeatKind.Emote:
                    if (!known || !emotes.Contains(beat.Text))
                    {
                        faults.Add($"{at}: {beat.Who} {beat.Text}");
                    }

                    break;
                case BeatKind.Walk:
                    if (!known || MathF.Abs(beat.X) > 5 || MathF.Abs(beat.Y) > 5)
                    {
                        faults.Add($"{at}: {beat.Who} {beat.X} {beat.Y}");
                    }

                    break;
                case BeatKind.Face:
                    if (!known || !(people.Contains(beat.Text) || beat.Text is "you" or "away"))
                    {
                        faults.Add($"{at}: {beat.Who} {beat.Text}");
                    }

                    break;
                case BeatKind.Pause:
                    if (beat.Seconds is < 0.3f or > 4f)
                    {
                        faults.Add($"{at}: {beat.Seconds}");
                    }

                    break;
                case BeatKind.Spark:
                    if (!known || beat.Text != "heart")
                    {
                        faults.Add($"{at}: {beat.Who} {beat.Text}");
                    }

                    break;
                case BeatKind.Ask:
                    if (nested || beat.Options.Count is < 2 or > 3 || beat.Options.Select(option => option.Emote).Distinct().Count() != beat.Options.Count || !beat.Options.All(option => emotes.Contains(option.Emote))
                        || !beat.Options.Any(option => option.Warm) || beat.Options.Any(option => !option.Then.Any(then => then.Kind == BeatKind.Say)))
                    {
                        faults.Add($"{at}: options");
                    }

                    foreach (ChoiceInfo option in beat.Options)
                    {
                        Check(play, option.Then, people, faults, true);
                    }

                    break;
            }
        }

        if (!nested && beats.Count(beat => beat.Kind == BeatKind.Ask) > 2)
        {
            faults.Add($"{play.Id}: too many asks");
        }
    }
}
