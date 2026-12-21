namespace Markwardt.TownSim;

/// <summary>A coating or a bomb that carries a status: smeared on the weapon for a number of blows, or set off in a blast.</summary>
internal sealed record CoatingInfo
{
    /// <summary>Gets the item.</summary>
    public required string Item { get; init; }

    /// <summary>Gets the status it leaves.</summary>
    public required string Status { get; init; }

    /// <summary>Gets how many blows a smear lasts, or 0 for a bomb.</summary>
    public int Hits { get; init; }

    /// <summary>Gets a value indicating whether it is a bomb.</summary>
    public bool IsBomb => Hits == 0;
}
