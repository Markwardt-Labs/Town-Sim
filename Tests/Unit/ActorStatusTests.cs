namespace Markwardt.TownSim;

/// <summary>Tests of which animation a character plays for what it is doing.</summary>
internal sealed class ActorStatusTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Standing still idles and walking walks.</summary>
    [Test]
    public void StandingAndWalking()
    {
        new ActorStatus().Animation.ShouldBe("idle");
        new ActorStatus { Moving = true }.Animation.ShouldBe("walk");
        new ActorStatus { Moving = true, Runs = true }.Animation.ShouldBe("run");
        new ActorStatus { Moving = true, Runs = true, Sprinting = true }.Animation.ShouldBe("sprint");
        new ActorStatus { Runs = true }.Animation.ShouldBe("idle");
    }

    /// <summary>A seated figure sits whatever else it carries, unless it is riding or has just been hit.</summary>
    [Test]
    public void SeatedFiguresSit()
    {
        new ActorStatus { Seated = true }.Animation.ShouldBe("sit");
        new ActorStatus { Seated = true, Dining = true, Held = "bread" }.Animation.ShouldBe("dine");
        new ActorStatus { Activity = PlayerActivity.Sitting, Act = PlayerAct.Eating, Held = "bread" }.Animation.ShouldBe("dine");
        new ActorStatus { Activity = PlayerActivity.Sitting, Act = PlayerAct.Eating, Drinking = true, Held = "ale" }.Animation.ShouldBe("sit", "a fork is not raised to a mug");
        new ActorStatus { Seated = true, Fidgets = true, Prize = "carp" }.Animation.ShouldBe("sit");
        new ActorStatus { Seated = true, Mounted = true }.Animation.ShouldBe("ride");
        new ActorStatus { Seated = true, Hurt = true }.Animation.ShouldBe("hurt");
        new ActorStatus { Fidgets = true }.Animation.ShouldBe("idle");
    }

    /// <summary>Walking in the reef is swimming, and only there.</summary>
    [Test]
    public void TheReefIsSwum()
    {
        new ActorStatus { Moving = true, Map = "reef" }.Animation.ShouldBe("swim");
        new ActorStatus { Moving = false, Map = "reef" }.Animation.ShouldBe("idle");
        new ActorStatus { Moving = true, Map = "settlement" }.Animation.ShouldBe("walk");
        new ActorStatus { Moving = true, Sprinting = true, Map = "settlement" }.Animation.ShouldBe("sprint");
        new ActorStatus { Moving = true, Sprinting = true, Map = "reef" }.Animation.ShouldBe("swim");
        new ActorStatus { Sprinting = true, Map = "settlement" }.Animation.ShouldBe("idle");
    }

    /// <summary>A rower keeps their seat while the boat goes, even with something just eaten or a gesture made.</summary>
    [Test]
    public void ARowerStaysSeated()
    {
        new ActorStatus { Afloat = true }.Animation.ShouldBe("sit");
        new ActorStatus { Afloat = true, Moving = true, Runs = true }.Animation.ShouldBe("sit");
        new ActorStatus { Afloat = true, Moving = true, Gesture = "wave" }.Animation.ShouldBe("sit");
        new ActorStatus { Afloat = true, Moving = true, Act = PlayerAct.Eating }.Animation.ShouldBe("sit");
        new ActorStatus { Afloat = true, Gesture = "wave" }.Animation.ShouldBe("wave");
        new ActorStatus { Afloat = true, Act = PlayerAct.Eating }.Animation.ShouldBe("eat");
    }

    /// <summary>Each tool has its own swing.</summary>
    [Test]
    public void EachToolSwingsItsOwnWay()
    {
        (string Held, string Animation)[] swings =
        [
            ("hoe", "hoe"), ("hoe_2", "hoe"), ("watering_can", "water"), ("watering_can_1", "water"), ("axe", "axe"), ("axe_3", "axe"), ("pickaxe", "pickaxe"), ("pickaxe_1", "pickaxe"),
            ("spear", "thrust"), ("war_hammer", "hammer"), ("net", "net"), ("bow", "bow"), ("snowball", "use"), ("wet_sand", "use"), ("firework", "use"),
        ];

        foreach ((string held, string animation) in swings)
        {
            new ActorStatus { Activity = PlayerActivity.Swinging, Held = held }.Animation.ShouldBe(animation, held);
        }

        new ActorStatus { Activity = PlayerActivity.Swinging }.Animation.ShouldBe("use");
    }

    /// <summary>Every sword chops the same way, swing after swing.</summary>
    [Test]
    public void SwordsChop()
    {
        foreach (string sword in new[] { "sword", "sword_1", "sword_2", "gladius", "khopesh", "obsidian_blade" })
        {
            new ActorStatus { Activity = PlayerActivity.Swinging, Held = sword, Swings = 1 }.Animation.ShouldBe("slash", sword);
            new ActorStatus { Activity = PlayerActivity.Swinging, Held = sword, Swings = 2 }.Animation.ShouldBe("slash", sword);
        }
    }

    /// <summary>The other activities each show their own animation.</summary>
    [Test]
    public void ActivitiesHaveAnimations()
    {
        new ActorStatus { Activity = PlayerActivity.Casting }.Animation.ShouldBe("wait");
        new ActorStatus { Activity = PlayerActivity.Reeling }.Animation.ShouldBe("reel");
        new ActorStatus { Activity = PlayerActivity.Sleeping }.Animation.ShouldBe("sleep");
        new ActorStatus { Activity = PlayerActivity.Downed }.Animation.ShouldBe("down");
        new ActorStatus { Activity = PlayerActivity.Soaking }.Animation.ShouldBe("soak");
        new ActorStatus { Mounted = true }.Animation.ShouldBe("ride");
        new ActorStatus { Mounted = true, Moving = true }.Animation.ShouldBe("ride");
    }

    /// <summary>The gestures made while carrying on as usual each have an animation.</summary>
    [Test]
    public void ActsHaveAnimations()
    {
        new ActorStatus { Act = PlayerAct.Eating }.Animation.ShouldBe("eat");
        new ActorStatus { Act = PlayerAct.Gathering }.Animation.ShouldBe("pickup");
        new ActorStatus { Act = PlayerAct.Playing }.Animation.ShouldBe("play");
        new ActorStatus { Act = PlayerAct.Using, Held = "gold_pan" }.Animation.ShouldBe("pan");
        new ActorStatus { Act = PlayerAct.Using, Held = "toy_ball" }.Animation.ShouldBe("use");
        new ActorStatus { Act = PlayerAct.Eating, Drinking = true }.Animation.ShouldBe("drink");
        new ActorStatus { Act = PlayerAct.Gifting }.Animation.ShouldBe("gift");
        new ActorStatus { Act = PlayerAct.Catching }.Animation.ShouldBe("catch");
        new ActorStatus { Act = PlayerAct.Using }.Animation.ShouldBe("use");
        new ActorStatus { Gesture = "wave" }.Animation.ShouldBe("wave");
        new ActorStatus { Gesture = "cheer" }.Animation.ShouldBe("cheer");
        new ActorStatus { Gesture = "alarm" }.Animation.ShouldBe("alarm");
    }

    /// <summary>Being hit interrupts walking and swinging but not being down or asleep.</summary>
    [Test]
    public void AHitInterruptsMost()
    {
        new ActorStatus { Hurt = true, Moving = true }.Animation.ShouldBe("hurt");
        new ActorStatus { Hurt = true, Activity = PlayerActivity.Swinging, Held = "sword" }.Animation.ShouldBe("hurt");
        new ActorStatus { Hurt = true, Activity = PlayerActivity.Downed }.Animation.ShouldBe("down");
        new ActorStatus { Hurt = true, Activity = PlayerActivity.Sleeping }.Animation.ShouldBe("sleep");
    }

    /// <summary>A swing wins over a walk, and walking off takes over from a gesture, so nobody glides along standing.</summary>
    [Test]
    public void OnlyASwingBeatsWalking()
    {
        new ActorStatus { Activity = PlayerActivity.Swinging, Held = "hoe", Moving = true }.Animation.ShouldBe("hoe");
        new ActorStatus { Act = PlayerAct.Eating, Moving = true, Map = "settlement" }.Animation.ShouldBe("walk");
        new ActorStatus { Gesture = "wave", Moving = true, Map = "settlement" }.Animation.ShouldBe("walk");
        new ActorStatus { Act = PlayerAct.Eating }.Animation.ShouldBe("eat");
        new ActorStatus { Gesture = "wave" }.Animation.ShouldBe("wave");
    }

}
