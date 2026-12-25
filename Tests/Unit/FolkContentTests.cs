namespace Markwardt.TownSim;

/// <summary>Tests that every tie, scene, rumor, quarrel, shop hour, appearance and occasion refers to what exists.</summary>
internal sealed class FolkContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Every tie joins two villagers, named in alphabetical order, once, with a strength that fits.</summary>
    [Test]
    public void TiesJoinRealVillagersOnce()
    {
        HashSet<string> pairs = [];

        foreach (TieInfo tie in catalog.Folk.Ties)
        {
            catalog.Villager(tie.A).ShouldNotBeNull(tie.A);
            catalog.Villager(tie.B).ShouldNotBeNull(tie.B);
            string.CompareOrdinal(tie.A, tie.B).ShouldBeLessThan(0, $"{tie.A} {tie.B}");
            pairs.Add($"{tie.A}:{tie.B}").ShouldBeTrue($"{tie.A}:{tie.B} twice");
            tie.Strength.ShouldBeInRange(-100, 100);
        }

        pairs.Count.ShouldBeGreaterThan(40);
        catalog.Folk.Ties.Select(tie => tie.Kind).Distinct().Count().ShouldBeGreaterThanOrEqualTo(5);
    }

    /// <summary>Every scene between two villagers belongs to a tie that exists, is set at a place and in a phase, and names rumors that exist.</summary>
    [Test]
    public void ScenesBelongToTiesAndStartRealRumors()
    {
        HashSet<string> rumors = [.. catalog.Folk.Gossip.Select(info => info.Id)];

        catalog.Folk.Scenes.Select(scene => scene.Id).Distinct().Count().ShouldBe(catalog.Folk.Scenes.Count);
        catalog.Folk.Scenes.Count.ShouldBeGreaterThanOrEqualTo(50);

        foreach (TieSceneInfo scene in catalog.Folk.Scenes)
        {
            catalog.Folk.Ties.Any(tie => (tie.A == scene.A && tie.B == scene.B) || (tie.A == scene.B && tie.B == scene.A)).ShouldBeTrue(scene.Id);
            scene.Kinds.ShouldNotBeEmpty(scene.Id);
            catalog.Folk.Places.ContainsKey(scene.Place).ShouldBeTrue($"{scene.Id}: {scene.Place}");
            scene.Opening.ShouldNotBeEmpty(scene.Id);
            scene.Reply.ShouldNotBeEmpty(scene.Id);
            scene.Min.ShouldBeLessThanOrEqualTo(scene.Max, scene.Id);

            if (scene.Gossip is { } topic)
            {
                rumors.ShouldContain(topic, scene.Id);
            }
        }
    }

    /// <summary>Every rumor has three tellings, tellers and subjects who exist, needs that parse, and a way to set it straight that can be done.</summary>
    [Test]
    public void RumorsAreWellFormed()
    {
        string[] needs = ["project:", "work:", "villager:", "season:", "area:", "total:", "tie:"];
        HashSet<string> seen = [];

        foreach (GossipInfo info in catalog.Folk.Gossip)
        {
            seen.Add(info.Id).ShouldBeTrue(info.Id + " twice");
            info.Variants.Count.ShouldBe(3, info.Id);
            info.Variants.ShouldAllBe(text => text.Length > 0 && !text.Contains('\u2014'), info.Id);
            info.Tellers.ShouldNotBeEmpty(info.Id);
            info.Tellers.Concat(info.About).ShouldAllBe(id => catalog.Villager(id) != null, info.Id);
            info.Needs.ShouldAllBe(need => needs.Any(known => need.StartsWith(known, StringComparison.Ordinal)), info.Id);

            if (info.Players)
            {
                info.Greeting.ShouldNotBeEmpty(info.Id);
            }

            if (info.Clear is { } clear)
            {
                catalog.Villager(clear.Speaker).ShouldNotBeNull(info.Id);
                catalog.Items.ContainsKey(clear.Item).ShouldBeTrue($"{info.Id}: {clear.Item}");
                clear.Words.ShouldNotBeEmpty(info.Id);
                info.Players.ShouldBeTrue(info.Id);
            }
        }

        catalog.Folk.Gossip.Count(info => !info.Event).ShouldBeGreaterThanOrEqualTo(35);
        catalog.Folk.Gossip.Select(info => info.Kind).Distinct().Count().ShouldBe(Enum.GetValues<GossipKind>().Length);
    }

    /// <summary>Every sweetheart pair has a rumor for an engagement, every quarrel has rumors for the quarrel itself and for taking either side.</summary>
    [Test]
    public void TiesAndQuarrelsCarryTheirOwnRumors()
    {
        HashSet<string> rumors = [.. catalog.Folk.Gossip.Select(info => info.Id)];

        foreach (TieInfo tie in catalog.Folk.Ties.Where(tie => tie.Kind == TieKind.Sweethearts))
        {
            rumors.ShouldContain($"engaged_{tie.A}_{tie.B}");
        }

        foreach (TieInfo tie in catalog.Folk.Ties.Where(tie => tie.Kind == TieKind.Rivals))
        {
            rumors.ShouldContain($"peace_{tie.A}_{tie.B}");
            rumors.ShouldContain($"feud_{tie.A}_{tie.B}");
        }

        foreach (DisputeInfo dispute in catalog.Folk.Disputes)
        {
            rumors.ShouldContain(dispute.Gossip);
            rumors.ShouldContain($"sided_{dispute.Id}_a");
            rumors.ShouldContain($"sided_{dispute.Id}_b");
        }
    }

    /// <summary>Every quarrel is between two villagers with a tie, hears each out, and can be settled three ways with items that exist.</summary>
    [Test]
    public void QuarrelsCanBeHeardAndSettled()
    {
        catalog.Folk.Disputes.Count.ShouldBeGreaterThanOrEqualTo(12);
        catalog.Folk.Disputes.Select(dispute => dispute.Id).Distinct().Count().ShouldBe(catalog.Folk.Disputes.Count);

        foreach (DisputeInfo dispute in catalog.Folk.Disputes)
        {
            catalog.Folk.Ties.Any(tie => tie.A == dispute.A && tie.B == dispute.B).ShouldBeTrue(dispute.Id);
            dispute.SideA.ShouldNotBeEmpty(dispute.Id);
            dispute.SideB.ShouldNotBeEmpty(dispute.Id);
            dispute.Resolutions.Count.ShouldBe(3, dispute.Id);
            dispute.Resolutions.Select(resolution => resolution.Id).ShouldBe(["a", "b", "mid"]);
            dispute.Resolutions.ShouldAllBe(resolution => resolution.Item == null || catalog.Items.ContainsKey(resolution.Item), dispute.Id);
            dispute.Resolutions.ShouldAllBe(resolution => resolution.Favors == null || resolution.Favors == dispute.A || resolution.Favors == dispute.B, dispute.Id);
        }
    }

    /// <summary>Every shop's hours, timed ware and appearance names a villager, an item and a place that exist, and times that make sense.</summary>
    [Test]
    public void HoursWaresAndAppearancesRefer()
    {
        foreach (ShopHoursInfo hours in catalog.Folk.Hours)
        {
            catalog.Villager(hours.Villager).ShouldNotBeNull(hours.Villager);
            hours.Phases.ShouldNotBeEmpty(hours.Villager);
            hours.Posts.ShouldNotBeEmpty(hours.Villager);
            hours.Posts.Concat(hours.Roads).ShouldAllBe(place => place == "work" || place == "home" || catalog.Folk.Places.ContainsKey(place), hours.Villager);
            hours.Roads.ShouldNotContain(post => hours.Posts.Contains(post), hours.Villager);
            catalog.Folk.Hours.Count(known => known.Villager == hours.Villager).ShouldBe(1);
        }

        foreach (TimedWare ware in catalog.Folk.Wares)
        {
            catalog.Folk.HoursOf(ware.Villager).ShouldNotBeNull(ware.Villager);
            catalog.Items.ContainsKey(ware.Item).ShouldBeTrue(ware.Item);
            ware.Phases.ShouldNotBeEmpty(ware.Item);
            catalog.Folk.HoursOf(ware.Villager)!.Phases.Intersect(ware.Phases).ShouldNotBeEmpty($"{ware.Villager} {ware.Item}");
            ware.Price.ShouldBeGreaterThan(0);
        }

        foreach (AppearanceInfo appearance in catalog.Folk.Appearances)
        {
            catalog.Villager(appearance.Villager).ShouldNotBeNull(appearance.Id);
            (appearance.Place == "work" || catalog.Folk.Places.ContainsKey(appearance.Place)).ShouldBeTrue($"{appearance.Id}: {appearance.Place}");
            appearance.From.ShouldBeLessThan(appearance.To, appearance.Id);
            appearance.Weekdays.ShouldAllBe(day => day >= 0 && day < 7, appearance.Id);
        }

        catalog.Folk.Wares.Any(ware => ware.Villager == "juniper" && ware.Item == "bread" && ware.Phases.SequenceEqual([DayPhase.Morning])).ShouldBeTrue();
        catalog.Folk.Appearances.Count.ShouldBeGreaterThanOrEqualTo(12);
    }

    /// <summary>Every occasion has a scene to play, a notice in the settlement's own words with no clock time, a recap, and a window that sits in its phase.</summary>
    [Test]
    public void OccasionsAreStaged()
    {
        System.Text.RegularExpressions.Regex clock = new(@"\d{1,2}\s?(:\d\d|am|pm)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        catalog.Folk.Occasions.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.Folk.Occasions.Count(info => info.Birthday).ShouldBe(1);

        foreach (OccasionInfo info in catalog.Folk.Occasions)
        {
            info.Notice.ShouldNotBeEmpty(info.Id);
            info.Recap.ShouldNotBeEmpty(info.Id);
            clock.IsMatch(info.Notice).ShouldBeFalse(info.Id);
            info.From.ShouldBeGreaterThanOrEqualTo(info.Phase.Begins - 30, info.Id);
            info.From.ShouldBeLessThan(info.To, info.Id);
            (info.Place == "work" || info.Place == "door" || catalog.Folk.Places.ContainsKey(info.Place)).ShouldBeTrue($"{info.Id}: {info.Place}");

            if (info.Gossip is { } topic)
            {
                catalog.Folk.Gossip.Any(known => known.Id == topic).ShouldBeTrue(info.Id);
            }

            if (info.Birthday)
            {
                catalog.Villagers.Count(villager => catalog.Play("birthday_" + villager.Id) is null).ShouldBe(0);
                continue;
            }

            catalog.Villager(info.Host!).ShouldNotBeNull(info.Id);
            info.Guests.ShouldAllBe(id => catalog.Villager(id) != null, info.Id);
            info.Weekdays.ShouldNotBeEmpty(info.Id);
            catalog.Play(info.Id).ShouldNotBeNull(info.Id);
            catalog.Play(info.Id)!.Villager.ShouldBe(info.Host);
        }
    }

    /// <summary>The visiting merchants keep to some part of the day, and every one keeps to at least one.</summary>
    [Test]
    public void VisitorsKeepToPartsOfTheDay()
    {
        catalog.Visitors.ShouldAllBe(visitor => visitor.Phases.Count > 0);
        catalog.Visitors.Any(visitor => visitor.Phases.Count < 3).ShouldBeTrue();
    }

    /// <summary>A place with no words of its own is spoken of by its plain name, without the ids it is known by.</summary>
    [Test]
    public void UnnamedPlacesReadAsWords()
    {
        catalog.Folk.Place("building:market_hall").ShouldBe("the market hall");
        catalog.Folk.Place("fallen_giant_1").ShouldBe("the fallen giant");
    }

    /// <summary>The words of every authored line hold no long dash.</summary>
    [Test]
    public void NoLongDashesInTheWords()
    {
        string all = string.Join(' ', catalog.Folk.Scenes.SelectMany(scene => new[] { scene.Opening, scene.Reply, scene.Doing })
            .Concat(catalog.Folk.Gossip.SelectMany(info => info.Variants.Append(info.Title).Append(info.Greeting ?? "")))
            .Concat(catalog.Folk.Disputes.SelectMany(dispute => new[] { dispute.SideA, dispute.SideB, dispute.Title }.Concat(dispute.Resolutions.Select(resolution => resolution.Words))))
            .Concat(catalog.Folk.Occasions.SelectMany(info => new[] { info.Notice, info.Recap, info.Doing })));

        all.ShouldNotContain('\u2014');
    }
}
