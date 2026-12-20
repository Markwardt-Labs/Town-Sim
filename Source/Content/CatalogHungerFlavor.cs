namespace Markwardt.TownSim;

/// <summary>The letters, small talk, journal pages, bottled notes and passing remarks that have to do with eating well and with what each far place asks of a stomach.</summary>
internal sealed partial class Catalog
{
    private List<RumorInfo> HungerRumors()
        =>
        [
            new() { Id = "ward_heat_pepper", From = "Pyra", Resident = "pyra", Season = Season.Summer, Gift = "pepper", Text = "The wild peppers are up again in the ash. Anyone who walks the Cinder Isles on an empty stomach pays for it twice: the heat drinks the belly dry, and then it starts on the rest. A warm dish in the pack and a ring on the hand, and it is only weather." },
            new() { Id = "ward_heat_mine", From = "Orrin", Resident = "orrin", Bosses = 1, Text = "The rock below the twentieth floor breathes out like a bread oven. The ember ring turns it away whole. A dish against the heat turns it away by degrees, and the better the dish, the more of it. My knee has opinions about the rest." },
            new() { Id = "ward_heat_forge", From = "Bram", Resident = "bram", Season = Season.Fall, Text = "Whoever goes at the titan or the colossus or the drake wants the heat off them first, or the fight is lost before it starts. An ember ring is the plain answer. A dish of warmth is the cheaper one, and I have seen both work." },
            new() { Id = "ward_heat_soot", From = "Soot", Resident = "soot", Island = "cinder", Level = 2, Text = "The ground breathes harder near the vents. Anyone going down there bare will be hungry in minutes, and weak in ten. The island keeps no hospital. It keeps a kettle, and that is not the same thing." },
            new() { Id = "ward_cold_floes", From = "Hilde", Resident = "hilde", Island = "glacier", Level = 1, Text = "The floes take warmth from the belly first. A wool coat does half the work, a hot dish does the other half, and a frost ring does the whole. Nobody walks the ice well fed and unprepared for long." },
            new() { Id = "ward_cold_mine", From = "Orrin", Resident = "orrin", Season = Season.Winter, Text = "Below the thirtieth floor the cold comes up through the boots. The frost ring turns it away. A cold dish, a good one, turns it away in part, and a poor one hardly at all. Pack the good one." },
            new() { Id = "ward_cold_peak", From = "Pell", Resident = "pell", Season = Season.Winter, Weather = Weather.Snow, Text = "The Frostpeak road is mostly kind until the last bend. Past that, the breath of whatever lives up there turns the cold into something with teeth. A cold ward helps. A warm dish is the cheap one. I carry letters, not opinions, but I have seen both." },
            new() { Id = "ward_cold_ivar", From = "Ivar", Resident = "ivar", Island = "glacier", Level = 2, Text = "I thought about the cold for forty winters and the answer is not complicated: eat before you go, and carry something for when the stomach begins to drain. Of everything I know it is the thing most often forgotten." },
            new() { Id = "ward_dark_forty", From = "Orrin", Resident = "orrin", Bosses = 3, Text = "From the fortieth floor down, the dark is not an absence but a weight. It empties the belly twice as fast as the heat does. An abyss ring answers it whole. A dish for the eyes, a strong one, answers it in part. Take both, if you can." },
            new() { Id = "ward_dark_warden", From = "Cassius", Resident = "cassius", Unfelled = "abyss_warden", Text = "The warden of the deep mine strikes with the dark itself, I am told, and the dark respects a ring and, more grudgingly, a good dish. I should like to see the footnote that proves it. I should like even more not to be the one to test it." },
            new() { Id = "ward_dark_lamp", From = "Halvard", Resident = "halvard", Gift = "carrot_flatbread", Text = "The lamp makes the dark ordinary, but only inside its circle. Beyond it, the old keepers ate carrots and glowcaps, and swore by it. I have tried it. I cannot say it works, but I cannot say it does not, and my eyes are not what they were." },
            new() { Id = "ward_dark_winter", From = "Ione", Resident = "ione", Season = Season.Winter, Text = "The longest nights of the year are the best for looking up. Down in the deep floors, the darkness never lifts, and nothing there is for looking at. A dish for the dark and a ring for the rest, that is my entire advice, and it is the first I have given that anyone needed." },
        ];

    private List<ChatInfo> HungerChats()
        =>
        [
            new() { Villager = "juniper", Opening = "A traveler told me today the best meal of his life was a heel of bread on a mountain, and I have been trying to beat it ever since. I do not think I can.", Closing = "Eat before you go anywhere that matters. It is the only advice I have ever been sure of." },
            new() { Villager = "juniper", Opening = "Someone asked me for a dish against the heat and I gave them a dish against the heat. They asked if it would work. I said that is the only question I do not cook for.", Closing = "Take a roll. If you do not eat it, someone will be glad of it later." },
            new() { Villager = "hazel", Opening = "Mrs Crumb has eaten, the Alderman has eaten and the hens have eaten twice. I am the only one who has not, and that is how a farm should run.", Closing = "Eat something before you leave. The fields will wait. They have never once been in a hurry." },
            new() { Villager = "finn", Opening = "The best catch I ever made was a warm breakfast on a cold bank. I did not catch it. Somebody left it. Hm hm.", Closing = "Take the long way round, and take something to eat. The river is slow, and so is hunger." },
            new() { Villager = "elowen", Opening = "I have been steeping something for the cold and something else for the heat and a third I will not name for the dark. They get along in the pantry. It is the nearest thing to peace I own.", Closing = "Mint for the cold, pepper for the heat, carrot for the dark. That is not medicine, it is only manners." },
            new() { Villager = "orrin", Opening = "A young one came up the hill today asking how deep the mine goes. I said, as deep as your stomach lasts. He did not understand, so I fed him.", Closing = "The mountain does not feed anyone, and it does not forgive anyone who forgets. Eat first." },
            new() { Villager = "bram", Opening = "I put a pepper in the forge by accident this morning and the smoke was something else. The whole shop smelled like a good dinner. I have never been so hungry at a bellows.", Closing = "If you go up the mountain, eat. The mountain is hot enough without you adding an empty stomach." },
            new() { Villager = "hilde", Opening = "A woman came in blue from the cold and said she had skipped breakfast to save time. I said, how much time did you save? She said, very little. I said, it shows.", Closing = "Warm hands, warm feet, warm belly. In that order, and I will be checking all three." },
            new() { Villager = "pyra", Opening = "The coals tell me a great deal about who is hungry. When one cools too quickly, someone nearby has skipped a meal. It is a strange thing to be sure of.", Closing = "Sit by the hearth before you go. The belly warms from the outside in, and the hearth is the outside." },
            new() { Villager = "brisa", Opening = "A trapper eats before the trap, not after. The animals know it. They can smell the difference between a hungry hunter and a patient one.", Closing = "Keep a pouch of something in your coat, not your pack. You will not always be able to reach your pack." },
            new() { Villager = "tobias", Opening = "I have treated forty sailors this year for the same complaint: they did not eat. The sea does not prepare them for hunger. It prepares them for everything else.", Closing = "If you feel faint, eat. If you feel faint after eating, see me. That is the entire diagnostic procedure." },
            new() { Villager = "samira", Opening = "In the desert we say a full waterskin and a full stomach are the same prayer in different clothes. I did not make it up. I did, however, make it sound better.", Closing = "Eat what the road gives you and pay for what it does not. That is the whole of trade, and nearly the whole of life." },
        ];

    private List<string> HungerPages()
        =>
        [
            "The second winter was thin. We ate the seed corn and then regretted it, and then replanted from what the birds had left. Nobody has proposed eating the seed corn since.",
            "Old Ness says the first rule of the road is to eat before the hill, not after it. We were halfway up the pass before any of us believed her, and then we all believed her at once.",
            "A man came in off the moor today, so thin the dog would not bark at him. We fed him a bowl of broth, then another, then a third. By the evening he told us three jokes, and none of them were good.",
            "We have learned to carry a heel of bread when we go to the far places. It is not for hunger. It is so that, if the day goes wrong, there is still one thing in the pack that is simple.",
            "There is a stew in the middle of the camp that has been going since spring. Everyone adds what they have, and anyone may eat from it. It has not once tasted the same two days running.",
            "The cold came down hard last night. Those who ate a hot dinner slept through it. Those who did not were up at three, stamping at the embers. We keep a list now of who ate. It is not a list of shame.",
            "Heat sits on the mind the way a hand sits on a shoulder. We found that a spiced dish helped, though no one could say why. We do not question it. We eat it and go on.",
            "We hung a lamp at the mouth of the old cut and a bowl of something warm beside it. The miners say the lamp is for the dark and the bowl is for the courage. We have not asked which is more useful.",
        ];

    private List<BottleInfo> HungerBottles()
        =>
        [
            new() { Text = "Three days on the open water and the biscuit gave out on the second. I am told hunger is the best cook. I am told wrong. It is only the loudest." },
            new() { Text = "If you are reading this, the cork held, and so did the cheese. I am sending you the cheese in spirit, and the cork in fact.", Gift = "cork_float" },
            new() { Text = "Hardtack is not a dish. It is a promise that you will eat tomorrow. I have been keeping the promise for weeks and I am tired.", Gift = "ship_biscuit", Count = 2 },
            new() { Text = "Whoever finds this: the far islands are warm in a way that eats the stomach. Carry something against it, and eat it before you land. This is not a metaphor." },
            new() { Text = "A sailor told me the cold takes the belly first. I laughed. Two nights later, I stopped laughing and started eating. I am eating now. It is very good soup." },
            new() { Text = "I wrote my last note in the dark, by feel. If it makes no sense, that is because the dark does not agree with a hungry man. I have since eaten, and I find that it was a very good note.", Gift = "carrot" },
            new() { Text = "There is a pepper that grows where nothing should. The gulls will not touch it. I did, and I can report that it is hot, and that I will be sending a second bottle to explain.", Gift = "pepper" },
            new() { Text = "The ship's cook retired and left a recipe in a bottle. I have lost the recipe, and kept the bottle. It makes a very good paperweight and a very bad dinner.", Gift = "sea_salt" },
        ];

    private List<HeldLine> HungerHeldLines()
        =>
        [
            new("food", "Is that for the road, or for right now? Either way, you have my approval and possibly a little of my interest."),
            new("food", "A good dish goes a long way in the far places. That one looks like it has some miles in it."),
            new("food", "I can tell what that does just by the smell. Warm, or cool, or something for the dark. A good cook never wastes the pack."),
            new("food", "Eat that before you need it. A meal does more when it is in you than when it is in your pocket."),
            new("food", "If that is a dish for the heat, I would not leave it too long. The warm ones are best fresh."),
            new("food", "That is a lot of dinner to be carrying around. I mean it kindly. I would carry the same."),
        ];

    private List<WeatherLine> HungerWeatherLines()
        =>
        [
            new(Weather.Snow, "Snow is a good reason to eat well. The cold takes more out of a body than people think."),
            new(Weather.Snow, "A hot dish in the belly is worth three scarves. I have tested it on both."),
            new(Weather.Rain, "A rainy day is the best day for soup. It is a law of nature, as far as I can tell."),
            new(Weather.Storm, "Nobody has ever regretted a good dinner before a storm. Nobody has ever regretted staying in, either."),
            new(Weather.Rain, "A wet day wants a warm dish and a dry seat. I would not argue with either."),
            new(Weather.Storm, "A storm outside and a pot on the stove is the oldest comfort there is."),
        ];

    private List<string> HungerLanternLines()
        =>
        [
            "I wished for a full table at the winter feast, and then wished for company to sit at it.",
            "My wish was a warm bowl for anyone out in the cold tonight. It is a modest one. I find the modest ones travel farthest.",
            "I wished for the far places to be kind to the hungry, and then felt silly, and then wished a little harder.",
            "A lantern for the ones in the deep mine, who cannot see this one. I hope the light finds a way down.",
        ];
}
