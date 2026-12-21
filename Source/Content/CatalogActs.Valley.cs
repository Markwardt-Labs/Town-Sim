namespace Markwardt.TownSim;

/// <summary>The second act of the stories of the valley's first neighbors.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<(string Villager, ArcChapter[] Chapters)> ValleyActs()
        =>
        [
            ("rowan",
            [
                Later("rowan", "4", "A stage for the square", 8, "afternoon", "tier:2",
                    ["The council wants a stage in the square. For the festivals. Twelve feet by eight.", "I have built benches and shelves. Nothing anybody climbs on. A thing like that can fall, with people on it.", "I have drawn it six times. Each time the corner posts get a little thicker."],
                    Ask(
                        Pick("+heart", "fact:rowan_plan;points:60", "Draw it with me? Hm. Chalk on the floor, full size. Yes. A thing is easier to trust once you have walked on its ghost."),
                        Pick("laugh", "fact:rowan_rush;skill:farming:30", "Build it quick and fix it after? That is how my father built. I will not say he was wrong. I will say it hurt."),
                        Pick("lookout", "fact:rowan_alone", "No answer is also an answer. I will go and think with a saw.")),
                    "Thank you for standing here while I fretted."),
                Later("rowan", "5", "Posts and doubt", 8, "dawn", "season:summer",
                    ["The posts are in. I stood on the first one this morning and my knees did the arithmetic.", "?fact:rowan_plan|The chalk outline was the best idea I had all year. I walked it a dozen times before I cut a board.", "?fact:rowan_rush|I cut fast, as you said, and one joint is out by a finger. I will not hide it. I will show you.", "?fact:rowan_alone|I did it alone, and it shows. Slow. Careful. A bit sour, like a man who has not had a conversation."],
                    Ask(
                        Pick("+heart", "fact:rowan_steady;points:70", "Hold the ladder for me? You would? Then I will climb. It is only a ladder when someone is holding the bottom."),
                        Pick("wave", "fact:rowan_bold;item:pencil_stub", "Climb it without help? Brave. Foolish. Take a pencil stub for luck. It has never failed me, and I have never trusted it.")),
                    "One more week. Then you may stand on it."),
                Later("rowan", "6", "The stage holds", 10, "dusk", "fact:rowan_plan fact:rowan_steady", 1,
                    ["It holds. Forty people stood on it at the harvest. Forty. It did not even creak.", "I put a plaque on the underside, where nobody will look. Two names. Mine, and the one who held the ladder.", "That is the whole of it. A carpenter, a stage, a name where only the worms will read it."],
                    Ask(
                        Pick("+heart", "fact:rowan_end_plaque;points:120", "Look under it later? Oh, I will not stop you. Take this, from the first board. It is yours."),
                        Pick("laugh", "fact:rowan_end_plaque;item:wood:10", "A plaque for the worms. They will be so pleased. Have the offcuts, the good oak.")),
                    "I used to be afraid of building something that mattered. I am less afraid, now."),
                Later("rowan", "6b", "The stage that creaks", 10, "dusk", "", 1,
                    ["The stage creaks. Not much. A little groan when the dancers land.", "I have put my hand on every post and every one says it is fine. The creak says it is honest.", "I am leaving it. A thing that never creaks has never been used."],
                    Ask(
                        Pick("+heart", "fact:rowan_end_creak;points:100", "Hum along to the creak? It is almost a tune. Almost. I will sand it never."),
                        Pick("wave", "fact:rowan_end_creak;skill:farming:40", "You walked it without fear. Good. That is the review I wanted.")),
                    "Level is easy. Honest is harder. I think I am getting there.")
            ]),
            ("marigold",
            [
                Later("marigold", "4", "The seed library", 8, "midday", "tier:2",
                    ["The seed tin is empty! No, not empty. Out. Lent. Forty neighbours have a little of it, in twist-ups of paper.", "I wrote nothing down. I trusted. A farmer should trust, but a gardener should keep a list.", "Help me make a library of it? A drawer, labels, a rule that you bring back more than you take."],
                    Ask(
                        Pick("+heart", "fact:marigold_library;points:60", "A drawer in the tavern! In the open, with a little bell! Yes, yes, yes. I could kiss a turnip."),
                        Pick("laugh", "fact:marigold_loose;skill:farming:40", "Let it all drift? Seeds travel. They always have. I will pretend I thought of it."),
                        Pick("dance", "fact:marigold_loose;item:daffodil", "A dance for the seeds! They will want to bloom at the wedding.")),
                    "Gardens are only conversations that happen slowly."),
                Later("marigold", "5", "A tin that came back", 8, "dawn", "season:fall",
                    ["A tin came back this morning. Left on my step. Seeds in it that I never gave. Marrow, marrow, marrow. And a note.", "?fact:marigold_library|It came through the library, with the stamp and the ribbon. I wept in the parsnips.", "?fact:marigold_loose|It drifted home, like a letter. The note says only: thank you for the seeds. I never learned who.", "The note is in a hand I do not know. Do you know it?"],
                    Ask(
                        Pick("+heart", "fact:marigold_knows;points:70", "You know whose hand? Oh. Oh, how lovely. Do not tell me. Let me be told by a flower."),
                        Pick("lookout", "fact:marigold_wonders", "A good long look at the note. Yes. I love a mystery that grows.")),
                    "I will plant the marrows by the door. They will stare at the lane until someone confesses."),
                Later("marigold", "6", "The long table", 10, "dusk", "fact:marigold_library fact:marigold_knows", 1,
                    ["I laid a long table in the garden. Forty chairs, forty plates, nothing on any of them but what grew here.", "Every person who ever borrowed a seed came. They brought what they grew. The plates filled and no one said a word about it.", "That is the whole harvest. Not the pumpkin, not the ribbon. This."],
                    Ask(
                        Pick("+heart", "fact:marigold_end_table;points:120", "Sit at the head? No, no. At the middle. Where the marrows are."),
                        Pick("laugh", "fact:marigold_end_table;item:pumpkin_pie", "A toast to turnips! Eat. Take the pie. The turnips are listening.")),
                    "I talk to plants. I have been told it is a flaw. It brought forty people to a table."),
                Later("marigold", "6b", "Seeds in the wind", 10, "dusk", "", 1,
                    ["The wind took half my seed in a gust. Scattered over the lane, the hedge, the field.", "I cried for a minute. Then I looked at the lane, and there were no weeds. Only marigolds, and one very surprised cabbage.", "Gardeners do not plant a thing. We only agree to its going."],
                    Ask(
                        Pick("+heart", "fact:marigold_end_wind;points:100", "Stand in the lane with me? Yes. See how it rolls? Like green water."),
                        Pick("dance", "fact:marigold_end_wind;item:sunflower", "A dance in the cabbages! They have no shame either.")),
                    "Come by in the summer. The lane will be shouting.")
            ]),
            ("bram",
            [
                Later("bram", "4", "Verses for the anvil", 8, "dusk", "tier:2",
                    ["The three lines were not enough. I have written more. Eleven pages. All about iron.", "Nobody writes about iron. They write about gold, and swords, and the sea. Iron is the thing that holds the door.", "I will not read them. Take the pages. Read them when you are alone."],
                    Ask(
                        Pick("+heart", "fact:bram_pages;points:70", "You will read them? Slowly? Good. Do not tell me what you think. Tell me which line you stopped on."),
                        Pick("lookout", "fact:bram_unread", "You will not? That is fair. I will burn them in the forge. They will make a good flame."),
                        Pick("laugh", "fact:bram_pages;item:iron_bar", "Laugh, then. A poem about iron is funny. I will laugh with you. Have a bar. I made it between lines.")),
                    "Verse is only a very slow hammer."),
                Later("bram", "5", "A reader", 8, "afternoon", "season:winter",
                    ["?fact:bram_pages|You stopped on the sixth page. I saw the fold. The part about the bellows.", "?fact:bram_unread|The pages are still in the drawer. I did not burn them. A man cannot burn his own mother tongue.", "Orrin wants to read it at the festival. Orrin! A stonemason reading verse about iron.", "I said I would think about it. I have been thinking since the cock crowed."],
                    Ask(
                        Pick("+heart", "fact:bram_reads;points:80", "You will stand beside me while I read? Then I will read. Do not look at me. Look at the anvil."),
                        Pick("wave", "fact:bram_refuses;skill:mining:40", "Tell him no? Yes. I will be short with him. Shorter than the poem.")),
                    "Iron does not care who reads it. I find that a comfort."),
                Later("bram", "6", "A reading at the forge", 10, "dusk", "fact:bram_pages fact:bram_reads", 1,
                    ["Nine people came. Orrin brought a stool. Marigold wept before I began.", "I read the one about the door. They were quiet for a long time. Then Tamsin asked if the bellows had a sequel.", "I have never been so afraid, or so tall."],
                    Ask(
                        Pick("+heart", "fact:bram_end_reading;points:120", "Take the hammer-head, the old one. I made it before I knew I would write. It is only fair that you keep it."),
                        Pick("laugh", "fact:bram_end_reading;item:iron_bar:3", "Tamsin's question was a fair one. There will be a sequel. About copper. Do not tell her.")),
                    "A forge is a poem that gets hot."),
                Later("bram", "6b", "The unread pages", 10, "dusk", "", 1,
                    ["The pages are in the forge drawer. I read them, alone, sometimes, at dusk.", "They are not good. They are not bad. They are mine, and no one needs to hear them for them to be true.", "I do not want a reading. I want one friend who knows they are there."],
                    Ask(
                        Pick("+heart", "fact:bram_end_drawer;points:100", "You know they are there. That is enough. Sit on the stool. The forge is warm."),
                        Pick("wave", "fact:bram_end_drawer;item:iron_bar", "A bar for your trouble. I do not know what else to give a friend who does not ask.")),
                    "Someone knowing is the same as being read, only quieter.")
            ]),
            ("sable",
            [
                Later("sable", "4", "The pup grows", 8, "afternoon", "tier:2",
                    ["The pup has a name now. Not a good one. Burr. Because it sticks.", "It chews boots. Every boot I own, one after another, in order of price.", "I am too old to train a dog. That is what I tell everyone, and the dog hears it and eats another shoe."],
                    Ask(
                        Pick("+heart", "fact:sable_trains;points:60", "Train it together? Hm. You hold the treat. I will hold my tongue. We will see who learns first."),
                        Pick("laugh", "fact:sable_lets;skill:combat:40", "Let it chew? A hound that chews is a hound that guards. My mother said that. She was wrong about most things."),
                        Pick("lookout", "fact:sable_lets", "You look and say nothing. Good. The pup does the same, when it is guilty.")),
                    "Burr. Sit. ...He heard me. He is considering it."),
                Later("sable", "5", "Frost on the lane", 8, "dawn", "season:winter",
                    ["Burr found something in the snow. A hat. A shepherd's, torn, with a note inside a seam.", "?fact:sable_trains|He sat and pointed and waited. As taught. I have never been so proud of a sitting dog.", "?fact:sable_lets|He tore the hat to shreds and we found the note anyway. It works. Do not tell him.", "The note says the man is hurt. Up on the high road. We have to go before the light turns."],
                    Ask(
                        Pick("+heart", "fact:sable_rescue;points:80", "Come with me up the high road? Good. Bring a flask. I will bring the pup. The dog knows the way better than I do."),
                        Pick("wave", "fact:sable_alone;skill:combat:30", "I will go alone? No. No, you are right, I will go with the pup. He makes better company than most.")),
                    "Keep the hat. It will remind you of the first thing he ever caught."),
                Later("sable", "6", "A hound for the watch", 10, "dusk", "fact:sable_trains fact:sable_rescue", 1,
                    ["The shepherd lived. Walks with a stick now and sends us a ham every spring.", "Burr has the second hook by the door. Next to the empty one. I have stopped looking at the empty one.", "I wrote the wardens. They want him on the rolls. A hound of the watch. A name on a ledger."],
                    Ask(
                        Pick("+heart", "fact:sable_end_roll;points:120", "You will sign as witness? Good. Put your name next to his. A farmer and a dog on one line."),
                        Pick("laugh", "fact:sable_end_roll;item:bone", "A bone for the hound of the watch! He will call it a promotion.")),
                    "I am too old for a dog. I am not too old for this one."),
                Later("sable", "6b", "The empty hook", 10, "dusk", "", 1,
                    ["Burr sleeps on the second hook's rug now. I took the old collar down, and hung it in the loft.", "Not out of grief. Out of room. A new dog wants a hook of his own.", "I did not think I would feel lighter. I do."],
                    Ask(
                        Pick("+heart", "fact:sable_end_hook;points:100", "Come in out of the cold, then. The tea is on and the pup is asleep. Do not wake the pup."),
                        Pick("wave", "fact:sable_end_hook;item:bone", "A bone for him. He will pretend he did not want it.")),
                    "Nine winters, and now more. That is what a hook is for.")
            ]),
            ("finn",
            [
                Later("finn", "4", "A bigger boat", 8, "dawn", "tier:2",
                    ["The sprat was the last thing I caught that mattered. For a month I have caught nothing.", "I have been sitting in the boat and reading the water instead. It is a very long book and it has no index.", "Maybe the legend is not a fish. Maybe it is the sitting."],
                    Ask(
                        Pick("+heart", "fact:finn_sit;points:60", "Sit with me in the boat, then. No rod. Only the water. I will tell you when it is quiet."),
                        Pick("laugh", "fact:finn_cast;skill:fishing:50", "Cast at nothing? Ha. A line is a thought. A thought can be cast at anything."),
                        Pick("lookout", "fact:finn_sit", "Look at the lake? Yes. It has been looking at me for fourteen years.")),
                    "Thank you for not asking what I caught."),
                Later("finn", "5", "The one that did not bite", 8, "afternoon", "season:summer",
                    ["Something large is circling the deep end. Not biting. Looking.", "?fact:finn_sit|We sat out there for an hour and the water went still. Then a back, as long as the boat, rolled once and was gone.", "?fact:finn_cast|I cast at nothing, as you said. And nothing, at last, cast back. A ring, as wide as the pier.", "Tell me what to do. Stay? Go? Offer it something?"],
                    Ask(
                        Pick("+heart", "fact:finn_offer;item:carp", "Offer it a carp? A fair trade. A carp for a look. I will leave it on the stone."),
                        Pick("wave", "fact:finn_leave;points:60", "Leave it alone? Yes. A thing like that is not ours to catch. It is ours to have seen.")),
                    "Whatever it is, it is a good neighbour. Quiet. Big. Rude."),
                Later("finn", "6", "The Legend, at last", 10, "dawn", "fact:finn_sit fact:finn_leave", 1,
                    ["It came up beside the boat this morning. A long grey back, an eye like a dinner plate.", "It looked at me. I looked at it. Neither of us did anything. It was the best catch of my life.", "I did not tell anyone but you. Now I am telling you again, so it is true."],
                    Ask(
                        Pick("+heart", "fact:finn_end_seen;points:120", "I will never catch it. I will always have seen it. Take this. The good rod. It never caught a thing worth the telling."),
                        Pick("laugh", "fact:finn_end_seen;item:legend_fish", "It will think I am a coward. I will let it. Take this. It is only a picture, of course.")),
                    "A fisherman is a patient man who has made a friend of what he cannot catch."),
                Later("finn", "6b", "A long line", 10, "dawn", "", 1,
                    ["I took the offering out again. The carp was gone. A silver scale in its place, as big as my hand.", "I think it is a thank-you. Or a bill. With fish you never know.", "I have hung it in the boat. When I look at it, the water goes quiet."],
                    Ask(
                        Pick("+heart", "fact:finn_end_scale;points:100", "Hold it up to the light. See? It holds the whole morning. Keep it a while."),
                        Pick("wave", "fact:finn_end_scale;item:sea_glass", "A bit of sea glass for you, from the pier. It is the nearest I have to a scale.")),
                    "I am a fisherman who was paid in scale. Few can say that.")
            ]),
            ("elowen",
            [
                Later("elowen", "4", "Who gets the heat", 8, "midday", "tier:2",
                    ["The warm seam under the fern. Everyone has an opinion. A bath, a forge, a greenhouse.", "Bram wants it for the forge. Yarrow, a spring. Hazel, a barn for the calves in winter.", "I only wanted the fern. A very small want, and now the whole valley is leaning on it."],
                    Ask(
                        Pick("+heart", "fact:elowen_share;points:60", "Share it? A little for each? Oh, you would. It is the kind of answer that sounds like soup."),
                        Pick("laugh", "fact:elowen_fern;skill:foraging:50", "Keep it for the fern? Selfish. Perfect. I am a small woman with a small want."),
                        Pick("lookout", "fact:elowen_share", "A long look at the hollow. Yes. It looks like it is thinking about it too.")),
                    "I will brew something and decide while it steeps."),
                Later("elowen", "5", "A tea for the quarrel", 8, "dusk", "season:fall",
                    ["I made the eighth tea. It has no name. It is for neighbours who are cross and do not know why.", "?fact:elowen_share|I poured it for Bram and Yarrow at the same table. They argued about the heat and ended up laughing about the fern.", "?fact:elowen_fern|I told them the fern would stay. They sulked. Then they drank the tea and sulked more kindly.", "The tea works. I am not sure it should. It feels like cheating."],
                    Ask(
                        Pick("+heart", "fact:elowen_cheat;points:70", "It is not cheating. It is kindness with a spoon. Take a pot. Give it to someone who has not spoken to a sibling in years."),
                        Pick("wave", "fact:elowen_honest;item:mint_tea", "Better to be honest? Yes. Next time, I will say it with my mouth. Here, the old tea. It only cures colds.")),
                    "A tea can ask. It cannot decide."),
                Later("elowen", "6", "The warm hollow shared", 10, "midday", "fact:elowen_share fact:elowen_cheat", 1,
                    ["They dug a little. Just a channel, one spade deep. The heat goes to the greenhouse, the baths, the forge.", "The fern did not mind. It grew taller. It leans on the warm pipe like an old man on a fire.", "I think I have been afraid that sharing would make it smaller. It made it more."],
                    Ask(
                        Pick("+heart", "fact:elowen_end_share;points:120", "Sit by the fern a while. It listens. Not to everything. To the good parts."),
                        Pick("laugh", "fact:elowen_end_share;item:glowcap", "A gift from the hollow. It glows when you are kind. It will glow all evening.")),
                    "I did not need to keep it. I only needed to know it was safe."),
                Later("elowen", "6b", "Ferns and quiet", 10, "midday", "", 1,
                    ["The hollow stayed as it was. A seam of warmth, one fern, and a path that leads nowhere.", "Nobody dug. Nobody asked again. The quiet came back.", "I sit here most evenings. It is the one place I do not brew anything."],
                    Ask(
                        Pick("+heart", "fact:elowen_end_quiet;points:100", "Sit and say nothing, then. It is the best tea I make."),
                        Pick("wave", "fact:elowen_end_quiet;item:mint_herb", "A sprig, for the path. It will grow where we have walked.")),
                    "Hush. The fern is thinking.")
            ]),
            ("juniper",
            [
                Later("juniper", "4", "The regular's wife", 8, "dusk", "tier:2",
                    ["The man who says nothing. He came in, sat, and said: it was the barley.", "His wife's broth. She used to put barley in it, and a spoon of something sharp. He never learned what.", "I have been trying for a week to cook it. Every pot comes out good. Not hers."],
                    Ask(
                        Pick("+heart", "fact:juniper_ask;points:60", "Ask him what it tasted like? Yes. A person can describe a taste better than a recipe. I will sit with him and listen."),
                        Pick("laugh", "fact:juniper_guess;skill:cooking:50", "Guess? Throw in a spoon of everything sharp? Ha! Someone has to be reckless in this kitchen."),
                        Pick("wave", "fact:juniper_guess;item:rolled_oats", "Barley, of course. You are right. Here, a bag of oats, near enough. I will start there and be humble.")),
                    "A recipe is only a memory with measurements."),
                Later("juniper", "5", "The sharp spoon", 8, "dusk", "season:winter",
                    ["He told me. Sitting there, hat in his hands. Small, sharp, green. A weed she grew by the step.", "?fact:juniper_ask|I wrote it all down as he spoke. The sound of her ladle on the pot. The way she hummed. It is all in the notes.", "?fact:juniper_guess|My wild guess had a bit of lemon in it. He winced. Then said: closer. Then said: no, it is the weed.", "Do you know the weed? Wild, sharp, grows by steps. I think it is sorrel."],
                    Ask(
                        Pick("+heart", "fact:juniper_sorrel;item:sorrel", "Sorrel! Of course. I will pick a handful at dawn. Come tomorrow. Eat the first spoon with him."),
                        Pick("lookout", "fact:juniper_wait;points:60", "Look for it together? Yes. A weed should be found by someone who loves it.")),
                    "I will not change a thing but the spoon. His soup, her barley."),
                Later("juniper", "6", "Her broth", 10, "dusk", "fact:juniper_ask fact:juniper_sorrel", 1,
                    ["He tasted it. Closed his eyes. Said nothing for a full minute.", "Then he said: she would have added more salt. And he laughed. First time in four years.", "He comes in every night still. He talks, now. Mostly about salt."],
                    Ask(
                        Pick("+heart", "fact:juniper_end_broth;points:120", "The bowl is yours. A seat at the end of the counter. His seat is the next one. They are both yours, in a way."),
                        Pick("laugh", "fact:juniper_end_broth;item:mushroom_soup", "A bowl of the new one, to go. The old one is for the regular only.")),
                    "A cook does not bring people back. A cook sets a table, and they decide."),
                Later("juniper", "6b", "A bowl of her own", 10, "dusk", "", 1,
                    ["I never found the weed. I made something else. Green, sharp, a little wrong.", "He tasted it. He said: it is not hers. It is yours. It is good.", "That is the nicest thing a customer has said. Better than a coin."],
                    Ask(
                        Pick("+heart", "fact:juniper_end_own;points:100", "I will put it on the wall. The Regular's Broth. Not hers. Not mine. His, I suppose."),
                        Pick("wave", "fact:juniper_end_own;item:mushroom_soup", "A bowl, for you. Do not praise it. Eat it.")),
                    "Some recipes are found. Some are made, on the spot, by accident.")
            ]),
            ("cassius",
            [
                Later("cassius", "4", "What the page said", 8, "afternoon", "tier:2",
                    ["The page. I have read it forty times. 'The builders were afraid of the dark.' And then, below: 'So they made it a room.'", "A room. A dark room. At the heart of the vault, meant to be entered, not feared.", "I have not told anyone. The council would send in guards. I would prefer a reader."],
                    Ask(
                        Pick("+heart", "fact:cassius_share;points:60", "Share it with the council? A fair thing. I will draft a memo. Three pages. A reader should be warned."),
                        Pick("lookout", "fact:cassius_keep;skill:mining:40", "Keep it quiet? Yes. I would like to be first. I admit it. Shamefully."),
                        Pick("laugh", "fact:cassius_share;item:ink_pot", "A joke about the dark? Ha. Take this ink. It does not mind.")),
                    "Scholarship is mostly deciding who to tell."),
                Later("cassius", "5", "A reader in the room", 8, "dusk", "season:spring",
                    ["I went down. Alone, then not alone. The room is round and the walls are written on.", "?fact:cassius_share|The council sent Sable and a lantern. She stood at the door and said she had not been told there was poetry.", "?fact:cassius_keep|I went alone and was frightened and thrilled. It is better to be frightened in company, I find.", "The writing is all one sentence. It goes round and round. I cannot find the end."],
                    Ask(
                        Pick("+heart", "fact:cassius_end_found;points:70", "Read it with me? A pair of eyes is a pair of eyes. Start at the door, go left. Whisper."),
                        Pick("wave", "fact:cassius_copy;item:parchment", "Copy it out? Yes. I will take a sheaf. A reader should leave with more than they came.")),
                    "A sentence with no end is only an invitation to keep reading."),
                Later("cassius", "6", "The end of the sentence", 10, "midday", "fact:cassius_share fact:cassius_end_found", 1,
                    ["We found it. The sentence ends where it begins. 'The dark is a room. Come in.'", "I sat on the floor and wept, and I am not ashamed.", "A civilisation that was afraid of the dark wrote one sentence to teach its children to enter it."],
                    Ask(
                        Pick("+heart", "fact:cassius_end_room;points:120", "Take the first copy. I wrote it out with my best nib. It ends where it begins. Read it aloud, once, in the dark."),
                        Pick("laugh", "fact:cassius_end_room;item:ink_pot", "I was wrong about the builders. They were not afraid. They were fond. Take the ink.")),
                    "A page, a room, a friend. I will not ask for more."),
                Later("cassius", "6b", "Notes in the margin", 10, "midday", "", 1,
                    ["I never found the end of the sentence. It goes round, and I go round with it.", "I have decided it does not end. A sentence that says come in does not need a full stop.", "I have been writing replies in the margins. The wall does not mind. It never has."],
                    Ask(
                        Pick("+heart", "fact:cassius_end_margin;points:100", "Write a line yourself? In pencil, low down? It will be the best thing on the wall."),
                        Pick("wave", "fact:cassius_end_margin;item:parchment", "A sheet to take away. A reader should have something to take.")),
                    "I think the builders would approve of margin notes.")
            ]),
            ("hazel",
            [
                Later("hazel", "4", "The herd grows", 8, "dawn", "tier:2",
                    ["Seven calves this spring. I have names for four. The other three I have only descriptions.", "A farm is a thing that grows past its keeper. I had a bell cow and a pail. Now I have a barn and a ledger.", "I am not sure I like a ledger."],
                    Ask(
                        Pick("+heart", "fact:hazel_help;points:60", "Help with the sums? You would? Oh good. I will bring tea and you can do the numbers while I do the cows."),
                        Pick("laugh", "fact:hazel_alone;skill:farming:50", "Do it all by feel? That is what I have done. It works. It is also exhausting."),
                        Pick("wave", "fact:hazel_help;item:hay", "A bale of hay for the ledger. It will eat the numbers if you let it.")),
                    "A farmer wants cows. A farm wants a clerk. I am somewhere between."),
                Later("hazel", "5", "The sick one", 8, "dusk", "season:summer",
                    ["Number six is off her feed. I sat up all night. She is the quietest of them. That is how I knew.", "?fact:hazel_help|The ledger told me she had not eaten since Tuesday. I would not have noticed. I am ashamed, and grateful.", "?fact:hazel_alone|I knew by the sound of her. A cow tells you, if you stay in the dark long enough.", "Odile has a tonic. I do not trust it. I do not trust anyone with a beaker."],
                    Ask(
                        Pick("+heart", "fact:hazel_tonic;points:70", "Try the tonic? A spoonful, in a bucket? Yes. A scientist and a cow. Stranger things have happened."),
                        Pick("lookout", "fact:hazel_sit;skill:foraging:30", "Sit up with her? Yes. A cow does not want a cure. She wants a friend in the dark.")),
                    "I will know by morning. A cow always tells you by morning."),
                Later("hazel", "6", "Number six, standing", 10, "dawn", "fact:hazel_help fact:hazel_tonic", 1,
                    ["She stood. At dawn, with the first light, she stood and ate a whole armful.", "I named her. Not a description. A real one. Clementine the Second.", "The ledger has a new line. It says: kept. It is the best entry I have ever made."],
                    Ask(
                        Pick("+heart", "fact:hazel_end_name;points:120", "Take the first cheese from the new batch. It is named after the calf. Hold it up. Smell it. That is a good year."),
                        Pick("laugh", "fact:hazel_end_name;item:cheese", "A cow with a number is a cow with a future. Take some cheese.")),
                    "Seven calves, and every one of them named. I did not know I had it in me."),
                Later("hazel", "6b", "A long watch", 10, "dawn", "", 1,
                    ["She came through. Slowly. A bad week, then a better. I sat with her until she could stand.", "I did not name her at once. A name is a promise. I wanted her to be well first.", "Now I have. It is a plain one. Bluebell. A good name for a cow who has been through the dark."],
                    Ask(
                        Pick("+heart", "fact:hazel_end_watch;points:100", "Sit with me a while at dawn. It is the only hour a farmer does not rush."),
                        Pick("wave", "fact:hazel_end_watch;item:milk", "A pail of fresh milk. For you. It is still warm.")),
                    "A watch is the longest kind of care. I would not trade it.")
            ]),
            ("tamsin",
            [
                Later("tamsin", "4", "The apprentice", 8, "midday", "tier:2",
                    ["There is a child at the door. Nine years old, with goggles. Says she is my apprentice.", "I did not hire an apprentice. I do not hire. I break things alone, quietly, as a professional.", "She has already fixed the ceiling. I am annoyed. I am enormously impressed."],
                    Ask(
                        Pick("+heart", "fact:tamsin_keeps;points:60", "Keep her? Teach her? Oh, no, I have no patience. And a child of nine with goggles is a catastrophe. Yes. Fine. Yes."),
                        Pick("laugh", "fact:tamsin_sends;skill:mining:40", "Send her home? She would only come back. With a better flask. I know the type. I am the type."),
                        Pick("dance", "fact:tamsin_keeps;item:copper_bar", "A dance for the apprentice! She does not know what to do with her face. Here, copper. Give her something to break.")),
                    "A mentor is only a person who has made the mistakes first."),
                Later("tamsin", "5", "The big idea", 8, "afternoon", "season:fall",
                    ["The girl wants to build a thing that makes rain. For the dry end of the valley.", "?fact:tamsin_keeps|She has been in the workshop every day. The ceiling has been spoken to. We have an arrangement.", "?fact:tamsin_sends|She came back. With a better flask, as predicted. I have never been so smug in my life.", "It will explode. I am almost certain. Which is exactly how I know it is a good idea."],
                    Ask(
                        Pick("+heart", "fact:tamsin_builds;points:70", "Build it outside, with the roof off and the door open? A sensible plan. I am deeply suspicious of it."),
                        Pick("wave", "fact:tamsin_warns;item:bomb", "Warn the neighbours? Yes. A sign. A very large sign. And a bomb for emergencies. A small one.")),
                    "Stand back. Further. There. It is only a drizzle."),
                Later("tamsin", "6", "The rain machine", 10, "dusk", "fact:tamsin_keeps fact:tamsin_builds", 1,
                    ["It rained. In the dry end of the valley, on a clear day. A neat grey square of rain, fifty feet wide.", "Hazel stood in it with her mouth open. The goats cheered, in their way.", "The girl wrote her name on the side. I let her. It was always going to be her name."],
                    Ask(
                        Pick("+heart", "fact:tamsin_end_rain;points:120", "Stand in it with me. It is wet, and cold, and perfect. Keep a little in a flask."),
                        Pick("laugh", "fact:tamsin_end_rain;item:vigor_tonic", "A tonic, to keep the rain off your nerves. My own recipe. It is mostly honey.")),
                    "I used to say a mentor leaves a mark. A mentor leaves a rain."),
                Later("tamsin", "6b", "Ceiling, repaired", 10, "dusk", "", 1,
                    ["The machine did explode. A little. The ceiling, which had been spoken to, held.", "The girl was soaked, and singing. She said it was the best day of her life.", "I said it was a decent Tuesday. Then I wrote her a letter of reference, in pencil, so she could change it."],
                    Ask(
                        Pick("+heart", "fact:tamsin_end_ceiling;points:100", "Help me build the next one? Yes. We will be careful. We will not be careful. It will be glorious."),
                        Pick("wave", "fact:tamsin_end_ceiling;item:copper_bar", "Copper, for the second attempt. It will fail more beautifully.")),
                    "A good failure is a first draft of a miracle.")
            ]),
        ];
}
