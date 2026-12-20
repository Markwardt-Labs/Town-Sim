namespace Markwardt.TownSim;

/// <summary>Tests of the later books of the library and the later songs: what each does, that each can be had, how each is worded and that all survive a save.</summary>
internal sealed class LoreVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] books = ["sower", "lamp", "salt", "garden", "geodes", "wrecks", "courtesy", "barn"];
    private readonly string[] songs = ["chantey", "polka", "mender", "fair", "round"];
    private readonly Cell yard = TestAt.Of("settlement", 55, 43);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game on cleared ground.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, yard, 8);
        game.Stand(player, new Cell(yard.X - 1, yard.Y));
    }

    /// <summary>Each later book has a title, effect and hint of its own, and the practice books each name a different skill.</summary>
    [Test]
    public void TheBooksAreEachTheirOwn()
    {
        IReadOnlyList<BookInfo> all = game.Services.Catalog.Books;

        foreach (string text in all.SelectMany(book => (string[])[book.Id, book.Title, book.Effect, book.Hint]))
        {
            text.Length.ShouldBeGreaterThan(0);
            text.Contains('\u2014').ShouldBeFalse();
        }

        all.Select(book => book.Title).Distinct().Count().ShouldBe(all.Count);
        all.Select(book => book.Effect).Distinct().Count().ShouldBe(all.Count);
        all.Select(book => book.Hint).Distinct().Count().ShouldBe(all.Count);
        books.ShouldAllBe(id => all.Any(book => book.Id == id));
        all.Where(book => book.Kind != BookEffect.Practice).Select(book => book.Kind).Distinct().Count().ShouldBe(all.Count(book => book.Kind != BookEffect.Practice));
        all.Where(book => book.Kind == BookEffect.Practice).Select(book => book.Skill).Distinct().Count().ShouldBe(all.Count(book => book.Kind == BookEffect.Practice));
        all.Where(book => book.Kind != BookEffect.Practice).ShouldAllBe(book => book.Skill == null);
        all.ShouldAllBe(book => book.Amount > 0 && book.Pace > 0);
    }

    /// <summary>Every book is sought by some kind of work in the rules, so each can be found.</summary>
    [Test]
    public void EveryBookHasWorkThatTurnsItUp()
    {
        string[] lines = [.. Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories)
            .SelectMany(File.ReadAllLines).Where(line => line.Contains("library.Seek(", StringComparison.Ordinal))];

        foreach (BookInfo book in game.Services.Catalog.Books)
        {
            lines.ShouldContain(line => line.Contains($"\"{book.Id}\"", StringComparison.Ordinal), book.Id);
        }
    }

    /// <summary>Cracking a geode, planting, giving a present and petting each count towards their books.</summary>
    [Test]
    public void TheNewWorkIsCounted()
    {
        game.World.Money = 1000;
        game.Services.Quarry.Crack(game.Context, player);
        game.World.Total("seek_geodes").ShouldBe(1);

        Cell neighbor = game.Meet(player, "rowan");
        player.Relationship("rowan").TalkedToday = true;
        game.Hold(player, "pumpkin_pie");
        game.Send(player, CommandKind.Interact, neighbor);
        game.World.Total("seek_courtesy").ShouldBe(1);

        game.Clear(game.Farm, yard, 8);
        game.Stand(player, new Cell(yard.X - 1, yard.Y));
        game.State.Animals.Add(new AnimalState { Id = 1, Kind = "chicken", Name = "Clover", X = yard.X + 0.5f, Y = yard.Y + 0.6f });
        game.Services.Ranch.Tend(game.Context, player, yard).ShouldBeTrue();
        game.World.Total("seek_barn").ShouldBe(1);
    }

    /// <summary>A practice book speeds its own skill by a tenth, rounded up, and no other.</summary>
    [Test]
    public void PracticeBooksSpeedOneSkill()
    {
        Practise(SkillKind.Farming, 8).ShouldBe(8);
        Practise(SkillKind.Mining, 4).ShouldBe(4);
        Practise(SkillKind.Cooking, 8).ShouldBe(8);

        game.World.Books.Add("sower");
        Practise(SkillKind.Farming, 8).ShouldBe(8 + 9);
        Practise(SkillKind.Mining, 4).ShouldBe(4 + 4, "other skills are not helped");

        game.World.Books.Add("lamp");
        Practise(SkillKind.Mining, 4).ShouldBe(4 + 4 + 5);

        game.World.Books.Add("salt");
        Practise(SkillKind.Cooking, 40).ShouldBe(8 + 44);
    }

    /// <summary>The garden book gives a chance now and then and nothing before it is found.</summary>
    [Test]
    public void TheGardenBookNowAndThenHelpsAGrowth()
    {
        Enumerable.Range(0, 300).Count(_ => game.Context.Fortune(BookEffect.Growth)).ShouldBe(0);

        game.World.Books.Add("garden");
        int lucky = Enumerable.Range(0, 600).Count(_ => game.Context.Fortune(BookEffect.Growth));

        lucky.ShouldBeInRange(15, 120);
        game.Services.Catalog.Lore(game.World, BookEffect.Growth).ShouldBe(12);
    }

    /// <summary>The geode book now and then doubles what a geode holds, so that a gem comes up twice, and does nothing before it is found.</summary>
    [Test]
    public void TheGeodeBookDoublesTheOddFind()
    {
        game.World.Money = 100_000;
        Enumerable.Range(0, 300).Count(_ => game.Context.Fortune(BookEffect.Geodes)).ShouldBe(0);

        game.World.Books.Add("geodes");

        for (int turn = 0; turn < 300; turn++)
        {
            game.Services.Quarry.Crack(game.Context, player);
        }

        Doubled().ShouldBeGreaterThan(0);
    }

    /// <summary>The wrecks book snags chests on the very bites the same game would have missed, never fewer.</summary>
    [Test]
    public void TheWrecksBookSnagsMoreChests()
    {
        int plain = Snags(false);
        int learned = Snags(true);

        learned.ShouldBeGreaterThanOrEqualTo(plain);
        learned.ShouldBeGreaterThan(plain);
    }

    /// <summary>The courtesy book warms a neighbor a tenth more for the same present.</summary>
    [Test]
    public void TheCourtesyBookWarmsPresents()
    {
        game.Meet(player, "rowan");
        game.Hold(player, "pumpkin_pie");
        game.Services.Social.Give(game.Context, player, "rowan").ShouldBeTrue();
        int plain = player.Relationship("rowan").Points;

        player.Relationship("rowan").GiftedToday = false;
        player.Relationship("rowan").Points = 0;
        game.World.Books.Add("courtesy");
        game.Hold(player, "pumpkin_pie");
        game.Services.Social.Give(game.Context, player, "rowan").ShouldBeTrue();

        player.Relationship("rowan").Points.ShouldBe(plain * 110 / 100);
        player.Relationship("rowan").Points.ShouldBeGreaterThan(plain);
    }

    /// <summary>The barn book makes a petting 5 fonder, once a day as ever.</summary>
    [Test]
    public void TheBarnBookMakesPettingFonder()
    {
        game.World.Books.Add("barn");
        AnimalState hen = new() { Id = 1, Kind = "chicken", Name = "Clover", X = yard.X + 0.5f, Y = yard.Y + 0.6f };
        game.State.Animals.Add(hen);

        game.Services.Ranch.Tend(game.Context, player, yard).ShouldBeTrue();
        hen.Affection.ShouldBeInRange(12, 20);
        int fond = hen.Affection;
        game.Services.Ranch.Tend(game.Context, player, yard).ShouldBeTrue();
        hen.Affection.ShouldBe(fond);
    }

    /// <summary>The later songs are each worded and named apart from every other, and each has a teacher who exists and a level that can be reached.</summary>
    [Test]
    public void TheSongsAreEachTheirOwn()
    {
        Catalog catalog = new();

        catalog.Songs.Select(song => song.Name).Distinct().Count().ShouldBe(catalog.Songs.Count);
        catalog.Songs.Select(song => song.Effect).Distinct().Count().ShouldBe(catalog.Songs.Count);
        catalog.Songs.Select(song => song.Id).Distinct().Count().ShouldBe(catalog.Songs.Count);
        catalog.Songs.ShouldAllBe(song => catalog.Villager(song.Teacher) != null && song.Hearts >= 1 && song.Hearts <= 10 && song.Name.Length > 0 && !song.Effect.Contains('\u2014'));
        songs.ShouldAllBe(id => catalog.Songs.Any(song => song.Id == id));
        catalog.Songs.Where(song => song.Kind == SongEffect.Boost).ShouldAllBe(song => song.Buff != BuffKind.None);
        catalog.Songs.Where(song => song.Kind != SongEffect.Boost).Select(song => song.Kind).Distinct().Count().ShouldBe(catalog.Songs.Count(song => song.Kind != SongEffect.Boost));
        catalog.Songs.Where(song => song.Kind == SongEffect.Boost).Select(song => song.Buff).Distinct().Count().ShouldBe(catalog.Songs.Count(song => song.Kind == SongEffect.Boost));
    }

    /// <summary>Each later song is taught to the whole settlement when its teacher's level is reached, and not before.</summary>
    [Test]
    public void EveryLaterSongIsTaught()
    {
        foreach (string id in songs)
        {
            SongInfo song = game.Services.Catalog.Songs.Single(known => known.Id == id);
            int level = (song.Hearts + 1) / 2;
            TestGame trial = new();

            trial.Meet(trial.Player, song.Teacher);
            trial.Befriend(trial.Player, song.Teacher, level - 1);
            trial.World.Songs.ShouldNotContain(id);
            trial.Befriend(trial.Player, song.Teacher, level);
            trial.World.Songs.ShouldContain(id);
        }
    }

    /// <summary>A boosting song gives its meal boost to the end of the day's part, adds to other boosts and is kept when it would add nothing.</summary>
    [Test]
    public void TheBoostingSongsGiveTheirBoost()
    {
        game.World.Songs.UnionWith(["chantey", "polka"]);
        float now = game.State.Minutes;

        Play("chantey");
        player.Potency(BuffKind.Angler, now).ShouldBe(1);
        player.BuffEnds(BuffKind.Angler).ShouldBe(game.State.Phase.BoostEnds);
        player.Sung.ShouldContainKey("chantey");

        Play("polka");
        player.Potency(BuffKind.Angler, now).ShouldBe(1);
        player.Potency(BuffKind.Miner, now).ShouldBe(1);

        player.Sung.Clear();
        Play("chantey");
        player.Sung.ShouldBeEmpty();

        player.Buffs.Clear();
        Play("polka");
        player.Potency(BuffKind.Miner, now).ShouldBe(1);
        player.BuffEnds(BuffKind.Miner).ShouldBe(game.State.Phase.BoostEnds);
    }

    /// <summary>The mender's air heals the player and the farmers near, the hurt only, and is kept when nobody is hurt.</summary>
    [Test]
    public void TheMendersAirHealsThoseNear()
    {
        TestGame trio = new(7, "Ada", "Bo", "Cy");
        PlayerState ada = trio.State.Players["ada"];
        PlayerState bo = trio.State.Players["bo"];
        PlayerState cy = trio.State.Players["cy"];
        trio.World.Songs.Add("mender");
        trio.Stand(ada, TestAt.Of("settlement", 14, 34));
        trio.Stand(bo, TestAt.Of("settlement", 16, 34));
        trio.Stand(cy, TestAt.Of("settlement", 14, 34));
        cy.X += 30;

        trio.Send(ada, CommandKind.PlaySong, text: "mender");
        ada.Sung.ShouldBeEmpty();
        trio.Messages.ShouldContain("Nobody here is hurt.");

        (ada.Health, bo.Health, cy.Health) = (40, 90, 40);
        trio.Send(ada, CommandKind.PlaySong, text: "mender");

        ada.Health.ShouldBe(70);
        bo.Health.ShouldBe(Math.Min(bo.MaxHealth, 120));
        cy.Health.ShouldBe(40);
        ada.Sung.ShouldContainKey("mender");
    }

    /// <summary>The fair weather tune clears a wet tomorrow, once a day for the sky, and is kept when the sky is clear already.</summary>
    [Test]
    public void TheFairWeatherTuneClearsTomorrow()
    {
        game.World.Songs.UnionWith(["fair", "rain"]);
        game.World.Forecast = Weather.Sunny;

        Play("fair");
        player.Sung.ShouldBeEmpty();
        game.Messages.ShouldContain("The sky is clear already.");

        game.World.Forecast = Weather.Rain;
        Play("fair");
        game.World.Forecast.ShouldBe(Weather.Sunny);
        game.World.ForecastSung.ShouldBe(game.World.Day);
        player.Sung.ShouldContainKey("fair");

        game.World.Forecast = Weather.Storm;
        player.Sung.Clear();
        Play("fair");
        game.World.Forecast.ShouldBe(Weather.Storm, "the sky has been asked once today");
        player.Sung.ShouldBeEmpty();
    }

    /// <summary>An encore frees every song but the two that ask the sky.</summary>
    [Test]
    public void AnEncoreLeavesBothSkySongsSung()
    {
        Cell cell = game.Meet(player, "lark");
        player.Relationship("lark").Points = 2500;
        player.Relationship("lark").Level = 5;
        game.World.Songs.UnionWith(["strider", "rain", "fair"]);
        player.Sung["strider"] = game.World.Day;
        player.Sung["rain"] = game.World.Day;
        player.Sung["fair"] = game.World.Day;

        game.Send(player, CommandKind.EndTalk);
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, cell);
        game.Send(player, CommandKind.Kindness, text: "lark");

        player.Sung.Keys.ShouldBe(["rain", "fair"], ignoreOrder: true);
    }

    /// <summary>The neighbors' round warms those near, and only them, and is kept when none are.</summary>
    [Test]
    public void TheNeighborsRoundWarmsThoseNear()
    {
        game.World.Songs.Add("round");
        game.Meet(player, "rowan");
        game.Arrive("marigold");
        VillagerState far = game.State.Villagers["marigold"];
        (far.Map, far.X, far.Y) = (game.Farm.Id, player.X + 25, player.Y);
        int before = player.Relationship("rowan").Points;

        Play("round");

        player.Relationship("rowan").Points.ShouldBe(before + 12);
        player.Relationship("marigold").Points.ShouldBe(0);
        player.Sung.ShouldContainKey("round");

        player.Sung.Clear();

        foreach (VillagerState villager in game.State.Villagers.Values)
        {
            villager.Map = "nowhere";
        }

        Play("round");
        player.Sung.ShouldBeEmpty();
        game.Messages.ShouldContain("There is nobody near enough to hear it.");
    }

    /// <summary>Books found and songs learned, with the day each was played, are the same after a save and a load, and still do their work.</summary>
    [Test]
    public void TheLoreSurvivesASave()
    {
        game.World.Books.UnionWith(books);
        game.World.Songs.UnionWith(songs);
        player.Sung["round"] = game.World.Day;

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.World.Books.ShouldBe(books, ignoreOrder: true);
        read.World.Songs.ShouldBe(songs, ignoreOrder: true);
        read.Players.Values.First().Sung["round"].ShouldBe(game.World.Day);
        game.Services.Catalog.Lore(read.World, BookEffect.Practice, SkillKind.Mining).ShouldBe(10);
        game.Services.Catalog.Lore(read.World, BookEffect.Geodes).ShouldBe(5);
        game.Services.Catalog.Lore(read.World, BookEffect.Courtesy).ShouldBe(10);
    }

    private int Practise(SkillKind skill, int points)
    {
        game.Services.Skills.Practice(game.Context, player, skill, points);
        return player.Practice[skill];
    }

    private int Doubled()
        => game.Messages.Count(message => message.StartsWith("Inside the geode:", StringComparison.Ordinal) && message.EndsWith(" x2!", StringComparison.Ordinal));

    private int Snags(bool learned)
    {
        TestGame trial = new();
        PlayerState angler = trial.Player;
        Cell water = TestAt.Of("settlement", 38, 41);
        int chests = 0;

        if (learned)
        {
            trial.World.Books.Add("wrecks");
        }

        trial.Clear(trial.Farm, TestAt.Of("settlement", 34, 41), 2);
        trial.Stand(angler, TestAt.Of("settlement", 35, 41));

        for (int cast = 0; cast < 150; cast++)
        {
            angler.Activity = PlayerActivity.Idle;
            angler.Hooked = null;
            angler.Fullness = angler.MaxFullness;
            trial.Hold(angler, "rod");
            trial.Context.Events.Clear();
            trial.Send(angler, CommandKind.Use, water);
            trial.Run(6);
            chests += trial.Context.Events.Count(happened => happened.Kind == SimEventKind.FishBite && happened.Chest);
        }

        return chests;
    }

    private void Play(string song)
        => game.Send(player, CommandKind.PlaySong, text: song);
}
