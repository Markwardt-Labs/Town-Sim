namespace Markwardt.TownSim;

/// <summary>The personal stories of Mags, Tobias, Isolde, Brindle, Fenna and Ottoline.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> IslandStories()
        =>
        [
            Story(
                "mags",
                "A Column for Friends",
                Shelves(("ship_biscuit", 60)),
                Chapter(
                    "mags", 1, "The ledger", 2, "afternoon",
                    ["One. Two. Three. Four hundred and twelve biscuits. I count them twice and say the number aloud.", "The ledger has a column nobody sees. At the far right. Headed 'owed in kindness'.", "You are not in it yet. I will not say whether that is good or bad."],
                    Ask(
                        Pick("+heart", "item:ship_biscuit", "You did not ask to see it. That is how a name gets into the column. Take a biscuit. Not a gift. A loan. Repay it in kind."),
                        Pick("laugh", "skill:cooking:50", "Laugh. I charge extra for it, normally. Today, free. Count that."),
                        Pick("lookout", "lore:mags_lore", "A look at the hold. Good. Come, I will show you what is down there.")),
                    "Written down. Four hundred and twelve, less one."),
                Chapter(
                    "mags", 2, "Short by one", 6, "midday",
                    ["The count is short. One biscuit. Gone from a sealed crate, in a locked hold.", "It is not the biscuit. It is the principle. It is also, a little, the biscuit.", "I have narrowed it to two suspects. One is a gull. The other is me, hungry, at three in the morning."],
                    Ask(
                        Pick("+heart", "points:100", "It was me. I knew it. You kept a straight face, and I thank you. Written down: 'owed, one biscuit, to myself.'"),
                        Pick("wave", "skill:fishing:40", "A wave at the gull! Good. It deserves it. Throw it a crust."),
                        Pick("dance", "item:doubloon", "A dance? In the hold? Fine. Here, a coin. It is the only coin I have ever given away.")),
                    "I hate an unbalanced book. I hate it less with company."),
                Chapter(
                    "mags", 3, "The new column", 8, "dusk",
                    ["I added a column. Left of the others. 'People.' You are in it.", "No number. A line, drawn by hand. It does not add up. I find I do not mind.", "Take a biscuit. Take two. I will write them down tomorrow, or never."],
                    Ask(
                        Pick("+heart", "stock:ship_biscuit", "Then it is settled. I will keep biscuits on the shelf, at a fair price, for anyone who needs to carry a meal a long way."),
                        Pick("wave", "item:ship_biscuit", "A wave for the quartermaster. Right. Eat, and be well.")),
                    "Count me as a friend. Do not tell the sea-lawyers.")),
            Story(
                "tobias",
                "Steady Hands",
                [],
                Chapter(
                    "tobias", 1, "Clean water", 2, "dawn",
                    ["Wash your hands. Properly. Between the fingers. Count to twenty.", "Most deaths at sea are small. A cut, a bad cup, a rumor of fever. A wash prevents most of them.", "I say this every morning. No one thanks me. That is how you know it works."],
                    Ask(
                        Pick("+heart", "item:moss_poultice", "You washed. Good. Take a poultice. Moss, honey, a little patience."),
                        Pick("laugh", "skill:combat:40", "Laugh at the washing? Fine. Laugh with clean hands."),
                        Pick("lookout", "lore:tobias_lore", "A look at the horizon. Yes. A surgeon's habit. Let me tell you why.")),
                    "A fresh cup and a clean cloth. That is the whole of medicine."),
                Chapter(
                    "tobias", 2, "The one I could not save", 6, "night",
                    ["There was a boy. Sixteen. A fall from the rigging. I had him for six hours.", "I kept talking. Jokes, mostly. That is my way. He laughed once. Then he did not.", "I joke about death so no one else has to. I am not joking tonight."],
                    Ask(
                        Pick("+heart", "points:110", "You did not tell me it was not my fault. Thank you. It is easier to carry when someone lets it be heavy."),
                        Pick("lookout", "skill:cooking:50", "Quiet is right. Pour the tea. Do not speak. Sit."),
                        Pick("wave", null, "A wave? ...Yes. He waved. At the end. I had forgotten.")),
                    "I will make the tea myself. Stay a while."),
                Chapter(
                    "tobias", 3, "A new apprentice", 8, "midday",
                    ["There is a boy at the dock. Eager, nervous, hands that shake. He wants to be a surgeon.", "I told him to wash. He asked why. I said, so no one has to wait on you.", "He is trying. I am teaching. It is the best thing I have done in years."],
                    Ask(
                        Pick("+heart", "item:health_potion", "You will vouch for him? Wonderful. Take this, the first from his hand. It is a little weak. It is entirely his."),
                        Pick("wave", "skill:foraging:40", "A wave for the apprentice. He saw. He is beaming.")),
                    "The jokes have gone quiet. That is all right. The hands are steady.")),
            Story(
                "isolde",
                "Captain Without a Crew",
                [],
                Chapter(
                    "isolde", 1, "A speech to the gulls", 2, "dawn",
                    ["Good morning, my loyal crew! Good morning, rigging! Good morning, the mizzen mast, that I love like a sister!", "...No one is here. I know. I give the speech anyway. A captain does not start the day without one.", "Do not tell anyone I was practicing."],
                    Ask(
                        Pick("+heart", "points:90", "You clapped? You actually clapped! Oh, I could weep. I will, later, in private."),
                        Pick("laugh", "skill:combat:50", "Laugh, then. I am ridiculous. I contain multitudes of ridiculous."),
                        Pick("dance", "lore:isolde_lore", "A dance! A hornpipe! Oh, yes. Come, I will tell you how I lost them.")),
                    "You shall have the first mate's hat. When I find one."),
                Chapter(
                    "isolde", 2, "The hiring", 6, "midday",
                    ["I am hiring. A crew of one. Experience: none required. Pay: dubious. Danger: a good deal.", "You do not have to say yes. Captains do not ask twice. Captains ask once, in a grand voice, and then wait.", "...Well? I am waiting. The grand voice is wearing off."],
                    Ask(
                        Pick("+wave", "item:privateer_bicorne", "Yes! A yes! First mate, welcome aboard. Take the hat. It was mine before I was a captain."),
                        Pick("heart", "points:100", "A kind word is a signed contract, in my book. Done."),
                        Pick("lookout", "skill:fishing:50", "A look at the sea. Good. That is the first duty. Look, always.")),
                    "Orders: eat well, sleep sound, and look cheerful. No muster until dusk."),
                Chapter(
                    "isolde", 3, "The tide, turned", 8, "dusk",
                    ["I told the gulls everything. The loneliness, the ship I lost. They did not care.", "It was a relief. I felt lighter than I have in ten years. Then you came, and the whole crew arrived.", "I do not know how a crew of one counts as a full ship. But it does."],
                    Ask(
                        Pick("+heart", "item:ancient_coin", "Then take the first coin I ever won. A privateer is only a scavenger with better manners, and I would like you to keep the proof."),
                        Pick("dance", "item:doubloon", "A dance to close the day! A hornpipe, with dignity. Take a coin.")),
                    "The sea is wide. The company is just right.")),
            Story(
                "brindle",
                "Bitter Things",
                Shelves(("bog_tea", 440)),
                Chapter(
                    "brindle", 1, "The first crumb", 2, "midday",
                    ["I taste a crumb of everything first. If it is bitter, I respect it. If it is sweet, I suspect it.", "That is not a metaphor. Yesterday a very sweet berry tried to kill me.", "I will live. I always do. Something about spite."],
                    Ask(
                        Pick("+heart", "item:bog_myrtle", "You warned me? Bold of you. I do not like to be warned. Here, a sprig of myrtle. Do not mention it."),
                        Pick("laugh", "skill:foraging:60", "Laugh, then. It is a plant. It cannot hurt your feelings."),
                        Pick("lookout", "lore:brindle_lore", "A look at the thicket. Fine. Come, I will show you what the bitter ones are for.")),
                    "Do not thank me. I am mortified by thanks."),
                Chapter(
                    "brindle", 2, "The ledger of leaves", 6, "afternoon",
                    ["Four thousand and eleven plants. I have met every one. I have forgotten the name of the last.", "It had a little white flower and a smell like wet iron. I lost the page. I could not stand it.", "Help me find it. Not for the book. For the flower."],
                    Ask(
                        Pick("+heart", "points:100", "You found a white flower! It is not the one. It is nearly. Add it to the book, and give me the page."),
                        Pick("wave", "skill:foraging:70", "A wave to the thicket. I do not do that. Fine. Once."),
                        Pick("dance", "item:wisp_dust", "A dance in the bog? Careful. Hold this, it glows, it keeps the mud off.")),
                    "Four thousand and twelve. A good day. A small, bitter, perfect day."),
                Chapter(
                    "brindle", 3, "A cure for the long dark", 8, "dusk",
                    ["I have been chewing a leaf for a week, and my eyes have not tired in the dark.", "It is a bitter, rough, unpleasant leaf. It is wonderful. Do not smile.", "I will not sell it widely. I will sell it fairly. It deserves respect."],
                    Ask(
                        Pick("+heart", "stock:bog_tea", "Then I will brew it into a tea, and sell it cheap. Bitter things should be easy to bear."),
                        Pick("wave", "item:bog_tea", "A wave. Right. Here, a cup. Do not ask what is in it.")),
                    "I did not expect a friend. I will log it as an anomaly.")),
            Story(
                "fenna",
                "The Kettle by the Door",
                Shelves(("mint_tea", 80)),
                Chapter(
                    "fenna", 1, "Sit down first", 2, "dawn",
                    ["Sit. Sit. Before you say a word. Tea.", "I never ask what is wrong until the cup is in the hand. A person tells it differently with warm fingers.", "Now. What is the ache? The body, or the other one?"],
                    Ask(
                        Pick("+heart", "item:mint_tea", "The other one? Ah. Drink slowly. I will listen until the cup is empty, and then I will pour another."),
                        Pick("laugh", "skill:cooking:40", "A laugh! It is nothing, then, or everything. Drink."),
                        Pick("lookout", "lore:fenna_lore", "Quiet is an answer, too. Let me tell you why I keep the kettle on.")),
                    "Come back whenever. There is a chair."),
                Chapter(
                    "fenna", 2, "The chair by the door", 6, "night@house_fenna",
                    ["I sleep in the chair by the door. In case somebody knocks.", "Last winter, somebody did. A girl, half frozen, with a baby. I had a kettle and a blanket and nothing else.", "She stayed three days. She left a drawing. It is on the wall."],
                    Ask(
                        Pick("+heart", "points:110", "You looked at the drawing for a long time. Thank you. It is a very bad drawing. It is my favorite thing."),
                        Pick("wave", "skill:foraging:50", "A wave to the door. Fine. Whoever is there, come in."),
                        Pick("dance", null, "A dance at night? Mind the kettle. ...Oh, go on.")),
                    "I will sit up a while. You can have the other chair."),
                Chapter(
                    "fenna", 3, "Looking after the carer", 8, "dusk",
                    ["I am tired. I do not say it. A healer does not. But I am tired, and I have not sat down in two days.", "Someone has to tell me to stop. Someone has to put the kettle in my hands and say, now you.", "I am not good at being told. I am practicing."],
                    Ask(
                        Pick("+heart", "item:lotus_balm", "You made me tea. You poured it. You put the cup in my hand. Take this balm, for your own aches. I will be fine. I am being fine, here, with you."),
                        Pick("lookout", "stock:mint_tea", "Quiet, a blanket, a chair. Good. I will keep a kettle for anyone who needs one.")),
                    "I sleep better, knowing someone knows how to pour.")),
            Story(
                "ottoline",
                "One Coin Over",
                Shelves(("croc_hide", 200)),
                Chapter(
                    "ottoline", 1, "The going rate", 2, "midday",
                    ["The going rate for a croc hide is eighty. I paid eighty-one. I wrote the extra coin down as weather.", "It is a little ritual. A trader who never pays over cannot sleep.", "I will not say what the coin buys. It is not goods."],
                    Ask(
                        Pick("+heart", "item:croc_hide", "You do not ask. Then you know what it is. Take a hide, no charge. Write it down as weather."),
                        Pick("laugh", "skill:combat:50", "Laugh. I price those, too. Today the laugh is free."),
                        Pick("lookout", "lore:ottoline_lore", "A look at the scales? Good eyes. I will tell you what I weigh.")),
                    "Never ask where a hide came from. Always know."),
                Chapter(
                    "ottoline", 2, "A bad trade", 6, "afternoon",
                    ["I made a bad trade. A bag of coins for a bag of stones. I counted it twice before I signed.", "Someone out-haggled me. I am furious. I am delighted. I want to meet them.", "Do you know who it was? A person who haggles that well must be lonely."],
                    Ask(
                        Pick("+wave", "points:80", "You grin. It was you! No, it could not be. It was someone who smiled like you. Oh, I will find out."),
                        Pick("heart", "item:ancient_coin", "A kind word for the loser. Take this coin, the one that cost me the most."),
                        Pick("dance", "skill:farming:30", "A dance at the market! Oh, the crowd. Good for business.")),
                    "Next time, I charge for the lesson."),
                Chapter(
                    "ottoline", 3, "Plunder, honestly come by", 8, "dusk",
                    ["I have been pricing everything for forty years. The gifts, the sunsets, the weather.", "Today I could not price the evening. I stood there, with a ledger, and did not write a number.", "It is a little frightening. And free."],
                    Ask(
                        Pick("+heart", "recipe:scavenger_ring", "Then take the pattern of a ring, one I have kept for years. Hide, scale and a bit of silver. A good trader takes what is left behind, and a bit more.", "It is not the going rate. It is a present."),
                        Pick("wave", "stock:croc_hide", "A wave to the sunset. I will put hides on the shelf. At a price I cannot justify.")),
                    "One coin over, always. I will write it down as you.")),
        ];
}
