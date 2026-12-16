namespace Markwardt.TownSim;

/// <summary>Noticing what was felled, broken or struck.</summary>
internal sealed class ObjectWatchTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private readonly ObjectWatch watch = new();
    private MapState map = null!;

    /// <summary>Takes a first look at a farm with nothing about one spot.</summary>
    [Setup]
    public void Setup()
    {
        TestGame game = new();
        map = game.Farm;
        game.Clear(map, spot);
        watch.Forget();
    }

    /// <summary>A felled tree topples and leaves the watcher nothing to say a second time.</summary>
    [Test]
    public void AFelledTreeTopplesOnce()
    {
        Put(ObjectKind.Tree, 5);
        Look().ShouldBeEmpty();
        Put(ObjectKind.Stump, 3);

        Look().ShouldBe([new Broken { Index = map.Index(spot), Kind = BreakKind.Topple, Was = ObjectKind.Tree }]);
        Look().ShouldBeEmpty();
    }

    /// <summary>A struck rock jolts, and a broken one shatters.</summary>
    [Test]
    public void ARockJoltsAndThenShatters()
    {
        Put(ObjectKind.Rock, 3);
        Look();
        map.ObjectAt(spot)!.Health = 1;

        Look().Select(broken => broken.Kind).ShouldBe([BreakKind.Jolt]);

        map.Objects.Remove(map.Index(spot));

        Look().Select(broken => broken.Kind).ShouldBe([BreakKind.Shatter]);
    }

    /// <summary>What the turn of the day or of its part changes is not shown as breaking, nor is anything after a forget.</summary>
    [Test]
    public void ChangesBetweenLooksAtOtherTimesAreNotShown()
    {
        Put(ObjectKind.Weed, 1);
        Look();
        map.Objects.Remove(map.Index(spot));
        watch.Look(map, 1, DayPhase.Afternoon).ShouldBeEmpty();

        Put(ObjectKind.Weed, 1);
        watch.Look(map, 1, DayPhase.Afternoon);
        map.Objects.Remove(map.Index(spot));
        watch.Look(map, 2, DayPhase.Afternoon).ShouldBeEmpty();

        Put(ObjectKind.Weed, 1);
        watch.Look(map, 2, DayPhase.Afternoon);
        map.Objects.Remove(map.Index(spot));
        watch.Forget();
        watch.Look(map, 2, DayPhase.Afternoon).ShouldBeEmpty();
    }

    /// <summary>A picked up decoration is not broken.</summary>
    [Test]
    public void APickedUpDecorationDoesNotShatter()
    {
        Put(ObjectKind.Placed, 1);
        Look();
        map.Objects.Remove(map.Index(spot));

        Look().ShouldBeEmpty();
    }

    private void Put(ObjectKind kind, int health)
        => map.Objects[map.Index(spot)] = new MapObject { Kind = kind, Item = "thing", Health = health };

    private IReadOnlyList<Broken> Look()
        => watch.Look(map, 1, DayPhase.Morning);
}
