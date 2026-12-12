namespace Markwardt.TownSim;

/// <summary>Tests of clay, the potter's wheel, the kiln's tiles and glazing.</summary>
internal sealed class PotteryTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = new(14, 34);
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

    /// <summary>A hoe on sand beside water now and then turns up clay, and nowhere else does.</summary>
    [Test]
    public void ABankGivesClay()
    {
        game.Farm.SetGround(spot, Ground.Sand);
        game.Farm.SetGround(new Cell(spot.X, spot.Y + 1), Ground.Water);
        game.Hold(player, "hoe");

        for (int swing = 0; swing < 60; swing++)
        {
            game.Use(player, spot);
        }

        int clay = game.State.Drops.Where(drop => drop.Item == "clay").Sum(drop => drop.Count) + player.Inventory.CountOf("clay");
        clay.ShouldBeInRange(5, 40);
        player.Inventory.CountOf("kaolin").ShouldBe(0);
        game.Farm.SoilAt(spot).ShouldBeNull();
    }

    /// <summary>Dry sand away from any water gives nothing and is still tilled as before, which for sand is not at all.</summary>
    [Test]
    public void DrySandGivesNothing()
    {
        game.Farm.SetGround(spot, Ground.Sand);
        game.Hold(player, "hoe");

        for (int swing = 0; swing < 30; swing++)
        {
            game.Use(player, spot);
        }

        (game.State.Drops.Count(drop => drop.Item == "clay" || drop.Item == "kaolin") + player.Inventory.CountOf("clay") + player.Inventory.CountOf("kaolin")).ShouldBe(0);
    }

    /// <summary>The sea gives kaolin instead.</summary>
    [Test]
    public void TheSeaGivesKaolin()
    {
        MapState coast = game.State.Maps["coast"];
        Cell shore = Enumerable.Range(0, coast.Width * coast.Height).Select(coast.CellAt).First(cell => coast.GroundAt(cell) == Ground.Sand && coast.ObjectAt(cell) == null && coast.GroundAt(new Cell(cell.X, cell.Y + 1)) == Ground.Water);
        game.Stand(player, new Cell(shore.X, shore.Y - 1), "coast");
        game.Hold(player, "hoe");

        for (int swing = 0; swing < 60; swing++)
        {
            game.Use(player, shore);
        }

        (game.State.Drops.Where(drop => drop.Item == "kaolin").Sum(drop => drop.Count) + player.Inventory.CountOf("kaolin")).ShouldBeGreaterThan(0);
        player.Inventory.CountOf("clay").ShouldBe(0);
    }

    /// <summary>A wheel throws a pot from three clay and a tea set from three kaolin, over a day or two.</summary>
    [Test]
    public void AWheelThrowsPots()
    {
        MapObject wheel = Put("potters_wheel");
        game.Hold(player, "clay", 2);
        Interact();

        game.Messages.ShouldContain("Not enough clay for the potter's wheel: it takes 3 at a time.");

        game.Hold(player, "clay", 7);
        Interact();
        wheel.Making.ShouldBe("clay_pot");
        player.Inventory.CountOf("clay").ShouldBe(4);

        game.Services.Machines.NewDay(game.Context);
        Interact();
        player.Inventory.CountOf("clay_pot").ShouldBe(1);
        game.World.Total("fired").ShouldBe(1);

        game.Hold(player, "kaolin", 3);
        Interact();
        wheel.Making.ShouldBe("tea_set");
        wheel.Age.ShouldBe(2);
    }

    /// <summary>A kiln fires four terracotta tiles from four clay.</summary>
    [Test]
    public void AKilnFiresTiles()
    {
        MapObject kiln = Put("kiln");
        game.Hold(player, "clay", 4);
        Interact();

        kiln.Making.ShouldBe("terracotta_tile");
        game.Services.Machines.NewDay(game.Context);
        Interact();

        player.Inventory.CountOf("terracotta_tile").ShouldBe(4);
        "terracotta_tile".IsFlooring.ShouldBeTrue();
    }

    /// <summary>A pot or urn takes a dye and gives it back when taken up, while a tea set cannot be dyed.</summary>
    [Test]
    public void PotsAreGlazed()
    {
        game.Services.Catalog.Dyeable.ShouldContain("clay_pot");
        game.Services.Catalog.Dyeable.ShouldContain("garden_urn");
        game.Services.Catalog.Dyeable.ShouldNotContain("tea_set");

        MapObject pot = Put("clay_pot");
        game.Hold(player, "dye_red");
        Interact();

        pot.Dye.ShouldBe("red");
        player.Inventory.CountOf("dye_red").ShouldBe(0);
    }

    /// <summary>Nothing from the wheel is worth more than a tea set, and pots are worth more than the clay in them but no more than a day's work.</summary>
    [Test]
    public void ThePricesAreModest()
    {
        ICatalog catalog = game.Services.Catalog;
        catalog.Items["clay_pot"].Price.ShouldBeLessThan(catalog.Items["tea_set"].Price);
        catalog.Items["clay_pot"].Price.ShouldBeGreaterThan(catalog.Items["clay"].Price * 3);
        catalog.Items["tea_set"].Price.ShouldBeLessThan(150);
        catalog.Recipes.Single(recipe => recipe.Output == "potters_wheel").Teacher.ShouldBe("elowen");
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
