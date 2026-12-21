namespace Markwardt.TownSim;

/// <summary>The wayfarers of the settlement, the forest, the river and the coast.</summary>
internal sealed partial class Catalog
{
    private List<EncounterInfo> SettlementWayfarers()
        =>
        [
            new()
            {
                Id = "home_tinker_cart", Area = "settlement", Kind = EncounterKind.Pedlar, Name = "Tinker Brannoch", Hours = [HourWindow.Dawn, HourWindow.Midday],
                Lines = ["A tinker has pulled a cart of pots and hinges up beside the farm and is polishing a kettle with his sleeve.", "A pot-mender's cart rattles to a stop by the fence. The tinker hangs a bell on it and waits to be asked."],
                Options = [Pay("Buy a coil of rope", "He ties it off and tosses it over.", 90, "item:rope") with { Stays = true }, Pay("Buy lamp oil", "A flask, stoppered with wax.", 110, "item:lamp_oil", "item:lamp_oil") with { Stays = true }, Hand("Trade a copper bar for two bars of iron", "He weighs both and nods.", "copper_bar", 1, "item:iron_bar:2")],
                Note = "A tinker named Brannoch mends pots for the whole valley and was never known to take the same road twice.",
            },
            new()
            {
                Id = "home_stray_goat", Area = "settlement", Kind = EncounterKind.Stray, Name = "A Stray Goat", Seasons = [Season.Spring, Season.Summer, Season.Fall],
                Lines = ["A brown goat with a frayed cord round its neck has wandered into the farm and is eating the hem of the fence.", "A goat stands in the lane with a bell on a rope, quite sure it is where it meant to be."],
                Options = [Take("Lead it to the road", "It follows you to the edge of the settlement and trots off without looking back. A letter comes later.", "letter:A Grateful Herder:goat_milk:The goat came home by itself, I think, but your good word was on the fence. Take this."), Hand("Coax it with a carrot", "It follows the carrot all the way to the road, and a herder runs out to thank you.", "carrot", 1, "gold:120", "letter:A Grateful Herder:goat_cheese:The goat is back and fatter than it left. A little cheese for your trouble.")],
                Note = "A stray goat in a frayed cord turned up on the farm one day, and its herder sent cheese by the next post.",
            },
            new()
            {
                Id = "home_footsore_traveler", Area = "settlement", Kind = EncounterKind.Wounded, Name = "A Footsore Traveler", Weathers = [Weather.Rain, Weather.Snow],
                Lines = ["A traveler has sat down at the edge of the farm with a boot in her hand and a very sore heel.", "A man leans on the fence with his coat over one arm, breathing hard. He walked the whole night to get here."],
                Options = [Hand("Give her bread", "She eats it slowly and tells you where the road forks.", "bread", 1, "gold:80"), Hand("Bind the heel with fiber", "She stands and tests it. 'Better than the last one,' she says.", "fiber", 2, "skill:foraging:12", "item:honey")],
                Note = "A traveler with a sore heel rested at the farm and left word of a fork in the road beyond the ridge.",
            },
            new()
            {
                Id = "home_blossom_ring", Area = "settlement", Kind = EncounterKind.Fairy, Name = "The Blossom Ring", Seasons = [Season.Spring], Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["Petals lie in a perfect circle on the grass, and none have blown away.", "A ring of white petals sits in the dew, and the air in the middle hums."],
                Options = [Hand("Leave a daffodil", "The petals lift and settle again. Something small is pleased.", "daffodil", 1, "item:four_leaf_clover", "feed:fortune:1"), Take("Step in and take the dust", "You gather a pinch of it. The petals scatter, and a few coins are lighter in the purse.", "item:wisp_dust", "lose:60")],
                Note = "A ring of petals on the farm answers a daffodil with a clover, and takes a few coins from those who grab.",
            },
            new()
            {
                Id = "home_rain_toadstools", Area = "settlement", Kind = EncounterKind.Circle, Name = "A Circle of Toadstools", Weathers = [Weather.Rain],
                Lines = ["A circle of red toadstools has pushed up through the wet grass.", "Toadstools stand in a tidy ring by the hedge, bright as buttons."],
                Options = [Take("Pick the safe ones", "You take only the pale ones, and leave the ring thinner.", "item:wild_mushroom:3", "skill:foraging:10"), Take("Taste the red", "Your head swims a little and your pockets feel full. It passes.", "item:glowcap:2", "hurt:12")],
                Note = "A toadstool ring came up after rain at the edge of the farm. The pale ones are safe and the red ones are not.",
            },
            new()
            {
                Id = "home_lake_bottle", Area = "settlement", Kind = EncounterKind.Bottle, Name = "A Bottle at the Lake", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A green bottle bobs against the reeds at the lake's edge with a curl of paper inside.", "The ripples have pushed a bottle up against the bank. There is something written in it."],
                Options = [Take("Open it and read", "It is a child's drawing of a boat, and a line: Whoever finds this, hello.", "item:sea_glass"), Take("Cork it and send it on", "It bobs away into the middle of the lake.", "points:finn:10")],
                Note = "A bottle in the lake carried a child's drawing of a boat, and a hello for whoever found it.",
            },
            new()
            {
                Id = "home_founders_stone", Area = "settlement", Kind = EncounterKind.Obelisk, Name = "A Founders' Stone", Needs = ["day:6"],
                Lines = ["A knee-high stone stands in the grass with letters worn almost flat.", "Moss has been scraped from a small stone, and the letters under it are fresh."],
                Options = [Take("Read the carving", "Here the valley was first counted. Forty hands, one winter, and a promise to come back.", "count:stones_read"), Hand("Lay a flower on it", "You leave a flower, and the stone seems a little less alone.", "daffodil", 1, "feed:vigor:1", "points:marigold:8")],
                Note = "A founders' stone at the edge of the farm records the first counting of the valley, forty hands in one winter.",
            },
            new()
            {
                Id = "home_hedge_camp", Area = "settlement", Kind = EncounterKind.Camp, Name = "A Hedgerow Camp", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["A small fire burns behind the hedge, and a woman in a patched coat is turning something on a stick.", "Someone has pitched a lean-to against the hedge and left the kettle on."],
                Options = [Hand("Share a meal", "She hands back a flask of something warm. 'Good road to you.'", "bread", 1, "feed:vigor:1", "item:healing_tea"), Pay("Buy her spare blanket", "It smells of smoke and has no holes in it.", 180, "item:hearth_blanket")],
                Note = "A woman with a patched coat camps behind the hedge on some nights and keeps a kettle going for anyone who stops.",
            },
        ];

    private List<EncounterInfo> ForestWayfarers()
        =>
        [
            new()
            {
                Id = "wood_charcoal_burner", Area = "forest", Kind = EncounterKind.Pedlar, Name = "The Charcoal Burner", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A charcoal burner sits beside a smoking mound, black to the elbows, with a few sacks for sale.", "The smell of a slow burn leads to a clearing, where a sooty man waves you over."],
                Options = [Pay("Buy a sack of coal", "He hefts it for you.", 140, "item:coal:4") with { Stays = true }, Pay("Buy tar pitch", "A thick pot, still warm.", 200, "item:tar_pitch") with { Stays = true }, Hand("Trade wood for coal", "He counts the logs twice.", "wood", 20, "item:coal:5")],
                Note = "The charcoal burner of the forest keeps three mounds and has never been seen to sleep.",
            },
            new()
            {
                Id = "wood_lost_fawn", Area = "forest", Kind = EncounterKind.Stray, Name = "A Lost Fawn", Seasons = [Season.Spring, Season.Summer], Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["A spotted fawn stands in the ferns, bleating for a doe who is not coming.", "A fawn has folded itself into the moss and will not move. It is watching you."],
                Options = [Take("Carry it toward the deer path", "You set it down where the hoofprints are thick. It bolts, and a dark shape steps from the trees to meet it.", "feed:vigor:1", "item:feather", "letter:The Forest Warden:honey:A doe was seen with a fawn this morning. We think we have you to thank.") , Hand("Offer an apple", "It nuzzles the apple, then follows you at a distance until the deer path.", "apple", 1, "skill:foraging:15", "points:elowen:12")],
                Note = "A fawn lost in the ferns was carried to the deer path, and the forest warden sent honey in thanks.",
            },
            new()
            {
                Id = "wood_bleeding_hunter", Area = "forest", Kind = EncounterKind.Wounded, Name = "A Wounded Hunter",
                Lines = ["A hunter lies against an oak with his leg wrapped in a torn shirt. His bow is beside him and he is gray in the face.", "A hunter waves you off the path. Boar, he says, and points at the blood on his boot."],
                Options = [Hand("Give a health potion", "Color returns to his face within a minute. He limps off toward the road.", "health_potion", 1, "item:boar_hide:2", "gold:150", "points:sable:10"), Hand("Bind it with moss poultice", "He takes the poultice with a grunt and leaves you a gift of dried meat.", "moss_poultice", 1, "item:trail_mix:2", "skill:combat:10")],
                Note = "A hunter bitten by a boar in the forest was bound up with poultice and went home on his own legs.",
            },
            new()
            {
                Id = "wood_toll_ambush", Area = "forest", Kind = EncounterKind.Ambush, Name = "Road Bandits", Needs = ["cleared:log"], Hours = [HourWindow.Midday, HourWindow.LateAfternoon, HourWindow.Dusk],
                Lines = ["Three people step out from behind the oaks with a rope across the road. 'Toll,' says the tallest.", "A cart is blocked across the track, and four hooded figures are lounging around it, not at all casually."],
                Options = [Pay("Pay the toll", "The rope drops. 'Pleasure,' says the tallest, and a small coin is flicked back to you for luck.", 200, "item:ancient_coin"), Take("Stand and fight", "They do not like that.", "fight:raider:3:champion"), Hand("Offer cheese to talk", "They share the cheese and tell you which road is watched. The rope stays up for others.", "cheese", 1, "item:rusty_key")],
                Note = "Bandits keep a toll rope across the forest road, but have been known to trade news for a good cheese.",
            },
            new()
            {
                Id = "wood_old_oak_shrine", Area = "forest", Kind = EncounterKind.Obelisk, Name = "The Oak Stump Shrine", Seasons = [Season.Fall, Season.Winter],
                Lines = ["A hollow stump has been fitted with a little roof and a row of acorns on its edge.", "A shrine of woven twigs grows round the foot of the oak. A leaf cup holds rainwater."],
                Options = [Hand("Leave an acorn", "The acorn rolls to the back of the hollow. The wind turns warm for a moment.", "acorn", 1, "feed:vigor:2", "count:forest_offerings"), Hand("Pour out a bowl of mushroom soup", "The cup drinks it. A bundle of herbs sits where it was.", "mushroom_soup", 1, "item:mint_herb:3", "item:truffle"), Take("Read the knotwork", "The twigs spell a calendar in knots, and the last knot is yours.")],
                Note = "A shrine of twigs round an oak stump keeps a calendar in knots, and answers acorns with a little warmth.",
            },
            new()
            {
                Id = "wood_mushroom_hush", Area = "forest", Kind = EncounterKind.Circle, Name = "The Hushed Ring", Weathers = [Weather.Rain], Seasons = [Season.Summer, Season.Fall],
                Lines = ["A ring of pale mushrooms stands in the pines. Every bird nearby has gone quiet.", "Mushrooms gleam in a perfect circle under the trees, and the rain does not seem to fall inside it."],
                Options = [Take("Gather from the edge", "You pick the outer ones and leave the center for the wood.", "item:wild_mushroom:4", "item:glowcap:2"), Take("Step into the middle", "The world goes quiet for a heartbeat, and you step out stronger.", "feed:might:1", "heal:25"), Take("Dig at the center", "Something sharp in the roots bites your hand, but there was a coin.", "item:ancient_coin:2", "hurt:15")],
                Note = "The Hushed Ring of the forest swallows birdsong on rainy summer days and stays quiet for those who give it room.",
            },
            new()
            {
                Id = "wood_pine_hermit", Area = "forest", Kind = EncounterKind.Hermit, Name = "A Hermit of the Pines", Hours = [HourWindow.Dusk], Needs = ["day:10"],
                Lines = ["An old woman sits by a stump with a cup of tea and says, without looking up: 'Soft as a cloud, I am thrown down. What am I made of that people eat me with their eyes first?'", "A hermit lifts a finger and asks a riddle: 'I have a hundred sisters who make me for one. What am I?'"],
                Options = [Wrong("Answer: a feather", "She shakes her head. 'Birds, not bees.'", "feather"), Hand("Answer: honey", "'Yes,' she says, and goes into her hut to come back with a jar of something dark and sweet.", "honey", 1, "item:blossom_honey:2", "gold:200"), Wrong("Answer: a cheese", "'Cows, not bees,' she says, and sips her tea.", "cheese")],
                Note = "The hermit of the pines asks a riddle at dusk. The answer is honey.",
            },
        ];

    private List<EncounterInfo> RiverWayfarers()
        =>
        [
            new()
            {
                Id = "river_ferry_peddler", Area = "river", Kind = EncounterKind.Pedlar, Name = "A Fish Peddler", Hours = [HourWindow.Dawn, HourWindow.Midday],
                Lines = ["A peddler stands in a punt tied to the bank, with a tub of fish and a tray of baits.", "A boat is moored under the willows with a sign: Fresh, and I mean it."],
                Options = [Pay("Buy a trout", "He wraps it in wet leaves.", 90, "item:trout") with { Stays = true }, Pay("Buy bait", "A tin of river shrimp, still wriggling.", 120, "item:bait:5") with { Stays = true }, Hand("Trade a tangled line for a cork bobber", "He sighs and untangles it with his teeth.", "tangled_line", 1, "item:cork_bobber")],
                Note = "A fish peddler works the river in a punt and swaps a cork bobber for any tangled line.",
            },
            new()
            {
                Id = "river_stray_duckling", Area = "river", Kind = EncounterKind.Stray, Name = "A Duckling in the Reeds", Seasons = [Season.Spring, Season.Summer],
                Lines = ["A single duckling paddles in a circle by the reeds, peeping.", "A duckling stands on a floating log and will not get off."],
                Options = [Take("Carry it to the next bend", "A line of ducks swims out from the rushes. The duckling takes its place at the end.", "item:duck_egg", "points:odile:8"), Hand("Feed it bread", "It eats so much it cannot move, and you carry it anyway.", "bread", 1, "letter:The Duck Keeper:duck_mayonnaise:One of mine went wandering. Here is a jar, from what her sisters laid.")],
                Note = "A lost duckling on the river was carried to the bend where its family was waiting.",
            },
            new()
            {
                Id = "river_drowned_miller", Area = "river", Kind = EncounterKind.Wounded, Name = "A Soaked Miller", Weathers = [Weather.Rain, Weather.Storm],
                Lines = ["A miller sits dripping on the bank, his sack of flour in the mud and his cart in the river.", "A man in a white apron clings to a willow root and shouts for a rope."],
                Options = [Hand("Throw him a rope", "You haul him out. He coughs, laughs, and presses something into your hand.", "rope", 1, "item:flour:3", "gold:140", "points:rowan:8"), Take("Fish the sack out", "You wade in and save most of the flour.", "item:flour:2", "hurt:8", "skill:fishing:12")],
                Note = "A miller who lost his cart to the river in a storm was hauled out of it by a stranger with a rope.",
            },
            new()
            {
                Id = "river_smugglers_dock", Area = "river", Kind = EncounterKind.Ambush, Name = "River Smugglers", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["Lamps go out at once along the bank, and a voice says: 'Nobody was here.'", "Two boats are drawn up in the reeds with crates under tarps. The crew has stopped talking."],
                Options = [Pay("Look the other way", "A bottle changes hands, and nobody was ever here.", 150, "item:captains_grog"), Take("Challenge them", "A scuffle breaks out on the bank.", "fight:raider:2:champion"), Hand("Trade a message bottle", "They read it, laugh and give you a spare map.", "message_bottle", 1, "item:treasure_map")],
                Note = "Smugglers use a quiet reach of the river at night, and a message in a bottle is as good as coin with them.",
            },
            new()
            {
                Id = "river_tide_stone", Area = "river", Kind = EncounterKind.Obelisk, Name = "The Flood Stone", Weathers = [Weather.Rain],
                Lines = ["A tall stone stands in the shallows with marks cut into it, one for each flood.", "A pillar rises from the water by the bank. Its notches go up, and up."],
                Options = [Take("Count the marks", "Forty floods, and the last one was only three years ago.", "count:stones_read"), Hand("Cut a new mark with a knife", "You score the stone. A salmon rises under your hand and is gone.", "stone", 1, "item:salmon", "skill:fishing:15")],
                Note = "A stone in the river keeps a notch for every flood, forty so far.",
            },
            new()
            {
                Id = "river_reed_circle", Area = "river", Kind = EncounterKind.Fairy, Name = "The Reed Circle", Seasons = [Season.Summer], Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["Reeds bend inward in a ring, and little lights wink above the water.", "Dragonflies hang motionless over a ring of cattails. Something is waiting to be asked."],
                Options = [Hand("Offer a pearl", "The lights swirl and gather into a single glow, which settles in your pocket.", "pearl", 1, "item:lanternfish", "feed:angler:2"), Take("Ask for a wish and pay in coin", "Something small takes a few coins and sneezes a pebble at you.", "lose:80", "item:geode"), Hand("Offer a fish", "The ring approves, loudly.", "carp", 1, "item:glow_jelly:2", "skill:fishing:12")],
                Note = "The reed circle comes out on summer nights and has opinions about what it is offered.",
            },
            new()
            {
                Id = "river_bottle_chain", Area = "river", Kind = EncounterKind.Bottle, Name = "A Bottle in the Eddy", Hours = [HourWindow.Dawn, HourWindow.LateAfternoon],
                Lines = ["A bottle turns slowly in an eddy under the bridge. The note inside is sealed with wax.", "A wax-sealed bottle has jammed itself between two rocks."],
                Options = [Take("Break the wax and read", "It is a map of the river's bends, and every one has a fish drawn on it.", "item:treasure_map"), Take("Leave it to float on", "It slips out of the eddy and goes on downstream.", "points:finn:10", "skill:fishing:8")],
                Note = "A bottle carried a map of every bend of the river with a fish drawn at each.",
            },
        ];

    private List<EncounterInfo> CoastWayfarers()
        =>
        [
            new()
            {
                Id = "coast_beach_trader", Area = "coast", Kind = EncounterKind.Pedlar, Name = "A Beach Trader", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A trader has spread a blanket on the sand and laid out shells, rope and a glass float.", "A woman with a hand cart of bright oddments is calling out prices to the gulls."],
                Options = [Pay("Buy sailcloth", "She measures it with her arm.", 220, "item:sailcloth") with { Stays = true }, Pay("Buy a glass float", "Green and cool in your hand.", 160, "item:sea_glass:3") with { Stays = true }, Hand("Trade a pearl for coral lamp parts", "She whistles.", "pearl", 1, "item:coral:3", "item:lamp_oil:2")],
                Note = "The beach trader sells whatever the tide gave her and will trade a pearl for the pick of her tray.",
            },
            new()
            {
                Id = "coast_stranded_seal", Area = "coast", Kind = EncounterKind.Stray, Name = "A Stranded Seal Pup", Seasons = [Season.Spring, Season.Winter],
                Lines = ["A seal pup is stuck in a tide pool far from the waves, flapping and indignant.", "A pup lies on the wet sand, looking at the sea as if it were someone else's idea."],
                Options = [Take("Roll it back to the water", "It dives and surfaces twice to look back at you. A gift is waiting on the sand when you turn.", "item:pearl", "points:finn:10"), Hand("Give it a sardine first", "It eats the sardine, then lets you carry it to the surf.", "sardine", 1, "item:shell:4", "skill:foraging:10")],
                Note = "A seal pup stranded in a tide pool was rolled back to the surf and left a gift on the sand.",
            },
            new()
            {
                Id = "coast_shipwrecked_sailor", Area = "coast", Kind = EncounterKind.Wounded, Name = "A Shipwrecked Sailor", Weathers = [Weather.Storm, Weather.Rain],
                Lines = ["A sailor is lying half out of the surf, one hand tight on a broken oar.", "A man in a torn jersey sits among driftwood, staring at where his ship was."],
                Options = [Hand("Share a bowl of fish stew", "He eats like a man who has not for two days, and gives you a coin from his pocket.", "fish_stew", 1, "item:doubloon", "points:finn:10"), Hand("Wrap him in a blanket", "He is asleep before you tuck the corner.", "hearth_blanket", 1, "item:captains_spyglass", "letter:A Sailor Ashore:ship_in_bottle:I made it to Gull Isle and from there to home. You were kind.")],
                Note = "A sailor from a wrecked ship washed up on the coast in a storm and told the tale of how she went down.",
            },
            new()
            {
                Id = "coast_wrecker_gang", Area = "coast", Kind = EncounterKind.Ambush, Name = "The Wreckers", Hours = [HourWindow.Dusk, HourWindow.Night], Weathers = [Weather.Storm, Weather.Rain],
                Lines = ["A lantern swings on the cliff to draw ships in, and the people holding it turn toward you.", "Three wreckers are dragging crates up the beach. They stop when they see you."],
                Options = [Pay("Buy their silence for them", "They count it twice and slink off.", 260, "item:rope:2"), Take("Put out their lantern", "A fight breaks out on the shingle.", "fight:raider:3:champion", "count:wreckers_faced"), Hand("Trade a lantern for what they salvaged", "They take it with a laugh.", "paper_lantern", 1, "item:anchor", "item:ships_wheel")],
                Note = "Wreckers work the coast in bad weather, and for the right price will sell what they pulled from the surf.",
            },
            new()
            {
                Id = "coast_tide_bell", Area = "coast", Kind = EncounterKind.Obelisk, Name = "The Tide Bell", Seasons = [Season.Fall, Season.Winter],
                Lines = ["A bronze bell hangs from a driftwood frame, and it rings without a hand on it when the swell comes in.", "An old bell on a post tolls once, slowly, as a wave lands on the sand."],
                Options = [Take("Ring it", "A clear note rolls out over the water. Far off, something answers.", "feed:fortune:1", "count:bells_rung"), Take("Read the cast words", "It says: For those who did not come home."), Hand("Hang a shell from the frame", "The shell clicks against the others, and the bell hums approval.", "shell", 1, "item:sea_glass:2", "points:finn:6")],
                Note = "A tide bell on the coast tolls for those who did not come home, and rings on its own when the swell comes.",
            },
            new()
            {
                Id = "coast_pearl_circle", Area = "coast", Kind = EncounterKind.Circle, Name = "A Ring of Shells", Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["Shells have been set in a ring on the wet sand, each one pointing inward.", "A circle of cockles and whelks sits above the tide line. The tide has not touched it."],
                Options = [Take("Take the largest", "The ring flattens as you lift it. Under it is a small pearl.", "item:pearl"), Take("Add a shell and leave", "You set another in the ring. The wind picks up and the sand feels warm.", "feed:vigor:1", "skill:foraging:10"), Take("Gather the lot", "You fill your hands. When you look up the surf is already at your ankles.", "item:shell:6", "hurt:10")],
                Note = "A ring of shells on the beach is laid fresh each time, though nobody has seen who lays it.",
            },
            new()
            {
                Id = "coast_bottle_hello", Area = "coast", Kind = EncounterKind.Bottle, Name = "A Bottle on the Shingle", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A bottle with a rolled letter in it lies in the wrack line.", "The sea has left a stoppered bottle on the sand, with a letter and something heavy."],
                Options = [Take("Open and read", "The letter is from a lighthouse keeper on an island you have not seen. A silver coin is in the bottle.", "item:silver_ring"), Take("Keep it unopened", "You tuck it in your pack. It might hold anything.", "item:message_bottle")],
                Note = "A bottle on the coast held a letter from a lighthouse keeper on a far island, and a silver ring.",
            },
        ];
}
