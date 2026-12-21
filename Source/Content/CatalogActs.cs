namespace Markwardt.TownSim;

/// <summary>The second act of every villager's personal story: scenes told once the first three are, that depend on what the farmer chose before and on how the settlement stands, and end in one of several ways.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> ExtendStories(List<ArcStory> told)
    {
        Dictionary<string, ArcChapter[]> later = new();

        foreach ((string villager, ArcChapter[] chapters) in SecondActs())
        {
            later[villager] = chapters;
        }

        return [.. told.Select(story => later.TryGetValue(story.Info.Villager, out ArcChapter[]? more)
            ? new ArcStory(story.Info with { Scenes = [.. story.Info.Scenes, .. more.Select(chapter => chapter.Scene)] }, [.. story.Plays, .. more.Select(chapter => chapter.Play)])
            : story)];
    }

    private IEnumerable<(string Villager, ArcChapter[] Chapters)> SecondActs()
        => [.. ValleyActs(), .. TownActs(), .. CornerActs(), .. IslandActs(), .. FarActs(), .. TownsfolkActs()];

    // Like a first-act chapter, but with what else has to hold (space separated), the slot it shares with the endings it is an alternative of, and lines that start with "?" and conditions (separated by commas) and "|" that are told only when they hold.
    private ArcChapter Later(string villager, string number, string title, int hearts, string when, string needs, int slot, string[] opening, BeatInfo question, params string[] closing)
    {
        string[] parts = when.Split('@');
        HourWindow? window = parts[0] switch { "dawn" => HourWindow.Dawn, "midday" => HourWindow.Midday, "afternoon" => HourWindow.LateAfternoon, "dusk" => HourWindow.Dusk, "night" => HourWindow.Night, _ => null };
        string id = $"{villager}_arc{number}";
        BeatInfo asked = question with { Options = [.. question.Options.Select(option => option with { Then = [.. option.Then.Select(then => then.Who.Length == 0 ? then with { Who = villager } : then)] })] };
        PlayInfo play = Play(id, villager, [.. opening.Select(line => Heard(villager, line)), asked, .. closing.Select(line => Heard(villager, line))]);

        return new ArcChapter(new ArcScene { Id = id, Title = title, Hearts = hearts, Window = window, Map = parts.Length > 1 ? parts[1] : null, Needs = [.. needs.Split(' ', StringSplitOptions.RemoveEmptyEntries)], Slot = slot }, play);
    }

    private ArcChapter Later(string villager, string number, string title, int hearts, string when, string needs, string[] opening, BeatInfo question, params string[] closing)
        => Later(villager, number, title, hearts, when, needs, 0, opening, question, closing);

    private BeatInfo Heard(string villager, string line)
        => line.StartsWith('?') && line.IndexOf('|', StringComparison.Ordinal) is > 1 and int bar
            ? Spoken(villager, line[(bar + 1)..]) with { Needs = [.. line[1..bar].Split(',')] }
            : Spoken(villager, line);
}
