namespace Markwardt.TownSim;

/// <summary>A lasting condition that a blow, a bomb, a coating or a monster can leave on a foe or a farmer.</summary>
internal sealed record StatusInfo
{
    /// <summary>Gets the identifier, which names its icon as "ui_status_" followed by it.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the seconds it lasts when nothing is done about it.</summary>
    public required float Seconds { get; init; }

    /// <summary>Gets the harm it does each second, for each stack, or 0.</summary>
    public int Harm { get; init; }

    /// <summary>Gets how many stacks it can have.</summary>
    public int Stacks { get; init; } = 1;

    /// <summary>Gets how much it slows, in percent.</summary>
    public int Slow { get; init; }

    /// <summary>Gets the seconds it holds the afflicted still when it takes hold, or 0.</summary>
    public float Stun { get; init; }

    /// <summary>Gets how much it takes off the harm done by the afflicted, in percent.</summary>
    public int Weaken { get; init; }

    /// <summary>Gets how much harm it takes before it is gone, or 0 for a status that is not a shield.</summary>
    public int Absorb { get; init; }

    /// <summary>Gets the kind of meal effect that shortens it, or None.</summary>
    public BuffKind Ward { get; init; }

    /// <summary>Gets the element a monster of that element is at home in, which it resists.</summary>
    public string? Element { get; init; }
}
