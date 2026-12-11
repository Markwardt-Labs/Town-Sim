namespace Markwardt.TownSim;

/// <summary>Paints the head: the skull's shape, ears, eyes, brows, mouth and cheeks, which are what make the three genders read differently.</summary>
internal sealed class FacePainter
{
    /// <summary>Paints the head and face for the scene's view.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The head layer.</returns>
    public Layer Head(Scene s)
    {
        Layer l = new(16, 32);
        Palette p = s.Palette;
        int skin = l.Register(p.Skin);
        int rows = s.Rig.HeadRows;
        bool side = s.View == Facing.Side;

        for (int i = 0; i < rows; i++)
        {
            int w = side ? s.HeadWidth(i) - 2 : s.HeadWidth(i);
            int left = s.HeadX + (((side ? 10 : 12) - w) / 2);
            l.Row(s.HeadY + i, left, left + w - 1, skin);
        }

        if (s.View == Facing.Front)
        {
            Front(l, s);
        }
        else if (side)
        {
            Side(l, s);
        }
        else
        {
            Ears(l, s, skin);
        }

        return l;
    }

    private static void Ears(Layer l, Scene s, int skin)
    {
        int y = s.HeadY + s.Rig.EyeRow + 1;
        l.Set(s.HeadX - 1, y, skin, Tone.Dark);
        l.Set(s.HeadX - 1, y + 1, skin, Tone.Dark);
        l.Set(s.HeadX + 12, y, skin, Tone.Dark);
        l.Set(s.HeadX + 12, y + 1, skin, Tone.Dark);
    }

    private void Front(Layer l, Scene s)
    {
        Palette p = s.Palette;
        int x0 = s.HeadX;
        int y0 = s.HeadY;
        int eyeY = y0 + s.Rig.EyeRow;
        int skin = l.Register(p.Skin);
        Ears(l, s, skin);
        int blush = l.Register(p.Blush);
        l.Set(x0 + 1, eyeY + 2, blush, Tone.Light);
        l.Set(x0 + 10, eyeY + 2, blush, Tone.Light);
        Eye(l, s, x0 + 2, eyeY, true);
        Eye(l, s, x0 + 8, eyeY, false);
        Brows(l, s, x0, eyeY);
        Mouth(l, s, x0 + 4, y0 + s.Rig.MouthRow);

        if (s.Gender == Gender.Masculine)
        {
            l.Set(x0 + 6, eyeY + 2, skin, Tone.Dark);
        }
    }

    private void Side(Layer l, Scene s)
    {
        Palette p = s.Palette;
        int x0 = s.HeadX;
        int y0 = s.HeadY;
        int eyeY = y0 + s.Rig.EyeRow;
        int skin = l.Register(p.Skin);
        l.Set(x0 + 10, y0 + 7, skin, Tone.Light);
        l.Set(x0 + 10, y0 + 8, skin, Tone.Mid);

        if (s.Gender == Gender.Masculine)
        {
            l.Set(x0 + 10, y0 + 6, skin, Tone.Mid);
        }

        l.Set(x0 + 4, eyeY + 1, skin, Tone.Dark);
        l.Set(x0 + 4, eyeY + 2, skin, Tone.Dark);
        int blush = l.Register(p.Blush);
        l.Set(x0 + 7, eyeY + 2, blush, Tone.Light);
        EyeSide(l, s, x0 + 7, eyeY);

        if (s.Gender == Gender.Masculine)
        {
            int hair = l.Register(p.Hair);
            l.Row(eyeY - 1, x0 + 6, x0 + 8, hair, Tone.Dark);
        }
        else if (s.Gender == Gender.Feminine)
        {
            l.Set(x0 + 8, eyeY - 1, l.Register(Ramp.Flat(Ramp.Outline)), Tone.Mid);
        }

        MouthSide(l, s, x0 + 8, y0 + s.Rig.MouthRow);
    }

    private void Eye(Layer l, Scene s, int x, int y, bool leftSide)
    {
        int line = l.Register(Ramp.Flat(Ramp.Outline));
        int iris = l.Register(s.Palette.Eye);
        int shine = l.Register(Ramp.Flat(Rgba.Parse("fff6e8")));
        int inner = leftSide ? x + 1 : x;
        int outer = leftSide ? x : x + 1;

        switch (s.Pose.Eyes)
        {
            case EyeState.Closed:
                l.Row(y + 1, x, x + 1, line, Tone.Mid);
                break;
            case EyeState.Happy:
                l.Set(outer, y + 1, line, Tone.Mid);
                l.Set(inner, y, line, Tone.Mid);
                break;
            case EyeState.Dazed:
                Cross(l, line, leftSide ? x + 1 : x, y);
                break;
            default:
                l.Row(y, x, x + 1, line, Tone.Mid);
                l.Set(outer, y + 1, iris, Deep(s) ? Tone.Light : Tone.Mid);
                l.Set(inner, y + 1, shine, Tone.Mid);

                if (Deep(s))
                {
                    l.Set(inner, y, shine, Tone.Mid);
                }

                if (s.Gender == Gender.Feminine)
                {
                    l.Set(leftSide ? x - 1 : x + 2, y, line, Tone.Mid);
                }

                break;
        }
    }

    private static bool Deep(Scene s)
        => s.Palette.Skin.Mid.Luma < 90f;

    private static void Cross(Layer l, int line, int cx, int y)
    {
        l.Set(cx - 1, y, line, Tone.Mid);
        l.Set(cx + 1, y, line, Tone.Mid);
        l.Set(cx, y + 1, line, Tone.Mid);
        l.Set(cx - 1, y + 2, line, Tone.Mid);
        l.Set(cx + 1, y + 2, line, Tone.Mid);
    }

    private void EyeSide(Layer l, Scene s, int x, int y)
    {
        int line = l.Register(Ramp.Flat(Ramp.Outline));
        int iris = l.Register(s.Palette.Eye);

        switch (s.Pose.Eyes)
        {
            case EyeState.Closed:
                l.Row(y + 1, x, x + 1, line, Tone.Mid);
                break;
            case EyeState.Happy:
                l.Set(x, y + 1, line, Tone.Mid);
                l.Set(x + 1, y, line, Tone.Mid);
                break;
            case EyeState.Dazed:
                Cross(l, line, x, y);
                break;
            default:
                l.Set(x, y, line, Tone.Mid);
                l.Set(x + 1, y, line, Tone.Mid);
                l.Set(x, y + 1, Deep(s) ? l.Register(Ramp.Flat(Rgba.Parse("fff6e8"))) : iris, Tone.Light);
                l.Set(x + 1, y + 1, iris, Deep(s) ? Tone.Light : Tone.Mid);
                break;
        }
    }

    private void Brows(Layer l, Scene s, int x0, int eyeY)
    {
        int hair = l.Register(s.Palette.Hair);

        if (s.Gender == Gender.Masculine)
        {
            l.Row(eyeY - 1, x0 + 2, x0 + 4, hair, Deep(s) ? Tone.Light : Tone.Dark);
            l.Row(eyeY - 1, x0 + 7, x0 + 9, hair, Deep(s) ? Tone.Light : Tone.Dark);
        }
        else if (s.Gender == Gender.Neutral)
        {
            l.Row(eyeY - 1, x0 + 2, x0 + 3, hair, Deep(s) ? Tone.Light : Tone.Dark);
            l.Row(eyeY - 1, x0 + 8, x0 + 9, hair, Deep(s) ? Tone.Light : Tone.Dark);
        }
    }

    private void Mouth(Layer l, Scene s, int x, int y)
    {
        int lip = l.Register(s.Palette.Lip);
        int dark = l.Register(Ramp.Flat(Rgba.Parse("6c2434")));

        switch (s.Pose.Mouth)
        {
            case MouthState.Open:
                l.Rect(x + 1, y, 2, 2, dark, Tone.Mid);
                break;
            case MouthState.Smile:
                l.Row(y, x, x + 3, lip, Tone.Dark);
                l.Set(x - 1, y - 1, lip, Tone.Mid);
                l.Set(x + 4, y - 1, lip, Tone.Mid);
                break;
            default:
                l.Row(y, x + 1, x + 2, lip, Tone.Dark);
                break;
        }
    }

    private void MouthSide(Layer l, Scene s, int x, int y)
    {
        int lip = l.Register(s.Palette.Lip);
        int dark = l.Register(Ramp.Flat(Rgba.Parse("6c2434")));

        switch (s.Pose.Mouth)
        {
            case MouthState.Open:
                l.Rect(x + 1, y, 2, 2, dark, Tone.Mid);
                break;
            case MouthState.Smile:
                l.Row(y, x, x + 2, lip, Tone.Dark);
                l.Set(x + 2, y - 1, lip, Tone.Mid);
                break;
            default:
                l.Row(y, x + 1, x + 2, lip, Tone.Dark);
                break;
        }
    }
}
