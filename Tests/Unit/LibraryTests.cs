namespace Markwardt.TownSim;

/// <summary>Tests of the lost books.</summary>
internal sealed class LibraryTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with cleared ground to work on.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, field);
        game.Stand(player, new Cell(field.X - 1, field.Y));
    }

    /// <summary>Every book turns up within its pace, whatever the seed, and is not found twice.</summary>
    [Test]
    public void EveryBookTurnsUpWithinItsPace()
    {
        foreach (int seed in (int[])[0, 7, 12345, -3, int.MaxValue])
        {
            TestGame trial = new(seed);

            foreach (BookInfo book in trial.Services.Catalog.Books)
            {
                int turns = 0;

                while (!trial.World.Books.Contains(book.Id) && turns < book.Pace * 2)
                {
                    trial.Services.Library.Seek(trial.Context, trial.Player, book.Id);
                    turns++;
                }

                turns.ShouldBeInRange((book.Pace / 2) + 1, (book.Pace / 2) + book.Pace);
                trial.Services.Library.Seek(trial.Context, trial.Player, book.Id);
                trial.World.Total("seek_" + book.Id).ShouldBe(turns);
                trial.Messages.Count(message => message.Contains($"\"{book.Title}\"", StringComparison.Ordinal)).ShouldBe(1);
            }

            trial.World.Total("books").ShouldBe(trial.Services.Catalog.Books.Count);
        }
    }

    /// <summary>Work that nobody did leads to no book.</summary>
    [Test]
    public void NobodyFindsNothing()
    {
        for (int turn = 0; turn < 100; turn++)
        {
            game.Services.Library.Seek(game.Context, null, "rest");
        }

        game.World.Books.ShouldBeEmpty();
        game.World.Total("seek_rest").ShouldBe(0);
    }

    /// <summary>A book found by one is good for all, at once.</summary>
    [Test]
    public void ABookIsGoodForEveryone()
    {
        TestGame pair = new(7, "Ada", "Bea");
        List<PlayerState> players = [.. pair.State.Players.Values];
        int[] health = [.. players.Select(each => each.MaxHealth)];
        int[] fullness = [.. players.Select(each => each.MaxFullness)];
        float speed = players[1].Speed(pair.State.Minutes);

        foreach (string book in (string[])["surgeon", "rest", "atlas"])
        {
            for (int turn = 0; turn < 100; turn++)
            {
                pair.Services.Library.Seek(pair.Context, players[0], book);
            }
        }

        players.Select(each => each.MaxHealth).ShouldBe(health.Select(before => before + 10));
        players.Select(each => each.MaxFullness).ShouldBe(fullness.Select(before => before + 60));
        players[1].Speed(pair.State.Minutes).ShouldBe(speed + 0.3f, 0.001f);
    }

    /// <summary>Felling, breaking, mining, eating and digging each lead to their own book.</summary>
    [Test]
    public void EachKindOfWorkLeadsToItsBook()
    {
        Work("axe", new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 1 });
        game.World.Total("seek_almanac").ShouldBe(1);

        game.Clear(game.Farm, field);
        Work("pickaxe", new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 });
        game.World.Total("seek_quarry").ShouldBe(1);

        game.Clear(game.Farm, field);
        game.Services.Quarry.Break(game.Context, player, game.Farm, field, new MapObject { Kind = ObjectKind.Ore, Item = "ore_copper" });
        game.World.Total("seek_surgeon").ShouldBe(1);

        game.Clear(game.Farm, field);
        Work("hoe", new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        game.World.Total("seek_atlas").ShouldBe(1);

        player.Inventory[19] = new ItemStack { Item = "bread", Count = 1 };
        player.Fullness = 1;
        game.Send(player, CommandKind.Eat, number: 19);
        game.World.Total("seek_cookery").ShouldBe(1);
    }

    /// <summary>The almanac gets two more wood out of a tree.</summary>
    [Test]
    public void TheAlmanacGetsMoreWood()
    {
        int plain = Felled(false);
        int learned = Felled(true);

        learned.ShouldBe(plain + 2);
    }

    /// <summary>The bestiary softens what monsters do, and nothing else.</summary>
    [Test]
    public void TheBestiaryOnlyHelpsAgainstMonsters()
    {
        game.World.Books.Add("bestiary");
        player.Health = 100;
        player.Invulnerable = 0;
        game.Services.Combat.Blast(game.Context, null, game.Farm.Id, player.X, player.Y, 2);
        player.Health.ShouldBe(80);

        player.Health = 100;
        player.Invulnerable = 0;
        game.State.Enemies.Add(new EnemyState { Id = 900, Kind = "yeti", Map = game.Farm.Id, X = player.X, Y = player.Y, Health = 100 });
        game.Run(0.1f);

        player.Health.ShouldBe(100 - (game.Services.Catalog.Enemies["yeti"].Damage * 95 / 100));
    }

    /// <summary>The finished library is an achievement.</summary>
    [Test]
    public void FindingEveryBookIsAnAchievement()
    {
        AchievementInfo goal = game.Services.Catalog.Achievements.Single(info => info.Id == "books");

        goal.Total.ShouldBe("books");
        goal.Goal.ShouldBe(game.Services.Catalog.Books.Count);
        game.Services.Catalog.Books.Select(book => book.Id).Distinct().Count().ShouldBe(game.Services.Catalog.Books.Count);
    }

    private void Work(string tool, MapObject thing)
    {
        game.Farm.Objects[game.Farm.Index(field)] = thing;
        player.Fullness = player.MaxFullness;
        game.Hold(player, tool);
        game.Use(player, field);
    }

    private int Felled(bool almanac)
    {
        TestGame trial = new();
        trial.Clear(trial.Farm, field);
        trial.Stand(trial.Player, new Cell(field.X - 1, field.Y));

        if (almanac)
        {
            trial.World.Books.Add("almanac");
        }

        trial.Farm.Objects[trial.Farm.Index(field)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 1 };
        int before = trial.Player.Inventory.CountOf("wood");
        trial.Hold(trial.Player, "axe");
        trial.Use(trial.Player, field);
        return trial.Player.Inventory.CountOf("wood") - before;
    }
}
