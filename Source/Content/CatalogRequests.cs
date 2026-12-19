namespace Markwardt.TownSim;

/// <summary>What the valley asks, reads and turns up beyond the first tables: more tallies, weekly bounties, notes in bottles, founders' pages, relics and curios.</summary>
internal sealed partial class Catalog
{
    private List<HuntInfo> MoreHunts()
        =>
        [
            new() { Enemy = "sporeling", Goal = 40, Gift = "topaz" },
            new() { Enemy = "spider", Goal = 30, Gift = "amethyst" },
            new() { Enemy = "mimic", Goal = 8, Gift = "gold_bar" },
            new() { Enemy = "golem", Goal = 6, Gift = "steel_bar" },
            new() { Enemy = "ember", Goal = 30, Gift = "ruby" },
            new() { Enemy = "shade", Goal = 20, Gift = "diamond" },
            new() { Enemy = "hawk", Goal = 20, Gift = "emerald" },
            new() { Enemy = "mosquito", Goal = 40, Gift = "honey" },
            new() { Enemy = "buccaneer", Goal = 20, Gift = "gold_bar" },
            new() { Enemy = "bog_croc", Goal = 15, Gift = "emerald" },
            new() { Enemy = "sea_serpent", Goal = 15, Gift = "pearl" },
            new() { Enemy = "raider", Goal = 15, Gift = "gold_bar" },
            new() { Enemy = "rime_wraith", Goal = 15, Gift = "diamond" },
        ];

    private List<BountyInfo> MoreBounties()
        =>
        [
            new() { Id = "harvests", Deed = "Bring in 80 harvests", Total = "harvest", Goal = 80, Gold = 1200 },
            new() { Id = "bumper", Deed = "Bring in 200 harvests", Total = "harvest", Goal = 200, Gold = 2800, Item = "gold_bar", Count = 1 },
            new() { Id = "sowing", Deed = "Sow 100 seeds", Total = "planted", Goal = 100, Gold = 1000 },
            new() { Id = "foragers", Deed = "Gather 30 wild finds", Total = "forage", Goal = 30, Gold = 1000 },
            new() { Id = "brambles", Deed = "Pick 40 blackberries", Total = "berries", Goal = 40, Gold = 900 },
            new() { Id = "scythe", Deed = "Cut 50 tufts of grass", Total = "mown", Goal = 50, Gold = 800 },
            new() { Id = "orchard", Deed = "Pick 50 pieces of fruit", Total = "fruit", Goal = 50, Gold = 1300 },
            new() { Id = "stall", Deed = "Sell 30 goods from the farm stand", Total = "stand_sales", Goal = 30, Gold = 1100 },
            new() { Id = "market", Deed = "Sell 150 goods", Total = "sold", Goal = 150, Gold = 1600 },
            new() { Id = "purse", Deed = "Take 8000g in sales", Total = "takings", Goal = 8000, Gold = 2000 },
            new() { Id = "ovens", Deed = "Cook 40 servings", Total = "meals", Goal = 40, Gold = 1200 },
            new() { Id = "stills", Deed = "Brew 6 draughts", Total = "brewed", Goal = 6, Gold = 1400 },
            new() { Id = "looms", Deed = "Weave 20 bolts of cloth", Total = "woven", Goal = 20, Gold = 1300 },
            new() { Id = "kiln", Deed = "Fire 20 pots, tea sets or tiles", Total = "fired", Goal = 20, Gold = 1300 },
            new() { Id = "dyers", Deed = "Dye 10 pieces of cloth", Total = "dyed", Goal = 10, Gold = 1200 },
            new() { Id = "parcels", Deed = "Send 8 parcels by post", Total = "parcels", Goal = 8, Gold = 900 },
            new() { Id = "baths", Deed = "Take 5 soaks in the bathhouse", Total = "soaks", Goal = 5, Gold = 900 },
            new() { Id = "kites", Deed = "Fly a kite on 4 days", Total = "kites", Goal = 4, Gold = 800 },
            new() { Id = "wishes", Deed = "Make 4 wishes", Total = "wishes", Goal = 4, Gold = 800 },
            new() { Id = "embers", Deed = "Roast 12 treats over a fire", Total = "roasts", Goal = 12, Gold = 900 },
            new() { Id = "nets", Deed = "Net 25 bugs", Total = "bugs", Goal = 25, Gold = 1000 },
            new() { Id = "geodes", Deed = "Crack open 10 geodes", Total = "geodes", Goal = 10, Gold = 1300 },
            new() { Id = "urns", Deed = "Break 12 urns", Total = "urns", Goal = 12, Gold = 1000 },
            new() { Id = "panners", Deed = "Pan 20 shoals", Total = "panned", Goal = 20, Gold = 1100 },
            new() { Id = "treasures", Deed = "Fish up 3 treasures", Total = "treasures", Goal = 3, Gold = 1500 },
            new() { Id = "floors", Deed = "Clear 4 floors of monsters", Total = "cleared_floors", Goal = 4, Gold = 1800 },
            new() { Id = "enchanters", Deed = "Set 2 enchantments", Total = "enchants", Goal = 2, Gold = 1500 },
            new() { Id = "pearls", Deed = "Bring up 8 pearls", Total = "pearls", Goal = 8, Gold = 1500 },
            new() { Id = "shoals", Deed = "Land 30 fish", Total = "fish", Goal = 30, Gold = 1100 },
            new() { Id = "haul", Deed = "Land 70 fish", Total = "fish", Goal = 70, Gold = 2400, Item = "pearl", Count = 1 },
            new() { Id = "sardines", Deed = "Land 15 sardines", Total = "caught_sardine", Goal = 15, Gold = 900 },
            new() { Id = "cutlass", Deed = "Land 6 cutlass fish", Total = "caught_cutlass_fish", Goal = 6, Gold = 1500 },
            new() { Id = "gar", Deed = "Land 5 armored gar", Total = "caught_armored_gar", Goal = 5, Gold = 1600 },
            new() { Id = "magma_eels", Deed = "Land 4 magma eels", Total = "caught_magma_eel", Goal = 4, Gold = 1900 },
            new() { Id = "rime_cod", Deed = "Land 6 rime cod", Total = "caught_rime_cod", Goal = 6, Gold = 1700 },
            new() { Id = "loaches", Deed = "Land 12 steam loaches", Total = "caught_steam_loach", Goal = 12, Gold = 1000 },
            new() { Id = "clowns", Deed = "Land 12 clownfish", Total = "caught_clownfish", Goal = 12, Gold = 1000 },
            new() { Id = "monsters", Deed = "Defeat 80 monsters", Total = "slain", Goal = 80, Gold = 1500 },
            new() { Id = "rout", Deed = "Defeat 200 monsters", Total = "slain", Goal = 200, Gold = 3200, Item = "diamond", Count = 1 },
            new() { Id = "slimes", Deed = "Slay 30 slimes", Total = "slain_slime", Goal = 30, Gold = 1000 },
            new() { Id = "skeletons", Deed = "Slay 15 skeletons", Total = "slain_skeleton", Goal = 15, Gold = 1200 },
            new() { Id = "bats", Deed = "Slay 25 cave bats", Total = "slain_bat", Goal = 25, Gold = 1100 },
            new() { Id = "boars", Deed = "Slay 12 wild boars", Total = "slain_boar", Goal = 12, Gold = 1000 },
            new() { Id = "scorpions", Deed = "Slay 12 scorpions", Total = "slain_scorpion", Goal = 12, Gold = 1300 },
            new() { Id = "wolves", Deed = "Slay 10 frost wolves", Total = "slain_frost_wolf", Goal = 10, Gold = 1500 },
            new() { Id = "mummies", Deed = "Slay 10 barrow mummies", Total = "slain_mummy", Goal = 10, Gold = 1500 },
            new() { Id = "jellies", Deed = "Slay 12 jellyfish", Total = "slain_jellyfish", Goal = 12, Gold = 1400 },
            new() { Id = "beetles", Deed = "Slay 15 cog beetles", Total = "slain_cog_beetle", Goal = 15, Gold = 1500 },
            new() { Id = "magma_slimes", Deed = "Slay 15 magma slimes", Total = "slain_magma_slime", Goal = 15, Gold = 1400 },
            new() { Id = "drowned", Deed = "Lay 10 drowned sailors to rest", Total = "slain_drowned", Goal = 10, Gold = 1500 },
            new() { Id = "gustlings", Deed = "Slay 12 gustlings", Total = "slain_gustling", Goal = 12, Gold = 1500 },
            new() { Id = "petrels", Deed = "Slay 15 storm petrels", Total = "slain_petrel", Goal = 15, Gold = 1300 },
            new() { Id = "monkeys", Deed = "Slay 10 cheeky monkeys", Total = "slain_monkey", Goal = 10, Gold = 1200 },
            new() { Id = "toads", Deed = "Slay 12 bog toads", Total = "slain_toad", Goal = 12, Gold = 1100 },
        ];

    private List<BottleInfo> MoreBottles()
        =>
        [
            new() { Text = "My boat has a name and a leak. I have given the leak a name too. It is winning.", Gift = "driftwood", Count = 3 },
            new() { Text = "To the one who finds this: I counted the stars from the deck and lost count in the same place twice. Perhaps that is how many there are." },
            new() { Text = "A gull has stood on my mast for three days and will not say what it wants. I have started leaving it things. Today it took a button." },
            new() { Text = "I send this with a pinch of salt, which is not a figure of speech. The sea gave me too much. Take some.", Gift = "sea_salt", Count = 2 },
            new() { Text = "Two kinds of people read bottles: those who wonder who wrote it, and those who wonder what is under the wax. Look under the wax, friend.", Gift = "shell", Count = 3 },
            new() { Text = "The widow in the third cottage bakes a loaf for the storm and a loaf for the calm, and sets the calm loaf out first. It has always worked out.", Gift = "bread", Count = 2 },
            new() { Text = "If a fiddle plays itself in the reeds at dusk, that is only the wind and a heron. Probably. I have been sitting very still." },
            new() { Text = "I trained a crab to carry notes and it carried this one straight into the sea. I am not sure which of us is the fool, but I know who is wet." },
            new() { Text = "The mushrooms by the old mill are safe. The ones next to them are not. They look the same. I am writing this from a chair, being looked after.", Gift = "wild_mushroom", Count = 2 },
            new() { Text = "Rain on the roof is the one sound I never tire of, and I have tried the others. I hope there is rain where you are." },
            new() { Text = "I planted a row of onions so straight the crows took it for a road. They have not stopped walking it since.", Gift = "onion_seeds", Count = 4 },
            new() { Text = "A clock in my kitchen has said ten past three for six years. We are very punctual about ten past three." },
            new() { Text = "I let a seed fall off the cart on the way into the valley, which I am told is bad luck. A pumpkin came up in the road the size of a bed. I call that fair.", Gift = "pumpkin_seeds", Count = 2 },
            new() { Text = "If the net comes up empty, do not curse the water. Say thank you and pay it back with a little bait. The next cast is kinder.", Gift = "bait", Count = 6 },
            new() { Text = "Someone has been leaving a lantern lit in the old ruins every full moon. I asked at every door. Everyone says it was somebody else." },
            new() { Text = "The tailor altered my coat and I came out the better for it, which is rare for a tailor and rarer for me. Mind the pins.", Gift = "wool" },
            new() { Text = "I am told the valley turns on a pivot every winter and faces the other way by spring. I have not noticed, but I have mostly been indoors." },
            new() { Text = "The third plank from the end of the long dock is loose, and kind. Step on it twice if you are being followed by a goose." },
            new() { Text = "My daughter drew a fish on the paper and would not let me send it until I said it was a good fish. It is. It has legs.", Gift = "sunfish" },
            new() { Text = "Every spring the bees come back to the same hive, and every spring I forget where I put it. They are more reliable than I am.", Gift = "honey", Count = 2 },
            new() { Text = "A traveler once told me the whole sea is one long letter and we are all reading it in pieces. I told him the postage must be enormous." },
            new() { Text = "If you found this in a pool, the tide was kind to us both. If you found it in a net, I apologize for the net." },
            new() { Text = "I have been teaching myself to whistle against the wind. It does not whistle back, but it has begun to listen." },
            new() { Text = "They say a message in a bottle goes where it is needed. I needed to say thank you to somebody, and now it is you.", Gift = "sea_glass", Count = 2 },
        ];

    private List<string> MorePages()
        =>
        [
            "We have a mill at last, built from what the flood left. It turns the wrong way on Tuesdays. We have decided that Tuesdays are for rest.",
            "The goat has been elected to something. Nobody will say what. She attended the meeting, ate the minutes, and the vote was unanimous.",
            "A fiddler came down the south road with two songs and a bad cough. He has stayed the season. The second song is improving, and so is the cough.",
            "We brought the brass pipe up a little way to look at it. It hummed back. We set it down more carefully than we had picked it up.",
            "The children found where the rainbow ends and came home with muddy knees and a story. The story is better than gold would have been, and we have said so loudly.",
            "Ness says the stars over the east ridge are in the wrong order and she would like a word with whoever arranged them. She has begun to keep a list of complaints.",
            "A second harvest, and a larger one. We ate in the open at a long table made of three short ones. Nobody sat in the middle, which is where the goat was.",
            "The ruins were quiet tonight. The lanterns we left by the gate had been tidied and set back in a row. We have not asked.",
        ];

    private List<(string Id, string Name, int Price)> MoreRelics()
        =>
        [
            ("flint_arrowhead", "Flint Arrowhead", 80),
            ("bone_comb", "Bone Comb", 90),
            ("pewter_cup", "Pewter Cup", 130),
            ("bronze_mirror", "Bronze Mirror", 190),
            ("stone_spindle", "Stone Spindle", 70),
            ("mosaic_tile", "Mosaic Tile", 140),
            ("clay_lamp", "Clay Oil Lamp", 150),
            ("signet_seal", "Signet Seal", 210),
            ("ink_pot", "Old Ink Pot", 110),
            ("amber_fly", "Amber Fly", 240),
            ("loom_weight", "Loom Weight", 60),
            ("bronze_bell", "Bronze Bell", 170),
            ("game_piece", "Carved Game Piece", 100),
            ("votive_hare", "Votive Hare", 160),
        ];

    private List<(string Id, string Name, int Price)> MoreCurios()
        =>
        [
            ("aether_prism", "Aether Prism", 340),
            ("brass_butterfly", "Clockwork Butterfly", 300),
            ("memory_spool", "Aurel Memory Spool", 260),
            ("orrery_cog", "Orrery Cog", 220),
            ("lamp_lens", "Lantern Lens", 200),
            ("chime_bar", "Resonant Chime Bar", 240),
        ];
}
