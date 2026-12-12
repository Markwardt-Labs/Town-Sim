namespace Markwardt.TownSim;

/// <summary>A character as its player made it, for a campaign that does not have it yet.</summary>
internal sealed record Newcomer
{
    /// <summary>Gets the character's name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets how the character looks, or null to be given a look.</summary>
    public Appearance? Look { get; init; }
}
