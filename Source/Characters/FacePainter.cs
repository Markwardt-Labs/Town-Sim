namespace Markwardt.TownSim;

/// <summary>Paints the head: a round skull drawn row by row, the brows, nose and mouth on it, and the eyes over whatever hair hangs near them, which with the shape of the jaw are what make the three genders read differently.</summary>
internal sealed class FacePainter
{
    private readonly string[] front =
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
    ];

    private readonly string[] side =
    [
        ".....mmmmmm.....",
        "....mmmmmmmm....",
        "....mmmmmmmm....",
        "....mmmmmmmm....",
        "....mmmmmmmm....",
        "....mmmmmmmmm...",
        "....mmmmmmmm....",
        ".....mmmmmmm....",
        "......mmmm......",
    ];

    /// <summary>Paints the head and the face below the eyes for the scene's view.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The head layer.</returns>
    public Layer Head(Scene s)
    {
        Layer l = new(16, 32);
        int skin = l.Register(s.Palette.Skin);
        string[] rows = [.. s.View == Facing.Side ? side : front];

        if (s.View != Facing.Side && s.Gender == Gender.Feminine)
        {
            rows[^1] = "......mmmm......";
        }
        else if (s.View != Facing.Side && s.Gender == Gender.Masculine)
        {
            rows[^1] = "....mmmmmmmm....";
        }

        l.Stamp(rows, s.HeadX, s.HeadY, _ => (skin, Tone.Mid));

        if (s.View == Facing.Front)
        {
            Front(l, s, skin);
        }
        else if (s.View == Facing.Side)
        {
            Side(l, s, skin);
        }
        else
        {
            // The nape is in shade, which gives a shaved head its roundness from behind.
            l.Row(s.HeadY + s.Rig.HeadRows - 2, s.HeadX + 4, s.HeadX + 11, skin, Tone.Dark);
            l.Row(s.HeadY + s.Rig.HeadRows - 1, s.HeadX + 5, s.HeadX + 10, skin, Tone.Dark);
        }

        return l;
    }

    /// <summary>Paints the eyes and lashes, which are put on after the hair so that no fringe ever cuts into them.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null from behind.</returns>
    public Layer? Eyes(Scene s)
    {
        if (s.View == Facing.Back)
        {
            return null;
        }

        Layer l = new(16, 32);
        int eyeY = s.HeadY + s.Rig.EyeRow;

        if (s.View == Facing.Front)
        {
            Eye(l, s, 5 + s.HeadX, eyeY, true);
            Eye(l, s, 9 + s.HeadX, eyeY, false);

            return l;
        }

        int x = s.HeadX + 9;
        int line = l.Register(Ramp.Flat(Line(s)));

        switch (s.Pose.Eyes)
        {
            case EyeState.Closed:
                l.Row(eyeY + 1, x, x + 1, line, Tone.Mid);
                break;
            case EyeState.Happy:
                l.Set(x, eyeY + 1, line, Tone.Mid);
                l.Set(x + 1, eyeY, line, Tone.Mid);
                break;
            case EyeState.Dazed:
                Cross(l, line, x, eyeY - 1);
                break;
            default:
                l.Set(x, eyeY, l.Register(Ramp.Flat(Rgba.Parse("fff6e8"))), Tone.Mid);
                l.Set(x + 1, eyeY, line, Tone.Mid);
                l.Set(x + 1, eyeY + 1, l.Register(s.Palette.Eye), Tone.Mid);
                break;
        }

        if (s.Gender == Gender.Feminine)
        {
            l.Set(x + 2, eyeY - 1, line, Tone.Mid);
        }

        return l;
    }

    /// <summary>Gets the colour of the lines on a face: the figure's dark, or the skin's own outline where that is darker still.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The colour.</returns>
    public Rgba Line(Scene s)
        => s.Palette.Skin.Line.Luma < Ramp.Outline.Luma ? s.Palette.Skin.Line : Ramp.Outline;

    private void Front(Layer l, Scene s, int skin)
    {
        int y0 = s.HeadY;
        Brows(l, s, y0 + s.Rig.EyeRow - 1);
        int shade = l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Skin.Mid, s.Palette.Skin.Dark, 0.7f)));
        l.Set(8 + s.HeadX, y0 + s.Rig.MouthRow - 1, shade);
        l.Set(4 + s.HeadX, y0 + s.Rig.HeadRows - 2, skin, Tone.Dark);
        l.Set(11 + s.HeadX, y0 + s.Rig.HeadRows - 2, skin, Tone.Dark);

        if (s.Gender == Gender.Feminine)
        {
            int blush = l.Register(s.Palette.Blush);
            l.Set(4 + s.HeadX, y0 + s.Rig.MouthRow - 1, blush, Tone.Mid);
            l.Set(11 + s.HeadX, y0 + s.Rig.MouthRow - 1, blush, Tone.Mid);
        }

        Mouth(l, s, 7 + s.HeadX, y0 + s.Rig.MouthRow, shade);
    }

    private void Side(Layer l, Scene s, int skin)
    {
        int x0 = s.HeadX;
        int y0 = s.HeadY;
        int eyeY = y0 + s.Rig.EyeRow;
        l.Set(x0 + 6, eyeY, skin, Tone.Dark);
        l.Set(x0 + 6, eyeY + 1, skin, Tone.Dark);
        l.Set(x0 + 12, eyeY + 1, skin, Tone.Light);

        if (s.Gender == Gender.Masculine)
        {
            l.Row(eyeY - 1, x0 + 9, x0 + 10, BrowInk(l, s), Tone.Mid);
        }

        int shade = l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Skin.Mid, s.Palette.Skin.Dark, 0.7f)));
        Mouth(l, s, x0 + 9, y0 + s.Rig.MouthRow, shade);
    }

    private void Eye(Layer l, Scene s, int x, int y, bool leftSide)
    {
        int line = l.Register(Ramp.Flat(Line(s)));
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
                Cross(l, line, inner, y - 1);
                break;
            default:
                l.Set(inner, y, line, Tone.Mid);
                l.Set(outer, y, shine, Tone.Mid);
                l.Set(inner, y + 1, iris, s.Palette.Skin.Mid.Luma < 90f ? Tone.Light : Tone.Mid);

                if (s.Gender == Gender.Feminine)
                {
                    l.Set(outer, y - 1, line, Tone.Mid);
                }

                break;
        }
    }

    private static void Cross(Layer l, int line, int cx, int y)
    {
        l.Set(cx - 1, y, line, Tone.Mid);
        l.Set(cx + 1, y, line, Tone.Mid);
        l.Set(cx, y + 1, line, Tone.Mid);
        l.Set(cx - 1, y + 2, line, Tone.Mid);
        l.Set(cx + 1, y + 2, line, Tone.Mid);
    }

    private int BrowInk(Layer l, Scene s)
        => l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Hair.Mid, s.Palette.Skin.Mid, s.Palette.Skin.Mid.Luma < 90f ? 0.15f : 0.3f)));

    private void Brows(Layer l, Scene s, int y)
    {
        if (s.Gender != Gender.Masculine)
        {
            return;
        }

        int brow = BrowInk(l, s);
        l.Set(6 + s.HeadX, y, brow);
        l.Set(9 + s.HeadX, y, brow);
    }

    private void Mouth(Layer l, Scene s, int x, int y, int shade)
    {
        int dark = l.Register(Ramp.Flat(Rgba.Parse("6c2434")));

        switch (s.Pose.Mouth)
        {
            case MouthState.Open:
                l.Rect(x, y - 1, 2, 2, dark, Tone.Mid);
                break;
            case MouthState.Smile:
                l.Row(y, x, x + 1, l.Register(s.Palette.Lip), Tone.Dark);
                break;
            default:
                l.Row(y, x, x + 1, shade);
                break;
        }
    }
}
