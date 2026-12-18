namespace Markwardt.TownSim;

/// <summary>The scenes of Yarrow.</summary>
internal sealed partial class Catalog
{
    private List<PlayInfo> YarrowPlays()
        =>
        [
            Play(
                "yarrow_intro",
                "yarrow",
                Say("yarrow", "Oh. Hello. Please, let your shoulders come down from your ears. Yes. They go up there when nobody is looking."),
                Emote("yarrow", "wave"),
                Say("yarrow", "I am Yarrow. I keep baths. I kept a large one in the city, and then I kept it with nobody in it, which is a different job, and I did not care for it."),
                Say("yarrow", "They say there is a hollow in the highlands where the ground steams and the water comes up hot, for nothing, for nobody. So I walked up with a towel over my arm. I have always carried one. Like breathing."),
                Say("orrin", "The mountain was only keeping it warm. Sat on it forty years, like a hen on an egg. I merely lifted the hen."),
                Say("yarrow", "He is right. It is a very good spring. Hot and a little sweet, a taste of iron, and by the east pool it smells of eggs, which I find comforting."),
                Emote("yarrow", "lookout"),
                Say("yarrow", "I mean to keep the Steaming Hollow. Anyone may come. You need no coin and no reason. You need an hour and a tired back. I will bring the towels. I will not ask how you got so tired."),
                Say("yarrow", "Please do not thank me yet. I have not done anything. I mean it. It makes my ears go hot."),
                Teach(),
                Say("yarrow", "That is what I can show you for now: eggs from the steam, buns, tea, tubs and screens. Small things. I find the small things are what people remember about a bath."),
                Say("yarrow", "Come up when your back asks. It usually asks before you do.")),
            Play(
                "yarrow_bond1",
                "yarrow",
                Say("yarrow", "Oh. Is that for me? You should not have. No, I mean that, you should not have, and I do not know what to do with my face. Let me fold something while I think."),
                Say("yarrow", "There. In thirds, and then in half. The city fold. A towel folded in thirds says: stay as long as you like. Folded in four, it says: please be quick. I have never folded one in four."),
                Ask(
                    Answer("heart", true, Say("yarrow", "You watched me fold it right to the end. Most people look at their feet. I do not mind feet, but I like an eye on a good fold."), Spark("yarrow", "heart")),
                    Answer("wave", false, Say("yarrow", "A small wave. Yes. Just like that. A bath has no use for big gestures."))),
                Say("yarrow", "I should say thank you, and I find it difficult. It makes my ears go hot, as if I had stayed in the east pool too long. Perhaps that is why I would rather be the one giving."),
                Say("yarrow", "You look tired, you know. You are allowed to sit on the step for five minutes. I will not make you soak. I will only fold, nearby, quietly."),
                Emote("yarrow", "heart"),
                Say("yarrow", "There. That was a real smile. I felt it come up like a bubble in the east pool.")),
            Play(
                "yarrow_bond2",
                "yarrow",
                Say("yarrow", "Look. A hot egg and a cold sky. Everything I believe, in one place. You put the egg in the vent and you wait, and it comes out warm in your palm, and the sky is huge and too cold, and nothing is required of you."),
                Emote("yarrow", "lookout"),
                Say("yarrow", "What I love is the moment the shoulders come down. Everyone has one. A big man, a tiny child, a baker with flour in her hair. The shoulders drop an inch, and the person inside comes out a little further."),
                Say("yarrow", "A fisherman once soaked in all his clothes, and his hat, and his boots. He said he was only testing the water. I let him. It took forty minutes, and he cried a little, and blamed the steam."),
                Emote("you", "laugh"),
                Say("yarrow", "That is a kind laugh. He paid me in a fish, and the fish was extremely alive. It lived in the pond a year. I called it Gratuity."),
                Ask(
                    Answer("heart", true, Say("yarrow", "You are easy to be quiet with. People tell me so, and I always change the subject. I will not change it this time."), Spark("yarrow", "heart")),
                    Answer("laugh", false, Say("yarrow", "Yes, a fish named Gratuity. I am not as solemn as I look. It is mostly the towels."))),
                Say("yarrow", "I will tell you something small. I have not soaked in a pool for a long time. A keeper keeps. The water is for everybody else. It would feel like taking the good seats."),
                Say("yarrow", "Do not look so concerned. My feet are very well rested. They have had plenty of practice at being the only part of me that sits.")),
            Play(
                "yarrow_bond3",
                "yarrow",
                Say("yarrow", "I am stubborn about one thing. Everyone resting. I once stood in a doorway until a blacksmith sat down. It took three hours. He said it was the worst afternoon of his life, and he came back the next day."),
                Say("yarrow", "Here is the other half. I cannot do it myself. If I sit, my hands start folding, and my head starts counting who is not here. I am bad at stillness. A poor flaw in a keeper of stillness."),
                Say("yarrow", "And I have a fear. That one morning I will light the boiler and nobody will come. It has happened before. The thing you fear is usually a thing that has already been."),
                Say("yarrow", "So here is a small brave thing, and a silly one. Will you sit with me on the bench for five minutes? Nothing to do. No towels. I do not want to be useful, and I do not want you to be."),
                Ask(
                    Answer("heart", true, Say("yarrow", "Oh. You sat. Look, my hands are twitching. I will leave them be. They have worked since I was nine, and I would like them to wonder what this is."), Spark("yarrow", "heart")),
                    Answer("laugh", false, Say("yarrow", "Yes, that is exactly what this is. Two people on a bench being dreadful at it. I think we are doing wonderfully."))),
                Pause(2f),
                Say("yarrow", "Five minutes is a long time. The steam climbs, you know, and it never climbs the same way twice. I have kept this place for months and had not noticed."),
                Emote("yarrow", "heart"),
                Say("yarrow", "Thank you for staying exactly as useless as me. It is the nicest thing anyone has done for me in a year.")),
            Play(
                "yarrow_bond4",
                "yarrow",
                Say("yarrow", "You sat with me, so I will tell you what I do not tell the water. It had a name, my bathhouse. The Copper Roof. A hundred tiles in the main hall, each cold at the edge and warm in the middle. My mother kept it, and her mother."),
                Say("yarrow", "Then pipes were laid in the city. Hot water in every kitchen. Everyone was delighted. I was delighted for them, honestly. I stood at the door and waved them off to their new taps."),
                Say("yarrow", "And the doors stayed open. I kept them open. I lit the boiler every morning for a year. I folded fresh towels onto the bench, and every evening I carried them to the wash, unused."),
                Pause(1.2f),
                Say("yarrow", "One morning I caught myself standing in the empty hall, talking out loud to the pool. Good morning, how are we. And the pool said nothing, because I had never needed it to. Other people did that part."),
                Say("yarrow", "The cost was not the money. It was that I began to think nobody needed to stop any more. A tub at home gets you clean. It does not make you sit still. I thought I was the only one who missed that."),
                Ask(
                    Answer("heart", true, Say("yarrow", "There is a difference between getting clean and sitting still. You said it with your face. I had started to think I was the last person who knew."), Spark("yarrow", "heart")),
                    Answer("wave", false, Say("yarrow", "Yes. A small hello to a thing that is gone. That is about right. I used to wave at the roof when I left, every night."))),
                Say("yarrow", "So I came where nobody has pipes, and the water is hot and free and the sky is on top. I mean to keep it so. And now I know somebody would notice if I stopped."),
                Say("yarrow", "I am going to fold something. I need to. Please do not mind.")),
            Play(
                "yarrow_bond5",
                "yarrow",
                Say("yarrow", "Come with me to the east pool. Bring nothing. I have the towels. I have always had the towels."),
                Walk("yarrow", 2, 1),
                Say("yarrow", "Do you hear it? The spring minding its own business. I have spent my life being useful beside the water. Today I would like to be the one who sits in it."),
                Say("yarrow", "I know. The keeper, soaking. Please hold the towel. In thirds, if you can. I will know."),
                Ask(
                    Answer("heart", true, Say("yarrow", "Oh, that is warm. That is so warm. Thank you. There, I said it. You may say you are welcome or you may say nothing. Both are the right fold."), Spark("yarrow", "heart")),
                    Answer("wave", false, Say("yarrow", "A wave from the edge of the pool. That will do. I will take a wave and a warm pool over a speech any day."))),
                Say("yarrow", "Here is my pledge. These doors never close, not at night, not in the deepest winter. There is always a pool warm for the most tired person in the valley. And one hour a day it will be me. You may keep me honest."),
                Say("yarrow", "And I made you something. A towel, folded in thirds, with a copper nail from the old roof stitched in the hem. It is the only piece of the Copper Roof I carried out. Do not thank me. Well. You may. I am practising."),
                Emote("yarrow", "heart"),
                Say("yarrow", "There. My ears are hot. Is that the pool, or you? Both. Both is perfectly fine.")),
            Play(
                "yarrow_cottage",
                "yarrow",
                Say("yarrow", "Four sprigs of mint, to hang over the door. A cottage. The first room I have had that was only mine. In the city I slept on a cot behind the boiler, because the water liked company."),
                Emote("yarrow", "lookout"),
                Say("yarrow", "There is a small tub here, and a small window with steam on it, and a kettle for one. I keep saying for one. It sounds sad. I think it is only quiet."),
                Say("yarrow", "I have never slept in a room that did not smell of the boiler. I am a little nervous that I will not sleep. I am going to leave the door open a hand's width, so the mint can come in and the steam can go out."),
                Say("yarrow", "Oh, do not thank me. Well, you may, but please do it at a distance. I go pink.")),
            Play(
                "yarrow_house",
                "yarrow",
                Say("yarrow", "Two steamed buns, still warm, and you walked all the way up with them tucked in your coat. A house is a cottage that has made room. That is the nicest thing about it."),
                Say("orrin", "Good thick walls. Stone keeps heat the way a grudge keeps. For ever, and with a bit of effort."),
                Emote("yarrow", "laugh"),
                Say("yarrow", "There is a second tub, a larger one. And a bench in the hall where anybody who is too tired to talk may lie down and be given a blanket and no questions."),
                Say("yarrow", "I used to think a home was where you recovered so you could go back to work. Now I think it is a place that is allowed to stay put around you."),
                Say("yarrow", "I will put the kettle on. The big kettle. It is a house, after all. It deserves a proper pot of barley tea.")),
            Play(
                "yarrow_villa",
                "yarrow",
                Say("yarrow", "Two onsen eggs, warm as a pocket. A villa. I walked through it twice, and then I sat on the floor in the middle of the largest room. Just to know how it felt to be small in a big place."),
                Say("yarrow", "There is a window from the bed that faces the steam. I will wake, and the hollow will be breathing, slowly, and nobody will have asked me for a thing."),
                Pause(1f),
                Say("yarrow", "It took me twenty years to learn that I may rest in a place I help to keep. That the water does not mind. That I am not using up the good seats."),
                Say("yarrow", "There is a tub in the middle of the floor. It is not for guests. It is a tub for the woman who tends the guests. I am saying it aloud so I will not take it back."),
                Emote("yarrow", "heart"),
                Say("yarrow", "Come in the evening. Bring your tired. I will have the egg ready. I will be sitting down, and you may tell me how it looks.")),
        ];
}
