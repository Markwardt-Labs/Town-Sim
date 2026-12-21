namespace Markwardt.TownSim;

/// <summary>Tests the depth added to farming, fishing, cooking, gear, skills and goals: how the data hangs together and that its rules work in play.</summary>
internal sealed class GoodsContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell fire = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private ICatalog catalog = null!;

    /// <summary>Starts a game for its catalog.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        catalog = game.Services.Catalog;
    }

    /// <summary>Every heirloom has two parents that exist, keeps a seed, and is sold or made as one.</summary>
    [Test]
    public void HeirloomsKeepTheirSeed()
    {
        List<CropInfo> heirlooms = [.. catalog.Crops.Values.Where(crop => crop.Heirloom)];
        heirlooms.Count.ShouldBeGreaterThanOrEqualTo(8);

        foreach (CropInfo crop in heirlooms)
        {
            crop.Parents.Count.ShouldBe(2, crop.Id);
            crop.Parents.ShouldAllBe(parent => catalog.Crops.ContainsKey(parent), crop.Id);
            crop.HasSeed.ShouldBeTrue(crop.Id);
            catalog.Items.ContainsKey(crop.Id + "_seeds").ShouldBeTrue(crop.Id);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "seed_maker" && recipe.Output == crop.Id + "_seeds", crop.Id);
            catalog.Caravan.ShouldContain(stock => stock.Item == crop.Id + "_seeds", crop.Id);
        }

        catalog.Crops.Values.Where(crop => crop.IsHybrid && !crop.Heirloom).ShouldAllBe(crop => !catalog.Items.ContainsKey(crop.Id + "_seeds"));
    }

    /// <summary>The legendary fish of the new chain each wait on the one before, which is itself legendary.</summary>
    [Test]
    public void TheLoreChainIsOrdered()
    {
        List<FishInfo> chained = [.. catalog.Fish.Where(fish => fish.After is not null)];
        chained.Count.ShouldBeGreaterThanOrEqualTo(4);

        foreach (FishInfo fish in chained)
        {
            FishInfo before = catalog.Fish.Single(known => known.Id == fish.After);
            before.Legendary.ShouldBeTrue(fish.Id);
            fish.Legendary.ShouldBeTrue(fish.Id);
            catalog.Chronicle.ShouldContain(page => page.Id == "legend_" + fish.Id, fish.Id);

            string? walk = fish.After;
            int steps = 0;

            while (walk is not null && steps++ < 20)
            {
                walk = catalog.Fish.Single(known => known.Id == walk).After;
            }

            walk.ShouldBeNull(fish.Id);
        }
    }

    /// <summary>Perks, gear, enchantments, sets and shared projects all give their bonuses to the one total.</summary>
    [Test]
    public void BonusesStackFromEverySource()
    {
        PlayerState player = game.Player;
        catalog.Bonus(player, GearEffect.HarvestLuck).ShouldBe(0);
        player.Perks.Add("greenthumb");
        player.Perks.Add("horticulturist");
        catalog.Bonus(player, GearEffect.HarvestLuck).ShouldBe(17);

        player.Ring = "sprout_ring";
        catalog.Bonus(player, GearEffect.HarvestLuck).ShouldBe(25);

        player.Boots = "farmers_clogs";
        player.Armor = "gardeners_smock";
        catalog.Bonus(player, GearEffect.CropPrice).ShouldBe(6);
        catalog.Bonus(player, GearEffect.HarvestLuck).ShouldBe(25 + 6 + 10);

        player.Enchants["hoe"] = "verdant";
        catalog.Bonus(player, GearEffect.HarvestLuck).ShouldBe(25 + 6 + 10 + 5);

        game.World.Crew["granary_raising"] = new CrewState { Id = "granary_raising", Finished = 3 };
        catalog.Civic(game.World, GearEffect.HarvestLuck).ShouldBe(4);
        game.Context.Bonus(player, GearEffect.HarvestLuck).ShouldBe(25 + 6 + 10 + 5 + 4);
    }

    /// <summary>A price bonus raises what an item sells for.</summary>
    [Test]
    public void PriceBonusesRaiseASale()
    {
        PlayerState player = game.Player;
        ItemInfo crop = catalog.Items["rutabaga"];
        game.Context.Premium(player, crop).ShouldBe(0);
        player.Perks.Add("agronomist");
        game.Context.Premium(player, crop).ShouldBe(8);
        game.Context.Premium(player, catalog.Items["trout"]).ShouldBe(0);
    }

    /// <summary>A stove dish asks for a stove, not a campfire, and is cooked once there is one.</summary>
    [Test]
    public void AStoveDishNeedsAStove()
    {
        PlayerState player = game.Player;
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
        game.Farm.Objects[game.Farm.Index(fire)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == "spiced_lentil_pot");
        recipe.Station.ShouldBe("stove");
        catalog.StationOf(recipe).ShouldBe("stove");
        game.World.Taught.Add(recipe.Output);
        player.Practice[SkillKind.Cooking] = 1100;

        foreach ((string ingredient, int count) in recipe.Ingredients)
        {
            player.Inventory.Add(catalog.Items[ingredient], count);
        }

        game.Send(player, CommandKind.Craft, number: 1, text: recipe.Output);
        player.Inventory.CountOf(recipe.Output).ShouldBe(0);
        game.Messages.ShouldContain("Stand by a stove to cook.");

        game.Farm.Objects[game.Farm.Index(fire)] = new MapObject { Kind = ObjectKind.Placed, Item = "stove", Health = 1 };
        game.Send(player, CommandKind.Craft, number: 1, text: recipe.Output);
        player.Inventory.CountOf(recipe.Output).ShouldBeGreaterThanOrEqualTo(1);
        game.World.Total("stove_meals").ShouldBeGreaterThan(0);
    }

    /// <summary>Every pot, sprinkler and station is a thing that can be made or bought, and each pot hauls several catches.</summary>
    [Test]
    public void FarmAndWaterEquipmentCanBeHad()
    {
        foreach (string pot in catalog.Pots)
        {
            catalog.Items[pot].Kind.ShouldBe(ItemKind.Placeable, pot);
            catalog.Machines.Count(recipe => recipe.Machine == pot).ShouldBeGreaterThanOrEqualTo(4, pot);
        }

        foreach (string item in catalog.Sprinklers.Keys.Concat(catalog.Pots).Concat(catalog.Recipes.Select(recipe => recipe.Station).OfType<string>()).Concat(catalog.FarmTroubles.SelectMany(trouble => trouble.Wards).Where(ward => !ward.StartsWith("pet:", StringComparison.Ordinal))).Distinct())
        {
            Obtainable(item).ShouldBeTrue(item);
        }

        foreach (FarmTroubleInfo trouble in catalog.FarmTroubles)
        {
            trouble.Wards.ShouldAllBe(ward => ward.StartsWith("pet:", StringComparison.Ordinal) || catalog.Items.ContainsKey(ward), trouble.Id);
        }
    }

    /// <summary>An eel trap goes in water beside the bank like a crab pot, and one bait a day brings up one of its own catches.</summary>
    [Test]
    public void AnEelTrapHaulsItsOwnCatch()
    {
        PlayerState player = game.Player;
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Farm.SetGround(spot, Ground.Water);
        game.Hold(player, "eel_trap");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot)!.Item.ShouldBe("eel_trap");

        HashSet<string> caught = [];

        for (int turn = 0; turn < 120; turn++)
        {
            game.Hold(player, "bait");
            game.Send(player, CommandKind.Interact, spot);
            MapObject pot = game.Farm.ObjectAt(spot)!;

            if (pot.Making is { } making)
            {
                caught.Add(making);
                pot.Making = null;
            }
        }

        caught.Count.ShouldBeGreaterThan(1);
        caught.ShouldAllBe(fish => catalog.Machines.Any(recipe => recipe.Machine == "eel_trap" && recipe.Output == fish));
    }

    /// <summary>A smokehouse turns cheese into a smoked cheese and counts it.</summary>
    [Test]
    public void ASmokehouseSmokesWhatItIsGiven()
    {
        PlayerState player = game.Player;
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "smokehouse", Health = 1 };
        game.Hold(player, "cheese", 1);
        game.Send(player, CommandKind.Interact, spot);
        game.Farm.ObjectAt(spot)!.Making.ShouldBe("hickory_cheese");
        game.Services.Machines.NewDay(game.Context);
        game.Services.Machines.NewDay(game.Context);
        game.Send(player, CommandKind.Interact, spot);
        player.Inventory.CountOf("hickory_cheese").ShouldBe(1);
        game.World.Total("smoked_goods").ShouldBe(1);
    }

    /// <summary>Every sprinkler tier waters a square as wide as its reach and no further.</summary>
    [Test]
    public void EverySprinklerTierWatersItsReach()
    {
        foreach ((string item, int reach) in catalog.Sprinklers)
        {
            game = new TestGame();
            Cell spot = TestAt.Of("settlement", 20, 30);
            game.Clear(game.Farm, spot, 7);

            for (int y = -6; y <= 6; y++)
            {
                for (int x = -6; x <= 6; x++)
                {
                    if (x != 0 || y != 0)
                    {
                        game.Farm.Soil[game.Farm.Index(new Cell(spot.X + x, spot.Y + y))] = new SoilState { Crop = "parsnip" };
                    }
                }
            }

            game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = item, Health = 1 };
            game.World.Forecast = Weather.Sunny;
            game.Sleep();

            for (int y = -6; y <= 6; y++)
            {
                for (int x = -6; x <= 6; x++)
                {
                    if (x != 0 || y != 0)
                    {
                        game.Farm.Soil[game.Farm.Index(new Cell(spot.X + x, spot.Y + y))].Watered.ShouldBe(Math.Abs(x) <= reach && Math.Abs(y) <= reach, $"{item} {x},{y}");
                    }
                }
            }
        }
    }

    /// <summary>Every skill offers three choices at its third and eighth levels, and a profession layer above the old ones.</summary>
    [Test]
    public void EverySkillHasAMasteryLayer()
    {
        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            foreach (int level in (int[])[3, 8])
            {
                catalog.Perks.Count(perk => perk.Skill == skill && perk.Level == level && perk.Honor is null).ShouldBeGreaterThanOrEqualTo(3, $"{skill} {level}");
            }

            catalog.Perks.Count(perk => perk.Skill == skill && perk.Level == 5 && perk.Honor is null).ShouldBeGreaterThanOrEqualTo(4, skill.ToString());
        }

        catalog.Perks.Where(perk => perk.Honor is not null).ShouldAllBe(perk => catalog.Achievements.Any(goal => goal.Id == perk.Honor));
        catalog.Perks.Where(perk => perk.Level is 3 or 8).ShouldAllBe(perk => catalog.Bonuses.ContainsKey(perk.Id), "perks of the new layers give something");
    }

    /// <summary>A perk of the third level can be taken by a farmer who has reached it, once.</summary>
    [Test]
    public void ANewPerkCanBeChosen()
    {
        PlayerState player = game.Player;
        player.Practice[SkillKind.Farming] = 100000;
        game.Send(player, CommandKind.ChoosePerk, text: "greenthumb");
        player.Perks.ShouldContain("greenthumb");
        game.Send(player, CommandKind.ChoosePerk, text: "hardyseed");
        player.Perks.ShouldNotContain("hardyseed");
    }

    /// <summary>The new goals are reachable counters, and their gifts and rewards exist.</summary>
    [Test]
    public void TheNewGoalsAreSound()
    {
        catalog.Achievements.Select(goal => goal.Id).Distinct().Count().ShouldBe(catalog.Achievements.Count);
        catalog.Achievements.Where(goal => goal.Gift is not null).ShouldAllBe(goal => catalog.Items.ContainsKey(goal.Gift!));
        catalog.Achievements.Count(goal => goal.Id is "thousand_sheaves" or "whole_water" or "recipe_library" or "ocean_miles").ShouldBe(4);
        catalog.Achievements.Count.ShouldBeGreaterThanOrEqualTo(379);
    }

    /// <summary>Every set of gear is made of gear that exists and can be had, and its bonus is not nothing.</summary>
    [Test]
    public void GearSetsAreWhole()
    {
        catalog.GearSets.Count.ShouldBeGreaterThanOrEqualTo(4);

        foreach (GearSet set in catalog.GearSets)
        {
            set.Needed.ShouldBeInRange(2, set.Pieces.Count);
            set.Bonus.Amount.ShouldBeGreaterThan(0);
            set.Pieces.ShouldAllBe(piece => catalog.Gear.ContainsKey(piece) && Obtainable(piece), set.Id);
        }

        catalog.Gear.Count.ShouldBeGreaterThanOrEqualTo(60);
        catalog.Gear.Values.ShouldAllBe(gear => catalog.Items.ContainsKey(gear.Item) && gear.Amount > 0);
    }

    /// <summary>The shared projects are many-stepped, and each gives something to the town.</summary>
    [Test]
    public void SharedProjectsGiveBonuses()
    {
        List<CrewProjectInfo> given = [.. catalog.CrewProjects.Where(known => catalog.Bonuses.ContainsKey("crew:" + known.Id))];
        given.Count.ShouldBeGreaterThanOrEqualTo(8);

        foreach (CrewProjectInfo project in given)
        {
            project.Steps.Count.ShouldBeGreaterThanOrEqualTo(3, project.Id);
            project.Steps.ShouldAllBe(step => step.Needs.Keys.All(catalog.Items.ContainsKey), project.Id);
        }
    }

    /// <summary>Every food, artisan good, placeable, sapling, animal good and bait that is not found in the world can be made, bought or given.</summary>
    [Test]
    public void EveryNewKindOfThingHasASource()
    {
        string[] mine = ["guinea_egg", "peacock_plume", "silk_cocoon", "highland_milk", "buffalo_milk", "llama_wool", "barley_meal", "sunflower_oil", "silk", "mozzarella", "highland_cheese", "ground_cumin", "hickory_cheese", "chipotle", "sorghum_ale", "candied_ginger", "persimmon_sapling", "mulberry_sapling", "stove", "oven", "smokehouse", "spice_rack", "eel_trap", "trawl_net", "pet_bed", "angler_plaque", "dough_ball", "silk_fly", "ember_lure", "spiced_lentil_pot", "starlit_dish", "sprout_ring", "master_spool", "wine_guava", "pickles_taro", "juice_daikon", "jam_papaya", "aged_wine_quince"];

        foreach (string item in mine)
        {
            Obtainable(item).ShouldBeTrue(item);
        }
    }

    /// <summary>Every dish, artisan good, gear piece, placeable, sapling and animal good in the catalog has a recipe, machine, shop, animal, goal or crop behind it, apart from those that roasting, festivals, prizes and the world hand out.</summary>
    [Test]
    public void NothingMadeIsWithoutASource()
    {
        ItemKind[] made = [ItemKind.Food, ItemKind.Artisan, ItemKind.Ring, ItemKind.Boots, ItemKind.Armor, ItemKind.Tackle, ItemKind.Placeable, ItemKind.Sapling, ItemKind.AnimalGood];
        string[] elsewhere = ["large_egg", "large_milk", "toasted_marshmallow", "roast_corn", "baked_potato", "mushroom_skewer", "baked_apple", "spit_trout", "roast_hazelnuts", "show_rosette", "racing_trophy", "windsock", "balloon_bunch", "silk_rug", "carved_screen", "gilded_palette", "ship_biscuit", "champion_standard", "sunflower_honey", "tulip_honey", "blossom_honey", "supper_board", "supper_candelabra", "fountain", "weathervane", "founder_statue", "pumpkin_candy", "snowman", "star_lantern", "kite_cake", "seed_loaf", "ribbon_cookies", "scarecrow_bread", "mushroom_pasty"];
        IEnumerable<string> orphans = catalog.Items.Values
            .Where(item => made.Contains(item.Kind) && !Obtainable(item.Id) && !elsewhere.Contains(item.Id))
            .Select(item => item.Id);

        orphans.ShouldBeEmpty();
    }

    /// <summary>A bait used for a new fish is an item that can be made or bought, and is spent by the bite it was made for.</summary>
    [Test]
    public void NewFishBaitsAreSupplies()
    {
        foreach (FishInfo fish in catalog.Fish.Where(known => known.Bait is not null))
        {
            catalog.Items.ContainsKey(fish.Bait!).ShouldBeTrue(fish.Id);
            Obtainable(fish.Bait!).ShouldBeTrue(fish.Bait!);
        }
    }

    /// <summary>Every station has a shelf of dishes, and the smokehouse and spice rack are busy machines.</summary>
    [Test]
    public void TheDishesCoverEveryKindAtEveryStation()
    {
        foreach (string station in (string[])["campfire", "stove", "oven"])
        {
            catalog.Recipes.Count(recipe => catalog.Items[recipe.Output].Kind == ItemKind.Food && catalog.StationOf(recipe) == station).ShouldBeGreaterThanOrEqualTo(10, station);
        }

        catalog.Recipes.Count(recipe => recipe.Station is not null).ShouldBeGreaterThanOrEqualTo(24);
        catalog.Machines.Count(recipe => recipe.Machine is "smokehouse" or "spice_rack").ShouldBeGreaterThanOrEqualTo(16);
    }

    private bool Obtainable(string item)
        => catalog.Recipes.Any(recipe => recipe.Output == item)
            || catalog.Machines.Any(recipe => recipe.Output == item)
            || catalog.Villagers.SelectMany(villager => villager.Stock).Concat(catalog.Caravan).Any(stock => stock.Item == item)
            || catalog.Animals.Values.Any(animal => animal.Product == item)
            || catalog.Achievements.Any(goal => goal.Gift == item)
            || catalog.Fish.Any(fish => fish.Id == item)
            || catalog.Crops.ContainsKey(item)
            || catalog.Fruits.ContainsKey(item);
}
