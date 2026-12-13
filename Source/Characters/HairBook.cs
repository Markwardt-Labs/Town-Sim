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
                ".....dmmmmd.....",
                "....dmmdmmmd....",
                "....dmmmmmmd....",
            ],
            Side =
            [
                "................",
                "................",
                ".....dmmmd......",
                "....dmmmmmd.....",
                "...ddmmmdd......",
                "...ddmd.........",
                "...dd...........",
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
                "...Lmmmmmmmmd...",
                "...mmmmd.mmmd...",
                "...mm......mm...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...mmmmmmmd.....",
                "...mmmmm........",
                "...mmmmd........",
                "...dmmd.........",
                "....dd..........",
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
                "...Lmmmmdmmmd...",
                "...mmmmm...md...",
                "...mm......mm...",
            ],
            Side =
            [
                "......LLm.......",
                ".....LhhLmm.....",
                "....LhLmmmmm....",
                "...Lmmmmddmm....",
                "...mmmmmmmmd....",
                "...mmmmm........",
                "...mmmmd........",
                "...dmmd.........",
                "....dd..........",
            ],
            OtherSide =
            [
                "......LLm.......",
                ".....LhLLmm.....",
                "....LddddddL....",
                "...Lmmhhmmmd....",
                "...mmmmmmd......",
                "...mmmmm........",
                "...mmmmd........",
                "...dmmd.........",
                "....dd..........",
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
                "...mmmd.mmmmd...",
                "...mm......mm...",
            ],
            Side =
            [
                ".....L..........",
                "....LLhLm.......",
                "...LhLLLmmmm....",
                "...Lmmdmmmmmm...",
                "...mmddmmdmd....",
                "...dmmdm........",
                "...mdmmd........",
                "...ddmd.........",
                "....d.d.........",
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
                "....mmmd.mdm....",
                "....mm....mm....",
            ],
            Side =
            [
                ".......L.m......",
                "...L.L.Lmmm.....",
                "....LhhLmmm.....",
                "...Lmmmmmmdd....",
                "...mmmmmmdd.....",
                "...mmmmd........",
                "...dmmd.........",
                "....dd..........",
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
                "...mm......mm...",
                "...mm......mm...",
            ],
            Side =
            [
                ".....LLLL.......",
                "....LhhhLmm.....",
                "...LhdLmLmmm....",
                "...LLdLmdd......",
                "...Ldmdm........",
                "...mmdmm........",
                "...dmmd.........",
                "...ddd..........",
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
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mm......mm...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmm....",
                "...mmmmmmmmm....",
                "...mmmmmmmmd....",
                "...mmmmd........",
                "...mmmmd........",
                "...dddd.........",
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
                "...Lmmmmmdmmd...",
                "...Lmmdmmmmmd...",
                "...Lmm.mm.mmd...",
                "...Lm......md...",
                "...Lm......md...",
                "...d.d....d.d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmmm....",
                "...Lmmmmmdmm....",
                "...Lmmmmmmmd....",
                "...Lmmmmm.md....",
                "...Lmmmm........",
                "...mmmmd........",
                "...mmmmd........",
                "...d.d.d........",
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
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lm......md...",
                "...Lm......md...",
                "...Lm......md...",
                "...dd......dd...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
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
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmm...md...",
                "...mm......mm...",
            ],
            Side =
            [
                "................",
                ".....LLLLm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmd....",
                "...mmmmmmmmd....",
                "...mmmmm.md.....",
                "...mmmd.........",
                "...dmd..........",
                "....d...........",
            ],
            OtherSide =
            [
                "................",
                ".....LLLLm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmd....",
                "...mmmmmmmd.....",
                "...mmmmm........",
                "...mmmd.........",
                "...dmd..........",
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
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmm..mmmd...",
                "...Lm......md...",
                "...Lm......md...",
                "...Lm......md...",
                "...Lm......md...",
                "...Lm......md...",
                "...mm......md...",
                "...dd......dd...",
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
                "...LLmmmmmmm....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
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
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmm..mmmd...",
                "...Lm......md...",
                "...mL......dm...",
                "...Lm......md...",
                "...mL......dm...",
                "...Lm......md...",
                "...mm......md...",
                "...d.d....d.d...",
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
                "...LLmmmmmmm....",
                "...Lmdmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmd........",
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
                "...LLmmmmmmmd...",
                "...Lmmmmmdmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmm..mmdaa.",
                "...mm......mdLm.",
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
                "...Lmmmmmmmd....",
                "...ammmmmmmd....",
                "...Lmmmmm.md....",
                ".LLmmmd.........",
                ".Lmdmmd.........",
                ".Lmmd...........",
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
                "...Lmmmmmmmmd...",
                "..aLmmmmmmmmda..",
                ".LLmmmmmmmmmmmd.",
                ".Lmmmmmmmmmmmmd.",
                ".Lmm........mmd.",
                ".Lmm........mmd.",
                ".mmm........mmd.",
                "..Lm........md..",
                "..mm........mm..",
                "..d..........d..",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmd....",
                "...mmammmmmd....",
                "...mmmmmmmmd....",
                "...mLmdd........",
                "...dLmmd........",
                "....Lmd.........",
                "....Lmd.........",
                "....md..........",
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
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmm....mm...",
                "...mm......mm...",
            ],
            Side =
            [
                "....Lmm.........",
                "....maammm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmd....",
                "...mmmmmmmmd....",
                "...mmmmd.md.....",
                "...dmmd.........",
                "....dd..........",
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
                "...LLmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmmdmmmd...",
                "...Lmmmm..mmd...",
                "...Lm......md...",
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
                "...Lmmmmddmm....",
                "...mmmmmmmmd....",
                "...mmmmm.md.....",
                "...mmmd.........",
                "...dmmd.........",
                "....dLm.........",
                ".....dL.........",
                ".....Lmd........",
                "......dL........",
                "......Lmd.......",
                ".......aa.......",
                ".......Lm.......",
                "........d.......",
            ],
            OtherSide =
            [
                "......LLm.......",
                ".....LhhLmm.....",
                "....LhLmmmmm....",
                "...Lmmmmddmm....",
                "...mmmmmmmmd....",
                "...mmmmm........",
                "...mmmd.........",
                "...dmd..........",
                "....d...........",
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
                "...dmmmmmddmd...",
                "....dmdmmLhmd...",
                ".........dLmm...",
                "..........Lmmd..",
                "...........dL...",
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
                "...LmLmmmdLmd...",
                "...mLmdmLmdmd...",
                "...LmLm..mLmd...",
                "...mL......Lm...",
                "...Lm......mL...",
                "...dm......md...",
            ],
            Side =
            [
                "....m.Lmmm......",
                "...LhLLmmmm.....",
                "...Lmhhmmmmm....",
                "...LmdLmmmmd....",
                "...mLmdmmLmd....",
                "...LmLmdm.m.....",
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
