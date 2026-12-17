namespace Markwardt.TownSim;

/// <summary>Tests of the personal tasks that deepen how well a neighbor knows a player, and of the event each completed one brings.</summary>
internal sealed class PersonalTaskTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    private IErrands Errands
        => game.Services.Errands;

    /// <summary>Starts a world with Rowan in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.State.Players["ada"];
        game.Arrive("rowan");
    }

    /// <summary>A neighbor asks only once they have come to know the player well enough for the next level.</summary>
    [Test]
    public void ATaskIsOfferedOnceRegardIsEnough()
    {
        Errands.Personal(game.Services.Catalog, player, "rowan").ShouldNotBeNull("anyone may be asked to be known");

        player.Relationship("rowan").Level = 1;

        Errands.Personal(game.Services.Catalog, player, "rowan").ShouldBeNull();

        player.Relationship("rowan").Points = game.Services.Catalog.Bonds[2].Regard;

        Errands.Personal(game.Services.Catalog, player, "rowan").ShouldNotBeNull();

        player.Relationship("rowan").Level = 5;

        Errands.Personal(game.Services.Catalog, player, "rowan").ShouldBeNull();
    }

    /// <summary>Whoever the neighbor and whatever the level, the task is something they like, in a fair number.</summary>
    [Test]
    public void EveryNeighborAsksForSomethingTheyLike()
    {
        foreach (VillagerInfo info in game.Services.Catalog.Villagers)
        {
            for (int level = 0; level < 5; level++)
            {
                Relationship bond = player.Relationship(info.Id);
                bond.Level = level;
                bond.Points = 2500;

                PersonalTask task = Errands.Personal(game.Services.Catalog, player, info.Id)!;

                task.ShouldNotBeNull($"{info.Id} {level}");
                (info.Loved.Contains(task.Item) || info.Liked.Contains(task.Item)).ShouldBeTrue($"{info.Id} {level}");
                game.Services.Catalog.Items[task.Item].Price.ShouldBeGreaterThan(0);
                task.Count.ShouldBeInRange(1, 10);
            }
        }
    }

    /// <summary>Asking sets the task, and handing it over without enough changes nothing.</summary>
    [Test]
    public void ATaskIsAskedBeforeItIsHandedOver()
    {
        Relationship bond = player.Relationship("rowan");
        bond.Points = game.Services.Catalog.Bonds[1].Regard;
        Talk(player);

        game.Send(player, CommandKind.Personal, text: "rowan");

        bond.Task.ShouldNotBeNull();
        bond.Level.ShouldBe(0);
        player.Conversation!.Line.ShouldContain(bond.Task!.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));
        player.Conversation.Line.ShouldNotContain("{");

        game.Send(player, CommandKind.Personal, text: "rowan");

        bond.Level.ShouldBe(0);
        bond.Task.ShouldNotBeNull();
        player.Conversation!.Staged.ShouldBeFalse();
    }

    /// <summary>Handing it over raises the level for that player alone, takes what was asked, and brings an event only for them.</summary>
    [Test]
    public void HandingItOverRaisesTheLevelAndTellsThatPlayerAlone()
    {
        PlayerState other = game.State.Players["bo"];
        Relationship bond = player.Relationship("rowan");
        bond.Points = game.Services.Catalog.Bonds[1].Regard;
        Talk(player);
        game.Send(player, CommandKind.Personal, text: "rowan");
        PersonalTask task = bond.Task!;
        player.Inventory.Add(game.Services.Catalog.Items[task.Item], task.Count + 1);

        game.Send(player, CommandKind.Personal, text: "rowan");

        bond.Level.ShouldBe(1);
        bond.Hearts.ShouldBe(2);
        bond.Task.ShouldBeNull();
        player.Inventory.CountOf(task.Item).ShouldBe(1);
        player.Conversation!.Staged.ShouldBeTrue();
        game.State.Scene!.Players.ShouldBe([player.Id]);
        game.State.Scene.Personal.ShouldBeTrue();
        other.Conversation.ShouldBeNull();
        other.Relationship("rowan").Level.ShouldBe(0);

        game.Watch(player);

        player.Conversation.ShouldBeNull();
        player.Visiting.ShouldBeNull();
    }

    /// <summary>Each level has its own words.</summary>
    [Test]
    public void EachLevelHasItsOwnEvent()
    {
        Relationship bond = player.Relationship("rowan");
        List<string> told = [];

        for (int level = 1; level <= 5; level++)
        {
            bond.Points = game.Services.Catalog.Bonds[level].Regard;
            Talk(player);
            game.Send(player, CommandKind.Personal, text: "rowan");
            player.Inventory.Add(game.Services.Catalog.Items[bond.Task!.Item], bond.Task.Count);
            game.Send(player, CommandKind.Personal, text: "rowan");

            bond.Level.ShouldBe(level);
            told.Add(string.Join(" ", game.State.Scene!.Beats.Where(beat => beat.Kind == BeatKind.Say).Select(beat => beat.Text)));
            game.Watch(player);
        }

        told.Distinct().Count().ShouldBe(5);
        game.Services.Catalog.Bonds[bond.Level].Name.ShouldBe("Confidant");
    }

    /// <summary>A task can only be asked for or handed over in a talk with that neighbor.</summary>
    [Test]
    public void ATaskNeedsATalk()
    {
        Relationship bond = player.Relationship("rowan");
        bond.Points = game.Services.Catalog.Bonds[1].Regard;

        game.Send(player, CommandKind.Personal, text: "rowan");

        bond.Task.ShouldBeNull();
    }

    private void Talk(PlayerState who)
    {
        who.Visiting = "rowan";
        who.Conversation = new Conversation { Villager = "rowan", Line = "Hello." };
    }
}
