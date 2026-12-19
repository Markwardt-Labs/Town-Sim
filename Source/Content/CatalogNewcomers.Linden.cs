namespace Markwardt.TownSim;

/// <summary>The scenes of Linden the beekeeper and the other ways she words what she asks.</summary>
internal sealed partial class Catalog
{
    private List<PlayInfo> LindenPlays()
        =>
        [
            Play(
                "linden_intro",
                "linden",
                Say("linden", "Linden. Beekeeper. Do not wave, do not swat and do not take a big breath in. They are only curious, and so am I. Hello. You may breathe now."),
                Emote("linden", "wave"),
                Say("linden", "My aunt left me forty hives and a grudge against sugar. I kept both. When somebody said this valley had more flowers than anyone could use, I thought: not while I am alive."),
                Say("linden", "You have a bee house. A box on a post. I looked at it for an hour and the bees looked at me, and we agreed it was a decent start. Not a home. A start."),
                Say("tamsin", "A decent start! I will take it! Years I have waited for somebody to call a bee house decent. Welcome, Linden. Mind the bolts, and do not tell me what is wrong with it."),
                Say("linden", "I do not give anything away that I have not taken gently. Honey, wax, comb. All of it is a loan from the girls, and I try to pay it back in flowers."),
                Say("linden", "There is a good deal to learn about what a hive leaves behind. Wax first, because everything else sits on it. Then candles, then the stronger things."),
                Teach(),
                Say("linden", "That is the beginning. Never take the last frame. Never take from a hive that is cross. And never tell a queen she looks tired. She will do something about it.")),
            Play(
                "linden_bond1",
                "linden",
                Say("linden", "A gift. For me? Or for the girls? Either is fine. I only need to know whom to thank first, and in what order. They are strict about precedence."),
                Say("linden", "There. I have told them. They have said nothing, which is how they say yes. It would be a great deal worse if they hummed."),
                Emote("linden", "wave"),
                Say("linden", "I should warn you that I talk about the hive the way other people talk about the weather. Do not worry. It is not rudeness, it is only that the hive is more interesting than me."),
                Ask(
                    Answer("laugh", true, Say("linden", "You laughed. Good. Everyone else looks at the box, and then at me, and then very slowly at the exit."), Spark("linden", "heart")),
                    Answer("lookout", false, Say("linden", "You are looking for the bees. They are behind you. Do not turn round, it makes them shy. Stand still, and they will come to inspect you."))),
                Say("linden", "Sit on the bench. It has a sting-proof cushion. That is a joke. It has one sting-proof corner, and I will not say which.")),
            Play(
                "linden_bond2",
                "linden",
                Say("linden", "Scandal in the third box. The queen has been seen with a drone. In public. In daylight. It is all anyone is talking about, and nobody is saying a word, which is how you know it is serious."),
                Say("linden", "I keep a log. Entries like: queen cross, workers sullen, a rumor about the clover. It reads like a court chronicle, and I am the only one who finds it funny."),
                Emote("linden", "lookout"),
                Ask(
                    Answer("laugh", true, Say("linden", "You are the only person who has laughed at the log. I have been waiting for years. Please do it again, I will do the voices."), Spark("linden", "heart")),
                    Answer("heart", true, Say("linden", "Thank you. They are very small people with very large feelings, and I think someone ought to take them seriously."), Spark("linden", "heart"))),
                Say("linden", "The trick with a hive is that you cannot rule it. You can only be a very good neighbor. I try the same with people, and the results are about the same."),
                Say("linden", "Stay a while and watch the entrance. The foragers come in low and heavy, and the guards check every one. It is the most polite security in the valley.")),
            Play(
                "linden_bond3",
                "linden",
                Say("linden", "I talk about the bees because it is easier than talking about me. You have noticed. You are kind not to say."),
                Say("linden", "My aunt was a hard woman and a good keeper, and she died in March, in the middle of a cold snap. I went out to the hives instead of the house. I sat with them a week."),
                Pause(1.2f),
                Say("linden", "She hated sugar because honey sellers cut their stock with it, and it killed the trade and a good many hives. I never asked if that was the whole reason. Now there is nobody to ask."),
                Ask(
                    Answer("heart", true, Say("linden", "Thank you. I did not say it for sympathy. I said it because the girls knew, and I did not want you to be the one person who did not."), Spark("linden", "heart")),
                    Answer("lookout", false, Say("linden", "You looked at the hives. They looked back. They have never been told the whole of it either, but they have always acted as if they knew."))),
                Say("linden", "There is a quiet in a hive in winter that is like no other quiet. Something small and warm holding on in the dark. I think I keep bees to be near it.")),
            Play(
                "linden_bond4",
                "linden",
                Say("linden", "I will tell you the worst winter. Two years ago, thirty-seven of my forty hives went quiet in a single week. A mite, a damp spring, a cold snap. I counted them one by one, and the count went the wrong way."),
                Say("linden", "There was one box left that hummed. I sat beside it all night, with a blanket over the lid and my back against the wall, and hummed back."),
                Pause(1.2f),
                Say("linden", "Do not laugh. Actually, laugh. It was a ridiculous tune. It was the only one I knew, and it was a hymn about harvest. The hive got through, and so did I."),
                Ask(
                    Answer("laugh", true, Say("linden", "There it is. The most useful hymn ever sung to an insect. I have not told anyone, and I have missed telling it."), Spark("linden", "heart")),
                    Answer("heart", true, Say("linden", "Thank you. That is the box that is called the Aunt now. It has made all the hives that came after it. Every hum in the valley starts there."), Spark("linden", "heart"))),
                Say("linden", "That is why I do not hurry, you see. When you have listened to forty boxes go quiet, you learn to treat a hum like a gift.")),
            Play(
                "linden_bond5",
                "linden",
                Say("linden", "Come and meet the Aunt. Walk slowly. Do not carry anything shiny. She is old, and she has views on glitter."),
                Walk("linden", 2, 1),
                Say("linden", "Put your hand flat on the lid. Not hard. As if you were laying it on a sleeping animal. Feel that? That is the hum. It is the only music I trust entirely."),
                Say("linden", "I introduced you to the hive this morning. In the log, in my best hand: new neighbor, harmless, smells of clover, has been fed. They have not objected, which is the highest honor they give."),
                Ask(
                    Answer("heart", true, Say("linden", "There. You are in the log, and the log is the only thing in this valley that has never once been wrong."), Spark("linden", "heart")),
                    Answer("laugh", true, Say("linden", "Yes, laugh. A woman who reads her bees the minutes. I never said it was not strange. I only said it was true."))),
                Emote("linden", "heart"),
                Say("linden", "Come by whenever you like. The gate is on the latch, and the bench is warm. If you hear the hum rise as you come up the path, that is only them saying hello.")),
            Play(
                "linden_cottage",
                "linden",
                Say("linden", "Six pots of sap, and every one sticky in a different way. A cottage. A real roof, with a hook for my veil and a window that faces the clover. The girls will be unbearable about it."),
                Emote("linden", "wave"),
                Say("linden", "There is a bench by the stove for the wax, a shelf for the jars and a rug that I will promptly cover in propolis. I tested the floor. It does not wobble. That is a first."),
                Say("linden", "I shall sleep with the window open and listen for the hum. If it changes in the night, I will know before I wake.")),
            Play(
                "linden_house",
                "linden",
                Say("linden", "Four sunflowers, ten planks and a house. I put one sunflower on the sill to say thank you, and the girls have already taken it in. Do not tell Rowan. He thinks it was a gift for him."),
                Say("rowan", "She showed me the entrance she wanted in the wall, a slot as long as my hand. For bees. In a house. I built it. I am told the bees approve."),
                Say("linden", "A room for the honey press, with a stone floor and a drain. A room for sleeping, with a skylight so I can watch the swarm go over. I never thought I would own a skylight."),
                Emote("linden", "heart"),
                Say("linden", "Come in the afternoon, when the light is thickest. You can taste it, if you stand in the right place.")),
            Play(
                "linden_villa",
                "linden",
                Say("linden", "Two honey cakes and six beams, and a villa. A real one. With a gallery along the south side, where I can sit and watch the whole valley flower, one slow field at a time."),
                Say("linden", "I thought I would feel important. I feel something much quieter. As though a very large hive had finally closed its lid, and everything inside was warm."),
                Pause(1f),
                Emote("linden", "heart"),
                Say("linden", "My aunt would have hated it. She would have said it was too much glass. Then she would have taken the chair by the window and not moved for a week."),
                Say("linden", "Come on a long summer evening. I will bring a jar of the dark honey and not a word of gossip. Well, one word. It is a very good one.")),
            Play("linden_ask1", "linden", Say("linden", "Sorry to bother you. The girls are short {count} {item}, and they have asked me to ask. I would not usually, but they are very persuasive when they all hum at once.")),
            Play("linden_ask2", "linden", Say("linden", "A rumor has reached me that {count} {item} would settle a feud in the third box. I do not know if it is true. I do know that I would like to find out. Could you bring some?")),
            Play("linden_ask3", "linden", Say("linden", "I do not often ask for help, and when I do my voice goes flat, like now. {count} {item}, please. It is for the hive, but really it is for me. I find I need you to say yes.")),
            Play("linden_ask4", "linden", Say("linden", "I told the Aunt about you. She did not buzz at all, which is the best review she gives. Could you bring me {count} {item}? Then come and sit, and she can tell you herself.")),
            Play("linden_ask5", "linden", Say("linden", "I logged you under family. It is the only entry in the whole book that has no date next to it. Bring me {count} {item}, and stay for the evening. The hum is lovely at this hour.")),
        ];

    private Dictionary<string, IReadOnlyList<string>> LindenAskVariants()
        => new()
        {
            ["linden_ask1"] = ["The third box has taken a dislike to the second, and the cure wants {count} {item}. Could you find some? I would go myself, but I have a queen to stay out of the way of.", "Small favor, slow voice. {count} {item}, if you pass it. There is no rush at all. The girls only stand at the door and look at me meaningfully."],
            ["linden_ask2"] = ["Everything in the apiary is running on schedule except for the part that needs {count} {item}. Could you bring it? I will leave a jar on the step in return, and not mention it.", "A scout came back with a map in her dance, and the map says {count} {item}. I do not argue with scouts. Could you bring some by the gate?"],
            ["linden_ask3"] = ["I rehearsed this to the whole third box, and they were unmoved. {count} {item}, please. If you laugh, I will tell them. They will say nothing, and it will cut me to the quick.", "There is a thing I am working on that I would rather not describe. It needs {count} {item}. Could you bring it, and not ask? I will explain when it is ready, or when I am."],
            ["linden_ask4"] = ["I caught myself saving the best frame for you before I knew I was doing it. {count} {item}, if you can. Come up the path slowly, and we will sit.", "The hum changes when you come up the path. I have not told you that. {count} {item} would give me an excuse to hear it again. Would you bring some?"],
            ["linden_ask5"] = ["The Aunt has been very quiet since you last visited, and I am fairly sure it is contentment. Could you bring me {count} {item}? Stay, and tell her about your week.", "I put a second cup out this morning without thinking, and I have not moved it. Bring me {count} {item}, and fill the cup. I will bring the honey, and we will say nothing in particular."],
        };
}
