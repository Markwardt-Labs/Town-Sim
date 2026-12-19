namespace Markwardt.TownSim;

/// <summary>The scenes of Ansel the cartographer and the other ways he words what he asks.</summary>
internal sealed partial class Catalog
{
    private List<PlayInfo> AnselPlays()
        =>
        [
            Play(
                "ansel_intro",
                "ansel",
                Say("ansel", "Ansel, cartographer. Do not move. I am taking a bearing on you, and you are the only fixed object in the square that has agreed to be one."),
                Emote("ansel", "lookout"),
                Say("ansel", "I surveyed borders for a crown office until a flood took the archive and the office with it. Nobody asked me to redraw anything. So I came to draw something nobody had."),
                Say("ansel", "You reached an island by ship, and I watched the harbor lamp from the road for a week. A lamp is a datum. Thank you for providing one."),
                Say("halvard", "He counted my stairs. Two hundred and eleven. Right. Nobody counts them. Did not know I wanted it."),
                Say("ansel", "A chart is a promise that somebody has been there first. When I have not, I mark the spot and write: I have not. It is the most honest sentence on paper."),
                Say("ansel", "I will draw you charts of every shore a ship may reach, and the instruments to follow them. Paper first, then the needle, then the long glass. Do not skip the paper."),
                Teach(),
                Say("ansel", "That is the foundation: parchment, ink and patience. Keep your first map. Everyone's first map is a confession, and it is useful to read later.")),
            Play(
                "ansel_bond1",
                "ansel",
                Say("ansel", "A gift. Unmarked, unmeasured and unrequested. I do not know where to file it. It is not a coast, a river or a hill. It is a kindness, and my chart has no symbol for that."),
                Say("ansel", "I shall draw one. A small circle with a dot in it, I think. Round, because it is complete, and the dot because I was surprised. Thank you."),
                Emote("ansel", "wave"),
                Say("ansel", "I should tell you how I work, so you are not alarmed. I walk, I count, and then I stand in one place for an hour and say the numbers aloud. People take it for prayer."),
                Ask(
                    Answer("laugh", true, Say("ansel", "It is not prayer, but it is similar. Numbers are the only liturgy I trust. They never ask for more than I can pace."), Spark("ansel", "heart")),
                    Answer("lookout", false, Say("ansel", "You glanced about for what I was measuring. A good habit. Everything within a hundred paces is a candidate."))),
                Say("ansel", "Sit on the low wall. It is level to within a finger. I checked it yesterday, and again this morning, because levels are shy and need reassuring.")),
            Play(
                "ansel_bond2",
                "ansel",
                Say("ansel", "Every chart I make has a corner left blank. Do not ask what it is for. Well, you may. It is for what I got wrong, and I do not yet know what that is."),
                Say("ansel", "A chart with no blank in it is a lie told in a confident hand. I have seen kings hang those on their walls and send ships after them."),
                Emote("ansel", "lookout"),
                Say("ansel", "The trouble with paper is that it must end. The ground does not. At the edge of every sheet I feel the ground carrying on without me, and I find it faintly rude."),
                Ask(
                    Answer("heart", true, Say("ansel", "You have a way of carrying on past the edge yourself. I have noticed. It is hard to chart, and I mean that as a compliment."), Spark("ansel", "heart")),
                    Answer("wave", false, Say("ansel", "A wave, like a flag at the edge of the sheet. Noted. A very legible signal."))),
                Say("ansel", "I am told I am dry company. I prefer exact. A dry well gives no water. An exact one tells you how deep it is, and then you decide what to do."),
                Say("ansel", "Stay a minute. I am about to take the bearing of the old oak, and it is more fun with a witness who will say I got it wrong.")),
            Play(
                "ansel_bond3",
                "ansel",
                Say("ansel", "I have never been on a ship. Four hundred coasts drawn, from logbooks and sailors who lied about the rocks, and I have not set foot on a deck."),
                Say("ansel", "The flood took the archive with me in it. I came out on the office door, flat on my back, for a night and half a day. I have not trusted a plank since. Forgive the look I give your pier."),
                Pause(1.2f),
                Say("ansel", "It was a good door. Oak, three fingers thick, with a brass plate that said Records. I used the plate to signal. Nobody saw. Still, it was a competent plate."),
                Ask(
                    Answer("heart", true, Say("ansel", "Thank you. I have told it aloud twice in my life, and the other time was to the door."), Spark("ansel", "heart")),
                    Answer("lookout", false, Say("ansel", "You looked toward the water. Most do. It is not a bad thing to look at, provided one is not on it, flat, in the dark."))),
                Say("ansel", "When I draw a shore I imagine someone on that door, looking for it. It does a great deal for the accuracy. I recommend it. Not the flood, the imagining."),
                Say("ansel", "One day I mean to stand on a deck. Not alone. With somebody sturdy, somebody who laughs. I have a candidate in mind. I will say no more.")),
            Play(
                "ansel_bond4",
                "ansel",
                Say("ansel", "There is a part I left out. On the second morning I had charcoal from the burnt desk and a flat oak door, and I drew the shore as I could see it. Every bay, every rock."),
                Say("ansel", "A boatman out looking for survivors spotted me from a mile off. I held up the drawing and waved it at him. A poor wave. An excellent drawing."),
                Say("ansel", "He read it from the water. He said afterward that the rocks were where I had put them, to the pace, and he steered between them without once checking his own eyes."),
                Pause(1.2f),
                Say("ansel", "That is the only chart of mine ever needed in a hurry. I have drawn ten thousand since and none has mattered like it. I draw them all as though it were that one."),
                Ask(
                    Answer("heart", true, Say("ansel", "That is it, exactly. It is a ridiculous reason to spend a life with a pencil, and I have never once regretted it."), Spark("ansel", "heart")),
                    Answer("laugh", false, Say("ansel", "Yes, laugh. A man on a door, waving a drawing at a boat. I laugh at it too, on the days I can bear it."))),
                Say("ansel", "The boatman kept the door afterward. He uses it for a table. I visited once. He had put a mug down on my coastline, and I did not say a word. I was moved.")),
            Play(
                "ansel_bond5",
                "ansel",
                Say("ansel", "Walk with me to the table. Touch nothing. I shall explain at the pins, and then I shall unroll it, and then neither of us will know where to look."),
                Walk("ansel", 2, 1),
                Say("ansel", "This is the valley, as far as I have drawn it. Every hill, every ford, every house. And this corner, bottom left, is the blank one. Look at what is in it."),
                Say("ansel", "A small figure with a lantern, standing at the edge of the sheet. Under it, in my best hand: unsurveyed, and glad of it. I drew it four times last night, and kept the fourth."),
                Ask(
                    Answer("heart", true, Say("ansel", "That is the first time anyone has looked at a chart and seen themselves in it on purpose. Do it again, if you like. I will watch."), Spark("ansel", "heart")),
                    Answer("laugh", true, Say("ansel", "Yes, laugh. A cartographer, near tears over a legend. I will send the ink out to be cleaned."))),
                Say("ansel", "I have always left one corner blank for what I got wrong. This time I have filled it with the one thing I am certain I got right. It is an odd feeling. I believe it is called confidence."),
                Emote("ansel", "heart"),
                Say("ansel", "Come by whenever you like. The door is on the latch and the table is level. If you bring a lantern, so much the better. I will mark the hour.")),
            Play(
                "ansel_cottage",
                "ansel",
                Say("ansel", "Six feathers, and every one of them straight. A cottage, then. The first roof I have had whose window faces a direction I chose. I took the bearing: south-south-east, with a view of the road out."),
                Emote("ansel", "lookout"),
                Say("ansel", "There is a long table, a lamp and a rack for rolled sheets. I paced the floor. Eleven by nine, and the corners are square, which I did not expect to be moved by."),
                Say("ansel", "I shall pin the first chart over the table tonight. It will hang crooked. It will be mine."),
                Say("ansel", "Thank you. I will not make a speech. I will make a note in the margin, which is the same thing and smaller.")),
            Play(
                "ansel_house",
                "ansel",
                Say("ansel", "Two lodestones and twelve planks, planed to a hair. A house. A second room for the sheets alone, with a north window and no sun on the ink. You have no idea how unusual that is."),
                Say("rowan", "I built him a plan table with a drawer for each coast. He asked what the drawers were for. I said: coasts. He looked at me as if I had read his mind."),
                Say("ansel", "A drawer per coast, a lamp per drawer and a room I may leave unlocked. For the first time in my life my work has somewhere to sit down."),
                Emote("ansel", "heart"),
                Say("ansel", "Come and see it when the light is right. Late afternoon, from the north window. Every sheet in the drawers looks like a window of its own.")),
            Play(
                "ansel_villa",
                "ansel",
                Say("ansel", "Two crystals and eight slabs, and a villa, the like of which I have only ever seen in the margins of other people's charts. Rowan says there is a tower room with a window on every side."),
                Say("ansel", "A window on every side. I could take a bearing on the whole valley from one chair. I could draw it as it is, not as it was, and not as I wish."),
                Pause(1f),
                Say("ansel", "I thought I would feel grand. I feel level. As though the whole sheet had been pinned flat at last, and the corners stayed."),
                Emote("ansel", "heart"),
                Say("ansel", "Come up in the evening. I will show you where the lanterns are, and we shall mark each of them, one by one.")),
            Play("ansel_ask1", "ansel", Say("ansel", "Pardon the interruption. My chart has a gap the exact size of {count} {item}, and I will not guess at it. Could you find some? I will mark your name beside the spot.")),
            Play("ansel_ask2", "ansel", Say("ansel", "A survey is only as good as its stakes, its string and what keeps them from rotting. I need {count} {item}. Bring it to the table, and I will thank you to the nearest pace.")),
            Play("ansel_ask3", "ansel", Say("ansel", "I do not ask for help. I ask for correction, which is the same thing said bravely. Could you bring me {count} {item}? The sheet will not close without it.")),
            Play("ansel_ask4", "ansel", Say("ansel", "There is a coastline I keep redrawing, and every redraw wants {count} {item}. I suspect the coast is stalling. Could you bring some? Stay and see the new one.")),
            Play("ansel_ask5", "ansel", Say("ansel", "I set a second stool by the table and found I had drawn it into the chart with a name beside it. Bring me {count} {item}, and sit on it. The ink is still wet.")),
        ];

    private Dictionary<string, IReadOnlyList<string>> AnselAskVariants()
        => new()
        {
            ["ansel_ask1"] = ["The valley keeps outrunning my paper. {count} {item} would let me catch up. Could you spare some? I will give you the grid reference of wherever you leave it.", "A small request, scale one to one. I am short {count} {item}, and everything else on the table depends on it. Would you bring it round?"],
            ["ansel_ask2"] = ["There is a ford I have measured three times and got three answers. I blame the water. It also wants {count} {item}. Would you fetch it? I will pace it out for you in thanks.", "My best compass is sulking and my second best has opinions. I need {count} {item} to settle the argument. Bring it by, and mind the pins."],
            ["ansel_ask3"] = ["I have a habit of surveying everything and asking for nothing, which is why my own table is poorly drawn. Could you bring me {count} {item}? I would feel a good deal squarer.", "Three drafts of this letter and every one ends the same: I need {count} {item}. Would you? There. The fourth draft is the one I will send."],
            ["ansel_ask4"] = ["I find I measure the road to your door more often than the road to the board. {count} {item}, if you can. I will log the visit under: pleasant error.", "The corner I leave blank has been bothering me, and the cure wants {count} {item}. Could you bring some? I will explain over a lit lantern. Mine, not yours."],
            ["ansel_ask5"] = ["I drew you into a margin and then could not bring myself to rub you out. Bring me {count} {item}, and let me draw you in properly. I mean to take my time.", "There is a chair at the table that nobody has sat in, though I check its legs every morning. Bring me {count} {item}, and let it be yours. I will put the kettle on."],
        };
}
