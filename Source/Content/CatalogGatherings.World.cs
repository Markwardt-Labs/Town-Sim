namespace Markwardt.TownSim;

/// <summary>Twelve more small gatherings on the plaza, three to a season, and the neighbors' preparations before each.</summary>
internal sealed partial class Catalog
{
    private GatheringInfo Gather(string name, string invitation, string prompt, string done, string reply, string closing, string quiet, string[] items, string[] returns, string prize, int count, params (string Who, string Line)[] words)
        => new() { Name = name, Invitation = invitation, Prompt = prompt, Done = done, Reply = reply, Closing = closing, Quiet = quiet, Items = items, Returns = returns, Prize = prize, PrizeCount = count, Warmth = 75, Words = words.ToDictionary(pair => pair.Who, pair => pair.Line) };

    private List<GatheringInfo> WorldGatherings()
        =>
        [
            Gather("Blossom Walk", "In the evening, hold a flower and walk it round the plaza with a neighbor.", "Walk the blossoms with", "walked a flower round the plaza with", "What a color. Let us go the long way round.", "The Blossom Walk ends at the well, where the last petals are set floating.", "The Blossom Walk ends with the plaza bare of petals.",
                ["daffodil", "bouquet", "pressed_flower", "edelweiss", "snow_flower"], ["honey_cake", "tulip_honey", "pansy_salad"], "flower_basket", 2,
                ("marigold", "Every petal is a small argument for staying here."), ("elowen", "The tulips are listening. They will not say what they heard."), ("odile", "I keep a flower I will not name. This one is almost as good."), ("lark", "Whistle it a tune and it will keep its color longer."), ("juniper", "I will put it in a salad if you do not stop me."), ("wren", "The pup ate a daisy once. She regrets nothing.")),
            Gather("Egg Rolling", "In the evening, hold an egg and roll it down the plaza's slope with a neighbor.", "Roll an egg with", "rolled an egg down the plaza with", "Roll it true! Not that way, the other way!", "The last egg cracks at the foot of the slope, and nobody minds.", "Egg Rolling ends with the slope bare.",
                ["egg", "duck_egg", "goose_egg", "quail_egg", "painted_egg", "large_egg"], ["egg_sandwich", "omelet", "frittata"], "painted_egg", 3,
                ("hazel", "My hens would call this a waste. My hens are not here."), ("juniper", "That one will not roll. It has opinions."), ("rowan", "The slope is steeper than it looks, and so is the egg."), ("marigold", "Mind the crack in it. Mind the crack in all of us."), ("finn", "Fish eggs roll worse, and I have tried."), ("pell", "I have carried a thousand eggs. This one is the loveliest.")),
            Gather("Bee Walk", "In the evening, hold honey or wax and share a taste with a neighbor.", "Share a honey tasting with", "shared a honey tasting on the plaza with", "Oh, that is a clover summer. Taste the fields in it.", "The honey jars go round the plaza one last time, and the bees come to see what they missed.", "The Bee Walk ends with every jar sealed.",
                ["honey", "blossom_honey", "lavender_honey", "sunflower_honey", "tulip_honey", "honey_cake"], ["honeyed_porridge", "lavender_shortbread", "honey_cake"], "lavender_honey", 2,
                ("elowen", "Honey tells you where the hive has been. This one went to the willows."), ("linden", "The queen would approve. She approves of very little."), ("marigold", "A spoon of that on a morning is a good start to a year."), ("odile", "There is lavender in it. Of course there is."), ("juniper", "I would bake with it, but I would rather just stand here."), ("cassius", "A sweet that remembers a field. That is a poem, if you let it be.")),
            Gather("Sandcastle Day", "In the evening, hold something from the shore and add it to a neighbor's sandcastle on the plaza.", "Add to the sandcastle with", "added a shell to a plaza sandcastle with", "That tower will not stand, and I love it.", "The sandcastles are swept into the fountain, and the plaza smells of salt.", "Sandcastle Day ends with the sand still flat.",
                ["wet_sand", "shell", "coral", "sea_glass", "starfish", "driftwood"], ["melon_sorbet", "fruit_salad", "lemonade"], "sea_glass_lamp", 1,
                ("finn", "The tide takes everything. That is how you know it was built well."), ("halvard", "A tower, a moat, and a lighthouse. A good day's work."), ("samira", "In my country the children build them with ramparts and a flag."), ("tamsin", "Does the moat drain? It would be a fine problem to solve."), ("yarrow", "Cool sand under the toes, and this on top of it. Heaven."), ("wren", "The pup dug it up three times. I am told it is the thought that counts.")),
            Gather("Catch Supper", "In the evening, hold a fish and lay it on the plaza's long table with a neighbor.", "Lay a fish on the table with", "laid a catch on the long table with", "Now there is a fish with a story. Let me guess the lure.", "The long table is cleared down to the bones, and the cats are well fed for a week.", "The Catch Supper ends with an empty table.",
                ["trout", "carp", "perch", "sardine", "catfish", "salmon", "bluegill"], ["fish_stew", "grilled_char", "smelt_fry"], "pickled_mackerel", 3,
                ("finn", "That is a trout that knew exactly what it was doing when it bit."), ("halvard", "I would take that on any boat I have ever steered."), ("juniper", "Do not tell me it was the bait. The fish picks the day."), ("odile", "I would plant a garden to feed a fish like that. Not really."), ("lark", "A song about it will take me a week. I will start tonight."), ("rowan", "Hard to do better than a fish that argues with you.")),
            Gather("Star Watch", "In the evening, hold a star shard, moonstone or lamp oil and set it on the plaza's telescope table with a neighbor.", "Set out a light with", "set out a light for the Star Watch with", "Hold it to the sky. Does it hum? It should hum.", "The telescope is turned back to the ground, and the plaza goes home under a very full sky.", "Star Watch ends with the telescope capped.",
                ["star_shard", "moonstone", "lamp_oil", "star_lamp", "star_lantern", "paper_lantern"], ["sky_sorbet", "skyberry_tart", "honey_cake"], "star_lantern", 1,
                ("ione", "That is a pure one. See how it holds the light."), ("cassius", "A star is a very old letter. I would answer it if I could."), ("halvard", "Sailors steer by those. I steer by their cousin, the lamp."), ("tamsin", "How far up? Never mind. I do not want to know."), ("lark", "Every star has its own tune. I have heard three of them."), ("samira", "In the desert we pick one and call it ours for the night.")),
            Gather("Harvest Boughs", "In the evening, hold an acorn, a nut or a pinecone and hang it on the plaza's bough with a neighbor.", "Hang a harvest bough with", "hung a nut on the harvest bough with", "A good one. The squirrels will think it theirs.", "The bough sags with the weight of the year, and the plaza smells of woodsmoke.", "The Harvest Boughs end with the bough bare.",
                ["acorn", "pinecone", "hazelnut", "pine_nut", "hazelnut", "acorn"], ["roast_hazelnuts", "chestnut_dumplings", "pine_nut_brittle"], "roast_hazelnuts", 4,
                ("elowen", "The oak gives and the oak takes. This is what it gave."), ("rowan", "Every acorn is a tree that has not been told yet."), ("marigold", "Hang it low, where the children can reach."), ("wren", "The pup will try to eat them. I am watching her."), ("hazel", "Squirrel food, by rights. We will share."), ("juniper", "A handful of those and a pie crust. That is a plan.")),
            Gather("Apple Press Day", "In the evening, hold an apple and feed it to the plaza's press with a neighbor.", "Press an apple with", "pressed an apple on the plaza with", "Hear that? That is a good juice coming.", "The press stops and the cider is shared round, still sweet and not yet turned.", "Apple Press Day ends with a dry press.",
                ["apple", "poached_pear", "apricot_turnover", "plum_crumble"], ["spiced_cider", "baked_apple", "plum_duff"], "spiced_cider", 3,
                ("marigold", "Sweet and sharp together. That is a good apple."), ("hazel", "My cows prefer them windfall. I prefer them pressed."), ("juniper", "Do not bruise it. I need that one for the pie."), ("elowen", "An apple is a heart that grows in a tree. Treat it kindly."), ("finn", "I would rather have fish, but I will drink to the apple."), ("rowan", "Pass the cup. The light is going.")),
            Gather("Owl Night", "In the evening, hold a feather, a bone or a wisp's dust and set it on the plaza's owl post with a neighbor.", "Set a gift on the owl post with", "set a gift on the owl post with", "A fine offering. The owls will take it kindly.", "The owl post stands bare in the dark, and somewhere above the roofs a wing beats once.", "Owl Night ends with the post empty.",
                ["feather", "bone", "wisp_dust", "petrel_feather", "spirit_ash"], ["pumpkin_candy", "hearth_pie", "mushroom_soup"], "pumpkin_candy", 3,
                ("ione", "An owl is a clock that does not tick. I trust them for the hours."), ("elowen", "Say nothing and they will come. Say something clever and they will not."), ("cassius", "The owl is the poet's bird, because it does not say what it means."), ("wren", "The pup is afraid of them, with good cause."), ("odile", "My garden is better for an owl. The mice know it."), ("lark", "Their song is a low one. I have been trying to write it.")),
            Gather("Wreath Day", "In the evening, hold holly, a pinecone or fiber and weave it into a neighbor's wreath on the plaza.", "Weave a wreath with", "wove a wreath on the plaza with", "That is the green I wanted. Wind it in tight.", "The wreaths go up on every door round the plaza, and the whole square smells of pine.", "Wreath Day ends with the rings bare.",
                ["holly", "pinecone", "fiber", "pine_nut", "snow_flower", "cloth"], ["spiced_cider", "honey_cake", "winter_broth"], "holly_wreath", 1,
                ("marigold", "A wreath on the door is a promise to come home."), ("teasel", "Wind the ribbon first, then the holly. Always."), ("elowen", "Holly keeps the winter off. It always has."), ("rowan", "A wreath is a tree that agreed to be small."), ("hazel", "The cows have a wreath too. I do not discuss it."), ("tamsin", "The wire is the secret. Do not tell the holly.")),
            Gather("Soup Night", "In the evening, hold a dish and add it to the plaza's great pot with a neighbor.", "Add to the great pot with", "added a dish to the great pot with", "Everything goes in. That is what makes it good.", "The great pot is scraped clean, and nobody will say who the soup belonged to.", "Soup Night ends with the pot on a cold fire.",
                ["mushroom_soup", "kale_soup", "cream_soup", "gourd_soup", "nettle_soup", "turnip_stew", "borscht", "chowder"], ["winter_broth", "trapper_stew", "hot_pot"], "winter_broth", 3,
                ("juniper", "A little of this and a little of that, and it is better than the sum."), ("hazel", "The cows would approve of the carrots. The cows approve of carrots."), ("finn", "A fisherman's soup is mostly fish. This one is mostly love."), ("marigold", "Stir it clockwise for luck. Counterclockwise for flavor."), ("rowan", "Every neighbor in a pot. That is a town."), ("pell", "I have carried letters to every one of them. This is the better delivery.")),
            Gather("Starlit Skate", "In the evening, hold something cold and add it to a neighbor's ice lantern on the plaza.", "Add to an ice lantern with", "added to an ice lantern on the plaza with", "Hold it still while it freezes. There, a lantern.", "The ice lanterns glow down the plaza, and the skaters go home in the dark with warm cheeks.", "Starlit Skate ends with the lanterns dark.",
                ["ice_bloom", "frost_ore", "rime_shard", "snowball", "ice_lantern", "snow_flower"], ["snowdrift_elixir", "spiced_cider", "hot_pot"], "ice_lantern", 2,
                ("ione", "Ice holds a star longer than water. I would like to know why."), ("sable", "Edge in, weight forward. It is not unlike a patrol."), ("lark", "The blades hum on the ice. I could write a whole symphony."), ("tamsin", "I could build a rink that cleans itself. Give me a week."), ("marigold", "Mittens on. I mean it. All of you."), ("elowen", "Cold clears the head. Which is the best thing a night can do.")),
        ];

    private List<ActivityInfo> WorldPrep()
    {
        List<ActivityInfo> prep = [];

        foreach ((Season season, int day, string name, string lines) in (ReadOnlySpan<(Season, int, string, string)>)
        [
            (Season.Spring, 6, "Blossom Walk", "Keep the petals dry.|Is the path swept?|Pin the ribbons up.|Which way does the walk go?"),
            (Season.Spring, 12, "Egg Rolling", "Pack the slope smooth.|Count the eggs again.|Mind the cracks.|Chalk the finish line."),
            (Season.Spring, 21, "Bee Walk", "Set the jars out in a row.|Keep the lids on.|Is that wax on the table?|Smoke the hives first."),
            (Season.Summer, 6, "Sandcastle Day", "Wet it more.|Bucket on the left.|Pack it tighter.|Mind the tide line."),
            (Season.Summer, 16, "Catch Supper", "Scrub the long table.|Where do the cats go?|Salt the board.|Count the plates."),
            (Season.Summer, 22, "Star Watch", "Aim it a little higher.|Cap the lens until dark.|Clear the lamps off the green.|Which star first?"),
            (Season.Fall, 6, "Harvest Boughs", "Hang the bough higher.|Do not let the birds in.|Tie it off twice.|Brush the leaves away."),
            (Season.Fall, 16, "Apple Press Day", "Oil the press.|Wash the apples.|Mind the wasps.|Keep the buckets coming."),
            (Season.Fall, 27, "Owl Night", "Set the post straight.|Dim the lamps.|Keep your voice down.|Brush the perch off."),
            (Season.Winter, 5, "Wreath Day", "Soak the vines.|More holly.|Is the wire strong enough?|Measure the doors."),
            (Season.Winter, 12, "Soup Night", "Scrub the great pot.|Chop faster.|Who has the ladle?|Do not let the fire go down."),
            (Season.Winter, 22, "Starlit Skate", "Flood the ring tonight.|Check the ice with a pole.|Hang the frames.|Do you hear it crack?"),
        ])
        {
            string id = name.ToLowerInvariant().Replace(' ', '_').Replace("'", "");
            string fest = "the " + name;
            prep.Add(Together($"prep_{id}", "plaza", "trading crafting building", $"setting up for {fest} on the plaza|hanging lamps on the plaza for {fest}|carrying tables out to the plaza for {fest}|chalking the plaza for {fest}", lines, 2, 3, Cover.Open, "", season.ToString(), DayPart.Free, 600, 1080, 70, 60, 150) with { Days = [day - 2, day - 1] });
            prep.Add(Together($"prep_{id}_evening", "plaza", "trading gossip", $"finishing the last touches for {fest}|checking the lamps for {fest}|sweeping the plaza for {fest}", lines, 2, 3, Cover.Open, "", season.ToString(), DayPart.Free, 1020, 1260, 60, 45, 120) with { Days = [day - 1] });
        }

        return prep;
    }
}
