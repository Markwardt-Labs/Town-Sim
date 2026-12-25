namespace Markwardt.TownSim;

/// <summary>The two neighbors who come to the valley late: Ansel the cartographer and Linden the beekeeper, with everything that is said and made of them.</summary>
internal sealed partial class Catalog
{
    private List<(string Id, string Name, ItemKind Kind, int Price, int Fill, int Health, BuffKind Buff)> NewcomerItems()
        =>
        [
            ("parchment", "Parchment", ItemKind.Resource, 20, 0, 0, BuffKind.None),
            ("trail_map", "Trail Map", ItemKind.Resource, 150, 0, 0, BuffKind.None),
            ("pocket_compass", "Pocket Compass", ItemKind.Resource, 300, 0, 0, BuffKind.None),
            ("brass_spyglass", "Brass Spyglass", ItemKind.Resource, 460, 0, 0, BuffKind.None),
            ("valley_atlas", "Valley Atlas", ItemKind.Resource, 1100, 0, 0, BuffKind.None),
            ("beeswax", "Beeswax", ItemKind.Resource, 45, 0, 0, BuffKind.None),
            ("beeswax_candle", "Beeswax Candle", ItemKind.Resource, 140, 0, 0, BuffKind.None),
            ("honey_mead", "Honey Mead", ItemKind.Food, 360, 400, 45, BuffKind.Might),
            ("propolis_salve", "Propolis Salve", ItemKind.Resource, 240, 0, 0, BuffKind.None),
            ("bee_bread", "Bee Bread", ItemKind.Food, 420, 560, 60, BuffKind.Speed),
            ("surveyors_hat", "Surveyor's Hat", ItemKind.Hat, 0, 0, 0, BuffKind.None),
            ("bee_veil", "Beekeeper's Veil", ItemKind.Hat, 0, 0, 0, BuffKind.None),
        ];

    private List<VillagerInfo> NewcomerVillagers()
        =>
        [
            new()
            {
                Id = "ansel", Name = "Ansel", Role = "Cartographer",
                Look = new() { Body = BodyType.Masculine, Skin = 4, Hair = 2, HairColor = 5, Eyes = 5, Beard = 3, Outfit = 10, OutfitColor = 21, OutfitColor2 = 0, OutfitColor3 = 20 },
                Umbrella = "4c7c8c",
                WinterHat = "surveyors_hat", SummerHat = "surveyors_hat",
                Cunning = 75,
                Personality = "Exact, dry and quietly romantic about empty paper, gives every distance in paces and every hour as a bearing, corrects maps and people with the same courtesy, will not call a place found until it is drawn, leaves one corner of every chart blank for what he got wrong, and has drawn four hundred coasts without ever standing on a deck.",
                Backstory = "Surveyed borders for a crown office until a flood took the archive with him in it. He came out on the office door, flat on his back, and drew the shore from it in charcoal so a passing boatman could steer by it. Nobody asked him to redraw the archive, so he went looking for ground nobody had drawn.",
                Story = "I surveyed borders for a crown office until a flood took the archive and the office with it. Nobody asked me to redraw anything, so I came to draw something nobody had.",
                Offers = "Parchment, trail maps and surveyor's instruments, a chart of every shore a ship may reach, and the plain count of how far it is to anywhere.",
                Craft = "Chart", Lesson = "charts and instruments for finding the way",
                ArrivalCondition = "A far island reached by ship.",
                Loved = ["sea_chart", "old_compass", "lodestone"], Liked = ["parchment", "trail_map", "pocket_compass", "brass_spyglass", "feather", "crystal", "coffee_cup", "green_tea", "mint_tea", "rye_bread", "cheese", "oat_cookies", "pressed_flower", "moonstone", "ancient_coin"], Disliked = ["slime_gel", "old_boot", "tin_can", "toad_skin"],
                Stock = [Sells("parchment", 40), Sells("lodestone", 160), Sells("trail_map", 340, 2), Sells("pocket_compass", 700, 3)],
                Room = new() { Wall = "wall_panels", Floor = "floor_birch", Rug = "teal" },
                Furniture = ["globe", "tapestry", "bookshelf", "workbench", "floor_lamp", "telescope"],
                Lines =
                [
                    "Forty paces to the well, sixty to the board, and the pond is a courtesy I extend to the water.",
                    "A map is only an argument with the ground. I tend to lose, and I tend to redraw.",
                    "I leave one corner of every chart blank. It is where I put what I got wrong.",
                    "Never trust a chart with no mistakes in it. Somebody has been tidying.",
                    "North is a convention, true north is a rumor and magnetic north is a mood.",
                    "A blank on the map is not empty. It is a place nobody has been honest about yet.",
                    "Distances lie uphill and tell the truth downhill. I apply a correction and a small apology.",
                    "Everyone calls the valley small. I have walked it twice and it is still larger than my paper.",
                    "A good chart makes the road shorter by being honest about the hills.",
                    "Do not tell me where you are lost. Tell me where you last were certain, and we will triangulate.",
                    "I have drawn six coasts from memory and one from a ferry deck. Only the ferry deck coast was ever praised.",
                    "Ink dries, but a bearing once taken is permanent. It is the one thing about me that is.",
                ],
                Bloom = "aster",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. Every stream has moved a little in the night, and I have a pencil for the occasion."),
                    new(Season.Summer, "Summer. The shadows are short and honest, and I get my best bearings between noon and one."),
                    new(Season.Fall, "Fall. The leaves come down and the ground shows its shape again. It is the best time to draw it."),
                    new(Season.Winter, "Winter. Snow fills every low place and flatters the whole valley. I draw it anyway, without the flattery."),
                    new(Season.Spring, "Spring floods are the survey's oldest enemy. I do not hold it against them. They only want a new line."),
                    new(Season.Summer, "Summer haze softens the far ridge. I mark it with a dotted line and a note: believed."),
                    new(Season.Fall, "Fall fog hides the near fields and shows the far ones. I find it a restful way to be wrong."),
                    new(Season.Winter, "Winter nights are the best for stars, and the stars are the best for finding where one is. Ione says so too."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "mine_entrance", "sketching the ridge from the mine road"),
                    new(DayPhase.Afternoon, "plaza", "checking the plaza against his own chart"),
                    new(DayPhase.Afternoon, "ruins_gate", "taking a bearing on the old gate"),
                    new(DayPhase.Evening, "work", "inking the day's survey"),
                    new(DayPhase.Evening, "home", "pinning the new sheet to the wall"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Sun at about eighty degrees, wind from the west and no excuses for being late."),
                    new(DayPhase.Afternoon, "Afternoon. The shadows have turned a quarter since I last looked. I find that restful."),
                    new(DayPhase.Evening, "Evening. The light is failing at a rate I find acceptable. Sit, and I will tell you where we are."),
                    new(DayPhase.Morning, "Morning. I paced the lane at dawn and it was a pace longer than yesterday. I am choosing to be pleased."),
                    new(DayPhase.Afternoon, "Afternoon. Everything is where I drew it, give or take a hill. That is a good day."),
                    new(DayPhase.Evening, "Evening. The day is surveyed and the ink is drying. A fine time to be somewhere known."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 26,
                Presents = [new("parchment", 12), new("lodestone", 2), new("brass_spyglass", 1)],
                PostThanks = "your parcel arrived dry, undamaged and, I am pleased to record, exactly where the label said it would be. I have pinned the label to the wall. Thank you.",
            },
            new()
            {
                Id = "linden", Name = "Linden", Role = "Beekeeper",
                Look = new() { Body = BodyType.Feminine, Skin = 1, Hair = 15, HairChoices = new("1"), HairColor = 5, HairAccent = 7, Eyes = 2, Outfit = 17, OutfitColor = 7, OutfitColor2 = 0, OutfitColor3 = 20 },
                Umbrella = "e0b030",
                SummerHat = "bee_veil",
                Cunning = 60,
                Personality = "Deadpan, unhurried and cheerful, reports the hive's affairs like court gossip, so that the queen is in a mood and a worker has been seen with pollen she cannot account for, is stung weekly and unbothered, moves slowly on purpose and expects the same of visitors, and talks about bees because it is easier than talking about herself.",
                Backstory = "Raised by an aunt who kept forty skeps and a grudge against sugar, and who left her both. She kept the hives through two bad winters and one good one, sat up a whole night with the last of a failing hive and brought it through, and came to the valley when somebody mentioned a bee house and more flowers than anyone could use.",
                Story = "My aunt left me forty hives and a grudge against sugar. I have kept both. I heard this valley had more flowers than anyone could use, and I thought: not while I am alive.",
                Offers = "Honey and beeswax from her own hives, candles, mead and a salve for every sting, and the gossip of a hive that is quite sure it runs the valley.",
                Craft = "Hive", Lesson = "things from the hive and the honey press",
                ArrivalCondition = "Three jars of honey gathered.",
                Loved = ["lavender_honey", "honey_cake", "honeyed_porridge"], Liked = ["honey", "blossom_honey", "tulip_honey", "sunflower_honey", "pancakes", "lemonade", "green_tea", "mint_tea", "apple", "oat_cookies", "daffodil", "sunflower", "elderflower", "pressed_flower"], Disliked = ["slime_gel", "old_boot", "maple_syrup", "maple_candy"],
                Stock = [Sells("beeswax", 120), Sells("beeswax_candle", 320, 2), Sells("lavender_honey", 420, 3)],
                Room = new() { Wall = "wall_plaster", Floor = "floor_walnut", Rug = "ochre" },
                Furniture = ["preserves_jar", "flower_pot", "garden_urn", "rocking_chair", "drying_rack", "clay_pot"],
                Lines =
                [
                    "The queen has not spoken to the drones in a week. I am staying out of it, which is the only advice I ever give.",
                    "Do not wave your arms. They are not angry. They simply do not know you yet, and will assume the worst, as anyone would.",
                    "A hive is a very small kingdom with a very bad succession plan. I admire it enormously.",
                    "I have been stung four times today. Three were my fault and one was a misunderstanding. I have apologized to all four.",
                    "Lavender in the morning, clover by noon, and by evening they are all too tired to be rude. It is how I plan my day.",
                    "If you hear humming and cannot see the source, that is the hive thinking aloud. Walk on. It dislikes an audience.",
                    "Honey is only what is left over from other people's work. Bees know this. The rest of us should be humbler.",
                    "Never trust a flower that closes at noon. It has been told something.",
                    "I am not slow. I am calibrated. There is a difference, and the bees can tell.",
                    "A swarm is a family argument that has found a tree.",
                    "It is the dark honey that has the most to say. The light honey is merely polite.",
                    "Gossip is only news that has been properly steeped.",
                ],
                Bloom = "sunflower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. The hive wakes up cross and hungry, which is the correct way to wake up."),
                    new(Season.Summer, "Summer. Every flower is open and every bee is insufferable about it."),
                    new(Season.Fall, "Fall. The drones have been told, kindly, to leave. It is the saddest kind of housekeeping."),
                    new(Season.Winter, "Winter. They huddle round the queen in a ball and shiver as one. I bring a blanket and my sympathy."),
                    new(Season.Spring, "Spring. The first willow catkin is out and the whole hive has heard of it. There has been a meeting."),
                    new(Season.Summer, "Summer. The clover is up to the fence and so are the girls. I am only here to hold the ladder."),
                    new(Season.Fall, "Fall. The last asters are open, and every bee still flying has the look of someone doing overtime."),
                    new(Season.Winter, "Winter. I put my ear to the box each morning and listen for the hum. A hum is good news. Silence is a letter."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "forest_edge", "listening at the hives"),
                    new(DayPhase.Afternoon, "market", "selling comb honey and refusing to haggle"),
                    new(DayPhase.Afternoon, "pond", "watching the girls drink at the water"),
                    new(DayPhase.Evening, "work", "scraping wax off the extractor"),
                    new(DayPhase.Evening, "home", "reading the hive's log by candlelight"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The girls are up and already complaining about the dew. Walk slowly. Everyone is."),
                    new(DayPhase.Afternoon, "Afternoon. Peak traffic at the clover. I am not saying there is a queue, I am saying there is a queue."),
                    new(DayPhase.Evening, "Evening. They are all home, all present and all very smug about it. I could learn from them."),
                    new(DayPhase.Morning, "Morning. A scout came back at dawn with news about the sunflowers. I am told it was exciting."),
                    new(DayPhase.Afternoon, "Afternoon. A bee landed on my hat and made a point of it. I took the hint and the hat off."),
                    new(DayPhase.Evening, "Evening. The hum has dropped to a murmur, which means the day is done. I keep to the same hours, on principle."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 15,
                Presents = [new("honey", 5), new("beeswax_candle", 3), new("lavender_honey", 3)],
                PostThanks = "your parcel came in one piece and nothing in it buzzed, which is the best thing a parcel can do. I have put it by the window where the light is kind. Thank you.",
            },
        ];

    private List<RecruitInfo> NewcomerRecruits()
        =>
        [
            new() { Villager = "ansel", After = ["halvard"], Intro = "Charts, trail maps and one very good pencil. Put up a tent with a long table and a north window, and I will draw you everything past the last fence post.", Tent = Cost(("plank", 30), ("beam", 10), ("rope", 12)), TentGold = 300, Supplies = Cost(("copper_bar", 2), ("bread", 5)) },
            new() { Villager = "linden", After = ["tamsin"], Intro = "Bees, comb and a tendency to stand very still. A tent near the flowers and a bench for the press, and the whole valley will have honey to complain about.", Tent = Cost(("wood", 20), ("plank", 25), ("rope", 10)), TentGold = 150, Supplies = Cost(("fiber", 20), ("bread", 4)) },
        ];

    private List<TaskInfo> NewcomerTasks()
        =>
        [
            new() { Id = "ansel_cottage", Villager = "ansel", Title = "Fixings for a cottage", Needs = Cost(("feather", 6)), Raises = 1 },
            new() { Id = "ansel_house", Villager = "ansel", Title = "Fixings for a house", Needs = Cost(("lodestone", 2), ("plank", 12)), Raises = 2, Home = 1 },
            new() { Id = "ansel_villa", Villager = "ansel", Title = "Fixings for a villa", Needs = Cost(("crystal", 2), ("slab", 8)), Raises = 3, Home = 2 },
            new() { Id = "linden_cottage", Villager = "linden", Title = "Fixings for a cottage", Needs = Cost(("sap", 6)), Raises = 1 },
            new() { Id = "linden_house", Villager = "linden", Title = "Fixings for a house", Needs = Cost(("sunflower", 4), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "linden_villa", Villager = "linden", Title = "Fixings for a villa", Needs = Cost(("honey_cake", 2), ("beam", 6)), Raises = 3, Home = 2 },
        ];

    private List<ErrandInfo> NewcomerErrands()
        =>
        [
            new() { Villager = "ansel", Title = "Fair Ink and a True Needle", Hat = "surveyors_hat", Ask = "My theodolite has a bent needle and my last quill has split. Lodestone for a new needle, copper bars for the housing and feathers for quills. Could you gather them?", Thanks = "True north at last, or near enough that the difference is a matter of opinion. Take my spare hat. It has stood in a great many fields and never once told me I was wrong.", Needs = Cost(("lodestone", 2), ("copper_bar", 3), ("feather", 4)) },
            new() { Villager = "linden", Title = "Hives Before the Frost", Hat = "bee_veil", Ask = "The old boxes have gone soft at the corners and the frost is not far off. Planks for new ones, fiber for the skeps and sap to seal the cracks. Would you see to it?", Thanks = "Dry, tight and humming. The queen has already inspected the new boxes and decided to take the credit. Here, my second veil. It has kept more stings off me than prayer.", Needs = Cost(("plank", 12), ("fiber", 20), ("sap", 6)) },
        ];

    private List<CompanionInfo> NewcomerCompanions()
        =>
        [
            new() { Villager = "ansel", Knack = CompanionKnack.Lantern, Help = "Ansel walks beside you with a lantern held high and a chart under his arm: monsters hurt you a fifth less in the evening and underground.", Joins = "Let me pocket the dividers. A survey can be interrupted. A friendship, as a rule, should not.", Leaves = "The sheet is waiting, as it always is, with its corner blank. Good day, and mind your bearings." },
            new() { Villager = "linden", Knack = CompanionKnack.Distill, Help = "Linden carries a stoppered flask of her own mead and tops you up at every stop: brews you drink along the way last longer.", Joins = "Let me see the girls are settled. They are, they only like to be told.", Leaves = "The hive will be wondering where I have got to. I shall say I was holding the fort. I was not." },
        ];

    private List<KeepsakeInfo> NewcomerKeepsakes()
        =>
        [
            new() { Villager = "ansel", Name = "brass dividers", Thanks = "My dividers! I have been measuring the valley with a piece of string and a guess, and the guess has had enough. Thank you." },
            new() { Villager = "linden", Name = "bee smoker", Thanks = "My smoker! I have been calming bees with my breath, and they took it personally. Thank you." },
        ];

    private List<ChoreInfo> NewcomerChores()
        =>
        [
            new() { Villager = "ansel", Kind = ChoreKind.Fetch, Deed = "walked the old boundary and pocketed what the surveyors left behind", Finds = ["lodestone"], Chance = 40 },
            new() { Villager = "ansel", Kind = ChoreKind.Fetch, Deed = "redrew a coastline from memory and was paid by a pleased sailor", Money = 85 },
            new() { Villager = "ansel", Kind = ChoreKind.Fetch, Deed = "traced the stream to its source and kept the odd find", Finds = ["feather", "pressed_flower", "clay"], Count = 2 },
            new() { Villager = "linden", Kind = ChoreKind.Fetch, Deed = "robbed the hives gently and kept the first frame", Finds = ["honey"], Chance = 60 },
            new() { Villager = "linden", Kind = ChoreKind.Fetch, Deed = "scraped the extractor clean and saved every curl of wax", Finds = ["beeswax"], Count = 2 },
            new() { Villager = "linden", Kind = ChoreKind.Fetch, Deed = "followed a stray swarm across three fields and came back sticky", Finds = ["blossom_honey", "sunflower_honey", "tulip_honey", "lavender_honey"], Chance = 40 },
        ];

    private List<KindnessInfo> NewcomerKindnesses()
        =>
        [
            new() { Villager = "ansel", Title = "A pair of trail maps", Words = "Two of the good ones. The coast is accurate, the hills are approximate and the pond is a courtesy. Do not rely on the pond.", Kind = KindnessKind.Gift, Item = "trail_map", Count = 2 },
            new() { Villager = "ansel", Title = "A surveyor's stance", Words = "Feet apart, weight forward and always know your retreat. I have measured it. It is two paces and a half. There. You will hit harder, and with a plan.", Kind = KindnessKind.Drill },
            new() { Villager = "ansel", Title = "A pocket of lodestones", Words = "Three lodestones. They always point home. If yours ever does not, it is you who has moved.", Kind = KindnessKind.Gift, Item = "lodestone", Count = 3 },
            new() { Villager = "linden", Title = "A word with the machines", Words = "I told the bees to hurry. They said no. So I told the machines to hurry instead, and the machines were embarrassed enough to listen.", Kind = KindnessKind.Hurry },
            new() { Villager = "linden", Title = "Three jars from the good hive", Words = "Three jars from the hive that likes me. It is the only one, and it does not like me much. Do not mention the jars to the others.", Kind = KindnessKind.Gift, Item = "honey", Count = 3 },
            new() { Villager = "linden", Title = "A spoon of the dark stuff", Words = "Open. There. Dark honey with a little propolis, and a promise not to tell anyone how you made that face. You will mend. Slowly. Everything does.", Kind = KindnessKind.Heal },
        ];

    private List<ChatInfo> NewcomerChats()
        =>
        [
            new() { Villager = "ansel", Opening = "Stand there a moment. No, a little left. I am correcting the pond and you are in the way.", Closing = "Mind the third stone from the gate. It is a quarter pace out of true, and I have not forgiven it." },
            new() { Villager = "ansel", Opening = "I measured the road to the board this morning and got a different answer from last week. I am choosing to blame the road.", Closing = "If you find anything the map does not show, tell me. Not the dull things. The ones that should not be there." },
            new() { Villager = "ansel", Opening = "Come in, mind the table. Everything on it is in its proper place, which is why it looks like chaos.", Closing = "Go straight home, if you can. If you cannot, the long way is also on the chart." },
            new() { Villager = "linden", Opening = "Shh. Listen. No, nothing. That is the hum of a hive that is pretending it has nothing to hide.", Closing = "Walk slowly on the way out. The girls are still discussing you, and they would like to finish." },
            new() { Villager = "linden", Opening = "A drone sat on my shoulder all morning. I did not have the heart. He has never been so important.", Closing = "If a bee follows you home, say thank you and leave the door open. They always know the way back." },
            new() { Villager = "linden", Opening = "You smell of clover. They will love you. It is not a compliment, they love anything that smells of lunch.", Closing = "Take a little comb for the road. Do not eat it all. Or do. I have more, and the girls have opinions." },
        ];

    private List<RecipeInfo> NewcomerRecipes()
        =>
        [
            new() { Output = "parchment", Count = 2, Ingredients = Cost(("fiber", 12), ("sap", 2)), Teacher = "ansel" },
            new() { Output = "trail_map", Ingredients = Cost(("parchment", 1), ("feather", 2), ("coal", 1)), Teacher = "ansel" },
            new() { Output = "pocket_compass", Ingredients = Cost(("lodestone", 1), ("copper_bar", 2), ("crystal", 1)), Teacher = "ansel", Home = 1 },
            new() { Output = "brass_spyglass", Ingredients = Cost(("crystal", 2), ("copper_bar", 3), ("rope", 1)), Teacher = "ansel", Home = 2 },
            new() { Output = "valley_atlas", Ingredients = Cost(("trail_map", 3), ("feather", 4), ("rope", 2)), Teacher = "ansel", Home = 3 },
            new() { Output = "beeswax", Count = 2, Ingredients = Cost(("honey", 1)), Teacher = "linden" },
            new() { Output = "beeswax_candle", Ingredients = Cost(("beeswax", 2), ("fiber", 4)), Teacher = "linden" },
            new() { Output = "honey_mead", Ingredients = Cost(("honey", 2), ("apple", 1)), Teacher = "linden", Home = 1 },
            new() { Output = "propolis_salve", Ingredients = Cost(("beeswax", 2), ("sap", 4), ("mint_herb", 2)), Teacher = "linden", Home = 2 },
            new() { Output = "bee_bread", Ingredients = Cost(("flour", 2), ("honey", 1), ("hazelnut", 2)), Teacher = "linden", Home = 3 },
        ];
}
