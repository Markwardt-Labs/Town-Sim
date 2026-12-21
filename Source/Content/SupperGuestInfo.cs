namespace Markwardt.TownSim;

/// <summary>A traveller who stops at the tavern for supper.</summary>
internal sealed record SupperGuestInfo
{
    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the walk sheet they are drawn with, which also names the kind of traveller.</summary>
    public required string Sprite { get; init; }

    /// <summary>Gets how they look.</summary>
    public required Appearance Look { get; init; }

    /// <summary>Gets the warm, cold and combat attires, made from the wardrobe the catalog writes for them.</summary>
    public Attires Attires { get; init; } = new();
}
