namespace Markwardt.TownSim;

/// <summary>Tests of Odile the alchemist, the cauldron and what is drunk out of it.</summary>
internal sealed class AlchemyTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell pot = TestAt.Of("settlement", 30, 25);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with a cauldron set down beside the farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, pot);
        game.Stand(player, new Cell(pot.X, pot.Y + 1));
        game.Farm.Objects[game.Farm.Index(pot)] = new MapObject { Kind = ObjectKind.Placed, Item = "cauldron" };
        game.Run(0.1f);
    }

    /// <summary>It takes both a herbalist living here and the sixth floor of the mine.</summary>
    [Test]
    public void TheyNeedAHerbalistAndADeepMine()
    {
        game.World.Count("depth", 6);
        game.Services.Settlement.IsEligible(game.Context, "odile").ShouldBeFalse();
        game.Arrive("elowen");
        game.Services.Settlement.IsEligible(game.Context, "odile").ShouldBeTrue();
        game.World.Totals["depth"] = 5;
        game.Services.Settlement.IsEligible(game.Context, "odile").ShouldBeFalse();
    }

    /// <summary>They pitch a house on moving in and are the one who teaches the cauldron.</summary>
    [Test]
    public void TheyMoveInAndTeachTheCauldron()
    {
        game.World.Count("depth", 6);
        game.Arrive("elowen");

        game.Services.Settlement.Welcome(game.Context, "odile").ShouldBeTrue();

        game.Farm.Buildings.ShouldContain(building => building.Id == "house_odile");
        game.World.Letters.ShouldContain(letter => letter.From == "Odile");
        game.Services.Catalog.Recipes.Single(recipe => recipe.Output == "cauldron").Teacher.ShouldBe("odile");
    }

    /// <summary>Whatever the seed, the house stands clear of the others and can be walked to once wild growth is cleared.</summary>
    [Test]
    public void TheHouseCanAlwaysBeReached()
    {
        IMapGenerator generator = game.Services.Generator;
        Pathfinder pathfinder = new();
        BuildingState theirs = generator.House("house_odile", "house_odile", 3, Local(generator.DoorOf("odile")));

        for (int seed = 0; seed < 100; seed++)
        {
            MapState map = generator.Settlement(seed);

            foreach (Cell cell in from y in Enumerable.Range(theirs.Y, theirs.Height + 1) from x in Enumerable.Range(theirs.X, theirs.Width) select new Cell(x, y))
            {
                map.GroundAt(cell).ShouldBe(Ground.Grass, $"seed {seed} {cell}");
            }

            foreach (VillagerInfo info in game.Services.Catalog.Villagers)
            {
                map.Buildings.Add(generator.House("house_" + info.Id, "house_" + info.Id, 3, Local(generator.DoorOf(info.Id))));
            }

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Bush or ObjectKind.Weed).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            map.Buildings.Where(building => building.Id != theirs.Id).ShouldAllBe(building => building.X >= theirs.X + theirs.Width || building.X + building.Width <= theirs.X
                || building.Y >= theirs.Y + theirs.Height || building.Y + building.Height <= theirs.Y, $"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["door_odile"]).ShouldNotBeEmpty($"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["work_odile"]).ShouldNotBeEmpty($"seed {seed}");
        }
    }

    /// <summary>A true mix boils until the day moves on, is bottled, and enters the brew book once.</summary>
    [Test]
    public void ATrueMixIsBottledAndDiscoveredOnce()
    {
        Brew("mint_herb", "wild_mushroom");

        player.Inventory.CountOf("wild_mushroom").ShouldBe(0);
        player.Inventory.CountOf("mint_herb").ShouldBe(0);
        game.Send(player, CommandKind.Interact, pot);
        player.Inventory.CountOf("wellspring_cordial").ShouldBe(0);
        game.World.Brews.ShouldBeEmpty();

        Boil();
        game.Send(player, CommandKind.Interact, pot);

        player.Inventory.CountOf("wellspring_cordial").ShouldBe(1);
        game.World.Brews.ShouldBe(["wellspring_cordial"]);
        game.Messages.ShouldContain("Ada has discovered a new brew: Wellspring Cordial!");

        Brew("wild_mushroom", "mint_herb");
        Boil();
        game.Send(player, CommandKind.Interact, pot);

        game.World.Total("brews_found").ShouldBe(1);
        game.World.Total("brewed").ShouldBe(2);
    }

    /// <summary>A wrong mix makes only murk, is remembered, and hands its stones back.</summary>
    [Test]
    public void AWrongMixMakesMurkAndSparesTheStones()
    {
        Brew("wild_mushroom", "ruby");

        player.Inventory.CountOf("ruby").ShouldBe(1);
        player.Inventory.CountOf("wild_mushroom").ShouldBe(0);
        game.World.Murk.ShouldBe(["ruby+wild_mushroom"]);

        Boil();
        game.Send(player, CommandKind.Interact, pot);

        player.Inventory.CountOf("murky_draught").ShouldBe(1);
        game.World.Brews.ShouldBeEmpty();
        game.World.Total("brewed").ShouldBe(0);
    }

    /// <summary>Treasures, meals, tools, doubled or missing things and stones alone are all turned away untouched.</summary>
    [Test]
    public void WhatDoesNotBelongIsRefusedAndKept()
    {
        string[][] mixes =
        [
            ["wild_mushroom", "diamond"],
            ["wild_mushroom", "bread"],
            ["wild_mushroom", "hoe"],
            ["wild_mushroom", "iron_bar"],
            ["ruby", "topaz"],
        ];

        foreach (string[] mix in mixes)
        {
            game.Services.Catalog.Items.ShouldContainKey(mix[1]);
            Brew(mix);
            mix.ShouldAllBe(item => player.Inventory.CountOf(item) > 0, mix[1]);
            Pot().Making.ShouldBeNull(mix[1]);
        }

        foreach (string asked in (ReadOnlySpan<string>)["", "wild_mushroom", "wild_mushroom,wild_mushroom", "wild_mushroom,mint_herb,bone,coffee", "wild_mushroom,nonsense", "wild_mushroom,snow_flower"])
        {
            game.Send(player, CommandKind.Brew, pot, text: asked);
            Pot().Making.ShouldBeNull(asked);
        }

        player.Inventory.CountOf("wild_mushroom").ShouldBeGreaterThan(0);
    }

    /// <summary>A cauldron out of reach or already full takes nothing.</summary>
    [Test]
    public void AFarOrFullCauldronTakesNothing()
    {
        game.Stand(player, new Cell(pot.X + 8, pot.Y));
        Brew("wild_mushroom", "mint_herb");
        Pot().Making.ShouldBeNull();

        game.Stand(player, new Cell(pot.X, pot.Y + 1));
        Brew("wild_mushroom", "mint_herb");
        Brew("bone", "boar_hide");

        Pot().Making.ShouldBe("wellspring_cordial");
        player.Inventory.CountOf("bone").ShouldBe(1);
    }

    /// <summary>A cauldron with something in it cannot be picked up, and what was left overnight is ready.</summary>
    [Test]
    public void ABubblingCauldronStaysPutAndIsDoneByMorning()
    {
        Brew("wild_mushroom", "mint_herb");
        game.Hold(player, "axe");
        game.Use(player, pot);
        game.Farm.ObjectAt(pot).ShouldNotBeNull();

        game.Sleep();
        game.Run(0.1f);

        Pot().Age.ShouldBe(0);
    }

    /// <summary>One brew holds at a time, for the rest of its part of the day and the next, or until bed.</summary>
    [Test]
    public void OnlyOneBrewHoldsAndSleepEndsIt()
    {
        float speed = player.Speed(game.State.Minutes);
        Drink("quicksilver_tonic");

        player.ActiveBrew(game.State.Minutes).ShouldBe(BrewKind.Quicksilver);
        player.Speed(game.State.Minutes).ShouldBeGreaterThan(speed);
        player.ActiveBrew(DayPhase.Afternoon.Minute).ShouldBe(BrewKind.Quicksilver);
        player.ActiveBrew(DayPhase.Evening.Minute).ShouldBe(BrewKind.None);

        Drink("stoneskin_brew");
        player.ActiveBrew(game.State.Minutes).ShouldBe(BrewKind.Stoneskin);
        player.Speed(game.State.Minutes).ShouldBe(speed);

        game.Sleep();
        player.ActiveBrew(game.State.Minutes).ShouldBe(BrewKind.None);
    }

    /// <summary>Odile out with the drinker makes a brew last the rest of the day.</summary>
    [Test]
    public void TheAlchemistsCompanyMakesBrewsLast()
    {
        game.Meet(player, "odile");
        game.State.Villagers["odile"].Following = player.Id;

        Drink("quicksilver_tonic");

        player.BrewUntil.ShouldBe(1560);
        player.ActiveBrew(DayPhase.Evening.Minute).ShouldBe(BrewKind.Quicksilver);
    }

    /// <summary>The cordial gives health back each time the day moves on, and no longer once it has worn off.</summary>
    [Test]
    public void HealthTricklesBack()
    {
        Drink("wellspring_cordial");
        player.Health = 10;

        game.Run(30);
        player.Health.ShouldBe(10);

        game.State.Phase = DayPhase.Afternoon;
        game.Run(0.1f);
        player.Health.ShouldBe(25);

        game.State.Phase = DayPhase.Evening;
        game.Run(0.1f);
        player.Health.ShouldBe(25);
    }

    /// <summary>A cordial drunk in the evening gives its dose at once, as only sleep follows.</summary>
    [Test]
    public void AnEveningCordialIsNotWasted()
    {
        game.State.Phase = DayPhase.Evening;
        player.Health = 10;

        Drink("wellspring_cordial");

        player.Health.ShouldBeGreaterThanOrEqualTo(25);
    }

    /// <summary>A cordial drunk in the afternoon is still working when the evening comes.</summary>
    [Test]
    public void AnAfternoonCordialLastsIntoTheEvening()
    {
        game.State.Phase = DayPhase.Afternoon;
        Drink("wellspring_cordial");
        player.Health = 10;

        game.State.Phase = DayPhase.Evening;
        game.Run(0.1f);

        player.Health.ShouldBe(25);
    }

    /// <summary>Luck turns up two where there was one.</summary>
    [Test]
    public void LuckFindsMore()
    {
        Drink("fortune_draught");

        for (int round = 0; round < 40; round++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(pot.X + 1, pot.Y + 1))] = new MapObject { Kind = ObjectKind.Forage, Item = "daffodil" };
            game.Send(player, CommandKind.Interact, new Cell(pot.X + 1, pot.Y + 1));
        }

        player.Inventory.CountOf("daffodil").ShouldBeGreaterThan(40);
    }

    /// <summary>Swimming, lava, bites and arrows each answer to their own brew.</summary>
    [Test]
    public void TheOtherBrewsDoWhatTheySay()
    {
        game.Stand(player, new Cell(21, 10), "reef");
        game.State.Enemies.Clear();
        float bare = player.Speed(game.State.Minutes);
        Drink("gillwater");
        player.Speed(game.State.Minutes).ShouldBeGreaterThan(bare);

        game.World.Cleared.Add("skiff");
        game.World.Cleared.Add("craterpath");
        Cell bank = TestAt.Of("volcano", 13, 10);
        game.Stand(player, bank, "volcano");
        game.Clear(game.State.MapOf("volcano")!, bank, 5);
        Drink("coldfire_tonic");
        player.Fullness = 50;
        game.Hold(player, "watering_can");
        game.Use(player, new Cell(bank.X + 1, bank.Y));
        player.Fullness.ShouldBe(50 - 4 - 4);

        float plain = Bite(null);
        Bite("lure_philtre").ShouldBe(plain / 2, 0.01f);

        Arrow("ogre_brew").ShouldBe(Arrow(null) + 12);
    }

    /// <summary>No brew fetches anything anywhere, so no mix can be turned into money.</summary>
    [Test]
    public void NoBrewCanBeSold()
    {
        Catalog catalog = game.Services.Catalog;
        game.World.Projects.Add("market");
        int money = game.World.Money;
        string[] brews = [.. catalog.Items.Values.Where(item => item.Kind == ItemKind.Brew).Select(item => item.Id)];
        brews.Length.ShouldBe(catalog.Brews.Count + 1);

        foreach (string brew in brews)
        {
            catalog.Items[brew].Price.ShouldBe(0, brew);
            player.Inventory[20] = new ItemStack { Item = brew, Count = 3 };
            game.Send(player, CommandKind.Sell, number: 20, other: 3);
            game.Stand(player, TestAt.Of("settlement", 26, 17));
            game.Hold(player, brew);
            game.Send(player, CommandKind.Interact, TestAt.Of("settlement", 26, 16));
            player.Inventory[20]!.Count.ShouldBe(3, brew);
            player.Held.ShouldBe(brew);
        }

        game.World.Money.ShouldBe(money);
    }

    /// <summary>What the alchemist sells costs more than it could be sold back for, and no mix is made of what cannot go in.</summary>
    [Test]
    public void TheirWaresAndRecipesAreSound()
    {
        Catalog catalog = game.Services.Catalog;
        game.World.Boons.Add("plenty");

        foreach (ShopItem offer in catalog.Villager("odile")!.Stock)
        {
            game.World.SaleOf(catalog.Items[offer.Item].Price * 2).ShouldBeLessThan(offer.Price, offer.Item);
        }

        foreach (BrewInfo brew in catalog.Brews)
        {
            brew.Ingredients.Count.ShouldBeInRange(2, 3, brew.Id);
            brew.Ingredients.ShouldAllBe(item => game.Services.Alchemy.Refusal(catalog, item) == null, brew.Id);
            game.Services.Alchemy.Match(catalog, [.. brew.Ingredients.Reverse()]).ShouldBe(brew);
        }

        catalog.Brews.Select(brew => game.Services.Alchemy.Mix(brew.Ingredients)).ShouldBeUnique();
        catalog.Brews.Select(brew => brew.Effect).ShouldBeUnique();
    }

    /// <summary>The brew book, what is on the fire and what was drunk all come through saving and the wire.</summary>
    [Test]
    public void BrewingIsSaved()
    {
        game.World.Brews.Add("gillwater");
        game.World.Murk.Add("bone+shell");
        Drink("ogre_brew");
        Brew("wild_mushroom", "mint_herb");

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.World.Brews.ShouldBe(["gillwater"]);
        read.World.Murk.ShouldBe(["bone+shell"]);
        read.Players[player.Id].Brew.ShouldBe(BrewKind.Ogre);
        read.Players[player.Id].BrewUntil.ShouldBe(player.BrewUntil);
        read.MapOf("settlement")!.ObjectAt(pot)!.Making.ShouldBe("wellspring_cordial");
    }

    private Cell Local(Cell cell)
    {
        RegionInfo region = game.Services.Catalog.Region("settlement")!;
        return new Cell(cell.X - region.X, cell.Y - region.Y);
    }

    /// <summary>A mix the pot will not take says why on the screen.</summary>
    [Test]
    public void ARefusedMixSaysWhy()
    {
        Brew("amethyst", "topaz");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "Stones alone will not brew.");
        Pot().Making.ShouldBeNull();
    }

    private MapObject Pot()
        => game.Farm.ObjectAt(pot)!;

    // Fills the pack with what is named and asks for it all to be brewed.
    private void Brew(params string[] items)
    {
        for (int index = 0; index < items.Length; index++)
        {
            if (player.Inventory.CountOf(items[index]) == 0)
            {
                player.Inventory[20 + player.Inventory.Skip(20).TakeWhile(slot => slot is not null).Count()] = new ItemStack { Item = items[index], Count = 1 };
            }
        }

        game.Send(player, CommandKind.Brew, pot, text: string.Join(',', items));
    }

    private void Boil()
    {
        game.State.Phase = game.State.Phase.Following ?? DayPhase.Morning;
        game.Run(0.1f);
    }

    private void Drink(string brew)
    {
        player.Inventory[19] = new ItemStack { Item = brew, Count = 1 };
        game.Send(player, CommandKind.Eat, number: 19);
        player.Inventory[19].ShouldBeNull(brew);
    }

    private float Bite(string? brew)
    {
        TestGame trial = new();
        PlayerState angler = trial.Player;
        trial.Clear(trial.Farm, TestAt.Of("settlement", 38, 41), 2);
        trial.Stand(angler, TestAt.Of("settlement", 35, 41));
        trial.Hold(angler, "rod");

        if (brew is not null)
        {
            angler.Inventory[19] = new ItemStack { Item = brew, Count = 1 };
            trial.Send(angler, CommandKind.Eat, number: 19);
        }

        trial.Services.Fishing.Cast(trial.Context, angler, TestAt.Of("settlement", 38, 41)).ShouldBeTrue();
        return angler.ActivitySeconds;
    }

    private int Arrow(string? brew)
    {
        TestGame trial = new();
        PlayerState archer = trial.Player;
        archer.Inventory.Add(trial.Services.Catalog.Items["arrow"], 5);
        trial.Hold(archer, "bow");

        if (brew is not null)
        {
            archer.Inventory[19] = new ItemStack { Item = brew, Count = 1 };
            trial.Send(archer, CommandKind.Eat, number: 19);
        }

        trial.Send(archer, CommandKind.Use, new Cell((int)archer.X + 3, (int)archer.Y));
        return trial.State.Arrows.ShouldHaveSingleItem().Power;
    }

    /// <summary>A cauldron boils on through each part of the day that passes while everyone is in a menu.</summary>
    [Test]
    public void ACauldronBoilsOnBehindMenus()
    {
        game.Farm.ObjectAt(pot)!.Making = "tonic";
        game.Farm.ObjectAt(pot)!.Age = 3;
        game.Run(0.1f);
        game.Send(player, CommandKind.Menu, number: 1);

        game.State.Phase = DayPhase.Afternoon;
        game.Run(0.2f);
        game.State.Phase = DayPhase.Evening;
        game.Run(0.2f);

        game.Farm.ObjectAt(pot)!.Age.ShouldBe(1);
    }
}
