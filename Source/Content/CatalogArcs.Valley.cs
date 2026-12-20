namespace Markwardt.TownSim;

/// <summary>The personal stories of Rowan, Marigold, Bram, Pell, Hazel and Elowen.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> ValleyStories()
        =>
        [
            Story(
                "rowan",
                "The Crooked Shelf",
                Shelves(("bench", 110)),
                Chapter(
                    "rowan", 1, "A level shelf", 2, "dawn",
                    ["Look at that shelf. Level, plumb, square. Dull as a ditch.", "I cut the last board hungry. Measured it twice and it was still an inch short. Hungry hands lie, I have learned.", "So I ate first and cut again. Now it is perfect, and I miss the crooked one."],
                    Ask(
                        Pick("+heart", "item:pencil_stub", "Keep the crooked one? Fair. Here, my old pencil. It has drawn every honest line in this town and one dishonest one.", "Do not ask which."),
                        Pick("laugh", "skill:cooking:50", "A joke about crooked shelves. I will allow it. Eat first, then laugh, I say.", "Here, a crust. Chew while you work."),
                        Pick("lookout", "lore:rowan_lore", "Quiet is the right answer to a shelf. Let me tell you where the first one stood.")),
                    "Level is easy. Honest is harder. Come back when the light is better and I will show you a bench I cannot finish."),
                Chapter(
                    "rowan", 2, "The unfinished bench", 6, "afternoon",
                    ["This bench. Six weeks. I cannot finish it.", "Every board is true. Every joint is tight. But I keep thinking of someone sitting on it, and I put the plane down.", "That is the whole confession. A carpenter who is afraid of a bench."],
                    Ask(
                        Pick("+wave", "points:80", "Sit on it. Go on. See? It holds. It was always going to hold.", "I will finish it tonight, with company in mind. Yours."),
                        Pick("dance", "skill:foraging:40", "No dancing on the bench, it is not finished. ...Dance beside it, then."),
                        Pick("lookout", null, "You are right to look away. Carpenters should be heard, not seen blushing.")),
                    "Thank you for letting me be bad at something in front of you."),
                Chapter(
                    "rowan", 3, "A seat at the square", 8, "dusk",
                    ["I finished it. Set it in the square this morning, facing the well.", "@marigold It is too hard, Rowan.", "@pell It creaks. I like it.", "Both sat there an hour. That is what I wanted. A thing built so people have to stop."],
                    Ask(
                        Pick("+heart", "stock:bench", "Then I will keep a few on the shelf. Anyone who can sit still for me can have one. The first line is carved in your name.", "Now I have said a sentimental thing. I will measure something to feel better."),
                        Pick("wave", "item:pencil_stub", "Another pencil stub. I have a drawer of them. Each is a day I did not cut my thumb.")),
                    "There is a place for you on it any dusk you like. I will bring the broth.")),
            Story(
                "marigold",
                "Talking to Turnips",
                Shelves(("sunflower_seeds", 110)),
                Chapter(
                    "marigold", 1, "The sulking row", 2, "dawn",
                    ["My third row of parsnips will not speak to me. Not a sprout. They sulk.", "I told them the weather was a mean one and they should lean on each other. Nothing.", "Do you think plants can hold a grudge? Be honest. I will not take it personally. I will take it very personally."],
                    Ask(
                        Pick("+heart", "points:70", "Tell them yourself? Oh, that is good. Row three, gather round, someone has come to apologize on my behalf."),
                        Pick("laugh", "skill:farming:50", "You laughed at my parsnips. They heard that. Watch them sprout out of spite."),
                        Pick("dance", "item:daffodil", "A dance for the garden! Here, a daffodil, they are shameless showoffs and delighted to be asked.")),
                    "If they come up by Thursday, I am telling everyone it was my doing."),
                Chapter(
                    "marigold", 2, "The prize pumpkin", 6, "midday",
                    ["Hazel entered a pumpkin. Hazel! Hazel names her pumpkins. They do not win, they are loved.", "I have a better one. I know I have. I have fed it, sung to it and eaten nothing but its leaves for the cause.", "...Not the leaves. I ate bread. I am very tired of bread. Hunger makes a woman competitive."],
                    Ask(
                        Pick("+heart", "points:80", "Share it with the town and lose? ...Yes. Yes, you are right. A pumpkin that feeds everyone is the real prize."),
                        Pick("lookout", "lore:marigold_lore", "Quiet and a long look. You see more than my judges. Here is what I never told them."),
                        Pick("wave", "item:pumpkin_pie", "A wave? Well. I do not know what that means, but have a slice of pie. I baked it in a fit of nerves.")),
                    "Whatever the judges say, I grew something that makes me proud. That is a better ribbon."),
                Chapter(
                    "marigold", 3, "Seeds for everyone", 8, "dusk",
                    ["I have been saving seed. Not the buying kind. The saving kind, from the best plant of every year.", "Forty years of my family's best, in this tin. I want it to outlive the tin.", "So I am asking you to hold some. You do not have to plant them. Just keep them somewhere warm and dry."],
                    Ask(
                        Pick("+heart", "stock:sunflower_seeds", "You will? Oh. Then they are not just mine any longer. I will put the sunflowers on my shelf for everyone as well.", "I am going to go cry in the cabbages, if you do not mind."),
                        Pick("wave", "item:four_leaf_clover", "Here, a clover. Found it on the day my mother died. It has been waiting for the right hands.")),
                    "Plant them. Please. And talk to them. They like to hear how it is going.")),
            Story(
                "bram",
                "The Jar of Nails",
                [],
                Chapter(
                    "bram", 1, "A straight nail", 2, "dawn",
                    ["Pull up a stool. Mind the sparks.", "I have been straightening nails since before you could hold a hammer. Most go back in the jar bent.", "I set one on the anvil this morning and could not bring myself to strike it. Do not ask. I am looking at it."],
                    Ask(
                        Pick("+heart", "item:iron_poppy", "You hold your tongue and let me look at a nail. That is a friend, I think. Take this. I made it last winter. It is not for sale and I will not explain it."),
                        Pick("laugh", "skill:mining:50", "Laugh at a nail, then. The nail has seen worse. Go, swing a pick. It will do you more good than I can."),
                        Pick("lookout", "lore:bram_lore", "Gone quiet, have you? I know. Come, I will tell you why I count them.")),
                    "The anvil does not mind. It never has."),
                Chapter(
                    "bram", 2, "A page, read aloud", 6, "night@house_bram",
                    ["Shut the door. Sit.", "I wrote something. Three lines. I would like you to hold the lantern and say nothing while I read.", "I am a smith. I do not do this. My hands are shaking and it is only paper."],
                    Ask(
                        Pick("+heart", "points:90", "...It is not good. It is not bad. It is mine. Thank you for the lantern and the quiet.", "Nobody has held a light for me in thirty years."),
                        Pick("wave", "skill:combat:40", "No applause. Wave and be done. Good. Now I can work."),
                        Pick("dance", null, "Do not dance in the forge. I will pretend I did not see it.")),
                    "If you tell Rowan, I will never forge you another hinge. I will deny it. I will deny it at length."),
                Chapter(
                    "bram", 3, "The plates", 8, "afternoon",
                    ["Sable came by about hide and plate. The wardens want something that turns a blow.", "I said no swords. She said not swords, then. Mail. Something that keeps a body whole.", "...I have not stopped thinking about it. A thing made to protect. I could make that. I think I want to."],
                    Ask(
                        Pick("+heart", "recipe:plated_vest", "Then here is the first one. Plate scrap, riveted and layered. Take the pattern. It is the only thing I have ever forged that I hope is never needed.", "Bring me the scrap from the plated ones in the mine. I will do the rest."),
                        Pick("lookout", "item:iron_bar", "Quiet is fine. Take this bar. It is the first one I did not turn into something sharp.")),
                    "Mind the sparks on your way out. And mind yourself.")),
            Story(
                "pell",
                "Dead Letters",
                Shelves(("rope", 30)),
                Chapter(
                    "pell", 1, "A letter with no address", 2, "midday",
                    ["Postscript first: I have a letter with no address.", "It has been in my bag eleven weeks. I tried the market, the well, the mine rail. No luck.", "It is blank on the front. Warm in the hand. I think someone wrote it and lost their nerve before the name."],
                    Ask(
                        Pick("+heart", "item:postmark_stamp", "Then we keep it between us? You are a good one. Take my second stamp. It has been to every door in the valley but two.", "The two I will not name. P.S. I did read it. Do not tell."),
                        Pick("lookout", "lore:pell_lore", "A look-out! Good. Someone is bound to be watching for it. I will tell you what I think it says."),
                        Pick("laugh", "skill:foraging:40", "You laugh, and I laugh. Come along, I will show you a faster way up the ridge to deliver the next one.")),
                    "P.P.S. Thank you for listening."),
                Chapter(
                    "pell", 2, "The wrong birthday", 6, "afternoon",
                    ["P.S. I remember every address and no birthday but my own.", "Today is the day I got the wrong one. Told Juniper hers was tomorrow. She cried on the spot, and then laughed, and then fed me soup.", "Hunger makes my memory worse. I skipped lunch for the route. See where it gets me."],
                    Ask(
                        Pick("+wave", "points:80", "You will remind me? Oh, that is a relief. I will write them all on my cuff."),
                        Pick("heart", "stock:rope", "Then I can stock a few things. Take a coil of rope, and I will keep some for anyone who wants to send a parcel."),
                        Pick("dance", "skill:cooking:40", "A dance to apologize! Good thinking. Here, share my crackers.")),
                    "P.S. You are on the list now. Not the address list. The other one."),
                Chapter(
                    "pell", 3, "The letter that found a door", 8, "dusk",
                    ["P.S. The blank letter has an address.", "I did not find it. I read it again by the lamp, and the writing had been on the inside the whole time. It was for me.", "A friend I made when I was twelve. They moved away and they said they wished they had said goodbye properly."],
                    Ask(
                        Pick("+heart", "item:postmark_stamp", "You will carry my answer? There. Wax and all. I have never needed a courier before."),
                        Pick("wave", "skill:fishing:30", "A wave goodbye, for them. Yes. Good. That is the answer.")),
                    "P.S. I have never been so glad to be out of breath.")),
            Story(
                "hazel",
                "The Bell Cow",
                [],
                Chapter(
                    "hazel", 1, "The missing bell", 2, "dawn",
                    ["The bell is gone. The old brass one off Clementine, the first cow I ever had.", "I have looked in every stall, every pail, the hay. Not a clang.", "I have been up since four, no breakfast, and I am very close to naming a thief. A fox, maybe. A cheeky fox."],
                    Ask(
                        Pick("+heart", "item:hazel_bell", "You found it in the hay loft? Of course! Hush, do not tell her I snorted when I laughed. Keep her old spare bell, I have two now."),
                        Pick("lookout", "skill:foraging:50", "A good look-out. You see more than a rancher half awake. Come, we will check the boar run."),
                        Pick("laugh", "lore:hazel_lore", "A laugh! I snort when I do it. Hush. Let me tell you about the real Clementine.")),
                    "Breakfast now. A rancher with no breakfast is only half a rancher."),
                Chapter(
                    "hazel", 2, "A calf out of season", 6, "night",
                    ["She is early. A calf, in the dead of the night, and the weather turning.", "Hold the lantern. Not there, lower. There. Hands steady, you will do.", "I have done it a hundred times. I am shaking like a first-timer."],
                    Ask(
                        Pick("+heart", "points:100", "It is up! Look at it wobble! Name it? ...No, I always name them myself. But you may suggest one."),
                        Pick("wave", "skill:farming:60", "A wave for a calf. It is a fine welcome. Mind the hay, it will not stay put."),
                        Pick("dance", "item:large_milk", "Dancing in the barn at midnight? Yes! Have some milk, too.")),
                    "No sleep for either of us now. I will stay up with her. Thank you for staying with me."),
                Chapter(
                    "hazel", 3, "Lunch for the long day", 8, "midday",
                    ["The wardens have been after me to feed a long haul on the roads. A lunch that does not spoil.", "A pail, with a good stew in it, and a lid that holds. Something a hungry person can reach for when their stomach is empty and their hands are full.", "I have the idea. I have never been a tinsmith."],
                    Ask(
                        Pick("+heart", "recipe:lunch_pail", "Then here is how it goes. A tin pail, a lid that clicks, and a promise: it will open itself when the belly goes empty. I tinkered with Tamsin. It works.", "Pack it with the best dish you have. It will be eaten in time."),
                        Pick("wave", "item:hazel_bell", "A wave for luck, then. Take the bell for the road. If it rings, I will come.")),
                    "I always wanted to feed people who could not stop to eat. Now I have.")),
            Story(
                "elowen",
                "The Last Leaf",
                Shelves(("glowcap", 90)),
                Chapter(
                    "elowen", 1, "A leaf out of season", 2, "dawn",
                    ["Hush. Look at this. A fern in winter. Curled, green, not a frost mark.", "I have known this hollow thirty years. It does not do this. Something is keeping it warm.", "I would tell you what, but I have only a guess, and I do not like to name a guess aloud."],
                    Ask(
                        Pick("+heart", "item:pressed_sprig", "You looked and you did not touch. Thank you. Here, a pressed sprig from last year's. It remembers warmth."),
                        Pick("lookout", "skill:foraging:60", "Good eyes. Show me a plant I have missed, and I will make you a tea of it."),
                        Pick("wave", "lore:elowen_lore", "A wave to the fern? Yes. Let me tell you what the fern told me.")),
                    "Come again when the light has lengthened. It will have an answer by then."),
                Chapter(
                    "elowen", 2, "Seven teas", 6, "dusk",
                    ["I brew seven teas. One for each ache. Sleep, heat, cold, fear, hunger, grief, and the seventh.", "The seventh has no name. I make it when someone I love is far away.", "I am making it now. You may sit. You may not ask for whom."],
                    Ask(
                        Pick("+heart", "item:mint_tea", "You sat and you did not ask. That is the whole of the seventh tea, in truth. Take a cup for the road."),
                        Pick("laugh", "skill:cooking:50", "Laugh and drink. It is allowed. The seventh tea is only the saddest on its first cup."),
                        Pick("dance", null, "A dance! Well. The tea is not so sad after all.")),
                    "Whoever it is, they will drink the next one with me."),
                Chapter(
                    "elowen", 3, "The warm hollow", 8, "dawn",
                    ["The fern is thriving. I found what keeps it warm. A seam of old heat, under the roots, no deeper than a spade.", "It could be dug. It could be a bath, or a forge, or a hearth for the whole town.", "Or it could be left. I have never been so unsure what a plant would want."],
                    Ask(
                        Pick("+heart", "item:glowcap", "You say leave it? So do I. We will tell no one but those who need to know. Take this glowcap, the first of its seed.", "Winter in the hollow will be kind to anyone who knows to look."),
                        Pick("wave", "stock:glowcap", "A wave to the future, then. Let it grow. I will keep a little glowcap for sale to those who can keep a secret.")),
                    "Thank you. I do not ask the plants anything I would not ask myself.")),
        ];
}
