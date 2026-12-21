namespace Markwardt.TownSim;

/// <summary>The stories among several villagers: feuds, plays, rescues and mysteries that pass from one neighbor to the next, each told by whoever has the next part.</summary>
internal sealed partial class Catalog
{
    private IReadOnlyList<SagaStory>? sagaStories;

    private List<SagaInfo> AllSagas()
        => [.. SagaStories().Select(story => story.Saga)];

    private List<PlayInfo> SagaPlays()
        => [.. SagaStories().SelectMany(story => story.Plays)];

    private IReadOnlyList<SagaStory> SagaStories()
        => sagaStories ??= [.. FeudSagas(), .. StageSagas(), .. MysterySagas()];

    // One chapter of a saga: who tells it, how many hearts it takes with them, when, what else must hold, and the lines, in the same words as the second act of a personal story.
    private ArcChapter Telling(string saga, int number, string teller, string title, int hearts, string when, string needs, string[] opening, BeatInfo question, params string[] closing)
    {
        string[] parts = when.Split('@');
        HourWindow? window = parts[0] switch { "dawn" => HourWindow.Dawn, "midday" => HourWindow.Midday, "afternoon" => HourWindow.LateAfternoon, "dusk" => HourWindow.Dusk, "night" => HourWindow.Night, _ => null };
        string id = $"saga_{saga}_{number}";
        BeatInfo asked = question with { Options = [.. question.Options.Select(option => option with { Then = [.. option.Then.Select(then => then.Who.Length == 0 ? then with { Who = teller } : then)] })] };
        PlayInfo play = Play(id, teller, [.. opening.Select(line => Heard(teller, line)), asked, .. closing.Select(line => Heard(teller, line))]);

        return new ArcChapter(new ArcScene { Id = id, Title = title, Hearts = hearts, Window = window, Map = parts.Length > 1 ? parts[1] : null, Needs = [.. needs.Split(' ', StringSplitOptions.RemoveEmptyEntries)], Teller = teller, Saga = saga }, play);
    }

    private SagaStory Saga(string id, string title, string[] cast, params ArcChapter[] chapters)
        => new(new SagaInfo { Id = id, Title = title, Cast = cast, Scenes = [.. chapters.Select(chapter => chapter.Scene)] }, [.. chapters.Select(chapter => chapter.Play)]);

    private sealed record SagaStory(SagaInfo Saga, IReadOnlyList<PlayInfo> Plays);
}
