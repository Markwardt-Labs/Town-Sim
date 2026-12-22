namespace Markwardt.TownSim;

/// <summary>The sums of speech bubbles: how a line is wrapped, how long it is read and where the balloon is put so that it stays on the screen.</summary>
internal interface IBubbleLayout
{
    /// <summary>Gets the usual widest a balloon is, text and margins together; a long speech is given up to one and three fifths times as much.</summary>
    float Widest { get; }

    /// <summary>Gets the height of one line of text.</summary>
    float LineHeight { get; }

    /// <summary>Gets what the balloon adds around its text on each side across.</summary>
    float MarginX { get; }

    /// <summary>Gets what the balloon adds around its text above and below.</summary>
    float MarginY { get; }

    /// <summary>Breaks a line into rows no wider than the balloon allows, between words, and within a word only when one is wider than a row.</summary>
    /// <param name="text">The line.</param>
    /// <param name="measure">How wide a piece of text is drawn.</param>
    /// <returns>The rows, at least one.</returns>
    IReadOnlyList<string> Wrap(string text, Func<string, float> measure);

    /// <summary>Gets the size of a balloon around some rows.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="measure">How wide a piece of text is drawn.</param>
    /// <param name="tagWidth">How wide the speaker's name is drawn on a row of its own over the words, or nothing for no name.</param>
    /// <returns>The size.</returns>
    Vector2 Size(IReadOnlyList<string> rows, Func<string, float> measure, float tagWidth = 0);

    /// <summary>Puts a balloon over a speaker's head, or under their feet when there is no room above or it would hide somebody there, and in from the edges of the screen either way.</summary>
    /// <param name="size">The size of the balloon.</param>
    /// <param name="head">The point just over the speaker's head, where the tail points.</param>
    /// <param name="feet">The speaker's feet, which the balloon clears when it hangs below.</param>
    /// <param name="screen">The part of the screen it may use.</param>
    /// <param name="listener">The figure of whoever is being spoken to, which is left in view where the screen allows; empty for nobody.</param>
    /// <returns>Where it goes.</returns>
    BubblePlace Place(Vector2 size, Vector2 head, Vector2 feet, Rect2 screen, Rect2 listener = default);
}

/// <inheritdoc />
internal sealed class BubbleLayout : IBubbleLayout
{
    private readonly float tail = 4;
    private readonly float edge = 2;

    /// <inheritdoc />
    public float Widest { get; } = 180;

    /// <inheritdoc />
    public float LineHeight { get; } = 9;

    /// <inheritdoc />
    public float MarginX { get; } = 5;

    /// <inheritdoc />
    public float MarginY { get; } = 4;

    /// <inheritdoc />
    public IReadOnlyList<string> Wrap(string text, Func<string, float> measure)
    {
        // A long speech is given a broader balloon, so that it does not stand as tall as the speaker.
        IReadOnlyList<string> rows = [];

        foreach (float width in (float[])[Widest, Widest * 1.3f, Widest * 1.6f])
        {
            rows = Break(text, measure, width - (MarginX * 2));

            if (rows.Count <= 6)
            {
                break;
            }
        }

        return rows;
    }

    private List<string> Break(string text, Func<string, float> measure, float room)
    {
        List<string> rows = [];
        string row = "";

        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string piece = word;

            while (measure(piece) > room && piece.Length > 1)
            {
                int fits = piece.Length - 1;

                while (fits > 1 && measure(piece[..fits]) > room)
                {
                    fits--;
                }

                if (row.Length > 0)
                {
                    rows.Add(row);
                    row = "";
                }

                rows.Add(piece[..fits]);
                piece = piece[fits..];
            }

            string joined = row.Length == 0 ? piece : $"{row} {piece}";

            if (row.Length > 0 && measure(joined) > room)
            {
                rows.Add(row);
                row = piece;
            }
            else
            {
                row = joined;
            }
        }

        if (row.Length > 0 || rows.Count == 0)
        {
            rows.Add(row);
        }

        // A word left alone on the last line takes the one before it down for company.
        if (rows.Count > 1 && !rows[^1].Contains(' ') && rows[^2].LastIndexOf(' ') is int cut && cut > rows[^2].IndexOf(' '))
        {
            string pair = $"{rows[^2][(cut + 1)..]} {rows[^1]}";

            if (measure(pair) <= room)
            {
                rows[^2] = rows[^2][..cut];
                rows[^1] = pair;
            }
        }

        return rows;
    }

    /// <inheritdoc />
    public Vector2 Size(IReadOnlyList<string> rows, Func<string, float> measure, float tagWidth = 0)
        => new(MathF.Ceiling(MathF.Max(rows.Max(measure), tagWidth)) + (MarginX * 2), ((rows.Count + (tagWidth > 0 ? 1 : 0)) * LineHeight) + (MarginY * 2));

    /// <inheritdoc />
    public BubblePlace Place(Vector2 size, Vector2 head, Vector2 feet, Rect2 screen, Rect2 listener = default)
    {
        float left = Math.Clamp(MathF.Round(head.X - (size.X / 2)), screen.Position.X + edge, MathF.Max(screen.Position.X + edge, screen.End.X - size.X - edge));
        float above = head.Y - tail - size.Y;
        bool below = (above < screen.Position.Y + edge || new Rect2(left, above, size).Intersects(listener)) && feet.Y + tail + size.Y <= screen.End.Y - edge;
        float top = below ? feet.Y + tail : above;
        top = Math.Clamp(MathF.Round(top), screen.Position.Y + edge, MathF.Max(screen.Position.Y + edge, screen.End.Y - size.Y - edge));
        float pointer = Math.Clamp(head.X, left + 6, MathF.Max(left + 6, left + size.X - 6));
        return new BubblePlace(new Rect2(left, top, size), MathF.Round(pointer), below);
    }
}
