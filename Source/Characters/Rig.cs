namespace Markwardt.TownSim;

/// <summary>The measurements of a body in the 16 by 32 cell: where the head, shoulders, hips and feet are, and how wide each part is.</summary>
internal sealed record Rig
{
    /// <summary>Gets the first row of the head.</summary>
    public required int HeadTop { get; init; }

    /// <summary>Gets the number of rows of the head.</summary>
    public required int HeadRows { get; init; }

    /// <summary>Gets the first row of the torso.</summary>
    public required int ShoulderY { get; init; }

    /// <summary>Gets the last row of the torso, which is the pelvis.</summary>
    public required int HipY { get; init; }

    /// <summary>Gets the row the feet rest on.</summary>
    public int FootY { get; init; } = 29;

    /// <summary>Gets the width of the torso seen from the front at its base.</summary>
    public required int TorsoW { get; init; }

    /// <summary>Gets the width of an arm.</summary>
    public required int ArmW { get; init; }

    /// <summary>Gets the width of a leg.</summary>
    public required int LegW { get; init; }

    /// <summary>Gets the width of the torso in profile.</summary>
    public required int SideW { get; init; }

    /// <summary>Gets the length of an arm from shoulder to hand.</summary>
    public required float ArmLength { get; init; }

    /// <summary>Gets a value indicating whether this is a child's body.</summary>
    public required bool Child { get; init; }

    /// <summary>Gets the number of rows the head is designed on before it closes up to <see cref="HeadRows" />.</summary>
    public required int DesignRows { get; init; }

    /// <summary>Gets the rows, relative to the top of the head's design, that are taken out to make it compact.</summary>
    public required IReadOnlyList<int> DropRows { get; init; }

    /// <summary>Gets the row of the eyes relative to the top of the head.</summary>
    public required int EyeRow { get; init; }

    /// <summary>Gets the row of the mouth relative to the top of the head.</summary>
    public required int MouthRow { get; init; }

    /// <summary>Gets the number of torso rows.</summary>
    public int TorsoRows => HipY - ShoulderY + 1;

    /// <summary>Measures the body an appearance has.</summary>
    /// <param name="a">The appearance.</param>
    /// <returns>The measurements.</returns>
    public static Rig For(Appearance a)
    {
        int build = (int)a.Build;
        int torso = 6 + (build * 2);
        int arm = 2;
        int leg = build == 2 ? 3 : 2;
        int side = 5 + build;

        return a.Child
            ? new Rig { HeadTop = 10, HeadRows = 9, DesignRows = 12, DropRows = [5, 6, 8], ShoulderY = 19, HipY = 25, FootY = 29, TorsoW = Math.Max(4, torso - 2), ArmW = 2, LegW = Math.Max(2, leg - 1), SideW = Math.Max(4, side - 1), ArmLength = 4f, Child = true, EyeRow = 4, MouthRow = 8 }
            : new Rig { HeadTop = 4, HeadRows = 9, DesignRows = 12, DropRows = [5, 6, 8], ShoulderY = 13, HipY = 21, FootY = 29, TorsoW = torso, ArmW = arm, LegW = leg, SideW = side, ArmLength = 5.5f, Child = false, EyeRow = 4, MouthRow = 8 };
    }

    /// <summary>Gets the width of a torso row seen from the front, shaped by gender: a narrow top over a hip that flares for feminine, broad square shoulders tapering to the waist for masculine, and a rounded shoulder for neutral.</summary>
    /// <param name="gender">The gender.</param>
    /// <param name="row">The row, 0 at the shoulders.</param>
    /// <returns>The width in pixels, always even.</returns>
    public int Width(Gender gender, int row)
    {
        int t = TorsoRows <= 1 ? 0 : row * 7 / (TorsoRows - 1);
        int delta = gender switch
        {
            Gender.Feminine => t <= 4 ? -2 : 0,
            Gender.Masculine => t is >= 1 and <= 3 ? 2 : 0,
            _ => t == 0 ? -2 : 0,
        };

        return Math.Clamp(TorsoW + delta, 4, 12);
    }
}
