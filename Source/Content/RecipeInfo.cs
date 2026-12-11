namespace Markwardt.TownSim;

/// <summary>A way to make an item from other items.</summary>
internal sealed record RecipeInfo
{
    /// <summary>Gets the item that is made.</summary>
    public required string Output { get; init; }

    /// <summary>Gets how many are made.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the items used up, with how many of each.</summary>
    public required IReadOnlyDictionary<string, int> Ingredients { get; init; }

    /// <summary>Gets the villager who must live in the settlement to teach it, or null.</summary>
    public string? Teacher { get; init; }

    /// <summary>Gets a value indicating whether it can only be made beside a workbench.</summary>
    public bool NeedsWorkbench { get; init; }

    /// <summary>Gets the renown the tavern's supper must have earned before it is known.</summary>
    public int Renown { get; init; }
}
