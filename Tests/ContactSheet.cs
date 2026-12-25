namespace Markwardt.TownSim;

/// <summary>Collects painted characters into one picture, each as its four views side by side, for looking at; the pictures are written only when a test asks for them.</summary>
internal sealed class ContactSheet
{
    private readonly CharacterPainter painter = new();
    private readonly List<Pixmap> cells = [];
    private readonly List<string> names = [];

    /// <summary>Gets how many characters are in the sheet.</summary>
    public int Count => cells.Count;

    /// <summary>Paints a character's idle frame in all four views and adds it.</summary>
    /// <param name="name">What to call it in the index.</param>
    /// <param name="look">Who.</param>
    /// <param name="animation">The animation.</param>
    /// <param name="frame">The frame of it to show.</param>
    public void Add(string name, Appearance look, string animation = "idle", int frame = 0)
    {
        CharacterStrip strip = painter.Paint(look, animation);
        int cell = CharacterStrip.CellWidth;
        Pixmap picture = new(cell * 4, 32);

        for (int view = 0; view < 4; view++)
        {
            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < cell; x++)
                {
                    int at = ((((view * 32) + y) * strip.Frames * cell) + (Math.Min(frame, strip.Frames - 1) * cell) + x) * 4;
                    picture.Set((view * cell) + x, y, new Rgba(strip.Wide[at], strip.Wide[at + 1], strip.Wide[at + 2], strip.Wide[at + 3]));
                }
            }
        }

        cells.Add(picture);
        names.Add(name);
    }

    /// <summary>Writes the sheet and an index of what is where.</summary>
    /// <param name="path">The file, without its extension.</param>
    /// <param name="columns">How many characters per row.</param>
    /// <param name="scale">How many times each pixel is drawn.</param>
    /// <param name="perImage">The most characters in one picture; more are written to further pictures numbered after the first.</param>
    public void Save(string path, int columns, int scale = 3, int perImage = int.MaxValue)
    {
        for (int from = 0, number = 1; from < cells.Count; from += perImage, number++)
        {
            Write(perImage >= cells.Count ? path : $"{path}-{number}", columns, scale, from, Math.Min(perImage, cells.Count - from));
        }
    }

    /// <summary>Writes one whole animation of a character: its frames across and a row for each view, with a held tool where the game draws it.</summary>
    /// <param name="path">The file, without its extension.</param>
    /// <param name="look">Who.</param>
    /// <param name="animation">The animation.</param>
    /// <param name="tool">The tool or weapon held, or null.</param>
    /// <param name="scale">How many times each pixel is drawn.</param>
    public void SaveStrip(string path, Appearance look, string animation, string? tool = null, int scale = 4)
    {
        CharacterStrip strip = painter.Paint(look, animation, null, tool);
        int cellWidth = strip.Tools is null ? CharacterStrip.CellWidth : strip.ToolWidth;
        int cellHeight = strip.Tools is null ? 32 : strip.ToolHeight;
        int left = (cellWidth - CharacterStrip.CellWidth) / 2;
        int top = strip.Tools is null ? 0 : cellHeight - 32 - 8;
        Pixmap sheet = new(strip.Frames * cellWidth * scale, 4 * cellHeight * scale);

        for (int y = 0; y < sheet.Height; y++)
        {
            for (int x = 0; x < sheet.Width; x++)
            {
                sheet.Set(x, y, ((x / (cellWidth * scale)) + (y / (cellHeight * scale))) % 2 == 0 ? new Rgba(86, 104, 92) : new Rgba(98, 116, 104));
            }
        }

        for (int view = 0; view < 4; view++)
        {
            for (int frame = 0; frame < strip.Frames; frame++)
            {
                FrameAnchors anchors = strip.Anchors[(view * strip.Frames) + frame];
                bool shown = strip.Tools is not null && anchors.ToolVisible;

                if (shown && anchors.ToolBehind)
                {
                    Stamp(sheet, strip.Tools!, strip.Frames * cellWidth, frame * cellWidth, view * cellHeight, cellWidth, cellHeight, frame * cellWidth, view * cellHeight, scale);
                }

                Stamp(sheet, strip.Wide, strip.Frames * CharacterStrip.CellWidth, frame * CharacterStrip.CellWidth, view * 32, CharacterStrip.CellWidth, 32, (frame * cellWidth) + left, (view * cellHeight) + top, scale);

                if (shown && !anchors.ToolBehind)
                {
                    Stamp(sheet, strip.Tools!, strip.Frames * cellWidth, frame * cellWidth, view * cellHeight, cellWidth, cellHeight, frame * cellWidth, view * cellHeight, scale);
                }
            }
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Image.CreateFromData(sheet.Width, sheet.Height, false, Image.Format.Rgba8, sheet.Pixels).SavePng(path + ".png");
    }

    private void Stamp(Pixmap sheet, byte[] source, int sourceWidth, int fromX, int fromY, int width, int height, int toX, int toY, int scale)
    {
        for (int y = 0; y < height * scale; y++)
        {
            for (int x = 0; x < width * scale; x++)
            {
                int at = (((fromY + (y / scale)) * sourceWidth) + fromX + (x / scale)) * 4;

                if (source[at + 3] > 0)
                {
                    sheet.Set((toX * scale) + x, (toY * scale) + y, new Rgba(source[at], source[at + 1], source[at + 2], source[at + 3]));
                }
            }
        }
    }

    private void Write(string path, int columns, int scale, int from, int count)
    {
        List<Pixmap> shown = cells.GetRange(from, count);
        List<string> labels = names.GetRange(from, count);

        int w = CharacterStrip.CellWidth * 4;
        int rows = (shown.Count + columns - 1) / columns;
        Pixmap sheet = new(columns * w * scale, rows * 32 * scale);
        Rgba back = new(86, 104, 92);

        for (int y = 0; y < sheet.Height; y++)
        {
            for (int x = 0; x < sheet.Width; x++)
            {
                sheet.Set(x, y, ((x / (w * scale)) + (y / (32 * scale))) % 2 == 0 ? back : new Rgba(98, 116, 104));
            }
        }

        for (int i = 0; i < shown.Count; i++)
        {
            int ox = (i % columns) * w * scale;
            int oy = (i / columns) * 32 * scale;

            for (int y = 0; y < 32 * scale; y++)
            {
                for (int x = 0; x < w * scale; x++)
                {
                    Rgba c = shown[i].Get(x / scale, y / scale);

                    if (c.A > 0)
                    {
                        sheet.Set(ox + x, oy + y, c);
                    }
                }
            }
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Image.CreateFromData(sheet.Width, sheet.Height, false, Image.Format.Rgba8, sheet.Pixels).SavePng(path + ".png");
        File.WriteAllLines(path + ".txt", labels.Select((name, at) => $"{at / columns},{at % columns}: {name}"));
    }
}
