namespace Markwardt.TownSim;

/// <summary>Tests of keeping what floats clear of the banks.</summary>
internal sealed class WatersTests(Node testScene) : TestClass(testScene)
{
    private readonly Vector2 reach = new(8, 4);

    /// <summary>What has water all under it is left where it is.</summary>
    [Test]
    public void OpenWaterLeavesThingsBe()
    {
        Waters waters = new(at => at.X - 100);

        waters.Holds(new Vector2(120, 40), reach).ShouldBeTrue();
        waters.Clear(new Vector2(120, 40), reach, 10).ShouldBe(new Vector2(120, 40));
    }

    /// <summary>What reaches over a bank is moved out until it no longer does, along the way away from the land.</summary>
    [Test]
    public void ThingsAreMovedOffTheBank()
    {
        Waters waters = new(at => at.X - 100);
        Vector2 wanted = new(103, 40);

        waters.Holds(wanted, reach).ShouldBeFalse();
        Vector2 shown = waters.Clear(wanted, reach, 10);

        waters.Holds(shown, reach).ShouldBeTrue();
        shown.X.ShouldBeInRange(108, 111);
        shown.Y.ShouldBe(40, 0.01f);
    }

    /// <summary>Nothing is moved further than it may be.</summary>
    [Test]
    public void MovesAreLimited()
    {
        Waters waters = new(at => at.X - 100);
        Vector2 wanted = new(96, 40);

        waters.Clear(wanted, reach, 3).DistanceTo(wanted).ShouldBeInRange(2, 3.01f);
    }

    /// <summary>In a channel too narrow for it, a thing stays in the middle rather than being pushed onto one bank.</summary>
    [Test]
    public void ANarrowChannelKeepsThingsInTheMiddle()
    {
        Waters waters = new(at => 3 - MathF.Abs(at.Y - 40));
        Vector2 shown = waters.Clear(new Vector2(20, 40), reach, 10);

        shown.ShouldBe(new Vector2(20, 40));
    }
}
