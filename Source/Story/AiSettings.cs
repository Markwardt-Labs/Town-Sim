namespace Markwardt.TownSim;

/// <summary>The host's choice of storyteller.</summary>
internal sealed record AiSettings
{
    /// <summary>Gets the tool.</summary>
    public AiProvider Provider
    {
        get;
        // A number edited into the file that names no tool must not start one.
        init => field = Enum.IsDefined(value) ? value : AiProvider.Off;
    } = AiProvider.Claude;

    /// <summary>Gets the model run when the provider is local.</summary>
    public string LocalModel
    {
        get;
        init => field = string.IsNullOrWhiteSpace(value) ? "qwen3:14b" : value;
    } = "qwen3:14b";

    /// <summary>Gets the model server when the provider is local.</summary>
    public string LocalServer
    {
        get;
        init => field = value is { Length: > 0 } && Uri.TryCreate(value, UriKind.Absolute, out Uri? address) && address.Scheme is "http" or "https" ? value : "http://localhost:11434/v1";
    } = "http://localhost:11434/v1";
}
