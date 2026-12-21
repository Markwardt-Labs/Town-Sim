namespace Markwardt.TownSim;

/// <summary>The second act of the stories of the four latecomers of the valley.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<(string Villager, ArcChapter[] Chapters)> CornerActs()
        =>
        [
            ("ansel",
            [
                Later("ansel", "4", "The empty corner", 8, "midday", "tier:2",
                    ["The council has asked for a map of the whole valley, framed, for the hall. Every path, every well, every wall.", "I can draw it. I have walked it. But the bottom right corner has always been left empty, for hope.", "To frame a map is to finish it. I am not certain I can."],
                    Ask(
                        Pick("+heart", "fact:ansel_finish;points:60", "Fill the corner? With what? ...With the thing nobody has charted yet: the people. A small drawing of each house. Yes. That is a corner worth having."),
                        Pick("laugh", "fact:ansel_blank;skill:foraging:40", "Leave it blank, and call it a feature? A deliberate void? The council will adore it. They adore anything with a name."),
                        Pick("lookout", "fact:ansel_blank", "A long look at the paper. It says nothing. Which is precisely the problem and the solution.")),
                    "A map should be accurate. It need not be complete."),
                Later("ansel", "5", "Faces on the chart", 8, "afternoon", "season:summer",
                    ["I have started the houses. Door, window, chimney, a bit of the garden. It is the finest work I have done.", "?fact:ansel_finish|The corner is filling. Each house in it a small yellow square, with a name beside. Rowan's has a crooked shelf. I could not help it.", "?fact:ansel_blank|The corner is still empty, but the rest of the map has grown tiny pictures all the same. The blank is starting to look intentional.", "Dace asked to be on it. A tiny boat. I said yes. I have never been asked to put someone in before."],
                    Ask(
                        Pick("+heart", "fact:ansel_all;points:70", "Everyone on it? Every name, every door? It will take weeks. I will do it. A map is only a very long list of thank-yous."),
                        Pick("wave", "fact:ansel_few;item:parchment", "A few, then? The ones who ask? A chart with a small crowd is still a crowd. Take a sheet, and sketch your own.")),
                    "Keep your hand steady. The ink is very fond of your sleeve."),
                Later("ansel", "6", "The finished map", 10, "dusk", "fact:ansel_finish fact:ansel_all", 1,
                    ["It is framed. It hangs in the hall. People crowd round it and find their own door.", "In the bottom right corner is a very small figure with a walking stick and a pencil behind its ear. I did not draw it. I do not know who did.", "I have decided it is me. A map should have its maker, somewhere in the margin."],
                    Ask(
                        Pick("+heart", "fact:ansel_end_figure;points:120", "Look for your own house. There. Do you see the tiny person at the gate? That one is you. I added it this morning."),
                        Pick("laugh", "fact:ansel_end_figure;item:sea_chart", "A chart, for the road. Mine, copied twice. One of them has a smudge on the corner. It is a very particular smudge.")),
                    "I did not think I could finish a map. I did not think I could be in one."),
                Later("ansel", "6b", "An open margin", 10, "dusk", "", 1,
                    ["The map hangs in the hall with the corner empty. People ask what it is for. I say: whatever you like.", "A child drew a small star there last week, in pencil. It has stayed. It does not look out of place.", "I think it is the best part of the chart. It was never mine to fill."],
                    Ask(
                        Pick("+heart", "fact:ansel_end_margin;points:100", "Add something yourself, in pencil? Small, and light. A map should be a conversation."),
                        Pick("wave", "fact:ansel_end_margin;item:parchment", "A sheet, for your own chart. Start with the bottom right. It is the only honest place.")),
                    "A map is only a promise that someone has been there.")
            ]),
            ("linden",
            [
                Later("linden", "4", "A second queen", 8, "midday", "tier:2",
                    ["A cell in the east hive is capped, large and long. A new queen is coming. The old queen is not pleased.", "A hive cannot hold two. One must leave, or one must lose. I do not interfere. I am only the steward.", "The workers are in two minds. I can hear it in the hum. Half hopeful, half grieving."],
                    Ask(
                        Pick("+heart", "fact:linden_split;points:60", "Split the hive, and let the old queen go with half? Yes. A new box, in the apple tree. She will like the view."),
                        Pick("laugh", "fact:linden_wait;skill:farming:40", "Wait and see? The bees will sort it out. They have been doing it a good deal longer than I have."),
                        Pick("lookout", "fact:linden_wait", "A long look at the hive? Yes. They like to be watched, quietly. It makes them feel important.")),
                    "A hive is a very old kind of parliament."),
                Later("linden", "5", "The new box", 8, "afternoon", "season:spring",
                    ["It is spring. The air is dense with swarms, like tiny weather.", "?fact:linden_split|The old queen left in the afternoon, with half the hive. They settled in the apple tree, as planned, as if they had thought of it.", "?fact:linden_wait|The bees sorted it. The old queen left in a swarm, wild, and landed on the church. The priest was gracious about it.", "Now I have two hives, and the old queen is in neither of my boxes. She is somewhere, buzzing, with a plan."],
                    Ask(
                        Pick("+heart", "fact:linden_find;points:70", "Look for her? With a box, and a bit of sugar water, and a lot of patience? Yes. We will find her by following the hum."),
                        Pick("wave", "fact:linden_free;item:honey", "Let her go? A queen who left is a queen who chose. A jar of honey, for the road. The bees say goodbye.")),
                    "Bees are a very good argument against ownership."),
                Later("linden", "6", "The wild hive", 10, "afternoon", "fact:linden_split fact:linden_find", 1,
                    ["We found her in a hollow oak at the edge of the wood. A wild hive, golden with new comb.", "I did not take her. I sat on a stump and listened for an hour. It was the loveliest hum I had ever heard.", "Now there are three hives in the valley. Two of mine. One of hers. They greet each other, in the air, in the morning."],
                    Ask(
                        Pick("+heart", "fact:linden_end_wild;points:120", "Leave the oak alone, always? Of course. A wild hive is a gift. A very sticky, very busy one."),
                        Pick("laugh", "fact:linden_end_wild;item:honey:3", "Honey, from the wild oak. She sends it by way of me. It tastes like the whole wood.")),
                    "A beekeeper is only a guest in a very old house."),
                Later("linden", "6b", "Three hives", 10, "afternoon", "", 1,
                    ["It all settled down. The old hive, the new hive, and a swarm that went its own way. I am at peace with the numbers.", "I used to want every bee in a box. I want them well, now. Boxes are only one way to be well.", "I put out a little dish of sugar water for the wild ones. They never say thank you. I never expect it."],
                    Ask(
                        Pick("+heart", "fact:linden_end_dish;points:100", "Put out a dish yourself? A saucer, on a post. It will be the best five minutes of your week."),
                        Pick("wave", "fact:linden_end_dish;item:beeswax", "Some wax, from the old hive. It will smell of the whole spring.")),
                    "A hum is a very good kind of company.")
            ]),
            ("dace",
            [
                Later("dace", "4", "The ferry gets a sail", 8, "midday", "tier:2",
                    ["The council wants a bigger ferry. A sail, a second oar, a bench for the elderly. A proper boat.", "I have rowed the old one for twenty years. It smells of my hands. It knows my stroke.", "I do not want a better boat. I want the one I have. But a ferry is not mine. It belongs to the crossing."],
                    Ask(
                        Pick("+heart", "fact:dace_new;points:60", "Take the new boat? Yes. A ferryman serves the passengers, not his own comfort. ...It still feels like leaving a friend on the bank."),
                        Pick("laugh", "fact:dace_old;skill:fishing:40", "Keep the old one, and add a sail? A hybrid? A boat with a past and a future. That I can do."),
                        Pick("lookout", "fact:dace_old", "A long look at the water. It does not care which boat. It only cares that someone crosses.")),
                    "A river is a patient teacher. It says: change, or be carried."),
                Later("dace", "5", "Wind in the sail", 8, "afternoon", "season:spring",
                    ["The sail went up. It billowed. It slapped me in the face. A very good start.", "?fact:dace_new|The new boat is wide and slow and kind. The elderly love it. I find I rather do too, though I would never say so.", "?fact:dace_old|The old boat wears its sail awkwardly, like a borrowed hat. It sails, though. It sails very straight.", "She came back. The passenger who stayed. She stood at the landing in the wind and waved, and I am sure it was me she waved at."],
                    Ask(
                        Pick("+heart", "fact:dace_cross;points:70", "Take her across? Without being asked? Yes. I should. I will row, and she can watch the water. Or the ferryman."),
                        Pick("wave", "fact:dace_wait;item:rope", "Wait for her to ask? A ferryman waits. It is half the job. A coil of rope for the mooring, from my best stock.")),
                    "A crossing is two shores that have agreed to meet."),
                Later("dace", "6", "A shared crossing", 10, "dusk", "fact:dace_new fact:dace_cross", 1,
                    ["We crossed together. She took an oar. I took the other. It was the first time in twenty years I rowed beside someone.", "We did not speak. The river did it for us, with the little sounds it makes against a hull.", "At the far landing she kissed me on the cheek, and I did not fall in. A small miracle."],
                    Ask(
                        Pick("+heart", "fact:dace_end_oars;points:120", "Take an oar. Come, if you like, for the next one. There is room on the bench for three."),
                        Pick("laugh", "fact:dace_end_oars;item:fish_stew", "A stew, from the far landing. She made it. It tastes like someone who has been waiting a good while.")),
                    "I have rowed alone for years. It is better with a second oar."),
                Later("dace", "6b", "The ferryman's rest", 10, "dusk", "", 1,
                    ["I rest on Sundays now. The council found a substitute, a nervous lad who reads the river like a bill.", "I sat at the landing and did nothing. For an hour. It was the longest hour of my life.", "I think I will do it again. It was lovely."],
                    Ask(
                        Pick("+heart", "fact:dace_end_rest;points:100", "Sit with me at the landing? We will say nothing. The river will fill the gaps."),
                        Pick("wave", "fact:dace_end_rest;item:rope", "A coil of rope, for your own boat. It will hold.")),
                    "The best part of a crossing is the standing, after.")
            ]),
            ("rue",
            [
                Later("rue", "4", "A thumb of her own", 8, "afternoon", "tier:2",
                    ["I tried a pot with my own thumbprint. Just one. It looked wrong. Like a pot with a stranger's name.", "Then I turned it over, and my mother's was there too, on the base. Two marks, side by side.", "I have never seen both on the same pot. It made me cry onto the glaze."],
                    Ask(
                        Pick("+heart", "fact:rue_both;points:60", "Keep both? On every pot? Two thumbs, hers and mine? ...Yes. A line of makers. It is a good way to sign something."),
                        Pick("laugh", "fact:rue_hers;skill:cooking:40", "Go back to hers alone? Fair. It is her mark that makes them mine."),
                        Pick("lookout", "fact:rue_both", "A look at the pot. It says nothing. It looks perfectly happy.")),
                    "A pot is a very quiet kind of family tree."),
                Later("rue", "5", "A visitor with sharp eyes", 8, "midday", "season:fall",
                    ["A woman came into the shop. Old, thin, with a hand over her eyes. My mother, I thought. It was not. A sister of hers, from the south.", "?fact:rue_both|She picked up the pot with two thumbs and held it a long time. She said: that is Mara's thumb. And that is her daughter's.", "?fact:rue_hers|She picked up the pot with the one thumb and said: that is Mara's. Do you make them, or does she?", "She has brought news. My mother is alive. She is ninety, and in a little house on the coast, and she asks after me."],
                    Ask(
                        Pick("+heart", "fact:rue_go;points:70", "Go to her? Yes. By the coast road, with a pot in a basket. A blind woman can still hold a pot. I will put her thumb on it."),
                        Pick("wave", "fact:rue_write;item:parchment", "Write first? Yes. A letter, in clay, if I could. A sheet of parchment will do. Take one, and write beside me.")),
                    "A mother is only a long road behind you that you can still turn round on."),
                Later("rue", "6", "A pot, held", 10, "dusk", "fact:rue_both fact:rue_go", 1,
                    ["She held the pot in both hands. She found the thumbprints at once. Her own, and mine, side by side.", "She said: I always wondered who finished them. And she smiled. She had been pressing her thumb into pots in her head for years.", "We made one together, that afternoon. Three thumbs on a base. It dried on her window sill."],
                    Ask(
                        Pick("+heart", "fact:rue_end_three;points:120", "Take the third pot. It has three thumbs. It is the only one I have ever signed with a family."),
                        Pick("laugh", "fact:rue_end_three;item:clay_pot", "A pot for you, from the shop. It has two prints, hers and mine, and a space left for you.")),
                    "A thumb is only a hello that stays."),
                Later("rue", "6b", "A letter in clay", 10, "dusk", "", 1,
                    ["I wrote. She wrote back, in someone else's hand, with a thumbprint at the bottom. Hers. In ink, pressed in with a drop of tea.", "I keep it on the shelf, next to the kiln. The letter is thin and the print is large.", "It will do, for now. We have time. A potter's life is a slow kiln."],
                    Ask(
                        Pick("+heart", "fact:rue_end_letter;points:100", "Read it with me? The thumb at the bottom is the bit that matters. Do not read the words."),
                        Pick("wave", "fact:rue_end_letter;item:clay_pot", "A pot, for your own shelf. It has my thumb on it. Yours can go beside it.")),
                    "I am a potter. I hold things until they are ready to be sent.")
            ]),
        ];
}
