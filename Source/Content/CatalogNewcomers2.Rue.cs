namespace Markwardt.TownSim;

/// <summary>The scenes of Rue the potter and the other ways she words what she asks.</summary>
internal sealed partial class Catalog
{
    private List<PlayInfo> RuePlays()
        =>
        [
            Play(
                "rue_intro",
                "rue",
                Say("rue", "Rue. Potter. Do not shake my hand yet. It is more clay than hand, and you have a nice coat."),
                Emote("rue", "wave"),
                Say("rue", "My master made one perfect vase in forty years and kept it in a drawer. I decided pots were for soup. I heard this valley had a market and good clay, and I came."),
                Say("rue", "You put up the market, and I stood in the square at the end of the first day and counted the stalls. Eleven. And not a single one with a bowl on it. I took it personally."),
                Say("orrin", "She asked me where the clay was. I pointed. She was down at the bank before I had lowered my arm. I like her already. Stone people understand each other."),
                Say("rue", "A bowl is the most honest thing anyone makes. It holds exactly what you put in it, and it does not complain. I make a great many, and I give away the ones that did not come out right."),
                Say("rue", "I will show you what goes on a pot besides the clay. Glaze first, because without it a pot is only a rumor. Then the rest."),
                Teach(),
                Say("rue", "That is the beginning. Keep your hands wet and your hurry dry. And when one cracks, do not throw it. Put soup in it and see.")),
            Play(
                "rue_bond1",
                "rue",
                Say("rue", "A gift! For me? Oh. Nobody gives a potter anything but orders. I do not know where to put it. I will put it on the shelf of firsts."),
                Say("rue", "That shelf has four things on it. A pebble, a feather, a note that said thank you, and now this. It is very full."),
                Emote("rue", "wave"),
                Say("rue", "I should warn you, I talk to the clay. Out loud. It is not that I think it answers. It is that I would feel rude if I did not."),
                Ask(
                    Answer("laugh", true, Say("rue", "Laugh away. It is the correct response. The clay laughs too, in its way. It cracks, usually."), Spark("rue", "heart")),
                    Answer("lookout", false, Say("rue", "You are looking for the clay. It is under the cloth. It does not like to be stared at. Not before noon."))),
                Say("rue", "Sit on the upturned crate. It was a dozen of the best bowls once. I have no regrets, and a sore knee.")),
            Play(
                "rue_bond2",
                "rue",
                Say("rue", "I leave a thumbprint in the bottom of every pot. Inside, where nobody looks. Do you know why? It is my way of saying: I was here, and I held this, and it was warm."),
                Say("rue", "Nobody ever asks whose it is. People assume it is mine. It is a very good guess, and not always right."),
                Emote("rue", "lookout"),
                Say("rue", "The clay takes a print so easily. A year from now a pot will sit in a cupboard in a house I will never see, and a thumb will be pressed into it forever. I find it quite a comfort."),
                Ask(
                    Answer("heart", true, Say("rue", "That is the nicest thing anyone has said about a thumb. I will tell it to mine. It has been feeling overlooked."), Spark("rue", "heart")),
                    Answer("wave", false, Say("rue", "A wave, and a nod at the shelf. Yes. All of those are somebody's. I like to think they are being used."))),
                Say("rue", "I am told I get sentimental about earthenware. It is only the truth, with a small amount of slip on it."),
                Say("rue", "Stay a minute. The kiln is nearly cool and I would like a witness for the first look.")),
            Play(
                "rue_bond3",
                "rue",
                Say("rue", "I should tell you about the drawer. The one with the perfect vase. My master never took it out. Forty years, one vase, one drawer. Everyone said it was the finest piece in the province, and nobody ever saw it."),
                Say("rue", "The day I left, I took it out. He was at the market. I stood in his kitchen holding a thing that had never held anything, and I filled it with soup."),
                Pause(1.2f),
                Say("rue", "It cracked, of course. Hot soup in a cold pot. A crack straight down the side, and the soup ran out across the table. And do you know, it was the happiest I had ever seen a vase."),
                Ask(
                    Answer("heart", true, Say("rue", "Thank you. I have not told that to anyone who did not wince. I left it on his table, cracked, with a spoon. I hope he used it."), Spark("rue", "heart")),
                    Answer("laugh", true, Say("rue", "Yes, laugh. A girl of nineteen cracking a masterpiece with soup. It was a cruel thing, and also the kindest I have ever done."))),
                Say("rue", "That is why I make seconds. A pot that has never been used is only a promise, and I have broken enough of those.")),
            Play(
                "rue_bond4",
                "rue",
                Say("rue", "There was a bowl in my mother's kitchen with a crack in it. We ate from it thirty years. Porridge, mostly. The crack had a name. It was called Gerald."),
                Say("rue", "When I was small I thought Gerald was the bowl's husband. I would tell him goodnight. My mother let me, and never once said he was a crack."),
                Say("rue", "She died in spring. I took the bowl, and I could not eat from it. I put it on the shelf. I could not eat from any bowl after that for a month."),
                Pause(1.2f),
                Say("rue", "Then one morning I made porridge, and I ate it from Gerald's bowl, and it was only porridge. It was a good porridge. And the crack said: well, there you are."),
                Ask(
                    Answer("heart", true, Say("rue", "Thank you. That is the whole of it. A bowl that has been cracked and eaten from is worth a hundred in a drawer. I have never found a way to say that to anyone."), Spark("rue", "heart")),
                    Answer("laugh", false, Say("rue", "Yes, laugh. A crack named Gerald. It is the sort of thing I would be ashamed of, if I were not so fond of it."))),
                Say("rue", "Every pot I fire has a Gerald in it somewhere. I do not know which. I do know it is not a flaw. It is the part that ate the porridge.")),
            Play(
                "rue_bond5",
                "rue",
                Say("rue", "Come to the bench. Do not touch the shelf, and do not touch the wheel, and do not touch anything that looks wet. Which is everything. Stand there."),
                Walk("rue", 2, 1),
                Say("rue", "This is a bowl I made for you. A plain one. Celadon, a little thick at the rim. Turn it over. No, inside. Feel the bottom. Under your thumb."),
                Say("rue", "Do you feel that? That is a print. I took it from the jug you held at the market last week, while you were thinking of something else. It is yours. It is under the glaze, and it will outlast us both."),
                Ask(
                    Answer("heart", true, Say("rue", "You are the first person I ever put in a pot. I did it very carefully. If you are going to be in a thing forever, it should be a good thing."), Spark("rue", "heart")),
                    Answer("laugh", true, Say("rue", "Yes, laugh. A woman who steals thumbs. I have never claimed it was not strange. I only said it was kind."))),
                Say("rue", "Use it. Fill it with soup, and drop it, and let it crack, if it must. That would be a better ending than any drawer."),
                Emote("rue", "heart"),
                Say("rue", "Come by whenever you like. The kiln is always warm and the stool is always free. I will put the kettle on, and a bowl beside it. It will be yours.")),
            Play(
                "rue_cottage",
                "rue",
                Say("rue", "Twelve lumps of the good clay, and a cottage. I have lived in a stall, in a stable and once in the back of a very patient cart. This has a roof. The roof does not leak, and I checked."),
                Emote("rue", "wave"),
                Say("rue", "There is a bench by the window for wet things, and a hearth, and a floor that will take a spill. A potter's floor must forgive. I walked on it in bare feet. It forgave me at once."),
                Say("rue", "I shall put the first bowl on the sill, and fill it with rain. It will be a very small garden."),
                Say("rue", "Thank you. I will not make a speech. I will make a jug, and it will say it better.")),
            Play(
                "rue_house",
                "rue",
                Say("rue", "Six pounds of kaolin and twelve bricks, and a house. A proper one, with a back room just for the kiln. I have never had a room for a kiln. Always a corner, and an apology."),
                Say("rowan", "She asked for a chimney as wide as a barrel and a floor you could hose down. I said that is not a house, that is a dairy. She said, exactly. I built it. She is happy."),
                Say("rue", "A wheel by the north window, a rack by the south, and a bed that does not smell of slip. It is not often one gets all three."),
                Emote("rue", "heart"),
                Say("rue", "Come in the morning, when the first firing is cooling. The whole room ticks, like a clock of very small bells. It is the best sound I know.")),
            Play(
                "rue_villa",
                "rue",
                Say("rue", "Two tea sets and six slabs, and a villa. A real one, with a courtyard of terracotta tile and a south wall for drying. I stood in the courtyard and I wept. Only a little. The tiles are very good."),
                Say("rue", "I made every one of them in my head before I was ever given a place to lay them. They are all in my head still. They fit."),
                Pause(1f),
                Emote("rue", "heart"),
                Say("rue", "My master would have called it an extravagance. Then he would have asked to see the kiln, and stayed three days, and said nothing at all. That is how I always knew."),
                Say("rue", "Come on a long evening. We will drink from the seconds and I will tell you which cracks are named. There are a great many. All of them are called Gerald.")),
            Play("rue_ask1", "rue", Say("rue", "Sorry to bother you. I am short {count} {item}, and the whole firing hangs on it. Could you spare some? I will give you a seconds bowl, and only a little bit cracked.")),
            Play("rue_ask2", "rue", Say("rue", "A kiln is only as good as what it is fed, and today it is hungry for {count} {item}. Could you bring some? I will put your name on the wet shelf, where the best things go.")),
            Play("rue_ask3", "rue", Say("rue", "I do not ask for much, and today it is only {count} {item}. I am telling you early, so that you can say no kindly. Say yes, if you can. The glaze is waiting.")),
            Play("rue_ask4", "rue", Say("rue", "I left the wheel turning and a bowl half done, because I had to ask. Could you bring me {count} {item}? Come and sit while I finish. I would like to see you in the doorway.")),
            Play("rue_ask5", "rue", Say("rue", "I set out two bowls this morning and was ashamed to find I had made one for you. Bring me {count} {item}, and take it. I have no way to explain it. It is only a bowl.")),
        ];

    private Dictionary<string, IReadOnlyList<string>> RueAskVariants()
        => new()
        {
            ["rue_ask1"] = ["The kiln has opinions about {count} {item}, and none of them are kind. Could you bring some? I will not hold it against you if the first firing sulks.", "A small request, scale one to one. I need {count} {item}, and every bowl in the lane waits on it. Would you bring some by?"],
            ["rue_ask2"] = ["There is a glaze doing something in the corner and I want to see how it ends. It wants {count} {item}. Could you bring some? I will give you the first test tile, warts and all.", "My best bowl has a hairline crack, and the cure wants {count} {item}. Could you fetch some? I will let you name the crack."],
            ["rue_ask3"] = ["I rehearsed this to the clay and it said nothing, which I took for yes. I need {count} {item}. Could you bring some? I would be glad of it, and so would the shelf.", "I make a great many things and ask for almost nothing. Today I need {count} {item}. Would you? There. It was easier said to a face."],
            ["rue_ask4"] = ["I find I turn the wheel slower on the days you are expected. Could you bring me {count} {item}? Then stay. I have a new jug, and nobody to tell it to.", "I have started saving the best seconds for you before I know I am doing it. {count} {item}, if you can. I will put the kettle on while you are on your way."],
            ["rue_ask5"] = ["Everything on the shelf of firsts is yours now, I decided it this morning. Bring me {count} {item}, and let me say so to your face. I shall be very dignified about it.", "There is a stool by the wheel that nobody sits on, though I dust it every day. Bring me {count} {item}, and let it be yours. The clay will be pleased. It has said so."],
        };
}
