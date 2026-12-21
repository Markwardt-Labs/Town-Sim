namespace Markwardt.TownSim;

/// <summary>The ways a puzzle of the dungeons and the wild country is solved.</summary>
internal enum PuzzleKind
{
    /// <summary>Braziers marked with glyphs, lit in the order a stele gives.</summary>
    Sequence,

    /// <summary>Statues or levers that turn a quarter at a time, all to be left facing as a stele gives.</summary>
    Dials,
}
