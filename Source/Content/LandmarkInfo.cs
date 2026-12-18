namespace Markwardt.TownSim;

/// <summary>A small thing worth coming across in the wild country round a place, laid out in rows of characters, each standing for a piece.</summary>
internal sealed record LandmarkInfo
{
    /// <summary>Gets the name its tiles are kept under.</summary>
    public required string Name { get; init; }

    /// <summary>Gets how many of it are made at most.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the ground it must lie on, or null for the open ground of the country.</summary>
    public Ground? On { get; init; }

    /// <summary>Gets the rows of the layout; a dot is left bare.</summary>
    public required IReadOnlyList<string> Layout { get; init; }

    /// <summary>Gets what each character of the layout stands for.</summary>
    public required IReadOnlyDictionary<char, LandmarkPart> Legend { get; init; }
}
