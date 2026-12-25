namespace Markwardt.TownSim;

/// <summary>The drawings of the wardrobe's hairstyles, in the wardrobe's order.</summary>
internal sealed class HairBook
{
    private readonly HairArt[] classic =
    [
        new(),

        // Buzz
        new()
        {
            Front =
            [
                "................",
                "................",
                ".....mmmmmm.....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....d......d....",
            ],
            Side =
            [
                "................",
                "................",
                ".....mmmmm......",
                "....dmmmmmm.....",
                "....dmmmmmm.....",
                "....dmmm........",
                "....dmm.........",
                "....dm..........",
                "....dd..........",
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
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....dddddddd....",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...mmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dddddd.....",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...mmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dddddd.....",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...mmdmmdmmdd...",
                "....dmdmddmd....",
                ".....ddddddd....",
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
                "...dmmd.........",
                "....ddd.........",
                ".....dd.........",
                "......d.........",
            ],
            Back =
            [
                ".....L...m......",
                "....LLL.Lmmm....",
                "....LhhLmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmd....",
                "....dmmmmmmd....",
                "....mdmdmdmd....",
                ".....dddddd.....",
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
                "...LLmmmmmmm....",
                "...Lmmmmmmmm....",
                "...LmddmmmmL....",
                "...Lmmmd........",
                "...mmddm........",
                "...mmmd.........",
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...dmmmdmmddd...",
                "....ddmdmddd....",
                ".....dddddd.....",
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
                ".....dd.........",
                "......d.........",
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
                "...mmmmmmmmdd...",
                "...mmmmmmmmdd...",
                "...dddddddddd...",
                ".....dddddd.....",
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
                "...d.ddd........",
                "......d.........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...mmmmdmmdmd...",
                "...mmdmmmmdmd...",
                "...mmdmmdmmmd...",
                "...dmmmmdmmdd...",
                "....dmdmmdmd....",
                "....d..d...d....",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...mmmmmmmmdd...",
                "....dmdmmdmd....",
                "....dddddddd....",
                ".....dddddd.....",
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
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmdmmmmmd...",
                "...Lmmdmmmdmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmmmmmmd...",
                "...Lmmdmmmmmd...",
                "...mmmdmmmdmd...",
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
                "...mL......dm...",
                "...Lm......md...",
                "..Lmm......mmd..",
                "..Lmm......mmd..",
                "...mL......dm...",
                "...Lm......md...",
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
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "..dddddddddddd..",
                "..dddddddddddd..",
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
                "..Lmmmmd........",
                "..Lmmmmd........",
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
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmdmmmmdmd...",
                "...Lmmdmmdmmd...",
                "...Lmmdmmdmmd...",
                "..Lmmdmmmmdmmd..",
                "..Lmmdmmmmdmmd..",
                "...Lmmdmmdmmd...",
                "...mmmdmmdmmd...",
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
                "............mmd.",
                "............mmd.",
                "............md..",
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
                ".Lmmddd.........",
                "...Lddd.........",
                "...Ld.d.........",
                "...md...........",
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
                "...dmLmmmmdmd...",
                "....dLmmmmdd....",
                ".....Lmmmmd.....",
                "......Lmmd......",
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
                "...aammmmmmd....",
                "..aaammmmmmd....",
                ".LLmmmdd........",
                "LhhmLmmd........",
                "LhmmLmmd........",
                "LmmmLmd.........",
                "LmmLmmd.........",
                ".dmmLmd.........",
                "..dddd..........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmdmmmd...",
                "...ammmmdmmma...",
                "...Lmmmmdmmmm...",
                ".LLmdmmmdmmdmmd.",
                ".Lmmdmmmdmmdmmd.",
                ".Lmddmmmdmmmddd.",
                "...Ldmmmdmmmdd..",
                "...Lddddddddd...",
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
                "...dmmd.........",
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...mmmLmmmmdd...",
                "....dmLmmmmd....",
                "....dddddddd....",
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
                "....d...........",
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
                "....ddd.........",
                ".....dd.........",
                "......d.........",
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
                "...mmmmmmLhmd...",
                "....dmdmdLmmd...",
                ".....dddddLmm...",
                "..........Lmmd..",
                "...........dL...",
                "...........aa...",
                "...........Lm...",
                "............d...",
            ],
        },

        // Curly
        new()
        {
            Front =
            [
                ".....LL.LLm.....",
                "...LLhLLLhLmm...",
                "..LLmmLmmmmmmd..",
                "..LmmdmmmdmmLd..",
                "..LmmdmmLmmdmd..",
                "..Lmmmmmmmmdmd..",
                "...mdm.mmLmmd...",
                "..Lmm......mmd..",
                "..mLm......mdd..",
                "...dm......md...",
            ],
            Side =
            [
                "....LL.LLm......",
                "..LLhLLhLmmm....",
                "..LmmLmmmmmmm...",
                "..LmdmmmdmmLd...",
                "..LmmmLmmdmmd...",
                "..LmmmmmmdmL....",
                "..mmdmmd.md.....",
                "..LmmLmd........",
                "..mdmmd.........",
                "...ddmd.........",
                ".....d..........",
            ],
            Back =
            [
                ".....LL.LLm.....",
                "...LLhLLLhLmm...",
                "..LLmmLmmmmmmd..",
                "..LmmdmmmdmmLd..",
                "..LmmdmmLmmdmd..",
                "..Lmmmmmmmmmmd..",
                "..mmdmmmLmmdmd..",
                "..LmmmdmmmmmLd..",
                "..mLmmmmmdmmmd..",
                "...dmdmmmmmdd...",
                "....ddmddmdd....",
                ".....d..d.d.....",
            ],
        },

        // Afro
        new()
        {
            Front =
            [
                ".....LLLLLm.....",
                "...LLhhhLLmmm...",
                "..LLhLLmmmmmmd..",
                ".LLLmmmmmmmmmmd.",
                ".LLmmmLmmmmdmmd.",
                ".LmmLmmmmdmmmmd.",
                ".Lmmmd....dmmmd.",
                ".Lmmd......dmmd.",
                "..mmd......dmd..",
                "..dd........dd..",
            ],
            Side =
            [
                "....LLLLLm......",
                "..LLhhhLLmmm....",
                ".LLhLLmmmmmmd...",
                ".LLmmmmmmmmmd...",
                ".LLmmLmmmmdmd...",
                ".Lmmmmmmdmmd....",
                ".Lmmdmmmd.......",
                ".Lmmmmmd........",
                "..mmmmd.........",
                "..dmmd..........",
                "...dd...........",
            ],
            Back =
            [
                ".....LLLLLm.....",
                "...LLhhhLLmmm...",
                "..LLhLLmmmmmmd..",
                ".LLLmmmmmmmmmmd.",
                ".LLmmmLmmmmmmmd.",
                ".Lmmmmmmmdmmmmd.",
                ".Lmmmmmmmmmmmmd.",
                ".LmmdmmmmmLmmdd.",
                "..mmmmmmmmmmmd..",
                "..dmmmmdmmmmdd..",
                "...dddmmmmddd...",
                ".....dddddd.....",
            ],
        },

        // Mohawk
        new()
        {
            Front =
            [
                ".......Lm.......",
                ".......hm.......",
                ".....dLhLmd.....",
                "....ddLmmmdd....",
                "................",
                "....d......d....",
            ],
            Side =
            [
                ".....LLmLmmL....",
                "....LhhLmmmmm...",
                "...LmmmmmmmL....",
                "...Lmdddddd.....",
                "...Lmdddddd.....",
                "...Lmdddd.......",
                "...mmddd........",
                "...mmdd.........",
                "...dmd..........",
                "....dd..........",
                ".....d..........",
            ],
            Back =
            [
                ".......Lm.......",
                ".......hm.......",
                ".....dLhLmd.....",
                "....ddLhLmdd....",
                "....ddLmmddd....",
                "....ddLmmddd....",
                "....ddLmmddd....",
                "....dddmmddd....",
                "....dddmmddd....",
                "....dddmmddd....",
                ".....dddddd.....",
            ],
        },

        // Space buns
        new()
        {
            Front =
            [
                "..LLm......Lmm..",
                ".LhmmdLLLmLhmmd.",
                ".dmmdLhhLmmdmmd.",
                "..aaLmmmmmmmaa..",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmm....mm...",
                "...mm......mm...",
            ],
            Side =
            [
                "..LLm...........",
                ".LhmmdLLLm.Lm...",
                ".dmmmdLhhmmmd...",
                "..aaLmmmmmmmm...",
                "...mmmmmmmmd....",
                "...mmmmd.md.....",
                "...dmmd.........",
                "...dmmd.........",
                "....ddd.........",
                ".....dd.........",
                "......d.........",
            ],
            Back =
            [
                "..LLm......Lmm..",
                ".LhmmdLLLmLhmmd.",
                ".dmmmdhLmmdmmmd.",
                "..aaLmmdmmmaa...",
                "...Lmmmdmmmmd...",
                "...mmmmdmmmmd...",
                "...mmmmdmmmmd...",
                "...dmmmdmmmdd...",
                "...mmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dddddd.....",
            ],
        },

        // Curtains
        new()
        {
            Front =
            [
                "................",
                ".....LLL.mm.....",
                "....LhhLdmmm....",
                "...LLmmmdmmmd...",
                "...Lmmmd.dmmd...",
                "...Lmmd...dmd...",
                "...Lmd.....md...",
                "...Lm......md...",
                "...md......dd...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmdmd...",
                "...Lmmmmmd.md...",
                "...Lmmmd....d...",
                "...Lmmmd........",
                "...ddmd.........",
                "....ddd.........",
                "......d.........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmdmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "....ddddddddd...",
                ".....dddddd.....",
            ],
        },

        // Half-up
        new()
        {
            Front =
            [
                "......LLmm......",
                ".....LhmmmdL....",
                "....LhhLmmmm....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmm..mmmd...",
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
            ],
            Side =
            [
                "...Lmm..........",
                "..LhmmdLLmm.....",
                "...maaLhhLmmm...",
                "...LLmmmmmmm....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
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
                "......LLmm......",
                ".....LhLmmd.....",
                "....LLmaammm....",
                "...LLmaaaammd...",
                "...Lmmmdmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmmdmmmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmdmmmmd...",
                "...mmmmdmmmmd...",
                "...dmmmmmmdmd...",
                "...ddddmddddd...",
            ],
        },
    ];

    /// <summary>Makes the book of every hairstyle's drawings.</summary>
    /// <param name="pieces">The drawings that change a hairstyle, which some of the later hairstyles are made with.</param>
    public HairBook(HairPieces pieces)
        => Styles = [.. classic, .. new HairCuts(classic, pieces).All, .. new HairAdditions().All];

    /// <summary>Gets the styles; the first, bald, has no drawings.</summary>
    public IReadOnlyList<HairArt> Styles { get; }

}
