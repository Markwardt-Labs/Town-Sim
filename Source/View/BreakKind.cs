namespace Markwardt.TownSim;

/// <summary>What was seen to happen to something standing on a map.</summary>
internal enum BreakKind
{
    /// <summary>A grown tree was felled.</summary>
    Topple,

    /// <summary>Something was broken or cut away.</summary>
    Shatter,

    /// <summary>Something was struck and still stands.</summary>
    Jolt,
}
