namespace Markwardt.TownSim;

/// <summary>How well known the tavern's supper is, and what that brings.</summary>
internal sealed record SupperRankInfo
{
    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the renown it takes to reach.</summary>
    public required int Renown { get; init; }

    /// <summary>Gets the diners who come when one farmer serves.</summary>
    public required int Covers { get; init; }

    /// <summary>Gets how many dishes are on a night's bill of fare.</summary>
    public required int Dishes { get; init; }

    /// <summary>Gets the most tips a night brings when one farmer serves.</summary>
    public required int TipJar { get; init; }

    /// <summary>Gets the keepsake of the rank handed to the settlement once, or null.</summary>
    public string? Gift { get; init; }

    /// <summary>Gets the hat handed once to each farmer who serves at this rank or above, or null.</summary>
    public string? Hat { get; init; }
}
