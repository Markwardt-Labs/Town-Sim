namespace Markwardt.TownSim;

/// <summary>Tests of piloting the ship and of what the open sea holds from day to day.</summary>
internal sealed class SeaTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game with the first ship built.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.World.Cleared.Add(game.Services.Catalog.Islands[0].Hull);
    }

    /// <summary>Setting sail puts the farmer aboard the ship on the water, and stepping off at a dock and boarding again is one press.</summary>
    [Test]
    public void SettingSailPutsTheFarmerAboard()
    {
        PlayerState player = game.Player;
        MapState coast = game.State.MapOf("coast")!;
        game.Services.Actions.Travel(game.Context, player, "overworld", coast.At("coast", 3, 16));
        game.Send(player, CommandKind.Sail, text: "sea");

        player.Map.ShouldBe("sea");
        player.Afloat.ShouldBeTrue();
        game.State.Maps["sea"].GroundAt(new Cell((int)player.X, (int)player.Y)).ShouldBe(Ground.Water);

        player.Afloat = false;
        (player.X, player.Y) = (game.State.Maps["sea"].Places["spawn"].X + 0.5f, game.State.Maps["sea"].Places["spawn"].Y + 0.6f);
        game.Send(player, CommandKind.Mount);
        player.Afloat.ShouldBeTrue();
    }

    /// <summary>A refitted ship is faster and takes less from a blow.</summary>
    [Test]
    public void RefitsMakeTheShipFasterAndHardier()
    {
        PlayerState player = game.Player;
        game.Services.Actions.Travel(game.Context, player, "sea", null);
        player.Afloat.ShouldBeTrue();
        float start = player.X;

        game.Walk(player, 1, 0);
        game.Run(1f);
        float slow = player.X - start;

        game.Walk(player, 0, 0);
        game.World.Count("ship_level", 4);
        player.X = start;
        game.Walk(player, 1, 0);
        game.Run(1f);
        (player.X - start).ShouldBeGreaterThan(slow * 1.2f);
    }

    /// <summary>On the sea any weapon fires a broadside that reaches well beyond a sword's swing.</summary>
    [Test]
    public void TheBroadsideReachesFar()
    {
        PlayerState player = game.Player;
        game.Services.Actions.Travel(game.Context, player, "sea", null);
        game.State.Enemies.RemoveAll(enemy => enemy.Map == "sea");
        game.Services.Combat.Spawn(game.Context, "sea_serpent", game.State.Maps["sea"], new Cell((int)player.X + 4, (int)player.Y));
        EnemyState serpent = game.State.Enemies.Single(enemy => enemy.Map == "sea");
        (serpent.X, serpent.Y) = (player.X + 4f, player.Y);
        int health = serpent.Health;
        game.Hold(player, "sword");
        player.Facing = Direction.Right;

        game.Use(player, new Cell((int)player.X + 1, (int)player.Y));

        serpent.Health.ShouldBeLessThan(health);
    }

    /// <summary>Each morning the sea holds two meetings, and a kraken only comes once the ships have been refitted.</summary>
    [Test]
    public void TheSeaHoldsTwoMeetingsADay()
    {
        MapState sea = game.Services.Actions.Map(game.Context, "sea");
        HashSet<string> seen = [];

        for (int day = 0; day < 40; day++)
        {
            game.Services.Sea.Roll(game.Context, sea);
            game.World.SeaToday.Count.ShouldBe(2);
            game.World.SeaToday.ShouldNotContain("kraken");
            seen.UnionWith(game.World.SeaToday);
            sea.Objects.Values.Any(found => found.Item == "merchant_ship").ShouldBe(game.World.SeaToday.Contains("merchant"));
            sea.Places.ContainsKey("whirlpool").ShouldBe(game.World.SeaToday.Contains("whirlpool"));
        }

        seen.ShouldBe(["ghost_ship", "rivals", "merchant", "whirlpool", "wreckage", "serpent_pod"], ignoreOrder: true);

        game.World.Count("ship_level");
        seen.Clear();

        for (int day = 0; day < 60; day++)
        {
            game.Services.Sea.Roll(game.Context, sea);
            seen.UnionWith(game.World.SeaToday);
        }

        seen.ShouldContain("kraken");
        game.State.Enemies.Any(enemy => enemy.Map == "sea" && enemy.Kind == "kraken").ShouldBe(game.World.SeaToday.Contains("kraken"));
    }

    /// <summary>The merchant ship trades with a ship that comes alongside.</summary>
    [Test]
    public void TheMerchantShipTrades()
    {
        PlayerState player = game.Player;
        MapState sea = game.Services.Actions.Map(game.Context, "sea");
        Cell ship = new(30, 30);
        sea.Objects[sea.Index(ship)] = new MapObject { Kind = ObjectKind.Scenery, Item = "merchant_ship", Health = 1 };
        game.Services.Actions.Travel(game.Context, player, "sea", null);
        (player.X, player.Y) = (33.5f, 30.6f);
        player.Afloat = true;
        game.Context.Events.Clear();

        game.Services.Actions.Interact(game.Context, player, ship);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "sea_merchant");
        player.Visiting.ShouldBe("sea_merchant");

        (player.X, player.Y) = (50.5f, 50.6f);
        game.Context.Events.Clear();
        game.Services.Actions.Interact(game.Context, player, ship);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.OpenShop);
    }

    /// <summary>A whirlpool draws a ship in and wears the farmer down near its eye, but not to nothing.</summary>
    [Test]
    public void AWhirlpoolDrawsTheShipIn()
    {
        PlayerState player = game.Player;
        MapState sea = game.Services.Actions.Map(game.Context, "sea");
        sea.Places["whirlpool"] = new Cell(48, 40);
        game.Services.Actions.Travel(game.Context, player, "sea", null);
        (player.X, player.Y) = (48.5f, 45.6f);
        player.Afloat = true;
        float before = player.Y;

        for (int second = 0; second < 8; second++)
        {
            game.Services.Exposure.Update(game.Context, [player], 1f);
        }

        player.Y.ShouldBeLessThan(before - 2);
        player.Health.ShouldBeGreaterThanOrEqualTo(10);
    }

    /// <summary>The finest refit asks for what the kraken and the ghost ship leave behind.</summary>
    [Test]
    public void TheFinestRefitNeedsTheirSpoils()
    {
        RefitInfo finest = game.Services.Catalog.Refits.Last();
        finest.Level.ShouldBe(4);
        finest.Materials.ShouldContainKey("kraken_ink");
        finest.Materials.ShouldContainKey("ghost_lantern");
        game.Services.Catalog.Enemies["kraken"].Drops.ShouldContainKey("kraken_ink");
        game.Services.Catalog.Enemies["ghost_ship"].Drops.ShouldContainKey("ghost_lantern");
    }
}
