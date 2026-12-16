namespace Markwardt.TownSim;

/// <summary>Tests of the bubbling patches of water.</summary>
internal sealed class ShoalTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game whose waters have all been stirred.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Services.Shoals.Update(Rigged(0));
    }

    /// <summary>A patch lies on water that can be cast into from the bank, and never underground.</summary>
    [Test]
    public void PatchesLieByTheShore()
    {
        game.State.Shoals.ShouldContainKey("settlement");

        foreach ((string id, ShoalState shoal) in game.State.Shoals)
        {
            MapState map = game.State.MapOf(id)!;
            Cell at = new(shoal.X, shoal.Y);
            id.IsUnderground.ShouldBeFalse();
            map.GroundAt(at).ShouldBe(Ground.Water, id);
            ((Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
                .ShouldContain(beside => beside.X >= 0 && beside.Y >= 0 && beside.X < map.Width && beside.Y < map.Height && !map.IsBlocked(beside), id);
            shoal.Left.ShouldBe(3);
        }
    }

    /// <summary>The waters are stirred anew for each part of the day and not before.</summary>
    [Test]
    public void TheWatersChangeWithThePartOfTheDay()
    {
        game.Services.Shoals.Update(Rigged(99));
        game.State.Shoals.ShouldNotBeEmpty();

        game.State.Phase = DayPhase.Afternoon;
        game.Services.Shoals.Update(Rigged(99));

        game.State.Shoals.ShouldBeEmpty();
    }

    /// <summary>A patch reaches the tiles around it and settles once three fish have left it.</summary>
    [Test]
    public void APatchSettlesAfterThreeFish()
    {
        ShoalState shoal = game.State.Shoals["settlement"];
        Cell beside = new(shoal.X + 1, shoal.Y - 1);
        game.Services.Shoals.Stirring(game.Context, "settlement", beside).ShouldBeTrue();
        game.Services.Shoals.Stirring(game.Context, "settlement", new Cell(shoal.X + 2, shoal.Y)).ShouldBeFalse();

        game.Services.Shoals.Take(game.Context, "settlement", new Cell(shoal.X + 2, shoal.Y));
        shoal.Left.ShouldBe(3);

        game.Services.Shoals.Take(game.Context, "settlement", beside);
        game.Services.Shoals.Take(game.Context, "settlement", beside);
        game.State.Shoals.ShouldContainKey("settlement");
        game.Services.Shoals.Take(game.Context, "settlement", beside);

        game.State.Shoals.ShouldNotContainKey("settlement");
    }

    /// <summary>A line in the patch is taken far sooner, a sunken chest comes with it twice as often, and the fish is one fewer.</summary>
    [Test]
    public void FishingThereIsQuicker()
    {
        ShoalState shoal = game.State.Shoals["settlement"];
        Cell water = new(shoal.X, shoal.Y);
        float quick = Cast(water);

        game.State.Shoals.Remove("settlement");
        float slow = Cast(water);
        quick.ShouldBe(slow * 0.35f, 0.001f);

        game.State.Shoals["settlement"] = shoal;
        Cast(water);
        player.ActivitySeconds = 0;
        game.Services.Fishing.Update(Rigged(15), player, 0.1f);
        player.Snagged.ShouldBeTrue("fifteen in a hundred is inside the doubled odds");
        game.Services.Fishing.Finish(game.Context, player, true, false);
        shoal.Left.ShouldBe(2);
    }

    private SimContext Rigged(int roll)
        => new(game.State, game.Services.Catalog, new RiggedRandom(roll));

    private float Cast(Cell water)
    {
        player.Map = "overworld";
        player.Activity = PlayerActivity.Idle;
        game.Context.Events.Clear();
        SimContext context = new(game.State, game.Services.Catalog, new Random(3));
        game.Services.Fishing.Cast(context, player, water).ShouldBeTrue();
        context.Events.Any(happened => happened.Text == "The water is alive here.").ShouldBe(game.Services.Shoals.Stirring(context, "settlement", water));
        return player.ActivitySeconds;
    }
}
