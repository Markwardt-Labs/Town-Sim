namespace Markwardt.TownSim;

/// <summary>What two villagers are to one another when the settlement begins, and how that is told as a fact.</summary>
internal sealed record TieInfo
{
    /// <summary>Gets the first villager, who is the mentor of a mentoring.</summary>
    public required string A { get; init; }

    /// <summary>Gets the second villager.</summary>
    public required string B { get; init; }

    /// <summary>Gets what they are to one another.</summary>
    public required TieKind Kind { get; init; }

    /// <summary>Gets how warm they are to start with, from -100 to 100.</summary>
    public required int Strength { get; init; }
}
