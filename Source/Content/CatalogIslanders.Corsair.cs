namespace Markwardt.TownSim;

/// <summary>The villagers of Corsair's outpost: who they are, how they come to live in the valley, and everything that is said and made of them.</summary>
internal sealed partial class Catalog
{
    private List<VillagerInfo> CorsairVillagers()
        =>
        [
            new()
            {
                Id = "mags", Name = "Mags Pennywhistle", Role = "Quartermaster",
                Look = new() { Body = BodyType.Feminine, Skin = 3, Hair = 9, HairChoices = new("1"), HairColor = 4, Eyes = 3, Outfit = 12, OutfitColor = 18, OutfitColor2 = 5, OutfitColor3 = 19 },
                Umbrella = "a8372c", SummerHat = "quartermaster_cap",
                Cunning = 85,
                Personality = "Dry, exact and thrifty, counts everything twice and says the number aloud, keeps a ledger with a column for the people she likes, never hands over so much as a button unwritten and is the softest touch aboard the moment nobody is looking.",
                Backstory = "Kept the stores of a privateer for forty years and never lost a barrel or a quarrel over a ration. When the crew went ashore at Corsair Cove she kept the camp's stores there, and came to the valley when somebody built her a roof and asked her to count it.",
                Story = "I kept a ship's stores for forty years and nobody ever went hungry unfairly. Then the ship stopped, and I found I still wanted something to count.",
                Offers = "Rope, plank, sea salt, bombs and lime saplings from her stores, and the knotting of every rope in the valley.",
                Craft = "Rope", Lesson = "things for the rope locker and the ship's stores",
                ArrivalCondition = "Asked to come at Corsair Cove.",
                Island = "corsair", IslandLevel = 1,
                Pitch = "Forty years counting other people's biscuits and nobody ever asked me to count my own. Give me a roof and I will keep the stores.",
                Loved = ["ship_biscuit", "doubloon", "pickled_mackerel"], Liked = ["rope", "sea_salt", "plank", "ale", "chowder", "rye_bread", "cornbread", "dried_fruit", "honey", "green_tea", "smoked_cod", "coffee_cup"], Disliked = ["slime_gel", "old_boot", "tin_can", "bat_wing"],
                Stock = [Sells("rope", 70), Sells("plank", 60), Sells("sea_salt", 50), Sells("bomb", 40), Sells("lime_sapling", 540)],
                Room = new() { Wall = "wall_panels", Floor = "floor_terracotta", Rug = "ochre" },
                Furniture = ["chest", "keg", "crate", "cask", "barrel", "brass_lamp"],
                Lines = ["Every crate is counted twice, once for the owner and once for the rats.", "Rope is cheap. Hope is cheaper. Buy the rope.", "A camp with no quartermaster is only a lot of people losing the same spoon.", "A biscuit that is still whole at the end of the week is a biscuit that has been disappointed in.", "Eleven chimneys, a crooked one, and not a single barrel labeled. I am going to enjoy this valley.", "I keep a column in the ledger for people I like. You are in it. Do not ask which line.", "Forty-one jars in the pantry, forty-one on the list. Peace of mind, labeled.", "Nothing is ever lost at sea. It is merely out of stock.", "Pay me what you owe, in full, in writing. Then I shall forgive it, in pencil.", "A well-run store is silent. It is only when something is missing that it starts to speak.", "Inventory is a love letter to the future. It says: here is what we have, and here is what we will not lose."],
                Bloom = "pansy",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. Everything sprouts and nothing is on the list. I allow it, on the understanding it will all be eaten."),
                    new(Season.Summer, "Summer is when the water goes quickest. Mind the barrels, and mind your own thirst."),
                    new(Season.Fall, "Fall is stocktaking. I am happier in fall than at any other time, and so are the rats."),
                    new(Season.Winter, "Winter, and the stores are full to the rafters. I have counted them four times today. It has been a very good day."),
                    new(Season.Spring, "Spring supplies come in all at once, and I shelve them like grievances: in order, and with feeling."),
                    new(Season.Summer, "Summer. Salt fish keeps, rope stretches, tempers fray. I count all three."),
                    new(Season.Fall, "Fall. The shelves are filling, and so is my heart, which is also a store of a kind."),
                    new(Season.Winter, "Winter. Every barrel counted, every jar labeled. A quartermaster dreams of nothing else."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "market", "counting the crates at the stalls"),
                    new(DayPhase.Afternoon, "post", "weighing the parcels"),
                    new(DayPhase.Afternoon, "plaza", "tallying the plaza benches"),
                    new(DayPhase.Evening, "tavern", "checking the kegs against the book"),
                    new(DayPhase.Evening, "home", "balancing the day's ledger"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. One sunrise, no shortages. Enter it in the good column."),
                    new(DayPhase.Afternoon, "Afternoon. Everything is where it was, and I know exactly where that is."),
                    new(DayPhase.Evening, "Evening. The day is balanced, give or take a pleasant surprise."),
                    new(DayPhase.Morning, "Morning. All crates present. All rats accounted for, though they would deny it."),
                    new(DayPhase.Afternoon, "Afternoon. I have counted the rope. It is longer than it was. I will not ask how."),
                    new(DayPhase.Evening, "Evening. The ledger balances. I will allow myself a small, private smile."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 9,
                Presents = [new("rope", 10), new("sea_salt", 8), new("doubloon", 1)],
                PostThanks = "your parcel arrived intact, correctly addressed and overweight by one pleasant surprise. I have entered it in the good column. Thank you.",
            },
            new()
            {
                Id = "tobias", Name = "Tobias Vane", Role = "Ship's Surgeon",
                Look = new() { Body = BodyType.Masculine, Skin = 2, Hair = 0, HairColor = 8, Eyes = 4, Beard = 3, Outfit = 9, OutfitColor = 6, OutfitColor2 = 0, OutfitColor3 = 3 },
                Umbrella = "3e5c76", WinterHat = "surgeon_cap",
                Cunning = 40,
                Personality = "Gentle, wry and unflappable, talks in a low steady voice while he works, treats every cut as a small problem to be solved without fuss, jokes about death so that others need not, and fusses over clean hands and fresh water.",
                Backstory = "Served as surgeon aboard a privateer and sewed up half the coast, friend and foe on one table. When the ship was gone and the war was over he had a bag, a needle and nobody bleeding, and came ashore wanting a clean table and a window.",
                Story = "I sewed up half this coast and was paid in doubloons, rum and one parrot. When the war ended nobody was left to bleed on my table, and I did not much like what that did to my hands.",
                Offers = "Salves, dressings and surgeon's remedies for the hurt, and a steady hand for anyone who limps home from the mine or the sea.",
                Craft = "Remedy", Lesson = "salves and dressings for the hurt",
                ArrivalCondition = "Asked to come at Corsair Cove.",
                Island = "corsair", IslandLevel = 2,
                Pitch = "I have sewn up half this coast and been paid in doubloons, rum and one parrot. A hut with a clean table, and I am yours.",
                Loved = ["honey", "mint_tea", "health_potion"], Liked = ["elderflower", "green_tea", "chowder", "kelp_broth", "mussel_soup", "cod_stew", "oyster_stew", "linen_bolt", "sea_salt", "lemonade", "rosehip_syrup", "apple", "bread"], Disliked = ["slime_gel", "old_boot", "tin_can", "toad_skin"],
                Room = new() { Wall = "wall_plaster", Floor = "floor_slate", Rug = "teal" },
                Furniture = ["workbench", "bookshelf", "wooden_bucket", "brass_lamp", "log_stool", "potted_fern"],
                Lines = ["Hold still. This will hurt me more than you. No it will not, hold still.", "Salt, a needle and a steady hand. The rest is sermons.", "You are in one piece. Mostly. Go and be careful elsewhere.", "Clean hands, clean water and a good night's sleep. I have prescribed it to the sea for twenty years and she still will not comply.", "A window over the table. That is all a surgeon asks. Light, and somebody to be gentle with.", "I have never lost a patient who followed my advice. I have lost some who followed their own, and they were very sorry about it.", "A good dressing is a promise: it will not fall off, and neither will you.", "Do not tell me where it hurts. Show me. Then tell me where it hurts. Then apologize.", "Everyone is dying of something eventually. I merely like to see it done slowly, and with decent tea.", "People are mostly mended by being listened to first. The needle is the second thing.", "A surgeon's greatest instrument is a calm voice. The rest of the bag is only a props department."],
                Bloom = "elderflower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring, and every fool is out chopping something. I keep the kettle warm."),
                    new(Season.Summer, "Summer sun. Drink water before you feel you need it. Afterward is a different kind of medicine."),
                    new(Season.Fall, "Fall fevers are coming. Wear a scarf, and do not argue with a man holding a needle."),
                    new(Season.Winter, "Winter is when the coughs arrive, politely, one at a time. I like a polite cough."),
                    new(Season.Spring, "Spring, and the first sunburns come in with the first sunny day, as dependable as swallows."),
                    new(Season.Fall, "Fall, and I check the honey stocks. A surgeon without honey is a man with a very small bag."),
                    new(Season.Summer, "Summer. Sunburn, splinters and one gentleman who ate a whole jar of chilies. Business is steady."),
                    new(Season.Winter, "Winter. Chilblains, coughs and long, kind conversations. It is the gentler half of the trade."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "well", "washing his instruments in fresh water"),
                    new(DayPhase.Afternoon, "work", "keeping a table that is mostly clean"),
                    new(DayPhase.Afternoon, "pond", "washing his hands again"),
                    new(DayPhase.Evening, "river_path", "walking with his hands behind his back"),
                    new(DayPhase.Evening, "home", "sharpening needles by lamplight"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. You look well. I looked, I could not help it. Breakfast, then."),
                    new(DayPhase.Afternoon, "Afternoon. Nobody has bled on me yet today. A good omen, and a little dull."),
                    new(DayPhase.Evening, "Evening. Drink some water and put your feet up. That is the whole of my advice, gratis."),
                    new(DayPhase.Morning, "Morning. Tea, then a look at everyone's hands. Do not be alarmed, I just like hands."),
                    new(DayPhase.Afternoon, "Afternoon. A good time to be well. I would stay that way if I were you."),
                    new(DayPhase.Evening, "Evening. The bag is packed and the day is closed. I would call that a success."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 17,
                Presents = [new("linen_wrap", 6), new("health_potion", 3), new("pearl", 1)],
                PostThanks = "your parcel came in one piece and entirely unbloodied, which is the nicest way anything has reached me. Thank you. I have put it by the window.",
            },
            new()
            {
                Id = "isolde", Name = "Isolde Marrow", Role = "Privateer",
                Look = new() { Body = BodyType.Feminine, Skin = 1, Hair = 14, HairColor = 0, Eyes = 4, Outfit = 15, OutfitChoices = new("1"), OutfitColor = 0, OutfitColor2 = 17, OutfitColor3 = 18 },
                WinterHat = "privateer_bicorne", SummerHat = "privateer_bicorne",
                Cunning = 92,
                Personality = "Grand, wry and theatrical, speaks as though a crowd were listening, boasts and then deflates the boast herself, never asks for anything outright, hates to be idle and is quietly afraid of being a captain with nobody left to command.",
                Backstory = "Sailed under letters of marque until the war ended and the paper went dead, then scuttled her own ship rather than see the crew hang as pirates. She kept the wheel, shared out the strongbox, and has been looking for a hall to hang her hat in ever since.",
                Story = "I sailed on a letter of marque until the war ended and the paper died. I sank my own ship so nobody would hang for it, and kept the wheel. A captain may keep one thing.",
                Offers = "Privateer's gear and captains' hats, brave company on a dark road and the tales of whatever the sea still owes.",
                Craft = "Privateer", Lesson = "things for a captain's cabin and the deck",
                ArrivalCondition = "Asked to come at Corsair Cove.",
                Island = "corsair", IslandLevel = 3,
                Pitch = "Letters of marque, a very long spyglass and a reputation. A hall where I can hang my hat and I will share what the sea owes us.",
                Loved = ["doubloon", "ancient_coin", "lobster_dinner"], Liked = ["ale", "seafood_paella", "oyster_stew", "fish_taco", "lemon_tart", "cheese", "old_compass", "pearl", "shark_tooth", "sea_salt", "rope", "coffee_cup", "glazed_eel"], Disliked = ["slime_gel", "old_boot", "tin_can", "seaweed"],
                Stock = [Sells("captain_tricorn", 1800)],
                Room = new() { Wall = "wall_stripes", Floor = "floor_walnut", Rug = "plum" },
                Furniture = ["telescope", "globe", "pennant", "storm_bell", "armchair", "anchor"],
                Lines = ["The sea owes everyone something. I only collect.", "A flag is a promise. Mine promises we will be somewhere else by morning.", "Coins in the pocket and none in the plan. That is how a captain stays honest.", "Mind the hat. It has outlived two ships and a husband, and has opinions on all three.", "Never say a wind is foul. It is merely not yet persuaded to be yours.", "I have sailed under three flags and a tablecloth. The tablecloth was the most dignified.", "Do not ask whether the treasure was real. Ask whether the story was good.", "A captain with no crew is only a woman in a very fine hat. I am working on being a woman in a fine hat with company.", "Every port has a rumor and every rumor has a price. I never paid, and I never went hungry.", "A good entrance needs a hat, a pause and a storm behind it. I have the hat. I am working on the rest.", "I once outran a navy on a borrowed boat and a bad temper. The temper was faster."],
                Bloom = "flame_tulip",
                SeasonLines =
                [
                    new(Season.Spring, "Spring gales out of the south-west. Splendid. They blow all the rubbish off the horizon."),
                    new(Season.Summer, "Summer calm is the sea holding her breath. I never trust a sea that is polite for this long."),
                    new(Season.Fall, "Fall storms. A good captain loves them and says nothing, so as not to tempt the weather."),
                    new(Season.Winter, "Winter. No one sails, and every old pirate tells the biggest lie of her life by a fire."),
                    new(Season.Spring, "Spring tides! The moon pulls, the sea answers, and I stand on the shore and take the credit."),
                    new(Season.Fall, "Fall, and the old sea songs come out. I know all the verses. Most of them are lies, and the best of them are true."),
                    new(Season.Summer, "Summer! The sea is a mirror, and I look magnificent in it."),
                    new(Season.Winter, "Winter, and the tide is moody. I relate, and I wrap up warm."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "pond", "sweeping the horizon with her spyglass"),
                    new(DayPhase.Afternoon, "ruins_gate", "scouting the old gate for trouble"),
                    new(DayPhase.Afternoon, "plaza", "holding court on a bench"),
                    new(DayPhase.Evening, "tavern", "telling last night's story, but better"),
                    new(DayPhase.Evening, "home", "polishing her buckles"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning, my dear. A fine one. I have inspected it from end to end and found nothing to plunder."),
                    new(DayPhase.Afternoon, "Afternoon. Do join me. I was about to say something grand, and it is always better with a witness."),
                    new(DayPhase.Evening, "Evening. The sun goes down like a ship on fire. I never tire of it, and I will not say why."),
                    new(DayPhase.Morning, "Morning, darling. The sun is up. I have forgiven it for being early."),
                    new(DayPhase.Afternoon, "Afternoon. A fine hour for mischief. Shall we find some, or shall I produce it?"),
                    new(DayPhase.Evening, "Evening. The light goes gold, and I go dramatic. It is traditional."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 3,
                Presents = [new("ancient_coin", 8), new("doubloon", 2), new("captains_spyglass", 1)],
                PostThanks = "your parcel arrived with the seal unbroken and the contents entirely to my taste. I shall call it tribute, and you may call it a gift. We are both right.",
            },
        ];

    private List<RecruitInfo> CorsairRecruits()
        =>
        [
            new() { Villager = "mags", Intro = "Forty years of other people's stores, and not one weevil on my watch. A tent with a lock and a scale, and I will keep yours.", Tent = Cost(("plank", 40), ("rope", 20), ("hardwood", 10)), TentGold = 500, Supplies = Cost(("sea_salt", 10), ("bread", 5)) },
            new() { Villager = "tobias", Intro = "Salt, a needle and a steady hand. A tent with a clean table and a window, and the sick will find me by the smell of boiled linen.", Tent = Cost(("plank", 40), ("beam", 15), ("rope", 15)), TentGold = 800, Supplies = Cost(("sea_salt", 10), ("honey", 4)) },
            new() { Villager = "isolde", Intro = "A hall for a hat, a hook for a spyglass, and a wall for a flag. Build it and I will tell you what the sea still owes us.", Tent = Cost(("beam", 30), ("hardwood", 20), ("rope", 25)), TentGold = 1200, Supplies = Cost(("ancient_coin", 6), ("ale", 4)) },
        ];

    private List<UpgradeInfo> CorsairUpgrades()
        => [];

    private List<TaskInfo> CorsairHomeTasks()
        =>
        [
            new() { Id = "mags_cottage", Villager = "mags", Title = "Fixings for a cottage", Needs = Cost(("rope", 8)), Raises = 1 },
            new() { Id = "mags_house", Villager = "mags", Title = "Fixings for a house", Needs = Cost(("sea_salt", 4), ("plank", 25)), Raises = 2, Home = 1 },
            new() { Id = "mags_villa", Villager = "mags", Title = "Fixings for a villa", Needs = Cost(("ancient_coin", 3), ("beam", 10)), Raises = 3, Home = 2 },
            new() { Id = "tobias_cottage", Villager = "tobias", Title = "Fixings for a cottage", Needs = Cost(("sea_salt", 6)), Raises = 1 },
            new() { Id = "tobias_house", Villager = "tobias", Title = "Fixings for a house", Needs = Cost(("linen_wrap", 4), ("brick", 14)), Raises = 2, Home = 1 },
            new() { Id = "tobias_villa", Villager = "tobias", Title = "Fixings for a villa", Needs = Cost(("pearl", 1), ("slab", 10)), Raises = 3, Home = 2 },
            new() { Id = "isolde_cottage", Villager = "isolde", Title = "Fixings for a cottage", Needs = Cost(("rope", 10)), Raises = 1 },
            new() { Id = "isolde_house", Villager = "isolde", Title = "Fixings for a house", Needs = Cost(("ancient_coin", 4), ("beam", 10)), Raises = 2, Home = 1 },
            new() { Id = "isolde_villa", Villager = "isolde", Title = "Fixings for a villa", Needs = Cost(("gold_bar", 2), ("slab", 12)), Raises = 3, Home = 2 },
        ];

    private List<ErrandInfo> CorsairErrands()
        =>
        [
            new() { Villager = "mags", Title = "A Dry Shelf and Sound Rope", Hat = "quartermaster_cap", Ask = "Damp has got into the stores shelf and a rat has opinions about my rope. Planks to rebuild the shelf, rope to rig it and sea salt to cure the wood. Would you see to it?", Thanks = "Level, dry and counted. Take my spare cap. It has kept the sun off forty years of tallies, and it will do the same for yours.", Needs = Cost(("plank", 20), ("rope", 10), ("sea_salt", 4)) },
            new() { Villager = "tobias", Title = "A Table Worth Operating On", Hat = "surgeon_cap", Ask = "My table has a wobble and my linen has seen too much. Iron for a sturdier leg, linen wrap for dressings and sea salt for the kettle. Could you gather them?", Thanks = "Steady as a church floor. Here, my second cap. It is clean, I washed it twice, and I would not give it to just anybody.", Needs = Cost(("iron_bar", 2), ("linen_wrap", 6), ("sea_salt", 4)) },
            new() { Villager = "isolde", Title = "A Glass Worth the Name", Hat = "privateer_bicorne", Ask = "My spyglass has a crack in the lens and a long memory of the horizon. Crystal to grind a new one, copper to bind the barrel and a bar of gold, because a captain's glass should look expensive. Would you?", Thanks = "Oh, that is far. I can see the next island's gulls blink. Take my spare hat. It has been through three wars and one husband, and it never once fell off.", Needs = Cost(("crystal", 2), ("copper_bar", 4), ("gold_bar", 1)) },
        ];

    private List<CompanionInfo> CorsairCompanions()
        =>
        [
            new() { Villager = "mags", Knack = CompanionKnack.Cook, Help = "Mags carries a sack of ship's biscuit and hands one over when your strength runs low.", Joins = "Let me count the biscuits first. Twice. Then we may go.", Leaves = "Someone has been at the barrels. I can feel it in my ledger." },
            new() { Villager = "tobias", Knack = CompanionKnack.Kettle, Help = "Tobias carries a flask of warm honeyed rum and pours you a measure when you are hungry or hurt: up to twice a day.", Joins = "My bag is packed. It is always packed. A surgeon has no other kind of luggage.", Leaves = "Somewhere in the valley a person is about to need me. Mind how you go." },
            new() { Villager = "isolde", Knack = CompanionKnack.Guard, Help = "Isolde walks at your shoulder with her cutlass out, and fights whatever comes close.", Joins = "Lead on. I shall pretend to be only a passenger. Nobody ever believes it.", Leaves = "The tide is turning and so am I. Good hunting, mate." },
        ];

    private List<KeepsakeInfo> CorsairKeepsakes()
        =>
        [
            new() { Villager = "mags", Name = "brass pocket scale", Thanks = "My scale! Forty years it weighed a fair biscuit, and a week without it I was dividing rations by eye, like a savage. Thank you." },
            new() { Villager = "tobias", Name = "bone-handled scalpel", Thanks = "My scalpel! I have been trimming candle wicks with a butter knife, and apologizing to the candles. Thank you." },
            new() { Villager = "isolde", Name = "letter of marque", Thanks = "My letter of marque! Dead twelve years and still the only paper I would run back into a burning ship for. Thank you." },
        ];

    private List<ChoreInfo> CorsairChores()
        =>
        [
            new() { Villager = "mags", Kind = ChoreKind.Fetch, Deed = "counted the stores and set aside the surplus", Finds = ["rope", "sea_salt", "plank"], Count = 2 },
            new() { Villager = "tobias", Kind = ChoreKind.Fetch, Deed = "boiled the dressings and sorted what was fit to use", Finds = ["linen_wrap", "sea_salt", "honey"], Count = 2 },
            new() { Villager = "isolde", Kind = ChoreKind.Fetch, Deed = "collected at dawn what the sea owed her", Finds = ["ancient_coin"], Count = 2 },
        ];

    private List<KindnessInfo> CorsairKindnesses()
        =>
        [
            new() { Villager = "mags", Title = "A sack of biscuits", Words = "Six biscuits, hard as the sea. Do not lose them. I know exactly how many there were, and what you owe is nothing.", Kind = KindnessKind.Gift, Item = "ship_biscuit", Count = 6 },
            new() { Villager = "tobias", Title = "A surgeon's draught", Words = "Drink all of it. It tastes of rum and regret, and only one of those is medicine. There. Better?", Kind = KindnessKind.Heal },
            new() { Villager = "isolde", Title = "A privateer's drill", Words = "Feet wide, blade low, and look the other fellow in the eye so he knows you have noticed him. There. You hit like a broadside now.", Kind = KindnessKind.Drill },
        ];

    private List<ChatInfo> CorsairChats()
        =>
        [
            new() { Villager = "mags", Opening = "State your business, and then state it again for the ledger.", Closing = "Mind the barrels on the way out. I know exactly how many there are." },
            new() { Villager = "tobias", Opening = "Sit. Breathe. Tell me where it hurts, and if it is nowhere, tell me where it will.", Closing = "Drink some water. Keep your sleeves down. Come back before you are in pieces." },
            new() { Villager = "isolde", Opening = "Ah, a visitor. Do stand where the light finds you. It is rather good, from there.", Closing = "Fair winds, and if the winds are not fair, a bold face. It does most of the work." },
        ];

    private List<PlayInfo> CorsairPlays()
        =>
        [
            Play(
                "mags_intro",
                "mags",
                Say("mags", "Mags Pennywhistle, quartermaster. Do not speak yet, I am counting your chimneys. Eleven. Twelve, if the crooked one counts. It does. It is smoking."),
                Emote("mags", "lookout"),
                Say("mags", "Forty years I counted other people's biscuits. When the ship stopped, I found I still wanted something to count. You raised the outpost at the Cove. Twenty planks, ten rope. I counted them going up."),
                Say("mags", "Nothing on a ship is free. Not water, not wind, not the rope that holds up the mast. A quartermaster only remembers it out loud, and is hated for it until the water runs short."),
                Say("rowan", "She has counted my yard already. Ninety-one pounds of nails, by weight, and she says I am short on hinges. I was. I did not know until she said."),
                Say("mags", "Four hinges. It was no trouble. A short count nags at me like a stone in a boot."),
                Say("mags", "A valley eats well and loses a good deal doing it. Give me a scale, a ledger and some barrels, and I will have your stores fairer than they have ever been."),
                Teach(),
                Say("mags", "That much is the cheap part: rope, tallow, salt. Everything else is a refinement. Keep the receipt."),
                Say("mags", "Do not touch the biscuits. I know exactly how many there are. It is a very comforting number.")),
            Play(
                "mags_bond1",
                "mags",
                Say("mags", "A present. Unsigned, unweighed, unrecorded. You have no notion what you have done to my ledger. Wait. I am finding a column to fit you."),
                Say("mags", "There. Under miscellaneous, which I keep for things I like and cannot price. It is a short column. It is shorter than you would think, and it has your name at the top now."),
                Say("mags", "I count everything twice, you know. Once for the owner and once for the rats. The rats have never been wrong. Cruel, but never wrong."),
                Ask(
                    Answer("laugh", true, Say("mags", "You laughed at the rats. Good. Most people ask whether I mean it. I always do, and so do the rats."), Spark("mags", "heart")),
                    Answer("lookout", false, Say("mags", "You looked about for rats. There are none here yet. I keep an ear out all the same. Expecting them is only good housekeeping."))),
                Say("mags", "I am poor at gratitude and good at receipts. Consider this one issued: one gift, received, with more feeling than the form allows. I will not say how much more."),
                Say("mags", "Sit on that crate. It is empty, I counted. An empty crate is the only safe chair on a ship, and the only one that belongs to nobody."),
                Emote("mags", "heart"),
                Say("mags", "People call me hard to be near. Then the water runs short and I am abruptly the most popular woman in camp. I do not mind. I mind a little. Two columns for that.")),
            Play(
                "mags_bond2",
                "mags",
                Say("mags", "Weevils. Everyone shudders, and I say they are the only passengers who never ask for more. Give a weevil a biscuit and it is content until the biscuit is gone. I would trust one with the keys."),
                Say("mags", "A biscuit is a promise, you see. Hard as a cobble, eaten in the dark, and it says: someone thought of you before you were hungry. That is all a ship is. A lot of people thinking ahead of each other."),
                Emote("mags", "laugh"),
                Say("mags", "Fairness is the whole of my art. A captain and a cabin boy, the same thimble of water in a dry week. I measured it against the light, and nobody has ever argued with a thimble."),
                Ask(
                    Answer("heart", true, Say("mags", "Hm. You listen like a good scale. Level, and not leaning. I could get used to being weighed by you."), Spark("mags", "heart")),
                    Answer("lookout", false, Say("mags", "Eyes on the horizon. Yes. The stores are always counted with one eye on the water. It is rude to count with both."))),
                Say("mags", "You keep a great many things in that pack. I will not ask. I am only saying that if I did look, it would be in alphabetical order by the next time we met."),
                Say("mags", "That was a joke. There was some truth in it. I have a feeling you know which part.")),
            Play(
                "mags_bond3",
                "mags",
                Say("mags", "I have kept a thing from you and I am tired of keeping it. I cannot hand anything over without writing it down. Not a button. Not a crust. If it is not in the book, I feel I have robbed myself."),
                Say("mags", "And I dread the day I miscount. Not the loss. The look. Forty years nobody ever said: Mags, you are short. I would rather lose a hand."),
                Say("mags", "So. A small, stupid test. Here is a biscuit. I have not written it down. It does not exist in any column. Take it, and do not tell me about it."),
                Ask(
                    Answer("heart", true, Say("mags", "You took it without a word and ate it while I looked at the ceiling. It is gone and the world is whole. How very odd. Odd and rather pleasant."), Spark("mags", "heart")),
                    Answer("laugh", false, Say("mags", "You laughed, and the biscuit nearly went into the book on its own. I held its hand. Good biscuit. Never recorded."))),
                Pause(1.5f),
                Say("mags", "Nothing happened. The roof is where it was. The stores did not go off. I think I have been lifting a very heavy thing that was not there."),
                Emote("mags", "heart"),
                Say("mags", "I shall want to enter this later. I will not. Count that as a victory, and then do not count it.")),
            Play(
                "mags_bond4",
                "mags",
                Say("mags", "You took a biscuit that never existed, so here is a thing I never wrote. The Bitter Margaret sat twelve days in a calm, with a cask and a half of water and no wind to speak of."),
                Say("mags", "I measured it by the thimble. The same for all, captain and cabin boy. On the ninth day old Dunnock, our cook, swore I had shorted him one. I had not. I showed him the page. He would not look."),
                Say("mags", "Three days later we caught a breeze and a rain together, and nobody died, which I had not wagered on. Dunnock read the whole book at the dock, from the first thimble to the last."),
                Pause(1.2f),
                Say("mags", "He wept on the page and kissed it. Then he apologized to the page. I have never been so embarrassed or so proud. That is why I write everything down. So no one has to wonder whether they are being cheated."),
                Ask(
                    Answer("heart", true, Say("mags", "Yes. That. You said it with your face and I understood the whole of it. A ledger is only trust that can be read aloud."), Spark("mags", "heart")),
                    Answer("wave", false, Say("mags", "A little wave for Dunnock. He would have liked that. He waved at everything, even weather."))),
                Say("mags", "He keeps an inn at Saltmarsh now and writes twice a year. Always the same line: you owe me a thimble. Always I write back: entered.")),
            Play(
                "mags_bond5",
                "mags",
                Say("mags", "Walk with me to the store shed. Bring nothing. I shall explain at the door, and then unlock it, and then we shall both feel awkward."),
                Walk("mags", 2, 1),
                Say("mags", "Here is the book. The big one. Forty years of thimbles. I have done something unforgivable to it. I turned to a fresh page and wrote a single line."),
                Say("mags", "It reads: owed to you, nothing. Paid by you, everything. Account closed, friendship open. I have never closed an account on terms like that. My hand shook, and I blotted it."),
                Ask(
                    Answer("heart", true, Say("mags", "That is the nicest thing anyone has said to a ledger. I will tell it. It will be impossible after this."), Spark("mags", "heart")),
                    Answer("laugh", false, Say("mags", "Yes, laugh. My hand shook over a pen. Forty years at sea and I quail at a clean line. It is very silly of me, and I have never felt better."))),
                Say("mags", "And here is the key to the shed. I have two. I have always had two. One for the owner. Now there are two owners. I counted. It came out even."),
                Emote("mags", "heart"),
                Say("mags", "Come when you are short of rope, or sea salt, or good company. Only the last is not stocked by weight, and is therefore free.")),
            Play(
                "mags_cottage",
                "mags",
                Say("mags", "Eight lengths of rope, and every one coiled the right way. You have no idea how rare that is. A cottage, then. The first room I have owned that did not roll."),
                Emote("mags", "lookout"),
                Say("mags", "There is a bunk, a lamp and a hook for the ledger. I counted the floorboards. Forty-four. I like an even number under a bed."),
                Say("mags", "I shall sleep badly the first night. A floor that stays level is unnatural. I will hang a barrel from the rafter and swing it, to keep my mind quiet."),
                Say("mags", "Thank you. That is in the book. I will not write the next part, so you must stand there and quietly imagine it.")),
            Play(
                "mags_house",
                "mags",
                Say("mags", "Four of sea salt to cure the planks, and twenty-five planks, which I weighed and found honest. A house. The roof creaks in a way I do not mind."),
                Say("rowan", "The beams are true. She checked them with a plumb line and then with her ear. I thought the ear a bit much."),
                Say("mags", "A quartermaster's ear is only a plumb line that has been to sea."),
                Say("mags", "There is a store room off the hall. A real one, with a door and a latch and shelves. I stood in it a full minute and said nothing. Such shelves!"),
                Say("mags", "Ask me anything about what is in that room. Nothing is. I am only glad to know it is there.")),
            Play(
                "mags_villa",
                "mags",
                Say("mags", "Three old coins and ten beams, and all of them the same weight. I did not check twice. I checked three times, and was glad of each."),
                Say("mags", "A villa. The ledger shelf is in the main room, up high, where I can look at it from the bed. I shall be the only quartermaster in history with a view of her own books."),
                Pause(1f),
                Say("mags", "I thought I would feel grand. I feel something smaller. As if a thimble had been filled, to the line, with something that was not water."),
                Emote("mags", "heart"),
                Say("mags", "Come in the evening. Bring a biscuit. I shall pretend I did not see it.")),
            Play(
                "tobias_intro",
                "tobias",
                Say("tobias", "Hold still. No, you are not hurt. I am only looking, it is a habit, like breathing. Tobias Vane, surgeon. You favor your left side. Stone, or something with teeth?"),
                Emote("tobias", "wave"),
                Say("tobias", "I was surgeon aboard the Bitter Margaret and sewed up half this coast. Paid in doubloons, rum, gratitude and once a parrot. Second Opinion, he was called, and he was never short of one."),
                Say("tobias", "When the war ended and the ship was gone, I had a bag, a needle and nobody bleeding. A man in that state is a dangerous creature. He starts to inspect strangers."),
                Say("tobias", "You raised the outpost at the Cove, and there I stood with a clean table and no patient. Then you said there were roofs in the valley. I do like a roof."),
                Say("elowen", "He has already told me I grind my herbs too finely. He is right and I hate it. Welcome, surgeon. The kettle is on."),
                Say("tobias", "Most of surgery is cleanliness and nerve, and the nerve is the cheap part. A good salve, a clean dressing and a long steady breath will mend more than any blade."),
                Teach(),
                Say("tobias", "That is the beginning. Wash your hands. Wash them again. The sermon sounds familiar because I have preached it to the sea for twenty years, and she has not listened either.")),
            Play(
                "tobias_bond1",
                "tobias",
                Say("tobias", "A gift! Careful, I am used to being handed things that are bleeding. This is much nicer. Nothing is leaking. Thank you."),
                Say("tobias", "I am paid in many currencies. Coin, rum, thanks, and once a parrot. The parrot had the best memory, and I miss it. I miss the opinion most."),
                Ask(
                    Answer("laugh", true, Say("tobias", "Good, you laugh. People look worried when I mention the parrot. He was a very fine bird. He told a duke he had a rash, and the duke did."), Spark("tobias", "heart")),
                    Answer("wave", false, Say("tobias", "A wave. Steady hand, no tremor. I note it. I note everyone's. It is not rude, it is only a habit with a pulse in it."))),
                Say("tobias", "I tell every new face the same three things: drink water, keep a wound clean and sleep when you are told. Twenty years of it and nobody has died of the advice yet."),
                Say("tobias", "Sit by me a minute. You look like somebody who has not sat in a week. I can tell by the knees. Do not ask how."),
                Emote("tobias", "heart")),
            Play(
                "tobias_bond2",
                "tobias",
                Say("tobias", "Give me your hand. Not for a wound. For a knot. Thread over the finger, so, and under, and pull as if you meant it. Everything in surgery is a knot with a reason."),
                Say("tobias", "A good stitch is like a good secret. Small, tight, and nobody can tell it was ever there. I have a great deal of practice at both."),
                Ask(
                    Answer("heart", true, Say("tobias", "There. Your first. It is crooked, and it would hold a sail. I am prouder than a surgeon ought to be. Do not show anybody."), Spark("tobias", "heart")),
                    Answer("lookout", false, Say("tobias", "You look away from the knot. Everyone does, the first time. Look at the ceiling if you like. My fingers know where it goes."))),
                Say("tobias", "At the Cove I mended weather more than men. A rope burn, a salt sore, a sunburn the color of a boiled lobster. The sea does not so much wound you as marinate you."),
                Emote("tobias", "laugh"),
                Say("tobias", "That one pleased me. I shall steal it back from myself in a week and say it again.")),
            Play(
                "tobias_bond3",
                "tobias",
                Say("tobias", "A confession, and then you may leave me to my tea. My hands are steady only when there is work in them. At a table, with a needle, I could thread a hair. Idle, they shake like a flag in a gale."),
                Say("tobias", "Out here nobody bleeds. It is extraordinary. I walk the valley and wish for a small accident, and then I am ashamed of the wish. A surgeon should not hope for stitches."),
                Say("tobias", "So I need a favor that is not a favor. Hold out your hand and let me take your pulse. Nothing is wrong with you. I only want to feel something that is working."),
                Ask(
                    Answer("heart", true, Say("tobias", "Sixty-eight. Even as a clock, and warm. Look at that, my fingers stopped. You have a good pulse. I may take it every Tuesday."), Spark("tobias", "heart")),
                    Answer("laugh", false, Say("tobias", "You laugh and your pulse jumps about. Fine. Very healthy. A laugh is a better medicine than anything in my bag."))),
                Pause(1.2f),
                Say("tobias", "They are still. Is that not remarkable. I shall not draw attention to it, in case they notice."),
                Emote("tobias", "heart"),
                Say("tobias", "Thank you. Do not tell the sea. She thinks I am very brave.")),
            Play(
                "tobias_bond4",
                "tobias",
                Say("tobias", "You held still for the pulse, so here is the thing I do not say over a glass. A boarding, off the Cove. Their men and ours on the deck, and all of them mine to mend. I had one table."),
                Say("tobias", "I laid them on it as they came. A boy in our colors, and a man in theirs. The captain found me bent over the second. Isolde asked what I thought I was doing."),
                Say("tobias", "I said the table has no flag. She stood a very long minute with the blade still in her hand, and then she went and fetched the lamp. We never spoke of it after."),
                Pause(1.2f),
                Say("tobias", "I lose one a year, you know. Never in a fight. In the quiet days after, when the fever comes. I write the name inside the lid of my bag. There are nineteen."),
                Ask(
                    Answer("heart", true, Say("tobias", "You did not say anything clever. Good. There is nothing clever to say. Only a person nearby who stays. That is the whole of the trade."), Spark("tobias", "heart")),
                    Answer("wave", false, Say("tobias", "A wave to the lid. Yes. They would like that. Pike was fond of a wave, and bad at everything else."))),
                Say("tobias", "I carry them all the same. A bag is only as heavy as the people in it, and I like the weight. It means I am not alone in the case.")),
            Play(
                "tobias_bond5",
                "tobias",
                Say("tobias", "Come here. Sit. I have a task for you, and I am dreadful at asking. My coat has a tear at the cuff and I cannot stitch it myself. A surgeon who cannot mend his own sleeve. A fine joke, and I keep it to myself."),
                Walk("tobias", 1, 1),
                Say("tobias", "Needle. Thread over the finger. Under, and pull as if you meant it. Yes. Just as I showed you."),
                Ask(
                    Answer("heart", true, Say("tobias", "That will hold in a gale. You did it. I am calm, my hands are calm, and you have just sewn me up in a way, which I believe was always the idea."), Spark("tobias", "heart")),
                    Answer("laugh", false, Say("tobias", "You laugh at the crooked line. Leave it. A crooked stitch is the only kind that proves someone was nervous for you."))),
                Say("tobias", "I have sewn half this coast. You are the first I would let sew me. Take the needle. It is the one I carried out of the war, and it has never once been blunt."),
                Emote("tobias", "heart"),
                Say("tobias", "If you are ever hurt, come here, not the sea. And if you are not hurt, come anyway. I seem to have a free chair.")),
            Play(
                "tobias_cottage",
                "tobias",
                Say("tobias", "Six measures of sea salt. For the kettle, for the wound, for the pickling of anything that will not hold still. And a cottage, with a window over the table. I can mend by daylight."),
                Emote("tobias", "lookout"),
                Say("tobias", "The first room in ten years with a floor that does not heave. I laid a needle on the table to see if it would roll. It stayed. I could have wept."),
                Say("tobias", "Thank you. I would offer to look at your tongue, but I think we both feel it is too soon.")),
            Play(
                "tobias_house",
                "tobias",
                Say("tobias", "Four rolls of linen wrap and a great deal of brick. A dressing and a wall to hang it from. A house, then, with a second room for anyone who needs to lie down while I make up my mind."),
                Say("yarrow", "A second room for lying down. I could not have designed it better. Mind the cot, though. It is dangerously comfortable."),
                Say("tobias", "Then it is a good cot. A bad cot makes a patient worse and a good one makes the surgeon redundant. I shall keep it as the best argument I have."),
                Say("tobias", "There is a shelf for the jars and a door that shuts quietly. That matters more than you would think. Nobody recovers behind a door that slams.")),
            Play(
                "tobias_villa",
                "tobias",
                Say("tobias", "One pearl. I know what you were thinking. It is not for wearing. A little in the powder, a little in the salve, an old remedy. The rest I merely admired."),
                Say("tobias", "A villa, with a table by a long window. I stood at it in the evening, and my hands lay on the wood like two tame animals. They did not shake once."),
                Pause(1f),
                Say("tobias", "I used to think a home was the place you recovered before the next boarding. It seems it may be where you simply live."),
                Emote("tobias", "heart"),
                Say("tobias", "Come for tea. Nothing needs mending. I find I would like you to know where the good cups are.")),
            Play(
                "isolde_intro",
                "isolde",
                Say("isolde", "Isolde Marrow, privateer. If you have never heard of me, ask the sea. She keeps a list, and I am near the top of it. Do come in. The light finds your better side from here. It is the left."),
                Emote("isolde", "wave"),
                Say("isolde", "A hall, you promised, and you have delivered. Forty beams, six plates of steel, forty lengths of rope at the Cove. I counted none of it. I leave that to Mags. I merely admired it."),
                Say("mags", "She did count it. She asked me afterward. Forty, six, forty. A captain who pretends not to count is the worst kind."),
                Say("isolde", "Mags, you are a treasure and an informer. Here is my truth. My letters of marque were valid in two kingdoms, one of which has since been renamed. I keep sailing on them. The sea does not read paper."),
                Say("isolde", "A privateer is only a pirate with good stationery. I have the stationery, and I have my reputation, which usually arrives before me and waits at the door."),
                Say("isolde", "So. I would like to hang my hat in a hall where nobody takes it, and share what the sea owes us. It is a great deal, and I mean to collect."),
                Teach(),
                Say("isolde", "A captain's first lesson, and the only one that matters: always know where your hat is. The rest is rope, rum and nerve. Come, I will show you the knots that keep a crew alive.")),
            Play(
                "isolde_bond1",
                "isolde",
                Say("isolde", "Tribute! Oh, I beg your pardon, a gift. They are so alike, from the right sort of person. Thank you. I accept, with a small bow, which I shall not be taking back."),
                Say("isolde", "That is my spyglass at my belt. The longest in the Cove. Mags says it makes up for something. It makes up for the sea being very far."),
                Ask(
                    Answer("laugh", true, Say("isolde", "You laughed. Splendid. A crew that laughs is a crew that comes back. Though I shall tell the sea you mocked her distance."), Spark("isolde", "heart")),
                    Answer("lookout", false, Say("isolde", "You looked toward the horizon. Good. There is nothing there yet, but it is always nice to be first."))),
                Say("isolde", "I had a plan for every day of nineteen years, and it was the same plan each time: be a little braver than the weather. It has never once failed to be exciting."),
                Emote("isolde", "wave"),
                Say("isolde", "I am rather fond of you, you know. It will be our secret, and the whole outpost will have it by Thursday.")),
            Play(
                "isolde_bond2",
                "isolde",
                Say("isolde", "I spent yesterday looking at your farm through the glass. A whole hour. A cow is the same distance away whichever end you look through, which I find unfair of the cow."),
                Say("isolde", "I mean to be honest about the trade, since you stood so patiently. I took from sails that could afford it and gave half of every share away. Not out of virtue. Out of arithmetic and a fondness for being liked."),
                Emote("isolde", "lookout"),
                Say("isolde", "The sea owes, I always said, and she pays in odd coin. Weather, wrecks, and now and then a person who walks up your beach and builds you a hall."),
                Ask(
                    Answer("heart", true, Say("isolde", "Yes. That one. A person who builds a hall. You said it with your eyes, and I took your meaning, and it is a very fine meaning."), Spark("isolde", "heart")),
                    Answer("laugh", false, Say("isolde", "A good laugh. I take it you think I am being grand. I am. It is an old habit, like the hat."))),
                Say("isolde", "Ask me anything about the old days. The truth, mostly, and the rest I will tell better than it happened.")),
            Play(
                "isolde_bond3",
                "isolde",
                Say("isolde", "A strange request, and you may refuse it. Give me an order. Any order. Sweep the porch, stand at the gate, anything. Say it plainly, as if you meant it."),
                Say("isolde", "I have been captain nineteen years. Nobody has told me what to do since I was a girl on a quay. I am afraid I have forgotten how to be crew, and a captain without a crew is a person in a hat."),
                Ask(
                    Answer("heart", true, Say("isolde", "Stand there and look at the sea until I say. Splendid. Aye, captain. Do you know, it was easy? I had thought it would sting."), Spark("isolde", "heart")),
                    Answer("dance", false, Say("isolde", "An order to dance! Marvelous. Terrible, but marvelous. Aye aye, then, and I shall not trip on the third beat."))),
                Pause(1.5f),
                Say("isolde", "I am standing at the gate and the world has not ended. Someone was in charge of me for a moment and I lived. I think I might do it again."),
                Emote("isolde", "laugh"),
                Say("isolde", "Not for long, of course. A mutiny every second Tuesday will keep me sharp.")),
            Play(
                "isolde_bond4",
                "isolde",
                Say("isolde", "You gave an order and I obeyed, so I owe you the end of the story. When the war ended my letters died the same day. I did not know. A year I sailed on a paper that said nothing at all."),
                Say("isolde", "A privateer with a dead letter is a pirate with better manners, and the crew would hang for it. I would not allow that. So one night I took the Bitter Margaret out past the reef myself."),
                Pause(1.2f),
                Say("isolde", "I split the strongbox. A fair share to every hand, Mags counting it down to the coin, and I did not look. Then I opened the cocks and set her down. She went slowly, and well, and the lamp burned to the end."),
                Say("isolde", "I kept her wheel. Not the ship. The wheel. A captain may keep one thing, and I chose the thing that points."),
                Ask(
                    Answer("heart", true, Say("isolde", "You did not say it was sad. It was not. It was the best-run funeral on the coast, and she would have approved the seating. You understand."), Spark("isolde", "heart")),
                    Answer("wave", false, Say("isolde", "A wave to the old girl. She would like that. She waved at everything with her flags, and never knew when to stop."))),
                Say("isolde", "I tell no one. Mags knows, and Tobias, because they were there. And you, because you stood so well.")),
            Play(
                "isolde_bond5",
                "isolde",
                Say("isolde", "Come to the cliff with me. Bring nothing. The best things at sea come empty-handed, and you will see why."),
                Walk("isolde", 2, 1),
                Say("isolde", "Take the glass. Put it to your eye and look further than you think there is. There. The gray line. That is where I would take you, if you were crew."),
                Ask(
                    Answer("heart", true, Say("isolde", "You saw it. I knew you would. Most people see sea. You saw the line, and that makes you a very particular sort of sailor."), Spark("isolde", "heart")),
                    Answer("lookout", false, Say("isolde", "You keep looking. Splendid. Keep going until the glass is warm. It likes that."))),
                Say("isolde", "I name you first mate of nothing in particular. The rank carries no pay, no duties and a great deal of standing at the rail. I have never given it to anyone else."),
                Say("isolde", "And I have a copy of my letter of marque. Revoked, dead, the most honest paper I own. It is yours. Do not frame it. Lose it somewhere comfortable."),
                Emote("isolde", "heart"),
                Say("isolde", "Fair winds, mate. And the next hat I buy shall be yours.")),
            Play(
                "isolde_cottage",
                "isolde",
                Say("isolde", "Ten lengths of rope, and a cottage. It is only a cabin on a sloop with the sea taken out, and I would rather the sea were put back in. Still, it is mine, and the door shuts."),
                Emote("isolde", "lookout"),
                Say("isolde", "I hung my hat on the peg and stood back to admire it. It looked like a hat in a very small room. I have never been so moved."),
                Say("isolde", "Thank you, my dear. Do not tell the sea I slept on land. I shall say I merely anchored.")),
            Play(
                "isolde_house",
                "isolde",
                Say("isolde", "Four coins of the old kind and ten beams. A hall in embryo. Mags, tell them how little I spent."),
                Say("mags", "Nothing. She spent nothing. It is the only thing she has ever spent nothing on."),
                Say("isolde", "Nobly done, you pair. A map table here, a bell by the door and a place for the hat. A house should have three things: somewhere to plan, somewhere to boast and somewhere to leave in a hurry."),
                Say("isolde", "I have put a very long window in the east wall. I have not yet decided what I will do with it. Look at it, mostly.")),
            Play(
                "isolde_villa",
                "isolde",
                Say("isolde", "Two bars of gold and twelve slabs, which shine nearly as well. A villa. I walked the length of it with the spyglass out, like a fool. Nobody was there to see, and it was marvelous."),
                Say("isolde", "The last room has a window facing the sea. I shall stand in it as one stands on a deck. I shall say nothing grand. I shall merely stand."),
                Pause(1f),
                Say("isolde", "I always thought that to be a captain was to have somewhere to go. It seems it may be having somewhere to come back to."),
                Emote("isolde", "heart"),
                Say("isolde", "Come at dusk. Bring a bottle and a bad story, and I shall bring a worse one. We will sit and let the walls be proud of us.")),
            Play("mags_ask1", "mags", Say("mags", "Short on {count} {item}, and I notice shortness before anything else. Could you bring it by? I will write it in the good column, in ink.")),
            Play("mags_ask2", "mags", Say("mags", "The stores are one tally off, and it itches like a flea. {count} {item} would settle it. Would you? I will count it twice, I promise.")),
            Play("mags_ask3", "mags", Say("mags", "I hate asking. It leaves an entry I cannot close. Could you find {count} {item}? I will pay it back in kind, with interest, quietly.")),
            Play("mags_ask4", "mags", Say("mags", "You gave without being tallied, and I sat up with it all night. So here is a thing in return: could you fetch {count} {item}? I will owe you. I am learning not to mind.")),
            Play("mags_ask5", "mags", Say("mags", "I stopped keeping your account. There is none. Still, I need {count} {item}, and you are the one I would ask. Bring it to the crate and stay a while.")),
            Play("tobias_ask1", "tobias", Say("tobias", "Hold still and listen: the kit is low. Could you bring me {count} {item}? Nothing urgent, unless you are about to be wounded, in which case do hurry.")),
            Play("tobias_ask2", "tobias", Say("tobias", "A good surgeon is only a well-supplied one. Could you find {count} {item}? I will pay you in clean dressings, which is more than it sounds.")),
            Play("tobias_ask3", "tobias", Say("tobias", "I would rather ask you than a parrot, who has opinions but no hands. Could you bring me {count} {item}? I will put the kettle on while you look.")),
            Play("tobias_ask4", "tobias", Say("tobias", "My hands are steady when they have work, and I am short of work and of {count} {item}. Could you bring the latter? The former I shall make myself.")),
            Play("tobias_ask5", "tobias", Say("tobias", "You are the first friend I have asked a favor without looking at their wounds. Could you bring me {count} {item}? Then sit. Tea, no needles.")),
            Play("isolde_ask1", "isolde", Say("isolde", "A captain does not ask, so call this an invitation. Bring me {count} {item}, and the sea will owe you a favor in return. She is very good for it.")),
            Play("isolde_ask2", "isolde", Say("isolde", "I have a spyglass, a flag and a long list of grievances, and I am short of {item}. Could you find {count}? My list will spare you, and the spyglass will look away.")),
            Play("isolde_ask3", "isolde", Say("isolde", "A confession, because you have earned one: I am bad at asking. {count} {item}, if you can. Say yes before I think better of it.")),
            Play("isolde_ask4", "isolde", Say("isolde", "I gave orders for nineteen years and never once said please. Please: could you bring me {count} {item}? I am practicing. Be gentle.")),
            Play("isolde_ask5", "isolde", Say("isolde", "Crew ask crew. You are not crew, you are better, and the rank is unpaid. Could you bring me {count} {item}? We will hang the cost in the rigging for luck.")),
        ];
}
