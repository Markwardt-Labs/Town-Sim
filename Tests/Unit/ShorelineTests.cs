namespace Markwardt.TownSim;

/// <summary>Tests of the curving banks of pools.</summary>
internal sealed class ShorelineTests(Node testScene) : TestClass(testScene)
{
    private readonly IShoreline shoreline = new Shoreline();

    /// <summary>A straight bank stays on the edge of its tile.</summary>
    [Test]
    public void AStraightBankStaysOnTheTileEdge()
    {
        // Liquid fills the lower two rows of the nine tiles.
        float[] water = Shape(0b111_111_000);
        float[] land = Shape(0b111_000_000);

        water.ShouldAllBe(depth => depth >= 0);
        land.ShouldAllBe(depth => depth < 0);
    }

    /// <summary>A pool's corner is rounded off, and the land in the corner between two arms of it gets a little of the liquid.</summary>
    [Test]
    public void CornersAreRounded()
    {
        // The tile is the bottom right of a square of four.
        float[] tip = Shape(0b000_011_011);

        // The tile is dry, with liquid above, to the left and across the corner between.
        float[] nook = Shape(0b000_001_011);

        tip[255].ShouldBeLessThan(0);
        tip[(8 * 16) + 8].ShouldBeGreaterThan(0);
        nook[0].ShouldBeGreaterThan(0);
        nook[(8 * 16) + 8].ShouldBeLessThan(0);
    }

    /// <summary>A lone pool and a lone islet keep a round middle.</summary>
    [Test]
    public void ALoneTileKeepsItsMiddle()
    {
        float[] pool = Shape(1 << 4);
        float[] islet = Shape(511 & ~(1 << 4));

        pool[(8 * 16) + 4].ShouldBeGreaterThanOrEqualTo(0);
        pool[0].ShouldBeLessThan(0);
        islet[(8 * 16) + 4].ShouldBeLessThan(0);
        islet[0].ShouldBeGreaterThan(0);
    }

    private float[] Shape(int wet)
    {
        float[] depths = new float[256];
        shoreline.Shape(wet, (_, _) => 0, depths);
        return depths;
    }
}
