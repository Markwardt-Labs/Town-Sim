namespace Markwardt.TownSim;

/// <summary>Four sagas of plays, weddings, societies and troupes.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<SagaStory> StageSagas()
        =>
        [
            Saga("players", "The Valley Players", ["lark", "teasel", "cassius", "wren"],
                Telling("players", 1, "lark", "A play at last", 4, "afternoon", "tier:2",
                    ["The valley has a story that deserves a stage. Cassius found it in the old vault: a play, three acts, no author, one very bad ending.", "@cassius It is not bad. It is unresolved. The hero dies, the heroine does not, and nobody explains why.", "@teasel I will make the costumes. I need a hero's cloak, a heroine's gown, and a very elaborate hat."],
                    Ask(
                        Pick("+heart", "fact:players_rewrite;points:50", "Rewrite the ending? Cassius will groan. Lark will sing. And the hero, who is a hat, gets to live. I like that."),
                        Pick("laugh", "fact:players_keep;skill:cooking:40", "Keep the bad ending? Honest. A play that makes people argue on the way home. It is a very good kind of play."),
                        Pick("dance", "fact:players_rewrite;item:flower_crown", "A dance in the first act? Why not. A crown, for the heroine. She will be told it is made of laurel. It is not.")),
                    "Rehearsal is tomorrow, at the old barn. Bring a candle."),
                Telling("players", 2, "wren", "The stray in the wings", 4, "dusk", "",
                    ["I am the prompter. I sit at the side with a book and a very sleepy dog. He is the audience. He has not complained yet.", "?fact:players_rewrite|The new ending has a line that makes me cry. Cassius wrote it at midnight. He will deny it.", "?fact:players_keep|The old ending is dreadful, and the cast loves it. They die very loudly. Ash barks at the funeral.", "@lark The heroine has lost her voice. The night before the opening. A cold, a dry throat, a broken heart."],
                    Ask(
                        Pick("+heart", "fact:players_understudy;points:50", "Go on as the understudy? You know all the lines. You have watched every rehearsal. A role is only a coat that someone else has warmed."),
                        Pick("wave", "fact:players_tea;item:honey", "Honey for the throat? A hot tea, and a promise of silence for a day? Lark will whisper the lines. The audience will lean in.")),
                    "The show must go on. It always does, it only changes who is wearing the hat."),
                Telling("players", 3, "teasel", "Curtain", 6, "night", "",
                    ["The barn was full. Forty chairs, sixty people, a dog on the stage. The curtain was a bedsheet. It swayed. It was perfect.", "?fact:players_understudy|You went on and said every line. Nobody guessed. The audience clapped at the wrong time, which is the best sort of applause.", "?fact:players_tea|Lark whispered, and the whisper carried to the back. A very old trick, and a very good one.", "At the end, the hero lived. Or died. I could not tell. I was weeping into the hat."],
                    Ask(
                        Pick("+heart", "fact:players_end_bow;points:100", "Take a bow? You earned it. Stand where the bedsheet is thin. They can see you through it."),
                        Pick("laugh", "fact:players_end_bow;item:party_hat", "A hat, from the last act. The hero's. It has been through a lot. It is yours.")),
                    "A play is only a very long way of saying: look at us, we were here.")),
            Saga("wedding", "The Wedding Feast", ["juniper", "teasel", "lark", "rue"],
                Telling("wedding", 1, "juniper", "A cake for two", 4, "midday", "tier:2",
                    ["A couple from the next valley is to be married on Saturday. They have asked me for the feast. Eighty guests, one cake.", "@rue I will make the cups. Eighty. Each with a different thumbprint, so no one takes the wrong one home.", "@teasel And I am making the dress. And a waistcoat. And a very small bow tie for the best man, who is a dog."],
                    Ask(
                        Pick("+heart", "fact:wedding_grand;points:50", "Make it grand? Four tiers, sugar flowers, a dozen dishes? A wedding is no day for being modest."),
                        Pick("laugh", "fact:wedding_simple;skill:cooking:50", "Keep it simple? A single big loaf, a pot of stew, a bowl of berries? It is how a village marries. It is also how you remember it."),
                        Pick("wave", "fact:wedding_grand;item:flour:10", "Flour, for the base. Ten, to start. I will probably need forty.")),
                    "A cake is only a very large promise."),
                Telling("wedding", 2, "rue", "Eighty cups", 4, "afternoon", "",
                    ["Seventy-one cups, and nine more in the kiln. Every thumb different. I have started to enjoy it.", "?fact:wedding_grand|The grand feast wants grand cups, and I have made them tall, with a lip like a swan's neck. Juniper has asked for them to be dishwasher safe. I do not know what that is.", "?fact:wedding_simple|The simple feast wants plain cups. I have made them round and heavy, the sort you can drop and forgive.", "@lark I have a song. It is the one for the first dance. It has a verse for each guest, so everyone is in it. Eighty verses. I am on forty-one."],
                    Ask(
                        Pick("+heart", "fact:wedding_verse;points:50", "Add a verse for yourself? Your name, a rhyme, a wish for the couple? Yes. It will be the nicest one."),
                        Pick("wave", "fact:wedding_short;item:tuning_fork", "Cut it down to a chorus? A wise idea. A fork, for the key. Everyone should start in the same place.")),
                    "A cup is only a small, quiet hand that holds a toast."),
                Telling("wedding", 3, "teasel", "The dress, the dog", 6, "dawn", "",
                    ["The dress is done. White, with a seam of green at the hem. The groom's waistcoat is the same. The dog's bow tie is the size of a coin.", "The dog tried it on and sat down, very still, and looked at me. I think he was a little moved.", "The bride came for the last fitting. She asked if she could keep the pins. She said she wanted a bit of the work, not just the finish."],
                    Ask(
                        Pick("+heart", "fact:wedding_pins;points:60", "Give her the pins? Yes. A handful, in a twist of paper. A bride who wants the stitching is a bride who will look after the stitches."),
                        Pick("laugh", "fact:wedding_hem;skill:foraging:40", "Hide one in the hem for luck? Ha. A pin in the hem. A very small, very pointed secret.")),
                    "A wedding dress is the only thing I have made that is meant to be seen and forgotten at the same time."),
                Telling("wedding", 4, "lark", "The first dance", 8, "dusk", "",
                    ["The feast was a triumph. The cake stood, the cups held, the dog kept his tie. The couple danced, badly, in a circle, to a song of eighty verses.", "?fact:wedding_verse|Your verse came at the thirty-ninth. The whole room sang it. A line about a friend with a very kind hand.", "?fact:wedding_short|I cut it to a chorus, and the whole room sang it twice, and then once more, because nobody wanted to stop.", "I have never been so happy to have a very long song. Thank you for being in it."],
                    Ask(
                        Pick("+heart", "fact:wedding_end_dance;points:120", "Dance the last dance? There is always one more. It is the best one. It has no verses at all."),
                        Pick("laugh", "fact:wedding_end_dance;item:wine_grape", "A bottle, from the table. The couple left it for you. It has a ribbon, and a very small, very sincere note.")),
                    "A wedding is only a very large song that everyone agrees to sing.")),
            Saga("seventh", "The Society of the Seventh Tea", ["elowen", "cassius", "ione", "odile"],
                Telling("seventh", 1, "elowen", "A small invitation", 4, "dusk", "tier:2",
                    ["I am inviting you to a small society. We meet on the first night of every season. We drink the seventh tea. We tell each other one true thing.", "@cassius We have no name. We have no rules. We have a very good kettle.", "@odile The tea has a tiny kick. Not harmful. Merely honest."],
                    Ask(
                        Pick("+heart", "fact:seventh_join;points:50", "Join? Yes. Sit in the circle. Say one true thing. Drink the tea. It will taste of rain."),
                        Pick("laugh", "fact:seventh_watch;skill:foraging:40", "Watch from the doorway? A fair place to start. The kettle will wait. So will the true thing."),
                        Pick("lookout", "fact:seventh_join", "A long look at the circle, and a nod? That is how it begins.")),
                    "The first true thing is always the smallest."),
                Telling("seventh", 2, "ione", "Four true things", 4, "night", "",
                    ["We sat in the old observatory. The kettle sang. The tea went round. We each said one thing.", "?fact:seventh_join|You said yours, quietly, in the middle of the circle. Nobody laughed. Nobody commented. It was kept.", "?fact:seventh_watch|You watched from the door and held the lantern. It was the best part to take. A candle for the circle.", "@cassius Mine was that I have never finished a book. Not one. I read to the last page and put it down, and it is still open in my head."],
                    Ask(
                        Pick("+heart", "fact:seventh_keep;points:50", "Keep every true thing secret? Yes. It is the only rule. A secret is a kind of trust."),
                        Pick("wave", "fact:seventh_tell;item:star_shard", "Tell one, only one, to a friend? Gently. It is how a society grows. A star shard, for the long night.")),
                    "A true thing is only a very small star that has been named."),
                Telling("seventh", 3, "odile", "The eighth tea", 6, "dusk", "fact:seventh_join",
                    ["We made an eighth tea. It is the tea of the society. It has a pinch of every other, and a drop of whatever we confessed.", "It is pale, and sweet, and faintly smoky. It tastes like the end of a long day, with a friend.", "I wrote the recipe on the inside of the kettle lid. In my own handwriting, which is very bad. It is the only recipe I trust."],
                    Ask(
                        Pick("+heart", "fact:seventh_end_tea;points:100", "Take a tin of the eighth? It is for the next time you have something true to say. It will keep."),
                        Pick("laugh", "fact:seventh_end_tea;item:mint_tea:3", "Three small cups, for later. They are a gift from the society. They will not explode.")),
                    "A society is only a few people who agree to keep a kettle warm.")),
            Saga("troupe", "The Troupe at the Crossroads", ["lark", "samira", "teasel", "marigold"],
                Telling("troupe", 1, "samira", "A wagon on the road", 4, "afternoon", "tier:2",
                    ["A caravan stopped at the crossroads. Not mine. Painted wagons, a cart of masks, a man on stilts juggling five apples.", "@lark A troupe! A real one! They want to perform on the green, in exchange for a roof and a hot meal.", "@marigold A hot meal? For twenty? I will bring every turnip I own."],
                    Ask(
                        Pick("+heart", "fact:troupe_welcome;points:50", "Give them the green, a stage, and a supper? Yes. A valley that feeds its entertainers is a valley that is entertained."),
                        Pick("laugh", "fact:troupe_test;skill:cooking:40", "Ask for a preview? A short one, at the well? Ha. A troupe would love to be asked. It is a very good trade."),
                        Pick("dance", "fact:troupe_welcome;item:apple:5", "Apples, for the juggler? He has only five. A man should have a spare.")),
                    "A troupe is only a family that has not yet unpacked."),
                Telling("troupe", 2, "teasel", "Masks and thread", 4, "dusk", "",
                    ["The troupe's costumes are in tatters. Sequins, ribbons, a cape with a tear the length of a road. They asked if I could mend them.", "?fact:troupe_welcome|I am sewing in the wagon, by candlelight. It smells of greasepaint. I have never been so content with a needle.", "?fact:troupe_test|I mended them after the preview. It was a very good preview. The man on stilts fell over, and the cape tore, and everyone cheered.", "@samira A mask, for you. The troupe's mask-maker made it. It is plain, and perfect. She says it is the face of a very good bargain."],
                    Ask(
                        Pick("+heart", "fact:troupe_mask;points:50", "Wear the mask? On the night? A bargain's face is the best one for a stage."),
                        Pick("wave", "fact:troupe_mend;item:cloth", "Help with the mending? A needle, a thread, a second pair of hands. A length of cloth for the patches.")),
                    "A costume is only a very small, very brave lie."),
                Telling("troupe", 3, "lark", "The night on the green", 6, "night", "",
                    ["The green was full. Torches, blankets, children on shoulders. The troupe played the story of the miller and the moon. It was silly and tender.", "?fact:troupe_mask|You wore the mask in the last scene. The whole green gasped. A stranger in a plain face, stepping onto a stage.", "?fact:troupe_mend|You held the cape when it tore, mid-song, and pinned it without a word. The best part of the show was not on the stage.", "At the end, they bowed. We bowed. Nobody wanted to go home."],
                    Ask(
                        Pick("+heart", "fact:troupe_end_green;points:100", "Pack the wagon with them in the morning? Wave them off? It is the kind of goodbye that is also a hello."),
                        Pick("laugh", "fact:troupe_end_green;item:minstrel_cap", "A cap, from the troupe. It has a feather, and a faint smell of woodsmoke. They said it is a very good cap for a very good friend.")),
                    "A troupe leaves, and the valley is a little more theatrical for it.")),
        ];
}
