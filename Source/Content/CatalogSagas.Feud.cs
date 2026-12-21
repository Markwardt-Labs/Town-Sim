namespace Markwardt.TownSim;

/// <summary>Four sagas of quarrels, accidents and inheritances in the valley.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<SagaStory> FeudSagas()
        =>
        [
            Saga("boundary", "The Boundary Stone", ["hazel", "marigold", "orrin"],
                Telling("boundary", 1, "hazel", "A stone moved", 4, "dawn", "season:spring",
                    ["Somebody moved the boundary stone between my pasture and Marigold's garden. Six feet, in the night. Into my grass.", "@marigold It was not me. The stone was where my grandmother put it. It is you who walked it.", "We have not spoken in two days. It is the longest we have gone since the fence went up."],
                    Ask(
                        Pick("+heart", "fact:boundary_measure;points:50", "Measure it, then? With a proper line and a witness? Yes. Orrin has a rope, and he does not take sides. He only takes measurements."),
                        Pick("laugh", "fact:boundary_split;skill:farming:40", "Split the difference? Three feet each? Ha. We would both be furious. Which is how you know it is fair."),
                        Pick("lookout", "fact:boundary_measure", "A long look at the stone? It has moss on the north side. That is something. Moss does not lie.")),
                    "Fetch Orrin. I will make tea. Marigold will make a face."),
                Telling("boundary", 2, "orrin", "The old measure", 4, "afternoon", "",
                    ["I have the oldest survey in the valley. It is a rope, a bent nail, and my grandfather's memory.", "?fact:boundary_measure|The rope says six feet of slide. The nail says the stone has been shoved, not rolled. Somebody did this on purpose.", "?fact:boundary_split|You have divided it three and three, and the rope disagrees by an inch. I will not tell them. A fair quarrel needs a little air.", "@hazel It was Clementine, I am sure. She has been rubbing on it for years."],
                    Ask(
                        Pick("+heart", "fact:boundary_cow;points:50", "Blame the cow? A cow may well be the culprit. Look for hoof prints, and a patch of rubbed bark. I will fetch my glass."),
                        Pick("wave", "fact:boundary_frost;item:granite", "It was the frost? A stone heaves, in a bad winter. It is the oldest culprit of all. Granite, for the new marker.")),
                    "Whatever it was, it moved. Now it must be set."),
                Telling("boundary", 3, "marigold", "Two neighbours, one stone", 6, "dusk", "fact:boundary_measure",
                    ["We set it back. Orrin on the rope, Hazel on the shovel, me on the hole. It took an afternoon and nobody was speaking.", "Then Hazel dropped the stone on her foot. And I laughed. And she laughed. And we could not stop.", "I have planted a row of marigolds along the line. A fence nobody can climb, because it is too pretty to step on."],
                    Ask(
                        Pick("+heart", "fact:boundary_end_flowers;points:100", "Bring a flower of your own? There is a gap in the row, just here. It will mark the day it was settled, and the day we got our voices back."),
                        Pick("laugh", "fact:boundary_end_flowers;item:daffodil:3", "Take these, from the row. They were meant to stay in the garden. I think they would rather travel.")),
                    "A boundary is only a polite way to say: I like having you next door.")),
            Saga("highroad", "Snowed In on the High Road", ["sable", "elowen", "finn"],
                Telling("highroad", 1, "sable", "A shepherd's flask", 4, "dawn", "season:winter",
                    ["A flask came down the high road tied to a dog. Nobody with it. Inside, a note: three of us, snowed in, no fire.", "@finn That is the Corrigan boy's dog. He was taking sheep up to the hut. I told him it would snow.", "@elowen I have a tea for exactly this. And the hut has a stove, if anyone can reach it."],
                    Ask(
                        Pick("+heart", "fact:highroad_go;points:50", "Go up now, in the snow, with supplies? Yes. Sable leads, Finn carries, Elowen mixes. And you come too. Four is better than three."),
                        Pick("laugh", "fact:highroad_wait;skill:combat:40", "Wait for the storm to ease? Sable would say no. Finn would say yes. Elowen would say: bring tea, then decide."),
                        Pick("wave", "fact:highroad_go;item:torch:5", "Torches, for the road. We will need them. It gets dark up there at three.")),
                    "Dress warm. Everything you own, and a little of what you borrow."),
                Telling("highroad", 2, "finn", "The hut", 4, "afternoon", "",
                    ["The hut was a stone box with a roof and a stove that had not been lit in a year. Three boys and eleven sheep inside, steaming gently.", "?fact:highroad_go|We came in with the snow behind us. Elowen had the tea going before I had my gloves off. The boys cried a little. The sheep did not.", "?fact:highroad_wait|We came late, and they were cold, but alive. The sheep had kept them warm. Finn did the talking. It was a very long talk.", "@sable The road down is closed. Drift to the waist. We stay the night."],
                    Ask(
                        Pick("+heart", "fact:highroad_story;points:50", "Tell stories, by the stove, to keep them awake? Yes. Finn knows the one about the fish. It is a very long one. It ends well."),
                        Pick("lookout", "fact:highroad_watch;item:torch", "Keep watch, and say nothing? Sable would nod. A torch, for the corner. A watch is a quiet kind of care.")),
                    "Nobody sleeps on a mountain the first night. It is bad manners."),
                Telling("highroad", 3, "elowen", "Down in the morning", 6, "dawn", "",
                    ["The storm blew out before dawn. We came down in a line, a boy to each of us, and the sheep in a long, steaming column.", "?fact:highroad_story|The boys sang the fish story all the way down. Wrong, and loud, and perfect.", "?fact:highroad_watch|The boys were quiet, but they held our hands. It is the kind of silence that means a lot.", "@sable Nobody lost. Nobody frostbitten. I have written it in the warden's book, in ink."],
                    Ask(
                        Pick("+heart", "fact:highroad_end_tea;points:100", "A cup, when you are home? The tea I made is the one for fear. It has a drop of mint, and a drop of honey, and a very small, very good lie."),
                        Pick("laugh", "fact:highroad_end_tea;item:mint_tea:2", "Two, one for you, one for whoever needs it next. It is the best way to keep a tea.")),
                    "A mountain is only a very tall neighbour who does not know how to ask for help.")),
            Saga("will", "The Will of Aunt Maren", ["samira", "bram", "yarrow"],
                Telling("will", 1, "samira", "A letter from the south", 4, "midday", "tier:2",
                    ["A lawyer's letter. My aunt Maren has died, at ninety, in a town I have never visited. She has left me a clock.", "@bram A clock. Is it a good one? It is not a good one. I can tell from the way you hold the letter.", "@yarrow It is not the clock. It is what is inside it. She was a woman of riddles."],
                    Ask(
                        Pick("+heart", "fact:will_open;points:50", "Open the clock yourself, then? With a small screwdriver and an air of calm? Bram will help. Do not let Yarrow near it. She will make it relax."),
                        Pick("laugh", "fact:will_ask;skill:cooking:40", "Ask the lawyer what was inside? Ha. He would only say: a clock. It is the most unhelpful profession there is."),
                        Pick("wave", "fact:will_open;item:copper_bar", "A tool for the case? Copper, for a new pin. A very small, very sensible gift.")),
                    "A clock is only a box that has agreed to count."),
                Telling("will", 2, "bram", "Behind the dial", 4, "afternoon", "",
                    ["I took the back off. A hollow, packed in wool. Inside: a key, a coin, and a slip of paper. In a very small hand.", "?fact:will_open|You were steady with the screwdriver. A good pair of hands. The paper says: The brown door at the end of the lane. Knock three times.", "?fact:will_ask|The lawyer was no help, but the clock was. The paper says: The brown door at the end of the lane. Knock three times.", "@samira There is no brown door at the end of our lane. There is a green one. Someone has painted it. I will find out who."],
                    Ask(
                        Pick("+heart", "fact:will_door;points:50", "Knock on the green door? Three times? A colour is only a thing that can be scraped. A key is more honest."),
                        Pick("wave", "fact:will_scrape;item:iron_bar", "Scrape the paint off? Yes. See what colour it was? An iron bar, for the scraper. It is a very good tool for a very old paint.")),
                    "A clue is only a door that has been looked at the right way."),
                Telling("will", 3, "yarrow", "What was behind the door", 6, "dusk", "",
                    ["It was brown, under the green. The key turned. A small room, a table, a chair, a pot of tea on a trivet, still warm.", "?fact:will_door|We knocked three times, as the paper said. A woman answered. Old, tidy, kind. A cousin. She had been keeping the room for Maren.", "?fact:will_scrape|We scraped it brown and let ourselves in. A woman was there already, sitting. A cousin. She had been keeping the room for Maren.", "@samira She left it to me. A room. A table. A place to sit and be a family."],
                    Ask(
                        Pick("+heart", "fact:will_end_room;points:100", "Keep the room? As a place for all of us? Yes. It is a very warm small thing. A family with a spare chair."),
                        Pick("laugh", "fact:will_end_room;item:clay_lamp", "A lamp, from the table. It is for you. Keep it burning, and I will keep the kettle.")),
                    "A will is a long way of saying: please look after each other.")),
            Saga("lanterns", "The Night the Lanterns Fell", ["tamsin", "rowan", "pell", "yarrow"],
                Telling("lanterns", 1, "tamsin", "A very big idea", 4, "midday", "tier:2",
                    ["The festival needs more light. I have an idea. A hundred lanterns, on a rope, strung across the square. Self-lighting.", "@rowan A rope across the square, with a hundred lanterns on it? Tamsin, that is a very heavy rope.", "@pell P.S. And who will carry the post under it? I would like to say: with caution."],
                    Ask(
                        Pick("+heart", "fact:lanterns_safe;points:50", "Build it, with a proper beam and a second rope? Rowan's kind of idea. It will be slow and sturdy and very dull. I will complain throughout."),
                        Pick("laugh", "fact:lanterns_bold;skill:mining:40", "Hang it as it is? A single rope? It would be spectacular. It might also be a catastrophe. I vote for both."),
                        Pick("dance", "fact:lanterns_bold;item:torch:5", "Torches, for the finale? A good idea. I will not let them anywhere near the rope.")),
                    "A festival without a hazard is only a picnic."),
                Telling("lanterns", 2, "rowan", "The beam", 4, "afternoon", "",
                    ["The beam went up in two days. Oak, bolted, braced. I trust it with my life, and anyone else's.", "?fact:lanterns_safe|It holds. I hung my own weight from it. The rope is doubled. I would like to say it is a work of art. It is a work of arithmetic.", "?fact:lanterns_bold|It is only a rope. I told Tamsin I would not be responsible. I put a post under it anyway, in case.", "@yarrow The steam from the baths will make the rope damp. I would be careful with it. Not worried. Careful."],
                    Ask(
                        Pick("+heart", "fact:lanterns_dry;points:50", "Wrap the rope in oilcloth? A good idea. A damp rope is a sagging rope, and a sagging rope is a long story."),
                        Pick("wave", "fact:lanterns_trust;item:rope", "Trust the rope? Hm. A spare coil, for luck. And a prayer, in case.")),
                    "If it falls, it falls on the dancers. I would rather it did not."),
                Telling("lanterns", 3, "pell", "The night itself", 6, "night", "",
                    ["P.S. The lanterns lit at dusk, all hundred. The square went gold. Somebody gasped. Somebody cried. It was the most beautiful thing I have delivered.", "Then the rope slipped. A little. The lanterns swung. A hundred small lights, a very long swaying.", "?fact:lanterns_safe|The beam held. The second rope caught the weight. Nothing fell. The dancers cheered the sag.", "?fact:lanterns_bold|The rope broke. Three lanterns came down, and I caught one. It was only a little bit on fire."],
                    Ask(
                        Pick("+heart", "fact:lanterns_end_gold;points:100", "Dance under it? What is left of it? P.S. It is the only way to end a festival. A little scorched. A lot alive."),
                        Pick("laugh", "fact:lanterns_end_gold;item:string_lights", "A string of lights, from the wreckage. P.S. They still work. They just have a story now.")),
                    "P.S. A festival is only a night that goes slightly wrong, on purpose.")),
        ];
}
