namespace Markwardt.TownSim;

/// <summary>How one named character animation plays.</summary>
internal sealed record AnimationInfo
{
    /// <summary>Gets the name, such as "walk" or "axe".</summary>
    public required string Name { get; init; }

    /// <summary>Gets the number of frames.</summary>
    public required int Frames { get; init; }

    /// <summary>Gets the frames per second; a one-shot animation is stretched to the time it is given.</summary>
    public required float Fps { get; init; }

    /// <summary>Gets a value indicating whether it repeats; otherwise it plays once.</summary>
    public required bool Loops { get; init; }
}
