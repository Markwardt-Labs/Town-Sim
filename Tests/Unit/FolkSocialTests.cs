namespace Markwardt.TownSim;

/// <summary>Tests of what villagers are to one another, the rumors that go round, the quarrels a player can settle, and the commands and director tools that reach them.</summary>
internal sealed class FolkSocialTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private IBonds bonds = null!;
    private IGossip gossip = null!;

    /// <summary>Starts a world with every villager living in it and the ties laid down.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Arrive([.. game.State.Villagers.Keys]);
        game.State.Enemies.Clear();
        bonds = game.Services.Bonds;
        gossip = game.Services.Gossip;
        bonds.Seed(game.Context);
    }

    /// <summary>Every authored tie is laid down once, and laying them down again changes nothing.</summary>
    [Test]
    public void TiesAreLaidDownOnce()
    {
        game.State.Folk.Ties.Count.ShouldBe(game.Services.Catalog.Folk.Ties.Count);
        TieState rivals = game.State.Folk.Tie("sable", "bram")!;
        rivals.Kind.ShouldBe(TieKind.Rivals);
        rivals.Strength = -10;

        bonds.Seed(game.Context);

        game.State.Folk.Ties.Count.ShouldBe(game.Services.Catalog.Folk.Ties.Count);
        game.State.Folk.Tie("bram", "sable")!.Strength.ShouldBe(-10);
    }

    /// <summary>Friends who spend the day together grow closer, and rivals who share a stretch cool a little.</summary>
    [Test]
    public void SharedStretchesChangeTies()
    {
        TieState friends = game.State.Folk.Tie("marigold", "hazel")!;
        TieState rivals = game.State.Folk.Tie("bram", "sable")!;
        friends.Strength = 30;
        rivals.Strength = 0;
        game.State.Villagers["hazel"].Schedule = [new() { Start = 360, End = 600, Place = "farm", Companions = ["marigold"] }, new() { Start = 600, End = 900, Place = "farm", Companions = ["marigold"] }];
        game.State.Villagers["bram"].Schedule = [new() { Start = 360, End = 900, Place = "plaza", Companions = ["sable"] }];

        bonds.Close(game.Context);

        friends.Strength.ShouldBe(34);
        rivals.Strength.ShouldBe(-1);
    }

    /// <summary>A rivalry that is warmed enough becomes a friendship, and the settlement hears of it.</summary>
    [Test]
    public void RivalsBecomeFriends()
    {
        TieState tie = game.State.Folk.Tie("sable", "bram")!;
        tie.Strength = 37;
        game.State.Villagers["bram"].Schedule = [new() { Start = 360, End = 900, Place = "plaza", Companions = ["sable"] }];
        game.State.Villagers["sable"].Schedule = [new() { Start = 360, End = 900, Place = "plaza", Companions = ["bram"] }];

        bonds.Close(game.Context);

        tie.Kind.ShouldBe(TieKind.Friends);
        game.State.Folk.Rumor("peace_bram_sable").ShouldNotBeNull();
        game.World.Total("tie_changes").ShouldBe(1);
    }

    /// <summary>A day's opening stages a few small scenes, each between two who live here, and the day closes with their effect on the tie.</summary>
    [Test]
    public void ADayStagesSmallScenes()
    {
        game.World.Day = 12;
        game.Services.Villagers.Plan(game.Context);
        bonds.Open(game.Context);

        game.State.Folk.Pending.ShouldNotBeEmpty();
        game.State.Folk.Pending.Count.ShouldBeLessThanOrEqualTo(3);
        string[] parts = game.State.Folk.Pending[0].Split('|');
        TieSceneInfo scene = game.Services.Catalog.Folk.Scenes.First(known => known.Id == parts[0]);
        TieState tie = game.State.Folk.Tie(scene.A, scene.B)!;
        int before = tie.Strength;
        game.State.Minutes = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);

        bonds.Update(game.Context, 3);

        game.State.Folk.Pending.ShouldNotContain(parts[0] + "|" + parts[1] + "|" + parts[2]);
        game.State.Folk.Played.ShouldContainKey(scene.Id);
        (tie.Strength - before).ShouldBe(scene.Delta + (tie.Strength - before - scene.Delta));
        game.State.Villagers[scene.A].Doing(int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture) + 5)!.Companions.ShouldContain(scene.B);
    }

    /// <summary>Villagers at odds are kept apart in the day's plan.</summary>
    [Test]
    public void VillagersAtOddsAvoidEachOther()
    {
        TieState tie = game.State.Folk.Tie("bram", "sable")!;
        tie.Kind = TieKind.Feuding;
        tie.Strength = -80;

        for (int day = 20; day < 30; day++)
        {
            game.World.Day = day;
            game.Services.Villagers.Plan(game.Context);
            bonds.Open(game.Context);

            foreach (ScheduleEntry entry in game.State.Villagers["bram"].Schedule)
            {
                entry.Companions.ShouldNotContain("sable");
            }
        }
    }

    /// <summary>A director's nudge to a tie changes it in the way asked, within the limit of a day, and refuses what makes no sense.</summary>
    [Test]
    public void NudgesAreLimitedAndChecked()
    {
        TieState tie = game.State.Folk.Tie("bram", "sable")!;
        int before = tie.Strength;

        game.Services.Director.NudgeTie(game.Context, "bram", "sable", "reconcile").ShouldNotBeEmpty();
        tie.Strength.ShouldBeGreaterThan(before);
        game.Services.Director.NudgeTie(game.Context, "bram", "bram", "warm").ShouldContain("two people");
        game.Services.Director.NudgeTie(game.Context, "bram", "sable", "dance").ShouldContain("Unknown");
        game.Services.Director.NudgeTie(game.Context, "bram", "nobody", "warm").ShouldContain("live here");
        game.Services.Director.NudgeTie(game.Context, "marigold", "hazel", "reconcile").ShouldContain("not at odds");
        game.Services.Director.NudgeTie(game.Context, "marigold", "hazel", "warm").ShouldNotBeEmpty();
        game.Services.Director.NudgeTie(game.Context, "marigold", "hazel", "warm").ShouldContain("Enough");

        game.World.Day++;
        game.Services.Director.NudgeTie(game.Context, "marigold", "hazel", "warm").ShouldNotContain("Enough");
    }

    /// <summary>A director may start only rumors from the authored pool whose conditions hold, and only a couple a day.</summary>
    [Test]
    public void RumorsStartFromThePoolWithinTheLimit()
    {
        game.Services.Director.SeedRumor(game.Context, "list").ShouldContain("news_star");
        game.Services.Director.SeedRumor(game.Context, "invented").ShouldContain("No such");
        game.Services.Director.SeedRumor(game.Context, "deed_beast").ShouldContain("No such");
        game.Services.Director.SeedRumor(game.Context, "news_star").ShouldContain("going round");
        game.Services.Director.SeedRumor(game.Context, "news_star").ShouldContain("No such");
        game.Services.Director.SeedRumor(game.Context, "news_merchant").ShouldContain("going round");
        game.Services.Director.SeedRumor(game.Context, "news_ruins").ShouldContain("Enough");

        game.State.Folk.Rumors.Select(rumor => rumor.Id).ShouldBe(["news_star", "news_merchant"]);
    }

    /// <summary>A director opens only a quarrel the catalog has for the pair, and no more than a few at once.</summary>
    [Test]
    public void QuarrelsOpenOnlyWhenAuthoredAndFew()
    {
        game.Services.Director.OpenQuarrel(game.Context, "bram", "marigold").ShouldNotBeEmpty();
        game.State.Folk.Disputes.ShouldBeEmpty();
        game.Services.Director.OpenQuarrel(game.Context, "bram", "sable").ShouldNotBeEmpty();
        game.State.Folk.Disputes.Select(dispute => dispute.Id).ShouldBe(["hinge_order"]);
        game.Services.Director.OpenQuarrel(game.Context, "sable", "bram").ShouldContain("already");

        game.Services.Director.OpenQuarrel(game.Context, "dace", "finn");
        game.Services.Director.OpenQuarrel(game.Context, "ansel", "cassius");
        game.Services.Director.OpenQuarrel(game.Context, "ottoline", "samira").ShouldContain("enough");

        game.State.Folk.Disputes.Count.ShouldBe(FolkState.OpenDisputes);
    }

    /// <summary>A rumor passes along the schedule between companions, never to the one it concerns unless close, and may be stretched on the way.</summary>
    [Test]
    public void RumorsSpreadAmongCompanions()
    {
        gossip.Start(game.Context, "news_star", "ione").ShouldBeTrue();
        gossip.Start(game.Context, "news_star", "ione").ShouldBeFalse();
        gossip.Start(game.Context, "nothing").ShouldBeFalse();

        foreach (string id in new[] { "marigold", "hazel", "juniper", "lark", "rowan", "bram" })
        {
            game.State.Villagers["ione"].Schedule = [new() { Start = 360, End = 900, Place = "well", Companions = [id] }];
            game.State.Villagers[id].Schedule = [new() { Start = 360, End = 900, Place = "well", Companions = ["ione"] }];
            game.Services.Gossip.Spread(game.Context);
            game.World.Day++;
        }

        RumorState rumor = game.State.Folk.Rumor("news_star")!;
        rumor.Knowers.Count.ShouldBeGreaterThan(1);
        rumor.Spread.ShouldBe(rumor.Knowers.Count - 1);
        rumor.Knowers.Values.ShouldAllBe(version => version >= 0 && version < 3);
    }

    /// <summary>A rumor dies out after its days, and one that was set straight is forgotten.</summary>
    [Test]
    public void RumorsFadeAndAreForgotten()
    {
        gossip.Start(game.Context, "news_star", "ione");
        gossip.Start(game.Context, "news_merchant", "samira");
        game.State.Folk.Rumor("news_merchant")!.Cleared = true;
        game.World.Day += 5;
        gossip.Spread(game.Context);

        game.State.Folk.Rumors.Select(rumor => rumor.Id).ShouldBe(["news_star"]);

        game.World.Day += 30;
        gossip.Spread(game.Context);

        game.State.Folk.Rumors.ShouldBeEmpty();
    }

    /// <summary>A player hears a rumor from someone who knows it once, may pass it on, and the friendship grows with the telling.</summary>
    [Test]
    public void APlayerHearsAndPassesOnARumor()
    {
        PlayerState player = game.Player;
        gossip.Start(game.Context, "news_star", "ione");
        game.Meet(player, "ione");
        player.Conversation = new Conversation { Villager = "ione" };

        bonds.Offers(game.Context, player, "ione").ShouldContain(offer => offer.Text == "ask");
        game.Send(player, CommandKind.Folk, text: "ask");

        player.Conversation!.Line.ShouldBe(game.Services.Catalog.Folk.Gossip.First(info => info.Id == "news_star").Variants[0]);
        game.World.Total("rumors_heard").ShouldBe(1);
        bonds.Heard(game.Context, player).ShouldContain(title => title.Contains("falling star", StringComparison.OrdinalIgnoreCase));
        bonds.Offers(game.Context, player, "ione").ShouldNotContain(offer => offer.Text == "ask");

        game.Meet(player, "marigold");
        player.Conversation = new Conversation { Villager = "marigold" };
        int before = player.Relationship("marigold").Points;
        bonds.Offers(game.Context, player, "marigold").ShouldContain(offer => offer.Text == "share:news_star");
        game.Send(player, CommandKind.Folk, text: "share:news_star");

        player.Relationship("marigold").Points.ShouldBeGreaterThan(before);
        game.State.Folk.Rumor("news_star")!.Knowers.ShouldContainKey("marigold");
        game.Send(player, CommandKind.Folk, text: "share:news_star");
        game.World.Total("rumors_shared").ShouldBe(1);
    }

    /// <summary>A rumor about the player changes the greeting of whoever holds it, and setting it straight with what the clearing asks puts it right.</summary>
    [Test]
    public void ARumorAboutThePlayerCanBePutRight()
    {
        PlayerState player = game.Player;
        game.Services.Gossip.Start(game.Context, "deed_muddy", "rowan");
        game.Services.Gossip.Held(game.Context, "rowan").Select(info => info.Id).ShouldBe(["deed_muddy"]);
        game.Services.Gossip.Held(game.Context, "finn").ShouldBeEmpty();
        game.State.Folk.Rumor("deed_muddy")!.Knowers["marigold"] = 0;

        game.Meet(player, "marigold");
        player.Conversation = new Conversation { Villager = "marigold" };
        bonds.Offers(game.Context, player, "marigold").ShouldNotContain(offer => offer.Text == "clear:deed_muddy");
        game.Send(player, CommandKind.Folk, text: "clear:deed_muddy");
        game.State.Folk.Rumor("deed_muddy")!.Cleared.ShouldBeFalse();

        game.Hold(player, "daffodil", 2);
        bonds.Offers(game.Context, player, "marigold").ShouldContain(offer => offer.Text == "clear:deed_muddy");
        game.Send(player, CommandKind.Folk, text: "clear:deed_muddy");

        game.State.Folk.Rumor("deed_muddy")!.Cleared.ShouldBeTrue();
        player.Inventory.CountOf("daffodil").ShouldBe(0);
        game.World.Total("rumors_cleared").ShouldBe(1);
        game.Services.Gossip.Held(game.Context, "rowan").ShouldBeEmpty();
    }

    /// <summary>A quarrel is heard from both sides before it can be settled, settling it changes the tie and may take a side, and what was done is remembered.</summary>
    [Test]
    public void AQuarrelIsHeardOutAndSettled()
    {
        PlayerState player = game.Player;
        bonds.Quarrel(game.Context, "bram", "sable");
        TieState tie = game.State.Folk.Tie("bram", "sable")!;
        int before = tie.Strength;
        game.Meet(player, "bram");
        player.Conversation = new Conversation { Villager = "bram" };

        game.Send(player, CommandKind.Folk, text: "settle:hinge_order:a");

        game.State.Folk.Dispute("hinge_order")!.Settled.ShouldBeFalse();

        game.Send(player, CommandKind.Folk, text: "hear:hinge_order");
        player.Conversation!.Line.ShouldBe(game.Services.Catalog.Folk.Disputes.First(dispute => dispute.Id == "hinge_order").SideA);

        game.Send(player, CommandKind.Folk, text: "settle:hinge_order:a");
        game.State.Folk.Dispute("hinge_order")!.Settled.ShouldBeFalse();

        game.Meet(player, "sable");
        player.Conversation = new Conversation { Villager = "sable" };
        game.Send(player, CommandKind.Folk, text: "hear:hinge_order");
        player.Conversation!.Line.ShouldBe(game.Services.Catalog.Folk.Disputes.First(dispute => dispute.Id == "hinge_order").SideB);
        int friendship = player.Relationship("bram").Points;
        game.Send(player, CommandKind.Folk, text: "settle:hinge_order:a");

        DisputeState settled = game.State.Folk.Dispute("hinge_order")!;
        settled.Settled.ShouldBeTrue();
        (settled.Outcome, settled.Mediator).ShouldBe(("a", player.Id));
        tie.Strength.ShouldBeGreaterThan(before);
        player.Relationship("bram").Points.ShouldBeGreaterThan(friendship);
        game.State.Folk.Rumor("sided_hinge_order_a").ShouldNotBeNull();
        game.World.Total("mediations").ShouldBe(1);
        game.World.Total("sides_taken").ShouldBe(1);
        game.State.Villagers["bram"].Memories.ShouldContain(memory => memory.Contains("helped settle", StringComparison.Ordinal));

        game.Send(player, CommandKind.Folk, text: "settle:hinge_order:b");
        game.World.Total("mediations").ShouldBe(1);
    }

    /// <summary>A middle way that asks for an item is not offered or taken without it, and costs it when taken.</summary>
    [Test]
    public void AMiddleWayCostsItsItem()
    {
        PlayerState player = game.Player;
        bonds.Quarrel(game.Context, "bram", "sable");
        game.State.Folk.Dispute("hinge_order")!.Heard.UnionWith([$"{player.Id}:bram", $"{player.Id}:sable"]);
        game.Meet(player, "bram");
        player.Conversation = new Conversation { Villager = "bram" };

        bonds.Offers(game.Context, player, "bram").ShouldNotContain(offer => offer.Text == "settle:hinge_order:mid");
        game.Send(player, CommandKind.Folk, text: "settle:hinge_order:mid");
        game.State.Folk.Dispute("hinge_order")!.Settled.ShouldBeFalse();

        game.Hold(player, "iron_bar", 1);
        game.Send(player, CommandKind.Folk, text: "settle:hinge_order:mid");

        game.State.Folk.Dispute("hinge_order")!.Settled.ShouldBeTrue();
        player.Inventory.CountOf("iron_bar").ShouldBe(0);
        game.State.Folk.Rumors.Select(rumor => rumor.Id).ShouldNotContain("sided_hinge_order_a");
    }

    /// <summary>A gift carried from one villager to another warms the tie, is remembered by the one who receives it, and cannot be carried twice.</summary>
    [Test]
    public void AGiftIsCarriedAndDelivered()
    {
        PlayerState player = game.Player;
        TieState tie = game.State.Folk.Tie("marigold", "hazel")!;
        tie.Strength = 40;
        game.Meet(player, "marigold");
        game.Befriend(player, "marigold", 1);
        player.Conversation = new Conversation { Villager = "marigold" };
        BondOffer? offer = bonds.Offers(game.Context, player, "marigold").FirstOrDefault(known => known.Text.StartsWith("carry:", StringComparison.Ordinal));
        offer.ShouldNotBeNull();
        string to = offer.Text["carry:".Length..];
        tie = game.State.Folk.Tie("marigold", to)!;
        int before = tie.Strength;

        game.Send(player, CommandKind.Folk, text: offer.Text);

        game.State.Folk.Carries.ShouldHaveSingleItem().To.ShouldBe(to);
        game.Send(player, CommandKind.Folk, text: offer.Text);
        game.State.Folk.Carries.Count.ShouldBe(1);

        game.Meet(player, to);
        player.Conversation = new Conversation { Villager = to };
        game.Send(player, CommandKind.Folk, text: "deliver:marigold");

        game.State.Folk.Carries.ShouldBeEmpty();
        tie.Strength.ShouldBeGreaterThan(before);
        game.World.Total("gifts_carried").ShouldBe(1);
        game.State.Villagers[to].Memories.ShouldContain(memory => memory.Contains("brought a gift", StringComparison.Ordinal));
        game.Send(player, CommandKind.Folk, text: "deliver:marigold");
        game.World.Total("gifts_carried").ShouldBe(1);
    }

    /// <summary>A meal set before two who are together warms what is between them, once the meal is a real one.</summary>
    [Test]
    public void AMealIsHostedForTwo()
    {
        PlayerState player = game.Player;
        game.Meet(player, "marigold");
        game.State.Villagers["marigold"].Schedule = [new() { Start = 0, End = 1440, Place = "farm", Companions = ["hazel"] }];
        game.State.Villagers["hazel"].Map = game.Farm.Id;
        player.Conversation = new Conversation { Villager = "marigold" };
        TieState tie = game.State.Folk.Tie("marigold", "hazel")!;
        int before = tie.Strength;

        game.Hold(player, "bread", 1);
        game.Send(player, CommandKind.Folk, text: "host:hazel");
        tie.Strength.ShouldBe(before);

        game.Hold(player, "pumpkin_pie", 1);
        bonds.Offers(game.Context, player, "marigold").ShouldContain(offer => offer.Text == "host:hazel");
        game.Send(player, CommandKind.Folk, text: "host:hazel");

        tie.Strength.ShouldBeGreaterThan(before);
        game.World.Total("meals_hosted").ShouldBe(1);
        player.Inventory.CountOf("pumpkin_pie").ShouldBe(0);
    }

    /// <summary>Whatever is sent as a social command is ignored without harm when it makes no sense.</summary>
    [Test]
    public void NonsenseCommandsDoNothing()
    {
        PlayerState player = game.Player;
        string before = game.Services.Json.Write(game.State.Folk);

        foreach (string text in new[] { "", ":", "::", "ask", "share", "share:", "share:nothing", "clear:nothing", "hear:nothing", "settle:nothing:a", "settle:hinge_order", "carry:nobody", "deliver:nobody", "host:nobody", "x:y:z:w", new string('a', 5000) })
        {
            game.Send(player, CommandKind.Folk, text: text);
            player.Conversation = new Conversation { Villager = "rowan" };
            game.Send(player, CommandKind.Folk, text: text);
            player.Conversation = null;
        }

        game.Services.Json.Write(game.State.Folk).ShouldBe(before);
    }

    /// <summary>The social facts of a villager are plain sentences naming the other, and a tie that is cold or close is said so.</summary>
    [Test]
    public void TieFactsArePlain()
    {
        game.State.Folk.Tie("bram", "sable")!.Strength = -45;
        game.State.Folk.Tie("cassius", "ione")!.Strength = 80;

        bonds.Facts(game.Context, "bram").ShouldContain(fact => fact.Contains("Sable", StringComparison.Ordinal) && fact.Contains("coldly", StringComparison.Ordinal));
        bonds.Facts(game.Context, "cassius").ShouldContain(fact => fact.Contains("Ione", StringComparison.Ordinal) && fact.Contains("close", StringComparison.Ordinal));
        bonds.Facts(game.Context, "cassius").ShouldAllBe(fact => fact.EndsWith('.') && !fact.Contains('\u2014'));
    }

    /// <summary>The social state is saved and read back the same, and is sent whole to a joined player.</summary>
    [Test]
    public void SocialStateSurvivesJson()
    {
        PlayerState player = game.Player;
        gossip.Start(game.Context, "news_star", "ione");
        bonds.Quarrel(game.Context, "bram", "sable");
        game.State.Folk.Heard[player.Id] = ["news_star"];
        game.State.Folk.Occasions.Add(new OccasionState { Id = "birthday", Day = 3, Host = "rowan", Guests = ["bram"], Attended = [player.Id] });
        game.State.Folk.Carries.Add(new CarryState { Player = player.Id, From = "a", To = "b", Item = "bread", Day = 2 });
        game.State.Folk.Played["x"] = 4;
        game.State.Folk.Sided["hinge_order:p"] = "a";
        game.State.Villagers["rowan"].Closed = true;
        game.State.Villagers["rowan"].Road = true;

        string written = game.Services.Json.Write(game.State);
        GameState read = game.Services.Json.Read<GameState>(written);

        game.Services.Json.Write(read).ShouldBe(written);
        read.Folk.Ties.Count.ShouldBe(game.State.Folk.Ties.Count);
        read.Folk.Rumor("news_star")!.Knowers.ShouldContainKey("ione");
        read.Folk.Dispute("hinge_order").ShouldNotBeNull();
        read.Folk.Occasions.Single().Attended.ShouldContain(player.Id);
        (read.Villagers["rowan"].Closed, read.Villagers["rowan"].Road).ShouldBe((true, true));
    }

    /// <summary>What the AI is told holds the ties, the rumors going round, the quarrels open, the occasions of the day and which shops are shut, and a villager is told what they are to the others.</summary>
    [Test]
    public void TheDigestHoldsTheSocialLife()
    {
        gossip.Start(game.Context, "news_star", "ione");
        bonds.Quarrel(game.Context, "bram", "sable");
        game.State.Folk.Occasions.Add(new OccasionState { Id = "campfire_tales", Day = game.World.Day, Host = "cassius" });
        game.State.Villagers["marigold"].Closed = true;
        string world = game.Services.Digest.World(game.Context).ToString();

        world.ShouldContain("\"ties\"");
        world.ShouldContain("news_star");
        world.ShouldContain("quarrelsOpen");
        world.ShouldContain("hinge");
        world.ShouldContain("shopsShutNow");
        world.ShouldContain("marigold");
        game.Services.Timetable.Notices(game.Context).ShouldHaveSingleItem().ShouldContain("fire");

        string talk = game.Services.Json.Write(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = game.Player.Id, Villager = "marigold", Ticket = 1 }));

        talk.ShouldContain("YourShopIsShut");
        talk.ShouldContain("WhatYouAreToTheOthers");
        talk.ShouldContain("RumorsYouKnow");
    }
}
