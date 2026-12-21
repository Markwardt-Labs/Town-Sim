namespace Markwardt.TownSim;

/// <summary>The puzzles of the dungeon rooms and the wild country, with the steles that give their answers.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<PuzzleInfo> Puzzles { get; private set; } = [];

    private List<LoreInfo> PuzzlePages()
        => [.. Puzzles.Select(found => Page("puzzle_" + found.Id, found.Name, "Puzzle solved", found.Page))];

    private List<InscriptionInfo> PuzzleClues()
        => [.. Puzzles.Select(found => Carved("puzzle_" + found.Id, "puzzle", found.Clue))];

    private PuzzleInfo Flames(string id, string name, string[] glyphs, int[] order, string clue, string page, int chests, int money, string? area = null, string? item = null, int count = 1)
        => new() { Id = id, Name = name, Kind = PuzzleKind.Sequence, Parts = glyphs, Answer = order, Clue = clue, Page = page, Chests = chests, Money = money, Area = area, Item = item, Count = count };

    private PuzzleInfo Dials(string id, string name, string[] parts, int[] facing, string clue, string page, int chests, int money, string? area = null, string? item = null, int count = 1)
        => new() { Id = id, Name = name, Kind = PuzzleKind.Dials, Parts = parts, Answer = facing, Clue = clue, Page = page, Chests = chests, Money = money, Area = area, Item = item, Count = count };

    private List<PuzzleInfo> BuildPuzzles()
        =>
        [
            Flames("three_flames", "The Three Flames", ["sun", "moon", "star"], [1, 0, 2], "The moon wakes first, the sun after it, and the star keeps watch last.", "Three braziers stand before a stele in the mine, lit moon, sun and star, in that order. A chest opened behind the wall.", 1, 120),
            Flames("four_lamps", "The Four Lamps", ["sun", "moon", "star", "leaf"], [3, 2, 0, 1], "The leaf first, for the root. The star, for the night above it. The sun to follow, and last the moon.", "Four lamps lit leaf, star, sun and moon in that order brought a hidden door open in the deeper drifts.", 2, 220),
            Dials("heat_vents", "The Venting Statues", ["the first statue", "the second statue", "the third statue"], [1, 3, 0], "East, then west, then north. Face them as the sun goes and the rock will cool.", "Three statues in the Ember Depths, left facing east, west and north, let out the heat of a chamber and showed a cache.", 2, 320),
            Dials("frost_wheels", "The Frost Wheels", ["the left wheel", "the middle wheel", "the right wheel"], [2, 2, 0], "Two to the south, one to the north. The ice remembers its own melting.", "Three wheels of ice turned south, south and north opened a frozen door in the Rime Deeps.", 2, 360),
            Flames("dark_choir", "The Silent Choir", ["moon", "star", "leaf", "sun"], [0, 2, 1, 3], "Begin where the dark begins, with the moon. The leaf follows the star, and the sun comes last, and alone.", "Braziers lit moon, leaf, star and sun in the dark of the Abyss silenced a choir and unsealed a chest.", 2, 480),
            Flames("tomb_seals", "The Tomb Seals", ["sun", "leaf", "moon"], [2, 0, 1], "Rest the moon, wake the sun, and let the leaf grow over them both.", "Three seals lit moon, sun and leaf set the barrow's burial niche open.", 1, 160, null, "gate_key"),
            Dials("scribes_wheels", "The Scribe's Wheels", ["the first wheel", "the second wheel", "the third wheel", "the fourth wheel"], [0, 1, 2, 3], "Read it like the compass: north, east, south and west, one to a wheel.", "Four wheels turned to the points of the compass opened a niche in the barrow.", 2, 240),
            Dials("vault_valves", "The Valve Bank", ["the red valve", "the blue valve", "the green valve", "the brass valve"], [3, 3, 1, 0], "Two to the west, then east, then north. Do not ask what the valves are for.", "Four valves turned west, west, east and north let a pressure chamber of the Undervault open.", 2, 280),
            Flames("gear_lamps", "The Gear Lamps", ["star", "sun", "leaf"], [0, 2, 1], "Begin at the star, end at the sun, and put the leaf between them.", "Three gear lamps lit star, leaf and sun opened a stores room in the Undervault.", 1, 200, null, "gate_key"),
            Flames("grove_sigils", "The Grove Sigils", ["leaf", "moon", "sun"], [0, 1, 2], "Leaf, moon, sun: the way a day turns in the wood.", "Three sigil braziers lit leaf, moon and sun in the forest dropped a honeycomb from a hollow oak.", 0, 300, "forest", "honey", 3),
            Dials("statue_court", "The Statue Court", ["the eldest statue", "the scholar", "the soldier", "the child"], [2, 0, 3, 1], "The eldest looks to the south, the scholar to the north, the soldier west, the child east: each to what it loved.", "Four statues in the ruins turned to south, north, west and east dropped a sealed casket of old coin.", 0, 600, "ruins", "ancient_coin", 4),
            Dials("ridge_cairns", "The Ridge Cairns", ["the first cairn", "the second cairn", "the third cairn"], [1, 1, 3], "Two stones lean east, the last leans west. That is the way the wind blows here.", "Three cairns on the ridge leaned east, east and west pointed the way to a cache of fleece and cheese.", 0, 260, "highlands", "goat_cheese", 3),
            Flames("star_braziers", "The Star Braziers", ["star", "sun", "moon", "leaf"], [2, 0, 3, 1], "The moon in the evening, the star before dawn, the leaf at noon, the sun between.", "Four braziers lit moon, star, leaf and sun on the dunes opened a buried vault of the caravan masters.", 0, 520, "dunes", "desert_rose", 4),
            Dials("tide_wheels", "The Tide Wheels", ["the ebb wheel", "the flood wheel", "the slack wheel"], [3, 1, 2], "Out to the west, in from the east, and slack to the south. That is the tide.", "Three tide wheels set west, east and south drew a hidden chest from the sand of the coast.", 0, 340, "coast", "pearl", 2),
            Dials("spring_valves", "The Spring Valves", ["the left valve", "the right valve"], [0, 2], "One valve to the north, one to the south, and the water finds its way.", "Two valves in the hollow turned north and south set a hidden spring running and left a salt cache.", 0, 200, "hollow", "mineral_salts", 4),
            Flames("will_lamps", "The Will Lamps", ["moon", "leaf", "star"], [1, 2, 0], "The leaf first, then the star, then the moon: follow the light as it follows you.", "Three will lamps lit leaf, star and moon in the marsh coaxed a purse from the reeds.", 0, 280, "marsh", "black_pearl", 1),
            Dials("ice_mirrors", "The Ice Mirrors", ["the high mirror", "the low mirror", "the side mirror"], [2, 0, 1], "South, north and east, so the aurora is caught and held.", "Three mirrors of ice turned south, north and east held the aurora over Frostpeak and left a shard of star.", 0, 420, "frostpeak", "star_shard", 2),
        ];
}
