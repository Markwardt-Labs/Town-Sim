namespace Markwardt.TownSim;

/// <summary>More that villagers spend the hours of a day on: the first light and the last, the golden hour, the weather and the seasons, with the crews and the company that come with them.</summary>
internal sealed partial class Catalog
{
    private ActivityInfo InWeather(ActivityInfo activity, params Weather[] weathers)
        => activity with { Weathers = weathers };

    private List<ActivityInfo> HourPastimes()
        =>
        [
            Pastime("wake_pond_walk", "pond", "calm nature walking early", "walking the pond bank in the early mist|watching the mist lift off the pond|listening to the pond wake up|breathing in the cold air at the pond at first light", part: DayPart.Wake, weight: 12),
            Pastime("wake_bake", "home", "cooking early", "baking the first loaf before anyone else is up|pulling the first batch of bread from the oven|kneading dough while the house sleeps|scorching the first batch and starting another", Cover.Indoors, part: DayPart.Wake, weight: 12),
            Pastime("wake_milk", "ranch", "animals farming early", "milking and feeding at first light|bringing the animals their first feed of the day|greeting every animal at the ranch before breakfast|mucking out before the sun is properly up", part: DayPart.Wake, weight: 12),
            Pastime("wake_first_cast", "pond", "fishing early", "making the first cast of the day at the pond|fishing the pond in the first grey light|watching a float at first light|casting for the dawn bite", part: DayPart.Wake, weight: 12),
            Pastime("wake_hill", "mine_entrance", "hiking stargazing weather early", "climbing the north rise to watch the sun come up|watching the first light spread over the valley from the north rise|taking the dawn view from the north rise|reading the morning sky from the north rise", part: DayPart.Wake, weight: 10),
            Pastime("wake_lamps_out", "plaza", "tinkering stargazing early", "watching the aether lamps fade with the light|checking the aether lamps as the dawn puts them out|trimming an aether lamp at first light", needs: "work:lamps", part: DayPart.Wake, weight: 10),
            Pastime("market_open", "market", "trading cooking", "setting out the stalls at the market|opening up shop at the market|arranging the morning stock at the market|chalking the day's prices at the market", Cover.Roofed, "project:market", from: 450, to: 600, weight: 12),
            Pastime("dew_herbs", "forest_edge", "herbs foraging healing", "gathering herbs while the dew is still on them|picking dew-wet herbs at the forest edge|cutting herbs at the forest edge before the sun dries them|checking which herbs came up in the night", from: 450, to: 600, weight: 12),
            Pastime("noon_nap", "door", "calm gossip", "napping in the noon shade by the door|dozing on the doorstep through the noon heat|fanning themselves in the noon shade|letting the noon sun pass over them on the doorstep", seasons: "summer", from: 750, to: 900, weight: 14),
            Pastime("afternoon_tea", "plaza", "tea gossip calm", "taking afternoon tea on a plaza bench|sipping tea on the plaza as the afternoon slows|watching the plaza over an afternoon cup|sharing a flask of tea on the plaza", from: 900, to: 1050, weight: 12),
            Pastime("golden_sketch", "landmark:*", "art nature", "catching the golden light on the {place}|sketching the {place} in the low gold light|painting the {place} before the light changes|waiting for the light to turn gold on the {place}", from: 900, to: 1050, weight: 12),
            Pastime("golden_walk", "farm", "walking nature calm", "walking the farm rows in the golden light|strolling past the farm fences in the low sun|watching the farm turn gold|taking the long way round the farm in the evening light", from: 900, to: 1050, weight: 10),
            Pastime("supper_sunset_pond", "pond", "calm nature", "having supper on the pond bank as the sun goes down|eating supper by the pond at sunset|watching the sunset over the pond with supper in hand", part: DayPart.Supper, weight: 8),
            Pastime("supper_hill", "mine_entrance", "hiking stargazing", "carrying supper up to the north rise to watch the sunset|having supper with the whole valley laid out below|eating a cold supper on the north rise at sunset", part: DayPart.Supper, weight: 6),
            Pastime("supper_stall", "market", "trading gossip cooking", "eating supper from a market stall|picking at a stall supper at the market|sharing a stall supper at the market", Cover.Roofed, "project:market", part: DayPart.Supper, weight: 8),
            Pastime("lantern_tend", "door", "crafting calm", "trimming the lantern on the doorstep|lighting the doorstep lantern for the night|hanging the doorstep lantern|polishing the doorstep lantern glass", from: 1140, weight: 8),
            Pastime("night_stroll", "plaza", "walking calm gossip", "walking off the day on the plaza under the stars|taking a slow turn round the plaza in the dark|strolling the plaza by lamplight", from: 1230, weight: 10),
            Pastime("late_write", "home", "writing reading late", "closing the day's ledger by lamplight|writing a few last lines by the lamp|catching up the journal in the quiet of the night|reading by the last of the lamp oil", Cover.Indoors, from: 1230, weight: 10),
            Pastime("late_banking", "work", "crafting building mining", "banking the fire at work for the night|sweeping up the shavings and the sparks for the night|putting out the lamps and locking up the workplace|going over the day's work one last time", Cover.Roofed, from: 1230, weight: 8),
            Pastime("late_beam", "ruins_gate", "sailing weather stargazing", "watching the lighthouse beam sweep the dark|counting the turns of the lighthouse beam|following the lighthouse beam out to sea", needs: "area:headland", from: 1230, weight: 12),
            Pastime("late_nightcap", "tavern", "gossip tea", "having a last drink at the tavern|sitting out the last of the evening in the tavern|nursing a nightcap by the tavern fire", Cover.Indoors, "project:tavern", from: 1230, weight: 12),
            InWeather(Pastime("rain_window", "home", "calm tea reading", "watching the rain run down the window|listening to the rain on the roof with a book|making tea and watching the rain|counting the drips from the eaves", Cover.Indoors, weight: 20), Weather.Rain, Weather.Storm),
            InWeather(Pastime("snow_window", "home", "calm tea writing", "watching the snow pile up on the sill|writing letters while the snow comes down|keeping the fire up while the snow falls|drawing shapes in the frosted glass", Cover.Indoors, weight: 20), Weather.Snow),
        ];

    private List<ActivityInfo> HourTogether()
        =>
        [
            InWeather(Together("festival_prep", "plaza", "building crafting art gossip", "hanging bunting along the plaza|setting up trestle tables on the plaza for the next festival|sorting lanterns on the plaza for the next festival|painting festival signs on the plaza", "Higher on your side!|Where did we put the ribbons?|It will look splendid on the day.|Who has the ladder?|Mind the paint.|Do not tell anyone, it is a surprise.", most: 4, from: 450, to: 1020, weight: 14, shortest: 60, longest: 120), Weather.Sunny),
            InWeather(Together("storm_watch", "ruins_gate", "weather sailing stargazing", "watching the storm break from the lighthouse gallery|timing the thunder from the lighthouse gallery|keeping the lamp company through the storm at the lighthouse|reading the waves from the lighthouse window", "Count the seconds. Four. It is close.|The sea looks like it is trying to leave.|Hold on to the rail.|That one lit up the whole headland.|It will blow itself out by midnight.|I have never been so glad of a wall.", cover: Cover.Indoors, needs: "area:headland", from: 540, to: 1260, weight: 26), Weather.Storm),
            InWeather(Together("mushroom_hunt", "forest_edge", "foraging nature herbs", "hunting the mushrooms the rain brought up|searching the damp leaf litter for mushrooms|following the mushroom rings under the pines|filling a basket with mushrooms after the rain", "There. No, that is a stone.|Do not pick the pale ones.|Smell this. Earth and rain.|The good ones hide under the leaves.|My basket is half empty and my knees are full of mud.|Look at the size of this one!", needs: "area:forest", seasons: "spring fall", from: 450, to: 1020, weight: 18), Weather.Sunny),
            InWeather(Together("skate_pond", "pond", "walking games gossip calm", "skating on the frozen pond|sliding across the ice on the pond|learning to skate on the pond|racing across the pond ice", "Do not look down!|I am fine. I am fine. I am sitting.|Race you to the reeds!|The ice is singing.|Take my hand, I will take yours down with me.|Again!", most: 4, seasons: "winter", from: 600, to: 1080, weight: 22), Weather.Sunny, Weather.Snow),
            InWeather(Together("snow_sculpt", "plaza", "art crafting building gossip", "sculpting a snow figure on the plaza|rolling a great snowball for a snow figure on the plaza|building a snow fort on the plaza|carving a snow hare on the plaza", "Bigger on the bottom.|Give it a carrot.|It looks like the Alderman.|Mind my mitten!|A snow wall is a wall nonetheless.|It has lost an ear.", most: 4, seasons: "winter", from: 450, to: 1080, weight: 26), Weather.Snow),
            Together("harvest_help", "farm", "farming cooking trading", "helping bring in the harvest at the farm|carrying baskets down the farm rows|bundling the last of the harvest at the farm|sorting the day's harvest at the farm", "Another basket!|Mind your back.|That is the biggest turnip I ever saw.|Share it out, there is plenty.|One more row and we are done.|My arms have turned to rope.", most: 4, seasons: "summer fall", from: 450, to: 1020, weight: 16, shortest: 60),
            Together("berry_picking", "forest_edge", "foraging nature cooking", "picking berries along the forest edge, stained to the elbows|filling baskets with brambles at the forest edge|competing over the best bush at the forest edge|raiding the berry brambles at the forest edge", "For every one in the basket, one in me.|Mind the thorns.|Over here! The big ones!|My fingers are purple.|Do not tell the birds.|Jam!", seasons: "summer fall", from: 450, to: 1020, weight: 16),
            Together("song_night", "tavern", "music gossip", "joining the tavern song night|singing along at the tavern song night|trading verses at the tavern song night|clapping time at the tavern song night", "Everybody! The chorus!|I do not know the second verse. I will hum it.|Louder, the back row!|Another one!|That was almost in tune.|Raise a cup to the singer.", cover: Cover.Indoors, most: 4, needs: "project:tavern", from: 1140, to: 1320, weight: 28),
            Together("ruins_sketch", "ruins_gate", "art history", "sketching the broken arches of the ruins|making rubbings of the ruins carvings|copying the old inscriptions of the ruins|measuring the fallen columns of the ruins for a drawing", "That is a sun. No, a flower.|Hold the paper steady.|The light is perfect for the arch.|Who was it that carved this?|Do not step on the foreground.|A rubbing will have to do.", most: 2, needs: "area:ruins", from: 450, to: 1020, weight: 18),
            Together("lantern_walk", "river_path", "walking calm gossip", "walking the river path with lanterns|strolling the river path by lantern light|carrying lanterns down the river path|following the lanterns' glow along the river path", "Mind the roots.|Look, the water has stars in it.|Hold your lantern higher.|Hush. Frogs.|It is so quiet.|Which way is home?", most: 4, seasons: "spring summer fall", from: 1140, to: 1260, weight: 20),
            InWeather(Together("rain_porch", "door", "calm tea gossip", "sharing a doorstep in the rain, listening to the roof|watching the rain from a doorstep together with a pot of tea|trading stories under the eaves in the rain|counting raindrops under the eaves together", "Listen to it come down.|More tea?|It always rains when we are out of biscuits.|Look at that puddle. It is a pond now.|I like it, when it is not on me.|Come in, come in.", most: 2, weight: 22), Weather.Rain),
            InWeather(Together("bonfire_night", "forest_edge", "gossip music cooking", "tending a bonfire at the forest edge|roasting chestnuts at a bonfire at the forest edge|swapping stories round a bonfire at the forest edge|warming their hands at a bonfire at the forest edge", "Pass the chestnuts.|Stand upwind.|Tell the one about the boar.|Sparks! Duck!|It is warmer than it has any right to be.|One more log.", most: 4, needs: "area:forest", seasons: "fall winter", from: 1140, to: 1260, weight: 18), Weather.Sunny),
        ];

    private Dictionary<string, string> ExtraWordings()
        => new()
        {
            ["wake_tea"] = "warming the pot and waiting for the kettle to sing|reading the weather off the window over tea|sipping a first cup in a quiet kitchen",
            ["wake_porch"] = "watching the first light touch the rooftops from the doorstep|listening to the birds start up from the doorstep|stretching in the dew on the doorstep",
            ["wake_slow"] = "pulling the blanket over their head for five more minutes|pretending the morning has not happened|refusing to acknowledge the light",
            ["night_in"] = "checking the latch and the lamp one last time|folding up the day and putting it away|saying goodnight to the cat",
            ["fish_pond"] = "watching a float bob on the pond|swapping bait for a better idea at the pond|hoping for a lunker at the pond",
            ["fish_river"] = "following a promising current down the river bank|dangling a line into the river eddy|casting at the river's deepest pool",
            ["sit_pond"] = "feeding crumbs to the pond ducks|counting lily pads at the pond|dropping petals on the pond to see where they go",
            ["forage_edge"] = "turning over logs at the forest edge for beetles and thoughts|filling a basket with nettles and mint at the forest edge|following a deer track along the forest edge",
            ["stargaze_rise"] = "lying on the north rise with a blanket and a sky chart|tracing the Plough from the north rise|waiting for a bright star to show from the north rise",
            ["walk_plaza"] = "wandering the plaza and nodding at everyone|pacing out the plaza to clear their head|window shopping the plaza",
            ["music_plaza"] = "drawing a small crowd on the plaza|playing requests on the plaza|losing the beat on the plaza and finding it again",
            ["tidy_door"] = "straightening the boots by the door|scrubbing the doorstep clean|setting the flower pots right at the door",
            ["door_tea"] = "stirring a cup slowly on the doorstep|keeping a cup warm in their hands on the doorstep|waiting for the tea to cool on the doorstep",
            ["board_notices"] = "sorting the old notices on the board|copying down a notice from the board|checking the board for anything new",
            ["market_browse"] = "weighing a melon at the market|sniffing the spices at the market|turning a coin over and over at the market",
            ["farm_watch"] = "pulling a weed here and there at the farm|checking the soil with a thumb at the farm|admiring the scarecrow at the farm",
            ["ranch_visit"] = "bringing a carrot to the ranch fence|scratching ears over the ranch fence|counting the ranch animals twice",
            ["mine_edge"] = "pressing an ear to the rock at the mine entrance|rattling a lantern at the mine entrance|sorting spent torches at the mine entrance",
            ["home_read"] = "dog-earing a page they will regret|reading the same page three times|hiding with a book from the day",
            ["home_tea"] = "letting the tea go cold while they think|pouring a second cup for company that never came|steeping something unusual",
            ["home_cook"] = "tasting the soup and adding more of everything|shaping dough into the shape of nothing in particular|singing to a simmering pot",
            ["home_mend"] = "stitching a patch on a patch|whittling a spoon that will never be used|untangling a ball of yarn",
            ["home_music"] = "tapping out a rhythm on the table|trying a tune backwards|rehearsing for nobody",
            ["home_nap"] = "sleeping with a book on their face|sinking into the chair for just a minute|dreaming of lunch",
        };

    private List<ActivityInfo> Reworded(IEnumerable<ActivityInfo> activities)
    {
        Dictionary<string, string> more = ExtraWordings();
        return [.. activities.Select(activity => more.TryGetValue(activity.Id, out string? texts) ? activity with { Texts = [.. activity.Texts, .. Wordings(texts)] } : activity)];
    }
}
