namespace Markwardt.TownSim;

/// <summary>Tests of the pictures of what is busy or never quite still, and of the tails of the reef fish.</summary>
internal sealed class ArtAtWorkTests(Node testScene) : TestClass(testScene)
{
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Every machine at work, and every hearth, water and hanging, has three pictures of one size with its resting one, none like another.</summary>
    [Test]
    public void WhatIsBusyHasThreePicturesOfItsOwn()
    {
        foreach (string sprite in (ReadOnlySpan<string>)["keg", "preserves_jar", "cheese_press", "mayo_maker", "loom", "seed_maker", "kiln", "sawmill", "fish_smoker", "oil_press", "mill", "cask", "recycling_machine", "potters_wheel", "dye_vat", "steam_cooker", "worm_bin", "compost_bin", "bee_house", "flower_press", "aether_condenser", "salvage_sorter", "drying_rack_full", "fish_pond", "gem_nursery_ruby", "tapper", "mushroom_log", "crab_pot", "bird_house", "cauldron_brewing", "furnace", "fountain", "wind_chime", "banner", "grandfather_clock"])
        {
            string[] turns = [sprite + "_work0", sprite + "_work1", sprite + "_work2"];

            turns.ShouldAllBe(turn => art.Region(turn).Size == art.Region(sprite).Size, sprite);
            turns.Select(Pixels).Distinct().Count().ShouldBe(3, sprite);
        }
    }

    /// <summary>The tail of a reef fish moves a good part of itself between its two strokes.</summary>
    [Test]
    public void ReefFishBeatTheirTails()
    {
        foreach (string fish in (ReadOnlySpan<string>)["wild_angelfish", "wild_angelfish~1", "wild_angelfish~2", "wild_bluetang"])
        {
            using Image sheet = art.Sheet.GetImage().GetRegion((Rect2I)art.Region(fish));
            int wide = sheet.GetWidth() / 2;
            int moved = Enumerable.Range(0, sheet.GetHeight()).Sum(y => Enumerable.Range(wide / 2, wide / 2).Count(x => sheet.GetPixel(x, y) != sheet.GetPixel(x + wide, y)));

            moved.ShouldBeGreaterThan(12, fish);
        }
    }

    private string Pixels(string sprite)
    {
        using Image picture = art.Sheet.GetImage().GetRegion((Rect2I)art.Region(sprite));
        return Convert.ToBase64String(picture.GetData());
    }
}
