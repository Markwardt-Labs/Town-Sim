namespace Markwardt.TownSim;

/// <summary>Tests of the foot of the rainbow and of fairy rings.</summary>
internal sealed class WonderTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private PlayerState friend = null!;

    /// <summary>Starts a game for two.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        friend = game.State.Players.Values.Last();
    }

    /// <summary>The rainbow comes down once, on open ground that can be walked to, and the news says which area.</summary>
    [Test]
    public void ARainbowComesDownWhereItCanBeReached()
    {
        Rainbow();
        game.Services.Sky.Update(game.Context);
        game.Services.Wonders.Arch(game.Context);

        (MapState map, Cell cell) = Sights(ObjectKind.RainbowEnd).ShouldHaveSingleItem();

        map.AreaAt(cell).ShouldBe("settlement");
        map.IsBlocked(cell).ShouldBeFalse();
        game.Services.Pathfinder.Find(map, map.PlaceOf("settlement", "plaza"), cell).ShouldNotBeEmpty();
        game.Messages.ShouldContain("The rainbow comes down around the farm. Something shimmers at its foot.");
    }

    /// <summary>It only ever comes down out of doors in places the farmers have opened up, on every seed.</summary>
    [Test]
    public void TheRainbowKeepsToOpenedAreas()
    {
        game.World.Cleared.UnionWith(["log", "bridge"]);
        HashSet<string> seen = [];

        for (int turn = 0; turn < 60; turn++)
        {
            game.Services.Wonders.Arch(game.Context);
            (MapState map, Cell cell) = Sights(ObjectKind.RainbowEnd).ShouldHaveSingleItem();
            string area = map.AreaAt(cell);
            Cell start = map.TryPlace(area, "spawn", out Cell spawn) ? spawn : map.PlaceOf(area, "plaza");
            game.Services.Pathfinder.Find(map, start, cell).ShouldNotBeEmpty(area);
            seen.Add(area);
            game.Services.Wonders.Fade(game.Context);
        }

        seen.ShouldBe(["settlement", "forest", "river"], ignoreOrder: true);
    }

    /// <summary>Whoever reaches it from close by takes what is there, once; from afar there is nothing to take.</summary>
    [Test]
    public void TheEndOfTheRainbowPaysOnce()
    {
        Rainbow();
        (MapState map, Cell cell) = Sights(ObjectKind.RainbowEnd).Single();
        int money = game.World.Money;

        game.Stand(player, new Cell(cell.X + 8, cell.Y), map.Id);
        game.Send(player, CommandKind.Interact, cell);
        game.World.Money.ShouldBe(money);

        game.Stand(player, new Cell(cell.X, cell.Y + 1), map.Id);
        game.Send(player, CommandKind.Interact, cell);

        (game.World.Money - money).ShouldBeInRange(150, 500);
        game.World.Totals["rainbows"].ShouldBe(1);
        Sights(ObjectKind.RainbowEnd).ShouldBeEmpty();

        money = game.World.Money;
        game.Send(player, CommandKind.Interact, cell);
        game.World.Money.ShouldBe(money);
    }

    /// <summary>What lies there is settled as it comes down, and the finder keeps exactly that: nothing from a pot of gold, which holds more coins.</summary>
    [Test]
    public void TheFinderGetsWhatLiesThere()
    {
        HashSet<string> seen = [];

        for (int turn = 0; turn < 80; turn++)
        {
            game.Services.Wonders.Arch(game.Context);
            (MapState map, Cell cell) = Sights(ObjectKind.RainbowEnd).Single();
            string hoard = map.ObjectAt(cell)!.Item;
            seen.Add(hoard);
            for (int slot = 0; slot < player.Inventory.Count; slot++)
            {
                player.Inventory[slot] = null;
            }

            int money = game.World.Money;
            game.Stand(player, new Cell(cell.X, cell.Y + 1), map.Id);
            game.Send(player, CommandKind.Interact, cell);

            (game.World.Money - money).ShouldBeInRange(hoard.Length == 0 ? 300 : 150, hoard.Length == 0 ? 500 : 350);
            player.Inventory.OfType<ItemStack>().Select(stack => (stack.Item, stack.Count)).ShouldBe(hoard.Length == 0 ? [] : [(hoard, 1)]);
        }

        seen.ShouldBe([.. game.Services.Catalog.RainbowFinds, ""], ignoreOrder: true);
    }

    /// <summary>Whoever arrives while a sight is about is told of it, and nobody else is told again.</summary>
    [Test]
    public void ArrivalsHearOfTheSights()
    {
        game.Simulation.Join("Cy");
        game.Messages.ShouldNotContain(said => said.Contains("rainbow") || said.Contains("fairy ring"));

        Rainbow();
        Ring();
        game.Context.Events.Clear();
        game.Simulation.Join("Di");

        game.Context.Events.Where(happened => happened.Player == "di").Select(happened => happened.Text).ShouldBe(
            ["A rainbow has come down around the farm. Something still shimmers at its foot.", "A fairy ring is up around the farm."], ignoreOrder: true);
        game.Context.Events.ShouldNotContain(happened => happened.Player != "di" && happened.Text.Contains("fairy ring"));
    }

    /// <summary>It is gone when the rainbow is, at evening or with the day.</summary>
    [Test]
    public void TheEndGoesWithTheRainbow()
    {
        Rainbow();
        game.State.Phase = DayPhase.Evening;
        game.Services.Sky.Update(game.Context);
        Sights(ObjectKind.RainbowEnd).ShouldBeEmpty();

        game.State.Phase = DayPhase.Afternoon;
        game.World.SkyShown = null;
        Rainbow();
        game.World.Weather = game.World.Forecast = Weather.Sunny;
        game.Sleep();
        Sights(ObjectKind.RainbowEnd).ShouldBeEmpty();
    }

    /// <summary>Rings spring up only on some mornings after rain, never in winter, each on a clear patch of grass, and the day takes them.</summary>
    [Test]
    public void RingsFollowRain()
    {
        Grow(Weather.Sunny, 60).ShouldBe(0);

        game.World.Day = (28 * 3) + 2;
        Grow(Weather.Rain, 60).ShouldBe(0);

        game.World.Day = 2;
        int grown = Grow(Weather.Rain, 90);
        grown.ShouldBeInRange(15, 50);

        game.Services.Wonders.Clear(game.Context);

        while (Sights(ObjectKind.FairyRing).Count == 0)
        {
            game.Services.Wonders.NewDay(game.Context, Weather.Storm);
        }

        (MapState map, Cell cell) = Sights(ObjectKind.FairyRing).Single();
        map.GroundAt(cell).ShouldBe(Ground.Grass);
        map.IsBlocked(cell).ShouldBeFalse();
        game.Messages.ShouldContain("A fairy ring has sprung up around the farm.");

        game.World.Weather = game.World.Forecast = Weather.Sunny;
        game.Sleep();
        Sights(ObjectKind.FairyRing).ShouldBeEmpty();
    }

    /// <summary>Dancing inside a ring rewards each farmer once a day, and dancing outside it or waving in it does nothing.</summary>
    [Test]
    public void ADanceInTheRingIsRewardedOnce()
    {
        Cell ring = Ring();

        game.Stand(player, new Cell(ring.X + 3, ring.Y));
        Dance(player);
        player.ActiveBuffs(game.State.Minutes).ShouldBeEmpty();

        game.Stand(player, ring);
        game.Send(player, CommandKind.Emote, number: 1);
        game.Run(1.1f);
        player.ActiveBuffs(game.State.Minutes).ShouldBeEmpty();

        Dance(player);
        player.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(1);
        Favors(player).ShouldBe(1);

        player.Buffs.Clear();
        Dance(player);
        player.ActiveBuffs(game.State.Minutes).ShouldBeEmpty();
        Favors(player).ShouldBe(1);
        game.World.Totals["rings"].ShouldBe(1);
    }

    /// <summary>Two farmers dancing in the ring together get a second favor each, but not where the other danced too long before or is not in it.</summary>
    [Test]
    public void DancingTogetherPleasesTheRing()
    {
        Cell ring = Ring();
        game.Stand(player, ring);
        game.Stand(friend, new Cell(ring.X + 1, ring.Y));

        Dance(player);
        game.Run(5);
        Dance(friend);
        Favors(player).ShouldBe(1);
        Favors(friend).ShouldBe(1);

        Dance(player);
        Favors(player).ShouldBe(2);
        Favors(friend).ShouldBe(2);

        Dance(friend);
        Dance(player);
        Favors(player).ShouldBe(2);
        Favors(friend).ShouldBe(2);
    }

    /// <summary>A farmer who is down cannot dance for a reward.</summary>
    [Test]
    public void TheDownedDoNotDance()
    {
        game.Stand(player, Ring());
        player.Activity = PlayerActivity.Downed;

        Dance(player);

        player.RingDay.ShouldBe(0);
    }

    /// <summary>Both sights can be walked through.</summary>
    [Test]
    public void NeitherBlocksTheWay()
    {
        Cell cell = Ring();
        game.Farm.IsBlocked(cell).ShouldBeFalse();
        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.RainbowEnd, Health = 1 };
        game.Farm.IsBlocked(cell).ShouldBeFalse();
    }

    private void Rainbow()
    {
        game.World.Sky = SkyEvent.Rainbow;
        game.State.Phase = DayPhase.Afternoon;
        game.Services.Sky.Update(game.Context);
    }

    private Cell Ring()
    {
        Cell cell = TestAt.Of("settlement", 30, 26);
        game.Clear(game.Farm, cell);
        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.FairyRing, Health = 1 };
        return cell;
    }

    private void Dance(PlayerState dancer)
    {
        game.Send(dancer, CommandKind.Emote, number: 4);
        game.Run(1.1f);
    }

    private int Favors(PlayerState dancer)
        => game.Services.Catalog.RingFavors[game.World.Season].Sum(dancer.Inventory.CountOf);

    private int Grow(Weather before, int mornings)
    {
        int grown = 0;

        for (int morning = 0; morning < mornings; morning++)
        {
            game.Services.Wonders.NewDay(game.Context, before);
            grown += Sights(ObjectKind.FairyRing).Count;
            game.Services.Wonders.Clear(game.Context);
        }

        return grown;
    }

    private List<(MapState Map, Cell Cell)> Sights(ObjectKind kind)
        => [.. game.State.Maps.Values.SelectMany(map => map.Objects.Where(pair => pair.Value.Kind == kind).Select(pair => (map, map.CellAt(pair.Key))))];
}
