namespace Markwardt.TownSim;

/// <summary>Tests of loading, waiting on and collecting from machines.</summary>
internal sealed class MachineTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A keg turns the held fruit into wine over three nights.</summary>
    [Test]
    public void AKegMakesWine()
    {
        game.Hold(player, "keg");
        game.Send(player, CommandKind.Use, spot);
        MapObject keg = game.Farm.ObjectAt(spot)!;
        keg.Item.ShouldBe("keg");

        game.Hold(player, "grape", 2);
        Interact();
        player.Inventory.CountOf("grape").ShouldBe(1);
        keg.Making.ShouldBe("wine_grape");
        keg.Age.ShouldBe(3);

        player.Stowed = true;
        Interact();
        game.Messages.ShouldContain("The keg needs 3 more days.");
        player.Inventory.CountOf("grape").ShouldBe(1);

        game.Services.Machines.NewDay(game.Context);
        game.Services.Machines.NewDay(game.Context);
        Interact();
        game.Messages.ShouldContain("The keg needs 1 more day.");
        game.Services.Machines.NewDay(game.Context);
        game.Services.Machines.NewDay(game.Context);
        keg.Age.ShouldBe(0);

        List<ItemStack?> pack = player.Inventory;
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => (ItemStack?)new ItemStack { Item = "axe", Count = 1 })];
        Interact();
        keg.Making.ShouldBe("wine_grape");
        game.Messages.ShouldContain("Your pack is full.");

        player.Inventory = pack;
        Interact();
        player.Inventory.CountOf("wine_grape").ShouldBe(1);
        game.World.Total("artisan").ShouldBe(1);
        keg.Making.ShouldBeNull();
    }

    /// <summary>Flowers press flat in a day, and each kind goes into the flower book once.</summary>
    [Test]
    public void AFlowerPressFillsTheFlowerBook()
    {
        MapObject press = Put("flower_press");

        for (int stem = 0; stem < 2; stem++)
        {
            game.Hold(player, "tulip");
            Interact();
            press.Making.ShouldBe("pressed_flower");
            game.Services.Machines.NewDay(game.Context);
            Interact();
        }

        player.Inventory.CountOf("pressed_flower").ShouldBe(2);
        game.World.Pressed.ShouldBe(["tulip"]);
        game.World.Total("pressed_kinds").ShouldBe(1);
    }

    /// <summary>A machine with something inside cannot be taken up; an empty one can.</summary>
    [Test]
    public void ABusyMachineStaysPut()
    {
        MapObject churn = Put("mayo_maker");
        game.Hold(player, "egg");
        Interact();
        churn.Making.ShouldBe("mayonnaise");

        foreach (string tool in (string[])["axe", "pickaxe"])
        {
            game.Context.Events.Clear();
            game.Hold(player, tool);
            game.Use(player, spot);
            game.Farm.ObjectAt(spot).ShouldBeSameAs(churn);
            game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Text == "It is still working.");
        }

        churn.Age = 0;
        game.Services.Machines.IsBusy(game.Context, churn).ShouldBeTrue("what is finished is still inside");
        game.Hold(player, null);
        Interact();
        game.Hold(player, "axe");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot).ShouldBeNull();
        game.State.Drops.Count(drop => drop.Item == "mayo_maker").ShouldBeLessThanOrEqualTo(1);
    }

    /// <summary>Each machine says what it takes when something else is offered.</summary>
    [Test]
    public void AMachineSaysWhatItTakes()
    {
        (string Machine, string Message)[] cases =
        [
            ("keg", "Hold a fruit, vegetable or other ingredient to put in the keg."),
            ("loom", "Hold wool, fleece or fiber to put in the loom."),
            ("cheese_press", "Hold some milk to put in the cheese press."),
            ("mayo_maker", "Hold an egg to put in the mayonnaise churn."),
        ];

        foreach ((string machine, string message) in cases)
        {
            MapObject placed = Put(machine);
            game.Hold(player, "wood");

            Interact();

            game.Messages.ShouldContain(message);
            placed.Making.ShouldBeNull();
        }

        game.Hold(player, null);
        Interact();
        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>What a machine wants, and what a vane reads, open on a page, since short messages are not drawn.</summary>
    [Test]
    public void AnIdleMachineAndAVaneOpenAPage()
    {
        MapObject press = Put("cheese_press");
        game.Hold(player, null);

        Interact();

        game.Context.Events.Last(happened => happened.Kind == SimEventKind.OpenReading).Text.ShouldBe("Cheese Press\nTakes some milk.");
        game.Context.Events.Clear();
        game.Hold(player, "milk");
        Interact();
        press.Making.ShouldBe("cheese");
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.OpenReading);

        Put("weathervane");
        Interact();

        game.Context.Events.Last(happened => happened.Kind == SimEventKind.OpenReading).Text.ShouldStartWith("Weathervane\nThe vane swings round:");
    }

    /// <summary>Finer inputs give more.</summary>
    [Test]
    public void LargeInputsGiveTwo()
    {
        MapObject press = Put("cheese_press");
        game.Hold(player, "large_milk");
        Interact();
        game.Services.Machines.NewDay(game.Context);
        Interact();

        player.Inventory.CountOf("cheese").ShouldBe(2);
        game.World.Total("artisan").ShouldBe(2);
        press.Making.ShouldBeNull();
    }

    /// <summary>A bee house fills by itself and starts over when emptied, except in winter.</summary>
    [Test]
    public void ABeeHouseWorksByItself()
    {
        MapObject bees = Put("bee_house");

        game.Services.Machines.NewDay(game.Context);
        bees.Making.ShouldBe("honey");
        bees.Age.ShouldBe(3);
        game.Services.Machines.IsBusy(game.Context, bees).ShouldBeFalse("nothing was put in");

        for (int day = 0; day < 3; day++)
        {
            game.Services.Machines.NewDay(game.Context);
        }

        Interact();
        player.Inventory.CountOf("honey").ShouldBe(1);
        bees.Making.ShouldBe("honey");
        bees.Age.ShouldBe(3);

        game.World.Day = 90;
        bees.Age = 0;
        Interact();
        player.Inventory.CountOf("honey").ShouldBe(2);
        bees.Making.ShouldBeNull();
        game.Services.Machines.NewDay(game.Context);
        bees.Making.ShouldBeNull();
        Interact();
        bees.Making.ShouldBeNull();
        game.Messages.ShouldContain("The bees are resting.");
    }

    /// <summary>A worm bin breeds bait every night, in winter too.</summary>
    [Test]
    public void AWormBinBreedsBait()
    {
        MapObject bin = Put("worm_bin");
        game.World.Day = 90;
        game.Services.Machines.NewDay(game.Context);
        bin.Making.ShouldBe("bait");
        game.Services.Machines.NewDay(game.Context);

        Interact();

        player.Inventory.CountOf("bait").ShouldBeGreaterThanOrEqualTo(4);
        bin.Making.ShouldBe("bait", "it starts over at once");
        game.Services.Machines.IsBusy(game.Context, bin).ShouldBeFalse();
    }

    /// <summary>A drying rack makes headway only through a sunny day out of doors.</summary>
    [Test]
    public void ADryingRackWaitsForDryDays()
    {
        MapObject rack = Put("drying_rack");
        game.Hold(player, "wild_mushroom", 4);
        Interact();
        rack.Making.ShouldBe("dried_mushrooms");
        player.Inventory.CountOf("wild_mushroom").ShouldBe(1);

        foreach (Weather wet in (Weather[])[Weather.Rain, Weather.Storm, Weather.Snow])
        {
            game.Services.Machines.NewDay(game.Context, wet);
        }

        rack.Age.ShouldBe(2);
        player.Stowed = true;
        Interact();
        game.Messages.ShouldContain("The drying rack needs 2 more dry days.");
        player.Stowed = false;

        game.Services.Machines.NewDay(game.Context);
        game.Services.Machines.NewDay(game.Context);
        Interact();
        player.Inventory.CountOf("dried_mushrooms").ShouldBe(1);
        rack.Making.ShouldBeNull();
    }

    /// <summary>A drying rack stood indoors is given nothing, so that nothing is ever stuck in it.</summary>
    [Test]
    public void ADryingRackRefusesToBeFilledIndoors()
    {
        MapState room = game.State.Maps["home"];
        MapObject rack = new() { Kind = ObjectKind.Placed, Item = "drying_rack" };
        game.Hold(player, "grape", 2);

        game.Services.Machines.Tend(game.Context, player, room, spot, rack);

        rack.Making.ShouldBeNull();
        player.Inventory.CountOf("grape").ShouldBe(2);
        game.Messages.ShouldContain("Nothing dries indoors. Stand the rack in the open.");
    }

    /// <summary>A bird house gathers what birds leave, but stands empty in winter.</summary>
    [Test]
    public void ABirdHouseWaitsForBirds()
    {
        MapObject house = Put("bird_house");
        game.World.Day = 90;
        game.Services.Machines.NewDay(game.Context);
        house.Making.ShouldBeNull();
        Interact();
        game.Messages.ShouldContain("The birds have gone south.");

        game.World.Day = 3;
        game.Services.Machines.NewDay(game.Context);
        string brought = house.Making.ShouldNotBeNull();
        brought.ShouldBeOneOf("feather", "acorn", "pinecone");
        game.Services.Machines.NewDay(game.Context);
        game.Services.Machines.NewDay(game.Context);
        Interact();

        player.Inventory.CountOf(brought).ShouldBeGreaterThanOrEqualTo(3);
    }

    /// <summary>Sleeping lets the machines work.</summary>
    [Test]
    public void ANightPassesForEveryMachine()
    {
        MapObject loom = Put("loom");
        game.Hold(player, "wool");
        Interact();

        game.Sleep();

        loom.Making.ShouldBe("cloth");
        loom.Age.ShouldBe(0);
        game.Services.Machines.IsMachine(game.Context, "loom").ShouldBeTrue();
        game.Services.Machines.IsMachine(game.Context, "chest").ShouldBeFalse();
    }

    private MapObject Put(string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = placed;
        return placed;
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);
}
