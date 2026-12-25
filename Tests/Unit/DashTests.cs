namespace Markwardt.TownSim;

/// <summary>Tests of runs against the clock from a starting post.</summary>
internal sealed class DashTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell post = TestAt.Of("settlement", 32, 24);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with a post on the plaza and the player beside it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        game.Clear(game.Farm, post);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "race_post" };
        game.Stand(player, new Cell(post.X - 1, post.Y));
    }

    /// <summary>A course has five flags and the way home, all open, and is the same for everyone that day.</summary>
    [Test]
    public void ACourseIsSharedForTheDay()
    {
        Touch(player);
        DashState run = player.Dash!;
        run.Flags.Count.ShouldBe(6);
        run.Flags[^1].ShouldBe(post);
        run.Flags.Take(5).ShouldAllBe(flag => !game.Farm.IsBlocked(flag));
        run.Flags.Distinct().Count().ShouldBe(6);

        PlayerState other = game.State.Players["bo"];
        game.Stand(other, new Cell(post.X + 1, post.Y));
        game.Clear(game.Farm, run.Flags[0], 1);
        Touch(other);
        other.Dash!.Flags.ShouldBe(run.Flags);

        game.Sleep();
        player.Dash.ShouldBeNull();
        game.World.Courses.ShouldBeEmpty();
    }

    /// <summary>The clock waits for the first step, and then runs.</summary>
    [Test]
    public void TheClockStartsWithTheFirstStep()
    {
        Touch(player);
        game.Run(3);
        player.DashSeconds.ShouldBe(0);

        game.Walk(player, -1, 0);
        game.Run(0.5f);
        player.DashSeconds.ShouldBeGreaterThan(0.3f);
        game.Walk(player, 0, 0);
        game.Run(1);
        player.DashSeconds.ShouldBeGreaterThan(1.3f);
    }

    /// <summary>A fast run wins gold, pays once a day and brings a trophy once.</summary>
    [Test]
    public void AFastRunPaysOnceADay()
    {
        int money = game.World.Money;
        Finish(player);
        player.Dash.ShouldBeNull();
        game.World.Money.ShouldBe(money + 150);
        game.World.Total("golds").ShouldBe(1);
        player.Inventory.CountOf("racing_trophy").ShouldBe(1);
        CourseState course = game.World.Courses.Values.Single();
        course.Leader.ShouldBe("Ada");
        course.Best.ShouldBeGreaterThan(0);
        SimEvent page = game.Context.Events.Last(happened => happened.Kind == SimEventKind.OpenReading);
        page.Player.ShouldBe(player.Id);
        page.Text.ShouldStartWith("Run Finished\n");
        page.Text.ShouldContain("The purse gains 150g.");

        Finish(player);
        game.World.Money.ShouldBe(money + 150);
        game.World.Total("golds").ShouldBe(1);
        player.Inventory.CountOf("racing_trophy").ShouldBe(1);
    }

    /// <summary>Bettering a medal pays the difference, and a slow run takes none, and no run is ever cut short for being slow.</summary>
    [Test]
    public void ABetterMedalPaysTheDifference()
    {
        int money = game.World.Money;
        Finish(player, run => player.DashSeconds = (run.Gold / 1.3f * 2f) - 1);
        game.World.Money.ShouldBe(money + 40);

        Finish(player, run => player.DashSeconds = (run.Gold / 1.3f * 1.5f) - 1);
        game.World.Money.ShouldBe(money + 80);

        Finish(player, run => player.DashSeconds = run.Gold / 1.3f * 2.5f);
        game.World.Money.ShouldBe(money + 80);
        game.World.Total("golds").ShouldBe(0);
    }

    /// <summary>A ride is ranked apart from the runs on foot.</summary>
    [Test]
    public void RidersAreRankedApart()
    {
        Finish(player);
        CourseState course = game.World.Courses.Values.Single();
        float ran = course.Best;

        player.Mounted = true;
        Finish(player);

        course.Best.ShouldBe(ran);
        course.Leader.ShouldBe("Ada");
        course.Ridden.ShouldBeGreaterThan(0);
        course.Rider.ShouldBe("Ada");
    }

    /// <summary>A flag out of turn does nothing, and a run that drags on is never cut short.</summary>
    [Test]
    public void FlagsAreTakenInTurn()
    {
        Touch(player);
        DashState run = player.Dash!;
        game.Stand(player, run.Flags[1]);
        run.Running = true;
        game.Run(0.2f);
        run.Next.ShouldBe(0);

        player.DashSeconds = 500;
        game.Run(0.2f);
        player.Dash.ShouldNotBeNull();
        run.Next.ShouldBe(0);
    }

    /// <summary>Giving up, riding off, taking up the post, going elsewhere and leaving all end a run.</summary>
    [Test]
    public void ARunEndsWhenItIsLeft()
    {
        Touch(player);
        Touch(player);
        player.Dash.ShouldBeNull();

        Touch(player);
        player.Mounted = true;
        game.Run(0.2f);
        player.Dash.ShouldBeNull();
        player.Mounted = false;
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Text == "Changing between horse and foot ends the run.");

        Touch(player);
        game.Services.Actions.Travel(game.Context, player, game.Farm.Id, new Cell(post.X - 1, post.Y));
        player.Dash.ShouldBeNull();

        Touch(player);
        game.Farm.Objects.Remove(game.Farm.Index(post));
        game.Run(0.2f);
        player.Dash.ShouldBeNull();

        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "race_post" };
        Touch(player);
        game.Simulation.Leave(player.Id);
        player.Dash.ShouldBeNull();
    }

    /// <summary>No course is laid indoors or where there is no room to run.</summary>
    [Test]
    public void ACourseNeedsRoom()
    {
        for (int y = post.Y - 4; y <= post.Y + 4; y++)
        {
            for (int x = post.X - 4; x <= post.X + 4; x++)
            {
                if (Math.Abs(x - post.X) == 4 || Math.Abs(y - post.Y) == 4)
                {
                    game.Farm.Objects[game.Farm.Index(new Cell(x, y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
                }
            }
        }

        Touch(player);
        player.Dash.ShouldBeNull();
        game.Messages.ShouldContain("There is no room for a course.");

        game.Stand(player, new Cell(2, 3), "home");
        game.Services.Dash.Start(game.Context, player, game.State.Maps["home"], new Cell(3, 3));
        player.Dash.ShouldBeNull();
    }

    /// <summary>A run walked step by step along the shortest way wins a medal.</summary>
    [Test]
    public void AWalkedRunWinsAMedal()
    {
        int money = game.World.Money;
        Touch(player);
        DashState run = player.Dash!;

        for (int tries = 0; tries < 3000 && player.Dash is not null; tries++)
        {
            Cell at = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));
            Cell flag = run.Flags[run.Next];
            List<Cell> path = game.Services.Pathfinder.Find(game.Farm, at, flag);
            Cell next = path.Count > 0 ? path[0] : flag;
            float x = next.X + 0.5f - player.X;
            float y = next.Y + 0.6f - player.Y;
            game.Walk(player, MathF.Abs(x) > 0.08f ? MathF.Sign(x) : 0, MathF.Abs(y) > 0.08f ? MathF.Sign(y) : 0);
            game.Run(0.05f);
        }

        player.Dash.ShouldBeNull();
        game.World.Money.ShouldBeGreaterThan(money);
    }

    /// <summary>A computer's other names win no second purse, trophy or gold.</summary>
    [Test]
    public void ANewNameWinsNothingMore()
    {
        PlayerState first = game.Simulation.Join("Cy", "machine");
        int money = game.World.Money;
        Finish(first);
        game.World.Money.ShouldBe(money + 150);
        game.Simulation.Leave(first.Id);

        PlayerState second = game.Simulation.Join("Dee", "machine");
        Finish(second);
        game.World.Money.ShouldBe(money + 150);
        game.World.Total("golds").ShouldBe(1);
        second.Inventory.CountOf("racing_trophy").ShouldBe(0);

        game.Sleep();
        game.Clear(game.Farm, post);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "race_post" };
        money = game.World.Money;
        Finish(second);
        game.World.Money.ShouldBe(money + 150);
        second.Inventory.CountOf("racing_trophy").ShouldBe(0);
    }

    /// <summary>The first gold of the day at each post counts towards the achievement, though the purse pays once.</summary>
    [Test]
    public void EveryPostsGoldCounts()
    {
        Finish(player);
        int money = game.World.Money;
        CourseState first = game.World.Courses.Values.Single();

        // A gold on a post at the same spot of another map is another course.
        player.GoldCourses.Clear();
        player.GoldCourses.Add("forest:" + game.Farm.Index(first.Post));
        Finish(player);

        game.World.Total("golds").ShouldBe(2);
        game.World.Money.ShouldBe(money);
    }

    private void Touch(PlayerState runner)
        => game.Send(runner, CommandKind.Interact, post);

    private void Finish(PlayerState runner, Action<DashState>? delay = null)
    {
        game.Stand(runner, new Cell(post.X - 1, post.Y));
        Touch(runner);
        DashState run = runner.Dash!;
        run.Running = true;

        foreach (Cell flag in run.Flags.SkipLast(1))
        {
            game.Stand(runner, flag);
            game.Run(0.1f);
        }

        delay?.Invoke(run);
        game.Stand(runner, new Cell(post.X - 1, post.Y));
        game.Run(0.1f);
    }
}
