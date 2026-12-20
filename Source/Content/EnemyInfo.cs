namespace Markwardt.TownSim;

/// <summary>The fixed description of a kind of enemy.</summary>
internal sealed record EnemyInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the display name of more than one.</summary>
    public string Plural => Name.EndsWith("fish", StringComparison.Ordinal) ? Name
        : Name.EndsWith('o') ? Name + "es"
        : Name.EndsWith("lf", StringComparison.Ordinal) ? Name[..^1] + "ves"
        : Name.EndsWith('y') && !"aeiou".Contains(Name[^2]) ? Name[..^1] + "ies"
        : Name + "s";

    /// <summary>Gets the health with one player present.</summary>
    public required int Health { get; init; }

    /// <summary>Gets the damage of a touch.</summary>
    public required int Damage { get; init; }

    /// <summary>Gets a value indicating whether it is great enough that a lullaby holds it only briefly, a blow barely pushes it and it never flinches.</summary>
    public bool IsHeavy => Health >= 200;

    /// <summary>Gets the speed in tiles per second.</summary>
    public required float Speed { get; init; }

    /// <summary>Gets what it does besides walking up and touching.</summary>
    public EnemyMove Move { get; init; }

    /// <summary>Gets what it spits, which names the picture of it; null for one that spits nothing.</summary>
    public string? Shot { get; init; }

    /// <summary>Gets how many it spits at once, fanned out.</summary>
    public int Volley { get; init; } = 1;

    /// <summary>Gets what its blows are made of, "heat", "cold" or "dark", which hurts more unless warded off; null for a plain one.</summary>
    public string? Element { get; init; }

    /// <summary>Gets the kind it calls to its side; null for one that calls none.</summary>
    public string? Calls { get; init; }

    /// <summary>Gets how much of every blow of a sword or an arrow its plates turn aside, in percent; bombs go through them.</summary>
    public int Armor { get; init; }

    /// <summary>Gets how much health it mends each second, once it has been left alone for a few seconds.</summary>
    public int Mend { get; init; }

    /// <summary>Gets the hurt its death gives to every farmer close by, or 0 for one that does not burst.</summary>
    public int Burst { get; init; }

    /// <summary>Gets the items it can leave behind, with the chance of each.</summary>
    public required IReadOnlyDictionary<string, float> Drops { get; init; }
}
