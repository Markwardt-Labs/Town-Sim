namespace Markwardt.TownSim;

/// <summary>The host's choice of storyteller.</summary>
internal sealed record AiSettings
{
    /// <summary>Gets the tool.</summary>
    public AiProvider Provider { get; init; } = AiProvider.Claude;

    /// <summary>Gets the model run when the provider is local.</summary>
    public string LocalModel { get; init; } = "qwen3:14b";

    /// <summary>Gets the model server when the provider is local.</summary>
    public string LocalServer { get; init; } = "http://localhost:11434/v1";
}
