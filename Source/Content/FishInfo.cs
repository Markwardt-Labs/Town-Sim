namespace Markwardt.TownSim;

/// <summary>Where and when a fish bites.</summary>
internal sealed record FishInfo
{
    /// <summary>Gets the item caught.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the maps it lives in; "mine" matches every mine floor.</summary>
    public required IReadOnlyList<string> Waters { get; init; }

    /// <summary>Gets the seasons it bites in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets how hard the catch is, from 1 to 100.</summary>
    public required int Difficulty { get; init; }

    /// <summary>Gets how long one usually is, in centimeters; each catch is a little shorter or longer.</summary>
    public required int Length { get; init; }

    /// <summary>Gets how common it is compared with the others.</summary>
    public int Weight { get; init; } = 10;

    /// <summary>Gets a value indicating whether it is one of the great fish, which never comes two at a time.</summary>
    public bool Legendary { get; init; }

    /// <summary>Gets the stretches of the clock it bites in, or none for any hour.</summary>
    public IReadOnlyList<HourWindow> Hours { get; init; } = [];

    /// <summary>Gets the weather it bites in, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets the bait item it only takes, or null for a fish that bites on a plain line.</summary>
    public string? Bait { get; init; }

    /// <summary>Gets the fish that must have been landed once before this one will bite, or null for one that needs none.</summary>
    public string? After { get; init; }

    /// <summary>Gets how it fights in the reeling contest.</summary>
    public FishBehavior Behavior { get; init; } = FishBehavior.Steady;
}

/// <summary>What a fish asks of the hour, the weather and the line.</summary>
internal static class FishInfoExtensions
{
    extension(FishInfo fish)
    {
        /// <summary>Gets a few words on when and how it bites beyond the water and season, or an empty string for a fish that bites any time on a plain line.</summary>
        /// <param name="catalog">The content, for the name of the bait.</param>
        /// <returns>The words, such as "at dawn, in rain, on glow grub".</returns>
        public string Conditions(ICatalog catalog)
        {
            List<string> parts = [];

            if (fish.Hours.Count > 0)
            {
                parts.Add(string.Join(" or ", fish.Hours.Select(window => window switch { HourWindow.Dawn => "at dawn", HourWindow.Midday => "at midday", HourWindow.LateAfternoon => "in the late afternoon", HourWindow.Dusk => "at dusk", _ => "at night" })));
            }

            if (fish.Weathers.Count > 0)
            {
                parts.Add("in " + string.Join(" or ", fish.Weathers.Select(weather => weather.ToString().ToLowerInvariant())));
            }

            if (fish.Bait is { } bait)
            {
                parts.Add("on " + catalog.Items[bait].Name.ToLowerInvariant());
            }

            return string.Join(", ", parts);
        }
    }
}
