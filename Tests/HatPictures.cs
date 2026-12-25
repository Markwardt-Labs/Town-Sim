namespace Markwardt.TownSim;

/// <summary>The pictures of the hats as the game has them, read from the atlas, and a way to put one on a painted character where <see cref="ActorSprite" /> draws it, for tests that look at hats on heads.</summary>
internal sealed class HatPictures
{
    /// <summary>Reads the atlas.</summary>
    public HatPictures()
    {
        using Godot.FileAccess file = Godot.FileAccess.Open("res://Assets/Atlas.json", Godot.FileAccess.ModeFlags.Read);
        Dictionary<string, float[]> regions = JsonSerializer.Deserialize<Dictionary<string, float[]>>(file.GetAsText())!;
        Image atlas = Image.LoadFromFile(Godot.ProjectSettings.GlobalizePath("res://Assets/Atlas.png"));
        atlas.Convert(Image.Format.Rgba8);
        byte[] pixels = atlas.GetData();
        int width = atlas.GetWidth();

        foreach ((string name, float[] region) in regions.Where(entry => entry.Key.StartsWith("hat_", StringComparison.Ordinal)).OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            Pixmap picture = new(64, 20);

            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    int at = ((((int)region[1] + y) * width) + (int)region[0] + x) * 4;
                    picture.Set(x, y, new Rgba(pixels[at], pixels[at + 1], pixels[at + 2], pixels[at + 3]));
                }
            }

            pictures[name[4..]] = picture;
        }

        Ids = [.. pictures.Keys];
    }

    private readonly Dictionary<string, Pixmap> pictures = [];

    /// <summary>Gets how many rows of clear space <see cref="Worn" /> leaves above the character's own cell, where a tall hat rises.</summary>
    public static int Headroom { get; } = 8;

    /// <summary>Gets the items that have a hat picture, in order.</summary>
    public IReadOnlyList<string> Ids { get; }

    /// <summary>Reads a pixel of a hat's picture.</summary>
    /// <param name="hat">The hat's item.</param>
    /// <param name="view">The way the wearer faces: 0 toward the camera, 1 left, 2 right, 3 away.</param>
    /// <param name="x">The column, 0 to 15.</param>
    /// <param name="y">The row, 0 to 19; row 7 lies on the top of the skull.</param>
    /// <returns>The colour.</returns>
    public Rgba Pixel(string hat, int view, int x, int y)
        => x is < 0 or > 15 ? Rgba.Clear : pictures[hat].Get((view * 16) + x, y);

    /// <summary>Tells where a pixel of a hat's picture lies on the character, in the pixels of one view's cell of a strip.</summary>
    /// <param name="anchors">The frame's anchors.</param>
    /// <param name="x">The column of the hat's picture.</param>
    /// <param name="y">The row of the hat's picture.</param>
    /// <returns>The column and row in the cell, which may be above it.</returns>
    public (int X, int Y) Place(FrameAnchors anchors, int x, int y)
        => (CharacterStrip.Margin + anchors.HeadX - 8 + x, anchors.HeadY - 7 + y);

    /// <summary>Puts a frame of a character together with a hat, as the game shows them: the four views side by side, each a cell wide, with <see cref="Headroom" /> rows above them.</summary>
    /// <param name="strip">The painted animation.</param>
    /// <param name="frame">The frame.</param>
    /// <param name="hat">The hat's item, or null for none.</param>
    /// <returns>The picture.</returns>
    public Pixmap Worn(CharacterStrip strip, int frame, string? hat)
    {
        int cell = CharacterStrip.CellWidth;
        Pixmap picture = new(cell * 4, 32 + Headroom);
        frame = Math.Min(frame, strip.Frames - 1);

        for (int view = 0; view < 4; view++)
        {
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < cell; x++)
                {
                    int at = ((((view * 32) + y) * strip.Frames * cell) + (frame * cell) + x) * 4;
                    picture.Set((view * cell) + x, y + Headroom, new Rgba(strip.Wide[at], strip.Wide[at + 1], strip.Wide[at + 2], strip.Wide[at + 3]));
                }
            }

            if (hat is null || strip.Info.Name is "down" or "sleep")
            {
                continue;
            }

            FrameAnchors anchors = strip.Anchors[(view * strip.Frames) + frame];

            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    Rgba color = Pixel(hat, view, x, y);
                    (int toX, int toY) = Place(anchors, x, y);

                    if (color.A > 0 && toX >= 0 && toX < cell)
                    {
                        picture.Set((view * cell) + toX, toY + Headroom, color.A == 255 ? color : Blend(picture.Get((view * cell) + toX, toY + Headroom), color));
                    }
                }
            }
        }

        return picture;
    }

    private Rgba Blend(Rgba under, Rgba over)
    {
        float amount = over.A / 255f;
        float kept = under.A / 255f * (1 - amount);
        float alpha = amount + kept;

        return alpha <= 0 ? Rgba.Clear : new Rgba((byte)(((over.R * amount) + (under.R * kept)) / alpha), (byte)(((over.G * amount) + (under.G * kept)) / alpha), (byte)(((over.B * amount) + (under.B * kept)) / alpha), (byte)(alpha * 255));
    }
}
