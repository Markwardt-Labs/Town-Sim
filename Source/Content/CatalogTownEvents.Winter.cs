namespace Markwardt.TownSim;

/// <summary>The town events of winter.</summary>
internal sealed partial class Catalog
{
    private IEnumerable<TownEventScene> WinterTownEvents()
        =>
        [
            Town("comet", "The Comet", Season.Winter, 12, 18, "ione", "unlock:safe_ward", 2, "A comet crossed the winter sky, and the hill watched it go.",
                [
                    Beat(0, "variant:0", "A new star has appeared low in the east, with a tail like a pale feather.", "say:ione|It was not on any chart. I checked three times, and then I checked the chart."),
                    Beat(0, "variant:1", "A long pale smear has crept across the winter dark, brighter each night.", "say:ione|A comet. A real one. I have waited eleven years to say that."),
                    Beat(3, "fact:comet_hill", "The whole town climbed the hill with blankets and soup, and watched the comet cross the sky together.", "ring:bench:4:mine_entrance:4", "rep:culture:14", "rep:hospitality:10", "give:star_shard:1", "fact:comet_seen"),
                    Beat(3, "fact:comet_lamps", "Lamps were hung on the plaza so the comet could be seen from the benches, and the town stayed up late.", "ring:stone_lantern:4:plaza:5", "rep:culture:10", "fact:comet_seen"),
                    Beat(3, "", "The comet crossed in a cloud, and a few saw a smear of light and thought it was a sneeze.", "rep:culture:2"),
                    Beat(4, "", "The comet has gone on its long way. The sky looks emptier for it.", "tidy"),
                ],
                "cassius lark", "The comet watch", "{host} is at the plaza with a spyglass and a very large star chart.", "{host} pointed the spyglass at nothing, then at something, and the plaza went quiet.",
                ["It will cross on the third night, and it will be brightest at midnight. Where do we watch it from?", "?fact:comet_seen|There was one in the old charts, nine years apart. It may be the same, or its daughter."],
                [Entry("+heart", "fact:comet_hill;points:40", "From the hill, all of us, with soup and blankets? A comet is better with company."),
                 Entry("laugh", "fact:comet_lamps;points:30", "From the plaza benches, with lamps? It is warmer, and everyone can come."),
                 Entry("wave", "fact:comet_alone;points:10", "From wherever we happen to be? The sky will do what it does.")],
                "A comet is the sky clearing its throat."),
            Town("blizzard_week", "Blizzard Week", Season.Winter, 5, 12, "halvard", "", 3, "A blizzard shut the valley for days, and the town kept together.",
                [
                    Beat(0, "variant:0", "A wall of white is coming down off the highlands, and the wind has a voice.", "say:halvard|Bring in the lamps, bring in the beasts and bring in each other."),
                    Beat(0, "variant:1", "The snow began at noon and has not stopped, and the lanes are drifting shut.", "say:halvard|Two feet since breakfast. I stopped counting at lunch."),
                    Beat(0, "variant:2", "The wind took the bell off the post, and the post with it.", "say:halvard|I will find the bell in spring. I will find the post in summer."),
                    Beat(3, "fact:blizzard_hall", "The town gathered in the hall and the tavern, with soup and stories, and nobody was cold.", "ring:torch:6:plaza:5", "rep:hospitality:18", "rep:safety:8", "fact:blizzard_kept"),
                    Beat(3, "fact:blizzard_fires", "A fire was kept on the plaza night and day, and every neighbor came to it in turn.", "ring:torch:4:plaza:4", "rep:hospitality:12", "rep:safety:6", "fact:blizzard_kept"),
                    Beat(3, "", "The blizzard lasted three days, and a few went hungry in their own houses.", "gold:-100"),
                    Beat(4, "", "The snow has stopped, the sky is blue and the town is digging itself out.", "tidy"),
                ],
                "yarrow juniper", "The shelter plan", "{host} is on the plaza with a shovel, waiting for the first flakes.", "{host} drew the plan for the blizzard in the snow with a stick.",
                ["The snow will be here by dark. We will need a place for everyone, and a fire, and the stew to go with it.", "?fact:blizzard_kept|We did this once. It was the best week of the winter. Do not tell the snow."],
                [Entry("+heart", "fact:blizzard_hall;points:40", "Open the hall and the tavern to everyone, with soup and a great many blankets? We sleep in rows, and we like it."),
                 Entry("laugh", "fact:blizzard_fires;points:30", "Keep a fire burning on the plaza, a watch at a time? A fire is a very small town."),
                 Entry("wave", "fact:blizzard_home;points:10", "Everyone stays in their own house? It is simple, and cold.")],
                "Snow is only the sky changing its mind slowly."),
            Town("winter_fever", "Winter Fever", Season.Winter, 15, 22, "odile", "", 2, "A winter fever went round the valley, and was seen to.",
                [
                    Beat(0, "variant:0", "A cough is going from door to door, and Odile has put a sign on her own that says: ask.", "say:odile|Results, I always say. It is only that the results are a little slow."),
                    Beat(0, "variant:1", "Three households sent word that they are in bed with a fever, and the tavern is half empty.", "say:odile|I have a tonic. I have two tonics. I have an opinion on a third."),
                    Beat(3, "fact:fever_clinic", "The sick were brought to the clinic and the school hall, and every cot was warm and every cup was full.", "rep:hospitality:12", "rep:safety:12", "fact:fever_beaten", "give:health_potion:2"),
                    Beat(3, "fact:fever_broth", "Every house sent broth to the sick, and the fever ran out in a week.", "rep:hospitality:16", "fact:fever_beaten"),
                    Beat(3, "", "The fever ran its course without help, and was bad in places.", "gold:-100"),
                    Beat(4, "", "The coughing has stopped, and the town smells of broth and lavender.", "tidy"),
                ],
                "elowen tobias", "The fever round", "{host} is at the well with a basket of small bottles.", "{host} counted her bottles twice and said the fever was nearly through.",
                ["It is the kind of fever that likes company. If we are not careful it will have the whole town in bed.", "?fact:fever_beaten|We beat it once. I do not like to say it, in case it is listening.", "@elowen Nettle and mint, if you can spare them."],
                [Entry("+heart", "fact:fever_clinic;points:40", "Bring the sick to one warm place, with cots and a nurse? It is the quickest way to stop it."),
                 Entry("laugh", "fact:fever_broth;points:40", "Every house sends broth? It is the oldest medicine, and it is the kindest."),
                 Entry("wave", "fact:fever_rest;points:10", "Everyone rests and waits it out? It will end. It will take a while.")],
                "A fever is only a quarrel the body is having with itself."),
        ];
}
