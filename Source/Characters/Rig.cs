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

    /// <summary>Gets how many pixels the head is carried forward of the body, seen in profile.</summary>
    public int Stoop { get; init; }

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

    /// <summary>Gets the number of torso rows.</summary>
    public int TorsoRows => HipY - ShoulderY + 1;

    /// <summary>Measures the body an appearance has.</summary>
    /// <param name="a">The appearance.</param>
    /// <returns>The measurements.</returns>
    public static Rig For(Appearance a)
        => a.Child ? Small(a.Body) : Grown(a.Body);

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

    // The bodies differ by a row of height and a couple of pixels of width, told apart mostly by their heads and outline.
    private static Rig Grown(BodyType body)
        => body switch
        {
            BodyType.Athletic => Make(HeadShape.Square, 4, 13, [6, 8, 8, 8, 6, 6, 6, 6, 6, 6], [(5, 5), (5, 6), (5, 6), (5, 6), (5, 5), (5, 5), (5, 5), (5, 5), (5, 5), (5, 5)]),
            BodyType.Lanky => Make(HeadShape.Long, 3, 13, [4, 6, 6, 6, 6, 6, 6, 6, 6, 6], Even(5, 10)),
            BodyType.Petite => Make(HeadShape.Short, 5, 14, [4, 6, 6, 6, 6, 6, 6, 6, 6], Even(5, 9)),
            BodyType.Curvy => Make(HeadShape.Soft, 4, 13, [4, 6, 6, 6, 6, 6, 6, 6, 6, 6], [(5, 5), (5, 5), (5, 6), (5, 6), (5, 5), (5, 5), (4, 6), (4, 6), (4, 6), (5, 5)]),
            BodyType.Stout => Make(HeadShape.Square, 4, 13, [6, 8, 8, 8, 8, 8, 8, 8, 8, 8], Even(6, 10)),
            BodyType.Portly => Make(HeadShape.Soft, 4, 13, [4, 6, 6, 8, 8, 8, 8, 8, 8, 8], [(5, 5), (5, 6), (5, 6), (5, 7), (5, 7), (5, 7), (5, 7), (5, 7), (5, 6), (5, 6)]),
            BodyType.Elder => Make(HeadShape.Aged, 5, 14, [4, 6, 6, 6, 6, 6, 6, 6, 6], [(5, 5), (4, 6), (4, 6), (4, 6), (5, 5), (5, 5), (5, 5), (5, 5), (5, 5)]) with { Stoop = 1 },
            _ => Make(HeadShape.Round, 4, 13, [4, 6, 6, 6, 6, 6, 6, 6, 6, 6], Even(5, 10)),
        };

    // Every child is built alike, apart from the head they take after and a sturdier chest on those who will be sturdy.
    private static Rig Small(BodyType body)
    {
        bool sturdy = body is BodyType.Stout or BodyType.Portly;
        int chest = sturdy ? 8 : 6;

        return Make(Grown(body).Head, 9, 18, [chest - 2, chest, chest, chest, chest, chest], Even(sturdy ? 6 : 5, 6)) with { HipY = 23, ArmLength = 4f, Child = true };
    }

    private static IReadOnlyList<(int Left, int Width)> Even(int width, int rows)
        => [.. Enumerable.Repeat((7 - (width / 2), width), rows)];

    private static Rig Make(HeadShape head, int headTop, int shoulderY, IReadOnlyList<int> front, IReadOnlyList<(int Left, int Width)> profile)
        => new() { Head = head, HeadTop = headTop, HeadRows = 9, ShoulderY = shoulderY, HipY = 22, Front = front, Profile = profile, LegW = 2, ArmLength = 6f, Child = false };
}
