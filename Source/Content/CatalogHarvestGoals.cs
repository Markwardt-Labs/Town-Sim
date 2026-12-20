namespace Markwardt.TownSim;

/// <summary>The goals, honors and first steps for the harvest crops, farm troubles, water legends, wild finds, museum sets, hidden places, visitors and deeds done in pairs.</summary>
internal sealed partial class Catalog
{
    private List<AchievementInfo> HarvestAchievements()
        =>
        [
            Goal("ward_held", "Ward Held", "Turn a farm trouble away with a ward", "troubles_turned", 1, 400),
            Goal("field_guard", "Field Guard", "Turn farm troubles away 10 times", "troubles_turned", 10, 1800),
            Goal("vanilla_pods", "Vanilla Pods", "Harvest 20 vanilla", "harvested_vanilla", 20, 1500),
            Goal("cacao_beans", "Cacao Beans", "Harvest 20 cacao", "harvested_cacao", 20, 1500),
            Goal("melon_patch", "Cantaloupe Patch", "Harvest 30 cantaloupes", "harvested_cantaloupe", 30, 1200),
            Goal("rhubarb_row", "Rhubarb Row", "Harvest 30 rhubarb", "harvested_rhubarb", 30, 1000),
            Goal("root_cellar_full", "Root Cellar", "Harvest 15 celeriac", "harvested_celeriac", 15, 900),
            Goal("herb_bed", "Herb Bed", "Harvest 30 basil", "harvested_basil", 30, 1000),
            Goal("favorite_snack", "Favorite Snack", "Give an animal its favorite treat", "favorite_treats", 1, 300),
            Goal("spoiled_herd", "Spoiled Herd", "Give animals their favorite treats 30 times", "favorite_treats", 30, 1500),
            Goal("tall_tale", "Tall Tale Told", "Land a legendary fish", "legends", 1, 1200),
            Goal("legends_all", "Four Legends", "Land the four legendary fish", "legends", 4, 6000),
            Goal("glass_sturgeon_landed", "Glass Sturgeon", "Land the glass sturgeon", "caught_glass_sturgeon", 1, 1500),
            Goal("bog_king_landed", "King of the Bog", "Land the bog king", "caught_bog_king", 1, 1500),
            Goal("silver_marlin_landed", "Silver Marlin", "Land the silver marlin", "caught_silver_marlin", 1, 1500),
            Goal("snow_ghost_landed", "Snow Ghost", "Land the snow ghost", "caught_snow_ghost", 1, 1500),
            Goal("right_bait", "The Right Bait", "Take 10 bites on a special bait", "baits_used", 10, 800),
            Goal("bait_master", "Bait Master", "Take 50 bites on a special bait", "baits_used", 50, 2500),
            Goal("first_gleaning", "First Gleaning", "Pick a wild find that grows only in season", "gleaned_kinds", 1, 300),
            Goal("gleaner", "Gleaner", "Pick 6 kinds of seasonal wild find", "gleaned_kinds", 6, 1000),
            Goal("gleaned_half", "Wild Pantry", "Pick 12 kinds of seasonal wild find", "gleaned_kinds", 12, 2000),
            Goal("gleaned_all", "Wild Larder", "Pick every kind of seasonal wild find", "gleaned_kinds", GleaningTable.Count, 5000),
            Goal("first_set", "Set Complete", "Complete a museum set", "sets", 1, 800),
            Goal("five_sets", "Five Sets", "Complete 5 museum sets", "sets", 5, 2500),
            Goal("every_set", "Every Set", "Complete every museum set", "sets", CollectionSets.Count, 6000),
            Goal("first_secret", "A Secret Found", "Open a hidden place", "secrets", 1, 500),
            Goal("eight_secrets", "Eight Secrets", "Open 8 hidden places", "secrets", 8, 1800),
            Goal("every_secret", "Nothing Hidden", "Open every hidden place", "secrets", Secrets.Count, 8000),
            Goal("cave_crawler", "Cave Crawler", "Open all 3 hidden caves", "secrets_cave", 3, 1200),
            Goal("riddle_solver", "Riddle Solver", "Solve all 3 riddle stones", "secrets_riddle", 3, 1200),
            Goal("hermit_caller", "Hermit Caller", "Call on all 3 hermits", "secrets_hermit", 3, 1200),
            Goal("ring_walker", "Ring Walker", "Step into all 3 rings", "secrets_ring", 3, 1200),
            Goal("lookout_keeper", "Lookout Keeper", "Climb to all 3 lookouts", "secrets_lookout", 3, 1200),
            Goal("shrine_visitor", "Shrine Visitor", "Pay respects at all 3 shrines", "secrets_shrine", 3, 1200),
            Goal("ruin_reader", "Ruin Reader", "Read all 3 hidden ruins", "secrets_ruin", 3, 1200),
            Goal("hoard_finder", "Hoard Finder", "Dig up all 3 hoards", "secrets_hoard", 3, 1200),
            Goal("cart_regular", "Cart Regular", "Hand a visitor what they asked for", "visitor_gifts", 1, 500),
            Goal("friend_of_carts", "Friend of the Carts", "Hand visitors what they asked for 5 times", "visitor_gifts", 5, 1500),
            Goal("road_famous", "Road Famous", "Hand visitors what they asked for 15 times", "visitor_gifts", 15, 3500),
            Goal("first_duo", "Better Together", "Do a deed side by side with a neighbor", "duos", 1, 600),
            Goal("duos_25", "Pair Work", "Do 25 deeds side by side", "duos", 25, 2000),
            Goal("duos_100", "Two of a Kind", "Do 100 deeds side by side", "duos", 100, 5000),
            Goal("duo_net_team", "Net Team", "Land a haul together 5 times", "duo_net", 5, 900),
            Goal("duo_row_team", "Row Mates", "Bring in a row together 10 times", "duo_harvest", 10, 900),
            Goal("duo_stove_team", "Stove Mates", "Cook a big meal together 5 times", "duo_meal", 5, 900),
            Goal("duo_spade_team", "Two Spades", "Dig a find up together 5 times", "duo_dig", 5, 900),
            Goal("duo_quarry_team", "Quarry Pair", "Split a rock together 10 times", "duo_rocks", 10, 900),
            Goal("duo_dancers", "Dance Partners", "Dance a turn together 5 times", "duo_dance", 5, 900),
            Goal("duo_bucket_team", "Bucket Line", "Pass a load hand to hand 10 times", "duo_handoff", 10, 900),
            Goal("duo_festive_team", "Festive Pair", "Join a festival evening together 3 times", "duo_festival", 3, 1200),
            Goal("every_gathering", "Every Gathering", "Take part in every kind of gathering", "gathering_kinds", Gatherings.Count, 4500),
            Goal("kite_flyer", "Kite Flyer", "Take part in Kite Day", "gathered_Kite Day", 1, 600),
            Goal("melon_fair_goer", "Melon Fair Goer", "Take part in the Melon Fair", "gathered_Melon Fair", 1, 600),
            Goal("mushroom_fair_goer", "Mushroom Fair Goer", "Take part in the Mushroom Fair", "gathered_Mushroom Fair", 1, 600),
            Goal("snow_gamer", "Snow Gamer", "Take part in the Snow Games", "gathered_Snow Games", 1, 600),
        ];

    private List<PerkInfo> HarvestPerks()
        =>
        [
            new() { Id = "wardkeeper", Skill = SkillKind.Farming, Level = 10, Honor = "field_guard", Name = "Ward Keeper", Description = "A third fewer of the farm's plants fall to its troubles." },
            new() { Id = "legendlure", Skill = SkillKind.Fishing, Level = 10, Honor = "legends_all", Name = "Legend Lure", Description = "A special bait is spent on only half of its bites." },
            new() { Id = "wildlarder", Skill = SkillKind.Foraging, Level = 10, Honor = "gleaned_all", Name = "Wild Larder", Description = "A seasonal wild find comes up double a third of the time." },
        ];

    private List<MissionInfo> HarvestMissions()
        =>
        [
            new() { Title = "Pick a wild find that grows only in season", Counter = "gleaned_kinds", Target = 1 },
            new() { Title = "Turn a farm trouble away with a ward", Counter = "troubles_turned", Target = 1 },
            new() { Title = "Take a bite on a special bait", Counter = "baits_used", Target = 1 },
            new() { Title = "Open a hidden place", Counter = "secrets", Target = 1 },
            new() { Title = "Hand a visitor what they asked for", Counter = "visitor_gifts", Target = 1 },
            new() { Title = "Do a deed side by side with a neighbor", Counter = "duos", Target = 1 },
            new() { Title = "Complete a museum set", Counter = "sets", Target = 1 },
        ];
}
