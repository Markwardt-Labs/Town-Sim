namespace Markwardt.TownSim;

/// <summary>A kind of bird that comes to a feeder.</summary>
internal sealed record BirdInfo
{
    /// <summary>Gets the identifier, which also names its picture.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the seasons it is about.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets the places it comes to.</summary>
    public required IReadOnlyList<string> Maps { get; init; }

    /// <summary>Gets what it will eat at a feeder.</summary>
    public required IReadOnlyList<string> Diet { get; init; }

    /// <summary>Gets what is said of it while it has not been seen.</summary>
    public required string Hint { get; init; }

    /// <summary>Gets the minute of the day from which it comes.</summary>
    public int From { get; init; } = 360;

    /// <summary>Gets the minute of the day by which it has gone.</summary>
    public int Until { get; init; } = 1140;

    /// <summary>Gets a value indicating whether it only comes where there is a bird bath near the feeder.</summary>
    public bool Bath { get; init; }

    /// <summary>Gets how often it comes, against the others that would.</summary>
    public int Weight { get; init; } = 10;
}
