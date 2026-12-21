namespace Markwardt.TownSim;

/// <summary>The wayfarers of the ruins, the highlands, the marsh and the dunes.</summary>
internal sealed partial class Catalog
{
    private List<EncounterInfo> RuinsWayfarers()
        =>
        [
            new()
            {
                Id = "ruins_relic_seller", Area = "ruins", Kind = EncounterKind.Pedlar, Name = "A Relic Seller", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A man with a lantern in broad daylight is unrolling a mat of corroded coins and curious brass.", "A seller of old things sits on a toppled column with a tray of clay idols, each one different and each one swearing to be genuine."],
                Options = [Pay("Buy an old coin", "It is cold and heavier than it looks.", 160, "item:ancient_coin") with { Stays = true }, Pay("Buy a clay idol", "He bows as if to the idol.", 240, "item:clay_idol") with { Stays = true }, Hand("Trade a geode for a rusty key", "He taps it, holds it to his ear, and agrees.", "geode", 1, "item:rusty_key")],
                Note = "A relic seller keeps a mat among the toppled columns and swears every idol on it is genuine.",
            },
            new()
            {
                Id = "ruins_lost_cat", Area = "ruins", Kind = EncounterKind.Stray, Name = "A Cat Among the Columns", Seasons = [Season.Spring, Season.Summer, Season.Fall],
                Lines = ["A gray cat sits on a fallen architrave and regards you with the air of an owner.", "A cat with a bell round its neck walks in and out of a broken doorway as if it holds a lease."],
                Options = [Take("Follow it a while", "It leads you in a long circle and ends at the same spot, where it has left a mouse and a coin.", "item:ancient_coin", "points:wren:8"), Hand("Offer a sardine", "It eats, purrs once, and then walks off with great dignity. A note arrives.", "sardine", 1, "letter:The Cat's Household:egg_sandwich:She has been gone a week. Thank you for the sardine. She has been telling everyone.")],
                Note = "A cat with a bell wanders the ruins and has a household that sends thanks when she is fed.",
            },
            new()
            {
                Id = "ruins_buried_scholar", Area = "ruins", Kind = EncounterKind.Wounded, Name = "A Scholar Under a Lintel", Weathers = [Weather.Rain, Weather.Storm],
                Lines = ["A scholar is pinned by a stone beam, apologetic about it. Her notebook is open on her chest.", "Someone is calling politely from under a collapsed lintel: 'Excuse me, would you have a moment?'"],
                Options = [Hand("Pry the beam up with a pickaxe", "It lifts. She scrambles out and presses a page of notes into your hands.", "iron_bar", 1, "item:rune_tablet", "gold:180", "points:cassius:10"), Take("Dig around the stone", "You scrape at the stones until she can slip free. The effort costs you a scrape.", "hurt:10", "item:fossil", "skill:mining:10")],
                Note = "A scholar pinned under a fallen lintel left notes for whoever got her out, and thanked them more than once.",
            },
            new()
            {
                Id = "ruins_tomb_robbers", Area = "ruins", Kind = EncounterKind.Ambush, Name = "Tomb Robbers", Hours = [HourWindow.Midday, HourWindow.LateAfternoon, HourWindow.Dusk],
                Lines = ["Torchlight comes up out of a cellar, and four people with sacks freeze at the sight of you.", "A rope hangs down into a pit. Three robbers are hauling a sack up, and they would rather you had not seen."],
                Options = [Pay("Take a cut of the sack", "They hand over a handful of coins, relieved.", 0, "gold:90", "item:ancient_coin"), Take("Make them put it back", "They do not agree.", "fight:skeleton:3:champion", "count:robbers_faced"), Hand("Trade a torch for what they hold", "They like the torch.", "torch", 2, "item:moonstone")],
                Note = "Tomb robbers work the ruins in daylight, when nobody expects them, and can be made to share.",
            },
            new()
            {
                Id = "ruins_sun_pillar", Area = "ruins", Kind = EncounterKind.Obelisk, Name = "The Sun Pillar", Hours = [HourWindow.Midday],
                Lines = ["A pillar throws no shadow at all this hour, and the carving along its length is clear as ink.", "A single column stands in the old plaza. At noon the glyphs on it can be read."],
                Options = [Take("Read the glyphs", "They count the days of a year and mark the one in the middle with a sun.", "count:stones_read", "skill:foraging:8"), Hand("Press a coin into the groove", "The coin sinks, and something lower down clicks. A compartment opens.", "ancient_coin", 1, "item:star_shard", "item:moonstone")],
                Note = "The Sun Pillar in the ruins casts no shadow at noon, and its glyphs count a year with the middle day marked.",
            },
            new()
            {
                Id = "ruins_echo_ring", Area = "ruins", Kind = EncounterKind.Fairy, Name = "The Echo Ring", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["Whispers repeat whatever you say, a heartbeat late, from a ring of broken pillars.", "Stones stand in a circle with a sound in the middle like a voice trying to remember a word."],
                Options = [Take("Say your name and listen", "The ring says it back, softer, and a faint light drops into your hand.", "item:wisp_dust:2", "feed:fortune:1"), Hand("Leave a pressed flower", "The ring hums a few notes you almost know.", "pressed_flower", 1, "item:spirit_ash:2", "points:odile:10"), Take("Shout into it", "The echo shouts back far louder than you did. Your ears ring.", "hurt:8", "item:amethyst")],
                Note = "The Echo Ring answers a spoken name with a gift, a shout with a headache and a flower with a song.",
            },
            new()
            {
                Id = "ruins_pilgrim_camp", Area = "ruins", Kind = EncounterKind.Camp, Name = "A Pilgrim Camp", Seasons = [Season.Spring, Season.Fall],
                Lines = ["A dozen pilgrims have laid out blankets in a roofless hall and are passing round a cup.", "A woman in gray robes tends a fire in a stone hearth that has not been lit for centuries."],
                Options = [Hand("Share a loaf", "She blesses the loaf, breaks it, and hands you a charm for the road.", "bread", 1, "item:lodestone", "feed:vigor:1"), Take("Sit and listen", "Their stories of the old city run late. You leave with the names of three lost streets.", "count:wayfarer_notes", "skill:foraging:8")],
                Note = "Pilgrims come to the roofless hall of the ruins twice a year to walk the names of the lost streets.",
            },
        ];

    private List<EncounterInfo> HighlandWayfarers()
        =>
        [
            new()
            {
                Id = "high_shepherd_trader", Area = "highlands", Kind = EncounterKind.Pedlar, Name = "A Shepherd Trader", Hours = [HourWindow.Dawn, HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A shepherd drives a few sheep along the ridge with a basket of cheeses on her back.", "A woman sits by a pen of lambs with a spindle in one hand and a scale in the other."],
                Options = [Pay("Buy a goat cheese", "She wraps it in cloth.", 140, "item:goat_cheese") with { Stays = true }, Pay("Buy a fleece", "Warm, greasy and perfect.", 200, "item:fleece") with { Stays = true }, Hand("Trade an egg for wool", "She laughs and hands it over.", "egg", 2, "item:wool:2")],
                Note = "A shepherd sells cheese and fleece on the ridge road and trades wool for eggs.",
            },
            new()
            {
                Id = "high_stuck_ram", Area = "highlands", Kind = EncounterKind.Stray, Name = "A Ram on a Ledge", Seasons = [Season.Spring, Season.Summer, Season.Fall],
                Lines = ["A ram is stuck on a ledge, bleating at the drop and at nothing else.", "A big horned ram has wedged himself between two boulders and is too proud to complain."],
                Options = [Take("Dig him out", "He bursts free, knocks you over, and trots off. A little later a tuft of wool lies on your doorstep.", "hurt:6", "item:wool:2", "letter:The Ram's Owner:yak_cheese:He does this twice a season. Thank you anyway."), Hand("Lure him with a turnip", "He backs out of the gap after the turnip, and then looks at you as if you owed him another.", "turnip", 1, "gold:100", "points:sable:6")],
                Note = "A ram regularly gets wedged between two boulders on the ridge, and his owner is always grateful.",
            },
            new()
            {
                Id = "high_snowed_surveyor", Area = "highlands", Kind = EncounterKind.Wounded, Name = "A Chilled Surveyor", Weathers = [Weather.Snow, Weather.Rain],
                Lines = ["A surveyor with a theodolite sits on his tripod, blue at the lips. 'I only meant to take one more reading,' he says.", "A man in a thin coat has dropped his chain and cannot make his fingers close."],
                Options = [Hand("Give hot tea", "He drinks, holds the cup to his face, and gives you a compass.", "tea", 1, "item:old_compass", "gold:120"), Hand("Lend a pair of fur mittens", "He wears them on the walk down and sends them back, with something extra.", "fur_mittens", 1, "item:field_lens", "letter:The Surveyor:fur_mittens:Your mittens, returned warm. The survey is done and you were not in it, but you should have been.")],
                Note = "A surveyor caught in the cold on the ridge was warmed and sent down with a pair of mittens.",
            },
            new()
            {
                Id = "high_ridge_raiders", Area = "highlands", Kind = EncounterKind.Pack, Name = "Cliff Lynxes", Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["Yellow eyes watch from a crag, and then from the next one over.", "A lynx drops silently onto the path ahead, and three more spread out among the rocks."],
                Options = [Take("Hold the path", "They come, and a heavy cat leads them.", "fight:cliff_lynx:4:champion"), Hand("Toss them a sardine", "They fight over it and let you pass.", "sardine", 1, "item:feather:2"), Take("Back away slowly", "They watch until you are far enough, then melt into the rocks.", "skill:combat:6")],
                Note = "Lynxes hunt the ridge at dawn and dusk, led by one far larger than the rest.",
            },
            new()
            {
                Id = "high_wind_stone", Area = "highlands", Kind = EncounterKind.Obelisk, Name = "The Wind Stone", Weathers = [Weather.Storm, Weather.Sunny],
                Lines = ["A stone with a hole through it howls a single note in the wind.", "A tall stone stands with a window cut in it. Wind makes the hole sing."],
                Options = [Take("Listen at the hole", "The note rises as the wind does, and falls. You catch the tune of it.", "feed:speed:1", "count:stones_read"), Hand("Tie a feather to it", "The feather streams out, and something in the wind answers.", "feather", 1, "item:wind_chime", "points:halvard:8")],
                Note = "The Wind Stone of the highlands has a hole cut right through, and sings one note that changes with the weather.",
            },
            new()
            {
                Id = "high_goat_circle", Area = "highlands", Kind = EncounterKind.Circle, Name = "A Ring of Edelweiss", Seasons = [Season.Summer, Season.Fall],
                Lines = ["Edelweiss grows in a perfect circle, and the grass round it is trimmed short.", "A ring of white flowers sits on a shelf of rock. The goats avoid it."],
                Options = [Take("Pick a few from the edge", "You take only from the outside, and the ring closes up behind you.", "item:edelweiss:3", "skill:foraging:12"), Take("Rest in the center", "The wind stops. You wake an hour later, rested and a little cold.", "heal:40", "feed:vigor:1"), Take("Pick the center ones", "They come away in a bunch. Something sharp rolls out of the roots.", "item:topaz", "hurt:12")],
                Note = "A ring of edelweiss on the ridge is left alone by the goats, and gives more to those who ask little.",
            },
            new()
            {
                Id = "high_beacon_keeper", Area = "highlands", Kind = EncounterKind.Hermit, Name = "The Beacon Keeper", Needs = ["day:12"],
                Lines = ["An old man keeping a fire in a stone ring asks: 'The more of me there is, the less you see. What am I?'", "The beacon keeper looks up from his fire and asks: 'I am not alive, but I grow. I have no lungs, but I need air. What am I?'"],
                Options = [Wrong("Answer: fog", "'The more of me there is, the less you see. Not quite.'", "kelp"), Hand("Answer: fire", "'Yes,' he says, and tips a coal into your pouch. It does not burn.", "coal", 1, "item:ember_shard", "gold:180"), Wrong("Answer: a tree", "'A tree has lungs of a sort,' he says. 'Try again.'", "wood")],
                Note = "The beacon keeper of the highlands asks a riddle whose answer is fire.",
            },
        ];

    private List<EncounterInfo> MarshWayfarers()
        =>
        [
            new()
            {
                Id = "marsh_reed_seller", Area = "marsh", Kind = EncounterKind.Pedlar, Name = "A Reed Weaver", Hours = [HourWindow.Dawn, HourWindow.Midday],
                Lines = ["A weaver sits on a platform of bundled reeds with baskets in every state of completion.", "A woman poles a flat boat up to the bank, her hull stacked with baskets, mats and bundles of dried herbs."],
                Options = [Pay("Buy a reed basket", "Light and tight as a drum.", 130, "item:reed_basket") with { Stays = true }, Pay("Buy bog tea", "She pours it from a flask into a jar.", 150, "item:bog_tea") with { Stays = true }, Hand("Trade cattails for a poultice", "She weighs them by eye.", "cattail", 4, "item:moss_poultice:2")],
                Note = "A reed weaver poles through the marsh with baskets and herbs and will trade for cattails.",
            },
            new()
            {
                Id = "marsh_mired_calf", Area = "marsh", Kind = EncounterKind.Stray, Name = "A Mired Calf", Seasons = [Season.Spring, Season.Summer],
                Lines = ["A calf is sunk to its belly in the mud and has given up trying.", "Something is lowing in the reeds. A young cow is stuck fast and calm about it."],
                Options = [Hand("Pull her out with rope", "She comes out with a sound like a boot, shakes, and goes straight back into the mud.", "rope", 1, "gold:140", "letter:The Dairy Farm:milk:A calf came home covered in mud and smelling of peat. We assume it was you."), Take("Lift her out by hand", "She is heavy, and you wear half the mud yourself.", "hurt:8", "item:large_milk", "points:juniper:8")],
                Note = "A calf stuck in the marsh mud was pulled free, and a dairy farm sent milk in thanks.",
            },
            new()
            {
                Id = "marsh_fevered_boatman", Area = "marsh", Kind = EncounterKind.Wounded, Name = "A Fevered Boatman", Seasons = [Season.Summer, Season.Fall],
                Lines = ["A boatman lies in the bottom of his skiff, sweating and shaking, drifting where the current takes him.", "A skiff is stuck in the reeds with a man curled in its bottom, mumbling about the heat."],
                Options = [Hand("Give healing tea", "He drinks it. By the time the cup is empty he is sitting up.", "healing_tea", 1, "item:marsh_cordial", "gold:100", "points:finn:8"), Hand("Bring him lotus balm", "He rubs it on his brow and sighs.", "lotus_balm", 1, "item:lotus", "item:water_lily:2")],
                Note = "A boatman down with the marsh fever was brought round with tea and went back to his skiff.",
            },
            new()
            {
                Id = "marsh_croc_poachers", Area = "marsh", Kind = EncounterKind.Ambush, Name = "Hide Poachers", Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["Two poachers are dragging a net into the shallows, with a long spear laid across their boat.", "Someone wades out from the reeds with a snare in each hand and a very guilty look."],
                Options = [Pay("Look the other way", "They give you a share of the day's take.", 120, "item:croc_hide"), Take("Cut their net", "They splash after you with their spears.", "fight:toad:3:champion", "count:poachers_faced"), Hand("Trade a fish for silence", "They take the fish and forget they ever saw you.", "catfish", 1, "item:reed_basket", "gold:80")],
                Note = "Hide poachers work the marsh at dawn and dusk and will take silence in fish or coin.",
            },
            new()
            {
                Id = "marsh_will_light", Area = "marsh", Kind = EncounterKind.Omen, Name = "A Marsh Light", Hours = [HourWindow.Dusk, HourWindow.Night], Weathers = [Weather.Rain],
                Lines = ["A pale light bobs over the reeds, a little ahead of you and then a little more.", "A blue flame hangs low over the water, and it seems to want company."],
                Options = [Take("Follow it a little way", "It leads you to a dry hummock with a tin box on it, and goes out.", "item:silver_ring", "hurt:6"), Hand("Hold up a lantern to it", "The light merges with yours and stays in the glass for a while.", "paper_lantern", 1, "item:wisp_lantern", "feed:fortune:1"), Take("Turn away", "The light waits a long time, then drifts off, disappointed.", "skill:foraging:6")],
                Note = "A marsh light leads those who follow to a dry hummock and a tin box, and leaves those who do not alone.",
            },
            new()
            {
                Id = "marsh_toad_circle", Area = "marsh", Kind = EncounterKind.Circle, Name = "A Toad Court", Seasons = [Season.Spring, Season.Summer],
                Lines = ["A ring of fat toads sits on lily pads, facing inward as though in session.", "Toads sit in a circle around a stone, and one of them is clearly in charge."],
                Options = [Hand("Offer a fly from the net", "The president swallows it, and the court rises as one. One of them drops a pearl.", "firefly", 1, "item:pearl", "feed:fortune:1"), Take("Join the circle", "The court croaks in agreement. You are, it seems, a toad now, for a minute.", "heal:20", "item:toad_skin"), Take("Pick up the stone", "The toads take it as a personal affront and leap at your ankles.", "hurt:10", "item:geode")],
                Note = "A toad court meets in the marsh in spring and summer and takes bribes in flies.",
            },
            new()
            {
                Id = "marsh_bog_oracle", Area = "marsh", Kind = EncounterKind.Hermit, Name = "The Bog Oracle", Needs = ["day:14"],
                Lines = ["A woman standing knee deep in the water says: 'I run but never walk, I have a bed but never sleep. What am I?'", "A hermit in a coat of moss asks a question as you step near: 'What has a mouth but never eats, and a bank but no money?'"],
                Options = [Wrong("Answer: a toad", "She laughs. 'Toads have mouths and eat constantly.'", "toad_skin"), Hand("Answer: a river", "'Yes,' she says, and scoops up a handful of water that turns into a pearl.", "water_lily", 1, "item:black_pearl", "gold:200"), Wrong("Answer: a bog", "'A bog has no bank,' she says, and is already looking elsewhere.", "bog_myrtle")],
                Note = "The bog oracle asks what runs but never walks, and a river is the answer.",
            },
        ];

    private List<EncounterInfo> DuneWayfarers()
        =>
        [
            new()
            {
                Id = "dune_water_seller", Area = "dunes", Kind = EncounterKind.Pedlar, Name = "A Water Seller", Hours = [HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A seller leads a camel loaded with waterskins and sells to anyone who looks as dry as you do.", "A tall figure in a veil sits in the shade of a boulder with a dozen skins and a very patient face."],
                Options = [Pay("Buy a skin of water", "Cold, impossibly.", 100, "item:lemonade") with { Stays = true }, Pay("Buy cactus fruit", "Peeled and ready.", 80, "item:cactus_fruit:3") with { Stays = true }, Hand("Trade a bone for a charm", "She turns it over and tucks it away.", "bone", 2, "item:desert_rose")],
                Note = "A water seller crosses the dunes with a camel and sells to anyone who looks as dry as the sand.",
            },
            new()
            {
                Id = "dune_lost_camel", Area = "dunes", Kind = EncounterKind.Stray, Name = "A Wandering Camel", Seasons = [Season.Spring, Season.Summer, Season.Fall],
                Lines = ["A camel in a red saddle is walking along a ridge with the unconcern of a creature that knows where it is.", "A saddled camel stands in the road, chewing, with no rider in sight."],
                Options = [Take("Lead it to the caravan road", "It follows. At the post a rider comes running and shakes your hand for a long time.", "gold:200", "points:samira:10"), Hand("Give it a cactus fruit first", "It accepts the fruit, leans on you, and walks where you steer.", "cactus_fruit", 1, "letter:The Caravan Master:ancient_coin:The camel is back. The rider is cross. I am grateful.", "skill:foraging:10")],
                Note = "A saddled camel wandering the dunes was led back to the caravan road, and its owner was grateful at some length.",
            },
            new()
            {
                Id = "dune_dry_pilgrim", Area = "dunes", Kind = EncounterKind.Wounded, Name = "A Parched Pilgrim", Hours = [HourWindow.Midday, HourWindow.LateAfternoon],
                Lines = ["A pilgrim sits in the sand with her staff across her knees, lips cracked.", "A traveler sways on his feet at the foot of a dune and asks, politely, if you have anything wet."],
                Options = [Hand("Give a cactus salad", "She eats it with tears of relief, and leaves a pressed flower behind.", "cactus_salad", 1, "item:desert_rose:2", "gold:120"), Hand("Share your lemonade", "She finishes it in four swallows and presses a coin into your palm.", "lemonade", 1, "item:aurel_coin", "points:ione:8")],
                Note = "A pilgrim crossing the dunes at midday was parched when found, and left a desert rose for the one who helped.",
            },
            new()
            {
                Id = "dune_jackal_pack", Area = "dunes", Kind = EncounterKind.Pack, Name = "A Jackal Pack", Hours = [HourWindow.Dawn, HourWindow.Dusk],
                Lines = ["A jackal slinks across the crest of a dune, then another, then six.", "Yellow eyes in the dusk and a low laugh from something behind."],
                Options = [Take("Stand your ground", "They come in a rush, with the old gray at their head.", "fight:dune_jackal:5:champion"), Hand("Throw them a bone", "They squabble over it and let you pass.", "bone", 1, "skill:combat:6"), Take("Climb the dune and wait", "They lose interest. From the top you spot something half buried.", "item:geode:2")],
                Note = "Jackals roam the dunes at dawn and dusk, led by an old gray who has outlived every trap.",
            },
            new()
            {
                Id = "dune_buried_stele", Area = "dunes", Kind = EncounterKind.Ruin, Name = "A Half Buried Stele", Seasons = [Season.Summer, Season.Fall],
                Lines = ["The wind has cleared the sand from a stone slab with two columns of writing.", "A stele leans out of a dune with the top third of its writing exposed."],
                Options = [Take("Read what shows", "A tally of camels in a column, and at the bottom, in a different hand: all of them came back.", "count:stones_read", "skill:foraging:8"), Take("Dig it out", "The sand slides back as fast as you dig, but you find a coin under the base.", "item:ancient_coin:2", "hurt:6")],
                Note = "A stele in the dunes keeps a tally of camels, with a different hand adding that every one came back.",
            },
            new()
            {
                Id = "dune_mirage_ring", Area = "dunes", Kind = EncounterKind.Fairy, Name = "The Mirage Ring", Hours = [HourWindow.Midday], Weathers = [Weather.Sunny],
                Lines = ["Heat shimmers in a circle on the flat, and in it there is water that is not there.", "A ring of glittering air stands over the sand. The sand inside is cool."],
                Options = [Take("Step in", "It is cool as a cellar for a breath, and your head clears.", "heal:35", "feed:coolness:1"), Hand("Pour out a little water", "The ring drinks it with a sound like a sigh and leaves a glass bead.", "lemonade", 1, "item:sea_glass:3", "item:desert_rose"), Take("Grab the glitter", "It is only sand, but a stone worth having lies among it.", "item:fire_opal", "hurt:10")],
                Note = "A mirage ring on the dunes is truly cool inside, and pays a little for a drink.",
            },
            new()
            {
                Id = "dune_caravan_camp", Area = "dunes", Kind = EncounterKind.Camp, Name = "A Night Caravan", Hours = [HourWindow.Dusk, HourWindow.Night],
                Lines = ["Tents are going up by a guttering fire, and a dozen camels are kneeling in a ring.", "A caravan has stopped for the night and the cook is waving at you with a spoon."],
                Options = [Hand("Share a dish", "They feed you in return and fill your flask.", "ash_peppers", 1, "item:butter_tea", "feed:might:1"), Pay("Buy a spice bundle", "They hand it over with ceremony.", 240, "item:saffron_buns:2") with { Stays = true }, Take("Trade stories", "The oldest driver tells of a well that moves.", "count:wayfarer_notes", "skill:foraging:10")],
                Note = "A night caravan camps in the dunes and trades stories for a share of supper.",
            },
        ];
}
