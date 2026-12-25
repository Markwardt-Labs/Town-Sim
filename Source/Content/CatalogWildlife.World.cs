namespace Markwardt.TownSim;

/// <summary>More birds and insects for the areas and seasons that had few: geese on the river in fall, a night owl for the farm, waders for the marsh and coast, and small fliers and crawlers for the feeders and the nets.</summary>
internal sealed partial class Catalog
{
    private List<BirdInfo> WorldBirds()
    {
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

        return
        [
            new() { Id = "wood_pigeon", Name = "Wood Pigeon", Seasons = all, Maps = ["settlement", "forest"], Diet = ["wheat", "corn", "bread"], Hint = "A heavy gray pigeon with a white collar, loud on the roof and clumsy on the bough, and fond of the grain store.", Weight = 12 },
            new() { Id = "curlew", Name = "Curlew", Seasons = [Season.Fall, Season.Winter, Season.Spring], Maps = ["marsh", "coast"], Diet = ["snail", "mussel", "crayfish"], Hint = "A long curved bill probes the mud for what it is sure is there, and a bubbling call carries a mile over the flats.", Weight = 6 },
            new() { Id = "storm_petrel", Name = "Storm Petrel", Seasons = [Season.Summer, Season.Fall], Maps = ["headland", "isle"], Diet = ["sardine", "smelt"], Hint = "A small dark bird that dances over the swell at dusk, and has to be coaxed with something oily.", Phases = [DayPhase.Evening], Weight = 4 },
            new() { Id = "grey_goose", Name = "Greylag Goose", Seasons = [Season.Fall, Season.Winter], Maps = ["river", "marsh", "coast"], Diet = ["wheat", "corn", "oats"], Hint = "It comes down the river in a long, loud line, and stops where the stubble is.", Weight = 5 },
            new() { Id = "little_owl", Name = "Little Owl", Seasons = all, Maps = ["settlement", "forest"], Diet = ["egg", "cricket"], Hint = "A small round owl on the fence post, bold in the dusk and gone once the lamps are out.", Phases = [DayPhase.Evening], From = 1230, To = 1500, Weight = 4 },
            new() { Id = "steam_wagtail", Name = "Steam Wagtail", Seasons = all, Maps = ["hollow"], Diet = ["bait", "snail"], Hint = "It pumps its tail on the warm rocks of the hollow, and catches whatever the steam has woken.", Weight = 9 },
            new() { Id = "wheatear", Name = "Wheatear", Seasons = [Season.Spring, Season.Summer], Maps = ["dunes", "ruins", "highlands"], Diet = ["grasshopper", "cricket"], Hint = "A bright little bird that bobs on the top stone of a wall, and flashes a white rump when it goes.", Weight = 8 },
            new() { Id = "crossbill", Name = "Crossbill", Seasons = [Season.Fall, Season.Winter], Maps = ["forest", "highlands"], Diet = ["pine_nut", "hazelnut", "acorn"], Hint = "A red finch whose bill has crossed tips, hanging upside down in a cone as if it had been painted there.", Weight = 5 },
            new() { Id = "lapwing", Name = "Lapwing", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["highlands", "river", "marsh"], Diet = ["bait", "cricket", "snail"], Hint = "It tumbles across the field crying its own name, crested and green-black and not at all shy.", Weight = 8 },
            new() { Id = "avocet", Name = "Avocet", Seasons = [Season.Spring, Season.Summer], Maps = ["coast", "marsh", "isle"], Diet = ["crayfish", "snail", "limpet"], Hint = "A white wader with a bill that curves up like a hook, sweeping side to side through the shallows.", Weight = 6 },
        ];
    }

    private List<(string Id, string Name, int Price)> WorldInsects()
        =>
        [
            ("leafcutter_bee", "Leafcutter Bee", 50),
            ("scarlet_tiger", "Scarlet Tiger Moth", 90),
            ("water_boatman", "Water Boatman", 45),
            ("rove_beetle", "Rove Beetle", 40),
            ("bog_skipper", "Bog Skipper", 55),
            ("frost_midge", "Frost Midge", 70),
        ];

    private List<CritterInfo> WorldCritters()
        =>
        [
            new() { Id = "leafcutter_bee", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "forest", "highlands"], Phases = [DayPhase.Morning, DayPhase.Afternoon], Weight = 10 },
            new() { Id = "scarlet_tiger", Seasons = [Season.Summer, Season.Fall], Maps = ["forest", "ruins", "river"], Phases = [DayPhase.Evening], Weight = 6 },
            new() { Id = "water_boatman", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["river", "marsh"], Phases = [DayPhase.Morning, DayPhase.Afternoon], Weight = 10 },
            new() { Id = "rove_beetle", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["forest", "ruins"], Phases = [DayPhase.Evening], Weight = 10, Crawls = true },
            new() { Id = "bog_skipper", Seasons = [Season.Summer, Season.Fall], Maps = ["marsh", "coast"], Phases = [DayPhase.Morning, DayPhase.Afternoon], Weight = 8 },
            new() { Id = "frost_midge", Seasons = [Season.Winter], Maps = ["frostpeak", "highlands"], Phases = [DayPhase.Afternoon], Weight = 8 },
        ];
}
