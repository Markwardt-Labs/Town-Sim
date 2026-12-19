namespace Markwardt.TownSim;

/// <summary>Tests that the small lists which give the valley its variety are deep enough, hold no repeated words and name only things that exist.</summary>
internal sealed class FlavorVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>What turns up on a line, what a ship leaves and what lies at a rainbow's foot is varied, real and worth next to nothing where it is meant to be.</summary>
    [Test]
    public void FindsAreVariedAndReal()
    {
        catalog.Junk.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.ShipGifts.Count.ShouldBeGreaterThanOrEqualTo(7);
        catalog.RainbowFinds.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.Junk.ShouldAllBe(junk => catalog.Items.ContainsKey(junk));
        catalog.RainbowFinds.ShouldAllBe(find => catalog.Items.ContainsKey(find));
        catalog.ShipGifts.ShouldAllBe(gift => catalog.Items[gift.Item].Price <= 1 && gift.Count > 0);
        catalog.Junk.Distinct().Count().ShouldBe(catalog.Junk.Count);
        catalog.ShipGifts.Select(gift => gift.Item).Distinct().Count().ShouldBe(catalog.ShipGifts.Count);

        foreach (string junk in catalog.Junk)
        {
            catalog.Machines.Count(recipe => recipe.Machine == "recycling_machine" && recipe.Input == junk).ShouldBeGreaterThanOrEqualTo(2, junk);
        }
    }

    /// <summary>Every kind of weather that is remarked on has several remarks, and no line is said twice anywhere.</summary>
    [Test]
    public void TheWeatherHasPlentyToSay()
    {
        foreach (Weather weather in new[] { Weather.Rain, Weather.Storm, Weather.Snow })
        {
            catalog.WeatherLines.Count(line => line.Weather == weather).ShouldBeGreaterThanOrEqualTo(5, weather.ToString());
        }

        catalog.WeatherLines.Select(line => line.Text).Distinct().Count().ShouldBe(catalog.WeatherLines.Count);
        catalog.LanternLines.Count.ShouldBeGreaterThanOrEqualTo(20);
        catalog.LanternLines.Distinct().Count().ShouldBe(catalog.LanternLines.Count);
        catalog.HeldLines.Select(line => line.Text).Distinct().Count().ShouldBe(catalog.HeldLines.Count);

        foreach (string sort in new[] { "bloom", "fish", "bug", "gem", "food", "rod", "hat", "painting" })
        {
            catalog.HeldLines.Count(line => line.Sort == sort).ShouldBeGreaterThanOrEqualTo(4, sort);
        }
    }

    /// <summary>The sea and the founders have more to say, the last note stays last and every present is real.</summary>
    [Test]
    public void BottlesAndPagesAreMany()
    {
        catalog.Bottles.Count.ShouldBeGreaterThanOrEqualTo(30);
        catalog.Pages.Count.ShouldBeGreaterThanOrEqualTo(16);
        catalog.Bottles.Select(note => note.Text).Distinct().Count().ShouldBe(catalog.Bottles.Count);
        catalog.Pages.Distinct().Count().ShouldBe(catalog.Pages.Count);
        catalog.Bottles.Where(note => note.Gift is not null).ShouldAllBe(note => catalog.Items.ContainsKey(note.Gift!));
        catalog.Bottles[^1].Text.ShouldStartWith("If you have read all of ours");
        catalog.Pages[^1].ShouldStartWith("I am the last");
    }

    /// <summary>More neighbors hide, enter the cup and more kinds of traveler sit down to supper, each of them a real villager and with words of their own.</summary>
    [Test]
    public void MoreFolkTakePart()
    {
        catalog.Hiders.Count.ShouldBeGreaterThanOrEqualTo(13);
        catalog.Anglers.Count.ShouldBeGreaterThanOrEqualTo(14);
        catalog.SupperGuests.Count.ShouldBeGreaterThanOrEqualTo(10);
        catalog.Hiders.ShouldAllBe(hider => catalog.Villager(hider.Villager) != null && hider.Presents.Count > 0 && hider.Presents.All(catalog.Items.ContainsKey));
        catalog.Hiders.Select(hider => hider.Villager).Distinct().Count().ShouldBe(catalog.Hiders.Count);
        catalog.Hiders.SelectMany(hider => new[] { hider.Invite, hider.Start, hider.Found, hider.Unfound }).Distinct().Count().ShouldBe(catalog.Hiders.Count * 4);
        catalog.Anglers.ShouldAllBe(angler => catalog.Villager(angler.Villager) != null && angler.Points.Count == 4);
        catalog.Anglers.Select(angler => angler.Villager).Distinct().Count().ShouldBe(catalog.Anglers.Count);
        catalog.SupperGuests.Select(guest => guest.Name).Distinct().Count().ShouldBe(catalog.SupperGuests.Count);
    }

    /// <summary>The sky and the florist's book have more shapes, each season has several figures of stars and every arrangement can be made from real flowers.</summary>
    [Test]
    public void SkyAndVasesHaveMoreShapes()
    {
        catalog.Daydreams.Count(shape => !shape.Stars).ShouldBeGreaterThanOrEqualTo(18);

        foreach (Season season in Enum.GetValues<Season>())
        {
            catalog.Daydreams.Count(shape => shape.Season == season).ShouldBeGreaterThanOrEqualTo(4, season.ToString());
        }

        catalog.Daydreams.Select(shape => shape.Id).Distinct().Count().ShouldBe(catalog.Daydreams.Count);
        catalog.Daydreams.Select(shape => shape.Line).Distinct().Count().ShouldBe(catalog.Daydreams.Count);
        catalog.Arrangements.Count.ShouldBeGreaterThanOrEqualTo(18);
        catalog.Arrangements.Select(arrangement => arrangement.Id).Distinct().Count().ShouldBe(catalog.Arrangements.Count);
        catalog.Arrangements.Select(arrangement => arrangement.Name).Distinct().Count().ShouldBe(catalog.Arrangements.Count);
        catalog.Arrangements.SelectMany(arrangement => arrangement.Stems.Concat(arrangement.Among)).ShouldAllBe(stem => catalog.Blooms.ContainsKey(stem));
    }

    /// <summary>Every water and season has fish, every fish of the new lot is real, takes the same shape of a catch as the rest and has its smoked and roe forms.</summary>
    [Test]
    public void EveryWaterAndSeasonHasFish()
    {
        string[] added = ["wreck_grouper", "mudskipper", "cinder_carp", "floe_sprat", "lanternfish", "lode_minnow", "frost_dace"];

        foreach (string id in added)
        {
            catalog.Fish.ShouldContain(fish => fish.Id == id, id);
            catalog.Items.ContainsKey(id).ShouldBeTrue(id);
            catalog.Items.ContainsKey("smoked_" + id).ShouldBeTrue(id);
            catalog.Items.ContainsKey("roe_" + id).ShouldBeTrue(id);
        }

        catalog.Fish[^1].Id.ShouldBe("old_boot");
        catalog.Fish.Select(fish => fish.Id).Distinct().Count().ShouldBe(catalog.Fish.Count);

        foreach (string water in catalog.Fish.SelectMany(fish => fish.Waters).Where(water => water != "sky").Distinct())
        {
            foreach (Season season in Enum.GetValues<Season>())
            {
                catalog.Fish.Count(fish => fish.Id != "old_boot" && fish.Waters.Contains(water) && fish.Seasons.Contains(season)).ShouldBeGreaterThanOrEqualTo(1, $"{water} in {season}");
            }
        }
    }

    /// <summary>The words added to the catalog hold no long dash.</summary>
    [Test]
    public void NoWordIsPaddedWithDashes()
    {
        IEnumerable<string> words = catalog.WeatherLines.Select(line => line.Text)
            .Concat(catalog.LanternLines).Concat(catalog.HeldLines.Select(line => line.Text)).Concat(catalog.Bottles.Select(note => note.Text)).Concat(catalog.Pages)
            .Concat(catalog.Hiders.SelectMany(hider => new[] { hider.Invite, hider.Start, hider.Found, hider.Unfound }))
            .Concat(catalog.Arrangements.Select(arrangement => arrangement.Hint)).Concat(catalog.Daydreams.Select(shape => shape.Line));

        words.ShouldAllBe(text => !text.Contains('\u2014') && text.Trim() == text && text.Length > 0);
    }
}
