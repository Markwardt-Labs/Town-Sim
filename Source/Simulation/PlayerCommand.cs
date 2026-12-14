namespace Markwardt.TownSim;

/// <summary>One request of a player; which members matter depends on the kind.</summary>
internal sealed record PlayerCommand
{
    /// <summary>Gets what is asked.</summary>
    public required CommandKind Kind { get; init; }

    /// <summary>Gets a column or horizontal direction.</summary>
    public float X { get; init; }

    /// <summary>Gets a row or vertical direction.</summary>
    public float Y { get; init; }

    /// <summary>Gets a slot, identifier or flag.</summary>
    public int Number { get; init; }

    /// <summary>Gets a second slot or a count.</summary>
    public int Other { get; init; }

    /// <summary>Gets words or an identifier.</summary>
    [AllowNull]
    public string Text
    {
        get;
        init => field = value ?? "";
    } = "";

    /// <summary>Gets whom the request is addressed to.</summary>
    [AllowNull]
    public string Target
    {
        get;
        init => field = value ?? "";
    } = "";

    /// <summary>Gets the tile at (X, Y).</summary>
    [JsonIgnore]
    public Cell Cell => new((int)MathF.Floor(X), (int)MathF.Floor(Y));
}
