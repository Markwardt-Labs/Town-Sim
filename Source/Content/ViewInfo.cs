namespace Markwardt.TownSim;

/// <summary>A place that can be painted from an easel set up in it.</summary>
internal sealed record ViewInfo
{
    /// <summary>Gets the identifier, which is that of the map the view is painted on.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown in the journal.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the word that names it in a painting's title.</summary>
    public required string Short { get; init; }

    /// <summary>Gets where it is to be found, for a view not yet painted.</summary>
    public required string Hint { get; init; }

    /// <summary>Gets a value indicating whether it is under a roof, where only the season changes what is seen.</summary>
    public bool Indoors { get; init; }

    /// <summary>Gets the villagers who love a painting of it.</summary>
    public required IReadOnlyList<string> Admirers { get; init; }

    /// <summary>Gets what can be caught of it, in the order the journal hangs them.</summary>
    public IReadOnlyList<PaintingMood> Moods
        // Rain never reaches the peak, where it comes down as snow.
        => Enum.GetValues<PaintingMood>().Where(mood => (!Indoors || mood <= PaintingMood.Winter) && !(Id == "frostpeak" && mood == PaintingMood.Rain)).ToList();

    /// <summary>Names the painting of it in a mood, which is also the item and its pictures.</summary>
    /// <param name="mood">What was caught.</param>
    /// <returns>The identifier.</returns>
    public string Painting(PaintingMood mood)
        => $"painting_{Id}_{mood.ToString().ToLowerInvariant()}";
}
