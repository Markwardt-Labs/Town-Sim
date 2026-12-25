namespace Markwardt.TownSim;

/// <summary>Tests of the favors villagers ask, which open up the settlement.</summary>
internal sealed class TaskTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    private ISettlement Settlement
        => game.Services.Settlement;

    private ICatalog Catalog
        => game.Services.Catalog;

    /// <summary>Starts a world in which nobody has done anything yet.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Every favor names a real villager, earlier favors and items, and each villager asks for a home at every level.</summary>
    [Test]
    public void EveryTaskIsWellFormed()
    {
        Catalog.Tasks.Select(task => task.Id).Distinct().Count().ShouldBe(Catalog.Tasks.Count);

        foreach (TaskInfo task in Catalog.Tasks)
        {
            Catalog.Villager(task.Villager).ShouldNotBeNull(task.Id);
            task.After.ShouldAllBe(before => Catalog.Task(before) != null, task.Id);
            task.Needs.ShouldNotBeEmpty(task.Id);
            task.Needs.ShouldAllBe(need => Catalog.Items.ContainsKey(need.Key) && need.Value > 0, task.Id);
            task.Home.ShouldBeInRange(0, 2);
            task.Raises.ShouldBeInRange(0, 3);
        }

        foreach (VillagerInfo info in Catalog.Villagers)
        {
            Catalog.Tasks.Where(task => task.Villager == info.Id && task.Raises > 0).Select(task => (task.Raises, task.Home)).Order().ToList().ShouldBe([(1, 0), (2, 1), (3, 2)], info.Id);
        }

        Catalog.Recruits.Where(recruit => recruit.Task is not null).ShouldAllBe(recruit => Catalog.Task(recruit.Task!) != null);
        Catalog.Obstacles.Where(obstacle => obstacle.Task is not null).ShouldAllBe(obstacle => Catalog.Task(obstacle.Task!) != null);
        Catalog.Projects.Where(project => project.Task is not null).ShouldAllBe(project => Catalog.Task(project.Task!) != null);
    }

    /// <summary>Starting with Rowan and Marigold, doing what is asked brings every villager and every favor within reach.</summary>
    [Test]
    public void TheWholeTreeCanBeWorked()
    {
        HashSet<string> here = [.. Catalog.Recruits.Where(recruit => recruit.After.Count == 0).Select(recruit => recruit.Villager)];
        HashSet<string> done = [];
        bool moved = true;

        while (moved)
        {
            moved = false;

            foreach (TaskInfo task in Catalog.Tasks.Where(task => !done.Contains(task.Id) && here.Contains(task.Villager) && task.After.All(done.Contains)
                && (task.Home == 0 || Catalog.Tasks.Any(raise => raise.Villager == task.Villager && raise.Raises == task.Home && done.Contains(raise.Id)))))
            {
                done.Add(task.Id);
                moved = true;
            }

            foreach (RecruitInfo recruit in Catalog.Recruits.Where(recruit => !here.Contains(recruit.Villager) && recruit.After.All(here.Contains) && (recruit.Task is null || done.Contains(recruit.Task))))
            {
                here.Add(recruit.Villager);
                moved = true;
            }
        }

        here.Count.ShouldBe(Catalog.Villagers.Count);
        done.Count.ShouldBe(Catalog.Tasks.Count);
    }

    /// <summary>Only a resident asks, and only for what comes first: a later favor waits for the earlier one and for a better home.</summary>
    [Test]
    public void FavorsAreShownAsEarlierOnesAreDone()
    {
        Settlement.Asked(game.Context, "rowan").ShouldBeEmpty();

        game.State.Villagers["rowan"].Arrived = true;
        IEnumerable<string> asked = Settlement.Asked(game.Context, "rowan").Select(task => task.Id);
        asked.ShouldContain("rowan_word");
        asked.ShouldContain("rowan_bridge");
        asked.ShouldContain("rowan_cottage");
        asked.ShouldNotContain("rowan_log");
        asked.ShouldNotContain("rowan_house");

        game.World.Tasks.Add("rowan_bridge");
        asked = Settlement.Asked(game.Context, "rowan").Select(task => task.Id);
        asked.ShouldContain("rowan_log");
        asked.ShouldNotContain("rowan_bridge");

        game.World.Tasks.Add("rowan_cottage");
        game.State.Villagers["rowan"].HomeTier = 1;
        Settlement.Asked(game.Context, "rowan").Select(task => task.Id).ShouldContain("rowan_house");
    }

    /// <summary>Bringing things takes them from the pack up to what is asked, and the favor is done when all of it is there.</summary>
    [Test]
    public void ProvidingTakesWhatIsAsked()
    {
        game.State.Villagers["rowan"].Arrived = true;
        player.Inventory.Add(Catalog.Items["wood"], 25);
        player.Inventory.Add(Catalog.Items["fiber"], 4);

        Settlement.Provide(game.Context, player, "rowan_bridge", "wood", 5);
        player.Inventory.CountOf("wood").ShouldBe(20);
        game.World.Brought["rowan_bridge"]["wood"].ShouldBe(5);

        Settlement.Provide(game.Context, player, "rowan_bridge", "", 0);
        player.Inventory.CountOf("wood").ShouldBe(5);
        player.Inventory.CountOf("fiber").ShouldBe(0);
        game.World.Tasks.ShouldNotContain("rowan_bridge");

        player.Inventory.Add(Catalog.Items["fiber"], 20);
        Settlement.Provide(game.Context, player, "rowan_bridge", "", 0);
        player.Inventory.CountOf("fiber").ShouldBe(14);
        player.Inventory.CountOf("wood").ShouldBe(5);
        game.World.Ready.ShouldContain("rowan_bridge");
        game.World.Tasks.ShouldNotContain("rowan_bridge");
        game.World.Brought.ShouldNotContainKey("rowan_bridge");

        int left = player.Inventory.CountOf("fiber");
        Settlement.Provide(game.Context, player, "rowan_bridge", "", 0);
        player.Inventory.CountOf("fiber").ShouldBe(left);
    }

    /// <summary>Nothing is taken for a favor that is not asked yet, a villager who has not come, or something not wanted.</summary>
    [Test]
    public void ProvidingIsRefusedWhereNothingIsAsked()
    {
        player.Inventory.Add(Catalog.Items["wood"], 50);
        player.Inventory.Add(Catalog.Items["fiber"], 50);
        Settlement.Provide(game.Context, player, "rowan_bridge", "", 0);
        player.Inventory.CountOf("wood").ShouldBe(50);

        game.State.Villagers["rowan"].Arrived = true;
        Settlement.Provide(game.Context, player, "rowan_log", "", 0);
        Settlement.Provide(game.Context, player, "nothing", "", 0);
        Settlement.Provide(game.Context, player, "rowan_bridge", "stone", 0);
        player.Inventory.CountOf("wood").ShouldBe(50);

        game.Send(player, CommandKind.Provide, text: "rowan_bridge");
        player.Inventory.CountOf("wood").ShouldBe(30);
    }

    /// <summary>A villager is on the board once the one before them lives here, but does not move in until the favor that brings them is done.</summary>
    [Test]
    public void AFavorLetsAVillagerMoveIn()
    {
        game.State.Villagers["rowan"].Arrived = true;
        Settlement.IsListed(game.Context, "pell").ShouldBeTrue();
        Settlement.CanMoveIn(game.Context, "pell").ShouldBeFalse();

        game.World.Tasks.Add("rowan_word");
        Settlement.CanMoveIn(game.Context, "pell").ShouldBeTrue();
    }

    /// <summary>An obstacle is cleared only after its helper's favor is done.</summary>
    [Test]
    public void AFavorOpensAnObstacle()
    {
        game.State.Villagers["rowan"].Arrived = true;
        game.World.Money = 5000;
        player.Inventory.Add(Catalog.Items["wood"], 100);
        player.Inventory.Add(Catalog.Items["stone"], 100);

        Settlement.Clear(game.Context, player, "bridge");
        game.World.Cleared.ShouldNotContain("bridge");
        game.Messages.ShouldContain(message => message.Contains("asks for", StringComparison.Ordinal));

        game.World.Tasks.Add("rowan_bridge");
        Settlement.Opened(game.Context, Catalog.Task("rowan_bridge")!).ShouldBe(["New Ground Available"]);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.Learned);
        Settlement.Clear(game.Context, player, "bridge");
        game.World.Cleared.ShouldContain("bridge");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Learned && happened.Player == null && happened.Text == "New Ground Opened");
    }

    /// <summary>A shared building is not offered until the favor for it is done.</summary>
    [Test]
    public void AFavorOpensABuilding()
    {
        game.State.Villagers["rowan"].Arrived = true;
        Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "well");

        game.World.Tasks.Add("rowan_well");
        Settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "well");
    }

    /// <summary>A home is offered once the favor for it is done, and raising it brings the favors of the next level.</summary>
    [Test]
    public void AFavorOpensABetterHome()
    {
        game.State.Villagers["rowan"].Arrived = true;
        Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "upgrade_rowan");

        game.World.Tasks.Add("rowan_cottage");
        Settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "upgrade_rowan");
        Settlement.Gives(game.Context, Catalog.Task("rowan_cottage")!).ShouldBe("Now my own home can be made a good deal better.");
        Settlement.Opened(game.Context, Catalog.Task("rowan_cottage")!).ShouldBe(["Home Upgrade Available"]);

        game.State.Villagers["rowan"].HomeTier = 1;
        Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "upgrade_rowan");
        Settlement.Asked(game.Context, "rowan").Select(task => task.Id).ShouldContain("rowan_house");
    }

    /// <summary>Nothing is asked of a villager with the finest home and nothing left to do.</summary>
    [Test]
    public void ResidentsWithNothingLeftAskNothing()
    {
        game.Arrive("sable");
        game.State.Villagers["sable"].HomeTier = 3;
        Settlement.Asked(game.Context, "sable").ShouldBeEmpty();
    }
}
