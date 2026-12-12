namespace Markwardt.TownSim;

/// <summary>Everything the part painters need to know about one frame of one view: the body's measurements, the colours, the pose, and where the pose puts the head, torso and hips on the canvas.</summary>
internal sealed class Scene
{
    /// <summary>Builds the scene of one frame.</summary>
    /// <param name="appearance">Who is drawn.</param>
    /// <param name="rig">Their body.</param>
    /// <param name="palette">Their colours.</param>
    /// <param name="pose">The posture.</param>
    /// <param name="view">The view.</param>
    public Scene(Appearance appearance, Rig rig, Palette palette, Pose pose, Facing view)
    {
        Appearance = appearance;
        Rig = rig;
        Palette = palette;
        Pose = pose;
        View = view;
        Crouch = (int)MathF.Round(pose.Crouch);
        float depth = view switch { Facing.Front => 0.5f, Facing.Back => -0.5f, _ => 0f };
        Dy = Crouch + (int)MathF.Round(depth * pose.Lean);
        TorsoTop = rig.ShoulderY + Dy;
        HipRow = rig.HipY + Crouch;
        Lean = view == Facing.Side ? (int)MathF.Round(pose.Lean) : 0;
        HeadShift = view == Facing.Side ? Math.Clamp((int)MathF.Round(pose.Lean + pose.HeadF), -2, 2) : 0;
        HeadY = rig.HeadTop + Dy - (int)MathF.Round(pose.HeadU);
        HeadX = (view == Facing.Side ? 3 : 2) + HeadShift;
    }

    /// <summary>Gets who is drawn.</summary>
    public Appearance Appearance { get; }

    /// <summary>Gets their body.</summary>
    public Rig Rig { get; }

    /// <summary>Gets their colours.</summary>
    public Palette Palette { get; }

    /// <summary>Gets the posture.</summary>
    public Pose Pose { get; }

    /// <summary>Gets the view.</summary>
    public Facing View { get; }

    /// <summary>Gets how many rows the hips are lowered.</summary>
    public int Crouch { get; }

    /// <summary>Gets how many rows everything above the hips is lowered.</summary>
    public int Dy { get; }

    /// <summary>Gets the first row of the torso.</summary>
    public int TorsoTop { get; }

    /// <summary>Gets the last row of the torso.</summary>
    public int HipRow { get; }

    /// <summary>Gets how far the top of the torso leans forward in profile, in pixels.</summary>
    public int Lean { get; }

    /// <summary>Gets how far the head is shifted forward in profile.</summary>
    public int HeadShift { get; }

    /// <summary>Gets the left column of the head: 12 pixels wide from the front and back, 10 in profile.</summary>
    public int HeadX { get; }

    /// <summary>Gets the top row of the head.</summary>
    public int HeadY { get; }

    /// <summary>Gets the gender being drawn.</summary>
    public Gender Gender => Appearance.Gender;

    /// <summary>Gets how far a torso row is shifted forward in profile by the lean.</summary>
    /// <param name="row">The row, 0 at the top of the torso.</param>
    /// <returns>The shift in pixels.</returns>
    public int Shear(int row)
        => Rig.TorsoRows <= 1 ? 0 : (int)MathF.Round(Lean * (Rig.TorsoRows - 1 - row) / (float)(Rig.TorsoRows - 1));

    /// <summary>Gets how wide the head is on one of its rows seen from the front or back: round at the crown and chin, and shaped at the jaw by gender, which are what make the faces differ.</summary>
    /// <param name="row">The row, 0 at the top of the head.</param>
    /// <returns>The width in pixels, up to 12; seen in profile the head is two narrower.</returns>
    public int HeadWidth(int row)
    {
        int rows = Rig.DesignRows;

        if (Gender == Gender.Feminine && row == rows - 1)
        {
            return 8;
        }

        if (Gender == Gender.Masculine && row == rows - 1)
        {
            return 12;
        }

        return row <= 1 || row == rows - 1 ? 10 : 12;
    }

    /// <summary>Closes up a part of the head drawn on the roomy design grid so that it fits the compact head: four columns of it (two in the middle, between the eyes, where a head is the same across, and one beside each on the outside) and three rows are taken out.</summary>
    /// <param name="layer">The part, drawn with the head's design measurements.</param>
    /// <param name="margin">How many columns further right than the cell's own the part's design is drawn, which gives a wide layer room for hair that reaches past the head; the result is always the cell's width.</param>
    /// <returns>The same part on the compact head, or null when there was none.</returns>
    [return: NotNullIfNotNull(nameof(layer))]
    public Layer? Compact(Layer? layer, int margin = 0)
    {
        int x = HeadX + margin;

        return layer?.Collapse(View == Facing.Side ? [x + 2, x + 3, x + 6] : [x + 2, x + 5, x + 6, x + 9], [.. Rig.DropRows.Select(row => HeadY + row)], 2 - margin, 16);
    }

    /// <summary>Gets the left column of a torso row, and its width.</summary>
    /// <param name="row">The row, 0 at the top of the torso.</param>
    /// <returns>The first column and the width in pixels.</returns>
    public (int X, int Width) TorsoSpan(int row)
    {
        if (View == Facing.Side)
        {
            int w = Rig.SideW + (Gender == Gender.Feminine && row is >= 1 and <= 3 ? 1 : 0);

            return (8 - (Rig.SideW / 2) - 1 + Shear(row), w);
        }

        int width = Rig.Width(Gender, row);

        return (8 - (width / 2), width);
    }
}
