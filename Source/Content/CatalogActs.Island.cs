namespace Markwardt.TownSim;

/// <summary>The second act of the stories of the corsair and mangrove islanders.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<(string Villager, ArcChapter[] Chapters)> IslandActs()
        =>
        [
            ("mags",
            [
                Later("mags", "4", "An audit", 8, "midday", "tier:2",
                    ["A man came from the harbour office. Clean collar, clean boots, a ledger of his own. An auditor.", "He has been through my books. Every column. He found a rounding error of two biscuits, and he is delighted.", "I am not afraid of him. I am a little afraid of the People column. He asked what it was."],
                    Ask(
                        Pick("+heart", "fact:mags_show;points:60", "Show him the People column? Let him see it? ...Yes. A ledger that cannot be read is only a diary."),
                        Pick("laugh", "fact:mags_hide;skill:fishing:40", "Tell him it is a private matter? Which it is. Which it is. He will write that down and think it a code."),
                        Pick("lookout", "fact:mags_hide", "A long look, and no answer. He did not like that. I did.")),
                    "A number is only a feeling in a clean shirt."),
                Later("mags", "5", "The count comes right", 8, "afternoon", "season:fall",
                    ["The auditor finished. He closed the ledger and looked at me for a long time.", "?fact:mags_show|He read the People column twice. He said: this is the only honest entry in the book. And he put his own name on the bottom of it.", "?fact:mags_hide|He never saw the column, but he found the two biscuits. He wrote them off. Gently. He said it was a small loss, and a fair one.", "He has asked if I would like to keep the books for the whole harbour. A larger ledger. A larger count."],
                    Ask(
                        Pick("+heart", "fact:mags_take;points:70", "Take the harbour's books? Yes. I will count every plank, every rope, every friend. A harbour needs a person who notices."),
                        Pick("wave", "fact:mags_stay;item:ship_biscuit", "Stay with my own? A fair decision. A biscuit, from the sealed crate. It is the one that was not missing.")),
                    "A harbour is a ledger written in salt."),
                Later("mags", "6", "The harbour's books", 10, "dusk", "fact:mags_show fact:mags_take", 1,
                    ["I count the harbour now. Two hundred and four people, nineteen ships, one very bad-tempered gull.", "I added a new column in the harbour ledger. Same title. The auditor signed it as the first entry.", "It does not add up. It never will. I have come to regard that as the point."],
                    Ask(
                        Pick("+heart", "fact:mags_end_column;points:120", "Add your own name? In the harbour book, in your own hand? You are the first entry I did not have to count."),
                        Pick("laugh", "fact:mags_end_column;item:ship_biscuit:3", "Three biscuits. A fair count. They are all accounted for, and all for you.")),
                    "I used to count to be safe. I count now to be near."),
                Later("mags", "6b", "A quiet column", 10, "dusk", "", 1,
                    ["I kept my own books. The auditor comes once a year and drinks my tea. He has never asked about the column again.", "It is a small column. A short one. It has eleven names in it. It grows by about one a year.", "I think it is the only part of the ledger that matters."],
                    Ask(
                        Pick("+heart", "fact:mags_end_quiet;points:100", "Come by when you are near? I will put the kettle on and not count the cups."),
                        Pick("wave", "fact:mags_end_quiet;item:ship_biscuit", "A biscuit for your pocket. It is only a biscuit. It is also a small, uncounted gift.")),
                    "The best sums are the ones nobody checks.")
            ]),
            ("tobias",
            [
                Later("tobias", "4", "The apprentice's first stitch", 8, "midday", "tier:2",
                    ["The boy has been here three weeks. He washes, he boils, he counts to twenty. He has not touched a needle.", "Today I let him stitch a gash on a deckhand's arm. His hands shook. The line went crooked. The deckhand did not say a word.", "I did not stop him. A surgeon is only a person who finished the first one."],
                    Ask(
                        Pick("+heart", "fact:tobias_praise;points:60", "Praise him, even for a crooked line? Yes. A good teacher says: finished. The straight line comes later."),
                        Pick("laugh", "fact:tobias_honest;skill:cooking:40", "Tell him the truth, kindly? The stitch is crooked. The man lives. Both are facts. A surgeon can hold two."),
                        Pick("lookout", "fact:tobias_praise", "A quiet look at the boy, and a nod? It says more than a lecture.")),
                    "A needle is a very honest teacher."),
                Later("tobias", "5", "The long night", 8, "night", "season:winter",
                    ["A ship came in at midnight with eight hurt. A fire in the hold. I had one pair of hands that did not shake and one that did.", "?fact:tobias_praise|The boy stood very straight and did everything I said. He did not drop a single thing. He is steadier than I was at his age.", "?fact:tobias_honest|The boy listened to every correction. He did not sulk. He fixed what I pointed at. He is a better learner than I deserved.", "By dawn, seven were stable. One was not. I could not save him. I did not send the boy away."],
                    Ask(
                        Pick("+heart", "fact:tobias_stay;points:70", "Sit with the boy afterwards, and say nothing? Yes. A surgeon does not need to be told that. He needs a person in the room."),
                        Pick("wave", "fact:tobias_walk;item:health_potion", "Walk him through what went wrong? Gently, step by step? A potion for you both. It is not a cure. It is a pause.")),
                    "We lost one. We saved seven. Both numbers are true."),
                Later("tobias", "6", "A name on the door", 10, "dusk", "fact:tobias_praise fact:tobias_stay", 1,
                    ["The boy passed his first examination. A plain room, a plain table, three old doctors with their arms crossed. He did not shake.", "They signed the paper. He is a surgeon now, in the narrow sense. In the wider one, he has years yet.", "I am having a small brass plate made for the door. It will say two names. His, and mine."],
                    Ask(
                        Pick("+heart", "fact:tobias_end_plate;points:120", "Come to the unveiling? It will be small. We will drink tea. The boy will be very proud and very nervous."),
                        Pick("laugh", "fact:tobias_end_plate;item:health_potion:2", "Two potions, for your own cabinet. You may need them. You may not. Both are fine.")),
                    "I trained a hand. I am keeping a friend."),
                Later("tobias", "6b", "The one who left", 10, "dusk", "", 1,
                    ["The boy left. He said the sea was not for him. He is going to study at the university, in the city, a thing with books.", "I was not angry. I was a bit proud, and a bit lonely, and a bit surprised at both.", "He writes. Short letters, with diagrams. I keep them in the instrument case."],
                    Ask(
                        Pick("+heart", "fact:tobias_end_letters;points:100", "Read one with me? He draws the heart with great ambition and no sense of scale."),
                        Pick("wave", "fact:tobias_end_letters;item:health_potion", "A potion for you, from the old case. It has been in there since he left.")),
                    "A teacher is only a person who lets go with good manners.")
            ]),
            ("isolde",
            [
                Later("isolde", "4", "The crew of two", 8, "afternoon", "tier:2",
                    ["Two! A captain and a crew, and a ship that smells of old tar. The tide, I am told, has turned in my favour.", "A crew of two is also two opinions. We have already had a very long conversation about the correct name of a knot.", "I enjoy it. I am a little alarmed by how much."],
                    Ask(
                        Pick("+heart", "fact:isolde_listen;points:60", "Listen to the crew? Yes! A captain who does not listen is a very loud rock."),
                        Pick("laugh", "fact:isolde_lead;skill:fishing:50", "Be firm and say: it is a bowline, and that is that? Yes! A captain has opinions. It is the whole point."),
                        Pick("dance", "fact:isolde_listen;item:rope", "A dance on the deck! The mizzen mast will blush. Take a rope. It is a bowline. I insist.")),
                    "A ship is a very small country with very strong views."),
                Later("isolde", "5", "A storm, a song", 8, "dusk", "season:summer",
                    ["A squall came up at sea. Black, fast, with a squeal in the wind like a kettle.", "?fact:isolde_listen|You said to reef the sail. I did. We lost a spar and kept the mast. A captain who listens keeps her ship.", "?fact:isolde_lead|I held the course. We came through with a split sail and a stiff neck. A captain who holds does not need to apologise.", "Afterwards we sang. Badly. It was the best singing of my life. The gulls came out of the cloud to listen."],
                    Ask(
                        Pick("+heart", "fact:isolde_song;points:70", "Teach the crew the song? The whole thing, with the chorus? Yes! A ship should have a song. It is a good way to know where you are."),
                        Pick("wave", "fact:isolde_quiet;item:ship_in_bottle", "Keep it quiet, a private thing? A tiny ship, in a bottle, for the best singer I ever sailed with. That is you.")),
                    "A song is only a rope you can throw to someone."),
                Later("isolde", "6", "A flag of our own", 10, "dusk", "fact:isolde_listen fact:isolde_song", 1,
                    ["We sewed a flag. Teasel helped, grumbling about the ratio of the stripes. It is blue with a small gold gull.", "We hoisted it. It snapped in the wind like a very proud tongue. The whole harbour turned to look.", "A crew of two, a flag of one gull, and a captain with a lump in her throat."],
                    Ask(
                        Pick("+heart", "fact:isolde_end_flag;points:120", "Take the first small flag, folded. It is the same as the big one. It fits in a pocket, and will remind you who is waiting."),
                        Pick("laugh", "fact:isolde_end_flag;item:ship_in_bottle", "A ship in a bottle, as promised. It has the flag on it. A gull, a stripe, and a very tiny captain.")),
                    "I was a captain without a crew. Now I am a crew with a flag. It is much better."),
                Later("isolde", "6b", "Rowing for two", 10, "dusk", "", 1,
                    ["The ship is old. It leaks. We row more than we sail. I did not expect to love the rowing.", "It is slow. It is honest. It gives you time to talk. We have talked more in a month than in ten years of captaining.", "I will not give it up. A good ship is one that makes room for company."],
                    Ask(
                        Pick("+heart", "fact:isolde_end_row;points:100", "Take an oar. The bench is wide enough. I will steer and tell you terrible jokes."),
                        Pick("wave", "fact:isolde_end_row;item:rope", "A rope, from the first knot we agreed on. It is a bowline. It is also a gift.")),
                    "The sea is very large. A ship can be very small, and very full.")
            ]),
            ("brindle",
            [
                Later("brindle", "4", "The leaf with a name", 8, "dusk", "tier:2",
                    ["I found the plant. The little white one that smells like wet iron. I had written it down on a page I lost, and found the page in my boot.", "It is bog-bright. Its name is Sorrow's Comfort. A terrible name for a lovely little thing.", "It is poisonous in a bucket and healing in a pinch. I do not know which this is. I will have to taste it."],
                    Ask(
                        Pick("+heart", "fact:brindle_wait;points:60", "Wait, and test it on a mouse first? Yes. I am bitter, not mad. A mouse, a pinch, a day."),
                        Pick("laugh", "fact:brindle_taste;skill:foraging:50", "Taste it myself, with you there? Yes. A botanist who does not taste is only a collector. Stand by with the potion."),
                        Pick("lookout", "fact:brindle_wait", "A long look at the leaf, and no taste? Wise. It is a little bit smug already.")),
                    "A plant is only a very slow answer to a very old question."),
                Later("brindle", "5", "A small dose", 8, "midday", "season:spring",
                    ["It was a healing one. A pinch brings sleep and a clear head. A bucketful, I suspect, brings a very long sleep.", "?fact:brindle_wait|The mouse slept for a day and woke up cheerful. I have named it Dr Pinch. It is quite wise.", "?fact:brindle_taste|I slept for six hours and dreamt of marshes. You stayed. I woke to your face and a cup of cold tea.", "A woman has come, with a boy who does not sleep. Four nights. She has tried everything. I do not know if I dare."],
                    Ask(
                        Pick("+heart", "fact:brindle_try;points:70", "Give it to the boy, a half pinch, with the mother watching? Yes. A kindness with a witness. It is the only kind a healer should dare."),
                        Pick("wave", "fact:brindle_refuse;item:mint_tea", "Send them to a proper physician? Honest. I am a botanist, not a doctor. Mint tea, for the walk.")),
                    "A leaf does not know it is a medicine. It only knows it is a leaf."),
                Later("brindle", "6", "A night's sleep", 10, "dawn", "fact:brindle_wait fact:brindle_try", 1,
                    ["The boy slept. Eleven hours, in his mother's arms, on the bog's edge, with the frogs for a lullaby.", "She came back at dawn, weeping. She asked what she owed. I said: a bit of the leaf. For my collection.", "I have never felt so bitter, and so sweet at once."],
                    Ask(
                        Pick("+heart", "fact:brindle_end_leaf;points:120", "Take a pressed leaf of it. In a pocket book. It smells of wet iron and a very good night."),
                        Pick("laugh", "fact:brindle_end_leaf;item:mint_herb:3", "A bundle, for a quiet tea. Just a pinch. I will check on you tomorrow.")),
                    "A cure is only a bitter thing that happened at the right time."),
                Later("brindle", "6b", "Dr Pinch retires", 10, "dawn", "", 1,
                    ["Dr Pinch, the mouse, has a little house at the edge of the garden. A small wooden box with a window.", "He is very fat and very well. I look on him as a colleague. We have a standing appointment, at dawn.", "Not everything must be a cure. Some things are only a very good friend."],
                    Ask(
                        Pick("+heart", "fact:brindle_end_mouse;points:100", "Come and say hello to him? He will not know you. He will look as if he does."),
                        Pick("wave", "fact:brindle_end_mouse;item:mint_herb", "A sprig of mint, for him. He likes it fresh. He considers it a tribute.")),
                    "A tiny colleague is a very good thing to have.")
            ]),
            ("fenna",
            [
                Later("fenna", "4", "A day off", 8, "midday", "tier:2",
                    ["They have taken over my door. A rota. Three neighbours, a roster, a sign: Fenna is Not In. I did not agree.", "I am sitting in my own kitchen. The kettle is on. Nobody has knocked. I do not know what to do with my hands.", "It is the loneliest, quietest, nicest thing that has happened to me in years."],
                    Ask(
                        Pick("+heart", "fact:fenna_rest;points:60", "Let them? Take the day, and do not peek? Yes. They will make mistakes. It is a very good use of a mistake."),
                        Pick("laugh", "fact:fenna_peek;skill:cooking:40", "Peek out of the window? Just a little? Ha. Yes. A healer with an eye on the gate is a happy healer."),
                        Pick("lookout", "fact:fenna_rest", "A quiet sit with a cup? I like it. A healer is allowed to be a patient.")),
                    "A kettle can be a very fine companion."),
                Later("fenna", "5", "What they did with it", 8, "dusk", "season:fall",
                    ["I came out at dusk. They had put a chair by the door and a rug on it. And three cups on a tray, one for each.", "?fact:fenna_rest|They had managed. A cut, a cough, and a lost cat. All well. The cat was in the kettle drawer, asleep.", "?fact:fenna_peek|I had peeked, and they had noticed. The sign now says: Fenna is Not In (She Can See You). It is rather good.", "A woman stood at the gate with a bundle. A baby, small and warm. She said: I think it was you. At the door, years ago. The kettle."],
                    Ask(
                        Pick("+heart", "fact:fenna_remember;points:70", "The girl from the cold, that winter? With the baby? ...And now she brings a baby of her own. Oh. Come in. Sit. Never mind the rota."),
                        Pick("wave", "fact:fenna_modest;item:mint_tea", "Say it was nothing? It was not. But I will say it, and brew a pot, and she will not believe me.")),
                    "A door is a kind of long memory."),
                Later("fenna", "6", "A second chair", 10, "dusk", "fact:fenna_rest fact:fenna_remember", 1,
                    ["She stayed for the evening. We sat in the two chairs by the door. The baby slept between us in a basket.", "She told me what she does now. She is a healer, three villages away. She learned from a woman who sat by a door.", "We did not say much more. It was the best talk I ever had."],
                    Ask(
                        Pick("+heart", "fact:fenna_end_chairs;points:120", "A second chair, by the door, for you? Any time. It has your name on it. In pencil, so you can change it."),
                        Pick("laugh", "fact:fenna_end_chairs;item:mint_tea:3", "A tin of tea, for the long watch. It is the one with the sleep in it. Do not use it on a night shift.")),
                    "A healer who is healed is a very rare, very lucky thing."),
                Later("fenna", "6b", "The rota continues", 10, "dusk", "", 1,
                    ["The rota stays. A day a week, they do the door, and I sit in my kitchen like a very satisfied cat.", "I do not always keep to it. Sometimes I answer the knock. They have stopped minding.", "It is the nicest arrangement. It is a little like being a bit looked after."],
                    Ask(
                        Pick("+heart", "fact:fenna_end_rota;points:100", "Take a turn on the rota? A cup, a rug, a sign. You will be very good at it."),
                        Pick("wave", "fact:fenna_end_rota;item:mint_tea", "A tin of tea. For the day you are not in. Do not tell anyone.")),
                    "A kettle waits. So do I, now, a little less.")
            ]),
            ("ottoline",
            [
                Later("ottoline", "4", "The unpriced evening", 8, "dusk", "tier:2",
                    ["I tried to price the evening again. I have a notebook. I wrote: one sunset, red, fair. I could not set a number.", "It is irritating. I have priced everything for forty years. A kindness. A lie. A man's whole boat.", "I think the evening is not for sale. And I have never met a thing that was not."],
                    Ask(
                        Pick("+heart", "fact:ottoline_give;points:60", "Give it away? An evening for nothing? Hm. Yes. Bring a chair. I will not charge."),
                        Pick("laugh", "fact:ottoline_sell;skill:cooking:40", "Sell the view of it, to tourists? Ha! A good price. A very good one. I will not, but I will draft the sign."),
                        Pick("lookout", "fact:ottoline_give", "A long look at the sunset? That is the whole of the fee. It is the only fair one.")),
                    "Some things cost nothing and are still the most valuable."),
                Later("ottoline", "5", "A free table", 8, "dusk", "season:summer",
                    ["I set a table out front. Two chairs, a pot of tea, no price tag. Just a card: sit, if you like.", "?fact:ottoline_give|Seven people sat, over the week. Not one of them bought a thing. It was the best week's takings I have ever had.", "?fact:ottoline_sell|I put a small bowl, for what you like. Most put in a coin. One put in a very good shell. I have kept it.", "A man came, a rival trader from the next harbour. Sharp suit, sharper eyes. He sat, and sneered at the card."],
                    Ask(
                        Pick("+heart", "fact:ottoline_rival;points:70", "Pour him tea, and say nothing about trade? A rival who is not haggled with is a rival who is confused. A very good tactic."),
                        Pick("wave", "fact:ottoline_bargain;item:ancient_coin", "Haggle him, for fun? A friendly one? A coin for the table. It was never spent. It has a long memory.")),
                    "A chair is the cheapest bribe I know."),
                Later("ottoline", "6", "A partnership of rivals", 10, "afternoon", "fact:ottoline_give fact:ottoline_rival", 1,
                    ["The rival came back, with a proposal. Two harbours, one ledger, a shared price on salt.", "I said yes before he finished. We shook on it. I did not count my fingers afterwards, which was a mistake, or a mark of trust.", "He is the most annoying person I have ever liked. It is a wonderful feeling."],
                    Ask(
                        Pick("+heart", "fact:ottoline_end_partner;points:120", "Take a share of the first profit? No, of course not. Take the first ledger page. It has both our names, and a coffee stain."),
                        Pick("laugh", "fact:ottoline_end_partner;item:doubloon", "A doubloon. Honestly come by, for once. It is not a payment. It is a coin I wanted you to have.")),
                    "The best bargain I made was one I did not know I was making."),
                Later("ottoline", "6b", "The price of nothing", 10, "afternoon", "", 1,
                    ["The free table is still out. It has weathered. A cushion has appeared on one chair. Nobody knows whose.", "I price the rest of my stock as before. Carefully. It is a fair living. But the table is a second, odder business.", "It pays in a currency I do not have a name for."],
                    Ask(
                        Pick("+heart", "fact:ottoline_end_table;points:100", "Sit down, then. The tea is hot. I will not tell you what it costs."),
                        Pick("wave", "fact:ottoline_end_table;item:doubloon", "A doubloon, from a very old chest. Keep it. It looks well on a mantel.")),
                    "A fair price is a very fine thing. A free tea is a finer one.")
            ]),
        ];
}
