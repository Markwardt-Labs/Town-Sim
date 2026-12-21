namespace Markwardt.TownSim;

/// <summary>What the villagers say of one another and of the players, as it goes round.</summary>
internal sealed partial class Catalog
{
    private GossipInfo Tale(string id, GossipKind kind, string title, string tellers, string about, string needs, string first, string second, string third, bool players = false, string greeting = "", int warmth = 0, int stir = 0, ClearInfo? clear = null, int lasts = 14, bool happening = false)
        => new()
        {
            Id = id,
            Kind = kind,
            Title = title,
            Tellers = Words(tellers),
            About = Words(about),
            Needs = Words(needs),
            Variants = [first, second, third],
            Players = players,
            Greeting = greeting.Length == 0 ? null : greeting,
            Warmth = warmth,
            Stir = stir,
            Clear = clear,
            Lasts = lasts,
            Event = happening,
        };

    private List<GossipInfo> FolkGossip()
        =>
        [
            .. DeedGossip(),
            .. NewsGossip(),
            .. SecretGossip(),
            .. MomentGossip(),
            .. DerivedGossip(),
        ];

    private List<GossipInfo> DeedGossip()
        =>
        [
            Tale("deed_beast", GossipKind.Deed, "You faced down a great beast", "sable isolde mags", "", "total:bosses:1",
                "They say you faced down the great beast in the deep and walked out again.", "They say you carried the beast's tooth out in your pocket, and it was still warm.", "They say the beast was the size of the tavern and you did it with a wooden spoon.",
                players: true, greeting: "Is it true what they say, that you faced the great beast down in the deep?", lasts: 21),
            Tale("deed_books", GossipKind.Deed, "You are finding the old library books", "cassius ansel", "", "total:books:3",
                "Somebody is bringing the lost books home to the library, a few at a time.", "Somebody has the whole old library under their coat, and will not say where they found it.", "They say the books are walking home by themselves now, with you at the end of the leash.",
                players: true, greeting: "Cassius has been humming ever since the library shelves started filling. I think we have you to thank.", warmth: 1, lasts: 21),
            Tale("deed_festivals", GossipKind.Deed, "You turn up at every festival", "juniper lark teasel", "", "total:festivals:2",
                "The new farmer shows up at every festival and stays to the last song.", "The new farmer has not missed a festival yet, and has danced with half the valley.", "They say the festivals will not start now until the new farmer arrives.",
                players: true, greeting: "There you are! The festivals would not be the same without you, I hear.", lasts: 21),
            Tale("deed_kindness", GossipKind.Deed, "You do good turns for neighbors", "marigold hazel elowen", "", "total:kindnesses:3",
                "The farmer does good turns for neighbors, and asks nothing back.", "The farmer has a standing arrangement with half the valley, and cheats nobody.", "They say the farmer fixed the well, the fence and a broken heart in a single afternoon.",
                players: true, greeting: "They say you are a person who does good turns. The valley needs more of those.", warmth: 1, lasts: 21),
            Tale("deed_wreaths", GossipKind.Deed, "You crown neighbors with flower wreaths", "teasel lark linden", "", "total:wreaths:2",
                "Somebody has been setting flower wreaths on the neighbors' heads.", "Somebody has been crowning the whole valley, one wreath at a time.", "They say you have crowned a mayor, a goose and the tavern cat.",
                players: true, greeting: "I hear you hand out flower wreaths like a spring fairy. Not that I am hinting.", lasts: 21),
            Tale("deed_umbrella", GossipKind.Deed, "You share your umbrella", "rowan tamsin pell", "", "total:shared_umbrellas:2",
                "Somebody held an umbrella over a neighbor caught out in the rain.", "Somebody walked three neighbors home under one umbrella, in a storm.", "They say you carry a spare umbrella in each boot, for those who forget.",
                players: true, greeting: "I heard you share your umbrella in the rain. I would have, but I forgot mine.", warmth: 1, lasts: 21),
            Tale("deed_stories", GossipKind.Deed, "You know the neighbors' stories", "cassius lark ione", "", "total:arcs_told:1",
                "The farmer knows one of the neighbors' whole stories, the long version.", "The farmer knows everybody's whole story, and does not tell a word of it.", "They say the farmer wrote it all down and plans to sell it at the market.",
                players: true, greeting: "They say you know how some of us came to be here. That is a trust, you know.", warmth: 1, lasts: 28),
            Tale("deed_docks", GossipKind.Deed, "You sail to the far islands", "dace halvard samira", "", "total:docks:1",
                "The farmer has been out to the far islands, and came back with a tan.", "The farmer has been round all the islands, and has the maps to prove it.", "They say the farmer has a ship of gold, and a sea monster for a pet.",
                players: true, greeting: "You have been sailing, I hear. Bring me something back from the islands, if you can.", lasts: 21),
            Tale("deed_outposts", GossipKind.Deed, "You put up a camp on a far island", "mags isolde samira", "", "total:outposts:1",
                "The farmer has put up a camp on one of the far islands.", "The farmer has put up a whole town on an island, and will not let anyone else in.", "They say the farmer is a king on an island, and wears a crown of shells.",
                players: true, greeting: "A camp on a far island! You do things properly, you do.", lasts: 21),
            Tale("deed_mediator", GossipKind.Deed, "You settled a quarrel", "juniper yarrow hilde", "", "total:mediations:1",
                "The farmer settled a quarrel between two neighbors, and both walked away calmer.", "The farmer settled the quarrel so well that both of them are still arguing about who won.", "They say the farmer made peace between two rivers, and a mountain.",
                players: true, greeting: "People are saying you have a fair hand with a quarrel. I have been rehearsing mine.", warmth: 1, lasts: 28),
            Tale("deed_sides", GossipKind.Deed, "You took a side in a quarrel", "mags isolde ottoline", "", "total:sides_taken:1",
                "The farmer took a side in somebody's quarrel, and meant it.", "The farmer took a side in somebody's quarrel and is not speaking to the other side.", "They say the farmer has chosen favorites, and written them in a book.",
                players: true, greeting: "I heard you took a side in a quarrel. Everybody has an opinion about that.", warmth: -1, lasts: 21,
                clear: new ClearInfo("juniper", "bread", 2, "A pair of warm loaves, and a word from me to the others that you were fair about it. They will come round.")),
            Tale("deed_hosting", GossipKind.Deed, "You set a table for two friends", "juniper lark pyra", "", "total:meals_hosted:1",
                "The farmer laid a meal for two neighbors, and the two of them have not stopped smiling.", "The farmer laid a feast for two neighbors, and the whole street smelled of it.", "They say the farmer fed the whole valley from one pot and a wooden ladle.",
                players: true, greeting: "I heard you laid a meal for two friends of mine. That is the best kind of host.", warmth: 1, lasts: 21),
            Tale("deed_post", GossipKind.Deed, "You carry gifts between neighbors", "pell samira mags", "", "total:gifts_carried:2",
                "The farmer has been carrying gifts between the neighbors, which is Pell's job.", "The farmer has taken over the post, and Pell is thinking of taking up knitting.", "They say Pell has been replaced by a goose, and the goose is faster.",
                players: true, greeting: "Pell says you are cutting in on the post. I think it is rather sweet.", lasts: 21),
            Tale("deed_occasions", GossipKind.Deed, "You turn up when something is going on", "lark juniper isolde", "", "total:occasions:2",
                "The farmer turns up wherever something is happening, and always on time.", "The farmer turns up wherever something is happening, and sometimes before it happens.", "They say the farmer carries a map of every happening and a stopwatch.",
                players: true, greeting: "You always turn up on time for things. How do you do it? Do you keep a timetable?", lasts: 21),
            Tale("deed_rumors", GossipKind.Deed, "You are good at setting rumors straight", "ione cassius ansel", "", "total:rumors_cleared:1",
                "The farmer set a false rumor straight, quietly and with a loaf.", "The farmer set three false rumors straight, and started a fourth to cover it.", "They say the farmer is the end of all gossip, and the gossips are sulking.",
                players: true, greeting: "I heard you put a false rumor straight. I thought nobody did that anymore.", warmth: 1, lasts: 21),
            Tale("deed_muddy", GossipKind.Deed, "They say you trample the plaza flowers", "rowan marigold hazel", "", "total:slain:25",
                "Somebody says the new farmer tramples the plaza flowers on the way to the mine.", "Somebody says the new farmer has trampled every bed on the plaza, and enjoyed it.", "They say you kicked over a flower cart on purpose, and laughed.",
                players: true, greeting: "There were some words about the plaza flowers. I am sure it was a mistake. Was it?", warmth: -1, lasts: 21,
                clear: new ClearInfo("marigold", "daffodil", 2, "Daffodils for the plaza bed! Folk will see you replanting it, and that will settle the matter.")),
            Tale("deed_hard", GossipKind.Deed, "They say you drive a hard bargain", "marigold samira mags", "", "total:sold:300",
                "Somebody says the farmer drives a hard bargain at the market.", "Somebody says the farmer will not be argued below the list price, ever.", "They say the farmer once sold the same turnip three times, to the same buyer.",
                players: true, greeting: "I hear you drive a hard bargain. That is a compliment and a warning in the same breath.", warmth: -1, lasts: 21,
                clear: new ClearInfo("samira", "honey", 2, "A gift of honey to the caravan, with your compliments. Nobody calls that hard. I will say as much, loudly.")),
        ];

    private List<GossipInfo> NewsGossip()
        =>
        [
            Tale("news_star", GossipKind.News, "A falling star was seen near the pond", "ione halvard finn", "", "",
                "A bright star fell near the pond last night, and was gone before anyone could wish on it.", "A star fell into the pond last night, and the fish have been glowing ever since.", "A dragon fell into the pond last night. They say it is sleeping under the lily pads."),
            Tale("news_merchant", GossipKind.News, "The traveling merchant has something rare", "samira ottoline pell", "", "",
                "The traveling merchant has something rare in the cart this week.", "The traveling merchant has a diamond the size of a pumpkin, and nobody can afford it.", "The traveling merchant has a talking parrot that can quote prices in six languages."),
            Tale("news_ruins", GossipKind.News, "Lights were seen in the ruins", "cassius ansel sable", "", "area:ruins",
                "Lights were seen in the ruins at night, low and steady.", "Lights were seen in the ruins at night, and they walked from room to room.", "The ruins are haunted by a brass ghost that hums, they say, in the dark."),
            Tale("news_stew", GossipKind.News, "The tavern has a new stew", "juniper lark mags", "", "project:tavern",
                "Juniper has a new stew simmering, and has told nobody what is in it.", "Juniper has a stew with a secret ingredient, and the whole valley is trying to guess.", "Juniper has a stew so good that a customer wept and wrote a poem."),
            Tale("news_river", GossipKind.News, "The river is running high", "dace finn ivar", "", "",
                "The river is running high this week, and the ferry is working double.", "The river is running so high the ferry is rowing over the fence.", "The river is leaving its bed, and Dace is sleeping in the boat to keep it company."),
            Tale("news_lamp", GossipKind.News, "A strange light was seen far out at sea", "halvard dace pell", "", "",
                "A strange light was seen far out at sea, steady, then gone.", "A strange light was seen at sea, and the keeper saw it answer his own lamp.", "A ghost ship has been seen out at sea, with its lantern lit and nobody aboard."),
            Tale("news_wolves", GossipKind.News, "Wolves were heard in the hills", "sable brisa orrin", "", "season:winter",
                "Wolves were heard in the hills above the forest this week.", "Wolves were heard in the hills, and tracks as wide as a dinner plate.", "A pack of wolves is coming down to take over the tavern, I hear."),
            Tale("news_frost", GossipKind.News, "An early frost is coming", "linden marigold hilde", "", "season:fall",
                "They say an early frost is coming, so cover the tender things.", "They say a frost is coming that will freeze the pond solid in a night.", "They say the frost will take every crop in the valley, and the hats too."),
            Tale("news_pumpkin", GossipKind.News, "A giant pumpkin is growing somewhere", "hazel marigold lark", "", "season:fall",
                "Somebody is growing a very large pumpkin, and keeping the place secret.", "Somebody is growing a pumpkin so large that it has its own shadow.", "A pumpkin the size of a barn is growing in the hills, and it is looking at us."),
            Tale("news_parcel", GossipKind.News, "A parcel went astray on the post road", "pell tamsin samira", "", "",
                "A parcel went astray on the post road, and Pell is not talking about it.", "A parcel went astray, and Pell has been seen digging by the roadside.", "A parcel went astray, and now there is a rumor that it ticks."),
            Tale("news_fish", GossipKind.News, "A huge fish has been seen in the pond", "finn halvard ivar", "", "",
                "Finn says there is a fish in the pond as long as an oar.", "Finn says the fish has a hat, and has outlived three rods.", "Finn says the fish speaks, and has told him to keep his bait."),
            Tale("news_bees", GossipKind.News, "The bees swarmed at the forest edge", "linden marigold wren", "", "season:spring",
                "The bees swarmed at the forest edge this morning, and Linden followed them with a basket.", "The bees swarmed and took half the plaza's flowers with them.", "A swarm of bees took off with Linden's hat, and the hat has not been seen since."),
            Tale("news_kiln", GossipKind.News, "The kiln cracked in the night", "varga pyra rue", "", "",
                "The kiln cracked in the night, and the whole row of pots went with it.", "The kiln cracked with a bang, and Varga is wearing a pot on his head for luck.", "The kiln exploded and rained pottery on the plaza. Nobody was hurt, but everyone was glazed."),
            Tale("news_coin", GossipKind.News, "An old coin was found near the ruins gate", "tamsin ansel cassius", "", "area:ruins",
                "Somebody turned up an old coin near the ruins gate, worn smooth.", "Somebody turned up a coin from before the Aurel, and the scholars are quarrelling over it.", "They say a coin like that opens a vault under the ruins, and a goose guards it."),
            Tale("news_storm", GossipKind.News, "A storm took the tavern sign", "juniper mags lark", "", "project:tavern",
                "A storm took the tavern sign in the night, and it was found in the well.", "The storm took the sign, and the roof, and half of Lark's songbook.", "The storm took the whole tavern for a walk and put it back crooked."),
        ];

    private List<GossipInfo> SecretGossip()
        =>
        [
            Tale("secret_rowan_spoons", GossipKind.Secret, "Rowan whittles spoons nobody asked for", "bram orrin tamsin", "rowan", "",
                "Rowan has a whole drawer of spoons he whittled, and has given none away.", "Rowan has made eleven spoons and is shy about every one.", "Rowan has carved a spoon for each neighbor, and is saving them for a surprise."),
            Tale("secret_sable_verse", GossipKind.Secret, "Sable writes verses in the margin of her patrol log", "ansel isolde cassius", "sable", "",
                "Sable writes little verses in the margin of the patrol log.", "Sable writes love poems in the patrol log, and signs them with a sword.", "Sable has written an epic about the forest, and it is two hundred stanzas of rain."),
            Tale("secret_bram_flowers", GossipKind.Secret, "Bram keeps a window box of flowers", "rowan orrin sable", "bram", "",
                "Bram keeps a window box of flowers behind the forge, and waters it at dawn.", "Bram talks to the flowers behind the forge, and they answer.", "Bram has a secret garden behind the forge, and sells nosegays to nobody."),
            Tale("secret_juniper_recipe", GossipKind.Secret, "Juniper's stew has a borrowed recipe", "mags lark", "juniper", "",
                "Juniper's best stew is her grandmother's, and she will not say so.", "Juniper's best stew was bought from a traveling cook for a secret price.", "Juniper's best stew was won from a pirate in a game of cards."),
            Tale("secret_halvard_letters", GossipKind.Secret, "Halvard writes letters he never sends", "ione dace finn", "halvard", "",
                "Halvard writes letters to someone far away, and never sends them.", "Halvard has a trunk of unsent letters up the lamp tower.", "Halvard writes to a lady on the far shore, and she writes back with the tide."),
            Tale("secret_lark_nerves", GossipKind.Secret, "Lark gets stage fright before every song", "juniper teasel isolde", "lark", "",
                "Lark gets so nervous before a song that her hands shake.", "Lark has been sick behind the tavern before every single performance.", "Lark once fainted in the middle of a chorus and sang the rest lying down."),
            Tale("secret_odile_garden", GossipKind.Secret, "Odile grows a flower she will not name", "elowen tamsin cassius", "odile", "",
                "Odile grows a small flower she will not name, in a pot she will not show.", "Odile has a flower that glows in the dark, and she says it is only a weed.", "Odile has a flower that sings, and she keeps it under a hat."),
            Tale("secret_cassius_poems", GossipKind.Secret, "Cassius's sonnets are all about the same star", "ione ansel odile", "cassius", "",
                "Cassius has written a great many sonnets, and every one is about the same star.", "Cassius has written a hundred sonnets, and the star has not read one.", "Cassius writes sonnets at night, and Ione has read every one in secret."),
            Tale("secret_teasel_hems", GossipKind.Secret, "Teasel hides tiny messages in her hems", "rue lark", "teasel", "",
                "Teasel sews tiny messages into the hems of the clothes she makes.", "Teasel sews blessings into every hem, and one curse for the rude.", "Teasel sews a map of the valley into a hem, and nobody has found it."),
            Tale("secret_pell_lost", GossipKind.Secret, "Pell once lost a parcel and never told", "samira tamsin", "pell", "",
                "Pell once lost a parcel on the road, and has been paying for it in secret ever since.", "Pell once lost a whole sack of letters in the river and swam after them.", "Pell once lost the king's letter and wrote a new one in his handwriting."),
        ];

    private List<GossipInfo> MomentGossip()
        =>
        [
            Tale("wager_rowan_bram", GossipKind.News, "Rowan and Bram have a wager on the bridge beam", "tamsin orrin juniper", "rowan bram", "",
                "Rowan and Bram have a wager on whether the new beam will hold, and the loser buys the cider.", "Rowan and Bram have wagered the whole workshop on the beam, and neither will say on which side.", "Rowan and Bram have bet their hammers on the beam, and the bridge is hearing every word.", lasts: 10, happening: true),
            Tale("truce_bram_sable", GossipKind.Quarrel, "Bram and Sable shared a quiet drink", "juniper mags lark", "bram sable", "",
                "Bram and Sable shared a quiet drink at the tavern, and nobody shouted.", "Bram and Sable shared a drink and a laugh, and the tavern cat fainted.", "Bram forged Sable a blade as a gift, and she cried. Please do not tell her I said so.", lasts: 10, happening: true),
            Tale("song_juniper_lark", GossipKind.News, "Lark has made a song of Juniper's stew", "mags teasel lark", "juniper lark", "",
                "Lark has made a song out of Juniper's stew, and it has a verse about the pot.", "Lark has made a song of Juniper's stew, and it has been sung in three taverns already.", "Lark has made a song of Juniper's stew, and Juniper wept into the pot.", lasts: 10, happening: true),
            Tale("stars_cassius_ione", GossipKind.Romance, "Cassius and Ione were watching the stars", "halvard finn odile", "cassius ione", "",
                "Cassius and Ione were out watching the stars again, close together on the hill.", "Cassius and Ione were out all night, and Cassius came back with grass on his coat.", "Cassius named a star after Ione, and the star blushed.", lasts: 10, happening: true),
            Tale("bang_odile_tamsin", GossipKind.News, "Odile and Tamsin made a small explosion", "elowen rue yarrow", "odile tamsin", "",
                "There was a small bang at Tamsin's workshop, and Odile came out laughing.", "There was a large bang at Tamsin's workshop, and a window is now in the garden.", "A fireball took Tamsin's roof, they say, and Odile is a witch.", lasts: 10, happening: true),
            Tale("haggle_ottoline_samira", GossipKind.News, "Ottoline and Samira haggled over the grey cloth", "teasel marigold lark", "ottoline samira", "",
                "Ottoline and Samira haggled over a bolt of grey cloth until the market closed.", "Ottoline and Samira haggled over a bolt of grey cloth, and the cloth lost.", "Ottoline and Samira are going to settle the price of the grey cloth with a duel.", lasts: 10, happening: true),
            Tale("herbs_odile_elowen", GossipKind.News, "Odile and Elowen traded herbs", "marigold tamsin", "odile elowen", "",
                "Odile and Elowen traded herbs by the well, and both went away looking pleased.", "Odile and Elowen traded herbs, and Elowen said the chamomile was a gift. She did not mean it.", "Odile and Elowen traded herbs, and what came out of it could cure a goose.", lasts: 10, happening: true),
            Tale("ward_fenna_tobias", GossipKind.News, "Fenna and Tobias set a ward on the old stones", "hilde yarrow", "fenna tobias", "",
                "Fenna and Tobias spent the evening setting a ward on the old stones.", "Fenna and Tobias set a ward on the old stones, and it hummed all night.", "Fenna and Tobias set a ward, and the old stones now answer back.", lasts: 10, happening: true),
        ];

    // What happens between villagers, told as it spreads: made from the ties and quarrels themselves.
    private List<GossipInfo> DerivedGossip()
    {
        List<GossipInfo> made = [];

        foreach (TieInfo tie in FolkTies())
        {
            string a = tie.A[..1].ToUpperInvariant() + tie.A[1..];
            string b = tie.B[..1].ToUpperInvariant() + tie.B[1..];
            string pair = tie.A + "_" + tie.B;

            if (tie.Kind == TieKind.Sweethearts)
            {
                made.Add(Tale("engaged_" + pair, GossipKind.Romance, $"{a} and {b} are to be married", $"{tie.A} {tie.B}", pair.Replace('_', ' '), "", $"{a} and {b} are to be married!", $"{a} and {b} are engaged, and the wedding is already being planned.", $"{a} and {b} are marrying next week, and they say a hundred guests are coming.", lasts: 28, happening: true));
            }

            if (tie.Kind is TieKind.Friends or TieKind.Rivals or TieKind.Coworkers)
            {
                made.Add(Tale("feud_" + pair, GossipKind.Quarrel, $"{a} and {b} are not speaking", $"{tie.A} {tie.B}", pair.Replace('_', ' '), "", $"{a} and {b} are not speaking.", $"{a} and {b} had a shouting match, I hear.", $"{a} and {b} have sworn never to share a table again.", lasts: 21, happening: true));
            }

            if (tie.Kind is TieKind.Rivals)
            {
                made.Add(Tale("peace_" + pair, GossipKind.Romance, $"{a} and {b} have become friends", $"{tie.A} {tie.B}", pair.Replace('_', ' '), "", $"{a} and {b} have stopped needling one another.", $"{a} and {b} have become friends, if you can believe it.", $"{a} and {b} are inseparable these days, and they used to be rivals!", lasts: 21, happening: true));
                made.Add(Tale("mended_" + pair, GossipKind.Quarrel, $"{a} and {b} are speaking again", $"{tie.A} {tie.B}", pair.Replace('_', ' '), "", $"{a} and {b} are speaking again.", $"{a} and {b} made up with a handshake.", $"{a} and {b} made up with tears and a hug, I heard.", lasts: 21, happening: true));
            }
        }

        foreach (DisputeInfo dispute in FolkDisputes())
        {
            string a = dispute.A[..1].ToUpperInvariant() + dispute.A[1..];
            string b = dispute.B[..1].ToUpperInvariant() + dispute.B[1..];
            string over = dispute.Title.ToLowerInvariant();
            made.Add(Tale("quarrel_" + dispute.Id, GossipKind.Quarrel, $"{a} and {b} fell out over {over}", $"{dispute.A} {dispute.B}", dispute.A + " " + dispute.B, "", $"{a} and {b} have fallen out over {over}.", $"{a} and {b} are not speaking over {over}, and it is getting loud.", $"{a} and {b} nearly came to blows over {over}.", lasts: 10, happening: true));
            made.Add(Tale($"sided_{dispute.Id}_a", GossipKind.Deed, $"You took {a}'s side over {over}", $"{dispute.A} {dispute.B}", dispute.A + " " + dispute.B, "", $"The farmer took {a}'s side over {over}.", $"The farmer took {a}'s side over {over}, and told {b} so.", $"The farmer has made {a} a champion over {over} and {b} a villain.", players: true, greeting: $"I heard you stood with {a} over {over}. Folk are talking about it.", lasts: 21, happening: true));
            made.Add(Tale($"sided_{dispute.Id}_b", GossipKind.Deed, $"You took {b}'s side over {over}", $"{dispute.A} {dispute.B}", dispute.A + " " + dispute.B, "", $"The farmer took {b}'s side over {over}.", $"The farmer took {b}'s side over {over}, and told {a} so.", $"The farmer has made {b} a champion over {over} and {a} a villain.", players: true, greeting: $"I heard you stood with {b} over {over}. Folk are talking about it.", lasts: 21, happening: true));
        }

        return made;
    }
}
