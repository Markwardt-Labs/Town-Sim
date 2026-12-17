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

    /// <summary>Gets the width of each torso row seen from the front, from the neck down; every width is even.</summary>
    public required IReadOnlyList<int> Front { get; init; }

    /// <summary>Gets the first column and width of each torso row in profile, facing right, from the neck down.</summary>
    public required IReadOnlyList<(int Left, int Width)> Profile { get; init; }

    /// <summary>Gets the width of an arm.</summary>
    public int ArmW { get; init; } = 2;

    /// <summary>Gets the width of a leg.</summary>
    public required int LegW { get; init; }

    /// <summary>Gets a value indicating whether the body has a bust.</summary>
    public bool Bust { get; init; }

    /// <summary>Gets a value indicating whether a hanging hand turns out a pixel from its arm, seen from the front or behind.</summary>
    public bool HandsOut { get; init; }

    /// <summary>Gets a value indicating whether the arms are drawn a pixel wide below the shoulder, as a narrow body's are, seen from the front or behind.</summary>
    public bool Slim { get; init; }

    /// <summary>Gets how many rows shorter the torso is in profile than from the front, which the legs gain.</summary>
    public int ProfileRise { get; init; } = 2;

    /// <summary>Gets the length of an arm from shoulder to hand.</summary>
    public required float ArmLength { get; init; }

    /// <summary>Gets a value indicating whether this is a child's body.</summary>
    public required bool Child { get; init; }

    /// <summary>Gets the outline of the head.</summary>
    public required HeadShape Head { get; init; }

    /// <summary>Gets the row of the top of the eyes relative to the top of the head.</summary>
    public int EyeRow { get; init; } = 6;

    /// <summary>Gets the row of the mouth relative to the top of the head.</summary>
    public int MouthRow { get; init; } = 8;

    /// <summary>Gets the number of torso rows seen from the front, which also sets the length of the arms.</summary>
    public int TorsoRows => HipY - ShoulderY + 1;

    /// <summary>Measures the body an appearance has.</summary>
    /// <param name="a">The appearance.</param>
    /// <returns>The measurements.</returns>
    public static Rig For(Appearance a)
        => (a.Child ? Small(a.Body) : Grown(a.Body)) with { HandsOut = a.Body == BodyType.Feminine, Slim = a.Body == BodyType.Feminine && !a.Child };

    /// <summary>Gets the width of a torso row seen from the front.</summary>
    /// <param name="row">The row, 0 at the neck.</param>
    /// <returns>The width in pixels.</returns>
    public int Width(int row)
        => Front[Math.Clamp(row, 0, Front.Count - 1)];

    /// <summary>Gets where a torso row is in profile, before any lean.</summary>
    /// <param name="row">The row, 0 at the neck.</param>
    /// <returns>The first column and the width in pixels.</returns>
    public (int Left, int Width) Depth(int row)
        => Profile[Math.Clamp(row, 0, Profile.Count - 1)];

    // A masculine body tapers from broad shoulders; a feminine one keeps its shoulders narrow, has a bust that stands forward in profile and stands a row shorter in the legs.
    private static Rig Grown(BodyType body)
        => body switch
        {
            BodyType.Feminine => Make(HeadShape.Soft, [4, 6, 6, 6, 4, 4, 6, 6, 6], [(5, 5), (5, 5), (5, 6), (5, 6), (5, 4), (5, 5), (5, 5), (5, 5), (5, 5)]) with { Bust = true, HeadTop = 6, ShoulderY = 15, HipY = 23, ProfileRise = 1 },
            _ => Make(HeadShape.Round, [6, 8, 8, 8, 6, 6, 6, 6, 6], Even(5, 9)) with { HipY = 21, ProfileRise = 1 },
        };

    // Every child is built alike, apart from the head they take after.
    private static Rig Small(BodyType body)
        => Make(Grown(body).Head, [4, 6, 6, 6, 6, 6], Even(5, 6)) with { HeadTop = 9, ShoulderY = 18, HipY = 23, ArmLength = 4f, ProfileRise = 1, Child = true };

    private static IReadOnlyList<(int Left, int Width)> Even(int width, int rows)
        => [.. Enumerable.Repeat((7 - (width / 2), width), rows)];

    private static Rig Make(HeadShape head, IReadOnlyList<int> front, IReadOnlyList<(int Left, int Width)> profile)
        => new() { Head = head, HeadTop = 4, HeadRows = 9, ShoulderY = 13, HipY = 22, Front = front, Profile = profile, LegW = 2, ArmLength = 6f, Child = false };
}
