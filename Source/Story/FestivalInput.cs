namespace Markwardt.TownSim;

/// <summary>The input of the festival tool.</summary>
internal sealed record FestivalInput
{
    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the invitation.</summary>
    public required string Invitation { get; init; }
}
