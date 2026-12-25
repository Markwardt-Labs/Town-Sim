namespace Markwardt.TownSim;

/// <summary>Paints every hairstyle in the wardrobe from its drawings, as a layer behind the body and a layer over the head.</summary>
internal sealed class HairPainter
{
    private readonly HairPieces pieces = new();
    private readonly HairBook book;
    private readonly ConcurrentDictionary<string, HairArt> composed = new();
    private readonly int rise = 2;
    private readonly int swayFrom = 8;

    /// <summary>Prepares to paint hair.</summary>
    public HairPainter()
        => book = new HairBook(pieces);

    /// <summary>Paints the part of the hair that hangs behind the body, such as the length of long hair seen from the front.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is none.</returns>
    public Layer? Behind(Scene s)
        => s.View == Facing.Front ? Paint(s, Art(s).Behind, Art(s).Lift) : null;

    /// <summary>Paints the hair over the head: the crown and fringe, the sides, and what hangs in front or over the back.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when the head is bald.</returns>
    public Layer? Over(Scene s)
        => Paint(
            s,
            s.View switch
            {
                Facing.Front => Art(s).Front,
                Facing.Side => s.Turned && Art(s).OtherSide.Count > 0 ? Art(s).OtherSide : Art(s).Side,
                _ => Art(s).Back,
            },
            Art(s).Lift);

    /// <summary>Tells whether a hairstyle looks different from each side in profile, so that facing left must be painted on its own rather than as facing right turned around.</summary>
    /// <param name="appearance">Who is drawn.</param>
    /// <returns>True for a style, or a piece worn on it, that differs from side to side.</returns>
    public bool Sided(Appearance appearance)
        => Art(appearance.Hair, appearance.HairShown).OtherSide.Count > 0;

    private HairArt Art(Scene s)
        => Art(s.Appearance.Hair, s.Hairdo);

    private HairArt Art(int style, HairVariant worn)
    {
        if (worn.Pieces.Count == 0)
        {
            HairArt plain = Art(style);

            return worn.Mirrored ? plain.Mirrored() : plain;
        }

        return composed.GetOrAdd($"{style}|{worn.Mirrored}|{string.Join('+', worn.Pieces)}", _ =>
        {
            string name = Wardrobe.Hairs[Math.Clamp(style, 0, Wardrobe.Hairs.Count - 1)].Name;
            HairArt art = Art(style);
            List<HairPatch> patches = [.. worn.Pieces.Select(piece => pieces.Find(piece, name)).OrderBy(patch => !patch.Underlying)];

            foreach (HairPatch patch in patches.Where(patch => !patch.Worn))
            {
                art = art.Patched(patch);
            }

            art = worn.Mirrored ? art.Mirrored() : art;

            foreach (HairPatch patch in patches.Where(patch => patch.Worn))
            {
                art = art.Patched(patch);
            }

            return art;
        });
    }

    private HairArt Art(int style)
        => book.Styles[Math.Clamp(style, 0, book.Styles.Count - 1)];

    private Layer? Paint(Scene s, IReadOnlyList<string> rows, int lift)
    {
        if (rows.Count == 0)
        {
            return null;
        }

        Layer l = new(16, 32, CharacterStrip.Margin);
        int hair = l.Register(s.Palette.Hair);
        int shine = l.Register(Ramp.Flat(s.Palette.HairHighlight) with { Line = s.Palette.Hair.Line });
        int tie = l.Register(s.Palette.Accent);
        int gold = l.Register(s.Palette.Gold);
        int streak = l.Register(s.Palette.Streak);

        for (int j = 0; j < rows.Count; j++)
        {
            int row = j - rise - lift;
            (int first, int last) = s.Heads.Lift(s.Head, row);

            // The loose ends below the chin swing with the stride.
            int shift = s.View != Facing.Front && row >= swayFrom ? (int)MathF.Round(s.Pose.Sway) : 0;

            for (int at = first; at <= last; at++)
            {
                (int left, int right) = s.Heads.Shift(s.Head, s.View, row, at);
                (left, right) = (Math.Min(left, 0), Math.Max(right, 0));
                (int drawnLeft, int drawnRight) = s.Heads.Drawn.Span(s.View, row);
                (int headLeft, int headRight) = s.Head.Span(s.View, at);
                bool skull = at >= s.Head.Top && at < s.Rig.HeadRows;

                // On a wider head, what lies at an edge of the drawn outline is repeated out to this head's own edge and no further, so that it covers the skull without putting a step in hair that hangs past it; below the chin there is no head to fit, and the drawing hangs as it is. A narrower jaw leaves it hanging as drawn, so that it never closes over the chin.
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
                            'B' => (tie, Tone.Light),
                            'g' => (gold, Tone.Mid),
                            'G' => (gold, Tone.Light),
                            'o' => (gold, Tone.Dark),
                            's' => (streak, Tone.Mid),
                            'S' => (streak, Tone.Light),
                            'z' => (streak, Tone.Dark),
                            _ => (0, Tone.Mid),
                        };

                        bool fits = !moved || (offset != 0 && skull && i + offset >= headLeft && i + offset <= headRight);

                        // The outer columns and the top row are left for the line around the hair, and swinging ends stay within them. That holds for the head where it stands: a head that leans in profile takes its hair with it whole, past the figure's own 16 columns into the cell's margin, since held to those columns big hair would be squashed flat at the back.
                        if (mat != 0 && fits && s.HeadY + at >= 1)
                        {
                            l.Set(Math.Clamp(Math.Clamp(i + offset + shift, 1, 14) + s.HeadX, 1 - CharacterStrip.Margin, 14 + CharacterStrip.Margin), s.HeadY + at, mat, tone);
                        }
                    }
                }
            }
        }

        Tuck(s, l, hair, [tie, gold]);

        return l;
    }

    // Under a hat the hair keeps to the skull down to the line the hat covers the head to, so that nothing of it stands out over the hat or beside it. A hat on the crown leaves the hair between it and the brow showing, but only what lies close on the head, and as plain hair: a bun or a puff that stood out there would stand out beside the hat, and its tie would be left holding nothing. From the row below the brow the hair hangs as it is; under what takes all of it in, nothing does.
    private void Tuck(Scene s, Layer l, int hair, ReadOnlySpan<int> ties)
    {
        for (int row = Math.Min(s.HeadY + s.PressedTo, l.Height - 1); row >= 0; row--)
        {
            int at = row - s.HeadY;
            bool skull = at >= s.Head.Top && at < s.Rig.HeadRows;
            int spare = at > s.CoveredTo ? 1 : 0;
            (int left, int right) = s.Head.Span(s.View, at);

            for (int x = -CharacterStrip.Margin; x < l.Width + CharacterStrip.Margin; x++)
            {
                if (!skull || x - s.HeadX < left - spare || x - s.HeadX > right + spare)
                {
                    l.Erase(x, row);
                }
                else if (ties.Contains(l.At(x, row)))
                {
                    l.Set(x, row, hair, Tone.Mid);
                }
            }
        }
    }
}
