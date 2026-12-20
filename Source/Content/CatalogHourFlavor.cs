namespace Markwardt.TownSim;

/// <summary>Letters and small talk about how the neighbors keep their hours, with the pages, bottled notes, remarks and wishes that come with the time of day.</summary>
internal sealed partial class Catalog
{
    private List<RumorInfo> HourRumors()
        =>
        [
            new() { Id = "hours_hazel_dawn", From = "Hazel", Resident = "hazel", Gift = "bread", Text = "I am up before the sun every day. The first thing in the barn is the quiet, and by the time the sun clears the oak the whole ranch is shouting for breakfast. Come early one morning and hear it, and I will put breakfast aside." },
            new() { Id = "hours_juniper_bread", From = "Juniper", Resident = "juniper", Gift = "bread", Text = "The bread goes in before the sun is up. I am at the oven by half past five, and the first loaf is out before most of the valley has found its boots. There is always one on the wall for whoever turns up early." },
            new() { Id = "hours_ione_noon", From = "Ione", Resident = "ione", Text = "I am asleep until noon, and I am not sorry. If you need me before then, throw a pebble at the window, and I will pretend not to hear. After dark I am the most useful person in the valley, and the best company." },
            new() { Id = "hours_halvard_beam", From = "Halvard", Resident = "halvard", Alongside = "ione", Text = "I light the lamp at dusk and trim it at midnight. I am awake when the beam comes round the fifth time. Ione has taken to keeping me company on the gallery. She says she is counting stars. I think she is counting me." },
            new() { Id = "hours_finn_bite", From = "Finn", Resident = "finn", Gift = "mint_tea", Text = "Hm hm. The best hour at the pond is the one before the sun comes up. The second best is the dusk. Nothing in between has ever been worth the bait, and I have the evidence in a very small bucket." },
            new() { Id = "hours_dace_mist", From = "Dace", Resident = "dace", Text = "The first crossing is at first light, in the mist, with nobody aboard. I count it the best of the day. Be at the landing before the sun and I will take you over for nothing, and not say a word the whole way." },
            new() { Id = "hours_wren_walks", From = "Wren", Resident = "wren", Season = Season.Spring, Text = "The dogs have three walks: dawn, the long afternoon, and a slow one at dusk. There are treats on the plaza bench at the afternoon one. They are for anyone who stops to say hello, and a dog who gets there first." },
            new() { Id = "hours_soot_floor", From = "Soot", Resident = "soot", Text = "The ground is loudest at night, and I sleep on the floor to hear it. If you hear a thump after nine, it is only the vent. Do not tell anyone. They get nervous, and then they want to talk about it." },
            new() { Id = "hours_cassius_lamp", From = "Cassius", Resident = "cassius", Text = "I write best between ten and midnight, when the house is quiet and the ink does not dry too fast. I leave the lamp in the window. If it is lit, do knock. If it is out, knock louder, and bring tea." },
            new() { Id = "hours_pell_round", From = "Pell", Resident = "pell", Gift = "green_tea", Text = "My round starts before six and ends at dusk. I know every address by the smell of its breakfast. P.S. if you want a letter early, be on the doorstep at seven. P.P.S. with tea." },
            new() { Id = "hours_tamsin_late", From = "Tamsin", Resident = "tamsin", Text = "If you see the workshop lamp lit past midnight, yes, it is working, and no, you may not come in until it stops humming. It has an opinion about visitors, and I am afraid it is the same as mine." },
            new() { Id = "hours_marigold_rows", From = "Marigold", Resident = "marigold", Season = Season.Summer, Gift = "carrot", Text = "I talk to the rows at first light and again at dusk. The morning is for hellos, and the evening is for goodnights. Come by at either and I will hand you a carrot, and tell you which row is sulking." },
            new() { Id = "hours_orrin_wall", From = "Orrin", Resident = "orrin", Weather = Weather.Sunny, Text = "At dusk the mountain gives back the day's heat. I sit on the south wall and let it warm my back. If you ever have anything to say that matters, that is the hour. The stone is a very good listener, and so, I am told, am I." },
            new() { Id = "hours_isolde_court", From = "Isolde", Resident = "isolde", Text = "I hold court at the tavern from supper to last orders. Come after nine, when the real stories begin and the ones that make sense have gone home to bed. I will keep you a stool, and a seat in the front row." },
            new() { Id = "hours_sable_walls", From = "Sable", Resident = "sable", Text = "I walk the walls at dawn, the gates at noon and the road at dusk, and the farm at night. If you wish to find me, find a corner with a view. If you wish to surprise me, do not try." },
            new() { Id = "hours_lark_songs", From = "Lark", Resident = "lark", Alongside = "juniper", Text = "Juniper has promised me a song night once the supper plates are cleared. I will lead with a song I wrote on the way here, and forget how it ends. She has promised to remember it for me. Someone always does." },
        ];

    private List<ChatInfo> HourChats()
        =>
        [
            new() { Villager = "juniper", Opening = "The first loaf is out before the sun is up, and there is always one that comes out wrong. That one is mine. It is the best of the batch, and I will not hear otherwise.", Closing = "Come early some morning. The bread does not wait, and neither does the one that came out wrong." },
            new() { Villager = "hazel", Opening = "The cows hold the sunrise up on their backs, and I would not swap it for any other view. It comes up over the oak, one ray at a time, as if it were apologizing for the hour.", Closing = "Come early. Even the hens are quiet for the first ten minutes, and I do not see that every day." },
            new() { Villager = "ione", Opening = "I saw a fine meteor last night. I wrote down the time and forgot to write the date. It is, I believe, the first time that has ever annoyed me.", Closing = "If you are up late, look east. Mars is out, and he is in a mood." },
            new() { Villager = "finn", Opening = "Last night I felt a bite in the dark and struck, and it was my own hat. Hm hm. It was a very good strike. I may keep it.", Closing = "Go at dusk. Everything bites at dusk, even the thoughts, hm hm." },
            new() { Villager = "halvard", Opening = "The beam has turned for two hundred and eighty one nights without a visitor. Tonight, you. I will count it as the best of them.", Closing = "Come at the turn of the night. The gallery is the quietest room there is." },
            new() { Villager = "dace", Opening = "There was mist over the river at five. I nearly took a passenger who turned out to be a heron. It was very polite about it.", Closing = "If you are at the landing before the sun, I will take you across. I will not say a word. It is a gift." },
            new() { Villager = "tamsin", Opening = "I slept on the workbench last night. The bench is fine. My back is making a speech, and it is a long one.", Closing = "If the lamp is lit, I am up. If it is not, I am up in the dark. Either way, knock." },
            new() { Villager = "wren", Opening = "The dogs know the time better than any clock. They are at the door at six, at noon, and at dusk, and not one of them has ever been wrong.", Closing = "Come on the afternoon walk. There are treats, and there will be a dog who steals yours." },
            new() { Villager = "cassius", Opening = "I rewrote the same sentence all night, and by dawn it had become another sentence entirely. I loved it, and I have forgotten it, in that order.", Closing = "The best of the day is the hour before everyone else is up. Do take it, while it is going." },
            new() { Villager = "pyra", Opening = "The coals tell me what hour it is, if I ask them nicely. Quarter to something. They are always very vague about the something.", Closing = "Come by the fire after dark. It talks more once the day has gone quiet." },
        ];

    private List<WeatherLine> HourWeatherLines()
        =>
        [
            new(Weather.Rain, "Rain at dawn is the best excuse there is to stay in bed. Nobody argues with it."),
            new(Weather.Rain, "A wet dusk smells of earth and woodsmoke. It is the best smell there is, and it lasts an hour."),
            new(Weather.Storm, "Storms are worst at night. By morning they are always embarrassed."),
            new(Weather.Storm, "A storm at noon is only a loud afternoon. A storm at midnight is a story."),
            new(Weather.Snow, "Snow muffles the whole valley at dawn. You can hear one bird for a mile."),
            new(Weather.Snow, "A snowy dusk is blue, and every window in the valley is a small yellow promise."),
            new(Weather.Snow, "Snow at night makes its own light. You could read by it, if you were that sort."),
        ];

    private List<string> HourPages()
        =>
        [
            "We have agreed that nobody speaks to the baker before the first loaf is out. It is the only rule we have that everybody follows.",
            "The grandfather clock strikes the hours in the front room and the quarters in somebody's sleep. We have given up trying to tell which is which.",
            "Dusk is the hour the whole camp turns toward the lamps. Nobody calls it. They simply drift, like moths, and have an excuse ready for when they get there.",
            "I rose at four to see the sun come up, and it did not. It came up at six, as it always does. The four o'clock part was entirely mine.",
            "At midnight the road is a different road. It knows your name and your boots, and it has the decency not to say so.",
            "There is a place on the north rise where the whole valley can be seen at once, at the hour when the lamps come on. We call it the lamplight seat. It has no cushion.",
            "The nightjar sings only after the last light is gone. The crickets stop when it begins. Nobody has been able to tell us whether this is courtesy or fear.",
            "Somebody walked through the camp in the small hours in a nightshirt and one boot. We have decided to say nothing, and to leave a second boot by the gate.",
        ];

    private List<BottleInfo> HourBottles()
        =>
        [
            new() { Text = "At dawn the whole ocean looks like it has been wiped clean. I wanted you to know that, in case you were still asleep." },
            new() { Text = "We sighted a lighthouse at the turn of the night and sailed for it all the way to morning. If you are the keeper, thank you. If you are the lamp, thank you more." },
            new() { Text = "I watched a shooting star from the deck last night and wished for a quiet harbor. I am sending the wish in this bottle, in case it is too heavy for the sky.", Gift = "sea_glass" },
            new() { Text = "The ship's clock stopped at noon on the second day, and we have decided that it is noon until further notice. Dinner has been served four times." },
            new() { Text = "Midnight watch. Everything is calm, and the stars are close enough to count. I counted four hundred and then somebody woke me for my breakfast." },
            new() { Text = "At dusk the whole crew goes quiet and watches the horizon go red. Nobody asked us to. We simply cannot help it.", Gift = "shell" },
        ];

    private List<HeldLine> HourHeldLines()
        =>
        [
            new("bug", "A moth is a patient sort. It only comes out when the lamps do, and it asks for nothing but to be near the light."),
            new("bug", "There is an hour at dusk when every wing in the valley is up and about. I stand at the window and let them bump it."),
            new("bug", "A beetle at dawn wears the dew like a coat. They look a good deal more serious than they are."),
            new("fish", "Caught at dawn, or at dusk? They taste different. Do not ask me why. I have only the evidence of my own supper."),
            new("food", "A dish eaten at the right hour is worth three eaten at the wrong one. A bun at dawn. A stew at dusk. Never a salad at midnight."),
            new("bloom", "Some flowers open only at dusk. They are the best sort. They never have to compete with the sun."),
        ];

    private List<string> HourLanternLines()
        =>
        [
            "I wished for the dawn to come a little slower, and for the dusk to stay a little longer.",
            "My wish was for every lamp in the valley to be lit by someone who loves it. I find that is most of them.",
            "I wished that no one would walk home in the dark alone. I carry a lantern for that. It has not yet been refused.",
            "I wished to be awake for one more shooting star. I may not get it. I will watch, anyway.",
        ];
}
