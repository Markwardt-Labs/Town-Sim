namespace Markwardt.TownSim;

/// <summary>The villagers of Mangrove's outpost: who they are, how they come to live in the valley, and everything that is said and made of them.</summary>
internal sealed partial class Catalog
{
    private List<VillagerInfo> MangroveVillagers()
        =>
        [
            new()
            {
                Id = "brindle", Name = "Brindle Ashgrove", Role = "Herbalist",
                Look = new() { Body = BodyType.Feminine, Skin = 6, Hair = 13, HairColor = 2, Eyes = 1, Outfit = 6, OutfitColor = 9, OutfitColor2 = 3, OutfitColor3 = 3 },
                Umbrella = "7c9a52", SummerHat = "reed_hat",
                Personality = "Dry, blunt and quietly caring, tastes a crumb of everything before anyone else may, keeps a ledger of every plant she has ever met, treats sweet things with suspicion and bitter ones with respect, and is mortified by being thanked.",
                Backstory = "Kept a leaning shed at the Mangrove Reach outpost with a jar for every herb the bog grew and a ledger of what each did to whoever ate it. Learned the trade from old Dray, who died of a mushroom she had eaten two hundred times. Came to a valley where the ground stays dry and the herbs do not bite back.",
                Story = "I learned the bog from Dray, who tasted everything so the camp need not. A mushroom she had eaten two hundred times finally disagreed with her. I have tasted first ever since.",
                Offers = "Bog herbs and clay, salt rice seed for the paddies, rope, mango saplings, and the sorting of every weed in the valley into medicine, poison or both.",
                Craft = "Herbal", Lesson = "teas and tonics from bog herbs",
                ArrivalCondition = "Asked to come at Mangrove Reach.",
                Island = "mangrove", IslandLevel = 1,
                Pitch = "Everything in this swamp is a medicine, a poison or both, and I know which is which on most days. Give me ground that stays dry.",
                Loved = ["myrtle_posset", "bog_myrtle", "water_chestnut"],
                Liked = ["cattail", "cattail_fritters", "mint_herb", "nettle", "watercress", "mint_tea", "nettle_soup", "watercress_soup", "mushroom_soup", "wild_mushroom", "rice_cakes", "rice_pudding", "clay", "mudfish", "lotus"],
                Disliked = ["maple_candy", "marshmallow", "slime_gel", "old_boot"],
                Stock = [Sells("salt_rice_seeds", 140), Sells("clay", 30), Sells("bog_myrtle", 95), Sells("rope", 70), Sells("mango_sapling", 780)],
                Room = new() { Wall = "wall_sage", Floor = "floor_jade", Rug = "green" },
                Furniture = ["drying_rack", "clay_pot", "potted_fern", "garden_urn", "wooden_bucket", "flower_pot"],
                Lines = ["Salt rice grows where nothing else will. I respect that in a crop.", "If it is bitter it is working. If it is sweet, run.", "The frogs are not lying. They simply do not know.", "A ledger is only a memory that cannot be argued with.", "Do not pick that. Do not pick that either. Yes, that one is fine, and I resent it.", "I tasted the leaf first. Not out of bravery. Out of spite, in case it is poison, so that nobody else has to.", "A bitter leaf has nothing to hide. A sweet one has everything.", "The ledger has four thousand entries. This valley is entry four thousand and one, and it is behaving.", "Thank you is a very heavy word. Put it down, please, and we will pretend it was never carried.", "I once tasted a berry to prove it was safe. I proved something else. The ledger has a note.", "A herb grows where it is needed. Whether you need it is a separate matter."],
                Bloom = "cattail",
                SeasonLines =
                [
                    new(Season.Spring, "Spring on the Reach was mud with ambitions. Here the mud has the decency to stay put."),
                    new(Season.Summer, "Summer. The mosquitoes did not follow us. I keep checking over my shoulder."),
                    new(Season.Fall, "Fall in the valley smells of apples. On the Reach it smelled of everything at once, and none of it apples."),
                    new(Season.Winter, "Winter. Dry herbs have manners. Wet ones do not. I keep the two apart."),
                    new(Season.Summer, "Summer. Midges, nettles, the smell of green things all the way up. It is a lot like home, and I am afraid I am fond of it."),
                    new(Season.Winter, "Winter, and the jars sit in their rows and keep their counsel. I like a jar with manners."),
                    new(Season.Spring, "Spring. Everything is growing and I am cataloging. Nobody has asked me to stop."),
                    new(Season.Fall, "Fall. Root and bark season. I dig a lot and I say very little, which suits us both."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "tasting a crumb of everything"),
                    new(DayPhase.Afternoon, "pond", "reading the reeds at the pond"),
                    new(DayPhase.Afternoon, "market", "squinting at the market greens"),
                    new(DayPhase.Evening, "well", "washing bog from her sleeves"),
                    new(DayPhase.Evening, "home", "writing up the ledger by candle"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The jars are lined up and none of them has tried anything yet."),
                    new(DayPhase.Afternoon, "Afternoon. Do not eat that. Not for any reason I can name, only on principle."),
                    new(DayPhase.Evening, "Evening. The ledger is open and so is the kettle. Between the two of them I am nearly cheerful."),
                    new(DayPhase.Morning, "Morning. I have checked the jars. They are fine. I do not like how fine."),
                    new(DayPhase.Afternoon, "Afternoon. A leaf is steeping. If you hear a fizz, that is the ledger being proven wrong."),
                    new(DayPhase.Evening, "Evening. The jars are sealed and the ledger is closed. The valley is mercifully ordinary."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 9,
                Presents = [new("bog_myrtle", 8), new("myrtle_posset", 2), new("kaolin", 6)],
                PostThanks = "the parcel. I sniffed it, then tasted a crumb, then read the label twice. It is fine. It is a very good parcel and I am annoyed about it.",
            },
            new()
            {
                Id = "fenna", Name = "Fenna Reed", Role = "Bog Healer",
                Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 5, HairChoices = new("1"), HairColor = 16, HairAccent = 7, Eyes = 7, Outfit = 12, OutfitColor = 10, OutfitColor2 = 3, OutfitColor3 = 3 },
                Umbrella = "9ab8c8",
                Personality = "Soft-voiced, slow and unshakeable, always has a kettle on, sits people down before asking what is wrong, believes any ache is half cured by being listened to, bossy only about rest, and sleeps in a chair by the door in case somebody knocks.",
                Backstory = "Kept a hut with a kettle that never went cold for the reed cutters and croc hunters of the Mangrove Reach. Lost her brother to a bite she could not close and has been faster at the door ever since. Came to a valley where the sick need not cross a swamp to find a kettle.",
                Story = "I kept a kettle on at the Reach for any reed cutter with a bite or a fever. My brother was carried in one night with a bite I could not close. I have sat by the door ever since.",
                Offers = "Poultices, steam tonics and bog tea for the sick and the bitten, steeped herbs, and a kettle kept warm for anyone tired.",
                Craft = "Poultice", Lesson = "poultices and healing teas",
                ArrivalCondition = "Asked to come at Mangrove Reach.",
                Island = "mangrove", IslandLevel = 2,
                Pitch = "Poultices, steam and a great deal of patience. A hut with a kettle on, and the sick will find me.",
                Loved = ["lotus", "mint_tea", "glowcap_soup"],
                Liked = ["watercress", "mint_herb", "nettle", "elderflower", "elderflower_cordial", "rosehip", "rosehip_syrup", "spruce_tea", "honey", "bog_myrtle", "water_lily", "green_tea", "nettle_soup", "myrtle_posset", "kaolin"],
                Disliked = ["slime_gel", "old_boot", "tin_can", "coal"],
                Room = new() { Wall = "wall_lattice", Floor = "floor_delft", Rug = "teal" },
                Furniture = ["cauldron", "rocking_chair", "terrarium", "bamboo_screen", "clay_pot", "wooden_bucket"],
                Lines = ["Breathe in. No, through the nose. The smell is the cure.", "Mud on a wound is old wisdom, and old wisdom is mostly mud.", "Sit. The kettle takes as long as it takes.", "Fine is not a symptom. It is a lie people tell on the way in.", "A hurry is a slow way to arrive. Sit a minute, then go.", "Tell me where it hurts. Then tell me where it really hurts. I have time for both.", "A good cure is two-thirds waiting. The rest is tea.", "I sleep in the chair by the door. The door seems to appreciate it.", "Nobody was ever healed by being told to cheer up. Sit, and I will tell you something dull instead.", "The best remedy is a quiet room. The second best is a loud one, with soup.", "I have learned three things about people. They are lonelier than they say, braver than they act, and hungry."],
                Bloom = "water_lily",
                SeasonLines =
                [
                    new(Season.Spring, "Spring colds are the cheeky kind. They wear a sneeze and ask for nothing else."),
                    new(Season.Summer, "Summer is cuts and sunburn. I have a green jar for both and a stern face for the sun."),
                    new(Season.Fall, "Fall coughs begin on the first wet morning. I put the kettle on a little early."),
                    new(Season.Winter, "Winter is the long season. Steep, sit, and let the cold go out the way it came in."),
                    new(Season.Spring, "Spring, and the green things come up faster than I can name them. I give up and say hello to all of them."),
                    new(Season.Summer, "Summer fevers are hot and short and full of opinions. A cold cloth, a quiet room, and they run out of things to say."),
                    new(Season.Fall, "Fall. The kettle never rests and neither do the coughs. I like it. It is steady work."),
                    new(Season.Winter, "Winter. People drop by with no symptoms and I do not ask why. The kettle is on."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "stoking the kettle and steeping the first pot"),
                    new(DayPhase.Afternoon, "well", "drawing water for the kettle"),
                    new(DayPhase.Afternoon, "plaza", "checking tongues and elbows on the plaza"),
                    new(DayPhase.Evening, "river_path", "breathing the evening air by the river"),
                    new(DayPhase.Evening, "home", "sitting up with the kettle"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Have you eaten? Sat? Breathed? Then you are nearly well."),
                    new(DayPhase.Afternoon, "Afternoon. You are standing very fast for someone with nowhere to be. Sit a moment."),
                    new(DayPhase.Evening, "Evening. The kettle is on. It has been on since dawn and I see no reason to stop."),
                    new(DayPhase.Morning, "Morning. Sit, breathe, then tell me the thing you were going to say on the way out."),
                    new(DayPhase.Afternoon, "Afternoon. Nobody is ill, and I am a little disappointed in them. Have some tea."),
                    new(DayPhase.Evening, "Evening. The lamp is low and the chair is empty. It is your chair, if you like."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 5,
                Presents = [new("mint_tea", 4), new("honey", 3), new("lotus", 3)],
                PostThanks = "your parcel came while the kettle sang, and I let the kettle wait, which I have never done for anyone. It was worth the wait.",
            },
            new()
            {
                Id = "ottoline", Name = "Ottoline Cray", Role = "Hide Trader",
                Look = new() { Body = BodyType.Feminine, Skin = 4, Hair = 16, HairColor = 17, Eyes = 1, Outfit = 1, OutfitColor = 15, OutfitColor2 = 0, OutfitColor3 = 18 },
                Umbrella = "a84a3a", WinterHat = "hide_cap", SummerHat = "hide_cap",
                Personality = "Brisk, shrewd and always counting, prices everything including gifts and sunsets, pays one coin over the going rate and writes it down as weather, never asks where a hide came from and always knows, and cannot give a thing away without charging for the delivery.",
                Backstory = "A hunter's daughter from the Mangrove Reach whose father left a leg in the biggest croc in the bog. Never hunted, bought instead, and paid a coin over so that nobody has to chase the big one for the difference. Came to the valley with a stack of hides and a ledger.",
                Story = "My father hunted the big one on the Reach and left a leg in it. I never hunted. I bought, and paid a coin over the price, so nobody would go after the big one for the difference.",
                Offers = "Crocodile hide and toad skin bought and sold, hides for tailors and armorers, crocskin hats, and a hide pile kept by the door.",
                Craft = "Hidework", Lesson = "things of hide and leather",
                ArrivalCondition = "Asked to come at Mangrove Reach.",
                Island = "mangrove", IslandLevel = 3,
                Pitch = "I buy hides from the crocodile hunters and sell them to anyone who will not ask where. Give me a hall and I will keep a stack by the door for you.",
                Loved = ["ancient_coin", "doubloon", "pineapple_rice"],
                Liked = ["croc_hide", "toad_skin", "boar_hide", "wolf_pelt", "yeti_fur", "gold_bar", "coffee_cup", "catfish_gumbo", "glazed_eel", "snakehead", "pale_ale", "ale", "coconut_curry", "banana_bread"],
                Disliked = ["old_boot", "tin_can", "slime_gel", "bat_wing"],
                Stock = [Sells("croc_hat", 1800)],
                Room = new() { Wall = "wall_brick", Floor = "floor_sandstone", Rug = "ochre" },
                Furniture = ["chest", "crate", "barrel", "tapestry", "brass_lamp", "armchair"],
                Lines = ["A good hide has no holes. A great hide has a story, and that one has two.", "The big one is not a legend. I am merely not going to measure it.", "Take what is on the pile. I counted it, and I counted you.", "A tidy pile is a trader's good manners.", "Ask me the value of a thing and I will tell you. Ask me the worth and I will pretend I did not hear.", "I have valued the sunset. It is cheap, unreliable and very hard to carry home.", "Everything has a price. The hard part is not saying it aloud at a funeral.", "One coin over the going rate is good manners. Two is bribery. Three is a mistake.", "If a hide smells of the swamp, it is honest. If it smells of lavender, ask who has been talking to it.", "Hides remember where they grew. A good trader remembers too, and says so politely.", "I do not haggle for the money. I haggle for the conversation, and the money is the receipt."],
                Bloom = "holly",
                SeasonLines =
                [
                    new(Season.Spring, "Spring hides are thin and soft. Buy them for gloves, not for storms."),
                    new(Season.Summer, "Summer is slow. The hunters sleep in the shade and I count the shade."),
                    new(Season.Fall, "Fall is the good season. Coats thicken and prices follow them up."),
                    new(Season.Winter, "Winter hides are thick. So are skulls in the cold. Bring both to the stove."),
                    new(Season.Summer, "Summer, and the swamp used to steam so thickly I priced the air. I still do, out of habit, here."),
                    new(Season.Fall, "Fall is when everyone becomes my friend. I count them the way I count the hides."),
                    new(Season.Spring, "Spring. The hides are soft and the prices are firm. A pleasing combination."),
                    new(Season.Winter, "Winter. Everyone wants fur and nobody wants to pay. I have never been more at home."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "counting the hide pile"),
                    new(DayPhase.Afternoon, "market", "haggling over a hide"),
                    new(DayPhase.Afternoon, "plaza", "pricing everyone's boots from across the plaza"),
                    new(DayPhase.Evening, "tavern", "buying a hunter a drink for the story"),
                    new(DayPhase.Evening, "home", "counting the day a second time"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The pile came to the same number twice. A good start, by my reckoning."),
                    new(DayPhase.Afternoon, "Afternoon. I have priced your coat. Do not ask. It is a compliment, mostly."),
                    new(DayPhase.Evening, "Evening. The day is counted and the door is open. Come in and be counted."),
                    new(DayPhase.Morning, "Morning. The scales are level and so am I. Let us keep it that way."),
                    new(DayPhase.Afternoon, "Afternoon. I have been appraising the sun. It is a bargain at this hour."),
                    new(DayPhase.Evening, "Evening. The day closes at a small profit. It is the best sort of day."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 18,
                Presents = [new("croc_hide", 4), new("toad_skin", 6), new("ancient_coin", 2)],
                PostThanks = "your parcel was opened, then weighed, then priced, and I could not settle on a price. I have never been so glad to lose a valuation.",
            },
        ];

    private List<RecruitInfo> MangroveRecruits()
        =>
        [
            new() { Villager = "brindle", Intro = "Dry ground, a drying loft and a door that shuts. I will bring the jars, the seed and the ledger. Do not eat anything in the ledger.", After = [], Task = null, Tent = Cost(("plank", 30), ("clay", 30), ("rope", 15)), TentGold = 400, Supplies = Cost(("bog_myrtle", 8), ("bread", 5)), Brings = Cost(("salt_rice_seeds", 12)) },
            new() { Villager = "fenna", Intro = "A tent with a kettle in it, near enough that the sick can find me by the steam. I will bring the herbs. You bring the fire.", After = [], Task = null, Tent = Cost(("plank", 30), ("hardwood", 15), ("clay", 20), ("rope", 15)), TentGold = 500, Supplies = Cost(("bog_myrtle", 10), ("honey", 2)) },
            new() { Villager = "ottoline", Intro = "A tent with room for a stack and a door wide enough for the scales. I will bring the hides and a very long memory for prices.", After = [], Task = null, Tent = Cost(("beam", 20), ("hardwood", 20), ("croc_hide", 6)), TentGold = 800, Supplies = Cost(("rope", 20), ("croc_hide", 4)), Brings = Cost(("croc_hide", 2)) },
        ];

    private List<UpgradeInfo> MangroveUpgrades()
        => [];

    private List<TaskInfo> MangroveTasks()
        =>
        [
            new() { Id = "brindle_cottage", Villager = "brindle", Title = "Fixings for a cottage", Needs = Cost(("bog_myrtle", 6)), Raises = 1 },
            new() { Id = "brindle_house", Villager = "brindle", Title = "Fixings for a house", Needs = Cost(("cattail_fritters", 3), ("brick", 12)), Raises = 2, Home = 1 },
            new() { Id = "brindle_villa", Villager = "brindle", Title = "Fixings for a villa", Needs = Cost(("myrtle_posset", 2), ("slab", 10)), Raises = 3, Home = 2 },
            new() { Id = "fenna_cottage", Villager = "fenna", Title = "Fixings for a cottage", Needs = Cost(("watercress", 6)), Raises = 1 },
            new() { Id = "fenna_house", Villager = "fenna", Title = "Fixings for a house", Needs = Cost(("honey", 3), ("plank", 12)), Raises = 2, Home = 1 },
            new() { Id = "fenna_villa", Villager = "fenna", Title = "Fixings for a villa", Needs = Cost(("lotus", 4), ("slab", 10)), Raises = 3, Home = 2 },
            new() { Id = "ottoline_cottage", Villager = "ottoline", Title = "Fixings for a cottage", Needs = Cost(("croc_hide", 4)), Raises = 1 },
            new() { Id = "ottoline_house", Villager = "ottoline", Title = "Fixings for a house", Needs = Cost(("toad_skin", 6), ("rope", 10)), Raises = 2, Home = 1 },
            new() { Id = "ottoline_villa", Villager = "ottoline", Title = "Fixings for a villa", Needs = Cost(("croc_hide", 10), ("beam", 8)), Raises = 3, Home = 2 },
        ];

    private List<ErrandInfo> MangroveErrands()
        =>
        [
            new() { Villager = "brindle", Title = "Reeds for the Drying Loft", Hat = "reed_hat", Ask = "The drying loft wants cattails to hang the herbs from, rope to hang them with and a little myrtle so it smells like work. Could you gather them? I will not taste a thing until you do.", Thanks = "Look at that loft. Everything hung, nothing touching. Take this reed hat. It is the only kind that ever kept the mosquitoes off me. I have tasted the dye, and it is safe.", Needs = Cost(("cattail", 10), ("rope", 4), ("bog_myrtle", 6)) },
            new() { Villager = "fenna", Title = "Hot Stones and Soft Cloth", Hat = "bog_hood", Ask = "The steam room wants stones to hold the heat, fiber for the dressings and a little honey for the sore throats. Hot stones, soft cloth and something sweet. Would you bring them?", Thanks = "Listen to that. The stones are ticking as they warm, which is the sound a room makes when it means to help. Here, a bog hood. It keeps the damp off the ears, where it gets in.", Needs = Cost(("stone", 30), ("fiber", 12), ("honey", 3)) },
            new() { Villager = "ottoline", Title = "Salt and Stretching Frames", Hat = "hide_cap", Ask = "Hides want salt to cure, wood for the frames and rope to stretch them taut. Bring me those and for the first time in years I shall be ahead of the pile. Would you?", Thanks = "A proper rack, and I counted the rope twice and it was right both times, which I resent. A trader's cap for you. I priced it at nothing. I do not know what has happened to me.", Needs = Cost(("sea_salt", 6), ("wood", 30), ("rope", 8)) },
        ];

    private List<CompanionInfo> MangroveCompanions()
        =>
        [
            new() { Villager = "brindle", Knack = CompanionKnack.Forage, Help = "Brindle can tell a cure from a weed across a field, and gathers wild things into your pack.", Joins = "Wild things? Good. I will tell you which go in the pack and which go in the river.", Leaves = "The jars are sulking. Mind what you pick up on the way." },
            new() { Villager = "fenna", Knack = CompanionKnack.Kettle, Help = "Fenna carries a flask of bog tea and a pot of balm, and doses you when you are hungry or hurt: up to twice a day.", Joins = "Let me fill the flask. A walk is no excuse to be unprepared for a bite.", Leaves = "The kettle will have gone cold. It takes that personally." },
            new() { Villager = "ottoline", Knack = CompanionKnack.Guard, Help = "Ottoline has dealt with worse than anything out there, and sees off what comes close.", Joins = "A walk costs nothing. Anything that bites will cost it dearly.", Leaves = "The pile is unwatched. I can feel it from here." },
        ];

    private List<KeepsakeInfo> MangroveKeepsakes()
        =>
        [
            new() { Villager = "brindle", Name = "bog oak pestle", Thanks = "My pestle! Dray's thumb and mine have worn that dip. I was grinding with a river stone and the stone had no manners. Thank you." },
            new() { Villager = "fenna", Name = "blue glass balm jar", Thanks = "My jar! The good balm goes in no other. I tried a teacup and then a boot, in that order. Thank you." },
            new() { Villager = "ottoline", Name = "bone-handled skinning knife", Thanks = "My knife! Twenty years of hides on that edge and not one of them argued. I have been trimming with scissors like a person. Thank you. I shall not say what it is worth." },
        ];

    private List<ChoreInfo> MangroveChores()
        =>
        [
            new() { Villager = "brindle", Kind = ChoreKind.Fetch, Deed = "pulled what grows wild by the drying loft and sorted it into piles", Finds = ["bog_myrtle", "cattail", "water_chestnut"], Count = 2 },
            new() { Villager = "fenna", Kind = ChoreKind.Fetch, Deed = "wrapped poultices and set aside the best of the herbs", Finds = ["watercress", "mint_herb", "nettle"], Count = 2 },
            new() { Villager = "ottoline", Kind = ChoreKind.Fetch, Deed = "sorted the hide pile and set the best aside", Finds = ["croc_hide"], Count = 2 },
        ];

    private List<KindnessInfo> MangroveKindnesses()
        =>
        [
            new() { Villager = "brindle", Title = "A basket of bog herbs", Words = "Picked at dawn and sorted by what they would do to you. The left pile is the useful one. Do not mix them, and do not ask what the right one is for.", Kind = KindnessKind.Gift, Item = "bog_myrtle", Count = 5 },
            new() { Villager = "fenna", Title = "A cup and a poultice", Words = "Drink it all. Now hold still, this will be cold and then it will not. There. The kettle has done its work. Go and be hurt elsewhere, and less.", Kind = KindnessKind.Heal },
            new() { Villager = "ottoline", Title = "Offcuts from the pile", Words = "The hunters left these and the price was low. Free, I told them. They said they would take two. I counted them, and now they are yours, with nothing on the ticket.", Kind = KindnessKind.Gift, Item = "toad_skin", Count = 4 },
        ];

    private List<ChatInfo> MangroveChats()
        =>
        [
            new() { Villager = "brindle", Opening = "Do not touch the green one. Or the one beside it. Fine, touch the third. It is only a leaf.", Closing = "Wash your hands on the way out. I am not accusing you. I am accusing the leaves." },
            new() { Villager = "fenna", Opening = "Sit, sit. The kettle is on. It is always on. I am beginning to suspect it never went off.", Closing = "Go gently. And if anything aches tonight, you know where the steam is." },
            new() { Villager = "ottoline", Opening = "Come in. I counted the pile and it came to the same number twice. A good day, by my reckoning.", Closing = "Mind the door. I counted you in and I shall count you out. It is not personal." },
        ];

    private List<PlayInfo> MangrovePlays()
        =>
        [
            Play(
                "brindle_intro",
                "brindle",
                Say("brindle", "Dry ground. I had forgotten the sound of it. Does the whole valley crunch underfoot like this, or have I been walking on a very large biscuit?"),
                Emote("brindle", "lookout"),
                Say("brindle", "Brindle Ashgrove. Herbalist. I kept a leaning shed on the Reach, a jar for every herb the bog grew, and a ledger of what each one did to whoever ate it. The ledger is longer than the shed."),
                Say("brindle", "You sent word, so I packed the jars, the seed and the one boot that has never leaked. The sailors asked if I was seasick. I told them I had been bog-sick for forty years and this was an improvement."),
                Say("marigold", "A herbalist! Do tell me which of my weeds are medicine. I have been rude to several of them."),
                Say("brindle", "All of them, and none, depending on the hour and the eater. That one by your gate is nettle. Boil it young and it is spinach with a grudge. Eat it old and raw and you will write to me about it."),
                Say("brindle", "I brought salt rice seed too. It grows where nothing else will, and I respect that in a crop. I mean to ruin one of your ponds with it, kindly."),
                Say("brindle", "Here is my whole trade in a sentence. A plant is a promise with a footnote, and I read the footnotes so that you need not."),
                Teach(),
                Say("brindle", "Ask me when you are unsure. Not when you are sure. That is when the ledger fills up.")),
            Play(
                "brindle_bond1",
                "brindle",
                Say("brindle", "For me? Hm. What is it, and what is it not? No, do not tell me. I shall smell it first, then take a crumb, then wait a quarter hour to see what the crumb thinks."),
                Say("brindle", "That is not suspicion, it is manners. Where I come from a gift is a mouthful of somebody else's judgment, and I like to know the cook before I swallow the opinion."),
                Ask(
                    Answer("heart", true, Say("brindle", "You stood through the sniffing and did not take offense. Most do. It is the highest compliment I own, and I have used it on about four people."), Spark("brindle", "heart")),
                    Answer("wave", false, Say("brindle", "A wave. Good. A greeting is the only thing on this earth that has never once poisoned me."))),
                Say("brindle", "A quarter hour has gone, I think. I did not notice. I was too busy being fine. It passes. Nothing creeping, no bitterness, no aftertaste of frog."),
                Emote("brindle", "heart"),
                Say("brindle", "There. My face did a thing. Write it in the ledger under unexpected, and please do not show me the page.")),
            Play(
                "brindle_bond2",
                "brindle",
                Say("brindle", "Come and look, and do not touch. This is bog myrtle. Rub a leaf and sniff. That is the smell of a fever going down, and of every cheap candle on the Reach."),
                Emote("brindle", "lookout"),
                Say("brindle", "This is its cousin, and a liar. Same leaf, same shine, and it will have you in a ditch by supper. The difference is one vein. I have shown that vein to four hundred people and I think three looked."),
                Emote("you", "laugh"),
                Say("brindle", "You looked. Good. That makes four. Every plant I have ever met is in my ledger, with a mark: a tick for safe, a cross for no, and a small triangle for ask me again after lunch."),
                Ask(
                    Answer("heart", true, Say("brindle", "You want to know the triangles. Nobody asks. They want the ticks, which are the dull ones. The triangles are where the plants keep their personalities."), Spark("brindle", "heart")),
                    Answer("laugh", false, Say("brindle", "Yes, a triangle for after lunch. It is my most accurate symbol. The bog does its worst work around two."))),
                Say("brindle", "You are all triangles at the moment, by the way. I am being fair. Everyone starts as a triangle."),
                Say("brindle", "Do not take it hard. The frogs are triangles too, and they have never complained.")),
            Play(
                "brindle_bond3",
                "brindle",
                Say("brindle", "I have a fault, and since you are the sort who sits through the sniffing, you may as well have it. I cannot serve anyone a thing I have not eaten first. Not once in thirty years."),
                Say("brindle", "I cooked for the whole camp the night the rains came. I ate a ladle in front of them for half an hour before anyone was allowed a spoon. The stew went cold. They ate it anyway, and were very good about it."),
                Say("brindle", "I made you something. A bowl of salt rice and cattail, with a little myrtle. It is on the table behind me and I have not tasted it. Not a grain. It has sat there nine minutes and it is killing me."),
                Say("brindle", "I am asking you to eat it first. Before me. Please. I will stand here and say nothing, and I will not touch the spoon."),
                Ask(
                    Answer("heart", true, Say("brindle", "Oh. You are eating it. You are eating all of it. I am standing very still. My hands want the spoon, and I am giving them the doorframe instead."), Spark("brindle", "heart")),
                    Answer("laugh", false, Say("brindle", "You may laugh. I am a woman holding a doorframe with her eyes shut. I would laugh too, but I am busy being brave."))),
                Pause(2f),
                Say("brindle", "And you are fine. You are entirely fine. It is only a stew. It has taken me thirty years to find out that stew is only stew."),
                Say("brindle", "Give me the spoon. I shall have my share after, like a person.")),
            Play(
                "brindle_bond4",
                "brindle",
                Say("brindle", "You ate my stew and lived, so I will tell you why I taste first. Her name was Dray. She taught me the Reach: which root settles a stomach, which gives a fever, which does both on a Tuesday."),
                Say("brindle", "She tasted everything first so the camp did not have to. A thumb of every mushroom, a leaf of every green. Thirty years, never wrong, and the camp thought her a marvel."),
                Say("brindle", "A gray cap, by the east roots. She had eaten it two hundred times. The two hundred and first, the wet season had turned it. She sat down to supper and did not get up from it."),
                Pause(1.2f),
                Say("brindle", "I was eleven. I stood at the pot with a spoon, and the camp looked at me, and somebody said: well, who tastes now? So I did. I have tasted first ever since."),
                Say("brindle", "I told myself it was knowledge. But a ledger does not need a mouth. It was never the knowing. It was being the one who gets hurt first, so no one else is."),
                Ask(
                    Answer("heart", true, Say("brindle", "That is it, and nobody has said it back to me. You only heard it and kept your face where it was. That is more than the camp ever managed."), Spark("brindle", "heart")),
                    Answer("lookout", false, Say("brindle", "You look away, politely, at the reeds. Good. I wanted somewhere to put my eyes too, and you picked a decent place."))),
                Say("brindle", "I have started to put a tick beside people in the ledger. Small, in the corner. It means I will eat what they hand me and let the spoon wait. You are the first. Do not let it go to your head.")),
            Play(
                "brindle_bond5",
                "brindle",
                Say("brindle", "Come into the shed. Mind the third jar. It is labeled safe and I do not trust it. I made another pot of that stew, and I have not tasted it, again, on purpose."),
                Say("brindle", "I shall do it the new way. You sit. I serve. I sit. We eat at the same time, and if one of us falls over, we find out together. It is called supper. I looked it up."),
                Emote("brindle", "laugh"),
                Say("brindle", "I have something for you. The ledger has a page for you now. A leaf of pressed reed paper, with your name in a neat hand, and a tick, and no triangle."),
                Ask(
                    Answer("heart", true, Say("brindle", "Take it. It is only a page, and it is the only one I have ever torn out. Everything in me wanted to copy it first, and I did not, and I would like that noticed."), Spark("brindle", "heart")),
                    Answer("dance", false, Say("brindle", "You dance. In a shed. Among forty jars. Fine, but mind the third one."))),
                Say("brindle", "I came to the valley for dry ground. I stay for a reason the ledger has no column for. Eat. It is hot.")),
            Play(
                "brindle_cottage",
                "brindle",
                Say("brindle", "Six sprigs of bog myrtle. A cottage. I hung them from the lintel, because the smell of the Reach is the only lullaby I know, and now the place smells of home with the mosquitoes taken out."),
                Say("brindle", "There is a shelf for the jars, deep enough that a jar can fall into it and not onto the floor. I tested that with the third jar. It lived, and I have not forgiven it."),
                Emote("brindle", "lookout"),
                Say("brindle", "A hearth. A door that shuts. A window facing the paddies, in case they ever grow. Nothing here has ever tried to eat me. I keep waiting."),
                Say("brindle", "Do not thank me. It would be very awkward for the pair of us.")),
            Play(
                "brindle_house",
                "brindle",
                Say("brindle", "Three plates of cattail fritters, still warm, and not one tasted before you carried them up. I counted the bricks too. Twelve. A house is a cottage that has been thinking."),
                Say("brindle", "There is a second room now, with a long table and a window for drying. I have hung forty bunches. It smells of the Reach and of bread, and I find I do not mind the bread."),
                Say("elowen", "Forty bunches! May I hang my mint among them? Mine keeps being mistaken for laundry."),
                Say("brindle", "You may. Away from the myrtle. They quarrel."),
                Emote("brindle", "laugh"),
                Say("brindle", "I keep a chair by the window for visitors. I have not had any, and it looks very smug about that."),
                Say("brindle", "Come and sit in it. Nothing in the room will hurt you. I checked twice, and then a third time, for luck.")),
            Play(
                "brindle_villa",
                "brindle",
                Say("brindle", "Two possets, hot, with myrtle in them, and you carried them through the door of a villa before I had the ladle out. I have tasted neither. I have decided to trust them. Do not tell anyone."),
                Say("brindle", "I walked it end to end. A room entirely for jars. A room for the ledger, with a lamp that does not smoke. And a room whose purpose I have not found, which I mean to leave empty, on purpose, for a day."),
                Pause(1f),
                Say("brindle", "On the Reach I slept with one hand on the lantern. Here the roof is stone and the nights are quiet. It took a month to learn there was nothing to guard against."),
                Say("brindle", "There is a bench in the garden where nothing grows yet. I am keeping it for the salt rice, and for you, when you tire of explaining yourself to the valley."),
                Emote("brindle", "heart"),
                Say("brindle", "The ledger has a page for the villa. It has one word on it. Home. It is not a plant, but I am writing it down anyway.")),
            Play("brindle_ask1", "brindle", Say("brindle", "I am short of {count} {item}, and I dislike asking, so I will say it once and then pretend I did not. Bring it when the mud lets you. The jars are lined up and waiting.")),
            Play("brindle_ask2", "brindle", Say("brindle", "The ledger says I need {count} {item}. The ledger is never wrong, only occasionally early. Could you find them? I will boil something bitter for you in thanks. Do not make that face.")),
            Play("brindle_ask3", "brindle", Say("brindle", "I have run out of {item}, all {count} of it, which is a bad day for a herbalist. Would you fetch it? I would go myself, but the kettle has an opinion and so do I.")),
            Play("brindle_ask4", "brindle", Say("brindle", "A strange thing, asking. You do not seem to mind. Could you bring me {count} {item}? Sit a while when you do. I will not taste anything you bring until you have sat.")),
            Play("brindle_ask5", "brindle", Say("brindle", "I have a stew to make and no {item} to make it with. I need {count}. Bring them and stay for supper. I will eat at the same time as you, like a person.")),
            Play(
                "fenna_intro",
                "fenna",
                Say("fenna", "Sit. No, not that one, it has a nail. This one. There. Now breathe in through the nose, slowly, and tell me where it hurts. After you have sat, I mean. Sit first."),
                Emote("fenna", "wave"),
                Say("fenna", "Fenna Reed. I kept a kettle on at the Reach for any reed cutter with a bite or a fever. It never went cold. I used to say that was medicine, and I was right, and also it was laziness about lighting it."),
                Say("fenna", "You asked me to a valley where the ground is dry and the air does not steam. I packed the kettle, the poultice cloths and a jar of green balm, and sat on the deck nine days saying goodbye to the smell of mud."),
                Say("elowen", "Is that bog myrtle? And reed root? Oh, I have only read about the proportions. Do you steep it or press it?"),
                Say("fenna", "Steep, then press, then sit with it a minute. Everything wants a minute. The cure is mostly the minute. The rest is leaves."),
                Say("fenna", "I am not a doctor, mind. A doctor cuts. I sit with things until they decide to heal. Nine times in ten they do. The tenth, I have a better kettle."),
                Emote("fenna", "lookout"),
                Say("fenna", "There is a great deal of valley and very few people with a spare hour. I will keep the kettle on at my door. You need not be sick. You need only be tired, which is nearly the same."),
                Teach(),
                Say("fenna", "Take the minute. You are standing very fast for someone who is not going anywhere.")),
            Play(
                "fenna_bond1",
                "fenna",
                Say("fenna", "A gift. For me. Whose ache is it for? Mine? Yours? I shall have to sit. People do not hand me things unless something is wrong with them, or with me."),
                Say("fenna", "Do not look hurt. I have had thirty years of folk bringing me a hen and a cough. The hen is the thank you and the cough is the point."),
                Ask(
                    Answer("heart", true, Say("fenna", "You came with no cough. No limp. Not a sniffle. I have looked at your hands for a full minute and there is nothing to treat. I do not know where to put myself."), Spark("fenna", "heart")),
                    Answer("wave", false, Say("fenna", "A wave from the doorway. Brisk. I could do with more patients so healthy. Most of the valley limps."))),
                Say("fenna", "It is lovely, truly. I will put it on the shelf with the jars, between the willow bark and the thing I will not name. There. It looks well, and I am a fool for saying so aloud."),
                Emote("fenna", "heart"),
                Say("fenna", "Come back when you are not well. I will keep the kettle ready. Come back when you are well, too. That is new for me, and I rather want to try it.")),
            Play(
                "fenna_bond2",
                "fenna",
                Say("fenna", "Sit by the kettle. You need not talk. Patients talk to the kettle, and the kettle is blamed for what they say. It has a thick skin and does not mind."),
                Say("fenna", "My favorite word is fine. A man comes in with a hand wrapped in his shirt and says: I am fine. A girl comes in with a fever you could cook on and says: fine. I keep a chart. Fine has never once been accurate."),
                Emote("fenna", "lookout"),
                Say("fenna", "A reed cutter walked in on a foot that had been broken three days. He stopped to hold the door for the next patient. A courteous man. He fainted on the way to the chair, and apologized from the floor."),
                Emote("you", "laugh"),
                Say("fenna", "Yes, laugh, it is a funny story. He lives, and limps, and sends me a basket of eels every winter with a note that says: fine. I keep the notes in a jar. Not the eels."),
                Ask(
                    Answer("heart", true, Say("fenna", "You ask no questions and you wait. That is the whole of nursing. People think it is skill and I let them. It is waiting, done kindly."), Spark("fenna", "heart")),
                    Answer("laugh", false, Say("fenna", "Yes, eels. I once took a hook out of a croc's jaw with a spoon and was less nervous than I was opening that basket."))),
                Say("fenna", "Warm your hands at the kettle. There. That is the part where I am useful. The rest I make up.")),
            Play(
                "fenna_bond3",
                "fenna",
                Say("fenna", "I have a fault, and I will tell it before you find it. I do not lie down. Not to sleep. I sit in a chair by the door with the kettle at my elbow, in case someone knocks."),
                Say("fenna", "Thirty years. The chair has the shape of me in it. A knock at three in the morning is a person, and a person might be a bite, and a bite does not wait for me to wake."),
                Say("fenna", "My back says this is unwise. My head says my back is a coward. I have not had a night in a bed since the winter the fever came. I am tired in a way sleep does not reach."),
                Say("fenna", "I would like to try an hour. Only an hour. Will you sit by the kettle and keep it? If anyone knocks, wake me. If nobody knocks, wake me anyway at the end. I will not trust the quiet."),
                Ask(
                    Answer("heart", true, Say("fenna", "Oh. You took the stool. You took the kettle. You did not make it a ceremony. My back is going to hear about this. I am going to lie down before I change my mind."), Spark("fenna", "heart")),
                    Answer("lookout", false, Say("fenna", "Good. Watch the door. I shall be in that room, on my back, with my boots on, which I suspect counts as cheating."))),
                Pause(2f),
                Say("fenna", "That was an hour? It felt like a moment and a week. I did not dream once. Nobody knocked, and the world went on without me, and was rather decent about it.")),
            Play(
                "fenna_bond4",
                "fenna",
                Say("fenna", "You kept the kettle and nobody knocked, so I will tell you what the chair is for. I had a brother. Corrin. He cut reeds, loudly, and sang the wrong words to every song and never once apologized."),
                Say("fenna", "A bog croc took him at the knee on the third day of the cutting. They carried him in on a door. I had moss, mud, honey, a boiled cloth and my two hands. I had everything on the shelf and none of it was enough."),
                Pause(1.2f),
                Say("fenna", "He lived three days. I held the cloth. I talked all through it, I do not know what about, and near the end he said, quite clearly: Fenna, you are doing fine. He used the word. On me."),
                Say("fenna", "I was faster after. Faster with the stitch, faster at the door. I sat by it so there would never be a minute between a knock and my hands. A good reason. It is also a way of never sitting with having been too slow."),
                Ask(
                    Answer("heart", true, Say("fenna", "You do not tell me it was not my fault. Everyone does, and I thank them, and it does not go in. You only listened, and that went in, and I did not know there was room."), Spark("fenna", "heart")),
                    Answer("wave", false, Say("fenna", "A hand raised, from the stool. That is how you say goodbye to someone you have not lost. I will take it. I am practicing."))),
                Say("fenna", "The chair stays. I will sleep in the bed on the nights I can and the chair on the nights I cannot. That is a plan. Corrin would laugh at it. He had no plans, only songs.")),
            Play(
                "fenna_bond5",
                "fenna",
                Say("fenna", "Come in. I want you to see it. A bed. A proper one, with a quilt, on the far side of the room, the door shut and the kettle beyond it. I slept in it. All the way through."),
                Emote("fenna", "laugh"),
                Say("fenna", "Do not say anything. I woke and the light was already up, and for a moment I thought I had died, and then I saw the kettle and thought: no, I would be more tired."),
                Say("fenna", "Nobody knocked. Or somebody did, and the valley saw to it, and I found out after and was annoyed for a short while. That is growth."),
                Say("fenna", "I made you this. Green balm, the real one, from the jar I do not share. It mends bites, burns and chapping, and the part of a person that gets hurt when nobody asks. I will not say which of those it is for."),
                Ask(
                    Answer("heart", true, Say("fenna", "Keep it in your coat, near the heart. It works better warm. Yes, that is a joke, and no, I will not explain it."), Spark("fenna", "heart")),
                    Answer("dance", false, Say("fenna", "You dance. By the kettle. Spilling nothing. That is the first sign of a healthy person, and I have not seen it in years."))),
                Say("fenna", "Corrin would have liked you. He would have sung you a bad verse. I will sing it for him one day, when I am sure of my voice. Not today. Today, tea.")),
            Play(
                "fenna_cottage",
                "fenna",
                Say("fenna", "Six handfuls of watercress, still cold from the stream. A cottage. The first with a door that closes against the wind and not against a patient. I have decided to approve of it."),
                Say("fenna", "There is a hook by the door for the kettle, and a hearth below it that does not smoke. I tested it until the kettle sang. It has one note and it has never been wrong."),
                Say("fenna", "A small window over the cot, and a hatch for the herbs. I will sleep with the hatch open and the green smell coming in. It is the closest the valley comes to the Reach, and I want it."),
                Say("fenna", "Please do not thank me. I do not know where to put it. Sit, and the kettle will do it for me.")),
            Play(
                "fenna_house",
                "fenna",
                Say("fenna", "Three jars of honey, thick as a lie, and twelve boards for the floor. A house. It smells of fresh pine and faintly of me, which I take as a sign it has accepted me."),
                Say("rowan", "Level to a hair, that floor. If the kettle rolls, it is the kettle's fault and not mine."),
                Say("fenna", "It will not roll. It has never stood on anything but the Reach, and the Reach does not count as ground."),
                Emote("fenna", "laugh"),
                Say("fenna", "There is a room at the back with a bed in it, and a room at the front with six chairs, all different. A waiting room is better when nobody has the same seat."),
                Say("fenna", "A spoonful of honey for a cough, two for a long night, none if you are sad and wish to be left alone. The jar is nearly empty already. I blame the visitors."),
                Say("fenna", "Sit in any of the chairs. They have all been tested. Not one has a nail.")),
            Play(
                "fenna_villa",
                "fenna",
                Say("fenna", "Four lotus flowers, white, open by the time they reached the door, and ten slabs for the floor. A villa. I walked it end to end with a candle and it did not once gutter. That is a first."),
                Say("fenna", "A long room with a row of cots, clean and made, for the days the valley has more bites than it knows. I hope they stay empty and the linen goes yellow with waiting."),
                Say("fenna", "There is a bath in the corner for the cold ones, and a kettle as large as a calf. I stood next to it and felt small, then remembered it needed a stoker, and felt tall again."),
                Pause(1f),
                Say("fenna", "The little chair came with me. It sits by the door and nobody uses it. I keep it to remember that I used to sit up, and that I have a bed now."),
                Emote("fenna", "heart"),
                Say("fenna", "Come when you are tired. Come when you are not. There is a cot, there is a kettle, and there is me, lying down in the next room with the door ajar. That is the whole of it.")),
            Play("fenna_ask1", "fenna", Say("fenna", "Forgive me, I only need {count} {item} and the kettle will not wait on its own. Sit first, then go. No, go first, then sit. Oh, do as your feet tell you. Thank you.")),
            Play("fenna_ask2", "fenna", Say("fenna", "A patient came in asking for {item} and I am out. I need {count} of it, if you would. Do not hurry. Hurrying is how the spoon ends up in the wrong pot.")),
            Play("fenna_ask3", "fenna", Say("fenna", "I do not like to ask a healthy person for anything, it feels like borrowing their luck. But I need {count} {item}. Could you? Rest your feet when you come back. Please.")),
            Play("fenna_ask4", "fenna", Say("fenna", "Corrin used to bring me whatever I ran short of, singing. I have no ear, so I will not sing. Could you bring me {count} {item}? And stay for the kettle. It has your cup out.")),
            Play("fenna_ask5", "fenna", Say("fenna", "I slept through the night and woke short of {item}. I need {count}. Bring them if you can, and stay until the tea goes cold. I have decided to let it. Nobody is knocking.")),
            Play(
                "ottoline_intro",
                "ottoline",
                Say("ottoline", "Ottoline Cray. Hides. Anything that ever had a skin and a bad temper, I have bought it, sold it or turned it down, and the turning down is where I earn my living."),
                Emote("ottoline", "lookout"),
                Say("ottoline", "I hear this valley has boar, wolf and a great deal of cow, and not one proper trader between the three. A shame. A hide is a quiet sort of wealth, and it sits in a barn going to waste."),
                Say("ottoline", "On the Reach I kept a stack by the door and a ledger inside it. Hunters came in with a bundle and a story, and I paid for the bundle and let them keep the story. The story was usually worth more."),
                Say("sable", "Boar hide is good, wolf hide better. Do not let her price the wolf. She will tell you it is dog."),
                Say("ottoline", "Never. A wolf is a wolf, and I would say so plainly, and then I would say what it costs, even more plainly. Plainness is half my margin."),
                Say("ottoline", "I will keep a pile at my door. Hunters sell, tailors buy, and anyone with an old boot and a story is welcome to look. I count every hide on the way in, and I count you on the way out. Nothing personal."),
                Teach(),
                Say("ottoline", "That is all I will show you for nothing. Do not take it as a favor. I have already priced it.")),
            Play(
                "ottoline_bond1",
                "ottoline",
                Say("ottoline", "For me. Hm. Weigh it. Smell it. Turn it to the light. Four coins? Six? No, nine, the knot is good. I do not know why I priced it. It was a gift."),
                Say("ottoline", "It is a habit. I once priced my own wedding present aloud, in front of the giver. We were not married long after. I do not say that was why."),
                Ask(
                    Answer("heart", true, Say("ottoline", "You stood there while I valued it, then smiled and said nothing in your own defense. The giver called it an insult. You may be the first who knows it is a compliment."), Spark("ottoline", "heart")),
                    Answer("laugh", false, Say("ottoline", "Yes, laugh. A woman who prices a present is a funny thing. I would laugh too, if it had not cost me so many friends."))),
                Say("ottoline", "I will not put a price on it. That is a rule I have just made, for you, and I am already regretting it. There. On the shelf between the tally sticks, with no ticket."),
                Emote("ottoline", "heart"),
                Say("ottoline", "My hands feel odd, empty of numbers. Thank you. I will say it once, and count it a loss, and be glad of it.")),
            Play(
                "ottoline_bond2",
                "ottoline",
                Say("ottoline", "Close your eyes. Go on. Give me your hand. This is a croc, from the belly. Feel how it gives. This is a toad, thin, and wet even when it is dry. And this, now, is a lie."),
                Say("ottoline", "A lie is a hide sewn from two. I have bought four thousand hides, and three hundred were two hides pretending. A hunter sewed them, or his wife did, or the damp."),
                Emote("you", "laugh"),
                Say("ottoline", "Your eyes are open. You peeked. Everyone peeks. It is the one thing the trade has taught me about people: they peek, and then they lie about it."),
                Say("ottoline", "My first rule is that a hide has no past. I do not ask where it came from, who held the knife, whose creek. My second rule is that I know every one of them. Do not ask me to reconcile the two."),
                Ask(
                    Answer("heart", true, Say("ottoline", "You did not ask. Everyone asks, and I have to answer with the first rule. You held a toad, a croc and a lie and handed the lie back with a smile. That is trade."), Spark("ottoline", "heart")),
                    Answer("lookout", false, Say("ottoline", "You look at the horizon, politely, as if somebody sold you a coastline. Good instincts for a customer."))),
                Say("ottoline", "There is a big one on the Reach. Bigger than the stories. I do not discuss it. I price what comes to my door, and nothing of that size has ever come to a door.")),
            Play(
                "ottoline_bond3",
                "ottoline",
                Say("ottoline", "I have a fault. I cannot give anything away. I have tried. I once carried a hide to a widow, in the rain, with the clear intention of leaving it on her step."),
                Say("ottoline", "I knocked. She opened the door. I heard my own mouth say: that will be a crown for the delivery. She paid it. I walked home in the dark counting the crown and hating every coin in the street."),
                Say("ottoline", "I do not think it is greed. Greed is simpler. A gift has no number, and a thing with no number frightens me. A debt I can feel the weight of. A kindness has no weight at all."),
                Say("ottoline", "So here. A strip of croc hide, cured, good for a belt or a book cover. Take it. No coin. Do not even say thank you, and I will not count it, and we shall see how long I last."),
                Ask(
                    Answer("heart", true, Say("ottoline", "You took it, and your hand did not shake, and neither did mine. You offered no coin. I am looking at the space between us, and it is very quiet for a thing with no price."), Spark("ottoline", "heart")),
                    Answer("wave", false, Say("ottoline", "A wave, instead of thanks. Good. I could not have stood the word. I would have charged you for it."))),
                Pause(2f),
                Say("ottoline", "Eleven minutes. I did not name a price for eleven minutes. Write it down somewhere. I will not. It would be a number.")),
            Play(
                "ottoline_bond4",
                "ottoline",
                Say("ottoline", "You took the strip with no coin, so you may have the rest. My father hunted the big one. Not for hide. For the pride of it, and because the camp dared him, one night, over a pot of bad ale."),
                Say("ottoline", "Twelve men went into the east channel with spears and a net. Eight came out. My father came out with a leg gone to the hip, laughing, because he had not yet understood it was gone."),
                Pause(1.2f),
                Say("ottoline", "I measured it after. Nobody believes I did. Its print in the mud, claw to heel, and the drag of the tail beside it. Nineteen feet by my arithmetic. I scratched it on the doorpost with a nail. I was nine."),
                Say("ottoline", "I told the hunters I would never measure it, so they would stop asking me to. The truth is I have measured it every day since, in my head, whenever a young man comes in with a spear and a laugh."),
                Say("ottoline", "So I buy. A coin over the price, always, written in the ledger as weather. It is not charity. It is so a man has a better reason than the big one to go home."),
                Ask(
                    Answer("heart", true, Say("ottoline", "You did not call it kindness. That is why I could say it. A coin for the weather. A reason to go home. You said nothing and it was a lot to say."), Spark("ottoline", "heart")),
                    Answer("lookout", false, Say("ottoline", "You look toward the doorpost as if it were here. It is not. It is on the Reach. But I thank you for looking. Few do."))),
                Say("ottoline", "My father still sings. Badly. He is a loud man and I have had a lifetime to be proud of it. Do not tell him I said so. I will deny it and charge you.")),
            Play(
                "ottoline_bond5",
                "ottoline",
                Say("ottoline", "Come to the stack. Hold out your hands. No, both. I would rather you did not drop it, and I would rather not say that it is worth a great deal, so I am not saying it."),
                Say("ottoline", "A belt. Cut from the first hide I ever bought. A little one, poorly skinned, and the first thing I paid for with a coin over. I kept it eleven years, waiting to know whom it should go to."),
                Say("ottoline", "I am not going to price it. Do you hear? I would be here a year. I have already lost count of how much I am not charging you."),
                Ask(
                    Answer("heart", true, Say("ottoline", "Put it on. Pull it tight. There. It suits you, and I will not tell you what it would fetch. My hands know. They are shaking a little from not saying."), Spark("ottoline", "heart")),
                    Answer("laugh", false, Say("ottoline", "You laugh, and I do too. A woman handing over her whole life in a belt and a grin. The Reach would not believe me."))),
                Say("ottoline", "Every coin I paid over the price went into a jar by my door. Eleven years. When it is full I will give it to the next hunter who comes home, and say it is the weather."),
                Say("ottoline", "Come by in the morning. The pile will be counted and the door will be open. I have decided not to count you. It is a luxury.")),
            Play(
                "ottoline_cottage",
                "ottoline",
                Say("ottoline", "Four hides, good and thick, hung for a door curtain and a rug. A cottage. I stood in the middle and counted the corners. Four. A fair number for a woman with no wish to be cornered."),
                Say("ottoline", "There is a counter by the window, a peg for the scales and a shelf with room for the ledger and nothing else. A neat room is a trader's best friend, and she never pays it."),
                Say("ottoline", "I fear a roof. Not the cost. The thought of waking under the same one for years. I have lived on the move since the day I could carry a bundle."),
                Say("ottoline", "Do not look at me like that. I am staying. I have paid the first week in advance. It was the only way to be sure.")),
            Play(
                "ottoline_house",
                "ottoline",
                Say("ottoline", "Six toad skins, soft as wet paper, and ten coils of rope. A house. I strung the rope from the beams myself and hung the skins to dry. The roof room smells like the Reach on a hot afternoon."),
                Say("rowan", "That roof will take the weight, but I would not hang more than a hundred hides from it. And I would not stand under the hundredth."),
                Say("ottoline", "I will count them as I hang them. A hundred is a very round number and I am fond of it."),
                Emote("ottoline", "laugh"),
                Say("ottoline", "There is a hall now with a long bench. I mean to buy and sell there on market mornings. A man who walks in with a hide and a worry may leave with one less of the two."),
                Say("ottoline", "The upstairs room has a window facing the sea. I have not looked out of it once. I have seen enough water to last me, and an honest hide never swam.")),
            Play(
                "ottoline_villa",
                "ottoline",
                Say("ottoline", "Ten hides of the best kind and eight beams as straight as a fair price. A villa. I did not count the rooms on the way in. I counted on the way out, twice, and got different numbers. I am delighted."),
                Say("ottoline", "A long hall for the stack, tall enough to hang the whole Reach in. A door at the back for hunters who prefer not to be seen taking their coin."),
                Say("ottoline", "I had a notion that a villa was a way of telling the world one had won. Standing here I think it is a way of telling oneself one may stop counting."),
                Pause(1f),
                Say("ottoline", "I kept the doorpost. Brought the very plank in the hold. Father's scratch is on it, nineteen feet. It stands in the hall by the door, and I touch it going out and coming in."),
                Emote("ottoline", "heart"),
                Say("ottoline", "Come in the evening. We will not talk of prices. We will sit under nineteen feet of scratch and say how small the world gets when you finally measure it.")),
            Play("ottoline_ask1", "ottoline", Say("ottoline", "I am short {count} {item} and the ledger will not balance without it. Bring it and I will not charge you for the privilege. That is a joke. Mostly.")),
            Play("ottoline_ask2", "ottoline", Say("ottoline", "A hunter wants {item} in trade and I have none. I need {count}. Could you? I will owe you a coin over the going rate, and write it down as weather.")),
            Play("ottoline_ask3", "ottoline", Say("ottoline", "I hate to ask. Asking is a debt in a nice hat. But I need {count} {item}, and you are the one person in the valley I do not mind owing.")),
            Play("ottoline_ask4", "ottoline", Say("ottoline", "My father always said never ask a friend for a favor, ask them for a price. I cannot do that to you. Could you bring {count} {item}? Name nothing. I will not count it.")),
            Play("ottoline_ask5", "ottoline", Say("ottoline", "The pile has room, the door has a hook, and I have no {item}. I need {count}. Bring them and stay the evening, will you? I will not weigh you. Not once.")),
        ];
}
