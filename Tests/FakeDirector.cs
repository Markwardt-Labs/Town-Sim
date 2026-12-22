namespace Markwardt.TownSim;

/// <summary>A storyteller that does nothing but count. It stands in for a mock, which cannot be generated for this interface.</summary>
internal sealed class FakeDirector : IStoryDirector
{
    /// <inheritdoc />
    public string Status => "A test storyteller.";

    /// <inheritdoc />
    public IReadOnlyList<TalkRequest> Waiting => [];

    /// <summary>Gets the time passed at each update.</summary>
    public List<float> Updates { get; } = [];

    /// <summary>Gets a value indicating whether it was closed.</summary>
    public bool Disposed { get; private set; }

    /// <inheritdoc />
    public void Update(ISimulation simulation, float seconds)
        => Updates.Add(seconds);

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        Disposed = true;
        return ValueTask.CompletedTask;
    }
}
