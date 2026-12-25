namespace Markwardt.TownSim;

/// <summary>The new rings, charms, boots, coats and tackle: every row is id, name, kind, worth, effect, amount, telling, materials, teacher and friendship.</summary>
internal sealed partial class Catalog
{
    private string[] GoodsGearRows { get; } =
    [
        "sprout_ring|Sprout Ring|Ring|380|HarvestLuck|8|harvests now and then give one more|gold_bar:1,fiber:10,emerald:1|marigold|1",
        "seedkeeper_ring|Seedkeeper Ring|Ring|360|SeedLuck|10|a harvest sometimes gives its seed back|copper_bar:2,wheat:5,topaz:1|marigold|1",
        "orchard_ring|Orchard Ring|Ring|400|OrchardLuck|12|fruit trees give one more fruit now and then|gold_bar:1,apple:3,amethyst:1|hazel|1",
        "forager_ring|Forager's Ring|Ring|380|ForageLuck|10|wild finds double more often|copper_bar:2,wild_mushroom:4,topaz:1|elowen|1",
        "timber_ring|Timber Ring|Ring|340|WoodLuck|4|every tree gives four more wood|iron_bar:1,hardwood:6|rowan|1",
        "bombardier_ring|Bombardier's Ring|Ring|450|BombReach|1|your bombs reach a tile further|iron_bar:2,sulfur:3,ruby:1|bram|2",
        "angler_ring|Angler's Ring|Ring|420|BiteSpeed|20|fish take the bait sooner|copper_bar:3,pearl:1,cork_float:2|finn|1",
        "twin_hook_ring|Twin Hook Ring|Ring|520|TwinCatch|10|a catch now and then comes up in a pair|gold_bar:1,pearl:1,shark_tooth:1|finn|2",
        "steady_hand_ring|Steady Hand Ring|Ring|450|CatchEase|6|fish put up a little less fight|iron_bar:2,moonstone:1|finn|2",
        "vital_ring|Vital Ring|Ring|500|Vitality|20|you carry twenty more health|gold_bar:1,ruby:2,bone:4|tobias|2",
        "leech_ring|Leech Ring|Ring|650|Lifesteal|2|every blow that lands heals you a little|gold_bar:2,bat_wing:4,ruby:1|odile|3",
        "thrifty_ring|Thrifty Ring|Ring|480|FreeCook|10|a meal now and then costs nothing to make|gold_bar:1,topaz:2,egg:3|juniper|2",
        "banquet_ring|Banquet Ring|Ring|600|ExtraServing|1|a meal you make now and then yields one more|gold_bar:2,honey:3,emerald:1|juniper|3",
        "farmers_signet|Farmer's Signet|Ring|700|CropPrice|8|crops sell for a little more|gold_bar:2,emerald:2,corn:5|marigold|3",
        "fishmonger_signet|Fishmonger's Signet|Ring|700|FishPrice|8|fish sell for a little more|gold_bar:2,pearl:2,trout:3|finn|3",
        "gleaner_signet|Gleaner's Signet|Ring|620|ForagePrice|8|wild finds sell for a little more|gold_bar:2,amethyst:2,hazelnut:4|elowen|3",
        "lapidary_ring|Lapidary Ring|Ring|760|GemPrice|8|gems sell for a little more|gold_bar:2,diamond:1,crystal:3|orrin|3",
        "chef_signet|Chef's Signet|Ring|740|FoodPrice|8|cooked meals sell for a little more|gold_bar:2,ruby:1,butter:2|juniper|3",
        "artisan_signet|Artisan's Signet|Ring|780|ArtisanPrice|8|artisan goods sell for a little more|gold_bar:2,emerald:1,cloth:1|tamsin|3",
        "alchemist_ring|Alchemist's Ring|Ring|560|ArtisanLuck|8|a machine now and then gives one more|gold_bar:1,wisp_dust:3,amethyst:1|odile|2",
        "hearth_charm|Hearth Charm|Ring|840|HeartyBoost|1|the hearty effect of meals comes a strength stronger|gold_bar:2,ember_shard:2,honey:2|juniper|3",
        "larder_charm|Larder Charm|Ring|460|MealFill|25|meals fill you more|copper_bar:3,flour:3,egg:2|juniper|1",
        "gourmet_charm|Gourmet Charm|Ring|990|MealPotency|1|the first effect of every meal comes a strength stronger|gold_bar:3,saffron:2,diamond:1|juniper|3",
        "ember_charm|Ember Charm|Ring|500|Bane|12|heat, cold and dark wear at you less|iron_bar:2,ember_shard:1,coal:6|pyra|2",
        "lantern_charm|Lantern Charm|Ring|400|DarkEase|25|the dark wears at you less|copper_bar:2,glow_jelly:2,crystal:1|tamsin|1",
        "lucky_charm|Plunderer's Charm|Ring|420|Plunder|15|beasts leave their wares more often|iron_bar:1,boar_hide:2,bone:3|ottoline|2",
        "lode_charm|Lode Charm|Ring|470|OreLuck|10|a seam now and then gives one more piece|iron_bar:2,lodestone:1,topaz:1|orrin|2",
        "dune_boots|Dune Boots|Boots|480|Stride|10|you walk faster|tanned_leather:2,scarab_shell:2,rope:2|samira|2",
        "marsh_boots|Marsh Boots|Boots|420|Guard|14|monsters and bombs hurt you a seventh less|tanned_leather:2,toad_skin:3,rope:2|fenna|2",
        "cloudstep_boots|Cloudstep Boots|Boots|900|Stride|14|you walk a good deal faster|skystone:2,feather:8,tanned_leather:2|tamsin|3",
        "ironclad_boots|Ironclad Boots|Boots|900|Guard|26|monsters and bombs hurt you over a quarter less|steel_bar:3,tanned_leather:2,slag_plate:1|bram|3",
        "farmers_clogs|Farmer's Clogs|Boots|350|HarvestLuck|6|harvests now and then give one more|wood:30,rope:2,fiber:12|marigold|1",
        "anglers_waders|Angler's Waders|Boots|520|CatchEase|5|fish put up a little less fight|tanned_leather:2,tar_pitch:2,rope:2|finn|2",
        "tidewalker_boots|Tidewalker Boots|Boots|560|BiteSpeed|15|fish take the bait sooner|sailcloth:1,serpent_scale:2,rope:2|isolde|2",
        "delvers_boots|Delver's Boots|Boots|680|OreLuck|10|a seam now and then gives one more piece|iron_bar:3,chitin:3,tanned_leather:1|orrin|2",
        "gardeners_smock|Gardener's Smock|Armor|430|HarvestLuck|10|harvests now and then give one more|linen_wrap:2,fiber:20,emerald:1|marigold|2",
        "chefs_whites|Chef's Whites|Armor|520|FoodPrice|6|cooked meals sell for a little more|cloth:1,linen_wrap:2,butter:1|juniper|2",
        "fishers_oilskin|Fisher's Oilskin|Armor|500|Bane|12|heat, cold and dark wear at you less|sailcloth:2,tar_pitch:2,seaweed:6|finn|2",
        "apprentice_mail|Apprentice Mail|Armor|400|Guard|14|monsters and bombs hurt you a seventh less|iron_bar:4,tanned_leather:1,rope:2|bram|1",
        "huntsmans_jerkin|Huntsman's Jerkin|Armor|520|Might|4|your sword and your arrows hit harder|wolf_pelt:2,tanned_leather:2,bone:4|brisa|2",
        "silk_robe|Silk Robe|Armor|900|Vitality|30|you carry thirty more health|silk:3,lichen_silk:2,moonstone:1|teasel|3",
        "llama_poncho|Llama Poncho|Armor|700|Bane|20|heat, cold and dark wear at you a fifth less|llama_cloth:2,yeti_fur:1|teasel|3",
        "peacock_cloak|Peacock Cloak|Armor|800|Plunder|25|beasts leave their wares more often|peacock_plume:4,silk:1,cloth:1|teasel|3",
        "tin_bobber|Tin Bobber|Tackle|180|CatchEase|4|fish put up a little less fight|tin_can:2,cork_float:1|finn|0",
        "silk_line|Silk Line|Tackle|400|BiteSpeed|20|fish take the bait sooner|silk:1,cork_float:2|finn|2",
        "twin_barb|Twin Barb|Tackle|460|TwinCatch|8|a catch now and then comes up in a pair|iron_bar:1,shark_tooth:1,silk:1|finn|2",
        "glow_float|Glow Float|Tackle|350|BiteSpeed|15|fish take the bait sooner|glow_jelly:2,cork_float:2|finn|1",
        "lucky_lure|Lucky Lure|Tackle|500|FishPrice|5|fish sell for a little more|gold_bar:1,feather:4,pearl:1|finn|2",
        "master_spool|Master Spool|Tackle|900|CatchEase|8|fish put up far less fight|gold_bar:2,silk:2,kraken_ink:1|finn|3",
        "worldroot_ring|Worldroot Ring|Ring|3000|HarvestLuck|20|harvests give one more far more often|sprout_ring:1,seedkeeper_ring:1,honeynut:3,striped_melon:3|marigold|3",
        "tidecaller_ring|Tidecaller's Ring|Ring|3200|TwinCatch|22|a catch comes up in a pair far more often|twin_hook_ring:1,steady_hand_ring:1,lantern_pike:1,bell_eel:1|finn|3",
        "emberhearth_charm|Emberhearth Charm|Ring|3400|MealPotency|2|the first effect of every meal comes two strengths stronger|hearth_charm:1,gourmet_charm:1,cinder_core:1|juniper|3",
        "stormwalker_boots|Stormwalker Boots|Boots|3100|Stride|20|you walk much faster|cloudstep_boots:1,ironclad_boots:1,wyrm_scale:4|tamsin|3",
        "gilded_vestments|Gilded Vestments|Armor|3600|Vitality|60|you carry sixty more health|silk_robe:1,peacock_cloak:1,gold_bar:4|teasel|3",
        "grandmaster_spool|Grandmaster Spool|Tackle|3300|CatchEase|14|fish put up almost no fight|master_spool:1,crown_salmon:1,rime_koi:1|finn|3",
    ];

    private IEnumerable<(ItemInfo Item, GearInfo Gear, RecipeInfo Recipe)> GoodsGearPieces()
        => GoodsGearRows.Select(row =>
        {
            string[] part = row.Split('|');
            ItemInfo item = new() { Id = part[0], Name = part[1], Kind = Enum.Parse<ItemKind>(part[2]), Price = int.Parse(part[3]) };
            GearInfo gear = new() { Item = part[0], Effect = Enum.Parse<GearEffect>(part[4]), Amount = int.Parse(part[5]), Telling = part[6] };
            RecipeInfo recipe = new()
            {
                Output = part[0],
                Ingredients = part[7].Split(',').Select(entry => entry.Split(':')).ToDictionary(entry => entry[0], entry => int.Parse(entry[1])),
                Teacher = part[8],
                Home = int.Parse(part[9]),
            };

            return (item, gear, recipe);
        });

    private List<GearInfo> GoodsGear()
        => [.. GoodsGearPieces().Select(piece => piece.Gear)];

    private List<GearSet> GoodsGearSets()
        =>
        [
            new() { Id = "farmstead", Name = "Farmstead Set", Pieces = ["sprout_ring", "farmers_clogs", "gardeners_smock"], Needed = 3, Bonus = new(GearEffect.CropPrice, 6), Telling = "crops sell for a little more" },
            new() { Id = "angler_kit", Name = "Angler's Kit", Pieces = ["angler_ring", "anglers_waders", "fishers_oilskin", "silk_line"], Needed = 3, Bonus = new(GearEffect.TwinCatch, 10), Telling = "a catch now and then comes up in a pair" },
            new() { Id = "hearthkeeper", Name = "Hearthkeeper Set", Pieces = ["hearth_charm", "chef_signet", "chefs_whites", "larder_charm"], Needed = 3, Bonus = new(GearEffect.MealPotency, 1), Telling = "the first effect of every meal comes a strength stronger" },
            new() { Id = "delver_kit", Name = "Delver's Kit", Pieces = ["lode_charm", "delvers_boots", "apprentice_mail", "lantern_charm"], Needed = 3, Bonus = new(GearEffect.Guard, 10), Telling = "monsters and bombs hurt you a tenth less" },
        ];
}
