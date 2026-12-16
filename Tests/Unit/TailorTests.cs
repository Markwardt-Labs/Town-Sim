namespace Markwardt.TownSim;

/// <summary>Tests of Teasel the tailor, the dye vat and loom, dyed decorations, outfit colours and the sewing circle.</summary>
internal sealed class TailorTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = new(14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with a clear patch of the farm and the farmer beside it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>They come once a mason is here and the settlement has woven a little cloth.</summary>
    [Test]
    public void TheyNeedAMasonAndSomeCloth()
    {
        game.Services.Settlement.IsEligible(game.Context, "teasel").ShouldBeFalse();
        game.Arrive("tamsin");
        game.Services.Settlement.IsEligible(game.Context, "teasel").ShouldBeFalse();
        game.World.Count("woven", 3);
        game.Services.Settlement.IsEligible(game.Context, "teasel").ShouldBeTrue();
    }

    /// <summary>They pitch a house on moving in and are the one who teaches the tailor's crafts.</summary>
    [Test]
    public void TheyMoveInAndTeachTheCrafts()
    {
        game.Arrive("tamsin");
        game.World.Count("woven", 3);

        game.Services.Settlement.Welcome(game.Context, "teasel").ShouldBeTrue();

        game.Farm.Buildings.ShouldContain(building => building.Id == "house_teasel");
        game.World.Letters.ShouldContain(letter => letter.From == "Teasel");

        foreach (string made in new[] { "dye_vat", "woven_rug", "flag_garland", "pennant", "dress_form", "sun_hat", "knit_cap", "flat_cap", "sailor_cap", "pith_helmet", "fez", "bowler_hat", "cowboy_hat", "boater", "sou_wester", "bonnet", "bucket_hat" })
        {
            game.Services.Catalog.Recipes.Single(recipe => recipe.Output == made).Teacher.ShouldBe("teasel", made);
        }
    }

    /// <summary>A save from before the tailor gains them and their places.</summary>
    [Test]
    public void AnOlderSaveGainsThem()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        MapState farm = state.Maps["settlement"];
        state.Villagers.Remove("teasel");
        farm.Places.Remove("door_teasel");
        farm.Places.Remove("work_teasel");

        game.Services.Upgrade.Apply(state);

        state.Villagers["teasel"].Arrived.ShouldBeFalse();
        farm.Places.ShouldContainKey("door_teasel");
        farm.Places.ShouldContainKey("work_teasel");
    }

    /// <summary>Whatever the seed, the house stands clear of the others and can be walked to once wild growth is cleared.</summary>
    [Test]
    public void TheHouseCanAlwaysBeReached()
    {
        IMapGenerator generator = game.Services.Generator;
        Pathfinder pathfinder = new();
        BuildingState theirs = generator.House("house_teasel", "house_teasel", 3, generator.DoorOf("teasel"));
        BuildingState[] projects =
        [
            new() { Id = "well", Sprite = "well", X = 27, Y = 26, Width = 2, Height = 2 },
            new() { Id = "coop", Sprite = "coop", X = 51, Y = 39, Width = 4, Height = 3 },
            new() { Id = "barn", Sprite = "barn", X = 56, Y = 39, Width = 5, Height = 3 },
            new() { Id = "hutch", Sprite = "hutch", X = 34, Y = 31, Width = 5, Height = 3 },
            new() { Id = "greenhouse", Sprite = "greenhouse", X = 2, Y = 28, Width = 5, Height = 3 },
            new() { Id = "stable", Sprite = "stable", X = 2, Y = 36, Width = 4, Height = 3 },
            new() { Id = "tavern", Sprite = "tavern", X = 41, Y = 29, Width = 7, Height = 4 },
        ];

        for (int seed = 0; seed < 100; seed++)
        {
            MapState map = generator.Settlement(seed);

            foreach (Cell cell in from y in Enumerable.Range(theirs.Y, theirs.Height + 1) from x in Enumerable.Range(theirs.X, theirs.Width) select new Cell(x, y))
            {
                map.GroundAt(cell).ShouldBeOneOf([Ground.Grass, Ground.Path], $"seed {seed} {cell}");
            }

            foreach (VillagerInfo info in game.Services.Catalog.Villagers)
            {
                map.Buildings.Add(generator.House("house_" + info.Id, "house_" + info.Id, 3, generator.DoorOf(info.Id)));
            }

            map.Buildings.AddRange(projects);

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Bush or ObjectKind.Weed).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            map.Buildings.Where(building => building.Id != theirs.Id).ShouldAllBe(building => building.X >= theirs.X + theirs.Width || building.X + building.Width <= theirs.X
                || building.Y >= theirs.Y + theirs.Height || building.Y + building.Height <= theirs.Y, $"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["door_teasel"]).ShouldNotBeEmpty($"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["work_teasel"]).ShouldNotBeEmpty($"seed {seed}");

            foreach (BuildingState project in projects)
            {
                theirs.Covers(new Cell(project.Door.X, project.Door.Y + 1)).ShouldBeFalse($"seed {seed} {project.Id}");
                pathfinder.Find(map, map.Places["plaza"], new Cell(project.Door.X, project.Door.Y + 1)).ShouldNotBeEmpty($"seed {seed} {project.Id}");
            }
        }
    }

    /// <summary>Every dye has its own colour and sources, rare ones come only from cross-bred flowers, and none is worth more than what went in.</summary>
    [Test]
    public void DyesHangTogether()
    {
        Catalog catalog = game.Services.Catalog;
        catalog.Dyes.Count.ShouldBe(10);
        catalog.Dyes.Select(dye => dye.Id).ShouldBeUnique();
        catalog.Dyes.Select(dye => dye.Color).ShouldBeUnique();

        foreach (DyeInfo dye in catalog.Dyes)
        {
            dye.Hint.ShouldNotBeNullOrWhiteSpace(dye.Id);
            dye.Sources.ShouldNotBeEmpty(dye.Id);
            catalog.Items[dye.Item].Price.ShouldBe(dye.Price, dye.Id);
            Color.FromHtml(dye.Color).A.ShouldBe(1f);

            foreach ((string source, int count) in dye.Sources)
            {
                catalog.Items.ShouldContainKey(source);
                catalog.Machines.ShouldContain(recipe => recipe.Machine == "dye_vat" && recipe.Input == source && recipe.InputCount == count && recipe.Output == dye.Item, $"{dye.Id} from {source}");
                (catalog.Items[source].Price * count).ShouldBeGreaterThanOrEqualTo(dye.Price, $"{dye.Id} from {source}");
            }

            if (dye.Rare)
            {
                dye.Sources.Keys.ShouldAllBe(source => catalog.Crops[source].IsHybrid, dye.Id);
            }
        }

        catalog.Dyes.Count(dye => dye.Rare).ShouldBe(4);
    }

    /// <summary>Fiber becomes a bolt of linen in the loom, ten to a bolt.</summary>
    [Test]
    public void TheLoomWeavesLinen()
    {
        MapObject loom = Put("loom");
        game.Hold(player, "fiber", 9);
        Interact();
        loom.Making.ShouldBeNull();
        game.Messages.ShouldContain("Not enough fiber for the loom: it takes 10 at a time.");
        player.Inventory.CountOf("fiber").ShouldBe(9);

        game.Hold(player, "fiber", 12);
        Interact();
        loom.Making.ShouldBe("linen_bolt");
        player.Inventory.CountOf("fiber").ShouldBe(2);

        game.Services.Machines.NewDay(game.Context);
        Interact();
        player.Inventory.CountOf("linen_bolt").ShouldBe(1);
        game.World.Total("woven").ShouldBe(1);
    }

    /// <summary>The first of each dye is written in the settlement's book, and later ones are not counted again.</summary>
    [Test]
    public void TheVatMakesDyesAndRemembersThem()
    {
        MapObject vat = Put("dye_vat");
        game.Hold(player, "carrot", 6);
        Interact();
        vat.Making.ShouldBe("dye_orange");
        player.Inventory.CountOf("carrot").ShouldBe(3);

        game.Services.Machines.NewDay(game.Context);
        Interact();
        player.Inventory.CountOf("dye_orange").ShouldBe(1);
        game.World.Dyes.ShouldBe(["orange"]);
        game.World.Total("dyes_found").ShouldBe(1);

        Interact();
        game.Services.Machines.NewDay(game.Context);
        Interact();
        player.Inventory.CountOf("dye_orange").ShouldBe(2);
        game.World.Total("dyes_found").ShouldBe(1);
    }

    /// <summary>A dye a vat has never given cannot be put on an outfit, and the clothes as they came can always be had back.</summary>
    [Test]
    public void OnlyMadeDyesColourAnOutfit()
    {
        game.Send(player, CommandKind.Outfit, text: "red");
        player.Outfit.ShouldBeNull();

        game.World.Dyes.Add("red");
        game.Send(player, CommandKind.Outfit, text: "red");
        player.Outfit.ShouldBe("red");

        game.Send(player, CommandKind.Outfit, text: "nonsense");
        player.Outfit.ShouldBe("red");

        game.World.Dyes.Add("nonsense");
        game.Send(player, CommandKind.Outfit, text: "nonsense");
        player.Outfit.ShouldBe("red");

        game.Send(player, CommandKind.Outfit, text: "");
        player.Outfit.ShouldBeNull();
    }

    /// <summary>A dye in the hand colours a woven decoration, is used up, and tells everyone through the map.</summary>
    [Test]
    public void ADecorationTakesADye()
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "pennant" };

        game.Hold(player, "axe");
        Interact();
        game.Farm.ObjectAt(spot)!.Dye.ShouldBeNull();
        game.Messages.ShouldContain("Hold a dye to color the pennant.");

        game.Hold(player, "dye_blue", 2);
        Interact();
        game.Farm.ObjectAt(spot)!.Dye.ShouldBe("blue");
        player.Inventory.CountOf("dye_blue").ShouldBe(1);
        game.World.Total("dyed").ShouldBe(1);
        game.Context.ChangedCells.ShouldContain(("settlement", game.Farm.Index(spot)));

        Interact();
        player.Inventory.CountOf("dye_blue").ShouldBe(1);
        game.Messages.ShouldContain("The pennant is cornflower blue already.");

        game.Hold(player, "dye_red");
        Interact();
        game.Farm.ObjectAt(spot)!.Dye.ShouldBe("red");
        player.Inventory.CountOf("dye_red").ShouldBe(0);
    }

    /// <summary>A dyed rug can be walked on, and the decoration keeps its colour through a save.</summary>
    [Test]
    public void ARugIsWalkedOnAndColourSurvivesASave()
    {
        MapObject rug = new() { Kind = ObjectKind.Placed, Item = "woven_rug", Dye = "green" };
        game.Farm.Objects[game.Farm.Index(spot)] = rug;
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Walk(player, 1, 0);
        game.Run(0.5f);
        player.X.ShouldBeGreaterThan(spot.X + 0.4f, "the rug is walked on, not walked around");

        GameState copy = JsonSerializer.Deserialize<GameState>(JsonSerializer.Serialize(game.State))!;
        copy.Maps["settlement"].ObjectAt(spot)!.Dye.ShouldBe("green");
    }

    /// <summary>Taking up a dyed decoration returns its dye along with it.</summary>
    [Test]
    public void TakingUpADyedDecorationReturnsTheDye()
    {
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "pennant", Dye = "indigo" };
        game.Hold(player, "pickaxe");
        game.Use(player, spot);

        game.Farm.ObjectAt(spot).ShouldBeNull();
        Have("pennant").ShouldBe(1);
        Have("dye_indigo").ShouldBe(1);

        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "pennant" };
        game.Use(player, spot);
        Have("pennant").ShouldBe(2);
        Have("dye_indigo").ShouldBe(1);
    }

    /// <summary>Outfit colour, the dyes known and an open commission are all carried by the state, which is save and wire format.</summary>
    [Test]
    public void ColourTravelsInTheState()
    {
        player.Outfit = "gold";
        game.World.Dyes.Add("gold");
        game.World.Commission = new CommissionState { Dye = "gold", Count = 3, Given = 1 };

        GameState copy = JsonSerializer.Deserialize<GameState>(JsonSerializer.Serialize(game.State))!;

        copy.Players[player.Id].Outfit.ShouldBe("gold");
        copy.World.Dyes.ShouldBe(["gold"]);
        copy.World.Commission.ShouldNotBeNull().ShouldSatisfyAllConditions(
            order => order.Dye.ShouldBe("gold"),
            order => order.Count.ShouldBe(3),
            order => order.Given.ShouldBe(1));
    }

    /// <summary>A commission goes up midweek once Teasel lives here, only one at a time, and never before.</summary>
    [Test]
    public void ACommissionIsPostedMidweek()
    {
        game.World.Day = 3;
        game.Services.Orders.NewDay(game.Context);
        game.World.Commission.ShouldBeNull();

        game.Arrive("teasel");
        game.World.Day = 5;
        game.Services.Orders.NewDay(game.Context);
        game.World.Commission.ShouldBeNull();

        game.World.Day = 4;
        game.Services.Orders.NewDay(game.Context);
        CommissionState posted = game.World.Commission.ShouldNotBeNull();
        posted.Given.ShouldBe(0);
        game.Services.Catalog.Dyes.Single(dye => dye.Id == posted.Dye).Rare.ShouldBeFalse();

        game.World.Day = 11;
        game.Services.Orders.NewDay(game.Context);
        game.World.Commission.ShouldBeSameAs(posted);

        game.World.Commission = null;
        game.Services.Orders.NewDay(game.Context);
        game.World.Commission.ShouldNotBeNull();
        game.World.Commission.ShouldNotBeSameAs(posted);
    }

    /// <summary>A colour whose plants are all out of season, or too slow to ripen before it ends, is not asked for, as the commission would hold the circle until next year.</summary>
    [Test]
    public void ACommissionIsNotPostedForPlantsThatCannotRipen()
    {
        game.Arrive("teasel", "marigold");

        HashSet<string> Posted(int day)
        {
            game.World.Day = day;
            HashSet<string> dyes = [];

            for (int time = 0; time < 100; time++)
            {
                game.World.Commission = null;
                game.Services.Orders.NewDay(game.Context);
                dyes.Add(game.World.Commission.ShouldNotBeNull().Dye);
            }

            return dyes;
        }

        // Red comes of poppies, cranberries and tomatoes: in time on Summer 4, not on Summer 25.
        Posted(32).ShouldContain("red");
        Posted(53).ShouldNotContain("red");
    }

    /// <summary>The amount asked grows with the company, from one to eight, and rare colours are asked for only after a hybrid is raised.</summary>
    [Test]
    public void TheCommissionGrowsWithCompanyAndRareDyesNeedHybrids()
    {
        string[] names = ["A", "B", "C", "D", "E", "F", "G", "H"];
        TestGame big = new(7, names);
        big.Arrive("teasel");
        big.World.Day = 4;
        big.Services.Orders.NewDay(big.Context);
        big.World.Commission!.Count.ShouldBe(4 + (2 * 8));

        TestGame alone = new(7, "A");
        alone.Arrive("teasel", "marigold");
        alone.World.Day = 4;
        alone.Services.Orders.NewDay(alone.Context);
        alone.World.Commission!.Count.ShouldBe(6);

        DyeInfo rare = alone.Services.Catalog.Dyes.First(dye => dye.Rare);
        // Under glass the season rules nothing out, leaving only the hybrids to decide.
        alone.World.Projects.Add("greenhouse");
        alone.World.Hybrids = [.. alone.Services.Catalog.Dyes.Where(dye => dye.Rare).SelectMany(dye => dye.Sources.Keys)];
        HashSet<string> seen = [];

        for (int week = 0; week < 200; week++)
        {
            alone.World.Commission = null;
            alone.World.Day = 4 + (7 * week);
            alone.Services.Orders.NewDay(alone.Context);
            seen.Add(alone.World.Commission!.Dye);
        }

        seen.ShouldContain(rare.Id);
        seen.Count.ShouldBe(10);

        alone.World.Hybrids.Clear();
        alone.World.Commission = null;
        seen.Clear();

        for (int week = 0; week < 100; week++)
        {
            alone.World.Commission = null;
            alone.World.Day = 4 + (7 * week);
            alone.Services.Orders.NewDay(alone.Context);
            seen.Add(alone.World.Commission!.Dye);
        }

        seen.Count.ShouldBe(6);
    }

    /// <summary>Dye is taken only in a talk with Teasel, and only as much as is asked for.</summary>
    [Test]
    public void DyeIsBroughtInATalk()
    {
        game.Arrive("teasel");
        game.World.Commission = new CommissionState { Dye = "red", Count = 8 };
        game.Hold(player, "dye_red", 5);

        game.Services.Orders.Sew(game.Context, player);
        player.Inventory.CountOf("dye_red").ShouldBe(5);

        player.Conversation = new Conversation { Villager = "tamsin" };
        game.Services.Orders.Sew(game.Context, player);
        player.Inventory.CountOf("dye_red").ShouldBe(5);

        player.Conversation = new Conversation { Villager = "teasel" };
        game.Send(player, CommandKind.Sew);
        game.World.Commission!.Given.ShouldBe(5, "a Sew command is read like any other");
        player.Inventory.CountOf("dye_red").ShouldBe(0);
    }

    /// <summary>A finished commission pays once, befriends everyone, sends a gift and is counted.</summary>
    [Test]
    public void AFinishedCommissionPaysAndGifts()
    {
        TestGame pair = new(7, "Ada", "Bo");
        PlayerState first = pair.Player;
        PlayerState second = pair.State.Players.Values.Last();
        pair.Arrive("teasel");
        pair.World.Commission = new CommissionState { Dye = "blue", Count = 4, Given = 1 };
        first.Conversation = new Conversation { Villager = "teasel" };
        pair.Hold(first, "dye_blue", 3);
        int money = pair.World.Money;
        int friendship = second.Relationship("teasel").Points;
        int letters = pair.World.Letters.Count;

        pair.Services.Orders.Sew(pair.Context, first);

        pair.World.Commission.ShouldBeNull();
        pair.World.Money.ShouldBe(money + (4 * 40 * 2));
        pair.World.Total("commissions").ShouldBe(1);
        pair.World.Letters.Count.ShouldBe(letters + 1);
        pair.World.Letters.Last().Gift.ShouldBe("flag_garland");
        second.Relationship("teasel").Points.ShouldBeGreaterThan(friendship);

        pair.Services.Orders.Sew(pair.Context, first);
        pair.World.Money.ShouldBe(money + (4 * 40 * 2));
    }

    /// <summary>A commission nobody has finished stays up however many weeks pass, and what was brought stays counted.</summary>
    [Test]
    public void ACommissionNeverLapses()
    {
        game.Arrive("teasel");
        CommissionState open = new() { Dye = "red", Count = 6, Given = 2 };
        game.World.Commission = open;
        int money = game.World.Money;

        foreach (int day in (int[])[12, 25, 60])
        {
            game.World.Day = day;
            game.Services.Orders.NewDay(game.Context);
        }

        game.World.Commission.ShouldBeSameAs(open);
        open.Given.ShouldBe(2);
        game.World.Money.ShouldBe(money);
        game.World.Total("commissions").ShouldBe(0);
    }

    /// <summary>The reward for filling a commission is never more than selling the plants it takes would earn, so it cannot be farmed for gold.</summary>
    [Test]
    public void NoCommissionPaysMoreThanThePlantsWereWorth()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (DyeInfo dye in catalog.Dyes)
        {
            int dearest = dye.Sources.Max(source => catalog.Items[source.Key].Price * source.Value);
            int cheapest = dye.Sources.Min(source => catalog.Items[source.Key].Price * source.Value);
            (dye.Price * 2).ShouldBeLessThanOrEqualTo(cheapest, dye.Id);
            dye.Price.ShouldBeLessThanOrEqualTo(dearest, dye.Id);
        }
    }

    /// <summary>What Teasel sells costs more than it could be sold back for, and nothing they teach sells for more than its materials.</summary>
    [Test]
    public void TheirWaresAreSound()
    {
        Catalog catalog = game.Services.Catalog;
        game.World.Boons.Add("plenty");
        game.World.Projects.Add("market");
        VillagerInfo teasel = catalog.Villager("teasel")!;

        foreach (ShopItem stock in teasel.Stock)
        {
            game.World.SaleOf(catalog.Items[stock.Item].Price).ShouldBeLessThan(stock.Price, stock.Item);
        }

        foreach (string made in new[] { "woven_rug", "flag_garland", "pennant", "dress_form", "sun_hat", "knit_cap", "flat_cap", "sailor_cap", "pith_helmet", "fez", "bowler_hat", "cowboy_hat", "boater", "sou_wester", "bonnet", "bucket_hat" })
        {
            RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == made);
            int worth = recipe.Ingredients.Sum(ingredient => catalog.Items[ingredient.Key].Price * ingredient.Value);
            game.World.SaleOf(catalog.Items[made].Price).ShouldBeLessThanOrEqualTo(worth, made);
        }
    }

    /// <summary>Teasel has tastes, a shop, scenes and achievements of their own.</summary>
    [Test]
    public void TeaselHasAPersonality()
    {
        VillagerInfo teasel = game.Services.Catalog.Villager("teasel")!;
        teasel.Role.ShouldBe("Tailor");
        teasel.Loved.ShouldNotBeEmpty();
        teasel.Stock.ShouldNotBeEmpty();
        game.Services.Catalog.Scenes.Count(scene => scene.Villager == "teasel").ShouldBe(2);
        game.Services.Catalog.Achievements.ShouldContain(achievement => achievement.Id == "dyes");
        game.Services.Catalog.Achievements.ShouldContain(achievement => achievement.Id == "commissions");
    }

    private MapObject Put(string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item };
        game.Farm.Objects[game.Farm.Index(spot)] = placed;
        return placed;
    }

    private int Have(string item)
        => player.Inventory.CountOf(item) + game.State.Drops.Where(drop => drop.Item == item).Sum(drop => drop.Count);

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);

    /// <summary>Holding the dye the sewing circle wants, a talk with its tailor keeps the dye rather than make a present of it.</summary>
    [Test]
    public void TheCirclesDyeIsNotGivenAway()
    {
        Cell tailor = game.Meet(player, "teasel");
        DyeInfo red = game.Services.Catalog.Dyes.Single(dye => dye.Id == "red");
        game.World.Commission = new CommissionState { Dye = red.Id, Count = 4 };
        game.Hold(player, red.Item, 2);

        game.Send(player, CommandKind.Interact, tailor);

        player.Inventory.CountOf(red.Item).ShouldBe(2);
        player.Conversation!.Villager.ShouldBe("teasel");
    }

    /// <summary>Dyeing a dyed thing another colour gives the first dye back.</summary>
    [Test]
    public void DyeingAnewGivesTheOldDyeBack()
    {
        DyeInfo red = game.Services.Catalog.Dyes.Single(dye => dye.Id == "red");
        DyeInfo blue = game.Services.Catalog.Dyes.Single(dye => dye.Id == "blue");
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "pennant", Health = 1, Dye = red.Id };
        game.Hold(player, blue.Item);

        game.Send(player, CommandKind.Interact, spot);

        game.Farm.ObjectAt(spot)!.Dye.ShouldBe("blue");
        player.Inventory.CountOf(red.Item).ShouldBe(1);
        player.Inventory.CountOf(blue.Item).ShouldBe(0);
    }
}
