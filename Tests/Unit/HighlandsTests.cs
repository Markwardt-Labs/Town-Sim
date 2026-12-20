namespace Markwardt.TownSim;

/// <summary>Tests of the way to the high country, its hot spring and what grows there.</summary>
internal sealed class HighlandsTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell pool = TestAt.Of("highlands", 31, 9);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>The rockfall falls to the stonemason's work, and the way north opens.</summary>
    [Test]
    public void TheRockfallIsCleared()
    {
        MapState forest = game.State.MapOf("forest")!;
        Cell rocks = TestAt.Edge("forest", 24, 1);
        forest.ObjectAt(rocks)!.Item.ShouldBe("rockfall");
        forest.IsBlocked(rocks).ShouldBeTrue();
        game.Stand(player, TestAt.Edge("forest", 24, 2), "forest");

        game.Send(player, CommandKind.Interact, rocks);
        game.Messages.ShouldContain(message => message.Contains("You will need a stonemason"));

        game.Arrive("orrin");
        game.State.Villagers["orrin"].Map = "overworld";
        game.World.Money = 500;
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 60);
        player.Inventory.Add(game.Services.Catalog.Items["brick"], 60);
        game.Send(player, CommandKind.Interact, rocks);
        game.Messages.ShouldContain("Orrin needs stone x60, plank x40, brick x60, iron bar x5, 500g.");

        player.Inventory.Add(game.Services.Catalog.Items["plank"], 40);
        player.Inventory.Add(game.Services.Catalog.Items["iron_bar"], 5);
        game.Send(player, CommandKind.Interact, rocks);

        game.World.Cleared.ShouldContain("rockfall");
        game.World.Money.ShouldBe(0);
        forest.ObjectAt(rocks).ShouldBeNull();
        forest.ObjectAt(TestAt.Edge("forest", 25, 1)).ShouldBeNull();
    }

    /// <summary>Walking north out of the forest leads to the highlands, and south leads back.</summary>
    [Test]
    public void TheForestLeadsUpToTheHighlands()
    {
        MapState forest = game.State.MapOf("forest")!;
        game.World.Cleared.Add("rockfall");
        forest.Objects.Remove(forest.Index(TestAt.Edge("forest", 24, 1)));
        game.Stand(player, TestAt.Edge("forest", 24, 1), "forest");
        game.State.Enemies.Clear();

        float column = player.X;
        WalkInto("highlands", -1);
        game.Walk(player, 0, 0);

        MathF.Abs(player.X - column).ShouldBeLessThan(2);
        game.State.Enemies.Clear();
        WalkInto("forest", 1);
    }

    /// <summary>The hot spring restores a player once a day.</summary>
    [Test]
    public void TheHotSpringSoaksOnceADay()
    {
        Weary();
        Bathe();

        player.Health.ShouldBe(player.MaxHealth);
        player.Bathed.ShouldBe(game.World.Day);

        Weary();
        Bathe();

        player.Health.ShouldBe(4);
        game.Messages.ShouldContain("You have soaked long enough for one day.");

        game.World.Day++;
        Bathe();

        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>Each player has their own soak.</summary>
    [Test]
    public void EveryPlayerHasTheirOwnSoak()
    {
        Bathe();
        PlayerState friend = game.Simulation.Join("Bo");
        friend.Health = 5;
        game.Stand(friend, new Cell(pool.X, pool.Y + 1), "highlands");

        game.Send(friend, CommandKind.Interact, pool);

        friend.Health.ShouldBe(friend.MaxHealth);
    }

    /// <summary>Alpine forage, rocks and ore come up overnight, within their limits.</summary>
    [Test]
    public void TheHighlandsSproutOvernight()
    {
        MapState highlands = game.State.MapOf("highlands")!;

        foreach ((int day, string[] expected) in (ReadOnlySpan<(int, string[])>)[(1, ["edelweiss", "mint_herb"]), (29, ["edelweiss", "cloudberry"]), (85, ["snow_flower", "holly"])])
        {
            Wipe();
            game.World.Day = day;
            game.Services.Days.Advance(game.Context);

            List<MapObject> forage = [.. Things().Select(pair => pair.Value).Where(found => found.Kind == ObjectKind.Forage)];
            string[] gleaned = [.. game.Services.Catalog.Gleanings.Where(gleaning => gleaning.Area == "highlands" && gleaning.Seasons.Contains(game.World.Season)).Select(gleaning => gleaning.Item)];
            forage.Count.ShouldBe(gleaned.Length > 0 ? 6 : 4);
            forage.ShouldAllBe(found => expected.Contains(found.Item) || gleaned.Contains(found.Item));
            Things().Count(pair => pair.Value.Kind == ObjectKind.Rock).ShouldBe(3);
            Things().Count(pair => pair.Value.Kind == ObjectKind.Ore && (pair.Value.Item == "ore_gold" || pair.Value.Item == "ore_iron")).ShouldBe(2);
            Things().Select(pair => pair.Key).ShouldAllBe(index => highlands.GroundAt(highlands.CellAt(index)) == Ground.Alpine);
        }

        for (int night = 0; night < 30; night++)
        {
            game.Services.Days.Advance(game.Context);
        }

        Things().Count(pair => pair.Value.Kind == ObjectKind.Forage).ShouldBeLessThanOrEqualTo(17);
        Things().Count(pair => pair.Value.Kind == ObjectKind.Ore).ShouldBeLessThanOrEqualTo(17);
    }

    /// <summary>Rams and hawks roam there from the start and again each morning.</summary>
    [Test]
    public void RamsAndHawksRoam()
    {
        Count("ram").ShouldBe(Roaming("ram"));
        Count("hawk").ShouldBe(Roaming("hawk"));

        game.State.Enemies.Clear();
        game.Sleep();

        Count("ram").ShouldBe(Roaming("ram"));
        Count("hawk").ShouldBe(Roaming("hawk"));
    }

    /// <summary>The kennel keeper follows the rancher and animal goods, the stonemason the smith and a deep mine.</summary>
    [Test]
    public void TheKennelKeeperAndStonemasonNeedTheirConditions()
    {
        game.World.Count("animal_goods", 5);
        game.World.Count("depth", 8);
        Eligible("wren", false);
        Eligible("orrin", false);
        game.Arrive("hazel", "bram");
        Eligible("wren", true);
        Eligible("orrin", true);

        game.World.Count("animal_goods", -1);
        game.World.Count("depth", -1);
        Eligible("wren", false);
        Eligible("orrin", false);
    }

    private IEnumerable<KeyValuePair<int, MapObject>> Things()
    {
        MapState map = game.State.MapOf("highlands")!;
        return map.Objects.Where(pair => map.AreaAt(map.CellAt(pair.Key)) == "highlands");
    }

    private void Wipe()
    {
        MapState map = game.State.MapOf("highlands")!;

        foreach (int index in Things().Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }
    }

    private void WalkInto(string area, int down)
    {
        game.Walk(player, 0, down);

        for (int step = 0; step < 40 && game.State.AreaOf(player) != area; step++)
        {
            game.Run(0.1f);
        }

        game.State.AreaOf(player).ShouldBe(area);
    }

    private void Eligible(string villager, bool expected)
        => game.Services.Settlement.IsEligible(game.Context, villager).ShouldBe(expected, villager);

    private int Roaming(string kind)
        => game.Services.Catalog.Populations.Single(population => population.Area == "highlands" && population.Kind == kind).Count;

    private int Count(string kind)
        => game.State.Enemies.Count(enemy => game.State.AreaOf(enemy) == "highlands" && enemy.Kind == kind);

    private void Weary()
    {
        player.Health = 4;
    }

    private void Bathe()
    {
        game.Stand(player, new Cell(pool.X, pool.Y + 1), "highlands");
        game.Send(player, CommandKind.Interact, pool);
    }
}
