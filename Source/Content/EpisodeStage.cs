namespace Markwardt.TownSim;

/// <summary>One day of a multi-day event: the news, and what it brings or leaves lying about.</summary>
internal sealed record EpisodeStage
{
    /// <summary>Gets the news the players see on the morning of the stage.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the area the stage happens in, or null for the episode's own.</summary>
    public string? Area { get; init; }

    /// <summary>Gets what it leaves lying about.</summary>
    public IReadOnlyList<HappeningSpawn> Spawns { get; init; } = [];

    /// <summary>Gets the enemies it brings.</summary>
    public IReadOnlyList<HappeningBeast> Beasts { get; init; } = [];

    /// <summary>Gets the letter and gift it brings, or null for none.</summary>
    public HappeningParcel? Parcel { get; init; }

    /// <summary>Gets what a villager says of it, or null for nothing.</summary>
    public HappeningVoice? Voice { get; init; }

    /// <summary>Gets the money added to the shared purse when the stage comes.</summary>
    public int Money { get; init; }
}
