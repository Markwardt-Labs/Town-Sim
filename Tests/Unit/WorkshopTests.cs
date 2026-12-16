namespace Markwardt.TownSim;

/// <summary>Tests of the newer machines: the kiln, seed maker, smoker, crab pot and tapper, and taking them up.</summary>
internal sealed class WorkshopTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A kiln takes ten wood at a time, and says so when there is less.</summary>
    [Test]
    public void AKilnTakesTenWood()
    {
        MapObject kiln = Put("kiln");
        game.Hold(player, "wood", 9);

        Interact();

        game.Messages.ShouldContain("Not enough wood for the charcoal kiln: it takes 10 at a time.");
        kiln.Making.ShouldBeNull();
        player.Inventory.CountOf("wood").ShouldBe(9);

        game.Hold(player, "wood", 12);
        Interact();

        kiln.Making.ShouldBe("coal");
        kiln.Age.ShouldBe(1);
        player.Inventory.CountOf("wood").ShouldBe(2);

        game.Services.Machines.NewDay(game.Context);
        Interact();
        player.Inventory.CountOf("coal").ShouldBe(1);
        kiln.Making.ShouldBeNull();
    }

    /// <summary>The ten wood may be spread over more than one stack.</summary>
    [Test]
    public void AKilnGathersFromSeveralStacks()
    {
        MapObject kiln = Put("kiln");
        game.Hold(player, "wood", 4);
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 6 };

        Interact();

        kiln.Making.ShouldBe("coal");
        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>A crop worth less than its seed gives one seed, so that making seeds never pays more than selling the crop would.</summary>
    [Test]
    public void ADearSeedMakesOnlyOne()
    {
        game.Services.Catalog.Machines.Single(recipe => recipe.Machine == "seed_maker" && recipe.Input == "strawberry").Count.ShouldBe(1);
        game.Services.Catalog.Machines.Single(recipe => recipe.Machine == "seed_maker" && recipe.Input == "parsnip").Count.ShouldBe(2);
    }

    /// <summary>A seed maker turns one crop into two of its seeds.</summary>
    [Test]
    public void ASeedMakerGivesTwoSeeds()
    {
        MapObject maker = Put("seed_maker");
        game.Hold(player, "wood");
        Interact();
        game.Messages.ShouldContain("Hold a crop to put in the seed maker.");

        game.Hold(player, "parsnip", 3);
        Interact();
        maker.Making.ShouldBe("parsnip_seeds");
        maker.Yield.ShouldBe(2);
        player.Inventory.CountOf("parsnip").ShouldBe(2);

        game.Services.Machines.NewDay(game.Context);
        int seeds = player.Inventory.CountOf("parsnip_seeds");
        Interact();
        player.Inventory.CountOf("parsnip_seeds").ShouldBe(seeds + 2);
    }

    /// <summary>A fish smoker takes a fish and gives it back smoked and worth twice as much.</summary>
    [Test]
    public void ASmokerSmokesFish()
    {
        MapObject smoker = Put("fish_smoker");
        game.Hold(player, "old_boot");
        Interact();
        game.Messages.ShouldContain("Hold a fish to put in the fish smoker.");
        smoker.Making.ShouldBeNull();

        game.Hold(player, "carp");
        Interact();
        smoker.Making.ShouldBe("smoked_carp");
        game.Services.Machines.NewDay(game.Context);
        Interact();

        player.Inventory.CountOf("smoked_carp").ShouldBe(1);
        ItemInfo raw = game.Services.Catalog.Items["carp"];
        game.Services.Catalog.Items["smoked_carp"].Price.ShouldBe(raw.Price * 2);
    }

    /// <summary>A crab pot's bait brings one of several shellfish, the common ones more often.</summary>
    [Test]
    public void ACrabPotDrawsItsCatchByWeight()
    {
        MapObject pot = Put("crab_pot");
        Dictionary<string, int> caught = [];

        for (int turn = 0; turn < 400; turn++)
        {
            game.Hold(player, "bait");
            Interact();
            pot.Making.ShouldNotBeNull();
            caught[pot.Making] = caught.GetValueOrDefault(pot.Making) + 1;
            pot.Making = null;
        }

        caught.Keys.ShouldBe(["crayfish", "mussel", "snail", "oyster", "lobster"], true);
        caught["lobster"].ShouldBeLessThan(caught["mussel"]);
        caught["oyster"].ShouldBeLessThan(caught["crayfish"]);
        player.Inventory.CountOf("bait").ShouldBe(0);
    }

    /// <summary>An empty crab pot asks for bait by name, however many things bait can bring up.</summary>
    [Test]
    public void AnEmptyCrabPotAsksForBait()
    {
        Put("crab_pot");
        game.Hold(player, null);

        Interact();

        game.Messages.ShouldContain("Hold bait to put in the crab pot.");
    }

    /// <summary>A crab pot goes only in water that has a bank beside it.</summary>
    [Test]
    public void ACrabPotGoesInWaterBesideTheBank()
    {
        game.Hold(player, "crab_pot");
        game.Use(player, spot);
        game.Messages.ShouldContain("A crab pot goes in the water beside the bank.");
        game.Farm.ObjectAt(spot).ShouldBeNull();

        Flood(1);
        game.Farm.SetGround(spot, Ground.Water);
        game.Hold(player, "crab_pot");
        game.Use(player, spot);
        game.Farm.ObjectAt(spot).ShouldBeNull("it has water all round it");

        game.Farm.SetGround(new Cell(spot.X - 1, spot.Y), Ground.Grass);
        game.Hold(player, "crab_pot");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot)!.Item.ShouldBe("crab_pot");
        player.Inventory.CountOf("crab_pot").ShouldBe(0);
    }

    /// <summary>A crab pot is never set under a building, where it could not be reached.</summary>
    [Test]
    public void ACrabPotGoesNowhereUnderABuilding()
    {
        Flood(1);
        game.Farm.SetGround(spot, Ground.Water);
        game.Farm.SetGround(new Cell(spot.X - 1, spot.Y), Ground.Grass);
        game.Farm.Buildings.Add(new BuildingState { Id = "shed", Sprite = "coop", X = spot.X, Y = spot.Y, Width = 1, Height = 1 });
        game.Hold(player, "crab_pot");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("crab_pot").ShouldBe(1);
    }

    /// <summary>A pot taken out of the water lands at the feet of whoever takes it.</summary>
    [Test]
    public void ATakenPotLandsAtTheFeet()
    {
        game.Farm.SetGround(spot, Ground.Water);
        Put("crab_pot");
        game.Hold(player, "pickaxe");

        game.Send(player, CommandKind.Use, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        DropState drop = game.State.Drops.Single(found => found.Item == "crab_pot");
        drop.X.ShouldBe(player.X);
        drop.Y.ShouldBe(player.Y);
    }

    /// <summary>A tapper drips by itself while a tree stands orthogonally beside it, even in winter.</summary>
    [Test]
    public void ATapperNeedsATreeBeside()
    {
        MapObject tapper = Put("tapper");
        game.Hold(player, null);
        Interact();
        game.Messages.ShouldContain("The tapper needs a tree beside it.");
        tapper.Making.ShouldBeNull();

        Cell diagonal = new(spot.X + 1, spot.Y + 1);
        game.Farm.Objects[game.Farm.Index(diagonal)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        game.Services.Machines.NewDay(game.Context);
        tapper.Making.ShouldBeNull("a tree at a corner does not count");

        game.World.Day = 90;
        game.World.Season.ShouldBe(Season.Winter);
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 1, spot.Y))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        Interact();
        game.Messages.ShouldContain("The sap begins to drip.");
        tapper.Making.ShouldBe("maple_syrup");
        tapper.Age.ShouldBe(4);

        for (int day = 0; day < 4; day++)
        {
            game.Services.Machines.NewDay(game.Context);
        }

        Interact();
        player.Inventory.CountOf("maple_syrup").ShouldBe(1);
        tapper.Making.ShouldBe("maple_syrup", "it starts over by itself");
    }

    /// <summary>A tapper or bee house still filling can be taken up, but not one with something ready.</summary>
    [Test]
    public void AMachineWithSomethingReadyStaysPut()
    {
        foreach (string item in (string[])["bee_house", "tapper"])
        {
            MapObject machine = Put(item);
            machine.Making = "honey";
            machine.Age = 0;
            game.Context.Events.Clear();
            game.Hold(player, "axe");

            game.Use(player, spot);

            game.Farm.ObjectAt(spot).ShouldBeSameAs(machine);
            game.Messages.ShouldContain("Take what it has made first.");

            machine.Age = 2;
            game.Hold(player, "axe");
            game.Use(player, spot);
            game.Farm.ObjectAt(spot).ShouldBeNull(item);
        }
    }

    private MapObject Put(string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = placed;
        return placed;
    }

    private void Flood(int radius)
    {
        for (int y = spot.Y - radius; y <= spot.Y + radius; y++)
        {
            for (int x = spot.X - radius; x <= spot.X + radius; x++)
            {
                game.Farm.SetGround(new Cell(x, y), Ground.Water);
            }
        }
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);
}
