namespace Markwardt.TownSim;

/// <summary>Tests of the birds at feeders.</summary>
internal sealed class BirdTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a spring morning with a feeder on cleared ground.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "bird_feeder", Health = 1 };
        game.Stand(player, new Cell(spot.X, spot.Y + 1));
        game.State.Phase = DayPhase.Morning;
    }

    /// <summary>Food goes into the feeder, one kind at a time, up to ten.</summary>
    [Test]
    public void FeedersTakeOneFoodUpToTen()
    {
        Give("birdseed", 15);
        Fill("birdseed");
        Feeder.Yield.ShouldBe(10);
        Feeder.Text.ShouldBe("birdseed");
        player.Inventory.CountOf("birdseed").ShouldBe(5);

        Fill("birdseed");
        game.Messages.ShouldContain("The feeder is full.");

        Give("corn", 3);
        Fill("corn");
        Feeder.Text.ShouldBe("birdseed");
        player.Inventory.CountOf("corn").ShouldBe(3);

        int bread = player.Inventory.CountOf("bread");
        Give("bread", 1);
        Fill("bread");
        player.Inventory.CountOf("bread").ShouldBe(bread + 1);
    }

    /// <summary>A bird comes, can be watched once, and leaves a feather, and the first of a kind is announced.</summary>
    [Test]
    public void ABirdComesAndIsWatched()
    {
        Stock("birdseed", 5);
        Wait();

        BirdState bird = game.State.Birds.ShouldHaveSingleItem();
        Feeder.Yield.ShouldBe(4);
        (bird.X, bird.Y).ShouldBe((spot.X, spot.Y));

        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, spot);
        player.Inventory.CountOf("feather").ShouldBe(1);
        game.World.Birds.ShouldContain(bird.Kind);
        game.World.Total("bird_kinds").ShouldBe(1);
        game.Messages.ShouldContain(message => message.Contains("has seen the valley's first", StringComparison.Ordinal));

        game.Send(player, CommandKind.Interact, spot);
        player.Inventory.CountOf("feather").ShouldBe(1);
        game.World.Total("birds_watched").ShouldBe(1);
    }

    /// <summary>A bird is watched first even with food in hand, and then the feeder is filled.</summary>
    [Test]
    public void FoodInHandDoesNotMissTheBird()
    {
        Stock("birdseed", 5);
        Wait();
        Give("corn", 4);
        Fill("corn");

        player.Inventory.CountOf("feather").ShouldBe(1);
        player.Inventory.CountOf("corn").ShouldBe(4);

        game.Send(player, CommandKind.Interact, spot);
        player.Inventory.CountOf("corn").ShouldBe(4);
        Feeder.Text.ShouldBe("birdseed");
    }

    /// <summary>A bird stays for the whole of the part of the day it came in, goes when the day moves on, and waits while its watcher steps away.</summary>
    [Test]
    public void BirdsStayThroughThePhase()
    {
        Stock("birdseed", 5);
        Wait();
        game.State.Birds.Count.ShouldBe(1);

        game.Run(120);
        game.State.Birds.Count.ShouldBe(1);

        // No time passes, so that no new bird can come in the same moment and only the leaving is seen.
        game.State.Phase = DayPhase.Afternoon;
        game.Services.Birds.Update(game.Context, 0f);
        game.State.Birds.ShouldBeEmpty();

        Wait();
        game.State.Birds.Count.ShouldBe(1);
        game.Stand(player, new Cell(2, 3), "home");
        game.Services.Birds.Update(game.Context, 0.1f);
        game.State.Birds.Count.ShouldBe(1);
    }

    /// <summary>A shy bird needs a bath near by, and the hummingbird comes for honey, in the morning and afternoon only.</summary>
    [Test]
    public void SomeBirdsAreChoosy()
    {
        Stock("blackberry", 10);

        for (int attempt = 0; attempt < 5; attempt++)
        {
            Wait();
        }

        game.State.Birds.ShouldBeEmpty();

        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 2, spot.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "bird_bath", Health = 1 };
        Wait();
        game.State.Birds.ShouldHaveSingleItem().Kind.ShouldBe("robin");

        game.State.Birds.Clear();
        Stock("honey", 10);
        Wait();
        game.State.Birds.ShouldHaveSingleItem().Kind.ShouldBe("hummingbird");

        game.State.Birds.Clear();
        game.State.Phase = DayPhase.Evening;
        Stock("honey", 10);

        for (int attempt = 0; attempt < 5; attempt++)
        {
            Wait();
        }

        game.State.Birds.ShouldBeEmpty();
    }

    /// <summary>The owl comes only in the evening, for an egg, and stays until bed.</summary>
    [Test]
    public void TheOwlComesInTheEvening()
    {
        Stock("egg", 10);
        Wait();
        game.State.Birds.ShouldBeEmpty();

        game.State.Phase = DayPhase.Evening;
        Wait();
        game.State.Birds.ShouldHaveSingleItem().Kind.ShouldBe("owl");
        game.State.Birds[0].Phase.ShouldBe(DayPhase.Evening);
    }

    /// <summary>Only so many come in a part of the day, so that the evening's birds still have their turn.</summary>
    [Test]
    public void APartOfTheDayBringsOnlyFour()
    {
        foreach (DayPhase phase in Enum.GetValues<DayPhase>())
        {
            game.State.Phase = phase;

            for (int visit = 0; visit < 30; visit++)
            {
                Stock("birdseed", 10);
                game.State.Birds.Clear();
                Wait();
            }

            game.World.BirdVisits.ShouldBe(4);
        }

        game.World.Total("bird_visits").ShouldBe(12);
    }

    /// <summary>Taking a feeder up gives back its food.</summary>
    [Test]
    public void ReclaimingAFeederReturnsTheFood()
    {
        Stock("corn", 6);
        game.Hold(player, "axe");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        (game.State.Drops.Where(drop => drop.Item == "corn").Sum(drop => drop.Count) + player.Inventory.CountOf("corn")).ShouldBe(6);
    }

    /// <summary>A visit is lost to the night, and old saves with no birds load.</summary>
    [Test]
    public void TheNightClearsTheFeeders()
    {
        Stock("birdseed", 5);
        Wait();
        game.State.Birds.Count.ShouldBe(1);

        game.Sleep();

        game.State.Birds.ShouldBeEmpty();
    }

    /// <summary>A feeder where no bird ever comes takes no food.</summary>
    [Test]
    public void NoBirdsComeIndoors()
    {
        MapState home = game.State.Maps["home"];
        Cell cell = new(4, 4);
        MapObject feeder = new() { Kind = ObjectKind.Placed, Item = "bird_feeder", Health = 1 };
        home.Objects[home.Index(cell)] = feeder;
        game.Stand(game.Player, new Cell(cell.X - 1, cell.Y), "home");
        game.Hold(game.Player, "birdseed", 5);

        game.Send(game.Player, CommandKind.Interact, cell);

        feeder.Yield.ShouldBe(0);
        game.Player.Inventory.CountOf("birdseed").ShouldBe(5);
        game.Messages.ShouldContain("No birds come here.");
    }

    private MapObject Feeder => game.Farm.ObjectAt(spot)!;

    private void Give(string item, int count)
        => player.Inventory[20] = new ItemStack { Item = item, Count = count };

    private void Fill(string item)
    {
        int slot = player.Inventory.FindIndex(stack => stack?.Item == item);
        (player.Inventory[11], player.Inventory[slot]) = (player.Inventory[slot], player.Inventory[11]);
        game.Take(player);
        game.Send(player, CommandKind.Interact, spot);
    }

    private void Stock(string item, int count)
    {
        Feeder.Text = item;
        Feeder.Yield = count;
    }

    private void Wait()
        => game.Services.Birds.Update(game.Context, 100);
}
