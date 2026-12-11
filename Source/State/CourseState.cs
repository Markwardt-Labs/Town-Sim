namespace Markwardt.TownSim;

/// <summary>The day's run from one starting post, the same for everyone who takes it on.</summary>
internal sealed record CourseState
{
    /// <summary>Gets the map the course is on.</summary>
    public required string Map { get; init; }

    /// <summary>Gets where the starting post stands.</summary>
    public required Cell Post { get; init; }

    /// <summary>Gets the flags to touch in order, the last being the post itself.</summary>
    public required List<Cell> Flags { get; init; }

    /// <summary>Gets the length of the shortest way round, in tiles.</summary>
    public required float Length { get; init; }

    /// <summary>Gets or sets the best time run today on foot in seconds, or nothing before anyone finishes.</summary>
    public float Best { get; set; }

    /// <summary>Gets or sets the name of who ran the best time on foot.</summary>
    public string Leader { get; set; } = "";

    /// <summary>Gets or sets the best time ridden today in seconds, or nothing before anyone finishes.</summary>
    public float Ridden { get; set; }

    /// <summary>Gets or sets the name of who rode the best time.</summary>
    public string Rider { get; set; } = "";
}
