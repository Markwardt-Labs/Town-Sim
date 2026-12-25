namespace Markwardt.TownSim;

/// <summary>Sound effects and music, synthesized when the game starts.</summary>
internal interface ISoundBank
{
    /// <summary>Gets or sets a value indicating whether effects are silenced.</summary>
    bool Muted { get; set; }

    /// <summary>Gets or sets a value indicating whether the sounds of the place, the hour and the weather play.</summary>
    bool Ambience { get; set; }

    /// <summary>Plays the step of someone walking.</summary>
    /// <param name="ground">What was stepped on.</param>
    /// <param name="distance">The tiles between the listener and the step.</param>
    /// <param name="own">Whether the listener took it.</param>
    void Footstep(Ground ground, float distance, bool own);

    /// <summary>Lets the sounds behind everything follow where the listener is.</summary>
    /// <param name="scene">Where, when and in what weather, or null for none.</param>
    /// <param name="delta">The seconds passed.</param>
    void Ambient(AmbienceScene? scene, float delta);

    /// <summary>Starts playing through players added under a node.</summary>
    /// <param name="parent">The node, which lives as long as the sound should.</param>
    void Attach(Node parent);

    /// <summary>Gets the sound of an effect.</summary>
    /// <param name="name">The effect.</param>
    /// <returns>The sound, or null for a name with none of its own.</returns>
    AudioStreamWav? Effect(string name);

    /// <summary>Plays an effect; one with no sound of its own is a soft blip.</summary>
    /// <param name="name">The effect.</param>
    void Play(string name);

    /// <summary>Plays an effect heard from some way off, quieter the further it is and not at all beyond earshot.</summary>
    /// <param name="name">The effect.</param>
    /// <param name="distance">The tiles between the listener and where it sounded.</param>
    void Play(string name, float distance);

    /// <summary>Changes the tune.</summary>
    /// <param name="mood">"spring", "summer", "fall", "winter", "coast", "marsh", "dunes", "isle", "frostpeak", "headland", "hollow", "skyholm", "reef", "volcano", "arena", "festival", "night", "mine", "barrow", "vault" or empty for none.</param>
    void Music(string mood);
}

/// <inheritdoc />
internal sealed class SoundBank : ISoundBank
{
    private readonly ISoundScape scape = new SoundScape(new SoundSets(), new SoundSynth());
    private readonly ISoundSynth synth = new SoundSynth();
    private readonly float nearby = 8;
    private readonly float earshot = 24;
    private readonly float level = -18;
    private readonly float fadeSeconds = 1.5f;
    private readonly ulong together = 40;
    private readonly Random luck = new(23);
    private readonly HashSet<string> steady = ["bell", "bite", "buff", "catch", "chime", "daydream", "debuff", "fanfare", "found", "gift", "gong", "heartbeat", "level", "rainbow", "refuse", "rumble"];
    private readonly Dictionary<string, AudioStreamWav> effects = [];
    private readonly Dictionary<string, (ulong At, float Distance, int Voice)> started = [];
    private readonly Dictionary<string, AudioStreamWav> tunes = [];
    private readonly List<AudioStreamPlayer> players = [];
    private AudioStreamPlayer? music;
    private AudioStreamPlayer? fading;
    private Tween? fade;
    private string mood = "";
    private int next;

    /// <inheritdoc />
    public bool Muted
    {
        get;
        set
        {
            field = value;
            scape.Muted = value;

            if (value)
            {
                foreach (AudioStreamPlayer player in players.Where(GodotObject.IsInstanceValid))
                {
                    player.Stop();
                }
            }
        }
    }

    /// <inheritdoc />
    public bool Ambience
    {
        get => scape.Ambience;
        set => scape.Ambience = value;
    }

    /// <inheritdoc />
    public void Footstep(Ground ground, float distance, bool own)
        => scape.Footstep(ground, distance, own);

    /// <inheritdoc />
    public void Ambient(AmbienceScene? scene, float delta)
        => scape.Ambient(scene, delta);

    /// <inheritdoc />
    public void Attach(Node parent)
    {
        players.Clear();
        started.Clear();
        fade?.Kill();
        mood = "";

        for (int index = 0; index < 8; index++)
        {
            AudioStreamPlayer player = new() { VolumeDb = -8 };
            parent.AddChild(player);
            players.Add(player);
        }

        music = new AudioStreamPlayer();
        fading = new AudioStreamPlayer();
        parent.AddChild(music);
        parent.AddChild(fading);
        scape.Attach(parent);
    }

    /// <inheritdoc />
    public void Play(string name)
        => Play(name, 0);

    /// <inheritdoc />
    public void Play(string name, float distance)
    {
        if (distance > earshot || Muted || players.Count == 0 || !GodotObject.IsInstanceValid(players[0]))
        {
            return;
        }

        ulong now = Time.GetTicksMsec();

        // Many of one thing at once, as with a heap picked up or a swing through a crowd, sound as one, as near as the nearest.
        if (started.TryGetValue(name, out (ulong At, float Distance, int Voice) recent) && now - recent.At < together)
        {
            if (distance < recent.Distance)
            {
                players[recent.Voice].VolumeDb = Volume(distance);
                started[name] = (recent.At, distance, recent.Voice);
            }

            return;
        }

        int voice = next;

        for (int offset = 0; offset < players.Count; offset++)
        {
            if (!players[(next + offset) % players.Count].Playing)
            {
                voice = (next + offset) % players.Count;
                break;
            }
        }

        players[voice].Stream = Effect(name) ?? Synthesize(400, 400, 0.06f, 0, 0, name.Length);
        players[voice].VolumeDb = Volume(distance);
        players[voice].PitchScale = Tuned(name) ? 1 : 0.94f + (luck.NextSingle() * 0.12f);
        players[voice].Play();
        started[name] = (now, distance, voice);
        next = (voice + 1) % players.Count;
    }

    /// <inheritdoc />
    public AudioStreamWav? Effect(string name)
    {
        if (effects.TryGetValue(name, out AudioStreamWav? sound))
        {
            return sound;
        }

        // The cutoff takes the hiss out of the noise, 0 leaving it bright.
        (float From, float To, float Seconds, float Noise, float Cutoff) shape = name switch
        {
            "chop" => (180, 90, 0.14f, 0.6f, 2200),
            "mine" => (900, 400, 0.1f, 0.5f, 5000),
            "smash" => (520, 140, 0.22f, 0.75f, 3500),
            "dig" => (140, 80, 0.16f, 0.8f, 1600),
            "water" or "splash" => (600, 300, 0.28f, 0.9f, 3000),
            "sizzle" => (2400, 700, 0.5f, 0.96f, 0),
            "swing" => (500, 150, 0.12f, 0.7f, 2500),
            "hit" => (300, 100, 0.1f, 0.4f, 0),
            "hurt" => (260, 60, 0.28f, 0.3f, 0),
            "pick" or "pickup" => (500, 1000, 0.09f, 0, 0),
            "coin" => (1200, 1800, 0.18f, 0, 0),
            "craft" or "build" => (220, 440, 0.3f, 0.2f, 0),
            "eat" => (200, 320, 0.2f, 0.4f, 0),
            "door" => (160, 120, 0.18f, 0.2f, 0),
            "gift" => (700, 1400, 0.35f, 0, 0),
            "chime" => (1568, 1568, 0.35f, 0, 0),
            "bite" => (1000, 1000, 0.2f, 0, 0),
            "catch" => (500, 1500, 0.4f, 0, 0),
            "chirp" => (2600, 3600, 0.12f, 0, 0),
            "weed_cut" => (700, 500, 0.08f, 0.9f, 4500),
            "talk" => (440, 520, 0.05f, 0, 0),
            "level" => (600, 1600, 0.5f, 0, 0),
            "cluck" => (700, 350, 0.09f, 0.15f, 0),
            "quack" => (420, 300, 0.18f, 0.35f, 0),
            "moo" => (150, 115, 0.55f, 0.1f, 0),
            "baa" => (330, 290, 0.4f, 0.25f, 0),
            "honk" => (380, 250, 0.3f, 0.3f, 0),
            "grunt" => (115, 75, 0.3f, 0.45f, 0),
            "fuse" => (900, 1400, 0.5f, 0.75f, 0),
            "blast" => (160, 35, 0.6f, 0.85f, 1200),
            "horse" => (520, 240, 0.4f, 0.3f, 0),
            "starfall" => (1800, 400, 0.45f, 0.15f, 0),
            "gong" => (190, 150, 0.9f, 0.12f, 0),
            "bell" => (1320, 1300, 0.28f, 0, 0),
            "beacon" => (330, 880, 0.7f, 0.1f, 0),
            "huff" => (320, 110, 0.3f, 0.55f, 1800),
            "rocket" => (500, 2300, 0.75f, 0.1f, 0),
            "burst" => (280, 45, 0.7f, 0.9f, 2000),
            "gust" => (240, 520, 0.6f, 0.95f, 1200),
            "skip" => (900, 1500, 0.07f, 0.35f, 0),
            "knock" => (280, 130, 0.09f, 0.3f, 0),
            "rustle" => (1600, 700, 0.22f, 0.94f, 5000),
            "timber" => (130, 45, 0.45f, 0.8f, 1400),
            "daydream" => (880, 1320, 0.45f, 0, 0),
            "rainbow" => (660, 1980, 0.8f, 0, 0),
            "fairy" => (1500, 2600, 0.35f, 0.04f, 0),
            "bubbles" => (700, 1700, 0.3f, 0.05f, 0),
            "thunder" => (80, 28, 1.8f, 0.93f, 250),
            "paper" => (1400, 800, 0.14f, 0.97f, 0),
            _ => (0, 0, 0, 0, 0),
        };

        sound = name.StartsWith("song_", StringComparison.Ordinal) ? Jingle(name)
            : name.StartsWith("tune_", StringComparison.Ordinal) ? Recite(name)
            : synth.Cue(name) is { } cue ? cue
            : name == "gobble" ? Gobble()
            : name == "giggle" ? Giggle()
            : name == "ratchet" ? Ratchet()
            : name == "whale" ? Whale()
            : name is "found" or "fanfare" ? Jingle(name)
            : shape.Seconds > 0 ? Synthesize(shape.From, shape.To, shape.Seconds, shape.Noise, shape.Cutoff, name.Length)
            : null;

        if (sound is not null)
        {
            effects[name] = sound;
        }

        return sound;
    }

    /// <inheritdoc />
    public void Music(string mood)
    {
        if (music is null || !GodotObject.IsInstanceValid(music) || mood == this.mood)
        {
            return;
        }

        this.mood = mood;
        fade?.Kill();

        if (mood.Length == 0)
        {
            music.Stop();
            fading?.Stop();
            return;
        }

        if (!tunes.TryGetValue(mood, out AudioStreamWav? tune))
        {
            tunes[mood] = tune = Compose(mood);
        }

        // One tune gives way to the next: the old one dies down on the other player while the new one comes up.
        if (music.Playing && fading is not null)
        {
            (music, fading) = (fading, music);
        }

        music.Stream = tune;
        music.VolumeDb = -40;
        music.Play();
        fade = music.CreateTween().SetParallel();
        fade.TweenProperty(music, "volume_db", level, fadeSeconds);

        if (fading is { Playing: true } old)
        {
            fade.TweenProperty(old, "volume_db", -60, fadeSeconds);
            fade.Chain().TweenCallback(Callable.From(old.Stop));
        }
    }

    private float Volume(float distance)
        => -8 - (Math.Max(0, distance - nearby) / (earshot - nearby) * 16);

    // What carries a tune or a signal is always heard at its own pitch; the rest differs a little each time.
    private bool Tuned(string name)
        => steady.Contains(name) || name.StartsWith("song_", StringComparison.Ordinal) || name.StartsWith("tune_", StringComparison.Ordinal);

    private AudioStreamWav Synthesize(float from, float to, float seconds, float noise, float cutoff, int seed)
    {
        int rate = 22050;
        Random random = new(seed);
        float[] samples = new float[(int)(rate * seconds)];
        float phase = 0;
        float smooth = cutoff > 0 ? 1 - MathF.Exp(-MathF.Tau * cutoff / rate) : 1;
        float makeUp = MathF.Sqrt((2 - smooth) / smooth);
        float low = 0;

        // A bare square wave is much louder to the ear than one broken up by noise.
        float height = noise > 0 ? 0.35f : 0.26f;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length;
            phase += float.Lerp(from, to, at) / rate;
            float wave = phase % 1 < 0.5f ? height : -height;
            low += (((random.NextSingle() - 0.5f) * 0.9f) - low) * smooth;
            samples[index] = float.Lerp(wave, low * makeUp, noise) * (1 - at) * MathF.Min(1, index / 80f);
        }

        return Wave(samples, rate, false);
    }

    // A key turned in a clockwork back: a run of clicks, each a little higher than the last as the spring tightens.
    private AudioStreamWav Ratchet()
    {
        int rate = 22050;
        float[] samples = new float[(int)(rate * 0.42f)];
        float phase = 0;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length * 6;
            float within = at % 1;
            phase += (700 + ((int)at * 110)) / (float)rate;
            float wave = phase % 1 < 0.5f ? 0.3f : -0.3f;
            samples[index] = wave * MathF.Max(0, 1 - (within * 4)) * MathF.Min(1, index / 40f);
        }

        return Wave(samples, rate, false);
    }

    // Two long calls from high up, each rising and sinking away with a slow waver in it.
    private AudioStreamWav Whale()
    {
        int rate = 22050;
        float[] samples = new float[(int)(rate * 2.4f)];
        float phase = 0;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length * 2;
            float within = at % 1;
            float pitch = ((int)at == 0 ? 150 : 190) + (MathF.Sin(within * MathF.PI) * 110) + (MathF.Sin(within * 38) * 7);
            phase += pitch / rate;
            float wave = (MathF.Sin(phase * MathF.Tau) * 0.3f) + (MathF.Sin(phase * MathF.Tau * 2) * 0.1f);
            samples[index] = wave * MathF.Sin(within * MathF.PI);
        }

        return Wave(samples, rate, false);
    }

    // Three short hoots that climb, each falling away, as of somebody trying not to laugh.
    private AudioStreamWav Giggle()
    {
        int rate = 22050;
        float[] samples = new float[(int)(rate * 0.36f)];
        float phase = 0;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length * 3;
            float within = at % 1;
            phase += (880 + ((int)at * 130) - (within * 260)) / rate;
            float wave = phase % 1 < 0.5f ? 0.22f : -0.22f;
            samples[index] = wave * MathF.Sin(within * MathF.PI) * MathF.Min(1, index / 80f);
        }

        return Wave(samples, rate, false);
    }

    // A turkey's call breaks into quick pulses that tumble up and down as they fall away, which one sweep cannot say.
    private AudioStreamWav Gobble()
    {
        int rate = 22050;
        float[] samples = new float[(int)(rate * 0.55f)];
        float phase = 0;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length;
            float flutter = MathF.Sin(at * MathF.Tau * 8);
            phase += (float.Lerp(520, 330, at) + (flutter * 170)) / rate;
            float wave = phase % 1 < 0.5f ? 0.3f : -0.3f;
            samples[index] = wave * (0.55f + (flutter * 0.45f)) * (1 - at) * MathF.Min(1, index / 80f);
        }

        return Wave(samples, rate, false);
    }

    // A short phrase on the lute for each song, slow and falling for the one that sends things to sleep.
    private AudioStreamWav Jingle(string name)
    {
        int rate = 22050;
        (float Beat, float[] Notes) phrase = name switch
        {
            "found" => (0.09f, [523.3f, 659.3f, 784, 1046.5f]),
            "fanfare" => (0.13f, [392, 523.3f, 659.3f, 784, 659.3f, 784, 1046.5f]),
            "song_homeward" => (0.2f, [392, 523.3f, 493.9f, 392, 329.6f, 392]),
            "song_strider" => (0.12f, [392, 440, 493.9f, 587.3f, 493.9f, 587.3f, 659.3f, 784]),
            "song_furrow" => (0.18f, [329.6f, 392, 440, 392, 523.3f, 440]),
            "song_lullaby" => (0.34f, [523.3f, 440, 392, 329.6f, 349.2f, 261.6f]),
            "song_herding" => (0.17f, [293.7f, 440, 440, 370, 293.7f, 440, 587.3f]),
            "song_rain" => (0.22f, [659.3f, 587.3f, 659.3f, 493.9f, 440, 493.9f, 329.6f]),
            "song_chantey" => (0.19f, [293.7f, 349.2f, 440, 349.2f, 293.7f, 440, 523.3f]),
            "song_polka" => (0.11f, [329.6f, 493.9f, 329.6f, 493.9f, 392, 587.3f, 392, 587.3f]),
            "song_mender" => (0.26f, [392, 493.9f, 587.3f, 784, 659.3f, 587.3f]),
            "song_fair" => (0.2f, [523.3f, 659.3f, 784, 880, 784, 1046.5f]),
            "song_round" => (0.16f, [440, 523.3f, 659.3f, 523.3f, 587.3f, 698.5f, 587.3f, 440]),
            _ => (0.2f, [440, 523.3f, 659.3f]),
        };
        float[] samples = new float[(int)(rate * phrase.Beat * (phrase.Notes.Length + 3))];

        for (int index = 0; index < phrase.Notes.Length; index++)
        {
            Pluck(samples, rate, (int)(index * phrase.Beat * rate), phrase.Notes[index], phrase.Beat * 3, 0.3f);
        }

        return Wave(samples, rate, false);
    }

    // What each instrument plays. They share a beat and a five note scale, so that any of them sound well together.
    private AudioStreamWav Recite(string name)
    {
        int rate = 22050;
        float beat = 0.25f;
        float[] scale = [261.6f, 293.7f, 329.6f, 392, 440, 523.3f, 587.3f, 659.3f, 784, 880];
        (int[] Steps, float Ring, float Octave, float Volume) part = name switch
        {
            "tune_harp" => ([0, 2, 3, 5, 7, 5, 3, 2, 1, 3, 4, 6, 8, 6, 4, 3], 5, 1, 0.2f),
            "tune_lute" => ([5, -1, 4, 3, 2, -1, 3, -1, 4, 5, 7, -1, 5, 3, 5, -1], 3, 1, 0.3f),
            "tune_piano" => ([2, 3, 5, -1, 7, 5, 3, -1, 4, 3, 2, 1, 0, 2, 0, -1], 3, 1, 0.24f),
            "tune_music_box" => ([5, 7, 8, 7, 5, -1, 4, -1, 3, 5, 7, 5, 4, -1, 2, -1, 5, 7, 8, 9, 8, -1, 7, -1, 5, 4, 3, 4, 5, -1, -1, -1], 3, 2, 0.14f),
            "tune_wind_chime" => ([8, -1, 6, 9, -1, -1, 7, -1, 5, 8, -1, -1, 9, -1, -1, 6, -1, 7, -1, -1, 8, -1, -1, -1], 6, 2, 0.1f),
            "tune_music_stand" => ([2, -1, 3, -1, 5, -1, -1, -1, 4, -1, 3, -1, 2, -1, -1, -1], 2, 1, 0.22f),
            _ => ([0, -1, 2, 0, -1, 0, 3, -1, 0, -1, 2, 0, -1, 0, 3, 3], 1, 0.35f, 0.5f),
        };
        float[] samples = new float[(int)(rate * beat * (part.Steps.Length + part.Ring))];

        for (int index = 0; index < part.Steps.Length; index++)
        {
            int start = (int)(index * beat * rate);

            if (part.Steps[index] >= 0)
            {
                if (name == "tune_music_stand")
                {
                    Sing(samples, rate, start, scale[part.Steps[index]], beat * part.Ring, part.Volume);
                }
                else
                {
                    Pluck(samples, rate, start, scale[part.Steps[index]] * part.Octave, beat * part.Ring, part.Volume);
                }
            }

            if (name == "tune_piano" && index % 4 == 0)
            {
                Pluck(samples, rate, start, scale[index % 8 == 0 ? 0 : 3] / 2, beat * 4, 0.2f);
            }
        }

        return Wave(samples, rate, false);
    }

    private void Sing(float[] samples, int rate, int start, float pitch, float seconds, float volume)
    {
        int length = (int)(seconds * rate);
        float phase = 0;

        for (int index = 0; index < length; index++)
        {
            float at = (float)index / length;
            phase += pitch * (1 + (0.012f * MathF.Sin(MathF.Tau * 5.5f * index / rate))) / rate;
            float tone = MathF.Sin(MathF.Tau * phase) + (0.4f * MathF.Sin(MathF.Tau * phase * 2)) + (0.15f * MathF.Sin(MathF.Tau * phase * 3));
            samples[(start + index) % samples.Length] += tone * volume * MathF.Min(1, index / 900f) * MathF.Min(1, (1 - at) * 4);
        }
    }

    private AudioStreamWav Compose(string mood)
    {
        int rate = 11025;
        Random random = new(mood.Aggregate(17, (sum, letter) => (sum * 31) + letter));
        float[] scale = mood switch
        {
            "mine" => [110, 130.8f, 146.8f, 164.8f, 196, 220],
            "barrow" => [146.8f, 155.6f, 185, 196, 220, 233.1f],
            "vault" => [130.8f, 155.6f, 196, 233.1f, 261.6f, 311.1f],
            "night" => [220, 261.6f, 293.7f, 329.6f, 392, 440],
            "summer" => [293.7f, 329.6f, 370, 440, 493.9f, 587.3f],
            "fall" => [220, 246.9f, 261.6f, 329.6f, 370, 440],
            "winter" => [329.6f, 392, 440, 493.9f, 587.3f, 659.3f],
            "coast" => [196, 246.9f, 293.7f, 329.6f, 392, 493.9f],
            "marsh" => [174.6f, 207.7f, 233.1f, 261.6f, 311.1f, 349.2f],
            "dunes" => [220, 233.1f, 277.2f, 293.7f, 329.6f, 349.2f],
            "isle" => [261.6f, 329.6f, 392, 440, 523.3f, 659.3f],
            "frostpeak" => [392, 466.2f, 523.3f, 587.3f, 698.5f, 784],
            "headland" => [196, 220, 261.6f, 293.7f, 392, 440],
            "hollow" => [220, 246.9f, 261.6f, 329.6f, 349.2f, 440],
            "skyholm" => [392, 440, 493.9f, 587.3f, 659.3f, 784],
            "reef" => [164.8f, 207.7f, 246.9f, 311.1f, 329.6f, 415.3f],
            "volcano" => [98, 116.5f, 146.8f, 155.6f, 196, 233.1f],
            "arena" => [146.8f, 174.6f, 220, 233.1f, 293.7f, 349.2f],
            "festival" => [329.6f, 392, 440, 523.3f, 587.3f, 659.3f],
            _ => [261.6f, 293.7f, 329.6f, 392, 440, 523.3f],
        };
        float beat = mood switch { "spring" => 0.42f, "summer" => 0.38f, "fall" => 0.52f, "winter" => 0.62f, "festival" => 0.28f, "coast" => 0.55f, "marsh" => 0.66f, "dunes" => 0.48f, "isle" => 0.36f, "barrow" => 0.6f, "vault" => 0.44f, "frostpeak" => 0.72f, "headland" => 0.64f, "hollow" => 0.68f, "skyholm" => 0.6f, "reef" => 0.8f, "volcano" => 0.56f, "arena" => 0.26f, _ => 0.7f };
        float[] samples = new float[(int)(rate * beat * 64)];
        int note = 2;

        for (int step = 0; step < 64; step++)
        {
            // The melody wanders by small steps and rests now and then; a low note holds each bar.
            note = Math.Clamp(note + random.Next(-2, 3), 0, scale.Length - 1);

            if (random.Next(4) != 0)
            {
                Pluck(samples, rate, (int)(step * beat * rate), scale[note], beat * 2.2f, 0.22f);
            }

            if (step % 8 == 0)
            {
                Pluck(samples, rate, (int)(step * beat * rate), scale[(step / 8 * 3) % 4] / 2, beat * 8, 0.2f);
            }
        }

        return Wave(samples, rate, true);
    }

    private void Pluck(float[] samples, int rate, int start, float pitch, float seconds, float volume)
    {
        int length = (int)(seconds * rate);

        for (int index = 0; index < length; index++)
        {
            float at = (float)index / length;
            float time = (float)index / rate;
            float tone = MathF.Sin(MathF.Tau * pitch * time) + (0.25f * MathF.Sin(MathF.Tau * pitch * 2 * time));
            samples[(start + index) % samples.Length] += tone * volume * MathF.Pow(1 - at, 2) * MathF.Min(1, index / 120f);
        }
    }

    private AudioStreamWav Wave(float[] samples, int rate, bool loop)
    {
        byte[] data = new byte[samples.Length * 2];

        for (int index = 0; index < samples.Length; index++)
        {
            short value = (short)(Math.Clamp(samples[index], -1, 1) * 30000);
            data[index * 2] = (byte)value;
            data[(index * 2) + 1] = (byte)(value >> 8);
        }

        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = rate,
            Data = data,
            LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopEnd = samples.Length,
        };
    }
}
