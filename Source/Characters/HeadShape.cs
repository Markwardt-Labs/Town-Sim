namespace Markwardt.TownSim;

/// <summary>The outline of a character's head, which hair, facial hair and accessories are fitted to. Each body type has one.</summary>
internal enum HeadShape
{
    /// <summary>An even dome and a rounded chin.</summary>
    Round,

    /// <summary>A flat crown and a jaw as wide as the brow.</summary>
    Square,

    /// <summary>A narrow chin under full upper cheeks.</summary>
    Short,

    /// <summary>A narrow face with a chin a row lower than the others.</summary>
    Long,

    /// <summary>A domed crown over full lower cheeks.</summary>
    Soft,

    /// <summary>A low crown and cheeks that hollow above a small chin.</summary>
    Aged,
}
