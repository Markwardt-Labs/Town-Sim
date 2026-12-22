namespace Markwardt.TownSim;

/// <summary>Tests of the gem nursery, and of the snow peas, saffron and artichokes.</summary>
internal sealed class FarmVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm, with wards near enough that no farm trouble takes the crops.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));

        foreach ((int row, string ward) in (IEnumerable<(int, string)>)[(1, "scarecrow"), (2, "compost_bin"), (3, "lamp_post"), (4, "owl_box"), (5, "bird_house")])
        {
            game.Farm.Objects[game.Farm.Index(new Cell(spot.X, spot.Y + row))] = new MapObject { Kind = ObjectKind.Placed, Item = ward, Health = 1 };
        }
    }

    /// <summary>A gem set in a nursery is copied after its days, over and over, and the first stays inside.</summary>
    [Test]
    public void ANurseryGrowsTheSameGemAgainAndAgain()
    {
        MapObject nursery = Put();
        game.Hold(player, "amethyst");
        Interact();
        nursery.Making.ShouldBe("amethyst");
        nursery.Age.ShouldBe(3);
        player.Inventory.CountOf("amethyst").ShouldBe(0);

        Interact();
        game.Messages.ShouldContain("The gem nursery needs 3 more days for the next amethyst.");

        for (int copy = 1; copy <= 3; copy++)
        {
            Days(3);
            game.Hold(player, null);
            Interact();

            player.Inventory.CountOf("amethyst").ShouldBe(copy);
            nursery.Making.ShouldBe("amethyst");
            nursery.Age.ShouldBe(3);
        }
    }

    /// <summary>The finer the stone the longer it takes, winter or not, and nothing but a gem goes in.</summary>
    [Test]
    public void ANurseryTakesOnlyGems()
    {
        MapObject nursery = Put();

        foreach (string item in (string[])["pearl", "crystal", "gold_bar"])
        {
            game.Hold(player, item);
            Interact();
            nursery.Making.ShouldBeNull(item);
        }

        game.Messages.ShouldContain("Hold a gem to put in the gem nursery.");
        game.World.Day = 90;
        game.Hold(player, "diamond");
        Interact();
        Days(6);

        nursery.Age.ShouldBe(0);
        game.Services.Catalog.Machines.Where(recipe => recipe.Machine == "gem_nursery").ShouldAllBe(recipe => recipe.Input == recipe.Output && game.Services.Catalog.Items[recipe.Output].Kind == ItemKind.Gem);
    }

    /// <summary>Taking the nursery up gives the gem back, once a grown copy has been collected.</summary>
    [Test]
    public void TakingUpANurseryGivesTheGemBack()
    {
        MapObject nursery = Put();
        game.Hold(player, "ruby");
        Interact();
        Days(4);
        game.Hold(player, "pickaxe");

        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeSameAs(nursery);
        game.Messages.ShouldContain("Take what it has made first.");

        game.Hold(player, null);
        Interact();
        game.Hold(player, "pickaxe");
        game.Use(player, spot);

        game.Run(1);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("gem_nursery").ShouldBe(1);
        player.Inventory.CountOf("ruby").ShouldBe(2);
    }

    /// <summary>Cassius teaches the nursery once he lives in the settlement.</summary>
    [Test]
    public void CassiusTeachesTheNursery()
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "workbench" };
        Carry(("stone", 40), ("copper_bar", 2), ("iron_bar", 2), ("gold_bar", 1));

        game.Send(player, CommandKind.Craft, text: "gem_nursery");
        player.Inventory.CountOf("gem_nursery").ShouldBe(0);

        game.Arrive("cassius");
        game.Send(player, CommandKind.Craft, text: "gem_nursery");
        player.Inventory.CountOf("gem_nursery").ShouldBe(0, "he teaches it once his home is grand enough");

        game.State.Villagers["cassius"].HomeTier = 3;
        game.Send(player, CommandKind.Craft, text: "gem_nursery");
        player.Inventory.CountOf("gem_nursery").ShouldBe(1);
    }

    /// <summary>A nursery does not make gems something a notice asks for before the mine is open.</summary>
    [Test]
    public void ANurseryOpensNoRequests()
        => game.Services.Provisions.Requestable(game.Context, "diamond").ShouldBeFalse();

    /// <summary>The seed merchant sells the new seeds, and the seed maker makes more.</summary>
    [Test]
    public void TheNewSeedsAreSoldByTheSeedMerchant()
    {
        foreach (string crop in (string[])["snow_pea", "saffron", "artichoke", "brussels_sprout"])
        {
            game.Services.Catalog.Villager("marigold")!.Stock.ShouldContain(offer => offer.Item == crop + "_seeds" && offer.Price == game.Services.Catalog.Crops[crop].SeedPrice, crop);
            game.Services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "seed_maker" && recipe.Output == crop + "_seeds");
        }
    }

    /// <summary>Snow peas grow through winter and keep bearing.</summary>
    [Test]
    public void SnowPeasBearAllWinter()
    {
        game.World.Day = 85;
        game.World.Season.ShouldBe(Season.Winter);
        Sow("snow_pea", "settlement");

        Grow("settlement", 6);
        Interact();
        player.Inventory.CountOf("snow_pea").ShouldBe(1);
        game.Farm.SoilAt(spot)!.Crop.ShouldBe("snow_pea");

        Grow("settlement", 3);
        Interact();
        player.Inventory.CountOf("snow_pea").ShouldBe(2);
    }

    /// <summary>Saffron is planted in fall or winter and pulled once, and artichokes keep bearing under glass in any season.</summary>
    [Test]
    public void SaffronAndArtichokesKeepTheirSeasons()
    {
        game.Hold(player, "saffron_seeds");
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState();
        game.Use(player, spot);
        game.Farm.SoilAt(spot)!.Crop.ShouldBeNull();

        game.World.Day = 57;
        Sow("saffron", "settlement");
        Grow("settlement", 8);
        Interact();
        player.Inventory.CountOf("saffron").ShouldBe(1);
        game.Farm.SoilAt(spot)!.Crop.ShouldBeNull();

        game.World.Day = 1;
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = 2, Y = 28, Width = 5, Height = 3 });
        game.Services.Actions.Travel(game.Context, player, "greenhouse", null);
        MapState glass = game.State.Maps["greenhouse"];
        game.Clear(glass, new Cell(4, 4), 1);
        game.Stand(player, new Cell(3, 4), "greenhouse");
        glass.Soil[glass.Index(new Cell(4, 4))] = new SoilState();
        game.Hold(player, "artichoke_seeds");
        game.Use(player, new Cell(4, 4));

        glass.SoilAt(new Cell(4, 4))!.Crop.ShouldBe("artichoke");
    }

    /// <summary>Each new crop and fish is cooked into a dish that sells for more than what went into it.</summary>
    [Test]
    public void TheNewDishesAreCooked()
    {
        game.Arrive("juniper", "marigold", "hazel", "finn");
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire" };
        player.Practice[SkillKind.Cooking] = 1100;

        foreach (string dish in (string[])["snow_pea_stir_fry", "saffron_buns", "stuffed_artichoke", "loach_fry", "tench_pie", "herbed_chub", "sprout_gratin", "hazel_trout", "catfish_gumbo", "salmon_bake", "pickled_mackerel", "flounder_fillets", "glazed_eel", "octopus_salad", "glowcap_soup", "glowcap_risotto", "myrtle_posset", "cauliflower_gratin", "plum_crumble", "jewel_salad", "olive_focaccia", "honeyed_porridge", "goat_custard", "yak_toastie", "grape_plate", "cream_soup"])
        {
            RecipeInfo recipe = game.Services.Catalog.Recipes.Single(known => known.Output == dish);
            Carry([.. recipe.Ingredients.Select(part => (part.Key, part.Value))]);

            game.Send(player, CommandKind.Craft, text: dish);

            player.Inventory.CountOf(dish).ShouldBeInRange(recipe.Count, recipe.Count + 1, dish);
            (game.Services.Catalog.Items[dish].Price * recipe.Count).ShouldBeGreaterThan(recipe.Ingredients.Sum(part => game.Services.Catalog.Items[part.Key].Price * part.Value), dish);
        }
    }

    /// <summary>Snow peas and artichokes go into the keg and jar, and saffron into the dye vat.</summary>
    [Test]
    public void TheNewCropsHaveTheirArtisanUses()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (string crop in (string[])["snow_pea", "artichoke"])
        {
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "keg" && recipe.Input == crop);
            catalog.Machines.ShouldContain(recipe => recipe.Machine == "preserves_jar" && recipe.Input == crop);
        }

        catalog.Machines.ShouldContain(recipe => recipe.Machine == "dye_vat" && recipe.Input == "saffron" && recipe.Output == "dye_yellow");
    }

    private MapObject Put()
    {
        MapObject nursery = new() { Kind = ObjectKind.Placed, Item = "gem_nursery", Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = nursery;
        return nursery;
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);

    private void Days(int days)
    {
        for (int day = 0; day < days; day++)
        {
            game.Services.Machines.NewDay(game.Context);
        }
    }

    private void Sow(string crop, string map)
    {
        MapState field = game.State.MapOf(map)!;
        field.Soil[field.Index(spot)] = new SoilState();
        game.Hold(player, crop + "_seeds");
        game.Use(player, spot);
        field.SoilAt(spot)!.Crop.ShouldBe(crop);
    }

    private void Grow(string map, int days)
    {
        for (int day = 0; day < days; day++)
        {
            game.State.MapOf(map)!.SoilAt(spot)!.Watered = true;
            game.Services.Days.Advance(game.Context);
        }

        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    private void Carry(params (string Item, int Count)[] items)
    {
        int slot = 20;

        foreach ((string item, int count) in items)
        {
            player.Inventory[slot++] = new ItemStack { Item = item, Count = count };
        }
    }
}
