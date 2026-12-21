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

    /// <summary>Gets the tier the teacher's home must have been raised to before they teach it, 0 being the tent they arrive in.</summary>
    public int Home { get; init; }

    /// <summary>Gets the cooking level a cook must have reached to make it, 0 for a dish anyone can.</summary>
    public int Cooking { get; init; }

    /// <summary>Gets the item of the station that makes it when that is not what its kind implies, or null.</summary>
    public string? Station { get; init; }

    /// <summary>Gets the renown the tavern's supper must have earned before it is known.</summary>
    public int Renown { get; init; }
}

/// <summary>Questions asked of a recipe.</summary>
internal static class RecipeInfoExtensions
{
    extension(RecipeInfo recipe)
    {
        /// <summary>Tells whether the recipe is on offer: it needs no teacher, or its teacher lives here in a home raised far enough.</summary>
        /// <param name="state">The game.</param>
        /// <returns>True when it may be made.</returns>
        public bool Taught(GameState state)
            => recipe.Teacher is null || state.World.Taught.Contains(recipe.Output) || state.Villagers[recipe.Teacher] is { Arrived: true } teacher && teacher.HomeTier >= recipe.Home;

        /// <summary>Tells whether the settlement has been shown how to make it, which every player then knows: it has no teacher, or the teacher has taught it, in an event, at the home level it asks for.</summary>
        /// <param name="state">The game.</param>
        /// <returns>True when it is known.</returns>
        public bool KnownBy(GameState state)
            => recipe.Teacher is null || state.World.Taught.Contains(recipe.Output) || state.World.Lessons.GetValueOrDefault(recipe.Teacher) > recipe.Home;
    }
}
