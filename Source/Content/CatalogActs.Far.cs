namespace Markwardt.TownSim;

/// <summary>The second act of the stories of the cinder isle and the glacier.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<(string Villager, ArcChapter[] Chapters)> FarActs()
        =>
        [
            ("soot",
            [
                Later("soot", "4", "A vent with a temper", 8, "midday", "tier:2",
                    ["Vent Four is hot. Too hot. The ash goes up in a column, and the air tastes of metal.", "I know the signs. A vent that sings in the low register is about to say something loud.", "I have not told Pyra. She would fuss. She would bring soup. I cannot decide which is worse."],
                    Ask(
                        Pick("+heart", "fact:soot_tell;points:60", "Tell her? Yes. A vent is a village matter. She will fuss. I will eat the soup. It is the price of being cared for."),
                        Pick("laugh", "fact:soot_alone;skill:mining:50", "Handle it alone? I can. I have, forty times. It is only a very loud neighbour."),
                        Pick("lookout", "fact:soot_tell", "A long look at the vent, and a nod? Good. We will watch together. It dislikes an audience.")),
                    "A vent is only a very old argument with the ground."),
                Later("soot", "5", "The vent speaks", 8, "dusk", "season:summer",
                    ["Four went off at dusk. A roar, a plume, a rain of grey. Nobody was hurt.", "?fact:soot_tell|Pyra was ready with buckets and a blanket. We had it capped in ten minutes. She did not say I told you so, which is how I knew she was proud.", "?fact:soot_alone|I capped it alone. My arms are burnt and my eyebrows are a rumour. I will not tell Pyra. She will know.", "After the ash, there was a seam. New rock, bright orange, sealed. A little door, in the ground, that was not there before."],
                    Ask(
                        Pick("+heart", "fact:soot_open;points:70", "Open the little door? With care, and a lantern? Yes. A vent that speaks leaves a message. We should read it."),
                        Pick("wave", "fact:soot_close;item:cinder_core", "Leave it sealed? Wise. A door that was not there is a door that wants to be a secret. A cinder core, from my forge.")),
                    "I do not trust a door that opens on a vent. I do like a mystery."),
                Later("soot", "6", "The hot room", 10, "midday", "fact:soot_tell fact:soot_open", 1,
                    ["Under the door was a room. Round, glassy, warm as a hand. Every wall was veined with copper and fire opal.", "It is a forge nobody built. The vent made it, over a thousand years, and then sealed it and waited.", "I stood in it for an hour. I did not touch a thing. It is the holiest place I have seen."],
                    Ask(
                        Pick("+heart", "fact:soot_end_room;points:120", "Come and see it? Once. I will light a lantern and we will stand, and say nothing. Then you can tell me if I was right."),
                        Pick("laugh", "fact:soot_end_room;item:fire_opal", "A fire opal, from the wall. A very small one, that fell. The vent said: take it. It is yours.")),
                    "A vent is only the ground clearing its throat, in a very long sentence."),
                Later("soot", "6b", "A quiet cap", 10, "midday", "", 1,
                    ["Vent Four is quiet now. Capped, banked, calm. It sighs in the evening like an old dog.", "I check it every day. It does not need it. I like to say good morning.", "A man who talks to vents is not mad. He is only rarely visited."],
                    Ask(
                        Pick("+heart", "fact:soot_end_cap;points:100", "Say good morning with me. It will not answer. It will glow, a little, as a courtesy."),
                        Pick("wave", "fact:soot_end_cap;item:cinder_core", "A cinder core, for your own fire. It does not go out. It is a very stubborn thing.")),
                    "A vent is a neighbour. A loud one. A good one.")
            ]),
            ("varga",
            [
                Later("varga", "4", "The cooled grudge", 8, "afternoon", "tier:2",
                    ["The man with the thick bowls came back. Eleven years, to the day. He stood at the door with a bowl in his hands.", "It was one of mine. Thick, plain, unglazed. He had kept it. He asked if I would make him a better one.", "I do not know what I feel. Heat, I think. Cooling slowly."],
                    Ask(
                        Pick("+heart", "fact:varga_make;points:60", "Make him the bowl? A good one? Thin, clear, flawless? Yes. A grudge is a thing you finish by making something."),
                        Pick("laugh", "fact:varga_refuse;skill:mining:40", "Tell him to come back in another eleven years? Ha. It is tempting. I am a petty man, in a very long robe."),
                        Pick("lookout", "fact:varga_make", "A long look, and a nod? It is how I decide most things. It is how the sand decides, too.")),
                    "Patience is only anger that has been given a task."),
                Later("varga", "5", "A bowl for a critic", 8, "dusk", "season:winter",
                    ["I am making it. It is nearly done. It is the finest thing I have ever blown.", "?fact:varga_make|He watched, in silence. At the end he said: thicker, on the rim. A glassblower, a critic. I put in a bit more rim. He was right.", "?fact:varga_refuse|I made him wait a day. Then I made it, because I was bored of being cross. He did not mention the wait.", "He wants to pay. I have not decided if I will let him. Payment is a way of making things finished."],
                    Ask(
                        Pick("+heart", "fact:varga_gift;points:70", "Give it to him? Free? It is a better way to end it. A debt is only another sort of grudge."),
                        Pick("wave", "fact:varga_price;item:crystal", "Take the payment? It is his dignity. A crystal for the glass. Fair on both sides.")),
                    "A bowl should be used, not forgiven."),
                Later("varga", "6", "The two bowls", 10, "afternoon", "fact:varga_make fact:varga_gift", 1,
                    ["He took the thin bowl. He put his thick one beside it, on my shelf. Two bowls, side by side. He said: keep them together.", "I do. They look rather well. One is honest, one is clever. Both are mine, in a way.", "I think the grudge went into the sand. It is still there, under the kiln, cooling slowly."],
                    Ask(
                        Pick("+heart", "fact:varga_end_bowls;points:120", "Take a cup, from the same firing. It is the third bowl, if you like. It has a thin rim and a thick bottom. A bit of both."),
                        Pick("laugh", "fact:varga_end_bowls;item:crystal", "A crystal, from the kiln. It is the leftover. It has opinions, too.")),
                    "An old grudge, cooled, is a very good glass."),
                Later("varga", "6b", "A bowl on the shelf", 10, "afternoon", "", 1,
                    ["He took the bowl, paid, and left. We have not spoken since. It is fine. It is a good ending, in its way.", "The thick bowl sits on my shelf, next to the glass. I look at it sometimes. It is not as bad as I thought.", "Perhaps he was right. Perhaps I was thick. Both can be true."],
                    Ask(
                        Pick("+heart", "fact:varga_end_shelf;points:100", "Sit with me and look at them. It is the right way to spend a dusk. Say nothing."),
                        Pick("wave", "fact:varga_end_shelf;item:crystal", "A crystal for your window. Hold it to the light at sundown.")),
                    "A shelf is only a small, quiet court.")
            ]),
            ("pyra",
            [
                Later("pyra", "4", "An apprentice for the fire", 8, "dusk", "tier:2",
                    ["A girl came up the ash road today. Barefoot, sooty, twelve, with a very large bucket.", "She says she is going to tend the fire. She says it is a calling. I said: it is a chore. She said: that is what a calling is.", "I did not know what to say. I made her soup."],
                    Ask(
                        Pick("+heart", "fact:pyra_teach;points:60", "Teach her? Yes. The whole of it. How to bank, how to wake it, how to say sorry to a coal."),
                        Pick("laugh", "fact:pyra_test;skill:cooking:40", "Test her first? A week, with the worst chores? Yes. A calling is only a chore that lasted."),
                        Pick("wave", "fact:pyra_teach;item:coal", "A bucket of good coal, for the first lesson. It will be her first weight to carry.")),
                    "A fire does not choose its tender. It only accepts."),
                Later("pyra", "5", "The banked night", 8, "night", "season:winter",
                    ["A cold night, and the girl was on the watch alone. I lay awake in my cot and listened to every sound.", "?fact:pyra_teach|She banked it exactly as taught, ash over coals, a gap for air. I got up to check. It was perfect. I went back to bed, and wept a little.", "?fact:pyra_test|She was tired and cross and did it right anyway. I got up to check. It was perfect, and she was asleep at the post. I let her.", "In the morning she said: it spoke to me. The fire. It said: thank you. I told her it says that to everyone. She was not convinced."],
                    Ask(
                        Pick("+heart", "fact:pyra_listen;points:70", "Believe her? Yes. A fire that says thank you is a fire that has been well tended. It is the whole of the craft."),
                        Pick("wave", "fact:pyra_doubt;item:ember_shard", "Smile and say nothing? An ember shard, for her pocket. It will keep quiet and warm. It will not say anything. It will mean it.")),
                    "A fire is only an old friend with a bad temper."),
                Later("pyra", "6", "The new tender", 10, "dusk", "fact:pyra_teach fact:pyra_listen", 1,
                    ["She tends it alone, now. I sit on the step and watch. It is the first time in forty years I have been a spectator at my own hearth.", "She sings to it, off key. It seems to like it. The flames lean in.", "I have given her my ring. The one against the flame. It fits. It did not fit anyone else."],
                    Ask(
                        Pick("+heart", "fact:pyra_end_ring;points:120", "Come and sit on the step, next to me? The fire is not for us any more. It is for the next one. It is the right way to be old."),
                        Pick("laugh", "fact:pyra_end_ring;item:ember_ring", "A ring, of my own making, for you. It is not the one I gave her. It is the one I wish I had been given.")),
                    "A fire is a long hand-down. I am very glad to be in the line."),
                Later("pyra", "6b", "Two on the watch", 10, "dusk", "", 1,
                    ["The girl stayed. We share the watch, a night each. It is a very old arrangement, and a very good one.", "I do not think she will take the ring. She says it is mine. I think she is right. I will not give it away.", "A fire is not a thing you finish. It is a thing you pass, and take back, and pass again."],
                    Ask(
                        Pick("+heart", "fact:pyra_end_watch;points:100", "Take a turn on the watch yourself, one night? It is slow, and quiet, and warm. You will like it."),
                        Pick("wave", "fact:pyra_end_watch;item:coal", "A bucket of coal for the long night. It is the most honest gift I know.")),
                    "Wrap up. Sit. The fire will do the rest.")
            ]),
            ("brisa",
            [
                Later("brisa", "4", "The wolf at the line", 8, "dawn", "tier:2",
                    ["The wolf was at the line again. It sat in the open, forty feet from the nearest trap, and watched me set it.", "It is not afraid of the traps. It is not interested in the bait. It is only interested in me.", "I have been trapping for thirty years. Nothing has ever looked at me like that."],
                    Ask(
                        Pick("+heart", "fact:brisa_wait;points:60", "Sit down, and wait, and see what it does? Yes. A thing that watches wants to be watched back."),
                        Pick("laugh", "fact:brisa_trap;skill:combat:50", "Set a twelfth trap? A good one, a clever one, with no bait at all? Ha. The wolf would respect that."),
                        Pick("lookout", "fact:brisa_wait", "A long look at the wolf? Good. It looks back. It is a conversation, of a sort.")),
                    "A wolf is only a very good listener with a very bad reputation."),
                Later("brisa", "5", "Sitting with the wolf", 8, "dawn", "season:winter",
                    ["The wolf came closer. Ten feet, then five. It lay down in the snow and put its chin on its paws.", "?fact:brisa_wait|We sat, the three of us, you, me and the wolf. It sighed. A very long, very old sigh.", "?fact:brisa_trap|The twelfth trap sat empty. The wolf walked round it, and then, with great dignity, sat on it. It did not spring.", "Its ear is gone, and a hind leg stiff. It is old. It has not come for the bait. It has come to be near someone."],
                    Ask(
                        Pick("+heart", "fact:brisa_feed;item:smoked_trout", "Feed it? Yes. A trout, from my own smoker. An old wolf, an old trapper. We are the same sort of stubborn."),
                        Pick("wave", "fact:brisa_leave;points:60", "Leave it alone? Respect it? A wolf is not a pet. It is a neighbour. A good fence is a good friendship.")),
                    "A wolf at your side does not make you a wolf. It makes you less alone."),
                Later("brisa", "6", "The wolf's winter", 10, "dawn", "fact:brisa_wait fact:brisa_feed", 1,
                    ["The wolf lived out the winter at my door. It never came in. It never went far. It slept on the step like a very proud mat.", "In spring it was gone. I found its place, in the snow, melted into a hollow. No body. Just a hollow.", "I took down the twelve traps. I have not set one since. I fish, now, and sell the pelts I trade for."],
                    Ask(
                        Pick("+heart", "fact:brisa_end_wolf;points:120", "Come up the line with me? It is empty. It is very quiet. It is the best walk I know."),
                        Pick("laugh", "fact:brisa_end_wolf;item:wolf_pelt", "A pelt, from an old trade. A last one. It is a good one, and it is yours.")),
                    "Thirty years of traps, and the best catch was one that stayed by choice."),
                Later("brisa", "6b", "A line without bait", 10, "dawn", "", 1,
                    ["The wolf went. I do not know where. I still leave a trout on the step, now and then. It is gone by the morning.", "It may be a fox. It may be a stray. It may be the wolf, with a bad leg and a great deal of manners.", "I do not check. It is the best mystery I own."],
                    Ask(
                        Pick("+heart", "fact:brisa_end_step;points:100", "Leave a trout yourself, one evening? You may see something. You may not. Both are very good."),
                        Pick("wave", "fact:brisa_end_step;item:smoked_trout", "A trout, from the smoker. For the step, or for you. It does not matter.")),
                    "A trapper who feeds the thing he trapped is a very odd sort of man.")
            ]),
            ("ivar",
            [
                Later("ivar", "4", "A reply, early", 8, "midday", "tier:2",
                    ["...You asked me a thing. I answered it before you finished. I do not know how. It just came out.", "...It was only: yes. But it came out first, and quick. I stood on the ice and my mouth was open.", "...I have been slow for a very long time. I did not know I could be otherwise."],
                    Ask(
                        Pick("+heart", "fact:ivar_quick;points:60", "Say it again, quick? Yes. Practise. A word that comes first is only a word that has been waiting."),
                        Pick("laugh", "fact:ivar_slow;skill:fishing:40", "Go back to slow? It is mine. It is a good pace. A pike does not rush, and neither do I."),
                        Pick("lookout", "fact:ivar_slow", "...A long look at the ice. It is not in a hurry. I like it for that.")),
                    "...A word is a very small stone. It lands wherever it falls."),
                Later("ivar", "5", "The jar opens", 8, "dusk", "season:winter",
                    ["...I have a jar of silences. A great many. I opened one, tonight, to see.", "?fact:ivar_quick|...It was the one from the day I said yes quick. It was full, and lively, and warm. A silence that had been a very good conversation.", "?fact:ivar_slow|...It was the old one, from the first winter. It was cold, and calm, and clear. Not sad. Only very, very still.", "...There is a small one at the bottom. It has your name on it. I made it last week. I did not know what to do with it."],
                    Ask(
                        Pick("+heart", "fact:ivar_name;points:70", "...Open it? With me? Yes. Do not say a word. It will do the talking."),
                        Pick("wave", "fact:ivar_keep;item:frost_ore", "...Keep it for later? Yes. A silence should ripen. Frost ore, for you. It will keep as well.")),
                    "...A silence is a letter nobody has had to write."),
                Later("ivar", "6", "A word, kept", 10, "dusk", "fact:ivar_quick fact:ivar_name", 1,
                    ["...We opened it together, on the ice. It was a small, bright silence, the shape of a laugh that had not happened.", "...I said your name. Not slow, not late. It came out like a pike breaking the surface.", "...You laughed. I laughed. The ice cracked a little, with pleasure."],
                    Ask(
                        Pick("+heart", "fact:ivar_end_name;points:120", "...Take a jar. A small one. It has a silence in it that is the same as ours. Keep it on a shelf."),
                        Pick("laugh", "fact:ivar_end_name;item:frost_ore:3", "...Frost ore, for the road. It is cold. It is a warm gift. Do not ask me to explain.")),
                    "...I am slow. I am also, it turns out, on time."),
                Later("ivar", "6b", "The long answer", 10, "dusk", "", 1,
                    ["...I kept the small silence. It sits at the top of the jar. I look at it in the evenings, and sometimes it hums.", "...I will answer when I am ready. I think I am ready, a little, for a very small answer.", "...Yes. There. It is out. It is not quick. It is enough."],
                    Ask(
                        Pick("+heart", "fact:ivar_end_long;points:100", "...Sit with me. We will not say anything. It is a very good thing to do with a friend."),
                        Pick("wave", "fact:ivar_end_long;item:frost_ore", "...A small thing, for the road. It is cold. It remembers.")),
                    "...A late reply is still a reply. It is only more careful.")
            ]),
            ("hilde",
            [
                Later("hilde", "4", "A chair for the caretaker", 8, "midday", "tier:2",
                    ["They left a chair. In my own hall, by my own hearth. A wooden one, with arms, and a cushion with a hole where the stuffing is leaking.", "I looked at it for a full minute. Then I sat. My knees thanked me in a language I had forgotten.", "I did not know a chair could be an argument. It won."],
                    Ask(
                        Pick("+heart", "fact:hilde_sit;points:60", "Stay in it a while? Yes. A woman is allowed to be a guest in her own hall. A very rare right."),
                        Pick("laugh", "fact:hilde_stand;skill:cooking:40", "Pop up and fuss with the fire? Ha. Of course. A woman has habits. A chair is an invitation, not an order."),
                        Pick("wave", "fact:hilde_sit;item:wool", "Take some wool, for the cushion? Yes. A cushion should be stuffed by someone who sits on it.")),
                    "A chair is the most subversive piece of furniture there is."),
                Later("hilde", "5", "Who left it", 8, "afternoon", "season:winter",
                    ["I asked around. Who left the chair? Nobody knew. A mystery, in a hall of forty.", "?fact:hilde_sit|I sat in it every afternoon, for a week. Each day a small gift appeared on the arm. A mitten. A biscuit. A pressed flower.", "?fact:hilde_stand|I stood by it, mostly, and glared. The gifts appeared anyway, on the arm. A mitten. A biscuit. A pressed flower.", "I found the culprit at last. A boy, eight, who brings the gifts when I am not looking. He says: you always give. It is only fair."],
                    Ask(
                        Pick("+heart", "fact:hilde_boy;points:70", "Invite him to tea? And sit, and let him pour? Yes. A caretaker should be cared for, by someone small and very serious."),
                        Pick("wave", "fact:hilde_wink;item:mint_tea", "Pretend not to know? A wink, a biscuit in the mitten. The best game I have played in years.")),
                    "A gift is only a very polite thank-you."),
                Later("hilde", "6", "Tea for two", 10, "afternoon", "fact:hilde_sit fact:hilde_boy", 1,
                    ["He poured. Half in the cup, half on the saucer, a little on me. It was the best tea of my life.", "We sat and talked about weather, and wolves, and what a snowman thinks of the thaw. I laughed until I coughed.", "I did not count a single layer all afternoon."],
                    Ask(
                        Pick("+heart", "fact:hilde_end_tea;points:120", "Take a scarf. It is the one I finished last week. It is the thirteenth layer. It is for the one who sits."),
                        Pick("laugh", "fact:hilde_end_tea;item:fur_boots", "Boots, for the long road. They are a good pair. They are warmer than they look.")),
                    "A caretaker who is cared for does a better job. I did not know that. Now I do."),
                Later("hilde", "6b", "A chair by the fire", 10, "afternoon", "", 1,
                    ["I sit in it now, an hour a day. I take my knitting. The wool gets less done, and I get a good deal more.", "People nod as they pass. Nobody says a word. They know. It is the most respectful silence I have ever been given.", "I am a caretaker with a chair. It is a very good title."],
                    Ask(
                        Pick("+heart", "fact:hilde_end_chair;points:100", "Sit across from me, while I knit? We will not talk. It is how you know the chair is working."),
                        Pick("wave", "fact:hilde_end_chair;item:wool", "A hank of wool. Make something small. It need not be good. It need only be warm.")),
                    "A hall with a chair in it is a hall with a heart.")
            ]),
        ];
}
