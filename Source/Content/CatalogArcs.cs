namespace Markwardt.TownSim;

/// <summary>The personal stories of the villagers, three scenes each, and the words they are written in.</summary>
internal sealed partial class Catalog
{
    private readonly List<ArcStory> stories;

    /// <inheritdoc />
    public IReadOnlyList<ArcInfo> Arcs { get; private set; } = [];

    private List<ArcStory> AllStories()
        =>
        [
            .. ValleyStories(), .. TownStories(), .. WorkerStories(), .. CornerStories(), .. IslandStories(), .. FarStories(), .. TownsfolkStories(),
        ];

    private List<ArcInfo> BuildArcs()
        => [.. stories.Select(story => story.Info)];

    private List<PlayInfo> ArcPlays()
        => [.. stories.SelectMany(story => story.Plays)];

    private ArcStory Story(string villager, string title, IReadOnlyList<ShopItem> wares, params ArcChapter[] chapters)
        => new(new ArcInfo { Villager = villager, Title = title, Wares = wares, Scenes = [.. chapters.Select(chapter => chapter.Scene)] }, [.. chapters.Select(chapter => chapter.Play)]);

    // When is "dawn", "midday", "afternoon", "dusk" or "night", optionally followed by "@" and the map the scene is told on, or only the map after "@".
    private ArcChapter Chapter(string villager, int number, string title, int hearts, string when, string[] opening, BeatInfo question, params string[] closing)
    {
        string[] parts = when.Split('@');
        HourWindow? window = parts[0] switch { "dawn" => HourWindow.Dawn, "midday" => HourWindow.Midday, "afternoon" => HourWindow.LateAfternoon, "dusk" => HourWindow.Dusk, "night" => HourWindow.Night, _ => null };
        string? map = parts.Length > 1 ? parts[1] : null;
        string id = $"{villager}_arc{number}";
        BeatInfo asked = question with { Options = [.. question.Options.Select(option => option with { Then = [.. option.Then.Select(then => then.Who.Length == 0 ? then with { Who = villager } : then)] })] };
        PlayInfo play = Play(id, villager, [.. opening.Select(line => Spoken(villager, line)), asked, .. closing.Select(line => Spoken(villager, line))]);

        return new ArcChapter(new ArcScene { Id = id, Title = title, Hearts = hearts, Window = window, Map = map }, play);
    }

    // A line that begins with "@" and a name is said by that neighbor instead, and is left out when they are not there.
    private BeatInfo Spoken(string villager, string line)
        => line.StartsWith('@') && line.IndexOf(' ') is > 1 and int space ? Say(line[1..space], line[(space + 1)..]) : Say(villager, line);

    // An answer that starts with a plus warms the villager more, and the outcome is what it earns.
    private ChoiceInfo Pick(string emote, string? outcome, params string[] reply)
        => new() { Emote = emote.TrimStart('+'), Warm = emote.StartsWith('+'), Outcome = outcome, Then = [.. reply.Select(line => Spoken("", line))] };

    private ShopItem[] Shelves(params (string Item, int Price)[] wares)
        => [.. wares.Select(ware => new ShopItem { Item = ware.Item, Price = ware.Price })];

    private sealed record ArcChapter(ArcScene Scene, PlayInfo Play);

    private sealed record ArcStory(ArcInfo Info, IReadOnlyList<PlayInfo> Plays);
}
