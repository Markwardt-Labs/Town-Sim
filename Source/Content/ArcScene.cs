namespace Markwardt.TownSim;

/// <summary>One scene of a villager's personal story: when it can be told and what the scene is called in the talk.</summary>
internal sealed record ArcScene
{
    /// <summary>Gets the identifier of the scene's play, villager_arc1 to villager_arc3.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name it has in the talk.</summary>
    public required string Title { get; init; }

    /// <summary>Gets how many hearts the player must have with the villager before it is told.</summary>
    public required int Hearts { get; init; }

    /// <summary>Gets the stretch of the day it is told in, or null for any time.</summary>
    public HourWindow? Window { get; init; }

    /// <summary>Gets the map it must be told on, or null for any place.</summary>
    public string? Map { get; init; }

    /// <summary>Gets what else must hold for it to be told, as the catalog words conditions (a deed done, a choice made earlier, the season, what is worn); none for nothing more.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the number shared by scenes that are alternatives of one another, of which the first whose conditions hold is told and the rest skipped; 0 for a scene that has none.</summary>
    public int Slot { get; init; }

    /// <summary>Gets the villager who tells it when it is a chapter of a story among several villagers, or null for the personal story of the one it is listed under.</summary>
    public string? Teller { get; init; }

    /// <summary>Gets the story among several villagers it belongs to, or null for a personal one.</summary>
    public string? Saga { get; init; }
}

/// <summary>Questions about the order a story's scenes are told in.</summary>
internal static class ArcSceneExtensions
{
    extension(IReadOnlyList<ArcScene> scenes)
    {
        /// <summary>Finds the scene that comes next in a story: the one after those told or, where several are alternatives, the first of them that is open.</summary>
        /// <param name="done">How many scenes of the list are behind the player.</param>
        /// <param name="open">Tells whether a scene can be told now.</param>
        /// <returns>The scene, or null when the story is told or the next is not open.</returns>
        public ArcScene? Next(int done, Func<ArcScene, bool> open)
            => scenes.ElementAtOrDefault(done) is not { } first ? null
                : first.Slot == 0 ? (open(first) ? first : null)
                : scenes.Skip(done).TakeWhile(scene => scene.Slot == first.Slot).FirstOrDefault(open);

        /// <summary>Counts the scenes behind a player who has just been told one: all the alternatives of its slot count as told.</summary>
        /// <param name="index">The place of the scene told.</param>
        /// <returns>The number of scenes told.</returns>
        public int After(int index)
            => scenes[index].Slot == 0 ? index + 1 : scenes.ToList().FindLastIndex(scene => scene.Slot == scenes[index].Slot) + 1;
    }
}
