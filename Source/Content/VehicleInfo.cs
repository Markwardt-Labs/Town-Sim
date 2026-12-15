namespace Markwardt.TownSim;

/// <summary>A steam machine to ride or drive, built by a villager once the great work it grows out of stands.</summary>
internal sealed record VehicleInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it is good for.</summary>
    public required string Boon { get; init; }

    /// <summary>Gets the villager who builds it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the great work that must stand before it can be built.</summary>
    public required string Requires { get; init; }

    /// <summary>Gets the materials it costs.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the nights it takes to build.</summary>
    public required int Days { get; init; }

    /// <summary>Gets how fast it goes, in tiles a second.</summary>
    public required float Speed { get; init; }

    /// <summary>Gets how much work one piece of coal keeps it at: tiles farmed, blows struck or seconds aloft. Zero when it needs none.</summary>
    public required int Fuel { get; init; }

    /// <summary>Gets what its builder writes when it is finished.</summary>
    public required string Thanks { get; init; }
}

/// <summary>Questions asked of a vehicle.</summary>
internal static class VehicleInfoExtensions
{
    extension(VehicleInfo vehicle)
    {
        /// <summary>Gets the picture of it in a pack or a list.</summary>
        public string Icon => "item_ride_" + vehicle.Id;

        /// <summary>Gets how it is spoken of in the middle of a sentence.</summary>
        public string Mention => "the " + vehicle.Name.ToLowerInvariant();

        /// <summary>Tells why it cannot be started just now, cost aside.</summary>
        /// <param name="state">The game.</param>
        /// <param name="catalog">The content.</param>
        /// <returns>The reason, or null when only its cost stands between it and being started.</returns>
        public string? Refusal(GameState state, ICatalog catalog)
        {
            WorldFacts world = state.World;

            if (world.Vehicles.Contains(vehicle.Id))
            {
                return "Built.";
            }

            if (world.Underway == vehicle.Id)
            {
                int left = Math.Max(1, world.UnderwayDue - world.Day);
                return $"Being built: ready in {left} {(left == 1 ? "morning" : "mornings")}.";
            }

            if (!world.Projects.Contains("workshop"))
            {
                return "The tinker's workshop must be built first.";
            }

            if (!state.Villagers[vehicle.Villager].Arrived)
            {
                return $"Waiting for {catalog.Villager(vehicle.Villager)!.Role.ToLowerInvariant().WithArticle}.";
            }

            if (!world.Works.Contains(vehicle.Requires))
            {
                WorkInfo work = catalog.Works.First(known => known.Id == vehicle.Requires);
                return $"Build {work.Mention} first.";
            }

            return world.Underway.Length > 0 ? $"The workshop is busy with {catalog.Undertaking(world.Underway)}." : null;
        }
    }

    extension(ICatalog catalog)
    {
        /// <summary>Gets how the workshop's present job, a great work or a vehicle, is spoken of in the middle of a sentence.</summary>
        /// <param name="id">The work or vehicle.</param>
        /// <returns>The words for it.</returns>
        public string Undertaking(string id)
            => catalog.Works.FirstOrDefault(work => work.Id == id)?.Mention ?? catalog.Vehicle(id)?.Mention ?? id;

        /// <summary>Gets the coats or paints a ride can be had in, the usual first.</summary>
        /// <param name="ride">"horse" or a vehicle.</param>
        /// <returns>The choices.</returns>
        public IReadOnlyList<PaintInfo> Paints(string ride)
            => ride == "horse" ? catalog.Coats : catalog.Liveries;

        /// <summary>Finds a vehicle.</summary>
        /// <param name="id">The identifier.</param>
        /// <returns>The vehicle, or null when there is none of that name.</returns>
        public VehicleInfo? Vehicle(string? id)
            => catalog.Vehicles.FirstOrDefault(vehicle => vehicle.Id == id);
    }
}
