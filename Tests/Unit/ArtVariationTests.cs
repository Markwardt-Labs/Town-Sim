namespace Markwardt.TownSim;

/// <summary>Tests of the further shapes and colours that keep repeated things from all looking alike.</summary>
internal sealed class ArtVariationTests(Node testScene) : TestClass(testScene)
{
    private IArt art = null!;
    private Image? atlas;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Stumps, saplings, ore rocks, jars, tall grass and the rest of the scenery come in several shapes of one size, no two the same.</summary>
    [Test]
    public void SceneryComesInSeveralShapes()
    {
        foreach (string sprite in (ReadOnlySpan<string>)["stump", "sapling", "sapling_snow", "fruit_sapling", "fruit_sapling_snow", "urn", "tall_grass", "tall_grass_summer", "tall_grass_fall", "tall_grass_winter", "bush_tea", "tree_tea", "banana_plant", "bamboo", "basalt_columns", "fumarole", "coral_red", "coral_gold", "coral_fan", "desert_bones", "dandelions", "meadow_tuft", "leaf_pile", "snow_drift", "fairy_ring", "ore_copper", "ore_iron", "ore_gold", "ore_crystal", "ore_frost", "ore_obsidian", "ore_opal", "ore_lodestone", "ore_moonstone", "ore_sulphur", "ore_saltcrust", "cactus", "cactus_barrel", "cactus_pear", "reef_rock", "giant_clam", "sea_stack"])
        {
            IReadOnlyList<string> looks = art.Looks(sprite);

            looks.Count.ShouldBeGreaterThanOrEqualTo(3, sprite);
            looks.ShouldAllBe(look => art.Region(look).Size == art.Region(sprite).Size, sprite);
            looks.Select(Pixels).Distinct().Count().ShouldBe(looks.Count, sprite);
        }
    }

    /// <summary>What moves through several pictures, and what is laid about in several cuts, has each at one size and no two the same.</summary>
    [Test]
    public void EffectsFlamesViewsAndFloorsHaveDistinctPictures()
    {
        foreach (string[] set in (string[][])[
            ["fx_hit", "fx_hit_1", "fx_hit_2"], ["fx_slash", "fx_slash_1", "fx_slash_2"], ["fx_blast", "fx_blast_1", "fx_blast_2"],
            ["fx_poof", "fx_poof_1", "fx_poof_2", "fx_poof_3"], ["fx_levelup", "fx_levelup_1", "fx_levelup_2", "fx_levelup_3"],
            ["decor_sconce", "decor_sconce_1", "decor_sconce_2"],
            ["window_morning", "window_evening", "window_evening_1", "window_rain", "window_rain_1", "window_snow", "window_snow_1"],
            ["decor_straw_0", "decor_straw_1", "decor_straw_2", "decor_straw_3", "decor_straw_4", "decor_straw_5"],
            ["barrow_floor0", "barrow_floor1", "barrow_floor2", "barrow_floor3", "barrow_floor4", "barrow_floor5"],
            ["sand", "sand1", "sand2", "sand3"], ["path", "path1", "path2", "path3"],
            ["rainbow_end", "rainbow_end_1", "rainbow_end_2", "rainbow_end_3"], ["rainbow_end_topaz", "rainbow_end_topaz_1", "rainbow_end_topaz_2", "rainbow_end_topaz_3"], ["rainbow_end_bouquet", "rainbow_end_bouquet_1", "rainbow_end_bouquet_2", "rainbow_end_bouquet_3"],
            ["rainbow_end", "rainbow_end_topaz", "rainbow_end_amethyst", "rainbow_end_emerald", "rainbow_end_ruby", "rainbow_end_bouquet"],
            ["snow0", "snow1", "snow2", "snow3"], ["signpost", "signpost_1", "signpost_2", "signpost_3"], ["obstacle_skiff", "obstacle_skiff_1", "obstacle_skiff_2"],
            ["fx_lava_bubble", "fx_lava_bubble_1", "fx_lava_bubble_2", "fx_lava_bubble_3"], ["lava0", "lava1", "lava2", "lava3", "lava4", "lava5"],
            ["chasm", "chasm1", "chasm2", "chasm3"], ["snow_dirt", "snow_dirt1", "snow_dirt2", "snow_dirt3"], ["ice0", "ice1", "ice2", "ice3"],
            ["decor_seabed0", "decor_seabed1", "decor_seabed2", "decor_seabed3", "decor_seabed4", "decor_seabed5"],
            ["decor_brine0", "decor_brine1", "decor_brine2", "decor_brine3", "decor_brine4"], ["decor_ash0", "decor_ash1", "decor_ash2", "decor_ash3", "decor_ash4"],
            ["decor_fringe_w0", "decor_fringe_w1", "decor_fringe_w2", "decor_fringe_e0", "decor_fringe_e1", "decor_fringe_e2"],
            ["decor_fringe_n0", "decor_fringe_n1", "decor_fringe_n2", "decor_fringe_s0", "decor_fringe_s1", "decor_fringe_s2"],
            ["fairy_ring", "fairy_ring_1", "fairy_ring_2"], ["fairy_ring_v1", "fairy_ring_v1_1", "fairy_ring_v1_2"], ["fairy_ring_v2", "fairy_ring_v2_1", "fairy_ring_v2_2"]])
        {
            set.ShouldAllBe(sprite => art.Has(sprite) && art.Region(sprite).Size == art.Region(set[0]).Size, set[0]);
            set.Select(Pixels).Distinct().Count().ShouldBe(set.Length, set[0]);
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
        foreach ((string animal, int colours) in (ReadOnlySpan<(string, int)>)[("bird", 4), ("squirrel", 3), ("rabbit", 3), ("duck", 3), ("whiteduck", 2), ("frog", 3), ("lizard", 3), ("crab", 3), ("gull", 3), ("parrot", 3), ("deer", 2), ("angelfish", 3), ("seahorse", 3), ("turtle", 2), ("swan", 2), ("heron", 2), ("hedgehog", 2), ("goat", 3), ("raccoon", 2), ("seal", 3), ("penguin", 2), ("otter", 2)])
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

    /// <summary>Seen from the side, the second beat of a walking beast lifts a foot off the ground.</summary>
    [Test]
    public void TheStepReadsFromTheSide()
    {
        foreach (string beast in (ReadOnlySpan<string>)["animal_chicken", "animal_duck", "animal_quail", "animal_goose", "animal_cow", "animal_sheep", "animal_goat", "animal_pig", "animal_alpaca", "animal_yak", "pet_dog", "pet_cat", "pet_turtle", "animal_turkey", "pet_hedgehog"])
        {
            using Image sheet = Cut(beast);
            int wide = sheet.GetWidth() / 2;
            int Footing(int left) => Enumerable.Range(left, wide).Count(x => sheet.GetPixel(x, sheet.GetHeight() - 1).A > 0);

            Footing(wide).ShouldBeLessThan(Footing(0), beast);
        }
    }

    /// <summary>Every farm animal and pet, in every coat, has a blink and a stir for standing about, from the side and head on.</summary>
    [Test]
    public void StandingBeastsHaveABlinkAndAStir()
    {
        ICatalog catalog = new Catalog();

        foreach (string beast in catalog.Animals.Keys.Select(animal => "animal_" + animal).Concat(catalog.Pets.Select(pet => "pet_" + pet.Kind)))
        {
            foreach (string name in Enumerable.Range(0, 5).SelectMany(id => ((string[])["", "_down"]).Select(pose => art.Coat(beast, id) + pose)))
            {
                art.Region(name + "_idle").Size.ShouldBe(art.Region(name).Size, name);
                using Image walking = Cut(name);
                using Image idle = Cut(name + "_idle");
                int wide = idle.GetWidth() / 2;

                foreach (int frame in (ReadOnlySpan<int>)[0, 1])
                {
                    Enumerable.Range(0, idle.GetHeight()).Sum(y => Enumerable.Range(0, wide).Count(x => idle.GetPixel((frame * wide) + x, y) != walking.GetPixel(x, y))).ShouldBeGreaterThan(0, $"{name} {frame}");
                }
            }
        }
    }

    /// <summary>The monsters met in numbers come in several colours, each with both beats.</summary>
    [Test]
    public void MonstersComeInSeveralColours()
    {
        foreach ((string monster, int colours) in (ReadOnlySpan<(string, int)>)[("bat", 3), ("spider", 3), ("sporeling", 3), ("crab", 3), ("boar", 3), ("toad", 2), ("serpent", 2), ("scorpion", 2), ("frost_wolf", 2), ("jellyfish", 2)])
        {
            string[] coats = [.. Enumerable.Range(0, colours).Select(id => art.Coat("enemy_" + monster, id))];

            coats.Select(Pixels).Distinct().Count().ShouldBe(colours, monster);
            coats.ShouldAllBe(coat => art.Region(coat).Size == art.Region("enemy_" + monster).Size, monster);
            art.Coat("enemy_" + monster, colours).ShouldBe("enemy_" + monster);
        }
    }

    /// <summary>No monster's two beats are nearly the same picture.</summary>
    [Test]
    public void EveryMonsterMoves()
    {
        foreach (string monster in new Catalog().Enemies.Keys.Where(monster => monster != "wisp"))
        {
            using Image sheet = Cut("enemy_" + monster);
            int wide = sheet.GetWidth() / 2;
            int moved = Enumerable.Range(0, sheet.GetHeight()).Sum(y => Enumerable.Range(0, wide).Count(x => sheet.GetPixel(x, y) != sheet.GetPixel(x + wide, y)));

            moved.ShouldBeGreaterThan(40, monster);
        }
    }

    /// <summary>Orchard trees have three shapes of crown, the same number in every season and for every fruit, so that a tree keeps its shape.</summary>
    [Test]
    public void OrchardTreesComeInThreeShapes()
    {
        IEnumerable<string> trees = new Catalog().Fruits.Keys.Where(fruit => fruit != "tea").Select(fruit => "tree_" + fruit);

        foreach (string tree in trees.Concat(["tree_fruit", "tree_fruit_spring", "tree_fruit_winter"]))
        {
            IReadOnlyList<string> looks = art.Looks(tree);

            looks.Count.ShouldBe(3, tree);
            looks.Select(Pixels).Distinct().Count().ShouldBe(3, tree);
            looks.ShouldAllBe(look => art.Region(look).Size == art.Region(tree).Size, tree);
        }
    }

    /// <summary>A wood of one kind of tree is not one tree over and over: every two of its looks differ plainly in outline, in every season.</summary>
    [Test]
    public void WildTreesDifferInShape()
    {
        foreach (string tree in (ReadOnlySpan<string>)["tree_oak", "tree_oak_fall", "tree_oak_winter", "tree_pine", "tree_snow", "tree_fir", "tree_fir_snow", "tree_willow", "tree_willow_fall", "tree_willow_snow", "tree_palm"])
        {
            IReadOnlyList<string> looks = art.Looks(tree);
            looks.Count.ShouldBe(8, tree);
            List<HashSet<int>> outlines = [.. looks.Select(Outline)];

            for (int first = 0; first < outlines.Count; first++)
            {
                for (int second = first + 1; second < outlines.Count; second++)
                {
                    int apart = outlines[first].Count(pixel => !outlines[second].Contains(pixel)) + outlines[second].Count(pixel => !outlines[first].Contains(pixel));
                    int either = outlines[first].Union(outlines[second]).Count();
                    (apart * 100 / either).ShouldBeGreaterThanOrEqualTo(12, $"{looks[first]} and {looks[second]}");
                }
            }
        }
    }

    /// <summary>The worm, the clam, the flag and the tiki each have a second picture to stir with.</summary>
    [Test]
    public void SmallThingsStir()
    {
        foreach (string thing in (ReadOnlySpan<string>)["dig_spot", "giant_clam", "giant_clam_v1", "giant_clam_v2", "race_flag", "tiki"])
        {
            art.Region(thing + "_1").Size.ShouldBe(art.Region(thing).Size, thing);
            Pixels(thing + "_1").ShouldNotBe(Pixels(thing), thing);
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

    private Image Cut(string sprite)
        // The whole sheet is read back once, since reading it anew for every cut is slow.
        => (atlas ??= art.Sheet.GetImage()).GetRegion((Rect2I)art.Region(sprite));

    // The pixels of a picture that are solid, its cast shade left out.
    private HashSet<int> Outline(string sprite)
    {
        using Image cut = Cut(sprite);
        return [.. Enumerable.Range(0, cut.GetWidth() * cut.GetHeight()).Where(at => cut.GetPixel(at % cut.GetWidth(), at / cut.GetWidth()).A > 0.9f)];
    }

    private string Pixels(string sprite)
    {
        using Image cut = art.Sheet.GetImage().GetRegion((Rect2I)art.Region(sprite));
        return Convert.ToBase64String(cut.GetData());
    }
}
