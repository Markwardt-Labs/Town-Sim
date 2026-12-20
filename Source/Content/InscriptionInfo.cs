namespace Markwardt.TownSim;

/// <summary>Words cut into stone, read by interacting with a stele or any other carved fixture.</summary>
internal sealed record InscriptionInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets where it is found: "mine", "barrow" or "vault" for a dungeon floor, or "valley" for the open country.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the words.</summary>
    public required string Text { get; init; }
}
