namespace Markwardt.TownSim;

/// <summary>Which tool voices and directs the world.</summary>
internal enum AiProvider
{
    /// <summary>No AI: the authored fallback tells the story.</summary>
    Off,

    /// <summary>Claude Code.</summary>
    Claude,

    /// <summary>OpenAI Codex.</summary>
    Codex,

    /// <summary>A model on this machine or network through OpenCode.</summary>
    Local,
}
