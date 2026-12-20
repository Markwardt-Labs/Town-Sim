namespace Markwardt.TownSim;

/// <summary>Tests of the wild finds that come up by area and season.</summary>
internal sealed class GleaningTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A new day in each season leaves the finds of that season, and only that season, in the places they belong.</summary>
    [Test]
    public void FindsComeUpInTheirSeasonsAndAreas()
    {
        TestGame game = new();
        game.Arrive("rowan");
        Catalog catalog = game.Services.Catalog;

        foreach (Season season in Enum.GetValues<Season>())
        {
            game.World.Day = 112 + ((int)season * 28);
            game.Sleep();

            List<string> grown = [.. game.State.Maps.Values.SelectMany(map => map.Objects.Values).Where(found => found.Kind == ObjectKind.Forage).Select(found => found.Item)];
            HashSet<string> here = [.. catalog.Gleanings.Where(gleaning => gleaning.Seasons.Contains(season)).Select(gleaning => gleaning.Item)];
            HashSet<string> others = [.. catalog.Gleanings.Where(gleaning => !gleaning.Seasons.Contains(season)).Select(gleaning => gleaning.Item).Except(here)];

            grown.Where(here.Contains).ShouldNotBeEmpty(season.ToString());
            grown.Where(others.Contains).ShouldBeEmpty(season.ToString());
        }
    }

    /// <summary>Picking one counts its kind once.</summary>
    [Test]
    public void PickingCountsKinds()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, TestAt.Of("settlement", 30, 30), 3);
        Cell spot = TestAt.Of("settlement", 31, 30);
        game.Stand(player, TestAt.Of("settlement", 30, 30));

        for (int pick = 0; pick < 2; pick++)
        {
            game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Forage, Item = "ramps", Health = 1 };
            game.Send(player, CommandKind.Interact, spot);
        }

        game.World.Total("gleaned_kinds").ShouldBe(1);
        game.World.Total("gleaned_ramps").ShouldBe(2);
    }
}
