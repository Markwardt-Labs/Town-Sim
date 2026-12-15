namespace Markwardt.TownSim;

/// <summary>Tests that the director's limits for a day belong to the world and the day.</summary>
internal sealed class DirectorLimitTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Saving and loading does not give the day's news back, but the next day does, and another game is its own.</summary>
    [Test]
    public void TheLimitsStayWithTheDay()
    {
        TestGame game = new();

        for (int news = 0; news < 4; news++)
        {
            game.Services.Director.Announce(game.Context, "News.").ShouldBe("Announced.");
        }

        game.Services.Director.Announce(game.Context, "More.").ShouldNotBe("Announced.");

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));
        game.Services.Director.Announce(new SimContext(loaded, game.Services.Catalog, new Random(1)), "More.").ShouldNotBe("Announced.");
        game.Services.Director.Announce(new TestGame().Context, "More.").ShouldBe("Announced.");

        game.Services.Days.Advance(game.Context);
        game.Services.Director.Announce(game.Context, "More.").ShouldBe("Announced.");
    }

    /// <summary>A letter carries nothing dear to come by, however little it sells for, and a notice never words one number and asks for another.</summary>
    [Test]
    public void GiftsAndNoticesKeepToTheLimits()
    {
        TestGame game = new();
        IDirectorActions director = game.Services.Director;

        director.Giftable(game.Context, "cauldron").ShouldBeFalse("a shop asks far more than it sells for");
        director.Giftable(game.Context, "gem_nursery").ShouldBeFalse("it takes much to build");
        director.Giftable(game.Context, "bread").ShouldBeTrue();

        game.Arrive("rowan");
        director.PostRequest(game.Context, "rowan", "wood", 30, "Bring me thirty lengths of wood.").ShouldBe("Posted.");
        game.World.Requests.Single().Count.ShouldBe(15);
        game.World.Requests.Single().Text.ShouldContain("wood x15");
    }

    /// <summary>One chest waits to be found at a time, only a few notes are taken a day and a prize is never asked for.</summary>
    [Test]
    public void WhatTheDirectorLeavesBehindIsBounded()
    {
        TestGame game = new();
        IDirectorActions director = game.Services.Director;

        director.Encounter(game.Context, "treasure", "settlement", 1, "").ShouldBe("It happened.");
        director.Encounter(game.Context, "treasure", "settlement", 1, "").ShouldBe("There is already a chest waiting there to be found.");
        game.Farm.Objects.Values.Count(found => found.Kind == ObjectKind.Treasure && found.Age == 2).ShouldBe(1);

        director.Remember(game.Context, " \n ").ShouldBe("There is nothing to note.");

        for (int note = 0; note < 4; note++)
        {
            director.Remember(game.Context, $"Note {note}.").ShouldBe("Noted.");
        }

        director.Remember(game.Context, "One more.").ShouldBe("Nothing more is noted today.");
        game.Services.Days.Advance(game.Context);
        director.Remember(game.Context, "One more.").ShouldBe("Noted.");

        game.Arrive("rowan");
        director.PostRequest(game.Context, "rowan", "star_lantern", 1, "Please.").ShouldBe("That item cannot be requested.");
    }
}
