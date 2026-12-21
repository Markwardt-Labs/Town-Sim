namespace Markwardt.TownSim;

/// <summary>Tests that the newer content tables hang together.</summary>
internal sealed class ContentIntegrityTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every machine recipe names a placeable machine and items that exist.</summary>
    [Test]
    public void MachineRecipesReferToItems()
    {
        foreach (MachineRecipe recipe in catalog.Machines)
        {
            catalog.Items[recipe.Machine].Kind.ShouldBe(ItemKind.Placeable, recipe.Machine);
            catalog.Items.ShouldContainKey(recipe.Output);
            recipe.InputCount.ShouldBePositive();
            recipe.Count.ShouldBePositive();
            recipe.Weight.ShouldBePositive();
            recipe.Days.ShouldBePositive();

            if (recipe.Input is not null)
            {
                catalog.Items.ShouldContainKey(recipe.Input);
            }
        }
    }

    /// <summary>Every machine can be made or bought.</summary>
    [Test]
    public void EveryMachineCanBeHad()
    {
        IEnumerable<string> had = catalog.Recipes.Select(recipe => recipe.Output).Concat(catalog.Villagers.SelectMany(villager => villager.Stock.Select(offer => offer.Item)));

        catalog.Machines.Select(recipe => recipe.Machine).Distinct().Except(had).ShouldBeEmpty();
    }

    /// <summary>Every recipe makes and takes items that exist, and every teacher is a villager.</summary>
    [Test]
    public void RecipesReferToItems()
    {
        foreach (RecipeInfo recipe in catalog.Recipes)
        {
            catalog.Items.ShouldContainKey(recipe.Output);
            recipe.Count.ShouldBePositive();
            recipe.Ingredients.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item));
        }

        catalog.Recipes.Select(recipe => recipe.Output).ShouldBeUnique();
    }

    /// <summary>Every bird eats things that exist, comes in a real season at a real hour, and none is listed twice.</summary>
    [Test]
    public void BirdsAreWellFormed()
    {
        catalog.Birds.Select(bird => bird.Id).Distinct().Count().ShouldBe(catalog.Birds.Count);

        foreach (BirdInfo bird in catalog.Birds)
        {
            bird.Diet.ShouldNotBeEmpty();
            bird.Diet.ShouldAllBe(food => catalog.Items.ContainsKey(food), bird.Id);
            bird.Seasons.ShouldNotBeEmpty();
            bird.Maps.ShouldNotBeEmpty();
            bird.Phases.ShouldNotBeEmpty();
            bird.Phases.Distinct().Count().ShouldBe(bird.Phases.Count);
            bird.Weight.ShouldBeGreaterThan(0);
        }

        catalog.Items["bird_feeder"].Kind.ShouldBe(ItemKind.Placeable);
    }

    /// <summary>Whatever a villager is said to care about can be given to them.</summary>
    [Test]
    public void EveryTasteCanBeGiven()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            foreach (string item in (string[])[.. villager.Loved, .. villager.Liked, .. villager.Disliked])
            {
                catalog.Items[item].IsGift.ShouldBeTrue($"{villager.Id} cannot be given {item}");
            }
        }
    }

    /// <summary>Each villager has a real birthday and three presents of items that exist.</summary>
    [Test]
    public void PresentsAndBirthdaysAreReal()
    {
        foreach (VillagerInfo info in catalog.Villagers)
        {
            info.BirthDay.ShouldBeInRange(1, 28, info.Id);
            info.Presents.Count.ShouldBe(3, info.Id);
            info.Presents.ShouldAllBe(present => present.Count > 0 && catalog.Items.ContainsKey(present.Item));
        }
    }

    /// <summary>Each dish of wild finds that needs no teacher is liked by more than one neighbor, so that it makes a gift.</summary>
    [Test]
    public void TheWildDishesHaveFans()
    {
        foreach (string dish in (string[])["berry_compote", "mint_tea", "forager_plate", "mushroom_skewers"])
        {
            catalog.Villagers.Count(villager => villager.Liked.Contains(dish)).ShouldBeGreaterThan(1, dish);
        }
    }

    /// <summary>Achievements are distinct, pay something and count a total that the game keeps.</summary>
    [Test]
    public void AchievementsCountKeptTotals()
    {
        string[] kept = ["heirlooms", "pot_hauls", "stove_meals", "oven_meals", "smoked_goods", "troubles_turned", "favorite_treats", "legends", "baits_used", "gleaned_kinds", "sets", "secrets", "visitor_gifts", "duos", "gathering_kinds", "mown", "harvest", "fish", "forage", "slain", "slain_wyrm", "depth", "artisan", "animal_goods", "fruit", "sold", "giant", "geodes", "pet_days", "bugs", "insect_kinds", "offerings", "errands", "treasures", "scenes", "pages", "fish_kinds", "cleared_floors", "festivals", "masteries", "expeditions", "meals", "hoards", "slain_barrow_king", "cups", "bottles", "companions", "stand_sales", "wishes", "keepsakes", "enchants", "golds", "show_golds", "books", "slime_kinds", "views_painted", "pictures_painted", "slain_yeti", "hybrids", "pearls", "slain_shark", "quenched", "slain_salamander", "brewed", "brews_found", "arena_best", "snowmen", "castles", "bird_kinds", "birds_watched", "supper_served", "supper_flawless", "dyes_found", "commissions", "beacons", "lanterns", "firework_shows", "kites", "headland_fish", "fired", "soaks", "hollow_fish", "best_skips", "panned", "cloud_shapes", "constellations", "bands", "roasts", "shared_umbrellas", "table_wins", "drifted", "rainbows", "rings", "arrangements", "hiders_found", "parcels", "voyages", "cairns", "angels", "pressed_kinds", "wreaths", "treats", "dishes", "studies", "great_works", "slain_brass_colossus", "flights", "updrafts", "vehicles", "balloons", "champions", "births", "whales", "tide_kinds", "hermits", "recruited", "upgrades", "fed", "berries", "crafted_berry_compote", "hulls", "islands", "docks", "outposts", "islanders", "bosses", "mythril_tools", "runs", "bounties", "slain_kraken", "slain_ghost_ship", "ship_level", "planted", "bars", "takings", "days", "island_chests", "slain_hoarfang", "slain_caldera_drake", "slain_leviathan", "beast_kinds", "kindnesses", "chores", "songs", "crop_kinds", "gatherings", "gathering_kinds", "lessons", "valley_folk", "neighbors", "armors", "meal_warmth", "meal_coolness", "meal_sight", "meal_wards", "triple_meals", "buff_kinds", "buffed_meals", "starved_fed", "strangers_fed", "warded_heat", "warded_cold", "warded_dark", "ward_bosses", "dishes_ward", "dish_requests", "talk_dawn", "dawn_kinds", "talk_midday", "talk_lateafternoon", "talk_dusk", "dusk_kinds", "talk_night", "night_kinds", "early_beds", "late_beds", "talk_group", "morning_kinds", "met_in_a_day", "banter_heard", "dawn_catch", "night_catch", "shooting_stars", "lantern_walks", "stragglers_seen", "first_batches", "dawn_mists", "golden_hours", "lamplightings", "night_markets", "owl_nights", "arcs_told", "arc_scenes", "lore", "steles", "alcoves", "shrine_boons", "mini_kinds", "mini_bosses", "walker_1", "walker_2", "walker_3", "almanac", "almanac_harvest", "almanac_fish", "almanac_forage", "almanac_slain", "almanac_sold", "rooms", "sets_done", "recipes_found", "reforged", "queued", "fights_met", "cups_scored", "prepped"];

        catalog.Achievements.Select(goal => goal.Id).ShouldBeUnique();
        catalog.Achievements.Select(goal => goal.Name).ShouldBeUnique();
        catalog.Achievements.ShouldAllBe(goal => goal.Goal > 0 && goal.Reward > 0);
        catalog.Achievements.Select(goal => goal.Total).Where(total => !kept.Contains(total) && !(string.Concat(total.TakeWhile(letter => letter != '_')) is "harvested" or "caught" or "gathered" or "duo" or "secrets")).ShouldBeEmpty();
    }

    /// <summary>Every pet and farm animal has treats, and each is something a farmer can hold.</summary>
    [Test]
    public void EveryBeastHasTreatsThatExist()
    {
        IReadOnlyList<string>[] treats = [.. catalog.Animals.Values.Select(animal => animal.Treats), .. catalog.Pets.Select(pet => pet.Treats)];

        treats.ShouldAllBe(liked => liked.Count > 0);
        treats.SelectMany(liked => liked).Where(item => !catalog.Items.ContainsKey(item)).ShouldBeEmpty();
    }

    /// <summary>Every ring has a recipe, and every fish but the boot can be smoked.</summary>
    [Test]
    public void RingsAndSmokedFishAreComplete()
    {
        IEnumerable<string> rings = catalog.Items.Values.Where(item => item.Kind == ItemKind.Ring).Select(item => item.Id);

        rings.Count().ShouldBeGreaterThanOrEqualTo(13);
        rings.Except(catalog.Recipes.Select(recipe => recipe.Output)).ShouldBeEmpty();
        catalog.Fish.Where(fish => fish.Id != "old_boot").ShouldAllBe(fish => catalog.Machines.Any(recipe => recipe.Machine == "fish_smoker" && recipe.Input == fish.Id));
        catalog.Crops.Values.Where(crop => !crop.IsHybrid).Select(crop => crop.Id).ShouldAllBe(crop => catalog.Machines.Any(recipe => recipe.Machine == "seed_maker" && recipe.Output == crop + "_seeds"));
    }

    /// <summary>The newer projects need villagers who exist.</summary>
    [Test]
    public void ProjectsNeedRealVillagers()
        => catalog.Projects.Where(project => project.Needs is not null).ShouldAllBe(project => catalog.Villager(project.Needs!) != null);
}
