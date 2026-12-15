namespace Markwardt.TownSim;

/// <summary>Making music on the instruments set down about the place, alone or together.</summary>
internal interface IRecital
{
    /// <summary>Plays an instrument, unless it is already sounding or the farmer's hands are busy with another.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="map">The map they are on.</param>
    /// <param name="target">The instrument's tile.</param>
    /// <param name="instrument">What stands there.</param>
    void Play(ISimContext context, PlayerState player, MapState map, Cell target, MapObject instrument);

    /// <summary>Lets the music run on.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Stops whatever a farmer was playing by hand, as when they walk away from it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void Quiet(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Recital(ISocial social) : IRecital
{
    private readonly float reach = 6;
    private readonly int friendship = 10;
    private readonly float tune = 4;
    private readonly float windUp = 0.3f;
    private readonly Dictionary<string, float> selfPlaying = new() { ["music_box"] = 10, ["wind_chime"] = 8 };

    /// <inheritdoc />
    public void Play(ISimContext context, PlayerState player, MapState map, Cell target, MapObject instrument)
    {
        string item = instrument.Item;
        List<NoteState> sounding = context.State.Sounding;
        bool byItself = selfPlaying.TryGetValue(item, out float length);

        if (sounding.Any(note => note.Map == map.Id && note.Cell == target) || (!byItself && sounding.Any(note => note.Player == player.Id && !selfPlaying.ContainsKey(note.Instrument))))
        {
            return;
        }

        length = byItself ? length : tune;
        HashSet<string> others = [.. sounding.Where(note => note.Map == map.Id && Near(note.Cell, target)).Select(note => note.Instrument)];
        sounding.Add(new NoteState { Map = map.Id, Cell = target, Instrument = item, Player = player.Id, Left = length });
        float x = target.X + 0.5f;
        float y = target.Y + 0.5f;

        player.Mounted = false;
        player.Do(byItself ? PlayerAct.Using : PlayerAct.Performing, byItself ? windUp : length);
        context.Sound("tune_" + item, map.Id, x, y);
        context.Effect("tune_" + item, map.Id, x, y, (int)length);
        Gather(context, player, map, target, item, others);
        Serenade(context, player, map, target);
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        List<NoteState> sounding = context.State.Sounding;

        for (int i = sounding.Count - 1; i >= 0; i--)
        {
            if (sounding[i].Left <= seconds)
            {
                sounding.RemoveAt(i);
            }
            else
            {
                sounding[i] = sounding[i] with { Left = sounding[i].Left - seconds };
            }
        }
    }

    /// <inheritdoc />
    public void Quiet(ISimContext context, PlayerState player)
        => context.State.Sounding.RemoveAll(note => note.Player == player.Id && !selfPlaying.ContainsKey(note.Instrument));

    private void Gather(ISimContext context, PlayerState player, MapState map, Cell target, string item, HashSet<string> others)
    {
        if (others.Count == 0 || others.Contains(item))
        {
            return;
        }

        context.Effect("revel", map.Id, target.X + 0.5f, target.Y + 0.5f, (int)tune);

        if (others.Count == 1)
        {
            context.Toast(player.Id, "A duet!");
        }
        else if (others.Count == 2)
        {
            context.State.World.Count("bands");
            context.Toast(null, "A whole band! Feet are tapping.");
        }
    }

    private void Serenade(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (player.Serenaded == context.State.World.Day)
        {
            return;
        }

        VillagerState? neighbor = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == map.Id && Away(target, villager.X, villager.Y) <= reach)
            .OrderBy(villager => Away(target, villager.X, villager.Y))
            .FirstOrDefault();

        if (neighbor is null)
        {
            return;
        }

        player.Serenaded = context.State.World.Day;
        social.Befriend(player, neighbor.Id, friendship);
        neighbor.Bubble = "Oh, do play that again!";
        neighbor.BubbleSeconds = 6;
        context.Effect("heart", map.Id, neighbor.X, neighbor.Y - 1.4f);
    }

    private bool Near(Cell a, Cell b)
        => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y)) <= reach;

    private float Away(Cell target, float x, float y)
        => MathF.Max(MathF.Abs(x - target.X - 0.5f), MathF.Abs(y - target.Y - 0.5f));
}
