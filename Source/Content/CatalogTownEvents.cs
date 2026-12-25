namespace Markwardt.TownSim;

/// <summary>The happenings that take in the whole town, season by season: how they begin, what the town is asked to decide and how they end.</summary>
internal sealed partial class Catalog
{
    private IReadOnlyList<TownEventScene>? townScenes;

    /// <inheritdoc />
    public IReadOnlyList<TownEventInfo> TownEvents { get; private set; } = [];

    private IReadOnlyList<TownEventScene> TownScenes()
        => townScenes ??= [.. SpringTownEvents(), .. SummerTownEvents(), .. FallTownEvents(), .. WinterTownEvents()];

    private List<OccasionInfo> TownEventOccasions()
        => [.. TownScenes().Select(scene => scene.Occasion)];

    private List<PlayInfo> TownEventPlays()
        => [.. TownScenes().Select(scene => scene.Play)];

    private TownEventStage Beat(int day, string needs, string text, params string[] effects)
        => new() { Day = day, Needs = Words(needs), Text = text, Effects = effects };

    private TownEventScene Town(string id, string name, Season season, int from, int to, string herald, string unlock, int variants, string note, TownEventStage[] stages, string guests, string title, string notice, string recap,
        string[] opening, (string Emote, string Outcome, string Text)[] picks, string closing)
    {
        TownEventInfo info = new() { Id = id, Name = name, Season = season, From = from, To = to, Herald = herald, Needs = Words(unlock), Variants = variants, Stages = stages, Note = note, Facts = [.. picks.SelectMany(pick => pick.Outcome.Split(';')).Concat(stages.SelectMany(stage => stage.Effects.Concat(stage.Needs))).Where(token => token.StartsWith("fact:", StringComparison.Ordinal)).Select(token => token[5..]).Distinct()] };
        OccasionInfo held = Occasion("tev_" + id, title, herald, guests, "plaza", DayPhase.Afternoon, 900, 1020, "0 1 2 3 4 5 6", $"talking over what to do about {Spoken(name)}", notice, recap, $"event:{id}:1", season.ToString(), "points:20", cheer: 4);
        return new TownEventScene(info, held, FestivalPlay(held.Id, herald, opening, picks, closing));
    }

    private string Spoken(string name)
        => name.StartsWith("Founders", StringComparison.Ordinal) ? name : name.StartsWith("The ", StringComparison.Ordinal) ? name.ToLowerInvariant() : $"the {name.ToLowerInvariant()}";

    private sealed record TownEventScene(TownEventInfo Event, OccasionInfo Occasion, PlayInfo Play);
}
