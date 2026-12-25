namespace Markwardt.TownSim;

/// <summary>The sounds that fill the air: steps, and the background of a place, an hour and the weather. They are made for each machine alone, change no state and cost no network.</summary>
internal interface ISoundScape
{
    /// <summary>Gets or sets a value indicating whether everything is silenced.</summary>
    bool Muted { get; set; }

    /// <summary>Gets or sets a value indicating whether the background plays.</summary>
    bool Ambience { get; set; }

    /// <summary>Gets how many players are making sound now.</summary>
    int Voices { get; }

    /// <summary>Starts playing through players added under a node.</summary>
    /// <param name="parent">The node, which lives as long as the sound should.</param>
    void Attach(Node parent);

    /// <summary>Plays a step.</summary>
    /// <param name="ground">What was stepped on.</param>
    /// <param name="distance">The tiles between the listener and the step.</param>
    /// <param name="own">Whether it is the listener's own, which is louder and never held back.</param>
    void Footstep(Ground ground, float distance, bool own);

    /// <summary>Lets the background follow the place.</summary>
    /// <param name="scene">Where, when and in what weather, or null for silence.</param>
    /// <param name="delta">The seconds passed.</param>
    void Ambient(AmbienceScene? scene, float delta);
}

/// <inheritdoc />
internal sealed class SoundScape(ISoundSets sets, ISoundSynth synth) : ISoundScape
{
    private readonly Dictionary<(string Set, int Variant), AudioStreamWav> steps = [];
    private readonly Dictionary<string, int> last = [];
    private readonly Dictionary<string, AudioStreamPlayer> beds = [];
    private readonly Dictionary<string, float> levels = [];
    private readonly Dictionary<string, float> waits = [];
    private readonly Dictionary<(string Layer, int Variant), AudioStreamWav> calls = [];
    private readonly List<AudioStreamPlayer> walkers = [];
    private readonly List<AudioStreamPlayer> callers = [];
    private readonly List<string> active = [];
    private readonly Random luck = new(11);
    private IReadOnlyList<(string Layer, float Gain)> wanted = [];
    private AmbienceScene? shown;
    private Node? home;
    private float others = 3;
    private int next;
    private int nextCall;

    /// <inheritdoc />
    public bool Muted
    {
        get;
        set
        {
            field = value;

            if (value)
            {
                Hush(walkers.Concat(callers).Concat(beds.Values));
            }
        }
    }

    /// <inheritdoc />
    public bool Ambience
    {
        get;
        set
        {
            field = value;

            if (!value)
            {
                Hush(callers.Concat(beds.Values));
            }
        }
    } = true;

    /// <inheritdoc />
    public int Voices => walkers.Count(player => player.Playing) + callers.Count(player => player.Playing) + beds.Values.Count(player => player.Playing);

    /// <inheritdoc />
    public void Attach(Node parent)
    {
        walkers.Clear();
        callers.Clear();
        beds.Clear();
        levels.Clear();
        active.Clear();
        shown = null;
        home = parent;

        for (int index = 0; index < 4; index++)
        {
            AudioStreamPlayer walker = new() { VolumeDb = -12 };
            parent.AddChild(walker);
            walkers.Add(walker);
        }

        for (int index = 0; index < 2; index++)
        {
            AudioStreamPlayer caller = new() { VolumeDb = -16 };
            parent.AddChild(caller);
            callers.Add(caller);
        }
    }

    /// <inheritdoc />
    public void Footstep(Ground ground, float distance, bool own)
    {
        if (Muted || walkers.Count == 0 || !GodotObject.IsInstanceValid(walkers[0]) || distance > 10)
        {
            return;
        }

        if (!own)
        {
            if (others < 1)
            {
                return;
            }

            others--;
        }

        string set = sets.Footstep(ground);
        int variant = sets.Variant(last.GetValueOrDefault(set, -1), luck);
        last[set] = variant;

        if (!steps.TryGetValue((set, variant), out AudioStreamWav? sound))
        {
            steps[(set, variant)] = sound = synth.Step(set, variant);
        }

        AudioStreamPlayer walker = walkers[next];

        for (int offset = 0; offset < walkers.Count; offset++)
        {
            AudioStreamPlayer candidate = walkers[(next + offset) % walkers.Count];

            if (!candidate.Playing)
            {
                walker = candidate;
                break;
            }
        }

        next = (walkers.IndexOf(walker) + 1) % walkers.Count;
        walker.Stream = sound;
        walker.PitchScale = sets.Pitch(luck);
        walker.VolumeDb = own ? -13 : -23 - (distance * 1.5f);
        walker.Play();
    }

    /// <inheritdoc />
    public void Ambient(AmbienceScene? scene, float delta)
    {
        others = MathF.Min(3, others + (delta * 10));

        if (home is null || !GodotObject.IsInstanceValid(home))
        {
            return;
        }

        if (!Equals(scene, shown))
        {
            shown = scene;
            wanted = scene is null ? [] : sets.Ambience(scene);

            foreach ((string layer, _) in wanted)
            {
                if (!active.Contains(layer))
                {
                    active.Add(layer);
                }
            }
        }

        bool on = Ambience && !Muted;
        float step = delta * 0.4f;

        for (int index = 0; index < active.Count; index++)
        {
            string layer = active[index];
            float target = on ? Gain(layer) : 0;
            // Switched off is silent at once; only the place, the hour and the weather fade.
            float level = on ? Mathf.MoveToward(levels.GetValueOrDefault(layer), target, step) : 0;
            levels[layer] = level;

            if (layer is "birds" or "owls")
            {
                Call(layer, level, delta);
                continue;
            }

            if (!beds.TryGetValue(layer, out AudioStreamPlayer? bed))
            {
                if (level <= 0.001f)
                {
                    continue;
                }

                bed = new AudioStreamPlayer { Stream = synth.Bed(layer), VolumeDb = -80 };
                home.AddChild(bed);
                beds[layer] = bed;
            }

            if (level <= 0.001f)
            {
                if (bed.Playing)
                {
                    bed.Stop();
                }

                continue;
            }

            bed.VolumeDb = Mathf.LinearToDb(level * 0.22f);

            if (!bed.Playing)
            {
                bed.Play(luck.NextSingle() * 3);
            }
        }
    }

    private void Hush(IEnumerable<AudioStreamPlayer> silenced)
    {
        foreach (AudioStreamPlayer player in silenced.Where(GodotObject.IsInstanceValid))
        {
            player.Stop();
        }
    }

    private float Gain(string layer)
    {
        for (int index = 0; index < wanted.Count; index++)
        {
            if (wanted[index].Layer == layer)
            {
                return wanted[index].Gain;
            }
        }

        return 0;
    }

    private void Call(string layer, float level, float delta)
    {
        if (level <= 0.001f || callers.Count == 0)
        {
            return;
        }

        float wait = waits.GetValueOrDefault(layer, 1) - delta;

        if (wait <= 0)
        {
            int variant = luck.Next(4);

            if (!calls.TryGetValue((layer, variant), out AudioStreamWav? sound))
            {
                calls[(layer, variant)] = sound = synth.Call(layer, variant);
            }

            AudioStreamPlayer caller = callers[nextCall];
            nextCall = (nextCall + 1) % callers.Count;
            caller.Stream = sound;
            caller.PitchScale = sets.Pitch(luck);
            caller.VolumeDb = -17 + Mathf.LinearToDb(level);
            caller.Play();
            wait = (layer == "owls" ? 7 : 2.5f) + (luck.NextSingle() * 6);
        }

        waits[layer] = wait;
    }
}
