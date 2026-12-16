namespace Markwardt.TownSim;

/// <summary>Adds to an older save what the game has gained since it was made.</summary>
internal interface IWorldUpgrade
{
    /// <summary>Brings a world up to date; one that already is stays as it was.</summary>
    /// <param name="state">The world.</param>
    void Apply(GameState state);
}

/// <inheritdoc />
internal sealed class WorldUpgrade : IWorldUpgrade
{
    /// <inheritdoc />
    public void Apply(GameState state)
    {
    }
}
