namespace Markwardt.TownSim;

/// <summary>The scenes of Dace the ferryman and the other ways he words what he asks.</summary>
internal sealed partial class Catalog
{
    private List<PlayInfo> DacePlays()
        =>
        [
            Play(
                "dace_intro",
                "dace",
                Say("dace", "Dace. Ferryman. Do not get in yet. I like to look at a passenger before the boat does."),
                Emote("dace", "wave"),
                Say("dace", "I poled a ferry thirty years, until they built a bridge. Nobody mourned the ferry but me and the eels. I heard there was a sloop here wanting a hand, and a coast wanting someone who knows the water."),
                Say("dace", "You launched her. I watched from the bank, and I counted your strokes. Uneven, but honest. It is the honest ones that keep a boat dry."),
                Say("finn", "He asked me what the river was called. I said it has a name, but nobody uses it. He said that is the best kind of river. I think we are going to get along."),
                Say("dace", "A crossing is a very small promise. Here to there, and nobody wet who did not mean to be. I have kept it forty thousand times, and I will keep it for you."),
                Say("dace", "I will show you how to make what a crossing needs. Rope first, because everything hangs on it. Then the oar, then the rest."),
                Teach(),
                Say("dace", "That is the start of it. Keep the tar off your good coat and the water off your good boots. If you cannot, wear the bad ones. That is the whole trade.")),
            Play(
                "dace_bond1",
                "dace",
                Say("dace", "A gift. I do not know where to put it. I have been paid in coin, in chickens and once in a very large cheese, but never in simple kindness."),
                Say("dace", "Hm. It floats. That is the best thing I can say about anything."),
                Emote("dace", "wave"),
                Say("dace", "I am not much for talking, you will have noticed. On the water there is nobody to answer. On land everyone waits for you to finish a sentence. I do not know how it is done."),
                Ask(
                    Answer("laugh", true, Say("dace", "You laughed. Nobody laughs at the ferry. They say thank you, and pay, and get off. It is a very odd sensation."), Spark("dace", "heart")),
                    Answer("lookout", false, Say("dace", "You are looking for the boat. She is down at the landing. She does not like to be looked at, and she will tell you so."))),
                Say("dace", "Sit on the bollard. It is the only seat I trust. I have never once seen it move.")),
            Play(
                "dace_bond2",
                "dace",
                Say("dace", "I keep a bell on the bow. Do you know why? Not to warn the fish. For whoever is on the far bank, so they know somebody is coming."),
                Say("dace", "A person alone on a bank at dusk will believe anything. That nobody is coming. That the river is wider than it is. A bell says: wait. I am only a little way off."),
                Emote("dace", "lookout"),
                Say("dace", "Thirty years I rang it, twice a crossing. Sixty thousand rings. And not once did I think of it as a kindness. It was only the job."),
                Ask(
                    Answer("heart", true, Say("dace", "That is a kind thing to say. I will ring it for you one evening, from the far bank, and you will know somebody is coming."), Spark("dace", "heart")),
                    Answer("wave", false, Say("dace", "A wave from the far bank. That is all the bell was ever asking. Good."))),
                Say("dace", "Do not tell the others about the bell. They would only want one. A man should have one thing nobody else owns."),
                Say("dace", "Stay. The light goes copper this time of day, and the river says things.")),
            Play(
                "dace_bond3",
                "dace",
                Say("dace", "They built the bridge on a Tuesday. Stone, with a very good rail. I stood at the landing the morning it opened and watched the whole town cross without so much as a glance at me."),
                Say("dace", "I had a fare waiting. A boy with a goat. He looked at the bridge, and he looked at me, and he looked at the goat. And he took the bridge. Nobody ever took the bridge with a goat before."),
                Pause(1.2f),
                Say("dace", "I sat in the boat until dark. I told myself I was mending a rope. The rope had been mended. It had been mended all week."),
                Ask(
                    Answer("heart", true, Say("dace", "Thank you. I have not told that to a person. I told it once to the goat, and it did not answer."), Spark("dace", "heart")),
                    Answer("lookout", false, Say("dace", "You looked toward the water. Most do. There is no shame in a river, not even one that has been replaced."))),
                Say("dace", "I sold the punt to a boy who wanted it more than I did. That is how you know it was time. When someone wants a thing more than you do, you let them carry it.")),
            Play(
                "dace_bond4",
                "dace",
                Say("dace", "There was one night I did not tell you about. A fog came down at dusk so thick I could not see my own oar. A mother on the far bank had lost a child. A girl, seven, gone off after a duck."),
                Say("dace", "I could not row in it. Nobody could. So I stood in the bow and rang the bell. Every minute, all night. My arm gave out about two. I rang with the other."),
                Say("dace", "At dawn the fog lifted, and there on the near bank was the girl. She had walked toward the bell. She said it was the only thing she could hear."),
                Pause(1.2f),
                Say("dace", "I have rowed ten thousand crossings and I remember one of them. The one I did not cross at all."),
                Ask(
                    Answer("heart", true, Say("dace", "Thank you. I rang that bell again today, an hour at the landing. Nobody was lost. I wanted to be sure it still worked."), Spark("dace", "heart")),
                    Answer("laugh", false, Say("dace", "Yes, laugh. A grown man ringing a bell for no one. I would laugh too, if I were not on the end of it."))),
                Say("dace", "She sends me a loaf every winter. It is always burnt. It is the best bread in the valley, and I will deny I said so.")),
            Play(
                "dace_bond5",
                "dace",
                Say("dace", "Come down to the water. Mind the weeds. There is something I want you to see, and I will not say what, because I am no good at it."),
                Walk("dace", 2, 1),
                Say("dace", "There. That is the bell. I had it cast new. Look at the rim, there, where the name goes. Read it."),
                Say("dace", "I put yours on it. Under mine. It is very small, in case you mind. A bell should have the names of those it rings for."),
                Ask(
                    Answer("heart", true, Say("dace", "I did not think you would mind. I did think you would pretend, and be kind about it. Both are good."), Spark("dace", "heart")),
                    Answer("laugh", true, Say("dace", "Yes, laugh. A man who cannot talk, and goes and engraves it. I did not say it was clever."))),
                Say("dace", "A ferryman gets paid by the crossing. I have never been paid so well as I am by this. Whenever you are on the far bank, you will hear it ring."),
                Emote("dace", "heart"),
                Say("dace", "Come by whenever you like. The boat is on the shingle, the lantern is trimmed and the kettle is nearly always on. No fare. That was settled a while ago.")),
            Play(
                "dace_cottage",
                "dace",
                Say("dace", "Eight coils of rope, and a cottage. I have lived under a hull and under a tarpaulin, and once under a very tolerant bridge. This has walls. The walls are straight. I tested them with a plumb line."),
                Emote("dace", "lookout"),
                Say("dace", "There is a hook by the door for the lantern, and a window that looks down on the water. I stood at it for an hour. It is the right window."),
                Say("dace", "I shall sleep with the shutter open. If the river changes its voice in the night, I will know before it does."),
                Say("dace", "Thank you. I will not make a speech. I will tie a knot in a rope, and you will know what it means.")),
            Play(
                "dace_house",
                "dace",
                Say("dace", "Fourteen planks and four sacks of salt, and a house. A second room, with a drying rack for the oars and a hearth that draws. I did not know a hearth could draw so well. It is almost embarrassing."),
                Say("rowan", "He asked me to build the doorway wide enough for an oar and low enough for a man who ducks. I said that is two doorways. He said, then build two. I did."),
                Say("dace", "A man spends thirty years sleeping to the sound of water against a hull, and then he is given a room with a floor that does not move. It was a week before I slept."),
                Emote("dace", "heart"),
                Say("dace", "Come when the light is low. The lantern shows on the ceiling like the river does. I could not have designed it better, and I did not design it at all.")),
            Play(
                "dace_villa",
                "dace",
                Say("dace", "Two bowls of chowder and eight lengths of hardwood, and a villa. A veranda, I am told, that looks out on the water in three directions. A ferryman with a veranda. They will talk about it from here to the old bridge."),
                Say("dace", "I thought I would feel grand. I feel level. As though a boat that has rocked for thirty years had been set down on the shingle at last, and stayed."),
                Pause(1f),
                Emote("dace", "heart"),
                Say("dace", "I will put a chair on the veranda, and a bell by the chair. If someone is on the far bank, I will ring. If nobody is, I will ring anyway. A bell likes to be used."),
                Say("dace", "Come on a quiet evening. We will watch the lamps come on one by one, and I will tell you which boat each one is. I know them all.")),
            Play("dace_ask1", "dace", Say("dace", "Sorry to hold you up. I am short {count} {item}, and the boat will not leave without it. Could you spare some? I will carry you free, and mean it.")),
            Play("dace_ask2", "dace", Say("dace", "A ferry runs on small things nobody thinks about. Today it is {count} {item}. Could you bring some down to the landing? I will keep the kettle on.")),
            Play("dace_ask3", "dace", Say("dace", "I do not ask. I wait, which is the same thing done with more dignity. But I am short {count} {item}, and I have run out of dignity. Could you help?")),
            Play("dace_ask4", "dace", Say("dace", "I rang the bell for you this morning, from the near bank. Nobody answered. I think it was the wind. Could you bring me {count} {item}? Come down and ring it back.")),
            Play("dace_ask5", "dace", Say("dace", "There is a seat at the stern with your name on it, in small letters, so as not to presume. Bring me {count} {item}, and take it. The water is calm tonight.")),
        ];

    private Dictionary<string, IReadOnlyList<string>> DaceAskVariants()
        => new()
        {
            ["dace_ask1"] = ["A small matter, scale of one oar. I am short {count} {item}, and the whole crossing leans on it. Could you find some? I will row you wherever you like in thanks.", "The river has taken a liking to my spares. Could you bring me {count} {item}? I would fetch it myself, but there is a boat to mind, and she dislikes to be left."],
            ["dace_ask2"] = ["There is a leak I have been listening to all week. It wants {count} {item}. Could you bring some down to the landing? I will name the leak after you.", "A rope is only as good as the man who forgot to check it. I forgot. {count} {item} would put it right. Could you bring some?"],
            ["dace_ask3"] = ["I have rehearsed this to the heron and she looked away. I need {count} {item}. If you can, bring them. If you cannot, I will make do, and hold no grudge. Rivers teach that.", "A man alone at a landing finds there are things he cannot do without help. {count} {item} is one of them. Would you?"],
            ["dace_ask4"] = ["I find I row slower on the days you are expected. Could you bring me {count} {item}? Then sit a while. The boat has begun to ask after you.", "The bell has a new crack, and I fear it is my fault. {count} {item} would help me mend it. Could you bring some? Stay, and tell me how it sounds."],
            ["dace_ask5"] = ["I set out two cups this morning without thinking. Bring me {count} {item}, and drink from the second. It has been waiting for somebody all week.", "There is a lamp on the stern I only light when I have company. I lit it tonight. Bring me {count} {item}, and see it burn. It looks a good deal better with you in the boat."],
        };
}
