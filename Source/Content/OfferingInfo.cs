namespace Markwardt.TownSim;

/// <summary>A set of things the shrine asks for, and the lasting boon it gives for them.</summary>
internal sealed record OfferingInfo
{
    /// <summary>Gets the identifier, which names the boon.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what the boon does, in words.</summary>
    public required string Boon { get; init; }

    /// <summary>Gets what is asked for, by item.</summary>
    public required IReadOnlyDictionary<string, int> Needs { get; init; }
}
