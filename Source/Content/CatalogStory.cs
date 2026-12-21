namespace Markwardt.TownSim;

/// <summary>The stories and voices of the villagers beyond their personal stories, assembled from the files that write them.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public StoryCatalog Tales { get; private set; } = new();

    private StoryCatalog BuildStory()
        => new()
        {
            Voices = [.. VoiceBook().SelectMany(entry => entry.Lines.Select(line => Voiced(entry.Villager, line)))],
            Sagas = AllSagas(),
            Letters = SeasonLetters(),
            Notices = BoardNotices(),
            Souvenirs = Souvenirs(),
            Barks = PetBarks(),
        };

    private List<PlayInfo> StoryPlays()
        => [.. SagaPlays(), .. FestivalPlays()];

    // A line is written as a kind (t talk, g greeting, f farewell, i idle, gl, gk, gn and gd for a gift loved, liked, taken or disliked, c companion), then the conditions, all separated by spaces, then "|" and the words.
    private VoiceLine Voiced(string villager, string line)
    {
        int bar = line.IndexOf('|', StringComparison.Ordinal);
        string[] head = line[..bar].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        VoiceKind kind = head.FirstOrDefault() switch
        {
            "g" => VoiceKind.Greeting,
            "f" => VoiceKind.Farewell,
            "i" => VoiceKind.Idle,
            "gl" => VoiceKind.Love,
            "gk" => VoiceKind.Like,
            "gn" => VoiceKind.Neutral,
            "gd" => VoiceKind.Dislike,
            "c" => VoiceKind.Companion,
            _ => VoiceKind.Talk,
        };

        bool named = head.Length > 0 && head[0] is "t" or "g" or "f" or "i" or "gl" or "gk" or "gn" or "gd" or "c";

        return new VoiceLine { Villager = villager, Kind = kind, Needs = [.. head.Skip(named ? 1 : 0)], Text = line[(bar + 1)..] };
    }

    private IEnumerable<(string Villager, string[] Lines)> VoiceBook()
        => [.. ValleyVoices(), .. TownVoices(), .. CornerVoices(), .. IslandVoices(), .. FarVoices(), .. TownsfolkVoices(), .. GrowthVoices()];
}
