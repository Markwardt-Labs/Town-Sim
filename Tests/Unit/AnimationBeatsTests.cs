namespace Markwardt.TownSim;

/// <summary>Tests of how long each frame of a movement that plays once lasts.</summary>
internal sealed class AnimationBeatsTests(Node testScene) : TestClass(testScene)
{
    private readonly AnimationTable table = new();

    /// <summary>Without beats every frame lasts the same, and the last frame is never passed.</summary>
    [Test]
    public void EqualFramesWithoutBeats()
    {
        AnimationInfo use = table.Find("use")!;

        use.Beats.ShouldBeNull();
        use.FrameAt(0f).ShouldBe(0f);
        ((int)use.FrameAt(0.5f)).ShouldBe(1);
        use.FrameAt(1f).ShouldBeLessThan(3f);
        use.FrameAt(5f).ShouldBeLessThan(3f);
        use.FrameAt(-1f).ShouldBe(0f);
    }

    /// <summary>A stroke strikes faster than it winds up and holds its last frame, and its frames always run in order.</summary>
    [Test]
    public void StrokesWindUpSlowlyAndHold()
    {
        foreach (string name in new[] { "hoe", "axe", "pickaxe", "hammer", "slash_a", "slash_b", "thrust", "bow" })
        {
            AnimationInfo info = table.Find(name)!;

            info.Beats.ShouldNotBeNull(name);
            info.Beats!.Count.ShouldBe(info.Frames, name);
            info.Beats.Last().ShouldBeGreaterThan(info.Beats.Min() * 1.5f, name);
            info.Beats.Min().ShouldBeLessThan(info.Beats[0], name);

            float last = 0f;

            for (int step = 0; step <= 100; step++)
            {
                float frame = info.FrameAt(step / 100f);
                frame.ShouldBeGreaterThanOrEqualTo(last, name);
                frame.ShouldBeLessThan(info.Frames, name);
                last = frame;
            }

            ((int)info.FrameAt(1f)).ShouldBe(info.Frames - 1, name);
        }
    }

    /// <summary>The strike frame passes in a shorter time than the windup frame.</summary>
    [Test]
    public void TheStrikeIsBriefer()
    {
        AnimationInfo hoe = table.Find("hoe")!;
        float total = hoe.Beats!.Sum();

        (hoe.Beats![2] / total).ShouldBeLessThan(hoe.Beats[0] / total);
        ((int)hoe.FrameAt(hoe.Beats[0] / total * 0.99f)).ShouldBe(0);
        ((int)hoe.FrameAt((hoe.Beats[0] + 0.01f) / total)).ShouldBe(1);
    }
}
