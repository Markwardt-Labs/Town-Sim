namespace Markwardt.TownSim;

/// <summary>Talk, notes and bottles about the state of the fields, the new fish, the wild finds in their seasons, the hidden places and the carts on the road.</summary>
internal sealed partial class Catalog
{
    private List<RumorInfo> HarvestRumors()
        =>
        [
            new() { Id = "harvest_marigold_vanilla", From = "Marigold", Resident = "marigold", Gift = "fertilizer", Text = "Vanilla is the slowest thing I have ever planted and the only one I would plant twice. Orla's cart carries the cuttings, if she is in a mood to sell." },
            new() { Id = "harvest_marigold_crows", From = "Marigold", Resident = "marigold", Season = Season.Spring, Text = "The crows have found the new rows again. A scarecrow does half the work and a cat does the rest, but nobody has told the crows." },
            new() { Id = "harvest_hazel_aphids", From = "Hazel", Resident = "hazel", Season = Season.Summer, Text = "Aphids on the beans by the dozen this week. A compost heap close by keeps them off, or so my mother swore, and she never lost a bean." },
            new() { Id = "harvest_hazel_nature", From = "Hazel", Resident = "hazel", Gift = "hay", Text = "Every beast on the ranch has a nature of its own. The cow that will not be hurried, the goat that wants a pat first. Learn which, and they will give you twice as much." },
            new() { Id = "harvest_finn_legend", From = "Finn", Resident = "finn", Text = "The river keeps a glass sturgeon that only comes up at dawn in the rain. I have seen it twice, and neither time was I holding a rod. Hm hm." },
            new() { Id = "harvest_finn_bait", From = "Finn", Resident = "finn", Gift = "river_shrimp", Text = "A fish that sleeps in the shallows at midday will not look at plain bait. A shrimp, a grub or a lump of curd, though, and it forgets itself." },
            new() { Id = "harvest_finn_winter", From = "Finn", Resident = "finn", Season = Season.Winter, Text = "The snow ghost is a fish, whatever Sable says. It rises at the dusk under the ice, white on white, and you only know it by the missing light." },
            new() { Id = "harvest_elowen_larder", From = "Elowen", Resident = "elowen", Text = "The forest keeps a calendar and nobody told the shops. Ramps in spring, chanterelles when the rain comes in summer, chestnuts once the first frost has loosened them." },
            new() { Id = "harvest_cassius_sets", From = "Cassius", Resident = "cassius", Text = "A museum case is a sentence, and a set is a paragraph. Bring me the whole paragraph and I will find a way to say thank you in gold." },
            new() { Id = "harvest_sable_hermit", From = "Sable", Resident = "sable", Text = "There are three hermits in this country that I know of and I do not call on any of them. They know when someone has come, and they do not forget." },
            new() { Id = "harvest_juniper_cocoa", From = "Juniper", Resident = "juniper", Season = Season.Winter, Text = "Once the cacao is in, there is a cup for every neighbor on the hill, and a second for whoever carries the first." },
            new() { Id = "harvest_pell_cart", From = "Pell", Resident = "pell", Text = "Carts turn up on the days the merchant stays away. I have stopped asking where they come from. It is better manners to ask what they are selling." },
        ];

    private List<ChatInfo> HarvestChats()
        =>
        [
            new() { Villager = "marigold", Opening = "Rhubarb is the only plant I know that comes up angry in the spring and sweet by June. I have grown fond of it for that.", Closing = "Take a few stalks home, and cook them with something to be sorry about." },
            new() { Villager = "marigold", Opening = "A scarecrow only works until the crows learn his name. Mine is Gerald, and it has taken them three years.", Closing = "Move him a row over now and then. They hate to be surprised." },
            new() { Villager = "hazel", Opening = "The new calf is bold. She walked up to the fence the first day and stared the dog down, and the dog has not been the same since.", Closing = "A bold one eats well and gives well. Give her the first of the clover." },
            new() { Villager = "hazel", Opening = "My oldest cow is a placid one. She would stand in the rain for an hour waiting for somebody to notice she was cold.", Closing = "Notice her, if you pass. She does not ask, and that is the whole trouble." },
            new() { Villager = "finn", Opening = "There is a perch the size of my boot at the river mouth that bites only at noon. Hm hm. I have been to see it every noon this week.", Closing = "Bring a shrimp. It has standards." },
            new() { Villager = "finn", Opening = "The marsh bream will not touch bait before dark, and the glow char will not touch it after sunrise. Fish keep better hours than I do.", Closing = "Try the grub. Hm hm. It glows, so they cannot say they were not warned." },
            new() { Villager = "elowen", Opening = "Every spring the ramps come up before the ground has quite thawed. I think they are impatient, and I have never blamed them.", Closing = "Pick the leaves, leave the bulb. They will be back next year, and so will you." },
            new() { Villager = "elowen", Opening = "I found a hot spring moss that grows nowhere but the hollow, and I am told it tastes of eggs. I have decided not to find out.", Closing = "Bring me a sample, if you are brave. I only want to look at it." },
            new() { Villager = "juniper", Opening = "Chanterelles with butter on a thick slice of bread. That is the whole menu today, and it has a queue.", Closing = "Bring me some from the forest after rain, and I will make it last." },
            new() { Villager = "juniper", Opening = "Cantaloupe ice and a long afternoon. That is my whole plan for the Melon Fair, and the rest of the plan is to have more melons.", Closing = "Grow one. I will find it a use, and so will the wasps." },
            new() { Villager = "cassius", Opening = "I have started sorting the museum shelves by set instead of by age. Everything looks wrong, and everything looks better.", Closing = "If you have half of anything, bring it. I am an optimist about the other half." },
            new() { Villager = "sable", Opening = "A hoard under a cairn and a riddle on a stone. Someone out there has been busy, and it was not me, and that worries me.", Closing = "If you find one, tell me where. I would like to know where to avoid." },
            new() { Villager = "ione", Opening = "There is a lookout on the high ground where the sky opens right up. I have been twice, once for the view and once to find my lost glove.", Closing = "Go at dawn, if you go. It is the only time the lookout is honest." },
            new() { Villager = "halvard", Opening = "A thing I have learned from the lamp: the fish that live in the glass of the harbor are not the fish that come to the hook.", Closing = "Look for the legends in the weather. They only rise when it suits them." },
            new() { Villager = "bram", Opening = "A pair of hands at the bellows halves the work and doubles the quarrel. I would not part with either.", Closing = "Bring a friend to the quarry. The rock gives up quicker to two." },
            new() { Villager = "yarrow", Opening = "A kite hung on the inn sign for a week after the festival. Nobody has had the heart to take it down, and the inn has never looked finer.", Closing = "Stay for the next one. I will keep a room by the window." },
        ];

    private List<string> HarvestPages()
        =>
        [
            "Wanted: one scarecrow, used, in good humor. Crows have been seen sitting on the last one and holding a meeting.",
            "By the fish pond there is a sign that says: no legends before breakfast. Somebody has crossed out 'before breakfast'.",
            "The market board reads: seed cart on Mondays in spring, lamp cart on Tuesdays in the dark of the year, and a sixth cart that nobody has ever booked.",
            "Notes on the shore: the tide table is wrong on purpose, so that the ones who read it come to the beach early and see the sunrise.",
            "A recipe on the back of a seed packet: cream, sugar, one vanilla pod and a great deal of patience. Serves whoever is nearest.",
            "The hermit's gate sign reads: knock twice, bring tea, say nothing clever. The last word has been scratched over with a thumbnail.",
            "Rule of the ring: whoever steps inside leaves a gift. Whoever steps out takes one. Nobody has ever been seen to do the second.",
            "The old riddle stone says only: what you have been carrying is not what you thought. People walk away from it very thoughtful.",
            "Pinned to the ferry post: lost, one tackle box, green. Reward, whichever of the three finders is honest.",
            "A museum note in careful hand: a set is complete when the last piece is not the one you were looking for.",
            "A recipe in the margin of an almanac: cocoa, a pinch of salt, a lid, and the last of the snow from the sill.",
            "On a cart ticket: hours are the cart's own. Prices are the cart's own. Opinion of you is the cart's own and free.",
        ];

    private List<BottleInfo> HarvestBottles()
        =>
        [
            new() { Text = "I found half of a map in a hedge and the other half in a fish. I am sending the half from the hedge. The fish has asked to keep its half.", Gift = "map_fragment" },
            new() { Text = "My boat's bait bucket has gone feral. Please take a handful of what is left, before it takes the rest of the boat.", Gift = "river_shrimp", Count = 3 },
            new() { Text = "There is a stone in the dunes that asks a question every dawn. I answered it wrong, and the dunes have not let me forget.", Gift = "map_fragment" },
            new() { Text = "We saw a white fish under the ice that did not cast a shadow. The captain says it was a trick of the light. The cook has stopped eating fish." },
            new() { Text = "Be kind to the quiet ones, whether they are hermits or herons. They have been listening longer than we have been talking." },
            new() { Text = "I have lost the third of the three keys, and I am told the tide has it. If you find it, keep it, and do not open anything.", Gift = "spawn_bait" },
            new() { Text = "Today a glass sturgeon passed under the keel, slow as a church. I am sending its scale. I would send the fish, but it did not offer.", Gift = "sea_glass" },
            new() { Text = "Pick the wild garlic before the rain and the chestnuts after it. Nobody has ever regretted following that, and I am the proof." },
            new() { Text = "We found an old kite in the reeds with a note tied to the tail. The note says: fly me properly this time. We are trying." },
            new() { Text = "Left a cart at the crossroads for the wanderers who like to be unseen. They paid in curd bait and a story, and I came out ahead.", Gift = "curd_bait", Count = 3 },
            new() { Text = "I am told your valley has a ring of mushrooms that bids a visitor to dance. If it asks, say yes. It will not ask twice." },
            new() { Text = "Two sailors, one oar, and a fish bigger than the boat. We are sending the oar back in case somebody else has the other.", Gift = "glow_grub", Count = 2 },
        ];
}
