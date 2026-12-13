namespace Markwardt.TownSim;

/// <summary>The outline of one head shape, drawn as rows of sixteen columns where an m is skin.</summary>
internal sealed record HeadArt
{
    /// <summary>Gets the first row of the drawings relative to the top of a round skull: negative for a higher crown, positive for a lower one.</summary>
    public int Top { get; init; }

    /// <summary>Gets the head seen from the front, which is also how it looks from behind.</summary>
    public required IReadOnlyList<string> Front { get; init; }

    /// <summary>Gets the head seen in profile, facing right.</summary>
    public required IReadOnlyList<string> Side { get; init; }

    /// <summary>Gets the first and last column of the skin on a row, taking the nearest row for one above the crown or below the chin.</summary>
    /// <param name="view">The view.</param>
    /// <param name="row">The row relative to the top of a round skull.</param>
    /// <returns>The first and last column.</returns>
    public (int Left, int Right) Span(Facing view, int row)
    {
        IReadOnlyList<string> rows = view == Facing.Side ? Side : Front;
        string line = rows[Math.Clamp(row - Top, 0, rows.Count - 1)];

        return (line.IndexOf('m'), line.LastIndexOf('m'));
    }
}
