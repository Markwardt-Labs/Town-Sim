namespace Markwardt.TownSim;

/// <summary>The input of the happening tool.</summary>
internal sealed record HappeningInput
{
    /// <summary>Gets the happening, or "list" for those that could happen today.</summary>
    public required string Id { get; init; }
}
