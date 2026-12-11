namespace Markwardt.TownSim;

/// <summary>The sprites, found by name on the atlas.</summary>
internal interface IArt
{
    /// <summary>Gets the sheet holding every sprite, once loaded.</summary>
    Texture2D Sheet { get; }

    /// <summary>Loads the sheet; calling again does nothing.</summary>
    /// <returns>A task for the end of loading.</returns>
    Task Load();

    /// <summary>Gets whether there is a sprite of a name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>True when there is.</returns>
    bool Has(string name);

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
internal sealed class Art([FromKeyedServices(TextureKeys.Atlas)] IAsset<Texture2D> sheet, [FromKeyedServices(DataKeys.AtlasMap)] IAsset<Json> map) : IArt
{
    private readonly Dictionary<string, Rect2> regions = [];
    private readonly Dictionary<string, Texture2D> textures = [];
    private Texture2D? loaded;

    /// <inheritdoc />
    public Texture2D Sheet => loaded ?? throw new InvalidOperationException("The art has not been loaded.");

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

        loaded = await sheet.Load();
    }

    /// <inheritdoc />
    public bool Has(string name)
        => regions.ContainsKey(name);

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
}
