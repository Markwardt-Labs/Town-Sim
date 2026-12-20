namespace Markwardt.TownSim;

/// <summary>The further small gatherings of each season, what the neighbors do on the plaza in the days before them, and what each sends home with those who take part.</summary>
internal sealed partial class Catalog
{
    private static readonly string seasonDayMeals =
        """
        kite_cake: Speed
        seed_loaf: Vigor
        ribbon_cookies: Fortune
        melon_punch: Coolness Vigor
        scarecrow_bread: Guard
        mushroom_pasty: Miner Hearty
        lamp_cider: Sight Warmth
        snow_bun: Warmth Hearty
        """;

    private IReadOnlyList<GatheringInfo> SeasonGatherings()
        =>
        [
            new()
            {
                Name = "Seedling Market",
                Invitation = "In the evening, hold a sapling or a spring bloom and set it out on the plaza's stalls with a neighbor.",
                Prompt = "Set out a plant with",
                Done = "set a plant on the Seedling Market stalls with",
                Reply = "A good plant, and a fair spot for it.",
                Closing = "The Seedling Market closes, and every stall on the plaza is a little greener than it opened.",
                Quiet = "The Seedling Market ends with its stalls bare.",
                Kinds = [ItemKind.Sapling],
                Items = ["tulip", "daffodil", "poppy", "pansy", "lavender"],
                Returns = ["salad", "berry_tart", "honey_cake"],
                Prize = "seed_loaf",
                PrizeCount = 2,
                Warmth = 70,
                Words = new Dictionary<string, string>
                {
                    ["rowan"] = "Sturdy stalls. I built them to carry more weight than plants.",
                    ["marigold"] = "Look at the roots on that one. It wants the ground more than the pot.",
                    ["hazel"] = "The cows will eat the lot if you leave a gate open. Mind the gate.",
                    ["elowen"] = "A seedling is a promise made out loud. I would put it in the shade.",
                    ["linden"] = "The bees will find it before you do. They always do.",
                    ["rue"] = "I would glaze a pot for that. I would glaze a pot for anything, truth be told.",
                },
            },
            new()
            {
                Name = "Kite Day",
                Invitation = "In the evening, hold a feather, linen or cloth and tie it to a neighbor's kite on the plaza.",
                Prompt = "Tie a kite tail with",
                Done = "tied a tail on a kite with",
                Reply = "Up it goes! Mind the string.",
                Closing = "The last kite comes down on the plaza, and everyone goes home with windburned cheeks.",
                Quiet = "Kite Day ends with the kites still on their pegs.",
                Items = ["feather", "linen_bolt", "cloth", "fiber", "petrel_feather"],
                Returns = ["blueberry_muffin", "pancakes", "maple_candy"],
                Prize = "kite_cake",
                PrizeCount = 2,
                Warmth = 80,
                Words = new Dictionary<string, string>
                {
                    ["rowan"] = "A kite is a lesson in wind. Mine always teaches me patience.",
                    ["ansel"] = "The wind is out of the west. That is a kite wind and a map wind both.",
                    ["wren"] = "The pup has already eaten one tail. He thinks it is lunch.",
                    ["tamsin"] = "I have added a small brass reel. It is not necessary, but it ticks.",
                    ["pell"] = "I carry paper all day and have never once thought to fly it. Well.",
                    ["lark"] = "A kite hums if you string it right. Listen, that is an E flat.",
                },
            },
            new()
            {
                Name = "Ribbon Parade",
                Invitation = "In the evening, hold a pennant, a garland or a bolt of cloth and fall in behind a neighbor on the plaza.",
                Prompt = "March in the parade with",
                Done = "marched in the Ribbon Parade behind",
                Reply = "Left foot, then the other. You have the knack!",
                Closing = "The Ribbon Parade winds twice round the plaza and breaks up in a cloud of laughter and fluttering ribbon.",
                Quiet = "The Ribbon Parade never forms, and the ribbons stay in their boxes.",
                Items = ["pennant", "flag_garland", "cloth", "linen_bolt", "dye_crimson"],
                Returns = ["lemonade", "poppy_cake", "fruit_salad"],
                Prize = "ribbon_cookies",
                PrizeCount = 2,
                Warmth = 80,
                Words = new Dictionary<string, string>
                {
                    ["juniper"] = "Fold the ribbons before you march, or they march without you.",
                    ["teasel"] = "The ribbon is cut on the bias, which is why it flutters and does not droop.",
                    ["lark"] = "A parade wants a drum. I am a drum. Hum along, everyone.",
                    ["rowan"] = "I measured the plaza for the route. We will pass the well three times.",
                    ["sable"] = "A parade is only a patrol with better hats.",
                    ["dace"] = "I tied the knot in the banner myself. It will hold in a gale.",
                },
            },
            new()
            {
                Name = "Melon Fair",
                Invitation = "In the evening, hold a melon, a cantaloupe or another summer fruit and set it on the judging table with a neighbor.",
                Prompt = "Put it on the table with",
                Done = "set a melon on the judging table with",
                Reply = "Heavy for its size. That is the whole secret.",
                Closing = "The judges cut the last melon, and the whole plaza sticky-fingered and sunburned goes home content.",
                Quiet = "The Melon Fair ends with the judging table bare.",
                Items = ["melon", "cantaloupe", "sunfruit", "mango"],
                Returns = ["fruit_salad", "lemonade", "berry_compote"],
                Prize = "melon_punch",
                PrizeCount = 2,
                Warmth = 90,
                Words = new Dictionary<string, string>
                {
                    ["rowan"] = "I weighed that table before the fair. I will not say how much it holds.",
                    ["marigold"] = "Knock on it. A ripe one answers, and a green one only listens.",
                    ["juniper"] = "I will slice them thin and serve them on ice. Nobody will be disappointed.",
                    ["yarrow"] = "A melon in a cold pool is the finest lunch in the valley.",
                    ["samira"] = "Where I come from, a melon is a bargaining chip and a snack.",
                    ["finn"] = "I will take a slice and call it fishing season.",
                },
            },
            new()
            {
                Name = "Scarecrow Contest",
                Invitation = "In the evening, hold a hat, hay or straw and dress a neighbor's scarecrow on the plaza.",
                Prompt = "Dress a scarecrow with",
                Done = "dressed a scarecrow for the contest with",
                Reply = "He looks distinguished now. Do not tell him, it will go to his head.",
                Closing = "The scarecrows are judged one by one under the lamps, and every one of them wins something.",
                Quiet = "The scarecrows stand undressed, and the crows are very pleased.",
                Items = ["hay", "straw_hat", "carpenters_cap", "fiber", "pumpkin", "rope"],
                Returns = ["pumpkin_pie", "baked_apple", "carrot_cake"],
                Prize = "scarecrow_bread",
                PrizeCount = 2,
                Warmth = 80,
                Words = new Dictionary<string, string>
                {
                    ["juniper"] = "I would give him a better hat, but the crows will not mind.",
                    ["hazel"] = "Mine has a bell on its hat. The crows think it is the dinner gong.",
                    ["rowan"] = "A good scarecrow is a frame first and a character after.",
                    ["wren"] = "The pup barked at ours for an hour. It did not so much as blink.",
                    ["elowen"] = "Give it a sprig of rue and the crows will keep their distance.",
                    ["orrin"] = "Thirty years in the dark and I am judged on a sack of straw. Fine.",
                },
            },
            new()
            {
                Name = "Mushroom Fair",
                Invitation = "In the evening, hold a mushroom or a fall find and lay it on the foragers' cloth with a neighbor.",
                Prompt = "Lay it on the cloth with",
                Done = "laid a find on the foragers' cloth with",
                Reply = "Not a bad specimen. Do not eat it raw.",
                Closing = "The foragers' cloth is folded, and the plaza smells of earth, woodsmoke and frying butter.",
                Quiet = "The foragers' cloth lies bare, and the mushrooms stay in the woods.",
                Items = ["wild_mushroom", "glowcap", "hazelnut", "rosehip", "blackberry", "dried_mushrooms"],
                Returns = ["mushroom_soup", "forager_plate", "baked_apple"],
                Prize = "mushroom_pasty",
                PrizeCount = 2,
                Warmth = 80,
                Words = new Dictionary<string, string>
                {
                    ["rowan"] = "I only know the one that is safe, and the one that is not.",
                    ["elowen"] = "That gill is a good sign. I would still ask a second opinion.",
                    ["juniper"] = "A little butter, a little thyme. Say no more.",
                    ["sable"] = "I found three of those under a fallen log. The log was not pleased.",
                    ["cassius"] = "The ruins are mushroom country. History feeds the fungi.",
                    ["odile"] = "Do not touch the red ones. I mean it. Ask me how I know.",
                },
            },
            new()
            {
                Name = "Lamp Market",
                Invitation = "In the evening, hold lamp oil, a candle or honey and trade it for a lamp at a neighbor's stall.",
                Prompt = "Trade for a lamp with",
                Done = "traded at a Lamp Market stall with",
                Reply = "A fine light for a long winter night.",
                Closing = "The lamp stalls go dark one by one, and the plaza glows amber for an hour after.",
                Quiet = "The Lamp Market stalls stay shuttered, and the plaza is dark.",
                Items = ["lamp_oil", "stone_lantern", "honey", "beeswax", "coal", "sap"],
                Returns = ["mint_tea", "maple_candy", "toasted_marshmallow"],
                Prize = "lamp_cider",
                PrizeCount = 2,
                Warmth = 70,
                Words = new Dictionary<string, string>
                {
                    ["rowan"] = "A good lamp wants a good hook. I will make you one.",
                    ["linden"] = "Beeswax burns slow and sweet. I would not light a tallow candle to save my life.",
                    ["tamsin"] = "I wired a brass lamp to a spring. It tells the time and the weather, badly.",
                    ["halvard"] = "A lamp is a promise to the dark. I have kept mine for forty winters.",
                    ["ione"] = "Put the flame behind glass and it looks very like a star. Very nearly.",
                    ["rue"] = "My glaze takes the light just so. I made this lamp for exactly this evening.",
                },
            },
            new()
            {
                Name = "Snow Games",
                Invitation = "In the evening, hold snow flowers, holly or pine nuts and take a turn at the plaza's ice games with a neighbor.",
                Prompt = "Play a snow game with",
                Done = "played a snow game on the plaza with",
                Reply = "Ha! Again! Best of five!",
                Closing = "The Snow Games end with a snowball truce, red noses and everyone sliding home.",
                Quiet = "The Snow Games never start, and the plaza snow lies smooth.",
                Items = ["snow_flower", "holly", "pine_nut", "frostberry", "spruce_tips"],
                Returns = ["maple_candy", "mint_tea", "toasted_marshmallow"],
                Prize = "snow_bun",
                PrizeCount = 2,
                Warmth = 80,
                Words = new Dictionary<string, string>
                {
                    ["rowan"] = "Pack it hard and throw it low. I learned that the cold way.",
                    ["wren"] = "The pup has never seen so much snow. He is rolling in all of it.",
                    ["bram"] = "The forge keeps me warm. This is just a lot of cold with a rule book.",
                    ["sable"] = "Winter patrol rules apply. Ambush is permitted. Mercy is optional.",
                    ["lark"] = "A snowball makes a sound, you know. Listen. Oh, you missed.",
                    ["yarrow"] = "After this, everyone is coming to the baths. It is not optional.",
                },
            },
        ];

    private List<ItemInfo> SeasonDayItems()
        =>
        [
            Dish("kite_cake", "Kite Cake", 280, 360, 30),
            Dish("seed_loaf", "Seed Loaf", 240, 340, 30),
            Dish("ribbon_cookies", "Ribbon Cookies", 260, 320, 28),
            Dish("melon_punch", "Melon Punch", 340, 280, 40),
            Dish("scarecrow_bread", "Scarecrow Bread", 250, 380, 32),
            Dish("mushroom_pasty", "Mushroom Pasty", 330, 420, 40),
            Dish("lamp_cider", "Lamp Cider", 360, 300, 42),
            Dish("snow_bun", "Snow Bun", 320, 400, 36),
        ];

    private List<RecipeInfo> SeasonDayRecipes()
        =>
        [
            new() { Output = "melon_punch", Ingredients = Cost(("melon", 1), ("honey", 1)), Teacher = "marigold", Home = 1 },
            new() { Output = "lamp_cider", Ingredients = Cost(("apple", 2), ("honey", 1), ("maple_syrup", 1)), Teacher = "juniper", Home = 2 },
            new() { Output = "snow_bun", Ingredients = Cost(("flour", 2), ("milk", 1), ("honey", 1)), Teacher = "hazel", Home = 1 },
        ];

    private string[] SeasonDayDrinks()
        => ["melon_punch", "lamp_cider"];

    private List<ActivityInfo> SeasonPrep()
    {
        List<ActivityInfo> prep = [];

        foreach ((Season season, int day, string name, string lines) in (ReadOnlySpan<(Season, int, string, string)>)
        [
            (Season.Spring, 4, "Seedling Market", "Mind the trays.|Is that a tulip or a poppy?|Hang the sign higher.|Water them before dusk."),
            (Season.Spring, 17, "Kite Day", "Pull the string tight.|It wants a longer tail.|Is the wind steady?|Tie it twice."),
            (Season.Summer, 10, "Ribbon Parade", "Straighten the banner.|Does this red clash?|Try the drum again.|Line up by height."),
            (Season.Summer, 27, "Melon Fair", "Lay the table level.|Cover them from the sun.|Is that a melon or a stone?|Chalk the judging board."),
            (Season.Fall, 3, "Scarecrow Contest", "More straw in the legs.|He needs a hat.|Prop his arms up.|Do not let the crows see him."),
            (Season.Fall, 20, "Mushroom Fair", "Spread the cloth flat.|Brush them, do not wash them.|Label that one.|Keep the red ones apart."),
            (Season.Winter, 3, "Lamp Market", "Trim the wicks.|Hang them in a row.|Fill the oil jars.|Mind the draught."),
            (Season.Winter, 18, "Snow Games", "Stamp the ring flat.|Chalk the lines.|Stack the snowballs.|Sweep the ice smooth."),
        ])
        {
            string id = name.ToLowerInvariant().Replace(' ', '_');
            string fest = "the " + name;
            ActivityInfo setup = Together($"prep_{id}", "plaza", "trading crafting building", $"setting up stalls on the plaza for {fest}|hanging bunting on the plaza for {fest}|carrying tables out to the plaza for {fest}|chalking the plaza for {fest}", lines, 2, 3, Cover.Open, "", season.ToString(), DayPart.Free, 600, 1080, 70, 60, 150) with { Days = [day - 2, day - 1] };
            ActivityInfo ready = Together($"prep_{id}_evening", "plaza", "trading gossip", $"finishing the last stalls for {fest}|checking the lamps for {fest}|sweeping the plaza for {fest}", lines, 2, 3, Cover.Open, "", season.ToString(), DayPart.Free, 1020, 1260, 60, 45, 120) with { Days = [day - 1] };
            prep.Add(setup);
            prep.Add(ready);
        }

        return prep;
    }
}
