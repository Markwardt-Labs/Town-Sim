namespace Markwardt.TownSim;

/// <summary>Tests of the new fish: where and when each bites, the baits that call them and the legends.</summary>
internal sealed class WatersContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell water = TestAt.Of("settlement", 38, 41);
    private readonly Catalog catalog = new();

    /// <summary>At least twenty fish bite only at set hours, in set weather or on a bait, and each has some moment it can be had.</summary>
    [Test]
    public void EveryNewFishCanBeHadInSomeWindow()
    {
        List<FishInfo> timed = [.. catalog.Fish.Where(fish => fish.Hours.Count > 0 || fish.Weathers.Count > 0 || fish.Bait is not null)];
        timed.Count.ShouldBeGreaterThanOrEqualTo(20);

        foreach (FishInfo fish in timed)
        {
            fish.Seasons.ShouldNotBeEmpty(fish.Id);
            fish.Waters.ShouldNotBeEmpty(fish.Id);
            fish.Hours.Where(window => window.Begins >= window.Ends).ShouldBeEmpty(fish.Id);

            if (fish.Bait is { } bait)
            {
                catalog.Items[bait].IsSupply.ShouldBeTrue(bait);
                catalog.Villagers.SelectMany(villager => villager.Stock).Concat(catalog.Visitors.SelectMany(visitor => visitor.Stock)).Select(stock => stock.Item).Concat(catalog.Recipes.Select(recipe => recipe.Output)).ShouldContain(bait, fish.Id);
            }
        }
    }

    /// <summary>Each legend has a story that is told when it is first landed.</summary>
    [Test]
    public void EveryLegendHasItsStory()
    {
        List<FishInfo> legends = [.. catalog.Fish.Where(fish => fish.Id is "glass_sturgeon" or "bog_king" or "silver_marlin" or "snow_ghost")];
        legends.Count.ShouldBe(4);
        legends.Where(fish => !fish.Legendary).ShouldBeEmpty();
        legends.Where(fish => !catalog.Chronicle.Any(page => page.Id == "legend_" + fish.Id)).ShouldBeEmpty();
    }

    /// <summary>A fish that wants rain is caught in rain and never in sun, and its hours show in the angler's journal text.</summary>
    [Test]
    public void ARainFishBitesOnlyInRain()
    {
        FishInfo rain = catalog.Fish.First(fish => fish.Id == "rain_bass");
        rain.Conditions(catalog).ShouldContain("rain");

        TestGame game = new();
        game.Clear(game.Farm, TestAt.Of("settlement", 34, 41), 2);
        game.Stand(game.Player, TestAt.Of("settlement", 35, 41));
        game.Hold(game.Player, "rod");
        game.World.Day = 5;
        game.World.Season.ShouldBe(Season.Spring);
        game.World.Weather = Weather.Sunny;
        HashSet<string> sunny = Cast(game, 12);
        game.World.Weather = Weather.Rain;
        HashSet<string> rainy = Cast(game, 12);

        sunny.ShouldNotContain("rain_bass");
        rainy.ShouldContain("rain_bass");
    }

    private HashSet<string> Cast(TestGame game, int casts)
    {
        HashSet<string> seen = [];
        PlayerState player = game.Player;

        for (int cast = 0; cast < casts; cast++)
        {
            game.Send(player, CommandKind.Use, water);

            for (int step = 0; step < 100 && player.Activity == PlayerActivity.Casting; step++)
            {
                game.Run(0.1f);
            }

            if (player.Hooked is { } hooked)
            {
                seen.Add(hooked);
            }

            game.Send(player, CommandKind.FishDone, number: 0);
            game.Run(1);
        }

        return seen;
    }
}
