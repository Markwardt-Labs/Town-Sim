namespace Markwardt.TownSim;

/// <summary>Tests of finding the pages of the founders' journal.</summary>
internal sealed class FoundersPageTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A page turns up only on a lucky roll, and everyone hears of it.</summary>
    [Test]
    public void APageNeedsLuck()
    {
        game.Services.Pages.Find(Rigged(new RiggedRandom(30)), player, 30);
        game.World.Pages.ShouldBe(0);

        game.Services.Pages.Find(Rigged(new RiggedRandom(29)), player, 30);

        game.World.Pages.ShouldBe(1);
        game.World.Total("pages").ShouldBe(1);
    }

    /// <summary>There are twelve, as many as the achievement asks, and no more are found.</summary>
    [Test]
    public void TheJournalHasAnEnd()
    {
        int all = game.Services.Catalog.Pages.Count;
        all.ShouldBe(game.Services.Catalog.Achievements.Single(goal => goal.Id == "founders").Goal);
        SimContext context = Rigged(new RiggedRandom(0));

        for (int find = 0; find < all + 3; find++)
        {
            game.Services.Pages.Find(context, player, 100);
        }

        game.World.Pages.ShouldBe(all);
        game.World.Total("pages").ShouldBe(all);
        context.Events.Count(happened => happened.Text.Contains("founders' journal")).ShouldBe(all);
        context.Events.ShouldContain(happened => happened.Text == $"Ada found a page of the founders' journal ({all}/{all}).");
    }

    /// <summary>Digging turns one up three times in ten.</summary>
    [Test]
    public void DiggingMayTurnOneUp()
    {
        Dig(30);
        game.World.Pages.ShouldBe(0);

        Dig(29);
        game.World.Pages.ShouldBe(1);
    }

    /// <summary>A treasure chest always holds one.</summary>
    [Test]
    public void AChestAlwaysHoldsOne()
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Treasure, Item = "treasure", Health = 1 };

        game.Services.Actions.Interact(Rigged(new RiggedRandom(99)), player, spot);

        game.World.Pages.ShouldBe(1);
    }

    /// <summary>A sunken chest holds one half the time.</summary>
    [Test]
    public void ASunkenChestMayHoldOne()
    {
        Haul(50);
        game.World.Pages.ShouldBe(0);

        Haul(49);
        game.World.Pages.ShouldBe(1);
        game.World.Total("treasures").ShouldBe(2);
    }

    /// <summary>The pages found are kept in the save.</summary>
    [Test]
    public void PagesAreSaved()
    {
        game.World.Pages = 5;

        game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State)).World.Pages.ShouldBe(5);
    }

    private SimContext Rigged(Random random)
        => new(game.State, game.Services.Catalog, random);

    private void Dig(int roll)
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 };
        game.Hold(player, "hoe");
        player.Activity = PlayerActivity.Idle;
        game.Services.Actions.Use(Rigged(new RiggedRandom(roll)), player, spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
    }

    private void Haul(int page)
    {
        player.Activity = PlayerActivity.Reeling;
        player.Hooked = "carp";
        player.Snagged = true;

        // There is no hat, the first of the hoard comes up, then the page is rolled.
        game.Services.Fishing.Finish(Rigged(new SequenceRandom(1, 0, page)), player, true, true);
    }
}
