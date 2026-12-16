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

    /// <summary>Gets whether friends can join games hosted here.</summary>
    public bool Open { get; init; } = true;

    /// <summary>Gets whether music plays.</summary>
    public bool Music { get; init; } = true;

    /// <summary>Gets whether sound effects play.</summary>
    public bool Sounds { get; init; } = true;

    /// <summary>Gets whether the tile a held tool would act on is outlined.</summary>
    public bool TileMarker { get; init; }

    /// <summary>Gets the secret that marks the characters played from this machine as its own.</summary>
    public string Key
    {
        get;
        init => field = value ?? "";
    } = "";
}
