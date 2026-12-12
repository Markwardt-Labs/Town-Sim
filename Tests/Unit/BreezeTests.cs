namespace Markwardt.TownSim;

/// <summary>Tests of the wind that leans trees and crops.</summary>
internal sealed class BreezeTests(Node testScene) : TestClass(testScene)
{
    private readonly Rect2 view = new(0, 0, 480, 270);

    /// <summary>A gale blows harder than a breeze, which blows harder than a calm, and snow quiets it.</summary>
    [Test]
    public void TheWindDecidesTheStrength()
    {
        Breeze breeze = new();
        breeze.Strength(Wind.Gale, Weather.Storm).ShouldBeGreaterThan(breeze.Strength(Wind.Breezy, Weather.Sunny));
        breeze.Strength(Wind.Breezy, Weather.Sunny).ShouldBeGreaterThan(breeze.Strength(Wind.Calm, Weather.Sunny));
        breeze.Strength(Wind.Calm, Weather.Snow).ShouldBeLessThan(breeze.Strength(Wind.Calm, Weather.Sunny));
    }

    /// <summary>What is in view leans, and what is far from it is left alone.</summary>
    [Test]
    public void OnlyWhatIsSeenLeans()
    {
        Breeze breeze = new();
        Sprite2D near = new() { Position = new Vector2(100, 100) };
        Sprite2D far = new() { Position = new Vector2(4000, 100) };
        breeze.Add(near, 80, 2);
        breeze.Add(far, 80, 2);
        breeze.Count.ShouldBe(2);
        float most = 0;

        for (int step = 0; step < 100; step++)
        {
            breeze.Step(0.1f, Wind.Breezy, Weather.Sunny, view);
            most = MathF.Max(most, MathF.Abs(near.Skew));
        }

        most.ShouldBeGreaterThan(0);
        far.Skew.ShouldBe(0);
        near.Free();
        far.Free();
    }

    /// <summary>A blow rattles whatever stands near it much further than the breeze does, and the shaking dies away.</summary>
    [Test]
    public void ABlowShakesTheNearTree()
    {
        Breeze breeze = new();
        Sprite2D tree = new() { Position = new Vector2(100, 100) };
        breeze.Add(tree, 80, 1);
        breeze.Shake(new Vector2(300, 100)).ShouldBeFalse();
        breeze.Shake(new Vector2(104, 96)).ShouldBeTrue();
        float most = 0;

        for (int step = 0; step < 12; step++)
        {
            breeze.Step(0.03f, Wind.Calm, Weather.Sunny, view);
            most = MathF.Max(most, MathF.Abs(tree.Skew));
        }

        most.ShouldBeGreaterThan(0.01f);

        for (int step = 0; step < 100; step++)
        {
            breeze.Step(0.05f, Wind.Calm, Weather.Sunny, view);
        }

        MathF.Abs(tree.Skew).ShouldBeLessThan(most);
        tree.Free();
    }

    /// <summary>Pictures that are gone are dropped, and clearing lets everything go still.</summary>
    [Test]
    public void FreedPicturesAreForgotten()
    {
        Breeze breeze = new();
        Sprite2D gone = new() { Position = new Vector2(10, 10) };
        breeze.Add(gone, 32, 1);
        gone.Free();
        breeze.Step(0.1f, Wind.Calm, Weather.Sunny, view);
        breeze.Count.ShouldBe(0);

        Sprite2D kept = new() { Position = new Vector2(10, 10) };
        breeze.Add(kept, 32, 1);
        breeze.Clear();
        breeze.Count.ShouldBe(0);
        kept.Free();
    }

    /// <summary>An effect that grows spreads as it ages, and one that wobbles drifts from side to side.</summary>
    [Test]
    public void EffectsGrowAndWobble()
    {
        Effect smoke = new() { Life = 4, Grow = 1, Wobble = 10, Phase = 1.5f, Scale = Vector2.One };
        smoke._Process(0.5f);
        smoke.Scale.X.ShouldBeGreaterThan(1.4f);
        smoke.Position.X.ShouldNotBe(0);
        smoke.Free();
    }
}
