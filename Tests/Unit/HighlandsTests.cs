namespace Markwardt.TownSim;

/// <summary>Tests of the way to the high country, its hot spring and what grows there.</summary>
internal sealed class HighlandsTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell pool = new(31, 9);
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
        MapState forest = game.State.Maps["forest"];
        Cell rocks = new(24, 1);
        forest.ObjectAt(rocks)!.Item.ShouldBe("rockfall");
        forest.IsBlocked(rocks).ShouldBeTrue();
        game.Stand(player, new Cell(24, 2), "forest");

        game.Send(player, CommandKind.Interact, rocks);
        game.Messages.ShouldContain(message => message.Contains("You will need a stonemason"));

        game.Arrive("orrin");
        game.State.Villagers["orrin"].Map = "settlement";
        game.World.Money = 500;
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 80);
        game.Send(player, CommandKind.Interact, rocks);
        game.Messages.ShouldContain("Orrin needs stone x80, iron bar x3, 500g.");

        player.Inventory.Add(game.Services.Catalog.Items["iron_bar"], 3);
        game.Send(player, CommandKind.Interact, rocks);

        game.World.Cleared.ShouldContain("rockfall");
        game.World.Money.ShouldBe(0);
        forest.ObjectAt(rocks).ShouldBeNull();
        forest.ObjectAt(new Cell(25, 1)).ShouldBeNull();
    }

    /// <summary>Walking north out of the forest leads to the highlands, and south leads back.</summary>
    [Test]
    public void TheForestLeadsUpToTheHighlands()
    {
        MapState forest = game.State.Maps["forest"];
        game.World.Cleared.Add("rockfall");
        forest.Objects.Remove(forest.Index(new Cell(24, 1)));
        game.Stand(player, new Cell(24, 1), "forest");
        game.State.Enemies.Clear();

        game.Walk(player, 0, -1);
        game.Run(0.4f);
        player.Map.ShouldBe("highlands");
        game.Walk(player, 0, 0);

        game.State.Maps["highlands"].Warps.ShouldAllBe(warp => warp.Map == "forest" || warp.Map == "frostpeak" || warp.Map == "hollow");
        player.X.ShouldBeInRange(21, 23);
        game.State.Enemies.Clear();
        game.Walk(player, 0, 1);
        game.Run(0.8f);
        player.Map.ShouldBe("forest");
    }

    /// <summary>The hot spring restores a player once a day.</summary>
    [Test]
    public void TheHotSpringSoaksOnceADay()
    {
        Weary();
        Bathe();

        player.Energy.ShouldBe(player.MaxEnergy);
        player.Health.ShouldBe(player.MaxHealth);
        player.Bathed.ShouldBe(game.World.Day);

        Weary();
        Bathe();

        player.Energy.ShouldBe(3);
        player.Health.ShouldBe(4);
        game.Messages.ShouldContain("You have soaked long enough for one day.");

        game.World.Day++;
        Bathe();

        player.Energy.ShouldBe(player.MaxEnergy);
    }

    /// <summary>Each player has their own soak.</summary>
    [Test]
    public void EveryPlayerHasTheirOwnSoak()
    {
        Bathe();
        PlayerState friend = game.Simulation.Join("Bo");
        friend.Energy = 5;
        game.Stand(friend, new Cell(pool.X, pool.Y + 1), "highlands");

        game.Send(friend, CommandKind.Interact, pool);

        friend.Energy.ShouldBe(friend.MaxEnergy);
    }

    /// <summary>Alpine forage, rocks and ore come up overnight, within their limits.</summary>
    [Test]
    public void TheHighlandsSproutOvernight()
    {
        MapState highlands = game.State.Maps["highlands"];

        foreach ((int day, string[] expected) in (ReadOnlySpan<(int, string[])>)[(1, ["edelweiss", "mint_herb"]), (29, ["edelweiss", "cloudberry"]), (85, ["snow_flower", "holly"])])
        {
            highlands.Objects.Clear();
            game.World.Day = day;
            game.Services.Days.Advance(game.Context);

            List<MapObject> forage = [.. highlands.Objects.Values.Where(found => found.Kind == ObjectKind.Forage)];
            forage.Count.ShouldBe(4);
            forage.ShouldAllBe(found => expected.Contains(found.Item));
            highlands.Objects.Values.Count(found => found.Kind == ObjectKind.Rock).ShouldBe(3);
            highlands.Objects.Values.Count(found => found.Kind == ObjectKind.Ore && (found.Item == "ore_gold" || found.Item == "ore_iron")).ShouldBe(2);
            highlands.Objects.Keys.ShouldAllBe(index => highlands.GroundAt(highlands.CellAt(index)) == Ground.Alpine);
        }

        for (int night = 0; night < 30; night++)
        {
            game.Services.Days.Advance(game.Context);
        }

        highlands.Objects.Values.Count(found => found.Kind == ObjectKind.Forage).ShouldBeLessThanOrEqualTo(17);
        highlands.Objects.Values.Count(found => found.Kind == ObjectKind.Ore).ShouldBeLessThanOrEqualTo(17);
    }

    /// <summary>Rams and hawks roam there from the start and again each morning.</summary>
    [Test]
    public void RamsAndHawksRoam()
    {
        Count("ram").ShouldBe(5);
        Count("hawk").ShouldBe(4);

        game.State.Enemies.Clear();
        game.Sleep();

        Count("ram").ShouldBe(5);
        Count("hawk").ShouldBe(4);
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

    private void Eligible(string villager, bool expected)
        => game.Services.Settlement.IsEligible(game.Context, villager).ShouldBe(expected, villager);

    private int Count(string kind)
        => game.State.Enemies.Count(enemy => enemy.Map == "highlands" && enemy.Kind == kind);

    private void Weary()
    {
        player.Energy = 3;
        player.Health = 4;
    }

    private void Bathe()
    {
        game.Stand(player, new Cell(pool.X, pool.Y + 1), "highlands");
        game.Send(player, CommandKind.Interact, pool);
    }
}
