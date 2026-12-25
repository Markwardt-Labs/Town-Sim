namespace Markwardt.TownSim;

/// <summary>A drawing that changes a hairstyle rather than being one: a fringe, a length, a tail, a braid or a streak. Its rows line up with those of <see cref="HairArt" />. A dot leaves what is under it, an x takes the hair away, a letter puts that tone there, and a digit recolours the hair that is already there (1 to 3 in the streak colour, 4 to 6 in the accent).</summary>
internal sealed record HairPatch
{
    /// <summary>Gets the changes to the hair over the head seen from the front.</summary>
    public IReadOnlyList<string> Front { get; init; } = [];

    /// <summary>Gets the changes to the profile facing right.</summary>
    public IReadOnlyList<string> Side { get; init; } = [];

    /// <summary>Gets the changes to the profile facing left when it is not the same as the right one turned around; empty when <see cref="Side" /> serves both.</summary>
    public IReadOnlyList<string> OtherSide { get; init; } = [];

    /// <summary>Gets the changes to the hair seen from behind.</summary>
    public IReadOnlyList<string> Back { get; init; } = [];

    /// <summary>Gets the changes to the hair that shows behind the neck and shoulders seen from the front.</summary>
    public IReadOnlyList<string> Behind { get; init; } = [];

    /// <summary>Gets a value indicating whether the drawing is on the wearer's own side and is put on after the hairstyle is mirrored, rather than before.</summary>
    public bool Worn { get; init; }

    /// <summary>Gets a value indicating whether the drawing takes over everything the hairstyle has below the cheek: a length, a tail or a hanging braid. It is put on before the other drawings whatever the order of the axes, since it would otherwise take away the fringe chosen with it and bare the eye that fringe hides.</summary>
    public bool Underlying { get; init; }

    /// <summary>Gets the digit that recolours the ends of the hair, or a zero character for none.</summary>
    public char Tip { get; init; }

    /// <summary>Gets how many rows from the bottom of each column the tip colour covers.</summary>
    public int TipRows { get; init; } = 2;

    /// <summary>Gets the first row the tip colour can reach, so that the crown is never taken for an end.</summary>
    public int TipFrom { get; init; } = 8;

    /// <summary>Gives the same drawing worn on the other side of the head: the front, back and behind reversed and the two profiles swapped.</summary>
    /// <returns>The flipped drawing.</returns>
    public HairPatch Flipped()
        => this with
        {
            Front = Reverse(Front),
            Back = Reverse(Back),
            Behind = Reverse(Behind),
            Side = OtherSide.Count > 0 ? OtherSide : Side,
            OtherSide = OtherSide.Count > 0 ? Side : [],
        };

    private IReadOnlyList<string> Reverse(IReadOnlyList<string> rows)
        => [.. rows.Select(row => new string([.. row.PadRight(16, '.').Reverse()]))];
}
