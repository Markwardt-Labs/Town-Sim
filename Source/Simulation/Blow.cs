namespace Markwardt.TownSim;

/// <summary>How one blow lands beyond its strength: how far it throws, how long it staggers and what it leaves behind.</summary>
internal sealed record Blow
{
    /// <summary>Gets how far it throws a foe back, as a multiple of an ordinary blow.</summary>
    public float Knock { get; init; } = 1;

    /// <summary>Gets the seconds an ordinary foe flinches.</summary>
    public float Stagger { get; init; } = 0.25f;

    /// <summary>Gets the share of a foe's armor it goes through, in percent.</summary>
    public int Pierce { get; init; }

    /// <summary>Gets the status it may leave, or null.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the chance in percent of leaving it.</summary>
    public int Chance { get; init; }

    /// <summary>Gets a value indicating whether it staggers even the great beasts, leaving them dazed.</summary>
    public bool Break { get; init; }

    /// <summary>Gets a value indicating whether it draws the first foe it hits in to the farmer.</summary>
    public bool Pull { get; init; }

    /// <summary>Gets a value indicating whether the plain slash is drawn with it.</summary>
    public bool Slash { get; init; } = true;
}
