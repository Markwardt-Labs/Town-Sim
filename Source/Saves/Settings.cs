namespace Markwardt.TownSim;

/// <summary>What this machine remembers between games.</summary>
internal sealed record Settings
{
    /// <summary>Gets the storyteller used when hosting.</summary>
    public AiSettings Ai
    {
        get;
        init => field = value ?? new();
    } = new();

    /// <summary>Gets the last address joined.</summary>
    public string Address
    {
        get;
        init => field = value ?? "127.0.0.1";
    } = "127.0.0.1";

    /// <summary>Gets whether music plays.</summary>
    public bool Music { get; init; } = true;

    /// <summary>Gets whether sound effects play.</summary>
    public bool Sounds { get; init; } = true;

    /// <summary>Gets whether the sounds of the place, the hour and the weather play.</summary>
    public bool Ambience { get; init; } = true;

    /// <summary>Gets how large text is drawn, in percent of the usual size.</summary>
    public int TextScale { get; init; } = 100;

    /// <summary>Gets the palette of what is told by color.</summary>
    public ColorPalette Palette { get; init; }

    /// <summary>Gets whether sway, shaking, flashes, drifting weather and eased movement are cut back.</summary>
    public bool ReducedMotion { get; init; }

    /// <summary>Gets whether the game fills the display instead of sitting in a window.</summary>
    public bool Fullscreen { get; init; }

    /// <summary>Gets the keys and buttons the player chose, by action; an action with none here keeps its own.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Bindings
    {
        get;
        init => field = value ?? new Dictionary<string, IReadOnlyList<string>>();
    } = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>Gets the secret that marks the characters played from this machine as its own.</summary>
    public string Key
    {
        get;
        init => field = value ?? "";
    } = "";

    /// <summary>Gets whether another set of settings is the same, with the bindings compared by what they hold.</summary>
    /// <param name="other">The settings to compare with.</param>
    /// <returns>Whether they match.</returns>
    public bool Equals(Settings? other)
        => other is not null && Ai == other.Ai && Address == other.Address && Music == other.Music && Sounds == other.Sounds && Ambience == other.Ambience && TextScale == other.TextScale && Palette == other.Palette && ReducedMotion == other.ReducedMotion && Fullscreen == other.Fullscreen && Key == other.Key
            && Bindings.Count == other.Bindings.Count && Bindings.All(pair => other.Bindings.TryGetValue(pair.Key, out IReadOnlyList<string>? found) && found.SequenceEqual(pair.Value));

    /// <inheritdoc />
    public override int GetHashCode()
        => HashCode.Combine(Ai, Address, Music, Sounds, Ambience, TextScale, Palette, HashCode.Combine(ReducedMotion, Fullscreen));
}
