namespace Markwardt.TownSim;

/// <summary>Tests of small corners of farming, crafting, chests, songs, the board and the household.</summary>
internal sealed class LooseEndTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with a cleared patch beside the farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 3);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>A plant is worth watering while dry, growing and in its season, or under glass.</summary>
    [Test]
    public void OnlyGrowingPlantsThirst()
    {
        ICatalog catalog = game.Services.Catalog;
        SoilState soil = new() { Crop = "strawberry", Days = 1 };

        soil.Thirsts(catalog, Season.Spring, false).ShouldBeTrue();
        soil.Thirsts(catalog, Season.Summer, false).ShouldBeFalse();
        soil.Thirsts(catalog, Season.Summer, true).ShouldBeTrue();

        soil.Watered = true;
        soil.Thirsts(catalog, Season.Spring, false).ShouldBeFalse();

        soil.Watered = false;
        soil.Days = catalog.Crops["strawberry"].Days;
        soil.Thirsts(catalog, Season.Spring, false).ShouldBeFalse();

        soil.Harvested = true;
        soil.Days = catalog.Crops["strawberry"].Regrow;
        soil.Ripe(catalog.Crops["strawberry"]).ShouldBeTrue();
        new SoilState().Thirsts(catalog, Season.Spring, false).ShouldBeFalse();
    }

    /// <summary>Out of doors no cross comes up outside its own season.</summary>
    [Test]
    public void CrossesKeepToTheirSeason()
    {
        CropInfo cross = game.Services.Catalog.Crops["flame_tulip"];
        Cell nursery = new(spot.X, spot.Y + 1);

        foreach ((Cell cell, string crop) in (IEnumerable<(Cell, string)>)[(spot, "tulip"), (new Cell(spot.X + 1, spot.Y), "poppy")])
        {
            game.Farm.Soil[game.Farm.Index(cell)] = new SoilState { Crop = crop, Days = game.Services.Catalog.Crops[crop].Days };
        }

        game.Farm.Soil[game.Farm.Index(nursery)] = new SoilState();
        game.World.Day = Enumerable.Range(1, 112).First(day => !cross.Seasons.Contains(new WorldFacts { Day = day }.Season));

        game.Services.Crosses.NewDay(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(0)));

        game.Farm.SoilAt(nursery)!.Crop.ShouldBeNull();
    }

    /// <summary>Paying for a thing frees the slot it then goes into, even in a full pack.</summary>
    [Test]
    public void AFullPackStillCraftsWhatItsOwnMaterialsMakeRoomFor()
    {
        game.Arrive("rowan");
        Fill();
        player.Inventory[0] = new ItemStack { Item = "wood", Count = 30 };
        game.Bench(player);

        game.Send(player, CommandKind.Craft, text: "chest");

        player.Inventory.CountOf("chest").ShouldBe(1);
        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>A full pack with materials left over says that it is full, and not that the thing cannot be made.</summary>
    [Test]
    public void AFullPackSaysSo()
    {
        game.Arrive("rowan");
        Fill();
        player.Inventory[0] = new ItemStack { Item = "wood", Count = 31 };
        game.Bench(player);

        game.Send(player, CommandKind.Craft, text: "chest");

        game.Messages.ShouldContain("Your pack is full.");
        player.Inventory.CountOf("wood").ShouldBe(31);
    }

    /// <summary>Moving a stack that does not fit, either way, is explained.</summary>
    [Test]
    public void AStackThatDoesNotFitIsExplained()
    {
        List<ItemStack?> contents = [new ItemStack { Item = "coal", Count = 1 }];
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1, Contents = contents };
        Fill();

        game.Send(player, CommandKind.ChestTake, spot, 0);
        game.Messages.ShouldContain("Your pack is full.");

        contents.Clear();
        contents.Add(new ItemStack { Item = "coal", Count = 1 });
        game.Send(player, CommandKind.ChestPut, spot, 0);
        game.Messages.ShouldContain("There is no room in there.");
    }

    /// <summary>A song asked for from a seat is answered, not silently dropped.</summary>
    [Test]
    public void SongsAreNotPlayedSittingDown()
    {
        player.Songs.Add("strider");
        player.Activity = PlayerActivity.Sitting;

        game.Send(player, CommandKind.PlaySong, text: "strider");

        game.Messages.ShouldContain("Stand up first to play.");
        player.StrideUntil.ShouldBe(0);
    }

    /// <summary>The storyteller leaves a place on the board for a bounty.</summary>
    [Test]
    public void TheBoardAsksForThreeThingsAtMost()
    {
        game.Arrive("rowan", "marigold", "bram", "finn");

        foreach (string villager in (string[])["rowan", "marigold", "bram"])
        {
            game.Services.Director.PostRequest(game.Context, villager, "wood", 1, "Please.").ShouldBe("Posted.");
        }

        game.Services.Director.PostRequest(game.Context, "finn", "wood", 1, "Please.").ShouldStartWith("The board is full");
        game.World.Requests.Count.ShouldBe(3);
    }

    /// <summary>No child is put where a grown-up would be reached instead of them.</summary>
    [Test]
    public void ChildrenKeepClearOfTheGrownUps()
    {
        game.World.HomeTier = 2;
        MapState home = game.State.Maps["home"] = game.Services.Generator.Interior("home", 2, game.Farm.PlaceOf("settlement", "home"));
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Map = "home";

        // Somewhere out on the floor, well away from the tiles that are kept free anyway.
        Cell stood = (from y in Enumerable.Range(1, home.Height - 2)
                      from x in Enumerable.Range(0, home.Width)
                      let cell = new Cell(x, y)
                      where ((Cell[])[new(x, y - 1), cell, new(x, y + 1)]).All(near => home.GroundAt(near) is Ground.Floor or Ground.Rug && home.ObjectAt(near) is null
                          && Math.Abs(near.X - home.Places["middle"].X) > 2 && Math.Abs(near.X - home.Places["spawn"].X) > 2)
                      select cell).First();
        rowan.X = stood.X + 0.5f;
        rowan.Y = stood.Y + 0.6f;
        rowan.Partner = player.Id;
        player.Relationship("rowan").Status = RelationshipStatus.Married;
        ChildState child = new() { Player = player.Id, Villager = "rowan", Name = "Pip", Born = 1 };
        game.World.Children.Add(child);
        game.World.Day = 100;
        List<Cell> taken = [];

        for (int roll = 0; roll < home.Width * home.Height; roll++)
        {
            game.Services.Family.NextPhase(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(roll)), home);

            taken.Add(new Cell((int)child.X, (int)child.Y));
        }

        taken.Distinct().Count().ShouldBeGreaterThan(1);
        taken.ShouldAllBe(cell => cell.X != stood.X || Math.Abs(cell.Y - stood.Y) > 1);
    }

    /// <summary>Every crop that no kitchen used now goes into a dish that can be learned and cooked.</summary>
    [Test]
    public void TheGardenDishesCanBeCooked()
    {
        ICatalog catalog = game.Services.Catalog;
        game.Arrive("marigold", "juniper");
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };

        foreach ((string dish, string crop) in (IEnumerable<(string, string)>)[("strawberry_shortcake", "strawberry"), ("radish_slaw", "radish"), ("glazed_roots", "winterroot"), ("cabbage_rolls", "frost_cabbage")])
        {
            RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == dish);
            recipe.Ingredients.ShouldContainKey(crop);

            foreach ((string item, int count) in recipe.Ingredients)
            {
                player.Inventory.Add(catalog.Items[item], count);
            }

            game.Send(player, CommandKind.Craft, text: dish);

            player.Inventory.CountOf(dish).ShouldBe(1, dish);
        }
    }

    private void Fill()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "hoe", Count = 1 };
        }
    }
}
