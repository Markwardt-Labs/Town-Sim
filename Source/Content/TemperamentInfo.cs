namespace Markwardt.TownSim;

/// <summary>A farm animal's nature, which it keeps for life and which tilts how fast it warms and how much it gives.</summary>
internal sealed record TemperamentInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name, as in "shy".</summary>
    public required string Name { get; init; }

    /// <summary>Gets the trust added to what a petting gives; negative for a wary one.</summary>
    public int Pet { get; init; }

    /// <summary>Gets the trust added to what a handed treat gives.</summary>
    public int Treat { get; init; }

    /// <summary>Gets the percent chance of one more of what it gives.</summary>
    public int Bounty { get; init; }
}
