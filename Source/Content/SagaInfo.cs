namespace Markwardt.TownSim;

/// <summary>A story among several villagers, told in chapters by whichever of them each belongs to, as the friendship with that villager, the hour, the place and what has happened allow.</summary>
internal sealed record SagaInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name of the story.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the villagers who take part, who must all live in the settlement for it to be told.</summary>
    public required IReadOnlyList<string> Cast { get; init; }

    /// <summary>Gets the chapters in the order they are told, each by its own teller.</summary>
    public required IReadOnlyList<ArcScene> Scenes { get; init; }

    /// <summary>Gets the key that keeps how far a player has come in it.</summary>
    public string Key => "saga_" + Id;
}
