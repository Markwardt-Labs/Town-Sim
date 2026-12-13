namespace Markwardt.TownSim;

/// <summary>The drawings of the wardrobe's hairstyles, in the wardrobe's order.</summary>
internal sealed class HairBook
{
    /// <summary>Gets the styles; the first, bald, has no drawings.</summary>
    public IReadOnlyList<HairArt> Styles { get; } =
    [
        new(),

        // Buzz
        new()
        {
            Front =
            [
                "................",
                "................",
                ".....dddddd.....",
                "....ddmmdmmd....",
                "....d......d....",
                "....d......d....",
            ],
            Side =
            [
                "................",
                "................",
                ".....ddddd......",
                "....ddmmmd......",
                "....ddm.........",
                "....d..d........",
                "....d...........",
            ],
            Back =
            [
                "................",
                "................",
                ".....dmmmmd.....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                ".....dddddd.....",
            ],
        },

        // Short crop
        new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...mmddm.ddmd...",
                "...md......md...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...mmmmm.d......",
                "...mmmdm........",
                "...mmd.d........",
                "...dmd..........",
                "....d...........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmdd...",
                "...dmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dd..dd.....",
            ],
        },

        // Side part
        new()
        {
            Front =
            [
                ".......LLLm.....",
                ".....LLhhLmm....",
                "....LhLLmmmmm...",
                "...LLmmdmmmmd...",
                "...mmdddddmmd...",
                "...mm......dd...",
                "...md.......d...",
                "...d........d...",
            ],
            Side =
            [
                "......LLm.......",
                ".....LhhLmm.....",
                "....LhLmmmmm....",
                "...LmmmmddmmD...",
                "...mmmmd..d.....",
                "...mmmd.........",
                "...mmd.d........",
                "...dmd..........",
                "....d...........",
            ],
            Back =
            [
                "......LLLm......",
                ".....LhhLLmm....",
                "....LhLmmmmmm...",
                "...Lmmmmdmmmd...",
                "...mmmmmmdmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dd..dd.....",
            ],
        },

        // Messy
        new()
        {
            Front =
            [
                ".....L...L......",
                ".....LLhLLmm....",
                "...LLhLLLmmmm...",
                "...Lmmdmmmmmm...",
                "...Lmdmmmddmd...",
                "...mdd..d..dd...",
                "...m.......dd...",
                "...d........d...",
            ],
            Side =
            [
                ".....L..........",
                "....LLhLm.......",
                "...LhLLLmmmm....",
                "...Lmmdmmmmmm...",
                "...mmddmdddd....",
                "...dmmd.........",
                "...mdmm.........",
                "...dddd.........",
                "....d...........",
            ],
            Back =
            [
                ".....L...L......",
                ".....LLhLLmm....",
                "...LLhLLLmmmm...",
                "...Lmmmmmmmmm...",
                "...Lmmdmmmmmm...",
                "...mmddmmmdmd...",
                "...mmmmmmmmmd...",
                "...dmdmmmdmdd...",
                "....d.dd.ddd....",
            ],
        },

        // Spiky
        new()
        {
            Front =
            [
                ".....L...m......",
                "....LLL.Lmmm....",
                "....LhhLmmmm....",
                "....mmmmmmmm....",
                "....mdm.ddmd....",
                "....d......d....",
                "....d......d....",
            ],
            Side =
            [
                ".......L.m......",
                "...L.L.Lmmm.....",
                "....LhhLmmm.....",
                "...Lmmmmmmd.....",
                "...mmmmdd.......",
                "...mmmd.........",
                "...dm...........",
                "....d...........",
            ],
            Back =
            [
                ".....L...m......",
                "....LLL.Lmmm....",
                "....LhhLmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....dmmmmmmd....",
                ".....mdmdmd.....",
                ".....d.d.d......",
            ],
        },

        // Slicked back
        new()
        {
            Front =
            [
                "......LLLL......",
                ".....hhhLLm.....",
                "....LmdLmdmm....",
                "...LdmdLmdmmd...",
                "...md......dm...",
                "...d........d...",
                "...d........d...",
            ],
            Side =
            [
                ".....LLLL.......",
                "....LhhhLmm.....",
                "...LhdLmLmmm....",
                "...LLdLmdd......",
                "...Ldmdm........",
                "...mmd.d........",
                "...dm...........",
                "...dd...........",
            ],
            Back =
            [
                "......LLLL......",
                ".....hhhLLm.....",
                "....LmdLmdmm....",
                "...LdmdLmdmmd...",
                "...mdmdmmdmdd...",
                "...mdmdmmdmdd...",
                "...mmmmdmmddd...",
                "...dmmmdmmddd...",
                "....ddd.dd......",
            ],
        },

        // Bowl
        new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...dddddddddd...",
                "...md......md...",
                "...md......md...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmmm...",
                "...mmmmmddddd...",
                "...mmmmd........",
                "...mmmmd........",
                "...ddddd........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmdd...",
                "...dddddddddd...",
            ],
        },

        // Shaggy
        new()
        {
            Front =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...Lmmmdmmmmd...",
                "...Lmmd.mdmmd...",
                "...md......dm...",
                "...m........m...",
                "...m........m...",
                "...m........m...",
                "..d.d......d.d..",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmmm....",
                "...Lmmmmmdmmd...",
                "...Lmmmm.m.d....",
                "...Lmmmm........",
                "...mmmmd........",
                "...mmmmd........",
                "...mmd.d........",
                "...d.d..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...Lmmmdmmmmd...",
                "...LmmmmmdmmD...",
                "...mmmdmmmmmd...",
                "...mdmmmmdmmd...",
                "...mmdmmmmmdd...",
                "...mdmmdmmdmd...",
                "...d.mdd.dm.d...",
                "................",
            ],
        },

        // Bob
        new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...Lmddddmmmd...",
                "...Ld......dd...",
                "...Ld......dd...",
                "...L........d...",
                "...m........d...",
                "...mm......md...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmmm...",
                "...Lmmmmddd.....",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmm........",
                "...mmmmm........",
                "...ddddd........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dddddddddd...",
            ],
        },

        // Pixie
        new()
        {
            Front =
            [
                "................",
                ".....LLLLLm.....",
                "....LhhLLmmm....",
                "...Lmmmmmmmmd...",
                "...mmdddmmddd...",
                "...mm......md...",
                "...md.......d...",
                "...d............",
            ],
            Side =
            [
                "................",
                ".....LLLLm......",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...mmmmmdd......",
                "...mmmd.........",
                "...dmd.d........",
                "....d...........",
            ],
            Back =
            [
                "................",
                ".....LLLLLm.....",
                "....LhhLLmmm....",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....d....d.....",
            ],
        },

        // Long straight
        new()
        {
            Front =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...LLmmmdmmmd...",
                "...Lmdd..ddmd...",
                "...Ld......dd...",
                "...Ld......dd...",
                "...L........d...",
                "...L........d...",
                "...L........d...",
                "...Lm......md...",
                "...Lm......md...",
                "...mm......md...",
                "...d........d...",
            ],
            Behind =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...LLmmmmmmmm...",
                "...Lmmmm..d.....",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...mmmd.........",
                "...ddd..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...LLmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmdmmmmd...",
                "...mmmmdmmmmd...",
                "...dmmmmmmdmd...",
                "...ddddmddddd...",
            ],
        },

        // Long wavy
        new()
        {
            Front =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLLmmm....",
                "...LLmmmdmmmd...",
                "...Lmdd..ddmd...",
                "...Ld......dd...",
                "...Lm......md...",
                "...L........d...",
                "...Lm......md...",
                "...Lm......md...",
                "...L........d...",
                "...Lm......md...",
                "...mm......md...",
                "...d........d...",
            ],
            Behind =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "...dddddddddd...",
                "....dddddddd....",
                "...dddddddddd...",
                "...dddddddddd...",
                "....dddddddd....",
                "...dddddddddd...",
                "...dddddddddd...",
                "....dddddddd....",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...LLmmmmmmmm...",
                "...Lmdmm..d.....",
                "...Lmmmd........",
                "...Lmmd.........",
                "...Lmmd.........",
                "...Ldmmd........",
                "...Lmmd.........",
                "...Lmmd.........",
                "...Lmmmd........",
                "...mmmd.........",
                "...d.d..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLLmmm....",
                "...LLmmmmmmmd...",
                "...Lmdmmmmmmd...",
                "...LmmmmmmdmD...",
                "...LmmdmmmmdD...",
                "...Lmmdmmmmmd...",
                "...Lmmmmmmdmd...",
                "...LmmmmmmmmD...",
                "...Lmmdmmmdmd...",
                "...Lmmmmmmmmd...",
                "...mmmmdmmdmd...",
                "...d.d.dd.d.d...",
            ],
        },

        // Ponytail
        new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...LLmmmmdmmd...",
                "...mmddddmmmd...",
                "...md......dd...",
                "...d........daa.",
                "...d........dLm.",
                "............Lmm.",
                "............mmd.",
                "............d...",
                "............d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...ammmm.d......",
                "...Lmmdm........",
                ".LLmmd.d........",
                ".Lmdmd..........",
                ".Lmm.d..........",
                "...Ld...........",
                "...Ld...........",
                "...md...........",
                "...dd...........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...mmmmaamdmd...",
                "...mmmLLmmdmd...",
                "...mmLhmmmdmd...",
                "...dmLmmmmdmd...",
                "....dLmmmmdd....",
                ".....Lmmmdd.....",
                ".....Lmmmmd.....",
                "......mmmd......",
                ".......md.......",
            ],
        },

        // Twin tails
        new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...LmmmmdmmmD...",
                "...amdd..ddma...",
                "...Ld......dm...",
                ".LLmd......dmmd.",
                ".Lmm........mmd.",
                ".Lmd........dmd.",
                "...L........d...",
                "...L........d...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...mmamm.d......",
                "...mmmmd........",
                "...mLmdd........",
                "...dLmmd........",
                "....Lmd.........",
                "....Lmd.........",
                "....md..........",
                "................",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...LmmmmdmmmD...",
                "...ammmmdmmma...",
                "...Lmmmmdmmmm...",
                ".LLmdmmmdmmdmmd.",
                ".Lmmdmmmdmmdmmd.",
                ".Lmd.dddddd.dmd.",
                "...Ld......dd...",
                "...Ld......dd...",
                "...dd......dd...",
            ],
        },

        // Bun
        new()
        {
            Front =
            [
                "......LLmm......",
                "......maam......",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...md......dd...",
                "...d........d...",
                "...d........d...",
            ],
            Side =
            [
                "....Lmm.........",
                "....maammm......",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...mmmmm.d......",
                "...mmmdm........",
                "...dmd.d........",
                "....d...........",
            ],
            Back =
            [
                "......LLmm......",
                ".....LhLmmd.....",
                "....LLmaammm....",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "....dmmmmmmd....",
                ".....dddddd.....",
            ],
        },

        // Braid
        new()
        {
            Front =
            [
                ".......LLLm.....",
                ".....LLhhLmm....",
                "....LhLLmmmmm...",
                "...LLmmdmmmmd...",
                "...mmdddddmmd...",
                "...mm......dd...",
                "...md.......d...",
                "...d........d...",
                "................",
                "...Lm...........",
                "...dL...........",
                "...Lm...........",
                "...dL...........",
                "...Lm...........",
                "...aa...........",
                "...Lm...........",
            ],
            Side =
            [
                "......LLm.......",
                ".....LhhLmm.....",
                "....LhLmmmmm....",
                "...LmmmmddmmD...",
                "...mmmmd..d.....",
                "...mmmd.........",
                "...mmd.d........",
                "...dmd..........",
                "...Lm...........",
                "...dL...........",
                "...Ld...........",
                "...dm...........",
                "...Ld...........",
                "...dm...........",
                "...a............",
                "...L............",
            ],
            Back =
            [
                "......LLLm......",
                ".....LhhLLmm....",
                "....LhLmmmmmm...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmddddmdd...",
                "....dmLhmmdd....",
                "......dLmm......",
                "......Lmmd......",
                "......dLmm......",
                "......Lmmd......",
                "......dLmm......",
                ".......aa.......",
                ".......Lm.......",
            ],
        },

        // Curly
        new()
        {
            Front =
            [
                ".....L.Lm.m.....",
                "....LLLLmLmm....",
                "...LhLhhmLmdm...",
                "...LdmmdLmmdd...",
                "...mm.md.mddm...",
                "...Ld......dd...",
                "...m........m...",
                "...L........d...",
                "...d........d...",
            ],
            Side =
            [
                "....m.Lmmm......",
                "...LhLLmmmm.....",
                "...Lmhhmmmmm....",
                "...LmdLmmddd....",
                "...mLmdm.d......",
                "...LmLmd........",
                "...mmmdm........",
                "...LmLd.........",
                "...ddd..........",
                "....d...........",
            ],
            Back =
            [
                ".....L.Lm.m.....",
                "....LLLLmLmm....",
                "...LhLhhmLmdm...",
                "...LdmmdLmmdd...",
                "...mLmmmmdLmd...",
                "...LdLmdmmmLd...",
                "...mmdmmLmdmd...",
                "...LdmmdmmLdd...",
                "...mdmdmmdmdd...",
                "....dd..d.dd....",
            ],
        },
    ];
}
