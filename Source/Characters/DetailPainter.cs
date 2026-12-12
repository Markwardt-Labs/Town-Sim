namespace Markwardt.TownSim;

/// <summary>Paints facial hair and accessories: glasses, freckles, a headband, a scarf and an eye patch.</summary>
internal sealed class DetailPainter
{
    /// <summary>Paints the beard over the lower face: stubble that shades the jaw, a mustache, a goatee, and a short and a full beard that follow the jaw and leave the mouth showing.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is no beard or it cannot be seen.</returns>
    public Layer? Beard(Scene s)
    {
        if (s.Appearance.Beard == 0 || s.View == Facing.Back)
        {
            return null;
        }

        Layer l = new(16, 32);
        int hair = l.Register(s.Palette.Hair);
        int style = s.Appearance.Beard;
        int x0 = s.HeadX + 2;
        int m = s.HeadY + s.Rig.MouthRow;

        void Put(int col, int row, Tone tone = Tone.Mid)
            => l.Set(x0 + col, row, hair, tone);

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
                    for (int x = 3; x <= 8; x++)
                    {
                        if (x % 2 == 1)
                        {
                            Put(x, m, Tone.Dark);
                        }
                    }

                    Put(4, m + 1, Tone.Dark);
                    Put(7, m + 1, Tone.Dark);
                    break;
                case 2:
                    Span(4, 7, m);
                    Put(3, m, Tone.Dark);
                    Put(8, m, Tone.Dark);
                    break;
                case 3:
                    Span(4, 7, m);
                    Span(5, 6, m + 1);
                    Span(5, 6, m + 2, Tone.Dark);
                    break;
                default:
                    Put(2, m - 2);
                    Put(9, m - 2);
                    Put(2, m - 1);
                    Put(9, m - 1);
                    Span(2, 9, m);
                    Span(3, 8, m + 1);

                    if (style == 5)
                    {
                        Put(3, m - 1);
                        Put(8, m - 1);
                        Span(2, 9, m + 1);
                        Span(3, 8, m + 2);
                        Span(4, 7, m + 3, Tone.Dark);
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
                    for (int x = 5; x <= 8; x++)
                    {
                        if (x % 2 == 1)
                        {
                            Put(x, m, Tone.Dark);
                        }
                    }

                    Put(7, m + 1, Tone.Dark);
                    break;
                case 2:
                    Span(7, 9, m);
                    break;
                case 3:
                    Span(7, 9, m);
                    Put(8, m + 1);
                    Put(8, m + 2, Tone.Dark);
                    break;
                default:
                    Span(4, 5, m - 2);
                    Span(4, 5, m - 1);
                    Span(4, 8, m);
                    Span(5, 8, m + 1);

                    if (style == 5)
                    {
                        Span(4, 6, m + 1);
                        Span(6, 8, m + 2);
                        Span(6, 8, m + 3, Tone.Dark);
                    }
                    else
                    {
                        Span(6, 8, m + 2, Tone.Dark);
                    }

                    break;
            }
        }

        return l;
    }

    /// <summary>Paints glasses, freckles and an eye patch over the face.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is nothing to draw.</returns>
    public Layer? Face(Scene s)
    {
        int a = s.Appearance.Accessory;

        if (a is 0 or 4 or 5 || s.View == Facing.Back)
        {
            return null;
        }

        Layer l = new(16, 32);
        int line = l.Register(Ramp.Flat(a is 1 or 2 ? Rgba.Parse("7c6a8a") : Ramp.Outline));
        int freckle = l.Register(s.Palette.Skin);
        int x0 = s.HeadX + (s.View == Facing.Side ? 3 : 2);
        int eyeY = s.HeadY + s.Rig.EyeRow;

        if (s.View == Facing.Front)
        {
            switch (a)
            {
                case 1:
                case 2:
                    foreach (int x in (int[])[2, 6])
                    {
                        l.Rect(x0 + x, eyeY - 1, 4, 4, line, Tone.Mid);
                        l.Rect(x0 + x + 1, eyeY, 2, 2, 0);

                        if (a == 1)
                        {
                            l.Erase(x0 + x, eyeY - 1);
                            l.Erase(x0 + x + 3, eyeY - 1);
                            l.Erase(x0 + x, eyeY + 2);
                            l.Erase(x0 + x + 3, eyeY + 2);
                        }
                    }

                    break;
                case 3:
                    foreach (int x in (int[])[3, 4, 7, 8])
                    {
                        l.Set(x0 + x, eyeY + 2, freckle, Tone.Dark);
                    }

                    break;
                case 6:
                    l.Rect(x0 + 2, eyeY, 4, 2, line, Tone.Mid);
                    l.Stroke(x0 + 9.5f, eyeY - 3f, x0 + 2.5f, eyeY, 1, (d, e) => line);
                    break;
            }
        }
        else
        {
            switch (a)
            {
                case 1:
                case 2:
                    l.Rect(x0 + 5, eyeY - 1, 4, 4, line, Tone.Mid);
                    l.Rect(x0 + 6, eyeY, 2, 2, 0);
                    l.Row(eyeY, x0 + 3, x0 + 4, line, Tone.Mid);

                    if (a == 1)
                    {
                        l.Erase(x0 + 5, eyeY - 1);
                        l.Erase(x0 + 8, eyeY - 1);
                        l.Erase(x0 + 5, eyeY + 2);
                        l.Erase(x0 + 8, eyeY + 2);
                    }

                    break;
                case 3:
                    l.Set(x0 + 6, eyeY + 2, freckle, Tone.Dark);
                    l.Set(x0 + 8, eyeY + 2, freckle, Tone.Dark);
                    break;
                case 6:
                    l.Rect(x0 + 5, eyeY, 3, 2, line, Tone.Mid);
                    l.Row(eyeY - 2, x0 + 2, x0 + 5, line, Tone.Mid);
                    break;
            }
        }

        return l;
    }

    /// <summary>Paints the headband over the hair.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is no headband.</returns>
    public Layer? Headwear(Scene s)
    {
        if (s.Appearance.Accessory != 4)
        {
            return null;
        }

        Layer l = new(16, 32);
        int band = l.Register(s.Palette.Top);
        int x0 = s.HeadX + 2;
        int y = s.HeadY + 2;

        if (s.View == Facing.Side)
        {
            l.Row(y, x0, x0 + 11, band);
        }
        else
        {
            l.Row(y, x0, x0 + 11, band);
        }

        return l;
    }

    /// <summary>Paints the scarf around the neck, over the torso and under the chin.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is no scarf.</returns>
    public Layer? Neckwear(Scene s)
    {
        if (s.Appearance.Accessory == 7)
        {
            return Muffler(s);
        }

        if (s.Appearance.Accessory != 5)
        {
            return null;
        }

        Layer l = new(16, 32);
        int cloth = l.Register(s.Palette.Under);
        int y = s.TorsoTop;

        if (s.View == Facing.Side)
        {
            (int x, int w) = s.TorsoSpan(0);
            l.Rect(x, y, w, 2, cloth);
            l.Rect(x - 1, y + 1, 2, 4, cloth);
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

    // Wound thick under the chin, with its fringed end hanging in front, or behind from the side and the back.
    private Layer Muffler(Scene s)
    {
        Layer l = new(16, 32);
        int wool = l.Register(s.Palette.Wool);
        int y = s.TorsoTop;

        if (s.View == Facing.Side)
        {
            (int x, int w) = s.TorsoSpan(0);
            l.Rect(x - 1, y, w + 2, 3, wool);
            l.Rect(x - 1, y + 3, 1, 2, wool);
            l.Row(y + 2, x, x + w - 1, wool, Tone.Dark);
        }
        else
        {
            l.Rect(4, y, 8, 3, wool);
            l.Row(y + 2, 4, 11, wool, Tone.Dark);
            l.Rect(s.View == Facing.Front ? 8 : 5, y + 3, 3, 5, wool);
            l.Row(y + 6, s.View == Facing.Front ? 8 : 5, s.View == Facing.Front ? 10 : 7, wool, Tone.Light);
        }

        return l;
    }
}
