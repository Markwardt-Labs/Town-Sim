namespace Markwardt.TownSim;

/// <summary>Tests of flowers that bloom side by side and bring up rarer ones.</summary>
internal sealed class CrossBreedingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell tulip = TestAt.Of("settlement", 14, 34);
    private readonly Cell poppy = TestAt.Of("settlement", 15, 34);
    private readonly Cell nursery = TestAt.Of("settlement", 14, 35);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Clears a patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, tulip);
    }

    /// <summary>A blooming pair brings the cross up ripe on bare soil beside it, and it is noted the first time only.</summary>
    [Test]
    public void ABloomingPairBringsUpTheCross()
    {
        Pair(game.Farm);

        Breed(0);

        SoilState child = game.Farm.SoilAt(nursery)!;
        child.Crop.ShouldBe("flame_tulip");
        child.Days.ShouldBe(game.Services.Catalog.Crops["flame_tulip"].Days);
        game.World.Hybrids.ShouldBe(["flame_tulip"]);
        game.World.Total("hybrids").ShouldBe(1);
        game.Messages.ShouldContain("A flower nobody has seen before has come up on the farm: Flame Tulip!");

        child.Crop = null;
        Breed(0);

        child.Crop.ShouldBe("flame_tulip");
        game.World.Total("hybrids").ShouldBe(1);
        game.Messages.ShouldContain("A Flame Tulip has come up on the farm.");
    }

    /// <summary>Nothing comes of buds, of one kind alone, of flowers corner to corner or without bare soil, or of an unlucky night.</summary>
    [Test]
    public void NothingComesWithoutABloomingPairAndRoom()
    {
        Pair(game.Farm);
        game.Farm.SoilAt(poppy)!.Days--;
        Stays();

        Pair(game.Farm);
        game.Farm.SoilAt(poppy)!.Crop = "tulip";
        Stays();

        Pair(game.Farm);
        game.Farm.Soil.Remove(game.Farm.Index(poppy));
        game.Farm.Soil[game.Farm.Index(new Cell(poppy.X, poppy.Y - 1))] = Ripe("poppy");
        Stays();

        game.Clear(game.Farm, tulip);
        Pair(game.Farm);
        game.Farm.SoilAt(nursery)!.Crop = "parsnip";
        Breed(0);
        game.Farm.SoilAt(nursery)!.Crop.ShouldBe("parsnip");
        game.World.Hybrids.ShouldBeEmpty();

        Pair(game.Farm);
        game.Farm.Objects[game.Farm.Index(nursery)] = new MapObject { Kind = ObjectKind.Placed, Item = "sprinkler" };
        Breed(0);
        game.World.Hybrids.ShouldBeEmpty();

        game.Farm.Objects.Remove(game.Farm.Index(nursery));
        Breed(1);
        game.World.Hybrids.ShouldBeEmpty();
    }

    /// <summary>However many plots lie ready, a map brings up one new flower a night at most.</summary>
    [Test]
    public void OneANightAtMost()
    {
        Pair(game.Farm);

        foreach (Cell cell in (Cell[])[TestAt.Of("settlement", 13, 34), TestAt.Of("settlement", 16, 34), TestAt.Of("settlement", 15, 35), TestAt.Of("settlement", 14, 33), TestAt.Of("settlement", 15, 33)])
        {
            game.Farm.Soil[game.Farm.Index(cell)] = new SoilState();
        }

        Breed(0);

        game.Farm.Soil.Values.Count(soil => soil.Crop == "flame_tulip").ShouldBe(1);
    }

    /// <summary>Beds under glass cross too, and a regrowing parent must be in bloom again.</summary>
    [Test]
    public void TheGreenhouseCrossesToo()
    {
        MapState glass = game.Services.Generator.Greenhouse(new Cell(1, 1));
        game.State.Maps["greenhouse"] = glass;
        glass.Soil[glass.Index(new Cell(5, 5))] = Ripe("sunflower");
        SoilState lavender = Ripe("lavender");
        lavender.Harvested = true;
        lavender.Days = 1;
        glass.Soil[glass.Index(new Cell(6, 5))] = lavender;
        glass.Soil[glass.Index(new Cell(5, 6))] = new SoilState();

        Breed(0);
        glass.SoilAt(new Cell(5, 6))!.Crop.ShouldBeNull();

        lavender.Days = game.Services.Catalog.Crops["lavender"].Regrow;
        Breed(0);

        glass.SoilAt(new Cell(5, 6))!.Crop.ShouldBe("dusk_sunflower");
        game.Messages.ShouldContain("A flower nobody has seen before has come up in the greenhouse: Dusk Sunflower!");
    }

    /// <summary>The golems gather only after the flowers have had their night, and carry the cross off with the rest.</summary>
    [Test]
    public void GolemsGatherAfterTheCrossing()
    {
        List<ItemStack?> basket = [.. Enumerable.Repeat<ItemStack?>(null, 12)];

        for (int night = 0; night < 200 && basket.CountOf("flame_tulip") == 0; night++)
        {
            game.Clear(game.Farm, tulip);
            game.World.Day = 1;
            Pair(game.Farm);
            game.Farm.Objects[game.Farm.Index(new Cell(tulip.X, tulip.Y - 1))] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Contents = basket };
            game.Sleep();
        }

        basket.CountOf("flame_tulip").ShouldBeGreaterThan(0);
        game.World.Hybrids.ShouldContain("flame_tulip");
    }

    /// <summary>A cross-bred flower is picked like any crop, but a seed saver gets no seed from it.</summary>
    [Test]
    public void ACrossHasNoSeed()
    {
        game.Services.Catalog.Items.ShouldNotContainKey("flame_tulip_seeds");
        game.Services.Catalog.Machines.ShouldNotContain(recipe => recipe.Machine == "seed_maker" && recipe.Input == "flame_tulip");
        player.Perks.Add("seedsaver");
        game.Farm.Soil[game.Farm.Index(nursery)] = Ripe("flame_tulip");
        game.Stand(player, new Cell(nursery.X - 1, nursery.Y));

        for (int harvest = 0; harvest < 30; harvest++)
        {
            game.Farm.Soil[game.Farm.Index(nursery)] = Ripe("flame_tulip");
            game.Hold(player, null);
            game.Send(player, CommandKind.Interact, nursery);
        }

        player.Inventory.CountOf("flame_tulip").ShouldBeGreaterThanOrEqualTo(30);
    }

    /// <summary>The seed maker says why it will not take a cross-bred flower, and keeps none of it.</summary>
    [Test]
    public void TheSeedMakerRefusesACross()
    {
        MapObject maker = new() { Kind = ObjectKind.Placed, Item = "seed_maker" };
        game.Farm.Objects[game.Farm.Index(nursery)] = maker;
        game.Stand(player, new Cell(nursery.X - 1, nursery.Y));
        game.Hold(player, "flame_tulip", 2);

        game.Send(player, CommandKind.Interact, nursery);

        maker.Making.ShouldBeNull();
        player.Inventory.CountOf("flame_tulip").ShouldBe(2);
        game.Messages.ShouldContain("A Flame Tulip gives no seed.");
    }

    /// <summary>Every cross comes of two flowers that share a season to bloom in with it, and sells for more than both.</summary>
    [Test]
    public void EveryCrossCanBeRaised()
    {
        IReadOnlyDictionary<string, CropInfo> crops = game.Services.Catalog.Crops;

        foreach (CropInfo child in crops.Values.Where(crop => crop.IsHybrid))
        {
            child.Parents.Count.ShouldBe(2, child.Id);
            child.Parents.ShouldAllBe(parent => !crops[parent].IsHybrid);
            child.Seasons.ShouldAllBe(season => child.Parents.All(parent => crops[parent].Seasons.Contains(season)));
            child.Price.ShouldBeGreaterThan(child.Parents.Sum(parent => crops[parent].Price), child.Id);
        }
    }

    private SoilState Ripe(string crop)
        => new() { Crop = crop, Days = game.Services.Catalog.Crops[crop].Days };

    private void Pair(MapState map)
    {
        map.Soil[map.Index(tulip)] = Ripe("tulip");
        map.Soil[map.Index(poppy)] = Ripe("poppy");
        map.Soil[map.Index(nursery)] = new SoilState();
    }

    private void Breed(int roll)
    {
        SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(roll));
        game.Services.Crosses.NewDay(context);
        game.Context.Events.AddRange(context.Events);
    }

    private void Stays()
    {
        SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(0));
        game.Services.Crosses.NewDay(context);
        context.Events.ShouldBeEmpty();
        game.World.Hybrids.ShouldBeEmpty();
    }
}
