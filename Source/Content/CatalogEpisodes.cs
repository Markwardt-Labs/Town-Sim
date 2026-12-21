namespace Markwardt.TownSim;

/// <summary>The events that run over two or three mornings, each with a stage a day.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<EpisodeInfo> Episodes { get; private set; } = [];

    private List<LoreInfo> EpisodePages()
        => [.. Episodes.Select(found => Page("ep_" + found.Id, found.Name, "Seen over several days", found.Note))];

    private EpisodeStage Stage(string text, string? area = null, HappeningSpawn[]? spawns = null, HappeningBeast[]? beasts = null, HappeningParcel? parcel = null, HappeningVoice? voice = null, int money = 0)
        => new() { Text = text, Area = area, Spawns = spawns ?? [], Beasts = beasts ?? [], Parcel = parcel, Voice = voice, Money = money };

    private HappeningParcel Parcel(string from, string text, string gift)
        => new() { From = from, Text = text, Gift = gift };

    private HappeningVoice Voice(string villager, string text)
        => new() { Villager = villager, Text = text };

    private List<EpisodeInfo> BuildEpisodes()
        =>
        [
            new()
            {
                Id = "spring_thaw", Name = "The Spring Thaw", Area = "river", Seasons = [Season.Spring], Note = "The thaw raised the river over three mornings, and left its gifts on the bank when it fell.",
                Stages = [Stage("Meltwater is coming down the river, brown and fast, with driftwood in it.", spawns: [Spawn(ObjectKind.Forage, 5, 1, "driftwood", "cattail")], voice: Voice("finn", "The river is up. Keep to the high bank.")), Stage("The river has topped its banks, and the lower fields are a lake. Fish are in the grass.", spawns: [Spawn(ObjectKind.Forage, 5, 1, "carp", "perch")]), Stage("The water is going down, and the bank is strewn with silt and old things.", spawns: [Spawn(ObjectKind.DigSpot, 5, 1, "dig_spot")], parcel: Parcel("A Downstream Neighbor", "The river brought us your fence rail, and we are sending something back.", "honey"))],
            },
            new()
            {
                Id = "blossom_storm", Name = "The Blossom Storm", Area = "forest", Seasons = [Season.Spring], Weathers = [Weather.Rain, Weather.Storm], Note = "A blossom storm covered the forest in petals and stirred up everything with horns.",
                Stages = [Stage("A warm wind has stripped every blossom in the forest and laid them in drifts.", spawns: [Spawn(ObjectKind.Forage, 6, 1, "daffodil", "wild_mushroom")]), Stage("The beetles have come out of the drifts, big and bad tempered, and the forest is loud with them.", beasts: [Beast("stag_beetle", 5, true)], voice: Voice("elowen", "Petals everywhere, and the beetles with them.")), Stage("The petals are gone to mulch, and the bees are out in force.", spawns: [Spawn(ObjectKind.Forage, 5, 1, "honey", "blackberry")], parcel: Parcel("The Beekeeper", "A good year, after all that. A jar for the one who helped.", "blossom_honey"))],
            },
            new()
            {
                Id = "wandering_menagerie", Name = "The Wandering Menagerie", Area = "settlement", Seasons = [Season.Spring, Season.Fall], Note = "A menagerie passed through the valley, and left a few of its friends behind.",
                Stages = [Stage("A line of painted wagons is rolling in along the road, with a brass band.", voice: Voice("samira", "A menagerie! Hold your hats."), money: 80), Stage("The menagerie has pitched on the green, and every child in the valley is at the ropes.", parcel: Parcel("The Menagerie Master", "The little ones were a treat, thank you. A ticket for your trouble.", "honey_cake")), Stage("The wagons are gone, and a trail of strange feathers leads off into the woods.", area: "forest", spawns: [Spawn(ObjectKind.Forage, 4, 1, "feather", "hazelnut")])],
            },
            new()
            {
                Id = "summer_drought", Name = "The Dry Spell", Area = "marsh", Seasons = [Season.Summer], Weathers = [Weather.Sunny], Note = "A dry spell drained the marsh to its bones for three days, then rain came back.",
                Stages = [Stage("The marsh is shrinking, and the mud is cracking in plates.", spawns: [Spawn(ObjectKind.DigSpot, 4, 1, "dig_spot")]), Stage("The pools are gone, and the toads are out on the hard ground, short tempered and many.", beasts: [Beast("toad", 6, true)], voice: Voice("odile", "The marsh is thirsty. So am I.")), Stage("Rain is coming back to the marsh, and the frogs are already singing.", spawns: [Spawn(ObjectKind.Forage, 6, 1, "bog_myrtle", "cattail", "water_lily")])],
            },
            new()
            {
                Id = "corsair_scare", Name = "The Corsair Scare", Area = "coast", Seasons = [Season.Summer, Season.Fall], Note = "Raiders were rumored off the coast for three days, and left a chest of old coin on the sand.",
                Stages = [Stage("A sail was seen far off the coast, flying a flag nobody knows.", voice: Voice("halvard", "I counted forty oars. Do not go near the water.")), Stage("A landing party has come ashore on the beach. They have the look of people who expect to be fought.", beasts: [Beast("raider", 4, true)]), Stage("The sail has gone, and what the raiders buried is marked by their footprints in the sand.", spawns: [Spawn(ObjectKind.DigSpot, 5, 1, "dig_spot")], money: 250)],
            },
            new()
            {
                Id = "heat_wave", Name = "The Heat Wave", Area = "dunes", Seasons = [Season.Summer], Weathers = [Weather.Sunny], Note = "A heat wave baked the dunes for three days, and sent every beast there looking for shade.",
                Stages = [Stage("The dunes are shimmering by morning, and nothing moves on them.", spawns: [Spawn(ObjectKind.Forage, 4, 1, "cactus_fruit", "desert_rose")]), Stage("The heat has driven the jackals and scorpions out of the dunes and down toward the road.", beasts: [Beast("dune_jackal", 5), Beast("scorpion", 3, true)]), Stage("The heat has broken, and the sand is glassed in places where the sun was worst.", spawns: [Spawn(ObjectKind.Ore, 4, 3, "ore_iron"), Spawn(ObjectKind.DigSpot, 3, 1, "dig_spot")])],
            },
            new()
            {
                Id = "great_hunt", Name = "The Great Hunt", Area = "forest", Seasons = [Season.Fall], Note = "The hunters of the valley drove the forest for three days, and a prize boar was the end of it.",
                Stages = [Stage("Horns are sounding in the forest. The hunters are out, and the boar are running.", beasts: [Beast("boar", 4)], voice: Voice("sable", "Stay off the paths until the horn stops.")), Stage("The drive goes on, and the biggest boar of the year has been seen in the oaks.", beasts: [Beast("boar", 3, true)]), Stage("The hunt is over. The hunters have left a haunch and a tusk at the edge of the forest.", spawns: [Spawn(ObjectKind.Forage, 3, 1, "boar_hide", "bone")], parcel: Parcel("The Hunt Master", "The boar went down fairly. This is for those who kept clear of the path.", "cheese"))],
            },
            new()
            {
                Id = "harvest_moon_trade", Name = "The Harvest Moon", Area = "settlement", Seasons = [Season.Fall], Note = "The harvest moon rose huge over three nights, and every field gave a little more.",
                Stages = [Stage("The harvest moon rose huge over the valley last night, orange as a pumpkin.", spawns: [Spawn(ObjectKind.Forage, 5, 1, "blackberry", "hazelnut", "wild_mushroom")], voice: Voice("ione", "A full moon this close. Look up tonight.")), Stage("The moon is even bigger, and everyone is working by its light.", money: 120), Stage("The moon is setting at last. Something silver lies in the grass where it touched.", spawns: [Spawn(ObjectKind.Forage, 3, 1, "moonstone", "star_shard")])],
            },
            new()
            {
                Id = "fog_banks", Name = "The Fog Banks", Area = "coast", Seasons = [Season.Fall, Season.Winter], Weathers = [Weather.Rain], Note = "Fog sat on the coast for three days and brought the wrecks and the wreckers in with it.",
                Stages = [Stage("A fog has come in off the sea so thick the gulls are walking.", spawns: [Spawn(ObjectKind.Forage, 5, 1, "shell", "sea_glass", "driftwood")]), Stage("Something large is moving in the fog off the beach, and the surf sounds wrong.", beasts: [Beast("crab", 5), Beast("sand_skipper", 4, true)]), Stage("The fog has lifted, and a wreck stands where there was no wreck last week.", spawns: [Spawn(ObjectKind.DigSpot, 4, 1, "dig_spot")], money: 200)],
            },
            new()
            {
                Id = "long_frost", Name = "The Long Frost", Area = "frostpeak", Seasons = [Season.Winter], Note = "The long frost closed round Frostpeak for three days and woke what sleeps under the snow.",
                Stages = [Stage("A hard frost has come down on the peak, and every pool is glass.", spawns: [Spawn(ObjectKind.Forage, 4, 1, "ice_bloom", "snow_flower")]), Stage("The cold has driven the wolves down off the ridge, hungry and in packs.", beasts: [Beast("frost_wolf", 5, true)], voice: Voice("sable", "The wolves are coming down. Do not carry meat.")), Stage("The thaw has begun. Ore and old things show where the ice has gone.", spawns: [Spawn(ObjectKind.Ore, 4, 4, "ore_frost", "ore_iron")])],
            },
            new()
            {
                Id = "snowed_in", Name = "Snowed In", Area = "highlands", Seasons = [Season.Winter], Weathers = [Weather.Snow], Note = "The highlands were snowed in for three days, and the shepherds' signals brought the valley out to help.",
                Stages = [Stage("The highlands are under a fall of snow that no one saw the like of in years.", spawns: [Spawn(ObjectKind.Forage, 4, 1, "snow_flower", "holly")]), Stage("A shepherd's fire is burning on the ridge, three times, the signal for help.", parcel: Parcel("A Shepherd", "We were snowed in and you came. Take this, with our thanks.", "goat_cheese")), Stage("The drifts are going. Mountain goats have come down to the road, uneasy and thin.", beasts: [Beast("cliff_lynx", 3, true)])],
            },
            new()
            {
                Id = "ice_fair", Name = "The Ice Fair", Area = "river", Seasons = [Season.Winter], Note = "The river froze solid, and the whole valley held a fair on it for three days.",
                Stages = [Stage("The river has frozen across, and the ice rings under every step.", spawns: [Spawn(ObjectKind.Forage, 4, 1, "ice_bloom")]), Stage("Stalls are going up on the ice, and skaters are out in the hundreds.", money: 150, voice: Voice("tamsin", "Skates. Of course I made skates.")), Stage("The fair has packed up, and what was dropped on the ice is lying about for the finding.", spawns: [Spawn(ObjectKind.Forage, 4, 1, "ancient_coin", "sea_glass", "geode")], parcel: Parcel("The Fair Master", "A good fair, and a fine crowd. A little something for yours.", "spiced_cider"))],
            },
        ];
}
