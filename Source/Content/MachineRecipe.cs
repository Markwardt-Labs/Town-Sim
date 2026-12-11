namespace Markwardt.TownSim;

/// <summary>What a machine turns one item into.</summary>
internal sealed record MachineRecipe
{
    /// <summary>Gets the machine.</summary>
    public required string Machine { get; init; }

    /// <summary>Gets the item put in, or null for a machine that works by itself.</summary>
    public string? Input { get; init; }

    /// <summary>Gets how many of the input one batch takes.</summary>
    public int InputCount { get; init; } = 1;

    /// <summary>Gets the item that comes out.</summary>
    public required string Output { get; init; }

    /// <summary>Gets how many come out.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets how likely this output is among those of the same machine and input.</summary>
    public int Weight { get; init; } = 1;

    /// <summary>Gets the nights it takes.</summary>
    public required int Days { get; init; }
}
