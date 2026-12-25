namespace Markwardt.TownSim;

/// <summary>Paints the head: the skull drawn row by row in its shape, its shading and any smile or open mouth, and the eyes and eyebrows over whatever hair hangs near them.</summary>
internal sealed class FacePainter
{
    /// <summary>Paints the head and the face below the eyes for the scene's view.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The head layer.</returns>
    public Layer Head(Scene s)
    {
        Layer l = new(16, 32, CharacterStrip.Margin);
        int skin = l.Register(s.Palette.Skin);
        l.Stamp(s.View == Facing.Side ? s.Head.Side : s.Head.Front, s.HeadX, s.HeadY + s.Head.Top, _ => (skin, Tone.Mid));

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
            for (int row = s.Rig.HeadRows - 2; row < s.Rig.HeadRows; row++)
            {
                (int left, int right) = s.Head.Span(s.View, row);
                l.Row(s.HeadY + row, s.HeadX + left, s.HeadX + right, skin, Tone.Dark);
            }
        }

        return l;
    }

    /// <summary>Paints the eyes and eyebrows, which are put on after the hair so that no fringe ever cuts into them.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The layer, or null from behind.</returns>
    public Layer? Eyes(Scene s)
    {
        if (s.View == Facing.Back)
        {
            return null;
        }

        Layer l = new(16, 32, CharacterStrip.Margin);
        int eyeY = s.HeadY + s.Rig.EyeRow;
        int brow = l.Register(Ramp.Flat(s.Palette.Brow));

        bool front = s.View == Facing.Front;
        EyeCover covered = s.Covered;
        // From the front the wearer's left eye is on the right of the picture; in profile facing right shows their right eye and facing left their left.
        bool hideScreenLeft = front && covered == EyeCover.Right;
        bool hideScreenRight = front && covered == EyeCover.Left;
        bool hideSide = !front && (s.Turned ? covered == EyeCover.Left : covered == EyeCover.Right);

        foreach ((int x, int y) in s.Brows)
        {
            if (!(front ? (x - s.HeadX <= 6 ? hideScreenLeft : hideScreenRight) : hideSide))
            {
                l.Set(x, y, brow, Tone.Mid);
            }
        }

        if (front)
        {
            if (!hideScreenLeft)
            {
                Eye(l, s, 5 + s.HeadX, eyeY, 5 + s.HeadX);
            }

            if (!hideScreenRight)
            {
                Eye(l, s, 9 + s.HeadX, eyeY, 10 + s.HeadX);
            }
        }
        else if (!hideSide)
        {
            Eye(l, s, 8 + s.HeadX, eyeY, 8 + s.HeadX);
        }

        return l;
    }

    /// <summary>Gets the colour of the lines on a face: the figure's dark, or the skin's own outline where that is darker still, and on the deepest skins, where no line is dark enough to be seen, a pale tone of the skin instead.</summary>
    /// <param name="s">The scene.</param>
    /// <returns>The colour.</returns>
    public Rgba Line(Scene s)
        => Readable(s, Rgba.Mix(s.Palette.Skin.Light, Rgba.Parse("ffe0c0"), 0.3f), s.Palette.Skin.Line.Luma < Ramp.Outline.Luma ? s.Palette.Skin.Line : Ramp.Outline);

    // The first of the dark colours that is far enough below the skin to read on it at one to one, or the pale one where none is.
    private Rgba Readable(Scene s, Rgba pale, params Rgba[] darks)
    {
        foreach (Rgba dark in darks)
        {
            if (s.Palette.Skin.Mid.Luma - dark.Luma >= 55f)
            {
                return dark;
            }
        }

        return pale;
    }

    private void Front(Layer l, Scene s, int skin)
    {
        int y0 = s.HeadY;
        int flank = l.Register(Ramp.Flat(Rgba.Mix(s.Palette.Skin.Mid, s.Palette.Skin.Dark, 0.55f)) with { Line = s.Palette.Skin.Line });

        // The sides of the face turn away from the light from the brow down, which keeps it from reading as broad as the skull.
        for (int row = s.Rig.EyeRow - 1; row < s.Rig.HeadRows; row++)
        {
            (int left, int right) = s.Head.Span(s.View, row);
            l.Set(left + s.HeadX, y0 + row, flank);
            l.Set(right + s.HeadX, y0 + row, flank);
        }

        Mouth(l, s, 7 + s.HeadX, y0 + s.Rig.MouthRow);
    }

    private void Side(Layer l, Scene s, int skin)
    {
        int x0 = s.HeadX;
        int y0 = s.HeadY;
        int eyeY = y0 + s.Rig.EyeRow;
        l.Set(x0 + 6, eyeY, skin, Tone.Dark);
        l.Set(x0 + 6, eyeY + 1, skin, Tone.Dark);

        Mouth(l, s, x0 + 8, y0 + s.Rig.MouthRow);
    }

    // An eye is a box of two by two: a column of white on the given side and a column of the eye's color beside it.
    private void Eye(Layer l, Scene s, int x, int y, int white)
    {
        int line = l.Register(Ramp.Flat(Line(s)));
        int iris = l.Register(s.Palette.Eye);
        int sclera = l.Register(Ramp.Flat(Rgba.Parse("ffffff")));
        int pupil = white == x ? x + 1 : x;

        switch (s.Pose.Eyes)
        {
            case EyeState.Closed:
                l.Row(y + 1, x, x + 1, line, Tone.Mid);
                break;
            case EyeState.Happy:
                l.Set(white, y + 1, line, Tone.Mid);
                l.Set(pupil, y, line, Tone.Mid);
                break;
            case EyeState.Dazed:
                Cross(l, line, pupil, y - 1);
                break;
            default:
                l.Column(white, y, y + 1, sclera, Tone.Mid);
                l.Column(pupil, y, y + 1, iris, s.Palette.Skin.Mid.Luma < 90f ? Tone.Light : Tone.Mid);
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

    // A mouth is a deep red on fair skin and a deeper one on brown; on the deepest skins, which would swallow either, it is a rose lighter than the skin.
    private void Mouth(Layer l, Scene s, int x, int y)
    {
        Rgba rose = Rgba.Mix(s.Palette.Skin.Light, Rgba.Parse("f08088"), 0.6f);
        Rgba deep = Rgba.Parse("451424");

        switch (s.Pose.Mouth)
        {
            case MouthState.Open:
                l.Rect(x, y - 1, 2, 2, l.Register(Ramp.Flat(Readable(s, rose, Rgba.Parse("6c2434"), deep))), Tone.Mid);
                break;
            case MouthState.Smile:
                l.Row(y, x, x + 1, l.Register(Ramp.Flat(Readable(s, rose, s.Palette.Lip.Dark, deep))), Tone.Mid);
                break;
        }
    }
}
