namespace Markwardt.TownSim;

/// <summary>The two neighbors who come to the valley last: Dace the ferryman and Rue the potter, with everything that is said and made of them.</summary>
internal sealed partial class Catalog
{
    private List<(string Id, string Name, ItemKind Kind, int Price, int Fill, int Health, BuffKind Buff)> LatecomerItems()
        =>
        [
            ("tarred_rope", "Tarred Rope", ItemKind.Resource, 14, 0, 0, BuffKind.None),
            ("ash_oar", "Ash Oar", ItemKind.Resource, 150, 0, 0, BuffKind.None),
            ("boat_hook", "Boat Hook", ItemKind.Resource, 300, 0, 0, BuffKind.None),
            ("ferry_bell", "Ferry Bell", ItemKind.Resource, 380, 0, 0, BuffKind.None),
            ("ferry_lantern", "Ferry Lantern", ItemKind.Resource, 680, 0, 0, BuffKind.None),
            ("glaze", "Pottery Glaze", ItemKind.Resource, 22, 0, 0, BuffKind.None),
            ("glazed_jug", "Glazed Jug", ItemKind.Resource, 90, 0, 0, BuffKind.None),
            ("painted_tile", "Painted Tile", ItemKind.Resource, 36, 0, 0, BuffKind.None),
            ("celadon_bowl", "Celadon Bowl", ItemKind.Resource, 260, 0, 0, BuffKind.None),
            ("celadon_vase", "Celadon Vase", ItemKind.Resource, 560, 0, 0, BuffKind.None),
            ("ferrymans_cap", "Ferryman's Cap", ItemKind.Hat, 0, 0, 0, BuffKind.None),
            ("potters_scarf", "Potter's Headscarf", ItemKind.Hat, 0, 0, 0, BuffKind.None),
        ];

    private List<VillagerInfo> LatecomerVillagers()
        =>
        [
            new()
            {
                Id = "dace", Name = "Dace", Role = "Ferryman",
                Look = new() { Body = BodyType.Masculine, Skin = 6, Hair = 4, HairColor = 10, Eyes = 6, Beard = 4, Outfit = 16, OutfitColor = 7, OutfitColor2 = 3, OutfitColor3 = 9 },
                Umbrella = "6a8a3c",
                WinterHat = "trapper_hat",
                Cunning = 55,
                Personality = "Laconic, weathered and patient, answers a question after about the length of a crossing, counts everything in strokes and tides, never hurries a passenger and has never lost one, holds that everybody is going somewhere and is only a landing short of getting there, and sings under his breath when he thinks only the oars are listening.",
                Backstory = "Poled the same ferry across the same slow river for thirty years, until the town built a bridge and nobody needed him by noon. He sold his punt to a boy who wanted it more, took his pole and one lantern inland, and heard that this valley had a sloop in want of a hand and a coast with nobody to see across it.",
                Story = "I poled a ferry thirty years, until they built a bridge. Nobody mourned the ferry but me and the eels. I heard there was a sloop here wanting a hand, and a coast wanting someone who knows the water.",
                Offers = "Oars, tarred rope and a ferry's bell, the plain price of a crossing, and the patience to row anyone anywhere without once asking why.",
                Craft = "Ferry", Lesson = "oars and rope and the bells and lamps of a crossing",
                ArrivalCondition = "Sloop launched.",
                Loved = ["salt_cod", "chowder", "captains_grog"], Liked = ["fish_stew", "smelt_fry", "pickled_mackerel", "grilled_char", "rye_bread", "coffee_cup", "mint_tea", "baked_potato", "cattail", "shell", "sea_glass", "driftwood"], Disliked = ["slime_gel", "old_boot", "tin_can", "sushi"],
                Stock = [Sells("tarred_rope", 36), Sells("ash_oar", 330, 2), Sells("ferry_bell", 740, 3)],
                Room = new() { Wall = "wall_brick", Floor = "floor_slate", Rug = "blue" },
                Furniture = ["barrel", "crate", "rocking_chair", "wooden_bucket", "anchor", "buoy"],
                Lines =
                [
                    "One fare, one crossing and no remarks about the weather. The weather has heard them all.",
                    "A river is only a road that has decided to move. I take the road with it, politely.",
                    "Never row against the water. Row across it, and let it carry you the rest of the way. It is how I have lived.",
                    "Everyone I carry is going somewhere. Most of them are only a landing short.",
                    "I have rowed kings and goats across the same ford. Only one of them asked for a refund.",
                    "A good oar does not splash. If you hear it, the rower is thinking of something else.",
                    "The fog lifts when it has finished listening. Wait for it.",
                    "Count your strokes. If you lose count you are no longer crossing. You are drifting, and that is a different trade.",
                    "I keep a bell on the bow. Not for the boat. For whoever is on the far bank and needs to know somebody is coming.",
                    "Tar your rope in the cool of the day and your temper at the end of it.",
                    "A bridge is a ferry that has stopped paying attention.",
                    "Some nights the water tells you things. Mostly it says: mind the third rock.",
                ],
                Bloom = "cattail",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. The river runs high, brown and in a mood. I cross it anyway, at a respectful angle."),
                    new(Season.Summer, "Summer. The water is slow and green, and every dragonfly believes it is a passenger."),
                    new(Season.Fall, "Fall. Leaves ride the current ahead of me and I follow at their pace. They know the way better."),
                    new(Season.Winter, "Winter. The edges skin over at dawn. I break them with the oar and apologise to the ice."),
                    new(Season.Spring, "Spring. The first heron is back on the shallows. We have an understanding: I do not startle her, and she does not tell the fish."),
                    new(Season.Summer, "Summer. Midday on the water is a held breath. I try not to be the one who lets it out."),
                    new(Season.Fall, "Fall. The geese cross high, and I feel professionally outdone."),
                    new(Season.Winter, "Winter. The bow lantern burns twice as bright in the cold. Nothing else does, so I keep it company."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "river_path", "tarring rope at the landing"),
                    new(DayPhase.Afternoon, "pond", "reading the water for a change of weather"),
                    new(DayPhase.Afternoon, "well", "sitting on the well wall, watching water that stays put"),
                    new(DayPhase.Evening, "work", "mending a pair of oars"),
                    new(DayPhase.Evening, "home", "trimming the lantern for the night"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The tide is turning, or the river is. It makes little difference to the man at the oars."),
                    new(DayPhase.Afternoon, "Afternoon. A calm hour for a crossing, if you were thinking of one."),
                    new(DayPhase.Evening, "Evening. The bank is quiet and the lantern is lit. Sit, and I will not ask where you are going."),
                    new(DayPhase.Morning, "Morning. I was on the water before the sun and it let me have it. A small courtesy. I have noted it."),
                    new(DayPhase.Afternoon, "Afternoon. Nothing has been fished out of the river today that was not meant to be. A good report."),
                    new(DayPhase.Evening, "Evening. The last fare is home and the oars are dry. If you want a story, I am out. If you want company, sit."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 14,
                Presents = [new("rope", 10), new("smelt", 4), new("tarred_rope", 2)],
                PostThanks = "your parcel came across the water dry, which is the best thing I can say of any parcel. The string is now a perfectly good bell pull. Thank you.",
            },
            new()
            {
                Id = "rue", Name = "Rue", Role = "Potter",
                Look = new() { Body = BodyType.Feminine, Skin = 5, Hair = 12, HairColor = 1, Eyes = 2, Outfit = 9, OutfitChoices = new("1"), OutfitColor = 18, OutfitColor2 = 23, OutfitColor3 = 3 },
                Umbrella = "7cb49c",
                SummerHat = "bandana",
                Cunning = 65,
                Personality = "Warm, earthy and unhurried, talks to clay as to a stubborn child, holds that nothing is spoiled until it has been fired, hums at the wheel, leaves a thumbprint inside every pot and will not say whose it is, and gives away her seconds because a cracked bowl still holds soup.",
                Backstory = "Apprenticed to a potter who fired exactly one perfect vase in forty years and kept it in a drawer so as never to be disappointed by a second. She left at nineteen with a bag of kaolin and the conviction that pots are for using, and has looked ever since for a town with a market and an honest kiln.",
                Story = "My master made one perfect vase in forty years and kept it in a drawer. I decided pots were for soup. I heard this valley had a market and good clay, and I came.",
                Offers = "Glaze, jugs and painted tiles, celadon bowls and vases, and a rack of seconds she gives to anyone who will actually use them.",
                Craft = "Glaze", Lesson = "glazes and the fired ware that wears them",
                ArrivalCondition = "Market square built.",
                Loved = ["tea_set", "fired_mug", "pumpkin_pie"], Liked = ["mushroom_soup", "hot_pot", "turnip_stew", "cornbread", "rye_bread", "green_tea", "mint_tea", "coffee_cup", "daffodil", "sunflower", "elderflower", "pressed_flower"], Disliked = ["slime_gel", "old_boot", "tin_can", "toad_skin"],
                Stock = [Sells("glaze", 60), Sells("glazed_jug", 240, 2), Sells("celadon_bowl", 590, 3)],
                Room = new() { Wall = "wall_brick", Floor = "floor_terracotta", Rug = "green" },
                Furniture = ["potters_wheel", "kiln", "clay_pot", "garden_urn", "drying_rack", "flower_pot"],
                Lines =
                [
                    "Clay remembers everything. Every thumb that ever pressed it. That is why I wash my hands before I start, and my conscience after.",
                    "A pot is a hole with opinions about its shape.",
                    "Never hurry a kiln. It has been hot a very long time, and none of it is your fault.",
                    "I make seconds on purpose. A bowl that is too perfect never gets filled.",
                    "If it cracks in the fire, it wanted to. I only wanted to be there when it did.",
                    "Glaze is the part of a pot that says what it thinks. The clay underneath just holds.",
                    "I leave a thumbprint inside every piece. Do not ask whose. It is the only signature I allow.",
                    "A good jug pours without dribbling and stands without wobbling. Most people manage neither.",
                    "Wet your hands before you touch the wheel, and your tongue before you touch an opinion.",
                    "Clay and I have an arrangement. I give it a shape, and it tells me which of us was right.",
                    "Everything breaks. The only choice is whether it breaks full or empty. I prefer full.",
                    "Perfect pots are for drawers. Useful pots are for tables. I make tables.",
                ],
                Bloom = "tulip",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. The clay beds soften and every bank smells like a new bowl. It is the best week of the year to be underfoot."),
                    new(Season.Summer, "Summer. Things dry too fast and crack, so I work at dawn and sit in the shade like a sensible lizard."),
                    new(Season.Fall, "Fall. The kiln is lit from first light and the whole lane smells of warm brick. Nobody complains."),
                    new(Season.Winter, "Winter. A kiln is the only honest fire in the valley. I let anyone warm their hands at it who does not ask for a discount."),
                    new(Season.Spring, "Spring. The rain got into the clay pile and it is sulking. I let it. Everyone is allowed a day."),
                    new(Season.Summer, "Summer. Glaze dries glassy in the heat, and I stand and look at it for far longer than is dignified."),
                    new(Season.Fall, "Fall. Leaves go into the kiln ash and come out green on a bowl. I take no credit. The leaves do."),
                    new(Season.Winter, "Winter. Frost cracks a pot left out overnight, so I carry them in like children. They sulk about it too."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "river_path", "digging clay at the bank"),
                    new(DayPhase.Afternoon, "market", "arranging bowls so the best one is not obvious"),
                    new(DayPhase.Afternoon, "well", "washing clay off her forearms"),
                    new(DayPhase.Evening, "work", "turning the last bowl of the day"),
                    new(DayPhase.Evening, "home", "listening to the kiln tick as it cools"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The kiln is cooling and the wheel is warming up. Between them I am nearly a person."),
                    new(DayPhase.Afternoon, "Afternoon. I am up to the elbows in something that will be a bowl or a lesson. Either way, hello."),
                    new(DayPhase.Evening, "Evening. Everything is stacked, covered and damp. I know the feeling. Sit down."),
                    new(DayPhase.Morning, "Morning. Opened the kiln at dawn and one in nine came out a miracle. I am choosing to ignore the other eight."),
                    new(DayPhase.Afternoon, "Afternoon. If I seem distracted, I am. A glaze is doing something in the corner and I want to see how it ends."),
                    new(DayPhase.Evening, "Evening. The wheel is still and my hands are grey to the wrist. It is the best I look all week."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 24,
                Presents = [new("clay", 12), new("glaze", 4), new("glazed_jug", 1)],
                PostThanks = "your parcel arrived whole, which is more than I can say for most things I have made. I put the box on the shelf and the string round a jug. Thank you.",
            },
        ];

    private List<RecruitInfo> LatecomerRecruits()
        =>
        [
            new() { Villager = "dace", After = ["finn"], Intro = "Oars, tar and a lantern for the dark. Put me a tent by the water with a bank to pull up to, and nobody in this valley will wait for a crossing again.", Tent = Cost(("plank", 30), ("hardwood", 10), ("rope", 14)), TentGold = 350, Supplies = Cost(("sap", 8), ("bread", 5)) },
            new() { Villager = "rue", After = ["orrin"], Intro = "Clay, a wheel and a kiln that does not lie. A tent with a flat floor and a bench for the wet things, and the market will not want for a bowl.", Tent = Cost(("brick", 20), ("plank", 20), ("rope", 8)), TentGold = 250, Supplies = Cost(("clay", 20), ("bread", 4)) },
        ];

    private List<TaskInfo> LatecomerTasks()
        =>
        [
            new() { Id = "dace_cottage", Villager = "dace", Title = "Fixings for a cottage", Needs = Cost(("rope", 8)), Raises = 1 },
            new() { Id = "dace_house", Villager = "dace", Title = "Fixings for a house", Needs = Cost(("sea_salt", 4), ("plank", 14)), Raises = 2, Home = 1 },
            new() { Id = "dace_villa", Villager = "dace", Title = "Fixings for a villa", Needs = Cost(("chowder", 2), ("hardwood", 8)), Raises = 3, Home = 2 },
            new() { Id = "rue_cottage", Villager = "rue", Title = "Fixings for a cottage", Needs = Cost(("clay", 12)), Raises = 1 },
            new() { Id = "rue_house", Villager = "rue", Title = "Fixings for a house", Needs = Cost(("kaolin", 6), ("brick", 12)), Raises = 2, Home = 1 },
            new() { Id = "rue_villa", Villager = "rue", Title = "Fixings for a villa", Needs = Cost(("tea_set", 2), ("slab", 6)), Raises = 3, Home = 2 },
        ];

    private List<ErrandInfo> LatecomerErrands()
        =>
        [
            new() { Villager = "dace", Title = "A Sound Keel Before the Ice", Hat = "ferrymans_cap", Ask = "The ferry has a soft plank in her keel and the tow line is down to a thread. Planks for the keel, rope for the line and sap to seal the seams. Could you bring them?", Thanks = "Tight as a drum. She will not take a drop till spring. Here, take my second cap. It has crossed more water than anyone has crossed hot dinners.", Needs = Cost(("plank", 16), ("rope", 12), ("sap", 8)) },
            new() { Villager = "rue", Title = "Clay for a Long Firing", Hat = "potters_scarf", Ask = "A kiln cracks if it is fed damp clay and impatient wood. I need clay, kaolin for the glaze and coal for a firing that will not be hurried. Could you gather them?", Thanks = "Look at that glaze, it ran like honey. Take my headscarf. It has held back more clay than any hair should have to.", Needs = Cost(("clay", 30), ("kaolin", 8), ("coal", 6)) },
        ];

    private List<CompanionInfo> LatecomerCompanions()
        =>
        [
            new() { Villager = "dace", Knack = CompanionKnack.Angler, Help = "Dace walks beside you with a pole over his shoulder and a line in his pocket: fish bite sooner.", Joins = "Let me put the oars up. The river will keep. It always has, and it is rude about it.", Leaves = "The landing will be wanting me. Somebody is always waiting on a landing. Good day." },
            new() { Villager = "rue", Knack = CompanionKnack.Stone, Help = "Rue carries a clay spade and an eye for what lies under things: each rock you break gives one more.", Joins = "Let me wash my hands. I will not shake yours until they are respectable, and I will not be respectable for long.", Leaves = "The wheel will be getting cold, and so will my opinions. Good day, and mind your pots." },
        ];

    private List<KeepsakeInfo> LatecomerKeepsakes()
        =>
        [
            new() { Villager = "dace", Name = "clay pipe", Thanks = "My pipe! I have been sucking on a cold oar peg for three days, and it tastes of nothing. Thank you." },
            new() { Villager = "rue", Name = "potter's rib", Thanks = "My rib! I have been shaping with a spoon and a prayer, and the spoon wants a word. Thank you." },
        ];

    private List<ChoreInfo> LatecomerChores()
        =>
        [
            new() { Villager = "dace", Kind = ChoreKind.Fetch, Deed = "poled a stranger over at first light and was paid in coin", Money = 75 },
            new() { Villager = "dace", Kind = ChoreKind.Fetch, Deed = "dragged the slack water and kept what snagged", Finds = ["driftwood", "shell", "clay"], Count = 2 },
            new() { Villager = "dace", Kind = ChoreKind.Fetch, Deed = "took a cold crossing for a stranger and was paid in fish", Finds = ["smelt"], Chance = 60 },
            new() { Villager = "rue", Kind = ChoreKind.Fetch, Deed = "unloaded the kiln and kept the best piece", Finds = ["clay_pot"], Chance = 60 },
            new() { Villager = "rue", Kind = ChoreKind.Fetch, Deed = "dug the good clay at the bank and carried it home", Finds = ["clay"], Count = 4 },
            new() { Villager = "rue", Kind = ChoreKind.Fetch, Deed = "sold a jug at the market and came back with the takings", Money = 90 },
        ];

    private List<KindnessInfo> LatecomerKindnesses()
        =>
        [
            new() { Villager = "dace", Title = "A coil of tarred rope", Words = "Four fathoms of the good stuff. It will hold a boat, a barn door or a bad idea. Do not trust it with the last.", Kind = KindnessKind.Gift, Item = "tarred_rope", Count = 4 },
            new() { Villager = "dace", Title = "A swallow from the flask", Words = "Not a drink. A medicine that happens to be a drink. Down it goes. There. The river has been pouring that into me for thirty years, and I am still here.", Kind = KindnessKind.Heal },
            new() { Villager = "dace", Title = "A string of smelt", Words = "Five of them, still cold. The river was feeling generous, and I did not argue. Take them before it changes its mind.", Kind = KindnessKind.Gift, Item = "smelt", Count = 5 },
            new() { Villager = "rue", Title = "A tea set from the shelf", Words = "One of the good ones, with the handle on the right way round. A tea set is just a promise to sit down. Keep it.", Kind = KindnessKind.Gift, Item = "tea_set", Count = 1 },
            new() { Villager = "rue", Title = "Rain from a clay jar", Words = "I keep a few jars of rainwater by the kiln for the glaze. Today your beds are getting them instead. The glaze can wait. Soil never can.", Kind = KindnessKind.Water },
            new() { Villager = "rue", Title = "A sack of the pale clay", Words = "Twelve fistfuls of the white stuff. Fine as flour and twice as fussy. Be kind to it. It will be kind to the teapot.", Kind = KindnessKind.Gift, Item = "kaolin", Count = 12 },
        ];

    private List<ChatInfo> LatecomerChats()
        =>
        [
            new() { Villager = "dace", Opening = "Hush a moment. There. Did you hear it? The river changing its mind. It does that around now.", Closing = "Mind the bank on the way home. It is softer than it looks, which is also true of me, in confidence." },
            new() { Villager = "dace", Opening = "A heron followed me upriver this morning. I think she is after a better job. I am not offering one.", Closing = "If a boat ever drifts by with nobody in it, call me. Not for the boat. For whoever ought to be in it." },
            new() { Villager = "dace", Opening = "Come aboard, if you like. Sit in the stern and say nothing. It is the best fare I carry, and it costs me nothing.", Closing = "Next time we will go farther out. I will not tell you where. It is a courtesy to the place." },
            new() { Villager = "rue", Opening = "Hold this. No, with both hands, like a bird. Now tell me it does not feel like it has a pulse.", Closing = "If it wobbles, bring it back. If it does not, bring it back anyway. I like to see where my pots end up." },
            new() { Villager = "rue", Opening = "I lost a whole firing this morning. Sixteen bowls, one crack, and all of them looking me in the eye. I am thinking of a very long walk.", Closing = "Thank you for listening. The next kiln will be better, or it will be fuel. Both are a kind of progress." },
            new() { Villager = "rue", Opening = "Come in, mind the wheel. Everything on that shelf is a second, and everything on the table is a first. I cannot tell which is which.", Closing = "Take one on your way out. Not the one you think. The other one. It has been waiting for somebody like you." },
        ];

    private List<RecipeInfo> LatecomerRecipes()
        =>
        [
            new() { Output = "tarred_rope", Count = 2, Ingredients = Cost(("rope", 2), ("sap", 3), ("coal", 1)), Teacher = "dace" },
            new() { Output = "ash_oar", Ingredients = Cost(("hardwood", 2), ("plank", 2), ("tarred_rope", 1)), Teacher = "dace" },
            new() { Output = "boat_hook", Ingredients = Cost(("iron_bar", 1), ("hardwood", 2), ("tarred_rope", 1)), Teacher = "dace", Home = 1 },
            new() { Output = "ferry_bell", Ingredients = Cost(("copper_bar", 2), ("beam", 1), ("tarred_rope", 1)), Teacher = "dace", Home = 2 },
            new() { Output = "ferry_lantern", Ingredients = Cost(("copper_bar", 2), ("sea_glass", 2), ("tarred_rope", 1), ("coal", 2)), Teacher = "dace", Home = 3 },
            new() { Output = "glaze", Count = 2, Ingredients = Cost(("kaolin", 2), ("sea_salt", 1), ("coal", 1)), Teacher = "rue" },
            new() { Output = "glazed_jug", Ingredients = Cost(("clay", 4), ("glaze", 1), ("kaolin", 1)), Teacher = "rue" },
            new() { Output = "painted_tile", Count = 4, Ingredients = Cost(("terracotta_tile", 4), ("glaze", 1), ("kaolin", 1)), Teacher = "rue", Home = 1 },
            new() { Output = "celadon_bowl", Ingredients = Cost(("kaolin", 3), ("glaze", 2), ("clay", 2)), Teacher = "rue", Home = 2 },
            new() { Output = "celadon_vase", Ingredients = Cost(("kaolin", 6), ("glaze", 3), ("crystal", 1)), Teacher = "rue", Home = 3 },
        ];
}
