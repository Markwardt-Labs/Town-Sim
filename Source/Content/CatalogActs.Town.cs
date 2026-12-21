namespace Markwardt.TownSim;

/// <summary>The second act of the stories of the town's tradespeople and keepers.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<(string Villager, ArcChapter[] Chapters)> TownActs()
        =>
        [
            ("wren",
            [
                Later("wren", "4", "A name for the dog", 8, "dusk", "tier:2",
                    ["He still has no name. I have tried forty. He looks at me as if I had asked him to wear a hat.", "I do not want to choose it for him. It feels like deciding who he is.", "Though I admit I am the only one who has ever asked."],
                    Ask(
                        Pick("+heart", "fact:wren_listen;points:60", "Wait and see what he answers to? Yes. Say words, one at a time, in the evening. Whatever he lifts an ear to."),
                        Pick("laugh", "fact:wren_choose;skill:foraging:40", "Pick one and be firm? Rex? Biscuit? Mr Pemberton? He would hate all three. I like that."),
                        Pick("lookout", "fact:wren_listen", "You look at the dog. He looks at you. This is how names are made.")),
                    "He is on the hearth. He is listening. Say nothing for now."),
                Later("wren", "5", "A name, tried", 8, "dawn", "season:winter",
                    ["He lifted an ear at Ash. Only once. I have said it forty times since and he has not moved.", "?fact:wren_listen|The evenings worked. He has opinions. He likes soft words and hates anything with a hard end.", "?fact:wren_choose|I chose Biscuit. He sat on it, I think, and has been sulking since. The sulk is quite loud.", "Do you think a name has to be right the first time, or can it grow into him?"],
                    Ask(
                        Pick("+heart", "fact:wren_grow;item:bone", "Let it grow? Say Ash and mean it, and see. A bone, from my shelf. He earned it by sulking elegantly."),
                        Pick("wave", "fact:wren_fixed;points:50", "Pick it and be firm? Ash. Ash, come. He did. He is looking at me as if I had won.")),
                    "Ash. Ash. Ash. It is getting easier. It is a good name for a dog who came in from the cold."),
                Later("wren", "6", "Ash, at the gate", 10, "dusk", "fact:wren_listen fact:wren_grow", 1,
                    ["A stranger came to the gate tonight. Ash did not bark. He went out and sat beside them.", "I came out with a lantern and it was an old man, lost, who had followed the smell of the stew.", "Ash led him to the hearth. I did not tell him to. He knew."],
                    Ask(
                        Pick("+heart", "fact:wren_end_guest;points:120", "I think he has been waiting to be useful. A dog that came in from the dark makes a good doorman for those still out in it."),
                        Pick("laugh", "fact:wren_end_guest;item:mushroom_soup", "A dog with a nose for lost people! I will make a double stew. Take a bowl for the road.")),
                    "A gate is only a door that waits. He taught me that."),
                Later("wren", "6b", "A quiet hearth", 10, "dusk", "", 1,
                    ["Ash has the hearth, the rug and the half of my bed he thinks is his. We have worked it out.", "I used to leave the gate open for him. Now I close it. He is in. I am in. That is enough.", "I did not think I would learn to be glad of a latch."],
                    Ask(
                        Pick("+heart", "fact:wren_end_latch;points:100", "Sit with us? The hearth is warm. There is a place for you, next to the dog."),
                        Pick("wave", "fact:wren_end_latch;item:bone", "A bone for him from you? He will remember it. He remembers everything.")),
                    "Some strays come in. Some of us do the choosing.")
            ]),
            ("orrin",
            [
                Later("orrin", "4", "The wall that leans", 8, "midday", "tier:2",
                    ["Bram won, you know. By a hair. The judges said my wall had character. Which is what you say about a wall that leans.", "I have gone back to look at it. It does lean. A finger over the whole length.", "Sixty years laying stone and it took a contest to tell me the truth."],
                    Ask(
                        Pick("+heart", "fact:orrin_rebuild;points:60", "Take it down and begin again? Hm. Yes. Stone by stone. With a friend to hold the line. You will do."),
                        Pick("laugh", "fact:orrin_keep;skill:mining:50", "Keep it as it is? A wall with character. I will carve the words on it. Honest lean."),
                        Pick("lookout", "fact:orrin_keep", "A long look at the wall and no comment. Wise. It would only argue.")),
                    "Walls do not lie. Masons do, a little, for pride."),
                Later("orrin", "5", "Stone by stone", 8, "afternoon", "season:summer",
                    ["It is half down. The old stones are good. It is the lime that was bad, three decades back, and nobody told me.", "?fact:orrin_rebuild|You held the line, as promised. Your hands do not shake. A good mason's hands.", "?fact:orrin_keep|I left it, as you said. But a child climbed it today and fell. It is not a wall for children. I had to do something.", "There is a stone in it I did not lay. Dark, smooth, older than the rest."],
                    Ask(
                        Pick("+heart", "fact:orrin_stone;item:granite", "A stone in the wall that nobody laid? Dig it out, gently. It may be a marker. Bring it to me. Granite for your trouble."),
                        Pick("wave", "fact:orrin_leave;points:60", "Leave it? A mason should respect a stone he did not place. Yes. I will build around it.")),
                    "A wall is just an argument that has been agreed upon."),
                Later("orrin", "6", "The foundation stone", 10, "dusk", "fact:orrin_rebuild fact:orrin_stone", 1,
                    ["The dark stone was a boundary mark. Carved on its underside: the year the valley was first walled, and a mason's mark.", "It was my grandfather's. His, and his father's before him. I had been laying their wall all along.", "I put it back, face up. The wall stands straight. It was never mine to lean."],
                    Ask(
                        Pick("+heart", "fact:orrin_end_mark;points:120", "Put your hand on the mark. It is warm from the day. That is a hundred years of masons saying hello."),
                        Pick("laugh", "fact:orrin_end_mark;item:granite:5", "I am a fourth-generation fool, and proud. Take the granite. It will not lean.")),
                    "A wall is a family, in stone. I did not know I had one."),
                Later("orrin", "6b", "The honest lean", 10, "dusk", "", 1,
                    ["I rebuilt it straight. It looks very fine. It looks like any other wall.", "I carved a small line low on the east end. An honest lean, it says, and the year. For whoever takes it down next.", "A wall should remember its mistakes. Otherwise nobody learns."],
                    Ask(
                        Pick("+heart", "fact:orrin_end_lean;points:100", "Come by in the summer and the lichen will be in. We will sit and call it handsome."),
                        Pick("wave", "fact:orrin_end_lean;item:granite", "A bit of granite from the old wall. It is yours. Keep it where it is warm.")),
                    "Stone is patient. I am learning it.")
            ]),
            ("samira",
            [
                Later("samira", "4", "The new caravan", 8, "afternoon", "tier:2",
                    ["The blank line is filled. The ledger is whole. I thought I would feel finished.", "Instead I feel idle. A trader who has no sums to do is a lamp with no oil.", "A young merchant came by with a mule and a bad map. She wants my route. My whole route. Forty years of it."],
                    Ask(
                        Pick("+heart", "fact:samira_gives;points:60", "Give it to her? The whole route? You think that is kind. I think it is mad. I have written it out already."),
                        Pick("laugh", "fact:samira_sells;skill:cooking:40", "Sell it to her, at a price? Ha! A fair price. That is respect. She will pay."),
                        Pick("lookout", "fact:samira_gives", "You say nothing. I read that as a yes. A merchant learns to read a silence.")),
                    "A route is only a list of friends, in order."),
                Later("samira", "5", "A debt in sand", 8, "dusk", "season:fall",
                    ["She has gone. The mule limped, the map was dreadful, and she was humming.", "?fact:samira_gives|I gave her the route with the wells marked, the friends named, and the lies about the scorpions left out.", "?fact:samira_sells|I sold her the route, and a fair price it was. She counted every coin, and counted again. Good.", "She sent a note. A single line. 'I owe you a well.' I do not know what it means."],
                    Ask(
                        Pick("+heart", "fact:samira_wells;points:70", "A well? A well in the desert is the biggest gift there is. She is telling me she dug one. For the next merchant. In my name."),
                        Pick("wave", "fact:samira_wonders;item:ancient_coin", "I will wait and see. Here, a coin from my first caravan. For good luck. It owes nothing to anyone.")),
                    "A debt is a thread. I find I like being tied to people."),
                Later("samira", "6", "The well with my name", 10, "midday", "fact:samira_gives fact:samira_wells", 1,
                    ["They have a well in the dunes. Stone-lined, cool, with a name cut in the lip. Mine.", "I went and drank from it. I will not say what it tasted like. I will say it did not taste of sand.", "A merchant is remembered by her debts. I did not know that, until I was owed one."],
                    Ask(
                        Pick("+heart", "fact:samira_end_well;points:120", "Drink with me? One cup, from my own well. It is the finest wine I have ever served."),
                        Pick("laugh", "fact:samira_end_well;item:desert_rose", "A rose from the dunes. She says it grows by the well. I say it is a thank-you in petals.")),
                    "The best trade I ever made had no price on it."),
                Later("samira", "6b", "A fair price", 10, "midday", "", 1,
                    ["She pays me a share, every year. Never late. Never short. Counted out, coin by coin.", "I do not need it. I look forward to it more than anything in my diary.", "It is not the coin. It is the proof that someone is walking my road, and getting home."],
                    Ask(
                        Pick("+heart", "fact:samira_end_share;points:100", "Come and count it with me? Two people can hold the same coin. It is one of the great sums."),
                        Pick("wave", "fact:samira_end_share;item:ancient_coin", "A coin, from this year's. It was never going to be spent.")),
                    "The road pays you back, if you let it.")
            ]),
            ("ione",
            [
                Later("ione", "4", "A rival at the lens", 8, "night", "tier:2",
                    ["A visitor came last night with a better telescope. A good one. Clear, long, bright.", "She found my star in a minute and named it something else. Something grand. Something Latin.", "I am being petty. I am too old for it. And yet."],
                    Ask(
                        Pick("+heart", "fact:ione_share;points:60", "Share the lens with her? Let her look through mine, and I through hers? ...That is a better way to meet a rival than most."),
                        Pick("laugh", "fact:ione_stand;skill:foraging:40", "Hold your ground, and keep the name? Yes. I will be a very small, very stubborn person about it."),
                        Pick("lookout", "fact:ione_share", "Look up and say nothing. The sky is bigger than both of us. It is a useful thing to remember at the eyepiece.")),
                    "Names are the smallest part of a star."),
                Later("ione", "5", "A night at two lenses", 8, "night", "season:winter",
                    ["She came back. With her lens, a flask of something hot, and an apology that was not quite one.", "?fact:ione_share|We looked through both. Hers sees farther. Mine sees warmer. I did not know a telescope could be warm.", "?fact:ione_stand|We argued till midnight. She conceded the name on the third hour. I conceded her lens. A fair trade.", "A comet is due. We both know. We have both been waiting for it, in different parts of the valley."],
                    Ask(
                        Pick("+heart", "fact:ione_together;points:70", "Wait for it together? On the hill, with both lenses, and the flask? Yes. That is how a night should be spent."),
                        Pick("wave", "fact:ione_apart;item:star_shard", "Each on our own hill? A comet likes an audience of one. A star shard, for the long night. It does not fade.")),
                    "Bring a blanket. The sky takes its time."),
                Later("ione", "6", "The comet", 10, "night", "fact:ione_share fact:ione_together", 1,
                    ["It came at three. A smear, then a streak, then the whole tail across the sky like a dropped sheet.", "She wept. I wept. Neither of us said a word. Then she laughed and said: it is a very large star.", "We have named it together. Not after either of us. After the hill."],
                    Ask(
                        Pick("+heart", "fact:ione_end_comet;points:120", "Look up with me once more. It is going. It will not be back for four hundred years. We will both be a name on a page."),
                        Pick("laugh", "fact:ione_end_comet;item:star_shard", "A shard of the night for you. It is the nearest I have to a comet in a pocket.")),
                    "It is a very small thing, to be seen by the sky. I am glad of it."),
                Later("ione", "6b", "A letter from the south", 10, "night", "", 1,
                    ["The comet was seen from the south, too. She wrote to say so. She watched it alone, on a hill with a lens.", "She said she thought of me at the eyepiece. I thought of her. We were both looking up, a long way apart.", "I have never felt less alone under a sky."],
                    Ask(
                        Pick("+heart", "fact:ione_end_letter;points:100", "Read it with me? Twice. Once for the news and once for the name at the bottom."),
                        Pick("wave", "fact:ione_end_letter;item:moonstone", "A moonstone, from the sky-watcher to the sky-watcher. She sent one. I send one on.")),
                    "The sky is only a very large letter. We keep writing back.")
            ]),
            ("lark",
            [
                Later("lark", "4", "The song gets a name", 8, "dusk", "tier:2",
                    ["The song is finished. The last line is a name. Nobody knows whose.", "People keep asking. At the inn, at the well, on the road. Whose name? Who is it for?", "I cannot tell them. The song is only true if it belongs to nobody in particular."],
                    Ask(
                        Pick("+heart", "fact:lark_secret;points:60", "Keep it secret? Yes. A mystery in a song makes it travel. I will sing it a little off key, so no one thinks I mean anyone."),
                        Pick("laugh", "fact:lark_tell;skill:cooking:40", "Tell them it is a cat? A cat called Lyra? A noble cat, who left in the spring. They will love it."),
                        Pick("dance", "fact:lark_secret;item:flower_crown", "A dance, to take their minds off it! Here, a crown for the singer. Wear it tonight.")),
                    "A song is a promise to the person who is not in the room."),
                Later("lark", "5", "Everyone's song", 8, "night", "season:fall",
                    ["It has started to travel. A girl at the ferry sang it back to me, a verse too slow and a name too soft.", "?fact:lark_secret|They still ask. I wink. It is shameless. It sells every ballad I have.", "?fact:lark_tell|The cat has a following now. A woman asked after Lyra. I said she had moved to the coast. I am a liar and an artist.", "The minstrel at the inn wants to sing it with me. A duet, he says. I do not know."],
                    Ask(
                        Pick("+heart", "fact:lark_duet;points:70", "A duet? Hm. Yes. Two voices, one name, no explanation. The best kind."),
                        Pick("wave", "fact:lark_solo;item:tuning_fork", "Keep it solo? A song is a very private thing, in public. Take a tuning fork. For luck, and for when the old note goes flat.")),
                    "It is easier to be brave when somebody sings the harmony."),
                Later("lark", "6", "A name, in company", 10, "dusk", "fact:lark_secret fact:lark_duet", 1,
                    ["We sang it at the festival. Two voices, one name. The whole square went still.", "At the last line the minstrel stopped, and I sang it alone. A single name, into the dark.", "Somebody in the crowd said it back. Quietly. Then another. Then a child. By the end the whole square was saying it."],
                    Ask(
                        Pick("+heart", "fact:lark_end_square;points:120", "It was never mine. It was a name that everyone had been waiting to say. I am glad I only held the door."),
                        Pick("laugh", "fact:lark_end_square;item:flower_crown", "Take the crown. You earned it more than I did. You waited in the back and said nothing, and that was the bravest part.")),
                    "A name is only a song that stayed."),
                Later("lark", "6b", "The unsung verse", 10, "dusk", "", 1,
                    ["I never explained. I never will. Some people think they know, and some know better, and some are right.", "A song that has an answer is a riddle. A song without one is a window.", "Come and stand at it. The view is long."],
                    Ask(
                        Pick("+heart", "fact:lark_end_window;points:100", "Hum it with me? Softly. No words. The hum is the best verse."),
                        Pick("wave", "fact:lark_end_window;item:tuning_fork", "A tuning fork for your own instrument, whatever it is. Sing it your way.")),
                    "A song only needs to be sung. I think I have done my part.")
            ]),
            ("odile",
            [
                Later("odile", "4", "The tonic, tested", 8, "midday", "tier:2",
                    ["The tonic for the dark works. I have tried it on seven volunteers. Six saw better. One saw a hat.", "There is no hat. We checked. He still insists it was a very good hat.", "Which I take as a success. A tonic that conjures millinery is an achievement."],
                    Ask(
                        Pick("+heart", "fact:odile_careful;points:60", "Test it again, properly? With a notebook, and a sensible number of volunteers? I hate that you are right. Write that down."),
                        Pick("laugh", "fact:odile_bold;skill:mining:40", "Bottle it and sell it? As Hat Tonic? Ha! No. Possibly. I will think about it in the shower."),
                        Pick("wave", "fact:odile_careful;item:health_potion", "A wave, and wholesome encouragement. Here, a potion. For when the hat gets dull.")),
                    "Science is only curiosity with a ledger."),
                Later("odile", "5", "The ledger of results", 8, "afternoon", "season:spring",
                    ["I wrote it all down. Dose, time, result. Fourteen volunteers. Not one exploded.", "?fact:odile_careful|The notebook has made me better. I notice what I used to skip. It is infuriating. It is excellent.", "?fact:odile_bold|I sold three bottles, as Hat Tonic. The customers are delighted. I am a fraud. I am rich in dried figs.", "Tobias wrote from the harbour. He wants a batch for the ship's surgeon. A serious tonic, he says. Not a hat."],
                    Ask(
                        Pick("+heart", "fact:odile_serious;points:70", "Make it serious? Remove the hat? Yes. It will lose a little of its charm. It will keep a little of its patients."),
                        Pick("laugh", "fact:odile_hat;item:vigor_tonic", "Keep the hat in? A tonic with a hat is a tonic that gets drunk. A bottle for you, hat and all.")),
                    "A good scientist is a mischievous child with a very tidy desk."),
                Later("odile", "6", "A tonic for the harbour", 10, "dusk", "fact:odile_careful fact:odile_serious", 1,
                    ["The batch went to the harbour. The surgeon wrote back. Nine sailors saw the lamp at the end of the long watch.", "She called it the best work she had seen from a land-bound hand. I framed the letter. Badly.", "I cried a little in the lab. A professional hazard. Please do not mention it to the beakers."],
                    Ask(
                        Pick("+heart", "fact:odile_end_harbour;points:120", "Take the first flask of the next batch. It is labelled in my best handwriting. It says: for the one who stayed."),
                        Pick("laugh", "fact:odile_end_harbour;item:health_potion:2", "A potion, two, for a friend who asked for no hats. You are the best volunteer I have ever had.")),
                    "A result is only a question that has been kindly answered."),
                Later("odile", "6b", "The hat, remembered", 10, "dusk", "", 1,
                    ["The first volunteer came back. The one who saw the hat. He says it has become a regular feature.", "He sees it every night now, a little jauntier. He has named it Reginald.", "I have no explanation. I have no wish for one. Some results are just wonderful."],
                    Ask(
                        Pick("+heart", "fact:odile_end_hat;points:100", "Say good evening to Reginald, then. He is, I am told, a fine judge of character."),
                        Pick("wave", "fact:odile_end_hat;item:vigor_tonic", "A tonic for you. Not the hat kind. Probably.")),
                    "I am a scientist who believes in a hat. Do not tell the others.")
            ]),
            ("teasel",
            [
                Later("teasel", "4", "A dress for no one", 8, "afternoon", "tier:2",
                    ["The dress is finished, and it hangs in the window. People stop and look. Nobody knows who it is for.", "A girl came in today and asked if she could try it. Eight years old. It would drown her.", "I said no. And then I said: wait. And measured her, anyway."],
                    Ask(
                        Pick("+heart", "fact:teasel_alter;points:60", "Take it in, for her? Not shrink it, but remake it? Keep the cut, keep the stitching, change the size? ...That is the kindest thing anyone has said about it."),
                        Pick("laugh", "fact:teasel_new;skill:foraging:40", "Make her a new one, the same, smaller? A little sister of the dress? It is a lovely idea, and not my own."),
                        Pick("wave", "fact:teasel_alter;item:cloth", "A wave, and cloth to match. You are plainly a conspirator.")),
                    "A dress wants a body. It is not hard to understand."),
                Later("teasel", "5", "The hem", 8, "midday", "season:summer",
                    ["She came for three fittings. She stood very still and said very little, and watched the needle like a hawk.", "?fact:teasel_alter|I unpicked it, seam by seam. Twenty years of thread. It came away like a sigh.", "?fact:teasel_new|I made a new one, small and bright, and put it next to the old. They look like a mother and daughter in a shop window.", "She asked who it was made for. I told her the truth. Someone I never met."],
                    Ask(
                        Pick("+heart", "fact:teasel_truth;points:70", "Tell her the whole of it? The girl who was going to be, the one who was not? ...She is old enough. A child can hold a sad thing, if it is held gently."),
                        Pick("lookout", "fact:teasel_soft;item:linen_bolt", "Keep it soft? A fairy story, with a ribbon on? It is easier. It is not wrong. Take some linen for the ribbon.")),
                    "The needle knows. It always does."),
                Later("teasel", "6", "Worn", 10, "afternoon", "fact:teasel_alter fact:teasel_truth", 1,
                    ["She wore it to the festival. It fit. It swung when she turned.", "Someone said: that is a lovely dress. And she said: it was made for a girl who was going to be. And now it is for me.", "I stood at the back and did not make a sound. The dress was finished. It had only been waiting to be worn."],
                    Ask(
                        Pick("+heart", "fact:teasel_end_worn;points:120", "Take the old thread, the end of the spool. It is only silk. It is also twenty years. Keep it somewhere dry."),
                        Pick("laugh", "fact:teasel_end_worn;item:cloth:3", "Cloth, for your next unfinished thing. They are the best things. They wait for someone.")),
                    "A garment is a very patient letter."),
                Later("teasel", "6b", "Two in the window", 10, "afternoon", "", 1,
                    ["The two dresses hang in the window together. Big and small, old and new. They sway when the door opens.", "People still stop and look. Now they ask what the story is. I tell them it has two endings and both are true.", "It has made me a better liar and a better tailor. I am told those are related."],
                    Ask(
                        Pick("+heart", "fact:teasel_end_pair;points:100", "Come and stand in the shop a while. The light is good in the window. It makes everyone a bit more themselves."),
                        Pick("wave", "fact:teasel_end_pair;item:cloth", "A length of cloth for you. It will become what it likes.")),
                    "I hang things in the window to see who stops.")
            ]),
            ("halvard",
            [
                Later("halvard", "4", "The answer to the bottle", 8, "dusk", "tier:2",
                    ["I wrote back. To the child. I put it in a bottle and threw it from the gallery at the turn of the tide.", "I do not know where it went. The sea is not a postal service. It is a very patient, very careless one.", "I have been looking out for a reply every evening. A keeper should not hope. It spoils the lamp."],
                    Ask(
                        Pick("+heart", "fact:halvard_wait;points:60", "Keep looking out for it? Yes. It is only manners. A letter deserves a reader."),
                        Pick("laugh", "fact:halvard_forget;skill:fishing:50", "Forget it and trim the wick? Ha. I tried. The wick has been remarkably well trimmed for a week."),
                        Pick("lookout", "fact:halvard_wait", "Look out to sea together? I like that. Two pairs of eyes, one very old pair of binoculars.")),
                    "The sea keeps its post in its own time."),
                Later("halvard", "5", "A ship at the reef", 8, "night", "season:winter",
                    ["A storm tonight. I watched the dark ship again, off the reef, with no lantern.", "?fact:halvard_wait|I had you at the window. Two sets of eyes. We swung the lamp together, three long, three short. And this time it answered.", "?fact:halvard_forget|I swung the lamp alone, three long, three short. And this time it answered, and I was the only one who saw.", "It was a little ship, an old one. It limped past the reef, and a child waved from the deck."],
                    Ask(
                        Pick("+heart", "fact:halvard_child;points:70", "The child! The same one, grown a bit. With the same hand. It is almost too good to be true. I did not let myself think it."),
                        Pick("wave", "fact:halvard_doubt;item:lamp_oil", "I might have been dreaming? Maybe. A bottle of oil for the lamp. It never questions a thing.")),
                    "Whatever it was, it passed. That is what a lighthouse is for."),
                Later("halvard", "6", "The keeper's visitor", 10, "dusk", "fact:halvard_wait fact:halvard_child", 1,
                    ["She came up the stairs this morning. A woman, twenty, in a salt-stiff coat, holding a bottle.", "She had kept my letter. Every word of it. She said she learned to read from it.", "She wants to be a keeper. She asked if I could teach her the wick. I said: not like that. Like this."],
                    Ask(
                        Pick("+heart", "fact:halvard_end_pupil;points:120", "Take the old logbook, the first page. It begins with my name. I would like it to end with hers."),
                        Pick("laugh", "fact:halvard_end_pupil;item:lamp_oil:3", "Oil for the new keeper! Twenty years of dark nights, and I have an apprentice. The sea has a sense of humour.")),
                    "A light is only a promise, passed from hand to hand."),
                Later("halvard", "6b", "Another bottle", 10, "dusk", "", 1,
                    ["It came back. Washed up on the rocks, my own bottle, with my letter still in it. Unread, or read and returned.", "I put it on the windowsill. It catches the lamp. It looks a little like a second, smaller light.", "I did not need the reply. I needed to have written it."],
                    Ask(
                        Pick("+heart", "fact:halvard_end_bottle;points:100", "Sit by the bottle with me a while. The tide is turning. It is a very good hour."),
                        Pick("wave", "fact:halvard_end_bottle;item:lamp_oil", "Oil for your own lamp, at home. May it burn long and not too brightly.")),
                    "A keeper is a person who writes to the dark, and trims the wick.")
            ]),
            ("yarrow",
            [
                Later("yarrow", "4", "A guest of her own", 8, "afternoon", "tier:2",
                    ["I took a week. A whole week, in the cool pool, doing nothing. I did not know how.", "I counted the bricks, the steam, the lines of my hands. On the fourth day I fell asleep in the water.", "I woke and the bathhouse was still there, and so was everyone. It was a shock."],
                    Ask(
                        Pick("+heart", "fact:yarrow_rest;points:60", "Do it more often? A day a week, every week? You are right. I will put a sign on the door. Closed, resting, come back later."),
                        Pick("laugh", "fact:yarrow_work;skill:foraging:40", "Go back to work? Ha. I did, the next morning. It was like putting on an old, familiar coat."),
                        Pick("lookout", "fact:yarrow_rest", "Look at the steam and say nothing? Perfect. That is a bathhouse conversation.")),
                    "Rest is a skill. I am a very poor student and a very patient teacher."),
                Later("yarrow", "5", "The sign on the door", 8, "midday", "season:fall",
                    ["The sign is up. Closed on Tuesdays. People look at it, and then at me, as if I had grown a second head.", "?fact:yarrow_rest|The first Tuesday I read a book. A whole one. It was about a bathhouse. I felt very understood.", "?fact:yarrow_work|I put the sign up and took it down twice. A sign is a promise, and I am a very bad promise keeper.", "A traveller came on the Tuesday. Cold, thin, three days from anywhere. I did not know whether to open the door."],
                    Ask(
                        Pick("+heart", "fact:yarrow_open;points:70", "Open the door? Of course. The sign is for the ordinary Tuesdays. For a person at the door, the sign can wait."),
                        Pick("wave", "fact:yarrow_hold;item:bath_towel", "Keep to the sign? It is hard. A towel and tea on the step, at least. A person who is cold wants warmth, not a door.")),
                    "A rule is only a kindness that has been written down."),
                Later("yarrow", "6", "The cure, shared", 10, "afternoon", "fact:yarrow_rest fact:yarrow_open", 1,
                    ["The traveller stayed three days. She told me she was a bathhouse keeper, too. On the other side of the mountains.", "We swapped rules. She does not allow shoes. I do not allow worry. We agreed to try each other's.", "She has gone home. She left a towel with a pattern I have never seen. It hangs by the door."],
                    Ask(
                        Pick("+heart", "fact:yarrow_end_towel;points:120", "Take a day with me on a Tuesday. We will do nothing together. It is the best thing I know how to give."),
                        Pick("laugh", "fact:yarrow_end_towel;item:bath_towel", "A towel, folded thrice, with a tuck. It holds the warmth. It holds the person. It holds my regards.")),
                    "A day of rest is a gift you have to learn to receive."),
                Later("yarrow", "6b", "Tuesday, kept", 10, "afternoon", "", 1,
                    ["I keep the Tuesdays now. Most of them. The traveller was only the beginning.", "People have learned. They come on Wednesdays and say how was your day of nothing. I say: perfect. It was empty.", "I feel a good deal taller for it."],
                    Ask(
                        Pick("+heart", "fact:yarrow_end_tuesday;points:100", "Come on a Tuesday and do not ask for anything. The spring will do the talking."),
                        Pick("wave", "fact:yarrow_end_tuesday;item:onsen_cress", "Some cress, from the spring. It is the only thing that grows when nobody is watching.")),
                    "A bathhouse is a very slow kind of friend.")
            ]),
            ("pell",
            [
                Later("pell", "4", "A letter with a door", 8, "dawn", "tier:2",
                    ["P.S. The door the blank letter found is a real door. Blue, with a brass knocker, at the end of the lane. Nobody lives there.", "I go every day. I knock. Nobody answers. I leave nothing. I take nothing. I only knock.", "It feels like the most important delivery I have ever not made."],
                    Ask(
                        Pick("+heart", "fact:pell_open;points:60", "Open it? Walk in? P.S. It is a door, after all. A door is only a question with hinges."),
                        Pick("laugh", "fact:pell_knock;skill:foraging:40", "Keep knocking? Every day? Eventually someone will answer. Even if it is only the door."),
                        Pick("wave", "fact:pell_knock", "Wave at it? P.S. I will try that. A neighbourly wave. Doors are shy.")),
                    "P.S. Nobody tells you how heavy an empty envelope is."),
                Later("pell", "5", "The answer behind the door", 8, "afternoon", "season:spring",
                    ["P.S. It is a little house. One room, a bed, a table, and a stack of letters on the table. All addressed to me.", "?fact:pell_open|I walked in as you said. The dust was thick. The letters were thicker. Every one had my name.", "?fact:pell_knock|I knocked for a month, then the door opened a crack on its own. A draught, I decided. Then I went in.", "They are from the person who lived here. Letters never sent. Each one a day of a long, quiet life."],
                    Ask(
                        Pick("+heart", "fact:pell_read;points:70", "Read them? All of them? In order? P.S. I think I must. Someone should. It is only polite."),
                        Pick("lookout", "fact:pell_keep;item:parchment", "Keep them, unread? As a collection? A post office of one. P.S. That is also a way of honouring a letter.")),
                    "P.S. A letter is the only thing that waits for you without sulking."),
                Later("pell", "6", "Delivered", 10, "dusk", "fact:pell_open fact:pell_read", 1,
                    ["P.S. I have read them all. The writer was a postman, before me, who retired and moved to the end of the lane.", "He wrote one letter a day to the person who had the route after him. Me. Years ahead of time.", "The last one says: if you are reading this, you found the door. Welcome. The kettle is on."],
                    Ask(
                        Pick("+heart", "fact:pell_end_kettle;points:120", "Share the kettle with me? The tea is stale and the cup is chipped. P.S. It is the best tea I have ever had."),
                        Pick("laugh", "fact:pell_end_kettle;item:mint_tea", "Mint tea, for the new house. I will leave the door open. P.S. The knocker is for visitors, not the dead.")),
                    "P.S. A route is a kind of inheritance."),
                Later("pell", "6b", "The letters kept", 10, "dusk", "", 1,
                    ["P.S. The letters are in a trunk in the little house. I do not read them. I knock, and say good evening, and leave.", "I do not think the postman minds. A man who wrote that many letters knows the value of a thing kept.", "P.S. I have never felt so well delivered."],
                    Ask(
                        Pick("+heart", "fact:pell_end_trunk;points:100", "Come with me one evening and say good evening, too? It is the kind of visit that does not need a reply."),
                        Pick("wave", "fact:pell_end_trunk;item:parchment", "A sheet of parchment. Write something. Leave it in the trunk. P.S. You are now on the route.")),
                    "P.S. Good evening.")
            ]),
        ];
}
