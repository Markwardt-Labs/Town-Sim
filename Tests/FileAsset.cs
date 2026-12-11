namespace Markwardt.TownSim;

/// <summary>An asset loaded straight from the project, standing in for the container's.</summary>
/// <typeparam name="T">The resource.</typeparam>
/// <param name="path">Where it is.</param>
internal sealed class FileAsset<T>(string path) : IAsset<T>
    where T : Resource
{
    /// <inheritdoc />
    public Task<T> Load()
        => Task.FromResult(GD.Load<T>(path));
}
