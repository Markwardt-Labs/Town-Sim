namespace Markwardt.TownSim;

/// <summary>The sprites, found by name on the atlas, and the pixel fonts.</summary>
internal interface IArt
{
    /// <summary>Gets the sheet holding every sprite, once loaded.</summary>
    Texture2D Sheet { get; }

    /// <summary>Gets the font size at which a pixel of a pixel font is one unit of the screen; text is drawn at no other.</summary>
    int LetteringSize { get; }

    /// <summary>Gets what the player chose to ease play: text size, colors and motion.</summary>
    IAccessibility Access { get; }

    /// <summary>Gets the font size of the interface, which is <see cref="LetteringSize"/> at the usual text size and larger when the player chose it.</summary>
    int TextSize { get; }

    /// <summary>Gets the painting behind the title screen, once loaded.</summary>
    Texture2D Title { get; }

    /// <summary>Loads the sheet; calling again does nothing.</summary>
    /// <returns>A task for the end of loading.</returns>
    Task Load();

    /// <summary>Gets the heavier font of headings.</summary>
    Font Emphasis { get; }

    /// <summary>Gets the pixel font for text of a size, which is drawn at <see cref="LetteringSize"/> whichever it is.</summary>
    /// <param name="size">How large the text is meant to be; up to 6 gets the small font.</param>
    /// <returns>The font, once loaded.</returns>
    Font Lettering(int size);

    /// <summary>Gets whether there is a sprite of a name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>True when there is.</returns>
    bool Has(string name);

    /// <summary>Gets the sprite of a beast in the coat that is its own, the same on every screen.</summary>
    /// <param name="beast">The plain sprite name; its other coats are named with a ~ and a number.</param>
    /// <param name="id">The beast's identifier, which picks the coat.</param>
    /// <returns>The sprite name, to which a pose may be added.</returns>
    string Coat(string beast, int id);

    /// <summary>Gets the sprite of a farm animal: little or grown, in the coat it was born to.</summary>
    /// <param name="animal">The animal.</param>
    /// <param name="day">Today.</param>
    /// <returns>The sprite name, to which a pose may be added.</returns>
    string Beast(AnimalState animal, int day);

    /// <summary>Gets where a sprite is on the sheet.</summary>
    /// <param name="name">The name; an unknown one gives the cursor sprite.</param>
    /// <returns>The area.</returns>
    Rect2 Region(string name);

    /// <summary>Gets a sprite as a texture of its own.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The texture.</returns>
    Texture2D Get(string name);
}

/// <inheritdoc />
internal sealed class Art([FromKeyedServices(TextureKeys.Atlas)] IAsset<Texture2D> sheet, [FromKeyedServices(DataKeys.AtlasMap)] IAsset<Json> map, [FromKeyedServices(FontKeys.PixelFont)] IAsset<FontFile> pixelFont, [FromKeyedServices(FontKeys.SmallPixelFont)] IAsset<FontFile> smallPixelFont, [FromKeyedServices(FontKeys.BoldPixelFont)] IAsset<FontFile> boldPixelFont, [FromKeyedServices(TextureKeys.Title)] IAsset<Texture2D> title) : IArt
{
    private readonly Dictionary<string, Rect2> regions = [];
    private readonly Dictionary<string, string[]> coatNames = [];
    private readonly Dictionary<string, Texture2D> textures = [];
    private Texture2D? loaded;
    private Texture2D? painting;
    private Font? regular;
    private Font? small;
    private Font? bold;

    /// <inheritdoc />
    public Texture2D Sheet => loaded ?? throw new InvalidOperationException("The art has not been loaded.");

    /// <inheritdoc />
    public int LetteringSize { get; } = 8;

    /// <inheritdoc />
    public IAccessibility Access { get; } = new Accessibility();

    /// <inheritdoc />
    public int TextSize => Access.TextSize;

    /// <inheritdoc />
    public Texture2D Title => painting ?? throw new InvalidOperationException("The art has not been loaded.");

    /// <inheritdoc />
    public async Task Load()
    {
        if (loaded is not null)
        {
            return;
        }

        Json data = await map.Load();

        foreach ((string name, float[] area) in JsonSerializer.Deserialize<Dictionary<string, float[]>>(Json.Stringify(data.Data))!)
        {
            regions[name] = new Rect2(area[0], area[1], area[2], area[3]);
        }

        regular = Backed(await pixelFont.Load());
        small = Backed(await smallPixelFont.Load());
        bold = Backed(await boldPixelFont.Load());
        painting = await title.Load();
        loaded = await sheet.Load();
    }

    /// <inheritdoc />
    public Font Emphasis => bold ?? throw new InvalidOperationException("The art has not been loaded.");

    /// <inheritdoc />
    public Font Lettering(int size)
        => (size <= 6 ? small : regular) ?? throw new InvalidOperationException("The art has not been loaded.");

    /// <inheritdoc />
    public bool Has(string name)
        => regions.ContainsKey(name);

    /// <inheritdoc />
    public string Beast(AnimalState animal, int day)
    {
        string plain = (animal.IsYoung(day) ? "young_" : "animal_") + animal.Kind;
        return animal.Golden ? plain + "_gold" : Coat(plain, animal.Look ?? animal.Id);
    }

    /// <inheritdoc />
    public string Coat(string beast, int id)
    {
        if (!coatNames.TryGetValue(beast, out string[]? names))
        {
            List<string> found = [beast];

            while (Has($"{beast}~{found.Count}"))
            {
                found.Add($"{beast}~{found.Count}");
            }

            coatNames[beast] = names = [.. found];
        }

        return names[Math.Abs(id % names.Length)];
    }

    /// <inheritdoc />
    public Rect2 Region(string name)
        => regions.TryGetValue(name, out Rect2 region) ? region : regions["cursor"];

    /// <inheritdoc />
    public Texture2D Get(string name)
    {
        if (!textures.TryGetValue(name, out Texture2D? texture))
        {
            textures[name] = texture = new AtlasTexture { Atlas = Sheet, Region = Region(name), FilterClip = true };
        }

        return texture;
    }

    // Names, signposts and the storyteller may use any character, which the engine's own font then draws.
    private Font Backed(FontFile font)
    {
        FontVariation backed = new() { BaseFont = font, Fallbacks = [ThemeDB.FallbackFont] };
        // A font's lines are as tall as the tallest font behind it, used or not, so the difference is taken off again; a line that does borrow a letter still makes room for it.
        backed.SpacingTop = (int)(font.GetAscent(LetteringSize) - backed.GetAscent(LetteringSize));
        backed.SpacingBottom = (int)(font.GetDescent(LetteringSize) - backed.GetDescent(LetteringSize));
        return backed;
    }
}
