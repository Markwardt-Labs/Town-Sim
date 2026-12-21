namespace Markwardt.TownSim;

/// <summary>One step of the errand a wanderer sets a farmer over several visits: the thing wanted, what is given back, and what is said at either end.</summary>
internal sealed record VisitorStep
{
    /// <summary>Gets what has to hold before the step opens, as the story conditions word them.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets what the wanderer says while the step is open.</summary>
    public required string Ask { get; init; }

    /// <summary>Gets the item they want.</summary>
    public required string Wants { get; init; }

    /// <summary>Gets how many of it.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets what they say once it is handed over.</summary>
    public required string Words { get; init; }

    /// <summary>Gets what they give for it.</summary>
    public required string Gives { get; init; }

    /// <summary>Gets how many of it.</summary>
    public int GivesCount { get; init; } = 1;
}
