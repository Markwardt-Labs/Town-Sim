namespace Markwardt.TownSim;

/// <summary>The drawings of the head shapes, in the order of <see cref="HeadShape" />, and how drawings made round one outline are moved onto them.</summary>
internal sealed class HeadBook
{
    private readonly HeadArt[] shapes =
    [
        // Round
        new()
        {
            Front =
            [
                ".....mmmmmm.....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
                "......mmmm......",
            ],
            Side =
            [
                ".....mmmmm......",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
                ".......mmm......",
            ],
        },

        // Tapered
        new()
        {
            Front =
            [
                ".....mmmmmm.....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "......mmmm......",
                ".......mm.......",
            ],
            Side =
            [
                ".....mmmmm......",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmmm....",
                "......mmmmm.....",
                "........mm......",
            ],
        },

        // Square
        new()
        {
            Front =
            [
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
            ],
            Side =
            [
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmmm....",
                "....mmmmmmm.....",
                ".....mmmmmm.....",
            ],
        },

        // Short
        new()
        {
            Top = 1,
            Front =
            [
                ".....mmmmmm.....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
                "......mmmm......",
            ],
            Side =
            [
                ".....mmmmm......",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
                ".......mmm......",
            ],
        },

        // Tall
        new()
        {
            Top = -1,
            Front =
            [
                ".....mmmmmm.....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
                "......mmmm......",
            ],
            Side =
            [
                ".....mmmmm......",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
                ".......mmm......",
            ],
        },

        // Wide
        new()
        {
            Front =
            [
                ".....mmmmmm.....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "...mmmmmmmmmm...",
                "...mmmmmmmmmm...",
                "...mmmmmmmmmm...",
                "....mmmmmmmm....",
                ".....mmmmmm.....",
            ],
            Side =
            [
                ".....mmmmm......",
                "....mmmmmmm.....",
                "....mmmmmmm.....",
                "...mmmmmmmm.....",
                "...mmmmmmmm.....",
                "...mmmmmmmm.....",
                "...mmmmmmmmm....",
                "....mmmmmmm.....",
                "......mmmm......",
            ],
        },
    ];

    /// <summary>Gets the outline that the hairstyles and facial hair are drawn round, which every shape is fitted from.</summary>
    public HeadArt Drawn { get; } = new()
    {
        Front =
        [
            ".....mmmmmm.....",
            "....mmmmmmmm....",
            "....mmmmmmmm....",
            "....mmmmmmmm....",
            "....mmmmmmmm....",
            "....mmmmmmmm....",
            "....mmmmmmmm....",
            "....mmmmmmmm....",
            ".....mmmmmm.....",
        ],
        Side =
        [
            ".....mmmmm......",
            "....mmmmmmm.....",
            "....mmmmmmm.....",
            "....mmmmmmm.....",
            "....mmmmmmm.....",
            "....mmmmmmm.....",
            "....mmmmmmmm....",
            ".....mmmmmm.....",
            "......mmmm......",
        ],
    };

    /// <summary>Gets the drawings of a shape.</summary>
    /// <param name="shape">The shape.</param>
    /// <returns>The drawings.</returns>
    public HeadArt For(HeadShape shape)
        => shapes[Math.Clamp((int)shape, 0, shapes.Length - 1)];

    /// <summary>Gets the rows that a row of a drawing goes on: the forehead and everything above it move with the crown, and a higher crown repeats the last of those rows to close the gap.</summary>
    /// <param name="head">The head being drawn.</param>
    /// <param name="row">The row relative to the top of a skull.</param>
    /// <returns>The first and last row to draw it on.</returns>
    public (int From, int To) Lift(HeadArt head, int row)
    {
        int forehead = 1;

        if (row > forehead)
        {
            return (row, row);
        }

        return (row + head.Top, head.Top < 0 && row == forehead ? row : row + head.Top);
    }

    /// <summary>Gets how far each edge of a head has moved from the drawn outline's, for fitting what was drawn round that.</summary>
    /// <param name="head">The head being drawn.</param>
    /// <param name="view">The view.</param>
    /// <param name="drawn">The row on the drawn outline.</param>
    /// <param name="row">The row it goes on.</param>
    /// <returns>The columns to add at the left and at the right edge.</returns>
    public (int Left, int Right) Shift(HeadArt head, Facing view, int drawn, int row)
    {
        (int left, int right) = head.Span(view, row);
        (int drawnLeft, int drawnRight) = Drawn.Span(view, drawn);

        return (left - drawnLeft, right - drawnRight);
    }
}
