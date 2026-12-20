namespace Markwardt.TownSim;

/// <summary>The small gatherings between the great festivals, the letters the authored storyteller writes as the settlement grows, and the late missions.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<GatheringInfo> Gatherings { get; private set; } =
    [
        new()
        {
            Name = "Seed Swap",
            Invitation = "In the evening, hold a packet of seeds and swap it with a neighbor for another.",
            Prompt = "Swap seeds with",
            Done = "swapped seeds with",
            Reply = "A fair swap, and a fine one!",
            Closing = "The Seed Swap folds up its tables, and every pocket on the plaza rattles with something new to plant.",
            Quiet = "The Seed Swap ends with every packet still in its pocket.",
            Kinds = [ItemKind.Seed],
            Returns = ["radish_seeds", "strawberry_seeds", "tomato_seeds", "pepper_seeds", "parsnip_seeds"],
            Prize = "potato_seeds",
            PrizeCount = 4,
            Warmth = 70,
            Words = new Dictionary<string, string>
            {
                ["marigold"] = "Oh, a good plump one. I can hear it wanting to grow.",
                ["hazel"] = "Hay is not a seed, but I would swap you for it anyway.",
                ["rowan"] = "I plant a tree and do not see it fully grown. That is the joy of it.",
                ["elowen"] = "Plant it by the dark of the moon and tell no one where.",
                ["juniper"] = "This will be in a pie before the year is out. Do not ask which.",
                ["wren"] = "The pup ate the last packet. I have no proof, only a guilty tail.",
                ["lark"] = "Every seed hums a little. This one is in a minor key.",
                ["cassius"] = "A seed is a very small book that grows itself.",
            },
        },
        new()
        {
            Name = "Tide Day",
            Invitation = "In the evening, hold a shell, coral or something else from the shore and hang it on the plaza's line with a neighbor.",
            Prompt = "Hang it up with",
            Done = "hung a find from the shore with",
            Reply = "It looks lovely on the line. Thank you!",
            Closing = "The Tide Day garland hangs from the plaza lamps, and the sea air smells of salt and supper.",
            Quiet = "Tide Day ends with the line bare.",
            Kinds = [],
            Items = ["shell", "coral", "seaweed", "coconut", "sea_glass", "oyster", "mussel"],
            Returns = ["fruit_salad", "fish_stew", "bread"],
            Prize = "sea_salt",
            PrizeCount = 5,
            Words = new Dictionary<string, string>
            {
                ["finn"] = "Now that is a find. The tide gives and the tide takes, but mostly it gives.",
                ["halvard"] = "Hang it where the lamp catches it. Ships love a bit of sparkle.",
                ["samira"] = "In my country we string these on doors. Luck, and a little noise.",
                ["tamsin"] = "I wonder how it was made. I will not wonder aloud for long, I promise.",
                ["teasel"] = "A proper garland needs a bit of blue. This is a very proper blue.",
                ["yarrow"] = "Hot sand and cool water. That is all anyone really needs, with this on top.",
                ["isolde"] = "A trophy! Put it up front where the whole plaza can envy it.",
                ["mags"] = "I will log it as hung, with a note that it is pretty.",
            },
        },
        new()
        {
            Name = "Cider Day",
            Invitation = "In the evening, hold a fruit and bring it to a neighbor for the press.",
            Prompt = "Bring it to the press with",
            Done = "sent a fruit to the cider press with",
            Reply = "Into the press it goes. What a smell!",
            Closing = "The cider press is done, and a warm, spiced steam drifts over the plaza.",
            Quiet = "Cider Day ends with the press standing idle.",
            Items = ["apple", "pear", "pomegranate", "grape", "cranberry", "plum"],
            Returns = ["baked_apple", "cranberry_sauce", "berry_compote"],
            Prize = "spiced_cider",
            Warmth = 90,
            Words = new Dictionary<string, string>
            {
                ["juniper"] = "Fresh from the tree to the pot. I could weep. I will, after supper.",
                ["hazel"] = "The cows will want the pressings. They never say, but they always want them.",
                ["pell"] = "I carried a crate of these up the lane today. Some of them tried to leave.",
                ["bram"] = "The press needed a new screw. It has one. It is also happier.",
                ["odile"] = "Ferment it a week and it is a drink. Ferment it a month and it is a discovery.",
                ["orrin"] = "I have eaten an apple a day for sixty years. It has done nothing for my knee.",
                ["sable"] = "Smells like the last of the warm. The cold is coming. I can taste it.",
                ["ione"] = "The harvest moon is in this one. I would swear to it.",
            },
        },
        new()
        {
            Name = "Hearth Night",
            Invitation = "In the evening, hold wood or coal and add it to the plaza hearth with a neighbor.",
            Prompt = "Feed the hearth with",
            Done = "fed the plaza hearth with",
            Reply = "There. Now it will last until morning.",
            Closing = "The Hearth Night fire burns low and golden, and the whole plaza goes home warm.",
            Quiet = "The Hearth Night fire never catches, and everyone goes home early.",
            Items = ["wood", "coal", "holly", "pine_nut"],
            Returns = ["maple_candy", "mint_tea", "toasted_marshmallow"],
            Prize = "mint_tea",
            PrizeCount = 2,
            Warmth = 60,
            Words = new Dictionary<string, string>
            {
                ["rowan"] = "Well-seasoned oak. I would know it in the dark, and tonight I am glad to.",
                ["bram"] = "Coal for the long burn and wood for the cheer. Mind your eyebrows.",
                ["hazel"] = "The animals are warm and the barn is shut. Now it is my turn.",
                ["wren"] = "The pup will sleep at this fire until spring. Do not tell him it is only winter.",
                ["lark"] = "A fire wants a song. It will have to put up with mine.",
                ["elowen"] = "Winter is for soup, silence and sitting very close to something warm.",
                ["finn"] = "There is nothing to catch tonight, and I do not mind. Not even a little.",
                ["hilde"] = "Closer to the flames, child. I will not say it twice, but I will glare.",
            },
        },
    ];

    /// <inheritdoc />
    public IReadOnlyList<RumorInfo> Rumors { get; } =
    [
        new() { Id = "rain_beans", From = "Marigold", Resident = "marigold", Season = Season.Spring, Weather = Weather.Rain, Gift = "salad", Text = "It rained all night and the bean poles are leaning like tired neighbors. I propped them up and told them it was only water. They are still not speaking to me." },
        new() { Id = "summer_noon", From = "Yarrow", Resident = "yarrow", Season = Season.Summer, Weather = Weather.Sunny, Text = "The pools are too hot to stand in by noon, so I have moved the baths to evening and put a hat on the kettle. Do come after dark. The steam is lovely by lamplight." },
        new() { Id = "fall_lane", From = "Pell", Resident = "pell", Season = Season.Fall, Gift = "baked_apple", Text = "The leaves buried the lane again, so I delivered by memory. I left your post under the third stone. If it has gone, a squirrel is reading your letters." },
        new() { Id = "winter_hush", From = "Elowen", Resident = "elowen", Season = Season.Winter, Weather = Weather.Snow, Gift = "mint_tea", Text = "The snow has made the whole marsh quiet. I stood for an hour and heard my own pulse. Come and hear yours. It is very restful, and a good deal less embarrassing than it sounds." },
        new() { Id = "storm_shingles", From = "Rowan", Resident = "rowan", Weather = Weather.Storm, Text = "The storm took three shingles off the workshop and, to be fair, returned one. I have it on the bench. If you find the other two on your roof, consider them a loan." },
        new() { Id = "fall_rain", From = "Juniper", Resident = "juniper", Season = Season.Fall, Weather = Weather.Rain, Gift = "berry_tart", Text = "Rain on the tavern roof is the best sound there is, and I will not hear otherwise. There is a tart in the window with your name drawn on the crust. It is a very bad drawing." },
        new() { Id = "first_islander", From = "A passing captain", Islanders = 1, Text = "Word has gone round the docks that a body from the islands has settled at your place and sleeps under a real roof. Half the harbor wants to know what you feed them. The other half already guessed: bread." },
        new() { Id = "islander_crowd", From = "Mags", Resident = "mags", Islanders = 3, Gift = "bread", Text = "Counted the island faces in your square three times and got three different answers. The fourth time I just waved at them all. It seems to be the safest sum." },
        new() { Id = "corsair_fire", From = "A passing captain", Island = "corsair", Level = 1, Gift = "sea_salt", Text = "Saw a fire burning on the shingle at Corsair Cove as we rounded the point. First light there since the buccaneers sank their own lantern. We steered by it and felt rather foolish about how glad we were." },
        new() { Id = "corsair_hall", From = "Isolde", Resident = "isolde", Island = "corsair", Level = 3, Text = "The hall at Corsair Cove has a roof, a flag and a heated argument over who gets to hold the door. I have settled it with a coin. The coin was mine, so it came up in my favor." },
        new() { Id = "mangrove_hut", From = "Fenna", Resident = "fenna", Island = "mangrove", Level = 2, Text = "A hut stands on Mangrove Reach now, and the herons have already claimed its roof. The crocodiles have taken a sulking interest. I have told them they may look but not lease." },
        new() { Id = "cinder_embers", From = "Pyra", Resident = "pyra", Island = "cinder", Level = 1, Text = "A camp at last on Cinder Isle. The waystone took the heat of the first night and did not so much as crack, which is more than I can say for my temper. Come and see the glow. It is not a fire, it is the island clearing its throat." },
        new() { Id = "glacier_warm", From = "Brisa", Resident = "brisa", Island = "glacier", Level = 2, Gift = "mint_tea", Text = "The hut on the floes holds its heat like a miser. Gerda sleeps by the stove and will not be moved. If you come, bring something warm, and bring a second one for her. She notices." },
        new() { Id = "corsair_captain", From = "Isolde", Resident = "isolde", Boss = "corsair_captain", Text = "They are telling the tale of the captain's fall in three taverns already, and in one of them you are nine feet tall. I did not correct them. Heroes ought to have good stories." },
        new() { Id = "rime_tyrant", From = "Hilde", Resident = "hilde", Boss = "rime_tyrant", Gift = "maple_candy", Text = "The floes went quiet the night the tyrant fell, and then a child laughed on the ice, and then a hundred. I thought you should know the ice sounds different now. Take a sweet for the road." },
        new() { Id = "leviathan_gone", From = "Halvard", Resident = "halvard", Boss = "leviathan", Text = "The lamp saw something huge go under the swell last night and then, nothing. The sea is quiet. The gulls seem impressed. I have decided to be, too." },
        new() { Id = "abyss_stilled", From = "Orrin", Resident = "orrin", Boss = "abyss_warden", Text = "The tremors in the deep mine have stopped. My knee, which has predicted every quake since I was young, has no opinion at all. I find that unsettling, and then I find it wonderful." },
        new() { Id = "ships_refit", From = "Finn", Resident = "finn", Ships = 2, Gift = "fish_stew", Text = "The refitted ships sit lower in the water and prouder on the swell. I stood on the pier for an hour and counted every seam. They are still mending the last. Come and have some stew while they work." },
        new() { Id = "ships_admiral", From = "Halvard", Resident = "halvard", Ships = 4, Text = "The Harbor Office ledger has a line for the fleet's finest hour. Somebody has to say it, so I will: four levels of refit, and every one of them a credit to your dock." },
        new() { Id = "armor_forge", From = "Bram", Resident = "bram", Armored = true, Text = "I saw you walk past the forge in that plate and the whole anvil stood up a little straighter. I do not say that of customers. I do not say it of anvils either, as a rule." },
        new() { Id = "big_town", From = "Pell", Resident = "pell", Residents = 20, Text = "Twenty doors on my round now, and I know every knock. Some of them are the same knock with different shoes. I am not telling which. Thank you for building a town worth the walk." },
        new() { Id = "bosses_three", From = "Sable", Resident = "sable", Bosses = 3, Text = "Three of the great beasts down and the forest is quiet enough to hear the hedgehogs argue. I found it unnerving at first. It is growing on me, like moss, but only a little." },
        new() { Id = "two_docks", From = "Samira", Resident = "samira", Docks = 2, Gift = "bread", Text = "Two docks and my ledger has a new column headed 'by sea'. It is the most interesting column. The camels have not yet been told. They will take it badly." },
    ];

    /// <inheritdoc />
    public GatheringInfo? Gathering(string? name)
        => name is null ? null : Gatherings.FirstOrDefault(known => known.Name == name);

    private List<MissionInfo> CalendarMissions()
        =>
        [
            new() { Title = "Sail to a far island", Counter = "islands", Target = 1 },
            new() { Title = "Raise an island hall", Counter = "outposts", Target = 1 },
            new() { Title = "Fell a boss", Counter = "bosses", Target = 1 },
            new() { Title = "Refit the ships twice", Counter = "ship_level", Target = 2 },
            new() { Title = "Claim five bounties", Counter = "bounties", Target = 5 },
            new() { Title = "Go out with five neighbors", Counter = "companions", Target = 5 },
        ];
}
