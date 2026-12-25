namespace Markwardt.TownSim;

/// <summary>The villagers of Glacier's outpost: who they are, how they come to live in the valley, and everything that is said and made of them.</summary>
internal sealed partial class Catalog
{
    private List<VillagerInfo> GlacierVillagers()
        =>
        [
            new()
            {
                Id = "brisa", Name = "Brisa Frostwhistle", Role = "Trapper",
                Look = new() { Body = BodyType.Feminine, Skin = 0, Hair = 11, HairColor = 12, Eyes = 3, Outfit = 7, OutfitColor = 3, OutfitColor2 = 13, OutfitColor3 = 18 },
                WinterHat = "trapper_hat",
                Cunning = 80,
                Personality = "Dry, weathered and patient, speaks in short practical sentences, names her traps and addresses them, grades a pelt by how offended the animal looked, cannot stand a fire left to die and is unexpectedly tender about anyone who comes out in the cold for her.",
                Backstory = "Worked the Glacier Floes for forty winters on a line she learned from an old trapper who walked out in a white-out and never came back. When an outpost with a fire that does not go out was raised beside her line, she stood in its doorway an hour pretending to read the weather.",
                Story = "I walked the floes forty winters, on a line an old man taught me before the snow took him. Then somebody lit a fire that does not go out, and I found I was tired of going home to the cold.",
                Offers = "Frost turnip seeds, frost bars and ice pear saplings from the floes, and a trapper's snares and warm things for the trapline.",
                Craft = "Trapline", Lesson = "snares and warm things for the trapline",
                ArrivalCondition = "Asked to come at the Glacier Floes.",
                Island = "glacier", IslandLevel = 1,
                Pitch = "I have trapped these floes since before the ice had a name. A fire that does not go out, and I will stay and trade.",
                Loved = ["frostberry_pie", "spruce_tea", "wolf_pelt"], Liked = ["frostberry", "pine_nut", "smelt_fry", "burbot_chowder", "ice_bloom", "yeti_fur", "rye_bread", "oat_cookies", "hearth_pie", "roast_hazelnuts", "honeyed_porridge", "coffee_cup"], Disliked = ["slime_gel", "old_boot", "tin_can", "seaweed"],
                Stock = [Sells("frost_turnip_seeds", 120), Sells("frost_bar", 800), Sells("ice_pear_sapling", 900)],
                Room = new() { Wall = "wall_panels", Floor = "floor_slate", Rug = "green" },
                Furniture = ["drying_rack", "campfire", "chest", "bench", "log_stool", "banner"],
                Lines = ["A frost turnip is just a turnip that has been through something.", "The ice talks at night. Do not answer it.", "Rope and patience. That is all a trap is.", "I named the old gin by the creek Gerda. She has a bad temper and a fine record.", "Red rag on a stick, one every hundred paces. That is how you tell a lost man where home is.", "A snare is only a question. The woods answer, or they do not.", "I wear my cap low and my opinions lower.", "Never leave a fire half dead. Either feed it or finish it.", "Lost folk always walk uphill. Do not ask me why. Follow the footprints and look down.", "A good trapper looks like a bad liar. Nobody believes me at the market, and I like it that way.", "Walk in the snow as if the snow were asleep. It usually is. The wind, however, is not."],
                Bloom = "snow_flower",
                SeasonLines =
                [
                    new(Season.Spring, "Thaw. The ice goes soft and the traps go sad. I mend what the winter broke."),
                    new(Season.Summer, "Summer is the south showing its teeth. I show mine back, in the shade, with a long drink."),
                    new(Season.Fall, "Fall. Pelts thicken and so do tempers. The best trapping weather there is."),
                    new(Season.Winter, "Winter, and I am home. Snow on the sill and nothing to prove to anyone."),
                    new(Season.Spring, "Spring, and the streams run loud. I can no longer hear the woods think."),
                    new(Season.Fall, "Fall. I lay in wood, oil the traps and mend my mittens. Preparation is a kind of faith."),
                    new(Season.Summer, "Summer. Everything is green and the pelts are thin. I take the time to mend nets and mutter."),
                    new(Season.Winter, "Winter. Good weather for work, bad for talking. I get the better half."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "forest_edge", "checking snares along the tree line"),
                    new(DayPhase.Afternoon, "market", "turning her pelts over on a stall"),
                    new(DayPhase.Afternoon, "river_path", "reading the bank for tracks"),
                    new(DayPhase.Evening, "tavern", "nursing one cup for the whole evening"),
                    new(DayPhase.Evening, "home", "oiling her traps by the stove"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Hard frost, and the line is quiet. A good start, if you like quiet."),
                    new(DayPhase.Afternoon, "Afternoon. Light is going soft at the edges. Mind it, it goes quick."),
                    new(DayPhase.Evening, "Evening. Stove is lit and there is a stool. I did not set it out for anyone in particular."),
                    new(DayPhase.Morning, "Morning. Fresh tracks by the gate. They were small, so I let them go."),
                    new(DayPhase.Afternoon, "Afternoon. A clear sky and an empty line. Both fine by me."),
                    new(DayPhase.Evening, "Evening. The stove ticks and the kettle hums. Sit, and be quiet in good company."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 14,
                Presents = [new("pine_nut", 12), new("wolf_pelt", 4), new("yeti_fur", 2)],
                PostThanks = "your parcel came through without a mark on it, and I looked for one. Good thing inside. I hung the string by the door, in case I need it.",
            },
            new()
            {
                Id = "ivar", Name = "Ivar Longshanks", Role = "Ice Fisher",
                Look = new() { Body = BodyType.Masculine, Skin = 1, Hair = 6, HairColor = 20, Eyes = 7, Outfit = 3, OutfitChoices = new("21"), OutfitColor = 16, OutfitColor2 = 13, OutfitColor3 = 3 },
                WinterHat = "fisher_beanie",
                Cunning = 30,
                Personality = "Slow, deadpan and deliberate, answers a question a day late and is always right, talks to the ice as to a neighbor, hoards his silences, terrified of being mistaken for a man who does not care and lonelier than he lets on.",
                Backstory = "Fished the same hole on the Glacier Floes for thirty winters. His wife left on the spring boat while he was still composing what to say to her, and they have written each other once a year since, about fish and hens. He came to the valley when the outpost's stove made the sulking third hole behave.",
                Story = "I fished one hole for thirty winters. My wife asked me to say a single thing and I was still composing it when the boat left. I have been getting quicker ever since.",
                Offers = "Ice fishing tackle and smoked fish, whatever the ice gives back, and the knowledge of how to cut a hole that stays open.",
                Craft = "Ice", Lesson = "tackle and smoked fish for the ice hole",
                ArrivalCondition = "Asked to come at the Glacier Floes.",
                Island = "glacier", IslandLevel = 2,
                Pitch = "I fish through holes older than the language. A hut by the floe and I will bring up whatever the ice gives back.",
                Loved = ["smelt_fry", "burbot_chowder", "lake_trout"], Liked = ["smelt", "burbot", "icefish", "rime_cod", "char", "grilled_char", "kale_soup", "borscht", "rye_bread", "butter_tea", "pale_ale", "coffee_cup"], Disliked = ["slime_gel", "old_boot", "tin_can", "lemonade"],
                Room = new() { Wall = "wall_stripes", Floor = "floor_birch", Rug = "blue" },
                Furniture = ["fish_smoker", "ice_lantern", "wooden_bucket", "barrel", "rocking_chair", "crate"],
                Lines = ["The fish are slow in the cold, and so am I. We get on.", "Some days the ice gives you ore instead of fish. You do not argue with ice.", "Here. It was lying under the third hole.", "A pond is only a very wide hole that has not made up its mind to be ice.", "A hum under the boot means thick. A ping means leave, politely, without turning round.", "You asked me something yesterday. The answer is yes.", "The ice does not care whether I am listening. That is why I listen.", "I have been silent for three days and have never been so well understood.", "Fish are mostly patience with scales. I try to take after them.", "I have been meaning to answer you. I have been meaning for three days. It is a good answer.", "A hole in the ice is a small door. Knock, wait, and do not slam."],
                Bloom = "edelweiss",
                SeasonLines =
                [
                    new(Season.Spring, "Thaw. The holes fill in on their own. A long loss, and then fish."),
                    new(Season.Summer, "Summer, and no ice to cut. I fish with a hat on, like a fool."),
                    new(Season.Fall, "Fall. A first skin of ice on the pond. I stood and admired it for an hour."),
                    new(Season.Winter, "Winter is the good one. Ice you can stand on, and nowhere I would rather stand."),
                    new(Season.Spring, "Spring. The ice gives one long groan and lets go. I stood and nodded, as one does at a farewell."),
                    new(Season.Summer, "Summer. A line in warm water feels wrong, like talking in a church. I do it anyway."),
                    new(Season.Fall, "Fall. The water is not ice yet. I stand by it anyway, out of respect for the future."),
                    new(Season.Winter, "Winter. The ice is thick and so is my silence. We have never been better friends."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "pond", "sitting at the pond as though it were a hole"),
                    new(DayPhase.Afternoon, "river_path", "walking the bank and judging the current"),
                    new(DayPhase.Afternoon, "well", "looking down the well with approval"),
                    new(DayPhase.Evening, "tavern", "sitting without ordering, content"),
                    new(DayPhase.Evening, "home", "smoking the day's catch"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. I will give you a better one in an hour. This is the rough draft."),
                    new(DayPhase.Afternoon, "Afternoon. The light on the water is thick today. I would call it generous."),
                    new(DayPhase.Evening, "Evening. I have been meaning to say hello since noon. Hello."),
                    new(DayPhase.Morning, "Morning. I thought of something to say last night. It is gone. Morning."),
                    new(DayPhase.Afternoon, "Afternoon. The light is low and long. A fine day for being slow."),
                    new(DayPhase.Evening, "Evening. I will reply to your last remark now, if I may. It was a good one."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 6,
                Presents = [new("smelt", 8), new("frost_ore", 12), new("lake_trout", 2)],
                PostThanks = "your parcel arrived. I left it unopened a full day, to be sure I wanted to. I wanted to. Thank you. I will say more of it later.",
            },
            new()
            {
                Id = "hilde", Name = "Hilde Snowdrift", Role = "Snow Healer",
                Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 17, HairColor = 9, Eyes = 3, Outfit = 17, OutfitColor = 13, OutfitColor2 = 0, OutfitColor3 = 17 },
                Umbrella = "9cc4d8", WinterHat = "snow_circlet",
                Cunning = 60,
                Personality = "Calm, brisk and bossy in the kindest way, counts everyone's layers of wool as a greeting, scolds in the same breath as she pours the broth, cannot sit down while anyone is unwell and quietly craves being cared for in return.",
                Backstory = "Mended people across the Glacier Floes for twenty winters. Once snowed in at a camp with thirty-one people and one stove, she chose who slept nearest it and nobody argued, which she has never forgiven. A wall a foot thick at the outpost was the first honest one she had met in years.",
                Story = "I healed on the floes twenty winters. One snowed-in night I chose who slept by the stove, and nobody argued with me. I would like very much to be argued with.",
                Offers = "Broths and tonics against the cold, a snow hood, and a warm hand on the forehead of anyone who comes home hurt or worn out.",
                Craft = "Broth", Lesson = "broths and tonics against the cold",
                ArrivalCondition = "Asked to come at the Glacier Floes.",
                Island = "glacier", IslandLevel = 3,
                Pitch = "Cold takes everything slowly and gives it back the same way. A hall with thick walls, and I will bring the warmth back to you.",
                Loved = ["winter_tonic", "kale_soup", "honeyed_porridge"], Liked = ["borscht", "hearth_pie", "butter_tea", "spruce_tea", "frostberry_pie", "ice_bloom", "snow_flower", "honey", "wool", "cloth", "mint_tea", "mushroom_broth", "cabbage_rolls", "glazed_roots"], Disliked = ["slime_gel", "old_boot", "tin_can", "ale"],
                Stock = [Sells("snow_hood", 2800)],
                Room = new() { Wall = "wall_plaster", Floor = "floor_marble", Rug = "plum" },
                Furniture = ["cauldron", "ice_sculpture", "armchair", "floor_lamp", "tapestry", "potted_fern"],
                Lines = ["Hot broth, thick wool and a very long silence. That is the whole art.", "You are not tired. You are cold wearing a tired coat.", "Drink. Then argue.", "Three layers of wool is manners, five is conviction, and two is a gamble.", "Never rub it with snow. I have been angry about that rule for twenty winters.", "I do not nag. I recommend, firmly, repeatedly.", "A scarf is a hug you can take with you. Wear it.", "If you can see your breath, you can drink broth. Those are the two conditions.", "Sit before you fall. I do not mind catching you. I mind the broth spilling.", "Warmth is not a luxury, it is a medicine. Anyone who says otherwise has not been cold.", "A bowl held in both hands is half the cure. The broth is the other half, and it is just as bossy."],
                Bloom = "ice_bloom",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. Everyone sheds a layer too early, and I see them again by Thursday."),
                    new(Season.Summer, "Summer sun. Drink water. No, not that. Water."),
                    new(Season.Fall, "Fall is for broth. Anything can be improved with it, and most things can be replaced by it."),
                    new(Season.Winter, "Winter. My season, and I will not apologize for liking it. Hot drink, thick socks, be kind."),
                    new(Season.Spring, "Spring, and I keep the broth on for a week after the last snow. Cold is a liar."),
                    new(Season.Fall, "Fall, and the first frost on the glass. I take the thick blankets out of the chest and air them, like old friends."),
                    new(Season.Summer, "Summer. I am overwhelmed. Everyone is so warm. I keep looking for the catch."),
                    new(Season.Winter, "Winter. My season. Everyone sits by the pot and nobody lies about how they feel."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "well", "drawing water to heat"),
                    new(DayPhase.Afternoon, "work", "boiling broth for anyone who looks pale"),
                    new(DayPhase.Afternoon, "plaza", "listening for coughs across the plaza"),
                    new(DayPhase.Evening, "ranch", "feeling the lambs' ears for chill"),
                    new(DayPhase.Evening, "home", "sitting down, which she does badly"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Have you eaten? Do not answer, your face already has."),
                    new(DayPhase.Afternoon, "Afternoon. The light is thin. Wrap up, the cold sneaks in at the wrists."),
                    new(DayPhase.Evening, "Evening. The pot is on. It was on before you came and it will be on after, so stay."),
                    new(DayPhase.Morning, "Morning. Hat on, scarf on, broth in. Then we shall discuss how you slept."),
                    new(DayPhase.Afternoon, "Afternoon. Your cheeks are the wrong color. Sit and I will remedy it."),
                    new(DayPhase.Evening, "Evening. The pot is warm, the bread is warmer. Do come in and be fussed over."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 24,
                Presents = [new("winter_tonic", 4), new("ice_bloom", 5), new("rime_shard", 3)],
                PostThanks = "your parcel came, and the first thing I did was sit down. That is the highest praise I have. Thank you, truly. The kettle is yours whenever you like.",
            },
        ];

    private List<RecruitInfo> GlacierRecruits()
        =>
        [
            new() { Villager = "brisa", Intro = "A roof that does not flap, a stove that does not go out and a hook for my traps. Put up a tent and I will come in off the floes.", Tent = Cost(("beam", 30), ("hardwood", 25), ("rope", 30), ("wolf_pelt", 6)), TentGold = 1500, Supplies = Cost(("pine_nut", 12), ("frostberry", 10)) },
            new() { Villager = "ivar", Intro = "A tent with a stove in it and a window at the height of a stool. I will think it over while you build, and arrive having decided.", Tent = Cost(("beam", 30), ("slab", 20), ("frost_ore", 20), ("rope", 25)), TentGold = 2500, Supplies = Cost(("frost_ore", 15), ("smelt_fry", 6)), Brings = Cost(("frost_ore", 3)) },
            new() { Villager = "hilde", Intro = "Thick walls, a pot that never empties and a stove lit before anyone is cold. Build me that and I will bring the broth.", Tent = Cost(("beam", 40), ("slab", 30), ("frost_bar", 4), ("cloth", 4)), TentGold = 3500, Supplies = Cost(("winter_tonic", 6), ("honey", 6)) },
        ];

    private List<UpgradeInfo> GlacierUpgrades()
        => [];

    private List<TaskInfo> GlacierTasks()
        =>
        [
            new() { Id = "brisa_cottage", Villager = "brisa", Title = "Fixings for a cottage", Needs = Cost(("pine_nut", 8)), Raises = 1 },
            new() { Id = "brisa_house", Villager = "brisa", Title = "Fixings for a house", Needs = Cost(("wolf_pelt", 4), ("brick", 20)), Raises = 2, Home = 1 },
            new() { Id = "brisa_villa", Villager = "brisa", Title = "Fixings for a villa", Needs = Cost(("yeti_fur", 3), ("slab", 16)), Raises = 3, Home = 2 },
            new() { Id = "ivar_cottage", Villager = "ivar", Title = "Fixings for a cottage", Needs = Cost(("smelt", 6)), Raises = 1 },
            new() { Id = "ivar_house", Villager = "ivar", Title = "Fixings for a house", Needs = Cost(("frost_ore", 8), ("brick", 20)), Raises = 2, Home = 1 },
            new() { Id = "ivar_villa", Villager = "ivar", Title = "Fixings for a villa", Needs = Cost(("frost_bar", 2), ("slab", 16)), Raises = 3, Home = 2 },
            new() { Id = "hilde_cottage", Villager = "hilde", Title = "Fixings for a cottage", Needs = Cost(("frostberry", 8)), Raises = 1 },
            new() { Id = "hilde_house", Villager = "hilde", Title = "Fixings for a house", Needs = Cost(("winter_tonic", 3), ("brick", 20)), Raises = 2, Home = 1 },
            new() { Id = "hilde_villa", Villager = "hilde", Title = "Fixings for a villa", Needs = Cost(("rime_shard", 2), ("slab", 18)), Raises = 3, Home = 2 },
        ];

    private List<ErrandInfo> GlacierErrands()
        =>
        [
            new() { Villager = "brisa", Title = "Snares That Hold", Hat = "trapper_hat", Ask = "My snare line wants new cord, a few iron pegs to hold it down and frostite to weight the loops. Rope, iron and ore. Would you gather them? I will make the knots.", Thanks = "Pegged, weighted, true. Gerda herself could not slip it. Here, my spare hat. It has kept the snow off four hundred mornings and never once complained.", Needs = Cost(("rope", 15), ("iron_bar", 3), ("frost_ore", 4)) },
            new() { Villager = "ivar", Title = "A Hole That Stays Open", Hat = "fisher_beanie", Ask = "A new chisel handle wants hardwood, the blade wants iron, and the stove by the hole wants coal, or the water skins over before the fish arrive. Would you bring them? There is no rush.", Thanks = "It cut clean. Eleven minutes and not one chip. I have been working out what to say and the best I have is: well done. Take my spare beanie. It is warm in the places that matter.", Needs = Cost(("iron_bar", 3), ("hardwood", 10), ("coal", 8)) },
            new() { Villager = "hilde", Title = "A Long Warm Room", Hat = "snow_circlet", Ask = "A sickroom wants a good deal of kindness: soft cloth for the bedding, honey for the throats and spruce tips for the steam. Could you gather them? Wrap up before you go, and eat something.", Thanks = "Soft, sweet and smelling of a forest. The first patient will think they have died and gone somewhere sensible. Take my spare circlet. It has sat on a great many foreheads, all of them better afterward.", Needs = Cost(("cloth", 3), ("honey", 4), ("spruce_tips", 8)) },
        ];

    private List<CompanionInfo> GlacierCompanions()
        =>
        [
            new() { Villager = "brisa", Knack = CompanionKnack.Forage, Help = "Brisa reads the ground as she walks and gathers the wild things growing nearby.", Joins = "Lead on. I will keep my eyes on the snow, and you can keep yours on the sky, and between us we will miss nothing.", Leaves = "My line wants checking. Mind your step, and do not answer anything that talks to you in the dark." },
            new() { Villager = "ivar", Knack = CompanionKnack.Angler, Help = "Ivar sits a line beside yours, and the fish come to the hook sooner.", Joins = "I will come. I will say nothing, and it will be very supportive. Let me fetch the chisel.", Leaves = "That was a good day. I will tell you how good in the morning." },
            new() { Villager = "hilde", Knack = CompanionKnack.Kettle, Help = "Hilde carries a crock of hot broth and ladles you a cup when you are hungry or hurt: up to twice a day.", Joins = "Wait. Scarf. Hat. A spare scarf in case of a very silly person. Now we may go.", Leaves = "Somewhere someone is cold and has not noticed. Wrap up, and eat something." },
        ];

    private List<KeepsakeInfo> GlacierKeepsakes()
        =>
        [
            new() { Villager = "brisa", Name = "bone whistle", Thanks = "My whistle! My mother's, and hers before, and it has called every dog I ever loved home across the floe. I blew it once on the step and wept like a fool. Thank you." },
            new() { Villager = "ivar", Name = "antler ice chisel", Thanks = "My chisel! Thirty winters of holes and it is still the only thing that cuts one the proper shape. I held it a full minute before I could answer you. Thank you." },
            new() { Villager = "hilde", Name = "birchbark salve tin", Thanks = "My tin! It is only goose fat and pine, and it is my entire pharmacy. A week I have been rubbing knuckles with butter, like a barbarian. Thank you." },
        ];

    private List<ChoreInfo> GlacierChores()
        =>
        [
            new() { Villager = "brisa", Kind = ChoreKind.Fetch, Deed = "walked the snare line at dawn and kept what was owed", Finds = ["wolf_pelt", "pine_nut", "frostberry"], Count = 2 },
            new() { Villager = "ivar", Kind = ChoreKind.Fetch, Deed = "sat the third hole until the ice paid up", Finds = ["frost_ore", "smelt", "icefish"], Count = 2 },
            new() { Villager = "hilde", Kind = ChoreKind.Fetch, Deed = "dried the day's herbs and set aside the strong ones", Finds = ["ice_bloom", "winter_tonic", "snow_flower"], Count = 1 },
        ];

    private List<KindnessInfo> GlacierKindnesses()
        =>
        [
            new() { Villager = "brisa", Title = "A trapper's lesson", Words = "Weight on the back foot, eyes on the hare, and when you move, move once. Everything on the ice learns it or goes hungry. There. You hit like a spring with a grudge.", Kind = KindnessKind.Drill },
            new() { Villager = "ivar", Title = "What was under the third hole", Words = "Three lumps. They were lying under the third hole this morning. I asked it if it minded, and it said nothing, which is consent.", Kind = KindnessKind.Gift, Item = "frost_ore", Count = 3 },
            new() { Villager = "hilde", Title = "A bowl of broth", Words = "Do not speak. Do not argue. Hold it with both hands, and let it travel the long way down. There. That is the color coming back.", Kind = KindnessKind.Heal },
        ];

    private List<ChatInfo> GlacierChats()
        =>
        [
            new() { Villager = "brisa", Opening = "Quiet one today. Good. Quiet is when the traps are working.", Closing = "Mind the path home. I set nothing near it. Probably." },
            new() { Villager = "ivar", Opening = "Hello. I will answer properly in a moment. Sit while I do.", Closing = "Good talk. I will be thinking about it for some days." },
            new() { Villager = "hilde", Opening = "Come in, come in. You are letting the warm out and the cold in.", Closing = "Scarf. Hat. Water. In that order, and I will be asking." },
        ];

    private List<PlayInfo> GlacierPlays()
        =>
        [
            Play(
                "brisa_intro",
                "brisa",
                Say("brisa", "Brisa Frostwhistle, trapper. Mind the second step on your way in. It is not a trap. It is only crooked. I have been wrong about that before."),
                Emote("brisa", "lookout"),
                Say("brisa", "Forty winters I walked the floes, and the floes walked back. Then you raised that fire at the outpost, the kind that does not go out, and I stood in its doorway an hour pretending to read the weather."),
                Say("brisa", "A trap is only patience with a spring in it. You set it, you leave, you let the ice do the thinking. Most people cannot leave. That is the whole trade."),
                Say("rowan", "She came up my path and stared at the fence a long while. Then she named the post that would go first. It went first. I have not forgiven her, and I have asked her to look at the gate."),
                Say("brisa", "A valley with no white in it, and everything in plain sight. Where does a person even hide here? I found the hedge. It will do."),
                Say("brisa", "I have pelts and pine nuts and a few ways of keeping warm that the south forgot. Sit, if you like. Not on the red crate. That one is a joke I am not done telling."),
                Teach(),
                Say("brisa", "That is the plain end of it: a snare, a hide, a hot drink. The clever end waits for a hard winter. Ask me then."),
                Say("brisa", "If the ice speaks on your way home, do not answer. It only wants company, and it is a dreadful listener.")),
            Play(
                "brisa_bond1",
                "brisa",
                Say("brisa", "A present. Handed over in daylight with nothing hidden in it. I turned it over twice to be sure no spring was set."),
                Say("brisa", "Four gifts in forty winters, and three were somebody trying to buy a pelt cheap. You are not buying anything. I find that unsettling, and I find I like it."),
                Say("brisa", "The whistle at my belt is bone, and older than I am. My mother whistled the dogs home across the floe, and her mother before. That is the name. It is not a joke. Well. It is a small one."),
                Ask(
                    Answer("laugh", true, Say("brisa", "You laughed in the right place. Most do not laugh, and a few do it in the wrong place. Sit by the stove. You have the knack."), Spark("brisa", "heart")),
                    Answer("lookout", false, Say("brisa", "You looked past me at the door. Fair. Always know the way out. I taught that to nobody, and you came to it on your own."))),
                Say("brisa", "I will say thank you once and badly, and you will not mention it afterward. Thank you. There. It is out, and the roof is still on."),
                Emote("brisa", "heart")),
            Play(
                "brisa_bond2",
                "brisa",
                Say("brisa", "I name my traps. The old gin by the creek is Gerda. She has a bad temper and an excellent record. We do not speak of the day she took my glove."),
                Emote("brisa", "laugh"),
                Say("brisa", "A fine pelt tells you how the animal lived. A great one tells you how it went. I try not to ask. I weigh it, say a word to its memory, and hang it up."),
                Say("brisa", "People think trapping is cruel and clever. Mostly it is arithmetic and cold feet. Where does the wind go, where does the hare go, and where am I when both have gone? Do you follow me, or is it all snow and noise?"),
                Ask(
                    Answer("heart", true, Say("brisa", "Good. You followed the slow part. Nobody follows the slow part. Where am I? At home, with tea and a cold nose. That is the whole of the answer."), Spark("brisa", "heart")),
                    Answer("lookout", false, Say("brisa", "Snow and noise, then. Fair. Look out the window a while, and it will come clear. It does, if you stop asking it to."))),
                Say("brisa", "Patience is not waiting. Waiting is what a kettle does. Patience is waiting with your whole attention turned away from the thing you want. A snare knows the difference. So does a hare."),
                Say("brisa", "I could teach it to you. It takes about a winter, and you will hate me for most of it.")),
            Play(
                "brisa_bond3",
                "brisa",
                Say("brisa", "I will tell you a foolish thing. I cannot sleep warm. A stove, a quilt and a roof, and I lie there sweating, waiting for the wind to tell me what to do."),
                Say("brisa", "Forty winters I woke every hour to check the line. The line is behind me now, and the hours still come. A person can be made of habits and nothing else. I looked for the part that is not a habit. It was small."),
                Say("brisa", "So. A test I would rather not have devised. Sit by the fire with me until the stove goes down, and do not fix it. I fix everything. I should like to watch one go out."),
                Ask(
                    Answer("heart", true, Say("brisa", "You sat, and you did not reach for the log. I counted. My hand moved twice and yours not once. It is going out. How odd that the room does not collapse."), Spark("brisa", "heart")),
                    Answer("lookout", false, Say("brisa", "You watched the door while the fire died. Keep your guard up, if you must. Let the stove down regardless, and I will keep the first watch of nothing."))),
                Pause(1.5f),
                Say("brisa", "The ash is gray and the room is still warm. Nobody died. A trapper's life is a long argument that every fire must be fed, and the fire was never a party to it."),
                Say("brisa", "Stay until it is dark. I do not mind sitting in the dark with somebody. Strange. Strange, and all right.")),
            Play(
                "brisa_bond4",
                "brisa",
                Say("brisa", "You have earned the long one, so here it is. The winter of the white-out, my teacher, old Gunnar, walked out to the far line and did not walk back. Four days of snow, and not a mark on it."),
                Say("brisa", "I went anyway on the fifth. I followed his flags, one every hundred paces, a red rag on a stick. He set them so a lost man would not be lost. He set them so I would find him."),
                Ask(
                    Answer("heart", true, Say("brisa", "...Aye. Eleven flags out. The twelfth stood by his last trap, sprung and empty. He sat beside it with his back to the wind, as if he had only stopped to think. He had not."), Spark("brisa", "heart")),
                    Answer("lookout", false, Say("brisa", "You looked where I looked. Out, a long way. Eleven flags out, the twelfth by his last trap, sprung and empty. He sat beside it with his back to the wind."))),
                Say("brisa", "I reset his trap. It sat sprung and empty and I could not leave it so. Forty winters on, it is the first one I check each morning. I tell it the weather. It never answers. It never did."),
                Pause(1.2f),
                Say("brisa", "Nobody knows that, not even the dogs. I say it to you because you came out to the outpost in the cold when you had no need to. Folk who do that are owed the long version."),
                Ask(
                    Answer("heart", true, Say("brisa", "A hand on the shoulder. Yes. That is a language I know, and I will answer in kind. I will mend your fence. Do not argue."), Spark("brisa", "heart")),
                    Answer("wave", false, Say("brisa", "A wave. Good. Not a word more and not a word less. Gunnar would have approved of you."))),
                Say("brisa", "The line is still out there. I will take you to it one day, in clear weather. Bring a flask. Do not bring a speech.")),
            Play(
                "brisa_bond5",
                "brisa",
                Say("brisa", "Come to the north fence. Bring nothing and do not speak until I do. I have a thing to give you, and I am bad at it."),
                Walk("brisa", 2, 1),
                Say("brisa", "Here. A post, set this morning with a rag on it, red as you like. One flag, one hundred paces from the gate. So that anyone who walks out in the dark knows the way back."),
                Say("brisa", "That is how Gunnar set his, and it is the last red rag he left me. I never had the heart to use it. It looked wrong anywhere else. It looks right here."),
                Ask(
                    Answer("heart", true, Say("brisa", "...Yes. Right. I thought it would hurt more to let it go. It did not, so much. It pulled a little, like a string."), Spark("brisa", "heart")),
                    Answer("laugh", false, Say("brisa", "Laugh. I am glad of it. I have dreaded this all week, and your face does it better than any speech I had ready."))),
                Say("brisa", "A trapper marks the way out. The rare sort marks the way home. Look for the red when you are lost. It will be there, and I will be somewhere behind it, grumbling."),
                Emote("brisa", "heart"),
                Say("brisa", "Come in the evening. The stove is lit, the kettle is on, and there is always a stool. It has been yours since you carried the first plank.")),
            Play(
                "brisa_cottage",
                "brisa",
                Say("brisa", "Pine nuts, picked clean and jarred. A good sign. A cottage, then. The first roof of mine that was neither canvas nor ice."),
                Say("brisa", "Walls that do not flap. I woke at midnight and lay listening for the tent to tell me about the weather. The cottage said nothing. Rude, but restful."),
                Result(),
                Emote("brisa", "lookout"),
                Say("brisa", "There is a hook for the snares and a shelf for the nuts. I counted the hooks. Seven. A trapper never has enough hooks."),
                Say("brisa", "Come in. Wipe your boots on the pelt by the door. It does not mind. It has been through worse.")),
            Play(
                "brisa_house",
                "brisa",
                Say("brisa", "Four wolf pelts for the walls, and twenty bricks that I stacked myself for the pleasure of it. A house. A stove I did not have to carry on my back."),
                Say("rowan", "She wanted the chimney leaning into the wind, not away from it. I said that is not how chimneys go. It turns out that is exactly how they go, and it draws like a dream, and I am very cross."),
                Say("brisa", "A trapper knows which way the smoke is going before the smoke does."),
                Result(),
                Say("brisa", "There is a loft where the pelts hang. The room smells of wolf and pine and a little of me. I had not smelled like a home in a good while."),
                Say("brisa", "I sit by the stove in the evenings now with my boots off. I thought it would feel like giving up. It feels like winning a very quiet argument.")),
            Play(
                "brisa_villa",
                "brisa",
                Say("brisa", "Three yeti furs, the long white sort that only the old and the foolish go after. I hung one across the new window. The room went the color of a drift at dawn."),
                Result(),
                Say("brisa", "A villa. Slab floors, and a ceiling you could hold a feast under. I walked the length of it twice and I swear it is further than the outpost."),
                Emote("brisa", "laugh"),
                Say("brisa", "I asked Rowan for a door that shuts, and a room beyond it, and a room beyond that. He asked why. I said so that something stands between me and the weather. He did not ask again."),
                Say("brisa", "There is a bench by the big window. From it I can see the north fence and the red rag. That is the whole of the view I wanted.")),
            Play(
                "ivar_intro",
                "ivar",
                Say("ivar", "Ivar. Longshanks, they say. I am not long in the shank. My grandfather was, and the name fell down the family and landed on me. I thought I would mention it before you did."),
                Emote("ivar", "lookout"),
                Say("ivar", "I fish through holes older than the language. You come to know them. Each has a mood. The third sulks. The ninth is generous, but only on days ending in an odd number."),
                Say("ivar", "Then you raised an outpost on the thick ice beside my holes and set a stove in it, and the third hole stopped sulking. Coincidence, I decided. I went on deciding it for a week."),
                Say("finn", "He has been at my pond since sunrise, talking to the water. I asked how it was going. He told me to ask after supper. I came back after supper. It had gone well."),
                Say("ivar", "It had. A pond is only a very wide hole that has not made up its mind to be ice. A river I distrust. It never stays where you left it."),
                Teach(),
                Say("ivar", "Hooks, lines and a way with smoke. The slow end of the trade. The fast end is a spear, and it is no fun for anyone."),
                Say("ivar", "Ask me anything. I may answer tomorrow. I will be correct, which counts for more.")),
            Play(
                "ivar_bond1",
                "ivar",
                Say("ivar", "A gift. I will hold it a moment. I do not trust a thing I have not held."),
                Pause(1.5f),
                Say("ivar", "Held. It is a good weight. I will put it on the shelf by the lamp and look at it all week, and then tell you what I think."),
                Say("ivar", "People hand me things and wait. I know the waiting. It is the face of someone who wants to hear thank you today. I will say it today, as a courtesy. Thank you. I will mean it properly on Thursday."),
                Ask(
                    Answer("laugh", true, Say("ivar", "You laughed. Good. That is the correct response to a man who thanks you in installments."), Spark("ivar", "heart")),
                    Answer("lookout", false, Say("ivar", "You looked at the window. Aye. Sun on the snow. I was going to mention it. It is a wonderful thing to share without a word."))),
                Say("ivar", "That is all I have. A man with one long sentence and a great many short silences, and you seem to enjoy both.")),
            Play(
                "ivar_bond2",
                "ivar",
                Say("ivar", "Ice speaks, if you know how to listen. A low hum under the boot means thick. A high ping means leave, politely, without turning round."),
                Say("ivar", "I once stood on a floe that sang all night. One clear note, low and long. A mile of ice making up its mind. By morning it had decided, and I was on the wrong half."),
                Emote("ivar", "laugh"),
                Say("ivar", "I rowed home in a washtub. I do not recommend the washtub. A fine bit of boatbuilding, but the wrong shape for dignity."),
                Ask(
                    Answer("heart", true, Say("ivar", "You are worried for me, and it is thirty years too late. I like it all the same. Come and sit. The ice here is thick."), Spark("ivar", "heart")),
                    Answer("lookout", false, Say("ivar", "You looked at the boots, to see what they stand on. Wise. It is the first thing I check. And the last."))),
                Say("ivar", "Thirty winters at the same hole, and I know every kink in it. It is not a friendship. More of an agreement. I will not lie to it, and it will not drown me.")),
            Play(
                "ivar_bond3",
                "ivar",
                Say("ivar", "A thing I have not said aloud. I am bad at the thing people want. They ask a question, and I answer a day later, and by then they have decided I do not care."),
                Say("ivar", "I care. It simply arrives late, like the spring boat. I would rather be a late boat than no boat. People do not always see the difference."),
                Say("ivar", "So. A small experiment. Sit with me at the pond. Answer whatever comes, and I will answer straight back. No thinking. It will be dreadful."),
                Ask(
                    Answer("heart", true, Say("ivar", "You answered without a word, and I understood at once, and I answered at once. It has not happened in years. It sounds like somebody else's voice. I am rather pleased with it."), Spark("ivar", "heart")),
                    Answer("laugh", false, Say("ivar", "You laughed. It is all right. A man who answers in a hurry must expect it. I said it, and it was true, and you may keep it."))),
                Pause(1.5f),
                Say("ivar", "Nothing fell in. The pond did not freeze over. I think I have been guarding the wrong thing for a very long time.")),
            Play(
                "ivar_bond4",
                "ivar",
                Say("ivar", "Marit. I will tell it, because you will not interrupt. She was my wife, eleven winters. She said I talked to the fish and not to her. I said the fish listened. She said that was the trouble."),
                Say("ivar", "She left on the spring boat. Not in anger. She stood on the quay with her bag and said: Ivar, say one thing. Anything. And I stood there, composing it. The boat left before I finished."),
                Ask(
                    Answer("heart", true, Say("ivar", "Yes. It was a good sentence, I think. It is still somewhere under the ice."), Spark("ivar", "heart")),
                    Answer("lookout", false, Say("ivar", "You looked at the water. I have looked at it the same way for nineteen springs, and it has never said a word of her."))),
                Say("ivar", "I write to her once a year. Fish, mostly. She writes back about her hens. It is the best correspondence I have ever had, and neither of us has mentioned the quay."),
                Pause(1.2f),
                Say("ivar", "You asked me a plain thing at the outpost and I answered on the spot. I surprised myself. You seem to bring it out of me."),
                Ask(
                    Answer("heart", true, Say("ivar", "There. A hand held out and a hand taken. Very quick, for me. It was done by the time I noticed."), Spark("ivar", "heart")),
                    Answer("wave", false, Say("ivar", "A wave, from the quay. Aye. I know that one. This time I will say something before the boat goes."))),
                Say("ivar", "I will say one thing, then, since someone is waiting. Thank you for staying on the quay.")),
            Play(
                "ivar_bond5",
                "ivar",
                Say("ivar", "Walk with me to the pond. I have a chisel and a thought, and the two are about to meet."),
                Walk("ivar", 2, 1),
                Say("ivar", "There. Eleven minutes, I timed it. A hole as round as the dish a god would use for soup. It is yours. Do not fish it before the fourth day. It needs a few days to get used to you."),
                Say("ivar", "Most men cut a hole in a hurry and wonder why the fish are rude. A hole is a long conversation. I cut it slowly, so that it begins politely."),
                Ask(
                    Answer("heart", true, Say("ivar", "You stood on the ice without being told. It held. I felt it hold, which is the best thing a man can feel, and you did it first."), Spark("ivar", "heart")),
                    Answer("dance", false, Say("ivar", "You danced on a hole I had just cut. Aye. Thirty winters, and nobody has danced on my work. It holds."))),
                Say("ivar", "I do not need to say much, as you will have noticed. I have said all of it in the one hole. Come and sit whenever you like. I will say nothing, with great feeling."),
                Emote("ivar", "heart")),
            Play(
                "ivar_cottage",
                "ivar",
                Say("ivar", "Six smelt, silver and stiff as coins. A cottage. A window at the height of a stool, so a man may look out while he sits. I checked that the stool is there."),
                Say("ivar", "Walls that stay in one place. After a lifetime of canvas I cannot stop touching them. Rowan found me patting one like a horse."),
                Result(),
                Say("ivar", "It will take me a month to trust a floor that does not tilt. I like it, I think. I will know for certain by the end of the month.")),
            Play(
                "ivar_house",
                "ivar",
                Say("ivar", "Eight lumps of frost ore for the stove, and twenty bricks for the chimney, which draws. I had not known a chimney could draw so. The smoke leaves the room as though it had somewhere to be."),
                Say("rowan", "He pressed a hand to every wall, then stood in the loft, silent, for most of an hour. It is the most satisfied I have seen a man look at a roof."),
                Say("ivar", "A smoke room at the back. Fish hang in it, and the whole house smells of a very good winter."),
                Result(),
                Say("ivar", "I sat down in the chair and the chair held. I will note that, and I will be fair to the chair.")),
            Play(
                "ivar_villa",
                "ivar",
                Say("ivar", "Two bars of frost for the hearth, and a floor of slab you could skate across. A villa. It rings underfoot like ice at its best."),
                Result(),
                Say("ivar", "There is a cellar beneath, cold, with a pool in it, deep and dark. I asked Rowan if it could be a hole. He built a lid and a ladder and did not ask me why."),
                Say("ivar", "Nothing in it yet. It is the most honest room I have ever owned."),
                Say("ivar", "I sat by it a whole evening. The villa hummed. A low note, under my boots. I take it to mean thick.")),
            Play(
                "hilde_intro",
                "hilde",
                Say("hilde", "Sit. No, nearer the stove. You came in wearing two layers of wool and a posture that says four. Hilde Snowdrift. Drink this. Argue afterward."),
                Emote("hilde", "wave"),
                Say("hilde", "I have mended people across the floes for twenty winters. The cold is no villain. It is only slow. It takes everything at its own pace and gives it back the same way. The cure is to match it: patience, broth and a bad temper."),
                Say("hilde", "Then you raised the outpost, with walls a foot thick, and I walked the length of it with my hand flat on the stone like a woman greeting a horse. Honest walls. I had not met one in years."),
                Say("rowan", "She asked whether the beams were warm. I said they are oak. She said: yes, but are they warm? I have been touching beams ever since."),
                Say("hilde", "A valley with no snow, I am told, and a great many people who do not think they need me. I will find them. They always cough eventually, and I am always right there."),
                Teach(),
                Say("hilde", "That is the beginning of it: broth, tonic and enough wool to keep the wrong thoughts out. The rest I will teach in the cold, when it counts."),
                Say("hilde", "Hot first, wise after. Everyone I have ever healed was easier to talk to with a warm belly.")),
            Play(
                "hilde_bond1",
                "hilde",
                Say("hilde", "For me? People give me their feet, their coughs and their grandmothers. Almost never a present. A gift is a very odd sort of patient."),
                Say("hilde", "Wait. I must find it a place. The shelf is full of tins and the table is full of tins. I will put it by the stove, where I can see it while I fuss."),
                Say("hilde", "Three layers of wool is manners, five is conviction and two is a gamble. I count yours, you understand. I am not being rude. It is how I say hello."),
                Ask(
                    Answer("laugh", true, Say("hilde", "There. You are warm in the face already, I can tell. A laugh is the cheapest tonic there is, and it never goes off."), Spark("hilde", "heart")),
                    Answer("lookout", false, Say("hilde", "You looked to the door. A person at the door is a person thinking of leaving. I will keep the kettle on in case you change your mind."))),
                Say("hilde", "Thank you. It came out smaller than I meant. The thanks, not the gift. I will make a bigger one when I find my breath."),
                Emote("hilde", "heart")),
            Play(
                "hilde_bond2",
                "hilde",
                Say("hilde", "Everybody on the floes believes one wrong thing about frostbite, and it is a different wrong thing every time. Rub it with snow, they say. Snow! I have thought about that rule for twenty winters, and it makes me angry still."),
                Emote("hilde", "laugh"),
                Say("hilde", "The right way is slow. Warm water, not hot. Wrap it, do not rub it. Sit still and let the blood find its way back. It hurts more than the cold did. That is how you know it is working."),
                Say("hilde", "People hate it. They want a fast cure for a slow trouble, and I have only the other kind. I have always been the bearer of the second best news."),
                Ask(
                    Answer("heart", true, Say("hilde", "Yes. You listened to the slow part. Nobody listens to the slow part. I could kiss you, but I would have to warm my hands first."), Spark("hilde", "heart")),
                    Answer("wave", false, Say("hilde", "A little wave. You will remember it by the time your fingers start to hurt. Everybody does."))),
                Say("hilde", "Stand near the stove. Not that near. A hand's width. Warmth is a thing you let come to you.")),
            Play(
                "hilde_bond3",
                "hilde",
                Say("hilde", "I will say it once, and then deny it. I cannot rest. The moment I sit, my hands start looking for someone to fix. A fever, a bruise, a wrinkle in the quilt."),
                Say("hilde", "Twenty winters I have been needed, and I cannot say which is worse: being needed, or what I suspect I would be without it. A woman standing in a kitchen, holding a spoon."),
                Say("hilde", "So. A small and silly test. I will sit in that chair. You make the drink. Not me. If I get up to correct how you stir, you may put me back with a single look."),
                Ask(
                    Answer("heart", true, Say("hilde", "You stirred it the wrong way. I know it. I did not move. I want that noted somewhere official. Hm. It is good. Odd, that it is good."), Spark("hilde", "heart")),
                    Answer("laugh", false, Say("hilde", "You laughed at me with the spoon in your hand. Fair. Do it again. I should like a witness for the sitting."))),
                Pause(1.5f),
                Say("hilde", "A full minute sitting and nobody has died. I think I have been standing for the wrong reasons."),
                Emote("hilde", "heart")),
            Play(
                "hilde_bond4",
                "hilde",
                Say("hilde", "A long one, and then a cup of tea. The winter we were snowed in at Harrow Camp: nine days, thirty-one people, one stove and wood for about six."),
                Say("hilde", "Somebody had to say who slept near it. A healer, they decided. I looked at the faces, and I said the smallest first and the oldest last, in a long line round the stove."),
                Ask(
                    Answer("heart", true, Say("hilde", "...Aye. I took the last turn myself, on the ninth night, when the rest were already awake. I have never been so cold, and I have never been so sure."), Spark("hilde", "heart")),
                    Answer("lookout", false, Say("hilde", "You looked at the stove, as I did for nine nights. It did not look back. It burned. It always does."))),
                Say("hilde", "Every one of them lived. Not a finger lost. And nobody argued with my order. That is what I cannot forgive, you understand. Nobody argued. A person should be argued with."),
                Pause(1.2f),
                Say("hilde", "I tell you because you are the first in years to tell me no to my face, and I have been grateful ever since."),
                Ask(
                    Answer("laugh", true, Say("hilde", "Ha. Yes. Laugh. It is the best cure for what I just said. Keep arguing, and I will keep not being obeyed."), Spark("hilde", "heart")),
                    Answer("heart", false, Say("hilde", "Oh, come here. No, do not come here, I have soup on. Stay where you are and be loved from a distance."))),
                Say("hilde", "Thirty-one names, and I can say them all in stove order. I say them on the nights I cannot sleep. A better lullaby than any in the book.")),
            Play(
                "hilde_bond5",
                "hilde",
                Say("hilde", "Come into the back room, the one with the one chair. Do not touch anything. I will explain at the door, then I will fuss, then we will both feel better."),
                Walk("hilde", 2, 1),
                Say("hilde", "This is the patient's chair. It faces the stove, which is the correct way to sit, and everyone who ever sat in it was better in ten minutes. It was my teacher's. I have never let anyone take it for no reason."),
                Say("hilde", "I want you to take it for no reason. Sit. Nobody is sick. Nobody is hurt. I would like to see a chair used by someone who simply needs to be in it."),
                Ask(
                    Answer("heart", true, Say("hilde", "You sat, and your shoulders came down a full hand. It was the stove, and the chair, and also me. All three. Do not tell the other two."), Spark("hilde", "heart")),
                    Answer("laugh", false, Say("hilde", "You laughed and sat. There. That is most of the cure and half the fee."))),
                Say("hilde", "I knitted this scarf for you. Five layers of wool, which is conviction, and I am a woman of great conviction. It is not an award. It is only to say that you are not a patient. You are mine to worry about."),
                Emote("hilde", "heart"),
                Say("hilde", "Come in whenever you like, with a cough or without one. The kettle has always been on. It simply never had anyone to be on for.")),
            Play(
                "hilde_cottage",
                "hilde",
                Say("hilde", "Eight frostberries, deep as ink. I have put them up in a jar on the sill already, and the sill is the best-smelling place I have ever kept a thing."),
                Say("hilde", "A cottage. A bed, a stove and a shelf for the tins. I took the tins down and put them up again in a different order. They are happier. So am I."),
                Result(),
                Say("hilde", "The walls are thick. I pressed my hand to them in the dark and they gave a little of my own warmth back. That is the finest thing a wall can do.")),
            Play(
                "hilde_house",
                "hilde",
                Say("hilde", "Three bottles of ice bloom tonic for the shelf, and a house to stand them in. I tasted one, to be sure. It was good, and now I am sure."),
                Say("hilde", "A sickroom. Three beds, a basin, a lamp that does not swing. Nobody is in them yet. I checked, and then I checked again, because I would rather not trust the silence."),
                Result(),
                Say("rowan", "She asked for the window at the height of a bed, not a person. I said nobody does that. She said the patient does. Now I do. It is a very good window."),
                Say("hilde", "The tonic is for the shelf and not for me. I am saying that clearly, since I have just opened a second bottle.")),
            Play(
                "hilde_villa",
                "hilde",
                Say("hilde", "Two rime shards, and I held one up to the lamp. The whole room went blue and still. It is the loveliest cold thing I own, and I am not the least bit chilled."),
                Result(),
                Say("hilde", "A villa. A ward with eight beds, and a kitchen where the broth never stops. Patients say a room like this must be cold. It is the warmest I have ever worked in."),
                Emote("hilde", "laugh"),
                Say("hilde", "I walked its length counting the places a person could be sat down. Forty. I like a number that large. It means someone is going to be kind to them."),
                Say("hilde", "Come when the first snow falls. I shall be here, with the stove lit and my hands warm, and a very large pot of nothing in particular.")),
            Play("brisa_ask1", "brisa", Say("brisa", "A trapper does not ask twice, so I will ask once. Could you find {count} {item}? Leave them at the door. I will not thank you until the snow is gone, but I will remember.")),
            Play("brisa_ask2", "brisa", Say("brisa", "The line is long and the week is short. Need {count} {item}. Nothing fancy. A trap likes what it likes, and so do I.")),
            Play("brisa_ask3", "brisa", Say("brisa", "Forty winters I fed myself. Now I am asking you for {count} {item}, and it sits oddly in my mouth. Bring them, and say nothing about the oddness.")),
            Play("brisa_ask4", "brisa", Say("brisa", "I set out a spare stool and forgot that nobody was coming. Then you came. Could you bring {count} {item}? I would like to be of use to the one who sat on it.")),
            Play("brisa_ask5", "brisa", Say("brisa", "Bring me {count} {item}, friend. Do not hurry, the ice will keep. But come in out of the cold when you do. I have built the stove up.")),
            Play("ivar_ask1", "ivar", Say("ivar", "I have been thinking about this for some days. Could you bring {count} {item}? There is no hurry. The ice thaws when it thaws, and I do not much expect you to rush it.")),
            Play("ivar_ask2", "ivar", Say("ivar", "Fish are slow and so is my asking. Could you find {count} {item}? I will say thank you when I have worked out how much.")),
            Play("ivar_ask3", "ivar", Say("ivar", "I tried to ask this a different way and could not. Bring {count} {item}, if you can. I will sit by the hole until you do, which is where I would sit anyway.")),
            Play("ivar_ask4", "ivar", Say("ivar", "A man who asks little is easily mistaken for a man who wants little. I want {count} {item}. And your company, which I do not know how to ask for, so I ask for the other.")),
            Play("ivar_ask5", "ivar", Say("ivar", "I counted the holes I have fished and the people I have asked for help. The second number grows. Could you bring {count} {item}? I have been thinking thank you for days.")),
            Play("hilde_ask1", "hilde", Say("hilde", "Sit, then listen. I am short of {count} {item} and the pot is empty. Could you fetch them? Drink something first. I will wait. I am extremely good at waiting.")),
            Play("hilde_ask2", "hilde", Say("hilde", "A cold snap is coming, I can feel it in the knuckles. I need {count} {item} before it lands. Wear your thick socks when you go, and do not argue.")),
            Play("hilde_ask3", "hilde", Say("hilde", "I am a poor receiver of favors, so I will ask plainly. {count} {item}, if you can. And eat something before you bring them. Please. I mean that kindly.")),
            Play("hilde_ask4", "hilde", Say("hilde", "I have looked after a great many people and asked for nothing, and it made me a tiresome friend. So: {count} {item}, if you would. See, I am practicing.")),
            Play("hilde_ask5", "hilde", Say("hilde", "The kettle is on, the chair is warm, and I need {count} {item}. Bring them and stay for the broth. That is not a request. Well. It is a very polite order.")),
        ];
}
