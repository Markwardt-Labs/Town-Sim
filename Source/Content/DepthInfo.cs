namespace Markwardt.TownSim;

/// <summary>A stratum of the mine far below the rest, with its own kind of floor, its own beasts and its own ore.</summary>
internal sealed record DepthInfo
{
    /// <summary>Gets the identifier, which is also the theme of its floors.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the first floor of it.</summary>
    public required int From { get; init; }

    /// <summary>Gets the beasts that live on its floors.</summary>
    public required IReadOnlyList<string> Beasts { get; init; }

    /// <summary>Gets the chance in a hundred that an ore seam in it is mythril.</summary>
    public required int Mythril { get; init; }

    /// <summary>Gets the ground that pools on its floors, or null where nothing does.</summary>
    public Ground? Pools { get; init; }

    /// <summary>Gets what is said on first stepping onto one of its floors.</summary>
    public required string Sight { get; init; }
}
