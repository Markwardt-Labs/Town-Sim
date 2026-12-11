namespace Markwardt.TownSim;

/// <summary>The only way into the game for work running on other threads, such as the AI's tools.</summary>
internal interface IStoryWorld
{
    /// <summary>Runs something against the game on the game's own thread.</summary>
    /// <typeparam name="T">What it returns.</typeparam>
    /// <param name="work">The work.</param>
    /// <param name="cancellation">Gives up on it.</param>
    /// <returns>What it returned.</returns>
    Task<T> Run<T>(Func<ISimContext, T> work, CancellationToken cancellation = default);

    /// <summary>Does the waiting work; called by the game's thread.</summary>
    /// <param name="context">The game.</param>
    void Pump(ISimContext context);
}

/// <inheritdoc />
internal sealed class StoryWorld : IStoryWorld
{
    private readonly ConcurrentQueue<Action<ISimContext>> waiting = new();

    /// <inheritdoc />
    public Task<T> Run<T>(Func<ISimContext, T> work, CancellationToken cancellation = default)
    {
        TaskCompletionSource<T> done = new(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationTokenRegistration registration = cancellation.Register(() => done.TrySetCanceled(cancellation));
        waiting.Enqueue(context =>
        {
            registration.Dispose();

            if (done.Task.IsCompleted)
            {
                return;
            }

            try
            {
                done.TrySetResult(work(context));
            }
            catch (Exception failure)
            {
                done.TrySetException(failure);
            }
        });
        return done.Task;
    }

    /// <inheritdoc />
    public void Pump(ISimContext context)
    {
        while (waiting.TryDequeue(out Action<ISimContext>? work))
        {
            work(context);
        }
    }
}
