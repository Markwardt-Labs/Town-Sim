namespace Markwardt.TownSim;

/// <summary>The pages of the valley's lore, the words cut into the dungeons' stone, and what neighbors say of each other's stories.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<LoreInfo> Chronicle { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyList<InscriptionInfo> Inscriptions { get; private set; } = [];

    private LoreInfo Page(string id, string title, string source, string text)
        => new() { Id = id, Title = title, Source = source, Text = text };

    private InscriptionInfo Carved(string id, string place, string text)
        => new() { Id = id, Place = place, Text = text };

    private List<LoreInfo> BuildChronicle()
        =>
        [
            Page("rowan_lore", "The First Shelf", "Rowan", "The first shelf in the valley was nailed up by a stranger who ran out of nails, and it has held a lamp every night since."),
            Page("marigold_lore", "The Seed Fair", "Marigold", "Before there was a market there was a seed fair, one table under one tree, and whoever brought a seed took a different one home."),
            Page("bram_lore", "The Jar of Nails", "Bram", "Every smith of the valley keeps one crooked nail in a jar, to be reminded what the first honest one looked like."),
            Page("pell_lore", "Dead Letters", "Pell", "Letters that find no door are kept a year and a day, then read aloud once to the empty post house and burned."),
            Page("hazel_lore", "The Bell Cow", "Hazel", "A herd follows the sound of its bell before it follows the cow that wears it, and old ranchers name their bells before their calves."),
            Page("elowen_lore", "The Last Leaf", "Elowen", "The forest keeps one leaf from every autumn on the oldest tree, and a gatherer who finds it should leave it be."),
            Page("sable_lore", "The Warden's Hound", "Sable", "The valley wardens once kept a hound on the palisade, and the old stories say it never barked at a friend."),
            Page("finn_lore", "The Big One", "Finn", "Every dock has a fish that got away, and it grows a hand each winter and is as long as the pier by spring."),
            Page("juniper_lore", "The Menu on the Wall", "Juniper", "The first menu in the valley was a single line chalked on a door, and the line was always the same: whatever is hot."),
            Page("cassius_lore", "The Missing Page", "Cassius", "The ruins' own account is torn at the middle, and scholars have argued over the gap longer than over anything it says."),
            Page("tamsin_lore", "A Flask That Keeps", "Tamsin", "Tinkerers swear a flask can keep a hot soup hot for a day, and have burned a great many tongues proving it."),
            Page("wren_lore", "The Stray at the Gate", "Wren", "A dog that will not come in is waiting to be asked twice, and the second asking is the one that counts."),
            Page("orrin_lore", "Rival Hammers", "Orrin", "Two prospectors once swung at the same wall from either side, and neither knew until the rock fell between them."),
            Page("samira_lore", "The Last Page", "Samira", "A trader's ledger is closed only when the last debt is paid, and some in the valley have been open for forty years."),
            Page("ione_lore", "The Star That Came Back", "Ione", "A star that goes missing is not lost, say the watchers; it is only walking home by the long way around the sky."),
            Page("lark_lore", "The Song With No End", "Lark", "There is a ballad of the valley that has no last verse, because every singer who learns it adds one of their own."),
            Page("odile_lore", "No Failures", "Odile", "A healer's shelf holds the cures that worked and the ones that did not, and the second row is the longer and the more used."),
            Page("teasel_lore", "The Unfinished Dress", "Teasel", "A seamstress leaves one stitch undone in her best work, so that it can still be someone's to finish."),
            Page("halvard_lore", "A Light for Strangers", "Halvard", "The lamp at the harbor is lit before dusk, for the ships that are late, and not after it, for the ships that are on time."),
            Page("yarrow_lore", "House Rules", "Yarrow", "The inn has one rule that is written down and nine that are not, and the guests break the written one most often."),
            Page("ansel_lore", "The Blank Corner", "Ansel", "Mapmakers leave one corner of every chart blank on purpose, to be filled by whoever walks there first."),
            Page("linden_lore", "The Queen in a Mood", "Linden", "A hive that is troubled hums a note lower, and a keeper who can hear it knows to leave the frames alone."),
            Page("dace_lore", "The Passenger Who Stayed", "Dace", "Ferrymen count the crossing, not the fare, and a passenger who never steps off the far landing is simply home."),
            Page("rue_lore", "The Thumbprint", "Rue", "Potters press a thumb into the clay under every glaze, so each pot can be known by its maker from the inside."),
            Page("soot_lore", "The Vent That Stopped", "Soot", "A vent that goes quiet is the one to fear, and the old miners of the isles keep a bell to hear what the rock is not saying."),
            Page("varga_lore", "Cooling Slowly", "Varga", "Glaze cracks if it is cooled in a hurry, and so do tempers, as any potter of the isles will tell you for free."),
            Page("pyra_lore", "Tending the Fire", "Pyra", "A fire is banked at night so it need not be lit again, and the same is said of the people who bank it."),
            Page("brisa_lore", "Traps With Names", "Brisa", "A trapper names every trap, so that when one springs on nothing there is someone to blame besides the forest."),
            Page("ivar_lore", "Answer, a Day Late", "Ivar", "On the cold shores a question is answered tomorrow, and the answer is better for the night it spent on the ice."),
            Page("hilde_lore", "The Caretaker Cared For", "Hilde", "The keeper of a house is the last to be asked in, and the kindest thing a guest can do is bring the broth."),
            Page("mags_lore", "A Column for Friends", "Mags", "A ledger has a column for debts and a column for owed, and the wiser ones have a third column for friends."),
            Page("tobias_lore", "Steady Hands", "Tobias", "A surgeon's hands are said to steady only when someone else's depend on them, and shake the moment the work is done."),
            Page("isolde_lore", "Captain Without a Crew", "Isolde", "A ship is a ship only with someone aboard, and an old captain will give orders to the gulls rather than go without."),
            Page("brindle_lore", "Bitter Things", "Brindle", "The bitterest herbs cure the most, and the isle's healers pay for them in patience and not in coin."),
            Page("fenna_lore", "The Kettle by the Door", "Fenna", "A kettle kept by the door says that anyone may come in, and the one who keeps it is the one who may never leave."),
            Page("ottoline_lore", "One Coin Over", "Ottoline", "The honest salvager leaves one coin over the price on the table, and the dishonest one counts it again."),
            Page("miner_1", "A Miner's Last Shift", "A ghost in the mine", "I swung until the lamp guttered. The seam was richer below, and I told myself one more floor, then one more, then no more floors."),
            Page("miner_2", "What the Deep Floors Cost", "A ghost in the mine", "We kept count of the beasts by the dark, and never by the days. The deeper you go the less the days mean."),
            Page("miner_3", "A Warning in Three Colors", "A ghost in the mine", "Red for the heat that wears the boots, white for the cold that wears the lungs, black for the dark that wears the mind. Carry a cure for each."),
            Page("scribe_1", "The Barrow's Ledger", "A scribe of the barrow", "I wrote the names of the dead in gold so they would be easy to find, and then I was one of them and no one wrote mine."),
            Page("scribe_2", "The Gilded Dead", "A scribe of the barrow", "The kings were buried in gilt to be seen in the next life. The cooks were buried in clay, and are the ones who have visitors."),
            Page("scribe_3", "Why the Scarabs", "A scribe of the barrow", "They are not guards. They were an offering, a thousand little lamps of shell, and they have forgotten whom they were lit for."),
            Page("archivist_1", "The Vault's First Rule", "An archivist of the vault", "Nothing in the Undervault is lost, only filed. The sentries do not guard the treasure. They guard the filing."),
            Page("archivist_2", "On Overpressure", "An archivist of the vault", "The boilers were built to sing at a certain pitch. When they scream, someone has taken a name out of the index."),
        ];

    private List<InscriptionInfo> BuildInscriptions()
        =>
        [
            Carved("mine_stele_1", "mine", "Dig one floor for the family and one for yourself."),
            Carved("mine_stele_2", "mine", "Here the first lamp was lit. It went out. Light another."),
            Carved("mine_stele_3", "mine", "Count your torches before your ore."),
            Carved("mine_stele_4", "mine", "The wall is thinner than it looks and the floor is thicker."),
            Carved("mine_stele_5", "mine", "Who digs for gold finds iron. Who digs for iron finds the way home."),
            Carved("heat_stele_1", "heat", "The rock sweats here. Drink before it does."),
            Carved("heat_stele_2", "heat", "Three miners lie under this slag. All three were sure of the way."),
            Carved("heat_stele_3", "heat", "A cool meal is worth a good boot, and a good boot is worth a rope."),
            Carved("cold_stele_1", "cold", "Frost keeps what it is given. Do not give it your hands."),
            Carved("cold_stele_2", "cold", "The ice here is older than the valley and has not forgiven it."),
            Carved("cold_stele_3", "cold", "A warm stew on the way down is a warm stew on the way back."),
            Carved("dark_stele_1", "dark", "Past this mark the lamps burn blue. Do not follow the blue."),
            Carved("dark_stele_2", "dark", "Eyes grow used to dark. Minds do not."),
            Carved("dark_stele_3", "dark", "Sight is a meal you eat before you go, and not after."),
            Carved("barrow_stele_1", "barrow", "Here lies the cook who fed a king and was not thanked. Thank her."),
            Carved("barrow_stele_2", "barrow", "The dead are patient. Be so too."),
            Carved("barrow_stele_3", "barrow", "Gold is only sand that was taught to shine."),
            Carved("barrow_stele_4", "barrow", "Take nothing from the urns. Leave nothing in them either."),
            Carved("barrow_stele_5", "barrow", "A name cut in stone is the cheapest kind of company."),
            Carved("vault_stele_1", "vault", "The index is complete. Do not add to it."),
            Carved("vault_stele_2", "vault", "Steam is only water that has lost its temper."),
            Carved("vault_stele_3", "vault", "Every cog was cut by a hand. Mind the hands."),
            Carved("vault_stele_4", "vault", "What the vault keeps, the vault counts."),
            Carved("vault_stele_5", "vault", "The oldest machine here is also the kindest. It stopped."),
        ];

    private List<ChatInfo> ArcChats()
        =>
        [
            new() { Villager = "rowan", Opening = "I finished the bench for the square, and now I keep finding excuses to walk past it.", Closing = "Sit a while the next time you pass. It is what it was built for." },
            new() { Villager = "marigold", Opening = "The sulking row came up at last, and I am told I talked it round. I only said good morning.", Closing = "Plants and people, they both want to be noticed first." },
            new() { Villager = "bram", Opening = "That jar of nails on my shelf has a new crooked one in it. Mine. I put it there on purpose.", Closing = "A smith who cannot laugh at a bent nail will never hammer a straight one." },
            new() { Villager = "pell", Opening = "A dead letter found its door last week. I carried it in my pocket for three days, grinning.", Closing = "Keep writing to people. Someone is waiting at the other end." },
            new() { Villager = "hazel", Opening = "The bell cow has her bell again, and the herd is back to following her instead of me.", Closing = "It is a small thing, to be followed. It is not small to lose it." },
            new() { Villager = "elowen", Opening = "I kept a leaf from the last autumn pressed in a book, and I think it has changed the book.", Closing = "Out of season is only another word for early." },
            new() { Villager = "sable", Opening = "The new pup on the wall already thinks it is the warden. I have not corrected it.", Closing = "A good watch is half the watch and half the watched." },
            new() { Villager = "finn", Opening = "The one that got away has gone, and I find I am almost glad. It gives me something to fish for.", Closing = "Do not tell the sprat I said so." },
            new() { Villager = "juniper", Opening = "The menu on the wall has one new line, and it is in your handwriting, from that evening.", Closing = "A table where everyone is named is a table that is always full." },
            new() { Villager = "cassius", Opening = "I found the missing page, or a page that fits the gap. I am no longer sure which of us wrote it.", Closing = "History is just a very long conversation with the dead, and now and then one answers." },
            new() { Villager = "tamsin", Opening = "The flask keeps its soup hot now. The cost was one eyebrow, which grows back, and my pride, which does not.", Closing = "Come see it. Bring something to eat." },
            new() { Villager = "wren", Opening = "The stray came in at last, as if it had been invited every night and had only now noticed.", Closing = "Some friendships begin on the doorstep." },
            new() { Villager = "orrin", Opening = "The contest ended in a draw, and neither of us will admit it, so we are both secretly winning.", Closing = "A good rival is a better pickaxe than any I have bought." },
            new() { Villager = "samira", Opening = "I closed the last line in the ledger. It was blank, and it was the best entry on the page.", Closing = "Some debts are paid by being left open." },
            new() { Villager = "ione", Opening = "The star that went missing is back in its place. I tried not to say I told you so to the sky.", Closing = "Go outside tonight and say hello to it." },
            new() { Villager = "lark", Opening = "I finally wrote the last line of the song, and then I crossed it out. It was too final.", Closing = "Come back and sing the unfinished one with me." },
            new() { Villager = "odile", Opening = "Results, I always say, never failures. I keep telling the shelf, and the shelf keeps being full.", Closing = "Take a tonic for your trouble, whatever it is." },
            new() { Villager = "teasel", Opening = "The dress on the form is done, and I am surprised to find I miss it.", Closing = "An unfinished thing is a kind of promise." },
            new() { Villager = "halvard", Opening = "I lit the lamp early again. A ship I never met has no need of a late light.", Closing = "Some of us are only ever a shore." },
            new() { Villager = "linden", Opening = "The queen is in a better mood now. The hive hums a note higher, and I have stopped wearing my hat.", Closing = "Honey tastes sweeter after a quarrel made up." },
        ];
}
