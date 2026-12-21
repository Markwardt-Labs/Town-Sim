namespace Markwardt.TownSim;

/// <summary>Tests that no hairline of background shows between the tiles of the ground, which depended on the window scale and where the camera stood.</summary>
internal sealed class GroundSeamTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>A quad of ground is sampled from inside its part of the sheet, on every side.</summary>
    [Test]
    public void GroundIsSampledFromInsideItsTile()
    {
        GroundLayer layer = new(screens.Art, screens.Catalog);
        Rect2 region = screens.Art.Region("grass");
        Rect2 sampled = layer.Sampled(region);

        sampled.Position.X.ShouldBeGreaterThan(region.Position.X);
        sampled.Position.Y.ShouldBeGreaterThan(region.Position.Y);
        sampled.End.X.ShouldBeLessThan(region.End.X);
        sampled.End.Y.ShouldBeLessThan(region.End.Y);
        sampled.Size.X.ShouldBeGreaterThan(region.Size.X - 0.5f);
        layer.Free();
    }

    /// <summary>Meadow drawn at fractional window scales and camera positions has no pixel of background in it. This needs a real renderer, so it does nothing under a headless engine.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    [Timeout(120000)]
    public async Task MeadowHasNoHairlinesAtAnyScaleOrCameraPosition()
    {
        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        MapState map = new() { Id = "overworld", Width = 60, Height = 40, Tiles = new byte[60 * 40] };
        Array.Fill(map.Tiles, (byte)Ground.Grass);
        GroundLayer layer = new(screens.Art, screens.Catalog);
        Camera2D camera = new();
        TestScene.AddChild(layer);
        TestScene.AddChild(camera);
        camera.MakeCurrent();
        layer.Show(map, Season.Spring, (0, 0));

        Window window = TestScene.GetWindow();
        (Vector2I size, float factor) = (window.Size, window.ContentScaleFactor);
        List<string> gaps = [];

        try
        {
            foreach ((int width, int height) in ((int, int)[])[(863, 783), (1301, 733), (1000, 640)])
            {
                window.Size = new Vector2I(width, height);
                window.ContentScaleFactor = 1;
                await TestScene.Frames();
                Vector2 view = TestScene.GetViewport().GetVisibleRect().Size;

                for (int step = 0; step < 8; step++)
                {
                    camera.Position = new Vector2(Mathf.Round((view.X / 2) + 120 + (step * 5)), Mathf.Round((view.Y / 2) + 120 + (step * 3)));
                    await TestScene.Frames();
                    using Image picture = TestScene.GetViewport().GetTexture().GetImage();
                    picture.Convert(Image.Format.Rgb8);
                    ReadOnlySpan<byte> data = picture.GetData();

                    for (int at = 0; at < data.Length; at += 3)
                    {
                        if (Math.Abs(data[at] - 20) <= 2 && Math.Abs(data[at + 1] - 23) <= 2 && Math.Abs(data[at + 2] - 31) <= 2)
                        {
                            gaps.Add($"{width}x{height} step {step} pixel {(at / 3) % picture.GetWidth()},{(at / 3) / picture.GetWidth()}");
                            break;
                        }
                    }
                }
            }
        }
        finally
        {
            window.Size = size;
            window.ContentScaleFactor = factor;
            layer.QueueFree();
            camera.QueueFree();
        }

        gaps.ShouldBeEmpty();
    }
}
