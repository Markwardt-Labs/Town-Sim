namespace Markwardt.TownSim;

/// <summary>Tests that the harvest crops, wild finds, museum sets, visitors and deeds name things that exist and can be had.</summary>
internal sealed class HarvestContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every new crop grows in a season, sells its seeds somewhere and has a produce item.</summary>
    [Test]
    public void EveryHarvestCropCanBeSownAndSold()
    {
        string[] crops = ["rhubarb", "fava_bean", "spinach", "tomatillo", "basil", "cantaloupe", "horseradish", "celeriac", "fennel_bulb", "black_radish", "salsify", "endive", "vanilla", "cacao"];
        IEnumerable<string> sold = catalog.Villagers.SelectMany(villager => villager.Stock).Concat(catalog.Caravan).Select(stock => stock.Item).Concat(catalog.Visitors.SelectMany(visitor => visitor.Stock).Select(stock => stock.Item));

        foreach (string crop in crops)
        {
            catalog.Crops[crop].Seasons.ShouldNotBeEmpty(crop);
            catalog.Items.ShouldContainKey(crop);
            catalog.Items.ShouldContainKey(crop + "_seeds");
            sold.ShouldContain(crop + "_seeds", crop);
        }

        catalog.Crops["cantaloupe"].Giant.ShouldBeTrue();
    }

    /// <summary>Every item a catalog list names is an item.</summary>
    [Test]
    public void EveryNamedItemExists()
    {
        List<string> named =
        [
            .. catalog.Secrets.SelectMany(secret => new[] { secret.Gives, secret.Item }).OfType<string>(),
            .. catalog.Visitors.SelectMany(visitor => new string[] { visitor.Wants, visitor.Gives }).Concat(catalog.Visitors.SelectMany(visitor => visitor.Stock.Select(stock => stock.Item))),
            .. catalog.Duos.Select(duo => duo.Item),
            .. catalog.CollectionSets.SelectMany(set => set.Items.Append(set.Reward).OfType<string>()),
            .. catalog.Gleanings.Select(gleaning => gleaning.Item),
            .. catalog.FarmTroubles.SelectMany(trouble => trouble.Wards.Where(ward => !ward.StartsWith("pet:", StringComparison.Ordinal))),
            .. catalog.Gatherings.SelectMany(gathering => gathering.Items.Concat(gathering.Returns).Append(gathering.Prize)),
            .. catalog.Fish.Select(fish => fish.Bait).OfType<string>(),
        ];

        named.Where(item => !catalog.Items.ContainsKey(item)).Distinct().ShouldBeEmpty();
    }

    /// <summary>A visitor never sells a thing for less than it fetches back.</summary>
    [Test]
    public void NoVisitorSellsBelowWhatThingsFetch()
        => catalog.Visitors.SelectMany(visitor => visitor.Stock.Select(stock => (visitor.Id, stock)))
            .Where(pair => pair.stock.Price < catalog.Items[pair.stock.Item].Price)
            .Select(pair => $"{pair.Id}: {pair.stock.Item}")
            .ShouldBeEmpty();

    /// <summary>A wild find comes up somewhere on the map in at least one season, and every one is a forage item.</summary>
    [Test]
    public void EveryGleaningHasAPlaceAndASeason()
    {
        catalog.Gleanings.Count.ShouldBeGreaterThanOrEqualTo(24);

        foreach (GleaningInfo gleaning in catalog.Gleanings)
        {
            gleaning.Seasons.ShouldNotBeEmpty(gleaning.Item);
            catalog.Items[gleaning.Item].Kind.ShouldBe(ItemKind.Forage, gleaning.Item);
        }

        catalog.Gleanings.Select(gleaning => gleaning.Item).Distinct().Count().ShouldBeGreaterThanOrEqualTo(24);
    }

    /// <summary>Every museum set pays something and asks only for things that can be donated.</summary>
    [Test]
    public void EveryMuseumSetCanBeCompleted()
    {
        catalog.CollectionSets.Count.ShouldBeGreaterThanOrEqualTo(9);

        foreach (CollectionSet set in catalog.CollectionSets)
        {
            set.Items.Count.ShouldBeGreaterThanOrEqualTo(3, set.Id);
            set.Items.ShouldAllBe(item => catalog.Collectibles.Contains(item), set.Id);
        }
    }

    /// <summary>Every visitor calls on some day, and their weekday never meets the merchant's.</summary>
    [Test]
    public void EveryVisitorCallsOnSomeDay()
    {
        catalog.Visitors.Count.ShouldBeGreaterThanOrEqualTo(10);
        HashSet<string> seen = [.. Enumerable.Range(1, 560).Select(day => catalog.Visitor(day)?.Id).OfType<string>()];

        catalog.Visitors.Where(visitor => !seen.Contains(visitor.Id)).ShouldBeEmpty();
        catalog.Visitors.ShouldAllBe(visitor => visitor.Weekdays.All(weekday => weekday != 5 && weekday != 6));
    }

    /// <summary>The pair of deeds covers the eight ways to work together, each with an achievement.</summary>
    [Test]
    public void EveryDeedHasAnAchievement()
    {
        catalog.Duos.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.Duos.Where(duo => !catalog.Achievements.Any(goal => goal.Total == "duo_" + duo.Id)).ShouldBeEmpty();
    }

    /// <summary>The honors each name an achievement that exists, and the new missions count something that happens.</summary>
    [Test]
    public void HonorsAndMissionsPointAtRealGoals()
    {
        catalog.Perks.Where(perk => perk.Honor is not null && catalog.Achievements.All(goal => goal.Id != perk.Honor)).ShouldBeEmpty();
        catalog.Perks.Where(perk => perk.Id is "wardkeeper" or "legendlure" or "wildlarder").Count().ShouldBe(3);
        catalog.Missions.Where(mission => mission.Counter is "gleaned_kinds" or "troubles_turned" or "baits_used" or "secrets" or "visitor_gifts" or "duos" or "sets").Count().ShouldBeGreaterThanOrEqualTo(6);
    }

    /// <summary>Every farm trouble has a ward that can be had and a season it comes in.</summary>
    [Test]
    public void EveryFarmTroubleCanBeWardedOff()
    {
        catalog.FarmTroubles.Count.ShouldBeGreaterThanOrEqualTo(6);
        catalog.FarmTroubles.ShouldAllBe(trouble => trouble.Seasons.Count > 0 && trouble.Wards.Count > 0);
        catalog.Temperaments.Count.ShouldBeGreaterThanOrEqualTo(8);
    }

    /// <summary>The new gatherings land on days of their season, each has words for its neighbors, and a planner activity before it.</summary>
    [Test]
    public void EveryGatheringIsPlanned()
    {
        foreach (Season season in Enum.GetValues<Season>())
        {
            foreach ((int day, string name) in season.MoreGatherings)
            {
                GatheringInfo gathering = catalog.Gathering(name)!;
                gathering.ShouldNotBeNull(name);
                gathering.Words.Count.ShouldBeGreaterThanOrEqualTo(5, name);
                season.FestivalOn(day).ShouldBe(name);
                catalog.Activities.Where(activity => activity.Days.Contains(day - 1) && activity.Seasons.Contains(season)).ShouldNotBeEmpty(name);
            }
        }
    }
}
