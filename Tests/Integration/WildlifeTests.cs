namespace Markwardt.TownSim;

/// <summary>Tests of the small animals that live on the maps.</summary>
internal sealed class WildlifeTests(Node testScene) : TestClass(testScene)
{
    private readonly Node2D layer = new();

    // Water with no banks, where only the tiles of the map say what may swim.
    private readonly Waters waters = new(_ => 16);

    // A view of none of the map, for tests that do not care what is seen.
    private readonly Rect2 nowhere = new(-100000, -100000, 1, 1);
    private IArt art = null!;
    private TestGame game = null!;

    /// <summary>Loads the art and puts an empty layer in the scene.</summary>
    /// <returns>A task for the end of loading.</returns>
    [SetupAll]
    public async Task SetupAll()
    {
        art = (await TestScreens.Load()).Art;
        TestScene.AddChild(layer);
    }

    /// <summary>Removes the layer.</summary>
    [CleanupAll]
    public void CleanupAll()
        => layer.QueueFree();

    /// <summary>Starts a world with the player far from the middle.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Animals come out all day, and in the evening the birds fly off, those in sight only taken away once out of it, never fading.</summary>
    [Test]
    public void BirdsRoostInTheEvening()
    {
        MapState map = game.Farm;
        string area = "settlement";
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Afternoon;
        Rect2 view = Bounds(map, area);
        wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
        wildlife.Count.ShouldBeGreaterThan(0);

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
        }

        List<Sprite2D> birds = [.. Shown().Where(node => Is(node, "wild_bird"))];

        // Stand where nothing would startle them, so that only the evening sends them off.
        game.Player.X = -50;
        game.Player.Y = -50;
        game.State.Phase = DayPhase.Evening;
        wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
        birds.ShouldAllBe(bird => !bird.IsQueuedForDeletion() && bird.ZIndex == 4, "the whole map is in sight, so they fly off rather than vanish");

        for (int step = 0; step < 600; step++)
        {
            wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
            Shown().ShouldAllBe(node => node.Modulate.A == 1);
            birds.Where(bird => bird.IsQueuedForDeletion()).ShouldAllBe(bird => !view.Grow(16).HasPoint(bird.Position));
        }

        birds.ShouldAllBe(bird => bird.IsQueuedForDeletion());
        // Five on land at most, and the ducks on the water are counted apart from them.
        wildlife.Count.ShouldBeLessThanOrEqualTo(8);
        Shown().ShouldNotContain(node => Is(node, "wild_bird"));
        wildlife.Clear();
        wildlife.Count.ShouldBe(0);
    }

    /// <summary>Walking up to one sends it running somewhere else on the map, as solid as ever, where it settles.</summary>
    [Test]
    public void RunsOffElsewhere()
    {
        MapState map = game.Farm;
        string area = "settlement";
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Evening;
        int before = layer.GetChildCount();
        wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        // A hedgehog rolls up where it is rather than running, so it is not the one to chase.
        Sprite2D first = layer.GetChildren().Skip(before).OfType<Sprite2D>().First(node => node.GetNodeOrNull("WildShadow") is not null && !Is(node, "wild_hedgehog"));
        Vector2 chaser = first.Position;
        game.Player.X = chaser.X / 16;
        game.Player.Y = chaser.Y / 16;
        Rect2 view = Around(game.Player);
        int count = wildlife.Count;

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
            first.Modulate.A.ShouldBe(1);
        }

        first.IsQueuedForDeletion().ShouldBeFalse();
        first.Position.DistanceTo(chaser).ShouldBeGreaterThan(64);
        map.IsBlocked(new Cell((int)MathF.Floor(first.Position.X / 16), (int)MathF.Floor((first.Position.Y - 4) / 16))).ShouldBeFalse();
        wildlife.Count.ShouldBeGreaterThanOrEqualTo(count);

        // Settled, it stays where it went, wandering only a little.
        Vector2 settled = first.Position;

        for (int step = 0; step < 30; step++)
        {
            wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
        }

        first.Position.DistanceTo(settled).ShouldBeLessThan(40);
        wildlife.Clear();
    }

    /// <summary>A bird flies off when walked up to, its wings going up, level and down, and comes down again somewhere out of sight, never vanishing.</summary>
    [Test]
    public void BirdsLandOutOfSight()
    {
        MapState map = game.Farm;
        string area = "settlement";
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Afternoon;
        Sprite2D? bird = null;

        for (int attempt = 0; attempt < 30 && bird is null; attempt++)
        {
            wildlife.Clear();
            wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
            bird = Shown().FirstOrDefault(node => Is(node, "wild_bird"));
        }

        bird.ShouldNotBeNull();
        game.Player.X = bird.Position.X / 16;
        game.Player.Y = bird.Position.Y / 16;
        Rect2 view = Around(game.Player);
        wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);
        bird.ZIndex.ShouldBe(4);

        float left = Enumerable.Range(0, 4).Select(id => art.Region(art.Coat("wild_bird", id))).First(region => region.Encloses(bird.RegionRect)).Position.X;
        HashSet<int> wings = [];

        for (int step = 0; step < 100 && bird.ZIndex == 4; step++)
        {
            view.Grow(48).HasPoint(bird.Position).ShouldBeTrue("it lands only once out of sight");
            wildlife.Step(layer, game.State, map, waters, view, 0.1f, area);

            if (bird.ZIndex == 4)
            {
                wings.Add((int)(bird.RegionRect.Position.X - left) / 16);
            }
        }

        wings.SetEquals([1, 3, 4]).ShouldBeTrue("it flies on its wing pictures, never the standing one with its legs down");

        bird.IsQueuedForDeletion().ShouldBeFalse();
        bird.ZIndex.ShouldBe(0);
        bird.GetNode<Sprite2D>("WildShadow").Visible.ShouldBeTrue();
        view.Grow(32).HasPoint(bird.Position).ShouldBeFalse();
        bird.Modulate.A.ShouldBe(1);
        wildlife.Clear();
    }

    /// <summary>Once a map is stocked, those that come to make up the numbers come where they cannot be seen.</summary>
    [Test]
    public void NewcomersArriveOutOfSight()
    {
        MapState map = game.Farm;
        string area = "settlement";
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Morning;
        game.Player.X = map.Width / 2f;
        game.Player.Y = map.Height / 2f;
        Rect2 view = Around(game.Player);
        wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);

        // The birds and squirrels go in the evening, unseen, and come back with the morning.
        game.State.Phase = DayPhase.Evening;
        wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        HashSet<Sprite2D> stocked = [.. Shown()];
        game.State.Phase = DayPhase.Morning;
        int come = 0;

        // Each is looked at on the step it comes, since once here it may wander into sight like any other, and the steps are short so that none has time to do so within the one that brought it.
        for (int step = 0; step < 72; step++)
        {
            wildlife.Step(layer, game.State, map, waters, view, 1, area);
            List<Sprite2D> arrived = [.. Shown().Where(node => stocked.Add(node))];
            arrived.ShouldAllBe(node => !view.Grow(16).HasPoint(node.Position));
            come += arrived.Count;
        }

        come.ShouldBeGreaterThan(0);
        wildlife.Clear();
    }

    /// <summary>What lives on land has a shadow under it, which a bird leaves behind as it takes to the air.</summary>
    [Test]
    public void LandAnimalsHaveShadows()
    {
        MapState map = game.State.MapOf("coast")!;
        string area = "coast";
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Afternoon;
        wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);

        // The shore is stocked with crabs as well, and now and then with nothing else.
        for (int attempt = 0; attempt < 20 && !layer.GetChildren().OfType<Sprite2D>().Any(Gull); attempt++)
        {
            wildlife.Clear();
            wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        }

        Sprite2D gull = layer.GetChildren().OfType<Sprite2D>().First(Gull);
        Sprite2D shadow = gull.GetNode<Sprite2D>("WildShadow");
        shadow.Visible.ShouldBeTrue();

        game.Player.X = gull.Position.X / 16;
        game.Player.Y = gull.Position.Y / 16;
        wildlife.Step(layer, game.State, map, waters, Around(game.Player), 0.1f, area);

        shadow.Visible.ShouldBeFalse();
        wildlife.Clear();
    }

    /// <summary>Indoors there are none.</summary>
    [Test]
    public void NoneIndoors()
    {
        game.Stand(game.Player, new Cell(2, 3), "home");
        Wildlife wildlife = new(art, 3);
        wildlife.Step(layer, game.State, game.State.Maps["home"], waters, nowhere, 0.1f, "home");

        wildlife.Count.ShouldBe(0);
    }

    /// <summary>Ducks keep to open water, come in to whoever holds bread and are gone for the winter.</summary>
    [Test]
    public void DucksComeForBread()
    {
        MapState river = game.State.MapOf("river")!;
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Afternoon;
        int before = layer.GetChildCount();
        game.Player.X = 0;
        game.Player.Y = 0;
        wildlife.Step(layer, game.State, river, waters, nowhere, 0.1f, "river");
        List<Sprite2D> ducks = [.. layer.GetChildren().Skip(before).OfType<Sprite2D>().Where(sprite => sprite.GetNodeOrNull("WildShadow") is null && !Is(sprite, "wild_otter"))];
        ducks.Count.ShouldBe(3);
        ducks.ShouldAllBe(duck => river.GroundAt(new Cell((int)(duck.Position.X / 16), (int)((duck.Position.Y - 4) / 16))) == Ground.Water);

        // Someone stands on the water's level, well along from the first duck, with a loaf held out.
        Vector2 start = ducks[0].Position;
        float aside = start.X > 160 ? -64 : 64;
        game.Player.X = (start.X + aside) / 16;
        game.Player.Y = start.Y / 16;
        game.Player.Inventory[11] = new ItemStack { Item = "bread", Count = 1 };
        game.Player.Selected = 11;
        game.Player.Stowed = false;

        for (int step = 0; step < 30; step++)
        {
            wildlife.Step(layer, game.State, river, waters, nowhere, 0.1f, "river");
        }

        ducks[0].Position.DistanceTo(start + new Vector2(aside, 0)).ShouldBeLessThan(MathF.Abs(aside));

        // Winter sends them off, but only where nobody sees them go.
        game.World.Day = 100;
        wildlife.Step(layer, game.State, river, waters, new Rect2(ducks[0].Position - new Vector2(8, 8), new Vector2(16, 16)), 0.1f, "river");
        ducks[0].IsQueuedForDeletion().ShouldBeFalse();
        wildlife.Step(layer, game.State, river, waters, nowhere, 0.1f, "river");
        ducks.ShouldAllBe(duck => duck.IsQueuedForDeletion());
        wildlife.Clear();
    }

    /// <summary>Ducks that have had their season do not stay paddling in plain sight all winter.</summary>
    [Test]
    public void DucksLeaveEvenWhenWatched()
    {
        MapState river = game.State.MapOf("river")!;
        Wildlife wildlife = new(art, 3);
        game.State.Phase = DayPhase.Afternoon;
        wildlife.Step(layer, game.State, river, waters, nowhere, 0.1f, "river");
        List<Sprite2D> ducks = [.. layer.GetChildren().OfType<Sprite2D>().Where(sprite => sprite.GetNodeOrNull("WildShadow") is null && !Is(sprite, "wild_otter"))];
        ducks.Count.ShouldBeGreaterThan(0);

        game.World.Day = 100;
        Rect2 everywhere = new(-9999, -9999, 20000, 20000);

        for (int step = 0; step < 300; step++)
        {
            wildlife.Step(layer, game.State, river, waters, everywhere, 0.1f, "river");
        }

        ducks.ShouldAllBe(duck => !GodotObject.IsInstanceValid(duck) || duck.IsQueuedForDeletion());
        wildlife.Clear();
    }

    /// <summary>A shy animal steps up to whoever holds out what it likes, instead of running from them.</summary>
    [Test]
    public void ComesUpForWhatItLikes()
    {
        MapState map = game.Farm;
        string area = "settlement";
        game.State.Phase = DayPhase.Afternoon;
        Wildlife wildlife = new(art, 3);
        (Sprite2D rabbit, Vector2 aside) = Meet(wildlife, map, area, "wild_rabbit");
        Vector2 start = rabbit.Position;
        Hold("carrot", start + aside);

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        }

        rabbit.Position.DistanceTo(start + aside).ShouldBeLessThan(24);
        wildlife.Clear();
    }

    /// <summary>The farther places have animals of their own, each coming up for what it likes.</summary>
    [Test]
    public void FartherPlacesHaveTheirOwn()
    {
        game.State.Phase = DayPhase.Morning;

        foreach ((string id, string sprite, string liked) in (ReadOnlySpan<(string, string, string)>)[("hollow", "wild_capybara", "melon"), ("dunes", "wild_fennec", "cactus_fruit"), ("headland", "wild_puffin", "sardine"), ("ruins", "wild_cogmouse", "coal")])
        {
            MapState map = game.State.MapOf(id)!;
            game.Player.Map = map.Id;
            Wildlife wildlife = new(art, 3);
            (Sprite2D animal, Vector2 aside) = Meet(wildlife, map, id, sprite);
            Vector2 start = animal.Position;
            Hold(liked, start + aside);

            for (int step = 0; step < 100; step++)
            {
                wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, id);
            }

            animal.Position.DistanceTo(start + aside).ShouldBeLessThan(24, sprite);
            wildlife.Clear();
        }
    }

    /// <summary>The moon hare is abroad only on the evening of a full moon, and comes up for a carrot.</summary>
    [Test]
    public void TheMoonHareKeepsToTheFullMoon()
    {
        MapState map = game.Farm;
        string area = "settlement";
        game.State.Phase = DayPhase.Evening;
        game.World.Day = 19;
        Wildlife wildlife = new(art, 3);

        for (int attempt = 0; attempt < 20; attempt++)
        {
            wildlife.Clear();
            wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
            Shown().ShouldNotContain(node => Is(node, "wild_moonhare"));
        }

        game.World.Day = 20;
        (Sprite2D hare, Vector2 aside) = Meet(wildlife, map, area, "wild_moonhare");
        Vector2 start = hare.Position;
        Hold("carrot", start + aside);

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        }

        hare.Position.DistanceTo(start + aside).ShouldBeLessThan(24);
        wildlife.Clear();
    }

    /// <summary>A hedgehog rolls up when walked up to, unless it is offered a blackberry.</summary>
    [Test]
    public void HedgehogsRollUp()
    {
        MapState map = game.Farm;
        string area = "settlement";
        game.State.Phase = DayPhase.Evening;
        Wildlife wildlife = new(art, 3);
        (Sprite2D hedgehog, Vector2 aside) = Meet(wildlife, map, area, "wild_hedgehog");
        Vector2 start = hedgehog.Position;
        Hold("blackberry", start + (aside / 2));
        wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        Rolled(hedgehog).ShouldBeFalse();

        Hold("hoe", hedgehog.Position + new Vector2(12, 0));
        wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);
        Rolled(hedgehog).ShouldBeTrue();
        wildlife.Clear();
    }

    // Stocks the map until one of a kind is out with open ground to one side of it, and says how far to that side.
    private (Sprite2D Animal, Vector2 Aside) Meet(Wildlife wildlife, MapState map, string area, string sprite)
    {
        game.Player.X = 0;
        game.Player.Y = 0;

        for (int attempt = 0; attempt < 200; attempt++)
        {
            wildlife.Clear();
            wildlife.Step(layer, game.State, map, waters, nowhere, 0.1f, area);

            foreach (Sprite2D animal in Shown().Where(node => Is(node, sprite)))
            {
                foreach (int way in (ReadOnlySpan<int>)[1, -1])
                {
                    if (Enumerable.Range(0, 5).All(pace => Open(map, animal.Position + new Vector2(pace * way * 16, -4))))
                    {
                        return (animal, new Vector2(way * 64, 0));
                    }
                }
            }
        }

        throw new InvalidOperationException($"No {sprite} came out in the open.");
    }

    private bool Open(MapState map, Vector2 at)
    {
        Cell cell = new((int)MathF.Floor(at.X / 16), (int)MathF.Floor(at.Y / 16));
        return map.Contains(cell) && !map.IsBlocked(cell);
    }

    private void Hold(string item, Vector2 at)
    {
        game.Player.X = at.X / 16;
        game.Player.Y = at.Y / 16;
        game.Player.Inventory[11] = new ItemStack { Item = item, Count = 1 };
        game.Player.Selected = 11;
        game.Player.Stowed = false;
    }

    // Whether a hedgehog shows its third picture, which is the ball.
    private bool Rolled(Sprite2D hedgehog)
        => Enumerable.Range(0, 4).Any(id => art.Region(art.Coat("wild_hedgehog", id)).Position + new Vector2(32, 0) == hedgehog.RegionRect.Position);

    private Rect2 Bounds(MapState map, string area)
    {
        List<Cell> cells = [.. new Zone(map, area).Cells];
        int left = cells.Min(cell => cell.X);
        int top = cells.Min(cell => cell.Y);
        return new Rect2(left * 16, top * 16, (cells.Max(cell => cell.X) + 1 - left) * 16, (cells.Max(cell => cell.Y) + 1 - top) * 16);
    }

    private Rect2 Around(PlayerState player)
        => new(new Vector2(player.X * 16, player.Y * 16) - new Vector2(240, 135), new Vector2(480, 270));

    private IEnumerable<Sprite2D> Shown()
        => layer.GetChildren().OfType<Sprite2D>().Where(node => !node.IsQueuedForDeletion());

    // Whether it is one of an animal's colours.
    private bool Is(Sprite2D node, string sprite)
        => Enumerable.Range(0, 4).Any(id => art.Region(art.Coat(sprite, id)).Encloses(node.RegionRect));

    private bool Gull(Sprite2D node)
        => !node.IsQueuedForDeletion() && Is(node, "wild_gull");

    /// <summary>Ducks come out and paddle only where the water, and not merely the tile, is all under them.</summary>
    [Test]
    public void DucksKeepOffTheBanks()
    {
        MapState river = game.Services.Generator.River(5);
        game.State.Maps[river.Id] = river;
        game.State.Phase = DayPhase.Afternoon;
        // As though a bank covered the upper half of every tile.
        Waters banked = new(at => (at.Y % 16) - 2);
        Wildlife wildlife = new(art, 3);
        Node2D pond = new();
        layer.AddChild(pond);

        for (int step = 0; step < 200; step++)
        {
            wildlife.Step(pond, game.State, river, banked, nowhere, 0.1f);
        }

        List<Sprite2D> ducks = [.. pond.GetChildren().OfType<Sprite2D>().Where(node => Is(node, "wild_duck") || Is(node, "wild_whiteduck"))];
        ducks.ShouldNotBeEmpty();
        ducks.ShouldAllBe(node => banked.Holds(node.Position - new Vector2(0, 1), new Vector2(8, 4)));
        wildlife.Clear();
        pond.QueueFree();
    }
}
