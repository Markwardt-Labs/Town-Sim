namespace Markwardt.TownSim;

/// <summary>The wayfarers of Frostpeak, Gannet Head, the Steaming Hollow, Gull Isle and the volcano.</summary>
internal sealed partial class Catalog
{
    private List<EncounterInfo> FrostWayfarers()
        =>
        [
            new()
            {
                Id = "frost_fur_trapper", Area = "frostpeak", Kind = EncounterKind.Pedlar, Name = "A Fur Trapper", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A trapper has pitched a rack of pelts on the snow and is stamping her feet to keep warm.", "A man in a ten year old coat sits on a sledge piled with furs and jars of tallow."],
                Options = [Pay("Buy a wolf pelt", "It is stiff with cold and soft as a cloud.", 260, "item:wolf_pelt") with { Stays = true }, Pay("Buy fur mittens", "He pulls them out of a bag and blows on them.", 220, "item:fur_mittens") with { Stays = true }, Hand("Trade a fish for trapper's stew", "He tastes it first, and approves.", "salmon", 1, "item:trapper_stew")],
                Note = "A fur trapper works the snows of Frostpeak and trades stew for fish.",
            },
            new()
            {
                Id = "frost_snow_fox_kit", Area = "frostpeak", Kind = EncounterKind.Stray, Name = "A Stray Fox Kit", Seasons = [Season.Spring, Season.Winter],
                Lines = ["A white kit is huddled against a rock, shivering, with no den in sight.", "A fox kit pokes its head out of the drift and looks you over."],
                Options = [Hand("Feed it an egg", "It eats the egg whole and follows you to a drift where an older fox waits.", "egg", 1, "item:snow_flower", "points:wren:8"), Take("Carry it to the tree line", "It nips your sleeve and leaves a feather in your pocket. A note comes later.", "letter:The Trapper's Family:fur_mittens:A fox kit was seen following you. It is home now.", "skill:foraging:10")],
                Note = "A white fox kit on Frostpeak was fed and led back to its den.",
            },
            new()
            {
                Id = "frost_frozen_climber", Area = "frostpeak", Kind = EncounterKind.Wounded, Name = "A Frostbitten Climber", Weathers = [Weather.Snow],
                Lines = ["A climber lies tied to her rope at the foot of a cliff, her fingers white.", "Someone has dug a hole in the drift and crawled into it, and is calling for help in a very small voice."],
                Options = [Hand("Give hot broth", "She drinks, shivers, and begins to speak again, quickly.", "winter_broth", 1, "item:frost_ore:2", "gold:200", "points:sable:8"), Hand("Wrap her in a blanket", "She warms by degrees and shows you where the ice is thin.", "hearth_blanket", 1, "item:ice_bloom", "skill:mining:12")],
                Note = "A climber frostbitten at the foot of a cliff on Frostpeak was warmed with broth and told where the ice is thin.",
            },
            new()
            {
                Id = "frost_wolf_pack", Area = "frostpeak", Kind = EncounterKind.Pack, Name = "A Winter Pack", Hours = [HourWindow.Dawn, HourWindow.Dusk, HourWindow.Night],
                Lines = ["Wolves come down from a ridge without a sound. The lead one is half again as big as the rest.", "A line of pale shapes is moving through the snow below, with their eyes on you."],
                Options = [Take("Face them on the ridge", "They spread out and circle.", "fight:frost_wolf:4:champion"), Hand("Leave them a salmon and back away", "They take it and let you go, this time.", "salmon", 1, "skill:combat:6"), Take("Light a fire and hold", "They keep their distance and wait. You hold until morning.", "feed:warmth:1", "hurt:8")],
                Note = "A winter pack hunts the snows of Frostpeak at the edge of dark, led by one far bigger than the rest.",
            },
            new()
            {
                Id = "frost_ice_shrine", Area = "frostpeak", Kind = EncounterKind.Obelisk, Name = "The Ice Shrine", Seasons = [Season.Winter],
                Lines = ["A shrine of frozen water stands in a hollow. A candle burns in it without melting.", "A little shrine has been built of ice blocks. Inside is a flame the size of a thumb."],
                Options = [Hand("Light another torch", "The flame in the ice flares, and the cold backs off a step.", "torch", 1, "feed:warmth:2", "count:shrines_tended"), Take("Read the carved ice", "It says: Wait for spring, and be kind in the meantime.", "count:stones_read", "points:ione:6"), Take("Take the flame", "It does not burn and does not warm. It goes out in your hand.", "item:ice_lantern", "hurt:10")],
                Note = "An ice shrine on Frostpeak keeps a candle burning through the winter.",
            },
            new()
            {
                Id = "frost_aurora_omen", Area = "frostpeak", Kind = EncounterKind.Omen, Name = "Aurora Fall", Seasons = [Season.Winter], Hours = [HourWindow.Night],
                Lines = ["Green light rolls over the peak in curtains, and the snow beneath gives off a faint glow.", "The sky is shaking out its colors, and the snowfield below is humming."],
                Options = [Take("Lie back and watch", "You watch until your eyes close. When you wake you are warm.", "heal:60", "feed:fortune:2"), Take("Gather the glowing snow", "It melts, mostly, but a few flakes of ice keep their light.", "item:rime_shard:2", "item:star_shard")],
                Note = "When the aurora falls on Frostpeak the snow underneath glows, and some of it can be carried away.",
            },
            new()
            {
                Id = "frost_yeti_cairn", Area = "frostpeak", Kind = EncounterKind.Camp, Name = "A Mountaineers' Cache", Needs = ["day:14"],
                Lines = ["A cairn of stacked stones hides a tin chest with a note: take what you need, leave what you can.", "A canvas cover is lashed over a cache beside the trail, with a flag on a pole."],
                Options = [Take("Take what you need", "You take a flask and a chunk of chocolate, and mean to bring something back.", "item:healing_tea", "item:trail_mix"), Hand("Leave a coal", "You leave the coal, and take a bottle in return.", "coal", 2, "item:hot_pot", "points:sable:6"), Hand("Leave a meal", "A mountaineer's fine thanks, in a gloved hand, tucked in the lid.", "trapper_stew", 1, "item:frost_ring")],
                Note = "Mountaineers keep a cache under a cairn on Frostpeak, with a note asking only that it be left fuller than found.",
            },
        ];

    private List<EncounterInfo> HeadlandWayfarers()
        =>
        [
            new()
            {
                Id = "head_lamp_peddler", Area = "headland", Kind = EncounterKind.Pedlar, Name = "A Lamp Peddler", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A peddler has strung lamps of every kind from a fence post and is humming to them.", "A man with a pack frame sells lanterns, oil and wicks on the windy cliff path."],
                Options = [Pay("Buy lamp oil", "Two flasks, stoppered.", 120, "item:lamp_oil:2") with { Stays = true }, Pay("Buy a paper lantern", "It sways in the wind.", 150, "item:paper_lantern") with { Stays = true }, Hand("Trade sea glass for a lamp", "He holds the glass up to the light.", "sea_glass", 3, "item:sea_glass_lamp")],
                Note = "A lamp peddler walks the headland with a pack frame of lanterns and swaps sea glass for lamps.",
            },
            new()
            {
                Id = "head_stranded_puffin", Area = "headland", Kind = EncounterKind.Stray, Name = "A Grounded Puffin", Seasons = [Season.Spring, Season.Summer],
                Lines = ["A puffin sits on the heath, comically upright, with one wing at a strange angle.", "A young puffin has landed badly and is trying to look as though that was the plan."],
                Options = [Hand("Feed it a sardine", "It eats, stands, and with a great deal of effort flaps to the cliff edge and drops off.", "sardine", 1, "item:petrel_feather", "skill:foraging:10"), Take("Carry it to a ledge", "You set it where the wind will take it. It looks at you once, and goes.", "item:gannet_egg", "points:finn:6")],
                Note = "A grounded puffin on the headland was fed a sardine and sent off the cliff edge.",
            },
            new()
            {
                Id = "head_fallen_lookout", Area = "headland", Kind = EncounterKind.Wounded, Name = "A Fallen Lookout", Weathers = [Weather.Storm, Weather.Rain],
                Lines = ["A lighthouse hand has slipped on the wet stairs and is sitting at the bottom with his ankle in both hands.", "A man in an oilskin sits against the lighthouse wall with a lantern and a sprained wrist."],
                Options = [Hand("Bind it with a bandage of cloth", "He tests it and nods. He gives you a lens for your trouble.", "cloth", 2, "item:field_lens", "gold:140"), Hand("Give a flask of grog", "It does something to him. He tells you three jokes, and a secret about the lamp.", "captains_grog", 1, "item:lamp_oil:3", "points:halvard:8")],
                Note = "A lighthouse hand who slipped on the wet stairs was bound up and gave away a lens.",
            },
            new()
            {
                Id = "head_cliff_pirates", Area = "headland", Kind = EncounterKind.Ambush, Name = "Cliff Pirates", Hours = [HourWindow.Midday, HourWindow.LateAfternoon, HourWindow.Dusk],
                Lines = ["A rope ladder drops from the cliff and four people in rough coats come down it with cutlasses.", "A boat full of buccaneers has landed in the cove and a landing party is walking up the beach."],
                Options = [Pay("Pay for passage", "They make a show of counting it and let you by.", 280, "item:doubloon"), Take("Fight them off", "A scrap on the shingle.", "fight:buccaneer:3:champion", "count:pirates_faced"), Hand("Offer a fine hat", "The captain tries it on and decides you are a friend.", "captain_tricorn", 1, "item:captains_spyglass", "item:treasure_map")],
                Note = "Pirates land in the cove below the headland in the afternoon and can be bought off, beaten or flattered.",
            },
            new()
            {
                Id = "head_beacon_stone", Area = "headland", Kind = EncounterKind.Obelisk, Name = "The Beacon Stone", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["A flat stone at the cliff edge has a lamp-shaped hollow, and in it a little oil.", "An old stone altar sits in the heather, with a cup carved in the top that is always full."],
                Options = [Hand("Light the cup", "The flame goes out to sea in a thin line of light.", "lamp_oil", 1, "feed:fortune:2", "count:shrines_tended"), Take("Read the base", "Whoever lit this lit it for one who did not come back.", "count:stones_read", "points:halvard:6")],
                Note = "A beacon stone on the headland has a cup for a flame that is lit for those who did not come back.",
            },
            new()
            {
                Id = "head_gale_omen", Area = "headland", Kind = EncounterKind.Omen, Name = "A Gale Coming In", Weathers = [Weather.Storm],
                Lines = ["The sea has gone the color of slate and the gulls are lined up on the rail, facing the wind.", "A wall of cloud is standing out on the water, and the whole headland hums."],
                Options = [Take("Shelter in the lee and watch", "The first wave comes over the rocks. When it falls back a little glass lies in its wake.", "item:sea_glass:3", "item:shark_tooth"), Take("Go to the cliff edge", "The wind lifts you onto your toes. You come back with a coin the sea gave up.", "item:doubloon", "hurt:10")],
                Note = "When a gale comes in over the headland the gulls line up on the rail, and the sea gives up what it keeps.",
            },
            new()
            {
                Id = "head_cormorant_hermit", Area = "headland", Kind = EncounterKind.Hermit, Name = "The Cormorant Man", Needs = ["day:12"],
                Lines = ["A man on a rock holds a fishing line and says: 'I have a head, a tail, and no body, but I am copper. What am I?'", "A hermit with gray whiskers asks: 'What goes round the world and stays in one corner?'"],
                Options = [Wrong("Answer: a nail", "'A nail has a body,' he says, not unkindly.", "iron_bar"), Hand("Answer: a coin", "'Quite right,' he says, and tosses you a hook that never rusts.", "copper_bar", 1, "item:treasure_hook", "gold:160"), Wrong("Answer: a stamp", "'Close,' he says, 'but copper, I said.'", "cloth")],
                Note = "The cormorant man of the headland asks a riddle whose answer is a coin.",
            },
        ];

    private List<EncounterInfo> HollowWayfarers()
        =>
        [
            new()
            {
                Id = "hollow_steam_vendor", Area = "hollow", Kind = EncounterKind.Pedlar, Name = "A Bathhouse Vendor", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A vendor wades the shallows pushing a cart of eggs, towels and salts.", "A woman in a wide straw hat steams gently beside a barrow of onsen eggs."],
                Options = [Pay("Buy an onsen egg", "Still warm in its shell.", 80, "item:onsen_egg:2") with { Stays = true }, Pay("Buy a towel", "Thick, clean and folded into a swan.", 140, "item:bath_towel") with { Stays = true }, Hand("Trade salts for steam fern", "She sniffs the salts, nods.", "mineral_salts", 2, "item:steam_fern:2")],
                Note = "A bathhouse vendor wades the hollow's pools with a cart of eggs and towels.",
            },
            new()
            {
                Id = "hollow_wandering_macaque", Area = "hollow", Kind = EncounterKind.Stray, Name = "A Runaway Macaque", Seasons = [Season.Winter, Season.Spring],
                Lines = ["A macaque sits on a rock with a stolen towel over its head and its face in a pool.", "A monkey runs past with a basket, and a very red keeper in pursuit."],
                Options = [Hand("Offer a banana", "It takes the banana, drops the towel, and lets you carry it back.", "banana", 1, "gold:120", "letter:The Bathhouse Keeper:onsen_egg:Thank you for returning the macaque. The towel was beyond saving."), Take("Chase it down", "It leads you in three circles round the pool and surrenders at last.", "hurt:6", "item:bath_towel", "skill:foraging:10")],
                Note = "A macaque stole a towel from the bathhouse and was caught by whoever had a banana.",
            },
            new()
            {
                Id = "hollow_scalded_guest", Area = "hollow", Kind = EncounterKind.Wounded, Name = "A Scalded Guest",
                Lines = ["A guest is sitting on the rim of the pool with a boiled-red foot and a face of great dignity.", "Someone has gone into the wrong pool, and is sitting beside it with his foot in the cold tarn."],
                Options = [Hand("Fetch aloe poultice", "He applies it, sighs, and presses a token into your hand.", "moss_poultice", 1, "item:onsen_cress:2", "gold:100"), Hand("Bring cold tea", "He drinks it. 'Thank you. I would like to forget this.'", "mint_tea", 1, "item:mineral_salts:2", "points:odile:6")],
                Note = "A guest who stepped into the wrong pool of the hollow was cooled with tea and begged discretion.",
            },
            new()
            {
                Id = "hollow_steam_newts", Area = "hollow", Kind = EncounterKind.Pack, Name = "Steam Newts", Weathers = [Weather.Snow, Weather.Rain],
                Lines = ["Newts are streaming out of the pools onto the warm rocks, steaming and spitting.", "A line of newts is crossing the path, and the one in front is wearing a crown of mud."],
                Options = [Take("Drive them back", "They spit and snap, with a big one leading.", "fight:steam_newt:4:champion"), Hand("Offer a snail", "They accept the tribute and the king of them lets you pass.", "snail", 1, "item:toad_skin"), Take("Wait on the warm rocks", "They surround you, sulk, and go home.", "feed:warmth:1")],
                Note = "Steam newts leave the pools in snow and rain, and the biggest wears a crown of mud.",
            },
            new()
            {
                Id = "hollow_spring_stone", Area = "hollow", Kind = EncounterKind.Obelisk, Name = "The Warm Stone", Seasons = [Season.Winter, Season.Fall],
                Lines = ["A smooth stone sits among the tuff with no snow on it at all.", "A rock is warm as a loaf from the oven, and a ring of dry grass lies round it."],
                Options = [Take("Rest against it", "The warmth goes right through you. You get up lighter.", "heal:40", "feed:warmth:1"), Hand("Warm a hand and an egg", "The egg cooks slowly in a hollow. You eat it, and find something under the stone.", "egg", 1, "item:onsen_egg", "item:amber_jelly")],
                Note = "A warm stone in the hollow melts the snow all around it and cooks an egg in an hour.",
            },
            new()
            {
                Id = "hollow_mist_circle", Area = "hollow", Kind = EncounterKind.Fairy, Name = "The Mist Ring", Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["Steam hangs in a perfect ring over a pool, and the lights in it are not the sun.", "Mist stands in a circle of pale stones by the water, and the air is faintly sweet."],
                Options = [Hand("Pour in a cup of tea", "The mist swirls and rises, and a warm light settles on your shoulders.", "tea", 1, "feed:vigor:2", "item:onsen_cress:2"), Take("Wade in", "The water is the exact temperature of your thoughts. You stay longer than you meant.", "heal:50", "lose:60")],
                Note = "The mist ring of the hollow answers a cup of tea with a day of vigor and takes a few coins for a long soak.",
            },
            new()
            {
                Id = "hollow_bather_camp", Area = "hollow", Kind = EncounterKind.Camp, Name = "A Visiting Bather", Seasons = [Season.Winter],
                Lines = ["A bather in a heavy coat has set a kettle on a rock and is soaking with a book on her knee.", "A man wrapped in three towels is reading aloud to a pool, which is listening."],
                Options = [Hand("Share a pot of tea", "She tells you of a pool far east that makes you forget your age.", "tea", 1, "item:dried_mushrooms", "points:ione:6"), Take("Read with her", "A chapter later you are somewhat lighter, and she gives you a ribbon for a place mark.", "skill:foraging:8", "count:wayfarer_notes")],
                Note = "A winter bather in the hollow reads to the pools and trades tea for tales.",
            },
        ];

    private List<EncounterInfo> IsleWayfarers()
        =>
        [
            new()
            {
                Id = "isle_boat_trader", Area = "isle", Kind = EncounterKind.Pedlar, Name = "A Boat Trader", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A trader has beached a small boat full of coconuts, rope and strange fruits.", "A woman in a straw hat stands knee-deep with a basket on each arm, calling out what she has."],
                Options = [Pay("Buy a coconut", "It is already cracked.", 60, "item:coconut:2") with { Stays = true }, Pay("Buy a banana bunch", "A whole hand, ripe.", 100, "item:banana:3") with { Stays = true }, Hand("Trade a shell for pineapple", "She weighs it, then laughs and gives you two.", "shell", 3, "item:pineapple:2")],
                Note = "A boat trader beaches on Gull Isle with coconuts and fruit and swaps a pineapple for a handful of shells.",
            },
            new()
            {
                Id = "isle_parrot_stray", Area = "isle", Kind = EncounterKind.Stray, Name = "A Lost Parrot", Seasons = [Season.Spring, Season.Summer, Season.Fall],
                Lines = ["A parrot sits on a bent palm, saying 'Hello, hello,' to nobody in particular.", "A green bird with a ring on its leg hops along a branch and asks who is there."],
                Options = [Hand("Offer birdseed", "It perches on your shoulder, eats, and lets itself be carried to the pier.", "birdseed", 1, "letter:A Ship's Cook:coconut_curry:The parrot is back, and swearing in four languages. Thank you.", "points:finn:6"), Take("Say hello back", "It says hello. You say hello. This goes on for some time, and it drops a feather as thanks.", "item:feather:2", "skill:foraging:8")],
                Note = "A parrot with a ringed leg wandered Gull Isle until someone with birdseed took it to the pier.",
            },
            new()
            {
                Id = "isle_cast_away", Area = "isle", Kind = EncounterKind.Wounded, Name = "A Cast Away", Weathers = [Weather.Storm, Weather.Rain],
                Lines = ["A castaway lies on the beach, one foot in the surf, a rope still round her middle.", "A man with a ragged beard sits under a palm. 'How long,' he asks, 'has it been?'"],
                Options = [Hand("Give water and coconut rice", "He eats without looking up. When he does, there is a map in his coat.", "coconut_rice", 1, "item:treasure_map", "gold:150"), Hand("Give a blanket", "He weeps a little, and passes you the coin he has kept for rescue.", "hearth_blanket", 1, "item:doubloon", "points:finn:8")],
                Note = "A castaway on Gull Isle was fed and warmed and left a map and a coin for whoever found him.",
            },
            new()
            {
                Id = "isle_mutineers", Area = "isle", Kind = EncounterKind.Ambush, Name = "Mutineers on the Beach", Hours = [HourWindow.Midday, HourWindow.LateAfternoon, HourWindow.Dusk],
                Lines = ["Four sailors in half uniforms are rowing ashore with sacks, arguing about whose idea this was.", "A landing party cuts the path to the palms and demands to know whose island this is."],
                Options = [Pay("Hand over a toll", "They count it and wave you on.", 220, "item:ships_wheel"), Take("Stand them down", "They are in no mood.", "fight:buccaneer:3:champion", "count:pirates_faced"), Hand("Offer a ship biscuit", "They are very hungry, and they remember who fed them.", "ship_biscuit", 2, "item:anchor", "item:captains_grog")],
                Note = "Mutineers row ashore at Gull Isle in the afternoons and can be fought, paid or fed.",
            },
            new()
            {
                Id = "isle_tiki_shrine", Area = "isle", Kind = EncounterKind.Obelisk, Name = "A Tiki Shrine", Seasons = [Season.Summer, Season.Fall],
                Lines = ["A carved face is set in the sand, with a necklace of shells and a dish before it.", "A tiki stares out to sea, with offerings laid out on a flat stone."],
                Options = [Hand("Leave a coconut", "The face looks pleased. A wave rolls up and brings something back.", "coconut", 1, "item:pearl", "feed:fortune:1"), Take("Read the necklace shells", "Each shell has a notch. They add up to a day: the day the island first appeared on a chart.", "count:stones_read", "skill:foraging:8"), Hand("Leave a tiki charm", "The face does not move, but the air does. A parrot calls approval.", "tiki_charm", 1, "item:black_pearl", "points:finn:6")],
                Note = "A tiki shrine on Gull Isle takes coconuts and returns pearls, and keeps a necklace of shells that counts a date.",
            },
            new()
            {
                Id = "isle_bioluminescent_tide", Area = "isle", Kind = EncounterKind.Omen, Name = "A Glowing Tide", Seasons = [Season.Summer], Hours = [HourWindow.Night],
                Lines = ["The surf is breaking blue and the footprints you leave on the wet sand light up.", "Every wave leaves a line of cold light on the beach."],
                Options = [Take("Wade in", "Each step starts a ripple of blue. You come out cool and refreshed.", "heal:40", "item:glow_jelly"), Take("Gather the glowing sand", "It is only sand, but it shines for a while in your pocket.", "item:sea_glass:2", "item:coral")],
                Note = "On summer nights the tide at Gull Isle breaks blue, and the sand glows where it lands.",
            },
            new()
            {
                Id = "isle_bottle_chain", Area = "isle", Kind = EncounterKind.Bottle, Name = "A Bottle in the Palms", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A bottle sits in the roots of a palm with a rolled letter in it.", "The tide left a corked bottle high on the sand, long past where the water comes."],
                Options = [Take("Read it", "A ship's cook, a long way off, wants to know if anyone out there likes soup.", "item:fish_stew", "count:wayfarer_notes"), Take("Send it back out", "It rides the next wave out.", "points:finn:8", "skill:fishing:8")],
                Note = "A bottle on Gull Isle held a ship's cook asking if anyone out there liked soup.",
            },
        ];

    private List<EncounterInfo> VolcanoWayfarers()
        =>
        [
            new()
            {
                Id = "volcano_slag_dealer", Area = "volcano", Kind = EncounterKind.Pedlar, Name = "A Slag Dealer", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A dealer in a heat-cracked apron has a pushcart of glossy black stones and shards of brightly colored glass.", "A woman sits beside a cooling vent with a tray of fire opals and a face made of leather."],
                Options = [Pay("Buy obsidian", "Black and sharp as a thought.", 220, "item:obsidian") with { Stays = true }, Pay("Buy an ember shard", "Warm in your palm.", 260, "item:ember_shard") with { Stays = true }, Hand("Trade coal for glass", "She weighs the coal, and hands you a swirl of red.", "coal", 4, "item:ember_glass")],
                Note = "A slag dealer sets her cart beside a vent on the volcano and trades glass for coal.",
            },
            new()
            {
                Id = "volcano_lizard_kit", Area = "volcano", Kind = EncounterKind.Stray, Name = "A Cinder Lizard Hatchling", Seasons = [Season.Spring, Season.Summer],
                Lines = ["A hatchling lizard is stuck to a hot rock, tail glued by a drip of cooling slag.", "A little salamander is trying to cross a ledge too hot even for it, and is thinking it over."],
                Options = [Take("Chip it free with a pick", "It scurries off, leaving a warm pebble behind.", "item:ember_shard", "skill:mining:10"), Hand("Offer a cactus fruit", "It eats the fruit, and follows you to a cooler ledge.", "cactus_fruit", 1, "item:salamander_hide", "points:orrin:6")],
                Note = "A hatchling lizard stuck in a drip of cooling slag on the volcano was chipped free with a pick.",
            },
            new()
            {
                Id = "volcano_scorched_miner", Area = "volcano", Kind = EncounterKind.Wounded, Name = "A Scorched Prospector",
                Lines = ["A prospector sits on a ledge with both hands in a bucket of ash and a very singed hat.", "A woman with her eyebrows missing is waving at you with an arm in a sling."],
                Options = [Hand("Dress the burns", "She gives you a rueful nod and a stone from her coat.", "moss_poultice", 1, "item:fire_opal", "gold:160"), Hand("Give a cooling drink", "She downs it and tells you where she saw a seam of gold.", "lemonade", 1, "item:gold_ore:2", "skill:mining:10")],
                Note = "A prospector burned by a vent on the volcano was helped and gave away a stone from her coat.",
            },
            new()
            {
                Id = "volcano_ash_raiders", Area = "volcano", Kind = EncounterKind.Pack, Name = "Cinder Bats", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["The evening sky fills with cinder bats, glowing at the wing-tips, led by one with a trailing spark.", "A cloud of embers resolves into bats as it passes the vent."],
                Options = [Take("Fight them off", "They dive, with the bright one in the lead.", "fight:cinder_bat:5:champion"), Take("Duck behind the rocks", "They pass overhead. A few embers land beside you, still glowing.", "item:ember_shard", "hurt:6"), Hand("Hold up a lantern", "They circle the lantern and fall into a long line, and go home.", "paper_lantern", 1, "item:cinder_core")],
                Note = "Cinder bats leave the volcano's vents at dusk, led by a single bright one that trails sparks.",
            },
            new()
            {
                Id = "volcano_smoking_stone", Area = "volcano", Kind = EncounterKind.Obelisk, Name = "The Smoking Altar", Needs = ["day:14"],
                Lines = ["A black altar stands in the lava glow, smoking quietly with a bowl of embers in the top.", "A pillar of cooled lava has a dish in its top, and the dish is warm."],
                Options = [Hand("Feed it a coal", "The embers flare, and the heat leaves you for a while.", "coal", 1, "feed:warmth:2", "count:shrines_tended"), Take("Read the glassy face", "The obsidian shows a map of the volcano, and in the middle, a cave nobody knows.", "count:stones_read", "skill:mining:8"), Hand("Leave an ember shard", "The altar takes it and puts back something hotter.", "ember_shard", 1, "item:cinder_core")],
                Note = "A smoking altar on the volcano keeps a dish of embers and a glassy face that shows a cave on the map.",
            },
            new()
            {
                Id = "volcano_vent_omen", Area = "volcano", Kind = EncounterKind.Omen, Name = "A Venting", Weathers = [Weather.Rain, Weather.Storm],
                Lines = ["Rain is hitting the hot rock and every vent is whistling at once.", "The volcano is breathing out in long slow gasps, and ash is coming down warm."],
                Options = [Take("Shelter by the vent", "The warmth is a gift. You sit and dry until the whistling stops.", "heal:40", "feed:warmth:1"), Take("Dig where it settled", "The ash is warm and has things in it.", "item:obsidian:2", "hurt:8")],
                Note = "When rain falls on the volcano every vent whistles at once, and something is left in the warm ash.",
            },
            new()
            {
                Id = "volcano_ember_camp", Area = "volcano", Kind = EncounterKind.Camp, Name = "A Vent Camp", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["A camp has been pitched in the lee of a vent, with a pot boiling directly on the rock.", "Someone is cooking supper on the warm ground and holds out a spoon without looking up."],
                Options = [Hand("Share a meal", "They hand you something back that makes your eyes water and your hands steady.", "ash_peppers", 1, "item:cinder_chili", "feed:might:1"), Pay("Buy a cooked egg", "It has been in a vent all afternoon.", 90, "item:onsen_egg") with { Stays = true }, Take("Sit and listen", "A story about a river of fire that runs backward.", "count:wayfarer_notes", "skill:mining:8")],
                Note = "Prospectors cook supper on the warm rock beside a volcano vent and share what they have.",
            },
        ];
}
