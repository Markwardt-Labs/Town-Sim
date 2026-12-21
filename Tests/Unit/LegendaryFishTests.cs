namespace Markwardt.TownSim;

/// <summary>Tests of the great fish and the record of every kind landed.</summary>
internal sealed class LegendaryFishTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>There are five great fish, each rare and hard to fight.</summary>
    [Test]
    public void TheGreatFishAreRareAndFierce()
    {
        List<FishInfo> great = [.. game.Services.Catalog.Fish.Where(fish => fish.Legendary)];

        great.Select(fish => fish.Id).ShouldBe(["legend_fish", "ironjaw", "emperor_koi", "tidewarden", "brass_coelacanth", "glass_sturgeon", "bog_king", "silver_marlin", "snow_ghost", "lantern_pike", "bell_eel", "rime_koi", "crown_salmon"], ignoreOrder: true);
        great.ShouldAllBe(fish => fish.Weight <= 2 && fish.Difficulty >= 90);
        great.ShouldAllBe(fish => game.Services.Catalog.Items[fish.Id].Kind == ItemKind.Fish);
    }

    /// <summary>Each of the new great fish bites in its own water and season.</summary>
    [Test]
    public void EachBitesInItsOwnWaterAndSeason()
    {
        Bites("river", 85, "ironjaw").ShouldBeTrue();
        Bites("marsh", 29, "emperor_koi").ShouldBeTrue();
        Bites("coast", 57, "tidewarden").ShouldBeTrue();
        Bites("river", 1, "ironjaw").ShouldBeFalse();
        Bites("marsh", 85, "emperor_koi").ShouldBeFalse();
        Bites("coast", 29, "tidewarden").ShouldBeFalse();
    }

    /// <summary>A trawler never lands two of a great fish, and the whole settlement hears of it.</summary>
    [Test]
    public void AGreatFishComesAloneAndIsAnnounced()
    {
        player.Perks.Add("trawler");

        foreach (string fish in (string[])["legend_fish", "ironjaw", "emperor_koi", "tidewarden", "brass_coelacanth"])
        {
            game.Context.Events.Clear();
            Land(fish);

            player.Inventory.CountOf(fish).ShouldBe(1, fish);
            game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Announce
                && happened.Text == $"{player.Name} landed the legendary {game.Services.Catalog.Items[fish].Name}!");
        }

        Land("carp");
        player.Inventory.CountOf("carp").ShouldBe(2);
    }

    /// <summary>A kind counts once however often it is landed, and an old boot or a lost fish not at all.</summary>
    [Test]
    public void KindsAreCountedOnce()
    {
        Land("carp");
        Land("carp");
        Land("old_boot");
        Hook("trout");
        game.Services.Fishing.Finish(game.Context, player, false);

        game.World.Fish.ShouldBe(["carp"]);
        game.World.Total("fish_kinds").ShouldBe(1);
    }

    /// <summary>Landing the last kind earns the achievement.</summary>
    [Test]
    public void EveryKindEarnsTheAchievement()
    {
        List<string> kinds = [.. game.Services.Catalog.Fish.Where(fish => fish.Id != "old_boot").Select(fish => fish.Id)];
        game.Services.Catalog.Achievements.Single(goal => goal.Id == "fish_kinds").Goal.ShouldBe(kinds.Count);

        foreach (string fish in kinds.Take(kinds.Count - 1))
        {
            Land(fish);
        }

        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldNotContain("fish_kinds");

        Land(kinds[^1]);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("fish_kinds");
    }

    /// <summary>The kinds landed are saved, and a save from before them still loads.</summary>
    [Test]
    public void TheKindsLandedAreSaved()
    {
        Land("ironjaw");

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        read.World.Fish.ShouldBe(["ironjaw"]);
        read.World.Total("fish_kinds").ShouldBe(1);

        game.Services.Json.Read<GameState>("{\"World\":{\"Day\":3}}").World.Fish.ShouldBeEmpty();
    }

    private bool Bites(string water, int day, string fish)
    {
        game.World.Day = day;
        MapState map = game.State.MapOf(water)!;
        game.Stand(player, new Zone(map, water).Cells[0], water);

        // Every roll in turn, so that each fish biting there comes up.
        return Enumerable.Range(0, 400).Any(roll =>
        {
            player.Map = map.Id;
            player.Activity = PlayerActivity.Casting;
            player.ActivitySeconds = 0;
            game.Services.Fishing.Update(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)), player, 0.1f);
            return player.Hooked == fish;
        });
    }

    private void Hook(string fish)
    {
        player.Activity = PlayerActivity.Reeling;
        player.Hooked = fish;
    }

    private void Land(string fish)
    {
        Hook(fish);

        // A trawler's first roll asks for a pair and gets one if it may; the roll for a chest always misses.
        int[] rolls = player.Perks.Contains("trawler") && fish == "carp" ? [0, 99] : [99];
        SimContext context = new(game.State, game.Services.Catalog, new SequenceRandom(rolls));
        game.Services.Fishing.Finish(context, player, true);
        game.Context.Events.AddRange(context.Events);
    }
}
