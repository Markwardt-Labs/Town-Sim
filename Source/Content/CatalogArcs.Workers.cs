namespace Markwardt.TownSim;

/// <summary>The personal stories of Orrin, Samira, Ione, Lark, Odile and Teasel.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> WorkerStories()
        =>
        [
            Story(
                "orrin",
                "Rival Hammers",
                [],
                Chapter(
                    "orrin", 1, "Whose wall is straighter", 2, "midday",
                    ["Bram says his gate is the truest line in the valley. Bram knows iron. Bram does not know walls.", "A mountain saying: a wall is only as straight as the man who laid it, and half the men lie.", "I may have made that up. I have never been challenged on it."],
                    Ask(
                        Pick("+heart", "item:granite", "You will judge it fair? A brave fool. Here, a good block. Lay it with care and call it ours."),
                        Pick("laugh", "skill:mining:60", "Laugh at the saying, laugh at the wall. Come on, put your back into the next stone."),
                        Pick("lookout", "lore:orrin_lore", "Quiet. Good. Run your hand along it. I will tell you how the mountain taught me.")),
                    "I will tap every stone for you. You will hear which ones are lying."),
                Chapter(
                    "orrin", 2, "The contest", 6, "afternoon",
                    ["It is on. Bram's gate against my wall. The town will judge. Tamsin has made charts.", "I do not care who wins. I care a little. I have cared since breakfast. I skipped it, so I care sharper.", "My knee says rain. My knee has been wrong, but only about the day."],
                    Ask(
                        Pick("+heart", "points:90", "You will say it is a draw? Truly? That is the kindest thing a rival's friend could say."),
                        Pick("wave", "skill:mining:70", "You wave at the crowd. They wave back. This is a good town."),
                        Pick("dance", "item:geode", "A dance on the wall! Mind the capstone. Here, a geode, for the courage.")),
                    "The wall stands. The gate stands. That is enough winning for one day."),
                Chapter(
                    "orrin", 3, "A ring for a prospector", 8, "dawn",
                    ["I have been reading the rock for sixty years. A seam shows in how the dust lies.", "Any fool can swing a pick. A good ear for the vein is a rarer thing.", "I want to leave that in a thing you can wear. Not a map. A feeling."],
                    Ask(
                        Pick("+heart", "recipe:prospector_ring", "Then take the pattern for a ring. Gold, a bit of steel, a splinter of vein. Wear it and now and then the rock gives a little more than it means to.", "Bring me the first nugget you find with it. I will not say anything. I will smile on the inside."),
                        Pick("lookout", "item:lodestone", "You look at the ridge. Right. Take this lodestone. It remembers the north when you forget.")),
                    "The mountain was kind to me. Now it is your turn.")),
            Story(
                "samira",
                "The Last Page",
                Shelves(("saffron", 400)),
                Chapter(
                    "samira", 1, "A ledger with a gap", 2, "afternoon",
                    ["Forty years of accounts, every coin, every camel. And one blank line.", "I never wrote down what I paid for the compass. I remember that I paid for it, and I remember it was not money.", "Do not ask. Haggle for something else."],
                    Ask(
                        Pick("+heart", "item:old_compass", "You did not ask. That is the best bargain I have made all year. Take the compass. It has already pointed me home."),
                        Pick("laugh", "skill:fishing:30", "Laugh. I have been waiting for it. Now tell me the price of a laugh in a good market."),
                        Pick("lookout", "lore:samira_lore", "A long look at the road. Good. Come, I will tell you where I wanted to go.")),
                    "Sit by the stall and keep the fire. I always liked a witness."),
                Chapter(
                    "samira", 2, "The caravan that did not come", 6, "dusk",
                    ["A caravan was due. It has not come. I counted the days twice.", "I have sent riders. I have lit the beacon. I sit here, doing sums, the way I do when I am afraid.", "A good friend would sit beside me and not do any sums."],
                    Ask(
                        Pick("+heart", "points:100", "Beside me. Good. That is the first free thing I have accepted in a decade."),
                        Pick("wave", "skill:farming:30", "A wave to the road. A wave to the dust. Let us wave until they see it."),
                        Pick("dance", "item:desert_rose", "A dance at dusk! They will see it from miles off. Here, a desert rose, from the first caravan I ever led.")),
                    "They will come. Or they will not. Either way, I am not alone tonight."),
                Chapter(
                    "samira", 3, "The blank line", 8, "dawn",
                    ["They came, at last, in the first light, thin and tired and singing. Every one.", "I wrote it down. The whole of it. Then I turned to the blank line and I filled that, too.", "It says: paid in full, one compass, one friend left behind. I never paid it back. I never found them."],
                    Ask(
                        Pick("+heart", "stock:saffron", "Take some saffron, then. Sit and hear a little of what we crossed. I will put some on the stall for anyone who wants the road in their cooking."),
                        Pick("lookout", "item:doubloon", "You see the horizon. Good. Take a coin. It is the only thing I ever won off a pirate.")),
                    "A ledger is a story that adds up. Thank you for helping me add.")),
            Story(
                "ione",
                "The Star That Came Back",
                Shelves(("star_shard", 300)),
                Chapter(
                    "ione", 1, "A light that should not be", 2, "night",
                    ["Hush. Third mark above the old oak. Do you see it?", "A star I charted nineteen years ago and lost. It was gone for eleven. Now it is back, brighter.", "Stars do not do that. I have always said they do not do that. I am being corrected."],
                    Ask(
                        Pick("+heart", "item:star_shard", "You see it too! Thank the moon. Take this shard, it came down the winter I stopped looking."),
                        Pick("lookout", "lore:ione_lore", "A good eye. Hold it there, do not blink, and I will tell you what I think it is."),
                        Pick("wave", "skill:foraging:40", "A wave to a star! Ridiculous. Wonderful. Now go and rest, you will want your wits at noon.")),
                    "Come again at the next dark. I will write down what it does."),
                Chapter(
                    "ione", 2, "The long watch", 6, "night",
                    ["I will be here till dawn. If I am asleep when it moves, I will curse myself.", "Sit. Share a blanket. Do not fidget, the lens is delicate.", "Hunger is the great enemy of astronomers. I brought bread. And a flask. I did not bring enough sense."],
                    Ask(
                        Pick("+heart", "points:100", "You stayed. You stayed all night and did not once say you were cold. Unbearable. Wonderful."),
                        Pick("dance", "skill:cooking:50", "Dancing for warmth. Yes, a method I have not tried. Spin slowly."),
                        Pick("laugh", null, "Laugh softly. The sky will hear.")),
                    "It moved at four. Right where I said it would. I did not say I was glad. I said it again, aloud, to no one."),
                Chapter(
                    "ione", 3, "A name for it", 8, "dusk",
                    ["I am writing it into the charts. A star needs a name, and I refuse to use my own.", "I thought of the old words for 'the one who waits'. Too grand. Too plain.", "I would like it to be yours. If you will say a word."],
                    Ask(
                        Pick("+heart", "item:star_shard", "It is done. Your word is in the chart, and no one can take it out. Take another shard, I have more than I can use."),
                        Pick("wave", "stock:star_shard", "I will keep a few shards on the shelf, for anyone who needs a fragment of a sky. At a fair price.")),
                    "A star, a name, a friend. I did not expect to find all three in one year.")),
            Story(
                "lark",
                "The Song With No End",
                [],
                Chapter(
                    "lark", 1, "Three verses and a hum", 2, "afternoon",
                    ["I have a song. Three verses, a chorus, and then a hum, where the last verse ought to be.", "It is the only song I have ever written that I cannot finish. I rhyme everything. And this one will not rhyme.", "I wrote it for someone. I will not say who. I cannot find the last line, because I cannot find them."],
                    Ask(
                        Pick("+heart", "item:lark_whistle", "You hum along? You hum the missing bit? Oh, that is nearly right. Take the whistle, it plays what I cannot."),
                        Pick("laugh", "skill:cooking:40", "Laugh, then. I am dramatic. It is a lark's right. Eat something, the voice needs it."),
                        Pick("dance", "lore:lark_lore", "A dance! The tune takes shape. Let me tell you who it is for.")),
                    "If a line comes to you in the night, shout it out of a window."),
                Chapter(
                    "lark", 2, "A rival ballad", 6, "dusk",
                    ["There is a new minstrel at the inn. Smooth voice, tidy beard, two songs about a horse.", "I am not jealous. I am deeply, theatrically, operatically jealous.", "I will sing a better one. I will sing it so well the horse weeps."],
                    Ask(
                        Pick("+heart", "points:90", "You will cheer? Then I will sing for you and for no one else, and let the horse have the rest."),
                        Pick("wave", "skill:foraging:30", "A wave from the crowd. Yes. That is the whole of the art."),
                        Pick("lookout", null, "A look at the door, in case they leave early? ...You are right. I will sing, whoever stays.")),
                    "I won. I think. The horse sulked."),
                Chapter(
                    "lark", 3, "The last line", 8, "night",
                    ["I found it. Not in a book. In the quiet at the end of the tavern, after everyone had gone.", "It was not a rhyme at all. It was a name. Plain, unadorned, whole.", "I sang it once, to the empty room. Now I will sing it again, to you."],
                    Ask(
                        Pick("+heart", "item:lark_whistle", "A plain song, plainly sung. Take the whistle again, in case you need to call me."),
                        Pick("dance", "skill:combat:30", "You dance. Good. That is what a song is for.")),
                    "Hum it when you pass the well. Someone far off may hear.")),
            Story(
                "odile",
                "No Failures, Only Results",
                Shelves(("health_potion", 220)),
                Chapter(
                    "odile", 1, "A pot that sang", 2, "afternoon",
                    ["Do you hear that? The pot is singing. A high thin note. I did not put in a note.", "It could be the sap. It could be the toad skin. It could be me, I have been told I hum.", "Stir it. No, not clockwise. Counterclockwise. I think. Write it down."],
                    Ask(
                        Pick("+heart", "item:toad_skin", "You stirred it! A result! A beautiful, noisy result. Take this toad skin, the best of last season."),
                        Pick("laugh", "skill:cooking:60", "Laugh, laugh, I do too. Now taste it. No, do not taste it. Smell it."),
                        Pick("dance", "lore:odile_lore", "A dance! The pot approves. Let me tell you what the singing was.")),
                    "I will log it as a success. In pencil. In case."),
                Chapter(
                    "odile", 2, "The eyebrow", 6, "midday",
                    ["The left eyebrow is gone. The right is smoking. It is not a failure, it is a gradient.", "I will grow them back. I always do. Please do not fix my face with a poultice, I want to see what regrows.", "Hunger makes me careless. I skipped lunch and the beaker skipped me."],
                    Ask(
                        Pick("+wave", "points:90", "You wave at the smoke. Good. Now run, please, it is about to do something."),
                        Pick("heart", "item:healing_tea", "A kind word! Take the tea. I made it with my steadier hand."),
                        Pick("lookout", "skill:combat:40", "Look out! Look out! Yes. Duck.")),
                    "Everything is a result. That is the first rule. The second is: wear goggles."),
                Chapter(
                    "odile", 3, "A cure for the long dark", 8, "dusk",
                    ["I have a tonic. For the deep floors, where the dark is a weight and the lamp seems to dim.", "It is not a cure. It is a bridge. It makes the eyes keep what little light there is.", "I tried it on myself. I saw a lamp where there was none. Then I saw a real one. Progress."],
                    Ask(
                        Pick("+heart", "stock:health_potion", "Then take the first bottle, and I will stock the second. Not for sale to the careless. Only to those who ask nicely."),
                        Pick("wave", "item:wisp_dust", "A wave for luck. Here, wisp dust. It glows, a bit, when it is happy.")),
                    "A result is only a failure if no one learns from it. Thank you for learning with me.")),
            Story(
                "teasel",
                "The Unfinished Dress",
                Shelves(("cloth", 960)),
                Chapter(
                    "teasel", 1, "A dress on a form", 2, "afternoon",
                    ["Mind the pins. The dress on the form is not for sale. It is not for anyone. It is only for me.", "I started it twenty years ago. A small thing, size of a girl who was going to be married.", "She was not. I did not finish. Do not tell her mother I still have it."],
                    Ask(
                        Pick("+heart", "points:90", "You looked at it and you did not say sorry. Thank you. Everyone says sorry. It makes the dress heavier."),
                        Pick("lookout", "lore:teasel_lore", "You looked away. Good. A dress deserves privacy. Let me tell you about the girl."),
                        Pick("wave", "skill:farming:30", "A wave. Right. Here, hold the tape. I will measure how far you have come.")),
                    "I apologize to cloth before I cut it. I have not apologized to this one yet."),
                Chapter(
                    "teasel", 2, "The apron for a cook", 6, "midday",
                    ["Juniper came in with a sauce stain and a face. She said her apron was a sack with strings.", "I am a tailor. A tailor does not make sacks with strings. I made her a proper one. With pockets. With a place for the spoon.", "And then I thought: a cook who feels well-dressed cooks better. Is that foolish?"],
                    Ask(
                        Pick("+heart", "recipe:cooks_apron", "It is not foolish. Here is the pattern. A cook who feels the cloth on her back can make a dish stronger than it was. Take it. Sew one for a friend.", "Use linen. And plate scrap in the hem, so it holds its shape."),
                        Pick("laugh", "skill:cooking:50", "Laugh at aprons! Fine. Eat something. A tailor who does not eat makes crooked seams."),
                        Pick("dance", null, "You dance in the shop! Mind the pins. ...It is lovely, actually.")),
                    "Every stitch is a sentence. I am finally writing in plain words."),
                Chapter(
                    "teasel", 3, "Finishing it", 8, "dusk",
                    ["I finished the dress. Last night, by lamp, thread by thread.", "It did not fit a girl any more. It fit no one. It was simply a dress that had waited.", "I hung it in the window. A woman walked past and stopped. She said, 'I would wear that.' I had to sit down."],
                    Ask(
                        Pick("+heart", "item:dye_crimson", "You see? A dress, a window, a stranger. Take this crimson, my last of the good dye."),
                        Pick("wave", "stock:cloth", "A wave to the stranger. I will make more, and put the cloth on the shelf.")),
                    "Sometimes the right size arrives late. That is all right.")),
        ];
}
