namespace Markwardt.TownSim;

/// <summary>Tests of okra, passionfruit, butternut squash, gooseberries, winter melon and chicory.</summary>
internal sealed class CropVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] crops = ["okra", "passionfruit", "butternut", "gooseberry", "winter_melon", "chicory"];
    private readonly string[] fruits = ["passionfruit", "gooseberry", "winter_melon"];
    private readonly TestServices services = new();
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Lets the sheet go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        art = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Every new crop has a picture for each stage, a seed packet and a harvested item, and is a plain crop, not a cross.</summary>
    [Test]
    public void EveryCropIsDrawn()
    {
        foreach (string crop in crops)
        {
            services.Catalog.Crops[crop].IsHybrid.ShouldBeFalse(crop);

            foreach (int stage in Enumerable.Range(0, 4))
            {
                art.Has($"crop_{crop}_{stage}").ShouldBeTrue($"crop_{crop}_{stage}");
            }

            art.Has($"item_{crop}").ShouldBeTrue(crop);
            art.Has($"item_{crop}_seeds").ShouldBeTrue(crop + " seeds");
        }
    }

    /// <summary>Marigold sells each seed for the price of the crop, and every crop has its produce and seed items.</summary>
    [Test]
    public void TheSeedsAreSold()
    {
        foreach (string crop in crops)
        {
            ShopItem offer = services.Catalog.Villager("marigold")!.Stock.Single(stock => stock.Item == crop + "_seeds");
            offer.Price.ShouldBe(services.Catalog.Crops[crop].SeedPrice, crop);
            services.Catalog.Items[crop].Kind.ShouldBe(ItemKind.Produce);
            services.Catalog.Items[crop + "_seeds"].Kind.ShouldBe(ItemKind.Seed);
        }
    }

    /// <summary>Each crop has a season, ripens within it, and sells for a sane price.</summary>
    [Test]
    public void EachCropFitsItsSeason()
    {
        foreach (string crop in crops)
        {
            CropInfo info = services.Catalog.Crops[crop];
            info.Seasons.ShouldNotBeEmpty(crop);
            info.Days.ShouldBeInRange(1, 28, crop);
            info.Price.ShouldBeInRange(30, 600, crop);
            info.SeedPrice.ShouldBeLessThan(info.Price * 3, crop);
            services.Catalog.Items[crop].Price.ShouldBe(info.Price, crop);

            if (info.Regrow > 0)
            {
                info.Regrow.ShouldBeLessThan(info.Days, crop);
            }
        }
    }

    /// <summary>Summer, fall and winter each gain two crops, and the kegs and jars take every one.</summary>
    [Test]
    public void KegsAndJarsTakeThem()
    {
        foreach (Season season in (Season[])[Season.Summer, Season.Fall, Season.Winter])
        {
            crops.Count(crop => services.Catalog.Crops[crop].Seasons.Contains(season)).ShouldBe(2, season.ToString());
        }

        foreach (string crop in crops)
        {
            string keg = fruits.Contains(crop) ? "wine_" : "juice_";
            string jar = fruits.Contains(crop) ? "jam_" : "pickles_";
            services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "keg" && recipe.Input == crop && recipe.Output == keg + crop, crop);
            services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "preserves_jar" && recipe.Input == crop && recipe.Output == jar + crop, crop);
            services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "seed_maker" && recipe.Input == crop, crop);
            art.Has($"item_{keg}{crop}").ShouldBeTrue(keg + crop);
            art.Has($"item_{jar}{crop}").ShouldBeTrue(jar + crop);
        }

        foreach (string fruit in fruits)
        {
            art.Has($"item_aged_wine_{fruit}").ShouldBeTrue(fruit);
            services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "cask" && recipe.Input == "wine_" + fruit);
        }
    }
}
