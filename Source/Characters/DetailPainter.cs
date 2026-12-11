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
        int chin = s.Rig.HeadRows - 1;
        int style = s.Appearance.Beard;
        bool side = s.View == Facing.Side;
        int x0 = s.HeadX;
        int y0 = s.HeadY;

        void Put(int col, int row, Tone tone = Tone.Mid)
            => l.Set(x0 + col, y0 + row, hair, tone);

        void Jaw(int row, int skipFrom, int skipTo, Tone tone = Tone.Mid)
        {
            int width = side ? s.HeadWidth(row) - 2 : s.HeadWidth(row);
            int left = side ? Math.Max(3, 5 - (chin - row)) : (12 - width) / 2;
            int right = side ? 9 : left + width - 1;

            for (int x = left; x <= right; x++)
            {
                if (x < skipFrom || x > skipTo)
                {
                    Put(x, row, tone);
                }
            }
        }

        if (!side)
        {
            switch (style)
            {
                case 1:
                    for (int row = chin - 2; row <= chin; row++)
                    {
                        int width = s.HeadWidth(row);
                        int left = (12 - width) / 2;

                        for (int x = left; x < left + width; x++)
                        {
                            if ((x + row) % 2 == 0 && !(row == chin - 2 && x is >= 4 and <= 7))
                            {
                                Put(x, row, Tone.Dark);
                            }
                        }
                    }

                    break;
                case 2:
                    for (int x = 3; x <= 8; x++)
                    {
                        Put(x, chin - 3);
                    }

                    Put(3, chin - 2, Tone.Dark);
                    Put(8, chin - 2, Tone.Dark);
                    break;
                case 3:
                    for (int x = 4; x <= 7; x++)
                    {
                        Put(x, chin - 3);
                    }

                    Put(4, chin - 2);
                    Put(7, chin - 2);
                    l.Rect(x0 + 4, y0 + chin - 1, 4, 1, hair, Tone.Mid);
                    l.Rect(x0 + 5, y0 + chin, 2, 1, hair, Tone.Dark);
                    break;
                default:
                    for (int row = chin - 4; row <= chin - 3; row++)
                    {
                        int width = s.HeadWidth(row);
                        int left = (12 - width) / 2;
                        Put(left, row);
                        Put(left + width - 1, row);

                        if (style == 5)
                        {
                            Put(left + 1, row);
                            Put(left + width - 2, row);
                        }
                    }

                    for (int x = 3; x <= 8; x++)
                    {
                        Put(x, chin - 3);
                    }

                    Jaw(chin - 2, 4, 7);
                    Jaw(chin - 1, 99, 99);
                    Jaw(chin, 99, 99, Tone.Dark);

                    if (style == 5)
                    {
                        for (int x = 3; x <= 8; x++)
                        {
                            Put(x, chin + 1, Tone.Dark);
                        }

                        Put(4, chin + 2, Tone.Dark);
                        Put(5, chin + 2, Tone.Dark);
                        Put(6, chin + 2, Tone.Dark);
                        Put(7, chin + 2, Tone.Dark);
                    }

                    break;
            }
        }
        else
        {
            switch (style)
            {
                case 1:
                    for (int row = chin - 2; row <= chin; row++)
                    {
                        for (int x = 6; x <= 9; x++)
                        {
                            if ((x + row) % 2 == 0 && !(row == chin - 2 && x >= 8))
                            {
                                Put(x, row, Tone.Dark);
                            }
                        }
                    }

                    break;
                case 2:
                    Put(7, chin - 3);
                    Put(8, chin - 3);
                    Put(9, chin - 3);
                    Put(8, chin - 2, Tone.Dark);
                    break;
                case 3:
                    Put(8, chin - 3);
                    Put(9, chin - 3);
                    Put(8, chin - 2);
                    Put(8, chin - 1);
                    Put(9, chin - 1);
                    Put(8, chin, Tone.Dark);
                    Put(9, chin, Tone.Dark);
                    break;
                default:
                    Put(6, chin - 4);
                    Put(5, chin - 3);
                    Put(6, chin - 3);
                    Put(7, chin - 3);
                    Put(8, chin - 3);
                    Put(9, chin - 3);
                    Jaw(chin - 2, 9, 99);
                    Jaw(chin - 1, 99, 99);
                    Jaw(chin, 99, 99, Tone.Dark);

                    if (style == 5)
                    {
                        Put(4, chin - 4);
                        Put(5, chin - 4);
                        Put(5, chin + 1, Tone.Dark);
                        Put(6, chin + 1, Tone.Dark);
                        Put(7, chin + 1, Tone.Dark);
                        Put(8, chin + 1, Tone.Dark);
                        Put(6, chin + 2, Tone.Dark);
                        Put(7, chin + 2, Tone.Dark);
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
        int x0 = s.HeadX;
        int eyeY = s.HeadY + s.Rig.EyeRow;

        if (s.View == Facing.Front)
        {
            switch (a)
            {
                case 1:
                    l.Rect(x0 + 1, eyeY - 1, 4, 4, line, Tone.Mid);
                    l.Rect(x0 + 7, eyeY - 1, 4, 4, line, Tone.Mid);
                    l.Rect(x0 + 2, eyeY, 2, 2, 0);
                    l.Rect(x0 + 8, eyeY, 2, 2, 0);
                    l.Row(eyeY, x0 + 5, x0 + 6, line, Tone.Mid);
                    break;
                case 2:
                    l.Rect(x0 + 1, eyeY - 1, 4, 3, line, Tone.Mid);
                    l.Rect(x0 + 7, eyeY - 1, 4, 3, line, Tone.Mid);
                    l.Rect(x0 + 2, eyeY, 2, 1, 0);
                    l.Rect(x0 + 8, eyeY, 2, 1, 0);
                    l.Row(eyeY, x0 + 5, x0 + 6, line, Tone.Mid);
                    break;
                case 3:
                    foreach ((int x, int y) in new[] { (2, 2), (4, 3), (3, 3), (8, 2), (9, 3), (7, 3) })
                    {
                        l.Set(x0 + x, eyeY + y, freckle, Tone.Dark);
                    }

                    break;
                case 6:
                    l.Rect(x0 + 2, eyeY, 3, 2, line, Tone.Mid);
                    l.Stroke(x0 + 12f, eyeY - 4f, x0 + 3.5f, eyeY, 1, (d, e) => line);
                    break;
            }
        }
        else
        {
            switch (a)
            {
                case 1:
                case 2:
                    l.Rect(x0 + 6, eyeY - 1, 4, a == 1 ? 4 : 3, line, Tone.Mid);
                    l.Rect(x0 + 7, eyeY, 2, a == 1 ? 2 : 1, 0);
                    l.Row(eyeY, x0 + 3, x0 + 5, line, Tone.Mid);
                    break;
                case 3:
                    l.Set(x0 + 6, eyeY + 2, freckle, Tone.Dark);
                    l.Set(x0 + 8, eyeY + 3, freckle, Tone.Dark);
                    break;
                case 6:
                    l.Rect(x0 + 6, eyeY, 3, 2, line, Tone.Mid);
                    l.Row(eyeY - 2, x0 + 3, x0 + 6, line, Tone.Mid);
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
        int x0 = s.HeadX;
        int y = s.HeadY + 3;

        if (s.View == Facing.Side)
        {
            l.Row(y, x0, x0 + 9, band);
        }
        else
        {
            l.Row(y, x0 - 1, x0 + 12, band);
        }

        return l;
    }

    /// <summary>Paints the scarf around the neck, over the torso and under the chin.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null when there is no scarf.</returns>
    public Layer? Neckwear(Scene s)
    {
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
}
