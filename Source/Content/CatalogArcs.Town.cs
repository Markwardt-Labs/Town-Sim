namespace Markwardt.TownSim;

/// <summary>The personal stories of Sable, Finn, Juniper, Cassius, Tamsin and Wren.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> TownStories()
        =>
        [
            Story(
                "sable",
                "The Warden's Hound",
                [],
                Chapter(
                    "sable", 1, "A collar on a hook", 2, "dusk",
                    ["That collar. Do not touch it. Look, if you must.", "A hound named Reeve. Walked every watch with me for nine winters. Slept on my boots.", "Went into the mine after a rockfall and did not come out. I have not said his name aloud in a year."],
                    Ask(
                        Pick("+heart", "points:90", "You did not say it was a good dog. Everyone says that. He was a difficult dog. He bit Bram. Twice.", "Thank you for letting him be difficult."),
                        Pick("lookout", "lore:sable_lore", "Quiet. Good. Stand watch with me a moment. I will tell you how the hound taught me to read a tunnel."),
                        Pick("wave", "skill:combat:50", "A wave? Fine. Reeve would have bitten it. Get on with you, and keep your guard up.")),
                    "Dusk is the hour I notice most. Come again."),
                Chapter(
                    "sable", 2, "Frost on the high road", 6, "dawn",
                    ["Cold snap on the high road. Frost wolves are coming down hungry.", "Wear a dish for the cold. Not a ring, a dish. Rings go missing when you are in the middle of a pack.", "I will come with you to the first bend. After that, you are my eyes."],
                    Ask(
                        Pick("+heart", "item:wolf_pelt", "You listened. Rare. Take this pelt, it is the first one I have kept since Reeve.", "Cold teaches fast. Stay warm."),
                        Pick("laugh", "skill:combat:60", "Laugh at wolves? Brave, or hungry. Eat first. Then laugh."),
                        Pick("dance", null, "Dance? On the high road? Fool. ...Fine. But I will watch the ridge.")),
                    "Come back by dusk and I will have soup."),
                Chapter(
                    "sable", 3, "A new pup", 8, "afternoon",
                    ["Wren sent word. A pup, found at the foot of the mine rail. Brown, bit-eared, and loud.", "I do not want a hound. I have said so to everyone.", "It is asleep on my boots. I did not put it there."],
                    Ask(
                        Pick("+heart", "recipe:duelist_ring", "Then we are two of three. Take the pattern for a ring I made with Bram. It sharpens a blow without lengthening the arm. Reeve would have bitten it, for sport.", "I am calling the pup Dusk. Do not laugh."),
                        Pick("wave", "item:bone", "A wave. Good. Here, a bone for the pup. Not a word to Wren.")),
                    "Watch's over. Go home. Eat something.")),
            Story(
                "finn",
                "The One That Got Away",
                [],
                Chapter(
                    "finn", 1, "A fish of some size", 2, "dawn",
                    ["I had a bite this morning. Biggest thing I have ever felt on the line.", "It pulled the boat in a circle. Twice. I think it was looking at me.", "It was about this long. Maybe this long. Hands apart. No, wider. Hmm, I am running out of arms."],
                    Ask(
                        Pick("+heart", "item:catfish", "You believe me? Nobody ever does. Here, a catfish. Not the one, but a cousin. Might as well have a witness."),
                        Pick("laugh", "skill:fishing:60", "Laugh all you like. The fish is out there, and it is laughing back."),
                        Pick("lookout", "lore:finn_lore", "A look-out for the great fish! Good. Here is what the old fishers say about it.")),
                    "Fisher's breakfast tomorrow. You must eat before a legend."),
                Chapter(
                    "finn", 2, "The legend and the sprat", 6, "midday",
                    ["I caught it. Sort of.", "It was four inches. It was a sprat. I held it up to the light and it blinked at me.", "But I swear I felt it hiding behind the sprat. A great shadow, tickling the line."],
                    Ask(
                        Pick("+wave", "points:80", "You nod! You nod! Right then. It is not a sprat, it is a very small legend, and I let it go."),
                        Pick("dance", "skill:fishing:50", "Dancing on the pier! Careful, it creaks. The fish will think we are mad. Good, they should."),
                        Pick("heart", "item:finn_float", "A kind word for a small fish. Take this float. It has seen the legend, too.")),
                    "I will try again at dawn. Come if you like. Bring a snack, the fish can smell hunger."),
                Chapter(
                    "finn", 3, "At last, in the cold", 8, "dawn",
                    ["There. On the line. Not a nibble. A pull like a door being opened.", "Help me. Hold the rod. Do not let go. Whatever happens, do not let go.", "...It is looking at me. It is an old, old fish, and it has seen my whole life."],
                    Ask(
                        Pick("+heart", "item:legend_fish", "We let it go. Together. I think that is the finest thing I have ever done with a rod. Take it. Not the fish, the feeling. And this, one of its scales."),
                        Pick("laugh", "skill:fishing:80", "You laugh in awe. Same. We can tell people anything now, and it will not matter. We know.")),
                    "A fisher with no stories is only a man with a stick. Thank you for being in this one.")),
            Story(
                "juniper",
                "The Menu on the Wall",
                Shelves(("honey_cake", 700)),
                Chapter(
                    "juniper", 1, "A dish for the heat", 2, "midday",
                    ["Come in, come in, sit. I am writing a menu, and I am stuck.", "Half the town eats like a bird and half like a mule. Folks who go into the hot depths need something that turns the heat. Folks who stay home need something warm.", "I cannot decide who to feed. I never can. It is a curse."],
                    Ask(
                        Pick("+heart", "item:pumpkin_pie", "Feed everyone? Yes! Yes. A menu with two columns. Here, a slice, to start. I will cry, I will cry, I am crying."),
                        Pick("laugh", "skill:cooking:70", "Laugh and cook! Oh, a taster. Stir this. Stir it like you mean it."),
                        Pick("wave", "lore:juniper_lore", "A wave! Sit, sit. I will tell you about my first supper.")),
                    "Bring an appetite next time. And your gossip. I am low on gossip."),
                Chapter(
                    "juniper", 2, "The regular", 6, "dusk",
                    ["There is a man who comes in every night, orders broth, says nothing. Four years.", "Tonight he said his wife used to make the same. Then he left a coin for a second bowl.", "Who is the second bowl for? I could not ask. I set it out anyway."],
                    Ask(
                        Pick("+heart", "points:100", "You think she is here? In a way. Good. I will keep a place laid for them both, then."),
                        Pick("lookout", "skill:cooking:50", "Quiet is the right answer. I did not ask. Here, stir the next pot, it is a wordless task."),
                        Pick("dance", null, "A dance in the tavern? ...Oh, why not. The broth will keep.")),
                    "Whatever his wife's recipe was, I will find it. That is a promise."),
                Chapter(
                    "juniper", 3, "The spoon", 8, "afternoon",
                    ["Remember the bent spoon? From the back of the pantry?", "I have been rewriting every recipe with it. It stirs better bent. Hold it up. See the dent.", "Soups made with it last longer in the belly. I do not know why. Do you believe in luck?"],
                    Ask(
                        Pick("+heart", "recipe:spoon_charm", "Then here is a charm I made. A bent spoon, bound in copper. Wear it and a hearty dish lasts half again as long. Do not tell Tamsin it is science, she will want to measure.", "Take it with a spoonful of the broth. For luck."),
                        Pick("wave", "stock:honey_cake", "A wave and a blessing. I will bake more and put them on the shelf.")),
                    "My tavern, my rules. Always a seat for you.")),
            Story(
                "cassius",
                "The Missing Page",
                Shelves(("geode", 120)),
                Chapter(
                    "cassius", 1, "A tear along the spine", 2, "afternoon",
                    ["Shh. Do not touch the table. Look at this book. A page is missing.", "Torn out neatly. Not a thief, a reader. Someone who wanted it for themselves.", "It was the page on the barrow's founders. I have read it a hundred times and cannot recall a word of it."],
                    Ask(
                        Pick("+heart", "item:rune_tablet", "You believe me? Wonderful. A rune tablet, then, in trade. It does not say much, but it has not been torn."),
                        Pick("lookout", "lore:cassius_lore", "A look-out. Excellent. Let me tell you what I think it said."),
                        Pick("laugh", "skill:mining:40", "Laugh, laugh. A scholar is a comic figure. I accept it. Go and dig, you will find more in the ground than in my head.")),
                    "If you find a page with the corner torn, bring it to me. Do not read it first."),
                Chapter(
                    "cassius", 2, "Handwriting", 6, "midday",
                    ["Somebody has been copying my handwriting. Notes in the margins. Better than mine.", "I am furious. And flattered. A forger who admires me.", "Do you know who it is? Do not tell me. I want to find out by myself, slowly, in anguish."],
                    Ask(
                        Pick("+wave", "points:80", "You know and you will not tell! A villain, a friend. Oh, the pleasure."),
                        Pick("heart", "stock:geode", "I will set out a few geodes to crack, then. For anyone brave enough to lose to the ground."),
                        Pick("dance", "item:silver_ring", "A dance! Here, a ring. I found it between two pages and it fits no one.")),
                    "I will write the first line of my reply. You supply the last."),
                Chapter(
                    "cassius", 3, "The page, found", 8, "dusk",
                    ["It was in the Undervault. A scribe's case, rusted shut, and my page inside.", "I read it. Do you want to know what it said? 'The builders were afraid of the dark, and so they built a door to keep it in.'", "That is it. That is all. A fear, written down in a drawer."],
                    Ask(
                        Pick("+heart", "item:glass_eye", "A shared fear is a smaller one. Take this glass eye, a scholar's trinket. It sees what I cannot."),
                        Pick("lookout", "skill:mining:70", "Quiet, then. Go and look at the dark yourself, bring a lantern, and tell me what you see.")),
                    "I will write it up properly. With your name on the footnote.")),
            Story(
                "tamsin",
                "A Flask That Keeps",
                [],
                Chapter(
                    "tamsin", 1, "A hot soup, still hot", 2, "midday",
                    ["Look at this, look, look. Soup. Poured at six this morning. Still steaming at noon.", "A flask, double-walled, with a brass stopper. The gap holds the heat. I do not know why. I just know it does.", "I have forgotten to eat three times today. The soup is not for me. It is for the experiment."],
                    Ask(
                        Pick("+heart", "item:brass_cog", "Eat it? ...You mean me. Oh. Oh, you are right. Half for me. Here, a cog, a thank-you."),
                        Pick("laugh", "skill:cooking:50", "Laugh, laugh, I am ridiculous. The flask is not. Drink."),
                        Pick("wave", "lore:tamsin_lore", "A wave! Come, I will show you how it was made.")),
                    "If I forget to eat, put a dish in my hand. Be firm."),
                Chapter(
                    "tamsin", 2, "The explosion that was not", 6, "afternoon",
                    ["I have been working on a bigger one. It had a small incident.", "Do not look at the ceiling. The ceiling is fine now. The ceiling is a lesson.", "I like explosions, but only the planned kind. This was the other kind."],
                    Ask(
                        Pick("+heart", "points:90", "You are not even cross? You are a treasure. Here, hold this, and stand behind the bench."),
                        Pick("dance", "skill:mining:50", "Dancing in the rubble! Yes. Spin. Mind the soot."),
                        Pick("lookout", null, "Look out, look out, look out! No. It is fine. It is fine. ...It is mostly fine.")),
                    "The next one will not blow. Probably."),
                Chapter(
                    "tamsin", 3, "A flask for the far places", 8, "dusk",
                    ["The flask is ready. Not for soup. For cold and heat and dark.", "A dish that lasts hours in the pack, then lasts hours longer in the belly. A hot ward that does not fade when you need it most.", "Let me hand it to you before I lose my nerve."],
                    Ask(
                        Pick("+heart", "recipe:thermos_charm", "Then here is the plan for a charm. A tiny flask on a cord. Wear it and a ward dish lasts half again as long. Bram helped with the cap. I did the thinking.", "Test it on the deep floors. Tell me if it fails. I want to know."),
                        Pick("wave", "item:copper_bar", "A wave for luck. Take a bar. Do not ask what I was going to do with it.")),
                    "If it saves one person a frostbitten night, I will have earned the ceiling.")),
            Story(
                "wren",
                "The Stray at the Gate",
                Shelves(("bone", 40)),
                Chapter(
                    "wren", 1, "A dog that will not come in", 2, "dusk",
                    ["There is a dog that sits at the gate every dusk. Thin. Scarred. Will not take food from my hand.", "I put it down and step back. It eats when I am not looking. I have done this for three weeks.", "I do not push. A creature that is afraid has reasons."],
                    Ask(
                        Pick("+heart", "points:80", "You step back too. Good. See, it is watching you. It has decided you are a safe distance."),
                        Pick("lookout", "skill:foraging:50", "Look away and let it eat. Yes. That is the trick."),
                        Pick("wave", "lore:wren_lore", "A small wave. It saw. Let me tell you the name I think it has.")),
                    "Come at dusk again. It will remember you."),
                Chapter(
                    "wren", 2, "The first sniff", 6, "dusk",
                    ["It took the bread from my hand. Just a corner. Then it ran.", "I am not crying. I have something in my eye. It is a dog.", "I want to name it, and I do not. A name is a leash."],
                    Ask(
                        Pick("+heart", "item:bone", "You hold out the bone? Then do. Gently. Eyes down. Yes."),
                        Pick("dance", "skill:farming:40", "A dance for a stray? The dog would run. But I will watch you spin, for luck."),
                        Pick("laugh", "points:40", "A laugh. A good one, and not at the dog. It likes that.")),
                    "It is sitting nearer the gate. I will count that as a good day."),
                Chapter(
                    "wren", 3, "Inside", 8, "night@house_wren",
                    ["It came in tonight. Walked right through the gate. Lay down on the hearth and sighed.", "I did not call it. I did not touch it. I just left the door open and kept still.", "It is asleep. I have never been so proud of doing nothing."],
                    Ask(
                        Pick("+heart", "item:stray_collar", "A friend, then. Take the old collar, it was cut and worn. It does not need one now."),
                        Pick("wave", "stock:bone", "A wave goodbye to the stray, and hello to the guest. I will keep some bones for anyone who needs them.")),
                    "Stay a while. The kettle is on, and the dog has made room.")),
        ];
}
