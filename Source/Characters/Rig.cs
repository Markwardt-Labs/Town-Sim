namespace Markwardt.TownSim;

/// <summary>The measurements of a body in the 16 by 32 cell: where the head, shoulders, hips and feet are, and how wide each part is.</summary>
internal sealed record Rig
{
    /// <summary>Gets the first row of the skull; hair may rise a row or two above it.</summary>
    public required int HeadTop { get; init; }

    /// <summary>Gets the number of rows of the head, from the crown of the skull to the chin.</summary>
    public required int HeadRows { get; init; }

    /// <summary>Gets the first row of the torso, which is the neck.</summary>
    public required int ShoulderY { get; init; }

    /// <summary>Gets the last row of the torso, which is the pelvis.</summary>
    public required int HipY { get; init; }

    /// <summary>Gets the last row of the feet; the line under them takes the row below.</summary>
    public int FootY { get; init; } = 29;

    /// <summary>Gets the width of the torso seen from the front.</summary>
    public required int TorsoW { get; init; }

    /// <summary>Gets the width of an arm.</summary>
    public int ArmW { get; init; } = 2;

    /// <summary>Gets the width of a leg.</summary>
    public required int LegW { get; init; }

    /// <summary>Gets the width of the torso in profile.</summary>
    public required int SideW { get; init; }

    /// <summary>Gets the length of an arm from shoulder to hand.</summary>
    public required float ArmLength { get; init; }

    /// <summary>Gets a value indicating whether this is a child's body.</summary>
    public required bool Child { get; init; }

    /// <summary>Gets the row of the top of the irises relative to the top of the head.</summary>
    public int EyeRow { get; init; } = 4;

    /// <summary>Gets the row of the mouth relative to the top of the head.</summary>
    public int MouthRow { get; init; } = 7;

    /// <summary>Gets the number of torso rows.</summary>
    public int TorsoRows => HipY - ShoulderY + 1;

    /// <summary>Measures the body an appearance has.</summary>
    /// <param name="a">The appearance.</param>
    /// <returns>The measurements.</returns>
    public static Rig For(Appearance a)
    {
        int build = (int)a.Build;
        int torso = 6 + (build * 2);
        int leg = build == 2 ? 3 : 2;
        int side = 6 + build;

        return a.Child
            ? new Rig { HeadTop = 9, HeadRows = 9, ShoulderY = 18, HipY = 23, TorsoW = Math.Max(6, torso - 2), LegW = 2, SideW = side - 1, ArmLength = 4f, Child = true }
            : new Rig { HeadTop = 4, HeadRows = 9, ShoulderY = 13, HipY = 21, TorsoW = torso, LegW = leg, SideW = side, ArmLength = 6f, Child = false };
    }

    /// <summary>Gets the width of a torso row seen from the front: the shoulders slope in at the neck, and a feminine body is narrower at the waist than at the shoulders and hips.</summary>
    /// <param name="gender">The gender.</param>
    /// <param name="row">The row, 0 at the neck.</param>
    /// <returns>The width in pixels, always even.</returns>
    public int Width(Gender gender, int row)
    {
        int delta = row == 0 ? -2 : gender == Gender.Feminine && row >= TorsoRows / 3 && row < TorsoRows - 3 ? -2 : 0;

        return Math.Clamp(TorsoW + delta, 4, 12);
    }
}
