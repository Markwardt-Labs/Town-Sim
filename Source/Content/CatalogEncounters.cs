namespace Markwardt.TownSim;

/// <summary>The wayfarers, strays, shrines and troubles of the open country, a pool for every outdoor area, and the journal lines they leave.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<EncounterInfo> Encounters { get; private set; } = [];

    private List<EncounterInfo> BuildEncounters()
        =>
        [
            .. SettlementWayfarers(),
            .. ForestWayfarers(),
            .. RiverWayfarers(),
            .. CoastWayfarers(),
            .. RuinsWayfarers(),
            .. HighlandWayfarers(),
            .. MarshWayfarers(),
            .. DuneWayfarers(),
            .. FrostWayfarers(),
            .. HeadlandWayfarers(),
            .. HollowWayfarers(),
            .. IsleWayfarers(),
            .. VolcanoWayfarers(),
        ];

    private List<LoreInfo> EncounterPages()
        => [.. Encounters.Select(found => Page("enc_" + found.Id, found.Name, "Met on the road", found.Note))];

    private EncounterOption Take(string label, string reply, params string[] outcomes)
        => new() { Label = label, Reply = reply, Outcomes = outcomes };

    private EncounterOption Pay(string label, string reply, int gold, params string[] outcomes)
        => new() { Label = label, Reply = reply, Gold = gold, Outcomes = outcomes };

    private EncounterOption Hand(string label, string reply, string item, int count, params string[] outcomes)
        => new() { Label = label, Reply = reply, Item = item, Count = count, Outcomes = outcomes };

    private EncounterOption Wrong(string label, string reply, string item)
        => new() { Label = label, Reply = reply, Item = item, Spare = true, Stays = true };
}
