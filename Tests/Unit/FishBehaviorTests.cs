namespace Markwardt.TownSim;

/// <summary>Tests of how fish fight on the line and of the rods that handle them.</summary>
internal sealed class FishBehaviorTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every way of fighting keeps the fish and the bar on the line, and a steady follower lands it.</summary>
    [Test]
    public void EveryBehaviorCanBeLanded()
    {
        foreach (FishBehavior behavior in Enum.GetValues<FishBehavior>())
        {
            FishingGame game = new(30, 5, behavior: behavior);
            float last = game.Bar;

            for (int frame = 0; frame < 6000 && game.Landed is null; frame++)
            {
                float speed = (game.Bar - last) * 60;
                last = game.Bar;
                game.Step(1f / 60, game.Bar + (game.BarSize / 2) + (speed * 0.25f) < game.Fish);
                game.Bar.ShouldBeInRange(0, 1 - game.BarSize);
                game.Fish.ShouldBeInRange(0, 1);
            }

            game.Landed.ShouldBe(true, behavior.ToString());
        }
    }

    /// <summary>The ways of fighting move differently: the paths they take over the same time are not the same.</summary>
    [Test]
    public void TheBehaviorsMoveDifferently()
    {
        List<string> paths = [];

        foreach (FishBehavior behavior in Enum.GetValues<FishBehavior>())
        {
            FishingGame game = new(40, 9, behavior: behavior);
            List<int> track = [];

            for (int frame = 0; frame < 600; frame++)
            {
                game.Step(1f / 60, frame % 90 < 45);
                track.Add((int)(game.Fish * 50));
            }

            paths.Add(string.Join(',', track));
        }

        paths.Distinct().Count().ShouldBe(paths.Count);
    }

    /// <summary>A wider bar from a better rod or tackle is easier to keep on the fish.</summary>
    [Test]
    public void ABetterRodHasAWiderBar()
    {
        new FishingGame(30, 1, barBonus: 0.25f).BarSize.ShouldBeGreaterThan(new FishingGame(30, 1).BarSize);
    }

    /// <summary>At least six ways of fighting are given to fish by the catalog, and every fish has one.</summary>
    [Test]
    public void FishAreGivenTheirWays()
    {
        catalog.Fish.Where(fish => fish.Behavior != FishBehavior.Steady).Select(fish => fish.Behavior).Distinct().Count().ShouldBeGreaterThanOrEqualTo(6);
        catalog.Fish.Count(fish => fish.Behavior != FishBehavior.Steady).ShouldBeGreaterThan(catalog.Fish.Count / 2);
    }

    /// <summary>There are three rods beyond the old four, each handling its own way and holding more bait than the one before.</summary>
    [Test]
    public void RodsReachHigherTiers()
    {
        catalog.Rods.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.Rods.ShouldAllBe(rod => catalog.Items.ContainsKey(rod.Item));
        catalog.Rods.Skip(5).Select(rod => (rod.Bar, rod.Lift, rod.Capacity)).Distinct().Count().ShouldBe(3);
        catalog.RodOf("rod_7").Capacity.ShouldBeGreaterThan(catalog.RodOf("rod_5").Capacity);
        catalog.RodOf("hoe").Ease.ShouldBe(0);
    }

    /// <summary>The Anglers' Cup takes its name from the fish it favors, and a fish that fights that way scores double.</summary>
    [Test]
    public void TheCupFavorsAWayOfFighting()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.World.CupDay = game.World.Day;
        game.World.CupJudged = false;
        FishInfo spring = catalog.Fish.First(fish => fish.Behavior == FishBehavior.Darting);
        FishInfo other = catalog.Fish.First(fish => fish.Behavior == FishBehavior.Steady);

        new AnglersCup(game.Services.Social).Caught(game.Context, player, spring.Id, 1);
        int themed = game.World.CupScores[player.Id];
        game.World.CupScores.Clear();
        new AnglersCup(game.Services.Social).Caught(game.Context, player, other.Id, 1);

        themed.ShouldBe(spring.Difficulty * 2);
        game.World.CupScores[player.Id].ShouldBe(other.Difficulty);
        game.World.Total("cups_scored").ShouldBe(1);
    }
}
