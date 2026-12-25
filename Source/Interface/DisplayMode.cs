namespace Markwardt.TownSim;

/// <summary>How the game's window sits on the display, wrapped so that a screen can change it without reaching for the engine's window, which a test must never do.</summary>
internal interface IDisplayMode
{
    /// <summary>Fills the display with the game or puts it back in its window, as the settings say; a window already as asked is left alone.</summary>
    /// <param name="settings">The settings.</param>
    void Apply(Settings settings);
}

/// <inheritdoc />
internal sealed class DisplayMode : IDisplayMode
{
    /// <inheritdoc />
    public void Apply(Settings settings)
    {
        bool full = DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;

        // Only a change is acted on, so that a window the player has maximized or moved stays as they left it.
        if (full != settings.Fullscreen)
        {
            DisplayServer.WindowSetMode(settings.Fullscreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
        }
    }
}
