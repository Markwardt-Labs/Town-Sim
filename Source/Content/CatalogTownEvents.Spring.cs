namespace Markwardt.TownSim;

/// <summary>The town events of spring.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<TownEventScene> SpringTownEvents()
        =>
        [
            Town("spring_flood", "Spring Flood", Season.Spring, 7, 14, "finn", "unlock:ren_flood", 3, "The spring flood came down and was met.",
                [
                    Beat(0, "variant:0", "Meltwater is out of the hills and the river is brown and fast. The harbor bell has rung twice.", "say:finn|The river will be over the green by the weekend if nobody does a thing about it."),
                    Beat(0, "variant:1", "A warm rain on the snow has the brooks running over their planks.", "say:finn|Two brooks over their planks before breakfast. That is not a good sign."),
                    Beat(0, "variant:2", "The ice went out upstream all at once, and a drowned fence rail came down past the pond.", "say:finn|Things are floating by that were never meant to float."),
                    Beat(3, "fact:flood_walled", "The sandbag wall holds. The water stands against it all day and goes down at dusk.", "ring:hay_bale:8:pond:5", "rep:safety:12", "fact:flood_held"),
                    Beat(3, "fact:flood_evacuate", "The water takes the low yards, but the cellars were empty and nobody was caught.", "mud:pond:5", "rep:hospitality:8"),
                    Beat(3, "", "The river tops its banks and runs through the lower lanes. Mud lies over everything.", "mud:pond:6", "gold:-200", "fact:flood_hurt"),
                    Beat(4, "", "The water has gone down. What it left behind is the town's to dig out.", "mend", "tidy", "fact:flood_remembered"),
                ],
                "elowen marigold hazel", "The flood meeting", "{host} is calling the town to the plaza to talk over the river.", "{host} laid out what the town could do about the river, and most had an opinion.",
                ["The river is up by a hand since breakfast, and it has the look of something that means it. We have three days.", "?variant:0|Upstream they say it is only the first of the melt. The second is on its way.", "?variant:2|The ice is out all at once. That is the worst kind of spring.", "@marigold My lower beds are two feet from the bank. I will not say what I think of that."],
                [Entry("+heart", "fact:flood_plan_wall;points:40", "Build a wall of sandbags along the bank? Hay and burlap, a crew, and three days. It can be done, and it is the only thing that stops the water."),
                 Entry("laugh", "fact:flood_evacuate;points:30", "Move the stores and the little ones up the hill and let the water have the lanes? It costs nothing but a lot of carrying, and nobody is in the cellars when it comes."),
                 Entry("wave", "fact:flood_trust;points:10", "Trust the bank? It has held every year but the bad ones. Hm. Well. It is a choice.")],
                "Whatever we choose, choose it today. The river does not wait for a vote."),
            Town("founders_day", "Founders' Day", Season.Spring, 1, 3, "rowan", "year:2", 2, "Founders' Day was kept, and the first bench was sat on again.",
                [
                    Beat(0, "variant:0", "A banner of the town's first year is hung on the green. Rowan has sanded the first bench.", "ring:banner:4:plaza:4", "say:rowan|One bench. One lamp. And now all this. I try not to take the credit."),
                    Beat(0, "variant:1", "The old tools are laid out on a table on the green, each with a card.", "ring:banner:3:plaza:4", "say:rowan|Every tool on that table built something. Come and look."),
                    Beat(3, "fact:founders_feast", "The founders' feast ran past dark, and the whole town said its own name in one breath.", "rep:hospitality:10", "rep:culture:6", "fact:founders_kept"),
                    Beat(3, "fact:founders_plaque", "A brass plaque went up by the bench with every neighbor's name, newest at the bottom.", "rep:culture:12", "fact:founders_kept"),
                    Beat(3, "", "The day passed quietly, with a toast at the tavern and an early night.", "rep:culture:3"),
                    Beat(4, "", "The banners are folded away, and the bench is sat on again.", "tidy"),
                ],
                "juniper bram pell", "Founders' Day plans", "{host} is on the green with a list of what the founders' day should be.", "{host} read out the founders' day list, and the green agreed with most of it.",
                ["The town is a year older, and so is the bench. We should say so. Out loud, on the green.", "?year:3|This is not the first. It is the third, and the bench has started to lean.", "@juniper I will cook, if somebody else counts the plates."],
                [Entry("+heart", "fact:founders_feast;points:40", "A feast on the green for everyone? Long tables, one pot per house. That would say it properly."),
                 Entry("laugh", "fact:founders_plaque;points:30", "A plaque with every name? Brass is forever, or near enough, and a name is the best thing to put on it."),
                 Entry("wave", "fact:founders_quiet;points:10", "A quiet toast? Fair. Some things are best said in a low voice.")],
                "The town's first year did not need a speech. Neither does its fifth."),
            Town("crow_parade", "Crow Parade", Season.Spring, 18, 25, "marigold", "", 2, "The crows came and were turned from the seedlings.",
                [
                    Beat(0, "variant:0", "Crows have settled on every fence post in the valley, and not one of them is looking at the sky.", "say:marigold|They are counting my seedlings. I can see them counting."),
                    Beat(0, "variant:1", "A great black cloud of crows came over the ridge at dawn and settled on the farm like a coat.", "say:marigold|I would swear they bowed to me. That was not respect."),
                    Beat(3, "fact:crow_scarecrows", "The scarecrows held the rows, and the crows sat in the oaks looking affronted.", "ring:scarecrow:6:farm:6", "rep:prosperity:10", "fact:crows_turned"),
                    Beat(3, "fact:crow_feast", "The crows ate the seed corn left out for them and flew off in a good mood.", "rep:hospitality:6", "give:wheat_seeds:3"),
                    Beat(3, "", "The crows took a third of the new rows and left their opinion on the fence.", "gold:-100"),
                    Beat(4, "", "The crows are gone to the hills. The fence is sticky, but the beds are still there.", "tidy"),
                ],
                "hazel wren", "The crow parade", "{host} is standing at the farm fence, counting crows.", "{host} counted the crows twice and got two different answers.",
                ["Four hundred crows, or forty that are very busy. Either way my seedlings are in danger.", "?fact:crows_turned|Last time the scarecrows held. They are in the shed, and they look smug."],
                [Entry("+heart", "fact:crow_scarecrows;points:40", "Scarecrows in every row, straw and old coats? The crows are afraid of nothing but a man in a hat."),
                 Entry("laugh", "fact:crow_feast;points:30", "Leave out a field of seed corn for them? A well-fed crow is a polite crow."),
                 Entry("wave", "fact:crow_nothing;points:10", "Wait and see? The crows may be only passing. They may not.")],
                "A crow remembers a face for ten years. Mind how you look at them."),
        ];
}
