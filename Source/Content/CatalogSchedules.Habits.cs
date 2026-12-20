namespace Markwardt.TownSim;

/// <summary>What each villager likes to do with a day, and who they like to do it with.</summary>
internal sealed partial class Catalog
{
    private HabitInfo Taste(string id, string tags, Chronotype chronotype, int sociability, string friends)
        => new() { Id = id, Tags = Words(tags), Chronotype = chronotype, Sociability = sociability, Friends = Words(friends) };

    private List<HabitInfo> Tastes()
        =>
        [
            Taste("rowan", "building crafting nature gossip", Chronotype.Steady, 60, "bram orrin tamsin"),
            Taste("marigold", "farming herbs trading gossip nature cooking", Chronotype.EarlyBird, 80, "elowen hazel linden"),
            Taste("bram", "mining crafting building games writing", Chronotype.Steady, 40, "rowan orrin sable"),
            Taste("sable", "fighting hiking history", Chronotype.EarlyBird, 45, "bram isolde wren"),
            Taste("finn", "fishing weather calm tea gossip", Chronotype.EarlyBird, 55, "halvard ivar dace"),
            Taste("elowen", "herbs foraging tea nature healing reading", Chronotype.Steady, 45, "marigold brindle fenna"),
            Taste("juniper", "cooking gossip music games trading", Chronotype.Steady, 90, "lark mags hazel"),
            Taste("cassius", "reading history writing games gossip", Chronotype.NightOwl, 50, "ione ansel odile"),
            Taste("hazel", "animals farming cooking gossip", Chronotype.EarlyBird, 65, "wren marigold juniper"),
            Taste("tamsin", "tinkering crafting games trading building", Chronotype.NightOwl, 55, "rowan odile pell"),
            Taste("wren", "animals hiking nature calm", Chronotype.EarlyBird, 50, "hazel sable linden"),
            Taste("orrin", "mining building crafting games calm", Chronotype.Steady, 35, "bram rowan ivar"),
            Taste("samira", "trading gossip hiking music cooking", Chronotype.Steady, 85, "pell lark ottoline mags"),
            Taste("ione", "stargazing reading weather writing tea", Chronotype.NightOwl, 40, "cassius halvard ansel"),
            Taste("lark", "music gossip games art tea", Chronotype.NightOwl, 90, "juniper samira teasel"),
            Taste("odile", "brewing herbs foraging tinkering reading", Chronotype.NightOwl, 35, "tamsin cassius elowen"),
            Taste("teasel", "crafting gossip art tea trading", Chronotype.Steady, 70, "lark rue juniper"),
            Taste("halvard", "weather stargazing sailing fishing calm", Chronotype.NightOwl, 25, "finn ione dace"),
            Taste("yarrow", "healing tea gossip calm herbs", Chronotype.Steady, 60, "hilde fenna teasel"),
            Taste("pell", "hiking gossip trading", Chronotype.EarlyBird, 85, "samira tamsin lark"),
            Taste("soot", "mining weather calm", Chronotype.NightOwl, 20, "pyra varga orrin"),
            Taste("varga", "crafting tinkering building", Chronotype.Steady, 40, "pyra rue soot"),
            Taste("pyra", "cooking crafting gossip", Chronotype.Steady, 65, "varga soot juniper"),
            Taste("mags", "trading games gossip writing", Chronotype.Steady, 75, "juniper samira isolde"),
            Taste("tobias", "healing herbs reading calm", Chronotype.Steady, 35, "hilde fenna yarrow"),
            Taste("isolde", "fighting sailing games gossip music", Chronotype.NightOwl, 85, "sable mags lark"),
            Taste("brisa", "foraging hiking nature fighting", Chronotype.EarlyBird, 30, "ivar wren ottoline"),
            Taste("ivar", "fishing calm weather tea", Chronotype.Steady, 30, "finn brisa halvard"),
            Taste("hilde", "healing herbs cooking tea animals", Chronotype.EarlyBird, 55, "yarrow tobias hazel"),
            Taste("brindle", "herbs foraging cooking tea nature", Chronotype.Steady, 45, "elowen fenna marigold"),
            Taste("fenna", "healing herbs tea nature", Chronotype.Steady, 40, "elowen brindle tobias"),
            Taste("ottoline", "trading gossip games", Chronotype.Steady, 70, "samira brisa mags"),
            Taste("ansel", "hiking history art writing stargazing", Chronotype.Steady, 50, "cassius ione sable"),
            Taste("linden", "nature animals herbs calm", Chronotype.EarlyBird, 40, "marigold wren elowen"),
            Taste("dace", "fishing sailing weather calm tea", Chronotype.Steady, 50, "finn halvard ivar"),
            Taste("rue", "crafting art tea gossip", Chronotype.Steady, 55, "teasel varga pyra"),
        ];
}
