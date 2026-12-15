namespace Markwardt.TownSim;

/// <summary>A coat for the horse or a coat of paint for a vehicle.</summary>
internal sealed record PaintInfo
{
    /// <summary>Gets the identifier, which names its pictures; none for the one everything starts with.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the dye whose one pot puts it on a vehicle for good, or none when it costs nothing.</summary>
    public string? Dye { get; init; }
}

/// <summary>Questions asked of a paint, and the naming of painted pictures.</summary>
internal static class PaintInfoExtensions
{
    extension(PaintInfo paint)
    {
        /// <summary>Gets what a farmer's choice of it is written as, empty for the usual.</summary>
        public string Key => paint.Id ?? "";
    }

    extension(string sprite)
    {
        /// <summary>Gets the name of this picture in a coat or paint.</summary>
        /// <param name="paint">The coat or paint, empty for the usual.</param>
        /// <returns>The sprite name.</returns>
        public string Painted(string paint)
            => paint.Length == 0 ? sprite : $"{sprite}_{paint}";
    }
}
