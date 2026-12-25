namespace Markwardt.TownSim;

/// <summary>The fixed content of the villagers' own lives: what they are to one another, what they say of it, the quarrels, the hours they keep and the occasions of the day.</summary>
internal sealed record FolkCatalog
{
    /// <summary>Gets what pairs of villagers are to one another when the settlement begins.</summary>
    public required IReadOnlyList<TieInfo> Ties { get; init; }

    /// <summary>Gets the moments between villagers.</summary>
    public required IReadOnlyList<TieSceneInfo> Scenes { get; init; }

    /// <summary>Gets the gossip that can go round.</summary>
    public required IReadOnlyList<GossipInfo> Gossip { get; init; }

    /// <summary>Gets where close pairs seek one another out.</summary>
    public required IReadOnlyList<MeetingInfo> Meetings { get; init; }

    /// <summary>Gets the quarrels.</summary>
    public required IReadOnlyList<DisputeInfo> Disputes { get; init; }

    /// <summary>Gets the hours of the shops and services.</summary>
    public required IReadOnlyList<ShopHoursInfo> Hours { get; init; }

    /// <summary>Gets what is sold only at some times of day.</summary>
    public required IReadOnlyList<TimedWare> Wares { get; init; }

    /// <summary>Gets who is to be found where at what time.</summary>
    public required IReadOnlyList<AppearanceInfo> Appearances { get; init; }

    /// <summary>Gets the occasions.</summary>
    public required IReadOnlyList<OccasionInfo> Occasions { get; init; }

    /// <summary>Gets how a named place is spoken of, with its article, by the name of the place.</summary>
    public required IReadOnlyDictionary<string, string> Places { get; init; }

    /// <summary>Gets how each kind of tie is told as a fact about the first villager of the pair, in the form "{kind} with Name".</summary>
    public required IReadOnlyDictionary<TieKind, string> Kinds { get; init; }

    /// <summary>Gets how each kind of tie is told by one of the pair about the other, as "{name}" is filled in.</summary>
    public required IReadOnlyDictionary<TieKind, IReadOnlyList<string>> Mentions { get; init; }

    /// <summary>Finds the hours of a villager's shop.</summary>
    /// <param name="villager">The villager.</param>
    /// <returns>The hours, or null for a villager with none.</returns>
    public ShopHoursInfo? HoursOf(string villager)
        => Hours.FirstOrDefault(hours => hours.Villager == villager);

    /// <summary>Finds how a named place is spoken of.</summary>
    /// <param name="place">The place.</param>
    /// <returns>The words, such as "the pond".</returns>
    public string Place(string place)
        => Places.TryGetValue(place, out string? words) ? words : "the " + Plain(place);

    private string Plain(string place)
    {
        int cut = place.LastIndexOf('_');
        string name = cut > 0 && int.TryParse(place[(cut + 1)..], out _) ? place[..cut] : place;
        return name[(name.IndexOf(':') + 1)..].Replace('_', ' ');
    }
}
