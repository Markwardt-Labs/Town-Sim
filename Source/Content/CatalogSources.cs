namespace Markwardt.TownSim;

/// <summary>Where the finer materials come from: dense timber from the wet and salt-weathered woods, close-grained granite from the high and deep rock.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<SourceInfo> Sources { get; } =
    [
        new() { Area = "marsh", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 40 },
        new() { Area = "coast", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 30 },
        new() { Area = "isle", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 40, Most = 3 },
        new() { Area = "headland", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 30 },
        new() { Area = "highlands", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 25 },
        new() { Area = "frostpeak", Kind = ObjectKind.Tree, Item = "hardwood", Chance = 35 },
        new() { Area = "highlands", Kind = ObjectKind.Rock, Item = "granite", Chance = 35 },
        new() { Area = "hollow", Kind = ObjectKind.Rock, Item = "granite", Chance = 35 },
        new() { Area = "frostpeak", Kind = ObjectKind.Rock, Item = "granite", Chance = 35 },
        new() { Area = "headland", Kind = ObjectKind.Rock, Item = "granite", Chance = 25 },
        new() { Area = "dunes", Kind = ObjectKind.Rock, Item = "granite", Chance = 25 },
        new() { Area = "volcano", Kind = ObjectKind.Rock, Item = "granite", Chance = 30 },
        new() { Area = "mine", Kind = ObjectKind.Rock, Item = "granite", Chance = 25, Floor = 5 },
    ];
}
