namespace Markwardt.TownSim;

/// <summary>The drawings of one hairstyle. Each is rows of sixteen columns whose first row is two above the top of the skull, written in letters: L, m and d for lit, base and shaded hair, h for a bright strand, a and A for a tie in the top's colour, and a dot for nothing.</summary>
internal sealed record HairArt
{
    /// <summary>Gets the hair over the head seen from the front.</summary>
    public IReadOnlyList<string> Front { get; init; } = [];

    /// <summary>Gets the hair seen in profile, facing right, which shows the character's right side.</summary>
    public IReadOnlyList<string> Side { get; init; } = [];

    /// <summary>Gets the hair of a style that differs from side to side as it is seen in profile facing left, which shows the character's left side, drawn facing right as the picture is before it is turned around; empty when that side is <see cref="Side" /> turned around.</summary>
    public IReadOnlyList<string> OtherSide { get; init; } = [];

    /// <summary>Gets the hair seen from behind.</summary>
    public IReadOnlyList<string> Back { get; init; } = [];

    /// <summary>Gets the hair that shows behind the neck and shoulders seen from the front.</summary>
    public IReadOnlyList<string> Behind { get; init; } = [];

    /// <summary>Gives the same style worn the other way round: the front and back drawings reversed and the two profiles swapped, so that a parting or a braid falls on the other side.</summary>
    /// <returns>The mirrored drawings.</returns>
    public HairArt Mirrored()
        => OtherSide.Count == 0
            ? this with { Front = Reverse(Front), Back = Reverse(Back), Behind = Reverse(Behind) }
            : this with { Front = Reverse(Front), Back = Reverse(Back), Behind = Reverse(Behind), Side = OtherSide, OtherSide = Side };

    private IReadOnlyList<string> Reverse(IReadOnlyList<string> rows)
        => [.. rows.Select(row => new string([.. row.PadRight(16, '.').Reverse()]))];
}
