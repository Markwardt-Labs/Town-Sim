namespace Markwardt.TownSim;

/// <summary>Tests of choosing where a construction goes, fencing it off, filling it and moving it.</summary>
internal sealed class PlacementTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    private ISettlement Settlement
        => game.Services.Settlement;

    /// <summary>Starts a world with the carpenter about.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan", "hazel", "marigold");
        game.World.Money = 1_000_000;
        game.World.Projects.Remove("well");
    }

    /// <summary>Every project's usual spot is free in a fresh world, so a suggested place always exists.</summary>
    [Test]
    public void EveryUsualSpotIsFree()
    {
        foreach (ProjectInfo project in game.Services.Catalog.Projects.Where(known => known.Site is not null))
        {
            Cell? at = Settlement.Suggest(game.Context, project.Id);

            at.ShouldNotBeNull(project.Id);
            Settlement.Layout(game.Context, project.Id, at.Value)!.Valid.ShouldBeTrue(project.Id);
        }
    }

    /// <summary>The area covers the building and its exterior, and says which of its tiles are in the way.</summary>
    [Test]
    public void TheAreaSaysWhatIsInTheWay()
    {
        ProjectInfo coop = game.Services.Catalog.Projects.Single(known => known.Id == "coop");
        Cell at = Settlement.Suggest(game.Context, "coop")!.Value;
        PlacementInfo free = Settlement.Layout(game.Context, "coop", at)!;

        free.Area.Width.ShouldBe(coop.AreaWidth);
        free.Area.Height.ShouldBe(coop.BuildingHeight + coop.Yard);
        free.Building.Height.ShouldBe(coop.BuildingHeight);
        free.Area.Cells.Count().ShouldBeGreaterThan(free.Building.Cells.Count());

        Cell yard = new(at.X, at.Y + coop.AreaHeight - 1);
        game.Farm.Objects[game.Farm.Index(yard)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };

        PlacementInfo blocked = Settlement.Layout(game.Context, "coop", at)!;

        blocked.Valid.ShouldBeFalse();
        blocked.Blocked.ShouldBe([yard]);
    }

    /// <summary>Tilled soil, the doorstep of a building and the edge of the settlement are not free, but the ground beyond the doorstep is.</summary>
    [Test]
    public void SomeGroundIsNeverFree()
    {
        Cell at = Settlement.Suggest(game.Context, "greenhouse")!.Value;
        game.Farm.Soil[game.Farm.Index(at)] = new SoilState();
        Settlement.Layout(game.Context, "greenhouse", at)!.Blocked.ShouldContain(at);

        RegionInfo region = game.Services.Catalog.Region("settlement")!;
        Settlement.Layout(game.Context, "greenhouse", new Cell(region.X, region.Y))!.Valid.ShouldBeFalse();

        Cell door = game.Farm.Buildings.Single(building => building.Id == "home").Door;
        bool OnTheStep(Cell cell)
            => Math.Abs(cell.X - door.X) <= 1 && cell.Y - door.Y is 1 or 2;

        Settlement.Layout(game.Context, "greenhouse", new Cell(door.X - 1, door.Y + 1))!.Blocked.ShouldContain(new Cell(door.X, door.Y + 1));
        Settlement.Layout(game.Context, "greenhouse", new Cell(door.X - 1, door.Y + 3))!.Blocked.Any(OnTheStep).ShouldBeFalse();
    }

    /// <summary>The construction goes where it was put, as long as the farmer was choosing and the ground is free.</summary>
    [Test]
    public void ConstructionGoesWhereItIsPut()
    {
        Cell usual = Settlement.Suggest(game.Context, "greenhouse")!.Value;
        Cell chosen = Elsewhere("greenhouse", usual);

        game.Send(player, CommandKind.Begin, chosen, other: 1, text: "greenhouse");
        game.World.Sites.ShouldNotContainKey("greenhouse", "nothing is put down before a place is being chosen");

        game.Stand(player, new Cell(chosen.X, chosen.Y + 6));
        game.Send(player, CommandKind.Plan, text: "greenhouse");
        game.Send(player, CommandKind.Begin, chosen, other: 1, text: "greenhouse");

        SiteState site = game.World.Sites["greenhouse"];
        (site.X, site.Y).ShouldBe((chosen.X, chosen.Y));
        player.Placing.ShouldBeNull();
        game.Farm.Buildings.Single(building => building.Id == "site_greenhouse").Covers(chosen).ShouldBeTrue();
    }

    /// <summary>A villager's home goes where the player chose, and everything that goes to their door goes there.</summary>
    [Test]
    public void AHomeGoesWhereItIsPut()
    {
        game.World.Tasks.Add("rowan_word");
        Settlement.IsListed(game.Context, "pell").ShouldBeTrue();
        Settlement.AreaSize(game.Context, "tent_pell").ShouldBe((8, 5));

        Cell usual = Settlement.Suggest(game.Context, "tent_pell")!.Value;
        Cell chosen = Elsewhere("tent_pell", usual);
        game.Stand(player, new Cell(chosen.X + 3, chosen.Y + 8));
        game.Send(player, CommandKind.Plan, text: "tent_pell");
        player.Placing.ShouldBe("tent_pell");
        game.Send(player, CommandKind.Begin, chosen, other: 1, text: "tent_pell");

        Cell door = new(chosen.X + 3, chosen.Y + 3);
        game.World.Homes["pell"].ShouldBe(door);
        game.Services.Generator.DoorOf(game.World, "pell").ShouldBe(door);
        game.Farm.PlaceOf("settlement", "door_pell").ShouldBe(new Cell(door.X, door.Y + 1));
        SiteState site = game.World.Sites["tent_pell"];
        (site.X, site.Y, site.Width, site.Height).ShouldBe((chosen.X, chosen.Y, 8, 5));

        game.Stand(player, new Cell(door.X, door.Y + 6));
        PlotInfo plot = Settlement.Plots(game.Context).Single(known => known.Id == "tent_pell");

        foreach ((string item, int count) in plot.Materials)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Build(player, "tent_pell");
        BuildingState tent = game.Farm.Buildings.Single(building => building.Id == "house_pell");
        tent.Door.ShouldBe(door);

        Settlement.Welcome(game.Context, "pell");
        game.State.Villagers["pell"].X.ShouldBe(door.X + 0.5f);
    }

    /// <summary>A home goes on any free ground, even where another neighbor's home would usually stand, but not over a building.</summary>
    [Test]
    public void AHomeNeedsFreeGroundOfItsOwn()
    {
        game.World.Tasks.Add("rowan_word");
        Cell bram = game.Services.Generator.DoorOf("bram");
        Settlement.Layout(game.Context, "tent_pell", new Cell(bram.X - 3, bram.Y - 3))!.Valid.ShouldBeTrue();

        BuildingState home = game.Farm.Buildings.Single(building => building.Id == "home");
        Settlement.Layout(game.Context, "tent_pell", new Cell(home.X - 2, home.Y - 2))!.Valid.ShouldBeFalse();

        foreach (RecruitInfo recruit in game.Services.Catalog.Recruits)
        {
            Cell? at = Settlement.Suggest(game.Context, "tent_" + recruit.Villager);

            at.ShouldNotBeNull(recruit.Villager);
            PlacementInfo layout = Settlement.Layout(game.Context, "tent_" + recruit.Villager, at.Value)!;
            layout.Valid.ShouldBeTrue(recruit.Villager);
            layout.Sprites.ShouldBe(["house_" + recruit.Villager + "_0"]);
        }
    }

    /// <summary>Ground that is not free is refused, and what is wrong is told.</summary>
    [Test]
    public void GroundThatIsNotFreeIsRefused()
    {
        Cell at = Settlement.Suggest(game.Context, "greenhouse")!.Value;
        game.Farm.Objects[game.Farm.Index(at)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock" };
        game.Stand(player, new Cell(at.X, at.Y + 6));
        game.Send(player, CommandKind.Plan, text: "greenhouse");
        game.Context.Events.Clear();

        game.Send(player, CommandKind.Begin, at, other: 1, text: "greenhouse");

        game.World.Sites.ShouldNotContainKey("greenhouse");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "That ground is not free.");
        player.Placing.ShouldBe("greenhouse");
    }

    /// <summary>Ground is chosen from the settlement itself, not from a room whose tiles happen to count the same.</summary>
    [Test]
    public void GroundIsNotChosenFromIndoors()
    {
        Cell at = Settlement.Suggest(game.Context, "greenhouse")!.Value;
        game.Stand(player, new Cell(at.X, at.Y + 6));
        game.Send(player, CommandKind.Plan, text: "greenhouse");
        player.Map = game.Cottage().Id;

        game.Send(player, CommandKind.Begin, at, other: 1, text: "greenhouse");

        game.World.Sites.ShouldNotContainKey("greenhouse");
        player.Placing.ShouldBe("greenhouse");

        player.Map = game.Farm.Id;
        game.Send(player, CommandKind.Begin, at, other: 1, text: "greenhouse");

        game.World.Sites.ShouldContainKey("greenhouse");
    }

    /// <summary>Choosing a place is only offered at the carpenter, and a plan can always be dropped.</summary>
    [Test]
    public void PlanningNeedsTheCarpenter()
    {
        player.Visiting = null;
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Plan, Text = "greenhouse" });
        player.Placing.ShouldBeNull();

        game.Send(player, CommandKind.Plan, text: "greenhouse");
        player.Placing.ShouldBe("greenhouse");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Place && happened.Text == "greenhouse");

        player.Visiting = null;
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Plan });
        player.Placing.ShouldBeNull();
    }

    /// <summary>A started construction is fenced off as one solid thing, and its sign opens from any of its tiles.</summary>
    [Test]
    public void TheFencedAreaIsSolidAndItsSignOpens()
    {
        Begin("greenhouse");
        Footprint area = AreaOf("greenhouse");

        area.Cells.ShouldAllBe(cell => game.Farm.IsBlocked(cell));
        area.Cells.Count(cell => game.Farm.BuildingAt(cell)?.Id == "site_greenhouse").ShouldBe(area.Width * area.Height);

        Cell corner = new(area.X, area.Y);
        game.Stand(player, new Cell(corner.X, corner.Y - 1));
        game.Context.Events.Clear();
        game.Send(player, CommandKind.Interact, corner);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenSite && happened.Text == "greenhouse");
        game.Services.Settlement.Plots(game.Context).Single(plot => plot.Id == "greenhouse").Site.ShouldBe(area.Sign);
    }

    /// <summary>Nothing can be put down inside a fenced area.</summary>
    [Test]
    public void NothingIsPlacedInsideTheFence()
    {
        Begin("greenhouse");
        Cell inside = AreaOf("greenhouse").Sign;
        game.Stand(player, new Cell(inside.X, inside.Y + 1));
        player.Facing = Direction.Up;
        player.Inventory[0] = new ItemStack { Item = "chest", Count = 1 };
        player.Selected = 0;

        game.Send(player, CommandKind.Use, inside);

        game.Farm.ObjectAt(inside).ShouldBeNull();
    }

    /// <summary>What is dropped in counts toward the cost, only as much as is needed, and the last of it raises the building and takes the fence down.</summary>
    [Test]
    public void DroppedResourcesRaiseTheBuilding()
    {
        Begin("greenhouse");
        ProjectInfo project = game.Services.Catalog.Projects.Single(known => known.Id == "greenhouse");
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 500);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 500);
        player.Inventory.Add(game.Services.Catalog.Items["plank"], 500);
        player.Inventory.Add(game.Services.Catalog.Items["brick"], 500);

        game.Send(player, CommandKind.Deposit, text: "greenhouse", target: "wood", number: 5);
        game.World.Sites["greenhouse"].Delivered["wood"].ShouldBe(5);
        player.Inventory.CountOf("wood").ShouldBe(495);

        game.Send(player, CommandKind.Deposit, text: "greenhouse", target: "wood");
        game.World.Sites["greenhouse"].Delivered["wood"].ShouldBe(project.Materials["wood"]);
        player.Inventory.CountOf("wood").ShouldBe(500 - project.Materials["wood"]);

        game.Send(player, CommandKind.Deposit, text: "greenhouse", target: "gold");
        game.Send(player, CommandKind.Deposit, text: "greenhouse", target: "stone");
        game.Send(player, CommandKind.Deposit, text: "greenhouse", target: "plank");
        game.Send(player, CommandKind.Deposit, text: "greenhouse", target: "brick");

        game.World.Projects.ShouldContain("greenhouse");
        game.World.Sites.ShouldNotContainKey("greenhouse");
        game.Farm.Buildings.ShouldNotContain(building => building.Id == "site_greenhouse");
        game.Farm.Buildings.ShouldContain(building => building.Id == "greenhouse");
    }

    /// <summary>A construction that has been started can be moved before anything is built.</summary>
    [Test]
    public void AStartedSiteCanBeMoved()
    {
        Begin("greenhouse");
        Footprint old = AreaOf("greenhouse");
        Cell chosen = Elsewhere("greenhouse", new Cell(old.X, old.Y));

        game.Stand(player, new Cell(chosen.X, chosen.Y - 2));
        game.Send(player, CommandKind.Relocate, chosen, text: "greenhouse");
        game.Farm.Buildings.Single(building => building.Id == "site_greenhouse").X.ShouldBe(old.X, "it is only moved by someone who is choosing");

        game.Send(player, CommandKind.Plan, text: "move:greenhouse");
        game.Send(player, CommandKind.Relocate, chosen, text: "greenhouse");

        Footprint now = AreaOf("greenhouse");
        (now.X, now.Y).ShouldBe((chosen.X, chosen.Y));
        game.Farm.BuildingAt(new Cell(old.X, old.Y)).ShouldBeNull();
        game.Farm.BuildingAt(now.Sign)!.Id.ShouldBe("site_greenhouse");
    }

    /// <summary>A home's tent can be moved from its own sign before it is built, and its door goes with it.</summary>
    [Test]
    public void AStartedTentCanBeMovedFromItsSign()
    {
        game.World.Tasks.Add("rowan_word");
        Cell first = Elsewhere("tent_pell", Settlement.Suggest(game.Context, "tent_pell")!.Value);
        game.Stand(player, new Cell(first.X + 3, first.Y + 8));
        game.Send(player, CommandKind.Plan, text: "tent_pell");
        game.Send(player, CommandKind.Begin, first, other: 1, text: "tent_pell");
        Cell chosen = Elsewhere("tent_pell", first);

        game.Stand(player, new Cell(chosen.X + 3, chosen.Y + 8));
        player.Visiting = "site";
        game.Send(player, CommandKind.Plan, text: "move:tent_pell");
        player.Placing.ShouldBe("move:tent_pell");
        player.Visiting = null;
        game.Send(player, CommandKind.Relocate, chosen, text: "tent_pell");

        (game.World.Sites["tent_pell"].X, game.World.Sites["tent_pell"].Y).ShouldBe((chosen.X, chosen.Y));
        game.World.Homes["pell"].ShouldBe(new Cell(chosen.X + 3, chosen.Y + 3));
        game.Farm.Buildings.Single(building => building.Id == "site_tent_pell").X.ShouldBe(chosen.X);
    }

    /// <summary>A building that stands can be moved, and the doors, places and yards that belong to it go with it.</summary>
    [Test]
    public void ABuiltBuildingCanBeMoved()
    {
        game.World.Projects.Add("well");
        Begin("tavern");
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 999);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 999);
        player.Inventory.Add(game.Services.Catalog.Items["plank"], 999);
        player.Inventory.Add(game.Services.Catalog.Items["brick"], 999);
        game.Send(player, CommandKind.Deposit, text: "tavern", target: "wood");
        game.Send(player, CommandKind.Deposit, text: "tavern", target: "stone");
        game.Send(player, CommandKind.Deposit, text: "tavern", target: "plank");
        game.Send(player, CommandKind.Deposit, text: "tavern", target: "brick");
        game.Send(player, CommandKind.Deposit, text: "tavern", target: "gold");
        BuildingState tavern = game.Farm.Buildings.Single(building => building.Id == "tavern");
        Cell chosen = Elsewhere("tavern", new Cell(tavern.X, tavern.Y));

        game.Stand(player, new Cell(chosen.X, chosen.Y - 2));
        game.Send(player, CommandKind.Plan, text: "move:tavern");
        game.Send(player, CommandKind.Relocate, chosen, text: "tavern");

        BuildingState moved = game.Farm.Buildings.Single(building => building.Id == "tavern");
        (moved.X, moved.Y).ShouldBe((chosen.X, chosen.Y));
        game.Farm.Places["settlement:tavern"].ShouldBe(new Cell(moved.Door.X, moved.Door.Y + 1));
        game.State.Maps["tavern_room"].Warps.Where(way => way.Map == game.Farm.Id).ShouldAllBe(way => way.To == new Cell(moved.Door.X, moved.Door.Y + 1));
    }

    private void Begin(string project)
    {
        Cell at = Settlement.Suggest(game.Context, project)!.Value;
        game.Stand(player, new Cell(at.X, at.Y + game.Services.Catalog.Projects.Single(known => known.Id == project).AreaHeight + 1));
        game.Send(player, CommandKind.Plan, text: project);
        game.Send(player, CommandKind.Begin, at, other: 1, text: project);
        game.World.Sites.ShouldContainKey(project);
    }

    private Footprint AreaOf(string project)
    {
        SiteState site = game.World.Sites[project];
        return new Footprint(site.X, site.Y, site.Width, site.Height);
    }

    /// <summary>The tile used on is the one under the pointer when it is within a step of the farmer, and otherwise the neighbor the pointer lies toward.</summary>
    [Test]
    public void TheTileUnderThePointerIsReachedOneStepAway()
    {
        Cell here = new(10, 10);

        here.Reaching(new Cell(10, 10)).ShouldBe(new Cell(10, 10));
        here.Reaching(new Cell(11, 9)).ShouldBe(new Cell(11, 9));
        here.Reaching(new Cell(15, 10)).ShouldBe(new Cell(11, 10));
        here.Reaching(new Cell(10, 3)).ShouldBe(new Cell(10, 9));
        here.Reaching(new Cell(15, 11)).ShouldBe(new Cell(11, 10));
        here.Reaching(new Cell(4, 4)).ShouldBe(new Cell(9, 9));
    }

    private Cell Elsewhere(string project, Cell not)
    {
        for (int distance = 6; distance < 60; distance++)
        {
            foreach (Cell cell in new[] { new Cell(not.X + distance, not.Y), new Cell(not.X - distance, not.Y), new Cell(not.X, not.Y + distance), new Cell(not.X, not.Y - distance) })
            {
                if (Settlement.Layout(game.Context, project, cell) is { Valid: true } && (cell.X, cell.Y) != (not.X, not.Y))
                {
                    return cell;
                }
            }
        }

        throw new InvalidOperationException($"No free ground for the {project} .");
    }
}
