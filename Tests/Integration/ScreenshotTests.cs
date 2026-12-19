namespace Markwardt.TownSim;

/// <summary>Takes pictures of places in the game when asked to, so that what was drawn can be looked at: set SHOT_DIR to a folder and run under a virtual display, as `SHOT_DIR=/tmp/shots xvfb-run -a godot --path . --run-tests=ScreenshotTests --quit-on-finish`. Without it the test does nothing.</summary>
internal sealed class ScreenshotTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Photographs the open sea, each island's landing and boss lair, the outposts built up to their halls.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    public async Task TheFarPlacesAreShot()
    {
        if (System.Environment.GetEnvironmentVariable("SHOT_DIR") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        TestGame game = new();
        game.Arrive("bram", "halvard");
        game.State.Phase = DayPhase.Morning;
        game.World.Count("ship_level", 2);

        foreach (string work in (string[])["harbor", "lift"])
        {
            game.World.Underway = work;
            game.World.UnderwayDue = game.World.Day;
            game.Services.Inventions.NewDay(game.Context);
        }

        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();

        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            game.World.Cleared.Add(island.Hull);
        }

        List<(string Name, string Map, Cell Spot)> places = [("sea_port", "sea", game.Services.Actions.Map(game.Context, "sea").Places["spawn"]), ("sea_drift", "sea", game.Services.Actions.Map(game.Context, "sea").Places["drift"])];

        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            MapState map = game.Services.Actions.Map(game.Context, island.Id);

            foreach (OutpostInfo level in island.Outpost)
            {
                foreach ((string item, int count) in level.Materials)
                {
                    game.Player.Inventory.Add(game.Services.Catalog.Items[item], count);
                }

                game.World.Money += level.Gold;
                game.Services.Islands.Raise(game.Context, game.Player, map, map.Places["camp"]);
            }

            places.Add(($"{island.Id}_landing", island.Id, island.Spawn));
            places.Add(($"{island.Id}_camp", island.Id, map.Places["camp"]));
            places.Add(($"{island.Id}_boss", island.Id, map.Places["boss"]));
        }

        MapState sea = game.State.Maps["sea"];
        Cell port = sea.Places["spawn"];
        game.State.Enemies.RemoveAll(enemy => enemy.Map == "sea");
        game.Services.Combat.Spawn(game.Context, "kraken", sea, new Cell(port.X + 6, port.Y - 8));
        game.Services.Combat.Spawn(game.Context, "ghost_ship", sea, new Cell(port.X - 7, port.Y - 8));
        game.Services.Combat.Spawn(game.Context, "sea_serpent", sea, new Cell(port.X + 1, port.Y - 11));
        sea.Objects[sea.Index(new Cell(port.X - 9, port.Y - 4))] = new MapObject { Kind = ObjectKind.Scenery, Item = "merchant_ship", Health = 1 };
        places.Add(("sea_fleet", "sea", new Cell(port.X, port.Y)));
        places.Add(("deep_lift", "mine25", new Cell(15, 7)));
        places.Add(("harbor_and_lift", "overworld", game.Farm.At("settlement", 42, 7)));

        foreach ((string name, string map, Cell spot) in places)
        {
            game.Services.Actions.Travel(game.Context, game.Player, map, spot);
            await TestScene.Frames();
            screen._Process(0.02);
            await TestScene.Frames();
            screen._Process(0.02);
            await TestScene.Frames();
            TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, name + ".png"));
        }

        screen.QueueFree();
        await TestScene.Frames();
    }
}
