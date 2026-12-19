namespace Markwardt.TownSim;

/// <summary>Further small things that give the valley its voice: what turns up on a line, what is said about the weather, what the sea sends and who sits down to supper.</summary>
internal sealed partial class Catalog
{
    private List<string> FlavorJunk()
        => ["odd_sock", "rusty_key", "cracked_plate", "tangled_line", "bent_spoon"];

    private List<FishInfo> FlavorFish()
    {
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

        return
        [
            new() { Id = "wreck_grouper", Waters = ["corsair"], Seasons = all, Length = 100, Difficulty = 60, Weight = 12 },
            new() { Id = "mudskipper", Waters = ["mangrove"], Seasons = all, Length = 18, Difficulty = 40, Weight = 18 },
            new() { Id = "cinder_carp", Waters = ["cinder"], Seasons = all, Length = 60, Difficulty = 55, Weight = 14 },
            new() { Id = "floe_sprat", Waters = ["glacier"], Seasons = all, Length = 12, Difficulty = 35, Weight = 22 },
            new() { Id = "lanternfish", Waters = ["sea"], Seasons = all, Length = 20, Difficulty = 45, Weight = 20 },
            new() { Id = "lode_minnow", Waters = ["mine"], Seasons = all, Length = 10, Difficulty = 30, Weight = 20 },
            new() { Id = "frost_dace", Waters = ["settlement", "river", "forest"], Seasons = [Season.Winter], Length = 22, Difficulty = 35, Weight = 14 },
        ];
    }

    private List<string> FlavorRainbowFinds()
        => ["four_leaf_clover", "geode", "pearl"];

    private List<Present> FlavorShipGifts()
        =>
        [
            new("tar_pitch", 3),
            new("oakum", 6),
            new("cork_float", 4),
            new("fiber", 12),
        ];

    private List<MachineRecipe> FlavorMachines()
        =>
        [
            new() { Machine = "recycling_machine", Input = "odd_sock", Output = "fiber", Count = 4, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "odd_sock", Output = "wool", Weight = 1, Days = 1 },
            new() { Machine = "recycling_machine", Input = "rusty_key", Output = "iron_ore", Count = 2, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "rusty_key", Output = "copper_ore", Weight = 2, Days = 1 },
            new() { Machine = "recycling_machine", Input = "cracked_plate", Output = "clay", Count = 4, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "cracked_plate", Output = "kaolin", Count = 2, Weight = 1, Days = 1 },
            new() { Machine = "recycling_machine", Input = "tangled_line", Output = "fiber", Count = 5, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "tangled_line", Output = "rope", Weight = 2, Days = 1 },
            new() { Machine = "recycling_machine", Input = "bent_spoon", Output = "copper_ore", Count = 2, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "bent_spoon", Output = "iron_ore", Weight = 2, Days = 1 },
        ];

    private List<WeatherLine> FlavorWeatherLines()
        =>
        [
            new(Weather.Rain, "The rain has been at the roof since dawn. It does not seem to want anything."),
            new(Weather.Rain, "Good weather for ducks. They have said nothing, but they look smug."),
            new(Weather.Rain, "Everything is a darker green after rain. I did not know there were so many greens."),
            new(Weather.Rain, "I like a rain that drums. A drizzle is only a mood."),
            new(Weather.Storm, "The wind took my hat and my good opinion of the wind."),
            new(Weather.Storm, "Count the seconds between the flash and the roar. Then count them again, indoors."),
            new(Weather.Storm, "A storm like this rearranges the valley. We will find out what else tomorrow."),
            new(Weather.Snow, "The snow has muffled everything. Even the hens are whispering."),
            new(Weather.Snow, "Mind the ice by the well. It has been waiting all night for somebody."),
            new(Weather.Snow, "Fresh snow, and not one footprint but mine. I almost hate to walk on it."),
            new(Weather.Snow, "Everything is wearing a white hat today, even the fence posts."),
        ];

    private List<string> FlavorLanternLines()
        =>
        [
            "I folded mine twice, so the wish has to be small.",
            "It is lighter than it looks. Wishes usually are.",
            "Whatever you wished for, keep it to yourself. That is half of the magic.",
            "The water holds them up as if it had always meant to.",
            "Watch the ones that tilt. They carry the longest wishes.",
            "I wished for rain at harvest, then felt greedy and wished for sun.",
            "A little wax on the thumb is the price of a good lantern.",
            "Somebody's drifted into the reeds. Let it rest there. It is a good spot.",
        ];

    private List<HeldLine> FlavorHeldLines()
        =>
        [
            new("bloom", "Flowers in hand and the whole afternoon free. Now that is a plan."),
            new("bloom", "If those are for me, say so slowly, so I can enjoy it."),
            new("fish", "Is it still flapping? Do not let it flap at me."),
            new("fish", "I would ask which pond, but a fisher never tells."),
            new("bug", "Something in your hand just moved. Please do not tell me what."),
            new("bug", "Careful with the wings. They are all the fine print it has."),
            new("gem", "A stone like that deserves a better pocket."),
            new("gem", "You are holding a small sunrise. Mind you do not drop it."),
            new("food", "If you are going to hold that near me, you will have to share."),
            new("food", "That looks like it is trying to be eaten. Let it."),
            new("rod", "A rod and that look on your face. I know where you are going."),
            new("rod", "The fish have been notified, I expect."),
            new("hat", "That hat has seen things. It is not telling."),
            new("hat", "A hat like that changes a person's whole walk."),
            new("painting", "A picture, and not even in a frame. Brave."),
            new("painting", "Let me see it in better light. No, hold it there, that is perfect."),
        ];

    private List<BottleInfo> FlavorBottles()
        =>
        [
            new() { Text = "Day forty, still floating. If you are reading this, the cork held, and so did my optimism." },
            new() { Text = "I have lived on this rock for a year and named every crab. Please give my regards to the one called Gerald.", Gift = "shell", Count = 2 },
            new() { Text = "The trick with bait is to look relaxed. Fish can smell hurry. Here is the rest of mine, and you did not hear it from me.", Gift = "bait", Count = 8 },
            new() { Text = "A word on storms: they pass. A word on ships: they do not always. A word on tea: always bring it.", Gift = "tea", Count = 3 },
            new() { Text = "The lighthouse is not haunted. Its keeper only hums on the stairs, and the sea carries it a long way." },
            new() { Text = "My grandfather put a note like this in the water and it came back to him forty years later, from the other side. I hope yours is quicker." },
            new() { Text = "Sea glass is only a bottle that has had a long, hard think. Here is a bit of mine.", Gift = "sea_glass", Count = 2 },
            new() { Text = "Grow something you will not eat. A hedge, a rose, a ridiculous pumpkin. You will be glad of it in winter.", Gift = "pumpkin_seeds", Count = 3 },
            new() { Text = "The best pool on the river is the one you walk past on your way to the better one. Cast there once, out of fairness.", Gift = "smoked_carp" },
            new() { Text = "It is a great deal of paper for one hello. Hello.", Gift = "honey" },
            new() { Text = "The wind that brought you this also took my hat. We call it even.", Gift = "feather", Count = 2 },
            new() { Text = "A starfish waved at me once, or I had too much sun. I choose to believe the starfish." },
        ];

    private List<string> FlavorPages()
        =>
        [
            .. Pages.Take(4),
            "The first harvest filled one barrow. We paraded the barrow twice round the camp before anyone dared to eat it.",
            .. Pages.Skip(4).Take(2),
            "We hung a bell at the gate so that whoever comes in at dusk will be heard. It has rung on its own twice. Nobody has gone to see why.",
            .. Pages.Skip(6).Take(2),
            "The spring flood took the bridge rail and returned it a mile downstream, with a perfectly good boot still nailed to it. We are told this is how the river says thank you.",
            Pages[8],
            "Old Ness is teaching the children to read by candle. There are eleven candles left, and we have decided that is enough to be going on with.",
            .. Pages.Skip(9),
        ];

    private List<HiderInfo> FlavorHiders()
        =>
        [
            new() { Villager = "rowan", Invite = "Hide and seek? I know every cupboard in this valley. I built most of them.", Start = "Count to a good round number. I shall find a spot with sound joinery.", Found = "Found! And me thinking that was a load-bearing barrel.", Unfound = "Not a creak. That is craftsmanship.", Presents = ["plank", "daffodil"] },
            new() { Villager = "juniper", Invite = "Hide and seek? Well. The pie can wait ten minutes.", Start = "Count slowly. A very large pot makes a very good screen.", Found = "You found me by the smell of the bread, I suspect.", Unfound = "Ha! Not even the bread gave me away.", Presents = ["bread", "blackberry"] },
            new() { Villager = "hazel", Invite = "Hide and seek? The cows will not tell on me, and the goat cannot count.", Start = "No peeking. The goat is watching you, and she is a gossip.", Found = "Rumbled! It was the goat, wasn't it?", Unfound = "Nobody finds a farmer in the straw. It is a law of nature.", Presents = ["egg", "hazelnut"] },
            new() { Villager = "ione", Invite = "A game of hide and seek? I am very good at being overlooked.", Start = "Count steadily. I will be somewhere dim and well situated.", Found = "Oh, you found me. Brightly done.", Unfound = "Unobserved! Which is, after all, my whole field.", Presents = ["mint_herb", "hazelnut"] },
            new() { Villager = "odile", Invite = "Hide and seek? Give me a moment to cap a few flasks. There. Yes.", Start = "Count. If you hear a fizz, that is not me. Probably.", Found = "Found! Do not touch the flask I am sitting on.", Unfound = "Untraceable! I must note down how I did it.", Presents = ["mint_herb", "honey"] },
            new() { Villager = "teasel", Invite = "Hide and seek? I do so love a bolt of cloth to hide behind.", Start = "Count while I find a sleeve to disappear into.", Found = "Found by the thread. It is always the thread.", Unfound = "Not a stitch out of place, and not a soul found me.", Presents = ["rosehip", "wool"] },
        ];

    private List<AnglerInfo> FlavorAnglers()
        =>
        [
            new() { Villager = "samira", Points = [70, 90, 80, 60] },
            new() { Villager = "elowen", Points = [90, 110, 100, 70] },
            new() { Villager = "lark", Points = [80, 70, 90, 100] },
            new() { Villager = "ione", Points = [50, 60, 55, 120] },
        ];

    private List<SupperGuestInfo> FlavorSupperGuests()
        =>
        [
            new() { Name = "A drover", Sprite = "char_drover", Look = new() { Body = BodyType.Masculine, Skin = 2, Hair = 3, HairColor = 3, Eyes = 2, Beard = 2, Outfit = 2, OutfitVariant = 0, OutfitColor = 9, OutfitColor2 = 3, OutfitColor3 = 21 } },
            new() { Name = "A tinsmith", Sprite = "char_tinsmith", Look = new() { Body = BodyType.Feminine, Skin = 4, Hair = 9, HairColor = 2, Eyes = 3, Outfit = 5, OutfitColor = 13, OutfitColor2 = 0, OutfitColor3 = 18 } },
            new() { Name = "A shepherd", Sprite = "char_shepherd", Look = new() { Body = BodyType.Masculine, Skin = 1, Hair = 6, HairColor = 4, Eyes = 4, Beard = 1, Outfit = 3, OutfitVariant = 1, OutfitColor = 4, OutfitColor2 = 12, OutfitColor3 = 3 } },
            new() { Name = "A surveyor", Sprite = "char_surveyor", Look = new() { Body = BodyType.Feminine, Skin = 3, Hair = 11, HairColor = 6, Eyes = 2, Outfit = 8, OutfitColor = 18, OutfitColor2 = 3, OutfitColor3 = 0 } },
            new() { Name = "A ferryman", Sprite = "char_ferryman", Look = new() { Body = BodyType.Masculine, Skin = 5, Hair = 2, HairColor = 8, Eyes = 1, Beard = 3, Outfit = 1, OutfitVariant = 0, OutfitColor = 21, OutfitColor2 = 9, OutfitColor3 = 13 } },
            new() { Name = "A midwife", Sprite = "char_midwife", Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 13, HairColor = 5, Eyes = 3, Outfit = 6, OutfitColor = 0, OutfitColor2 = 13, OutfitColor3 = 4 } },
        ];

    private List<ArrangementInfo> FlavorArrangements()
        =>
        [
            new() { Id = "midsummer_eve", Name = "Midsummer Eve", Hint = "White froth, purple spikes and a poppy that carries its own sparks.", Reward = 200, Stems = ["elderflower", "lavender", "star_poppy"] },
            new() { Id = "gold_rush", Name = "Gold Rush", Hint = "Three yellows from three seasons, and no two the same yellow.", Reward = 200, Stems = ["daffodil", "sunflower", "saffron"] },
            new() { Id = "red_letter_day", Name = "Red Letter Day", Hint = "Red for spring, red for summer and red for the middle of winter.", Reward = 200, Stems = ["flame_tulip", "poppy", "holly"] },
            new() { Id = "dry_and_salty", Name = "Dry and Salty", Hint = "Two that grow where nobody sensible would plant anything.", Reward = 150, Stems = ["desert_rose", "sea_thrift"] },
            new() { Id = "last_of_the_year", Name = "Last of the Year", Hint = "The end of the fall beds and the first of the winter ones.", Reward = 150, Stems = ["aster", "pansy", "snow_flower"] },
        ];

    private List<DaydreamInfo> FlavorDaydreams()
        =>
        [
            new() { Id = "kite", Name = "Kite", Line = "A kite with no string is making the most of it." },
            new() { Id = "bell", Name = "Bell", Line = "A bell of cloud hangs there, and for once nobody is ringing it." },
            new() { Id = "key", Name = "Key", Line = "A cloud key, big enough for a very large door." },
            new() { Id = "balloon", Name = "Balloon", Line = "A balloon with no basket drifts over in good spirits." },
            new() { Id = "ladder", Name = "The Ladder", Season = Season.Spring, Line = "The Ladder leans on the spring sky, one rung short." },
            new() { Id = "scales", Name = "The Scales", Season = Season.Summer, Line = "The Scales hang level over the warm night, fair to everyone." },
            new() { Id = "kettle", Name = "The Kettle", Season = Season.Fall, Line = "The Kettle is on, with the whole fall sky to boil." },
            new() { Id = "sledge", Name = "The Sledge", Season = Season.Winter, Line = "The Sledge waits above the frost, pointing downhill." },
        ];
}
