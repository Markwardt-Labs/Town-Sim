namespace Markwardt.TownSim;

/// <summary>A friend joined to a soaked game over a connection held in memory, whose copy of the game is held against the host's.</summary>
/// <param name="services">The rules of the game.</param>
internal sealed class SoakMirror(TestServices services) : IDisposable
{
    private readonly TempFolder folder = new();
    private readonly PropertyInfo[] members = [.. typeof(GameState).GetProperties().Where(member => member.GetCustomAttribute<JsonIgnoreAttribute>() is null)];
    private FakeNetwork network = new();
    private HostSession? host;
    private ClientSession? client;

    /// <summary>Gets a value indicating whether the friend has joined.</summary>
    public bool Joined => host is not null;

    /// <summary>Shares a game and has the friend join it, in place of any shared before.</summary>
    /// <param name="simulation">The game.</param>
    /// <param name="director">Its storyteller.</param>
    /// <param name="name">The host's name, of a farmer who is not being played.</param>
    /// <param name="friend">The friend's name.</param>
    public void Join(ISimulation simulation, IStoryDirector director, string name, string friend)
    {
        network = new();
        host = new(simulation, director, network.Host, services.Wire, services.Json, new SaveStore(services.Json, folder.Data), "soak", name, "key " + name);
        client = new(network.Connect(), services.Wire, services.Movement, friend, "key " + friend);
        // The greeting goes out, is answered, and the answer is read.
        client.Update(0.1f);
        Update(0.1f);
    }

    /// <summary>Plays one frame on both machines, which leaves nothing unsent when it is long enough.</summary>
    /// <param name="seconds">The time passed.</param>
    public void Update(float seconds)
    {
        host!.Update(seconds);
        client!.Update(seconds);
        network.Host.Sent.Clear();
    }

    /// <summary>Finds where the friend's copy differs from the host's game.</summary>
    /// <returns>Each place that differs, and how.</returns>
    public IReadOnlyList<(string Where, string What)> Differences()
    {
        if (client!.State is not { } copy)
        {
            return [("state", $"the friend was given no game: {client.Failure}")];
        }

        List<(string Where, string What)> found = [];
        // A friend holds the area they stand in and the ones beside it, and is told only of what is in those.
        HashSet<string> held = [.. new Areas().Loaded(host!.State, [copy.Players.TryGetValue(client.PlayerId, out PlayerState? self) ? host.State.AreaAt(self.Map, self.X, self.Y) : "settlement"])];

        // Taken a piece at a time: reading the whole game back to walk it, after every single deed, would take all day.
        foreach (PropertyInfo member in members)
        {
            object? mine = member.GetValue(host!.State);
            object? other = member.GetValue(copy);

            if (mine is System.Collections.IDictionary ours && other is System.Collections.IDictionary theirs)
            {
                if (member.Name == nameof(GameState.Maps))
                {
                    foreach (string key in ours.Keys.Cast<string>().Where(key => host.State.Maps[key].AreaIds.Any(held.Contains)).Union(theirs.Keys.Cast<string>()))
                    {
                        Hold(ours.Contains(key) && host.State.Maps[key].AreaIds.Any(held.Contains) ? Piece(host.State.Maps[key], held) : null, theirs.Contains(key) ? Piece((MapState)theirs[key]!, held) : null, [member.Name, key], found);
                    }

                    continue;
                }

                bool byArea = member.Name is nameof(GameState.Shoals) or nameof(GameState.Glints);

                foreach (string key in ours.Keys.Cast<string>().Where(key => !byArea || held.Contains(key)).Union(theirs.Keys.Cast<string>()))
                {
                    Hold(ours.Contains(key) && (!byArea || held.Contains(key)) ? ours[key] : null, theirs.Contains(key) ? theirs[key] : null, [member.Name, key], found);
                }
            }
            else if (mine is System.Collections.IList list && list.Cast<object>().FirstOrDefault()?.GetType().GetProperty("Map")?.PropertyType == typeof(string) && member.Name is not (nameof(GameState.Matches) or nameof(GameState.Slimes) or nameof(GameState.Animals) or nameof(GameState.Pets)))
            {
                List<object> near = [.. list.Cast<object>().Where(item => Holds(item, held))];
                Hold(near, other, [member.Name], found);
            }
            else
            {
                Hold(mine, other, [member.Name], found);
            }
        }

        return found;
    }

    /// <inheritdoc />
    public void Dispose()
        => folder.Dispose();

    // What of a map is held, with the order in which areas arrived, and so the order of buildings and ways, left out.
    private MapState Piece(MapState map, HashSet<string> held)
    {
        if (map.Areas.Count == 0)
        {
            return map;
        }

        MapState piece = map.Held.Count == 0 ? map.Slice(map.AreaIds.Where(held.Contains)) : map;
        piece.Held = [.. map.AreaIds.Where(piece.Held.Contains)];
        piece.Buildings = [.. piece.Buildings.OrderBy(building => building.Y).ThenBy(building => building.X).ThenBy(building => building.Id, StringComparer.Ordinal)];
        piece.Warps = [.. piece.Warps.OrderBy(warp => warp.From.Y).ThenBy(warp => warp.From.X)];
        return piece;
    }

    private bool Holds(object item, HashSet<string> held)
    {
        Type type = item.GetType();
        string map = (string)type.GetProperty("Map")!.GetValue(item)!;
        float x = Convert.ToSingle(type.GetProperty("X")!.GetValue(item)) + (type.GetProperty("X")!.PropertyType == typeof(int) ? 0.5f : 0);
        float y = Convert.ToSingle(type.GetProperty("Y")!.GetValue(item)) + (type.GetProperty("Y")!.PropertyType == typeof(int) ? 0.5f : 0);
        return host!.State.Maps.TryGetValue(map, out MapState? on) && held.Contains(on.AreaAt(x, y));
    }

    private void Hold(object? mine, object? other, List<string> path, List<(string Where, string What)> found)
    {
        string ours = services.Json.Write(mine);
        string theirs = services.Json.Write(other);

        if (ours != theirs)
        {
            Compare(JsonNode.Parse(ours), JsonNode.Parse(theirs), path, found);
        }
    }

    private void Compare(JsonNode? ours, JsonNode? theirs, List<string> path, List<(string Where, string What)> found)
    {
        if (found.Count >= 20 || Unsent(ours, theirs, path))
        {
            return;
        }

        if (ours is JsonObject mine && theirs is JsonObject other)
        {
            foreach (string key in mine.Select(pair => pair.Key).Union(other.Select(pair => pair.Key)))
            {
                Compare(mine[key], other[key], [.. path, key], found);
            }
        }
        else if (ours is JsonArray list && theirs is JsonArray copied && list.Count == copied.Count)
        {
            for (int index = 0; index < list.Count; index++)
            {
                Compare(list[index], copied[index], [.. path, index.ToString()], found);
            }
        }
        else if (ours?.ToJsonString() != theirs?.ToJsonString())
        {
            // Numbers and names of things are left out of the place, so that one fault is told once.
            string where = string.Join('.', path.Select((part, depth) => depth > 0 && (int.TryParse(part, out int _) || path[0] is "Players" or "Villagers" && depth == 1) ? "*" : part));
            found.Add((where, $"{string.Join('.', path)} is {Clip(ours)} on the host and {Clip(theirs)} for the friend"));
        }
    }

    // What a friend is not meant to have the same.
    private bool Unsent(JsonNode? ours, JsonNode? theirs, List<string> path)
    {
        // The day's insect quota, the night's slime visits and what is sounding are only ever asked by the host, and a bubble is taken down by the host's clock.
        if (path is [nameof(GameState.Netted) or nameof(GameState.SlimeDay) or nameof(GameState.SlimeVisits) or nameof(GameState.SlimeSeconds) or nameof(GameState.Sounding), ..]
            or ["Villagers", _, "BubbleSeconds"])
        {
            return true;
        }

        // Their own walking is predicted, and only drawn toward where the host has them.
        if (path is ["Players", string player, string member] && player == client!.PlayerId)
        {
            return member is "Facing" or "Moving" or "Sprinting"
                || (member is "X" or "Y" && MathF.Abs(ours!.GetValue<float>() - theirs!.GetValue<float>()) < 4.5f);
        }

        return false;
    }

    private string Clip(JsonNode? node)
    {
        string text = node?.ToJsonString() ?? "nothing";
        return text.Length > 200 ? text[..200] + "..." : text;
    }
}
