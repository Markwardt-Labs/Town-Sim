namespace Markwardt.TownSim;

/// <summary>Tests that the bare earth and path tiles are crisp pixel art: opaque, of few colours and with no dark smudge.</summary>
internal sealed class DirtTileArtTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] earth = ["dirt", "dirt1", "dirt2", "dirt3", "snow_dirt", "earth_floor"];
    private readonly string[] frozen = ["snow_dirt1", "snow_dirt2", "snow_dirt3"];
    private readonly string[] paths = ["path", "path1", "path2", "path3"];
    private IArt art = null!;
    private Image sheet = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
    {
        art = (await TestScreens.Load()).Art;
        sheet = art.Sheet.GetImage();
    }

    /// <summary>Lets the sheet go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        sheet = null!;
        art = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Every earth tile is wholly opaque, of few colours, and no run of pixels more than ten steps of brightness under its average is larger than three; a path tile may have five, for its stones, and a frozen cut four, for its snow.</summary>
    [Test]
    public void EarthAndPathTilesAreCrispAndFlat()
    {
        List<string> problems = [];

        foreach (string name in earth)
        {
            problems.AddRange(Problems(name, 3, 10));
        }

        foreach (string name in paths)
        {
            problems.AddRange(Problems(name, 5, 10));
        }

        foreach (string name in frozen)
        {
            problems.AddRange(Problems(name, 4, 14));
        }

        problems.ShouldBeEmpty();
    }

    private IEnumerable<string> Problems(string name, int largest, int colorLimit)
    {
        using Image tile = sheet.GetRegion((Rect2I)art.Region(name));
        HashSet<Color> colors = [];
        float[,] light = new float[16, 16];
        float total = 0;

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                Color color = tile.GetPixel(x, y);
                colors.Add(color);
                light[x, y] = ((0.299f * color.R) + (0.587f * color.G) + (0.114f * color.B)) * 255;
                total += light[x, y];

                if (color.A < 1)
                {
                    yield return $"{name} has a see through pixel at {x},{y}";
                }
            }
        }

        if (colors.Count > colorLimit)
        {
            yield return $"{name} has {colors.Count} colours";
        }

        float average = total / 256;
        bool[,] seen = new bool[16, 16];

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (seen[x, y] || light[x, y] >= average - 10)
                {
                    continue;
                }

                int size = 0;
                Stack<(int X, int Y)> open = [];
                open.Push((x, y));
                seen[x, y] = true;

                while (open.TryPop(out (int X, int Y) at))
                {
                    size++;

                    foreach ((int dx, int dy) in ((int, int)[])[(1, 0), (-1, 0), (0, 1), (0, -1)])
                    {
                        (int nx, int ny) = (at.X + dx, at.Y + dy);

                        if (nx is >= 0 and < 16 && ny is >= 0 and < 16 && !seen[nx, ny] && light[nx, ny] < average - 10)
                        {
                            seen[nx, ny] = true;
                            open.Push((nx, ny));
                        }
                    }
                }

                if (size > largest)
                {
                    yield return $"{name} has a dark smudge of {size} pixels at {x},{y}";
                }
            }
        }
    }
}
