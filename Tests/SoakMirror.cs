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
        // A friend holds the map they stand on and the ones beside it, and is told only of what is on those.
        HashSet<string> held = [.. new Areas().Loaded(host!.State, [copy.Players.TryGetValue(client.PlayerId, out PlayerState? self) ? self.Map : "settlement"])];

        // Taken a piece at a time: reading the whole game back to walk it, after every single deed, would take all day.
        foreach (PropertyInfo member in members)
        {
            object? mine = member.GetValue(host!.State);
            object? other = member.GetValue(copy);

            if (mine is System.Collections.IDictionary ours && other is System.Collections.IDictionary theirs)
            {
                bool byMap = member.Name is nameof(GameState.Maps) or nameof(GameState.Shoals) or nameof(GameState.Glints);

                foreach (string key in ours.Keys.Cast<string>().Where(key => !byMap || held.Contains(key)).Union(theirs.Keys.Cast<string>()))
                {
                    Hold(ours.Contains(key) && (!byMap || held.Contains(key)) ? ours[key] : null, theirs.Contains(key) ? theirs[key] : null, [member.Name, key], found);
                }
            }
            else if (mine is System.Collections.IList list && list.Cast<object>().FirstOrDefault()?.GetType().GetProperty("Map")?.PropertyType == typeof(string) && member.Name is not (nameof(GameState.Matches) or nameof(GameState.Slimes) or nameof(GameState.Animals) or nameof(GameState.Pets)))
            {
                List<object> near = [.. list.Cast<object>().Where(item => held.Contains((string)item.GetType().GetProperty("Map")!.GetValue(item)!))];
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
