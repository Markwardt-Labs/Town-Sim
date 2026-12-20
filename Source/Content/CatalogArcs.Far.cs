namespace Markwardt.TownSim;

/// <summary>The personal stories of Soot, Varga, Pyra, Brisa, Ivar and Hilde.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> FarStories()
        =>
        [
            Story(
                "soot",
                "The Vent That Stopped",
                Shelves(("sulfur", 120)),
                Chapter(
                    "soot", 1, "A quiet vent", 2, "dawn",
                    ["Listen. Do you hear it? No. That is the point.", "Vent Nine, Aunt Griselda, has gone quiet. She breathed every four minutes for sixty years.", "I sleep on the floor to hear the ground. Last night the ground said nothing. I did not sleep."],
                    Ask(
                        Pick("+heart", "item:sulfur", "You stayed still. Good. A pulse is only heard when everyone stops. Take this. It is Griselda's, from her last good breath."),
                        Pick("lookout", "lore:soot_lore", "A look at the rock. Yes. Eyes first, ears after. Let me tell you what the older vents do."),
                        Pick("wave", "skill:mining:50", "A wave to Aunt Griselda. She is not vain. She will notice.")),
                    "I check every pulse and every vent twice. Today, three times."),
                Chapter(
                    "soot", 2, "Breath, restored", 6, "dusk",
                    ["She breathed. At dusk. A long hot sigh through the crack, and the ash rose like a flag.", "I laughed. I did not know I could. It is a short laugh, dry, like cinders.", "Hold the lamp. We are going to the lower gallery. I want to see what changed."],
                    Ask(
                        Pick("+heart", "points:100", "You are not afraid of the heat? You are, and you came anyway. That is more."),
                        Pick("laugh", "skill:combat:50", "A laugh, then. Griselda would have liked it. She had a rasp like yours."),
                        Pick("dance", "item:fire_opal", "A dance! On ash! You will singe your hem. Here, take this, it fell out of her last breath.")),
                    "Mind the heat. A ring is better than a dish. A dish is better than a hope."),
                Chapter(
                    "soot", 3, "A lantern for the deep floors", 8, "night",
                    ["Down below the mine, the dark has a weight. Lamps gutter. Eyes ache. The ground sounds different.", "I made something. A lantern with a deep lens, and a small chimney that draws the dark's own heat.", "It keeps the eyes steady. It does not cure the dark. It makes it a little less like drowning."],
                    Ask(
                        Pick("+heart", "recipe:miners_lantern", "Then take the pattern, and the first one I ever lit. Wear it on the belt. In the deepest floors, the dark presses less.", "Bring me what you find. I will listen to it with you."),
                        Pick("wave", "stock:sulfur", "A wave goodbye to the vents. I will keep sulfur on the shelf, for those who ask nicely.")),
                    "Names for the vents. Names for the lights. Now, a name for a friend.")),
            Story(
                "varga",
                "Cooling Slowly",
                [],
                Chapter(
                    "varga", 1, "A grudge in the glaze", 2, "afternoon",
                    ["Patience. Every glass cools slowly, or it shatters. Every grudge, too.", "I have been cooling one for eleven years. A man who told me my bowls were thick. They are thick. It is the point.", "I will forgive him by autumn. It has been autumn for some time."],
                    Ask(
                        Pick("+heart", "item:obsidian", "You listened to a grudge and did not mend it. Good. Take a piece of black glass. It cooled quick, and it cut me. Learn from it."),
                        Pick("laugh", "skill:mining:40", "Laugh, then, a beat late. As I do. Humor arrives on the second breath."),
                        Pick("lookout", "lore:varga_lore", "A long look at the kiln. Good. I will tell you the oldest saying I know.")),
                    "Cool slowly. Remember that."),
                Chapter(
                    "varga", 2, "The ruined firing", 6, "dusk",
                    ["The kiln went hot too fast. A whole firing, cracked. A hundred pieces.", "Pyra says I am too slow. I say I am the speed of the work. She says that is the same thing, said gently.", "We have not spoken since noon. Both in our own kilns. It is a good fight. We are both right."],
                    Ask(
                        Pick("+heart", "points:100", "You will carry a word to her? Then carry this one: 'the fire is yours, and the glass is mine, and both are lonelier apart.'"),
                        Pick("wave", "skill:cooking:50", "A wave to the fire-side. Fine. Take bread, and be a go-between."),
                        Pick("dance", null, "A dance? In a kiln yard? ...The ash is warm. Mind it.")),
                    "A dispute is only a gentler firing. It needs time."),
                Chapter(
                    "varga", 3, "Boots from slag", 8, "midday",
                    ["There is a heap of slag behind the kiln. Dull, heavy, glassy. I could never throw it away.", "Pyra said to try it on a boot. Tough, she said. Turns a blow. I thought she was mocking me.", "She was not. It is a good plate. And a better sole, with a little hide beneath."],
                    Ask(
                        Pick("+heart", "recipe:slag_boots", "Then here is the way. Slag plate, ingot, and hide. They turn a blow and keep the heat out of the heel. Pyra and I made them together. We are speaking again.", "Wear them to the Ember Depths. They are for the long way."),
                        Pick("lookout", "item:slag_plate", "A look at the heap. Yes. Take a plate. It is the first one I did not throw away.")),
                    "Tempered. Cooled. Done. Go gently.")),
            Story(
                "pyra",
                "Tending the Fire",
                [],
                Chapter(
                    "pyra", 1, "Scold, then soup", 2, "dusk",
                    ["Wrap up. You will catch a chill, standing there. Sit down. No, closer. Now eat.", "A fire is a patient. You feed it, you do not smother it. People are the same.", "I scold first. I always do. The soup follows, I promise."],
                    Ask(
                        Pick("+heart", "item:ember_stew", "You ate it without being told twice. A good patient. Take a pot for tomorrow."),
                        Pick("laugh", "skill:cooking:60", "Laugh with your mouth full, will you? Typical."),
                        Pick("lookout", "lore:pyra_lore", "A look at the flame. Good. Let me tell you how I learned to listen to it.")),
                    "Never let a fire, or a person, go out unattended."),
                Chapter(
                    "pyra", 2, "Banked for the night", 6, "night",
                    ["Banking a fire is an art. Ash over the coals, a gap for air. It sleeps and it waits.", "I do it every night. I have done it forty years. This is the first time I have had someone to show.", "Not that way. Gently. As if the fire were a child you did not wish to wake."],
                    Ask(
                        Pick("+heart", "points:110", "There. You did it. It will glow till morning. Oh, I am proud, and I will not say it again."),
                        Pick("wave", "skill:mining:40", "A wave to the embers. They do not wave back. They do glow."),
                        Pick("dance", "item:hearth_pie", "A dance at the hearth! Yes. Fire loves it. Here, a pie.")),
                    "Sleep warm. I will bank the rest."),
                Chapter(
                    "pyra", 3, "A ring against the flame", 8, "afternoon",
                    ["I have been asked, so many times, how not to burn. The answer is: you do, a little. And you heal.", "But there is a ring I make, now and then, for those who go where the fire is meaner than I am.", "It turns the worst of the blow and nothing of the warmth. A friend of the flame wears it."],
                    Ask(
                        Pick("+heart", "recipe:wardkeep_ring", "Then take the pattern, and wear it well. Heat, cold, or dark, it turns a share of the harm that no dish quite stops. Do not get burnt. Do not be reckless. Do not forget to eat.", "Scold, then soup. Always."),
                        Pick("lookout", "item:cinder_core", "A look at the fire, with respect. Take a core. It is warm. It will stay warm.")),
                    "A fire needs tending. So do you.")),
            Story(
                "brisa",
                "Traps With Names",
                Shelves(("wolf_pelt", 160)),
                Chapter(
                    "brisa", 1, "Old Reliable", 2, "dawn",
                    ["That one is Old Reliable. That one, Grumble. The small one is Sorry.", "I grade a pelt by how offended the animal looked. Old Reliable gets the best pelts. Very dignified fox.", "You have a trap-setter's patience. I can tell. You sit still for the right reasons."],
                    Ask(
                        Pick("+heart", "item:wolf_pelt", "You listened to a woman talk to her traps. Wise. Take this pelt, a good one, from a very polite wolf."),
                        Pick("laugh", "skill:foraging:50", "Laugh at Sorry. Everyone does. He is wounded."),
                        Pick("lookout", "lore:brisa_lore", "A long look at the line. Good. Come, I will show you how the snow tells its secrets.")),
                    "Never let a fire die, either. That is the other rule."),
                Chapter(
                    "brisa", 2, "The trap that sprang itself", 6, "midday",
                    ["Grumble sprang on nothing this morning. No animal, no wind. Closed on air.", "I do not believe in ghosts. I believe in cold and old iron and the creak of both.", "I did not reset it. I sat there. Something wanted to be caught, I think, and could not."],
                    Ask(
                        Pick("+heart", "points:100", "You sat with me. And did not talk. Perfect. I am telling the traps you are on the list."),
                        Pick("wave", "skill:combat:50", "A wave to the empty trap. Good. Politeness is half of trapping."),
                        Pick("dance", null, "A dance in the snow? ...You will frighten the elk.")),
                    "I reset it. It sprang again. We have an understanding now."),
                Chapter(
                    "brisa", 3, "The trap not set", 8, "afternoon",
                    ["There is a wolf. Old, grey, one ear gone. It follows my line. It has never been caught.", "I have set eleven traps for it. It has sprung them all and eaten the bait. A very polite wolf.", "I am not going to set the twelfth. I am going to leave a bone, and sit, and see what happens."],
                    Ask(
                        Pick("+heart", "item:bone", "You will sit with me? Good. Bring a flask. The cold bites, but the wolf, I think, is a softer sort."),
                        Pick("lookout", "stock:wolf_pelt", "Quiet. Good. And I will keep a few pelts for sale. From traps, not from friends.")),
                    "A trapper who learns when not to set. That is the other half of the craft.")),
            Story(
                "ivar",
                "Answer, a Day Late",
                Shelves(("lake_trout", 600)),
                Chapter(
                    "ivar", 1, "Yesterday's question", 2, "dawn",
                    ["You asked me something yesterday. About the ice.", "It is thick today. Four hand-lengths. The pike are slow. It is a good day for a long wait.", "I am always right. A day late. Hush, let me enjoy it."],
                    Ask(
                        Pick("+heart", "item:lake_trout", "You waited. Most do not. Take a trout, from the second hole. It is the colder one."),
                        Pick("laugh", "skill:fishing:60", "Laugh. I will answer that tomorrow. It will be a good answer."),
                        Pick("lookout", "lore:ivar_lore", "A look at the ice. Yes. I will tell you what it says, if you stay for the answer.")),
                    "...Come again. I will have thought of something."),
                Chapter(
                    "ivar", 2, "A hole in the silence", 6, "midday",
                    ["I hoard silences. I put them in a jar, as it were. A good one lasts weeks.", "I have a great many. I am rich. I am very rich, and a little lonely.", "I would trade one. For a little noise. Hum something."],
                    Ask(
                        Pick("+heart", "points:100", "You hummed. It was bad. It was the best thing I have heard this month."),
                        Pick("dance", "skill:fishing:50", "A dance on the ice? Mind the hole. ...It is, I admit, a fine dance."),
                        Pick("wave", "item:smelt_fry", "A wave. A day late, I wave back. Here, a fry. It is still hot. I made it yesterday, for you.")),
                    "I will think of a reply. It will be ready tomorrow."),
                Chapter(
                    "ivar", 3, "On time", 8, "dusk",
                    ["I have an answer for you. It is not late. I have been practicing.", "Yes. I do care. I have always cared. I am only slow at saying so.", "There. Done. On time. Do not make a fuss."],
                    Ask(
                        Pick("+heart", "item:burbot_chowder", "You did not make a fuss. I like that about you. Take a bowl. Hot, and ready."),
                        Pick("wave", "stock:lake_trout", "A wave on the ice. I will keep trout on the shelf, caught the same morning, for anyone who wants to eat before noon.")),
                    "I will answer the next one right away. Perhaps.")),
            Story(
                "hilde",
                "The Caretaker Cared For",
                Shelves(("winter_tonic", 300)),
                Chapter(
                    "hilde", 1, "Count the layers", 2, "dawn",
                    ["One, two, three, four. Good. Four layers. You will do. Now, drink this.", "Nobody has a right to be cold in this valley. It is a rule. Mine, but a good one.", "I count everyone's wool as a greeting. It is how I say good morning."],
                    Ask(
                        Pick("+heart", "item:winter_tonic", "You drank it, no complaint. Take another for the road. Do not argue, you will lose."),
                        Pick("laugh", "skill:cooking:50", "Laugh and drink. I will not be put off."),
                        Pick("lookout", "lore:hilde_lore", "A look at the sky. Good. Snow by noon. Let me tell you the old signs.")),
                    "Mind your wrists. Wrists are where the cold gets in."),
                Chapter(
                    "hilde", 2, "She never sits", 6, "afternoon",
                    ["I have been on my feet since dawn. It is nothing. I am quite well.", "Do not look at the chair. I know where it is. I simply do not need it.", "If I sit, someone will need me, and I will not be able to get up. So I do not sit."],
                    Ask(
                        Pick("+heart", "points:110", "You put me in the chair? Oh. Oh, you are a bully. A kind one. Fine, fine, five minutes."),
                        Pick("wave", "skill:mining:30", "A wave from the doorway? Ridiculous. Come in, it is cold."),
                        Pick("dance", null, "A dance? In my clinic? ...Do it by the stove.")),
                    "Five minutes. Then I am up. Do not make it six."),
                Chapter(
                    "hilde", 3, "Broth, brought", 8, "dusk",
                    ["You brought me broth. I did not ask for broth. No one has brought me broth in twelve years.", "I held the bowl. I did not know what to do with my hands. I had nothing to count.", "It is a good broth. A bit salty. I will not say."],
                    Ask(
                        Pick("+heart", "item:kale_soup", "You sat while I ate it. That is the finest medicine. Here, a pot of mine, in trade. Do not argue."),
                        Pick("wave", "stock:winter_tonic", "A wave for the nurse. Good. I will keep a tonic on the shelf, for anyone who needs the cold held off a while.")),
                    "Nobody warned me being looked after could be this hard. I will practice.")),
        ];
}
