namespace Markwardt.TownSim;

/// <summary>Paints every hairstyle in the wardrobe from its drawings, as a layer behind the body and a layer over the head.</summary>
internal sealed class HairPainter
{
    private readonly HairBook book = new();
    private readonly int rise = 2;
    private readonly int swayFrom = 8;

    /// <summary>Paints the part of the hair that hangs behind the body, such as the length of long hair seen from the front.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Behind(Scene s)
        => s.View == Facing.Front ? Paint(s, Art(s).Behind) : null;

    /// <summary>Paints the hair over the head: the crown and fringe, the sides, and what hangs in front or over the back.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the head is bald.</returns>
    public Layer? Over(Scene s)
        => Paint(s, s.View switch
        {
            Facing.Front => Art(s).Front,
            Facing.Side => Art(s).Side,
            _ => Art(s).Back,
        });

    private HairArt Art(Scene s)
        => book.Styles[Math.Clamp(s.Appearance.Hair, 0, book.Styles.Count - 1)];

    private Layer? Paint(Scene s, IReadOnlyList<string> rows)
    {
        if (rows.Count == 0)
        {
            return null;
        }

        Layer l = new(16, 32);
        int hair = l.Register(s.Palette.Hair);
        int shine = l.Register(Ramp.Flat(s.Palette.HairHighlight) with { Line = s.Palette.Hair.Line });
        int tie = l.Register(s.Palette.Top);

        for (int j = 0; j < rows.Count; j++)
        {
            int row = j - rise;
            (int first, int last) = s.Heads.Lift(s.Head, row);

            // The loose ends below the chin swing with the stride.
            int shift = s.View != Facing.Front && row >= swayFrom ? (int)MathF.Round(s.Pose.Sway) : 0;

            for (int at = first; at <= last; at++)
            {
                (int left, int right) = s.Heads.Shift(s.Head, s.View, row, at);
                (left, right) = (Math.Min(left, 0), Math.Max(right, 0));
                (int drawnLeft, int drawnRight) = s.Heads.Drawn.Span(s.View, row);

                // On a wider head, what hangs at or past an edge of the drawn outline is repeated at this head's edge, and then the drawing goes on as it is. A narrower jaw leaves it hanging as drawn, so that it never closes over the chin.
                foreach (bool moved in (ReadOnlySpan<bool>)[true, false])
                {
                    for (int i = 0; i < rows[j].Length; i++)
                    {
                        int offset = !moved ? 0 : i <= drawnLeft ? left : i >= drawnRight ? right : 0;
                        (int mat, Tone tone) = rows[j][i] switch
                        {
                            'L' => (hair, Tone.Light),
                            'm' => (hair, Tone.Mid),
                            'd' => (hair, Tone.Dark),
                            'h' => (shine, Tone.Mid),
                            'a' => (tie, Tone.Mid),
                            'A' => (tie, Tone.Dark),
                            _ => (0, Tone.Mid),
                        };

                        // The outer columns and the top row are left for the line around the hair.
                        if (mat != 0 && (!moved || offset != 0) && s.HeadY + at >= 1)
                        {
                            l.Set(Math.Clamp(i + offset + s.HeadX + shift, 1, 14), s.HeadY + at, mat, tone);
                        }
                    }
                }
            }
        }

        return l;
    }
}
