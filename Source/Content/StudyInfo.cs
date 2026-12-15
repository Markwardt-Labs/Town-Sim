namespace Markwardt.TownSim;

/// <summary>An old machine of the Aurel, standing on one floor of the Undervault, whose working can be sketched.</summary>
internal sealed record StudyInfo
{
    /// <summary>Gets the identifier; the fixture's picture is named for it.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the floor it stands on, from 1.</summary>
    public required int Floor { get; init; }

    /// <summary>Gets what is seen of it when it is sketched.</summary>
    public required string Note { get; init; }
}
