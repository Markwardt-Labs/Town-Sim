namespace Markwardt.TownSim;

/// <summary>The scenes of festival days and the mornings after them: speeches, contests, dances and shows, and what is said of how they went.</summary>
internal sealed partial class Catalog
{
    private IReadOnlyList<FestivalScene>? festivals;

    private IReadOnlyList<FestivalScene> FestivalScenes()
        => festivals ??= [.. SpringFestivals(), .. SummerFestivals(), .. FallFestivals(), .. WinterFestivals(), .. GatheringFestivals(), .. YearScenes()];

    private List<OccasionInfo> FestivalOccasions()
        => [.. FestivalScenes().SelectMany(scene => scene.Occasions)];

    private List<PlayInfo> FestivalPlays()
        => [.. FestivalScenes().SelectMany(scene => scene.Plays)];

    private (string Emote, string Outcome, string Text) Entry(string emote, string outcome, string text)
        => (emote, outcome, text);

    private BeatInfo Offered(string host, (string Emote, string Outcome, string Text)[] picks)
        => Ask([.. picks.Select(pick => Pick(pick.Emote, pick.Outcome, pick.Text) with { Then = [Say(host, pick.Text)] })]);

    private PlayInfo FestivalPlay(string id, string host, string[] opening, (string Emote, string Outcome, string Text)[] picks, string closing)
        => Play(id, host, [.. opening.Select(line => Heard(host, line)), Offered(host, picks), Heard(host, closing)]);

    // A festival day scene, held in the afternoon of the festival, and the one the next morning that tells how it went.
    private FestivalScene Festival(string name, Season season, int day, string host, string guests, string place, string doing, string notice, string recap, string[] opening, (string Emote, string Outcome, string Text)[] picks, string closing,
        string speaker, string[] after, (string Emote, string Outcome, string Text)[] afterPicks, string last)
    {
        string slug = name.ToLowerInvariant().Replace(' ', '_');
        string seasons = season.ToString();
        OccasionInfo held = Occasion($"fest_{slug}", name, host, guests, place, DayPhase.Afternoon, 900, 1020, (day % 7).ToString(), doing, notice, recap, $"dayofseason:{day}", seasons, "points:20", cheer: 5);
        OccasionInfo then = Occasion($"fest_{slug}_after", $"{name} results", speaker, guests, place == "pond" ? "pond" : "plaza", DayPhase.Morning, 540, 660, ((day + 1) % 7).ToString(), $"reading out how the {name} went", $"{{host}} is reading out how the {name} went, and a few have gathered to hear it.",
            $"{{host}} read out how the {name} went, and the plaza took it well.", $"dayofseason:{day + 1} fact:fest_{slug}", seasons, "points:20", cheer: 3);

        return new FestivalScene([held, then], [FestivalPlay(held.Id, host, opening, picks, closing), FestivalPlay(then.Id, speaker, after, afterPicks, last)]);
    }

    private sealed record FestivalScene(IReadOnlyList<OccasionInfo> Occasions, IReadOnlyList<PlayInfo> Plays);
}
