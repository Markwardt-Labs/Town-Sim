namespace Markwardt.TownSim;

/// <summary>The scenes of Pell.</summary>
internal sealed partial class Catalog
{
    private List<PlayInfo> PellPlays()
        =>
        [
            Play(
                "pell_intro",
                "pell",
                Say("pell", "Sorry! Sorry. Ran the last mile. Pell, courier. Please don't be alarmed by the breathing. It is not an emergency, it is simply my face."),
                Emote("pell", "wave"),
                Say("pell", "I already know where you live. Not sinister, professional. Tent by the fence, mat slightly crooked, loose step. Hello. P.S. Mind the step."),
                Say("pell", "I carried the post between three cities for twenty years. They laid tubes under the streets and the whole business was sucked out of my hands in a week. Then I heard about a valley without a road."),
                Say("pell", "No road, no tubes. Which means somebody walks the letters to your door. I thought: that is a job for a person with a satchel and no sense of direction for anything but doorsteps."),
                Say("pell", "Hand me what you want sent and tell me who it is for. Letters, parcels, presents to your neighbors, crates to other farmers with the morning post. It arrives. It always arrives."),
                Teach(),
                Say("pell", "Now, a confession. I know every address in the valley and nobody's birthday but my own. The fourth of spring. I mention it only so that you cannot say you were not warned."),
                Walk("pell", -2, 0),
                Say("pell", "Off I go, the post doesn't sort itself. There is already a note for you in the box by the fence. It says welcome. I wrote it myself. P.P.S. I did not read the replies.")),
            Play(
                "pell_bond1",
                "pell",
                Say("pell", "Oh! You are early. Or I am late, which I never am, so you are early. Stay there. I am about to do something I have not done since I arrived."),
                Say("pell", "I am going to sit down. On the fence. For one full minute. Look at me sitting. I've walked eleven thousand doorsteps this season and none of them offered a seat."),
                Say("pell", "A courier does not sit, you see. A courier who sits is a man out for a stroll, and nobody gives a stroll their post. So I run. Twenty years. The breathing is the receipt."),
                Say("pell", "I have one habit I should confess. When I am nervous I check the strap on the satchel. Buckle, tug, buckle. I have done it four times while talking to you."),
                Ask(
                    Answer("wave", true, Say("pell", "A wave! A reply. In my line of work a reply is rarer than rain. I shall keep it on file, under W for wonderful.")),
                    Answer("laugh", true, Say("pell", "Yes, four times. I was counting them too. It is the first time I have been caught and been glad of it.")),
                    Answer("lookout", false, Say("pell", "Yes, the road is empty. I look at it for company. Do not mind me."))),
                Say("pell", "Do you know, I just forgot to add a postscript? I always have one. I always have... gone. First time since I walked in. Isn't that something."),
                Walk("pell", -1, 0),
                Say("pell", "That was a rest, a proper one, and I should like it noted that I would take another. Provided the company stays this good. Right. The route!")),
            Play(
                "pell_bond2",
                "pell",
                Say("pell", "May I tell you what I love? It is not the letters. It is the three seconds at the door, after the knock, before the envelope is opened. Their whole face changes. Every time."),
                Say("pell", "And I can read a household from its doorstep. Rowan's is sawdust. Marigold's has a snail, one, always the same snail. I know the whole valley by its threshold."),
                Say("pell", "A person is mostly the state of their step. A brass knocker means someone who is expected. A mat worn through means someone who is visited. A step swept at dawn means somebody who is waiting."),
                Ask(
                    Answer("heart", true, Say("pell", "Yours? You wipe your feet and then forget to shut the door. A hopeful sort. I mean that kindly. I never say it to the ones with the brass knockers."), Spark("pell", "heart")),
                    Answer("lookout", false, Say("pell", "Read letters? Never. Letters, never. I only notice which ones are heavy, and which are light, and which the person holds a moment before opening. That is plenty."))),
                Pause(1.2f),
                Say("pell", "Now the thing I do not say. I have delivered four hundred thousand letters in my life. I have received nine. Three of them were bills, and one was a mistake."),
                Say("pell", "It's all right. A postman cannot very well complain of the weather in a trade he chose. Here, I'm cheerful again. The lemonade at the market helps. Do you know which stall? Of course you do.")),
            Play(
                "pell_bond3",
                "pell",
                Say("pell", "I must correct something I said. I told you I never read the letters. That is true. Letters. It is the postcards I read. I read every postcard in the valley and then I pretend I haven't."),
                Say("pell", "There is no envelope on a postcard. It is practically a public notice. Wish you were here, the sea is warm, the landlady is a dragon. I read them and I am there. For a second, I am there."),
                Say("pell", "That is the flaw. Not the reading. The reason I read. Nobody has ever written wish you were here to me. Not once. I have been everywhere and wished for by no one."),
                Say("pell", "So. A small thing, and the bravest I will ask. Write me one line. Any line. Put it on my step before I do the morning round. I shall act surprised. I am excellent at that, I do it forty times a day."),
                Ask(
                    Answer("heart", true, Say("pell", "You will? A line. Only one, nothing grand. One line is brave enough for both of us. I will leave my step swept."), Spark("pell", "heart")),
                    Answer("wave", true, Say("pell", "That is a yes, I think. It is a yes, in the courier's reading of a wave. I will be very surprised, I promise, and very early.")),
                    Answer("lookout", false, Say("pell", "Think about it. No pressure. The step will be there. It is always there. It is the one thing that always is."))),
                Emote("pell", "wave"),
                Say("pell", "There. I said it aloud and nothing fell on me. Not even a parcel. P.S. Please do not think badly of me for the postcards. P.P.S. The one with the pelican on it is lovely.")),
            Play(
                "pell_bond4",
                "pell",
                Say("pell", "Twenty-two years. Ostry, Hallam and Brink, a hundred and ten streets, and I knew the dogs of every one. I knew who was behind on rent and who was behind on love, and I never said which."),
                Say("pell", "Then came the tubes. Brass pipes under the cobbles, a clerk with a ledger, and a ceremony with a ribbon. The clerk asked for my satchel. Politely. As if it were a hat."),
                Face("pell", "away"),
                Say("pell", "I told him no. It was mine, I'd bought it with my first wage, and I'd had it rained on for six winters. He said the post would be faster. It was. Nobody has written a longer letter since, and nobody has been handed one, either."),
                Say("pell", "My last day I walked all three cities by hand, every house, in a single day. People were kind. They said thank you. Then they closed the door. Not one stood on the step to watch me go."),
                Say("pell", "I slept in the sorting hall. And in the dead-letter bin, on the last night, I found a postcard. No name, a smudged stamp. It said: the valley is quiet, there is no road, and we would write more if anyone would carry it."),
                Say("pell", "It was not mine to read. I read it three times. And then I walked here, a satchel and a stolen idea. It is the best crime I ever committed. I have never told a living soul."),
                Ask(
                    Answer("heart", true, Say("pell", "It does, here. A letter still arrives in a person's hand. Warm from the walk, a bit creased, with a crumb of my lunch on it. I would not trade that for any tube."), Spark("pell", "heart")),
                    Answer("lookout", false, Say("pell", "Do I miss the old route? Every morning. And then I come round the corner by your fence, and somebody waves, and I find I have a route after all."))),
                Pause(1.0f),
                Say("pell", "Whoever wrote that postcard, I hope they know it worked. P.S. Please don't tell the post office. I'm told it's a very serious offense.")),
            Play(
                "pell_bond5",
                "pell",
                Walk("pell", 2, 0),
                Say("pell", "There was a note on my step this morning. One line. I shall not say what it said. I shall say I read it eleven times, and my breath did the thing it does, and then I sat down on the step."),
                Say("pell", "I have been running the last block of every route for twenty-two years, so nobody would see how tired I was. Today I walked it. I let them see me coming. Do you know, three people waved."),
                Pause(1.0f),
                Say("pell", "I put my name on my own door. A little brass plate. Pell, courier. Received here. I am rather proud of the plate and rather embarrassed by how often I check it."),
                Say("pell", "And I asked every door in the valley for its birthday. I wrote them in a book. I shall remember every one of them, and at the right time, with a parcel. Yours I have. I asked quietly."),
                Say("pell", "I also wrote you something. The first letter I have ever written, in my own hand, to a person. It is for you. Not posted. Delivered by me, on foot."),
                Ask(
                    Answer("heart", true, Say("pell", "It is a little creased. I carried it next to my chest the whole route. There is a crumb of apricot turnover in the fold. I could not help it. I never can."), Spark("pell", "heart")),
                    Answer("dance", true, Say("pell", "You are dancing with it! In the road! Mind the creases. Oh, never mind the creases. Dance on.")),
                    Answer("wave", false, Say("pell", "No need to say a word. Read it later, with a cup. It is rather long. I could not stop at one page."))),
                Say("pell", "My pledge, then. As long as there is a valley, no letter goes undelivered, and nobody is left without one. If no one writes to you, I will. P.S. I mean this postscript. It is the first one I truly meant.")),
            Play(
                "pell_letter",
                "pell",
                Say("pell", "Stone for the bed, fiber for the cord and the ink pad, and a great deal of swearing for the lever. It is a letter press. My first. I have been staring at it for an hour like it might hatch."),
                Say("pell", "Watch. Ink, paper, lever, pull. A whole page, the same on every copy. Twenty years of handwriting, and a machine does it in a breath."),
                Say("pell", "The first thing it prints, I decided, is an invitation. To a fisher I have never met, who is meant to know the water better than the water does. Dear Fisher, wherever there is a river. Supper is on us."),
                Result(),
                Emote("you", "wave"),
                Say("pell", "There. Posted. I will carry it myself to the bridge. Though I notice the heading says PEL. One letter short. Take no notice. The fisher will assume I'm abbreviating."),
                Say("pell", "I used to be the machine that moved words about. Now I get to make them too. P.S. I have already ruined four sheets. They are drying. They are very good coasters.")),
            Play(
                "pell_cottage",
                "pell",
                Say("pell", "Five blackberries, pressed and boiled with a pinch of salt, and look: ink. Purple, a little sticky, quite legal. I wrote my own address with it this morning. Number one, the Valley."),
                Say("pell", "In the cities I lived in the sorting-hall dormitory. A cot, a hook, a number. I have never in my life had a door with my name on it that wasn't a delivery."),
                Pause(1.2f),
                Say("pell", "A cottage. I have it all arranged. Satchel on its own peg. Boots drying by the grate. A slot in the door, so that anything which arrives, arrives for me, on my own mat."),
                Result(),
                Say("pell", "Don't be alarmed if you hear me standing inside the door at dawn. I shall be listening for the post. It is a very silly thing to do, and I intend to do it every day.")),
            Play(
                "pell_house",
                "pell",
                Say("pell", "Four cherries, mashed and mixed in with the paint, and the front door is the red of a pillar box. Nobody will mistake it. A door that red says: here, deliver here."),
                Say("pell", "A house, now. Two rooms, a shelf for the ledger, a window onto the lane so that I can see who is coming before they see me. I have always wanted to be the one who is arrived at."),
                Say("pell", "I finally own a chair that doesn't belong to a post office. I sat in it for an hour last night. I kept standing up to check if I had anywhere to be. I did not. It was wonderful and ghastly."),
                Result(),
                Emote("you", "laugh"),
                Say("pell", "Do come in when it's done. The kettle will be on. The door will be red. If I'm not in, the key's under the pot, and the pot is under the key. A little courier joke. Never mind.")),
            Play(
                "pell_villa",
                "pell",
                Say("pell", "Two coffee cups, still steaming, and I brought them here at a run. One for me. One for whoever comes first. I like to think it will always be somebody."),
                Say("pell", "A villa, with a window at the front and a counter beneath it. A brass bell on the ledge. Post accepted here, parcels weighed, and a chair for anyone who wants to wait."),
                Result(),
                Say("pell", "I thought I'd be a visitor in this valley. A man passing through with a satchel, bound for the next road. Nobody said I could stop. Nobody had to. I just never left."),
                Say("pell", "Twenty-two years I carried other people's homes about. This is the first one I have put down. Mind the bell. It is a good bell. It rings for everyone, including the courier."),
                Emote("you", "wave")),
        ];
}
