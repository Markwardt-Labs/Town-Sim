namespace Markwardt.TownSim;

/// <summary>What the villagers say in their own voices and the stories they tell among themselves, beyond each one's personal story.</summary>
internal sealed record StoryCatalog
{
    /// <summary>Gets the lines of every villager's own voice, which fit a moment by what has to hold.</summary>
    public IReadOnlyList<VoiceLine> Voices { get; init; } = [];

    /// <summary>Gets the stories among several villagers.</summary>
    public IReadOnlyList<SagaInfo> Sagas { get; init; } = [];

    /// <summary>Gets the letters that come with a season or a day of it.</summary>
    public IReadOnlyList<LetterInfo> Letters { get; init; } = [];

    /// <summary>Gets the notices pinned for the farmers.</summary>
    public IReadOnlyList<NoticeInfo> Notices { get; init; } = [];

    /// <summary>Gets the letters villagers write home from a day away on the ferry.</summary>
    public IReadOnlyList<SouvenirInfo> Souvenirs { get; init; } = [];

    /// <summary>Gets what the pets do when a farmer pets them, by their kind.</summary>
    public IReadOnlyList<PetBark> Barks { get; init; } = [];

    /// <summary>Gets the lines of one villager of one kind.</summary>
    /// <param name="villager">The villager.</param>
    /// <param name="kind">What the lines are for.</param>
    /// <returns>The lines.</returns>
    public IEnumerable<VoiceLine> Lines(string villager, VoiceKind kind)
        => Voices.Where(line => line.Villager == villager && line.Kind == kind);
}
