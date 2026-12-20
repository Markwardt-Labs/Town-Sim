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

    /// <summary>Gets the parts of the day it comes in; once perched it stays until the day moves on.</summary>
    public IReadOnlyList<DayPhase> Phases { get; init; } = [DayPhase.Morning, DayPhase.Afternoon];

    /// <summary>Gets the earliest minute of the day it comes at, or 0 for no limit beyond its parts of the day.</summary>
    public int From { get; init; }

    /// <summary>Gets the latest minute of the day it comes at, or 0 for no limit beyond its parts of the day.</summary>
    public int To { get; init; }

    /// <summary>Gets a value indicating whether it only comes where there is a bird bath near the feeder.</summary>
    public bool Bath { get; init; }

    /// <summary>Gets how often it comes, against the others that would.</summary>
    public int Weight { get; init; } = 10;

    /// <summary>Gets the things it may leave behind for whoever watches it, none for most birds.</summary>
    public IReadOnlyList<string> Trinkets { get; init; } = [];
}
