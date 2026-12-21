namespace Markwardt.TownSim;

/// <summary>Judges what the settlement could come by as it stands, so that nothing is asked for that cannot be had.</summary>
internal interface IProvisions
{
    /// <summary>Tells whether something can be found, bought, grown, raised or made, following recipes and machines a few steps.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <param name="growable">Whether seeds still to be sown count.</param>
    /// <returns>True when there is a known way to it now.</returns>
    bool Obtainable(ISimContext context, string item, bool growable);

    /// <summary>Tells whether it is fair to ask the players for something, which includes what is simply gathered somewhere they can go.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when a notice for it could be filled.</returns>
    bool Requestable(ISimContext context, string item);

    /// <summary>Tells whether an item is only come by in places the settlement cannot reach yet.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when every place it is found is still shut.</returns>
    bool Shut(ISimContext context, string item);

    /// <summary>Tells whether an area can be reached yet.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The area's map.</param>
    /// <returns>True when the way there is open.</returns>
    bool Open(ISimContext context, string map);
}

/// <inheritdoc />
internal sealed class Provisions : IProvisions
{
    // What is only picked up, quarried or taken off a creature in particular places. A boss alone carries what has nowhere named.
    private readonly Dictionary<string, string[]> haunts = new()
    {
        ["coconut"] = ["coast"],
        ["coral"] = ["coast"],
        ["seaweed"] = ["coast"],
        ["kelp"] = ["reef"],
        ["clay"] = ["river", "marsh"],
        ["hardwood"] = ["coast", "highlands", "isle", "headland", "frostpeak", "corsair", "mangrove", "glacier"],
        ["granite"] = ["highlands", "hollow", "frostpeak", "headland", "dunes", "volcano", "corsair", "cinder", "glacier"],
        ["kaolin"] = ["coast", "isle"],
        ["crystal"] = ["ruins", "dunes"],
        ["geode"] = ["highlands", "frostpeak", "reef", "volcano"],
        ["pineapple"] = ["isle"],
        ["banana"] = ["isle"],
        ["edelweiss"] = ["highlands"],
        ["cloudberry"] = ["highlands"],
        ["cattail"] = ["marsh"],
        ["lotus"] = ["marsh"],
        ["bog_myrtle"] = ["marsh"],
        ["cactus_fruit"] = ["dunes"],
        ["desert_rose"] = ["dunes"],
        ["frostberry"] = ["frostpeak"],
        ["pine_nut"] = ["frostpeak"],
        ["ice_bloom"] = ["frostpeak"],
        ["frost_ore"] = ["frostpeak", "glacier"],
        ["mythril_ore"] = ["mine20", "cinder", "glacier"],
        ["croc_hide"] = ["mangrove"],
        ["cinder_core"] = ["cinder", "mine20", "volcano"],
        ["rime_shard"] = ["glacier"],
        ["samphire"] = ["headland"],
        ["sea_thrift"] = ["headland"],
        ["limpet"] = ["headland"],
        ["gannet_egg"] = ["headland"],
        ["skyberry"] = ["skyholm"],
        ["cloud_cap"] = ["skyholm"],
        ["drift_down"] = ["skyholm"],
        ["skystone"] = ["skyholm"],
        ["steam_fern"] = ["hollow"],
        ["yuzu"] = ["hollow"],
        ["onsen_cress"] = ["hollow"],
        ["mineral_salts"] = ["hollow"],
        ["sea_urchin"] = ["reef"],
        ["black_pearl"] = ["isle"],
        ["starfish"] = ["reef"],
        ["pearl"] = ["reef"],
        ["sulfur"] = ["volcano", "hollow"],
        ["obsidian"] = ["volcano"],
        ["fire_opal"] = ["volcano"],
        ["boar_hide"] = ["forest", "hollow"],
        ["bat_wing"] = ["mine", "volcano"],
        ["bone"] = ["ruins", "frostpeak"],
        ["wisp_dust"] = ["ruins"],
        ["golem_core"] = ["ruins"],
        ["toad_skin"] = ["marsh"],
        ["chitin"] = ["dunes"],
        ["serpent_scale"] = ["dunes"],
        ["tiki_charm"] = ["isle"],
        ["wolf_pelt"] = ["frostpeak"],
        ["yeti_fur"] = ["frostpeak"],
        ["glow_jelly"] = ["reef"],
        ["shark_tooth"] = ["reef"],
        ["ember_shard"] = ["volcano"],
        ["salamander_hide"] = ["volcano"],
        ["petrel_feather"] = ["headland"],
        ["barnacle"] = ["headland"],
        ["sea_salt"] = ["headland"],
        ["lodestone"] = ["headland"],
        ["moonstone"] = ["headland"],
        ["linen_wrap"] = ["barrow1"],
        ["scarab_shell"] = ["barrow1"],
        ["spirit_ash"] = ["barrow1"],
        ["king_seal"] = [],
        ["captains_spyglass"] = [],
        ["kraken_ink"] = ["sea"],
        ["ghost_lantern"] = ["sea"],
        ["ship_in_bottle"] = ["sea"],
        ["croc_crown"] = [],
        ["titan_heart"] = [],
        ["rime_crown"] = [],
        ["colossus_core"] = [],
        ["sentinel_eye"] = [],
        ["warden_sigil"] = [],
        ["drake_fang"] = [],
        ["hoarfang_pelt"] = [],
        ["leviathan_tooth"] = [],
        ["scrap_brass"] = ["vault1"],
        ["brass_cog"] = ["vault1"],
        ["coil_spring"] = ["vault1"],
        ["pressure_valve"] = ["vault4"],
        ["piston_rod"] = ["vault4"],
        ["aether_cell"] = ["vault7"],
        ["logic_drum"] = ["vault7"],
        ["aurel_heart"] = [],
        ["wyrm_scale"] = [],
        ["star_shard"] = [],
        ["cloud_amber"] = [],
        ["painted_egg"] = [],
        ["plate_scrap"] = ["mine"],
        ["razor_wing"] = ["mine"],
        ["powder_gel"] = ["mine"],
        ["lichen_silk"] = ["mine"],
        ["slag_plate"] = ["mine20"],
        ["rime_flake"] = ["mine30"],
        ["gloam_pearl"] = ["mine40"],
        ["tomb_gilt"] = ["barrow1"],
        ["bloat_shell"] = ["barrow1"],
        ["canopic_clay"] = ["barrow1"],
        ["vault_plate"] = ["vault4"],
        ["vault_fuse"] = ["vault4"],
        ["gravel_heart"] = [],
        ["tomb_censer"] = [],
        ["furnace_core"] = [],
        ["foreman_whistle"] = [],
        ["rimed_pick"] = [],
        ["choir_bell"] = [],
        ["marshal_seal"] = [],
        ["baron_gauge"] = [],
        ["matron_heartwood"] = [],
        ["chancellor_signet"] = [],
        ["troll_tooth"] = [],
        ["regent_claw"] = [],
        ["roc_plume"] = [],
        ["mire_core"] = [],
        ["queen_carapace"] = [],
        ["admiral_compass"] = [],
        ["kettle_core"] = [],
    };

    // Machines that only turn up a little of what is ordinarily gathered, so they say nothing about how it is come by.
    private readonly string[] sidelines = ["crab_pot", "eel_trap", "creel_pot", "trawl_net", "recycling_machine", "mushroom_log", "bird_house", "gem_nursery", "salvage_sorter", "aether_condenser"];

    // What has to be dug out of the mine, or bought or panned by someone the mine's arrival brings.
    private readonly string[] mined = ["copper_ore", "iron_ore", "gold_ore", "coal", "amethyst", "topaz", "emerald", "ruby", "diamond"];

    // What lies or lives too far down the mine to be asked of anyone who has not been there.
    private readonly Dictionary<string, int> depths = new() { ["bone"] = 3, ["gold_ore"] = 6, ["emerald"] = 6, ["ruby"] = 6, ["geode"] = 6, ["diamond"] = 8, ["crystal"] = 10, ["ember_shard"] = 11, ["wyrm_scale"] = 15 };

    /// <inheritdoc />
    public bool Obtainable(ISimContext context, string item, bool growable)
        => Obtainable(context, item, growable, false, 0);

    /// <inheritdoc />
    public bool Requestable(ISimContext context, string item)
        => Requestable(context, item, 0);

    private bool Requestable(ISimContext context, string item, int depth)
    {
        if (Obtainable(context, item, true, true, depth))
        {
            return true;
        }

        ICatalog catalog = context.Catalog;

        // Whatever is grown, raised, caught or made has already been judged by how it is come by.
        if (catalog.Crops.ContainsKey(item) || catalog.Fruits.ContainsKey(item) || catalog.Fish.Any(fish => fish.Id == item)
            || catalog.Animals.Values.Any(animal => animal.Product == item || animal.FineProduct == item) || catalog.Slimes.Any(slime => slime.Product == item)
            || catalog.Recipes.Any(recipe => recipe.Output == item) || catalog.Machines.Any(recipe => recipe.Output == item && !sidelines.Contains(recipe.Machine) && !(recipe.Machine == "kiln" && item == "coal")))
        {
            return false;
        }

        // A crab pot alone brings up shellfish, so there has to be one to set.
        if (catalog.Machines.Where(recipe => catalog.Pots.Contains(recipe.Machine) && recipe.Output == item).Select(recipe => recipe.Machine).FirstOrDefault() is { } pot)
        {
            return Stored(context, pot) || ForSale(context, pot);
        }

        if (haunts.TryGetValue(item, out string[]? places))
        {
            if (!item.IsInSeason(context.State.World.Season))
            {
                return false;
            }

            return places.Any(map => Open(context, map)) || (depths.TryGetValue(item, out int floor) && context.State.World.Total("depth") >= floor);
        }

        // A wild find of another season, one out of reach or one that comes up only in its own area and season, an old relic or a lucky clover that turns up by chance, or an insect with no net to take it.
        if (catalog.ForageFinds.Concat(catalog.DriftFinds).Any(finds => finds.Contains(item)) || catalog.Gleanings.Any(gleaning => gleaning.Item == item) || catalog.Items[item].Kind == ItemKind.Artifact || item == "four_leaf_clover")
        {
            return false;
        }

        if (catalog.Critters.FirstOrDefault(critter => critter.Id == item) is { } insect)
        {
            return insect.Seasons.Contains(context.State.World.Season) && insect.Maps.Any(map => Open(context, map)) && (Stored(context, "net") || ForSale(context, "net"));
        }

        // Furniture, saplings and the like are only had by buying or making them, which was judged above. Seeds off the trees are the exception.
        if (catalog.Items[item].Kind is not (ItemKind.Resource or ItemKind.Forage or ItemKind.Gem) && item is not ("acorn" or "pinecone"))
        {
            return false;
        }

        if (mined.Contains(item) && !Open(context, "mine"))
        {
            return false;
        }

        return !depths.TryGetValue(item, out int needed) || context.State.World.Total("depth") >= needed;
    }

    /// <inheritdoc />
    public bool Shut(ISimContext context, string item)
        => haunts.TryGetValue(item, out string[]? places) && places.Length > 0 && !places.Any(map => Open(context, map));

    /// <inheritdoc />
    public bool Open(ISimContext context, string map)
        => map switch
        {
            "settlement" => true,
            "mine" => context.State.World.Cleared.Contains("rockslide"),
            "reef" => context.State.CanDive,
            "skyholm" => context.State.World.Works.Contains("airship"),
            "sea" => context.State.World.Cleared.Contains("sloop"),
            "seacave" => Open(context, "headland"),
            "vault" or "vault1" => context.State.World.Cleared.Contains("vaultdoor"),
            "vault4" => context.State.World.Total("vault_depth") >= 4,
            "vault7" => context.State.World.Total("vault_depth") >= 7,
            _ => context.Catalog.Obstacles.Any(obstacle => obstacle.Area == map && context.State.World.Cleared.Contains(obstacle.Id)),
        };

    // What floats out on open water can be had by whoever has a boat to fetch it in.
    private bool Adrift(ISimContext context, string item)
        => Stored(context, "rowboat")
            && (context.Catalog.DriftFinds[(int)context.State.World.Season].Contains(item)
                || (item == "sea_glass" && (Open(context, "coast") || Open(context, "isle") || Open(context, "headland"))));

    private bool Obtainable(ISimContext context, string item, bool growable, bool hopeful, int depth)
    {
        GameState state = context.State;
        ICatalog catalog = context.Catalog;
        Season season = state.World.Season;

        if (Stored(context, item) || ForSale(context, item) || catalog.ForageFinds[(int)season].Contains(item) || Adrift(context, item) || catalog.Gleanings.Any(gleaning => gleaning.Item == item && gleaning.Seasons.Contains(season) && Open(context, gleaning.Area)))
        {
            return true;
        }

        if (catalog.Crops.TryGetValue(item, out CropInfo? crop))
        {
            bool warm = state.World.Heated || crop.Seasons.Contains(season);

            // A plant resting out of its season will bear nothing until the season comes round.
            if (state.Maps.Values.Any(map => map.Soil.Values.Any(soil => soil.Crop == item && (warm || map.Id == "greenhouse" || soil.Ripe(crop))))
                || (growable && !crop.IsHybrid && ForSale(context, item + "_seeds") && (state.World.Projects.Contains("greenhouse") || (warm && (!hopeful || state.World.Heated || crop.CanStillRipen(state.World))))))
            {
                return true;
            }
        }

        if (catalog.Animals.Values.Any(animal => (animal.Product == item || animal.FineProduct == item) && state.Animals.Any(kept => kept.Kind == animal.Id))
            || catalog.Slimes.Any(slime => slime.Product == item && state.Slimes.Any(kept => kept.Colour == slime.Id)))
        {
            return true;
        }

        // A diner is only served what has been landed before; a notice may send someone after a fish for the first time.
        if (catalog.Fish.Any(fish => fish.Id == item && !fish.Legendary && fish.Seasons.Contains(season)
            && (hopeful ? fish.Waters.Any(water => Open(context, water)) : state.World.Fish.Contains(item))))
        {
            return true;
        }

        if (catalog.Fruits.TryGetValue(item, out FruitInfo? fruit) && fruit.Seasons.Contains(season)
            && state.Maps.Values.Any(map => map.Objects.Values.Any(found => found.Kind == ObjectKind.FruitTree && found.Item == item && found.Age >= fruit.Days)))
        {
            return true;
        }

        if (depth >= 3)
        {
            return false;
        }

        int renown = state.World.Total("supper_renown");
        return catalog.Recipes.Any(recipe => recipe.Output == item && Known(context, recipe, renown) && recipe.Ingredients.Keys.All(part => Part(context, part, growable, hopeful, depth)))
            || catalog.Machines.Any(recipe => recipe.Output == item && state.Maps.Values.Any(map => map.Objects.Values.Any(found => found.Kind == ObjectKind.Placed && found.Item == recipe.Machine))
                && (recipe.Input is null || Part(context, recipe.Input, growable, hopeful, depth)));
    }

    // For a notice an ingredient may be anything that can be gathered, such as ore for a bar. The depth carries on through either way of asking, or two things made from each other would be asked after without end.
    private bool Part(ISimContext context, string item, bool growable, bool hopeful, int depth)
        => Obtainable(context, item, growable, hopeful, depth + 1) || (hopeful && Requestable(context, item, depth + 1));

    private bool Known(ISimContext context, RecipeInfo recipe, int renown)
        => recipe.Renown <= renown && recipe.Taught(context.State);

    private bool Stored(ISimContext context, string item)
        => context.Active.Any(player => player.Inventory.CountOf(item) > 0)
            || context.State.Maps.Values.Any(map => map.Objects.Values.Any(found => !found.IsDried && found.Contents?.CountOf(item) > 0));

    private bool ForSale(ISimContext context, string item)
        => context.Catalog.Villagers.Any(villager => context.State.Villagers[villager.Id].Arrived && villager.Stock.Any(ware => ware.Item == item && ware.Tier <= context.State.World.Tier))
            || (context.State.World.Cleared.Contains("dunegate") && context.Catalog.Caravan.Any(ware => ware.Item == item))
            || (context.State.World.Cleared.Contains("sloop") && context.Catalog.SeaWares.Any(ware => ware.Item == item))
            || context.State.World.Wares.Any(ware => ware.Item == item);
}
