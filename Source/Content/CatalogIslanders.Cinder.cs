namespace Markwardt.TownSim;

/// <summary>The villagers of Cinder's outpost: who they are, how they come to live in the valley, and everything that is said and made of them.</summary>
internal sealed partial class Catalog
{
    /// <summary>Builds the favors that raise the homes of the Cinder Isles villagers, which are listed with the other favors.</summary>
    /// <returns>All of them.</returns>
    private List<TaskInfo> CinderTasks()
        =>
        [
            new() { Id = "soot_cottage", Villager = "soot", Title = "Fixings for a cottage", Needs = Cost(("ember_pepper", 5)), Raises = 1 },
            new() { Id = "soot_house", Villager = "soot", Title = "Fixings for a house", Needs = Cost(("sulfur", 6), ("brick", 16)), Raises = 2, Home = 1 },
            new() { Id = "soot_villa", Villager = "soot", Title = "Fixings for a villa", Needs = Cost(("fire_opal", 1), ("slab", 12)), Raises = 3, Home = 2 },
            new() { Id = "varga_cottage", Villager = "varga", Title = "Fixings for a cottage", Needs = Cost(("clay", 12)), Raises = 1 },
            new() { Id = "varga_house", Villager = "varga", Title = "Fixings for a house", Needs = Cost(("obsidian", 6), ("brick", 18)), Raises = 2, Home = 1 },
            new() { Id = "varga_villa", Villager = "varga", Title = "Fixings for a villa", Needs = Cost(("cinder_core", 2), ("slab", 14)), Raises = 3, Home = 2 },
            new() { Id = "pyra_cottage", Villager = "pyra", Title = "Fixings for a cottage", Needs = Cost(("coal", 30)), Raises = 1 },
            new() { Id = "pyra_house", Villager = "pyra", Title = "Fixings for a house", Needs = Cost(("ember_shard", 6), ("brick", 20)), Raises = 2, Home = 1 },
            new() { Id = "pyra_villa", Villager = "pyra", Title = "Fixings for a villa", Needs = Cost(("cinder_core", 3), ("slab", 16)), Raises = 3, Home = 2 },
        ];

    /// <summary>Builds the scenes of the home favors of the Cinder Isles villagers.</summary>
    /// <returns>All of them.</returns>
    private List<PlayInfo> CinderTaskPlays()
        =>
        [
            Play(
                "soot_cottage",
                "soot",
                Say("soot", "Five ember peppers, warm on the stem. And a cottage. Wooden floor. Wood tells you nothing, you know. Stone will tell you the whole mountain's mood. Wood only creaks."),
                Say("soot", "I lay down on it the moment you left. Ear to the boards. Nothing. Not a tick, not a hiss. I lay there until I felt foolish, and then a while longer for good measure."),
                Emote("soot", "laugh"),
                Say("soot", "There is a shelf by the window, just wide enough for a pepper plant and a lump of sulfur. A home is two things, I decide. Something that grows, and something that reminds you what you came from."),
                Result(),
                Say("soot", "I will sleep on the floor tonight. Do not tell the bed. It has been very patient about it.")),
            Play(
                "soot_house",
                "soot",
                Say("soot", "Sulfur and good brick. The sulfur is for the dish by the bed. When the valley smells too clean I lift the lid, and for a breath I am at the outpost, annoyed at a draft."),
                Say("soot", "A house, then. It has a cellar, did you notice? A cellar is a floor with a floor under it. Stone, bare and cool, right at the bottom. I could weep."),
                Result(),
                Say("orrin", "Dig down far enough and there is always a mountain. Mine says good morning every time I breathe in."),
                Say("soot", "I put my palm flat on it. The valley is still. But it is not dead. Down there something turns over, very slowly, like a sleeper getting comfortable."),
                Say("soot", "Come down one evening. Bring nothing. I will show you where the cellar is listening.")),
            Play(
                "soot_villa",
                "soot",
                Say("soot", "A fire opal. Hold it to the window and there is a little flame sealed in it, going nowhere. I have a great deal of respect for a fire that has agreed to stay put."),
                Say("soot", "The villa is too big. I said so to the builder, to the roof and to a startled sparrow. Rooms I do not need keep happening, one after the other, like a sentence that will not end."),
                Result(),
                Say("soot", "But in the middle of the largest one there is a flagstone I asked for, bare and a little raised. Warm from the sun by noon. I will lie on it, and the ground will tell me it is a good day."),
                Emote("soot", "lookout"),
                Say("soot", "Eleven years I thought the opposite of danger was a quiet vent. I think now it might be a warm stone and a door left open for a friend. Mind the step.")),
            Play(
                "varga_cottage",
                "varga",
                Say("varga", "Twelve lumps of clay, damp and honest. A cottage. I had forgotten that a roof can be a plain thing and not a kiln's hat. The floor is flat, the walls are straight, nothing here is trying to cool."),
                Say("varga", "There is a bench by the stove, and it is mine. A bench to sit on and do nothing at. I counted my pulse at it for a minute. Sixty-one. A very slow firing."),
                Result(),
                Say("varga", "I thumbed a small bowl out of the clay before the sun was down. Lopsided. It will not hold soup. It holds whatever I put in it that I have no word for."),
                Say("varga", "Come for tea. Bring your own cup. Mine is the one with the thumbprint.")),
            Play(
                "varga_house",
                "varga",
                Say("varga", "Good brick, and six shards of obsidian to set in the sill. They catch the dawn and throw it across the floor, black glass with a red tongue. The old way of saying welcome."),
                Say("varga", "Now a house. There is a second room and in it, a table big enough to lay out an entire firing. I stood there with my arms spread, to feel how long a table could be."),
                Emote("you", "dance"),
                Say("varga", "You dance on my new floor. The boards do not mind. A kiln would have shouted about thermal shock, and the boards have taken it better."),
                Result(),
                Say("varga", "I think I have been hiding in the work. A house gives me somewhere to put the rest of a man. I shall have to find out what it is.")),
            Play(
                "varga_villa",
                "varga",
                Say("varga", "Two cinder cores, still glowing in the middle, like a thought nobody has finished. I have carried a hundred hot things in my hands. These I carry as if they were asleep."),
                Say("varga", "The villa has a room at the back with thick walls and no windows, and I have not yet told anyone what it is for. A small kiln. Mine. For nothing useful. For the pleasure of it."),
                Result(),
                Say("varga", "Thirty-four years I fired for the isles. Barrels, bottles, lenses for the lamps. This one will make a single cup a year, and I will not sell it, and if it is ugly I will love it."),
                Emote("varga", "heart"),
                Say("varga", "Come when it is cooled. Not before. You know the rule now. Everything is better for waiting, and so are you.")),
            Play(
                "pyra_cottage",
                "pyra",
                Say("pyra", "Thirty lumps of coal, black as a good coat. And a cottage. A hearth, small and square, with a flue I swept myself before the cart had left. Any soot in that chimney is a rumor, and I do not like rumors."),
                Say("pyra", "I laid the first fire. Three sticks, a twist of bark, a pinch of ash from the old hearth to remember it by. It caught on the second breath. I held my hands to it and said nothing. That is a prayer."),
                Result(),
                Say("pyra", "A chair by the flames, a hook for the poker, a niche for the clay pot I carried over the sea. It all fits. It looks as if it was always going to."),
                Emote("pyra", "heart"),
                Say("pyra", "There. The room is warm. Come in, and shut the door against the draft, and leave the rest of the world on the step.")),
            Play(
                "pyra_house",
                "pyra",
                Say("pyra", "Six ember shards, glowing in a bowl. They give a little warmth by themselves, like a cat that has had a very good week. And bricks. Twenty. All of them thoroughly fired."),
                Say("pyra", "A house has more than one hearth. Did you know that? A kitchen one. A bedroom one. A little one, in the hall, for people who come in cold. I wept at the third and blamed the smoke."),
                Say("juniper", "Three fireplaces. I shall need a good deal of flour to match. Is there a bakery in the plan or must I keep hinting?"),
                Result(),
                Say("pyra", "Ask her to bring bread by the hall one. I will keep the fire low and the kettle high. Nobody refuses anything in a warm hall, and bread is the least of it."),
                Say("pyra", "You have given me a house to heat. I did not know how thin I had worn until I started to fill it.")),
            Play(
                "pyra_villa",
                "pyra",
                Say("pyra", "Three cinder cores, and I put them in the great hearth myself. They do not burn. They remember burning. The hall sits around them like people around an old story."),
                Say("pyra", "The villa has a hearth you could roast a boat in. I measured. Then I lit a very small fire in the middle of it, just to see how that looked. It looked brave."),
                Result(),
                Emote("pyra", "lookout"),
                Say("pyra", "There is a seat by it for anyone cold. I will not ask who. It will be taken within a week, and I will bring a blanket and no questions, and that will be the whole of my work."),
                Say("pyra", "Forty years I kept one fire alight for a whole island. Now I keep a hall alight for a friend. It is the same flame, I think. It only had to be told it could travel.")),
        ];

    private List<VillagerInfo> CinderVillagers()
        =>
        [
            new()
            {
                Id = "soot", Name = "Soot", Role = "Vent Warden",
                Look = new() { Body = BodyType.Masculine, Skin = 8, Hair = 17, HairColor = 1, Eyes = 3, Outfit = 4, OutfitColor = 18, OutfitColor2 = 0, OutfitColor3 = 13 },
                Umbrella = "5a5652", SummerHat = "vent_mask",
                Cunning = 45,
                Personality = "Spare, watchful and softly spoken, treats the ground as a moody relative, sleeps on the floor to hear it, checks every pulse and every vent twice, names vents after the in-laws he would have disliked, dry in a way that sneaks up, uneasy with silence that has nobody behind it.",
                Backstory = "Read the vents of the Cinder Isles for eleven years and warned the outpost of the ground's moods, after a long quiet once lulled a camp into staying. Came to the valley when asked, and keeps checking the well for a pulse.",
                Story = "I read the vents for eleven years, until a quiet that was too long taught me what quiet is. Now I read your valley, which says nothing, and I am learning to hear that.",
                Offers = "Ember pepper seeds, coal and sulfur, steel bars and dragonfruit saplings, and gear for the vents and the hot ground.",
                Craft = "Vent", Lesson = "things for the vents and the hot ground",
                ArrivalCondition = "Asked to come at the Cinder Isles.",
                Island = "cinder", IslandLevel = 1,
                Pitch = "I read the vents. They say when the ground will cough. A place to sleep that is not above one, and I will watch them for you.",
                Loved = ["stuffed_pepper", "sulfur", "fire_opal"],
                Liked = ["ember_pepper", "ember_chili", "pepper", "coal", "ember_stew", "hearth_pie", "baked_potato", "roast_corn", "butter_tea", "coffee_cup", "obsidian", "ember_shard", "salamander_hide"],
                Disliked = ["slime_gel", "old_boot", "tin_can", "snow_flower", "frostberry"],
                Stock = [Sells("ember_pepper_seeds", 160), Sells("coal", 40), Sells("sulfur", 60), Sells("steel_bar", 750), Sells("dragonfruit_sapling", 1020)],
                Room = new() { Wall = "wall_brick", Floor = "floor_slate", Rug = "ochre" },
                Furniture = ["windsock", "stone_lantern", "lava_lamp", "hammock", "log_stool", "barrel"],
                Lines =
                [
                    "The vents are quiet. Do not trust that. Quiet is just thinking.",
                    "Ember pepper wants three things: sun, ash and nerve.",
                    "My name was longer once. The ash got it.",
                    "Lay your palm on the ground and count. Slow is good. Fast is a conversation you should leave.",
                    "I check the well twice a day. It has never once said anything. I admire the discipline.",
                    "I named the third vent Uncle Dorrin. He would have hated the name, and hated the vent more.",
                    "The ground here is gentle. It still makes me check the floor each time I stand.",
                    "Sleep with your ear to the boards and you will always know the weather underfoot.",
                    "People ask if I miss the isles. I miss being needed by the ground. The valley seems to manage without.",
                    "A vent that goes quiet is not resting. It is deciding.",
                    "I put a cup of water by the door each night. When it shivers, I move the beds.",
                ],
                Bloom = "dusk_sunflower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring thaw in a valley. Water moves under the ground and I keep mistaking it for a vent."),
                    new(Season.Summer, "Summer heat is honest. Heat I understand. It is the cold nights I distrust."),
                    new(Season.Fall, "Fall smells of smoke here, same as the isles. Different smoke. Kinder, somehow."),
                    new(Season.Winter, "Snow on warm ground makes steam. I stood and watched it a long time, out of respect."),
                    new(Season.Spring, "Spring in a valley is soft ground and softer people. I am still learning to walk on both."),
                    new(Season.Fall, "Fall, and the leaves come down like warnings. Nobody here seems alarmed. I envy them."),
                    new(Season.Summer, "Summer, and the valley is warm all by itself. It feels like cheating, and I am enjoying it."),
                    new(Season.Winter, "Winter, and snow on warm ground is a thing I had to be told about twice."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "mine_entrance", "listening at the mine mouth for the ground"),
                    new(DayPhase.Afternoon, "forest_edge", "testing the wind at the forest edge"),
                    new(DayPhase.Afternoon, "plaza", "sitting with his back to a sun-warmed wall"),
                    new(DayPhase.Evening, "tavern", "nursing a hot cup near the hearth"),
                    new(DayPhase.Evening, "home", "sleeping on the floor with one ear to the boards"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Ground is calm. I checked it twice and then once more to be rude."),
                    new(DayPhase.Afternoon, "Afternoon. Warm stone, light wind. A day for a warden to be bored in."),
                    new(DayPhase.Evening, "Evening. Everything is quiet. That is fine. I am practicing being fine with it."),
                    new(DayPhase.Morning, "Morning. The ground slept well, and so did I, mostly because it let me."),
                    new(DayPhase.Afternoon, "Afternoon. Everything is steady. I am trying not to be suspicious of it."),
                    new(DayPhase.Evening, "Evening. No tremors, no smoke. I will go to bed with one ear open anyway."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 9,
                Presents = [new("sulfur", 10), new("ember_pepper", 6), new("fire_opal", 1)],
                PostThanks = "your parcel came while I was on the stone with my ear down. Opened it there. Everything in it was warm. I lay a good while longer.",
            },
            new()
            {
                Id = "varga", Name = "Varga Kilnwright", Role = "Kiln Master",
                Look = new() { Body = BodyType.Masculine, Skin = 5, Hair = 1, HairColor = 11, Eyes = 3, Beard = 7, Outfit = 14, OutfitChoices = new("1"), OutfitColor = 21, OutfitColor2 = 0, OutfitColor3 = 3 },
                Umbrella = "7a3b2a", SummerHat = "kiln_cap",
                Cunning = 80,
                Personality = "Broad, slow-moving and exacting, speaks in short sayings about patience, cools everything slowly, tempers, glass and grudges alike, is quietly generous with what comes out of the fire, and has a dry humor that arrives a beat after the silence.",
                Backstory = "Fired glass on the Cinder Isles for thirty-four years from the black sand the vents leave. Once cracked a whole firing by opening the door in anger, and has counted to a hundred at every door since. Came to the valley when asked, to cool a few things properly.",
                Story = "I fired glass on the Cinder Isles for thirty-four years. I opened a door too soon once and lost the lot, and I have been learning to wait ever since.",
                Offers = "Glass and fired things from the kiln, obsidian pieces, and the teaching of patience at a hot door.",
                Craft = "Kiln", Lesson = "glass and fired things from the kiln",
                ArrivalCondition = "Asked to come at the Cinder Isles.",
                Island = "cinder", IslandLevel = 2,
                Pitch = "The island makes its own glass if you let it cool right. Give me a roof for the kiln and I will hand you what comes out.",
                Loved = ["obsidian", "kaolin", "ruby"],
                Liked = ["clay", "granite", "coal", "ale", "pale_ale", "ploughmans_plate", "hearth_pie", "bread", "iron_bar", "copper_bar", "cloud_amber", "fire_opal", "topaz", "crystal"],
                Disliked = ["slime_gel", "old_boot", "tin_can", "snow_flower", "frost_ore"],
                Room = new() { Wall = "wall_plaster", Floor = "floor_terracotta", Rug = "plum" },
                Furniture = ["kiln", "potters_wheel", "obsidian_obelisk", "glazed_vase", "clay_pot", "bench"],
                Lines =
                [
                    "Obsidian is only anger that learned patience.",
                    "Cool it slowly. Everything is better cooled slowly. Tempers, glass, grudges.",
                    "Take two. They are still warm. That is not a metaphor.",
                    "A kiln does not care how you feel. That is its whole charm.",
                    "Glass is a liquid that has agreed to be quiet. I respect any creature that can manage it.",
                    "A pot cracks when it is rushed. So does a friend.",
                    "I have burned my hands a thousand times. They have all forgiven me.",
                    "Good glass is mostly what you leave out. Anything you leave in, you must answer for.",
                    "Wait for the color. It always comes, and it is always a little different from what you hoped.",
                    "A kiln is a patient animal. Feed it right and it gives you glass. Feed it wrong and it gives you opinions.",
                    "Never hurry the cooling. I have wept over more cracked cups than I have drunk from.",
                ],
                Bloom = "desert_rose",
                SeasonLines =
                [
                    new(Season.Spring, "Spring damp gets into the clay. Everything wants a longer drying. So do I."),
                    new(Season.Summer, "Summer is a good kiln month. The air helps for once, and I do not have to argue with it."),
                    new(Season.Fall, "Fall light turns a bottle the color of tea. I could stare at that and forget the fire."),
                    new(Season.Winter, "A kiln in winter is the warmest room in the world. I am told my friends found that out."),
                    new(Season.Spring, "Spring, and the clay is soft as dough. Everything wants to take a shape. I say yes to every third thing."),
                    new(Season.Fall, "Fall, and I fire the big batches. Everything goes in clean and comes out changed, like a good journey."),
                    new(Season.Summer, "Summer. The valley is hot enough that the kiln seems embarrassed. I tell it to stand tall."),
                    new(Season.Winter, "Winter. Cold air is hard on glass. I wrap the pieces in wool, like small and fragile relatives."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "firing the first batch of the day"),
                    new(DayPhase.Afternoon, "market", "choosing sand and ash at the market"),
                    new(DayPhase.Afternoon, "plaza", "turning a cooled bottle in the light"),
                    new(DayPhase.Evening, "pond", "letting his head cool by the pond"),
                    new(DayPhase.Evening, "home", "cooling a pot slowly on the sill"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The kiln has been up longer than I. It keeps no opinions about it."),
                    new(DayPhase.Afternoon, "Afternoon. A batch is cooling. Do not breathe on it. Or breathe, but gently."),
                    new(DayPhase.Evening, "Evening. Everything is cooled that needs to be. That includes me. Mostly."),
                    new(DayPhase.Morning, "Morning. The kiln is warm and the glass is waiting. Neither has said a word."),
                    new(DayPhase.Afternoon, "Afternoon. A piece is cooling. Do not hurry it, do not breathe on it, do not ask."),
                    new(DayPhase.Evening, "Evening. Everything made today is made. The rest is waiting, and I am good at waiting."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 21,
                Presents = [new("obsidian", 6), new("kaolin", 6), new("obsidian_obelisk", 1)],
                PostThanks = "your parcel is on the annealing shelf and has not been touched. I shall open it when it has had time to settle. A gift ought to be allowed that.",
            },
            new()
            {
                Id = "pyra", Name = "Pyra Ashmantle", Role = "Fire Tender",
                Look = new() { Body = BodyType.Feminine, Skin = 3, Hair = 10, HairChoices = new("3"), HairColor = 17, Eyes = 3, Outfit = 5, OutfitColor = 0, OutfitColor2 = 3, OutfitColor3 = 4 },
                Umbrella = "b8402a", WinterHat = "ash_veil",
                Cunning = 60,
                Personality = "Warm, brisk and motherly in a way that scolds first, puts warmth before advice, speaks of fire as a patient to be nursed, careful with her hands and gentle about everyone else's, and fiercely unwilling to let a fire, or a person, go out.",
                Backstory = "Kept the first hearth of the Cinder Isles alight for forty years, carrying its coals in a clay pot whenever it moved. Once lost her temper over a fire that went out and learned that a relit flame is still the same flame. Came to the valley with the pot under her arm.",
                Story = "I kept one hearth alight for forty years, and I brought its coals over the sea in a pot. A fire can travel. I am proof, and so is the pot.",
                Offers = "Warmth and care for the worn and the hurt, ember hoods, and things that keep a fire and a body warm.",
                Craft = "Hearth", Lesson = "things that keep a fire and a body warm",
                ArrivalCondition = "Asked to come at the Cinder Isles.",
                Island = "cinder", IslandLevel = 3,
                Pitch = "Fire heals what it does not burn, and I am very careful about the difference. Give me a hearth in your hall.",
                Stock = [Sells("ember_hood", 2600)],
                Loved = ["ember_stew", "cinder_core", "hearth_pie"],
                Liked = ["coal", "ember_shard", "ember_pepper", "butter_tea", "winter_tonic", "mint_tea", "honey_cake", "fire_opal", "pumpkin_pie", "baked_apple", "baked_potato", "toasted_marshmallow", "marshmallow", "pumpkin_candy"],
                Disliked = ["slime_gel", "old_boot", "tin_can", "snow_flower", "ice_bloom"],
                Room = new() { Wall = "wall_roses", Floor = "floor_walnut", Rug = "teal" },
                Furniture = ["campfire", "rocking_chair", "cauldron", "floor_lamp", "torch", "chest"],
                Lines =
                [
                    "Stand by the coals. Warmth first, advice after.",
                    "Nobody ever froze to death at a good hearth. Nobody ever should.",
                    "There. You are lit from the inside again.",
                    "Hold your hands out. Further. Fire is shy of a closed fist.",
                    "A pot of coals and a spare blanket. That is all I carried over the sea, and it was enough.",
                    "Nobody goes out of my door cold. I will find you a scarf if I must borrow it from a stranger.",
                    "A fire wants feeding little and often. So do people.",
                    "Sit down. I will not ask questions. I will only put something hot in your hands and wait.",
                    "Ten thousand fires and not one of them ever lied. That is why I trust anyone who sits quietly beside one.",
                    "I kept a fire alive for nineteen days once, on pine cones and nerve. It is the proudest I have been.",
                    "You can tell a person by how they lay a fire. Fussy ones build towers. Brave ones build bonfires. I build neither. I build ones that last.",
                ],
                Bloom = "flame_tulip",
                SeasonLines =
                [
                    new(Season.Spring, "Spring, and I still keep one small fire going. The mornings do not know they are over."),
                    new(Season.Summer, "In summer a fire is a polite request. I make it quietly, and keep the kettle just warm."),
                    new(Season.Fall, "Fall is my season. Leaves, smoke, the first proper chill. Everyone suddenly remembers where I live."),
                    new(Season.Winter, "Winter. Good. Bring everyone you like. Bring the ones you do not. There is room by the coals."),
                    new(Season.Spring, "Spring, and the cold sneaks back for a visit. I leave one more log by the door than I think I need."),
                    new(Season.Summer, "Summer, and the stove sits cool and sulks. I give it a small fire now and then, to keep its feelings in order."),
                    new(Season.Fall, "Fall. The cold sets in politely and I am ready. Everything I own is either wool or on fire."),
                    new(Season.Winter, "Winter. People find me, then stay. That is how a good hearth works."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "raising the first fire of the day"),
                    new(DayPhase.Afternoon, "well", "drawing water for the kettle"),
                    new(DayPhase.Afternoon, "market", "choosing charcoal and kindling"),
                    new(DayPhase.Evening, "tavern", "feeding the tavern hearth"),
                    new(DayPhase.Evening, "home", "banking the coals for the night"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Come in out of that air. The kettle is on and the coals are friendly."),
                    new(DayPhase.Afternoon, "Afternoon. You have the look of a draft. Sit. Be warm. Then be useful."),
                    new(DayPhase.Evening, "Evening. The fire is low and happy. That is the best a fire can be, and so can you."),
                    new(DayPhase.Morning, "Morning. The embers lasted. I am pleased with them and slightly smug."),
                    new(DayPhase.Afternoon, "Afternoon. A fire is a small pet that never tires of you. I highly recommend one."),
                    new(DayPhase.Evening, "Evening. Come close. The coals have been saving their best glow for exactly now."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 3,
                Presents = [new("ember_shard", 6), new("cinder_core", 2), new("fire_opal", 1)],
                PostThanks = "your parcel is by the hearth, unwrapped, warming. Everything in it was better for the heat. Thank you. Come and be warm in return.",
            },
        ];

    private List<RecruitInfo> CinderRecruits()
        =>
        [
            new() { Villager = "soot", Intro = "The ground here never coughs. I do not like it. A tent near stone, steel for the vents and good coal, and I will listen for you.", Tent = Cost(("plank", 40), ("granite", 30), ("obsidian", 6)), TentGold = 800, Supplies = Cost(("coal", 40), ("sulfur", 10)) },
            new() { Villager = "varga", Intro = "A kiln wants three things: a dry roof, a patient man and good bricks. I have two. Raise the walls and the clay will do the rest.", Tent = Cost(("brick", 50), ("granite", 40), ("obsidian", 12), ("steel_bar", 4)), TentGold = 1500, Supplies = Cost(("coal", 60), ("clay", 30)), Brings = Cost(("obsidian", 6)) },
            new() { Villager = "pyra", Intro = "I carry a pot of coals older than most of your trees. A room with a hearth in it, and I will keep the whole valley's hands warm.", Tent = Cost(("beam", 30), ("slab", 20), ("obsidian", 20), ("cinder_core", 3)), TentGold = 2500, Supplies = Cost(("coal", 80), ("ember_stew", 4)) },
        ];

    private List<UpgradeInfo> CinderUpgrades()
        => [];

    private List<ErrandInfo> CinderErrands()
        =>
        [
            new() { Villager = "soot", Title = "A Better Vent Gauge", Hat = "vent_mask", Ask = "My gauge reads wind off a vent, and the needle has gone shy. Steel for a new spindle, crystal for the face and sulfur to test it on. Could you bring them?", Thanks = "Look at that needle. Honest as a dog. Take my spare mask, it has been through a bad day on the north vent and never once let in the smell.", Needs = Cost(("steel_bar", 3), ("crystal", 2), ("sulfur", 6)), Reward = 600 },
            new() { Villager = "varga", Title = "A Hotter Door", Hat = "kiln_cap", Ask = "The kiln door wants relining, and nothing in the valley will take the heat but good firebrick. Brick for the wall, kaolin for the glaze and coal to prove it. Would you?", Thanks = "There. It held. It will hold for ever or until I lose my patience, whichever is longer. Take my spare cap. It is cooked, so it will not do you harm.", Needs = Cost(("brick", 15), ("kaolin", 4), ("coal", 20)), Reward = 600 },
            new() { Villager = "pyra", Title = "A Fire That Lasts the Night", Hat = "ash_veil", Ask = "A hearth is only as good as its logs. Hardwood to burn slow, ember shards to hold the heat and a cinder core to hold the memory of it. Could you bring them?", Thanks = "Listen. No crackle, only breath. That is a fire at peace. Take my spare veil. It has kept the ash off my face for forty winters, and it will do the same for yours.", Needs = Cost(("hardwood", 15), ("ember_shard", 4), ("cinder_core", 2)), Reward = 600 },
        ];

    private List<CompanionInfo> CinderCompanions()
        =>
        [
            new() { Villager = "soot", Knack = CompanionKnack.Stone, Help = "Soot knows where stone is thin and where it wants to break, and every rock you break gives up a little more.", Joins = "Out under open sky? I will bring my rod. Rock is only a vent that has given up.", Leaves = "The well has been unattended for hours. I must go and count its silence." },
            new() { Villager = "varga", Knack = CompanionKnack.Tinker, Help = "Varga has a kiln master's eye for a finished batch, and empties every machine nearby that is done.", Joins = "A walk. Good. Everything in my life that needs me is cooling, so it can spare an hour.", Leaves = "A batch will have settled by now. I must go and not touch it." },
            new() { Villager = "pyra", Knack = CompanionKnack.Kettle, Help = "Pyra carries a pot of banked coals and a flask of something hot, and warms you when you are hungry or hurt: up to twice a day.", Joins = "Wait. Let me bank the hearth first. A fire left alone is a fire with opinions.", Leaves = "The coals are lonely. Mind how you go, and come back warm." },
        ];

    private List<KeepsakeInfo> CinderKeepsakes()
        =>
        [
            new() { Villager = "soot", Name = "vent log", Thanks = "My log! Eleven years of coughs, every one in pencil. The ground got away with something this week and I had nothing to prove it. Thank you." },
            new() { Villager = "varga", Name = "iron blowpipe", Thanks = "My pipe! Three fires old and not another will hold a gather true. I blew a bubble through a curtain rod meanwhile. Do not ask. Thank you." },
            new() { Villager = "pyra", Name = "bronze coal tongs", Thanks = "My tongs! I have been feeding the hearth with kitchen spoons, and the hearth has begun to look at me with pity. Thank you." },
        ];

    private List<ChoreInfo> CinderChores()
        =>
        [
            new() { Villager = "soot", Kind = ChoreKind.Fetch, Deed = "swept the vent mouths and brought back what the ash left", Finds = ["sulfur", "coal", "obsidian"], Count = 2 },
            new() { Villager = "varga", Kind = ChoreKind.Fetch, Deed = "raked the cooling bed and kept the pieces that cracked clean", Finds = ["obsidian", "granite", "clay"], Count = 2 },
            new() { Villager = "pyra", Kind = ChoreKind.Fetch, Deed = "banked the evening coals and picked out the best embers", Finds = ["ember_shard", "coal", "ember_pepper"], Count = 2 },
        ];

    private List<KindnessInfo> CinderKindnesses()
        =>
        [
            new() { Villager = "soot", Title = "Coal off the vents", Words = "Swept it from the vent mouths myself. Still warm. If it is cool, the vent has decided something.", Kind = KindnessKind.Gift, Item = "coal", Count = 30 },
            new() { Villager = "varga", Title = "Glass from the cooling bed", Words = "These cooled slowly. Take them while they are still sorry for themselves. They are sharp.", Kind = KindnessKind.Gift, Item = "obsidian", Count = 3 },
            new() { Villager = "pyra", Title = "Warmth from the hearth", Words = "Sit. Hands out. There. You are lit from the inside again, and you may argue with me when it has worn off.", Kind = KindnessKind.Heal },
        ];

    private List<ChatInfo> CinderChats()
        =>
        [
            new() { Villager = "soot", Opening = "Hush a moment. Listen. That is the valley breathing. It is slow, and I am nearly sure it likes me.", Closing = "Mind the ground on the way. It will not say so, but it noticed you." },
            new() { Villager = "varga", Opening = "The kiln is hot and the day is long. Both are agreeable. Sit where you can see the door.", Closing = "Go slowly. Whatever you are carrying will take it better." },
            new() { Villager = "pyra", Opening = "Come in. Shut the door. Hands out. We shall have the rest of the day in a minute.", Closing = "Take the warmth with you. It travels better than people think." },
        ];

    private List<PlayInfo> CinderPlays()
        =>
        [
            Play(
                "soot_intro",
                "soot",
                Say("soot", "Softly. Please. The ground is asleep and I should like it to stay that way until I have apologized for my boots."),
                Emote("soot", "lookout"),
                Say("soot", "Soot. Vent warden, Cinder Isles, eleven years at the outpost. The ground coughed twice the week your boat came in. You did not run. I wrote it in my log, with a small star."),
                Say("soot", "You asked me to come, and I came. And now the quiet is the strangest thing. No hiss. No tick under the stone. I keep feeling my own pulse to see whether I have gone deaf."),
                Say("orrin", "Quiet is what we call good, round here. The mountain has stayed put a few hundred thousand years. Mostly. There was a week."),
                Say("soot", "Then I must learn what quiet says. Everything talks. A vent in a good mood whistles low, like a man pretending to be casual. I would like to hear the valley's."),
                Say("soot", "Some of what I know goes into a tool. A gauge for the wind off a vent, a cloth for the face against the sulfur, a rod to ask the stone how it feels. Small things. They kept me breathing."),
                Teach(),
                Say("soot", "Come to the mine mouth, when you can. I will show you which way the valley breathes. No naked flame, mind. An old habit. I have kept it because it has kept me.")),
            Play(
                "soot_bond1",
                "soot",
                Say("soot", "For me? Nobody sends a warden anything. They send complaints. Occasionally a dead bird, as a warning. I am not certain how to hold it. Is there a wrong way?"),
                Say("soot", "Hm. Warm. I am always checking for warmth. If it is warm, it is awake. If it is cold, it has made a decision."),
                Ask(
                    Answer("heart", true, Say("soot", "You held it out in both hands, as though it might wake. Good manners, for the isles. I shall not forget it."), Spark("soot", "heart")),
                    Answer("lookout", false, Say("soot", "You looked at the horizon first. Everyone does, when they are new. The ground is under that, though. It always is."))),
                Say("soot", "People think wardens are grim. We are not grim. We are on call. The difference is mostly in the shoulders."),
                Say("soot", "I sleep on the floor. Always the floor. A bed is too far from the ground to hear it. The cook at the outpost said I was being dramatic. I said she was being a bed."),
                Say("soot", "Now you know my worst habit. Do not look so pleased about it. Well. A little pleased is allowed.")),
            Play(
                "soot_bond2",
                "soot",
                Say("soot", "Down. Flat on the stone, ear to it. Yes, I know how it looks. A vent warden at work looks like a man who has lost a coin."),
                Say("soot", "There. Hear the tick? That is the valley's old stone settling. Slow, like a sleeper's pulse. Fifty a minute. Very healthy. Almost insulting."),
                Say("soot", "I name my vents after the in-laws I should have disliked. The loud one was Uncle Orsk. The sulker, who goes off in the dead of night, was Aunt Marl. I never had in-laws. I have been thorough all the same."),
                Emote("you", "laugh"),
                Say("soot", "You laugh. Good. Nobody laughs at the outpost. They say a vent can hear it and take offense."),
                Ask(
                    Answer("heart", true, Say("soot", "Thank you for lying down in the dirt for a stranger's hobby. It is a very large kindness and I am bad at those."), Spark("soot", "heart")),
                    Answer("laugh", false, Say("soot", "Yes, the valley's stone has a sense of humor. I have decided. It ticks when I say something clever."))),
                Say("soot", "Next time I will show you the one thing a warden never shows. How to tell a vent is lying. Do not tell Aunt Marl.")),
            Play(
                "soot_bond3",
                "soot",
                Say("soot", "I have a fault, and since you are standing here I will hand it to you. I cannot sleep until I have checked every vent twice. In the valley there are none, so I check the well. Twice."),
                Say("soot", "Last night I caught myself at the cellar door at three, with a candle I had promised not to light, asking the dark whether it was all right. It said nothing. I thanked it."),
                Say("soot", "A warden who cannot rest is only a man with a stick. So I have a request, and it is a foolish one. Lie down beside me on the warm stone, and say nothing, for a count of a hundred."),
                Ask(
                    Answer("heart", true, Say("soot", "Sixty. Seventy. You are very still. I am not listening for anything. Eighty. Do you know, I cannot tell the difference between quiet and company."), Spark("soot", "heart")),
                    Answer("laugh", false, Say("soot", "Yes. Two grown people on a rock, trying to have nothing happen. Ninety. I think we are exceptional at it."))),
                Pause(2f),
                Say("soot", "A hundred. Nothing coughed. Nothing needed me. The sky stayed where it was. I shall have to do that again, in case it was a fluke."),
                Say("soot", "Thank you for being exactly as useless as I needed. It is the most restful hour I have had since I was a boy.")),
            Play(
                "soot_bond4",
                "soot",
                Say("soot", "You lay on the stone with me, so you shall have the whole of it. There was a year the vents went still. Three days. Not a tick, not a hiss. The camp below celebrated. They hung lanterns."),
                Say("soot", "I said it was wrong. I said a quiet that long is a held breath. Half of them listened. Half said I had spent too long underground and my ears had learned to complain."),
                Emote("soot", "lookout"),
                Say("soot", "The fourth morning, the ground coughed. All of it at once. The lower camp was ash by noon. My sister and her three were in the half that would not listen. I had been right, and I sat in it, being right, until dark."),
                Ask(
                    Answer("heart", true, Say("soot", "Yes. Thank you. Not for being sorry. For not telling me it was not my fault. Everyone says that, and I stop hearing them."), Spark("soot", "heart")),
                    Answer("wave", false, Say("soot", "A small wave, to the lower camp. I do that too, most mornings, in my head. It helps more than you would think."))),
                Say("soot", "That was when the ash took my name. I had too many of theirs to carry, so I kept the short one. It weighs less. A man can only hold so much on a long climb."),
                Say("soot", "I read the vents now because I cannot stand to be right a second time. Not because I am brave. Because I am tired of the lanterns.")),
            Play(
                "soot_bond5",
                "soot",
                Say("soot", "Hold out your hand. No, flat. I carved this on the boat over, with a knife that was not meant for it. A flat black stone with a hole bored through, the hole worn smooth by a vent."),
                Say("soot", "Hold it to your mouth and blow, gently. It whistles. That was the song the north vent made when it was well. If the whistle ever changes, you leave. It is the only thing I know that cannot be argued with."),
                Ask(
                    Answer("heart", true, Say("soot", "It sang for you. Of course it did. A little flat, but then so was the vent. I have not heard that sound in the valley once."), Spark("soot", "heart")),
                    Answer("dance", false, Say("soot", "Dancing to a stone whistle. The north vent would have been very pleased, and it was not easily pleased."))),
                Say("soot", "Keep it on your belt. Not to warn you. Valleys do not need warning. So that someone is always listening for you, even when I am not there to do it myself."),
                Emote("soot", "heart"),
                Say("soot", "That is the last thing a warden gives. Not the name, not the gauge. The ear. Wear it well, friend. The ground, and I, are on your side.")),
            Play(
                "soot_ask1",
                "soot",
                Say("soot", "Could you bring me {count} {item}? Nothing urgent. Everything near me is calm, which is its own sort of worry. It helps to have something to hold while I wait for the ground.")),
            Play(
                "soot_ask2",
                "soot",
                Say("soot", "I have been watching the well for a pulse and it keeps disappointing me. Might you find {count} {item} for my shelf? A man should have something that proves the world is warm.")),
            Play(
                "soot_ask3",
                "soot",
                Say("soot", "I do not ask for much. I ask for {count} {item}, and a little time on the stone beside you when it is done. The second is the thing I really mean, but the first is easier to say.")),
            Play(
                "soot_ask4",
                "soot",
                Say("soot", "At the outpost I would have gone myself. Here I send a friend. Bring me {count} {item} if it is within you. And mind the hour. I would rather you came home than were quick.")),
            Play(
                "soot_ask5",
                "soot",
                Say("soot", "The valley ticks in its sleep now, and I know its pulse by heart. Bring me {count} {item}, and I will sit with you on the warm stone. We will say nothing. It is how I say a great deal.")),
            Play(
                "varga_intro",
                "varga",
                Say("varga", "Do not touch the door. That is a kiln. That, beside it, is a kiln. The one behind is a kiln that has been told it is a bread oven. I have counted. A hand away from the latches, please."),
                Emote("varga", "lookout"),
                Say("varga", "Varga. Kilnwright. Thirty-four years I made glass on the Cinder Isles from the black sand the vents leave. People think you melt it. You do not. You persuade it."),
                Say("varga", "I asked the isles for a roof over a kiln and a stack of dry wood. You came with a boat and asked for me instead. I came. I looked back at the beach a good while. Glass remembers where it was made."),
                Say("rowan", "A kiln roof wants a gap at the ridge, or the heat has nowhere polite to go. I can build you that."),
                Say("varga", "A carpenter who knows where heat goes. I shall keep him in sight."),
                Say("varga", "The sand here is wrong. Too pale, too clean. Glass from it comes out honest and dull. For the other kind I want ash, soda, a fire I trust, and the patience of a mountain."),
                Say("varga", "Obsidian is the isles' own glass. It cooled itself in one afternoon, in a temper, and it has been sharp ever since. I make the opposite: glass that was allowed to take its time."),
                Teach(),
                Say("varga", "Stand back from the door. Truly. Everything beautiful in my trade was very nearly a burn.")),
            Play(
                "varga_bond1",
                "varga",
                Say("varga", "A gift in a stranger's hand is a hot coal. I learned to ask what is in it before I hold it. But you are not a stranger now, so I shall hold it, and be glad."),
                Say("varga", "Put it on the annealing shelf. It is the warmest shelf in the house, and everything that goes there comes out stronger. I do not know whether that applies to gifts. We shall see."),
                Ask(
                    Answer("heart", true, Say("varga", "You did not hurry. Not once. A person who can wait for a shelf is a person I could teach a kiln."), Spark("varga", "heart")),
                    Answer("laugh", false, Say("varga", "You laughed at an old man and his shelf. Good. A kilnwright who cannot be laughed at is only a very stiff pot."))),
                Say("varga", "People ask why I speak so slowly. I tell them it is from the heat. The truth is a word cooled too fast has a flaw in it, and I have spoken some very flawed words in my time."),
                Say("varga", "Sit, if you like. The kiln will be ready in four hours. I do nothing in the meantime. It is the hardest part of the craft."),
                Emote("varga", "heart"),
                Say("varga", "Here. Tea, in the one cup I own with a thumbprint. Do not read anything into it. It is only the cup that was nearest.")),
            Play(
                "varga_bond2",
                "varga",
                Say("varga", "Come closer. Put your hands behind your back. Now, look at the kiln mouth, and tell me the color. Not red. Not orange. Tell me what it is closest to."),
                Say("varga", "Honey. Yes. At honey, the glass will take a breath and let you shape it. Earlier, it fights. Later, it sags. Thirty-four years I have chased that single color."),
                Emote("varga", "laugh"),
                Say("varga", "My apprentice blew his first bubble and it came out a lopsided bird. He sold it as a duck at the harbor fair. Fetched three silver. I took a cut and told him nothing. A craft needs its legends."),
                Ask(
                    Answer("heart", true, Say("varga", "You said honey at once. I have never taught anyone who saw it first time. Come back tomorrow, and I will put a pipe in your hand."), Spark("varga", "heart")),
                    Answer("laugh", false, Say("varga", "A duck. Yes. It was a very fine duck. It has been displayed on a mantelpiece for thirty years and nobody has had the heart to correct it."))),
                Say("varga", "The color of honey, and an old man with nowhere to be. Very small things, and yet I have not found a better afternoon.")),
            Play(
                "varga_bond3",
                "varga",
                Say("varga", "A flaw, since you ask. I cannot leave a cooling piece. I have slept beside kilns for thirty years on a mat that has seen better decades. My back has opinions. I do not hear them."),
                Say("varga", "It is not the glass I fear for. It is that if I leave, it will crack the moment the door is shut, and I will not be there to see why. Not knowing is a worse thing than being wrong."),
                Say("varga", "So. I have a favor. There is a batch cooling behind that door. Sit with it for me while I walk to the pond. Do not open the door. Whatever you hear. Whatever it says."),
                Ask(
                    Answer("heart", true, Say("varga", "You stayed. You did not touch the door. I watched you from the pond, and my chest unlocked like a hinge. Thank you."), Spark("varga", "heart")),
                    Answer("lookout", false, Say("varga", "A good watcher looks out for the thing that is coming, not the thing that is. Keep that. It will save you a firing."))),
                Pause(1.5f),
                Say("varga", "I had not been to the pond in a year. The water was cold. The sky was large. Nothing cracked, and I stood there, feeling clumsy, as if I had been let out of a box."),
                Say("varga", "It was only one hour. But it was an hour in which something I loved was safe because of you, not me. I will not forget it.")),
            Play(
                "varga_bond4",
                "varga",
                Say("varga", "You watched the door for me, so I will tell you what I tell no one. My master had a kiln the size of a barn. Forty years of work, and a single firing left, in a mild spring. I was thirty. I was clever."),
                Say("varga", "I opened the door a quarter hour early to show off that I could judge it by the eye. A crack ran through every vessel, a hundred and twelve of them, like a rumor through a village."),
                Ask(
                    Answer("heart", true, Say("varga", "He stood there, my master, and looked at the ruin, and said, everything is better cooled slowly. Then he went to bed. That was the whole of his reproach."), Spark("varga", "heart")),
                    Answer("lookout", false, Say("varga", "You look away. So did I, for a year. It was kinder than looking at his face."))),
                Say("varga", "He never mentioned it again. That was worse than if he had shouted. I carried it for thirty years like a stone in my boot. I count to a hundred at every door because of it."),
                Pause(1.2f),
                Say("varga", "I kept one of the cracked bowls. It is on a shelf at home. A fine hairline in the glaze, running right across the lip. It is the most honest thing I own."),
                Say("varga", "Thank you for listening to an old man talk about a bowl. That is what I wanted. A person to hear it, and not to fix it.")),
            Play(
                "varga_bond5",
                "varga",
                Say("varga", "Come to the kiln. It is still. Do not speak yet. Stand there, where the heat can reach your hands. Yes. There."),
                Walk("varga", 1.5f, 1),
                Say("varga", "I fired this at dawn and did not open the door until you came. I counted to a hundred, then to a hundred more, then I stopped counting and simply stood. It is the first time in my life I have simply stood."),
                Say("varga", "Here. A drop of obsidian glass, no bigger than a plum. Black, with a red heart you can see only in the evening. It cooled in the shape it wanted. I did nothing at all, except let it."),
                Ask(
                    Answer("heart", true, Say("varga", "Hold it to the light and watch the red. That is thirty-four years of impatience, finally given something to do. It is yours."), Spark("varga", "heart")),
                    Answer("wave", false, Say("varga", "A wave across a quiet kiln. Quite right. We shall not shout at a thing that took this long to be born."))),
                Say("varga", "My master would have liked you. He liked anyone who stood still near fire. Few people do it properly. They look at their feet or the exit."),
                Emote("varga", "heart"),
                Say("varga", "Everything is better cooled slowly. Tempers, glass, grudges, friendships. I put the last one in the list just now. Do not tell the kiln.")),
            Play(
                "varga_ask1",
                "varga",
                Say("varga", "I need {count} {item}, if the day is kind. No hurry. A kiln is patient, and so am I, mostly on Tuesdays. Bring it when your hands are free and the weather is good.")),
            Play(
                "varga_ask2",
                "varga",
                Say("varga", "The next batch wants {count} {item}. I can make do without, but the glass would know. It always knows. Fetch it when you can, and tell it I tried.")),
            Play(
                "varga_ask3",
                "varga",
                Say("varga", "Forgive an old man for asking twice. {count} {item}. I could walk for it, but my knees file complaints, and you have a pleasant way of getting things done without making a fuss.")),
            Play(
                "varga_ask4",
                "varga",
                Say("varga", "You watched my door, so I owe you a thing, and I would rather ask than owe. Bring me {count} {item}, and stay for the opening. A cooling is best seen by two.")),
            Play(
                "varga_ask5",
                "varga",
                Say("varga", "I have been told that friends ask each other for small things, and the small things are a way of saying more. So: {count} {item}, please. And stay to see what comes out of the fire.")),
            Play(
                "pyra_intro",
                "pyra",
                Say("pyra", "Door shut, please. Drafts are a rude kind of guest. There. Now you may come in and be warm. Warmth first, advice after. That is the rule of my house and also of me."),
                Emote("pyra", "wave"),
                Say("pyra", "Pyra. Fire tender, Cinder Isles. Forty years I kept the first hearth alight, the one the whole island lit its own from. I carried the coals over the sea in a clay pot, under my arm, like a sleeping child."),
                Say("pyra", "You asked me to come, and I said yes before I had finished asking myself. A fire does not travel by being told it can. It travels because someone is willing to carry it, and walk slowly."),
                Say("juniper", "Three hearths in one hall, I hear. If you want a kitchen fire to match, I have a very large pot that has never been properly introduced to an ember."),
                Say("pyra", "Then bring the pot. Bring the pot and the whole table. Cooking is only another way of keeping a fire alive, and a good one. I will stoke it for you."),
                Say("pyra", "I know how to nurse a hurt as well as a flame. Kindling for the cold, warm cloth for the fever, an ember hood to keep the head sane. Small comforts. They are most of what medicine is."),
                Teach(),
                Say("pyra", "Come and sit by the coals when you are tired. Do not argue with me. Nobody who has argued with me has stayed cold, and nobody has stayed angry.")),
            Play(
                "pyra_bond1",
                "pyra",
                Say("pyra", "A present? For me? Put it by the hearth where I can see it. Oh, you are shy. Good. Shy people have the best taste, and the warmest hands."),
                Say("pyra", "Look at your fingers. Blue at the knuckle. You have been out in that wind without a glove, as if the wind had asked for an audience. Hold them out. Further. Fire is shy of a closed fist."),
                Ask(
                    Answer("heart", true, Say("pyra", "There. See the color come back. That is not me, that is you, finally letting go of the cold. I merely supplied the coals."), Spark("pyra", "heart")),
                    Answer("laugh", false, Say("pyra", "Laugh if you like. A wise woman once told me to scold the cold before it scolds you. I do both. It is very efficient."))),
                Say("pyra", "I am told I mother people. I deny it. I merely notice when someone is underdressed for the weather and the occasion."),
                Say("pyra", "Stay until the kettle sings. It will not take long. I have been training it since the summer, and it is shockingly obedient."),
                Emote("pyra", "wave"),
                Say("pyra", "And come again tomorrow. You need not bring anything. Bring your hands, and a bad mood if you must. I have room for both.")),
            Play(
                "pyra_bond2",
                "pyra",
                Say("pyra", "Hands off the poker, dear. That is not a toy. It is a promise I made to a fire, long ago, that I would never be careless with it. Watch. Three sticks, a twist of bark, a breath."),
                Say("pyra", "A fire is built, not lit. Anyone can light one. You have to lay the bed, leave it room to breathe, then feed it the way you would feed a shy animal. A little, often, with your hands open."),
                Emote("pyra", "lookout"),
                Say("pyra", "There it catches. Do you see? Not the flame, the pause just before. The fire deciding whether to stay. I live for that pause. It is the whole reason I became a tender."),
                Ask(
                    Answer("heart", true, Say("pyra", "You held your breath with me. Good. Most people puff at it, and then it dies, and they blame the wood."), Spark("pyra", "heart")),
                    Answer("lookout", false, Say("pyra", "You look up at the sky and not at the flame. That is how a fire learns it is not the only thing in the world. Do it again."))),
                Say("pyra", "Now it will stay. It always does, if you are patient at the pause. I tell my patients the same, and they never listen, and sometimes it works.")),
            Play(
                "pyra_bond3",
                "pyra",
                Say("pyra", "I have a flaw. I cannot sit while someone is cold. I have gone out in the snow to fetch a stranger a blanket, and caught a chill myself, and been very cross about it for a week."),
                Say("pyra", "It is a vanity, I think. If I am the one warming you, I am needed. If I am not needed, I am only a woman with a pot of coals and a spare chair."),
                Say("pyra", "So I have a request, and I am going to say it before I think better of it. Take the blanket. Put it round my shoulders. I will sit by my own fire like a guest. Just for a little."),
                Ask(
                    Answer("heart", true, Say("pyra", "Oh. That is a good weight. A very kind weight. I had forgotten that someone could do it for me. Do not let go too fast. I am thawing."), Spark("pyra", "heart")),
                    Answer("laugh", false, Say("pyra", "Yes, laugh. A tender being tended. The coals are shaking with it. Do not tell the pot."))),
                Pause(1.5f),
                Say("pyra", "It is very quiet, being looked after. I did not know it was so quiet. You did not need to say a word. I think that was the best part."),
                Say("pyra", "Thank you. Do not make a habit of it, or I shall have to learn to like it.")),
            Play(
                "pyra_bond4",
                "pyra",
                Say("pyra", "The hearth you saw at the outpost was not my first. The first was on the far side of the isles, in a stone hut, with an apprentice named Tolly. Eleven years he fed it. He was good. He was proud."),
                Say("pyra", "One night, a storm, I was at the sick house three miles off. Tolly slept. The fire went out. Forty years of one flame and an hour of sleep. I came home and found cold ash, and I said things to that boy I cannot take back."),
                Ask(
                    Answer("heart", true, Say("pyra", "He stood there and took it. Then he picked up the ash, and he asked me quietly whether it could be lit again. I said no, a fire cannot come back. He said, perhaps it is not the fire that matters."), Spark("pyra", "heart")),
                    Answer("lookout", false, Say("pyra", "You look away. Yes. So did I. I stared at the sea for a day, and it did not tell me anything useful."))),
                Say("pyra", "He lit it from a coal in my own pot. I had carried that pot to the sick house without thinking. The new fire was the old fire. It had only needed someone to forgive it enough to ask."),
                Pause(1.2f),
                Say("pyra", "Tolly left the next spring. I never told him he was right. I have been trying to tell somebody ever since, and you are the first person who sat still long enough.")),
            Play(
                "pyra_bond5",
                "pyra",
                Say("pyra", "Come in. Shut the door behind you. Mind the pot, it is the oldest thing in the room, and the warmest. Stand there. By the hearth, where the light is."),
                Walk("pyra", 2, 0),
                Say("pyra", "I have something for you. The pot, as it happens. Not all of it. A spoonful of the coals, in a small clay lamp, banked in ash. It is a piece of the first fire. Keep it on your own hearth."),
                Ask(
                    Answer("heart", true, Say("pyra", "It will not go out if you feed it a little at the end of every day. A spark, a twig, a kind word. That is all it asks, and all anyone does."), Spark("pyra", "heart")),
                    Answer("dance", false, Say("pyra", "You dance by the hearth. The coals pulse in time. They have not done that since the island. Thank you for reminding them."))),
                Say("pyra", "There is a fire in the valley that was lit on the other side of the sea, and now there are two. That is how it spreads. Not by being the biggest. By one being given away."),
                Emote("pyra", "heart"),
                Say("pyra", "Tolly was right. It is never the fire that matters. It is the one who asks to light it again. You asked me to come, and I came. Be warm, friend. You have more than earned it.")),
            Play(
                "pyra_ask1",
                "pyra",
                Say("pyra", "Could you bring me {count} {item}? I could fetch it myself, but I would have to leave the coals, and they sulk. Take your time. Warm yourself first, and then go.")),
            Play(
                "pyra_ask2",
                "pyra",
                Say("pyra", "I am short of {count} {item} for the hearth, and the hearth has begun to mutter. Would you? Eat something before you go. You look like a kettle that has not been filled.")),
            Play(
                "pyra_ask3",
                "pyra",
                Say("pyra", "Do not fuss. I should like {count} {item}, if you pass it by. And a seat by the fire when you are back. The fire is worth it, and I am told I am not bad company either.")),
            Play(
                "pyra_ask4",
                "pyra",
                Say("pyra", "A tender who asks is a tender who trusts. I trust you with this: bring me {count} {item}. Mind the weather, mind your hands, and come back to the coals before you are cold.")),
            Play(
                "pyra_ask5",
                "pyra",
                Say("pyra", "Friend, I need {count} {item}. I could pretend I do not. I am done pretending. Bring it to the hearth, and I will keep it warm for you, and the pot, and the whole long evening.")),
            .. CinderTaskPlays(),
        ];
}
