namespace Markwardt.TownSim;

/// <summary>Paints the head: the skull's shape, eyes, brows and mouth, which are what make the three genders read differently. The skull is drawn on a roomier grid and closed up (see <see cref="Scene.Compact" />) to the small head the figures have, and the face is then drawn directly on that.</summary>
internal sealed class FacePainter
{
    /// <summary>Paints the head and face for the scene's view.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The head layer.</returns>
    public Layer Head(Scene s)
    {
        Palette p = s.Palette;
        Layer l = new(16, 32) { Edge = p.Skin.Line };
        int skin = l.Register(p.Skin);
        int rows = s.Rig.DesignRows;
        bool side = s.View == Facing.Side;

        for (int i = 0; i < rows; i++)
        {
            int w = side ? s.HeadWidth(i) - 2 : s.HeadWidth(i);
            int left = s.HeadX + (((side ? 10 : 12) - w) / 2);
            l.Row(s.HeadY + i, left, left + w - 1, skin);
        }

        l = s.Compact(l);

        if (s.View == Facing.Front)
        {
            Front(l, s);
        }
        else if (side)
        {
            Side(l, s);
        }

        return l;
    }

    private void Front(Layer l, Scene s)
    {
        int x0 = s.HeadX;
        int y0 = s.HeadY;
        int eyeY = y0 + s.Rig.EyeRow;
        Eye(l, s, x0 + 3, eyeY, true);
        Eye(l, s, x0 + 7, eyeY, false);
        Brows(l, s, x0, eyeY);
        Nose(l, s, x0 + 6, y0 + s.Rig.MouthRow - 1);
        Mouth(l, s, x0 + 5, y0 + s.Rig.MouthRow);
    }

    private void Side(Layer l, Scene s)
    {
        int x0 = s.HeadX;
        int y0 = s.HeadY;
        int eyeY = y0 + s.Rig.EyeRow;
        int skin = l.Register(s.Palette.Skin);
        l.Set(x0 + 9, eyeY + 1, skin, Tone.Light);
        l.Set(x0 + 4, eyeY, skin, Tone.Dark);
        l.Set(x0 + 4, eyeY + 1, skin, Tone.Dark);
        EyeSide(l, s, x0 + 6, eyeY);

        if (s.Gender == Gender.Masculine)
        {
            l.Row(eyeY - 1, x0 + 6, x0 + 8, l.Register(s.Palette.Hair), Tone.Dark);
        }
        else if (s.Gender == Gender.Feminine)
        {
            l.Set(x0 + 8, eyeY - 1, l.Register(Ramp.Flat(Ramp.Outline)), Tone.Mid);
        }

        MouthSide(l, s, x0 + 7, y0 + s.Rig.MouthRow);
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
                l.Set(inner, y + 1, iris, Deep(s) ? Tone.Light : Tone.Mid);
                l.Set(outer, y + 1, shine, Tone.Mid);
                l.Set(outer, y + 2, iris, Deep(s) ? Tone.Light : Tone.Mid);
                l.Set(inner, y + 2, iris, Tone.Dark);

                if (s.Gender == Gender.Feminine)
                {
                    l.Set(outer, y - 1, line, Tone.Mid);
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
        int shine = l.Register(Ramp.Flat(Rgba.Parse("fff6e8")));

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
                l.Set(x, y, shine, Tone.Mid);
                l.Set(x + 1, y, iris, Tone.Dark);
                l.Set(x, y + 1, iris, Tone.Mid);
                l.Set(x + 1, y + 1, iris, Tone.Mid);
                break;
        }
    }

    private void Brows(Layer l, Scene s, int x0, int eyeY)
    {
        if (s.Gender != Gender.Masculine)
        {
            return;
        }

        int brow = l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Hair.Mid, s.Palette.Skin.Mid, Deep(s) ? 0.15f : 0.3f)));
        l.Set(x0 + 4, eyeY - 1, brow);
        l.Set(x0 + 7, eyeY - 1, brow);
    }

    private void Nose(Layer l, Scene s, int x, int y)
    {
        l.Set(x, y, l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Skin.Mid, s.Palette.Skin.Dark, 0.45f))));
    }

    private void Mouth(Layer l, Scene s, int x, int y)
    {
        int lip = l.Register(s.Palette.Lip);
        int dark = l.Register(Ramp.Flat(Rgba.Parse("6c2434")));

        switch (s.Pose.Mouth)
        {
            case MouthState.Open:
                l.Rect(x, y - 1, 2, 2, dark, Tone.Mid);
                break;
            case MouthState.Smile:
                l.Row(y, x, x + 1, lip, Tone.Dark);
                break;
            default:
                l.Row(y, x, x + 1, l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Skin.Mid, s.Palette.Skin.Dark, 0.6f))));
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
                l.Rect(x, y - 1, 2, 2, dark, Tone.Mid);
                break;
            case MouthState.Smile:
                l.Row(y, x, x + 1, lip, Tone.Dark);
                break;
        }
    }
}
