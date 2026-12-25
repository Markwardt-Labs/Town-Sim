namespace Markwardt.TownSim;

/// <summary>The drawings of the hairstyles added after the forty-sixth, each drawn whole.</summary>
internal sealed class HairAdditions
{
    /// <summary>Makes the drawings.</summary>
    public HairAdditions()
        => All =
        [
            Cornrows(),
            BoxBraids(),
            AfroPuffs(),
            BantuKnots(),
            CrewCut(),
            HighTop(),
            Receding(),
            Surfer(),
            LowTail(),
            ShortCurls(),
            AsymmetricBob(),
            Beehive(),
            Feathered(),
            MilkmaidBraid(),
            ShortLocs(),
            VictoryRolls(),
        ];

    /// <summary>Gets the drawings, in the wardrobe's order from the forty-seventh hairstyle on.</summary>
    public IReadOnlyList<HairArt> All { get; }

    private HairArt Cornrows()
        => new()
        {
            Front =
            [
                "................",
                "................",
                ".....LdhmdL.....",
                "....dLdLmdmd....",
                "....dLdLmdmd....",
                "....d......d....",
            ],
            Behind =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "....dd....dd....",
            ],
            Side =
            [
                "................",
                "................",
                ".....LhLmm......",
                "....mdddddd.....",
                "....mdddddd.....",
                "....dmmm........",
                "....mdd.........",
                "....dmm.........",
                "....mdd.........",
                "....dmm.........",
                "...mdm..........",
                "...dmd..........",
            ],
            Back =
            [
                "................",
                "................",
                ".....LdmmdL.....",
                "....dLdmmdmd....",
                "....dLdmmdmd....",
                "....dLdmmdmd....",
                "....dLdmmdmd....",
                "....dmdmmdmd....",
                "....dmdmmdmd....",
                "....dmdmmdmd....",
                "....dmdmmdmd....",
                ".....mdmmdm.....",
            ],
        };

    private HairArt BoxBraids()
        => new()
        {
            Front =
            [
                "................",
                ".....Ldmmdm.....",
                "....dLdhmdmd....",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLm..mmdm...",
                "..Ldm......mdm..",
                "..Ldm......mdm..",
                "..Ldm......mdm..",
                "..Ldm......mdm..",
                "..Ldm......mdm..",
                "..Ldm......mdm..",
                "..Ldm......mdm..",
                "..a.a......a.a..",
            ],
            Behind =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "...dddddddddd...",
                "...dddddddddd...",
                "...dddddddddd...",
            ],
            Side =
            [
                "................",
                ".....LdLdm......",
                "....dLdhdmd.....",
                "...LdLdmdmdm....",
                "...LdLdmdmdm....",
                "...Ldmdmd.m.....",
                "...Ldmdm........",
                "...Ldmdm........",
                "...Ldmdm........",
                "...Ldmdm........",
                "...Ldmdm........",
                "...Ldmdm........",
                "...Ldmdm........",
                "...a.a.a........",
            ],
            Back =
            [
                "................",
                ".....Ldmmdm.....",
                "....dLdhmdmd....",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...LdLdmmdmdm...",
                "...a.a.aa.a.a...",
            ],
        };

    private HairArt AfroPuffs()
        => new()
        {
            Front =
            [
                "..LLm......LLm..",
                ".LhLmd....LhLmd.",
                ".LmmmdLhLmLmmmd.",
                ".mmmdammmmmammd.",
                ".mmmdammmmmammd.",
                "..ddd......ddd..",
            ],
            Side =
            [
                "...LLLm.........",
                "..LhLmmd........",
                "..LmmmmdLmm.....",
                "..mmmmdammmm....",
                "..mmmmdammmm....",
                "...dddmmm.......",
                "....dmm.........",
                "....dm..........",
                "....dd..........",
                "....d...........",
            ],
            Back =
            [
                "..LLm......LLm..",
                ".LhLmd....LhLmd.",
                ".LmmmdLLmmLmmmd.",
                ".mmmdammdmmammd.",
                ".mmmdammdmmammd.",
                "..dddmmmdmmmddd.",
                "....mmmmdmmm....",
                "....mmmmdmmm....",
                "....mmmmmmmd....",
                "....dmmmmmmd....",
                ".....dddddd.....",
            ],
        };

    private HairArt BantuKnots()
        => new()
        {
            Front =
            [
                "....LL.LL.Lm....",
                "....md.md.md....",
                "....LhLmmmmm....",
                "..LLmmdmmdmmLm..",
                "..LLmmdmmdmmLm..",
                "..mdd......dmd..",
            ],
            Side =
            [
                ".....LL.Lm......",
                ".....md.md......",
                ".....LhLmmm.....",
                "..LLmmmmmmmm....",
                "..LLmmmmmmmm....",
                "..mdmLLm........",
                "....mddm........",
                "....dmm.........",
                "....dd..........",
                "....d...........",
            ],
            Back =
            [
                "....LL.LL.Lm....",
                "....md.md.md....",
                ".....LmmLmm.....",
                "..LLmmmdmmmmLm..",
                "..LLmmmdmmmmLm..",
                "..mdmmmdmmmmmd..",
                "....mmmdmmmm....",
                "....mmmdmmmm....",
                "....mmmdmmmd....",
                "....dmmmmmmd....",
                ".....dddddd.....",
            ],
        };

    private HairArt CrewCut()
        => new()
        {
            Front =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....d......d....",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "....mmmmmmmd....",
                "....dmmmmmm.....",
                "....ddmm........",
                "....ddd.........",
                "....dd..........",
                "....dd..........",
                "....d...........",
            ],
            Back =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "....mmmmmmmm....",
                "....mmmmmmmm....",
                "....dmmmmmmd....",
                "....dddmmddd....",
                "....dddddddd....",
                "....dddddddd....",
                "....dddddddd....",
                ".....dddddd.....",
            ],
        };

    private HairArt HighTop()
        => new()
        {
            Lift = 1,
            Front =
            [
                ".....LLLLmm.....",
                "....LhhLLmmm....",
                "....Lmmmmmmd....",
                "....Lmmmmmmd....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....d......d....",
            ],
            Side =
            [
                ".....LLLmm......",
                "....LhhLmmm.....",
                "....Lmmmmmmd....",
                "....Lmmmmmmd....",
                "....dmmmmmmd....",
                "....dmmmmmmd....",
                "....ddmm........",
                "....ddd.........",
                "....dd..........",
                "....dd..........",
                "....d...........",
            ],
            Back =
            [
                ".....LLLLmm.....",
                "....LhhLLmmm....",
                "....Lmmmmmmd....",
                "....Lmmmmmmd....",
                "....mmmmmmmd....",
                "....mmmmmmmd....",
                "....dmmmmmmd....",
                "....dddmmddd....",
                "....dddddddd....",
                "....dddddddd....",
                "....dddddddd....",
                ".....dddddd.....",
            ],
        };

    private HairArt Receding()
        => new()
        {
            Front =
            [
                "................",
                "......LLmm......",
                "....LhhLmmmm....",
                "...Lm..mm..md...",
                "...Lm..mm..md...",
                "...mm......mm...",
                "...mm......mm...",
            ],
            Side =
            [
                "................",
                ".....LLmm.......",
                "....LhhLmm......",
                "...Lmmmmmd......",
                "...mmmmmd.......",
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
        };

    private HairArt Surfer()
        => new()
        {
            Front =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLdmmm....",
                "...LLmmmdmmmd...",
                "...LLmmmdmmmd...",
                "...Lmmd..dmmd...",
                "...Lmd....dmd...",
                "...Lm......md...",
                "...Lm......md...",
                "...Lm......md...",
                "...Lm......md...",
                "..Lmm......mmd..",
                "..md........dd..",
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
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...LLmmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmmd.d.....",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "...Lmmmd........",
                "..Lmmmd.........",
                "..mdd...........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmmmmdmd...",
                "...Lmmmmmmdmd...",
                "...Lmmdmmmmmd...",
                "...Lmmdmmmmmd...",
                "..Lmmmmmmmdmmd..",
                "..mddmmddmmddd..",
            ],
        };

    private HairArt LowTail()
        => new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...md......dd...",
                "...d........d...",
            ],
            Behind =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "...........mm...",
                "...........Lmd..",
                "...........Lmd..",
                "............md..",
                "............d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmd....",
                "...mmmmmmmd.....",
                "...mmmmm........",
                "...mmmmd........",
                "...dmmd.........",
                "...mmdd.........",
                "..Lmaa..........",
                "..Lmmd..........",
                "..Lmd...........",
                "..Lmd...........",
                "...md...........",
                "...dd...........",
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
                "....dmmmmmmd....",
                ".....dmaamd.....",
                "......Lmmd......",
                "......Lmmd......",
                "......Lmmd......",
                ".......md.......",
                ".......dd.......",
            ],
        };

    private HairArt ShortCurls()
        => new()
        {
            Front =
            [
                "......LmLm......",
                "....LLhLmLmm....",
                "...LLmmLmmmmd...",
                "..LmmdmmmLmmdd..",
                "..LmmdmmmLmmdd..",
                "..mLmmd..dmLmd..",
                "...dd......dd...",
            ],
            Side =
            [
                ".....LmLm.......",
                "...LLhLmLmm.....",
                "..LLmmLmmmmd....",
                "..LmmdmmLmmmd...",
                "..LmmdmmLmmmd...",
                "..mLmmmd.md.....",
                "...mdmmd........",
                "...dmmd.........",
                "....ddd.........",
                ".....d..........",
            ],
            Back =
            [
                "......LmLm......",
                "....LLhLmLmm....",
                "...LLmmLmmmmd...",
                "..LmmdmmmLmmdd..",
                "..LmmdmmmLmmdd..",
                "..mLmmmmdmmLmd..",
                "...mmdmmmmmmd...",
                "...dmmmLmmdmd...",
                "....mmmmmmmd....",
                "....dmmdmmdd....",
                ".....dddddd.....",
            ],
        };

    private HairArt AsymmetricBob()
        => new()
        {
            Front =
            [
                "................",
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmm.md...",
                "...Lmmmm...md...",
                "...Lmm.....d....",
                "...Lm...........",
                "...Lm...........",
                "..Lmm...........",
                "..mmd...........",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmm........",
                "...Lmmmm........",
                "....mmmm........",
                "....dmmm........",
                ".....mmm........",
                "......dd........",
            ],
            OtherSide =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmd........",
                "...mmmd.........",
                "...dmd..........",
                "....dd..........",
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
                "....dmmmmmmmd...",
                ".....dddmmmmmd..",
                "........dddmmd..",
            ],
        };

    private HairArt Beehive()
        => new()
        {
            Lift = 1,
            Front =
            [
                ".....LLLLmm.....",
                "....LhhLmmdm....",
                "....Lmmmmdmd....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmd..mmd...",
                "...mm......md...",
                "...d........d...",
            ],
            Side =
            [
                "....LLLLmm......",
                "...LhhLmmmm.....",
                "...Lmmmmmmmd....",
                "...Lmmmmmmmd....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
                "...mmmmm.md.....",
                "...mmmmd........",
                "....mmd.........",
                "....dmd.........",
                ".....dd.........",
            ],
            Back =
            [
                ".....LLLLmm.....",
                "....LhhLmmmm....",
                "....Lmmmmmmd....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...mmmmdmmmmd...",
                "...mmmdmmmdmd...",
                "...dmmdmmmdmd...",
                "....dmmmmmmd....",
                ".....dddddd.....",
            ],
        };

    private HairArt Feathered()
        => new()
        {
            Front =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...LLmmmdmmmd...",
                "...LLmmmdmmmd...",
                "..Lmmmd..dmmmd..",
                "..Lmm......mmd..",
                "..Lm........md..",
                ".Lmm........mmd.",
                "..dd........dd..",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...LLmmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmmmd.d....",
                "...Lmmmmd.......",
                "..Lmmmmd........",
                ".Lmmdmd.........",
                "..dd.d..........",
            ],
            Back =
            [
                "................",
                ".....LLLmmm.....",
                "....LhhLmmmm....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "..Lmmmdmmmmmmd..",
                "..Lmmmdmmmdmmd..",
                "..Lmmmmmmmdmmd..",
                ".Lmmdmmmmmmdmmd.",
                "..dd.dmmmmd.dd..",
                ".....dddddd.....",
            ],
        };

    private HairArt MilkmaidBraid()
        => new()
        {
            Front =
            [
                "................",
                ".....LdLdLd.....",
                "...dLdhdLdLdL...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...Lmmmd.mmmd...",
                "...mm......mm...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LdLdL......",
                "...dLdhdLdLd....",
                "...mmmmmmmmd....",
                "...mmmmmmmmd....",
                "...mmmmd.md.....",
                "...dmmd.........",
                "...dmmd.........",
                "....ddd.........",
                ".....dd.........",
            ],
            Back =
            [
                "................",
                ".....LdLdLd.....",
                "...dLdLdLdLdL...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "....dmmmmmmd....",
                "....dddddddd....",
                ".....dddddd.....",
            ],
        };

    private HairArt ShortLocs()
        => new()
        {
            Front =
            [
                "................",
                ".....LmLmLm.....",
                "....LhmLmmLm....",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...Lm.mm.mm.m...",
                "...Lm......dm...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LmLmL......",
                "....LhmLmmL.....",
                "...LmdmmdmmL....",
                "...Lmdmmdmmd....",
                "...Lmdmmd.mm....",
                "...Lmdmmd.......",
                "...Lmdmm........",
                "...m.mm.........",
                "...d.d..........",
            ],
            Back =
            [
                "................",
                ".....LmLmLm.....",
                "....LhmLmmLm....",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...LmdmmdmmdL...",
                "...mmdmmdmmdm...",
                "...dm.mm.mm.d...",
            ],
        };

    private HairArt VictoryRolls()
        => new()
        {
            Front =
            [
                "....LLm..LLm....",
                "...LhdmmLhdmd...",
                "...LmmmLmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmm....mmd...",
                "...Lm......md...",
                "...Lm......md...",
                "..Lmm......mmd..",
                "..Lmm......mmd..",
                "...mL......dm...",
                "..Lmm......mmd..",
                "..mdd......ddd..",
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
                "........LLm.....",
                ".......LhdLm....",
                "....LLmmmmmm....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
                "...Lmmmmm.......",
                "...Lmmmd........",
                "...Lmmmd........",
                "..Lmmmmd........",
                "..Lmmmmd........",
                "...Lmmmd........",
                "..Lmmmd.........",
                "..mddd..........",
            ],
            Back =
            [
                "....LLm..LLm....",
                "...LLmmmLmmmd...",
                "...LmmmLmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmdmmmmd...",
                "...Lmmmmmmdmd...",
                "..Lmmdmmmmdmmd..",
                "..Lmmdmmmmmmmd..",
                "...Lmmmmmdmmd...",
                "..Lmmdmmmmdmmd..",
                "..mdddmddmdddd..",
            ],
        };
}
