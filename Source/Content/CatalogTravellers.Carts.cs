namespace Markwardt.TownSim;

/// <summary>Twenty more wanderers who set up on the plaza on the weekdays the merchant stays away.</summary>
internal sealed partial class Catalog
{
    private IReadOnlyList<VisitorInfo> Wayfarers()
        =>
        [
            new()
            {
                Id = "pimm", Name = "Pimm Lowbrook", Trade = "Beekeeper", Weekdays = [1], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Spring, Season.Fall], Color = "e0b838",
                Greeting = "Honey, wax and a little salve for stings. The bees send their regards. They are not sorry.",
                Thanks = "Lavender! My girls will sing for a week. Take this, and mind where you sit.",
                Stock = [new() { Item = "honey", Price = 190 }, new() { Item = "beeswax", Price = 120 }, new() { Item = "propolis_salve", Price = 305 }, new() { Item = "bee_bread", Price = 530 }],
                Wants = "lavender", WantsCount = 5, Gives = "lavender_honey", GivesCount = 2,
            },
            new()
            {
                Id = "sorrel", Name = "Sorrel the Milliner", Trade = "Hat maker", Weekdays = [1], Seasons = [Season.Summer, Season.Winter], Color = "d8689c",
                Greeting = "A hat for every head and a head for every hat. Try the green one. No, the other green one.",
                Thanks = "Wool, and good wool! Here, a beanie. It was meant for a fisherman. He will not notice.",
                Stock = [new() { Item = "straw_hat", Price = 220 }, new() { Item = "scholar_hat", Price = 260 }, new() { Item = "earmuffs", Price = 180 }, new() { Item = "beret", Price = 200 }],
                Wants = "wool", WantsCount = 3, Gives = "fisher_beanie", GivesCount = 1,
            },
            new()
            {
                Id = "caspian", Name = "Caspian Wickham", Trade = "Lamp seller", Weekdays = [1], Phases = [DayPhase.Afternoon, DayPhase.Evening], Seasons = [Season.Spring, Season.Winter], Color = "f0c050",
                Greeting = "Lamps, oil and wicks that burn true. I have never sold a lamp I would not read by.",
                Thanks = "Beeswax, the clean kind. Take a pendant. It glows when you are not looking.",
                Stock = [new() { Item = "lamp_oil", Price = 30 }, new() { Item = "torch", Price = 20 }, new() { Item = "string_lights", Price = 140 }, new() { Item = "lamp_post", Price = 200 }],
                Wants = "beeswax", WantsCount = 2, Gives = "lantern_pendant", GivesCount = 1,
            },
            new()
            {
                Id = "netta", Name = "Netta Fairweather", Trade = "Kites and balloons", Weekdays = [1], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Summer, Season.Fall], Color = "58b8d8",
                Greeting = "Kites, bubbles and one very patient balloon. Hold the string. Hold it. There.",
                Thanks = "Feathers, and so many! I will make a tail for the big kite. Have a balloon.",
                Stock = [new() { Item = "bubble_wand", Price = 40 }, new() { Item = "toy_ball", Price = 30 }, new() { Item = "windsock", Price = 190 }, new() { Item = "balloon_bunch", Price = 160 }],
                Wants = "feather", WantsCount = 6, Gives = "balloon_bunch", GivesCount = 1,
            },
            new()
            {
                Id = "hob", Name = "Hob Mudlark", Trade = "Riverbed digger", Weekdays = [2], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Spring, Season.Summer], Color = "a08058",
                Greeting = "Clay, gravel and what the river forgot. Some days it forgets a lot.",
                Thanks = "Sea glass! Mine never comes out this green. Here, kaolin. Do not tell the potters I gave it away.",
                Stock = [new() { Item = "gold_pan", Price = 240 }, new() { Item = "clay", Price = 20 }, new() { Item = "kaolin", Price = 60 }, new() { Item = "gravel_path", Price = 8 }],
                Wants = "sea_glass", WantsCount = 4, Gives = "kaolin", GivesCount = 5,
            },
            new()
            {
                Id = "ysolt", Name = "Ysolt the Dyer", Trade = "Dyer", Weekdays = [2], Seasons = [Season.Fall, Season.Winter], Color = "c05878",
                Greeting = "Every colour I sell I stirred myself, and my hands are the proof. Do not shake them.",
                Thanks = "Elderflower, fresh! The purple will sing. Take a pot of crimson for the trouble.",
                Stock = [new() { Item = "dye_crimson", Price = 260 }, new() { Item = "linen_bolt", Price = 28 }, new() { Item = "cloth", Price = 605 }, new() { Item = "angora_cloth", Price = 705 }],
                Wants = "elderflower", WantsCount = 6, Gives = "dye_crimson", GivesCount = 1,
            },
            new()
            {
                Id = "bartholomew", Name = "Bartholomew Crumb", Trade = "Travelling baker", Weekdays = [2], Phases = [DayPhase.Morning], Seasons = [Season.Summer, Season.Winter], Color = "e8d098",
                Greeting = "Flour, oats and an oven on wheels. It is warm in here. Do come closer.",
                Thanks = "Milk, still cool! The porridge will be the better for it. Two bowls, with my compliments.",
                Stock = [new() { Item = "flour", Price = 70 }, new() { Item = "rye_flour", Price = 130 }, new() { Item = "cornmeal", Price = 135 }, new() { Item = "rolled_oats", Price = 80 }],
                Wants = "milk", WantsCount = 3, Gives = "honeyed_porridge", GivesCount = 2,
            },
            new()
            {
                Id = "linnet", Name = "Linnet Reedwhistle", Trade = "Bird keeper", Weekdays = [2], Seasons = [Season.Spring, Season.Fall], Color = "78b090",
                Greeting = "Feeders, houses and seed for every beak. Whistle first. They like manners.",
                Thanks = "Hazelnuts! The jays will be unbearable. Here is seed to match.",
                Stock = [new() { Item = "bird_feeder", Price = 100 }, new() { Item = "birdseed", Price = 12 }, new() { Item = "bird_house", Price = 120 }, new() { Item = "bird_bath", Price = 150 }],
                Wants = "hazelnut", WantsCount = 6, Gives = "birdseed", GivesCount = 10,
            },
            new()
            {
                Id = "greta", Name = "Greta Sandwell", Trade = "Curio collector", Weekdays = [2], Phases = [DayPhase.Afternoon, DayPhase.Evening], Seasons = [Season.Spring, Season.Winter], Color = "9c8cb8",
                Greeting = "Bones, coins and things that were once somebody's favourite. Handle with the tips of your fingers.",
                Thanks = "A fossil, and a handsome one. Take this arrowhead. It has seen more than I have.",
                Stock = [new() { Item = "fossil", Price = 300 }, new() { Item = "ancient_coin", Price = 280 }, new() { Item = "bone_comb", Price = 240 }, new() { Item = "pewter_cup", Price = 220 }],
                Wants = "fossil", WantsCount = 1, Gives = "flint_arrowhead", GivesCount = 1,
            },
            new()
            {
                Id = "tobit", Name = "Tobit Marrowby", Trade = "Bottle trader", Weekdays = [2], Seasons = [Season.Summer, Season.Fall], Color = "58a898",
                Greeting = "Bottles with notes in, bottles with nothing in, and one bottle I never open. Do not ask.",
                Thanks = "A message bottle! Unopened! You have no idea what you have done. Neither have I. Here.",
                Stock = [new() { Item = "message_bottle", Price = 130 }, new() { Item = "cork_bobber", Price = 255 }, new() { Item = "spinner", Price = 190 }, new() { Item = "treasure_hook", Price = 380 }],
                Wants = "message_bottle", WantsCount = 1, Gives = "treasure_hook", GivesCount = 1,
            },
            new()
            {
                Id = "perrin", Name = "Perrin Ashgrove", Trade = "Charcoal burner", Weekdays = [3], Seasons = [Season.Spring, Season.Fall], Color = "5c5458",
                Greeting = "Charcoal, kindling and a cough I have named. Stand upwind. Everyone should.",
                Thanks = "Good dry wood! The burn will be slow and sweet. Take a sack of char for the favour.",
                Stock = [new() { Item = "coal", Price = 42 }, new() { Item = "char", Price = 165 }, new() { Item = "torch", Price = 20 }, new() { Item = "bomb", Price = 60 }],
                Wants = "wood", WantsCount = 20, Gives = "char", GivesCount = 6,
            },
            new()
            {
                Id = "ilsabet", Name = "Ilsabet Vane", Trade = "Weather seller", Weekdays = [3], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Summer, Season.Winter], Color = "88a8d8",
                Greeting = "Windcatchers, rods and a good forecast, free with every purchase. It is usually right.",
                Thanks = "Skyberries! I have not tasted the high air in years. Take a bell. It rings before storms.",
                Stock = [new() { Item = "windcatcher", Price = 280 }, new() { Item = "lightning_rod", Price = 240 }, new() { Item = "windsock", Price = 190 }, new() { Item = "umbrella", Price = 90 }],
                Wants = "skyberry", WantsCount = 3, Gives = "storm_bell", GivesCount = 1,
            },
            new()
            {
                Id = "kestrel", Name = "Kestrel Dunmore", Trade = "Falconer", Weekdays = [3], Phases = [DayPhase.Morning], Seasons = [Season.Spring, Season.Summer], Color = "8c7048",
                Greeting = "Arrows, hides and a hawk who is judging you. She judges everyone. Do not take it personally.",
                Thanks = "A boar hide, and a thick one. I will cure it by the week's end. Here, a quiver of arrows.",
                Stock = [new() { Item = "arrow", Price = 4 }, new() { Item = "bow", Price = 300 }, new() { Item = "trapper_hat", Price = 240 }, new() { Item = "hide_cap", Price = 200 }],
                Wants = "boar_hide", WantsCount = 2, Gives = "arrow", GivesCount = 20,
            },
            new()
            {
                Id = "marlowe", Name = "Marlowe Saltreed", Trade = "Fish pedlar", Weekdays = [3], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Fall, Season.Winter], Color = "4c88a8",
                Greeting = "Smoked, salted and pickled, and every one of them caught by someone I would trust with a boat.",
                Thanks = "Sea salt! The good grey kind. Take two smoked salmon, and do not say where they came from.",
                Stock = [new() { Item = "smoked_trout", Price = 260 }, new() { Item = "smoked_salmon", Price = 340 }, new() { Item = "pickled_mackerel", Price = 380 }, new() { Item = "net", Price = 200 }],
                Wants = "sea_salt", WantsCount = 4, Gives = "smoked_salmon", GivesCount = 2,
            },
            new()
            {
                Id = "thessaly", Name = "Thessaly Quince", Trade = "Fruit seller", Weekdays = [4], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Spring, Season.Summer], Color = "e88858",
                Greeting = "Fruit from three valleys and the dust of four roads. Taste first. Everyone should taste first.",
                Thanks = "A jar of jam, and homemade! Nobody makes me jam. Take a pear, and think of me.",
                Stock = [new() { Item = "cherry", Price = 90 }, new() { Item = "peach", Price = 155 }, new() { Item = "apricot", Price = 100 }, new() { Item = "plum", Price = 120 }],
                Wants = "jam_cherry", WantsCount = 1, Gives = "pear", GivesCount = 3,
            },
            new()
            {
                Id = "bodkin", Name = "Bodkin Hale", Trade = "Tinker", Weekdays = [4], Seasons = [Season.Winter, Season.Spring], Color = "787c88",
                Greeting = "Pots mended, hinges oiled, rope respliced. If it is broken, it is a conversation.",
                Thanks = "Stone! A good flat stone for the whetting. Here, rope, and I will not charge for the knot.",
                Stock = [new() { Item = "rope", Price = 40 }, new() { Item = "tarred_rope", Price = 70 }, new() { Item = "oakum", Price = 24 }, new() { Item = "tar_pitch", Price = 50 }],
                Wants = "granite", WantsCount = 3, Gives = "tarred_rope", GivesCount = 3,
            },
            new()
            {
                Id = "ferrol", Name = "Ferrol Quickstitch", Trade = "Travelling tailor", Weekdays = [4], Phases = [DayPhase.Afternoon, DayPhase.Evening], Seasons = [Season.Winter, Season.Fall], Color = "6c7cc0",
                Greeting = "Cloth by the bolt, thread by the mile, and a pin in every pocket. Hold still. Just measuring.",
                Thanks = "Wool, honest and thick. This will turn into a coat. Take some linen for the trouble.",
                Stock = [new() { Item = "cloth", Price = 605 }, new() { Item = "linen_bolt", Price = 28 }, new() { Item = "angora_cloth", Price = 705 }, new() { Item = "alpaca_cloth", Price = 1030 }],
                Wants = "wool", WantsCount = 4, Gives = "linen_bolt", GivesCount = 6,
            },
            new()
            {
                Id = "odalys", Name = "Odalys Marsh", Trade = "Herbalist", Weekdays = [4], Phases = [DayPhase.Morning, DayPhase.Afternoon], Seasons = [Season.Winter, Season.Summer], Color = "58a068",
                Greeting = "Tinctures, teas and the occasional truth. Most of it is good for you.",
                Thanks = "Nettle! Fresh and angry. Wonderful. Take a salve for the stings it will give you.",
                Stock = [new() { Item = "health_potion", Price = 180 }, new() { Item = "mint_herb", Price = 40 }, new() { Item = "rosehip", Price = 50 }, new() { Item = "honey_linctus", Price = 305 }],
                Wants = "nettle", WantsCount = 6, Gives = "propolis_salve", GivesCount = 1,
            },
            new()
            {
                Id = "rook", Name = "Rook Pelham", Trade = "Fiddler and chandler", Weekdays = [4], Phases = [DayPhase.Afternoon, DayPhase.Evening], Seasons = [Season.Winter, Season.Fall], Color = "9c5c78",
                Greeting = "Chimes, bells and a tune for any price you like. The tune is better than the price.",
                Thanks = "A good coin, and it rings true! I will play you out. Take a fork. It hums in A.",
                Stock = [new() { Item = "tuning_fork", Price = 280 }, new() { Item = "chime_bar", Price = 305 }, new() { Item = "bronze_bell", Price = 200 }, new() { Item = "windup_dancer", Price = 355 }],
                Wants = "ancient_coin", WantsCount = 1, Gives = "tuning_fork", GivesCount = 1,
            },
            new()
            {
                Id = "yrsa", Name = "Yrsa Coldwater", Trade = "Highland forager", Weekdays = [4], Seasons = [Season.Spring, Season.Fall], Color = "78a8b8",
                Greeting = "Berries from the snowline, nuts from the pass, and the kind of cold you can carry home in a sack.",
                Thanks = "Snow flower, still crisp! Take frostberries. They keep, which is more than I do.",
                Stock = [new() { Item = "frostberry", Price = 120 }, new() { Item = "pine_nut", Price = 80 }, new() { Item = "spruce_tips", Price = 40 }, new() { Item = "snow_flower", Price = 90 }],
                Wants = "snow_flower", WantsCount = 3, Gives = "frostberry", GivesCount = 4,
            },
        ];
}
