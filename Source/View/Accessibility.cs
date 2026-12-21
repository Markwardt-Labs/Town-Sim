namespace Markwardt.TownSim;

/// <summary>What a player has chosen to make the game easier on them: how large text is, which colors tell good from bad, and how much moves.</summary>
internal interface IAccessibility
{
    /// <summary>Occurs when a choice is changed.</summary>
    event Action? Changed;

    /// <summary>Gets the text size chosen, in percent.</summary>
    int TextScale { get; }

    /// <summary>Gets the size text is drawn at, which is a pixel of the pixel font at the usual scale.</summary>
    int TextSize { get; }

    /// <summary>Gets the palette chosen.</summary>
    ColorPalette Palette { get; }

    /// <summary>Gets a value indicating whether sway, shaking, flashes, drifting weather and eased movement are cut back.</summary>
    bool ReducedMotion { get; }

    /// <summary>Gets the color of good news.</summary>
    Color Good { get; }

    /// <summary>Gets the color of bad news.</summary>
    Color Bad { get; }

    /// <summary>Gets the color of a caution, between the two.</summary>
    Color Caution { get; }

    /// <summary>Takes up what the player chose.</summary>
    /// <param name="settings">The settings.</param>
    void Apply(Settings settings);
}

/// <inheritdoc />
internal sealed class Accessibility : IAccessibility
{
    private readonly int[] scales = [100, 125, 150, 200];
    private int scale = 100;
    private ColorPalette palette;
    private bool reduced;

    /// <inheritdoc />
    public event Action? Changed;

    /// <inheritdoc />
    public int TextScale => scale;

    /// <inheritdoc />
    public int TextSize => (int)MathF.Round(8 * scale / 100f);

    /// <inheritdoc />
    public ColorPalette Palette => palette;

    /// <inheritdoc />
    public bool ReducedMotion => reduced;

    /// <inheritdoc />
    public Color Good => palette switch
    {
        ColorPalette.Deuteranopia => new Color(0.42f, 0.7f, 1f),
        ColorPalette.Protanopia => new Color(0.4f, 0.68f, 1f),
        ColorPalette.Tritanopia => new Color(0.3f, 0.85f, 0.8f),
        _ => new Color(0.55f, 0.88f, 0.5f),
    };

    /// <inheritdoc />
    public Color Bad => palette switch
    {
        ColorPalette.Deuteranopia => new Color(1f, 0.62f, 0.2f),
        ColorPalette.Protanopia => new Color(1f, 0.86f, 0.25f),
        ColorPalette.Tritanopia => new Color(1f, 0.4f, 0.58f),
        _ => new Color(1f, 0.5f, 0.42f),
    };

    /// <inheritdoc />
    public Color Caution => palette switch
    {
        ColorPalette.Deuteranopia => new Color(0.92f, 0.92f, 0.98f),
        ColorPalette.Protanopia => new Color(0.92f, 0.92f, 1f),
        ColorPalette.Tritanopia => new Color(1f, 0.93f, 0.93f),
        _ => new Color(0.98f, 0.8f, 0.32f),
    };

    /// <inheritdoc />
    public void Apply(Settings settings)
    {
        int wanted = scales.OrderBy(option => Math.Abs(option - settings.TextScale)).First();

        if (wanted == scale && settings.Palette == palette && settings.ReducedMotion == reduced)
        {
            return;
        }

        (scale, palette, reduced) = (wanted, settings.Palette, settings.ReducedMotion);
        Changed?.Invoke();
    }
}
