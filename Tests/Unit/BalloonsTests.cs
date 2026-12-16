namespace Markwardt.TownSim;

/// <summary>Tests of the weather balloons and of the coats and paints for what is ridden.</summary>
internal sealed class BalloonsTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Balloons only go up once there is a gyrocopter, over places that are there, and are replaced each morning.</summary>
    [Test]
    public void BalloonsWaitOnTheGyrocopter()
    {
        game.Services.Balloons.NewDay(game.Context);
        game.State.Balloons.ShouldBeEmpty();

        game.World.Vehicles.Add("gyrocopter");
        game.Services.Balloons.NewDay(game.Context);

        game.State.Balloons.Select(game.State.AreaOf).ShouldBe(["settlement"], "nowhere else is open yet");

        game.World.Cleared.UnionWith(["bridge", "log", "causeway"]);
        game.Services.Balloons.NewDay(game.Context);

        game.State.Balloons.Count.ShouldBe(3);
        game.State.Balloons.Select(game.State.AreaOf).ShouldBeUnique();
        game.State.Balloons.ShouldAllBe(balloon => game.State.Maps.ContainsKey(balloon.Map) && balloon.X > 0 && balloon.X < game.State.Maps[balloon.Map].Width);
        game.Messages.ShouldContain(message => message.Contains("balloons are aloft"));
    }

    /// <summary>A balloon drifts past whoever is on the ground, and is caught from the air.</summary>
    [Test]
    public void ABalloonIsCaughtOnlyFromTheAir()
    {
        game.World.Vehicles.Add("gyrocopter");
        game.State.Balloons.Add(new BalloonState { Id = 1, Map = game.Farm.Id, X = player.X, Y = player.Y, Colour = "red" });
        game.Run(0.1f);
        game.State.Balloons.Count.ShouldBe(1);
        game.State.Balloons[0].X.ShouldBeGreaterThan(player.X);

        player.Ride = "gyrocopter";
        player.Steam = 30;
        game.Send(player, CommandKind.Mount);
        player.InMenu = true;
        game.Run(0.1f);
        game.State.Balloons.Count.ShouldBe(1, "nobody hangs about in a menu to be drifted into");

        player.InMenu = false;
        game.State.Balloons[0].X = player.X;
        game.Run(0.1f);

        game.State.Balloons.ShouldBeEmpty();
        game.World.Total("balloons").ShouldBe(1);
    }

    /// <summary>The golden balloon pays, and brings each of its keepsakes before either comes twice.</summary>
    [Test]
    public void GoldenBalloonsCarryKeepsakes()
    {
        player.Ride = "gyrocopter";
        player.Steam = 30;
        game.World.Vehicles.Add("gyrocopter");
        game.Send(player, CommandKind.Mount);
        int before = game.World.Money;

        for (int id = 1; id <= 2; id++)
        {
            game.State.Balloons.Add(new BalloonState { Id = id, Map = game.Farm.Id, X = player.X, Y = player.Y, Colour = "gold" });
            game.Run(0.1f);
        }

        game.World.Money.ShouldBeGreaterThanOrEqualTo(before + 800);
        player.Inventory.CountOf("windsock").ShouldBe(1);
        player.Inventory.CountOf("balloon_bunch").ShouldBe(1);
    }

    /// <summary>A horse's coat is free, while a vehicle's paint takes a pot of dye the first time and then none.</summary>
    [Test]
    public void APaintTakesDyeOnlyOnce()
    {
        game.World.Projects.Add("stable");
        game.World.Vehicles.Add("tractor");
        string pot = game.Services.Catalog.Dyes.First(dye => dye.Id == "red").Item;

        game.Send(player, CommandKind.Paint, text: "horse", target: "piebald");
        player.PaintOf("horse").ShouldBe("piebald");

        game.Send(player, CommandKind.Paint, text: "tractor", target: "red");
        player.PaintOf("tractor").ShouldBeEmpty();
        game.Messages.ShouldContain(message => message.Contains("You need a pot"));

        player.Inventory.Add(game.Services.Catalog.Items[pot], 1);
        game.Send(player, CommandKind.Paint, text: "tractor", target: "red");
        player.PaintOf("tractor").ShouldBe("red");
        player.Inventory.CountOf(pot).ShouldBe(0);

        game.Send(player, CommandKind.Paint, text: "tractor");
        game.Send(player, CommandKind.Paint, text: "tractor", target: "red");
        player.PaintOf("tractor").ShouldBe("red");

        game.Send(player, CommandKind.Paint, text: "tractor", target: "tartan");
        game.Send(player, CommandKind.Paint, text: "velocipede", target: "red");
        player.PaintOf("tractor").ShouldBe("red");
        player.PaintOf("velocipede").ShouldBeEmpty();
    }

    /// <summary>Every coat and paint has its pictures.</summary>
    /// <returns>A task for loading the pictures.</returns>
    [Test]
    public async Task EveryPaintHasItsPictures()
    {
        ICatalog catalog = game.Services.Catalog;
        IArt art = (await TestScreens.Load()).Art;

        foreach (PaintInfo coat in catalog.Coats)
        {
            art.Has("horse".Painted(coat.Key)).ShouldBeTrue(coat.Name);
        }

        foreach (VehicleInfo vehicle in catalog.Vehicles)
        {
            foreach (PaintInfo paint in catalog.Liveries)
            {
                art.Has($"ride_{vehicle.Id}_back".Painted(paint.Key)).ShouldBeTrue(vehicle.Name);
                art.Has($"ride_{vehicle.Id}_front".Painted(paint.Key)).ShouldBeTrue(vehicle.Name);
                art.Has(vehicle.Icon.Painted(paint.Key)).ShouldBeTrue(vehicle.Name);
            }
        }

        foreach (string colour in (string[])["red", "blue", "gold"])
        {
            art.Has("balloon_" + colour).ShouldBeTrue(colour);
        }
    }
}
