namespace Markwardt.TownSim;

/// <summary>Tests of mends to rejoining, old mail, talk from the AI, arrows, offerings and the fallen.</summary>
internal sealed class ReviewFixTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Makes a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A second farmer of a name is found again by the machine that made them.</summary>
    [Test]
    public void ANumberedFarmerIsFoundWhenTheyComeBack()
    {
        game.Simulation.Join("Rex", "theirs");
        game.Simulation.Join("Rex", "mine").Id.ShouldBe("rex 2");

        game.Simulation.Playing("Rex", "mine").ShouldBe("rex 2");
        game.Simulation.Playing("Rex", "theirs").ShouldBe("rex");
        game.Simulation.Playing("Rex", "stranger").ShouldBeNull();
        game.Simulation.Playing("Rex", null).ShouldBeNull();
    }

    /// <summary>A second copy of the game on the host's own machine is never handed the host's character.</summary>
    [Test]
    public void TheHostsCharacterIsNotTakenOver()
    {
        game.Simulation.Join("Sam", "shared");
        game.World.Host = "sam";

        game.Simulation.Playing("Sam", "shared").ShouldBeNull();
    }

    /// <summary>Of two farmers of one machine, the one with a connection behind it is chosen.</summary>
    [Test]
    public void TheConnectedOfTwoIsChosen()
    {
        game.Simulation.Join("Pat", "same");
        game.Simulation.Join("Pat", "same");

        game.Simulation.Playing("Pat", "same").ShouldBe("pat");
        game.Simulation.Playing("Pat", "same", id => id == "pat 2").ShouldBe("pat 2");
    }

    /// <summary>A machine's character is found without its name: the one with a connection behind it, then the one the host played.</summary>
    [Test]
    public void AMachinesCharacterIsFoundWithoutItsName()
    {
        game.Simulation.Join("Pat", "same");
        game.Simulation.Join("Sam", "same");

        game.Simulation.Own("same").ShouldBeNull("both are being played");
        game.Simulation.Own("same", id => id == "sam").ShouldBe("sam");
        game.Simulation.Leave("sam");
        game.Simulation.Leave("pat");
        game.Simulation.Own("same").ShouldBe("pat");
        game.World.Host = "sam";
        game.Simulation.Own("same").ShouldBe("sam");
        game.Simulation.Own("stranger").ShouldBeNull();
        game.Simulation.Own(null).ShouldBeNull();
        game.Simulation.Resume("sam", "same").Connected.ShouldBeTrue();
    }

    /// <summary>Old mail is thrown out, but not while a present is unclaimed in it.</summary>
    [Test]
    public void UnreadPresentsAreNotThrownOut()
    {
        game.World.Letters.Clear();
        game.World.Letters.Add(new Letter { Id = 1, Gift = "bread" });

        for (int letter = 2; letter <= 30; letter++)
        {
            game.World.Letters.Add(new Letter { Id = letter });
        }

        List<Letter> old = [.. game.World.Letters];
        game.Sleep();

        // A letter may come in the morning, after the old mail has been thrown out.
        game.World.Letters.Count(old.Contains).ShouldBe(20);
        game.World.Letters[0].Id.ShouldBe(1);
    }

    /// <summary>Line breaks from the AI are taken out of what a villager says.</summary>
    [Test]
    public void WhatTheAiWritesIsKeptToLines()
    {
        Cell cell = game.Meet(player, "rowan");
        game.Hold(player, null);

        foreach (VillagerState other in game.State.Villagers.Values.Where(other => other.Id != "rowan"))
        {
            other.X = 2;
        }

        game.Send(player, CommandKind.Interact, cell);
        TalkRequest request = game.Context.Talks.Single();

        game.Services.Social.Deliver(game.Context, request, new DialogueReply { Line = "One\n\n\ntwo  three.", Choices = ["\n", "Yes\nplease", new string('m', 200)] });

        player.Conversation!.Line.ShouldBe("One two three.");
        player.Conversation.Choices.ShouldBe(["Yes please", new string('m', 80)]);
    }

    /// <summary>A fruit tree stops an arrow.</summary>
    [Test]
    public void FruitTreesStopArrows()
    {
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot, 7);
        game.Stand(player, spot);
        game.Farm.Objects[game.Farm.Index(new Cell(spot.X + 3, spot.Y))] = new MapObject { Kind = ObjectKind.FruitTree, Item = "cherry" };
        game.Context.Give(player, "arrow");
        game.Hold(player, "bow");

        game.Use(player, new Cell(spot.X + 5, spot.Y));
        game.Run(1);

        game.State.Arrows.ShouldBeEmpty();
    }

    /// <summary>An offering cannot be made from across the forest.</summary>
    [Test]
    public void OfferingsAreMadeAtTheShrine()
    {
        game.Stand(player, TestAt.Of("forest", 30, 20), "forest");
        game.Context.Give(player, "parsnip");

        game.Send(player, CommandKind.Offer, text: "verdant");

        player.Inventory.CountOf("parsnip").ShouldBe(1);
    }

    /// <summary>A place gives only so many insects in a day, and the next day it gives again.</summary>
    [Test]
    public void NettingRunsOutForTheDay()
    {
        game.State.Netted["settlement"] = 10;

        game.Run(60);

        game.State.Critters.ShouldNotContain(critter => game.State.AreaOf(critter) == "settlement");

        game.Sleep();

        game.State.Netted.ShouldBeEmpty();
    }

    /// <summary>Netting an insect is counted against its place, every floor of the mine as one.</summary>
    [Test]
    public void EveryCatchIsCounted()
    {
        Cell spot = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, spot, 7);
        game.Stand(player, spot);
        game.Context.Give(player, "net");
        game.Hold(player, "net");
        game.State.Critters.Add(new CritterState { Id = 4242, Kind = "ladybug", Map = game.Farm.Id, X = spot.X + 1.5f, Y = spot.Y + 0.5f, DriftSeconds = 60 });

        game.Use(player, new Cell(spot.X + 1, spot.Y));

        game.State.Netted["settlement"].ShouldBe(1);
    }

    /// <summary>A second net or bow is not sold to someone who has one.</summary>
    [Test]
    public void ASecondToolIsNotSold()
    {
        game.Arrive("marigold");
        game.World.Money = 1000;

        game.Send(player, CommandKind.Buy, text: "net", target: "marigold");
        game.Send(player, CommandKind.Buy, text: "net", target: "marigold");

        player.Inventory.CountOf("net").ShouldBe(1);
        game.World.Money.ShouldBe(850);
        game.Messages.ShouldContain("You already carry one.");
    }

    /// <summary>A boon won while someone is down does not get them up.</summary>
    [Test]
    public void TheFallenStayDown()
    {
        player.Activity = PlayerActivity.Downed;
        player.Health = 0;
        game.World.Boons.Add("heart");

        game.Services.Skills.Refit(game.Context, player);

        player.MaxHealth.ShouldBe(130);
        player.Health.ShouldBe(0);
    }
}
