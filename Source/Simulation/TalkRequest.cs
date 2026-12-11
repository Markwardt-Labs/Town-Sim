namespace Markwardt.TownSim;

/// <summary>A villager owing a player an answer.</summary>
internal sealed record TalkRequest
{
    /// <summary>Gets the player.</summary>
    public required string Player { get; init; }

    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what the player said, empty when they only walked up.</summary>
    public string Said { get; init; } = "";

    /// <summary>Gets the gift just handed over, or null.</summary>
    public string? Gift { get; init; }

    /// <summary>Gets the number the answer must carry.</summary>
    public required int Ticket { get; init; }
}
