namespace Markwardt.TownSim;

/// <summary>A great work: a machine of the Aurel that a villager builds anew for the whole settlement.</summary>
internal sealed record WorkInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it does for the settlement once it stands.</summary>
    public required string Boon { get; init; }

    /// <summary>Gets the villager who builds it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the studies of the old machines that must be made before anyone knows how.</summary>
    public required IReadOnlyList<string> Studies { get; init; }

    /// <summary>Gets the materials it costs.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the nights it takes to build.</summary>
    public required int Days { get; init; }

    /// <summary>Gets what its builder writes when it is finished.</summary>
    public required string Thanks { get; init; }
}

/// <summary>Questions asked of a great work.</summary>
internal static class WorkInfoExtensions
{
    extension(WorkInfo work)
    {
        /// <summary>Gets the picture of the structure it puts in the settlement.</summary>
        public string Sprite => work.Id switch { "lamps" => "aether_lamp", "airship" => "work_mast", _ => "work_" + work.Id };

        /// <summary>Gets how it is spoken of in the middle of a sentence; the airship goes by her own name.</summary>
        public string Mention => work.Id == "airship" ? "the Skylark" : "the " + work.Name.ToLowerInvariant();

        /// <summary>Tells why it cannot be started just now, cost aside.</summary>
        /// <param name="state">The game.</param>
        /// <param name="catalog">The content.</param>
        /// <returns>The reason, or null when only its cost stands between it and being started.</returns>
        public string? Refusal(GameState state, ICatalog catalog)
        {
            WorldFacts world = state.World;

            if (world.Works.Contains(work.Id))
            {
                return "Built.";
            }

            if (world.Underway == work.Id)
            {
                int left = Math.Max(1, world.UnderwayDue - world.Day);
                return $"Being built: ready in {left} {(left == 1 ? "morning" : "mornings")}.";
            }

            if (!world.Projects.Contains("workshop"))
            {
                return "The tinker's workshop must be built first.";
            }

            if (!state.Villagers[work.Villager].Arrived)
            {
                return $"Waiting for {catalog.Villager(work.Villager)!.Role.ToLowerInvariant().WithArticle}.";
            }

            string[] missing = [.. catalog.Studies.Where(study => work.Studies.Contains(study.Id) && !world.Studies.Contains(study.Id)).Select(study => $"{study.Name} (floor {study.Floor})")];

            if (missing.Length > 0)
            {
                return $"Sketch first, in the Undervault: {string.Join(", ", missing)}.";
            }

            return world.Underway.Length > 0 ? $"The workshop is busy with {catalog.Works.First(other => other.Id == world.Underway).Mention}." : null;
        }
    }
}
