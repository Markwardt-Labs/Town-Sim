namespace Markwardt.TownSim;

/// <summary>The new perks, with what each gives, and the new goals.</summary>
internal sealed partial class Catalog
{
    private string[] GoodsPerkRows { get; } =
    [
        "greenthumb|Farming|Green Thumb|3||Harvests double a little more often.|HarvestLuck:5",
        "hardyseed|Farming|Hardy Seed|3||Harvests give their seed back now and then.|SeedLuck:8",
        "tillerspride|Farming|Tiller's Pride|3||Crops you sell fetch a little more.|CropPrice:3",
        "orchardhand|Farming|Orchard Hand|5||Fruit trees give one more now and then.|OrchardLuck:10",
        "picklerprize|Farming|Pickler|5||Machines give one more now and then.|ArtisanLuck:5",
        "horticulturist|Farming|Horticulturist|8||Harvests double more often.|HarvestLuck:12",
        "agronomist|Farming|Agronomist|8||Crops you sell fetch more.|CropPrice:8",
        "artisanfarmer|Farming|Artisan Farmer|8||Artisan goods you sell fetch more, and machines give one more now and then.|ArtisanPrice:8;ArtisanLuck:5",
        "estateowner|Farming|Estate Owner|10||Harvests double more often and crops fetch a little more.|HarvestLuck:8;CropPrice:4",
        "heirloomkeeper|Farming|Heirloom Keeper|10||Harvests give their seed back more often.|SeedLuck:15",
        "sharpeye|Foraging|Sharp Eye|3||Wild finds double a little more often.|ForageLuck:6",
        "woodcutter|Foraging|Woodcutter|3||Every tree gives 3 more wood.|WoodLuck:3",
        "scrounger|Foraging|Scrounger|3||Wild finds you sell fetch a little more.|ForagePrice:4",
        "bushwhacker|Foraging|Bushwhacker|5||Every tree gives 5 more wood.|WoodLuck:5",
        "orchardgleaner|Foraging|Orchard Gleaner|5||Fruit trees give one more now and then.|OrchardLuck:8",
        "herbalist|Foraging|Herbalist|8||Wild finds double more often.|ForageLuck:12",
        "woodwright|Foraging|Woodwright|8||Every tree gives 10 more wood.|WoodLuck:10",
        "poacher|Foraging|Poacher|8||Beasts leave their wares more often.|Plunder:10",
        "wildwoodsage|Foraging|Wildwood Sage|10||Wild finds fetch more and double more often.|ForagePrice:8;ForageLuck:6",
        "grovekeeper|Foraging|Grove Keeper|10||Every tree gives 8 more wood.|WoodLuck:8",
        "picksense|Mining|Pick Sense|3||Ore veins give one more now and then.|OreLuck:6",
        "blastsense|Mining|Blast Sense|3||Your bombs reach a tile further.|BombReach:1",
        "gemeye|Mining|Gem Eye|3||Gems and relics you sell fetch a little more.|GemPrice:4",
        "stonemason|Mining|Stonemason|5||Ore veins give one more now and then.|OreLuck:6",
        "sturdyframe|Mining|Sturdy Frame|5||10 more health.|Vitality:10",
        "deepdelver|Mining|Deep Delver|8||Ore veins give one more more often.|OreLuck:12",
        "blastmaster|Mining|Blast Master|8||Bombs reach a tile further and hurt you less.|BombReach:1;Guard:5",
        "gemcutter|Mining|Gem Cutter|8||Gems and relics you sell fetch more.|GemPrice:8",
        "motherlode|Mining|Mother Lode|10||Ore veins give one more more often, and gems fetch more.|OreLuck:10;GemPrice:5",
        "vaultbreaker|Mining|Vault Breaker|10||25 more health.|Vitality:25",
        "quickhands|Fishing|Quick Hands|3||Fish bite a little sooner.|BiteSpeed:10",
        "steadyline|Fishing|Steady Line|3||Fish put up a little less fight.|CatchEase:3",
        "tidereader|Fishing|Tide Reader|3||Fish you sell fetch a little more.|FishPrice:4",
        "netmender|Fishing|Net Mender|5||Now and then two fish on one line.|TwinCatch:6",
        "baitwise|Fishing|Bait Wise|5||Fish bite sooner.|BiteSpeed:8",
        "masterangler|Fishing|Master Angler|8||Fish bite sooner and put up less fight.|CatchEase:6;BiteSpeed:10",
        "deepseahand|Fishing|Deep Sea Hand|8||Two fish on one line more often.|TwinCatch:10",
        "fishbroker|Fishing|Fish Broker|8||Fish you sell fetch more.|FishPrice:8",
        "lorekeeper|Fishing|Lorekeeper|10||Fish fetch more and come up in pairs more often.|FishPrice:5;TwinCatch:8",
        "tidecaller|Fishing|Tidecaller|10||Fish bite much sooner.|BiteSpeed:20",
        "toughskin|Combat|Tough Skin|3||Monsters and bombs hurt you a little less.|Guard:5",
        "quickstudy|Combat|Quick Study|3||Weapons hit a little harder.|Might:2",
        "lifetap|Combat|Life Tap|3||Each blow that lands heals you a little.|Lifesteal:1",
        "brawler|Combat|Brawler|5||Weapons hit harder.|Might:2",
        "thickblood|Combat|Thick Blood|5||15 more health.|Vitality:15",
        "champion|Combat|Champion|8||Weapons hit harder and you take less.|Might:4;Guard:6",
        "bulwark|Combat|Bulwark|8||Monsters and bombs hurt you less.|Guard:12",
        "bloodletter|Combat|Bloodletter|8||Blows heal you more, and you carry 10 more health.|Lifesteal:2;Vitality:10",
        "warlord|Combat|Warlord|10||Weapons hit much harder.|Might:5",
        "undying|Combat|Undying|10||40 more health.|Vitality:40",
        "taster|Cooking|Taster|3||Meals you sell fetch a little more.|FoodPrice:3",
        "goodpantry|Cooking|Good Pantry|3||Cooking sometimes uses up nothing.|FreeCook:5",
        "heartyhand|Cooking|Hearty Hand|3||Meals fill you a little more.|MealFill:10",
        "seasoner|Cooking|Seasoner|5||Meals fill you more.|MealFill:10",
        "pastrycook|Cooking|Pastry Cook|5||A batch of a dish sometimes gives a serving more.|ExtraServing:1",
        "sauchef|Cooking|Saucier|8||The first effect of every meal comes a strength stronger.|MealPotency:1",
        "banqueter|Cooking|Banqueter|8||Meals you sell fetch more, and cooking sometimes uses up nothing.|FoodPrice:6;FreeCook:5",
        "spicemaster|Cooking|Spice Master|8||The hearty effect of meals comes a strength stronger.|HeartyBoost:1",
        "feastmaker|Cooking|Feast Maker|10||Meals fill you much more.|MealFill:20",
        "hearthsage|Cooking|Hearth Sage|10||Warmth, Coolness and Sight from your meals come a strength stronger.|WardBoost:1",
        "heirloomwarden|Farming|Heirloom Warden|10|thousand_sheaves|Harvests double more often and crops fetch more.|HarvestLuck:6;CropPrice:4",
        "wildhand|Foraging|Wild Hand|10|secret_keeper|Wild finds double more often and trees give more wood.|ForageLuck:8;WoodLuck:4",
        "deeplord|Mining|Deep Lord|10|deep_descent|Ore veins give one more more often, and gems fetch more.|OreLuck:8;GemPrice:4",
        "potbaron|Fishing|Pot Baron|10|deep_pots|Fish come up in pairs more often and fetch more.|TwinCatch:8;FishPrice:4",
        "monsterbane|Combat|Monster Bane|10|monster_hunter|Weapons hit harder and you take less.|Might:3;Guard:6",
        "kitchenmarshal|Cooking|Kitchen Marshal|10|recipe_library|Meals fetch more and cooking sometimes uses up nothing.|FoodPrice:6;FreeCook:6",
    ];

    private string[] GoodsGoalRows { get; } =
    [
        "sowing_season|Sowing Season|Plant 200 seeds between you.|planted|200|400|",
        "acre_of_plenty|Acre of Plenty|Bring in 700 harvests between you.|harvest|700|600|",
        "thousand_sheaves|A Thousand Sheaves|Bring in 2000 harvests between you.|harvest|2000|1500|harvest_plaque",
        "field_of_kinds|Field of Kinds|Grow 30 different crops between you.|crop_kinds|30|800|",
        "whole_seed_catalog|The Whole Seed Catalog|Grow 60 different crops between you.|crop_kinds|60|2000|",
        "giants_of_the_field|Colossal Yield|Raise 6 giant crops between you.|giant|6|900|",
        "heirloom_line|Heirloom Line|Harvest 10 heirloom crops between you.|heirlooms|10|700|",
        "heirloom_hoard|Heirloom Hoard|Harvest 50 heirloom crops between you.|heirlooms|50|1800|",
        "orchard_baskets|Orchard Baskets|Pick 150 fruits between you.|fruit|150|700|",
        "nursery_year|Nursery Year|See 8 animals born between you.|births|8|900|",
        "cellar_stock|Cellar Stock|Take 100 goods out of machines between you.|artisan|100|600|",
        "pantry_of_goods|Pantry of Goods|Collect 200 animal goods between you.|animal_goods|200|700|",
        "field_guardian|Field Guardian|Turn away 12 farm troubles between you.|troubles_turned|12|800|",
        "hundred_lines|A Hundred Lines|Catch 100 fish between you.|fish|100|500|",
        "long_season_of_lines|A Long Season of Lines|Catch 300 fish between you.|fish|300|900|",
        "thousand_lines|A Thousand Lines|Catch 1000 fish between you.|fish|1000|2200|",
        "kinds_of_water|Kinds of Water|Catch 40 different fish between you.|fish_kinds|40|900|",
        "whole_water|The Whole Water|Catch 90 different fish between you.|fish_kinds|90|2500|angler_plaque",
        "legend_hunters|Legend Hunters|Catch 5 legendary fish between you.|legends|5|1800|",
        "baited_hooks|Baited Hooks|Use special bait 100 times between you.|baits_used|100|600|",
        "potted_catch|Potted Catch|Haul 40 catches out of pots between you.|pot_hauls|40|600|",
        "deep_pots|Deep Pots|Haul 200 catches out of pots between you.|pot_hauls|200|1800|",
        "hot_stove|Hot Stove|Cook 20 meals on a stove.|stove_meals|20|600|",
        "oven_hand|Oven Hand|Cook 20 meals in an oven.|oven_meals|20|900|",
        "busy_kitchen|Busy Kitchen|Serve 300 meals between you.|meals|300|800|",
        "well_fed_season|Well-Fed Season|Eat 150 meals with an effect between you.|buffed_meals|150|900|",
        "every_flavor|Every Flavor|Taste every kind of meal effect.|buff_kinds|11|1200|",
        "triple_threat|Triple Threat|Eat 40 meals with three effects.|triple_meals|40|1200|",
        "recipe_shelf|Recipe Shelf|Cook 150 different dishes between you.|dishes|150|1000|",
        "recipe_library|Recipe Library|Cook 300 different dishes between you.|dishes|300|2400|chef_plaque",
        "smoke_curer|Smoke Curer|Take 60 goods out of smokehouses.|smoked_goods|60|700|",
        "rescue_ladle|Rescue Ladle|Feed 15 starving neighbors.|starved_fed|15|800|",
        "jewelers_bench|Jeweler's Bench|Make 6 rings between you.|rings|6|700|",
        "armoury|Armoury|Forge 4 suits of armor between you.|armors|4|900|",
        "enchanters_hand|Enchanter's Hand|Lay 6 enchantments between you.|enchants|6|900|",
        "collectors_shelf|Collector's Shelf|Complete 6 collections.|sets|6|1500|",
        "full_crew|Full Crew|Bring 14 neighbors to live here.|recruited|14|700|",
        "crew_complete|Crew Complete|Bring 24 neighbors to live here.|recruited|24|1800|",
        "shared_roads|Shared Roads|Make 20 voyages between you.|voyages|20|700|",
        "ocean_miles|Ocean Miles|Make 60 voyages between you.|voyages|60|1800|traveler_plaque",
        "valley_neighbors|Valley Neighbors|Meet 10 of the valley's folk.|valley_folk|10|600|",
        "gossip_circle|Gossip Circle|Have 40 talks in a group.|talk_group|40|600|",
        "gossip_hall|Gossip Hall|Have 150 talks in a group.|talk_group|150|1500|",
        "errand_runner|Errand Runner|Run 60 errands between you.|errands|60|800|",
        "chore_champion|Chore Champion|Do 100 chores between you.|chores|100|800|",
        "kind_hearts|Kind Hearts|Do 80 kindnesses between you.|kindnesses|80|900|",
        "festival_goers|Festival Goers|Take part in 20 festivals between you.|festivals|20|900|",
        "serenade|Serenade|Play 30 songs between you.|songs|30|700|",
        "secret_keeper|Secret Keeper|Find 10 secrets between you.|secrets|10|1200|",
        "deep_descent|Deep Descent|Reach depth 60.|depth|60|1200|",
        "floor_clearer|Floor Clearer|Clear 80 floors between you.|cleared_floors|80|1200|",
        "monster_hunter|Monster Hunter|Fell 500 monsters between you.|slain|500|1500|",
        "bounty_board|Bounty Board|Finish 60 bounties between you.|bounties|60|1200|",
        "stall_keeper|Stall Keeper|Make 100 sales at the farm stand.|stand_sales|100|700|",
        "supper_host_year|Supper Host|Serve 120 suppers.|supper_served|120|900|",
        "geode_cracker|Cracked Open|Crack 80 geodes between you.|geodes|80|700|",
        "pearl_diver|Deep Pearl Hunters|Find 30 pearls between you.|pearls|30|900|",
        "snow_builders|Snow Builders|Build 20 snowmen between you.|snowmen|20|600|",
        "well_read|Reader's Shelf|Read 15 books between you.|books|15|800|",
        "hybrid_masters|Hybrid Masters|Raise 8 cross-bred crops.|hybrids|8|900|",
    ];

    private List<PerkInfo> GoodsPerks()
        => [.. GoodsPerkRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new PerkInfo { Id = part[0], Skill = Enum.Parse<SkillKind>(part[1]), Name = part[2], Level = int.Parse(part[3]), Honor = part[4].Length > 0 ? part[4] : null, Description = part[5] };
        })];

    private IReadOnlyDictionary<string, IReadOnlyList<BonusInfo>> GoodsBonuses()
        => GoodsPerkRows
            .Select(row => row.Split('|'))
            .ToDictionary(part => part[0], part => (IReadOnlyList<BonusInfo>)[.. part[6].Split(';').Select(entry => entry.Split(':')).Select(entry => new BonusInfo(Enum.Parse<GearEffect>(entry[0]), int.Parse(entry[1])))])
            .Concat(GoodsCivicBonuses())
            .ToDictionary();

    private List<AchievementInfo> GoodsAchievements()
        => [.. GoodsGoalRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new AchievementInfo { Id = part[0], Name = part[1], Description = part[2], Total = part[3], Goal = int.Parse(part[4]), Reward = int.Parse(part[5]), Gift = part[6].Length > 0 ? part[6] : null };
        })];
}
