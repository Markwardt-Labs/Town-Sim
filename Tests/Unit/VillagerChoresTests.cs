namespace Markwardt.TownSim;

/// <summary>Tests of the work villagers are seen at while they stand at the place their plan sends them to.</summary>
internal sealed class VillagerChoresTests(Node testScene) : TestClass(testScene)
{
    private readonly VillagerChores chores = new();

    /// <summary>Words that only say where or what for give no work: nobody mines while watching the stars from a mine road, or plays the lute at cards.</summary>
    [Test]
    public void WhereAndWhatForAreNotWork()
    {
        foreach (string activity in (string[])["watching the stars come out above the mine road", "playing a hand of cards at the tavern", "lying on the plaza stones and naming the clouds", "waiting out the rain, watching the water", "tracing the Plow from the north rise", "reading out how the Cider Day went"])
        {
            chores.Find(activity).ShouldBeNull(activity);
        }
    }

    /// <summary>The words of a plan pick the work, whatever the casing and punctuation.</summary>
    [Test]
    public void WordsPickTheWork()
    {
        (string Activity, string Animation, string Held)[] cases =
        [
            ("fishing the pond at first light", "wait", "rod"),
            ("Making one last cast", "wait", "rod"),
            ("dozing over a fishing line", "wait", "rod"),
            ("trying his luck along the river", "wait", "rod"),
            ("talking encouragingly to the crops", "water", "watering_can"),
            ("potting seedlings on the sill", "water", "watering_can"),
            ("weeding, then hoeing the rows", "hoe", "hoe"),
            ("chopping firewood", "axe", "axe"),
            ("tapping the stone at the mine entrance", "pickaxe", "pickaxe"),
            ("hammering at the forge", "hammer", "war_hammer"),
            ("working iron at the forge", "hammer", "war_hammer"),
            ("dressing stone in his yard", "hammer", "war_hammer"),
            ("busking at the market", "play", ""),
            ("practicing scales on the plaza", "play", ""),
            ("playing for the supper crowd", "play", ""),
            ("cooling off with an ale", "drink", "ale"),
            ("a quiet meal", "eat", "bread"),
            ("sweeping the porch", "use", ""),
            ("stirring the supper pot", "use", ""),
            ("gathering herbs at the forest edge", "pickup", ""),
            ("doing the evening feed", "pickup", ""),
            ("splitting a loaf at the tavern", "eat", "bread"),
            ("chalking the plaza for the Harvest Boughs", "use", ""),
            ("sheltering from the storm, splitting kindling on the step", "axe", "axe"),
        ];

        foreach ((string activity, string animation, string held) in cases)
        {
            Chore chore = chores.Find(activity).ShouldNotBeNull(activity);
            Seen(chore, 0.05f).Animation.ShouldBe(animation, activity);
            (Seen(chore, 0.05f).Held ?? "").ShouldBe(held, activity);
        }
    }

    /// <summary>Activities with no work in them, and words that only look like work, are left standing.</summary>
    [Test]
    public void OtherThingsAreStoodAbout()
    {
        string[] idle = ["reading by lamplight", "sleeping in", "heating the bath water", "drawing fresh water at the well", "watching the ruins gate", "rocking in a chair", "choosing provisions at the market", "waiting out the rain", "teaching the children", "a fellow traveler", ""];

        foreach (string activity in idle)
        {
            chores.Find(activity).ShouldBeNull(activity);
        }
    }

    /// <summary>Answers are kept, so a plan's words are only read once.</summary>
    [Test]
    public void AnswersAreKept()
    {
        chores.Find("hammering at the forge").ShouldBeSameAs(chores.Find("hammering at the forge"));
        chores.Find("reading").ShouldBeNull();
        chores.Find("reading").ShouldBeNull();
    }

    /// <summary>Work comes in spells of three to five seconds with two to four seconds of standing between, and does not go on without a break.</summary>
    [Test]
    public void WorkIsFollowedByRests()
    {
        Chore chore = chores.Find("chopping wood").ShouldNotBeNull();

        foreach (string villager in (string[])["rowan", "mira", "tobias", "elsa", "finn"])
        {
            float worked = 0;
            float rested = 0;
            bool resting = false;
            List<float> spells = [];
            List<float> breaks = [];

            for (float time = 0; time < 120; time += 0.05f)
            {
                bool working = chores.Pose(new ActorStatus(), chore, villager, time).Animation == "axe";

                if (working)
                {
                    if (resting && rested > 0)
                    {
                        breaks.Add(rested);
                    }

                    resting = false;
                    rested = 0;
                    worked += 0.05f;
                }
                else
                {
                    if (!resting && worked > 0)
                    {
                        spells.Add(worked);
                    }

                    resting = true;
                    worked = 0;
                    rested += 0.05f;
                }
            }

            spells.Count.ShouldBeGreaterThan(5, villager);
            spells.Skip(1).ShouldAllBe(spell => spell >= 2.9f && spell <= 5.1f, villager);
            breaks.Skip(1).ShouldAllBe(pause => pause >= 1.9f && pause <= 4.1f, villager);
        }
    }

    /// <summary>The same villager always keeps the same time, and different villagers do not all swing together.</summary>
    [Test]
    public void EachVillagerKeepsTheirOwnTime()
    {
        Chore chore = chores.Find("chopping wood").ShouldNotBeNull();
        string Track(string villager)
            => string.Concat(Enumerable.Range(0, 200).Select(step => chores.Pose(new ActorStatus(), chore, villager, step * 0.25f).Activity == PlayerActivity.Swinging ? '#' : '.'));

        Track("rowan").ShouldBe(Track("rowan"));
        new[] { "rowan", "mira", "tobias", "elsa", "finn", "ada" }.Select(Track).Distinct().Count().ShouldBeGreaterThan(3);
    }

    /// <summary>Strokes follow one another, each counted, and the last ends with the spell.</summary>
    [Test]
    public void StrokesAreCounted()
    {
        Chore chore = chores.Find("hoeing the rows").ShouldNotBeNull();
        HashSet<int> swings = [];
        ActorStatus basis = new() { Map = "settlement", Fidgets = true };

        for (float time = 0; time < 20; time += 0.05f)
        {
            ActorStatus pose = chores.Pose(basis, chore, "rowan", time);

            if (pose.Activity == PlayerActivity.Swinging)
            {
                pose.Seconds.ShouldBe(1f);
                pose.Held.ShouldBe("hoe");
                swings.Add(pose.Swings);
            }
            else
            {
                pose.ShouldBe(basis);
            }
        }

        swings.Count.ShouldBeInRange(3, 5);
        swings.Order().ShouldBe(Enumerable.Range(0, swings.Count));
    }

    /// <summary>Fishing keeps the rod out and reels now and then, and fishers at rest carry on waiting.</summary>
    [Test]
    public void FishersWaitAndReel()
    {
        Chore chore = chores.Find("fishing the pond").ShouldNotBeNull();
        HashSet<string> shown = [];

        for (float time = 0; time < 30; time += 0.05f)
        {
            ActorStatus pose = chores.Pose(new ActorStatus(), chore, "rowan", time);
            pose.Held.ShouldBe("rod");
            shown.Add(pose.Animation);
        }

        shown.ShouldBe(["wait", "reel"], ignoreOrder: true);
    }

    /// <summary>The way they face, the map and everything else about how they are shown is left as it was.</summary>
    [Test]
    public void TheRestOfTheStatusIsKept()
    {
        Chore chore = chores.Find("busking").ShouldNotBeNull();
        ActorStatus basis = new() { Map = "settlement", Fidgets = true };

        for (float time = 0; time < 20; time += 0.5f)
        {
            ActorStatus pose = chores.Pose(basis, chore, "rowan", time);
            pose.Map.ShouldBe("settlement");
            pose.Fidgets.ShouldBeTrue();
            pose.Moving.ShouldBeFalse();
            pose.Seated.ShouldBeFalse();
        }
    }

    /// <summary>A child plays for a little over a second every seven to thirteen seconds, a cheer and then now and again a wave, and each child at its own times.</summary>
    [Test]
    public void ChildrenPlayNowAndThen()
    {
        string Spells(string child)
            => string.Concat(Enumerable.Range(0, 400).Select(step => chores.Play(child, step * 0.1f) switch { "cheer" => 'c', "wave" => 'w', _ => '.' }));

        string pip = Spells("child:1");
        pip.ShouldContain("c");
        pip.ShouldContain("w");
        pip.Count(letter => letter != '.').ShouldBeInRange(26, 90);
        pip.Replace("w", "c").Split('.', StringSplitOptions.RemoveEmptyEntries)[1..^1].ShouldAllBe(spell => spell.Length >= 12 && spell.Length <= 14);
        Spells("child:2").ShouldNotBe(pip);
        Spells("child:1").ShouldBe(pip);
    }

    /// <summary>Forgetting is not forging.</summary>
    [Test]
    public void ForgettingIsNotForging()
    {
        new VillagerChores().Find("tinkering and forgetting dinner")!.Held.ShouldBeNull();
        new VillagerChores().Find("hammering at the forge")!.Held.ShouldBe("war_hammer");
    }

    private ActorStatus Seen(Chore chore, float seconds)
    {
        for (float time = seconds; time < 60; time += 0.05f)
        {
            ActorStatus pose = chores.Pose(new ActorStatus(), chore, "rowan", time);

            if (pose.Animation != "idle")
            {
                return pose;
            }
        }

        return new ActorStatus();
    }
}
