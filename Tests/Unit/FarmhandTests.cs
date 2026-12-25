namespace Markwardt.TownSim;

/// <summary>Tests of the harvest golem.</summary>
internal sealed class FarmhandTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell post = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Clears a patch of the farm and stands a golem in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, post, 5);
        game.Stand(player, new Cell(post.X - 1, post.Y));
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Health = 1 };
        game.Context.Events.Clear();
    }

    /// <summary>Orrin teaches how to put a golem together at a workbench.</summary>
    [Test]
    public void OrrinTeachesTheRecipe()
    {
        RecipeInfo recipe = game.Services.Catalog.Recipes.Single(known => known.Output == "harvest_golem");

        recipe.Teacher.ShouldBe("orrin");
        game.Services.Catalog.StationOf(recipe).ShouldBe("workbench");
        recipe.Ingredients.Keys.ShouldBe(["stone", "chitin", "gold_bar"], true);
        game.Services.Catalog.Items["harvest_golem"].Kind.ShouldBe(ItemKind.Placeable);
    }

    /// <summary>A golem set down from the pack picks the next morning.</summary>
    [Test]
    public void APlacedGolemPicks()
    {
        Cell spot = new(post.X, post.Y + 2);
        game.Farm.Objects.Remove(game.Farm.Index(post));
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Hold(player, "harvest_golem");

        game.Send(player, CommandKind.Use, spot);
        Plant(new Cell(spot.X + 1, spot.Y), "parsnip", 30);
        Morning();

        MapObject golem = game.Farm.ObjectAt(spot)!;
        golem.Item.ShouldBe("harvest_golem");
        golem.Contents!.CountOf("parsnip").ShouldBeGreaterThan(0);
    }

    /// <summary>The golem picks what is ripe in the five by five about it, and nothing further off or unripe.</summary>
    [Test]
    public void PicksTheRipeCropsInReach()
    {
        foreach (Cell cell in (Cell[])[new(post.X - 2, post.Y - 2), new(post.X + 2, post.Y + 2), new(post.X + 3, post.Y), new(post.X, post.Y - 3)])
        {
            Plant(cell, "parsnip", 30);
        }

        Cell unripe = new(post.X + 1, post.Y);
        Plant(unripe, "parsnip", 1);
        game.Context.ChangedCells.Clear();
        game.Context.ChangedMaps.Clear();

        Morning();

        Basket().Count.ShouldBe(12);
        Basket().CountOf("parsnip").ShouldBe(2);
        Soil(new Cell(post.X - 2, post.Y - 2)).Crop.ShouldBeNull();
        Soil(new Cell(post.X + 2, post.Y + 2)).Crop.ShouldBeNull();
        Soil(new Cell(post.X + 3, post.Y)).Crop.ShouldBe("parsnip");
        Soil(new Cell(post.X, post.Y - 3)).Crop.ShouldBe("parsnip");
        Soil(unripe).Crop.ShouldBe("parsnip");
        game.World.Total("harvest").ShouldBe(2);
        game.Context.ChangedCells.ShouldBe([(game.Farm.Id, game.Farm.Index(post)), (game.Farm.Id, game.Farm.Index(new Cell(post.X - 2, post.Y - 2))), (game.Farm.Id, game.Farm.Index(new Cell(post.X + 2, post.Y + 2)))], true);
        game.Context.ChangedMaps.ShouldBeEmpty("single tiles are marked, not whole maps");
    }

    /// <summary>A crop that bears again is left in the ground to go on growing.</summary>
    [Test]
    public void CropsThatBearAgainKeepGrowing()
    {
        CropInfo bean = game.Services.Catalog.Crops.Values.First(crop => crop.Regrow > 0);
        Cell cell = new(post.X + 1, post.Y);
        Plant(cell, bean.Id, bean.Days);

        Morning();

        SoilState soil = Soil(cell);
        soil.Crop.ShouldBe(bean.Id);
        soil.Harvested.ShouldBeTrue();
        soil.Days.ShouldBe(0);
        Basket().CountOf(bean.Id).ShouldBe(1);

        soil.Days = bean.Regrow - 1;
        Morning();
        Basket().CountOf(bean.Id).ShouldBe(1);
        soil.Days = bean.Regrow;
        Morning();
        Basket().CountOf(bean.Id).ShouldBe(2);
    }

    /// <summary>With no room in the basket a crop is left standing, though more of what is held still goes in.</summary>
    [Test]
    public void AFullBasketLeavesCropsStanding()
    {
        List<ItemStack?> basket = [.. Enumerable.Range(0, 11).Select(_ => (ItemStack?)new ItemStack { Item = "wood", Count = 1 }), new ItemStack { Item = "potato", Count = 1 }];
        game.Farm.ObjectAt(post)!.Contents = basket;
        Cell parsnip = new(post.X + 1, post.Y);
        Cell potato = new(post.X - 1, post.Y);
        Plant(parsnip, "parsnip", 30);
        Plant(potato, "potato", 30);

        Morning();

        Soil(parsnip).Crop.ShouldBe("parsnip");
        Soil(parsnip).Days.ShouldBe(30);
        Soil(potato).Crop.ShouldBeNull();
        basket.CountOf("potato").ShouldBe(2);
        basket.Count.ShouldBe(12);
        game.World.Total("harvest").ShouldBe(1);
    }

    /// <summary>What a golem picks counts as a farmer's picking does: toward the crop's own tally, the kinds grown and the heirlooms.</summary>
    [Test]
    public void PickingsCountTowardTheCropsOwnTallies()
    {
        CropInfo heirloom = game.Services.Catalog.Crops.Values.First(crop => crop.Heirloom);
        Plant(new Cell(post.X + 1, post.Y), "parsnip", 30);
        Plant(new Cell(post.X + 2, post.Y), "parsnip", 30);
        Plant(new Cell(post.X, post.Y + 1), heirloom.Id, heirloom.Days);

        Morning();

        game.World.Total("harvest").ShouldBe(3);
        game.World.Total("harvested_parsnip").ShouldBe(2);
        game.World.Total("harvested_" + heirloom.Id).ShouldBe(1);
        game.World.Total("crop_kinds").ShouldBe(2);
        game.World.Total("heirlooms").ShouldBe(1);
    }

    /// <summary>A golem in the greenhouse picks there too.</summary>
    [Test]
    public void PicksInTheGreenhouse()
    {
        game.World.Projects.Add("greenhouse");
        Cell corner = TestAt.Of("settlement", 2, 28);
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = corner.X, Y = corner.Y, Width = 5, Height = 3 });
        MapState glass = game.Services.Actions.Map(game.Context, "greenhouse");
        Cell stand = new(5, 5);
        Cell crop = new(6, 5);
        game.Clear(glass, stand, 3);
        glass.Objects[glass.Index(stand)] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Health = 1 };
        glass.Soil[glass.Index(crop)] = new SoilState { Crop = "parsnip", Days = 30 };

        game.Services.Days.Advance(game.Context);

        glass.ObjectAt(stand)!.Contents!.CountOf("parsnip").ShouldBe(1);
        glass.SoilAt(crop)!.Crop.ShouldBeNull();
    }

    /// <summary>A crop ripened by the night is picked that very morning.</summary>
    [Test]
    public void TheNightsGrowthIsPicked()
    {
        Cell cell = new(post.X + 1, post.Y);
        Plant(cell, "parsnip", game.Services.Catalog.Crops["parsnip"].Days - 1);
        Soil(cell).Watered = true;

        game.Services.Days.Advance(game.Context);

        game.Farm.ObjectAt(post)!.Contents!.CountOf("parsnip").ShouldBeGreaterThan(0);
    }

    /// <summary>A ripe crop whose season is over still stands, and is picked like any other.</summary>
    [Test]
    public void RestingCropsAreStillPickedWhenRipe()
    {
        game.World.Day = 28;
        Cell cell = new(post.X + 1, post.Y);
        Plant(cell, "parsnip", 30);

        game.Services.Days.Advance(game.Context);

        game.World.Season.ShouldBe(Season.Summer);
        game.Farm.ObjectAt(post)!.Contents!.CountOf("parsnip").ShouldBe(1);
    }

    /// <summary>A ripe patch has its chance to run to giant size before the golem picks it.</summary>
    [Test]
    public void TheGiantsComeFirst()
    {
        game.World.Day = 29;
        Cell corner = new(post.X - 1, post.Y - 2);

        for (int attempt = 0; attempt < 100 && !game.Farm.Objects.Values.Any(found => found.Kind == ObjectKind.GiantCrop); attempt++)
        {
            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 3; x++)
                {
                    Cell cell = new(corner.X + x, corner.Y - 1 + y);
                    game.Farm.Soil[game.Farm.Index(cell)] = new SoilState { Crop = "melon", Days = 30 };
                }
            }

            game.World.Day = 29;
            game.Services.Days.Advance(game.Context);
        }

        game.Farm.Objects.Values.Count(found => found.Kind == ObjectKind.GiantCrop).ShouldBe(9);
    }

    /// <summary>Interacting opens the basket, and the chest commands take from and put into it.</summary>
    [Test]
    public void TheBasketOpensLikeAChest()
    {
        game.Send(player, CommandKind.Interact, post);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenChest && happened.Player == player.Id && happened.X == post.X && happened.Y == post.Y);
        Basket().Count.ShouldBe(12);
        Basket().ShouldAllBe(slot => slot == null);

        Basket()[0] = new ItemStack { Item = "parsnip", Count = 3 };
        game.Context.ChangedCells.Clear();
        game.Send(player, CommandKind.ChestTake, post, 0);
        player.Inventory.CountOf("parsnip").ShouldBe(3);
        Basket()[0].ShouldBeNull();
        game.Context.ChangedCells.ShouldNotBeEmpty();

        player.Inventory[11] = new ItemStack { Item = "wood", Count = 2 };
        game.Send(player, CommandKind.ChestPut, post, 11);
        Basket().CountOf("wood").ShouldBe(2);
    }

    /// <summary>A golem holding anything stays put, and an empty one comes up.</summary>
    [Test]
    public void OnlyAnEmptyGolemComesUp()
    {
        Plant(new Cell(post.X + 1, post.Y), "parsnip", 30);
        Morning();
        game.Hold(player, "pickaxe");

        game.Use(player, post);

        game.Farm.ObjectAt(post).ShouldNotBeNull();
        game.Messages.ShouldContain("It is not empty.");

        game.Send(player, CommandKind.ChestTake, post, 0);
        game.Use(player, post);

        game.Farm.ObjectAt(post).ShouldBeNull();
    }

    private void Plant(Cell cell, string crop, int days)
        => game.Farm.Soil[game.Farm.Index(cell)] = new SoilState { Crop = crop, Days = days };

    private SoilState Soil(Cell cell)
        => game.Farm.SoilAt(cell)!;

    private List<ItemStack?> Basket()
        => game.Farm.ObjectAt(post)!.Contents!;

    private void Morning()
        => game.Services.Farmhands.NewDay(game.Context);
}
