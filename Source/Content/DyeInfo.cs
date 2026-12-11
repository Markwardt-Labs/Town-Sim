namespace Markwardt.TownSim;

/// <summary>One colour the dye vat can make, from what grows in the valley.</summary>
internal sealed record DyeInfo
{
    /// <summary>Gets the identifier, such as <c>red</c>.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name of the colour.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the colour as six hex digits, which tints woven things and the outfit.</summary>
    public required string Color { get; init; }

    /// <summary>Gets what sells for the dye, which stays below what its plants would have fetched.</summary>
    public required int Price { get; init; }

    /// <summary>Gets what the journal says of where the colour comes from before anyone has made it.</summary>
    public required string Hint { get; init; }

    /// <summary>Gets the plants the vat takes for one dye, each with how many it wants; a vat takes one kind at a time.</summary>
    public required IReadOnlyDictionary<string, int> Sources { get; init; }

    /// <summary>Gets a value indicating whether only cross-bred flowers give the colour.</summary>
    public bool Rare { get; init; }

    /// <summary>Gets the item the vat makes.</summary>
    public string Item => "dye_" + Id;
}
