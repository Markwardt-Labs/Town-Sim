namespace Markwardt.TownSim;

/// <summary>Tests of the steam vehicles: how they are built, what each does, the coal they burn and the way of flying.</summary>
internal sealed class MotorsTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 20, 30);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a farmer in open ground.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Stand(player, field);
        game.Clear(game.Farm, field, 6);
    }

    /// <summary>Someone who leaves while flying is set down on open ground.</summary>
    [Test]
    public void LeavingTheGameInTheAirEndsOnTheGround()
    {
        Cell tree = new(field.X + 3, field.Y);
        game.Farm.Objects[game.Farm.Index(tree)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        game.World.Vehicles.Add("gyrocopter");
        (player.Ride, player.Mounted, player.X, player.Y) = ("gyrocopter", true, tree.X + 0.5f, tree.Y + 0.5f);

        game.Simulation.Leave(player.Id);

        player.Mounted.ShouldBeFalse();
        game.Farm.IsBlocked(new Cell((int)player.X, (int)player.Y)).ShouldBeFalse();
    }

    /// <summary>A vehicle waits on its great work, is built over the days it takes and is then what a farmer gets on.</summary>
    [Test]
    public void AVehicleIsBuiltOnceItsGreatWorkStands()
    {
        VehicleInfo velocipede = game.Services.Catalog.Vehicle("velocipede")!;
        game.World.Projects.Add("workshop");
        game.State.Villagers[velocipede.Villager].Arrived = true;
        game.World.Money = 100000;

        foreach ((string item, int count) in velocipede.Materials)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Send(player, CommandKind.Commission, text: velocipede.Id);
        game.World.Underway.ShouldBeEmpty();
        game.Messages.ShouldContain(message => message.Contains("steam foundry first"));

        game.World.Works.Add(velocipede.Requires);
        game.Send(player, CommandKind.Commission, text: velocipede.Id);
        game.World.Underway.ShouldBe(velocipede.Id);
        game.World.Money.ShouldBe(100000 - velocipede.Gold);
        game.World.Vehicles.ShouldBeEmpty();

        game.World.Day += velocipede.Days;
        game.Services.Inventions.NewDay(game.Context);

        game.World.Underway.ShouldBeEmpty();
        game.World.Vehicles.ShouldContain(velocipede.Id);
        game.World.Total("vehicles").ShouldBe(1);
        player.Ride.ShouldBe(velocipede.Id);
        game.World.Letters.ShouldContain(letter => letter.Text == velocipede.Thanks);
    }

    /// <summary>The next ride goes round the horse and what has been built, changing over at once when aboard.</summary>
    [Test]
    public void TheNextRideGoesRoundWhatThereIs()
    {
        game.World.Projects.Add("stable");
        game.World.Vehicles.Add("velocipede");

        game.Send(player, CommandKind.PickRide);
        player.Ride.ShouldBe("velocipede");
        game.Send(player, CommandKind.PickRide);
        player.Ride.ShouldBe("horse");

        game.Send(player, CommandKind.Mount);
        player.Mounted.ShouldBeTrue();
        player.Driving.ShouldBeNull();
        float ridden = player.Speed(game.State.Minutes);

        game.Send(player, CommandKind.PickRide, text: "velocipede");
        player.Driving.ShouldBe("velocipede");
        player.Speed(game.State.Minutes).ShouldBeGreaterThan(ridden);

        game.Send(player, CommandKind.PickRide, text: "gyrocopter");
        player.Driving.ShouldBe("velocipede");
    }

    /// <summary>A tractor tills and waters three abreast while a hoe is held, on coal from the pack, and not without it.</summary>
    [Test]
    public void ATractorWorksThreeAbreastOnCoal()
    {
        Own("tractor");
        game.Hold(player, "hoe");
        game.Send(player, CommandKind.Mount);
        game.Walk(player, 0, 1);
        game.Run(0.2f);

        game.Farm.Soil.ShouldBeEmpty();
        game.Messages.ShouldContain(message => message.Contains("out of coal"));

        player.Inventory.Add(game.Services.Catalog.Items["coal"], 3);
        game.Run(0.6f);

        Cell[] tilled = [.. game.Farm.Soil.Keys.Select(game.Farm.CellAt)];
        tilled.Select(cell => cell.X).Distinct().Order().ShouldBe([field.X - 1, field.X, field.X + 1]);
        game.Farm.Soil.Values.ShouldAllBe(soil => soil.Watered);
        player.Inventory.CountOf("coal").ShouldBe(2);
        player.Steam.ShouldBe(game.Services.Catalog.Vehicle("tractor")!.Fuel - tilled.Length);
        player.Mounted.ShouldBeTrue();
    }

    /// <summary>A tractor picks what is ripe as it passes and sows what is held.</summary>
    [Test]
    public void ATractorReapsAndSows()
    {
        Own("tractor");
        player.Inventory.Add(game.Services.Catalog.Items["coal"], 3);
        CropInfo crop = game.Services.Catalog.Crops.Values.First(known => known.Seasons.Contains(game.World.Season) && !known.IsHybrid);
        Cell ripe = new(field.X - 1, field.Y + 1);
        game.Farm.Soil[game.Farm.Index(ripe)] = new SoilState { Crop = crop.Id, Days = 99 };
        game.Hold(player, crop.Id + "_seeds", 20);
        int carried = player.Inventory.CountOf(crop.Id + "_seeds");
        game.Send(player, CommandKind.Mount);
        game.Walk(player, 0, 1);
        game.Run(0.5f);

        player.Inventory.CountOf(crop.Id).ShouldBeGreaterThan(0);
        game.Farm.Soil.Values.Count(soil => soil.Crop == crop.Id).ShouldBeGreaterThan(3);
        player.Inventory.CountOf(crop.Id + "_seeds").ShouldBeLessThan(carried);
    }

    /// <summary>A strider breaks the rock in its way and takes half the hurt of a blow.</summary>
    [Test]
    public void AStriderBreaksRockAndTurnsBlows()
    {
        Own("strider");
        player.Inventory.Add(game.Services.Catalog.Items["coal"], 1);
        Cell rock = new(field.X, field.Y + 1);
        game.Farm.Objects[game.Farm.Index(rock)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };

        int bare = Blasted();
        game.Send(player, CommandKind.Mount);
        Blasted().ShouldBe(bare / 2);

        game.Walk(player, 0, 1);
        game.Run(0.5f);

        game.Farm.ObjectAt(rock).ShouldBeNull();
        player.Steam.ShouldBe(game.Services.Catalog.Vehicle("strider")!.Fuel - 1);
    }

    /// <summary>Nobody walks, or flies, while a menu is open, whatever heading is still being sent.</summary>
    [Test]
    public void NoOneMovesWithAMenuOpen()
    {
        (float x, float y) = (player.X, player.Y);
        player.InMenu = true;
        game.Walk(player, 0, 1);
        game.Run(0.5f);

        (player.X, player.Y).ShouldBe((x, y));
    }

    /// <summary>A gyrocopter will not lift without coal, then flies over what blocks, out of reach, and only lands on open ground.</summary>
    [Test]
    public void AGyrocopterFliesOverWhatBlocks()
    {
        Own("gyrocopter");
        int row = Wall();

        game.Send(player, CommandKind.Mount);
        player.Mounted.ShouldBeFalse();
        game.Messages.ShouldContain(message => message.Contains("wants coal"));

        player.Inventory.Add(game.Services.Catalog.Items["coal"], 2);
        game.Send(player, CommandKind.Mount);
        player.Flying.ShouldBeTrue();

        game.Walk(player, 0, 1);
        game.Run(0.5f);
        game.Walk(player, 0, 0);
        player.Y.ShouldBeGreaterThan(row + 1);

        player.Y = row + 0.6f;
        Blasted().ShouldBe(0);
        game.Send(player, CommandKind.Mount);
        player.Flying.ShouldBeTrue();
        game.Messages.ShouldContain("Set down over open ground.");

        game.Hold(player, "hoe");
        game.Use(player, new Cell(field.X, row + 1));
        game.Messages.ShouldContain("Land first.");
        player.Flying.ShouldBeTrue();

        player.Y = field.Y + 0.6f;
        game.Send(player, CommandKind.Mount);
        player.Mounted.ShouldBeFalse();
    }

    /// <summary>Out of coal aloft, a gyrocopter glides until there is ground under it, and whoever is put off it over a rock is set down beside.</summary>
    [Test]
    public void AGyrocopterComesDownSafely()
    {
        Own("gyrocopter");
        int row = Wall();
        player.Steam = 1;
        game.Send(player, CommandKind.Mount);
        player.Y = row + 0.6f;
        game.Run(1.5f);

        player.Flying.ShouldBeTrue();
        game.Messages.ShouldContain(message => message.Contains("glide"));

        player.Y = field.Y + 0.6f;
        game.Run(0.2f);
        player.Mounted.ShouldBeFalse();

        player.Steam = 5;
        game.Send(player, CommandKind.Mount);
        player.Y = row + 0.6f;
        game.Run(0.2f);
        player.Mounted = false;
        game.Run(0.2f);
        game.Services.Movement.Fits(game.Farm, player.X, player.Y, close: true).ShouldBeTrue();
    }

    /// <summary>Only a strider goes down into a dungeon, and no engine goes into a house.</summary>
    [Test]
    public void OnlyAStriderGoesBelowGround()
    {
        Own("strider");
        game.Send(player, CommandKind.Mount);
        game.Services.Actions.Travel(game.Context, player, "vault", null);
        player.Driving.ShouldBe("strider");

        game.Services.Actions.Travel(game.Context, player, "home", null);
        player.Mounted.ShouldBeFalse();
        game.Send(player, CommandKind.Mount);
        player.Mounted.ShouldBeFalse();
        game.Messages.ShouldContain("There is no room for the brass strider in here.");
    }

    /// <summary>Changing over while aboard passes by what cannot be boarded on the spot, rather than leaving a farmer on foot.</summary>
    [Test]
    public void ChangingRidesNeverLeavesAFarmerOnFoot()
    {
        game.World.Projects.Add("stable");
        game.World.Vehicles.Add("tractor");
        game.World.Vehicles.Add("gyrocopter");
        player.Ride = "tractor";
        game.Send(player, CommandKind.Mount);

        game.Send(player, CommandKind.PickRide);
        player.Mounted.ShouldBeTrue();
        player.Ride.ShouldBe("horse");

        game.Send(player, CommandKind.PickRide, text: "gyrocopter");
        player.Mounted.ShouldBeTrue();
        player.Ride.ShouldBe("horse");
        game.Messages.ShouldContain(message => message.Contains("wants coal"));
    }

    /// <summary>Time aloft adds up across landings, so that hopping does not fly for nothing.</summary>
    [Test]
    public void HoppingStillBurnsCoal()
    {
        Own("gyrocopter");
        player.Inventory.Add(game.Services.Catalog.Items["coal"], 1);

        for (int hop = 0; hop < 4; hop++)
        {
            game.Send(player, CommandKind.Mount);
            game.Run(0.4f);
            game.Send(player, CommandKind.Mount);
        }

        player.Inventory.CountOf("coal").ShouldBe(0);
        player.Steam.ShouldBe(game.Services.Catalog.Vehicle("gyrocopter")!.Fuel - 1);
    }

    /// <summary>A pet does not follow its farmer into the air, but waits on the ground below.</summary>
    [Test]
    public void FollowersKeepToTheGround()
    {
        Own("gyrocopter");
        player.Steam = 30;
        int row = Wall();
        PetState pet = new() { Id = 9001, Kind = "dog", Name = "Biscuit", Map = "settlement", X = field.X, Y = field.Y, Follows = player.Id };
        game.State.Pets.Add(pet);
        game.Send(player, CommandKind.Mount);
        player.Y = row + 0.6f;
        game.Run(1);

        game.Services.Movement.Fits(game.Farm, pet.X, pet.Y).ShouldBeTrue();
    }

    /// <summary>The slide before the mine shuts the way from the air as it does on foot.</summary>
    [Test]
    public void TheRockslideStopsAFlyerToo()
    {
        Own("gyrocopter");
        player.Steam = 30;
        game.Send(player, CommandKind.Mount);
        (player.X, player.Y) = (TestAt.Edge("settlement", 31, 2).X + 0.5f, TestAt.Edge("settlement", 31, 2).Y + 0.6f);
        game.Walk(player, 0, -1);
        game.Run(0.5f);

        game.State.AreaOf(player).ShouldBe("settlement");
        game.Messages.ShouldContain("The way there is still closed.");

        game.World.Cleared.Add("rockslide");
        (player.X, player.Y) = (TestAt.Edge("settlement", 31, 2).X + 0.5f, TestAt.Edge("settlement", 31, 2).Y + 0.6f);
        game.Run(0.5f);
        game.State.AreaOf(player).ShouldNotBe("settlement");
    }

    private void Own(string vehicle)
    {
        game.World.Vehicles.Add(vehicle);
        player.Ride = vehicle;
    }

    // A row of rocks a little way south of the field.
    private int Wall()
    {
        int row = field.Y + 2;

        for (int x = field.X - 2; x <= field.X + 2; x++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(x, row))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        }

        return row;
    }

    // How much health a blast underfoot takes.
    private int Blasted()
    {
        player.Health = player.MaxHealth;
        player.Invulnerable = 0;
        game.Services.Combat.Blast(game.Context, null, "settlement", player.X, player.Y, 2);
        int lost = player.MaxHealth - player.Health;
        player.Health = player.MaxHealth;
        return lost;
    }
}
