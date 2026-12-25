namespace Markwardt.TownSim;

/// <summary>Tests of walking through doors, exits and ladders, of joining and leaving, and of the clock.</summary>
internal sealed class MovingAroundTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A new player starts with an axe and a pickaxe beside the tent, and nothing else to carry.</summary>
    [Test]
    public void ANewPlayerGetsAStartingKit()
    {
        player = game.Simulation.Join("Cy");
        player.Id.ShouldBe("cy");
        player.Name.ShouldBe("Cy");
        player.Inventory.Where(slot => slot is not null).Select(slot => slot!.Item).ShouldBe(["axe", "pickaxe"]);
        game.State.AreaOf(player).ShouldBe("settlement");
        game.Services.Movement.Fits(game.Farm, player.X, player.Y).ShouldBeTrue();
    }

    /// <summary>The same name while connected gets a number, and after leaving gets the old character.</summary>
    [Test]
    public void NamesKeepTheirCharacters()
    {
        PlayerState second = game.Simulation.Join(" Ada ");
        second.Id.ShouldBe("ada 2");
        second.Name.ShouldBe("Ada 2");

        player.Fullness = 3;
        game.Simulation.Leave(player.Id);
        game.Simulation.Leave("nobody");
        player.Connected.ShouldBeFalse();
        game.Simulation.Join("ada").ShouldBeSameAs(player);
        player.Fullness.ShouldBe(3);
        player.Connected.ShouldBeTrue();

        game.Simulation.Join("").Id.ShouldBe("farmer");
        game.Simulation.Join("A very long name indeed").Name.Length.ShouldBe(16);
    }

    /// <summary>Walking moves and faces the player, and walls of the world stop them.</summary>
    [Test]
    public void WalkingMovesThePlayer()
    {
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34), 6);
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        float x = player.X;

        game.Walk(player, 1, 0);
        game.Run(0.5f);
        player.X.ShouldBe(x + 2.5f, 0.01f);
        player.Facing.ShouldBe(Direction.Right);
        player.Moving.ShouldBeTrue();

        game.Walk(player, 0, 0);
        game.Run(0.2f);
        player.Moving.ShouldBeFalse();

        player.Fullness = 0;
        x = player.X;
        game.Walk(player, -1, 0);
        game.Run(1);
        player.X.ShouldBe(x - 3.8f, 0.01f, "an empty stomach slows the walk by one and a fifth tiles a second");
        player.Facing.ShouldBe(Direction.Left);
    }

    /// <summary>Going diagonally faces to the side, and only going mostly straight up or down faces away or toward the camera.</summary>
    [Test]
    public void DiagonalsFaceTheSide()
    {
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34), 6);
        game.Stand(player, TestAt.Of("settlement", 14, 34));

        foreach ((float x, float y, Direction faced) in ((float, float, Direction)[])[(1, 1, Direction.Right), (-1, 1, Direction.Left), (1, -1, Direction.Right), (-1, -1, Direction.Left), (0, 1, Direction.Down), (0, -1, Direction.Up), (0.2f, 1, Direction.Down), (0.2f, -1, Direction.Up), (-1, 0, Direction.Left), (1, 0.3f, Direction.Right)])
        {
            game.Walk(player, x, y);
            game.Run(0.05f);
            player.Facing.ShouldBe(faced, $"heading {x}, {y}");
            game.Stand(player, TestAt.Of("settlement", 14, 34));
        }
    }

    /// <summary>A hostile direction is clamped to a walking pace.</summary>
    [Test]
    public void WildHeadingsAreClamped()
    {
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34), 6);
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        float x = player.X;

        game.Walk(player, 1000, float.NaN);
        game.Run(0.2f);

        player.X.ShouldBe(x + 1, 0.01f);
        float.IsFinite(player.Y).ShouldBeTrue();
    }

    /// <summary>Nothing solid can be set where the cistern stair and the sky balloon set people down.</summary>
    [Test]
    public void TheStairAndBalloonLandingsStayClear()
    {
        game.State.IsDoorway(game.State.MapOf("forest")!, TestAt.Of("forest", 40, 9)).ShouldBeTrue();
        game.State.IsDoorway(game.State.MapOf("settlement")!, TestAt.Of("settlement", 59, 31)).ShouldBeTrue();
    }

    /// <summary>Nothing solid is set on the only bridge to the ranch, though a rug may lie on it.</summary>
    [Test]
    public void TheRanchBridgeStaysOpen()
    {
        Cell bridge = TestAt.Of("settlement", 51, 37);
        game.Farm.GroundAt(bridge).ShouldBe(Ground.Bridge);
        game.Stand(player, TestAt.Of("settlement", 51, 36));
        game.Hold(player, "fence", 2);

        game.Use(player, bridge);

        game.Farm.ObjectAt(bridge).ShouldBeNull();
        game.Messages.ShouldContain("That would block the way.");

        game.Hold(player, "red_rug");
        game.Use(player, bridge);
        game.Farm.ObjectAt(bridge).ShouldNotBeNull();
    }

    /// <summary>The nearest open tile is what a scan of every tile, nearest first and top to bottom among equals, would pick.</summary>
    [Test]
    public void TheNearestOpenTileIsTheNearest()
    {
        foreach (Cell wanted in (Cell[])[new(0, 0), TestAt.Of("settlement", 63, 47), TestAt.Of("settlement", 30, 20), TestAt.Of("settlement", 31, 3), TestAt.Of("settlement", 14, 34), TestAt.Of("settlement", 2, 40)])
        {
            Cell found = game.Farm.OpenNear(wanted);
            Cell expected = Enumerable.Range(0, game.Farm.Width * game.Farm.Height).Select(game.Farm.CellAt).Where(cell => !game.Farm.IsBlocked(cell))
                .OrderBy(cell => Math.Abs(cell.X - wanted.X) + Math.Abs(cell.Y - wanted.Y)).First();

            found.ShouldBe(game.Farm.IsBlocked(wanted) ? expected : wanted);
        }

        game.Clear(game.Farm, TestAt.Of("settlement", 20, 30), 3);
        Cell middle = TestAt.Of("settlement", 20, 30);
        foreach (Cell cell in (Cell[])[TestAt.Of("settlement", 19, 30), TestAt.Of("settlement", 21, 30), TestAt.Of("settlement", 20, 29), TestAt.Of("settlement", 20, 31)])
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        }

        game.Farm.Objects[game.Farm.Index(middle)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        game.Farm.OpenNear(middle).ShouldBe(TestAt.Of("settlement", 20, 28));
    }

    /// <summary>Walking up into the door of home goes inside, and the doorway leads back out.</summary>
    [Test]
    public void WalkingIntoADoorEntersTheHouse()
    {
        game.Stand(player, TestAt.Of("settlement", 22, 17));
        game.Walk(player, 0, -1);
        WalkUntil("home");
        player.Map.ShouldBe("home");

        game.Walk(player, 0, 1);
        WalkUntil("settlement");

        game.State.AreaOf(player).ShouldBe("settlement");
        player.Y.ShouldBeGreaterThan(17);
    }

    /// <summary>The mine opens once the rockslide is gone and resumes at the deepest checkpoint.</summary>
    [Test]
    public void ExitsLeadToOtherMaps()
    {
        foreach (int index in game.Farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle).Select(pair => pair.Key).ToList())
        {
            game.Farm.Objects.Remove(index);
        }

        game.Stand(player, TestAt.Edge("settlement", 31, 1));
        game.Walk(player, 0, -1);
        game.Run(0.4f);
        player.Map.ShouldBe("mine1");
        game.State.Enemies.ShouldContain(enemy => enemy.Map == "mine1");

        game.World.Count("depth", 11);
        game.Services.Actions.Travel(game.Context, player, "mine", null);
        player.Map.ShouldBe("mine10");
    }

    /// <summary>Stepping onto a ladder goes a floor deeper.</summary>
    [Test]
    public void LaddersLeadDown()
    {
        game.Services.Actions.Map(game.Context, "mine1");
        MapState mine = game.State.Maps["mine1"];
        game.State.Enemies.Clear();
        mine.Objects.Clear();
        mine.Objects[mine.Index(new Cell(15, 18))] = new MapObject { Kind = ObjectKind.LadderDown, Item = "ladder_down" };
        game.Stand(player, new Cell(15, 19), "mine1");

        game.Walk(player, 0, -1);
        game.Run(0.2f);

        player.Map.ShouldBe("mine2");
    }

    /// <summary>A player whose mine floor is gone wakes at home when they rejoin.</summary>
    [Test]
    public void RejoiningFromAGoneFloorGoesHome()
    {
        player.Map = "mine7";
        game.Simulation.Leave(player.Id);

        game.Simulation.Join("Ada").Map.ShouldBe("home");
    }

    /// <summary>Menus hold the world's own movement still only when everyone has one open, and never move the day on.</summary>
    [Test]
    public void MenusHoldTheWorldStillOnlyWhenEveryoneHasOne()
    {
        PlayerState second = game.Simulation.Join("Bo");
        game.Send(player, CommandKind.Menu, number: 1);
        game.Run(1);
        game.State.TrapSeconds.ShouldBeGreaterThan(0.9f);

        float before = game.State.TrapSeconds;
        game.Send(second, CommandKind.Menu, number: 1);
        game.Run(1);
        game.State.TrapSeconds.ShouldBe(before);

        game.Send(second, CommandKind.Menu, number: 0);
        game.Run(0.7f);
        game.State.TrapSeconds.ShouldBe(before + 0.7f, 0.01f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.State.Minutes.ShouldBe(DayPhase.Morning.Begins);
    }

    /// <summary>Nothing happens in a world with nobody in it.</summary>
    [Test]
    public void AnEmptyWorldStandsStill()
    {
        game.Simulation.Leave(player.Id);
        game.Run(100);

        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.State.TrapSeconds.ShouldBe(0);
        game.Send(player, CommandKind.Chat, text: "hello");
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.Chat);
    }

    /// <summary>Chat is trimmed, limited and signed.</summary>
    [Test]
    public void ChatIsPassedOn()
    {
        game.Send(player, CommandKind.Chat, text: "  hello  ");
        game.Send(player, CommandKind.Chat, text: "   ");
        game.Send(player, CommandKind.Chat, text: new string('x', 500));

        List<string> said = [.. game.Context.Events.Where(happened => happened.Kind == SimEventKind.Chat).Select(happened => happened.Text)];
        said.Count.ShouldBe(2);
        said[0].ShouldBe("Ada: hello");
        said[1].Length.ShouldBe(125);
    }

    /// <summary>Slots can be swapped, thrown away and selected within bounds, and tools are kept.</summary>
    [Test]
    public void TheInventoryIsArrangedByCommand()
    {
        game.Send(player, CommandKind.Swap, number: 0, other: 30);
        player.Inventory[30]!.Item.ShouldBe("hoe");
        player.Inventory[0].ShouldBeNull();
        game.Send(player, CommandKind.Swap, number: -1, other: 30);
        game.Send(player, CommandKind.Trash, number: 30);
        player.Inventory[30].ShouldNotBeNull();
        game.Send(player, CommandKind.Trash, number: 6);
        player.Inventory[6].ShouldBeNull();
        game.Send(player, CommandKind.Select, number: 3);
        game.Send(player, CommandKind.Select, number: 30);
        player.Held.ShouldBe("pickaxe");
    }

    /// <summary>A bed lies over two tiles of floor, both solid, and either puts a farmer to bed.</summary>
    [Test]
    public void ABedIsTwoTilesDeep()
    {
        game.Stand(player, new Cell(2, 4), "home");
        MapState home = game.State.Maps["home"];

        home.BedAt(new Cell(2, 2)).ShouldBe(new Cell(2, 2));
        home.BedAt(new Cell(2, 3)).ShouldBe(new Cell(2, 2));
        home.BedAt(TestAt.Of("settlement", 2, 4)).ShouldBeNull();
        game.Services.Movement.Fits(home, 2.5f, 3.6f).ShouldBeFalse();

        game.Send(player, CommandKind.Interact, new Cell(2, 3));
        game.Send(player, CommandKind.Sleep);

        player.Activity.ShouldBe(PlayerActivity.Sleeping);
    }

    /// <summary>A sprint covers more ground than a walk and costs no fullness, and ends when the feet stop.</summary>
    [Test]
    public void SprintingIsQuickerThanWalking()
    {
        Cell start = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, start, 4);

        float Covered(int hurry)
        {
            game.Stand(player, start);
            float from = player.X;
            game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Move, X = 1, Number = hurry });
            game.Run(0.4f);
            return player.X - from;
        }

        float walked = Covered(0);
        player.Sprinting.ShouldBeFalse();
        int fullness = player.Fullness;

        float ran = Covered(1);

        player.Sprinting.ShouldBeTrue();
        ran.ShouldBe(walked * 7 / 5, 0.1f);
        player.Fullness.ShouldBe(fullness);

        game.Walk(player, 0, 0);
        game.Run(0.1f);
        player.Sprinting.ShouldBeFalse();
    }

    /// <summary>Only someone on their own feet on dry land goes any faster for sprinting.</summary>
    [Test]
    public void ThereIsNoSprintingInTheSaddleOrInWater()
    {
        float minutes = game.State.Minutes;

        foreach ((Action<PlayerState> put, float gain) in (ReadOnlySpan<(Action<PlayerState>, float)>)[(_ => { }, 2), (who => who.Mounted = true, 0), (who => who.Afloat = true, 0), (who => who.Map = "reef", 0)])
        {
            PlayerState someone = new() { Id = "x", Map = game.Farm.Id };
            put(someone);
            float plain = someone.Speed(minutes);
            someone.Sprinting = true;

            (someone.Speed(minutes) - plain).ShouldBe(gain, 0.001f);
            someone.CanSprint.ShouldBe(gain > 0);
        }
    }

    /// <summary>Picking the slot in hand again puts it away, leaving the hands empty until it is picked once more.</summary>
    [Test]
    public void PickingTheSlotInHandAgainPutsItAway()
    {
        game.Send(player, CommandKind.Select, number: 2);
        player.Held.ShouldBe("axe");

        game.Send(player, CommandKind.Select, number: 2);
        player.Held.ShouldBeNull();
        player.Selected.ShouldBe(2);
        game.Use(player, new Cell((int)player.X, (int)player.Y + 1));
        player.Swings.ShouldBe(0);

        game.Send(player, CommandKind.Select, number: 2);
        player.Held.ShouldBe("axe");

        game.Send(player, CommandKind.Select, number: 2);
        game.Send(player, CommandKind.Select, number: 3);
        player.Held.ShouldBe("pickaxe");
    }

    /// <summary>An empty slot has nothing to put away, so whatever arrives in it is in hand.</summary>
    [Test]
    public void AnEmptySlotIsNotPutAway()
    {
        game.Send(player, CommandKind.Select, number: 9);
        game.Send(player, CommandKind.Select, number: 9);

        player.Inventory[9] = new ItemStack { Item = "wood", Count = 1 };

        player.Held.ShouldBe("wood");
    }

    /// <summary>Eating fills the stomach and restores health, but not when already full.</summary>
    [Test]
    public void FoodIsEaten()
    {
        game.Send(player, CommandKind.Eat, number: 7);
        player.Inventory.CountOf("bread").ShouldBe(3);
        game.Messages.ShouldContain("You are already full.");

        player.Fullness = 10;
        player.Health = 10;
        game.Send(player, CommandKind.Eat, number: 7);
        player.Fullness.ShouldBe(190);
        player.Health.ShouldBe(30);

        game.Send(player, CommandKind.Eat, number: 0);
        game.Send(player, CommandKind.Eat, number: 99);
        game.Hold(player, "bread");
        game.Use(player, new Cell(0, 0));
        player.Fullness.ShouldBe(370);
        player.Inventory[11].ShouldBeNull();
    }

    /// <summary>Drops drift to the nearest player with room and are picked up.</summary>
    [Test]
    public void DropsAreCollected()
    {
        game.Context.Drop("wood", 4, game.Farm.Id, player.X + 2, player.Y);
        game.Context.Drop("stone", 1, "home", player.X, player.Y);

        game.Run(1);

        player.Inventory.CountOf("wood").ShouldBe(4);
        game.State.Drops.ShouldHaveSingleItem().Item.ShouldBe("stone");
    }

    /// <summary>What does not fit in a pack falls at the owner's feet.</summary>
    [Test]
    public void GiftsToAFullPackFallToTheGround()
    {
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => new ItemStack { Item = "hoe", Count = 1 })];

        game.Context.Give(player, "wood", 2);
        game.Run(1);

        game.State.Drops.ShouldHaveSingleItem().Count.ShouldBe(2);
        game.Messages.ShouldContain("Your pack is full.");
    }

    /// <summary>Whoever walks onto something their full pack cannot take is told why it stays down, once for each time they come to it.</summary>
    [Test]
    public void AFullPackLeavesADropLying()
    {
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => new ItemStack { Item = "hoe", Count = 1 })];
        game.Context.Drop("wood", 4, player.Map, player.X + 3, player.Y);
        Told(1).ShouldBe(0, "it is out of reach");

        player.X += 3;
        Told(1).ShouldBe(1);
        game.State.Drops.ShouldHaveSingleItem().Count.ShouldBe(4);

        player.X -= 3;
        Told(0.2f).ShouldBe(0);
        player.X += 3;
        Told(0.2f).ShouldBe(1);

        player.Inventory[5] = null;
        Told(0.2f).ShouldBe(0);
        player.Inventory.CountOf("wood").ShouldBe(4);

        // What was said is sent off after every step, as a host does, so a line added at every step would be counted at every step.
        int Told(float seconds)
        {
            int told = 0;

            for (float left = seconds; left > 0.001f; left -= 0.1f)
            {
                game.Context.Events.Clear();
                game.Run(0.1f);
                told += game.Context.Events.Count(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "Your pack is full.");
            }

            return told;
        }
    }

    private void WalkUntil(string map)
    {
        for (int frame = 0; frame < 120 && player.Map != map; frame++)
        {
            game.Simulation.Step(1f / 60);
        }
    }
}
