namespace Markwardt.TownSim;

/// <summary>What the deep floors drop, the gear and the crafts made from it, and the keepsakes of the villagers' stories.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, GearInfo> Gear { get; private set; } = new Dictionary<string, GearInfo>();

    /// <inheritdoc />
    public IReadOnlyList<ShopItem> HermitWares { get; } =
    [
        new() { Item = "lamp_oil", Price = 30 },
        new() { Item = "bomb", Price = 60 },
        new() { Item = "health_potion", Price = 220 },
        new() { Item = "rope", Price = 40 },
        new() { Item = "coal", Price = 40 },
        new() { Item = "tempered_plate", Price = 700 },
    ];

    private ItemInfo Thing(string id, string name, ItemKind kind, int price)
        => new() { Id = id, Name = name, Kind = kind, Price = price };

    private List<ItemInfo> DelveItems()
        =>
        [
            Thing("pencil_stub", "Pencil Stub", ItemKind.Artifact, 40),
            Thing("iron_poppy", "Iron Poppy", ItemKind.Artifact, 60),
            Thing("postmark_stamp", "Postmark Stamp", ItemKind.Artifact, 50),
            Thing("hazel_bell", "Hazel's Bell", ItemKind.Artifact, 70),
            Thing("pressed_sprig", "Pressed Sprig", ItemKind.Artifact, 30),
            Thing("finn_float", "Finn's Float", ItemKind.Artifact, 45),
            Thing("lark_whistle", "Lark's Whistle", ItemKind.Artifact, 55),
            Thing("stray_collar", "Stray's Collar", ItemKind.Artifact, 35),
            Thing("plate_scrap", "Plate Scrap", ItemKind.Resource, 30),
            Thing("razor_wing", "Razor Wing", ItemKind.Resource, 40),
            Thing("powder_gel", "Powder Gel", ItemKind.Resource, 25),
            Thing("lichen_silk", "Lichen Silk", ItemKind.Resource, 45),
            Thing("slag_plate", "Slag Plate", ItemKind.Resource, 70),
            Thing("rime_flake", "Rime Flake", ItemKind.Resource, 60),
            Thing("gloam_pearl", "Gloam Pearl", ItemKind.Gem, 120),
            Thing("tomb_gilt", "Tomb Gilt", ItemKind.Resource, 90),
            Thing("bloat_shell", "Bloat Shell", ItemKind.Resource, 35),
            Thing("canopic_clay", "Canopic Clay", ItemKind.Resource, 50),
            Thing("vault_plate", "Vault Plate", ItemKind.Resource, 80),
            Thing("vault_fuse", "Vault Fuse", ItemKind.Resource, 55),
            Thing("gravel_heart", "Gravel Heart", ItemKind.Resource, 600),
            Thing("tomb_censer", "Tomb Censer", ItemKind.Resource, 650),
            Thing("furnace_core", "Furnace Core", ItemKind.Resource, 700),
            Thing("tempered_plate", "Tempered Plate", ItemKind.Resource, 220),
            Thing("gilded_bar", "Gilded Bar", ItemKind.Resource, 380),
            Thing("vault_alloy", "Vault Alloy", ItemKind.Resource, 320),
            Thing("lichen_cloth", "Lichen Cloth", ItemKind.Artisan, 260),
            Thing("slag_ingot", "Slag Ingot", ItemKind.Resource, 300),
            Thing("frost_glass", "Frost Glass", ItemKind.Resource, 250),
            Thing("spoon_charm", "Spoon Charm", ItemKind.Ring, 160),
            Thing("thermos_charm", "Thermos Charm", ItemKind.Ring, 360),
            Thing("ladle_ring", "Ladle Ring", ItemKind.Ring, 280),
            Thing("prospector_ring", "Prospector's Ring", ItemKind.Ring, 430),
            Thing("duelist_ring", "Duelist's Ring", ItemKind.Ring, 500),
            Thing("scavenger_ring", "Scavenger's Ring", ItemKind.Ring, 420),
            Thing("wardkeep_ring", "Wardkeeper's Ring", ItemKind.Ring, 560),
            Thing("tremor_boots", "Tremor Boots", ItemKind.Boots, 700),
            Thing("trailblazer_boots", "Trailblazer Boots", ItemKind.Boots, 350),
            Thing("slag_boots", "Slag Boots", ItemKind.Boots, 700),
            Thing("cooks_apron", "Cook's Apron", ItemKind.Armor, 450),
            Thing("plated_vest", "Plated Vest", ItemKind.Armor, 800),
            Thing("gilded_cuirass", "Gilded Cuirass", ItemKind.Armor, 1500),
            Thing("vault_harness", "Vault Harness", ItemKind.Armor, 1200),
            Thing("lunch_pail", "Lunch Pail", ItemKind.Tackle, 240),
            Thing("miners_lantern", "Miner's Lantern", ItemKind.Tackle, 350),
        ];

    private Dictionary<string, GearInfo> BuildGear()
        => new GearInfo[]
        {
            new() { Item = "spoon_charm", Effect = GearEffect.HeartyBoost, Amount = 1, Telling = "the hearty effect of meals comes a strength stronger" },
            new() { Item = "thermos_charm", Effect = GearEffect.WardBoost, Amount = 1, Telling = "meals against heat, cold and dark come a strength stronger" },
            new() { Item = "ladle_ring", Effect = GearEffect.MealFill, Amount = 15, Telling = "meals fill you a little more" },
            new() { Item = "prospector_ring", Effect = GearEffect.OreLuck, Amount = 12, Telling = "a seam now and then gives one more piece" },
            new() { Item = "duelist_ring", Effect = GearEffect.Might, Amount = 6, Telling = "your sword and your arrows hit harder" },
            new() { Item = "scavenger_ring", Effect = GearEffect.Plunder, Amount = 20, Telling = "beasts leave their wares more often" },
            new() { Item = "wardkeep_ring", Effect = GearEffect.Bane, Amount = 15, Telling = "heat, cold and dark wear at you a seventh less" },
            new() { Item = "tremor_boots", Effect = GearEffect.Guard, Amount = 18, Telling = "monsters and bombs hurt you nearly a fifth less" },
            new() { Item = "trailblazer_boots", Effect = GearEffect.Stride, Amount = 8, Telling = "you walk faster" },
            new() { Item = "slag_boots", Effect = GearEffect.Guard, Amount = 22, Telling = "monsters and bombs hurt you over a fifth less" },
            new() { Item = "cooks_apron", Effect = GearEffect.MealPotency, Amount = 1, Telling = "the first effect of every meal comes a strength stronger" },
            new() { Item = "plated_vest", Effect = GearEffect.Guard, Amount = 32, Telling = "monsters and bombs hurt you nearly a third less" },
            new() { Item = "gilded_cuirass", Effect = GearEffect.Guard, Amount = 36, Telling = "monsters and bombs hurt you over a third less" },
            new() { Item = "vault_harness", Effect = GearEffect.Guard, Amount = 34, Telling = "monsters and bombs hurt you a third less" },
            new() { Item = "lunch_pail", Effect = GearEffect.Pail, Amount = 1, Telling = "the best meal in your pack is eaten when your stomach runs dry" },
            new() { Item = "miners_lantern", Effect = GearEffect.DarkEase, Amount = 30, Telling = "the dark wears at you under a third less" },
        }.ToDictionary(gear => gear.Item);

    private List<RecipeInfo> GearRecipes()
        =>
        [
            new() { Output = "spoon_charm", Ingredients = Cost(("copper_bar", 2), ("plate_scrap", 2)), Teacher = "juniper", Home = 2 },
            new() { Output = "thermos_charm", Ingredients = Cost(("iron_bar", 1), ("rime_flake", 3), ("coal", 5)), Teacher = "tamsin", Home = 2 },
            new() { Output = "ladle_ring", Ingredients = Cost(("copper_bar", 2), ("bloat_shell", 2), ("amethyst", 1)), Teacher = "rue", Home = 2 },
            new() { Output = "prospector_ring", Ingredients = Cost(("gold_bar", 1), ("geode", 2), ("plate_scrap", 3)), Teacher = "orrin", Home = 2 },
            new() { Output = "duelist_ring", Ingredients = Cost(("iron_bar", 2), ("razor_wing", 3), ("ruby", 1)), Teacher = "sable", Home = 2 },
            new() { Output = "scavenger_ring", Ingredients = Cost(("gold_bar", 1), ("canopic_clay", 3), ("razor_wing", 2)), Teacher = "ottoline", Home = 2 },
            new() { Output = "wardkeep_ring", Ingredients = Cost(("gold_bar", 1), ("gloam_pearl", 2), ("ember_shard", 1)), Teacher = "pyra", Home = 2 },
            new() { Output = "tremor_boots", Ingredients = Cost(("tempered_plate", 1), ("gravel_heart", 1), ("rope", 2)), Teacher = "bram", Home = 2 },
            new() { Output = "trailblazer_boots", Ingredients = Cost(("wolf_pelt", 2), ("lichen_cloth", 1), ("rope", 1)), Teacher = "ansel", Home = 2 },
            new() { Output = "slag_boots", Ingredients = Cost(("slag_ingot", 2), ("wolf_pelt", 2)), Teacher = "varga", Home = 2 },
            new() { Output = "cooks_apron", Ingredients = Cost(("lichen_cloth", 2), ("copper_bar", 1)), Teacher = "teasel", Home = 2 },
            new() { Output = "plated_vest", Ingredients = Cost(("tempered_plate", 3), ("lichen_cloth", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "gilded_cuirass", Ingredients = Cost(("gilded_bar", 3), ("tempered_plate", 2), ("tomb_censer", 1)), Teacher = "bram", Home = 3 },
            new() { Output = "vault_harness", Ingredients = Cost(("vault_alloy", 3), ("furnace_core", 1), ("lichen_cloth", 1)), Teacher = "tamsin", Home = 3 },
            new() { Output = "lunch_pail", Ingredients = Cost(("tempered_plate", 1), ("rope", 1), ("plank", 2)), Teacher = "hazel", Home = 2 },
            new() { Output = "miners_lantern", Ingredients = Cost(("frost_glass", 1), ("lamp_oil", 2), ("iron_bar", 1)), Teacher = "soot", Home = 2 },
        ];

    private List<RecipeInfo> DelveRecipes()
        =>
        [
            new() { Output = "tempered_plate", Ingredients = Cost(("plate_scrap", 4), ("iron_bar", 1), ("coal", 2)), Teacher = "bram", Home = 1 },
            new() { Output = "gilded_bar", Ingredients = Cost(("tomb_gilt", 3), ("gold_bar", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "vault_alloy", Ingredients = Cost(("vault_plate", 2), ("vault_fuse", 2), ("steel_bar", 1)), Teacher = "tamsin", Home = 2 },
            new() { Output = "slag_ingot", Ingredients = Cost(("slag_plate", 2), ("iron_bar", 1), ("coal", 4)), Teacher = "bram", Home = 2 },
            new() { Output = "frost_glass", Ingredients = Cost(("rime_flake", 3), ("crystal", 1)), Teacher = "tamsin", Home = 1 },
        ];

    private List<MachineRecipe> DelveMachines()
        =>
        [
            new() { Machine = "loom", Input = "lichen_silk", InputCount = 6, Output = "lichen_cloth", Days = 1 },
            new() { Machine = "kiln", Input = "canopic_clay", InputCount = 3, Output = "brick", Count = 6, Days = 1 },
            new() { Machine = "kiln", Input = "bloat_shell", InputCount = 4, Output = "coal", Count = 3, Days = 1 },
            new() { Machine = "kiln", Input = "powder_gel", InputCount = 2, Output = "bomb", Count = 2, Days = 1 },
        ];
}
