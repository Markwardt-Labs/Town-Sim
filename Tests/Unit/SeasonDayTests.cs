namespace Markwardt.TownSim;

/// <summary>Tests of the eight extra seasonal gatherings: the eve, the plaza, taking part and the prize.</summary>
internal sealed class SeasonDayTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with the carpenter beside the player.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Meet(player, "rowan");
        game.Hold(player, null);
    }

    /// <summary>The evening before brings a letter, the day brings neighbors to the plaza, and the evening can be joined.</summary>
    [Test]
    public void EveryExtraGatheringCanBePlannedAndJoined()
    {
        int tried = 0;

        foreach (Season season in Enum.GetValues<Season>())
        {
            foreach ((int dayOfSeason, string name) in season.MoreGatherings)
            {
                int day = ((int)season * 28) + dayOfSeason;
                GatheringInfo gathering = game.Services.Catalog.Gathering(name)!;
                game.World.Day = day - 1;
                game.World.Festival = "";
                game.Services.Festivals.NewDay(game.Context);
                game.World.Letters[^1].Text.ShouldStartWith($"Tomorrow is {name.AsOccasion}, on the plaza.");

                game.World.Day = day;
                game.Services.Festivals.NewDay(game.Context);
                game.World.Holiday.ShouldBe(name);
                game.State.Villagers["rowan"].Schedule.ShouldContain(entry => entry.Phase == DayPhase.Evening && entry.Place == "plaza");

                game.World.Attended.Clear();
                game.World.Derby.Clear();
                game.World.FestivalClosed = false;
                game.State.Phase = DayPhase.Evening;
                for (int slot = 0; slot < player.Inventory.Count; slot++)
                {
                    player.Inventory[slot] = null;
                }

                game.Hold(player, gathering.Items.Count > 0 ? gathering.Items[0] : "hoe", 3);
                game.Services.Festivals.Join(game.Context, player, "rowan").ShouldBeTrue(name);
                game.Services.Festivals.Conclude(game.Context);
                player.Inventory.CountOf(gathering.Prize).ShouldBeGreaterThanOrEqualTo(gathering.PrizeCount);
                tried++;
            }
        }

        tried.ShouldBe(Enum.GetValues<Season>().Sum(season => season.MoreGatherings.Count));
    }

    /// <summary>The two evenings before a gathering, the plaza fills with neighbors setting it up.</summary>
    [Test]
    public void NeighborsSetUpBeforeTheDay()
    {
        game.Arrive("rowan", "marigold", "hazel", "finn", "juniper");
        Catalog catalog = game.Services.Catalog;

        foreach (Season season in Enum.GetValues<Season>())
        {
            foreach ((int dayOfSeason, string name) in season.MoreGatherings)
            {
                string id = "prep_" + name.ToLowerInvariant().Replace(' ', '_');
                catalog.Activities.Where(activity => activity.Id == id || activity.Id == id + "_evening").Count().ShouldBe(2, name);
                catalog.Activities.Where(activity => activity.Id == id).ShouldAllBe(activity => activity.Days.Contains(dayOfSeason - 1) || activity.Days.Contains(dayOfSeason - 2));
            }
        }
    }
}
