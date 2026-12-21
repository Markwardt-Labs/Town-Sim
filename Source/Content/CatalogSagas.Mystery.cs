namespace Markwardt.TownSim;

/// <summary>Four sagas of a theft, a haunting, an expedition that did not return and a sailor who did.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<SagaStory> MysterySagas()
        =>
        [
            Saga("spoons", "The Missing Spoons", ["juniper", "pell", "finn", "hazel"],
                Telling("spoons", 1, "juniper", "Seven spoons", 4, "dusk", "tier:2",
                    ["Seven spoons, silver, gone. From the dresser, overnight, with the door locked and the window latched.", "@pell P.S. I was on the lane at five. I saw nobody. I saw a very fat cat, but cats do not steal spoons.", "@finn I was out on the water. I have an alibi. It is a fish. He will not testify."],
                    Ask(
                        Pick("+heart", "fact:spoons_window;item:feather", "Look at the window? The latch is fine. But there is a feather on the sill. Grey, small, a little bit oily. A clue. Take it."),
                        Pick("laugh", "fact:spoons_door;item:rusty_key", "Look at the door? A scrape on the lock, and a rusty key on the step. Not mine. A clue. Take it."),
                        Pick("lookout", "fact:spoons_pantry;item:bent_spoon", "Look in the pantry? Behind the flour, a bent spoon. One of the seven, bent double and left. A clue. Take it.")),
                    "Whoever it was has a sense of humour. Or a very bad habit."),
                Telling("spoons", 2, "pell", "Who was where", 4, "afternoon", "",
                    ["P.S. I have made a list. Everyone who passed the house between dusk and dawn. It is a short list. It is a suspicious list.", "?fact:spoons_window|The feather: a magpie, or a crow, or a very theatrical sparrow. Hazel keeps birds, I think. P.S. I am not accusing. I am noting.", "?fact:spoons_door|The key: a very old pattern, from the lock on the boathouse. Finn keeps the boathouse. P.S. I am not accusing. I am noting.", "?fact:spoons_pantry|The spoon: bent by a strong hand, or a very determined beak. P.S. I am not accusing. I am noting."],
                    Ask(
                        Pick("+heart", "fact:spoons_hazel;item:birdseed", "Ask Hazel about her birds? Gently, with a handful of seed? A magpie will tell you more than a farmer."),
                        Pick("laugh", "fact:spoons_finn;item:cork_float", "Ask Finn about the boathouse? He will be offended, then helpful. A cork float, from the shelf. It is a clue, or a gift."),
                        Pick("wave", "fact:spoons_wait", "Wait, and watch the dresser? A thief returns. It is the oldest truth in the trade.")),
                    "P.S. A good detective is only a patient person with a notebook."),
                Telling("spoons", 3, "hazel", "A magpie named Gilbert", 6, "dawn", "",
                    ["I had a magpie. Gilbert. Found him with a broken wing last spring, nursed him back. He lives in the barn and steals anything that shines.", "?fact:spoons_hazel|You came with seed, and Gilbert came down from the rafters. He had the seven spoons in his nest. Every one, polished.", "?fact:spoons_finn|Finn's boathouse key was only a coincidence. The spoons were in Gilbert's nest. I should have known. He has a collection.", "?fact:spoons_wait|You watched the dresser, and at dawn a shadow came through the chimney. Gilbert, with a crumb of silver in his beak.", "I am so sorry. I will take him with me from now on. Or build him a cage. Or a very large mirror."],
                    Ask(
                        Pick("+heart", "fact:spoons_forgive;points:100", "Forgive him? The spoons are back. A bent one, polished, as a gift. It is the most honest apology a magpie can make."),
                        Pick("laugh", "fact:spoons_forgive;item:silver_ring", "A ring, from Gilbert's nest. Not mine. Not Juniper's. A very good one. He wants you to have it.")),
                    "A thief with a conscience is only a very small bird with a large heart.")),
            Saga("draught", "The Draught at Number Nine", ["wren", "brindle", "cassius"],
                Telling("draught", 1, "wren", "A cold room", 4, "dusk", "tier:2",
                    ["There is a house at the end of the lane. Number Nine. Empty for years. Ash will not go near it. He sits at the gate and shakes.", "@brindle There is a draught. It does not come from any window. It comes from the walls. I felt it on my neck.", "@cassius It is a very old house. A very old house has very old opinions."],
                    Ask(
                        Pick("+heart", "fact:draught_enter;points:50", "Go in? With a lantern, and a notebook, and a very brave dog? Yes. A haunting is only a house that wants to be listened to."),
                        Pick("laugh", "fact:draught_skip;skill:foraging:40", "Leave it alone? A sensible instinct. A haunted house is happier when no one knocks."),
                        Pick("lookout", "fact:draught_enter", "A long look at the dark windows? One flickers. Maybe a candle. Maybe the sun.")),
                    "A house does not know it is haunted. It only knows it is lonely."),
                Telling("draught", 2, "cassius", "The wall that breathed", 4, "night", "",
                    ["We went in at midnight. The draught was strongest in the study. It came from behind the bookcase, in long, slow breaths.", "?fact:draught_enter|You held the lantern. The flame bent toward the shelves. We pushed. A hidden door, hinges stiff as old bread.", "?fact:draught_skip|I went in alone, in the end. The draught led me to the shelves. A hidden door, hinges stiff as old bread.", "@brindle There is a root. A huge old root, through the wall, from a tree that is dead. It is the one that breathes, as the wind goes through the hollow."],
                    Ask(
                        Pick("+heart", "fact:draught_root;points:50", "Cut the root? The draught would stop. The house would be quiet. It would be a little less alive."),
                        Pick("wave", "fact:draught_keep;item:wood", "Leave the root? A house that breathes. A very good ghost. A bundle of wood, to plug the worst of the gap.")),
                    "A ghost, I find, is usually just a sound with a good publicist."),
                Telling("draught", 3, "brindle", "Number Nine, occupied", 6, "dawn", "",
                    ["I have a new neighbour. Ash, the dog. He sits in the doorway now. It no longer frightens him.", "?fact:draught_root|The root is cut, the house is still, the wall is warm. A fine, empty, quiet house. It is for sale. I think I will buy it.", "?fact:draught_keep|The root stays, the house breathes. It hums a little in the evening. I find it soothing. It is for sale. I think I will buy it.", "@wren I have asked Ash. He has no objection. I will make it a garden. And a very small apothecary."],
                    Ask(
                        Pick("+heart", "fact:draught_end_house;points:100", "Come to the opening? The first jar of bitter honey is yours. It has a thank-you taped to the lid."),
                        Pick("laugh", "fact:draught_end_house;item:honey:2", "Honey, two jars, for the new neighbour. It is the sweetest thing in the house.")),
                    "A haunted house is only a very patient one.")),
            Saga("survey", "The Missing Survey", ["ansel", "isolde", "ottoline", "halvard"],
                Telling("survey", 1, "ansel", "A party overdue", 4, "midday", "tier:3",
                    ["A survey party went out to the western reef. Four people, a boat, three weeks of supplies. It has been five. They have not signalled.", "@halvard I saw a spark on the horizon, two nights ago. A flare. Not mine. I swung the lamp. No answer.", "@isolde I can take the ship. But I need a navigator, and I need the chart. Ansel, you will have to come."],
                    Ask(
                        Pick("+heart", "fact:survey_go;points:60", "Go yourself, with a ship, and a chart, and a very stout heart? Yes. Ansel will mark the bearings. Isolde will curse the wind."),
                        Pick("laugh", "fact:survey_wait;skill:fishing:40", "Wait one more day? A survey party is a stubborn thing. It may walk in on its own. Isolde would say: no."),
                        Pick("wave", "fact:survey_go;item:rope:3", "Rope, for the ship. A great deal of it. A rescue is mostly rope.")),
                    "A map is only a promise that someone will come looking."),
                Telling("survey", 2, "isolde", "The reef at dawn", 4, "dawn", "",
                    ["We found them. Four people, a stranded boat, and a very small island that is not on any chart. They were cold, hungry, and thrilled.", "?fact:survey_go|We came in with the first light, and Ansel read the bearings aloud as we came. The party saw us and began to dance.", "?fact:survey_wait|We came a day late, and they had eaten the last biscuit. The island had kept them well. They did not blame us. They blamed the weather.", "@ottoline I have a trade offer. The island has a spring, and a good harbour, and no owner. I would like to claim it. I would like you to witness."],
                    Ask(
                        Pick("+heart", "fact:survey_claim;points:60", "Witness the claim? Yes. A trader should have a harbour. A free island, a good name, a plank with the date."),
                        Pick("wave", "fact:survey_name;item:parchment", "Name it after the party? A sheet, for the deed. It is a very good way to be remembered: on a chart, in a very small corner.")),
                    "An island is only a very large rock with a very good story."),
                Telling("survey", 3, "halvard", "A lamp for the new island", 6, "dusk", "",
                    ["A new island, a new lamp. A small one, a lantern on a post. They have asked me to light it. I climbed down from the tower. It is the first time in twenty years.", "?fact:survey_claim|Ottoline put up the plank. She gave a speech about trade and friendship that nobody could follow. We cheered all the same.", "?fact:survey_name|The party named it. A long name, with three parts and a hyphen. Ansel wrote it on the chart in his smallest hand.", "I lit it. It was a very small light. It was exactly right."],
                    Ask(
                        Pick("+heart", "fact:survey_end_lamp;points:100", "Light the next one? There will be one. A lamp on every island. It is the only kind of map I trust."),
                        Pick("laugh", "fact:survey_end_lamp;item:lamp_oil:3", "Oil, for the new keeper. Three bottles. It is the kindest thing I know to give a lamp.")),
                    "A chart is only a ledger of the lights we have lit.")),
            Saga("return", "A Sailor Comes Home", ["ottoline", "isolde", "mags"],
                Telling("return", 1, "mags", "A name in the ledger", 4, "afternoon", "tier:2",
                    ["A name came up in the harbour ledger. Last seen, eleven years ago. Marked: lost at sea. A man, a sailor, a very old debt.", "@isolde Corran. He was my first mate. He went over the side in a gale. We looked for three days.", "@ottoline He is not lost. I met him in the south, in a harbour with a very bad smell and a very good bakery. He sent word."],
                    Ask(
                        Pick("+heart", "fact:return_tell;points:60", "Tell Isolde? Gently, over tea? A captain should hear it from a friend, not a ledger."),
                        Pick("laugh", "fact:return_wait;skill:fishing:40", "Let him tell her himself? A first mate returning is a thing to be seen, not announced. I like that."),
                        Pick("lookout", "fact:return_tell", "A long look at the ledger? The line has a small smudge. A thumb. Someone has been looking at this name for a long time.")),
                    "A name is only a very long wait with a number on it."),
                Telling("return", 2, "isolde", "The harbour at noon", 4, "midday", "",
                    ["He came in on the noon tide. A small, weathered man with a seabag and a beard like a hedge. He stood at the end of the pier and did not move.", "?fact:return_tell|You had told me, and I was ready. I stood very straight. I did not cry until he spoke. Then I did, loudly.", "?fact:return_wait|You had kept it secret, and the surprise was total. I dropped the rope. I said a word I will not repeat.", "@mags I have written him back into the ledger. In pencil. I will go over it in ink when the shock wears off."],
                    Ask(
                        Pick("+heart", "fact:return_welcome;points:60", "Throw a welcome? A feast, a song, a very big pot? He has been gone eleven years. He is owed an arrival."),
                        Pick("wave", "fact:return_quiet;item:ship_biscuit", "Let him be, a day or two? A man who has been lost deserves a quiet dock. A biscuit, for the first night.")),
                    "A friend who comes back from the dead is only late."),
                Telling("return", 3, "ottoline", "What the sailor brought", 6, "dusk", "",
                    ["Corran has a chest. He has carried it eleven years. He would not open it, in case it spoiled. He opened it for us tonight.", "?fact:return_welcome|At the feast, in front of everyone, with the whole harbour watching. Inside: eleven years of letters, unsent, tied in twine.", "?fact:return_quiet|On the quiet second night, by the harbour fire. Inside: eleven years of letters, unsent, tied in twine.", "Every one to Isolde. Every one beginning: Captain. And every one ending: I am sorry I fell."],
                    Ask(
                        Pick("+heart", "fact:return_end_letters;points:100", "Read one, aloud, with them? It is a long evening, and the best I can remember. The tea is cold. Nobody minds."),
                        Pick("laugh", "fact:return_end_letters;item:doubloon", "A doubloon, from the chest. He says it is the only treasure he found. It was for her. She says it is for you.")),
                    "A sailor's return is the best trade there is: a debt, in exchange for a hug.")),
        ];
}
