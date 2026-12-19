namespace Markwardt.TownSim;

/// <summary>A dangerous island across the sea, reached by a ship the settlement has built.</summary>
internal sealed record IslandInfo
{
    /// <summary>Gets the identifier, which is also the identifier of its map and its one area.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the obstacle whose clearing is the ship that sails there.</summary>
    public required string Hull { get; init; }

    /// <summary>Gets the beach tile on the coast where the ship's hull stands, whose neighbour to the east is the rest of the berth.</summary>
    public required Cell Slip { get; init; }

    /// <summary>Gets where its dock stands on the open sea: the tile a sailor is set down on when coming back from the island.</summary>
    public required Cell Dock { get; init; }

    /// <summary>Gets how wide its map is.</summary>
    public int Width { get; init; } = 64;

    /// <summary>Gets how tall its map is.</summary>
    public int Height { get; init; } = 48;

    /// <summary>Gets the ground of the beach round the land, or null where the land runs straight into the sea.</summary>
    public Ground? Shore { get; init; }

    /// <summary>Gets how the land is made: its ground, its ridges, its pools and what grows or lies about.</summary>
    public required GrowthInfo Land { get; init; }

    /// <summary>Gets the enemies that roam it each day.</summary>
    public required IReadOnlyList<HappeningBeast> Beasts { get; init; }

    /// <summary>Gets how many treasure chests lie hidden about it, which are laid again a week after they are looted.</summary>
    public int Chests { get; init; } = 3;

    /// <summary>Gets what a chest holds besides gold and gems.</summary>
    public required IReadOnlyList<string> Loot { get; init; }

    /// <summary>Gets what each level of the outpost on its shore takes to raise: a camp, then a hut, then a hall.</summary>
    public required IReadOnlyList<OutpostInfo> Outpost { get; init; }
}

/// <summary>Where on an island its fixed places are, which its warps and its map are both laid out from.</summary>
internal static class IslandInfoExtensions
{
    extension(IslandInfo island)
    {
        /// <summary>Gets the tile a farmer lands on, at the foot of the way up from the pier.</summary>
        public Cell Spawn => new(island.Width / 2, (int)(island.Height * 0.42f) + (int)(island.Height * 0.3f * 0.85f) - 1);

        /// <summary>Gets the row the shore runs along at the pier.</summary>
        public int ShoreRow => (int)(island.Height * 0.42f) + (int)(island.Height * 0.3f * 0.85f);
    }
}
