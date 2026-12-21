namespace Markwardt.TownSim;

/// <summary>The great beasts of the open country, one in each wild area, how every great beast fights, and what the villagers make of their falling.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<ItemInfo> ArmsMaterials()
        =>
        [
            new() { Id = "matron_heartwood", Name = "Matron's Heartwood", Kind = ItemKind.Resource, Price = 1100 },
            new() { Id = "chancellor_signet", Name = "Chancellor's Signet", Kind = ItemKind.Resource, Price = 1500 },
            new() { Id = "troll_tooth", Name = "Troll Tooth", Kind = ItemKind.Resource, Price = 1600 },
            new() { Id = "regent_claw", Name = "Regent's Claw", Kind = ItemKind.Resource, Price = 1700 },
            new() { Id = "roc_plume", Name = "Roc Plume", Kind = ItemKind.Resource, Price = 1800 },
            new() { Id = "mire_core", Name = "Mire Core", Kind = ItemKind.Resource, Price = 1400 },
            new() { Id = "queen_carapace", Name = "Queen's Carapace", Kind = ItemKind.Resource, Price = 2000 },
            new() { Id = "admiral_compass", Name = "Admiral's Compass", Kind = ItemKind.Resource, Price = 2200 },
            new() { Id = "kettle_core", Name = "Kettle Core", Kind = ItemKind.Resource, Price = 2300 },
            new() { Id = "ember_oil", Name = "Ember Oil", Kind = ItemKind.Special, Price = 40, IsSupply = true },
            new() { Id = "frost_wax", Name = "Frost Wax", Kind = ItemKind.Special, Price = 40, IsSupply = true },
            new() { Id = "spark_salt", Name = "Spark Salt", Kind = ItemKind.Special, Price = 40, IsSupply = true },
            new() { Id = "viper_venom", Name = "Viper Venom", Kind = ItemKind.Special, Price = 40, IsSupply = true },
            new() { Id = "razor_grit", Name = "Razor Grit", Kind = ItemKind.Special, Price = 40, IsSupply = true },
            new() { Id = "hex_ink", Name = "Hex Ink", Kind = ItemKind.Special, Price = 40, IsSupply = true },
            new() { Id = "fire_bomb", Name = "Fire Bomb", Kind = ItemKind.Special, Price = 50, IsSupply = true },
            new() { Id = "frost_bomb", Name = "Frost Bomb", Kind = ItemKind.Special, Price = 50, IsSupply = true },
            new() { Id = "shock_bomb", Name = "Shock Bomb", Kind = ItemKind.Special, Price = 50, IsSupply = true },
            new() { Id = "venom_bomb", Name = "Venom Bomb", Kind = ItemKind.Special, Price = 50, IsSupply = true },
            new() { Id = "rush_medal", Name = "Rush Medal", Kind = ItemKind.Resource, Price = 0, IsAward = true },
            new() { Id = "gauntlet_laurel", Name = "Gauntlet Laurel", Kind = ItemKind.Resource, Price = 0, IsAward = true },
            new() { Id = "glass_prize", Name = "Glass Prize", Kind = ItemKind.Resource, Price = 0, IsAward = true },
            new() { Id = "plague_token", Name = "Plague Token", Kind = ItemKind.Resource, Price = 0, IsAward = true },
            new() { Id = "ironclad_plate", Name = "Ironclad Plate", Kind = ItemKind.Resource, Price = 0, IsAward = true },
            new() { Id = "inferno_brand", Name = "Inferno Brand", Kind = ItemKind.Resource, Price = 0, IsAward = true },
        ];

    private IEnumerable<RecipeInfo> ArmsSupplyRecipes()
        =>
        [
            new() { Output = "ember_oil", Count = 4, Ingredients = Cost(("coal", 4), ("ember_shard", 1), ("sap", 2)), Teacher = "bram", Home = 1 },
            new() { Output = "frost_wax", Count = 4, Ingredients = Cost(("beeswax", 2), ("rime_shard", 1), ("fiber", 4)), Teacher = "odile", Home = 1 },
            new() { Output = "spark_salt", Count = 4, Ingredients = Cost(("sulfur", 2), ("crystal", 1), ("coil_spring", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "viper_venom", Count = 4, Ingredients = Cost(("toad_skin", 2), ("lichen_silk", 1), ("sap", 2)), Teacher = "odile", Home = 1 },
            new() { Output = "razor_grit", Count = 4, Ingredients = Cost(("razor_wing", 1), ("stone", 6), ("iron_bar", 1)), Teacher = "bram", Home = 1 },
            new() { Output = "hex_ink", Count = 4, Ingredients = Cost(("wisp_dust", 2), ("kraken_ink", 1), ("coal", 2)), Teacher = "odile", Home = 2 },
            new() { Output = "fire_bomb", Count = 2, Ingredients = Cost(("bomb", 2), ("ember_shard", 1), ("sulfur", 2)), Teacher = "bram", Home = 1 },
            new() { Output = "frost_bomb", Count = 2, Ingredients = Cost(("bomb", 2), ("rime_shard", 1), ("beeswax", 1)), Teacher = "odile", Home = 2 },
            new() { Output = "shock_bomb", Count = 2, Ingredients = Cost(("bomb", 2), ("crystal", 1), ("coil_spring", 2)), Teacher = "tamsin", Home = 2 },
            new() { Output = "venom_bomb", Count = 2, Ingredients = Cost(("bomb", 2), ("toad_skin", 2), ("lichen_silk", 1)), Teacher = "odile", Home = 2 },
        ];

    private List<EnemyInfo> ArmsBeasts()
        =>
        [
            new() { Id = "thorn_matron", Name = "Thorn Matron", Health = 650, Damage = 26, Speed = 1.5f, Move = EnemyMove.Call, Calls = "sporeling", Drops = Loot(("matron_heartwood", 1f), ("sap", 1f), ("wood", 1f)) },
            new() { Id = "pale_chancellor", Name = "Pale Chancellor", Health = 800, Damage = 30, Speed = 1.8f, Move = EnemyMove.Spit, Shot = "shadow", Volley = 3, Element = "dark", Drops = Loot(("chancellor_signet", 1f), ("spirit_ash", 1f), ("wisp_dust", 1f)) },
            new() { Id = "bridge_troll", Name = "Bridge Troll", Health = 900, Damage = 34, Speed = 1.4f, Move = EnemyMove.Slam, Drops = Loot(("troll_tooth", 1f), ("stone", 1f), ("boar_hide", 1f)) },
            new() { Id = "crab_regent", Name = "Crab Regent", Health = 750, Damage = 28, Speed = 1.3f, Move = EnemyMove.Slam, Armor = 30, Drops = Loot(("regent_claw", 1f), ("shell", 1f), ("pearl", 0.5f)) },
            new() { Id = "thunder_roc", Name = "Thunder Roc", Health = 700, Damage = 30, Speed = 2.6f, Move = EnemyMove.Pounce, Drops = Loot(("roc_plume", 1f), ("feather", 1f), ("wisp_dust", 0.5f)) },
            new() { Id = "mire_mother", Name = "Mire Mother", Health = 850, Damage = 24, Speed = 1.2f, Move = EnemyMove.Spit, Shot = "bog", Volley = 3, Drops = Loot(("mire_core", 1f), ("toad_skin", 1f), ("sap", 1f)) },
            new() { Id = "scarab_queen", Name = "Scarab Queen", Health = 950, Damage = 30, Speed = 1.7f, Move = EnemyMove.Charge, Armor = 35, Drops = Loot(("queen_carapace", 1f), ("scarab_shell", 1f), ("ancient_coin", 0.5f)) },
            new() { Id = "drowned_admiral", Name = "Drowned Admiral", Health = 1100, Damage = 36, Speed = 1.6f, Move = EnemyMove.Surge, Element = "cold", Drops = Loot(("admiral_compass", 1f), ("sailcloth", 1f), ("doubloon", 1f)) },
            new() { Id = "kettle_king", Name = "Kettle King", Health = 1200, Damage = 38, Speed = 1.2f, Move = EnemyMove.Spit, Shot = "steam", Volley = 2, Element = "heat", Drops = Loot(("kettle_core", 1f), ("coal", 1f), ("sulfur", 1f)) },
        ];

    private List<BossInfo> ArmsBosses()
        =>
        [
            new() { Kind = "thorn_matron", Place = "forest", Trophy = "matron_heartwood", Purse = 1000 },
            new() { Kind = "pale_chancellor", Place = "ruins", Trophy = "chancellor_signet", Purse = 1400 },
            new() { Kind = "bridge_troll", Place = "river", Trophy = "troll_tooth", Purse = 1500 },
            new() { Kind = "crab_regent", Place = "coast", Trophy = "regent_claw", Purse = 1600 },
            new() { Kind = "thunder_roc", Place = "highlands", Trophy = "roc_plume", Purse = 1700 },
            new() { Kind = "mire_mother", Place = "marsh", Trophy = "mire_core", Purse = 1300 },
            new() { Kind = "scarab_queen", Place = "dunes", Trophy = "queen_carapace", Purse = 1900 },
            new() { Kind = "drowned_admiral", Place = "headland", Trophy = "admiral_compass", Purse = 2100 },
            new() { Kind = "kettle_king", Place = "hollow", Trophy = "kettle_core", Purse = 2300 },
        ];

    private List<BossScript> ArmsScripts()
        =>
        [
            new() { Kind = "thorn_matron", Lair = "the bramble hollow of the pinewood", Moves = [[EnemyMove.Call, EnemyMove.Spit], [EnemyMove.Rain, EnemyMove.Spit, EnemyMove.Call], [EnemyMove.Rain, EnemyMove.Ring, EnemyMove.Surge]], Hazard = "thorns", Adds = "sporeling", Shot = "spore", Needs = ["cleared:log", "day:8"], Journal = "Calls sporelings, rains thorns, leaves briars that bleed." },
            new() { Kind = "pale_chancellor", Lair = "the broken hall of the ruins", Moves = [[EnemyMove.Spit, EnemyMove.Surge], [EnemyMove.Ring, EnemyMove.Spit, EnemyMove.Rain], [EnemyMove.Ring, EnemyMove.Surge, EnemyMove.Rain]], Hazard = "shadow", Adds = "ghost", Shot = "shadow", Needs = ["cleared:bramble", "day:14"], Journal = "Looses fans and rings of shadow, leaves pools that weaken." },
            new() { Kind = "bridge_troll", Lair = "the broken bridge by the river", Moves = [[EnemyMove.Slam, EnemyMove.Charge], [EnemyMove.Rain, EnemyMove.Slam, EnemyMove.Charge], [EnemyMove.Rain, EnemyMove.Surge, EnemyMove.Charge]], Hazard = "rocks", Adds = "boar", Needs = ["cleared:bridge", "day:12"], Journal = "Slams, charges, calls down boulders." },
            new() { Kind = "crab_regent", Lair = "the tide flats of the coast", Moves = [[EnemyMove.Slam, EnemyMove.Call], [EnemyMove.Surge, EnemyMove.Slam, EnemyMove.Call], [EnemyMove.Surge, EnemyMove.Rain, EnemyMove.Call]], Hazard = "tide", Adds = "crab", Needs = ["cleared:causeway", "day:15"], Journal = "Calls crabs, sends a wave of tide, slams. Armored." },
            new() { Kind = "thunder_roc", Lair = "the cliff aerie of the highlands", Moves = [[EnemyMove.Pounce, EnemyMove.Ring], [EnemyMove.Rain, EnemyMove.Pounce, EnemyMove.Ring], [EnemyMove.Rain, EnemyMove.Ring, EnemyMove.Surge]], Hazard = "shock", Adds = "hawk", Shot = "spark", Needs = ["cleared:rockfall", "day:20"], Journal = "Dives, looses rings of sparks, marks ground for lightning." },
            new() { Kind = "mire_mother", Lair = "the stagnant pool of the marsh", Moves = [[EnemyMove.Spit, EnemyMove.Call], [EnemyMove.Rain, EnemyMove.Spit, EnemyMove.Call], [EnemyMove.Rain, EnemyMove.Ring, EnemyMove.Call]], Hazard = "bog", Adds = "toad", Shot = "bog", Needs = ["cleared:boardwalk", "day:10"], Journal = "Spits bog, calls toads, leaves pools that poison." },
            new() { Kind = "scarab_queen", Lair = "the buried hive under the dunes", Moves = [[EnemyMove.Charge, EnemyMove.Call], [EnemyMove.Surge, EnemyMove.Charge, EnemyMove.Call], [EnemyMove.Surge, EnemyMove.Ring, EnemyMove.Call]], Hazard = "sand", Adds = "scarab_swarm", Shot = "sand", Needs = ["cleared:dunegate", "day:24"], Journal = "Charges, calls swarms, sends waves of sand that chill. Armored." },
            new() { Kind = "drowned_admiral", Lair = "the wreck under the headland's stair", Moves = [[EnemyMove.Surge, EnemyMove.Call], [EnemyMove.Ward, EnemyMove.Surge, EnemyMove.Call], [EnemyMove.Ward, EnemyMove.Rain, EnemyMove.Surge]], Hazard = "tide", Adds = "drowned", Needs = ["cleared:seastair", "day:30"], Journal = "Calls the drowned, sends a tide down the deck, wards himself." },
            new() { Kind = "kettle_king", Lair = "the boiling heart of the Steaming Hollow", Moves = [[EnemyMove.Spit, EnemyMove.Slam], [EnemyMove.Rain, EnemyMove.Spit, EnemyMove.Slam], [EnemyMove.Rain, EnemyMove.Ward, EnemyMove.Ring]], Hazard = "geyser", Adds = "vapor_wisp", Shot = "steam", Needs = ["cleared:hollowfall", "day:34"], Journal = "Spits steam, slams, calls geysers, wards himself." },
            new() { Kind = "corsair_captain", Lair = "the quarterdeck of Corsair Cove", Moves = [[EnemyMove.Charge], [EnemyMove.Charge, EnemyMove.Surge], [EnemyMove.Charge, EnemyMove.Surge, EnemyMove.Call]], Adds = "buccaneer", Journal = "Charges, sends a line of cannon bursts, calls his crew." },
            new() { Kind = "croc_king", Lair = "the mangrove mud", Moves = [[EnemyMove.Pounce], [EnemyMove.Pounce, EnemyMove.Rain], [EnemyMove.Pounce, EnemyMove.Rain, EnemyMove.Charge]], Hazard = "bog", Adds = "bog_croc", Journal = "Pounces, marks the mud for bog bursts." },
            new() { Kind = "cinder_titan", Lair = "the caldera of the Cinder Isles", Moves = [[EnemyMove.Slam], [EnemyMove.Slam, EnemyMove.Rain], [EnemyMove.Slam, EnemyMove.Rain, EnemyMove.Ring]], Hazard = "ember", Adds = "ember_imp", Shot = "ember", Journal = "Slams, rains cinders, rings the ground with embers." },
            new() { Kind = "rime_tyrant", Lair = "the throne of the Glacier Floes", Moves = [[EnemyMove.Spit], [EnemyMove.Spit, EnemyMove.Surge], [EnemyMove.Ring, EnemyMove.Surge, EnemyMove.Ward]], Hazard = "frost", Adds = "rime_wraith", Shot = "snow", Journal = "Spits shards, sends a wave of ice, wards himself." },
            new() { Kind = "ember_colossus", Lair = "the twenty-fifth floor", Moves = [[EnemyMove.Slam], [EnemyMove.Slam, EnemyMove.Rain], [EnemyMove.Slam, EnemyMove.Rain, EnemyMove.Ward]], Hazard = "ember", Adds = "ember_imp", Journal = "Slams, rains embers, rings the ground with fire." },
            new() { Kind = "rime_sentinel", Lair = "the thirty-fifth floor", Moves = [[EnemyMove.Spit], [EnemyMove.Spit, EnemyMove.Ring], [EnemyMove.Ring, EnemyMove.Surge, EnemyMove.Ward]], Hazard = "frost", Adds = "rime_wight", Shot = "snow", Journal = "Spits frost, rings the floor, seals itself in ice." },
            new() { Kind = "abyss_warden", Lair = "the fiftieth floor", Moves = [[EnemyMove.Spit], [EnemyMove.Spit, EnemyMove.Rain], [EnemyMove.Ring, EnemyMove.Rain, EnemyMove.Ward]], Hazard = "shadow", Adds = "shade", Journal = "Calls shades, rings the dark, wards itself." },
            new() { Kind = "hoarfang", Lair = "the pass on Frostpeak", Moves = [[EnemyMove.Pounce], [EnemyMove.Pounce, EnemyMove.Ring], [EnemyMove.Pounce, EnemyMove.Ring, EnemyMove.Surge]], Hazard = "frost", Adds = "frost_wolf", Shot = "snow", Journal = "Pounces, howls a ring of frost, runs ice along the snow." },
            new() { Kind = "caldera_drake", Lair = "the rim of the volcano", Moves = [[EnemyMove.Charge], [EnemyMove.Charge, EnemyMove.Rain], [EnemyMove.Charge, EnemyMove.Rain, EnemyMove.Ring]], Hazard = "ember", Adds = "cinder_bat", Shot = "ember", Journal = "Charges, rains fire, rings the ground with embers." },
            new() { Kind = "leviathan", Lair = "the open sea", Moves = [[EnemyMove.Slam], [EnemyMove.Slam, EnemyMove.Surge], [EnemyMove.Slam, EnemyMove.Surge, EnemyMove.Ring]], Adds = "sea_serpent", Shot = "snow", Journal = "Slams the water, sends a wave, rings the sea with spray." },
            new() { Kind = "wyrm", Lair = "a deep cave floor", Moves = [[EnemyMove.Spit], [EnemyMove.Spit, EnemyMove.Ring]], Phases = [50], Journal = "Charges, rains rock, calls cave spawn." },
            new() { Kind = "barrow_king", Lair = "the barrow's throne", Moves = [[EnemyMove.Call], [EnemyMove.Call, EnemyMove.Rain], [EnemyMove.Call, EnemyMove.Rain, EnemyMove.Ward]], Hazard = "shadow", Adds = "scarab_swarm", Journal = "Calls the dead, rings the hall with shadow, wards himself." },
            new() { Kind = "golem", Lair = "the Ruin Golem's chamber", Moves = [[EnemyMove.Slam], [EnemyMove.Slam, EnemyMove.Rain]], Phases = [50], Hazard = "rocks", Journal = "Slams, sends a line of rock, rains stones." },
        ];

    private List<BossReaction> ArmsReactions()
        =>
        [
            new() { Kind = "thorn_matron", Villager = "elowen", Title = "The pinewood breathes again" },
            new() { Kind = "pale_chancellor", Villager = "cassius", Title = "The ruins fall quiet" },
            new() { Kind = "bridge_troll", Villager = "rowan", Title = "The bridge stands" },
            new() { Kind = "crab_regent", Villager = "finn", Title = "The tide flats clear" },
            new() { Kind = "thunder_roc", Villager = "orrin", Title = "Quiet over the highlands" },
            new() { Kind = "mire_mother", Villager = "fenna", Title = "The marsh stills" },
            new() { Kind = "scarab_queen", Villager = "samira", Title = "The road through the dunes" },
            new() { Kind = "drowned_admiral", Villager = "isolde", Title = "The admiral rests" },
            new() { Kind = "kettle_king", Villager = "bram", Title = "The kettle goes cold" },
        ];

    private List<PlayInfo> ArmsPlays()
        =>
        [
            Play("boss_thorn_matron", "elowen", Say("elowen", "The pinewood is breathing out. I have not heard it do that in years."), Say("elowen", "She was only a root that got ideas. I will plant something in her place.")),
            Play("boss_pale_chancellor", "cassius", Say("cassius", "The hall is quiet. The ruins are only ruins now, which is a kind of mercy."), Say("cassius", "I will write down the signet. A chancellor who loses his seal has lost his argument.")),
            Play("boss_bridge_troll", "rowan", Say("rowan", "The bridge held. I did not think it would, and I built it."), Say("rowan", "I will leave a toll box out of habit. Nobody has to pay it.")),
            Play("boss_crab_regent", "finn", Say("finn", "The flats are clear to the waterline. The gulls have already moved in."), Say("finn", "A claw like that does not go to waste. Take it to the forge.")),
            Play("boss_thunder_roc", "orrin", Say("orrin", "No thunder for three evenings. My knee has stopped predicting weather out of respect."), Say("orrin", "Plume like that makes a bowstring sing. Mind the sparks.")),
            Play("boss_mire_mother", "fenna", Say("fenna", "The marsh stopped bubbling. I stood there a long time to be sure."), Say("fenna", "Something will grow in the clear water. Not soon. But something.")),
            Play("boss_scarab_queen", "samira", Say("samira", "The caravans can cross. I have been waiting twenty years to say it."), Say("samira", "A shell like that makes a fine shield. Do not tell the scarabs.")),
            Play("boss_drowned_admiral", "isolde", Say("isolde", "The tide came in and for once it brought nothing with it."), Say("isolde", "Give the compass a good home. It points at what you owe, not at north.")),
            Play("boss_kettle_king", "bram", Say("bram", "The kettle has gone cold. I never thought I would miss the noise."), Say("bram", "That core will hold heat for a century. I know exactly what to do with it.")),
        ];
}
