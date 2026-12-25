namespace Markwardt.TownSim;

/// <summary>The sums of speech bubbles: how a line is wrapped, how long it is read and where the balloon is put so that it stays on the screen.</summary>
internal interface IBubbleLayout
{
    /// <summary>Gets the usual widest a balloon is, text and margins together; a long speech is given up to one and three fifths times as much, and larger text as much more as it is larger, while the screen has room.</summary>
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
    /// <param name="scale">How many times its usual size the text is drawn at, which broadens the balloon as far as the screen has room.</param>
    /// <returns>The rows, at least one.</returns>
    IReadOnlyList<string> Wrap(string text, Func<string, float> measure, float scale = 1);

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

    /// <summary>Parts balloons that would lie over one another: they slide sideways while each tail stays under its own balloon, and one that still has no room goes up over the others, or, where that would take it out of the view, beside or below its speaker.</summary>
    /// <param name="balloons">Each balloon where it would hang and where its tail is across, the ones that keep their height first.</param>
    /// <param name="view">What is in view, which a balloon whose speaker is in it is kept inside.</param>
    /// <param name="kept">A part of the view that no balloon may cover, as a panel stands there; empty for none.</param>
    /// <returns>How far each balloon moves, in the order given.</returns>
    IReadOnlyList<Vector2> Part(IReadOnlyList<(Rect2 Box, float TailX)> balloons, Rect2 view, Rect2 kept = default);
}

/// <inheritdoc />
internal sealed class BubbleLayout : IBubbleLayout
{
    private readonly float tail = 4;
    private readonly float edge = 2;
    private readonly float broadest = 440;
    private readonly float tailInset = 6;
    // From the foot of a balloon over a head, about where one under the same speaker's feet begins.
    private readonly float underfoot = 34;

    /// <inheritdoc />
    public float Widest { get; } = 180;

    /// <inheritdoc />
    public float LineHeight { get; } = 9;

    /// <inheritdoc />
    public float MarginX { get; } = 5;

    /// <inheritdoc />
    public float MarginY { get; } = 4;

    /// <inheritdoc />
    public IReadOnlyList<string> Wrap(string text, Func<string, float> measure, float scale = 1)
    {
        // A long speech is given a broader balloon, so that it does not stand as tall as the speaker. Larger text has as many words to a row as the screen is wide enough for.
        IReadOnlyList<string> rows = [];

        foreach (float width in (float[])[Widest, Widest * 1.3f, Widest * 1.6f])
        {
            rows = Break(text, measure, MathF.Min(width * scale, MathF.Max(width, broadest)) - (MarginX * 2));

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

    /// <inheritdoc />
    public IReadOnlyList<Vector2> Part(IReadOnlyList<(Rect2 Box, float TailX)> balloons, Rect2 view, Rect2 kept = default)
    {
        // How far left or right each may be for its tail to stay under it and, where that allows, for it to stay in view.
        (float Least, float Most)[] range = [.. balloons.Select(balloon =>
        {
            (float least, float most) = (balloon.TailX + tailInset - balloon.Box.Size.X, balloon.TailX - tailInset);
            (float inside, float end) = (view.Position.X + edge, view.End.X - edge - balloon.Box.Size.X);

            return end >= inside ? (Math.Clamp(inside, least, most), Math.Clamp(end, least, most)) : (least, most);
        })];
        float[] left = [.. balloons.Select((balloon, i) => Math.Clamp(balloon.Box.Position.X, range[i].Least, range[i].Most))];
        // Each row takes as many as it has room for, the front ones first, and whoever is left over starts the next.
        List<List<int>> levels = [];

        for (int i = 0; i < balloons.Count; i++)
        {
            if (!levels.Any(level => Join(level, i, balloons, range, left)))
            {
                levels.Add([i]);
            }
        }

        List<Rect2> placed = kept.HasArea() ? [kept] : [];
        Vector2[] moves = new Vector2[balloons.Count];

        foreach (int i in levels.SelectMany(level => level))
        {
            float top = balloons[i].Box.Position.Y;

            bool seen = balloons[i].Box.End.Y > view.Position.Y;

            // One that stands out over the top of the view, its speaker near that edge, comes down into it.
            if (seen)
            {
                top = MathF.Max(top, view.Position.Y + edge);
            }

            Rect2 At()
                => new(left[i], top, balloons[i].Box.Size);

            while (placed.FirstOrDefault(other => other.Intersects(At())) is { } over && over.HasArea())
            {
                top = over.Position.Y - balloons[i].Box.Size.Y - 1;
            }

            Rect2 put = seen && top < view.Position.Y + edge ? Elsewhere(balloons[i], view, placed) ?? At() : At();
            placed.Add(put);
            moves[i] = put.Position - balloons[i].Box.Position;
        }

        return moves;
    }

    // The nearest place in view that covers nothing: beside what is in the way, or under it or under the speaker's feet.
    private Rect2? Elsewhere((Rect2 Box, float TailX) balloon, Rect2 view, List<Rect2> placed)
    {
        Vector2 size = balloon.Box.Size;
        Vector2 home = new(balloon.TailX - (size.X / 2), MathF.Max(balloon.Box.Position.Y, view.Position.Y + edge));
        Rect2 room = view.Grow(-edge);
        float[] across = [Math.Clamp(home.X, room.Position.X, MathF.Max(room.Position.X, room.End.X - size.X)), .. placed.SelectMany(other => (float[])[other.Position.X - size.X - edge, other.End.X + edge])];
        float[] down = [home.Y, balloon.Box.End.Y + underfoot, .. placed.SelectMany(other => (float[])[other.Position.Y, other.End.Y + 1])];

        return across.SelectMany(x => down.Select(y => new Rect2(x, y, size)))
            .Where(spot => room.Encloses(spot) && !placed.Any(other => other.Intersects(spot)))
            .OrderBy(spot => spot.Position.DistanceSquaredTo(home))
            .Cast<Rect2?>()
            .FirstOrDefault();
    }

    // Puts one more balloon on a row, sliding those of its height apart around it, or leaves the row as it was when they cannot all be fitted side by side.
    private bool Join(List<int> level, int added, IReadOnlyList<(Rect2 Box, float TailX)> balloons, (float Least, float Most)[] range, float[] left)
    {
        bool Level(int i)
            => balloons[i].Box.Position.Y < balloons[added].Box.End.Y && balloons[added].Box.Position.Y < balloons[i].Box.End.Y;

        int[] across = [.. level.Where(Level).Append(added).OrderBy(i => balloons[i].TailX).ThenBy(i => i)];
        float[] at = [.. across.Select(i => Math.Clamp(balloons[i].Box.Position.X, range[i].Least, range[i].Most))];

        float Overlap(int near)
            => at[near] + balloons[across[near]].Box.Size.X + edge - at[near + 1];

        // Neighbors push one another apart, each by half.
        for (int pass = 0; pass < 8; pass++)
        {
            for (int near = 0; near < across.Length - 1; near++)
            {
                if (Overlap(near) is > 0 and float over)
                {
                    float half = MathF.Ceiling(over / 2);
                    at[near] = Math.Clamp(at[near] - half, range[across[near]].Least, range[across[near]].Most);
                    at[near + 1] = Math.Clamp(at[near + 1] + half, range[across[near + 1]].Least, range[across[near + 1]].Most);
                }
            }
        }

        // What one could not give way is made up by the others: pushed right from the first, then back from the last.
        for (int far = 1; far < across.Length; far++)
        {
            at[far] = Math.Clamp(at[far] + MathF.Max(0, Overlap(far - 1)), range[across[far]].Least, range[across[far]].Most);
        }

        for (int near = across.Length - 2; near >= 0; near--)
        {
            at[near] = Math.Clamp(at[near] - MathF.Max(0, Overlap(near)), range[across[near]].Least, range[across[near]].Most);
        }

        if (Enumerable.Range(0, across.Length - 1).Any(near => Overlap(near) > edge))
        {
            return false;
        }

        for (int i = 0; i < across.Length; i++)
        {
            left[across[i]] = at[i];
        }

        level.Add(added);

        return true;
    }
}
