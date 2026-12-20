namespace Markwardt.TownSim;

/// <summary>Tests of the marsh below the forest: the way in, what grows and roams there and what the storyteller may do.</summary>
internal sealed class MarshTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The marsh is mud and tussocks with water, a way back north and things to find.</summary>
    [Test]
    public void TheMarshIsLaidOut()
    {
        MapState marsh = game.State.MapOf("marsh")!;
        Cell[] cells = [.. marsh.CellsOf("marsh")];

        cells.ShouldContain(cell => marsh.GroundAt(cell) == Ground.Mud);
        cells.ShouldContain(cell => marsh.GroundAt(cell) == Ground.Water);
        marsh.BordersOf("marsh").ShouldContain("forest");
        marsh.IsBlocked(marsh.PlaceOf("marsh", "spawn")).ShouldBeFalse();
        Things().Select(pair => pair.Value).ShouldContain(found => found.Kind == ObjectKind.Treasure);
        Things().Select(pair => pair.Value).Where(found => found.Kind == ObjectKind.Forage).ShouldAllBe(found => found.Item == "cattail" || found.Item == "lotus" || found.Item == "bog_myrtle");
    }

    /// <summary>The boardwalk is mended with the herbalist's help, and the way south leads there and back.</summary>
    [Test]
    public void TheBoardwalkOpensTheMarsh()
    {
        MapState forest = game.State.MapOf("forest")!;
        Cell planks = TestAt.Edge("forest", 34, 38);
        forest.ObjectAt(planks)!.Item.ShouldBe("boardwalk");
        forest.ObjectAt(TestAt.Edge("forest", 35, 38))!.Item.ShouldBe("boardwalk");
        game.Stand(player, TestAt.Edge("forest", 34, 37), "forest");

        game.Send(player, CommandKind.Interact, planks);
        game.Messages.ShouldContain(message => message.Contains("You will need"));

        game.Arrive("elowen");
        game.World.Money = 200;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 60);
        game.Send(player, CommandKind.Interact, planks);
        game.World.Cleared.ShouldNotContain("boardwalk");

        player.Inventory.Add(game.Services.Catalog.Items["fiber"], 30);
        game.Send(player, CommandKind.Interact, planks);

        game.World.Cleared.ShouldContain("boardwalk");
        game.World.Money.ShouldBe(0);
        player.Inventory.CountOf("wood").ShouldBe(0);
        player.Inventory.CountOf("fiber").ShouldBe(0);
        forest.ObjectAt(planks).ShouldBeNull();
        forest.ObjectAt(TestAt.Edge("forest", 35, 38)).ShouldBeNull();

        game.State.Enemies.Clear();
        WalkInto("marsh", 1);
        game.Walk(player, 0, 0);
        game.State.Enemies.Clear();
        WalkInto("forest", -1);
    }

    /// <summary>Marsh plants, weeds and dig spots come up overnight on open mud and grass, within their limits.</summary>
    [Test]
    public void TheMarshSproutsOvernight()
    {
        MapState marsh = game.State.MapOf("marsh")!;

        foreach ((int day, string[] expected) in (ReadOnlySpan<(int, string[])>)[(1, ["cattail", "bog_myrtle", "wild_mushroom"]), (29, ["cattail", "lotus", "bog_myrtle"]), (85, ["bog_myrtle", "glowcap"])])
        {
            Wipe();
            game.World.Day = day;
            game.Services.Days.Advance(game.Context);

            // What drifts on the open water comes by its own rule, and is left out here.
            List<MapObject> forage = [.. Ashore().Where(found => found.Kind == ObjectKind.Forage)];
            string[] gleaned = [.. game.Services.Catalog.Gleanings.Where(gleaning => gleaning.Area == "marsh" && gleaning.Seasons.Contains(game.World.Season)).Select(gleaning => gleaning.Item)];
            forage.Count.ShouldBe(gleaned.Length > 0 ? 6 : 4);
            forage.ShouldAllBe(found => expected.Contains(found.Item) || gleaned.Contains(found.Item));
            Things().Count(pair => pair.Value.Kind == ObjectKind.Weed).ShouldBe(3);
            Things().Count(pair => pair.Value.Kind == ObjectKind.DigSpot).ShouldBe(1);
            Things().Select(pair => pair.Key).Where(index => marsh.GroundAt(marsh.CellAt(index)) != Ground.Water).ShouldAllBe(index => marsh.GroundAt(marsh.CellAt(index)) == Ground.Mud || marsh.GroundAt(marsh.CellAt(index)) == Ground.Grass);
        }

        for (int night = 0; night < 30; night++)
        {
            game.Services.Days.Advance(game.Context);
        }

        Ashore().Count(found => found.Kind == ObjectKind.Forage).ShouldBeLessThanOrEqualTo(17);
        Things().Count(pair => pair.Value.Kind == ObjectKind.DigSpot).ShouldBeLessThanOrEqualTo(3);
    }

    /// <summary>Toads and mosquitoes roam there from the start and again each morning.</summary>
    [Test]
    public void ToadsAndMosquitoesRoam()
    {
        Count("toad").ShouldBe(Roaming("toad"));
        Count("mosquito").ShouldBe(Roaming("mosquito"));

        game.State.Enemies.Clear();
        game.Sleep();

        Count("toad").ShouldBe(Roaming("toad"));
        Count("mosquito").ShouldBe(Roaming("mosquito"));
    }

    /// <summary>A mosquito flies over water to reach someone, which a toad cannot.</summary>
    [Test]
    public void OnlyTheMosquitoCrossesWater()
    {
        MapState marsh = game.State.MapOf("marsh")!;

        for (int y = 3; y <= 9; y++)
        {
            for (int x = 3; x <= 12; x++)
            {
                Cell cell = TestAt.Of("marsh", x, y);
                marsh.Objects.Remove(marsh.Index(cell));
                marsh.SetGround(cell, x is 7 or 8 ? Ground.Water : Ground.Mud);
            }
        }

        game.State.Enemies.Clear();
        game.Stand(player, TestAt.Of("marsh", 10, 6), "marsh");
        EnemyState toad = Foe("toad", TestAt.Of("marsh", 5, 5));
        EnemyState mosquito = Foe("mosquito", TestAt.Of("marsh", 5, 7));

        for (int step = 0; step < 15; step++)
        {
            game.Services.Combat.Update(game.Context, 0.1f);
        }

        toad.X.ShouldBeLessThan(TestAt.Of("marsh", 0, 0).X + 7.5f);
        mosquito.X.ShouldBeGreaterThan(TestAt.Of("marsh", 0, 0).X + 8f);
    }

    /// <summary>The storyteller can make nothing happen in the marsh while it is cut off.</summary>
    [Test]
    public void TheMarshStartsCutOff()
    {
        game.NewsDay();

        Encounter("monsters").ShouldBe("The marsh is still cut off.");

        game.Services.Director.Prey(game.Context).ShouldNotContain("toad");
    }

    /// <summary>Once open, monsters there are toads, forage is marsh forage and its enemies can be reached.</summary>
    [Test]
    public void TheStorytellerActsInAnOpenMarsh()
    {
        game.World.Cleared.Add("boardwalk");
        game.NewsDay();
        Wipe();
        int toads = Count("toad");

        Encounter("monsters").ShouldBe("It happened.");
        Encounter("forage").ShouldBe("It happened.");

        Count("toad").ShouldBe(toads + 2);
        Things().Count().ShouldBe(4);
        Things().Select(pair => pair.Value).ShouldAllBe(found => found.Item == "cattail" || found.Item == "lotus" || found.Item == "bog_myrtle");
        game.Services.Director.Prey(game.Context).ShouldContain("mosquito");
    }

    /// <summary>The marsh has its own fish and insects.</summary>
    [Test]
    public void TheMarshHasItsOwnFishAndInsects()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string fish in (string[])["mudfish", "koi", "snakehead"])
        {
            catalog.Fish.Single(known => known.Id == fish).Waters.ShouldBe(["marsh"]);
            catalog.Items[fish].Kind.ShouldBe(ItemKind.Fish);
        }

        foreach (string bug in (string[])["damselfly", "water_strider"])
        {
            catalog.Items[bug].Kind.ShouldBe(ItemKind.Bug);
        }
    }

    private int Roaming(string kind)
        => game.Services.Catalog.Populations.Single(population => population.Area == "marsh" && population.Kind == kind).Count;

    private int Count(string kind)
        => game.State.Enemies.Count(enemy => game.State.AreaOf(enemy) == "marsh" && enemy.Kind == kind);

    private EnemyState Foe(string kind, Cell cell)
    {
        EnemyState enemy = new() { Id = game.World.NextId++, Kind = kind, Map = game.State.MapOf("marsh")!.Id, X = cell.X + 0.5f, Y = cell.Y + 0.6f, Health = 50 };
        game.State.Enemies.Add(enemy);
        return enemy;
    }

    private string Encounter(string kind)
        => game.Services.Director.Encounter(game.Context, kind, "marsh", 2, "");

    private void WalkInto(string area, int down)
    {
        game.Walk(player, 0, down);

        for (int step = 0; step < 40 && game.State.AreaOf(player) != area; step++)
        {
            game.Run(0.1f);
        }

        game.State.AreaOf(player).ShouldBe(area);
    }

    private IEnumerable<KeyValuePair<int, MapObject>> Things()
    {
        MapState map = game.State.MapOf("marsh")!;
        return map.Objects.Where(pair => map.AreaAt(map.CellAt(pair.Key)) == "marsh");
    }

    private void Wipe()
    {
        MapState map = game.State.MapOf("marsh")!;

        foreach (int index in Things().Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }
    }

    private IEnumerable<MapObject> Ashore()
    {
        MapState map = game.State.MapOf("marsh")!;
        return Things().Where(pair => map.GroundAt(map.CellAt(pair.Key)) != Ground.Water).Select(pair => pair.Value);
    }
}
