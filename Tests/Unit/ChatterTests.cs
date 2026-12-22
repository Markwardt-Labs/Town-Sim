namespace Markwardt.TownSim;

/// <summary>Tests of the small talk villagers make around their tasks.</summary>
internal sealed class ChatterTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly Cinema cinema = new(new Mock<IMovement>().Object, new Pathfinder(), new Skills());

    /// <summary>Every villager has at least three chats, each with both an opening and a closing.</summary>
    [Test]
    public void EveryVillagerHasSeveralChats()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            List<ChatInfo> chats = [.. catalog.Chats.Where(chat => chat.Villager == villager.Id)];
            chats.Count.ShouldBeGreaterThanOrEqualTo(3, villager.Id);
            chats.ShouldAllBe(chat => chat.Opening.Length > 0 && chat.Closing.Length > 0);
        }
    }

    /// <summary>Every chat belongs to a villager who exists, and no opening or closing is said twice.</summary>
    [Test]
    public void EveryChatIsOneOfAKind()
    {
        catalog.Chats.ShouldAllBe(chat => catalog.Villager(chat.Villager) != null);
        catalog.Chats.Select(chat => chat.Opening).Distinct().Count().ShouldBe(catalog.Chats.Count);
        catalog.Chats.Select(chat => chat.Closing).Distinct().Count().ShouldBe(catalog.Chats.Count);
        catalog.Chats.ShouldAllBe(chat => !chat.Opening.Contains('\u2014') && !chat.Closing.Contains('\u2014'));
    }

    /// <summary>Over a few days a villager's chat for the same task changes, and the same day and task always gives the same one.</summary>
    [Test]
    public void ChatVariesByDayAndHoldsForADay()
    {
        foreach (VillagerInfo villager in catalog.Villagers)
        {
            HashSet<string> seen = [.. Enumerable.Range(1, 6).Select(day => cinema.Chat(catalog, villager.Id, "rowan_bridge", day)!.Opening)];
            seen.Count.ShouldBeGreaterThan(1, villager.Id);
            cinema.Chat(catalog, villager.Id, "rowan_bridge", 4).ShouldBe(cinema.Chat(catalog, villager.Id, "rowan_bridge", 4));
        }
    }

    /// <summary>Different tasks on the same day can draw different chats.</summary>
    [Test]
    public void ChatVariesByTask()
        => catalog.Tasks.Select(task => cinema.Chat(catalog, "rowan", task.Id, 5)!.Opening).Distinct().Count().ShouldBeGreaterThan(1);

    /// <summary>A name with no chats has none to pick.</summary>
    [Test]
    public void NobodyHasNoChat()
        => cinema.Chat(catalog, "nobody", "any", 1).ShouldBeNull();
}
