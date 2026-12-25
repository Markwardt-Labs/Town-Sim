namespace Markwardt.TownSim;

/// <summary>Tests of the rooms and furniture of the home, the chests that sort, recipe cards, reforging, batches lined up and the meal for the day.</summary>
internal sealed class HomeTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private MapState home = null!;

    /// <summary>Builds a cabin and stands the player in it.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        home = game.Cottage();
        game.Stand(player, home.Places["spawn"], "home");
        game.World.Money = 100000;
    }

    /// <summary>A room is built from gold and materials, puts its fixture in the home, and a second level needs the first.</summary>
    [Test]
    public void ARoomIsBuiltOnceItsLevelBeforeIsDone()
    {
        RoomInfo cellar = game.Services.Catalog.Rooms.First(room => room.Id == "cellar_1");
        game.Send(player, CommandKind.Room, text: "cellar_2");
        game.World.Rooms.ShouldBeEmpty();

        game.Send(player, CommandKind.Room, text: "cellar_1");
        game.World.Rooms.ShouldBeEmpty();
        game.Messages.ShouldContain("Not enough to build it.");

        Stock(cellar);
        game.Send(player, CommandKind.Room, text: "cellar_1");

        game.World.Rooms["cellar"].ShouldBe(1);
        home.Objects.Values.ShouldContain(found => found.Item == "cellar_hatch");
        game.World.Money.ShouldBe(100000 - cellar.Gold);
        game.World.Total("rooms").ShouldBe(1);
    }

    /// <summary>A room needs a house big enough for it.</summary>
    [Test]
    public void ABiggerHouseIsNeededForTheBiggerRooms()
    {
        RoomInfo attic = game.Services.Catalog.Rooms.First(room => room.Id == "attic_1");
        Stock(attic);
        game.Send(player, CommandKind.Room, text: "attic_1");

        game.World.Rooms.ShouldBeEmpty();
        game.Messages.ShouldContain("The house is too small.");
    }

    /// <summary>The cellar's store holds more the deeper it goes, and a fixture of the house is not taken up.</summary>
    [Test]
    public void TheCellarDeepens()
    {
        Stock(game.Services.Catalog.Rooms.First(room => room.Id == "cellar_1"));
        game.Send(player, CommandKind.Room, text: "cellar_1");
        Cell hatch = home.CellAt(home.Objects.First(pair => pair.Value.Item == "cellar_hatch").Key);
        game.Stand(player, new Cell(hatch.X, hatch.Y + 1), "home");
        game.Send(player, CommandKind.Interact, hatch);

        home.ObjectAt(hatch)!.Contents!.Count.ShouldBe(48);

        game.World.HomeTier = 2;
        Stock(game.Services.Catalog.Rooms.First(room => room.Id == "cellar_2"));
        game.Send(player, CommandKind.Room, text: "cellar_2");

        home.ObjectAt(hatch)!.Contents!.Count.ShouldBe(96);
    }

    /// <summary>Four pieces of a set in the home turn its bonus on, and taking one away turns it off.</summary>
    [Test]
    public void AFurnishedSetGivesItsBonus()
    {
        FurnitureSet set = game.Services.Catalog.FurnitureSets.First(known => known.Id == "rustic");
        int before = game.Context.Bonus(player, set.Bonus.Effect);

        foreach ((string piece, int slot) in set.Pieces.Take(set.Needed).Select((piece, slot) => (piece, slot)))
        {
            home.Objects[home.Index(home.OpenNear(new Cell(3 + slot, 4)))] = new MapObject { Kind = ObjectKind.Placed, Item = piece, Health = 1 };
        }

        game.Context.Furnish();

        game.World.Furnished.ShouldContain("rustic");
        game.World.Standing.Count.ShouldBe(set.Needed);
        game.Context.Bonus(player, set.Bonus.Effect).ShouldBe(before + set.Bonus.Amount);
        game.World.Total("sets_done").ShouldBe(1);

        home.Objects.Remove(home.Objects.First(pair => pair.Value.Item == set.Pieces[0]).Key);
        game.Context.Furnish();

        game.World.Furnished.ShouldNotContain("rustic");
        game.World.Standing.ShouldNotContain(set.Pieces[0]);
        game.World.Matched.ShouldContain("rustic");
    }

    /// <summary>The smith takes a setting out and puts a different one in, for gold and bars.</summary>
    [Test]
    public void ReforgingChangesTheSetting()
    {
        game.Arrive("bram");
        player.Visiting = "bram";
        player.Enchants["rod"] = "lure";
        ReforgeInfo cost = game.Services.Catalog.Reforging;

        game.Send(player, CommandKind.Reforge, text: "rod");
        player.Enchants["rod"].ShouldBe("lure");

        foreach ((string item, int count) in cost.Materials)
        {
            game.Context.Give(player, item, count);
        }

        game.Send(player, CommandKind.Reforge, text: "rod");

        player.Enchants["rod"].ShouldNotBe("lure");
        game.Services.Catalog.Enchants.First(known => known.Id == player.Enchants["rod"]).Tool.ShouldBe("rod");
        game.World.Total("reforged").ShouldBe(1);
        game.World.Money.ShouldBe(100000 - cost.Gold);
    }

    /// <summary>A recipe card teaches its dish once and is used up.</summary>
    [Test]
    public void ACardTeachesItsRecipe()
    {
        (string card, string dish) = game.Services.Catalog.Cards.First();
        game.Hold(player, card);
        game.Send(player, CommandKind.Use, new Cell((int)player.X, (int)player.Y));

        game.World.Taught.ShouldContain(dish);
        player.Inventory.CountOf(card).ShouldBe(0);
        game.World.Total("recipes_found").ShouldBe(1);

        game.Hold(player, card);
        game.Send(player, CommandKind.Use, new Cell((int)player.X, (int)player.Y));

        game.Messages.ShouldContain("You know it already.");
        player.Inventory.CountOf(card).ShouldBe(1);
    }

    /// <summary>A found dish cannot be cooked until it has been found, however many ingredients there are.</summary>
    [Test]
    public void FoundDishesWaitToBeFound()
    {
        RecipeInfo found = game.Services.Catalog.Recipes.First(recipe => recipe.Found);
        found.Taught(game.State).ShouldBeFalse();

        game.World.Taught.Add(found.Output);

        found.Taught(game.State).ShouldBeTrue();
    }

    /// <summary>A legendary piece asks for its favor as well as its teacher, wherever that favor is done.</summary>
    [Test]
    public void ALegendaryRecipeWaitsForItsFavor()
    {
        RecipeInfo legend = game.Services.Catalog.Recipes.First(recipe => recipe.Quest is not null);
        game.Arrive(legend.Teacher!);
        game.State.Villagers[legend.Teacher!].HomeTier = 3;
        game.World.Tasks.Remove(legend.Quest!);

        legend.Taught(game.State).ShouldBeFalse();

        game.World.Tasks.Add(legend.Quest!);

        legend.Taught(game.State).ShouldBeTrue();
    }

    /// <summary>A labelled chest keeps only what it is marked for, and a sorting chest the kind of it.</summary>
    [Test]
    public void SortingChestsKeepToTheirMark()
    {
        MapObject labelled = new() { Kind = ObjectKind.Placed, Item = "label_chest", Health = 1 };
        MapObject sorting = new() { Kind = ObjectKind.Placed, Item = "sorting_chest", Health = 1 };
        ICatalog catalog = game.Services.Catalog;

        labelled.Admits(catalog, "wood").ShouldBeTrue();

        labelled.Text = "wood";
        sorting.Text = "carp";

        labelled.Admits(catalog, "wood").ShouldBeTrue();
        labelled.Admits(catalog, "stone").ShouldBeFalse();
        sorting.Admits(catalog, "salmon").ShouldBeTrue();
        sorting.Admits(catalog, "wood").ShouldBeFalse();
    }

    /// <summary>A vault draws in what suits it from the chests nearby and leaves the rest.</summary>
    [Test]
    public void AVaultDrawsInWhatSuits()
    {
        Cell vault = home.OpenNear(new Cell(4, 4));
        Cell chest = home.OpenNear(new Cell(vault.X + 2, vault.Y));
        home.Objects[home.Index(vault)] = new MapObject { Kind = ObjectKind.Placed, Item = "sorting_vault", Health = 1, Text = "carp", Contents = [.. Enumerable.Repeat<ItemStack?>(null, 72)] };
        home.Objects[home.Index(chest)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1, Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
        home.ObjectAt(chest)!.Contents!.Add(game.Services.Catalog.Items["salmon"], 3);
        home.ObjectAt(chest)!.Contents!.Add(game.Services.Catalog.Items["wood"], 5);
        game.Stand(player, new Cell(vault.X, vault.Y + 1), "home");

        game.Send(player, CommandKind.Gather, vault);

        home.ObjectAt(vault)!.Contents!.CountOf("salmon").ShouldBe(3);
        home.ObjectAt(chest)!.Contents!.CountOf("salmon").ShouldBe(0);
        home.ObjectAt(chest)!.Contents!.CountOf("wood").ShouldBe(5);
    }

    /// <summary>A vault leaves the stems in a vase where they were arranged, as a chest's page does.</summary>
    [Test]
    public void AVaultLeavesAVaseAlone()
    {
        Cell vault = home.OpenNear(new Cell(4, 4));
        Cell vase = home.OpenNear(new Cell(vault.X + 2, vault.Y));
        home.Objects[home.Index(vault)] = new MapObject { Kind = ObjectKind.Placed, Item = "sorting_vault", Health = 1, Text = "tulip", Contents = [.. Enumerable.Repeat<ItemStack?>(null, 72)] };
        home.Objects[home.Index(vase)] = new MapObject { Kind = ObjectKind.Placed, Item = "posy_jar", Health = 1, Contents = [new ItemStack { Item = "tulip", Count = 1 }, null, null] };
        game.Stand(player, new Cell(vault.X, vault.Y + 1), "home");

        game.Send(player, CommandKind.Gather, vault);

        home.ObjectAt(vase)!.Blooms.ShouldBe(["tulip"]);
        home.ObjectAt(vault)!.Contents!.CountOf("tulip").ShouldBe(0);
    }

    /// <summary>A vault leaves what is set out for sale on a stand and what a golem has gathered.</summary>
    [Test]
    public void AVaultLeavesAStandAndAGolemAlone()
    {
        Cell vault = home.OpenNear(new Cell(4, 4));
        Cell stand = home.OpenNear(new Cell(vault.X + 2, vault.Y));
        home.Objects[home.Index(vault)] = new MapObject { Kind = ObjectKind.Placed, Item = "sorting_vault", Health = 1, Text = "carp", Contents = [.. Enumerable.Repeat<ItemStack?>(null, 72)] };
        game.Stand(player, new Cell(vault.X, vault.Y + 1), "home");

        foreach (string store in (string[])["farm_stand", "harvest_golem"])
        {
            home.Objects[home.Index(stand)] = new MapObject { Kind = ObjectKind.Placed, Item = store, Health = 1, Contents = [new ItemStack { Item = "salmon", Count = 2 }] };

            game.Send(player, CommandKind.Gather, vault);

            home.ObjectAt(stand)!.Contents!.CountOf("salmon").ShouldBe(2, store);
            home.ObjectAt(vault)!.Contents!.CountOf("salmon").ShouldBe(0, store);
        }
    }

    /// <summary>A store with more places than a pack gives up what lies in its last ones, and takes nothing asked from a place it does not have.</summary>
    [Test]
    public void AStoreBiggerThanAPackGivesUpItsLastPlaces()
    {
        Cell spot = home.OpenNear(new Cell(4, 4));
        List<ItemStack?> contents = [.. Enumerable.Repeat<ItemStack?>(null, 54)];
        contents[53] = new ItemStack { Item = "stone", Count = 7 };
        home.Objects[home.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "sorting_chest", Health = 1, Contents = contents };
        game.Stand(player, new Cell(spot.X, spot.Y + 1), "home");

        game.Send(player, CommandKind.ChestTake, spot, number: 54);
        game.Send(player, CommandKind.ChestTake, spot, number: -1);
        contents[53]!.Count.ShouldBe(7);

        game.Send(player, CommandKind.ChestTake, spot, number: 53);

        contents[53].ShouldBeNull();
        player.Inventory.CountOf("stone").ShouldBe(7);

        game.Send(player, CommandKind.ChestPut, spot, number: 36);
        game.Send(player, CommandKind.ChestPut, spot, number: player.Inventory.FindIndex(stack => stack?.Item == "stone"));

        contents.CountOf("stone").ShouldBe(7);
        player.Inventory.CountOf("stone").ShouldBe(0);
    }

    /// <summary>Marking a chest takes the item held, and holding nothing wipes it.</summary>
    [Test]
    public void AChestIsMarkedWithWhatIsHeld()
    {
        Cell spot = home.OpenNear(new Cell(4, 4));
        home.Objects[home.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "label_chest", Health = 1, Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
        game.Stand(player, new Cell(spot.X, spot.Y + 1), "home");
        game.Hold(player, "stone");

        game.Send(player, CommandKind.Label, spot);
        home.ObjectAt(spot)!.Text.ShouldBe("stone");

        game.Hold(player, null);
        game.Send(player, CommandKind.Label, spot);
        home.ObjectAt(spot)!.Text.ShouldBeNull();
    }

    /// <summary>A trophy shelf takes trophies only, and a mount fish only.</summary>
    [Test]
    public void StandsTakeWhatTheyAreFor()
    {
        ICatalog catalog = game.Services.Catalog;
        string trophy = catalog.Bosses[0].Trophy;

        game.Services.Displays.Fits(catalog, "trophy_shelf", trophy).ShouldBeTrue();
        game.Services.Displays.Fits(catalog, "trophy_shelf", "carp").ShouldBeFalse();
        game.Services.Displays.Fits(catalog, "fish_mount", "carp").ShouldBeTrue();
        game.Services.Displays.Fits(catalog, "fish_mount", "wood").ShouldBeFalse();
        game.Services.Displays.Fits(catalog, "curio_case", "diamond").ShouldBeTrue();
        game.Services.Displays.Fits(catalog, "pedestal", "wood").ShouldBeTrue();
    }

    /// <summary>The big tanks hold more fish than the aquarium and take the decor that dresses them.</summary>
    [Test]
    public void BigTanksHoldMore()
    {
        ICatalog catalog = game.Services.Catalog;

        catalog.Tanks["reef_tank"].ShouldBeGreaterThan(catalog.Tanks["large_aquarium"]);
        catalog.Tanks["large_aquarium"].ShouldBeGreaterThan(catalog.Tanks["aquarium"]);
        game.Services.Displays.Houses(catalog, "reef_tank", "carp").ShouldBeTrue();
        game.Services.Displays.Houses(catalog, "reef_tank", "tank_castle").ShouldBeTrue();
        game.Services.Displays.Houses(catalog, "terrarium", "tank_castle").ShouldBeFalse();
    }

    /// <summary>Batches line up behind the one at work, up to three in all, and each begins as the last is collected.</summary>
    [Test]
    public void BatchesLineUpInAMachine()
    {
        MachineRecipe recipe = game.Services.Catalog.Machines.First(known => known.Machine == "preserves_jar" && known.Input is not null);
        Cell spot = home.OpenNear(new Cell(4, 4));
        MapObject jar = new() { Kind = ObjectKind.Placed, Item = "preserves_jar", Health = 1 };
        home.Objects[home.Index(spot)] = jar;
        game.Stand(player, new Cell(spot.X, spot.Y + 1), "home");
        game.Hold(player, recipe.Input, recipe.InputCount * 5);

        for (int times = 0; times < 4; times++)
        {
            game.Send(player, CommandKind.Interact, spot);
        }

        jar.Making.ShouldNotBeNull();
        jar.Queue!.Count.ShouldBe(2);
        game.World.Total("queued").ShouldBe(2);
        game.Messages.ShouldContain("Three batches are lined up.");

        jar.Age = 0;
        game.Send(player, CommandKind.Interact, spot);

        jar.Making.ShouldNotBeNull();
        jar.Queue!.Count.ShouldBe(1);
    }

    /// <summary>The meal for the day is the dearest dish the pack and the stove allow, and cooking it counts.</summary>
    [Test]
    public void TheMealForTheDayIsTheBestThatCanBeCooked()
    {
        game.Hold(player, null);
        home.Objects[home.Index(home.OpenNear(new Cell((int)player.X + 1, (int)player.Y)))] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        RecipeInfo dish = game.Services.Catalog.Recipes.First(recipe => recipe.Taught(game.State) && recipe.KnownBy(game.State) && recipe.Cooking == 0 && recipe.Renown == 0 && game.Services.Catalog.StationOf(recipe) == "campfire" && game.Services.Catalog.Items[recipe.Output].Kind == ItemKind.Food);

        game.Services.Catalog.PrepOf(game.State, player).ShouldBeNull();

        foreach ((string item, int count) in dish.Ingredients)
        {
            game.Context.Give(player, item, count);
        }

        game.Services.Catalog.PrepOf(game.State, player).ShouldNotBeNull();
        game.Send(player, CommandKind.Prep);

        player.Inventory.CountOf(dish.Output).ShouldBeGreaterThan(0);
        game.World.Total("prepped").ShouldBe(1);
    }

    /// <summary>A fond pet and a farm animal rest better with furniture to rest in.</summary>
    [Test]
    public void AnimalsGetFonderWithComfort()
    {
        game.State.Animals.Add(new AnimalState { Id = 1, Kind = "cow", Name = "Daisy", Fed = true, Affection = 10 });
        game.Farm.Objects[game.Farm.Index(game.Farm.OpenNear(new Cell(20, 30)))] = new MapObject { Kind = ObjectKind.Placed, Item = "feed_trough", Health = 1 };

        game.Services.Ranch.NewDay(game.Context);

        game.State.Animals[0].Affection.ShouldBeGreaterThan(10);
    }

    /// <summary>Every kind of farm animal has words of its own, which change with how fond it is.</summary>
    [Test]
    public void FarmAnimalsHaveTheirOwnWords()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (string kind in catalog.Animals.Keys)
        {
            catalog.AnimalBarks.Count(bark => bark.Kind == kind).ShouldBeGreaterThanOrEqualTo(4, kind);
        }

        AnimalState cow = new() { Id = 3, Kind = "cow", Name = "Daisy", Affection = 150 };
        string? first = game.Context.Bark(player, cow);
        string? second = game.Context.Bark(player, cow);

        first.ShouldNotBeNull();
        first.ShouldNotBe(second);
        first.ShouldContain("Daisy");
    }

    private void Stock(RoomInfo room)
    {
        foreach ((string item, int count) in room.Materials)
        {
            game.Context.Give(player, item, count);
        }
    }
}
