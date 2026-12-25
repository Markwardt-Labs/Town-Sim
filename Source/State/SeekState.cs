namespace Markwardt.TownSim;

/// <summary>Hide and seek with the neighbors: the game under way, and when one was last had.</summary>
internal sealed class SeekState
{
    /// <summary>Gets or sets the day a game was last begun, as there is one a day at most.</summary>
    public int Day { get; set; }

    /// <summary>Gets or sets the part of the day the game was begun in, with which it ends.</summary>
    public DayPhase Phase { get; set; }

    /// <summary>Gets or sets the part of a day, counted from the founding, for which it has been settled whether a neighbor asks for a game.</summary>
    public int Rolled { get; set; }

    /// <summary>Gets or sets the neighbor who is asking for a game, or null.</summary>
    public string? Inviter { get; set; }

    /// <summary>Gets or sets the seconds of the count still to run, while which nobody can be found.</summary>
    public float Count { get; set; }

    /// <summary>Gets or sets how many hid.</summary>
    public int Total { get; set; }

    /// <summary>Gets or sets how many have been found.</summary>
    public int Found { get; set; }

    /// <summary>Gets or sets those hiding, and those just found who have not yet stepped away.</summary>
    public List<HiderState> Hiders { get; set; } = [];

    /// <summary>Gets a value indicating whether anyone is still to be found.</summary>
    [JsonIgnore]
    public bool Running => Hiders.Any(hider => !hider.Found);

    /// <summary>Tells whether a villager is taken up with the game, so that their own plans wait.</summary>
    /// <param name="villager">The villager.</param>
    /// <returns>True while they hide, and for the moment after they are found.</returns>
    public bool Holds(string villager)
    {
        // Asked of everyone at every step, so nothing is allocated.
        for (int index = 0; index < Hiders.Count; index++)
        {
            if (Hiders[index].Villager == villager)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets how near a spot is to the nearest neighbor still hiding on its map.</summary>
    /// <param name="map">The map.</param>
    /// <param name="x">The column position.</param>
    /// <param name="y">The row position.</param>
    /// <returns>0 when nobody hides on the map, then 1 for cold, 2 for cool, 3 for warm and 4 for hot.</returns>
    public int Warmth(string map, float x, float y)
    {
        float nearest = Hiders.Where(hider => !hider.Found && hider.Map == map)
            .Select(hider => MathF.Sqrt(((hider.Spot.X + 0.5f - x) * (hider.Spot.X + 0.5f - x)) + ((hider.Spot.Y + 0.6f - y) * (hider.Spot.Y + 0.6f - y))))
            .DefaultIfEmpty(float.MaxValue)
            .Min();

        return nearest == float.MaxValue ? 0 : nearest <= 4 ? 4 : nearest <= 9 ? 3 : nearest <= 17 ? 2 : 1;
    }
}

/// <summary>Whether a game of hide and seek may be had.</summary>
internal static class SeekStateExtensions
{
    extension(GameState state)
    {
        /// <summary>Gets why no game can be begun now, or null when one can.</summary>
        public string? SeekRefusal
            => state.Seek.Hiders.Count > 0 ? "A game is on already."
                : state.Seek.Day == state.World.Day ? "That was game enough for one day."
                : state.World.Festival.Length > 0 ? "Not on a festival day."
                : state.Phase == DayPhase.Evening ? "It is too dark now for hiding."
                : state.World.Weather != Weather.Sunny ? "This is no weather for hiding out of doors."
                : null;

        /// <summary>Tells whether a villager has nothing else in hand that would keep them from a game.</summary>
        /// <param name="villager">The villager.</param>
        /// <returns>True when they are free to hide.</returns>
        public bool FreeToHide(VillagerState villager)
            => villager.Arrived && villager.Following is null && !state.Supper.Holds(villager.Id) && state.Matches.All(match => match.Neighbor != villager.Id);
    }
}
