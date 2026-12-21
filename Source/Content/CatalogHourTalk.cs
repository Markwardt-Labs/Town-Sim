namespace Markwardt.TownSim;

/// <summary>What each neighbor says only at one hour of the day, in their own voice: the first light, the noon lull, the long afternoon, the red dusk and the night.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<HourLine> HourLines { get; }

    private List<HourLine> HourTalk()
        =>
        [
            new("rowan", HourWindow.Dawn, "Up with the saws, are we? The first shavings of the day smell best. A pun is in there somewhere, I am saving it for noon."),
            new("rowan", HourWindow.Midday, "Noon, and the shadow of my plane has gone short. A short shadow, a long break. That is the sort of joinery I like."),
            new("rowan", HourWindow.LateAfternoon, "A good afternoon is all glue and patience. Hold it tight, count to a hundred, and think of nothing."),
            new("rowan", HourWindow.Dusk, "Last light. I put the pencil behind my ear and then spend an hour looking for it. That is how I know the day is done."),
            new("rowan", HourWindow.Night, "Still up? A board left out overnight warps, and so does a carpenter. Mind you get to bed."),

            new("marigold", HourWindow.Dawn, "Morning! I said hello to every row on the way here, and the beets were the only ones who did not answer. Shy before breakfast."),
            new("marigold", HourWindow.Midday, "Noon sun is the best fertilizer there is and I will not hear otherwise. Have you seen the squash? They are sunbathing."),
            new("marigold", HourWindow.LateAfternoon, "The afternoon is when the rows start to gossip. Listen. That is the sound of a good harvest being planned."),
            new("marigold", HourWindow.Dusk, "Dusk is when I say goodnight to everything. It takes a while. The carrots always want one more."),
            new("marigold", HourWindow.Night, "Stars are just seeds the sky forgot to plant. Do not tell Ione I said so."),

            new("bram", HourWindow.Dawn, "The forge is lit before the sun. Iron does not care when you are ready. Mind the sparks."),
            new("bram", HourWindow.Midday, "Noon. The forge and the sun are arguing about which of them is hotter. I am not going to referee."),
            new("bram", HourWindow.Dusk, "Banking the coals now. A fire put to bed properly wakes up in a good mood. Same as people, I suppose."),
            new("bram", HourWindow.Night, "Cannot sleep. Working on a line. It does not rhyme yet. Never mind what it is about."),

            new("sable", HourWindow.Dawn, "First light is the best watch. The valley is quiet and nothing can hide in the open."),
            new("sable", HourWindow.Midday, "Noon is when everyone relaxes. That is exactly when I walk the wall again."),
            new("sable", HourWindow.Dusk, "Dusk. I check the gates, and then I check them again. Nothing wrong with that."),
            new("sable", HourWindow.Night, "Night rounds. If I am quiet, I am working. If you are loud, you are in my way. I mean that kindly."),

            new("finn", HourWindow.Dawn, "Hm hm. First light and the water is like glass. The fish do not know it is morning yet, and I do not intend to tell them."),
            new("finn", HourWindow.Midday, "At noon the fish go down deep and so do my hopes. Hm. But a nap and a line are much the same thing."),
            new("finn", HourWindow.LateAfternoon, "The light is getting long and golden. Everything bites in golden light. Even the old boot, hm hm."),
            new("finn", HourWindow.Dusk, "The dusk bite! Everything comes to the surface at dusk, fish, bugs and old regrets. Hm hm."),
            new("finn", HourWindow.Night, "Night fishing is mostly sitting. I am excellent at it. The fish are not excellent at anything, thankfully."),

            new("elowen", HourWindow.Dawn, "The dew is still on the leaves. Pick yarrow now and it keeps its gold. After the sun gets to it, it forgets."),
            new("elowen", HourWindow.Midday, "Noon wilts what dawn woke. I have a shade for the sorrel and a rule for myself: no weeding between eleven and two."),
            new("elowen", HourWindow.Dusk, "Evening primrose opens at dusk. I only ever find out about it when I am late for it."),
            new("elowen", HourWindow.Night, "Some plants only show themselves after dark. They are the ones I trust most. They have nothing to prove."),

            new("juniper", HourWindow.Dawn, "The bread went in before the sun was up, dear. Come and smell it. That is payment enough."),
            new("juniper", HourWindow.Midday, "Lunch rush! Everyone wants soup and no one wants to wait. Sit. I will find you a bowl."),
            new("juniper", HourWindow.LateAfternoon, "The calm before supper. I count the spoons, and then I count them again, and then I sample the stew."),
            new("juniper", HourWindow.Dusk, "Doors open, lamps lit, supper on. This is the hour I was born for. Come in!"),
            new("juniper", HourWindow.Night, "Last orders have been last orders for an hour. Nobody listens. I love them for it."),

            new("cassius", HourWindow.Dawn, "The ink is still wet from last night. I write best at the hour when no one is awake to read over my shoulder."),
            new("cassius", HourWindow.Midday, "Noon light is flat, and flat light makes for honest handwriting. Do not tell me you cannot see the serifs."),
            new("cassius", HourWindow.Dusk, "A scholar's dusk is a short thing. One reads until the page turns blue, and then, regretfully, one lights a lamp."),
            new("cassius", HourWindow.Night, "Midnight oil, dear friend. I am told it is a poor habit. I have yet to be persuaded."),

            new("hazel", HourWindow.Dawn, "Morning! Mrs Crumb has been up since four and I have been up since three. Do not tell her."),
            new("hazel", HourWindow.Midday, "Noon, and the herd is dozing under the oak. If I do not nap too, I will snort at something and wake them."),
            new("hazel", HourWindow.LateAfternoon, "Afternoon milking soon. They line up on their own. I have never once had to ask. Best coworkers I have."),
            new("hazel", HourWindow.Dusk, "Dusk is bedtime for the hens and a performance for me. Every night they argue about the roost."),
            new("hazel", HourWindow.Night, "Hush. The barn is quiet, and so am I. A quiet barn is the best sound there is."),

            new("tamsin", HourWindow.Dawn, "Up already?! I never went to bed. I had a thing about a gear. It is fine. It is all fine."),
            new("tamsin", HourWindow.Midday, "It is noon? Oh. I missed breakfast again. Do you have anything round and edible on you?"),
            new("tamsin", HourWindow.Dusk, "The light at dusk is so good for soldering you would not believe it. It is also good for singed eyebrows."),
            new("tamsin", HourWindow.Night, "Shh, listen! It is humming. Almost the right pitch. Another hour and I will have it."),

            new("wren", HourWindow.Dawn, "The dogs were up before me, which is fair. They have the better reason: breakfast."),
            new("wren", HourWindow.Midday, "Noon. Nap time for everything with fur. I am joining them. Pockets full of treats are surprisingly comfortable."),
            new("wren", HourWindow.LateAfternoon, "Third walk of the day. They think it is the first. I have never had the heart to correct them."),
            new("wren", HourWindow.Dusk, "Walks are done. Everyone is tired and everyone is happy. That is a good dusk."),
            new("wren", HourWindow.Night, "Quiet in the kennel. Sixteen paws twitching in sleep, chasing something. I hope they catch it."),

            new("orrin", HourWindow.Dawn, "Mountain is cold at this hour. Good for the stone, bad for the knee. Stone wins."),
            new("orrin", HourWindow.Midday, "A stone does not hurry, and neither does a mason at noon. Sit awhile and let the day get ahead of you."),
            new("orrin", HourWindow.LateAfternoon, "The afternoon is when a wall shows its flaws. The light comes in sideways and tells no lies."),
            new("orrin", HourWindow.Dusk, "At dusk the mountain gives back all the heat it took in. You can feel it in the walls. A good time for talk."),
            new("orrin", HourWindow.Night, "Dark is just the mountain with its eyes shut. Nothing wrong with a mountain asleep."),

            new("samira", HourWindow.Dawn, "Dawn is the best hour on the road. The camels are mean before breakfast, but every scoundrel is still asleep."),
            new("samira", HourWindow.Midday, "Noon is for shade and haggling. One cannot manage both while squinting, so I keep a hat."),
            new("samira", HourWindow.LateAfternoon, "The afternoon caravan hour. I still hear the bells, even with no caravan. Habit, or longing."),
            new("samira", HourWindow.Dusk, "On the road we counted heads at dusk, to see who was still with us. Old habit. Everyone present, I see."),
            new("samira", HourWindow.Night, "A cold night and a good ledger. I miss the dunes, but never the sand in the ink."),

            new("ione", HourWindow.Dawn, "You are up early. I am up late. We meet in the middle, at a bad hour for both of us."),
            new("ione", HourWindow.Midday, "Noon is my dawn. I do not make conversation before the second cup. Ask me again at one."),
            new("ione", HourWindow.Dusk, "The first star is out. An old friend, and a show-off. It always arrives first."),
            new("ione", HourWindow.Night, "Now the neighbors are all out. Mars is in a mood, Jupiter is humming, and the moon is on her usual form."),

            new("lark", HourWindow.Dawn, "Morning! I have a rhyme for the sunrise and none for the hour. Both are early."),
            new("lark", HourWindow.Midday, "Noon is too bright for ballads. It is a march sort of hour. Hear me hum it?"),
            new("lark", HourWindow.LateAfternoon, "The afternoon lull is when a tune sneaks up on me. I have been humming it for an hour and cannot place it."),
            new("lark", HourWindow.Dusk, "Sunset is the chorus of the day, and everyone is flat but the sky."),
            new("lark", HourWindow.Night, "A song at night is a different animal. It does not want an audience. It wants one friend."),

            new("odile", HourWindow.Dawn, "Morning! The overnight mix has either settled or exploded. I am delighted either way. Stand back, perhaps."),
            new("odile", HourWindow.Midday, "It is noon and the pot has not boiled. I have watched it for six minutes. It knows I am watching."),
            new("odile", HourWindow.Dusk, "The light turns the vials amber at dusk. I swear the copper salts like it. Yes, I have eyebrows. Mostly."),
            new("odile", HourWindow.Night, "Best results come after dark. Fewer interruptions, and the flammable ones are more fun."),

            new("teasel", HourWindow.Dawn, "Oh! Good morning. Forgive the pins. I measure the day's first customers by the light, and you are early."),
            new("teasel", HourWindow.Midday, "Noon light is unkind to a hem and kind to a collar. I work on collars until two."),
            new("teasel", HourWindow.Dusk, "A good thread at dusk. The cloth turns a color it has not been all day. I apologize to it, and then I cut."),
            new("teasel", HourWindow.Night, "A last stitch by lamplight. I hum, the needle goes. The cloth does not mind the hour, and neither do I."),

            new("halvard", HourWindow.Dawn, "Light is out. Sun is up. Good enough."),
            new("halvard", HourWindow.Midday, "Noon. Tide is turning. Always is, about now."),
            new("halvard", HourWindow.Dusk, "Lamp is lit soon. Ships ought to see it before they need it."),
            new("halvard", HourWindow.Night, "Beam is turning. Someone out there is watching it. They will never know me."),

            new("yarrow", HourWindow.Dawn, "The water is warmest before the first soak. I like to be the first to tell it good morning."),
            new("yarrow", HourWindow.Midday, "A noon soak is the best kind. Sun on the steam, and nobody in a hurry. Lovely, lovely."),
            new("yarrow", HourWindow.LateAfternoon, "The towels are always dry by four. Folding them is the most peaceful hour of the day."),
            new("yarrow", HourWindow.Dusk, "Dusk is when the bath gets crowded. Everyone wants to wash the day off. I fold the towels faster."),
            new("yarrow", HourWindow.Night, "A late soak, a long sit. Most troubles are gone by the time the water goes cold."),

            new("pell", HourWindow.Dawn, "First post out! I run the whole route before breakfast. Somebody has to be early so everyone else can be on time."),
            new("pell", HourWindow.Midday, "Noon! Lunch in one hand, letters in the other. There is a postscript to everything, you know."),
            new("pell", HourWindow.LateAfternoon, "Afternoon round! Everyone is at home or ought to be. P.S. the dog on the lane has opinions about me."),
            new("pell", HourWindow.Dusk, "Last round of the day. Everyone is home, which means everyone is findable. P.S. you have a card."),
            new("pell", HourWindow.Night, "Not on duty. Not on duty. But your window is lit, so, one last thing. P.S. that was nothing."),

            new("soot", HourWindow.Dawn, "The ground is quiet at dawn. I sleep on the floor to hear it. I heard it. Nothing to report."),
            new("soot", HourWindow.Midday, "Noon. The vents breathe loudest now. Do not tread on the one by the gate. It is named for my brother-in-law."),
            new("soot", HourWindow.Dusk, "Checking the pulse again, twice. Dusk is when the ground changes its mind."),
            new("soot", HourWindow.Night, "Awake. Listening. The ground has opinions after dark."),

            new("varga", HourWindow.Dawn, "The kiln is still warm from last night. Patience. Everything good was cooled slowly."),
            new("varga", HourWindow.Midday, "Noon heat, kiln heat. I keep them apart. A glaze has no use for two masters."),
            new("varga", HourWindow.Dusk, "At dusk we let the fire fall. Cooling is the part nobody sees, and the part that matters."),
            new("varga", HourWindow.Night, "Slow night, slow fire. The pots are tempering. I sit and watch. That is the work."),

            new("pyra", HourWindow.Dawn, "Up at dawn, tending the first fire. Come, sit. You look cold, and you look thin. Both are errors."),
            new("pyra", HourWindow.Midday, "Noon is for banking, not blazing. A midday fire wants a gentle hand and a soft word."),
            new("pyra", HourWindow.Dusk, "Dusk is when a fire is the best company. Pull up a stool, dear. Warm your hands first, then talk."),
            new("pyra", HourWindow.Night, "The coals talk at night, if you listen. This one is saying you should go to bed."),

            new("mags", HourWindow.Dawn, "Dawn. Ledger open. That is eleven buttons accounted for, and one that is not. I have my suspicions."),
            new("mags", HourWindow.Midday, "Noon tally: thirty-one coins in, thirty-one out. A perfect morning. I have not smiled yet but I am thinking about it."),
            new("mags", HourWindow.Dusk, "Dusk accounts. Count twice, sign once. You are in the book, by the way. Third column. A good column."),
            new("mags", HourWindow.Night, "Last count of the day. Twelve candles, ten left. Someone is burning the other two. Not you, I hope."),

            new("tobias", HourWindow.Dawn, "Morning rounds. Good color, good posture. You may be the first patient I have had the pleasure of losing."),
            new("tobias", HourWindow.Midday, "A good lunch is the best medicine I know. I prescribed it to forty sailors, and only one took it."),
            new("tobias", HourWindow.Dusk, "Evening. If anything hurts, say so now. Everything hurts worse at night. It is a known fact."),
            new("tobias", HourWindow.Night, "Quiet night, quiet surgery. I prefer them both. Go to bed, and drink some water first."),

            new("isolde", HourWindow.Dawn, "Dawn! The sun rises on my cue, you know. Behold: a dull sky and a sleepy privateer."),
            new("isolde", HourWindow.Midday, "Noon! The hour when no self-respecting pirate does a single thing. I am respecting myself thoroughly."),
            new("isolde", HourWindow.Dusk, "Sunset, the only honest light! It flatters everyone and lies to no one."),
            new("isolde", HourWindow.Night, "Night! My hour. The lamps are lit and the crowd is waiting. Well. It is only you. I shall perform for one."),

            new("brisa", HourWindow.Dawn, "First light. Traps first, tea second. The animals know it, and so do I."),
            new("brisa", HourWindow.Midday, "Noon is a bad hour for hunting and a good one for mending. I mend."),
            new("brisa", HourWindow.Dusk, "At dusk the animals come out. So do I. We have an arrangement."),
            new("brisa", HourWindow.Night, "Cold night. Fire is lit. Keep it that way. A dead fire is a lazy one."),

            new("ivar", HourWindow.Dawn, "Good morning. The ice agrees. It said so, in its way, about an hour ago."),
            new("ivar", HourWindow.Midday, "Noon. The ice is thinner here. I did not say so earlier because you had not asked yet."),
            new("ivar", HourWindow.Dusk, "Dusk. I had a thought about it at noon. It still holds."),
            new("ivar", HourWindow.Night, "Night. Quiet. I like it. I hope you do too. I will find out tomorrow."),

            new("hilde", HourWindow.Dawn, "Up! Good. Three layers, I hope? Two is a gamble. One is a funeral."),
            new("hilde", HourWindow.Midday, "Noon broth. No, you are not too busy for it. Sit. The soup will not drink itself."),
            new("hilde", HourWindow.Dusk, "The cold comes down with the dusk. Another scarf. Do not argue, I have a dozen."),
            new("hilde", HourWindow.Night, "Out this late? Tell me you have your socks. Good. Now tell me why you are not in bed."),

            new("brindle", HourWindow.Dawn, "Dawn is when the bitter leaves are at their best. I have tasted twelve. I have opinions."),
            new("brindle", HourWindow.Midday, "At noon sweet things wilt and bitter things stand firm. I have always preferred the second."),
            new("brindle", HourWindow.Dusk, "Dusk is a good time to taste the day. Mine tasted of mint and mild regret."),
            new("brindle", HourWindow.Night, "Night blooms are a different matter. The honest ones taste like the dark. Do not eat the others."),

            new("fenna", HourWindow.Dawn, "The kettle is on. It has been on since before the light. Sit down. Then tell me."),
            new("fenna", HourWindow.Midday, "A noon cup is the one that counts. The morning ones are for waking and the evening ones for sleeping."),
            new("fenna", HourWindow.Dusk, "Dusk, and the bog starts to sing. Sit and listen. Whatever it is, it will keep until the tea is done."),
            new("fenna", HourWindow.Night, "Up late? I know. I sleep little myself, and tea helps neither of us. Sit anyway."),

            new("ottoline", HourWindow.Dawn, "Dawn price, dawn rate. The earliest customer pays the fairest. Do not ask me why. It is weather."),
            new("ottoline", HourWindow.Midday, "Noon is when the hides come out and the prices go up. I did not make the rule. I wrote it down."),
            new("ottoline", HourWindow.Dusk, "Dusk: the lamp is lit, the ledger is closed. One coin over the going rate, noted as weather."),
            new("ottoline", HourWindow.Night, "A hide traded at night is worth the same. The lamp is dearer. I have adjusted the bill."),

            new("ansel", HourWindow.Dawn, "Dawn bearing: east by a hair. The light is the only honest surveyor, and it comes free."),
            new("ansel", HourWindow.Midday, "Noon is when shadows give nothing away. A bad hour to draw, a good one to measure."),
            new("ansel", HourWindow.LateAfternoon, "The shadows are lengthening, which is when a slope tells the truth about its contours. Eleven drawings, never the same."),
            new("ansel", HourWindow.Dusk, "Long shadows. A good hour for contours. I have drawn this slope eleven times, and it is never the same."),
            new("ansel", HourWindow.Night, "At night the map is whatever I have not yet put on it. Blank paper, and the stars for a compass."),

            new("linden", HourWindow.Dawn, "The hive is awake before I am. The queen is in a mood. Nobody has dared ask about what."),
            new("linden", HourWindow.Midday, "Noon is peak traffic. A worker has been seen with pollen she cannot account for. I am investigating."),
            new("linden", HourWindow.Dusk, "The bees come home at dusk, all at once, like a village at a wedding. I take notes."),
            new("linden", HourWindow.Night, "The hive is quiet. The queen has retired. I sit with my ear to the box and take the minutes."),

            new("dace", HourWindow.Dawn, "First crossing. Mist on the river. Nobody aboard but me and the oar. That is the best crossing."),
            new("dace", HourWindow.Midday, "Noon crossing. Thirty strokes over and thirty back. The river is in no hurry, and neither am I."),
            new("dace", HourWindow.Dusk, "Last crossings at dusk. The water goes the color of tea. I count the strokes, and I count the passengers."),
            new("dace", HourWindow.Night, "No crossings after dark. I have rowed it anyway, the odd time. The river forgave me."),

            new("rue", HourWindow.Dawn, "The kiln is cold and the clay is warm. Come, put your hands in it. There. Now you are awake."),
            new("rue", HourWindow.Midday, "At noon the wheel hums best. Thumb inside, thumb outside. Everything good begins as a lump."),
            new("rue", HourWindow.Dusk, "I leave a thumbprint inside every pot. At dusk I count them. It is a good sum to arrive at."),
            new("rue", HourWindow.Night, "The kiln is cooling. It ticks. I count the ticks and fall asleep before I reach the end."),
            .. TownHours(),
        ];
}
