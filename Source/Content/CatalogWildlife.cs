namespace Markwardt.TownSim;

/// <summary>The later birds, tide pool creatures and insects, filling the seasons, hours and shores the first ones left bare.</summary>
internal sealed partial class Catalog
{
    private List<BirdInfo> WildlifeBirds()
    {
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

        return
        [
            new() { Id = "dipper", Name = "Dipper", Seasons = [Season.Fall, Season.Winter, Season.Spring], Maps = ["river", "highlands"], Diet = ["bait", "crayfish"], Hint = "It bobs on the stones of a cold stream, and walks underwater after what lives there.", Weight = 8 },
            new() { Id = "snowy_owl", Name = "Snowy Owl", Seasons = [Season.Winter], Maps = ["highlands", "frostpeak"], Diet = ["egg", "smelt"], Hint = "A pale owl of the deep winter, out at dusk and not fussy about a cold fish.", Phases = [DayPhase.Evening], Weight = 3 },
            new() { Id = "sandpiper", Name = "Sandpiper", Seasons = [Season.Spring, Season.Fall, Season.Winter], Maps = ["coast", "isle", "marsh"], Diet = ["limpet", "mussel"], Hint = "It runs the tideline in short stitches, after whatever the sea has left.", Weight = 12 },
            new() { Id = "nightjar", Name = "Nightjar", Seasons = [Season.Summer, Season.Fall], Maps = ["forest", "ruins", "dunes", "marsh"], Diet = ["cricket", "katydid", "grasshopper"], Hint = "Only at dusk, and only for an insect somebody else went to the trouble of netting.", Phases = [DayPhase.Evening], Weight = 4 },
            new() { Id = "pelican", Name = "Pelican", Seasons = [Season.Summer, Season.Fall], Maps = ["coast", "isle"], Diet = ["mackerel", "tuna", "snapper"], Hint = "A great-billed sea bird that wants a fish bigger than a puffin's.", Weight = 5 },
            new() { Id = "cloud_lark", Name = "Cloud Lark", Seasons = all, Maps = ["skyholm"], Diet = ["skyberry", "honey"], Hint = "It sings from higher than the clouds, and drops down for something sweet.", Phases = [DayPhase.Morning, DayPhase.Evening], Weight = 10 },
            new() { Id = "cove_skua", Name = "Cove Skua", Seasons = all, Maps = ["corsair"], Diet = ["sardine", "mackerel", "bread"], Hint = "A brown thief of the cove, who takes what the buccaneers set down and sometimes forgets a coin.", Weight = 5, Trinkets = ["doubloon", "ancient_coin"] },
            new() { Id = "spoonbill", Name = "Roseate Spoonbill", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["mangrove"], Diet = ["crayfish", "snail", "bait"], Hint = "It sweeps its flat bill through the shallows of the reach, and looks very pink about it.", Weight = 8 },
            new() { Id = "ember_finch", Name = "Ember Finch", Seasons = all, Maps = ["cinder"], Diet = ["ash_peppers", "cinder_chili"], Hint = "A small red bird of the warm ash, with a taste for peppers that would trouble anyone else.", Weight = 10 },
            new() { Id = "ptarmigan", Name = "Rock Ptarmigan", Seasons = all, Maps = ["glacier"], Diet = ["frostberry", "cloudberry"], Hint = "A plump grouse the color of the floe it stands on, noticed mostly when it blinks.", Weight = 6 },
        ];
    }

    private List<TideInfo> WildlifeTidelings()
        =>
        [
            new() { Id = "rock_barnacle", Name = "Acorn Barnacle", Sight = "A crowd of white cones on the rock opens at the top, and a tiny feathered hand sweeps the water for crumbs.", Weight = 9 },
            new() { Id = "goby", Name = "Rock Goby", Sight = "A speckled little fish sits so still on the sand that it takes a moment to see it, and then it does not move at all.", Seasons = [Season.Spring, Season.Summer, Season.Fall], Weight = 7 },
            new() { Id = "urchin", Name = "Sea Urchin", Sight = "A purple urchin rolls slowly over the stones, wearing a bit of weed as a hat.", Seasons = [Season.Summer, Season.Fall, Season.Winter], Weight = 6 },
            new() { Id = "chiton", Name = "Gumboot Chiton", Sight = "A reddish plated oval clamps to a rock like a very small, very stubborn boot.", Seasons = [Season.Fall, Season.Winter, Season.Spring], Weight = 5 },
            new() { Id = "pipefish", Name = "Pipefish", Sight = "A green thread among the weed turns out to have eyes, and sways in time with the fronds around it.", Seasons = [Season.Spring, Season.Summer], Weight = 3 },
            new() { Id = "sunstar", Name = "Sun Star", Sight = "A star with far too many arms for its size sits in the cold water, looking pleased with itself.", Seasons = [Season.Winter], Weight = 3 },
            new() { Id = "feather_duster", Name = "Feather Duster Worm", Sight = "A fan of banded plumes rises from a tube in the rock, and shuts like an umbrella at the first shadow.", Maps = ["reef"], Weight = 8 },
            new() { Id = "cleaner_shrimp", Name = "Cleaner Shrimp", Sight = "A striped shrimp waves its white feelers, open for business, and a very patient fish is let off its parasites.", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["reef"], Weight = 6 },
            new() { Id = "lantern_anemone", Name = "Lantern Anemone", Sight = "A fleshy flower in the cave pool glows a faint green from inside, and curls its arms round a drifting crumb.", Maps = ["seacave"], Weight = 8 },
            new() { Id = "ghost_shrimp", Name = "Ghost Shrimp", Sight = "Something in the pool is made of glass, until it moves and turns out to have been a shrimp all along.", Seasons = [Season.Fall, Season.Winter, Season.Spring], Maps = ["seacave"], Weight = 5 },
        ];

    private List<(string Id, string Name, int Price)> WildlifeInsects()
        =>
        [
            ("crane_fly", "Crane Fly", 45),
            ("pill_bug", "Pill Bug", 35),
            ("glow_worm", "Glow Worm", 120),
            ("sand_hopper", "Sand Hopper", 40),
            ("mayfly", "Mayfly", 55),
            ("mountain_ringlet", "Mountain Ringlet", 80),
        ];

    private List<CritterInfo> WildlifeCritters()
    {
        DayPhase[] daytime = [DayPhase.Morning, DayPhase.Afternoon];
        DayPhase[] evening = [DayPhase.Evening];

        return
        [
            new() { Id = "crane_fly", Seasons = [Season.Winter, Season.Spring], Maps = ["settlement", "forest"], Phases = daytime, Weight = 10 },
            new() { Id = "pill_bug", Seasons = [Season.Fall, Season.Winter], Maps = ["settlement", "forest", "ruins"], Phases = evening, Weight = 10, Crawls = true },
            new() { Id = "glow_worm", Seasons = [Season.Summer], Maps = ["forest", "marsh", "ruins"], Phases = evening, Weight = 5, Crawls = true },
            new() { Id = "sand_hopper", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["coast", "isle", "headland"], Phases = evening, Weight = 12, Crawls = true },
            new() { Id = "mayfly", Seasons = [Season.Spring, Season.Summer], Maps = ["river", "marsh"], Phases = evening, Weight = 12 },
            new() { Id = "mountain_ringlet", Seasons = [Season.Summer, Season.Fall], Maps = ["highlands"], Phases = daytime, Weight = 8 },
        ];
    }
}
