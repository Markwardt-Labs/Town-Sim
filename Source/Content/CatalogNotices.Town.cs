namespace Markwardt.TownSim;

/// <summary>Notices the neighbors of the growing town pin on the board once its buildings and standing allow.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<NoticeInfo> TownNotices()
        =>
        [
            Posted("town_parchment_pilar", NoticeKind.Fetch, "pilar", "Parchment for the lending book", "Bring 6 parchment.", "Six clean sheets. The lending book will have a spine again, and a name in every line of it.", "parchment:6", reward: "feather:2", requires: "villager:pilar"),
            Posted("town_flour_wynn", NoticeKind.Fetch, "wynn", "Flour for the first batch", "Bring 8 flour.", "Eight sacks, and dry. Tomorrow the whole lane will smell of it, and nobody will know whom to thank.", "flour:8", reward: "bread:4", requires: "villager:wynn"),
            Posted("town_linen_mercy", NoticeKind.Fetch, "mercy", "Linen for the clinic shelf", "Bring 3 old linen.", "Three rolls, clean and tight. A shelf with linen on it is a promise to whoever comes next.", "linen_wrap:3", reward: "health_potion:2", requires: "villager:mercy"),
            Posted("town_oil_osric", NoticeKind.Fetch, "osric", "Oil for the tower lamp", "Bring 4 lamp oil.", "Four flasks, and the wick will not gutter tonight. Somebody on the road will see it and think nothing of it. That is the point.", "lamp_oil:4", reward: "beeswax_candle:2", requires: "villager:osric"),
            Posted("town_rope_nerys", NoticeKind.Fetch, "nerys", "Rope for the harbor rail", "Bring 6 rope.", "Six lengths, and not one frayed. The rail will hold a ship by the tail and a gull by the toes.", "rope:6", reward: "sailcloth:2", requires: "villager:nerys"),
            Posted("town_ink_garrick", NoticeKind.Fetch, "garrick", "Ink for the ledger", "Bring 2 old ink pots.", "Two pots, and black. The ledger will be entered by lamplight, and it will be entered in a steady hand.", "ink_pot:2", reward: "parchment:4", requires: "villager:garrick"),
            Posted("town_cloth_calla", NoticeKind.Fetch, "calla", "Cloth for the curtain", "Bring 4 cloth.", "Four lengths, and heavy enough to hush a room. The curtain will rise on time for once.", "cloth:4", reward: "pennant:2", requires: "villager:calla"),
            Posted("town_flowers_thessaly", NoticeKind.Fetch, "thessaly", "Pressed flowers for the class", "Bring 5 pressed flowers.", "Five, flat and bright. The class will name them by Friday, and one of them will insist the names are wrong.", "pressed_flower:5", reward: "lemonade:2", requires: "villager:thessaly"),
        ];
}
