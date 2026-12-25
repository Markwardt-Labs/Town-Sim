namespace Markwardt.TownSim;

/// <summary>Everything in a game, which the host owns, saves and mirrors to the other players.</summary>
internal sealed partial class GameState
{
    /// <summary>Gets or sets the shared facts.</summary>
    public WorldFacts World { get; set; } = new();

    /// <summary>Gets or sets the part of the day, which follows the clock; setting one the clock is not in puts the clock at a minute that stands for it.</summary>
    public DayPhase Phase
    {
        get;
        set
        {
            field = value;

            if (Minutes < value.Begins || Minutes >= value.Ends)
            {
                Minutes = value.Minute;
            }
        }
    }

    /// <summary>Gets or sets the minute of the day, which starts at 6 am and runs while the world does.</summary>
    public float Minutes { get; set; } = DayPhase.Morning.Begins;

    /// <summary>Gets or sets the seconds the floor traps have been running, which is not worth saving: they start again from rest.</summary>
    [JsonIgnore]
    public float TrapSeconds { get; set; }

    /// <summary>Gets or sets the scene being played, which only the host runs: its lines reach everyone in it as their talk, and a saved game starts with none.</summary>
    [JsonIgnore]
    public SceneRun? Scene { get; set; }

    /// <summary>Gets or sets the instruments sounding now, which are over too soon to be worth saving or sending.</summary>
    [JsonIgnore]
    public List<NoteState> Sounding { get; set; } = [];

    /// <summary>Gets or sets the bout in the warden's arena.</summary>
    public ArenaState Arena { get; set; } = new();

    /// <summary>Gets or sets the tavern's bill of fare and supper service.</summary>
    public SupperState Supper { get; set; } = new();

    /// <summary>Gets or sets what the villagers are to one another, and the gossip, quarrels and occasions that follow from it.</summary>
    public FolkState Folk { get; set; } = new();

    /// <summary>Gets or sets the neighbors' game of hide and seek.</summary>
    public SeekState Seek { get; set; } = new();

    /// <summary>Gets or sets the table games under way.</summary>
    public List<MatchState> Matches { get; set; } = [];

    /// <summary>Gets or sets every player character by identifier.</summary>
    public Dictionary<string, PlayerState> Players { get; set; } = [];

    /// <summary>Gets or sets every villager by identifier.</summary>
    public Dictionary<string, VillagerState> Villagers { get; set; } = [];

    /// <summary>Gets or sets every area by identifier.</summary>
    public Dictionary<string, MapState> Maps { get; set; } = [];

    /// <summary>Gets or sets the living enemies.</summary>
    public List<EnemyState> Enemies { get; set; } = [];

    /// <summary>Gets or sets the items on the ground.</summary>
    public List<DropState> Drops { get; set; } = [];

    /// <summary>Gets or sets the farm animals.</summary>
    public List<AnimalState> Animals { get; set; } = [];

    /// <summary>Gets or sets the slimes kept in the hutch.</summary>
    public List<SlimeState> Slimes { get; set; } = [];

    /// <summary>Gets the deeds a partner may still match, which are not kept.</summary>
    [JsonIgnore]
    public List<DeedMark> Deeds { get; } = [];

    /// <summary>Gets how many pairs of each kind of deed have been paid on the day they were last paid, which is not kept.</summary>
    [JsonIgnore]
    public Dictionary<string, (int Day, int Count)> DeedDays { get; } = [];

    /// <summary>Gets or sets the pets that have been taken in.</summary>
    public List<PetState> Pets { get; set; } = [];

    /// <summary>Gets or sets the lit bombs.</summary>
    public List<BombState> Bombs { get; set; } = [];

    /// <summary>Gets or sets the insects abroad.</summary>
    public List<CritterState> Critters { get; set; } = [];

    /// <summary>Gets or sets the birds at feeders.</summary>
    public List<BirdState> Birds { get; set; } = [];

    /// <summary>Gets or sets the weather balloons adrift today.</summary>
    public List<BalloonState> Balloons { get; set; } = [];

    /// <summary>Gets or sets the patch of stirring water on each map that has one.</summary>
    public Dictionary<string, ShoalState> Shoals { get; set; } = [];

    /// <summary>Gets or sets the glinting spot on each map's water that has one, to be worked with a gold pan.</summary>
    public Dictionary<string, ShoalState> Glints { get; set; } = [];

    /// <summary>Gets or sets how much of each place's daily share of insects has been netted today, a share to every 50g of an insect's worth; the mine counts as one place.</summary>
    public Dictionary<string, int> Netted { get; set; } = [];

    /// <summary>Gets or sets the arrows in flight.</summary>
    public List<ArrowState> Arrows { get; set; } = [];

    /// <summary>Gets or sets what enemies have spat that is still in flight.</summary>
    public List<ShotState> Shots { get; set; } = [];
}

/// <summary>Questions asked of the whole game.</summary>
internal static class GameStateExtensions
{
    extension(GameState state)
    {
        /// <summary>Gets a value indicating whether it holds together as a game: what is read from a file or a host need not.</summary>
        public bool IsWhole => state.MapOf("settlement") is not null && state.HoldsTogether;

        /// <summary>Finds the map an area is part of.</summary>
        /// <param name="area">The identifier of the area, which for a map of one area is the map's own.</param>
        /// <returns>The map, or null when no such area is held.</returns>
        public MapState? MapOf(string area)
        {
            if (state.Maps.TryGetValue(area, out MapState? whole) && whole.Areas.Count == 0)
            {
                return whole;
            }

            // A loop rather than a lambda: this is asked many times every frame and must not allocate.
            foreach (MapState map in state.Maps.Values)
            {
                if (map.Areas.Count > 0 && map.Has(area))
                {
                    return map;
                }
            }

            return null;
        }

        /// <summary>Finds the area a position is in.</summary>
        /// <param name="map">The identifier of the map.</param>
        /// <param name="x">The column position.</param>
        /// <param name="y">The row position.</param>
        /// <returns>The identifier of the area; the map's own where the map is not held.</returns>
        public string AreaAt(string map, float x, float y)
            => state.Maps.TryGetValue(map, out MapState? found) ? found.AreaAt(x, y) : map;

        /// <summary>Finds every tilled tile of the farm and the greenhouse.</summary>
        /// <returns>Each with the map it lies on and its tile index, in a steady order.</returns>
        public IEnumerable<(MapState Map, int Index)> FarmSoil()
            => state.Maps.Values.SelectMany(map => map.Soil.Keys.Where(index => map.AreaAt(map.CellAt(index)) is "settlement" or "greenhouse").Order().Select(index => (map, index)));

        /// <summary>Finds the area something stands in.</summary>
        /// <param name="placed">The farmer, beast or the like.</param>
        /// <returns>The identifier of the area.</returns>
        public string AreaOf(IPlaced placed)
            => state.AreaAt(placed.Map, placed.X, placed.Y);

        /// <summary>Gets a value indicating whether what it holds fits together, though a joined player's copy has only the maps near them.</summary>
        public bool HoldsTogether => state.World.Day >= 1
            && state.Maps.All(pair => pair.Key == pair.Value.Id && pair.Value.IsWhole)
            && state.Players.All(pair => pair.Key == pair.Value.Id && pair.Value.IsWhole)
            && state.Villagers.All(pair => pair.Key == pair.Value.Id)
            && state.Matches.All(match => match.IsWhole);

        /// <summary>Takes the minute of the day a host has told, along with the part of the day it falls in.</summary>
        /// <param name="minutes">The minute of the day.</param>
        public void Tell(float minutes)
        {
            state.Phase = DayPhase.At(minutes);
            state.Minutes = minutes;
        }

        /// <summary>Replaces what part of a villager's day holds: stretches that run past either end are cut short, and whoever was to share a stretch that goes is left out of the others' company.</summary>
        /// <param name="villager">The villager.</param>
        /// <param name="from">The minute the new stretches begin.</param>
        /// <param name="to">The minute they end.</param>
        /// <param name="entries">The stretches that take its place, in order.</param>
        public void Reschedule(VillagerState villager, int from, int to, IEnumerable<ScheduleEntry> entries)
        {
            List<ScheduleEntry> kept = [];

            foreach (ScheduleEntry entry in villager.Schedule)
            {
                if (entry.End <= from || entry.Start >= to)
                {
                    kept.Add(entry);
                    continue;
                }

                foreach (string companion in entry.Companions)
                {
                    state.Villagers.GetValueOrDefault(companion)?.Schedule.FirstOrDefault(other => other.Start == entry.Start)?.Companions.Remove(villager.Id);
                }

                if (entry.Start < from)
                {
                    kept.Add(new ScheduleEntry { Start = entry.Start, End = from, Place = entry.Place, Activity = entry.Activity });
                }

                if (entry.End > to)
                {
                    kept.Add(new ScheduleEntry { Start = to, End = entry.End, Place = entry.Place, Activity = entry.Activity });
                }
            }

            kept.AddRange(entries);
            villager.Schedule = [.. kept.OrderBy(entry => entry.Start)];
        }

        /// <summary>Gets the time of day as it is read off a clock, which only the storyteller's digest and tests read: no player is shown it.</summary>
        public string Time => DayPhase.Format(state.Minutes);

        /// <summary>Gets the name of the picture on the clock: the sun or the part of the day, and in the evening the moon as it shows tonight.</summary>
        public string Dial => state.Phase == DayPhase.Evening ? state.World.Moon.Icon : state.Phase.Icon;

        /// <summary>Gets a value indicating whether the sunken reef can be got to: the sailboat is mended and a farmer has a diving helmet.</summary>
        public bool CanDive => state.World.Cleared.Contains("skiff") && state.Players.Values.Any(player => player.Inventory.CountOf("diving_helmet") > 0);

        /// <summary>Tells whether any of a beast's feet are on a tile, so that nothing solid may be put there. A pet at a farmer's heels moves along with them.</summary>
        /// <param name="map">The map.</param>
        /// <param name="cell">The tile.</param>
        /// <returns>Whether an animal, a slime or a pet at its leisure is on it.</returns>
        public bool HasBeastOn(MapState map, Cell cell)
        {
            bool On(float x, float y) => cell.X >= (int)MathF.Floor(x - 0.3f) && cell.X <= (int)MathF.Floor(x + 0.3f) && cell.Y >= (int)MathF.Floor(y - 0.3f) && cell.Y <= (int)MathF.Floor(y + 0.15f);
            return state.Animals.Any(animal => animal.Map == map.Id && On(animal.X, animal.Y))
                || state.Pets.Any(pet => pet.Follows is null && pet.Map == map.Id && On(pet.X, pet.Y))
                || (map.AreaAt(cell) == "settlement" && state.Slimes.Any(slime => On(slime.X, slime.Y)));
        }

        /// <summary>Tells whether any of a neighbor's feet are on a tile, so that nothing solid may be put there. One at a farmer's side moves along with them.</summary>
        /// <param name="map">The map.</param>
        /// <param name="cell">The tile.</param>
        /// <returns>Whether a neighbor on their own is on it.</returns>
        public bool HasVillagerOn(MapState map, Cell cell)
            => state.Villagers.Values.Any(villager => villager.Arrived && villager.Following is null && villager.Map == map.Id
                && cell.X >= (int)MathF.Floor(villager.X - 0.3f) && cell.X <= (int)MathF.Floor(villager.X + 0.3f) && cell.Y >= (int)MathF.Floor(villager.Y - 0.3f) && cell.Y <= (int)MathF.Floor(villager.Y + 0.15f));

        /// <summary>Tells whether a farmer has the wind-up owl at their side, wound for the day.</summary>
        /// <param name="player">The farmer.</param>
        /// <returns>Whether it lights their way and draws things to them.</returns>
        public bool HasOwl(PlayerState player)
            => state.Pets.Any(pet => pet.Kind == "cogowl" && pet.Petted && pet.Follows == player.Id && pet.Map == player.Map);

        /// <summary>Tells whether a tile is a way in or out, or lies before a door, where nothing may come up of itself.</summary>
        /// <param name="map">The map.</param>
        /// <param name="cell">The tile.</param>
        /// <returns>Whether it is to be left clear.</returns>
        public bool IsWayThrough(MapState map, Cell cell)
        {
            if (map.BuildingAt(new Cell(cell.X, cell.Y - 1)) is not null)
            {
                return true;
            }

            // Loops here and below, as whole shores of tiles are asked about at once.
            foreach (Warp warp in map.Warps)
            {
                if (warp.From == cell)
                {
                    return true;
                }
            }

            return state.IsDoorway(map, cell);
        }

        /// <summary>Tells whether something solid on a tile would stand in a doorway, or where a way from another map lets out.</summary>
        /// <param name="map">The map.</param>
        /// <param name="cell">The tile.</param>
        /// <returns>Whether nothing solid belongs there.</returns>
        public bool IsDoorway(MapState map, Cell cell)
        {
            foreach (BuildingState building in map.Buildings)
            {
                // The dive raft is boarded from the side, off the pier.
                if ((building.Door.X == cell.X && building.Door.Y + 1 == cell.Y) || (building.Id == "dive_raft" && cell.X == building.X + building.Width && cell.Y == building.Door.Y))
                {
                    return true;
                }
            }

            foreach (MapState from in state.Maps.Values)
            {
                foreach (Warp warp in from.Warps)
                {
                    if (warp.Map == map.Id && warp.To == cell)
                    {
                        return true;
                    }
                }
            }

            // Dungeon floors come and go, and the sky isles are only made once visited, so where they let out is named here as well.
            string area = map.AreaAt(cell);
            return (area == "settlement" && (cell == map.At("settlement", 31, 3) || cell == map.At("settlement", 59, 31)))
                || (area == "forest" && cell == map.At("forest", 40, 9))
                || (area == "dunes" && cell == map.At("dunes", 35, 6));
        }

        /// <summary>Ranks everyone in the latest Anglers' Cup, a player ahead of a neighbor with as many points.</summary>
        /// <returns>Who stands where, best first; a neighbor's points mount by half with each part of the day until the judging.</returns>
        public IReadOnlyList<(string Id, bool Villager, int Points)> CupStandings()
        {
            WorldFacts world = state.World;
            float through = world.CupJudged || world.Day != world.CupDay ? 1 : (int)state.Phase / 2f;
            return [.. world.CupScores.Select(score => (score.Key, false, score.Value))
                .Concat(world.CupRivals.Select(rival => (rival.Key, true, (int)(rival.Value * through))))
                .OrderByDescending(entry => entry.Item3)
                .ThenBy(entry => entry.Item2)
                .ThenBy(entry => entry.Item1, StringComparer.Ordinal)];
        }

        /// <summary>Finds where a villager in a room stands: its middle, or open floor near by that no other villager or child has.</summary>
        /// <param name="room">The room.</param>
        /// <param name="villager">The villager.</param>
        /// <returns>The tile.</returns>
        public Cell StandingRoom(MapState room, string villager)
        {
            Cell middle = room.Places["middle"];
            List<Cell> taken = [.. state.Villagers.Values.Where(other => other.Id != villager && other.Map == room.Id).Select(other => new Cell((int)other.X, (int)other.Y))
                .Concat(room.Id == "home" ? state.World.Children.Select(child => new Cell((int)child.X, (int)child.Y)) : [])];
            IEnumerable<Cell> near = from y in (int[])[0, 2, -1] from x in (int[])[0, -2, 2, -4, 4] select new Cell(middle.X + x, middle.Y + y);
            return near.Where(cell => !room.IsBlocked(cell) && !taken.Contains(cell)).DefaultIfEmpty(room.OpenNear(middle)).First();
        }

        /// <summary>Gets the area a waystone stands in, from the map where it is held and otherwise from the facts the host keeps.</summary>
        /// <param name="map">The map of the stone.</param>
        /// <param name="cell">The tile of the stone.</param>
        /// <returns>The identifier of the area; the map's own where neither tells.</returns>
        public string StoneArea(string map, Cell cell)
            => state.Maps.TryGetValue(map, out MapState? held)
                ? held.AreaAt(cell)
                : state.World.Stones.Select(stone => stone.Split('|')).FirstOrDefault(parts => parts.Length == 4 && parts[0] == map && parts[1] == $"{cell.X}" && parts[2] == $"{cell.Y}")?[3] ?? map;

        /// <summary>Finds every waystone that has been raised, on a map held or, from the facts the host keeps, on one that is not.</summary>
        /// <returns>Where each stands, in a steady order.</returns>
        public IEnumerable<(string Map, Cell Cell)> Waystones()
            => state.Maps.Values
                .SelectMany(map => map.Objects
                    .Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "waystone" })
                    .Select(pair => (Map: map.Id, Cell: map.CellAt(pair.Key))))
                .Concat(state.World.Stones.Select(stone => stone.Split('|')).Where(parts => parts.Length >= 3 && int.TryParse(parts[1], out int x) && int.TryParse(parts[2], out int y) && (!state.Maps.TryGetValue(parts[0], out MapState? known) || !known.HoldsArea(known.AreaAt(new Cell(x, y)))))
                    .Select(parts => (Map: parts[0], Cell: new Cell(int.Parse(parts[1]), int.Parse(parts[2])))))
                .OrderBy(stone => stone.Map, StringComparer.Ordinal)
                .ThenBy(stone => stone.Cell.Y)
                .ThenBy(stone => stone.Cell.X);
    }
}
