namespace Markwardt.TownSim;

/// <summary>Tests of the notices on the board: what is pinned, how a farmer takes one up and fills it, and what it pays.</summary>
internal sealed class NoticeTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>There are sixty or more notices, five or more of each kind, each well formed with real items, a real villager and words that hold no long dash or quote.</summary>
    [Test]
    public void TheBoardHasManyWellFormedNotices()
    {
        catalog.Tales.Notices.Count.ShouldBeGreaterThanOrEqualTo(60);
        catalog.Tales.Notices.Select(notice => notice.Id).Distinct().Count().ShouldBe(catalog.Tales.Notices.Count);

        foreach (NoticeKind kind in Enum.GetValues<NoticeKind>())
        {
            catalog.Tales.Notices.Count(notice => notice.Kind == kind).ShouldBeGreaterThanOrEqualTo(5, kind.ToString());
        }

        foreach (NoticeInfo notice in catalog.Tales.Notices)
        {
            catalog.Villager(notice.Villager).ShouldNotBeNull(notice.Id);
            (notice.Needs.Count > 0 ^ notice.Total is not null).ShouldBeTrue(notice.Id);
            notice.Needs.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), notice.Id);
            (notice.Reward is null || catalog.Items.ContainsKey(notice.Reward)).ShouldBeTrue(notice.Id);
            notice.Title.Length.ShouldBeInRange(4, 40, notice.Id);
            notice.Wants.Length.ShouldBeInRange(8, 120, notice.Id);
            string.Concat(notice.Title, notice.Wants, notice.Thanks).ShouldNotContain('\u2014');
            string.Concat(notice.Title, notice.Wants, notice.Thanks).ShouldNotContain('"');
            (notice.Total is null || notice.Amount > 0).ShouldBeTrue(notice.Id);
        }

        catalog.Tales.Notices.Select(notice => notice.Thanks).Distinct().Count().ShouldBe(catalog.Tales.Notices.Count);
    }

    /// <summary>A notice for items is filled by handing them in, once: the items go, the purse and the reward and the warmth come, a letter thanks, and it comes down.</summary>
    [Test]
    public void ANoticeForItemsIsFilledOnce()
    {
        TestGame game = new(7, "Ada");
        NoticeInfo notice = catalog.Tales.Notices.First(known => known.Id == "fetch_bread_rowan");
        game.Arrive("rowan");
        game.World.Day = Enumerable.Range(1, 30).First(day => notice.Week(day));
        PlayerState ada = game.Player;

        game.Context.Pinned(ada).ShouldContain(known => known.Id == notice.Id);
        game.Context.Notice(ada, "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(0);

        game.Hold(ada, "bread", 4);
        int bread = ada.Inventory.CountOf("bread");
        int money = game.World.Money;
        int points = ada.Relationship("rowan").Points;
        game.Context.Notice(ada, "hand:" + notice.Id);

        ada.Inventory.CountOf("bread").ShouldBe(bread - 4);
        game.World.Money.ShouldBe(money + notice.Gold);
        ada.Relationship("rowan").Points.ShouldBe(points + notice.Warmth);
        ada.Inventory.CountOf("plank").ShouldBe(4);
        game.World.Letters.ShouldContain(letter => letter.To == ada.Id && letter.Text == notice.Thanks);
        game.Context.Pinned(ada).ShouldNotContain(known => known.Id == notice.Id);

        game.Context.Notice(ada, "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(1);
    }

    /// <summary>A notice for a deed counts only what is done after it is taken up, and cannot be filled before.</summary>
    [Test]
    public void ANoticeForADeedCountsFromWhenItIsTaken()
    {
        TestGame game = new(7, "Ada");
        NoticeInfo notice = catalog.Tales.Notices.First(known => known.Id == "hunt_slimes_marigold");
        game.Arrive("marigold");
        game.World.Day = Enumerable.Range(1, 30).First(day => notice.Week(day));
        PlayerState ada = game.Player;
        game.World.Count("slain_slime", 9);

        game.Context.Notice(ada, "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(0);
        game.Context.Notice(ada, "take:" + notice.Id);
        game.Context.Progress(ada, notice).ShouldBe((0, 5));
        game.World.Count("slain_slime", 3);
        game.Context.Progress(ada, notice).ShouldBe((3, 5));
        game.Context.Notice(ada, "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(0);
        game.World.Count("slain_slime", 2);
        game.Context.Notice(ada, "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(1);
        game.World.Total("notices_hunt").ShouldBe(1);
    }

    /// <summary>Only a villager who lives in the settlement has a notice up, and a farmer away from the board cannot take or fill one by command.</summary>
    [Test]
    public void OnlyNeighborsPostAndOnlyAtTheBoard()
    {
        TestGame game = new(7, "Ada");
        NoticeInfo notice = catalog.Tales.Notices.First(known => known.Id == "fetch_bread_rowan");
        game.World.Day = Enumerable.Range(1, 30).First(day => notice.Week(day));
        PlayerState ada = game.Player;

        game.Context.Pinned(ada).ShouldNotContain(known => known.Id == notice.Id);
        game.Arrive("rowan");
        game.Hold(ada, "bread", 4);
        ada.Visiting = null;
        game.Send(ada, CommandKind.Notice, text: "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(0);
        ada.Visiting = "board";
        game.Send(ada, CommandKind.Notice, text: "hand:" + notice.Id);
        game.World.Total("notices").ShouldBe(1);
        game.Send(ada, CommandKind.Notice, text: "nonsense");
        game.Send(ada, CommandKind.Notice, text: "hand:");
    }
}
