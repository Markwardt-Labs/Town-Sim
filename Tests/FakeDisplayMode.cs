namespace Markwardt.TownSim;

/// <summary>A window that only remembers what was asked of it, so that no test moves the real one.</summary>
internal sealed class FakeDisplayMode : IDisplayMode
{
    /// <summary>Gets whether the game was last asked to fill the display, or null when nothing was asked.</summary>
    public bool? Full { get; private set; }

    /// <inheritdoc />
    public void Apply(Settings settings)
        => Full = settings.Fullscreen;
}
