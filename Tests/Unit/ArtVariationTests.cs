namespace Markwardt.TownSim;

/// <summary>Tests of the further shapes and colours that keep repeated things from all looking alike.</summary>
internal sealed class ArtVariationTests(Node testScene) : TestClass(testScene)
{
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Stumps, saplings, ore rocks, jars, tall grass and the rest of the scenery come in several shapes of one size, no two the same.</summary>
    [Test]
    public void SceneryComesInSeveralShapes()
    {
        foreach (string sprite in (ReadOnlySpan<string>)["stump", "sapling", "sapling_snow", "fruit_sapling", "fruit_sapling_snow", "urn", "tall_grass", "tall_grass_summer", "tall_grass_fall", "tall_grass_winter", "bush_tea", "tree_tea", "banana_plant", "bamboo", "basalt_columns", "fumarole", "coral_red", "coral_gold", "coral_fan", "desert_bones", "dandelions", "meadow_tuft", "leaf_pile", "snow_drift", "ore_copper", "ore_iron", "ore_gold", "ore_crystal", "ore_frost", "ore_obsidian", "ore_opal", "ore_lodestone", "ore_moonstone", "ore_sulphur", "ore_saltcrust"])
        {
            IReadOnlyList<string> looks = art.Looks(sprite);

            looks.Count.ShouldBeGreaterThanOrEqualTo(3, sprite);
            looks.ShouldAllBe(look => art.Region(look).Size == art.Region(sprite).Size, sprite);
            looks.Select(Pixels).Distinct().Count().ShouldBe(looks.Count, sprite);
        }
    }

    /// <summary>A tea bush has as many shapes picked as unpicked, so that a tile keeps its shape through the picking.</summary>
    [Test]
    public void TeaBushesKeepTheirShapeThroughThePicking()
        => art.Looks("bush_tea").Count.ShouldBe(art.Looks("tree_tea").Count);

    /// <summary>Whatever lies about in a season has a scattered picture for every one of its arrangements.</summary>
    [Test]
    public void EveryArrangementOfLitterScatters()
    {
        foreach (string kind in (ReadOnlySpan<string>)["dandelions", "meadow_tuft", "leaf_pile", "snow_drift"])
        {
            art.Looks(kind).Where(look => !art.Has(look + "_scatter")).ShouldBeEmpty(kind);
        }
    }

    /// <summary>The small wild animals come in several colours, each with every frame of the first.</summary>
    [Test]
    public void WildAnimalsComeInSeveralColours()
    {
        foreach ((string animal, int colours) in (ReadOnlySpan<(string, int)>)[("bird", 4), ("squirrel", 3), ("rabbit", 3), ("duck", 3), ("whiteduck", 2), ("frog", 3), ("lizard", 3), ("crab", 3), ("gull", 3), ("parrot", 3), ("deer", 2), ("angelfish", 3), ("seahorse", 3), ("turtle", 2)])
        {
            string[] coats = [.. Enumerable.Range(0, colours).Select(id => art.Coat("wild_" + animal, id))];

            coats.Select(Pixels).Distinct().Count().ShouldBe(colours, animal);
            coats.ShouldAllBe(coat => art.Region(coat).Size == art.Region("wild_" + animal).Size, animal);
            art.Coat("wild_" + animal, colours).ShouldBe("wild_" + animal);
        }
    }

    /// <summary>Seen head on or from behind, the second beat of every farm animal and pet moves a good part of the picture, so that the step reads.</summary>
    [Test]
    public void TheStepReadsFromTheFrontAndBack()
    {
        ICatalog catalog = new Catalog();

        foreach (string beast in catalog.Animals.Keys.Select(animal => "animal_" + animal).Concat(catalog.Pets.Select(pet => "pet_" + pet.Kind)))
        {
            foreach (string pose in (string[])["_down", "_up"])
            {
                using Image sheet = art.Sheet.GetImage().GetRegion((Rect2I)art.Region(beast + pose));
                int wide = sheet.GetWidth() / 2;
                int moved = Enumerable.Range(0, sheet.GetHeight()).Sum(y => Enumerable.Range(0, wide).Count(x => sheet.GetPixel(x, y) != sheet.GetPixel(x + wide, y)));

                moved.ShouldBeGreaterThan(24, beast + pose);
            }
        }
    }

    /// <summary>Smoked fish that share a shape are told apart by far more than a shade.</summary>
    [Test]
    public void SmokedFishLookApart()
    {
        string[] fish = ["carp", "cod", "salmon", "trout", "bass"];

        foreach (string one in fish)
        {
            foreach (string other in fish.Where(other => string.CompareOrdinal(one, other) < 0))
            {
                using Image first = art.Sheet.GetImage().GetRegion((Rect2I)art.Region("item_smoked_" + one));
                using Image second = art.Sheet.GetImage().GetRegion((Rect2I)art.Region("item_smoked_" + other));
                int apart = Enumerable.Range(0, 256).Count(at => Distance(first.GetPixel(at % 16, at / 16), second.GetPixel(at % 16, at / 16)) > 0.2f);

                apart.ShouldBeGreaterThan(40, one + " and " + other);
            }
        }
    }

    private static float Distance(Color one, Color other)
        => new Vector3(one.R - other.R, one.G - other.G, one.B - other.B).Length();

    private string Pixels(string sprite)
    {
        using Image cut = art.Sheet.GetImage().GetRegion((Rect2I)art.Region(sprite));
        return Convert.ToBase64String(cut.GetData());
    }
}
