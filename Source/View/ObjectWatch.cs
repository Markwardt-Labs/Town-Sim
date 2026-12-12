namespace Markwardt.TownSim;

/// <summary>Notices what has been felled, broken or struck on the map in view, so that it can be shown. It only compares what each machine already has, so nothing is sent for it.</summary>
internal interface IObjectWatch
{
    /// <summary>Forgets the map, so that the next look starts afresh.</summary>
    void Forget();

    /// <summary>Compares a map with how it stood at the last look.</summary>
    /// <param name="map">The map.</param>
    /// <param name="day">The day it is.</param>
    /// <param name="phase">The part of the day.</param>
    /// <returns>What happened; nothing on a first look, or when the day has moved on and changed things by itself.</returns>
    IReadOnlyList<Broken> Look(MapState map, int day, DayPhase phase);
}

/// <inheritdoc />
internal sealed class ObjectWatch : IObjectWatch
{
    // More than a bomb takes at once: something else has rearranged the map.
    private readonly int most = 40;
    private Dictionary<int, (ObjectKind Kind, int Health)> stood = [];
    private (string Map, int Width, int Day, DayPhase Phase)? seen;

    /// <inheritdoc />
    public void Forget()
        => seen = null;

    /// <inheritdoc />
    public IReadOnlyList<Broken> Look(MapState map, int day, DayPhase phase)
    {
        Dictionary<int, (ObjectKind Kind, int Health)> stands = map.Objects.ToDictionary(pair => pair.Key, pair => (pair.Value.Kind, pair.Value.Health));
        (string, int, int, DayPhase) now = (map.Id, map.Width, day, phase);
        List<Broken> happened = [];

        if (seen == now)
        {
            foreach ((int index, (ObjectKind kind, int health)) in stood)
            {
                bool there = stands.TryGetValue(index, out (ObjectKind Kind, int Health) left);

                if (Outcome(kind, health, there ? left : null) is { } what)
                {
                    happened.Add(new Broken { Index = index, Kind = what, Was = kind });
                }
            }
        }

        seen = now;
        stood = stands;
        return happened.Count(broken => broken.Kind != BreakKind.Jolt) > most ? [] : happened;
    }

    private BreakKind? Outcome(ObjectKind kind, int health, (ObjectKind Kind, int Health)? left)
    {
        if (left is not { } now || now.Kind != kind)
        {
            return kind switch
            {
                ObjectKind.Tree or ObjectKind.FruitTree => BreakKind.Topple,
                ObjectKind.Stump or ObjectKind.Sapling or ObjectKind.Bush or ObjectKind.Rock or ObjectKind.Ore or ObjectKind.Weed or ObjectKind.Urn or ObjectKind.GiantCrop or ObjectKind.Obstacle => BreakKind.Shatter,
                _ => null,
            };
        }

        return now.Health < health && kind is ObjectKind.Stump or ObjectKind.Rock or ObjectKind.Ore or ObjectKind.Urn or ObjectKind.GiantCrop or ObjectKind.FruitTree ? BreakKind.Jolt : null;
    }
}
