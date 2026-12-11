namespace Markwardt.TownSim;

/// <summary>A favor a villager asks of a good friend, once, and the hat they give for it.</summary>
internal sealed record ErrandInfo
{
    /// <summary>Gets the villager asking.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what the errand is called.</summary>
    public required string Title { get; init; }

    /// <summary>Gets how they ask.</summary>
    public required string Ask { get; init; }

    /// <summary>Gets what they say when it is done.</summary>
    public required string Thanks { get; init; }

    /// <summary>Gets what they want brought.</summary>
    public required IReadOnlyDictionary<string, int> Needs { get; init; }

    /// <summary>Gets the hat given for it.</summary>
    public required string Hat { get; init; }

    /// <summary>Gets the money added to the shared purse.</summary>
    public int Reward { get; init; } = 300;
}
