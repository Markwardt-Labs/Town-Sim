namespace Markwardt.TownSim;

/// <summary>Where the finer materials come from: dense timber from the coast, the high country and the islands, close-grained granite from the high and hot rock.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<SourceInfo> Sources { get; } =
    [
        new() { Area = "coast", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 50, Most = 3 },
        new() { Area = "isle", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 50, Most = 3 },
        new() { Area = "headland", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 50, Most = 3 },
        new() { Area = "highlands", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 50, Most = 3 },
        new() { Area = "frostpeak", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 50, Most = 3 },
        new() { Area = "highlands", Kind = ObjectKind.Rock, Item = "granite", Chance = 55, Most = 3 },
        new() { Area = "hollow", Kind = ObjectKind.Rock, Item = "granite", Chance = 55, Most = 3 },
        new() { Area = "frostpeak", Kind = ObjectKind.Rock, Item = "granite", Chance = 55, Most = 3 },
        new() { Area = "headland", Kind = ObjectKind.Rock, Item = "granite", Chance = 45, Most = 3 },
        new() { Area = "dunes", Kind = ObjectKind.Rock, Item = "granite", Chance = 45, Most = 3 },
        new() { Area = "volcano", Kind = ObjectKind.Rock, Item = "granite", Chance = 50, Most = 3 },
        new() { Area = "corsair", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 55, Most = 3 },
        new() { Area = "corsair", Kind = ObjectKind.Rock, Item = "granite", Chance = 50, Most = 3 },
        new() { Area = "mangrove", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 75, Most = 4 },
        new() { Area = "cinder", Kind = ObjectKind.Rock, Item = "granite", Chance = 60, Most = 4 },
        new() { Area = "glacier", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 60, Most = 3 },
        new() { Area = "glacier", Kind = ObjectKind.Rock, Item = "granite", Chance = 60, Most = 4 },
    ];
}
