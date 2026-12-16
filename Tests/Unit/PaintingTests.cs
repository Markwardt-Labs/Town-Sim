namespace Markwardt.TownSim;

/// <summary>Tests of painting at the easel: what is caught, what it costs, where pictures hang and who cares.</summary>
internal sealed class PaintingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell easel = TestAt.Of("settlement", 30, 30);

    /// <summary>A finished picture uses up a canvas and shows the view as the season has it.</summary>
    [Test]
    public void APictureTakesACanvasAndShowsTheViewInItsSeason()
    {
        TestGame game = Set();

        Paint(game, game.Player);

        game.Player.Inventory.CountOf("painting_settlement_spring").ShouldBe(1);
        game.Player.Inventory.CountOf("canvas").ShouldBe(2);
        game.World.Paintings.ShouldBe(["painting_settlement_spring"]);
        game.World.Total("views_painted").ShouldBe(1);
        game.World.Total("pictures_painted").ShouldBe(1);
    }

    /// <summary>Painting takes a while, and the canvas is not spent until it ends.</summary>
    [Test]
    public void ThePainterHoldsStillAndWorksForAWhile()
    {
        TestGame game = Set();

        game.Send(game.Player, CommandKind.Interact, easel);

        game.Player.Act.ShouldBe(PlayerAct.Painting);
        game.Player.Easel.ShouldBe(easel);
        game.Run(game.Services.Easels.Seconds - 1);
        game.Player.Inventory.CountOf("canvas").ShouldBe(3);
    }

    /// <summary>Walking away stops the painting and costs nothing.</summary>
    [Test]
    public void WalkingOffKeepsTheCanvas()
    {
        TestGame game = Set();

        game.Send(game.Player, CommandKind.Interact, easel);
        game.Walk(game.Player, 0, 1);
        game.Run(0.5f);
        game.Walk(game.Player, 0, 0);
        game.Run(10);

        game.Player.Inventory.CountOf("canvas").ShouldBe(3);
        game.World.Paintings.ShouldBeEmpty();
    }

    /// <summary>An easel taken up part way leaves no picture and costs nothing.</summary>
    [Test]
    public void TakingTheEaselAwayKeepsTheCanvas()
    {
        TestGame game = Set();

        game.Send(game.Player, CommandKind.Interact, easel);
        game.Farm.Objects.Remove(game.Farm.Index(easel));
        game.Run(10);

        game.Player.Inventory.CountOf("canvas").ShouldBe(3);
        game.World.Paintings.ShouldBeEmpty();
    }

    /// <summary>A farmer finishes no more than two pictures in a day.</summary>
    [Test]
    public void TwoPicturesADayAreEnough()
    {
        TestGame game = Set();

        Paint(game, game.Player);
        Paint(game, game.Player);
        game.Send(game.Player, CommandKind.Interact, easel);

        game.Player.Act.ShouldBe(PlayerAct.None);
        game.Messages.ShouldContain("Your eye is tired. Paint again tomorrow.");
        game.Player.Inventory.CountOf("canvas").ShouldBe(1);

        game.World.Day++;
        Paint(game, game.Player);
        game.Player.Inventory.CountOf("canvas").ShouldBe(0);
    }

    /// <summary>Without a blank canvas there is nothing to paint on.</summary>
    [Test]
    public void WithoutACanvasNothingIsBegun()
    {
        TestGame game = Set();
        game.Player.Inventory.Remove("canvas", 3).ShouldBeTrue();

        game.Send(game.Player, CommandKind.Interact, easel);

        game.Player.Act.ShouldBe(PlayerAct.None);
        game.Messages.ShouldContain(message => message.StartsWith("You need a blank canvas", StringComparison.Ordinal));
    }

    /// <summary>Only one farmer paints at an easel at a time.</summary>
    [Test]
    public void OneEaselTakesOnePainter()
    {
        TestGame game = Set();
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        game.Stand(bo, new Cell(easel.X - 1, easel.Y));
        bo.Inventory[20] = new ItemStack { Item = "canvas", Count = 1 };

        game.Send(game.Player, CommandKind.Interact, easel);
        game.Send(bo, CommandKind.Interact, easel);

        bo.Act.ShouldBe(PlayerAct.None);
        game.Messages.ShouldContain("Someone is already painting at this easel.");
    }

    /// <summary>Rain, evening, a rainbow and an aurora each give a picture of their own.</summary>
    [Test]
    public void TheHourAndTheSkyMakeRarerPictures()
    {
        Caught(game => game.State.Phase = DayPhase.Evening).ShouldBe("painting_settlement_dusk");
        Caught(game => game.World.Weather = Weather.Rain).ShouldBe("painting_settlement_rain");
        Caught(game => game.World.Weather = Weather.Storm).ShouldBe("painting_settlement_rain");
        Caught(game =>
        {
            game.World.Sky = SkyEvent.Rainbow;
            game.State.Phase = DayPhase.Afternoon;
        }).ShouldBe("painting_settlement_rainbow");
        Caught(game =>
        {
            game.World.Day = 85;
            game.World.Sky = SkyEvent.Aurora;
            game.State.Phase = DayPhase.Evening;
        }).ShouldBe("painting_settlement_aurora");
        // A winter evening with a quiet sky has no sunset of its own.
        Caught(game =>
        {
            game.World.Day = 85;
            game.State.Phase = DayPhase.Evening;
        }).ShouldBe("painting_settlement_winter");
    }

    /// <summary>A view under a roof takes no notice of the weather or the hour.</summary>
    [Test]
    public void UnderARoofOnlyTheSeasonTells()
    {
        TestGame game = Set();
        game.Services.Actions.Map(game.Context, "home");
        MapState home = game.State.Maps["home"];
        Cell stood = new(4, 4);
        home.Objects[home.Index(stood)] = new MapObject { Kind = ObjectKind.Placed, Item = "easel", Health = 1 };
        game.Stand(game.Player, new Cell(3, 4), "home");
        game.World.Weather = Weather.Rain;
        game.State.Phase = DayPhase.Evening;

        game.Send(game.Player, CommandKind.Interact, stood);
        game.Run(7);

        game.Player.Inventory.CountOf("painting_home_spring").ShouldBe(1);
    }

    /// <summary>An easel can be set down and painted from on every view in the catalog.</summary>
    [Test]
    public void EveryViewHasSomewhereToStandAnEasel()
    {
        foreach (ViewInfo view in new TestServices().Catalog.Views)
        {
            TestGame game = Set();
            game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = game.At("settlement", 2, 28).X, Y = game.At("settlement", 2, 28).Y, Width = 5, Height = 3 });

            if (game.State.MapOf(view.Id) is null)
            {
                game.Services.Actions.Map(game.Context, view.Id);
            }

            MapState map = game.State.MapOf(view.Id)!;
            game.State.Enemies.RemoveAll(enemy => enemy.Map == map.Id);
            bool placed = false;

            foreach (Cell target in map.CellsOf(view.Id).Where(cell => cell.X >= 2 && cell.X < map.Width - 1 && cell.Y >= 1 && cell.Y < map.Height - 1))
            {
                Cell stood = target with { X = target.X - 1 };

                if (map.IsBlocked(target) || map.IsBlocked(stood) || map.AreaAt(target) != view.Id || map.AreaAt(stood) != view.Id)
                {
                    continue;
                }

                game.Stand(game.Player, stood, view.Id);
                game.Hold(game.Player, "easel");
                game.Use(game.Player, target);

                if (map.ObjectAt(target)?.Item == "easel")
                {
                    game.Send(game.Player, CommandKind.Interact, target);
                    placed = true;
                    break;
                }
            }

            placed.ShouldBeTrue(view.Id);
            game.Run(7);

            game.Player.Inventory.CountOf(view.Painting(PaintingMood.Spring)).ShouldBe(1, view.Id);
        }
    }

    /// <summary>A place with no view says so and starts nothing.</summary>
    [Test]
    public void SomePlacesHaveNoView()
    {
        TestGame game = Set();
        game.Services.Actions.Map(game.Context, "house_juniper");
        MapState house = game.State.Maps["house_juniper"];
        Cell stood = new(5, 5);
        house.Objects[house.Index(stood)] = new MapObject { Kind = ObjectKind.Placed, Item = "easel", Health = 1 };
        game.Stand(game.Player, new Cell(4, 5), "house_juniper");

        game.Send(game.Player, CommandKind.Interact, stood);

        game.Player.Act.ShouldBe(PlayerAct.None);
        game.Messages.ShouldContain("There is nothing here that wants painting.");
    }

    /// <summary>The fifth view and the last one each bring a letter and an achievement.</summary>
    [Test]
    public void TheFifthViewAndTheLastBringMail()
    {
        TestGame game = Set();
        List<ViewInfo> views = [.. game.Services.Catalog.Views.Where(view => view.Id != "settlement")];

        foreach (ViewInfo view in views.Take(4))
        {
            game.World.Paintings.Add(view.Painting(PaintingMood.Summer));
            game.World.Count("views_painted");
        }

        Paint(game, game.Player);

        game.World.Letters.ShouldContain(letter => letter.Gift == "canvas" && letter.Count == 3);
        game.World.Achievements.ShouldContain("sketches");

        TestGame last = Set();

        foreach (ViewInfo view in views)
        {
            last.World.Paintings.Add(view.Painting(PaintingMood.Summer));
            last.World.Count("views_painted");
        }

        Paint(last, last.Player);

        last.World.Letters.ShouldContain(letter => letter.Gift == "gilded_palette");
        last.World.Achievements.ShouldContain("landscapes");
    }

    /// <summary>A picture hangs on an indoor wall, can be looked at and is taken down again.</summary>
    [Test]
    public void APictureHangsIndoorsAndComesDownAgain()
    {
        TestGame game = Set();
        game.Hold(game.Player, "painting_forest_fall");
        game.Use(game.Player, TestAt.Of("settlement", 29, 30));

        game.Messages.ShouldContain("A painting would not last out of doors. Hang it indoors.");
        game.Player.Held.ShouldBe("painting_forest_fall");

        game.Services.Actions.Map(game.Context, "home");
        MapState home = game.State.Maps["home"];
        Cell wall = new(4, 1);
        home.HangsAt(wall).ShouldBeTrue();
        home.HangsAt(new Cell(4, 0)).ShouldBeFalse();
        game.Stand(game.Player, new Cell(4, 2), "home");

        game.Send(game.Player, CommandKind.Use, wall);
        game.Run(0.5f);

        home.ObjectAt(wall)!.Item.ShouldBe("painting_forest_fall");
        game.Player.Held.ShouldBeNull();
        home.Furnishings().ShouldNotContain(piece => piece.Cell.X == wall.X && piece.Cell.Y <= wall.Y);

        game.Send(game.Player, CommandKind.Interact, wall);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenPainting && happened.Text == "painting_forest_fall");

        game.Hold(game.Player, "axe");
        game.Send(game.Player, CommandKind.Use, wall);
        game.Run(2);

        home.ObjectAt(wall).ShouldBeNull();
        (game.Player.Inventory.CountOf("painting_forest_fall") + game.State.Drops.Count(drop => drop.Item == "painting_forest_fall" && drop.Y > 2)).ShouldBe(1);
    }

    /// <summary>Pictures stay on the wall when the home grows.</summary>
    [Test]
    public void AGrownHomeKeepsItsPicturesOnTheWall()
    {
        TestGame game = Set();
        game.Services.Actions.Map(game.Context, "home");
        MapState old = game.State.Maps["home"];
        old.Objects[old.Index(new Cell(4, 1))] = new MapObject { Kind = ObjectKind.Placed, Item = "painting_coast_summer", Health = 1 };
        game.World.Money = 100000;
        int slot = 20;

        foreach ((string item, int count) in game.Services.Catalog.Projects.Single(project => project.Id == "home_1").Materials)
        {
            game.Player.Inventory[slot++] = new ItemStack { Item = item, Count = count };
        }

        game.Send(game.Player, CommandKind.Build, text: "home_1");

        MapState fresh = game.State.Maps["home"];
        (int index, _) = fresh.Objects.Single(pair => pair.Value.Item == "painting_coast_summer");
        fresh.HangsAt(fresh.CellAt(index)).ShouldBeTrue();
    }

    /// <summary>A neighbor likes any picture, and one of a view they admire much more.</summary>
    [Test]
    public void NeighborsPrizeAViewTheyAreFondOf()
    {
        TestGame game = Set();

        game.Services.Social.Appeal(game.Context, "finn", "painting_river_winter").ShouldBe(80);
        game.Services.Social.Appeal(game.Context, "finn", "painting_dunes_winter").ShouldBe(45);
        game.Services.Catalog.Items["painting_river_winter"].IsGift.ShouldBeTrue();
    }

    /// <summary>Paintings are never asked for or posted by the director.</summary>
    [Test]
    public void TheStorytellerNeitherAsksForNorSendsPictures()
    {
        TestGame game = Set();
        game.Arrive("rowan");

        game.Services.Director.PostRequest(game.Context, "rowan", "painting_river_winter", 1, "x").ShouldBe("That item cannot be requested.");
        game.Services.Director.SendLetter(game.Context, "A", "hello", "painting_river_winter").ShouldStartWith("Sent without the gift");
    }

    /// <summary>Every picture is drawn, and every neighbor admires some view.</summary>
    [Test]
    public void EveryPictureHasAllItsArtAndEveryAdmirerIsANeighbor()
    {
        Catalog catalog = new();
        Dictionary<string, float[]> atlas = JsonSerializer.Deserialize<Dictionary<string, float[]>>(Godot.FileAccess.GetFileAsString("res://Assets/Atlas.json"))!;

        foreach (string painting in catalog.Paintings.Keys)
        {
            atlas.ShouldContainKey("item_" + painting);
            atlas.ShouldContainKey(painting);
            atlas.ShouldContainKey(painting + "_wall");
            atlas.ShouldContainKey("view_" + painting);
        }

        foreach (ViewInfo view in catalog.Views)
        {
            view.Admirers.ShouldAllBe(villager => catalog.Villager(villager) != null);
        }

        catalog.Villagers.Select(villager => villager.Id).Except(catalog.Views.SelectMany(view => view.Admirers)).ShouldBeEmpty();
    }

    /// <summary>Stands a farmer before an easel on a clear patch of the farm, with canvas to spare.</summary>
    /// <returns>The game.</returns>
    private TestGame Set()
    {
        TestGame game = new();
        game.Clear(game.Farm, easel);
        game.Farm.Objects[game.Farm.Index(easel)] = new MapObject { Kind = ObjectKind.Placed, Item = "easel", Health = 1 };
        game.Stand(game.Player, new Cell(easel.X, easel.Y + 1));
        game.World.Weather = Weather.Sunny;
        game.World.Sky = SkyEvent.None;
        game.Player.Inventory[20] = new ItemStack { Item = "canvas", Count = 3 };
        return game;
    }

    /// <summary>Paints a picture from the easel, waiting until it is done.</summary>
    /// <param name="game">The game.</param>
    /// <param name="player">The painter.</param>
    private void Paint(TestGame game, PlayerState player)
    {
        game.Send(player, CommandKind.Interact, easel);
        game.Run(game.Services.Easels.Seconds + 0.5f);
    }

    /// <summary>Paints under a sky and says which picture was caught.</summary>
    /// <param name="arrange">What to set up before painting.</param>
    /// <returns>The picture's item.</returns>
    private string Caught(Action<TestGame> arrange)
    {
        TestGame game = Set();
        arrange(game);
        Paint(game, game.Player);
        return game.World.Paintings.Single();
    }
}
