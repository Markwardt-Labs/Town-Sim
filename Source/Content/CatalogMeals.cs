namespace Markwardt.TownSim;

/// <summary>The lasting effects of eating, which grow in number and strength with the worth of the dish.</summary>
internal sealed partial class Catalog
{
    private readonly Dictionary<string, BuffKind[]> mealBuffs = ParseMeals(
        """
        pumpkin_candy: Speed
        mint_tea: Coolness
        berry_compote: Sight
        onsen_egg: Hearty
        vigor_tonic: Vigor
        cress_sandwich: Speed
        steamed_bun: Hearty
        coconut_rice: Might
        travel_biscuits: Speed
        cattail_fritters: Miner
        mushroom_skewers: Warmth
        mushroom_soup: Miner
        blueberry_muffin: Speed
        coconut_macaroon: Speed
        forager_plate: Guard
        berry_tart: Speed
        hot_pot: Miner
        kelp_broth: Warmth
        green_tea: Speed
        jelly_pudding: Fortune
        chestnut_dumplings: Speed
        fish_stew: Angler
        maple_candy: Speed
        spruce_tea: Angler
        lotus_dumplings: Speed
        nettle_soup: Miner
        herbed_chub: Angler
        coffee_cup: Speed
        cucumber_sandwich: Coolness
        loach_fry: Miner
        cranberry_sauce: Miner
        mussel_soup: Angler
        oyster_stew: Miner
        roe_rolls: Angler
        yuzu_tea: Speed
        radish_slaw: Sight
        rosehip_syrup: Might
        bog_tea: Speed
        elderflower_cordial: Speed
        garlic_bread: Might
        grilled_char: Angler
        healing_tea: Vigor
        pancakes: Speed
        watercress_soup: Vigor
        lavender_shortbread: Speed
        cactus_salad: Speed
        honey_linctus: Vigor
        omelet: Hearty
        rice_cakes: Speed
        chowder: Miner
        dragon_tea: Speed
        poppy_cake: Angler
        carrot_cake: Sight
        clifftop_omelet: Might
        coconut_curry: Warmth
        fruit_salad: Speed
        lemon_tart: Angler
        lettuce_wrap: Speed
        oat_cookies: Speed
        samphire_salad: Speed
        seafood_paella: Angler
        snow_pea_stir_fry: Speed
        fever_tea: Warmth
        kale_soup: Miner
        rye_bread: Might
        winter_tonic: Coolness
        zucchini_bread: Hearty
        lobster_dinner: Might
        smelt_fry: Angler
        stuffed_pepper: Might
        frostberry_cordial: Might
        lemonade: Coolness
        sunflower_loaf: Miner
        cloudberry_cream: Angler Vigor
        fish_taco: Angler Fortune
        pickled_mackerel: Speed Hearty
        salt_cod: Angler Hearty
        winter_broth: Miner Guard
        poached_pear: Angler Vigor
        raspberry_fool: Fortune Vigor
        asparagus_soup: Angler Vigor
        banana_bread: Hearty Speed
        frostberry_pie: Speed Coolness
        hearth_pie: Might Hearty
        pine_nut_brittle: Speed Hearty
        strawberry_shortcake: Speed Fortune
        urchin_roll: Might Angler
        captains_grog: Might Hearty
        lime_ceviche: Angler Coolness
        moon_milk: Vigor Sight
        ratatouille: Hearty Warmth
        rice_pudding: Miner Hearty
        yam_pie: Might Hearty
        ash_peppers: Might Warmth
        cornbread: Miner Hearty
        nest_noodles: Angler Hearty
        pickled_smelt: Angler Guard
        apricot_turnover: Miner Fortune
        cloudberry_crepes: Speed Fortune
        honey_cake: Fortune Hearty
        cabbage_rolls: Might Hearty
        honey_mead: Might Hearty
        pineapple_rice: Might Hearty
        saffron_buns: Miner Fortune
        skyberry_tart: Speed Sight
        jam_roll: Speed Hearty
        lime_pie: Speed Fortune
        borscht: Might Warmth
        cod_stew: Angler Guard
        deviled_eggs: Speed Guard
        glazed_roots: Miner Guard
        hazel_trout: Angler Fortune
        pansy_salad: Angler Vigor
        plum_duff: Might Fortune
        charred_carp: Might Guard
        flounder_fillets: Angler Fortune
        gourd_soup: Miner Guard
        leek_tart: Guard Hearty
        mango_lassi: Speed Coolness
        pineapple_smoothie: Speed Vigor
        bee_bread: Speed Fortune
        bruschetta: Might Hearty
        burbot_chowder: Miner Guard
        glimmer_tart: Speed Sight
        melon_sorbet: Coolness Vigor
        olive_focaccia: Miner Hearty
        pizza: Hearty Guard
        potato_dumplings: Might Guard
        salmon_bake: Angler Hearty
        sushi: Might Fortune
        turnip_stew: Miner Guard
        rye_kvass: Miner Hearty
        cloud_broth: Angler Sight
        grouper_curry: Might Guard
        pickled_limes: Speed Hearty
        tench_pie: Angler Guard
        marsh_cordial: Speed Vigor
        mushroom_broth: Might Guard
        pumpkin_pie: Might Fortune
        stuffed_artichoke: Might Guard
        broccoli_bake: Might Vigor
        cheesecake: Might Fortune
        glazed_eel: Might Angler
        honeyed_porridge: Might Hearty
        ice_pear_compote: Miner Coolness
        spiced_cider: Speed Warmth
        cheese_salad: Speed Guard
        frittata: Might Hearty
        garlic_snails: Miner Guard
        catfish_gumbo: Might Guard
        courier_pasty: Speed Hearty
        fig_tart: Might Fortune
        hotground_hash: Miner Warmth
        plum_crumble: Speed Vigor
        sprout_gratin: Might Guard
        trapper_stew: Might Guard
        butter_tea: Miner Hearty
        ice_hole_stew: Angler Coolness
        myrtle_posset: Speed Vigor
        glowcap_soup: Miner Sight
        saffron_pilaf: Might Warmth
        trail_mix: Speed Hearty
        mushroom_risotto: Miner Guard
        cheese_pierogi: Might Hearty
        jewel_salad: Speed Coolness
        octopus_salad: Angler Fortune
        silver_bake: Miner Sight
        truffle_pasta: Might Guard
        maple_custard: Speed Fortune
        potato_salad: Might Hearty
        salmon_toast: Angler Fortune Hearty
        cheese_souffle: Might Fortune Hearty
        grape_plate: Speed Fortune Hearty
        egg_sandwich: Speed Hearty Guard
        sky_sorbet: Speed Coolness Vigor
        dragonfruit_pavlova: Might Fortune Vigor
        cream_soup: Miner Hearty Guard
        goat_custard: Speed Fortune Vigor
        beet_salad: Coolness Might Hearty
        sunfruit_tart: Warmth Might Fortune
        caviar_toast: Angler Fortune Hearty
        ploughmans_plate: Miner Hearty Guard
        cauliflower_gratin: Might Guard Hearty
        yak_toastie: Might Guard Hearty
        truffle_fries: Sight Angler Fortune
        snowdrift_elixir: Coolness Vigor Guard
        glowcap_risotto: Sight Miner Guard
        cinder_chili: Warmth Might Hearty
        ember_stew: Warmth Might Guard
        """).Concat(ParseMeals(hungerMeals)).Concat(ParseMeals(harvestMeals)).Concat(ParseMeals(waterMeals)).Concat(ParseMeals(gleanMeals)).Concat(ParseMeals(seasonDayMeals)).ToDictionary();

    private readonly string[] richestMeals = ["snowdrift_elixir", "glowcap_risotto", "cinder_chili", "ember_stew", "caldera_feast", "glacier_bake", "deep_lantern_pie"];

    private static Dictionary<string, BuffKind[]> ParseMeals(string table)
        => table.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(line => line.Split(':', StringSplitOptions.TrimEntries)).ToDictionary(parts => parts[0], parts => parts[1].Split(' ').Select(Enum.Parse<BuffKind>).ToArray());

    private int[] MealPotencies(ItemInfo item)
        => item.Id == "dragonfruit_pavlova" ? [2, 2, 1] : richestMeals.Contains(item.Id) ? [3, 2, 2] : item.Price switch
        {
            < 300 => [1],
            < 450 => [1, 1],
            < 550 => [2, 1],
            < 650 => [2, 2],
            < 750 => [2, 2, 1],
            _ => [3, 2, 2],
        };

    private BuffKind[]? MealKinds(ItemInfo item)
        => mealBuffs.TryGetValue(item.Id, out BuffKind[]? kinds) ? kinds
        : item.Fill <= 0 && item.Health <= 0 ? null
        : item.Id.StartsWith("aged_wine_", StringComparison.Ordinal) || item.Id.StartsWith("wine_", StringComparison.Ordinal) ? [BuffKind.Fortune, BuffKind.Hearty, BuffKind.Vigor]
        : item.Id == "ale" || item.Id.EndsWith("_ale", StringComparison.Ordinal) ? [BuffKind.Might, BuffKind.Hearty, BuffKind.Guard]
        : item.Id == "cheese" || item.Id.EndsWith("_cheese", StringComparison.Ordinal) ? [BuffKind.Guard, BuffKind.Hearty, BuffKind.Might]
        : item.Id == "caviar" ? [BuffKind.Angler, BuffKind.Fortune, BuffKind.Hearty]
        : null;

    private void SeasonMeals(List<ItemInfo> items)
    {
        HashSet<string> placed = items.Select(item => item.Id).ToHashSet();

        foreach (string missing in mealBuffs.Keys.Where(id => !placed.Contains(id)))
        {
            throw new InvalidOperationException($"Meal buffs name an unknown item: {missing}.");
        }

        for (int index = 0; index < items.Count; index++)
        {
            ItemInfo item = items[index];

            if (item.Kind is not (ItemKind.Food or ItemKind.Artisan) || item.Buffs.Count > 0 && !mealBuffs.ContainsKey(item.Id) || MealKinds(item) is not { } kinds)
            {
                continue;
            }

            int[] potencies = MealPotencies(item);

            if (mealBuffs.ContainsKey(item.Id) && kinds.Length != potencies.Length)
            {
                throw new InvalidOperationException($"{item.Id} has {kinds.Length} meal buffs but its worth gives {potencies.Length}.");
            }

            items[index] = item with { Buffs = [.. kinds.Take(potencies.Length).Select((kind, slot) => new MealBuff(kind, potencies[slot]))] };
        }
    }
}
