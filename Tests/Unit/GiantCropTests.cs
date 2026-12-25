namespace Markwardt.TownSim;

/// <summary>Tests of crops that grow into one another.</summary>
internal sealed class GiantCropTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell corner = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Clears a patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, new Cell(corner.X + 1, corner.Y + 1), 5);
    }

    /// <summary>A ripe square of nine runs to size sooner or later, taking the soil with it.</summary>
    [Test]
    public void ARipeSquareSprouts()
    {
        foreach (string crop in (string[])["cauliflower", "melon", "pumpkin"])
        {
            game.Farm.Objects.Clear();
            Patch(crop);

            Sprout(200);

            Parts().Count.ShouldBe(9, crop);
            game.Farm.Soil.ShouldBeEmpty();
            int anchor = game.Farm.Index(new Cell(corner.X + 1, corner.Y + 2));

            foreach (Cell cell in Square())
            {
                MapObject part = game.Farm.ObjectAt(cell)!;
                part.Kind.ShouldBe(ObjectKind.GiantCrop);
                part.Item.ShouldBe(crop);
                part.Yield.ShouldBe(anchor);
                part.Health.ShouldBe(game.Farm.Index(cell) == anchor ? 8 : 0);
                game.Farm.IsBlocked(cell).ShouldBeTrue();
            }

            game.Context.ChangedMaps.ShouldContain(game.Farm.Id);
        }

        game.Messages.ShouldContain("A giant pumpkin has grown on the farm! Fell it with an axe.");
    }

    /// <summary>Unripe, mixed, small, other or covered patches stay as they are.</summary>
    [Test]
    public void OnlyAWholeRipeSquareOfASuitableCropSprouts()
    {
        Patch("pumpkin");
        Soil(new Cell(corner.X + 2, corner.Y + 2)).Days--;
        Stays();

        Patch("pumpkin");
        Soil(new Cell(corner.X + 1, corner.Y + 1)).Crop = "melon";
        Stays();

        Patch("pumpkin");
        Soil(corner).Harvested = true;
        Stays();

        Patch("pumpkin");
        game.Farm.Soil.Remove(game.Farm.Index(new Cell(corner.X, corner.Y + 2)));
        Stays();

        Patch("pumpkin");
        game.Farm.Objects[game.Farm.Index(new Cell(corner.X + 1, corner.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        Stays();
        game.Farm.Objects.Clear();

        Patch("parsnip");
        Stays();

        // Nothing solid may stand before a door.
        game.Farm.Soil.Clear();
        game.Farm.Buildings.Add(new BuildingState { Id = "shed", X = corner.X, Y = corner.Y - 3, Width = 3, Height = 3 });
        Patch("pumpkin");
        Stays();
    }

    /// <summary>Sprouting happens overnight on the farm.</summary>
    [Test]
    public void GiantsGrowOvernight()
    {
        for (int night = 0; night < 100 && Parts().Count == 0; night++)
        {
            game.World.Day = 57;
            game.World.Forecast = Weather.Sunny;
            game.Farm.Soil.Clear();
            Patch("pumpkin");
            game.Services.Days.Advance(game.Context);
        }

        Parts().Count.ShouldBe(9);
    }

    /// <summary>A swing at any of the nine tiles wears the whole thing down.</summary>
    [Test]
    public void EveryTileCanBeChopped()
    {
        Patch("melon");
        Sprout(200);
        MapObject heart = game.Farm.ObjectAt(new Cell(corner.X + 1, corner.Y + 2))!;
        int health = 8;

        foreach (Cell cell in Square().Take(7))
        {
            game.Services.Giants.Chop(game.Context, player, game.Farm, game.Farm.ObjectAt(cell)!, 1);
            heart.Health.ShouldBe(--health);
        }

        Parts().Count.ShouldBe(9);

        game.Services.Giants.Chop(game.Context, player, game.Farm, game.Farm.ObjectAt(Square().Last())!, 1);

        Parts().ShouldBeEmpty();
    }

    /// <summary>The axe fells a giant crop through the usual use of a tool.</summary>
    [Test]
    public void AnAxeFellsIt()
    {
        Patch("cauliflower");
        Sprout(200);
        Cell side = new(corner.X, corner.Y + 1);
        game.Stand(player, new Cell(side.X - 1, side.Y));
        game.Hold(player, "axe_3");

        game.Use(player, side);
        Parts().Count.ShouldBe(9);
        game.Use(player, side);

        Parts().ShouldBeEmpty();
    }

    /// <summary>Other tools leave it standing.</summary>
    [Test]
    public void OtherToolsDoNothing()
    {
        Patch("cauliflower");
        Sprout(200);
        Cell side = new(corner.X, corner.Y + 1);
        game.Stand(player, new Cell(side.X - 1, side.Y));

        foreach (string tool in (string[])["pickaxe", "hoe"])
        {
            game.Hold(player, tool);
            game.Use(player, side);
        }

        Parts().Count.ShouldBe(9);
        game.Farm.ObjectAt(new Cell(corner.X + 1, corner.Y + 2))!.Health.ShouldBe(8);
    }

    /// <summary>A felled giant gives fifteen to twenty-one crops in piles of three, and counts toward the totals.</summary>
    [Test]
    public void FellingYieldsAHeapAndCounts()
    {
        Patch("pumpkin");
        Sprout(200);
        int harvested = game.World.Total("harvest");

        game.Services.Giants.Chop(game.Context, player, game.Farm, game.Farm.ObjectAt(corner)!, 99);

        List<DropState> drops = [.. game.State.Drops.Where(drop => drop.Item == "pumpkin")];
        int count = drops.Sum(drop => drop.Count);
        count.ShouldBeInRange(15, 21);
        drops.ShouldAllBe(drop => drop.Count >= 1 && drop.Count <= 3 && game.State.AreaOf(drop) == "settlement");
        drops.ShouldAllBe(drop => MathF.Abs(drop.X - corner.X - 1) <= 2.5f && MathF.Abs(drop.Y - corner.Y - 1) <= 2.5f);
        game.World.Total("harvest").ShouldBe(harvested + count);
        game.World.Total("harvested_pumpkin").ShouldBe(count);
        game.World.Total("crop_kinds").ShouldBe(1);
        game.World.Total("giant").ShouldBe(1);
        player.Practice[SkillKind.Farming].ShouldBe(40);
        Square().ShouldAllBe(cell => !game.Farm.IsBlocked(cell));
    }

    /// <summary>A building going up over any part of a giant takes the whole of it, leaving its crop and no stray tiles.</summary>
    [Test]
    public void BuildingOverOneLeavesNothingBehind()
    {
        Cell door = game.Services.Generator.DoorOf("player");
        Cell beside = new(door.X - 3, door.Y - 2);
        foreach (Cell cell in from y in Enumerable.Range(beside.Y, 3) from x in Enumerable.Range(beside.X, 3) select new Cell(x, y))
        {
            game.Farm.Objects.Remove(game.Farm.Index(cell));
            game.Farm.Soil[game.Farm.Index(cell)] = new SoilState { Crop = "melon", Days = game.Services.Catalog.Crops["melon"].Days, Fertilized = true };
        }

        for (int attempt = 0; attempt < 200 && Parts().Count == 0; attempt++)
        {
            game.Services.Giants.Sprout(game.Context, game.Farm);
        }

        Parts().Count.ShouldBe(9);
        game.Arrive("rowan");
        game.World.Money = 100000;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 300);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 200);

        game.Build(player, "home_1");

        game.World.Projects.ShouldContain("home_1");
        Parts().ShouldBeEmpty();
        game.State.Drops.Where(drop => drop.Item == "melon").Sum(drop => drop.Count).ShouldBe(15);
        game.World.Total("harvested_melon").ShouldBe(15);
    }

    private IEnumerable<Cell> Square()
        => from y in Enumerable.Range(corner.Y, 3) from x in Enumerable.Range(corner.X, 3) select new Cell(x, y);

    private List<MapObject> Parts()
        => [.. game.Farm.Objects.Values.Where(found => found.Kind == ObjectKind.GiantCrop)];

    private SoilState Soil(Cell cell)
        => game.Farm.SoilAt(cell)!;

    private void Patch(string crop)
    {
        foreach (Cell cell in Square())
        {
            game.Farm.Soil[game.Farm.Index(cell)] = new SoilState { Crop = crop, Days = game.Services.Catalog.Crops[crop].Days, Fertilized = true };
        }
    }

    private void Sprout(int tries)
    {
        for (int attempt = 0; attempt < tries && Parts().Count == 0; attempt++)
        {
            game.Services.Giants.Sprout(game.Context, game.Farm);
        }
    }

    private void Stays()
    {
        for (int attempt = 0; attempt < 100; attempt++)
        {
            game.Services.Giants.Sprout(game.Context, game.Farm);
        }

        Parts().ShouldBeEmpty();
    }
}
