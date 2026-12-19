namespace Markwardt.TownSim;

/// <summary>Tests of what is made out in the sky from a seat.</summary>
internal sealed class DaydreamTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell seat = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Sets a bench out on cleared ground on a fair spring morning.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bea");
        player = game.Player;
        game.World.Weather = Weather.Sunny;
        game.Clear(game.Farm, seat);
        game.Farm.Objects[game.Farm.Index(seat)] = new MapObject { Kind = ObjectKind.Placed, Item = "bench", Health = 1 };
        game.Stand(player, new Cell(seat.X - 1, seat.Y));
        game.Stand(Other, new Cell(seat.X, seat.Y + 3));
    }

    /// <summary>A settled sitter makes out one shape in each part of a day, and the journal keeps it.</summary>
    [Test]
    public void ASitShowsOneShapeEachPartOfTheDay()
    {
        Sit();
        game.World.Daydreams.ShouldBeEmpty();
        game.Run(6);

        game.World.Daydreams.Count.ShouldBe(1);
        game.World.Total("cloud_shapes").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text.StartsWith("daydream_", StringComparison.Ordinal));
        game.Messages.ShouldContain(message => message.EndsWith("(New in the journal.)", StringComparison.Ordinal));

        game.Run(10);
        game.World.Daydreams.Count.ShouldBe(1);

        game.State.Phase = DayPhase.Evening;
        game.Run(1);

        game.World.Total("constellations").ShouldBe(1);
        game.World.Daydreams.ShouldContain(shape => shape == "watering_can" || shape == "great_hen");
    }

    /// <summary>Every shape comes round: the clouds in any season and each figure of stars in its own.</summary>
    [Test]
    public void EveryShapeCanBeFound()
    {
        Sit();

        for (int season = 0; season < 4; season++)
        {
            for (int day = 0; day < 12; day++)
            {
                game.World.Day = (season * 28) + day + 1;
                game.World.Weather = Weather.Sunny;
                game.State.Phase = day % 2 == 0 ? DayPhase.Morning : DayPhase.Evening;
                game.Services.Seating.Update(game.Context, player, 6);
            }
        }

        game.World.Daydreams.Count.ShouldBe(game.Services.Catalog.Daydreams.Count);
        game.World.Total("cloud_shapes").ShouldBe(18);
        game.World.Total("constellations").ShouldBe(16);
    }

    /// <summary>There is nothing to see through rain or fog, or from indoors.</summary>
    [Test]
    public void OnlyAClearSkyShowsAnything()
    {
        Sit();
        game.World.Weather = Weather.Rain;
        game.Run(6);
        game.World.Daydreams.ShouldBeEmpty();

        game.World.Weather = Weather.Sunny;
        game.World.Sky = SkyEvent.Fog;
        game.Run(1);
        game.World.Daydreams.ShouldBeEmpty();

        game.World.Sky = SkyEvent.None;
        MapState home = game.Services.Actions.Map(game.Context, "home");
        game.Services.Seating.Update(game.Context, player, 6);
        game.World.Daydreams.Count.ShouldBe(1);

        player.Dreamt = 0;
        game.World.Daydreams.Clear();
        game.Clear(home, TestAt.Of("settlement", 6, 6), 1);
        home.Objects[home.Index(TestAt.Of("settlement", 6, 6))] = new MapObject { Kind = ObjectKind.Placed, Item = "armchair", Health = 1 };
        game.Stand(player, new Cell(5, 6), "home");
        player.Activity = PlayerActivity.Sitting;
        player.Seat = TestAt.Of("settlement", 6, 6);
        player.ActivitySeconds = 0;
        game.Services.Seating.Update(game.Context, player, 1);
        game.World.Daydreams.ShouldBeEmpty();
    }

    /// <summary>Friends sitting near see the same shape, and a neighbor near by is glad of it once a day.</summary>
    [Test]
    public void TheSkyIsShared()
    {
        Cell second = new(seat.X + 2, seat.Y);
        game.Farm.Objects[game.Farm.Index(second)] = new MapObject { Kind = ObjectKind.Placed, Item = "log_stool", Health = 1 };
        game.Stand(Other, new Cell(second.X + 1, second.Y));
        game.Send(Other, CommandKind.Interact, second);
        game.Arrive("rowan");
        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.X = player.X;
        rowan.Y = player.Y + 1;
        int before = player.Relationship("rowan").Points;
        Sit();
        Other.Activity.ShouldBe(PlayerActivity.Sitting);
        game.Services.Seating.Update(game.Context, player, 6);

        Other.Dreamt.ShouldBe(player.Dreamt);
        game.World.Daydreams.Count.ShouldBe(1);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Effect && happened.Text.StartsWith("daydream_", StringComparison.Ordinal)).ShouldBe(2);
        player.Relationship("rowan").Points.ShouldBeGreaterThan(before);
        rowan.Bubble.ShouldNotBeNull();

        int after = player.Relationship("rowan").Points;
        game.State.Phase = DayPhase.Afternoon;
        rowan.X = player.X;
        rowan.Y = player.Y + 1;
        rowan.Map = player.Map;
        game.Services.Seating.Update(game.Context, player, 1);
        player.Relationship("rowan").Points.ShouldBe(after);
    }

    private PlayerState Other => game.State.Players.Values.Last();

    private void Sit()
    {
        game.Send(player, CommandKind.Interact, seat);
        player.Activity.ShouldBe(PlayerActivity.Sitting);
    }
}
