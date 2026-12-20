namespace Markwardt.TownSim;

/// <summary>The personal stories of Halvard, Yarrow, Ansel, Linden, Dace and Rue.</summary>
internal sealed partial class Catalog
{
    private List<ArcStory> CornerStories()
        =>
        [
            Story(
                "halvard",
                "A Light for Strangers",
                Shelves(("lamp_oil", 40)),
                Chapter(
                    "halvard", 1, "The wick", 2, "dusk",
                    ["Trim the wick. Not like that. Like this. Short, even, one cut.", "Every night. Twenty years. A ship may pass and never know I was there.", "I like that. A light is best when nobody thanks it."],
                    Ask(
                        Pick("+heart", "item:lamp_oil", "You trimmed it true. Good hands. Take a flask. A keeper never has too much oil."),
                        Pick("lookout", "skill:fishing:50", "Look at the water. Yes. That is the whole of the work. Look, and be ready."),
                        Pick("wave", "lore:halvard_lore", "A wave to the dark. Fine. Someone out there may see it. Sit, and I will tell you who.")),
                    "Tide is turning. Mind the stair on your way down."),
                Chapter(
                    "halvard", 2, "The ship that did not pass", 6, "night",
                    ["A ship with no lantern. I saw it from the gallery, running dark across the reef.", "I swung the lamp. Three long, three short. It did not answer.", "I do not know whether it was empty or full of people who did not wish to be seen."],
                    Ask(
                        Pick("+heart", "points:100", "You kept watch with me. Till it passed. Not a word. That is a good crew."),
                        Pick("laugh", "skill:combat:40", "A laugh in the dark? Brave. A ghost may hear it, and think better of it."),
                        Pick("dance", null, "Dancing in a lighthouse. Hmph. Mind the lamp.")),
                    "I logged it. 'Unlit vessel, northerly, no answer.' It will be read by no one. That is also the work."),
                Chapter(
                    "halvard", 3, "The one he never met", 8, "dawn",
                    ["I found a bottle on the rocks this morning. A letter, a drawing of a lamp, a child's hand.", "'Dear keeper, we saw your light in the storm and my father said we were saved. I wanted you to know.'", "Twenty years. The first time anyone said so."],
                    Ask(
                        Pick("+heart", "item:ship_in_bottle", "You read it twice with me. Good. Take the bottle. It belongs in a hand that does not shake."),
                        Pick("wave", "stock:lamp_oil", "A wave at the sea. Yes. And I will keep oil on the shelf, for anyone who needs to be seen.")),
                    "Now I know someone is watching the light. That changes nothing. And everything.")),
            Story(
                "yarrow",
                "House Rules for Resting",
                [],
                Chapter(
                    "yarrow", 1, "A towel, folded thrice", 2, "afternoon",
                    ["There is a way to fold a towel. Thirds, then halves, then a gentle tuck.", "It holds the warmth. It holds the person. It holds my attention, which is nice.", "You look tired. Not sleepy tired. The other kind. Sit. I will fetch water."],
                    Ask(
                        Pick("+heart", "item:bath_towel", "You sat. You actually sat. Here, a towel. Keep it dry and use it often."),
                        Pick("laugh", "skill:cooking:40", "A laugh in the steam. Good. It carries. Have some tea."),
                        Pick("lookout", "lore:yarrow_lore", "A look at the door? No one is coming. Rest. Let me tell you the rules.")),
                    "Do not apologize. Rest is not a debt."),
                Chapter(
                    "yarrow", 2, "The stubborn guest", 6, "midday",
                    ["A traveler came in today who would not rest. Walked up and down, would not sit.", "I did not argue. I put out tea and a towel and left the door open.", "By the third lap he was sitting. By the fourth he was asleep. I covered him with a blanket."],
                    Ask(
                        Pick("+wave", "points:80", "You waved at him from the door? Good. A wave is a blanket too."),
                        Pick("heart", "item:onsen_egg", "A kind thought. Take an egg, from the hot pool. It is best eaten warm."),
                        Pick("dance", "skill:mining:30", "Dancing in the bathhouse is a risk. Mind the tiles.")),
                    "He tipped me a coin and a story. It was a good one."),
                Chapter(
                    "yarrow", 3, "Taking the cure", 8, "dusk",
                    ["I have never had a day off. Not one. I told everyone it was because I loved the work.", "It was because I was afraid that if I stopped, I would not be needed.", "Today I am resting. You will stay, and make me. Please."],
                    Ask(
                        Pick("+heart", "points:100", "I am in the water. It is warm. You sat with me. That is the whole of the cure.", "I will tell the others it was your idea. It was."),
                        Pick("wave", "item:steam_fern", "A wave from the poolside. Take a fern, from the hot vents. It does well on a sill.")),
                    "Now I know what the water is for. Thank you for staying.")),
            Story(
                "ansel",
                "The Blank Corner",
                [],
                Chapter(
                    "ansel", 1, "One corner empty", 2, "dawn",
                    ["Every map I draw leaves one corner empty. Bottom right. Ink-free.", "Not out of ignorance. Out of hope. A map that is finished has nothing left to look for.", "Do not tell the surveyors. They say it is sloppy."],
                    Ask(
                        Pick("+heart", "item:sea_chart", "You understand. Good. Take a chart. The corner on it is yours, to fill or to leave."),
                        Pick("lookout", "skill:foraging:50", "A long look at the ridge. Yes. That is where a corner begins."),
                        Pick("laugh", "lore:ansel_lore", "A laugh! Sloppy, they say! Come, I will show you the first one I ever left blank.")),
                    "Walk with me to the ridge tomorrow. Bring a hat, and bread."),
                Chapter(
                    "ansel", 2, "Paces and bearings", 6, "midday",
                    ["Four hundred paces north-northwest. I counted twice. A third time, to be sure.", "My legs are a unit of measure. My heart is not. I cannot say how far the valley feels from home.", "Come. I will teach you the bearing of the stars. It is a way of knowing where you are without a place."],
                    Ask(
                        Pick("+heart", "points:100", "You paced with me. All four hundred. That is a friend, in any measure."),
                        Pick("wave", "skill:fishing:30", "A wave to the horizon. Good. Mark it, and carry on."),
                        Pick("dance", "item:old_compass", "A dance on the survey line? Fine. Take this compass. It is not accurate. It is faithful.")),
                    "Another corner drawn. A smaller blank left."),
                Chapter(
                    "ansel", 3, "Boots for the long way", 8, "dawn",
                    ["I walked the whole west rim with a split sole. Seven days, a flapping toe, three blisters.", "I thought: a map-maker should have boots that do not beat him. Light, grippy, quick.", "Rue gave me clay for the lasts. Dace tarred the thread. It is a team effort. Like most good maps."],
                    Ask(
                        Pick("+heart", "recipe:trailblazer_boots", "Then here is the pattern. Hide, thread and a little hardwood. They carry you faster over any ground. Take them far.", "Mark where you walk. Even if it is only in your head."),
                        Pick("lookout", "item:trail_map", "A look at the road. Right. Take a trail map. I drew it in a hurry. It is wrong in two places. It is faithful in the rest.")),
                    "The corner is still blank. Perhaps you will fill it. Perhaps not. That is allowed.")),
            Story(
                "linden",
                "The Queen Is in a Mood",
                Shelves(("honey_cake", 700)),
                Chapter(
                    "linden", 1, "A palace dispute", 2, "midday",
                    ["The hive is in disarray. A worker has been seen with pollen she cannot account for.", "The queen is in a mood. She has not been seen since breakfast. The guards are shifting their feet.", "I am the only one who can mediate. I am stung weekly. I have standing."],
                    Ask(
                        Pick("+heart", "item:honey", "You will take her side? Brave. Take a jar. It is the queen's own, and she wants you to have it."),
                        Pick("laugh", "skill:farming:60", "A laugh! The hive hums. They approve. They always approve of laughter."),
                        Pick("lookout", "lore:linden_lore", "Quiet, quiet. The guards are watching. Come, I will tell you about the pollen.")),
                    "Move slowly. They can smell fear and bad manners."),
                Chapter(
                    "linden", 2, "A swarm in spring", 6, "dawn",
                    ["There. On the apple bough. A swarm, the size of a pumpkin, humming like a kettle.", "A swarm is a hive in love with a new idea. We must not argue with it.", "Hold the box. Do not clap. Do not wave. Be a tree."],
                    Ask(
                        Pick("+heart", "points:100", "A tree who holds a box. They are in! They are in! Oh, that is a good day."),
                        Pick("wave", "item:beeswax", "A wave! Slowly! Oh, never mind. Here, a bit of wax, take it and go."),
                        Pick("dance", "skill:foraging:50", "A dance! Be still! ...Oh, they are calm. How? Take a bow, a slow one.")),
                    "A new colony. A new queen. A new mood. It all starts again."),
                Chapter(
                    "linden", 3, "Winter store", 8, "dusk",
                    ["Winter is coming. The hives are heavy. The honey is dark and sweet.", "I am keeping some back. Not for sale. For the hives, in the cold. A beekeeper who takes everything is only a thief with a veil.", "But there is some to spare. For friends, and for a shelf."],
                    Ask(
                        Pick("+heart", "stock:honey_cake", "Then take a cake, hot from the oven, and I will bake more for the stall."),
                        Pick("wave", "item:honey_cake", "A wave for the hives. They are listening. Here, another cake. Eat it slowly.")),
                    "The queen sends her thanks. She is in a better mood.")),
            Story(
                "dace",
                "The Passenger Who Stayed",
                Shelves(("rope", 30)),
                Chapter(
                    "dace", 1, "A crossing", 2, "dawn",
                    ["...", "Ferryman. Forty strokes across. A hundred and twenty back, with the current.", "A woman sits at the far landing every morning. Gets on. Does not speak. Does not get off. Rides to the near bank and back. Every day."],
                    Ask(
                        Pick("+heart", "points:80", "You say nothing. Good. I have said nothing for three years. It has been working."),
                        Pick("lookout", "lore:dace_lore", "A look at the water. Yes. It says something, if you are still."),
                        Pick("wave", "skill:fishing:50", "A wave. She waves back, some days. Take an oar. We are going over.")),
                    "...Mind the rope."),
                Chapter(
                    "dace", 2, "The weather turned", 6, "afternoon",
                    ["Wind from the east. Fog by noon. I do not cross in fog.", "She was at the landing anyway. Soaked. Standing. I took her anyway. Slowly. Every stroke counted.", "Halfway across she spoke. One word. A name. Then nothing."],
                    Ask(
                        Pick("+heart", "item:rope", "You held the lantern in the bow. I saw. A light is a kind of company."),
                        Pick("wave", "skill:fishing:60", "A wave in the fog. It carries a little. It is something."),
                        Pick("dance", null, "A dance, on a ferry. ...No. Hush. Sit.")),
                    "Her name was the name of a boat. I wrote it in the log, in small letters."),
                Chapter(
                    "dace", 3, "The far landing", 8, "dusk",
                    ["She did not come this morning. Or the next. On the third day, I rowed across alone.", "There was a cottage. A woman, older than I thought, mending a net. She said she had been waiting for a boat that did not return.", "I told her the boat's name. She nodded. Then she got on my ferry and got off, on the near side, for the first time."],
                    Ask(
                        Pick("+heart", "item:captains_grog", "A glass, then. For her, and for you, and for the crossing."),
                        Pick("wave", "stock:rope", "A wave at the landing. Good. I will keep rope on the shelf, for anyone who wants to cross the long way.")),
                    "Forty strokes. A hundred and twenty back. She got off. That is all I wanted.")),
            Story(
                "rue",
                "The Thumbprint",
                [],
                Chapter(
                    "rue", 1, "A mark inside the pot", 2, "afternoon",
                    ["Every pot I make has a thumbprint inside. Small. Pressed in while it is soft.", "It is not mine. I wear a ring on that thumb, and the print is bare.", "I will not say whose it is. But I have never made a pot without it."],
                    Ask(
                        Pick("+heart", "item:fired_mug", "You did not ask. Thank you. Here, a mug with a print. Your own, if you press it."),
                        Pick("laugh", "skill:cooking:40", "A laugh! Good. Clay likes laughter. It dries truer."),
                        Pick("lookout", "lore:rue_lore", "A look at the wheel. Yes. Watch it. Let me tell you who taught me.")),
                    "Come back when the glaze has set. I will show you."),
                Chapter(
                    "rue", 2, "A crack in the kiln", 6, "dusk",
                    ["The kiln cracked. Eighteen pots, gone. I spent the afternoon sitting in the pieces.", "I am used to it. Nothing is spoiled until it has been fired, and then it is only broken.", "I am not sad. I am only slow. Hand me that sherd."],
                    Ask(
                        Pick("+heart", "points:90", "You sat with me. And gathered shards. You are a good one. We will make a mosaic."),
                        Pick("wave", "skill:mining:40", "A wave for the kiln. Good. It is only clay. It will remember."),
                        Pick("dance", "item:clay", "A dance among the shards? Careful, bare feet. ...Here, clay. For a fresh start.")),
                    "A broken pot is a lesson wearing a hat."),
                Chapter(
                    "rue", 3, "Whose thumb", 8, "midday",
                    ["It was my mother's thumb. I pressed it into the first pot with her hand over mine, the year she lost her sight.", "I have made her mark in every pot since. I made it with my thumb, but she was holding it.", "She is gone now. The mark remains. I wanted to tell someone."],
                    Ask(
                        Pick("+heart", "recipe:ladle_ring", "Then take the pattern for a ring. A clay band, glazed, with a small pressed mark. Wear it and every meal fills a little more. She would have liked that.", "Press your thumb in the first one. It is yours to start."),
                        Pick("lookout", "item:tea_set", "Quiet. Good. Take the tea set. It has seen a lot of these stories.")),
                    "Thank you for hearing it. The pot is warmer now.")),
        ];
}
