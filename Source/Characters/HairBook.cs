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
                ".....dddddd.....",
                "....ddmmdmd.....",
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
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmdd...",
                "...mmmmmd.d.....",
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
                "...LLmmdmmmmmd..",
                "...mmdddddmmmd..",
                "...mm......dmd..",
                "...md.......dd..",
                "...d........d...",
            ],
            Side =
            [
                "......LLLm......",
                ".....LhhLLmm....",
                "....LhLmmmmmm...",
                "...LmmmmdddmmmD.",
                "...mmmmdm..d....",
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
                "...Lmmmmdmmmmd..",
                "...mmmmmmdmmmd..",
                "...mmmmmmmmmmd..",
                "...mmmmmmmmmdd..",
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
                "..LLmmdmmmmmmm..",
                "..Lmmdmmmddmmd..",
                "..mmdd..d..dmd..",
                "..md.......ddd..",
                "...d........d...",
            ],
            Side =
            [
                ".....L..L.......",
                "....LLhLLm......",
                "...LhLLLmmmmm...",
                "..Lmmmdmmmmmmm..",
                "..mmmddmmdddd...",
                "..dmmmd.........",
                "..mmdmm.........",
                "...dddd.........",
                "....d...........",
            ],
            Back =
            [
                ".....L...L......",
                ".....LLhLLmm....",
                "...LLhLLLmmmm...",
                "..LLmmmmmmmmmm..",
                "..Lmmmdmmmmmmm..",
                "..mmmddmmmdmmd..",
                "..mmmmmmmmmmdd..",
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
                ".......L..m.....",
                "...L.L.LLmmm....",
                "....LhhLmmmm....",
                "...Lmmmmmmmd....",
                "..mmmmmd.d......",
                "...mmmd.........",
                "..dmm...........",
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
                ".....LLLLL......",
                "....LhhhLLmm....",
                "...LhdLmdLmmm...",
                "..LdLdLmmdd.....",
                "..Lmdmdm........",
                "..mdmd.d........",
                "..dmm...........",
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
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmmm..",
                "...mmmmmdddddd..",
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
                "..LLmmmdmmmmmd..",
                "..Lmmmd.mdmmmd..",
                "..mmd......dmm..",
                "..mm........mm..",
                "..md........dm..",
                "..mm........mm..",
                "..d.d......d.d..",
            ],
            Side =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmmm...",
                "..LLmmmmmmdmmd..",
                "..Lmmmmmd.m.d...",
                "..Lmmmmm........",
                "..mmmmmd........",
                "..mmmmmd........",
                "..mdmd.d........",
                "...d.d..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "..LLmmmdmmmmmd..",
                "..LmmmmmmdmmmD..",
                "..mmmmdmmmmmmd..",
                "..mmdmmmmdmmmd..",
                "..mmmdmmmmmdmd..",
                "..mmdmmdmmdmmd..",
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
                "..Lhmmmmmmmmmd..",
                "..Lmmddddmmmmd..",
                "..Lmd......dmd..",
                "..Lmd......dmd..",
                "..Lm........md..",
                "..mm........md..",
                "..mmm......mmd..",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "..Lhmmmmmmmmmm..",
                "..Lmmmmmmddd....",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmmd.......",
                "..mmmmmmm.......",
                "...ddddd........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "..Lhmmmmmmmmmd..",
                "..Lmmmmmmmmmmd..",
                "..Lmmmmmmmmmmd..",
                "..Lmmmmmmmmmmd..",
                "..Lmmmmmmmmmmd..",
                "..mmmmmmmmmmmd..",
                "..mmmmmmmmmmdd..",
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
                ".....LLLLLm.....",
                "....LhhLLmmm....",
                "...Lmmmmmmmdd...",
                "...mmmmmddd.....",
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
                "..LhLmmmdmmmmd..",
                "..Lmmdd..ddmmd..",
                "..Lmd......dmd..",
                "..Lmd......dmd..",
                "..Lm........md..",
                "..Lm........md..",
                "..Lm........md..",
                "..Lmm......mmd..",
                "..Lmm......mmd..",
                "..mmm......mmd..",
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
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "..LhLmmmmmmmmm..",
                "..Lmmmmmd..d....",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "..mmmmd.........",
                "...ddd..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "..LhLmmmmmmmmd..",
                "..Lmmmmdmmmmmd..",
                "..Lmmmmmmmmmmd..",
                "..Lmmmmmmmmmmd..",
                "..Lmmmmmmmdmmd..",
                "..Lmmmmmmmdmmd..",
                "..Lmmmmmmmdmmd..",
                "..Lmmmmdmmmmmd..",
                "..mmmmmdmmmmdd..",
                "..dmmmmmmmdmdd..",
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
                "..LhLmmmdmmmmd..",
                "..Lmmdd..ddmmd..",
                "..Lmd......dmd..",
                "...Lm......md...",
                "..Lm........md..",
                "..Lmm......mmd..",
                "...Lm......md...",
                "..Lm........md..",
                "..Lmm......mmd..",
                "...mm......md...",
                "..dd........dd..",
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
                ".....LLLmmm.....",
                "....LhhLLmmm....",
                "..LhLmmmmmmmmm..",
                "..Lmmdmmd..d....",
                "..Lmmmmd........",
                "...Lmmd.........",
                "..Lmmmd.........",
                "..Lmdmmd........",
                "...Lmmd.........",
                "..Lmmmd.........",
                "..Lmmmmd........",
                "...mmmd.........",
                "..dd.d..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLLmmm....",
                "..LhLmmmmmmmmd..",
                "..Lmmdmmmmmmmd..",
                "..LmmmmmmmdmmD..",
                "...LmmdmmmmdD...",
                "..Lmmmdmmmmmmd..",
                "..Lmmmmmmmdmmd..",
                "...LmmmmmmmmD...",
                "..Lmmmdmmmdmmd..",
                "..Lmmmmmmmmmmd..",
                "...mmmmdmmdmd...",
                "..dd.d.dd.d.dd..",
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
                "...md......dmd..",
                "...d........daa.",
                "...d........dLm.",
                "............Lmm.",
                "............mmd.",
                "............md..",
                "............d...",
            ],
            Side =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmdd...",
                "..aammmmd.d.....",
                "..Lmmmdm........",
                ".LLmmd.d........",
                ".Lmdmd..........",
                ".Lmm.d..........",
                "..Lmd...........",
                "..Lmd...........",
                "..mmd...........",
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
                "..aamdd..ddmaa..",
                "..Lmd......dmm..",
                ".LLmd......dmmd.",
                ".Lmm........mmd.",
                ".Lmd........dmd.",
                "..Lm........md..",
                "..Lm........md..",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmdd...",
                "...mmammd.d.....",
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
                "..aammmmdmmmaa..",
                "..Lmmmmmdmmmmm..",
                ".LLmdmmmdmmdmmd.",
                ".Lmmdmmmdmmdmmd.",
                ".Lmd.dddddd.dmd.",
                "..Lmd......dmd..",
                "..Lmd......dmd..",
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
                "....maamLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmdd...",
                "...mmmmmd.d.....",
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
                "...LLmmdmmmmmd..",
                "...mmdddddmmmd..",
                "...mm......dmd..",
                "...md.......dd..",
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
                "......LLLm......",
                ".....LhhLLmm....",
                "....LhLmmmmmm...",
                "...LmmmmdddmmmD.",
                "...mmmmdm..d....",
                "...mmmd.........",
                "...mmd.d........",
                "...dmd..........",
                "...Lm...........",
                "...dL...........",
                "..Lmd...........",
                "..dLm...........",
                "..Lmd...........",
                "..dLm...........",
                "..aa............",
                "..Lm............",
            ],
            Back =
            [
                "......LLLm......",
                ".....LhhLLmm....",
                "....LhLmmmmmm...",
                "...Lmmmmmmmmmd..",
                "...mmmmmmmmmmd..",
                "...mmmmmmmmmmd..",
                "...mmmmmmmmmdd..",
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
                "..LmdmmdLmmdmd..",
                "..mdm.md.mddmm..",
                "..Lmd......dmd..",
                "..mm........mm..",
                "..Lm........md..",
                "...d........d...",
            ],
            Side =
            [
                "....m.Lm.mm.....",
                "...LhLLmLmmm....",
                "..LhmhhmLmmmm...",
                "..LmmdLmmmddd...",
                "..mdLmdmd.d.....",
                "..LmmLmd........",
                "..mdmmdm........",
                "..LmmLd.........",
                "...ddd..........",
                "....d...........",
            ],
            Back =
            [
                ".....L.Lm.m.....",
                "....LLLLmLmm....",
                "...LhLhhmLmdm...",
                "..LmdmmdLmmdmd..",
                "..mmLmmmmdLmdd..",
                "..LmdLmdmmmLmd..",
                "..mmmdmmLmdmmd..",
                "..LmdmmdmmLdmd..",
                "...mdmdmmdmdd...",
                "....dd..d.dd....",
            ],
        },
    ];
}
