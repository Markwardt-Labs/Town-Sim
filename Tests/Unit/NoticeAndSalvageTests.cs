namespace Markwardt.TownSim;

/// <summary>Tests of fishing junk and the recycling machine, notices taken off the board, letters for one player and trophies given once.</summary>
internal sealed class NoticeAndSalvageTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
    }

    /// <summary>A junk bite can be any of the rubbish in the water, and counts as no fish.</summary>
    [Test]
    public void AJunkBiteCanBeAnyOfTheRubbish()
    {
        for (int roll = 0; roll < game.Services.Catalog.Junk.Count; roll++)
        {
            SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(roll));
            player.Activity = PlayerActivity.Reeling;
            player.Hooked = "old_boot";
            game.Services.Fishing.Finish(context, player, true);
            game.Context.Events.AddRange(context.Events);
        }

        game.Services.Catalog.Junk.ShouldAllBe(junk => player.Inventory.CountOf(junk) == 1);
        game.World.Total("fish").ShouldBe(0);
        game.Messages.ShouldContain("You caught: Tin Can!");
    }

    /// <summary>The recycling machine turns each kind of junk into materials by the next day.</summary>
    [Test]
    public void TheRecyclingMachineMakesSomethingOfJunk()
    {
        foreach (string junk in game.Services.Catalog.Junk)
        {
            Cell cell = TestAt.Of("settlement", 30, 30);
            game.Clear(game.Farm, cell);
            game.Stand(player, new Cell(cell.X - 1, cell.Y));
            MapObject machine = new() { Kind = ObjectKind.Placed, Item = "recycling_machine", Health = 1 };
            game.Farm.Objects[game.Farm.Index(cell)] = machine;
            game.Hold(player, junk);
            game.Send(player, CommandKind.Interact, cell);

            game.Services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "recycling_machine" && recipe.Input == junk && recipe.Output == machine.Making, junk);
            machine.Age.ShouldBe(1);
            player.Inventory.CountOf(junk).ShouldBe(0);
        }
    }

    /// <summary>Anyone can take a notice off the board, which pays nothing and costs nothing.</summary>
    [Test]
    public void ANoticeCanBeTakenDown()
    {
        game.Arrive("rowan");
        game.Services.Director.PostRequest(game.Context, "rowan", "wood", 5, "Bring wood.").ShouldBe("Posted.");
        int money = game.World.Money;
        int id = game.World.Requests.Single().Id;

        game.Send(player, CommandKind.TakeDown, number: id + 100);
        game.World.Requests.Count.ShouldBe(1);
        game.Send(player, CommandKind.TakeDown, number: id);

        game.World.Requests.ShouldBeEmpty();
        game.World.Money.ShouldBe(money);
        game.Messages.ShouldContain("Ada took down Rowan's notice.");
    }

    /// <summary>A notice that cannot be met yet does not keep others off the board, and at most three ask for items.</summary>
    [Test]
    public void OneHardNoticeDoesNotBlockTheRest()
    {
        game.Arrive("rowan", "marigold", "bram", "finn", "elowen");

        for (int day = 0; day < 200; day++)
        {
            game.NewsDay();
            game.Services.Scripted.PlanDay(game.Context);
        }

        game.World.Requests.Count(request => request.Enemy is null).ShouldBe(3);
    }

    /// <summary>A villager known well tells of themselves in their own words, and offers are told without losing their place names.</summary>
    [Test]
    public void VillagersSpeakOfThemselvesInTheFirstPerson()
    {
        game.Arrive("finn", "marigold");
        player.Relationship("marigold").Points = 1000;
        string Say(string villager, string said)
            => game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = villager, Said = said, Ticket = 1 }).Line;

        Say("marigold", "How are you settling in?").ShouldEndWith(game.Services.Catalog.Villager("marigold")!.Story);
        Say("finn", "Do you need anything?").ShouldContain("Gull Isle");
        game.Services.Catalog.Villagers.ShouldAllBe(villager => villager.Story.Split(' ', StringSplitOptions.None).Any(word => word == "I" || word == "me" || word == "me." || word == "my" || word == "My"));
    }

    /// <summary>A letter for one player waits for them, whoever else opens the mail first.</summary>
    [Test]
    public void ALetterForOnePlayerWaitsForThem()
    {
        PlayerState other = game.State.Players.Values.Last();
        Letter letter = new() { Id = 900, From = "The Valley Show", Text = "Yours.", Gift = "show_rosette", To = other.Id };
        game.World.Letters.Add(letter);

        game.Send(player, CommandKind.ReadMail);
        letter.Read.ShouldBeFalse();
        player.Inventory.CountOf("show_rosette").ShouldBe(0);

        game.Send(other, CommandKind.ReadMail);
        letter.Read.ShouldBeTrue();
        other.Inventory.CountOf("show_rosette").ShouldBe(1);
    }

    /// <summary>A trophy put away in a chest is not handed out a second time.</summary>
    [Test]
    public void ATrophyIsGivenOnlyOnce()
    {
        MapState mine = game.Services.Actions.Map(game.Context, "mine15");
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(15, 11), "mine15");

        for (int kill = 0; kill < 2; kill++)
        {
            game.Services.Combat.Spawn(game.Context, "wyrm", mine, TestAt.Of("settlement", 15, 10));
            game.Services.Combat.Wound(game.Context, player, game.State.Enemies[^1], 10000);
            player.Inventory.CountOf("horned_helm").ShouldBe(kill == 0 ? 1 : 0);
            player.Inventory.Remove("horned_helm");
        }
    }
}
