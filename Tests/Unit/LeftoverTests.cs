namespace Markwardt.TownSim;

/// <summary>Tests of small faults around chat, talk, bottles and home upgrades.</summary>
internal sealed class LeftoverTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A long chat line is never cut through the middle of an emoji.</summary>
    [Test]
    public void ChatIsNotCutThroughAnEmoji()
    {
        game.Send(player, CommandKind.Chat, text: new string('a', 119) + "\U0001F600");

        game.Context.Events.Last(happened => happened.Kind == SimEventKind.Chat).Text.ShouldBe("Ada: " + new string('a', 119));
    }

    /// <summary>Neither a name nor a message from another machine can run over several lines.</summary>
    [Test]
    public void NamesAndMessagesStayOnOneLine()
    {
        game.Send(player, CommandKind.Chat, text: "one\ntwo\u2028three");

        game.Context.Events.Last(happened => happened.Kind == SimEventKind.Chat).Text.ShouldBe("Ada: onetwothree");
        game.Simulation.Join("Bo\u2029\r\nBee").Name.ShouldBe("BoBee");
    }

    /// <summary>A name of characters that cannot be seen is no name.</summary>
    [Test]
    public void AnUnseenNameIsNone()
        => game.Simulation.Join("\u200B\u200D \uFEFF").Name.ShouldBe("Farmer");

    /// <summary>A reply with no words does not leave the talk panel blank.</summary>
    [Test]
    public void AnEmptyReplyStillSaysSomething()
    {
        Cell villager = game.Meet(player, "rowan");
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, villager);
        TalkRequest request = game.Context.Talks.ShouldHaveSingleItem();

        game.Services.Social.Deliver(game.Context, request, new DialogueReply { Line = "  \n " });

        player.Conversation!.Line.ShouldBe("...");
    }

    /// <summary>Bottles put away unopened still hold their notes, so no more than there are notes come up.</summary>
    [Test]
    public void StoredBottlesAreCounted()
    {
        int notes = game.Services.Catalog.Bottles.Count;
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 30))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "message_bottle", Count = notes - 2 }] };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 31, 30))] = new MapObject { Kind = ObjectKind.Placed, Item = "pedestal", Text = "message_bottle" };
        game.Context.Drop("message_bottle", 1, "settlement", 30, 32);

        for (int cast = 0; cast < 500; cast++)
        {
            game.Services.Bottles.Find(game.Context, player);
        }

        player.Inventory.CountOf("message_bottle").ShouldBe(0);
    }

    /// <summary>A signpost that happens to read like an item holds nothing back.</summary>
    [Test]
    public void ASignThatNamesTheBottleHidesNoNotes()
    {
        for (int post = 0; post < game.Services.Catalog.Bottles.Count; post++)
        {
            game.Farm.Objects[game.Farm.Index(new Cell(20 + post, 30))] = new MapObject { Kind = ObjectKind.Placed, Item = "signpost", Text = "message_bottle" };
        }

        for (int cast = 0; cast < 500; cast++)
        {
            game.Services.Bottles.Find(game.Context, player);
        }

        player.Inventory.CountOf("message_bottle").ShouldBeGreaterThan(0);
    }

    /// <summary>What lay on the floor of the tent is still within reach in the cabin that replaces it.</summary>
    [Test]
    public void ItemsOnTheFloorSurviveABiggerHome()
    {
        game.Arrive("rowan");
        game.World.Money = 100000;
        game.Context.Give(player, "wood", 300);
        game.Context.Give(player, "stone", 300);
        MapState tent = game.State.Maps["home"];

        for (int index = 0; index < tent.Tiles.Length; index++)
        {
            Cell cell = tent.CellAt(index);

            if (!tent.IsBlocked(cell))
            {
                game.Context.Drop("wood", 1, "home", cell.X + 0.5f, cell.Y + 0.5f);
            }
        }

        game.Send(player, CommandKind.Build, text: "home_1");

        MapState cabin = game.State.Maps["home"];
        cabin.ShouldNotBeSameAs(tent);
        game.State.Drops.Where(drop => drop.Map == "home").ShouldAllBe(drop => !cabin.IsBlocked(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y))));
    }
}
