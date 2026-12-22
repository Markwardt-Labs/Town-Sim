namespace Markwardt.TownSim;

/// <summary>The far-off landmarks.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<FarInfo> FarLandmarks { get; } =
    [
        new() { Id = "far_range", Map = "overworld", Area = "frostpeak", X = 108, Y = 34, Parallax = 0.1f, Rise = 0 },
        new() { Id = "far_peaks", Map = "overworld", Area = "frostpeak", X = 106, Y = 56, Parallax = 0.18f, Rise = 0 },
        new() { Id = "far_tower", Map = "overworld", Area = "ruins", X = 272, Y = 152, Parallax = 0.12f, Rise = 0 },
        new() { Id = "far_smoke", Map = "overworld", Area = "ruins", X = 336, Y = 150, Parallax = 0.08f, Aloft = true },
        new() { Id = "far_ship", Map = "overworld", Area = "headland", X = 412, Y = 152, Parallax = 0.2f, Aloft = true },
        new() { Id = "far_town", Map = "overworld", Area = "hollow", X = 152, Y = 64, Parallax = 0.14f, Night = true, Aloft = true },
        new() { Id = "far_lighthouse", Map = "overworld", Area = "river", X = 176, Y = 332, Parallax = 0.16f, Rise = 0, Beam = "far_beam" },
    ];
}
