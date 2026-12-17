namespace Markwardt.TownSim;

/// <summary>A building the settlement can pay for together.</summary>
internal sealed record ProjectInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what building it changes.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the materials it costs.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets the project that must be built first, or null.</summary>
    public string? Requires { get; init; }

    /// <summary>Gets the villager who must live in the settlement for it, besides the carpenter, or null.</summary>
    public string? Needs { get; init; }

    /// <summary>Gets the favor a villager asks before the plot is offered, or null when none is asked.</summary>
    public string? Task { get; init; }

    /// <summary>Gets where the building stands by default, as the column, row, width and height of its footprint in the settlement, or null when it is not a building of its own. Players may put it elsewhere.</summary>
    public (int X, int Y, int Width, int Height)? Site { get; init; }

    /// <summary>Gets how many rows of exterior below the building belong to its construction area: the doorstep, the animals' yard, the slimes' pen.</summary>
    public int Yard { get; init; } = 1;

    /// <summary>Gets how many tiles of exterior on each side of the building belong to its construction area.</summary>
    public int Wings { get; init; }
}

/// <summary>Where a building and its exterior lie, as a construction area.</summary>
internal static class ProjectInfoExtensions
{
    extension(ProjectInfo project)
    {
        /// <summary>Gets how many tiles wide the building is, which is 0 for a project that is not a building of its own.</summary>
        public int BuildingWidth => project.Site?.Width ?? 0;

        /// <summary>Gets how many tiles tall the building is.</summary>
        public int BuildingHeight => project.Site?.Height ?? 0;

        /// <summary>Gets how many tiles wide the whole construction area is.</summary>
        public int AreaWidth => project.BuildingWidth + (2 * project.Wings);

        /// <summary>Gets how many tiles tall the whole construction area is.</summary>
        public int AreaHeight => project.BuildingHeight + project.Yard;

        /// <summary>Works out the whole construction area of a building that stands.</summary>
        /// <param name="building">The building.</param>
        /// <returns>The ground of the building and its exterior.</returns>
        public Footprint AreaOf(BuildingState building)
            => new(building.X - project.Wings, building.Y, project.AreaWidth, project.AreaHeight);
    }
}
