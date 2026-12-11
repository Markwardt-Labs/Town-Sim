namespace Markwardt.TownSim;

/// <summary>A run a player is making against the clock.</summary>
internal sealed record DashState
{
    /// <summary>Gets the key of the course among the day's courses.</summary>
    public required string Course { get; init; }

    /// <summary>Gets the map the course is on.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the flags to touch in order.</summary>
    public required List<Cell> Flags { get; init; }

    /// <summary>Gets a value indicating whether the run is made on horseback.</summary>
    public required bool Mounted { get; init; }

    /// <summary>Gets the time in seconds that earns a gold medal.</summary>
    public required float Gold { get; init; }

    /// <summary>Gets or sets how many flags have been touched.</summary>
    public int Next { get; set; }

    /// <summary>Gets or sets a value indicating whether the clock runs, which it does from the first step.</summary>
    public bool Running { get; set; }
}
