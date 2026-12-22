namespace Markwardt.TownSim;

/// <summary>An AI that is asked and never answers. It stands in for a mock, which cannot be generated for this interface.</summary>
internal sealed class SilentStoryteller : IAiStoryteller
{
    /// <inheritdoc />
    public Task<DialogueReply> Talk(TalkRequest request, CancellationToken cancellation = default)
        => new TaskCompletionSource<DialogueReply>().Task;

    /// <inheritdoc />
    public Task PlanDay(CancellationToken cancellation = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public Task React(string news, CancellationToken cancellation = default)
        => Task.CompletedTask;

    /// <inheritdoc />
    public ValueTask DisposeAsync()
        => ValueTask.CompletedTask;
}
