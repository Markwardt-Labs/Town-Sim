namespace Markwardt.TownSim;

/// <summary>The wanderers who set up a cart on the plaza on the weekdays the traveling merchant stays away, each with a stock of their own and one thing they want.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<VisitorInfo> Visitors { get; } =
    [
        new()
        {
            Id = "orla", Name = "Orla Pennyroyal", Weekdays = [1], Seasons = [Season.Spring, Season.Summer], Color = "e8a838",
            Greeting = "Seeds from four countries and a bad temper from one. Have a look, and mind the packets.",
            Thanks = "Fresh eggs! I will not ask where from. Here, two of my best, and do not plant them near the mint.",
            Stock = [new() { Item = "vanilla_seeds", Price = 340 }, new() { Item = "cacao_seeds", Price = 280 }, new() { Item = "fertilizer", Price = 18 }, new() { Item = "mulch", Price = 18 }, new() { Item = "bone_meal", Price = 62 }],
            Wants = "egg", WantsCount = 6, Gives = "vanilla_seeds", GivesCount = 2,
        },
        new()
        {
            Id = "wick", Name = "Brother Wick", Weekdays = [2], Phases = [DayPhase.Afternoon, DayPhase.Evening], Seasons = [Season.Fall, Season.Winter], Color = "c8c0a0",
            Greeting = "Lamps, candles and a blessing for dark evenings. The blessing is free. The lamps are not.",
            Thanks = "Honey for the bees' own chapel! Take this, and keep your light trimmed.",
            Stock = [new() { Item = "lamp_oil", Price = 30 }, new() { Item = "stone_lantern", Price = 60 }, new() { Item = "beeswax", Price = 120 }, new() { Item = "honey", Price = 190 }, new() { Item = "coal", Price = 40 }],
            Wants = "honey", WantsCount = 3, Gives = "lamp_oil", GivesCount = 8,
        },
        new()
        {
            Id = "dagny", Name = "Dagny Ironhand", Weekdays = [3], Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Color = "8c8c98",
            Greeting = "Bars, plates and bombs, all sound, none of it pretty. Ask about the bombs. Stand back while you ask.",
            Thanks = "Good coal. Honest coal. Take a few stones for your trouble, they ring when struck.",
            Stock = [new() { Item = "iron_bar", Price = 240 }, new() { Item = "copper_bar", Price = 100 }, new() { Item = "coal", Price = 42 }, new() { Item = "bomb", Price = 60 }, new() { Item = "iron_ore", Price = 65 }],
            Wants = "coal", WantsCount = 10, Gives = "geode", GivesCount = 2,
        },
        new()
        {
            Id = "fenwick", Name = "Fenwick Tallbottom", Weekdays = [4], Phases = [DayPhase.Morning], Seasons = [Season.Summer, Season.Fall], Color = "5c9cb0",
            Greeting = "Bait for every water and a tale for every bait. The shrimp are lively. The tales are mostly true.",
            Thanks = "Two good trout! I have been wanting to say something rude about a trout all week. Here, a spinner for the lot.",
            Stock = [new() { Item = "bait", Price = 8 }, new() { Item = "river_shrimp", Price = 14 }, new() { Item = "glow_grub", Price = 16 }, new() { Item = "curd_bait", Price = 18 }, new() { Item = "spawn_bait", Price = 20 }],
            Wants = "trout", WantsCount = 2, Gives = "spinner", GivesCount = 1,
        },
        new()
        {
            Id = "quill", Name = "Madame Quill", Weekdays = [1], Phases = [DayPhase.Afternoon, DayPhase.Evening], Seasons = [Season.Fall, Season.Winter], Color = "8c5ca8",
            Greeting = "Maps, ink and gossip, one mixed in with the others. The gossip is the better value.",
            Thanks = "A rune tablet! Do you know what this is worth? Neither do I. Take two scraps of a map and make something of them.",
            Stock = [new() { Item = "treasure_map", Price = 700 }, new() { Item = "map_fragment", Price = 450 }, new() { Item = "old_compass", Price = 520 }, new() { Item = "sea_chart", Price = 560 }],
            Wants = "rune_tablet", WantsCount = 1, Gives = "map_fragment", GivesCount = 2,
        },
        new()
        {
            Id = "moss", Name = "Little Moss", Weekdays = [2], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Spring, Season.Summer], Color = "6cac58",
            Greeting = "I found these myself. All of them. Some of them found me. Please do not squeeze the morels.",
            Thanks = "Daffodils! Mum loves daffodils! Here, a pasty. Do not tell her where you got it.",
            Stock = [new() { Item = "morel", Price = 260 }, new() { Item = "ramps", Price = 120 }, new() { Item = "chanterelle", Price = 230 }, new() { Item = "wild_strawberry", Price = 125 }, new() { Item = "fiddlehead", Price = 130 }],
            Wants = "daffodil", WantsCount = 5, Gives = "mushroom_pasty", GivesCount = 1,
        },
        new()
        {
            Id = "aldric", Name = "Aldric Saltweather", Weekdays = [3], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Color = "d8e4ec",
            Greeting = "Salt, rope and sea-wives' tales. A cart that smells of the harbor, and I will not apologize.",
            Thanks = "Shells! They sing when you hold them to your ear. Put this pearl to the same use.",
            Stock = [new() { Item = "sea_salt", Price = 40 }, new() { Item = "rope", Price = 26 }, new() { Item = "salt_cod", Price = 620 }, new() { Item = "sailcloth", Price = 240 }],
            Wants = "shell", WantsCount = 4, Gives = "pearl", GivesCount = 1,
        },
        new()
        {
            Id = "juno", Name = "Juno of the Hedges", Weekdays = [4], Seasons = [Season.Spring, Season.Summer, Season.Fall], Color = "88b858",
            Greeting = "Saplings, seedlings and the odd stray bird house. Everything here wants a good home.",
            Thanks = "Feathers! For my bird house lining. Take one of the houses. It is a very good house.",
            Stock = [new() { Item = "cherry_sapling", Price = 860 }, new() { Item = "bird_house", Price = 160 }, new() { Item = "flower_bed", Price = 80 }, new() { Item = "bird_bath", Price = 170 }, new() { Item = "birdseed", Price = 10 }],
            Wants = "feather", WantsCount = 3, Gives = "bird_house", GivesCount = 1,
        },
        new()
        {
            Id = "bellamy", Name = "Bellamy the Cartographer", Weekdays = [1], Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Color = "b87c48",
            Greeting = "Every map I sell is accurate to the best of my knowledge, which is considerable and also out of date.",
            Thanks = "A coin of the old kingdom! There is a hoard in the valley with your name on it. Two pieces of its map.",
            Stock = [new() { Item = "map_fragment", Price = 420 }, new() { Item = "treasure_map", Price = 680 }, new() { Item = "old_compass", Price = 500 }],
            Wants = "ancient_coin", WantsCount = 2, Gives = "map_fragment", GivesCount = 2,
        },
        new()
        {
            Id = "tallow", Name = "Tallow and Daughters", Weekdays = [2], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Fall], Color = "c8584c",
            Greeting = "Dyes, wool and candle-ends. We dye anything that stands still, and some things that do not.",
            Thanks = "Wool! Two girls to keep in yarn and not enough sheep. Take a pot of crimson.",
            Stock = [new() { Item = "dye_crimson", Price = 260 }, new() { Item = "wool", Price = 360 }, new() { Item = "linen_bolt", Price = 28 }, new() { Item = "stone_lantern", Price = 62 }],
            Wants = "wool", WantsCount = 2, Gives = "dye_crimson", GivesCount = 1,
        },
    ];

    /// <inheritdoc />
    public VisitorInfo? Visitor(int day)
    {
        Season season = (Season)((day - 1) / 28 % 4);
        List<VisitorInfo> calling = [.. Visitors.Where(visitor => visitor.Weekdays.Contains(day % 7) && visitor.Seasons.Contains(season)).OrderBy(visitor => visitor.Id, StringComparer.Ordinal)];
        return calling.Count == 0 ? null : calling[(day / 7) % calling.Count];
    }
}
