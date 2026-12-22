namespace Markwardt.TownSim;

/// <summary>How the wild country round each place of the overworld and the isles is made.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, GrowthInfo> Growths { get; } = new Dictionary<string, GrowthInfo>
    {
        ["settlement"] = new()
        {
            Land = Ground.Grass,
            Hills = Ground.Cliff,
            Massif = true,
            Pond = Ground.Water,
            Patch = Ground.Dirt,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_oak"], Per = 70, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 28 },
                new() { Kind = ObjectKind.Bush, Items = ["bush"], Per = 9, Health = 4 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 8, Health = 2 },
                new() { Kind = ObjectKind.Forage, Items = ["daffodil", "wild_mushroom", "blackberry", "mint_herb"], Per = 5 },
            ],
        },
        ["forest"] = new()
        {
            Land = Ground.Grass,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Dirt,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_pine"], Per = 160, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 34 },
                new() { Kind = ObjectKind.Bush, Items = ["bush"], Per = 12, Health = 4 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 7, Health = 2 },
                new() { Kind = ObjectKind.Forage, Items = ["daffodil", "wild_mushroom", "blackberry", "mint_herb"], Per = 6 },
            ],
        },
        ["river"] = new()
        {
            Land = Ground.Grass,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Sand,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_oak"], Per = 55, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 32 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 10, Health = 2 },
                new() { Kind = ObjectKind.Bush, Items = ["bush"], Per = 7, Health = 4 },
                new() { Kind = ObjectKind.Forage, Items = ["daffodil", "wild_mushroom", "blackberry", "mint_herb"], Per = 5 },
            ],
        },
        ["ruins"] = new()
        {
            Land = Ground.Grass,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Stone,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_pine"], Per = 60, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 28 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 12, Health = 2 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 40, Health = 2, On = Ground.Stone },
                new() { Kind = ObjectKind.Ore, Items = ["ore_gold", "ore_crystal"], Per = 14, Health = 5, On = Ground.Stone },
            ],
        },
        ["coast"] = new()
        {
            Land = Ground.Sand,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Grass,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_palm"], Per = 40, Health = 6, Clustered = true, On = Ground.Grass },
                new() { Kind = ObjectKind.Tree, Items = ["tree_palm"], Per = 6, Health = 6 },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 20 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 9, Health = 2 },
                new() { Kind = ObjectKind.Forage, Items = ["shell", "coral", "seaweed", "coconut"], Per = 6 },
                new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 2 },
            ],
        },
        ["highlands"] = new()
        {
            Land = Ground.Alpine,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Scree,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_fir"], Per = 90, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 22, Health = 2 },
                new() { Kind = ObjectKind.Ore, Items = ["ore_iron", "ore_iron", "ore_gold"], Per = 6, Health = 4 },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 18 },
                new() { Kind = ObjectKind.Forage, Items = ["edelweiss", "mint_herb"], Per = 5 },
            ],
        },
        ["frostpeak"] = new()
        {
            Land = Ground.Snow,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Ice,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_snow"], Per = 75, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 18, Health = 2 },
                new() { Kind = ObjectKind.Ore, Items = ["ore_frost"], Per = 7, Health = 5 },
                new() { Kind = ObjectKind.Forage, Items = ["frostberry", "pine_nut", "frostberry", "pine_nut", "ice_bloom"], Per = 5 },
                new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 1 },
            ],
        },
        ["marsh"] = new()
        {
            Land = Ground.Mud,
            Hills = Ground.Cliff,
            Pond = Ground.Water,
            Patch = Ground.Grass,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_willow"], Per = 40, Health = 6, Clustered = true },
                new() { Kind = ObjectKind.Weed, Items = ["reeds"], Per = 45 },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 20 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 4, Health = 2 },
                new() { Kind = ObjectKind.Forage, Items = ["cattail", "lotus", "bog_myrtle"], Per = 6 },
                new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 1 },
            ],
        },
        ["dunes"] = new()
        {
            Land = Ground.Dune,
            Hills = Ground.Bluff,
            Pond = Ground.Water,
            Patch = Ground.Grass,
            Scatter =
            [
                new() { Kind = ObjectKind.Scenery, Items = ["cactus"], Per = 22 },
                new() { Kind = ObjectKind.Scenery, Items = ["desert_bones"], Per = 5 },
                new() { Kind = ObjectKind.Tree, Items = ["tree_palm"], Per = 45, Health = 6, On = Ground.Grass },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 16, Health = 2 },
                new() { Kind = ObjectKind.Ore, Items = ["ore_crystal", "ore_gold", "ore_gold"], Per = 5, Health = 5 },
                new() { Kind = ObjectKind.Forage, Items = ["cactus_fruit", "cactus_fruit", "cactus_fruit", "desert_rose"], Per = 4 },
                new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 4 },
            ],
        },
        ["hollow"] = new()
        {
            Land = Ground.Tuff,
            Hills = Ground.Bluff,
            Pond = Ground.Onsen,
            Scatter =
            [
                new() { Kind = ObjectKind.Scenery, Items = ["bamboo"], Per = 60, Clustered = true, Near = Ground.Bluff },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 8, Health = 2 },
                new() { Kind = ObjectKind.Ore, Items = ["ore_sulphur", "ore_saltcrust"], Per = 4, Health = 4 },
                new() { Kind = ObjectKind.Bush, Items = ["bush"], Per = 6, Health = 4 },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 14 },
                new() { Kind = ObjectKind.Forage, Items = ["steam_fern", "yuzu", "steam_fern", "onsen_cress"], Per = 7 },
                new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 2 },
            ],
        },
        ["volcano"] = new()
        {
            Land = Ground.Ash,
            Hills = Ground.Crag,
            Patch = Ground.Scree,
            Scatter =
            [
                new() { Kind = ObjectKind.Scenery, Items = ["basalt_columns"], Per = 10 },
                new() { Kind = ObjectKind.Scenery, Items = ["fumarole"], Per = 2 },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 16, Health = 2 },
                new() { Kind = ObjectKind.Ore, Items = ["ore_obsidian", "ore_obsidian", "ore_gold"], Per = 6, Health = 6 },
                new() { Kind = ObjectKind.Forage, Items = ["sulfur"], Per = 5 },
                new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 2 },
            ],
        },
        ["headland"] = new()
        {
            Land = Ground.Water,
            Hills = Ground.Cliff,
            Patch = Ground.Heath,
            Sea = true,
            Scatter =
            [
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 24, Health = 2, On = Ground.Heath },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 30, On = Ground.Heath },
                new() { Kind = ObjectKind.Bush, Items = ["bush"], Per = 10, Health = 4, On = Ground.Heath },
            ],
        },
        ["isle"] = new()
        {
            Land = Ground.Water,
            Hills = Ground.Cliff,
            Patch = Ground.Sand,
            Sea = true,
            Scatter =
            [
                new() { Kind = ObjectKind.Tree, Items = ["tree_palm"], Per = 40, Health = 6, On = Ground.Sand },
                new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 20, Health = 2, On = Ground.Sand },
                new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 20, On = Ground.Sand },
            ],
        },
    };

    /// <inheritdoc />
    public Cell Entry(string area, int x, int y)
    {
        if (Region(area) is not { } region)
        {
            return new Cell(x, y);
        }

        int[] reach = [x, region.Width - 1 - x, y, region.Height - 1 - y];
        return reach.Min() > 3 ? new Cell(region.X + x, region.Y + y) : Array.IndexOf(reach, reach.Min()) switch
        {
            0 => new Cell(region.X + x - region.Left, region.Y + y),
            1 => new Cell(region.X + x + region.Right, region.Y + y),
            2 => new Cell(region.X + x, region.Y + y - region.Top),
            _ => new Cell(region.X + x, region.Y + y + region.Bottom),
        };
    }
}
