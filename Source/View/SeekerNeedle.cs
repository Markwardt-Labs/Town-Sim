namespace Markwardt.TownSim;

/// <summary>The arrow that circles a farmer who holds the seeker's needle, pointing to the nearest buried or fallen thing about them. It is only drawn, so each machine shows its own farmer's.</summary>
internal sealed partial class SeekerNeedle(IArt art) : Sprite2D
{
    private readonly float orbit = 19;
    private float clock;

    /// <summary>Gets what the needle points to, in pixels, or null when there is nothing to find or it is not held.</summary>
    public Vector2? Sought { get; private set; }

    /// <summary>Points the needle for a moment's drawing, hiding it when it is not in hand.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">The farmer at this machine.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="delta">The time that has passed.</param>
    public void Step(GameState state, PlayerState self, MapState map, float delta)
    {
        Visible = self.Held == "seekers_needle";
        Sought = null;

        if (!Visible)
        {
            return;
        }

        clock += delta;
        Vector2 from = new(self.X * 16, (self.Y * 16) - 8);
        Sought = Nearest(state, self, map, from);
        float far = Sought is { } there ? there.DistanceTo(from) : float.MaxValue;

        // Right over the find it stops circling and dips toward the ground.
        if (far < 24)
        {
            Aim(2);
            Position = (Sought!.Value + new Vector2(0, -22 + MathF.Round(MathF.Sin(clock * 9) * 2))).Round();
            return;
        }

        // With nothing to find it idles round and round, and it beats quicker the nearer the find.
        float angle = Sought is { } target ? (target - from).Angle() : clock * 2.5f;
        int eighth = Mathf.PosMod(Mathf.RoundToInt(angle / (MathF.PI / 4)), 8);
        float beat = Sought is null ? 0 : MathF.Sin(clock * Math.Clamp(1400 / far, 4, 14)) * 2;
        Aim(eighth);
        Position = (from + (Vector2.FromAngle(eighth * MathF.PI / 4) * (orbit + beat))).Round();
    }

    // Two pictures, east and south east, turned by quarters, so that no pixel is ever skewed.
    private void Aim(int eighth)
    {
        Texture = art.Get(eighth % 2 == 0 ? "needle_0" : "needle_1");
        Rotation = eighth / 2 * (MathF.PI / 2);
    }

    private Vector2? Nearest(GameState state, PlayerState self, MapState map, Vector2 from)
    {
        IEnumerable<Cell> finds = map.Objects.Where(pair => pair.Value.Kind is ObjectKind.DigSpot or ObjectKind.RainbowEnd || pair.Value is { Kind: ObjectKind.Forage, Item: "star_shard" })
            .Select(pair => map.CellAt(pair.Key));

        if (self.Treasure is { } treasure && treasure.Map == self.Map)
        {
            finds = finds.Append(new Cell(treasure.X, treasure.Y));
        }

        return finds.Select(cell => (Vector2?)new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 8)).MinBy(spot => spot!.Value.DistanceSquaredTo(from));
    }
}
