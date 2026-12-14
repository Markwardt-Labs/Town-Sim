namespace Markwardt.TownSim;

/// <summary>An arrangement with a name of its own, which the settlement is paid for the first time anyone makes it.</summary>
/// <remarks>It is made by whatever stands in a vase that meets everything asked here; what is not asked is left at nothing.</remarks>
internal sealed record ArrangementInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the clue shown until it has been made.</summary>
    public required string Hint { get; init; }

    /// <summary>Gets the money paid to the settlement the first time.</summary>
    public required int Reward { get; init; }

    /// <summary>Gets the blooms that must each be in it.</summary>
    public IReadOnlyList<string> Stems { get; init; } = [];

    /// <summary>Gets the blooms of which <see cref="Kinds" /> different ones must be in it, or none to count every kind.</summary>
    public IReadOnlyList<string> Among { get; init; } = [];

    /// <summary>Gets how many different blooms it takes.</summary>
    public int Kinds { get; init; }

    /// <summary>Gets how many different seasons its blooms must come from.</summary>
    public int Seasons { get; init; }

    /// <summary>Gets a value indicating whether it takes a vase filled to the brim with one kind.</summary>
    public bool FilledWithOne { get; init; }

    /// <summary>Tells whether what stands in a vase makes it.</summary>
    /// <param name="blooms">The blooms in the vase.</param>
    /// <param name="room">How many the vase holds.</param>
    /// <param name="known">The flowers there are, for the season of each.</param>
    /// <returns>Whether it does.</returns>
    public bool Fits(IReadOnlyList<string> blooms, int room, IReadOnlyDictionary<string, BloomInfo> known)
        => Stems.All(blooms.Contains)
            && blooms.Where(bloom => Among.Count == 0 || Among.Contains(bloom)).Distinct().Count() >= Kinds
            && blooms.Select(bloom => known.GetValueOrDefault(bloom)?.Season).OfType<Season>().Distinct().Count() >= Seasons
            && (!FilledWithOne || (blooms.Count == room && blooms.Distinct().Count() == 1));
}
