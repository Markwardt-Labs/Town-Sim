namespace Markwardt.TownSim;

/// <summary>The town events of summer.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<TownEventScene> SummerTownEvents()
        =>
        [
            Town("harvest_blight", "Harvest Blight", Season.Summer, 10, 18, "marigold", "unlock:hosp_events", 3, "A blight crossed the fields, and the town chose how to meet it.",
                [
                    Beat(0, "variant:0", "A grey spot has come up on the leaves in the far rows, and it is spreading toward the farm.", "say:marigold|Do not touch the grey. Do not even look at it for long."),
                    Beat(0, "variant:1", "The beans in the east rows have gone limp overnight, and the smell is sweet and wrong.", "say:marigold|Sweet rot. I know it. I wish I did not."),
                    Beat(0, "variant:2", "A pale mold is creeping along the irrigation ditch, and every leaf it touches curls.", "say:marigold|It follows the water. Keep the cans out of the ditch."),
                    Beat(3, "fact:blight_burn", "The infected rows were burned at dawn, and the rest of the fields came through clean.", "rep:safety:8", "rep:prosperity:8", "fact:blight_beaten"),
                    Beat(3, "fact:blight_share", "Seed and stores from the sound farms went to the sick ones, and every bed was saved but one.", "rep:hospitality:14", "give:parsnip_seeds:6", "fact:blight_beaten"),
                    Beat(3, "", "The blight ate through the east rows before anyone could stop it. Prices at the cart went up.", "gold:-250", "ware:wheat_seeds:60", "fact:blight_lost"),
                    Beat(4, "", "The blight has burned itself out. The grey rows are plowed under, and the soil is waiting.", "fact:blight_remembered"),
                ],
                "hazel elowen", "The blight council", "{host} is calling a few to the farm fence to look at the leaves.", "{host} walked the town round the grey rows and said what she thought was best.",
                ["It is in the beans, the peas and a corner of the pumpkins. I have seen it twice in my life.", "?fact:blight_remembered|The last time we burned and shared and mended. This time we have a choice, and I am afraid of it.", "@elowen I have a tincture that slows it. I do not have enough."],
                [Entry("+heart", "fact:blight_burn;points:40", "Burn every infected row at dawn? It costs the crop, and it saves the rest of the fields."),
                 Entry("laugh", "fact:blight_share;points:40", "Share what the sound farms have, seed and stores, with the sick ones? A town is a very large larder, if it is willing."),
                 Entry("wave", "fact:blight_wait;points:10", "Wait for a hot spell to burn it out? It may. It may not.")],
                "A blight is only a very hungry argument. It ends when it has nothing left to say."),
            Town("travelling_fair", "Travelling Fair", Season.Summer, 4, 10, "samira", "unlock:cult_fair", 3, "A travelling fair pitched on the green, and the town was talked of.",
                [
                    Beat(0, "variant:0", "A line of painted wagons is rolling in from the coast road, with a drum and a very loud flute.", "say:samira|A fair! Hold your coin purses and your hats."),
                    Beat(0, "variant:1", "A fair has come over the ridge: ten wagons, a tent the size of a barn and a man on stilts.", "say:samira|Stilts. That man will need a very high bill."),
                    Beat(0, "variant:2", "Handbills fly ahead of a fair coming up the river road, promising a bear, a bell and a bargain.", "say:samira|Whatever is true in a handbill is the bargain."),
                    Beat(3, "fact:fair_hosted", "The fair pitched on the green, and every lamp on the plaza stayed lit till midnight.", "ring:bunting_post:8:plaza:5", "ring:market_stall:2:plaza:4", "rep:culture:15", "rep:prosperity:10", "rep:renown:8", "ware:honey_cake:120", "fact:fair_came"),
                    Beat(3, "fact:fair_toll", "The fair pitched on the road outside town, and half the valley walked out to see it.", "rep:renown:6", "gold:150", "fact:fair_came"),
                    Beat(3, "", "The fair rolled on to the next valley, and left only a few ribbons on the plaza fence.", "rep:culture:2"),
                    Beat(4, "", "The wagons are gone, and the green is trampled flat. A ribbon is still tied to the well.", "tidy"),
                ],
                "teasel lark juniper", "The fair's bargain", "{host} is by the market with a hand bill and a very cautious smile.", "{host} read the fair's handbill aloud, and the plaza made up its own mind.",
                ["The fair wants a place to pitch. It will pay a small fee, and take a good deal of attention.", "?fact:fair_came|They were here once before. They remember the plaza. They remember the pie.", "@lark I will play, if they bring their own drum."],
                [Entry("+heart", "fact:fair_hosted;points:40", "Let them pitch on the green, lamps and all? The town gets a fair, and the fair gets a story."),
                 Entry("laugh", "fact:fair_toll;points:30", "Let them pitch outside the town and charge a toll at the road? The coin is small, and the crowd is still good."),
                 Entry("wave", "fact:fair_decline;points:10", "Send them on? A fair is a great deal of mud, if it is wet.")],
                "A fair is the world, folded small and sold in pieces."),
            Town("drought", "Dry Summer", Season.Summer, 14, 22, "hazel", "unlock:prosp_fair", 3, "A dry summer parched the valley, and the town found water.",
                [
                    Beat(0, "variant:0", "No rain has fallen for nine days, and the brooks are bones.", "say:hazel|The cows are lowing at the troughs. The troughs are just lowing back."),
                    Beat(0, "variant:1", "The pond has drawn back from its banks, and the reeds stand on dry mud.", "say:hazel|The pond has a beach. I do not like it."),
                    Beat(0, "variant:2", "The well bucket comes up half empty, and the farm cans are the same.", "say:hazel|I have started naming every bucket. It makes them feel important."),
                    Beat(3, "fact:drought_well", "A new well was dug beside the old and struck water at twenty feet. The whole town queued with buckets.", "ring:wooden_bucket:5:well:3", "rep:prosperity:12", "rep:hospitality:8", "fact:drought_beaten"),
                    Beat(3, "fact:drought_ration", "The rationed water lasted, and the town got through on a cup a day for each.", "rep:hospitality:10", "fact:drought_beaten"),
                    Beat(3, "", "The wells ran low and the beds went brown. The rain came in the end, too late to be thanked.", "gold:-200", "fact:drought_lost"),
                    Beat(4, "", "The first rain fell last night, and the whole town stood in it.", "tidy"),
                ],
                "marigold finn", "The water meeting", "{host} is at the well with a rope and a very long face.", "{host} dropped a stone into the well and listened, and the town went home quiet.",
                ["The well is down by a third. The pond is down by a half. The rain is, as far as I can tell, avoiding us.", "?fact:drought_beaten|We dug through this once before. It was not fun. It was worth it."],
                [Entry("+heart", "fact:drought_well;points:40", "Dig a second well, with everyone's gold and spades? It is a hard week's work, and it will outlast the drought."),
                 Entry("laugh", "fact:drought_ration;points:30", "Ration the water, a cup a day, and wait? It is cheap, and it needs everyone to keep a promise."),
                 Entry("wave", "fact:drought_pray;points:10", "Trust the sky? It has been wrong before. It may be wrong again, in our favor.")],
                "A well is only a hole that learned patience."),
            Town("wildfire", "Grass Fire", Season.Summer, 21, 27, "sable", "", 2, "A grass fire ran toward the town, and a firebreak was cut.",
                [
                    Beat(0, "variant:0", "A thread of smoke is rising from the dry grass at the forest edge, and the wind is toward town.", "say:sable|Smoke at the treeline. If it runs, it runs fast."),
                    Beat(0, "variant:1", "A lightning strike last night set the heath alight, and the glow is on the ridge.", "say:sable|Dry as tinder, every blade. I do not like this wind."),
                    Beat(3, "fact:fire_break", "A firebreak of turned earth stopped the flames at the forest edge, and the whole town stood in it with buckets.", "ring:wooden_bucket:6:forest_edge:5", "rep:safety:14", "fact:fire_beaten"),
                    Beat(3, "fact:fire_water", "The wells were drawn dry to wet the fences, and the flames died on the wet grass.", "rep:safety:8", "rep:hospitality:6", "fact:fire_beaten"),
                    Beat(3, "", "The fire ran through the edge and took two fences and a shed before the wind turned.", "gold:-150", "fact:fire_lost"),
                    Beat(4, "", "The smoke has cleared, and the black ground is already green at the edges.", "tidy"),
                ],
                "bram halvard", "The firebreak plan", "{host} is at the forest edge, walking a line in the grass with his boot.", "{host} walked the line of the firebreak and said where each person should stand.",
                ["A fire in the grass is not a fire in a house. It runs. We have until dusk, no longer.", "@bram I will bring the shovels. I will not bring the speeches."],
                [Entry("+heart", "fact:fire_break;points:40", "Cut a firebreak, a strip of turned earth between the fire and the town? It is spadework, and it works."),
                 Entry("laugh", "fact:fire_water;points:30", "Wet the fences and the roofs with buckets? A great many hands, and a great deal of water."),
                 Entry("wave", "fact:fire_wait;points:10", "Wait and watch the wind? The wind decides most things.")],
                "A fire has no memory, only an appetite."),
        ];
}
