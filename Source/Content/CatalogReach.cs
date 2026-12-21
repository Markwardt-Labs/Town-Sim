namespace Markwardt.TownSim;

/// <summary>The ferries and caravans, what their far stops sell, and the water crossings the seasons change.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<StopInfo> Stops { get; } =
    [
        new() { Id = "river_dock", Name = "River Dock", Kind = StopKind.Ferry, Map = "overworld", Place = "river:dock", Needs = ["bridge"], Fare = 40 },
        new() { Id = "coast_pier", Name = "Coast Pier", Kind = StopKind.Ferry, Map = "overworld", Place = "coast:spawn", Needs = ["causeway"], Fare = 60 },
        new() { Id = "isle_pier", Name = "Gull Isle Pier", Kind = StopKind.Ferry, Map = "isles", Place = "isle:pier", Needs = ["skiff"], Fare = 100 },
        new()
        {
            Id = "delta_landing", Name = "Reed Delta Landing", Kind = StopKind.Ferry, Map = "delta", Place = "landing", Needs = ["bridge"], Fare = 120, Back = "river_dock", Keeper = "Mara the reed-cutter",
            Errand = new StopErrand { Item = "cattail", Count = 4, Gold = 200, Gift = "lotus" },
        },
        new()
        {
            Id = "fjord_landing", Name = "Northern Fjord Landing", Kind = StopKind.Ferry, Map = "fjord", Place = "landing", Needs = ["icefall", "fact:unlock_ren_fjord"], Fare = 300, Back = "river_dock", Token = "lamp_oil", Tokens = 2, Keeper = "Sigrun the net-mender",
            Errand = new StopErrand { Item = "frostberry", Count = 3, Gold = 300, Gift = "pine_nut" },
        },
        new() { Id = "gate_wagon", Name = "Road Gate", Kind = StopKind.Caravan, Map = "overworld", Place = "settlement:ruins_gate", Fare = 30 },
        new() { Id = "highland_wagon", Name = "Highland Road", Kind = StopKind.Caravan, Map = "overworld", Place = "highlands:spawn", Needs = ["rockfall"], Fare = 50 },
        new() { Id = "coast_wagon", Name = "Coast Road", Kind = StopKind.Caravan, Map = "overworld", Place = "coast:shell_bank_0", Needs = ["causeway"], Fare = 50 },
        new() { Id = "dunes_wagon", Name = "Dunes Road", Kind = StopKind.Caravan, Map = "overworld", Place = "dunes:spawn", Needs = ["dunegate"], Fare = 80 },
        new() { Id = "hollow_wagon", Name = "Hollow Road", Kind = StopKind.Caravan, Map = "overworld", Place = "hollow:spawn", Needs = ["hollowfall"], Fare = 60 },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, IReadOnlyList<ShopItem>> Stalls { get; } = new Dictionary<string, IReadOnlyList<ShopItem>>
    {
        ["delta_landing"] = [new() { Item = "watercress", Price = 30 }, new() { Item = "crayfish", Price = 60 }, new() { Item = "bait", Price = 12, Count = 5 }, new() { Item = "rope", Price = 50 }],
        ["fjord_landing"] = [new() { Item = "frostberry", Price = 45 }, new() { Item = "sea_salt", Price = 40 }, new() { Item = "cod", Price = 60 }, new() { Item = "lamp_oil", Price = 35 }],
    };

    /// <inheritdoc />
    public IReadOnlyList<PassageInfo> Passages { get; } =
    [
        new() { Id = "river_ice", Area = "river", Name = "The frozen river", Words = "The river is frozen over: ice crosses it.", Season = Season.Winter },
        new() { Id = "river_dry", Area = "river", Name = "The dry riverbed", Words = "The river has run low: a dry bed crosses it.", Season = Season.Summer, From = 15 },
        new() { Id = "marsh_flood", Area = "marsh", Name = "The low ford", Words = "The low ford is under flood water: a boat crosses it.", Season = Season.Spring },
        new() { Id = "pass_drift", Area = "highlands", Name = "The highlands pass", Words = "Snow has closed the highlands pass.", Season = Season.Winter },
    ];
}
