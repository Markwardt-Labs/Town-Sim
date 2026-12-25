namespace Markwardt.TownSim;

/// <summary>Notices that ask for a dish, a find, a quarrel settled, a lesson, a set or a festival craft.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<NoticeInfo> CookNotices()
        =>
        [
            Posted("cook_stew_juniper", NoticeKind.Cook, "juniper", "A stew for the shift", "Bring 2 fish stew.", "Two bowls, and a good depth in each. The night shift will eat like kings, and I will say it was my recipe.", "fish_stew:2", reward: "flour:6"),
            Posted("cook_pie_hilde", NoticeKind.Cook, "hilde", "A pie for the sick", "Bring 1 pumpkin pie.", "A whole pie, and not a crumb missing. The sickroom will smell of autumn, and the patient will get well to eat the rest.", "pumpkin_pie:1", reward: "health_potion"),
            Posted("cook_soup_yarrow", NoticeKind.Cook, "yarrow", "Soup for the bathhouse", "Bring 3 mushroom soup.", "Three bowls. The steam does the rest. A soak with soup is a very quiet kind of holiday.", "mushroom_soup:3", reward: "propolis_salve:1"),
            Posted("cook_tea_elowen", NoticeKind.Cook, "elowen", "Tea for the circle", "Bring 2 mint tea.", "Two cups, hot, and sweetened with nothing at all. We shall drink to the quiet.", "mint_tea:2", reward: "mint_herb:6"),
            Posted("cook_salad_marigold", NoticeKind.Cook, "marigold", "A salad for the pickers", "Bring 3 spring salad.", "Three plates of green. The pickers shall have something to eat that does not need explaining.", "salad:3", reward: "turnip_seeds:6"),
            Posted("cook_muffins_lark", NoticeKind.Cook, "lark", "Muffins for the rehearsal", "Bring 4 blueberry muffins.", "Four, and warm. The chorus will sing flat, but they will sing it fed.", "blueberry_muffin:4", reward: "tuning_fork"),
            Posted("cook_chowder_mags", NoticeKind.Cook, "mags", "Chowder for the tide", "Bring 2 chowder.", "Two bowls, and still steaming. That is a decent bit of sea in a bowl.", "chowder:2", reward: "rope:5"),
            Posted("cook_cheesecake_cassius", NoticeKind.Cook, "cassius", "A cake for a birthday", "Bring 1 cheesecake.", "A cheesecake, and a good one. The birthday person shall never know it was ordered, and I shall tell them anyway.", "cheesecake:1", gold: 400, reward: "party_hat"),
        ];

    private IEnumerable<NoticeInfo> FindNotices()
        =>
        [
            Posted("find_spoon_juniper", NoticeKind.Find, "juniper", "A spoon lost near the stream", "Find a bent spoon, last seen near the stream.", "That is the one! A dented, honest thing, and it has stirred my life away. It is going back in the drawer.", "bent_spoon:1", reward: "berry_tart:1"),
            Posted("find_key_cassius", NoticeKind.Find, "cassius", "A key from the ruins", "Find a rusty key, as old as the ruins gate.", "A key, and rusty, and very likely to open nothing. I am delighted. I shall hang it on the wall with a card.", "rusty_key:1", reward: "star_shard"),
            Posted("find_feather_wren", NoticeKind.Find, "wren", "A feather from the high branch", "Find a feather, from the forest edge.", "It is blue, and it is beautiful, and I think it is Ash's. He has been very grumpy about the hat.", "feather:2", reward: "party_hat"),
            Posted("find_glass_mags", NoticeKind.Find, "mags", "Sea glass from the shore", "Find 3 sea glass, washed up on the shore.", "Three smooth bits of green. The sea keeps the best of what it takes, and it sends it back in pieces.", "sea_glass:3", reward: "shell:4"),
            Posted("find_clover_teasel", NoticeKind.Find, "teasel", "A clover with four", "Find a four leaf clover, in the meadow.", "A clover with four! I shall sew it into the hem of a very important hat.", "four_leaf_clover:1", gold: 400, reward: "cloth:3"),
            Posted("find_amber_ione", NoticeKind.Find, "ione", "Amber from the cloud rim", "Find 1 cloud amber, up where the air is thin.", "A little sun, caught in a stone. I shall hold it to the lamp tonight, and see what it remembers.", "cloud_amber:1", gold: 500, reward: "star_shard"),
            Posted("find_driftwood_halvard", NoticeKind.Find, "halvard", "Driftwood for the lamp", "Find 4 driftwood, along the water.", "Four lengths, bleached and dry. They will burn blue, and the lamp tower will smell like a good dream.", "driftwood:4", reward: "lamp_oil:3"),
        ];

    private IEnumerable<NoticeInfo> SettleNotices()
        =>
        [
            Posted("settle_fence_hazel", NoticeKind.Settle, "hazel", "A fence and a feud", "Settle a quarrel between neighbors, once.", "The fence stands, the neighbors speak, and nobody has mentioned the hens. A great peace has come over the lane.", total: "mediations:1", reward: "egg:4"),
            Posted("settle_boats_dace", NoticeKind.Settle, "dace", "Whose boat is whose", "Settle a quarrel between neighbors, once.", "Both are right, and both have shaken hands. I will never understand how it was done, and I will never ask.", total: "mediations:1", reward: "bait:8"),
            Posted("settle_song_lark", NoticeKind.Settle, "lark", "Two verses, one song", "Settle a quarrel between neighbors, 2 times.", "Two quarrels, and both sung to a close. I shall write a verse for the peacemaker, and it will rhyme, nearly.", total: "mediations:2", gold: 400, reward: "tuning_fork"),
            Posted("settle_recipe_pyra", NoticeKind.Settle, "pyra", "A recipe, claimed twice", "Settle a quarrel between neighbors, once.", "Half the pie to each, and the recipe to both. A very sweet settlement, and a very large pie.", total: "mediations:1", reward: "pumpkin_pie:1"),
            Posted("settle_noise_hilde", NoticeKind.Settle, "hilde", "Noise on the quiet lane", "Settle a quarrel between neighbors, 2 times.", "Two quarrels quieted, and the lane has a hush on it. I could nap on the road.", total: "mediations:2", gold: 400, reward: "propolis_salve:2"),
        ];

    private IEnumerable<NoticeInfo> TeachNotices()
        =>
        [
            Posted("teach_basics_rowan", NoticeKind.Teach, "rowan", "Know the shop floor", "Learn from neighbors, 3 lessons.", "Three lessons, and your hands look better for it. A person who has been taught is a person who can teach in their turn.", total: "lessons:3", reward: "plank:5"),
            Posted("teach_pace_ansel", NoticeKind.Teach, "ansel", "Measure the pace", "Learn from neighbors, 4 lessons.", "Four lessons, and the pace is steady. The valley is a little better mapped than it was, and a little better known.", total: "lessons:4", gold: 400, reward: "rope:3"),
            Posted("teach_kind_brisa", NoticeKind.Teach, "brisa", "A hand for the neighbors", "Ask neighbors if they need a hand, 3 times.", "Three kindnesses, asked for and done. A trapper can be fond of a person for less.", total: "kindnesses:3", reward: "pine_nut:4"),
            Posted("teach_help_tobias", NoticeKind.Teach, "tobias", "Lend a hand, learn a trade", "Ask neighbors if they need a hand, 4 times.", "Four, and every one a lesson. There is no better school than somebody else's chore.", total: "kindnesses:4", gold: 400, reward: "linen_wrap:3"),
            Posted("teach_study_cassius", NoticeKind.Teach, "cassius", "Study something new", "Study an invention at the workshop, once.", "A study done, and a page filled. The first step of every machine is somebody admitting they do not understand it.", total: "studies:1", reward: "star_shard"),
        ];

    private IEnumerable<NoticeInfo> CollectNotices()
        =>
        [
            Posted("collect_jams_juniper", NoticeKind.Collect, "juniper", "Jams for a jam table", "Bring 1 apple jam, 1 cherry jam and 1 peach jam.", "Three jars, three colors. The table is a stained glass window, and it is delicious.", "jam_apple:1 jam_cherry:1 jam_peach:1", gold: 400, reward: "flour:8"),
            Posted("collect_gems_cassius", NoticeKind.Collect, "cassius", "Gems for the display", "Bring 1 amethyst, 1 topaz and 1 emerald.", "Three stones, and each a different green, or purple, or yellow. The cabinet has never looked so well.", "amethyst:1 topaz:1 emerald:1", gold: 500, reward: "star_shard"),
            Posted("collect_fish_finn", NoticeKind.Collect, "finn", "Four fish for the board", "Bring 1 carp, 1 bass, 1 perch and 1 pike.", "Four, and each on its own slate. The chart is full and the pond is poorer, and I am a happier man.", "carp:1 bass:1 perch:1 pike:1", gold: 400, reward: "bait:10"),
            Posted("collect_bars_bram", NoticeKind.Collect, "bram", "A bar of each", "Bring 1 copper bar, 1 iron bar and 1 gold bar.", "A bar of each. They shall sit in a row on the shelf and I shall look at them, and I shall say nothing.", "copper_bar:1 iron_bar:1 gold_bar:1", gold: 500, reward: "steel_bar:1"),
            Posted("collect_teas_elowen", NoticeKind.Collect, "elowen", "A tray of teas", "Bring 1 mint tea, 1 green tea and 1 spruce tea.", "Three cups, three leaves, one kettle. The tray is a small map of a very good afternoon.", "mint_tea:1 green_tea:1 spruce_tea:1", gold: 400, reward: "mint_herb:6"),
            Posted("collect_wines_mags", NoticeKind.Collect, "mags", "A rack of wines", "Bring 1 apple wine, 1 grape wine and 1 blueberry wine.", "Three bottles, three years, one shelf. The rack is a pleasure to look at, and a trial to resist.", "wine_apple:1 wine_grape:1 wine_blueberry:1", gold: 450, reward: "rope:4"),
            Posted("collect_greens_hazel", NoticeKind.Collect, "hazel", "Greens for the hens", "Bring 2 kale, 2 lettuce and 2 spinach.", "Six leaves, three kinds, and not one bitten. The hens have never been so well fed, and so superior.", "kale:2 lettuce:2 spinach:2", reward: "egg:6"),
        ];

    private IEnumerable<NoticeInfo> CraftNotices()
        =>
        [
            Posted("craft_lights_halvard", NoticeKind.Craft, "halvard", "Lights for Lantern Night", "Bring 2 string lights.", "Two strings, and they will be hung on the plaza. A night with a light in it is a night we will remember.", "string_lights:2", gold: 400, reward: "lamp_oil:3"),
            Posted("craft_crowns_teasel", NoticeKind.Craft, "teasel", "Crowns for the Blossom Dance", "Bring 3 flower crowns.", "Three crowns, and not a petal out of place. The dance has its hats.", "flower_crown:3", gold: 400, reward: "cloth:4"),
            Posted("craft_hats_lark", NoticeKind.Craft, "lark", "Hats for the ribbon parade", "Bring 3 party hats.", "Three hats, three cheers, and one very tall feather. The parade will be a little taller for it.", "party_hat:3", gold: 400, reward: "tuning_fork"),
            Posted("craft_scarecrow_yarrow", NoticeKind.Craft, "yarrow", "A scarecrow for the contest", "Bring 1 scarecrow.", "One scarecrow, and dressed. The contest will be a good one, and the crows will be taking notes.", "scarecrow:1", gold: 350, reward: "straw_hat"),
            Posted("craft_lamps_tamsin", NoticeKind.Craft, "tamsin", "Lamps for the market", "Bring 2 lantern pendants.", "Two pendants, and both of them lit. The market will glow like a very small town on a very large hill.", "lantern_pendant:2", gold: 450, reward: "gear_gourd:1"),
            Posted("craft_pie_juniper", NoticeKind.Craft, "juniper", "Pies for the Starlight Feast", "Bring 3 pumpkin pies.", "Three pies, and they smell like the end of the year. The long table will be a sight.", "pumpkin_pie:3", gold: 450, reward: "cheesecake:1", requires: "season:winter"),
            Posted("craft_stand_rowan", NoticeKind.Craft, "rowan", "Stands for the Lamp Market", "Bring 6 planks and 2 rope.", "Six planks, two ropes. The stands will lean, in the right direction, and the lamps will lean with them.", "plank:6 rope:2", reward: "beam:2"),
            Posted("craft_sled_finn", NoticeKind.Craft, "finn", "A sled for the Snow Games", "Bring 4 planks and 4 iron bars.", "A sled, in parts. I shall put it together and fall off it with great dignity.", "plank:4 iron_bar:4", gold: 450, reward: "hot_cocoa:2", requires: "season:winter"),
        ];
}
