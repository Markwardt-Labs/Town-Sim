namespace Markwardt.TownSim;

/// <summary>Tests of the sounds of the body: hunger, a meal taking hold and a low heart.</summary>
internal sealed class VitalCuesTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A stomach starts to rumble as it empties, then every so often, with a low warning at starving.</summary>
    [Test]
    public void HungerRumblesAndStarvingWarns()
    {
        IVitalCues cues = new VitalCues();
        PlayerState player = new() { Fullness = 1000 };
        cues.Watch(player, 400, 0.1f).ShouldBeNull();

        player.Fullness = 200;
        cues.Watch(player, 400, 0.1f).ShouldBe("rumble");
        cues.Watch(player, 400, 0.1f).ShouldBeNull();
        cues.Watch(player, 400, 80).ShouldBe("rumble");

        player.Fullness = 0;
        cues.Watch(player, 400, 0.1f).ShouldBe("debuff");
        cues.Watch(player, 400, 0.1f).ShouldBeNull();

        player.Fullness = 900;
        cues.Watch(player, 400, 100).ShouldBeNull();
    }

    /// <summary>A meal's effect starting or being replaced by a stronger one chimes; one already working at the start does not.</summary>
    [Test]
    public void ABuffChimesWhenItStartsOrIsReplaced()
    {
        IVitalCues cues = new VitalCues();
        PlayerState player = new() { Buffs = new Dictionary<BuffKind, ActiveBuff> { [BuffKind.Speed] = new ActiveBuff { Potency = 1 } } };
        cues.Watch(player, 400, 0.1f).ShouldBeNull();
        cues.Watch(player, 401, 0.1f).ShouldBeNull();

        player.Buffs[BuffKind.Might] = new ActiveBuff { Potency = 1 };
        cues.Watch(player, 402, 0.1f).ShouldBe("buff");
        cues.Watch(player, 403, 0.1f).ShouldBeNull();

        player.Buffs[BuffKind.Might] = new ActiveBuff { Potency = 2 };
        cues.Watch(player, 404, 0.1f).ShouldBe("buff");
        cues.Watch(player, 600, 0.1f).ShouldBeNull();
    }

    /// <summary>A heart nearly spent beats aloud, at a slow pace, and goes quiet once the player is down.</summary>
    [Test]
    public void ALowHeartBeats()
    {
        IVitalCues cues = new VitalCues();
        PlayerState player = new() { Health = 100, MaxHealth = 100 };
        cues.Watch(player, 400, 0.1f).ShouldBeNull();

        player.Health = 20;
        cues.Watch(player, 400, 0.1f).ShouldBe("heartbeat");
        cues.Watch(player, 400, 0.5f).ShouldBeNull();
        cues.Watch(player, 400, 0.8f).ShouldBe("heartbeat");

        player.Health = 0;
        cues.Watch(player, 400, 2).ShouldBeNull();
    }
}
