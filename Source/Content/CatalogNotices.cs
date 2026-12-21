namespace Markwardt.TownSim;

/// <summary>The notices villagers pin on the board, of ten kinds of work, which a farmer can take up and fill once each.</summary>
internal sealed partial class Catalog
{
    private NoticeInfo Posted(string id, NoticeKind kind, string villager, string title, string wants, string thanks, string needs = "", string total = "", string requires = "", int gold = 300, string reward = "", int warmth = 40)
    {
        string[] deed = total.Split(':');
        string[] prize = reward.Split(':');

        return new NoticeInfo
        {
            Id = id,
            Kind = kind,
            Villager = villager,
            Title = title,
            Wants = wants,
            Thanks = thanks,
            Needs = needs.Length == 0 ? new Dictionary<string, int>() : needs.Split(' ').Select(need => need.Split(':')).ToDictionary(pair => pair[0], pair => int.Parse(pair[1])),
            Total = total.Length == 0 ? null : deed[0],
            Amount = total.Length == 0 ? 0 : int.Parse(deed[1]),
            Requires = Words(requires),
            Gold = gold,
            Reward = reward.Length == 0 ? null : prize[0],
            Count = prize.Length > 1 ? int.Parse(prize[1]) : 1,
            Warmth = warmth,
        };
    }

    private List<NoticeInfo> BoardNotices()
        => [.. FetchNotices(), .. DeliverNotices(), .. EscortNotices(), .. HuntNotices(), .. CookNotices(), .. FindNotices(), .. SettleNotices(), .. TeachNotices(), .. CollectNotices(), .. CraftNotices(), .. TownNotices()];
}
