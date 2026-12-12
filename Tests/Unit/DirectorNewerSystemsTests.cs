namespace Markwardt.TownSim;

/// <summary>Tests that the storyteller is told of the newer systems, and cannot use its tools to get around them.</summary>
internal sealed class DirectorNewerSystemsTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A rare dye needs a bred flower: it is not mailed or asked for until the settlement has one, but the common ones are.</summary>
    [Test]
    public void RareDyesWaitForABredFlower()
    {
        game.Arrive("rowan");
        game.Services.Director.SendLetter(game.Context, "Rowan", "A gift.", "dye_crimson").ShouldStartWith("Sent without the gift");
        game.World.Letters[^1].Gift.ShouldBeNull();
        game.Services.Director.PostRequest(game.Context, "rowan", "dye_crimson", 1, "x").ShouldBe("That item cannot be requested.");

        game.Services.Director.SendLetter(game.Context, "Rowan", "A gift.", "dye_red").ShouldBe("Sent.");
        game.World.Letters[^1].Gift.ShouldBe("dye_red");

        game.World.Hybrids.Add("flame_tulip");
        game.Services.Director.SendLetter(game.Context, "Rowan", "A gift.", "dye_crimson").ShouldBe("Sent.");
        game.World.Letters[^1].Gift.ShouldBe("dye_crimson");
        game.Player.Inventory[20] = new ItemStack { Item = "dye_crimson", Count = 1 };
        game.Services.Director.PostRequest(game.Context, "rowan", "dye_crimson", 1, "x").ShouldBe("Posted.");
    }

    /// <summary>The storyteller cannot send monsters, treasure or anything else into the arena or the dining room.</summary>
    [Test]
    public void TheArenaAndTheTavernRoomAreNotForEncounters()
    {
        game.Arrive("sable", "juniper");
        game.World.Projects.Add("tavern");

        foreach (string map in (string[])["arena", "tavern_room"])
        {
            foreach (string kind in (string[])["monsters", "treasure", "forage", "meteor"])
            {
                game.Services.Director.Encounter(game.Context, kind, map, 3, "x").ShouldStartWith("Unknown outdoor map");
            }
        }

        game.State.Enemies.Any(enemy => enemy.Map is "arena" or "tavern_room").ShouldBeFalse();
    }

    /// <summary>What is told of the settlement covers the supper's board, the show, the books, the birds, the pit and the snow.</summary>
    [Test]
    public void TheDigestMentionsTheNewerSystems()
    {
        game.Arrive("juniper", "teasel", "sable");
        game.World.Projects.Add("tavern");
        game.State.Supper.MenuDay = game.World.Day;
        game.State.Supper.Menu = ["salad"];
        game.World.Day = 28 * 3 + 7;
        game.World.Books.Add(game.Services.Catalog.Books[0].Id);
        game.World.Count("bird_kinds", 2);
        game.World.Count("snowmen", 3);
        game.State.Supper.MenuDay = game.World.Day;

        string digest = game.Services.Digest.World(game.Context);

        digest.ShouldContain("\"board\":[\"Spring Salad\"]");
        digest.ShouldContain("\"servedToday\":false");
        digest.ShouldContain("\"valleyShowToday\":true");
        digest.ShouldContain("\"stillLost\":" + (game.Services.Catalog.Books.Count - 1));
        digest.ShouldContain(JsonSerializer.Serialize(game.Services.Catalog.Books[0].Title).Trim('"'));
        digest.ShouldContain("\"birdsWatched\":{\"kinds\":2");
        digest.ShouldContain("\"snowmen\":3");
        digest.ShouldContain("\"arenaBoutOn\":false");
    }

    /// <summary>A villager is told what only they would know of the supper, the sewing circle and the pit.</summary>
    [Test]
    public void VoicesKnowTheirOwnTrade()
    {
        game.Arrive("juniper", "teasel", "sable");
        game.World.Projects.Add("tavern");
        game.State.Supper.Running = true;
        game.World.Commission = new CommissionState { Dye = "red", Count = 5, Given = 2 };
        game.World.Count("arena_best", 4);

        string Told(string villager)
            => JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Villager = villager, Player = player.Id, Said = "", Ticket = 1 }));

        Told("juniper").ShouldContain("Supper is on now.");
        Told("teasel").ShouldContain("wants 5 Poppy Red dye, 2 brought so far");
        Told("sable").ShouldContain("best wave so far is 4");
        Told("juniper").ShouldNotContain("sewing circle");
        Told("sable").ShouldNotContain("Supper is on now.");
    }
}
