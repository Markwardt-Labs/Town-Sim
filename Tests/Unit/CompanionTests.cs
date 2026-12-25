namespace Markwardt.TownSim;

/// <summary>Tests of villagers coming out with a farmer for the day.</summary>
internal sealed class CompanionTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with one farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Only a good friend gives up a day.</summary>
    [Test]
    public void OnlyACloseFriendComesAlong()
    {
        Befriend("rowan", 4);
        Ask("rowan");
        game.State.Villagers["rowan"].Following.ShouldBeNull();

        Befriend("rowan", 5);
        Ask("rowan");
        game.State.Villagers["rowan"].Following.ShouldBe(player.Id);
        game.State.Villagers["rowan"].Bubble.ShouldNotBeEmpty();
    }

    /// <summary>Asking does nothing without being in talk with them, and works in every part of the day.</summary>
    [Test]
    public void AskingNeedsATalk()
    {
        Befriend("rowan", 6);
        game.Send(player, CommandKind.Companion, text: "rowan");
        game.State.Villagers["rowan"].Following.ShouldBeNull();

        game.State.Phase = DayPhase.Evening;
        Ask("rowan");
        game.State.Villagers["rowan"].Following.ShouldBe(player.Id);
    }

    /// <summary>Only one comes at a time, and asking the one along again sends them home.</summary>
    [Test]
    public void OneAtATimeAndSentHomeByAskingAgain()
    {
        Befriend("rowan", 5);
        Befriend("bram", 5);
        Ask("rowan");
        Ask("bram");
        game.State.Villagers["rowan"].Following.ShouldBeNull();
        game.State.Villagers["bram"].Following.ShouldBe(player.Id);

        Ask("bram");
        game.State.Villagers["bram"].Following.ShouldBeNull();
        game.Messages.ShouldContain("Bram heads home.");
    }

    /// <summary>A companion with a ranged weapon is seen to shoot, and what flies harms nothing of its own.</summary>
    [Test]
    public void ARangedCompanionIsSeenToShoot()
    {
        Join("samira");
        VillagerState samira = game.State.Villagers["samira"];
        game.Clear(game.Farm, field, 6);
        game.Stand(player, field);
        (samira.Map, samira.X, samira.Y, samira.Chore) = (player.Map, player.X - 1, player.Y, 0);
        EnemyState foe = new() { Id = 900, Kind = "golem", Map = player.Map, X = player.X + 3, Y = player.Y, Health = 900, Vigor = 900 };
        game.State.Enemies.Add(foe);

        game.Services.Companions.Update(game.Context, 0.1f);
        ArrowState shot = game.State.Arrows.ShouldHaveSingleItem();
        shot.Kind.ShouldBe("bolt");
        shot.DriftX.ShouldBeGreaterThan(0);
        int left = foe.Health;
        left.ShouldBeLessThan(900);

        for (int step = 0; step < 10; step++)
        {
            game.Services.Archery.Update(game.Context, 0.1f);
        }

        game.State.Arrows.ShouldBeEmpty();
        foe.Health.ShouldBe(left);
    }

    /// <summary>A companion keeps up, even into another place.</summary>
    [Test]
    public void ACompanionFollows()
    {
        Join("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        game.Stand(player, TestAt.Of("settlement", 10, 30));
        game.Run(0.2f);
        MathF.Abs(rowan.X - player.X).ShouldBeLessThan(3);
        MathF.Abs(rowan.Y - player.Y).ShouldBeLessThan(3);

        game.Stand(player, new Cell(5, 5), "home");
        game.Run(0.2f);
        rowan.Map.ShouldBe("home");
    }

    /// <summary>A companion hurries to keep up with a sprinting farmer.</summary>
    [Test]
    public void ACompanionHurriesAfterASprinter()
    {
        Join("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        game.Clear(game.Farm, TestAt.Of("settlement", 16, 34), 8);

        float Followed(bool sprinting)
        {
            game.Stand(player, TestAt.Of("settlement", 20, 34));
            (player.Sprinting, player.Moving, player.Facing) = (sprinting, true, Direction.Right);
            (rowan.Map, rowan.X, rowan.Y) = (player.Map, player.X - 5, player.Y);
            float from = rowan.X;
            game.Services.Companions.Update(game.Context, 0.2f);
            return rowan.X - from;
        }

        float walking = Followed(false);

        Followed(true).ShouldBeGreaterThan(walking + 0.3f);
    }

    /// <summary>A companion keeps to dry land while their farmer is far out in the boat.</summary>
    [Test]
    public void ACompanionWaitsOnTheBankForARower()
    {
        Join("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        game.Stand(player, TestAt.Of("coast", 10, 30), "coast");
        player.Afloat = true;
        MapState coast = game.State.MapOf("coast")!;

        for (int step = 0; step < 20; step++)
        {
            game.Run(0.1f);
            game.State.AreaOf(rowan).ShouldBe("coast");
            coast.GroundAt(new Cell((int)MathF.Floor(rowan.X), (int)MathF.Floor(rowan.Y))).ShouldNotBe(Ground.Water);
        }

        player.Afloat.ShouldBeTrue();
    }

    /// <summary>A good spell together counts once a day, and toward the deed for the first time with each.</summary>
    [Test]
    public void TimeTogetherCountsOnceADay()
    {
        Join("rowan");
        int before = player.Relationship("rowan").Points;
        game.State.Phase = DayPhase.Afternoon;
        Ask("rowan");
        player.Relationship("rowan").Points.ShouldBeGreaterThanOrEqualTo(before + 40);
        game.World.Total("companions").ShouldBe(1);

        int after = player.Relationship("rowan").Points;
        Ask("rowan");
        game.State.Phase = DayPhase.Evening;
        Ask("rowan");
        player.Relationship("rowan").Points.ShouldBeLessThan(after + 40);
        game.World.Total("companions").ShouldBe(1);
    }

    /// <summary>An outing sent home in the very part of the day it began in has not been a proper spell together.</summary>
    [Test]
    public void AnInstantGoodbyeCountsForNothing()
    {
        Join("rowan");
        int before = player.Relationship("rowan").Points;

        Ask("rowan");

        game.State.Villagers["rowan"].Following.ShouldBeNull();
        player.Relationship("rowan").Points.ShouldBe(before);
        game.World.Total("companions").ShouldBe(0);
    }

    /// <summary>An outing has no hour limit: a friend stays along through every part of the day until sent home or the day ends.</summary>
    [Test]
    public void AnOutingLastsTheDay()
    {
        Join("rowan");

        foreach (DayPhase phase in (ReadOnlySpan<DayPhase>)[DayPhase.Afternoon, DayPhase.Evening])
        {
            game.State.Phase = phase;
            game.Run(0.5f);
            game.State.Villagers["rowan"].Following.ShouldBe(player.Id, phase.Label);
        }
    }

    /// <summary>Everyone goes home when their farmer goes to bed or leaves.</summary>
    [Test]
    public void CompanionsGoHome()
    {
        Join("rowan");
        game.Sleep();
        game.State.Villagers["rowan"].Following.ShouldBeNull();

        game.State.Phase = DayPhase.Morning;
        Join("rowan");
        game.Simulation.Leave(player.Id);
        game.Simulation.Join("Bo");
        game.Run(0.1f);
        game.State.Villagers["rowan"].Following.ShouldBeNull();
    }

    /// <summary>A gardener waters the dry crops they pass.</summary>
    [Test]
    public void AGardenerWatersNearby()
    {
        Join("marigold");
        game.Clear(game.Farm, field);
        game.Farm.Soil[game.Farm.Index(field)] = new SoilState { Crop = "parsnip" };
        game.Stand(player, new Cell(field.X - 1, field.Y));
        game.Run(3);

        game.Farm.SoilAt(field)!.Watered.ShouldBeTrue();
    }

    /// <summary>A forager picks wild things up into the farmer's pack, but leaves the eggs of the hunt.</summary>
    [Test]
    public void AForagerGathersNearby()
    {
        Join("elowen");
        game.Clear(game.Farm, field);
        Cell beside = new(field.X + 1, field.Y);
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Forage, Item = "daffodil" };
        game.Farm.Objects[game.Farm.Index(beside)] = new MapObject { Kind = ObjectKind.Forage, Item = "painted_egg" };
        game.Stand(player, new Cell(field.X - 2, field.Y));
        game.Run(5);

        player.Inventory.CountOf("daffodil").ShouldBe(1);
        game.Farm.ObjectAt(beside).ShouldNotBeNull();
    }

    /// <summary>A sea pearl that a companion gathers counts toward the pearls brought up.</summary>
    [Test]
    public void APearlGatheredForTheFarmerCounts()
    {
        Join("elowen");
        game.Clear(game.Farm, field);
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Forage, Item = "pearl" };
        game.Stand(player, new Cell(field.X - 2, field.Y));
        game.Run(5);

        player.Inventory.CountOf("pearl").ShouldBe(1);
        game.World.Total("pearls").ShouldBe(1);
    }

    /// <summary>A fighter strikes what comes close.</summary>
    [Test]
    public void AGuardStrikesFoes()
    {
        Join("sable");
        game.Clear(game.Farm, field);
        game.Stand(player, field);
        EnemyState slime = new() { Id = 9001, Kind = "slime", Map = game.Farm.Id, X = player.X + 2, Y = player.Y, Health = 100 };
        game.State.Enemies.Add(slime);
        game.Run(0.5f);

        slime.Health.ShouldBeLessThan(100);
    }

    /// <summary>A farmer with more combat skill has a guard who strikes harder.</summary>
    [Test]
    public void AGuardStrikesHarderForASkilledFarmer()
    {
        Join("sable");
        game.Clear(game.Farm, field);
        game.Stand(player, field);
        player.Practice[SkillKind.Combat] = 1_000_000;
        player.Level(SkillKind.Combat).ShouldBe(10);
        EnemyState slime = new() { Id = 9002, Kind = "slime", Map = game.Farm.Id, X = player.X + 2, Y = player.Y, Health = 100 };
        game.State.Enemies.Add(slime);
        game.Run(0.5f);

        slime.Health.ShouldBeLessThanOrEqualTo(100 - (8 + player.Relationship("sable").Hearts + 5));
    }

    /// <summary>A fighter reaches no further through a wall of rock than the farmer can.</summary>
    [Test]
    public void AGuardDoesNotStrikeThroughRock()
    {
        Join("sable");
        game.Clear(game.Farm, field);
        game.Stand(player, field);
        game.Farm.Objects[game.Farm.Index(new Cell(field.X + 1, field.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        EnemyState slime = new() { Id = 9001, Kind = "slime", Map = game.Farm.Id, X = player.X + 2, Y = player.Y, Health = 100, Dozing = 30 };
        game.State.Enemies.Add(slime);
        game.Run(0.5f);

        slime.Health.ShouldBe(100);
    }

    /// <summary>A tinker empties finished machines into the pack.</summary>
    [Test]
    public void ATinkerEmptiesMachines()
    {
        Join("tamsin");
        game.Clear(game.Farm, field);
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Placed, Item = "keg", Making = "ale", Age = 0, Yield = 1 };
        game.Stand(player, new Cell(field.X - 1, field.Y));
        game.Run(2);

        player.Inventory.CountOf("ale").ShouldBe(1);
    }

    /// <summary>A gatherer leaves growing what would not fit in the pack.</summary>
    [Test]
    public void AGathererLeavesWhatWouldNotFit()
    {
        Join("elowen");
        game.Clear(game.Farm, field);
        game.Farm.Objects[game.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Forage, Item = "daffodil", Health = 1 };
        game.Stand(player, new Cell(field.X - 1, field.Y));

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "stone", Count = 999 };
        }

        game.Run(6);

        game.Farm.ObjectAt(field).ShouldNotBeNull();
        game.State.Drops.ShouldBeEmpty();
    }

    /// <summary>The innkeeper is not called away from a supper she is serving.</summary>
    [Test]
    public void NobodyIsCalledAwayFromSupper()
    {
        game.State.Supper.Running = true;
        Befriend("juniper", 6);
        Ask("juniper");

        game.State.Villagers["juniper"].Following.ShouldBeNull();
    }

    /// <summary>A cook feeds a flagging farmer, twice an outing at most.</summary>
    [Test]
    public void ACookFeedsTheWeary()
    {
        Join("juniper");
        player.Fullness = 10;
        game.Run(2);
        player.Fullness.ShouldBe(210);

        for (int round = 0; round < 3; round++)
        {
            player.Fullness = 10;
            game.Run(7);
        }

        player.Relationship("juniper").Servings.ShouldBe(2);
        player.Fullness.ShouldBeLessThan(210);

        // Sending them home and asking again does not fill the basket.
        Ask("juniper");
        Join("juniper");
        player.Fullness = 10;
        game.Run(7);
        player.Fullness.ShouldBeLessThan(210);

        game.Sleep();
        player.Relationship("juniper").Servings.ShouldBe(0);
    }

    /// <summary>A friend whose farmer leaves goes home even while everyone left is in a menu.</summary>
    [Test]
    public void ADepartedFarmersCompanionGoesHomeFromAPausedWorld()
    {
        PlayerState bo = game.Simulation.Join("Bo");
        Join("rowan");
        game.Send(bo, CommandKind.Menu, number: 1);

        game.Simulation.Leave(player.Id);
        game.Run(0.1f);

        game.State.Villagers["rowan"].Following.ShouldBeNull();
    }

    /// <summary>A day that ends with the farmer knocked down still counts the time spent together.</summary>
    [Test]
    public void ADayEndingOutTogetherStillCounts()
    {
        Join("rowan");
        game.State.Phase = DayPhase.Evening;
        game.Services.Days.Advance(game.Context);

        game.State.Villagers["rowan"].Following.ShouldBeNull();
        game.World.Total("companions").ShouldBe(1);
        game.State.Villagers["rowan"].Memories.ShouldContain($"Day 1: spent a good while out with {player.Name}.");
    }

    /// <summary>A spell together counts only once the clock has carried the day on to its next part.</summary>
    [Test]
    public void AWalkNeedsAPartOfTheDayToPass()
    {
        game.Services.Days.Pace = null;
        Join("rowan");
        VillagerState friend = game.State.Villagers["rowan"];
        friend.FollowingSince.ShouldBe(DayPhase.Morning.Ends);

        game.Simulation.Step(100);
        game.Services.Companions.Recall(game.Context, friend);

        game.World.Total("companions").ShouldBe(0);
        friend.Following.ShouldBeNull();

        Join("rowan");
        game.Simulation.Step(400);
        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.Services.Companions.Recall(game.Context, friend);

        game.World.Total("companions").ShouldBe(1);
    }

    /// <summary>A companion on a rug or a path is still there to be talked to.</summary>
    [Test]
    public void ACompanionOnARugCanBeReached()
    {
        Join("rowan");
        Cell spot = Beside("rowan");
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "red_rug" };

        game.Send(player, CommandKind.Interact, spot);

        player.Conversation!.Villager.ShouldBe("rowan");
    }

    /// <summary>A companion standing over an animal or a ripe crop is not talked to in its place.</summary>
    [Test]
    public void ACompanionDoesNotGetInTheWay()
    {
        Join("rowan");
        Cell spot = Beside("rowan");
        AnimalState hen = new() { Id = 9100, Kind = "chicken", Name = "Hen", X = spot.X + 0.5f, Y = spot.Y + 0.6f };
        game.State.Animals.Add(hen);

        game.Send(player, CommandKind.Interact, spot);

        player.Conversation.ShouldBeNull();
        hen.Petted.ShouldBeTrue();

        game.State.Animals.Remove(hen);
        game.Farm.Soil[game.Farm.Index(spot)] = new SoilState { Crop = "parsnip", Days = 30 };
        game.Send(player, CommandKind.Interact, spot);

        player.Conversation.ShouldBeNull();
        player.Inventory.CountOf("parsnip").ShouldBeGreaterThan(0);
    }

    /// <summary>A scholar makes practice stick, and the knack counts only where they are.</summary>
    [Test]
    public void AScholarAddsToPractice()
    {
        Join("cassius");
        game.Run(0.2f);
        game.Services.Skills.Practice(game.Context, player, SkillKind.Mining, 8);
        player.Practice[SkillKind.Mining].ShouldBe(10);

        game.Context.Accompanied(player, CompanionKnack.Study).ShouldBeTrue();
        game.State.Villagers["cassius"].Map = "home";
        game.Context.Accompanied(player, CompanionKnack.Study).ShouldBeFalse();
    }

    /// <summary>Everyone who can live here has a way of helping, and says something on the way out and back.</summary>
    [Test]
    public void EveryVillagerCanComeAlong()
    {
        game.Services.Catalog.Companions.Select(companion => companion.Villager).ShouldBe(game.Services.Catalog.Villagers.Select(villager => villager.Id), ignoreOrder: true);
        game.Services.Catalog.Companions.ShouldAllBe(companion => companion.Help.Length > 0 && companion.Joins.Length > 0 && companion.Leaves.Length > 0);
    }

    /// <summary>A friend tagging along never stops something being put down where they stand.</summary>
    [Test]
    public void ACompanionIsNotInTheWayOfPlacing()
    {
        Join("rowan");
        game.Clear(game.Farm, field);
        game.Stand(player, new Cell(field.X - 1, field.Y));
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Map = "overworld";
        rowan.X = field.X + 0.5f;
        rowan.Y = field.Y + 0.6f;
        game.Hold(player, "fence");
        game.Send(player, CommandKind.Use, field);

        game.Farm.ObjectAt(field).ShouldNotBeNull();
    }

    /// <summary>Orrin's help is one more from each rock, plain stone as much as ore.</summary>
    [Test]
    public void OrrinGetsMoreFromAPlainRock()
    {
        int Broken()
        {
            SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(0));
            int before = game.State.Drops.Where(drop => drop.Item == "stone").Sum(drop => drop.Count);
            game.Services.Quarry.Break(context, player, game.Farm, field, new MapObject { Kind = ObjectKind.Rock, Item = "rock" });
            return game.State.Drops.Where(drop => drop.Item == "stone").Sum(drop => drop.Count) - before;
        }

        Befriend("orrin", 6);
        Ask("orrin");
        Beside("orrin");
        game.State.Villagers["orrin"].Following.ShouldBe(player.Id);
        Broken().ShouldBe(2);

        game.State.Villagers["orrin"].Following = null;
        Broken().ShouldBe(1);
    }

    private void Befriend(string villager, int hearts)
    {
        if (!game.State.Villagers[villager].Arrived)
        {
            game.Arrive(villager);
        }

        player.Relationship(villager).Points = hearts * 250;
        player.Relationship(villager).Level = (hearts + 1) / 2;
    }

    private void Ask(string villager)
    {
        game.Meet(player, villager);
        player.Conversation = new Conversation { Villager = villager };
        game.Send(player, CommandKind.Companion, text: villager);
        player.Conversation = null;
    }

    // Puts a companion on the open tile to the farmer's right, and gives that tile.
    private Cell Beside(string villager)
    {
        game.Clear(game.Farm, field);
        game.Stand(player, new Cell(field.X - 1, field.Y));
        VillagerState friend = game.State.Villagers[villager];
        friend.Map = "overworld";
        friend.X = field.X + 0.5f;
        friend.Y = field.Y + 0.6f;
        return field;
    }

    private void Join(string villager)
    {
        Befriend(villager, 6);
        Ask(villager);
        game.State.Villagers[villager].Following.ShouldBe(player.Id);
    }
}
