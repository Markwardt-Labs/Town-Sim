namespace Markwardt.TownSim;

/// <summary>Paints facial hair, what is worn in the hair (a headband, bow, flower, clip or eye patch) and what an outfit wears about the neck (a scarf or muffler).</summary>
internal sealed class DetailPainter
{
    private readonly NeckPainter necks = new();
    private readonly OrnamentPainter ornaments = new();

    /// <summary>Paints the beard over the lower face: mustaches, goatees, and the beards that follow the jaw and leave the mouth showing, by its index in <see cref="Wardrobe.Beards" />.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is no beard or it cannot be seen.</returns>
    public Layer? Beard(Scene s)
    {
        if (s.Appearance.Beard == 0 || s.View == Facing.Back)
        {
            return null;
        }

        Layer l = new(16, 32, CharacterStrip.Margin);
        int style = s.Appearance.Beard;

        // Stubble is a shadow on the skin rather than hair of its own, since single pixels of the hair's colour read as dirt.
        int hair = l.Register(style == 5 ? Ramp.Flat(Rgba.Mix(s.Palette.Skin.Mid, s.Palette.Hair.Dark, 0.4f)) : s.Palette.Hair);
        int x0 = s.HeadX + (s.View == Facing.Side ? 1 : 2);
        int m = s.HeadY + s.Rig.MouthRow;

        // What reaches the edge of the drawn outline moves in with a narrower jaw and spreads to a wider one.
        void Put(int col, int row, Tone tone = Tone.Mid)
        {
            int at = row - s.HeadY;
            (int left, int right) = s.Heads.Shift(s.Head, s.View, at, at);
            (int drawnLeft, int drawnRight) = s.Heads.Drawn.Span(s.View, at);
            int drawn = x0 - s.HeadX + col;
            int offset = drawn <= drawnLeft ? left : drawn >= drawnRight ? right : 0;
            bool narrower = drawn <= drawnLeft ? left > 0 : right < 0;

            l.Set(x0 + col + offset, row, hair, tone);

            if (offset != 0 && !narrower)
            {
                l.Set(x0 + col, row, hair, tone);
            }
        }

        void Span(int from, int to, int row, Tone tone = Tone.Mid)
        {
            for (int x = from; x <= to; x++)
            {
                Put(x, row, tone);
            }
        }

        if (s.View == Facing.Front)
        {
            switch (style)
            {
                case 1:
                    Span(4, 7, m);
                    Put(3, m, Tone.Dark);
                    Put(8, m, Tone.Dark);
                    break;
                case 2:
                    Span(4, 7, m);
                    Span(5, 6, m + 1);
                    Span(5, 6, m + 2, Tone.Dark);
                    break;
                case 5:
                    Put(2, m - 1);
                    Put(9, m - 1);
                    Span(2, 4, m);
                    Span(7, 9, m);
                    Span(3, 8, m + 1);
                    break;
                case 6:
                    Span(5, 6, m + 1);
                    Span(5, 6, m + 2, Tone.Dark);
                    break;
                case 7:
                    Span(4, 7, m);
                    Put(3, m, Tone.Dark);
                    Put(8, m, Tone.Dark);
                    Put(2, m - 1);
                    Put(9, m - 1);
                    break;
                case 8:
                    for (int row = m - 3; row <= m - 1; row++)
                    {
                        Put(2, row);
                        Put(9, row);
                    }

                    Put(3, m - 1);
                    Put(8, m - 1);
                    Put(3, m);
                    Put(8, m);
                    Span(4, 7, m);
                    break;
                case 10:
                    Put(2, m - 1);
                    Put(9, m - 1);
                    Put(2, m);
                    Put(9, m);
                    Span(3, 8, m + 1);
                    break;
                case 12:
                    Span(4, 7, m);
                    Put(3, m, Tone.Dark);
                    Put(8, m, Tone.Dark);
                    Put(3, m + 1);
                    Put(8, m + 1);
                    break;
                case 13:
                    Span(4, 7, m);

                    for (int row = m + 1; row <= m + 4; row++)
                    {
                        Span(5, 6, row, row == m + 4 ? Tone.Dark : Tone.Mid);
                    }

                    break;
                default:
                    Put(2, m - 2);
                    Put(9, m - 2);
                    Put(2, m - 1);
                    Put(9, m - 1);
                    Span(2, 4, m);
                    Span(7, 9, m);
                    Span(3, 8, m + 1);

                    if (style is 4 or 9 or 11)
                    {
                        Put(3, m - 1);
                        Put(8, m - 1);
                        Span(2, 9, m + 1);
                        Span(3, 8, m + 2);
                        Span(4, 7, m + 3, style == 11 ? Tone.Mid : Tone.Dark);
                    }
                    else
                    {
                        Span(4, 7, m + 2, Tone.Dark);
                    }

                    break;
            }
        }
        else
        {
            switch (style)
            {
                case 1:
                    Span(7, 9, m);
                    break;
                case 2:
                    Span(7, 9, m);
                    Put(8, m + 1);
                    Put(8, m + 2, Tone.Dark);
                    break;
                case 5:
                    Put(4, m - 1);
                    Span(4, 6, m);
                    Span(5, 8, m + 1);
                    break;
                case 6:
                    Put(8, m + 1);
                    Put(8, m + 2, Tone.Dark);
                    break;
                case 7:
                    Span(7, 9, m);
                    Put(9, m - 1);
                    break;
                case 8:
                    for (int row = m - 3; row <= m; row++)
                    {
                        Span(4, 5, row);
                    }

                    Span(7, 9, m);
                    break;
                case 10:
                    Put(4, m - 2);
                    Put(4, m - 1);
                    Span(4, 5, m);
                    Span(5, 8, m + 1);
                    break;
                case 12:
                    Span(7, 9, m);
                    Put(8, m + 1);
                    break;
                case 13:
                    Span(7, 9, m);

                    for (int row = m + 1; row <= m + 4; row++)
                    {
                        Put(8, row, row == m + 4 ? Tone.Dark : Tone.Mid);
                    }

                    break;
                default:
                    Span(4, 5, m - 2);
                    Span(4, 5, m - 1);
                    Span(4, 7, m);
                    Span(5, 8, m + 1);

                    if (style is 4 or 9 or 11)
                    {
                        Span(4, 6, m + 1);
                        Span(6, 8, m + 2);
                        Span(6, 8, m + 3, style == 11 ? Tone.Mid : Tone.Dark);
                    }
                    else
                    {
                        Span(6, 8, m + 2, Tone.Dark);
                    }

                    break;
            }
        }

        if (style == 11)
        {
            (int from, int to) = s.View == Facing.Front ? (4, 7) : (6, 8);
            Span(from, to, m + 4);
            Span(from, to, m + 5);
            Span(from + 1, to - (s.View == Facing.Front ? 1 : 0), m + 6, Tone.Dark);
        }

        if (style == 9)
        {
            int braidCol = s.View == Facing.Front ? 5 : 7;

            for (int k = 4; k <= 7; k++)
            {
                Put(braidCol, m + k, k % 2 == 0 ? Tone.Light : Tone.Dark);
                Put(braidCol + 1, m + k, k % 2 == 0 ? Tone.Dark : Tone.Light);
            }
        }

        return l;
    }

    /// <summary>Tells whether something is worn on one side of the head only, so that facing left must be painted on its own rather than as facing right turned around.</summary>
    /// <param name="appearance">Who is drawn.</param>
    /// <returns>True for a bow, flower, clip or eye patch.</returns>
    public bool Sided(Appearance appearance)
    {
        HairVariant worn = appearance.HairShown;
        return worn.Accessory is HairAccessory.Bow or HairAccessory.Flower or HairAccessory.Clip or HairAccessory.EyePatch || ornaments.Sided(worn.Accessory) || ornaments.Sided(worn.Ornament);
    }

    /// <summary>Paints what is worn over the eyes: an eye patch or a pair of glasses.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is nothing to draw.</returns>
    public Layer? Face(Scene s)
        => s.View == Facing.Back ? null : s.Hairdo.Accessory switch
        {
            HairAccessory.EyePatch => Patch(s),
            HairAccessory.Glasses => Glasses(s),
            _ => null,
        };

    /// <summary>Paints what is worn in the hair, in the accent colour: a band across the head, a bow, a flower or a clip on the wearer's left (seen in profile only facing left; on their right instead when an ornament is worn too), and the newer accessories and ornaments, which <see cref="OrnamentPainter" /> draws. Under a hat that covers the head only a flower behind the ear is painted.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when nothing is worn there.</returns>
    public Layer? Headwear(Scene s)
    {
        HairAccessory worn = Showing(s, s.Hairdo.Accessory);
        HairAccessory extra = Showing(s, s.Hairdo.Ornament);
        bool old = worn is HairAccessory.Headband or HairAccessory.Bow or HairAccessory.Flower or HairAccessory.Clip;

        if (!old && worn < HairAccessory.Hairpins && extra == HairAccessory.None)
        {
            return null;
        }

        Layer l = new(16, 32, CharacterStrip.Margin);
        int accent = l.Register(s.Palette.Accent);
        int center = l.Register(Ramp.From("f8dc6c"));
        int row = 2 + Math.Min(0, s.Head.Top);
        (int left, int right) = s.Head.Span(s.View, row);

        // A bow, flower or clip moves to the wearer's right when an ornament is worn as well, since the ornaments have the left and the two would lie on one another.
        bool across = extra != HairAccessory.None;

        // The wearer's left is on the right seen from the front and on the left seen from behind; in profile what is worn there sits at the back of the crown.
        int edge = s.HeadX + (s.View switch { Facing.Front => across ? left : right, Facing.Back => across ? right : left, _ => left + 1 });

        // What is worn on one side is out of sight in the profile that shows the other.
        if (old && !(s.View == Facing.Side && s.Turned == across && worn != HairAccessory.Headband))
        {
            switch (worn)
            {
                case HairAccessory.Headband:
                    l.Row(s.HeadY + row, s.HeadX + left - 1, s.HeadX + right + 1, accent);
                    break;
                case HairAccessory.Bow:
                    int by = s.HeadY + row + 1;
                    l.Set(edge - 1, by - 1, accent, Tone.Light);
                    l.Set(edge + 1, by - 1, accent, Tone.Light);
                    l.Row(by, edge - 1, edge + 1, accent, Tone.Mid);
                    l.Set(edge, by, accent, Tone.Dark);
                    l.Set(edge - 1, by + 1, accent, Tone.Mid);
                    l.Set(edge + 1, by + 1, accent, Tone.Mid);
                    break;
                case HairAccessory.Flower:
                    int fy = s.HeadY + row;
                    l.Set(edge, fy - 1, accent, Tone.Light);
                    l.Set(edge - 1, fy, accent, Tone.Mid);
                    l.Set(edge + 1, fy, accent, Tone.Mid);
                    l.Set(edge, fy + 1, accent, Tone.Dark);
                    l.Set(edge, fy, center, Tone.Light);
                    break;
                case HairAccessory.Clip when s.View != Facing.Back:
                    int cx = s.View != Facing.Front ? s.HeadX + right - 2 : across ? s.HeadX + left + 2 : s.HeadX + right - 3;
                    l.Row(s.HeadY + row + 1, cx, cx + 1, accent, Tone.Light);
                    break;
            }
        }

        if (worn >= HairAccessory.Hairpins)
        {
            ornaments.Paint(s, l, worn);
        }

        if (extra != HairAccessory.None)
        {
            ornaments.Paint(s, l, extra);
        }

        return l.Count() == 0 ? null : l;
    }

    // A hat that covers the head lies on what is worn in the hair, which is then left out; a flower behind the ear is below any hat.
    private HairAccessory Showing(Scene s, HairAccessory worn)
        => s.HeadCover == HeadCover.None || worn == HairAccessory.EarFlower ? worn : HairAccessory.None;

    /// <summary>Paints what the outfit wears about the neck, over the torso and under the chin.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when nothing is worn there.</returns>
    public Layer? Neckwear(Scene s)
    {
        if (s.Clothes.Neck >= TownSim.Neckwear.Bandana)
        {
            return necks.Paint(s);
        }

        if (s.Clothes.Neck == TownSim.Neckwear.Muffler)
        {
            return Muffler(s);
        }

        if (s.Clothes.Neck != TownSim.Neckwear.Scarf)
        {
            return null;
        }

        Layer l = new(16, 32, CharacterStrip.Margin);
        int cloth = l.Register(s.Palette.Neck);
        int y = s.TorsoTop;

        // The scarf is wound once round the neck and its end hangs down the chest, in profile too: an end down the back there and down the front elsewhere would be two scarves.
        if (s.View == Facing.Side)
        {
            (int x, int w) = s.TorsoSpan(0);
            l.Rect(x, y, w, 2, cloth);
            Tail(l, s, cloth, 2, 4, Tone.Auto);
        }
        else
        {
            l.Rect(5, y, 6, 2, cloth);

            if (s.View == Facing.Front)
            {
                l.Rect(8, y + 2, 2, 3, cloth);
            }
        }

        return l;
    }

    // Worn over the right eye, whose side is seen facing right; facing left shows only its strap across the brow.
    private Layer Patch(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int line = l.Register(Ramp.Flat(Ramp.Outline));
        int x0 = s.HeadX + 2;
        int eyeY = s.HeadY + s.Rig.EyeRow;

        if (s.View == Facing.Front)
        {
            (int left, _) = s.Head.Span(s.View, s.Rig.EyeRow);
            l.Rect(x0 + 2, eyeY, 4, 2, line, Tone.Mid);
            l.Stroke(s.HeadX + s.Head.Span(s.View, 1).Right + 0.5f, eyeY - 3f, s.HeadX + left + 0.5f, eyeY, 1, (d, e) => line);
        }
        else
        {
            if (!s.Turned)
            {
                l.Rect(x0 + 5, eyeY, 3, 2, line, Tone.Mid);
            }

            l.Row(eyeY - 2, s.HeadX + s.Head.Span(s.View, 2).Left + 1, x0 + 5, line, Tone.Mid);
        }

        return l;
    }

    // A ring round each eye, left open toward the mouth so that the bridge stays a single line, and drawn without an outline, which would darken the eyes inside it.
    private Layer Glasses(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int frame = l.Register(s.Palette.Accent);
        int x0 = s.HeadX + 2;
        int eyeY = s.HeadY + s.Rig.EyeRow;

        if (s.View == Facing.Front)
        {
            foreach (int eye in (int[])[x0 + 3, x0 + 7])
            {
                l.Row(eyeY - 1, eye, eye + 1, frame, Tone.Mid);
                l.Row(eyeY + 2, eye, eye + 1, frame, Tone.Mid);
            }

            l.Column(x0 + 2, eyeY, eyeY + 1, frame, Tone.Mid);
            l.Column(x0 + 9, eyeY, eyeY + 1, frame, Tone.Mid);
            l.Row(eyeY, x0 + 5, x0 + 6, frame, Tone.Mid);
        }
        else
        {
            l.Row(eyeY - 1, x0 + 6, x0 + 7, frame, Tone.Mid);
            l.Row(eyeY + 2, x0 + 6, x0 + 7, frame, Tone.Mid);
            l.Row(eyeY, x0 + 3, x0 + 5, frame, Tone.Mid);
            l.Set(x0 + 5, eyeY + 1, frame, Tone.Mid);
        }

        return l;
    }

    // Wound thick under the chin, with its fringed end hanging in front, or behind from the side and the back.
    private Layer Muffler(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int wool = l.Register(s.Palette.Neck);
        int y = s.TorsoTop;

        // A thick wrap round the neck and over the shoulders, with one fringed end down the chest. From behind it is the wrap alone: an end hung down the back reads as a letter.
        if (s.View == Facing.Side)
        {
            (int x, int w) = s.TorsoSpan(0);
            l.Rect(x, y, w + 1, 3, wool);
            l.Row(y + 2, x, x + w, wool, Tone.Dark);
            Tail(l, s, wool, 3, 5, Tone.Light);
        }
        else
        {
            (int x, int w) = s.TorsoSpan(1);
            l.Row(y, 5, 10, wool);
            l.Rect(x, y + 1, w, 2, wool);
            l.Row(y + 2, x, x + w - 1, wool, Tone.Dark);

            if (s.View == Facing.Front)
            {
                l.Rect(8, y + 3, 2, 3, wool);
                l.Row(y + 5, 8, 9, wool, Tone.Light);
            }
        }

        return l;
    }

    // The end of a scarf in profile: two columns down the front of the chest, following a lean.
    private void Tail(Layer l, Scene s, int cloth, int from, int to, Tone end)
    {
        for (int row = from; row <= to; row++)
        {
            (int x, int w) = s.TorsoSpan(Math.Min(row, s.TorsoRows - 1));
            l.Row(s.TorsoTop + row, x + w - 2, x + w - 1, cloth, row == to ? end : Tone.Auto);
        }
    }
}
