namespace Markwardt.TownSim;

/// <summary>Notices that ask for something to be brought, carried, cooked or made.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<NoticeInfo> FetchNotices()
        =>
        [
            Posted("fetch_bread_rowan", NoticeKind.Fetch, "rowan", "Bread for the bench", "Bring 4 bread.", "Four loaves, and still warm. I will eat one on the bench and tell no one how much I enjoyed it.", "bread:4", reward: "plank:4"),
            Posted("fetch_honey_juniper", NoticeKind.Fetch, "juniper", "Honey for the glaze", "Bring 3 honey.", "Three jars! The glaze will shine like a pond at noon. I will save you the first slice.", "honey:3", reward: "berry_tart:2"),
            Posted("fetch_eggs_hazel", NoticeKind.Fetch, "hazel", "Eggs for the orphan hen", "Bring 6 eggs.", "Six, and every one the right shape. The orphan hen is going to be so smug about this.", "egg:6", reward: "egg:3"),
            Posted("fetch_coal_bram", NoticeKind.Fetch, "bram", "Coal for the forge", "Bring 10 coal.", "Ten. Good. The forge will not go hungry. Neither will you, if you are standing near it.", "coal:10", reward: "iron_bar:2"),
            Posted("fetch_wool_teasel", NoticeKind.Fetch, "teasel", "Wool for a winter coat", "Bring 4 wool.", "Four, and soft as a cloud. The coat will be wide in the shoulder and short in the sleeve, and everyone will love it.", "wool:4", reward: "cloth:3"),
            Posted("fetch_clay_rue", NoticeKind.Fetch, "rue", "Clay for a kiln load", "Bring 8 stone.", "Eight. They will be ground and slaked and fired into a bowl that will hold soup for a hundred years.", "stone:8", reward: "brick:4"),
            Posted("fetch_herbs_elowen", NoticeKind.Fetch, "elowen", "Herbs for the tea shelf", "Bring 5 wild mint.", "Five sprigs, still green. The shelf smells of a garden that has no end.", "mint_herb:5", reward: "mint_tea:2", requires: "season:spring"),
            Posted("fetch_fish_finn", NoticeKind.Fetch, "finn", "A fish for the hungry", "Bring 3 rainbow trout.", "Three, and silver. A neighbor with a cold will be warm by supper, and will not know who to thank.", "trout:3", reward: "bait:8"),
        ];

    private IEnumerable<NoticeInfo> DeliverNotices()
        =>
        [
            Posted("deliver_parcel_pell", NoticeKind.Deliver, "pell", "A parcel to be carried", "Carry a gift to a neighbor, once.", "Carried and delivered, and nothing dropped. I could kiss a satchel. I will, in private.", total: "gifts_carried:1", reward: "party_hat"),
            Posted("deliver_gifts_samira", NoticeKind.Deliver, "samira", "Three gifts of the season", "Carry gifts to neighbors, 3 times.", "Three, each into the right hands. The market has a good name, and you have helped keep it.", total: "gifts_carried:3", gold: 400, reward: "cloth:4"),
            Posted("deliver_jam_juniper", NoticeKind.Deliver, "juniper", "Jam for the table", "Bring 2 apple jam.", "Two jars, with the lids on straight. They will be on every plate by the evening.", "jam_apple:2", reward: "flour:6"),
            Posted("deliver_cheese_hilde", NoticeKind.Deliver, "hilde", "Cheese for the sickroom", "Bring 2 cheese.", "Two wheels, and soft in the middle. A bed with a bowl of this is only half a bed, and the other half is you.", "cheese:2", reward: "mushroom_soup:2"),
            Posted("deliver_ale_mags", NoticeKind.Deliver, "mags", "Ale for the dock", "Bring 3 ale.", "Three kegs' worth, in your pockets? You are a barge. The dock will drink to you at sunset.", "ale:3", reward: "rope:4"),
            Posted("deliver_bolt_teasel", NoticeKind.Deliver, "teasel", "A bolt for the parade", "Bring 5 cloth.", "Five lengths of it, and the color is perfect. The ribbon has been waiting for this.", "cloth:5", reward: "string_lights"),
        ];

    private IEnumerable<NoticeInfo> EscortNotices()
        =>
        [
            Posted("escort_stroll_wren", NoticeKind.Escort, "wren", "A walk with a neighbor", "Have a neighbor walk with you, once.", "You took a neighbor out and brought them back. Ash came along in spirit, and we all missed him.", total: "companions:1", reward: "party_hat"),
            Posted("escort_road_sable", NoticeKind.Escort, "sable", "Safe on the road", "Have a neighbor walk with you, 2 times.", "Two walks, and both of them whole. A road is only as safe as the person who goes first.", total: "companions:2", gold: 400, reward: "iron_bar:1"),
            Posted("escort_hill_orrin", NoticeKind.Escort, "orrin", "A visit to the hill", "Have a neighbor walk with you, 2 times.", "They came back with color in the cheeks and a rock in the pocket. You are a bad influence, and I am grateful.", total: "companions:2", reward: "coal:6"),
            Posted("escort_pond_finn", NoticeKind.Escort, "finn", "A quiet hour at the pond", "Have a neighbor walk with you, once.", "A neighbor got to sit and watch a float for an hour. I am told it was the best hour of their year.", total: "companions:1", reward: "bait:6"),
            Posted("escort_market_samira", NoticeKind.Escort, "samira", "A day among the stalls", "Have a neighbor walk with you, 3 times.", "Three days, three neighbors, and not one of them lost to a stall of ribbons. I am amazed.", total: "companions:3", gold: 450, reward: "cloth:3"),
        ];

    private IEnumerable<NoticeInfo> HuntNotices()
        =>
        [
            Posted("hunt_slimes_marigold", NoticeKind.Hunt, "marigold", "Slimes in the lower beds", "Fell 5 slimes.", "Five fewer, and the lower beds are quiet. The turnips thank you, in their own way, which is by growing.", total: "slain_slime:5", reward: "turnip_seeds:5"),
            Posted("hunt_bats_ione", NoticeKind.Hunt, "ione", "Bats at the telescope", "Fell 4 bats.", "Four, and the dome is clear. The sky is mine again, and the bats are somewhere less educational.", total: "slain_bat:4", reward: "star_shard"),
            Posted("hunt_boars_hazel", NoticeKind.Hunt, "hazel", "A boar at the henhouse", "Fell 2 boars.", "Two, and the hens are walking upright again. One of them has taken up a very sharp hobby.", total: "slain_boar:2", gold: 400, reward: "egg:6"),
            Posted("hunt_skeletons_cassius", NoticeKind.Hunt, "cassius", "Bones that will not rest", "Fell 3 skeletons.", "Three, and put to rest. I do not like the work, but I like the quiet it left. Take this, for the nerves.", total: "slain_skeleton:3", gold: 400, reward: "vigor_tonic"),
            Posted("hunt_crabs_dace", NoticeKind.Hunt, "dace", "Crabs in the nets", "Fell 5 crabs.", "Five, and the nets are free. I shall have crab for a week, and fish for the next, and I shall be unbearable.", total: "slain_crab:5", reward: "shell:3"),
            Posted("hunt_spiders_tobias", NoticeKind.Hunt, "tobias", "Spiders in the linen", "Fell 4 spiders.", "Four, and the linen is clean. I can wash my hands in peace and boil my water in a calm frame of mind.", total: "slain_spider:4", reward: "linen_wrap:2"),
            Posted("hunt_wisps_odile", NoticeKind.Hunt, "odile", "Wisps in the bottle room", "Fell 3 wisps.", "Three, and the dust is mine. A very small, very flickery service, and I shall have a brew of it by morning.", total: "slain_wisp:3", reward: "wisp_dust:3"),
        ];
}
