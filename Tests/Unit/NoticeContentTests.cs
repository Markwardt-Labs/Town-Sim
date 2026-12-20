namespace Markwardt.TownSim;

/// <summary>Tests that nothing in the content can be asked for on the board before there is a way to come by it.</summary>
internal sealed class NoticeContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Provisions provisions = new();

    /// <summary>A new farmer is only asked for what lies about the farm, bites in its pond, or can be made from those with no teacher.</summary>
    [Test]
    public void ANewSettlementIsOnlyAskedForWhatItCanGet()
    {
        TestGame game = new();
        string[] made = ["bread", "berry_compote", "mint_tea", "forager_plate", "mushroom_skewers", "parsnip_seeds", "fence", "chest", "workbench", "torch", "path_stone", "campfire", "gravel_path", "plank_path", "log_stool", "bubble_wand", "signpost", "bird_feeder", "race_post", "pedestal", "game_table", "rowboat", "posy_jar", "bark_boat", "cairn"];
        string[] about = ["wood", "stone", "fiber", "sap", "acorn", "pinecone", "feather", "carp", "perch", "old_boot", "tin_can", "driftwood", "odd_sock", "rusty_key", "cracked_plate", "tangled_line", "bent_spoon", "tar_pitch", "oakum", "cork_float"];

        foreach (int day in (int[])[1, 29, 57, 85])
        {
            game.World.Day = day;
            Season season = game.World.Season;
            IEnumerable<string> fish = game.Services.Catalog.Fish.Where(fish => fish.Waters.Contains("settlement") && fish.Seasons.Contains(season)).Select(fish => fish.Id);
            IEnumerable<string> wild = [.. game.Services.Catalog.ForageFinds[(int)season], .. game.Services.Catalog.Gleanings.Where(gleaning => gleaning.Area == "settlement" && gleaning.Seasons.Contains(season)).Select(gleaning => gleaning.Item)];

            IEnumerable<string> asked = Asked(game);

            asked.Except([.. made, .. about, .. fish, .. wild]).ShouldBeEmpty(season.ToString());
            asked.ShouldContain("wood");
        }
    }

    /// <summary>A wild find that only grows for part of the year is not asked for in the rest of it.</summary>
    [Test]
    public void WildFindsAreAskedForInTheirSeason()
    {
        TestGame game = new();
        game.World.Cleared.UnionWith(["causeway", "rockfall", "boardwalk"]);
        (string Item, Season[] Seasons)[] finds = [("coconut", [Season.Spring, Season.Summer, Season.Fall]), ("edelweiss", [Season.Spring, Season.Summer, Season.Fall]), ("lotus", [Season.Summer])];

        foreach (int day in (int[])[1, 29, 57, 85])
        {
            game.World.Day = day;

            foreach ((string item, Season[] seasons) in finds)
            {
                provisions.Requestable(game.Context, item).ShouldBe(seasons.Contains(game.World.Season), $"{item} in {game.World.Season}");
            }
        }
    }

    /// <summary>Crystal, geodes, kelp and white clay are asked for once somewhere that gives them can be reached.</summary>
    [Test]
    public void FindsAreAskedForOnceTheirPlaceIsOpen()
    {
        TestGame game = new();
        (string Item, string Way)[] finds = [("crystal", "bramble"), ("geode", "rockfall"), ("kaolin", "causeway"), ("clay", "boardwalk")];

        foreach ((string item, string way) in finds)
        {
            provisions.Requestable(game.Context, item).ShouldBeFalse(item);
            game.World.Cleared.Add(way);
            provisions.Requestable(game.Context, item).ShouldBeTrue(item);
        }

        provisions.Requestable(game.Context, "kelp").ShouldBeFalse();
        game.World.Cleared.Add("skiff");
        game.Arrive("finn");
        game.Player.Inventory[20] = new ItemStack { Item = "diving_helmet", Count = 1 };
        provisions.Requestable(game.Context, "kelp").ShouldBeTrue();
    }

    /// <summary>A crop sown too late to ripen before its season ends is not asked for, unless there is a greenhouse.</summary>
    [Test]
    public void ACropWithNoTimeToRipenIsNotAskedFor()
    {
        TestGame game = new();
        game.Arrive("marigold");

        // Summer 4, then Summer 25, when a tomato has three days of its seven and corn grows on into the fall.
        game.World.Day = 32;
        provisions.Requestable(game.Context, "tomato").ShouldBeTrue();
        game.World.Day = 53;
        provisions.Requestable(game.Context, "tomato").ShouldBeFalse();
        provisions.Requestable(game.Context, "corn").ShouldBeTrue();

        game.World.Projects.Add("greenhouse");
        provisions.Requestable(game.Context, "tomato").ShouldBeTrue();
    }

    private List<string> Asked(TestGame game)
        => [.. game.Services.Catalog.Items.Values
            .Where(item => item.Price > 0 && item.Kind != ItemKind.Tool && !item.IsAward && provisions.Requestable(game.Context, item.Id))
            .Select(item => item.Id)
            .Where(item => !game.Services.Catalog.Fish.Any(fish => fish.Id == item && fish.Legendary))];
}
