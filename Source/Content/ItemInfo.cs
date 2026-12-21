namespace Markwardt.TownSim;

/// <summary>The fixed description of one kind of item.</summary>
internal sealed record ItemInfo
{
    /// <summary>Gets the identifier, which also names the icon.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the category.</summary>
    public required ItemKind Kind { get; init; }

    /// <summary>Gets the money paid when sold; zero cannot be sold.</summary>
    public int Price { get; init; }

    /// <summary>Gets a value indicating whether it is an award won only once, which is never bought whatever its worth.</summary>
    public bool IsAward { get; init; }

    /// <summary>Gets the fullness restored when eaten.</summary>
    public int Fill { get; init; }

    /// <summary>Gets the health restored when eaten.</summary>
    public int Health { get; init; }

    /// <summary>Gets the lasting effects of eating it.</summary>
    public IReadOnlyList<MealBuff> Buffs { get; init; } = [];

    /// <summary>Gets the strength of its strongest lasting effect, from 1 to 3, or 0 when it gives none.</summary>
    public int Tier => Buffs.Count == 0 ? 0 : Buffs.Max(buff => buff.Potency);

    /// <summary>Gets the first of its lasting effects, or none.</summary>
    public BuffKind Buff => Buffs.Count > 0 ? Buffs[0].Kind : BuffKind.None;

    /// <summary>Gets a value indicating whether it is farm supplies, which nobody takes as a present.</summary>
    public bool IsSupply { get; init; }

    /// <summary>Gets a value indicating whether it can be given to a villager.</summary>
    public bool IsGift => !IsSupply && Kind is not (ItemKind.Tool or ItemKind.Seed or ItemKind.Placeable or ItemKind.Sapling or ItemKind.Hat);

    /// <summary>Gets a value indicating whether it can be sent to a villager by post: a present, but not one that asks to be answered to one's face.</summary>
    public bool CanPost => IsGift && Id is not ("bouquet" or "lantern_pendant");

    /// <summary>Gets a value indicating whether eating or using it consumes it for a restore.</summary>
    public bool IsEdible => Fill > 0 || Health > 0 || Kind == ItemKind.Brew;

    /// <summary>Gets a value indicating whether several share one inventory slot.</summary>
    public bool Stacks => Kind is not (ItemKind.Tool or ItemKind.Hat);
}
