namespace Markwardt.TownSim;

/// <summary>The letters villagers write with the turn of the seasons, in their own voices and from what the valley has done.</summary>
internal sealed partial class Catalog
{
    private LetterInfo Mail(string from, string season, int day, string text, string gift = "", string needs = "")
        => new() { Id = $"{from}_{season.ToLowerInvariant()}", From = from, Season = Enum.Parse<Season>(season), Day = day, Needs = Words(needs), Text = text, Gift = gift.Length == 0 ? null : gift };

    private List<LetterInfo> SeasonLetters()
        =>
        [
            Mail("marigold", "Spring", 2, "The soil let go of its frost this morning, and I stood in it with my boots off like a fool. Year {year} begins. Come and see the first bed. It is unreasonably green.", "turnip_seeds"),
            Mail("hazel", "Spring", 3, "The hens have begun to lay again, and the one with the bad temper laid on my hat. I am calling it a blessing. Come for eggs, and do not bring a hat.", "egg"),
            Mail("rowan", "Spring", 5, "I have planed every board in the shop twice, out of pure hope. The smell of new wood is the smell of nothing having gone wrong yet. Come by when you can."),
            Mail("elowen", "Spring", 6, "The first green shoots are up by the old stones, and I wrote their names in the book in my best hand. They are very small. They are very proud."),
            Mail("linden", "Spring", 8, "The hive woke up on the sixth and has not stopped talking since. A very warm, very busy noise. I am saving you a comb, in case you wish to hear it too.", "honey"),
            Mail("fenna", "Spring", 11, "The reeds are green at the root and brown at the top, like a very tired person with a very fresh idea. I have a tea made of the green, for you. It tastes of morning."),
            Mail("ione", "Spring", 12, "The sky is clearer than it has been all winter. I counted two hundred stars before I fell asleep, and I think I lost count at the shy ones. Look up tonight."),
            Mail("lark", "Spring", 15, "I have written a song about the blossoms, and I have forgotten the third verse. If you remember it, tell me. If you do not, tell me anyway, and I will make one up."),
            Mail("tamsin", "Spring", 18, "A letter! In my own hand! Nothing has exploded this week. I thought you would like to know. Please do not mention this to the roof."),
            Mail("pell", "Spring", 20, "Seven hundred letters so far this year, and not one lost. A few were delayed by a goat. You are in the good half of the satchel."),
            Mail("juniper", "Spring", 22, "The first greens are in the stew, and it tastes like the end of a long argument. Come and have a bowl while it is still shy about itself.", "berry_tart"),
            Mail("cassius", "Spring", 25, "A fine spring, and I have a very long footnote about it. The short version is: the dirt is warm and the people are kind. I am told that is the whole story."),
            Mail("varga", "Summer", 2, "The glass is behaving in the heat, which is to say it is being very difficult in a very useful way. I made a small bottle for you. It has no use. It is the best thing I have blown."),
            Mail("finn", "Summer", 4, "The pond is warm, the fish are slow, and the line is out. I am thinking about nothing, and doing it very well. Come and think about nothing beside me.", "bait"),
            Mail("teasel", "Summer", 7, "The summer cloth is on the line, and the whole plaza smells of lavender and a faint panic. I have made a hat for you. I mean to be modest about it. I am not."),
            Mail("dace", "Summer", 9, "The tide is a clock with a very bad memory. I rowed out at dawn and came back at noon, and the clock and I are still not speaking. Come and fish. It is better than apologizing."),
            Mail("odile", "Summer", 12, "A brew went wrong in a very interesting direction. It is now purple, it is now warm, and it hums. I am not going to drink it. I am going to name it, and watch."),
            Mail("samira", "Summer", 13, "The market is at its loudest, and I have never been so happy to be shouted at. Eleven strangers have asked me what a barrel of salt is for. It is a good sign."),
            Mail("mags", "Summer", 16, "Barrels all tarred, and I am out on the dock looking at the water as if it owes me money. It does. It has always owed me money. Come and look at it with me."),
            Mail("tobias", "Summer", 21, "The summer's wounds are small ones: blisters, bee stings, a very bruised pride. I have a salve for each. Keep one on you. It is a gift, and it is also a warning.", "propolis_salve"),
            Mail("isolde", "Summer", 23, "A song, a ship, a sunrise. I have all three, and a very large rum I am not drinking. Come to the dock. We will sing the sun down, and I will lie about the second verse."),
            Mail("wren", "Summer", 26, "Ash has a new trick. It involves a bucket, a stick, and a lot of faith. I will show you. It is the best thing that has happened to me this week, and it happened twice."),
            Mail("orrin", "Fall", 2, "The mine is quieter in fall, and I like it that way. The rock is cool, the lamp is steady, and I found a stone that looks like your face. A little. Come and see."),
            Mail("bram", "Fall", 5, "Forge is lit. Coals are dry. The year is long, and the iron is longer. That is all I have to say. It is, for me, a very long letter.", "iron_bar"),
            Mail("sable", "Fall", 8, "Watch is quiet. The leaves are loud. Everyone on the road has a story, and half of them are true. I walk the line at dusk. Walk it with me, if you like."),
            Mail("ansel", "Fall", 11, "I have measured the valley twice and the valley has not agreed with itself. I have decided to take that as a compliment. A sketch for you, enclosed in the mind."),
            Mail("ottoline", "Fall", 13, "A good season for hides, and a bad one for prices. I sold a coat to a man who then sold it back to me, with a story. It was a better coat on the second sale."),
            Mail("brindle", "Fall", 16, "The bog is full of colour, and the myrtle is at its best. I made a tea from last year's. It is bitter. It is also, I am told, medicine. I am told a lot of things."),
            Mail("rue", "Fall", 19, "I fired a bowl in the first frost, and it came out the colour of the sky at five in the evening. I am not selling it. I am telling you about it, which is better."),
            Mail("yarrow", "Fall", 22, "The bathhouse is warm, the leaves are drifting in by the door, and nobody has complained about either. Come and soak. Bring your thoughts. Leave them at the step."),
            Mail("halvard", "Fall", 25, "The lamp tower is oiled, and the wick is trimmed, and the nights are getting longer in a pleasant, insistent sort of way. I will keep the light on for you. I always do.", "lamp_oil"),
            Mail("hilde", "Winter", 2, "Broth on the hob, blankets on the line, and a child with a cough who is very proud of it. The first snow is due. I will bring soup to the plaza, if you will carry the pot.", "mushroom_soup"),
            Mail("ivar", "Winter", 5, "The ice is a hand thick, and I cut a hole in it and sat and listened. Nothing bit. Nothing needed to. It is the best winter I have had, and it has barely begun."),
            Mail("brisa", "Winter", 9, "The pass is white, the traps are full, and a fox sat on my doorstep and looked at me as if I owed it an apology. I gave it one. It left, and I am still a little ashamed."),
            Mail("soot", "Winter", 12, "The furnace does not know it is winter. It burns the same, and the room is warm, and I have started to talk to it. It does not answer. It is the best listener I know."),
            Mail("pyra", "Winter", 15, "A fire in the kiln, a fire in the stove, and a fire in a small bowl on the table. Do not worry. It is a very polite fire. Come and sit, and be warm, and say nothing."),
            Mail("juniper", "Winter", 7, "The stew has been on since Tuesday, and it has opinions now. A little thyme, a little doubt, a great deal of patience. Come in out of the white and let it tell you about itself.", "spiced_cider"),
            Mail("cassius", "Winter", 17, "Snowed in with the books, and I have read the same page eleven times for the pleasure of it. A very small amount of progress, and a very large amount of tea. Write, if the road allows."),
            Mail("odile", "Winter", 24, "A frost brew, bottled, labelled, and put on the sill to hum. If it is still humming in spring, I have made a friend. If it is not, I have made a very pretty puddle."),
            Mail("lark", "Winter", 20, "The third verse came to me in the night, in a dream, in your handwriting. I have written it down, and it is perfect. Come and hear it. I will hum the first two, and you will sing the last.", needs: "year:2"),
            Mail("marigold", "Winter", 22, "Another year in the ground. I have counted what came out of it, and I would like you to know it is more than I hoped, and less than I will brag about. Come in out of the snow.", "honey", "year:2"),
        ];
}
