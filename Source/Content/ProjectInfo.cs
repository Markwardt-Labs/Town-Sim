namespace Markwardt.TownSim;

/// <summary>A building the settlement can pay for together.</summary>
internal sealed record ProjectInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what building it changes.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the materials it costs.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets the project that must be built first, or null.</summary>
    public string? Requires { get; init; }

    /// <summary>Gets the villager who must live in the settlement for it, besides the carpenter, or null.</summary>
    public string? Needs { get; init; }
}
