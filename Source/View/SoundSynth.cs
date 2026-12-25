namespace Markwardt.TownSim;

/// <summary>Makes the sounds that are not a single sweep: steps, the beds of sound heard behind everything, birdsong and cues.</summary>
internal interface ISoundSynth
{
    /// <summary>Makes a step.</summary>
    /// <param name="set">"grass", "dirt", "sand", "stone", "wood", "snow", "water" or "mud".</param>
    /// <param name="variant">Which of the variants of it.</param>
    /// <returns>The sound.</returns>
    AudioStreamWav Step(string set, int variant);

    /// <summary>Makes a sound that goes on and on, to be looped.</summary>
    /// <param name="layer">"rain", "storm", "wind", "waves", "drip", "desert", "forest", "murmur", "insects" or "crickets".</param>
    /// <returns>The sound.</returns>
    AudioStreamWav Bed(string layer);

    /// <summary>Makes a short call heard now and then.</summary>
    /// <param name="layer">"birds" or "owls".</param>
    /// <param name="variant">Which of the calls.</param>
    /// <returns>The sound.</returns>
    AudioStreamWav Call(string layer, int variant);

    /// <summary>Makes a cue of the body or of play.</summary>
    /// <param name="name">"rumble", "buff", "debuff", "heartbeat", "refuse", "hit_blade", "hit_axe", "hit_pick", "hit_bow", "hit_blunt", "hit_crop", "enemy_hurt" or "felled".</param>
    /// <returns>The sound, or null for a name it does not know.</returns>
    AudioStreamWav? Cue(string name);
}

/// <inheritdoc />
internal sealed class SoundSynth : ISoundSynth
{
    private readonly int rate = 22050;

    /// <inheritdoc />
    public AudioStreamWav Step(string set, int variant)
    {
        Random random = new(set.Aggregate(17, (sum, letter) => (sum * 31) + letter) + variant);
        // The level of each set is chosen so that no ground is much louder underfoot than another.
        (float seconds, float cutoff, float body, float pitch, float grit, float level) = set switch
        {
            "dirt" => (0.09f, 1500f, 0.5f, 110f, 0.7f, 0.91f),
            "sand" => (0.13f, 3200f, 0.1f, 90f, 0.9f, 0.45f),
            "stone" => (0.07f, 4200f, 0.55f, 330f, 0.35f, 0.98f),
            "wood" => (0.09f, 2200f, 0.9f, 190f, 0.2f, 0.84f),
            "snow" => (0.14f, 2600f, 0.25f, 120f, 1f, 0.38f),
            "water" => (0.18f, 1800f, 0.3f, 520f, 0.8f, 0.7f),
            "mud" => (0.16f, 600f, 0.7f, 70f, 0.8f, 0.98f),
            _ => (0.1f, 2400f, 0.3f, 100f, 0.85f, 0.7f),
        };
        float[] samples = new float[(int)(rate * seconds)];
        float low = 0;
        float smooth = cutoff / rate * MathF.Tau;
        float phase = 0;
        float jitter = 0.9f + (random.NextSingle() * 0.2f);

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length;
            float hiss = ((random.NextSingle() * 2) - 1);
            low += (hiss - low) * MathF.Min(1, smooth);
            float tone = 0;

            if (body > 0)
            {
                phase += (set == "water" ? float.Lerp(pitch * 0.6f, pitch * 1.4f, at) : pitch) * jitter / rate;
                tone = MathF.Sin(phase * MathF.Tau) * body * MathF.Exp(-at * 6);
            }

            float envelope = set switch
            {
                "snow" => (at < 0.5f ? MathF.Sin(at * MathF.PI * 2) : MathF.Sin((at - 0.5f) * MathF.PI * 2) * 0.7f) * MathF.Exp(-at),
                "sand" => MathF.Sin(at * MathF.PI) * MathF.Exp(-at * 1.5f),
                "mud" => MathF.Sin(at * MathF.PI) * (1 - at),
                _ => MathF.Exp(-at * 7),
            };
            samples[index] = ((low * grit * 1.6f) + tone) * envelope * level * MathF.Min(1, index / 30f);
        }

        return Wave(samples, rate, false);
    }

    /// <inheritdoc />
    public AudioStreamWav Bed(string layer)
    {
        int bed = 11025;
        float seconds = layer == "drip" ? 6 : 4;
        int count = (int)(bed * seconds);
        Random random = new(layer.Aggregate(17, (sum, letter) => (sum * 31) + letter));
        float low = 0;
        float lower = 0;
        (float cutoff, float depth, float loudness) = layer switch
        {
            "rain" => (4800f, 0.0f, 0.27f),
            "storm" => (3000f, 0.15f, 0.32f),
            "wind" => (500f, 0.5f, 0.16f),
            "waves" => (900f, 0.85f, 0.2f),
            "desert" => (700f, 0.6f, 0.17f),
            "forest" => (1100f, 0.4f, 0.15f),
            "murmur" => (700f, 0.8f, 0.16f),
            _ => (3000f, 0, 0),
        };
        float smooth = MathF.Min(1, cutoff / bed * MathF.Tau);

        // Noise does not come round on itself, so a little more of it is made and faded into the start.
        int overlap = loudness > 0 ? 1024 : 0;
        float[] samples = new float[count + overlap];

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / count;
            float noise = (random.NextSingle() * 2) - 1;
            low += (noise - low) * smooth;
            lower += (low - lower) * smooth;
            float value = layer switch
            {
                "rain" => (noise * 0.35f) + (low * 0.5f),
                "storm" => (noise * 0.4f) + (low * 0.7f),
                "drip" => 0,
                "insects" => Pulses(index, bed, 5200, 22, 0.35f) * 0.3f,
                "crickets" => Pulses(index, bed, 3400, 7, 0.55f) * 0.25f,
                _ => lower,
            };

            if (depth > 0)
            {
                // Whole cycles fit the loop, so that its end meets its beginning.
                float swell = layer switch
                {
                    "waves" => 0.55f + (0.45f * MathF.Sin(at * MathF.Tau)),
                    "wind" => 0.6f + (0.4f * MathF.Sin(at * MathF.Tau) * MathF.Cos(at * MathF.Tau * 2)),
                    "murmur" => 0.5f + (0.5f * MathF.Sin(at * MathF.Tau * 9) * MathF.Sin(at * MathF.Tau * 4)),
                    _ => 0.7f + (0.3f * MathF.Sin(at * MathF.Tau * 3)),
                };
                value *= (1 - depth) + (depth * swell);
            }

            samples[index] = value;
        }

        if (overlap > 0)
        {
            samples = Looped(samples, count, loudness);
        }

        if (layer == "drip")
        {
            for (int drop = 0; drop < 5; drop++)
            {
                int start = (int)(count * ((drop + random.NextSingle() * 0.6f) / 5f));
                float pitch = 700 + (random.NextSingle() * 500);

                for (int index = 0; index < bed / 5 && start + index < count; index++)
                {
                    float at = (float)index / (bed / 5);
                    samples[start + index] += MathF.Sin(MathF.Tau * pitch * (1 + at) * index / bed) * MathF.Exp(-at * 9) * 0.4f * MathF.Min(1, index / 30f);
                }
            }
        }

        return Wave(samples, bed, true);
    }

    /// <inheritdoc />
    public AudioStreamWav Call(string layer, int variant)
    {
        float[] samples;

        if (layer == "owls")
        {
            samples = new float[(int)(rate * 0.9f)];
            float phase = 0;

            for (int index = 0; index < samples.Length; index++)
            {
                float at = (float)index / samples.Length;
                float note = at < 0.35f ? at / 0.35f : at is > 0.5f and < 0.85f ? (at - 0.5f) / 0.35f : -1;

                if (note >= 0)
                {
                    phase += (360 - (note * 40) + (variant * 25)) / rate;
                    samples[index] = (MathF.Sin(phase * MathF.Tau) + (0.3f * MathF.Sin(phase * MathF.Tau * 2))) * MathF.Sin(note * MathF.PI) * 0.4f;
                }
            }

            return Wave(samples, rate, false);
        }

        int notes = 2 + (variant % 3);
        samples = new float[(int)(rate * 0.1f * notes)];
        float tone = 0;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length * notes;
            float within = at % 1;
            float up = 2600 + (variant * 380) + ((int)at * 220 * (variant % 2 == 0 ? 1 : -1));
            tone += (up + (within * 700 * (variant % 2 == 0 ? 1 : -1))) / rate;
            samples[index] = MathF.Sin(tone * MathF.Tau) * MathF.Sin(within * MathF.PI) * 0.3f * (within < 0.8f ? 1 : 0.3f);
        }

        return Wave(samples, rate, false);
    }

    /// <inheritdoc />
    public AudioStreamWav? Cue(string name)
    {
        float[] samples;

        switch (name)
        {
            case "rumble":
                samples = Rumble();
                break;
            case "heartbeat":
                samples = new float[(int)(rate * 0.7f)];
                Thump(samples, 0, 62, 0.5f);
                Thump(samples, (int)(rate * 0.22f), 52, 0.38f);
                break;
            case "buff":
                samples = new float[(int)(rate * 0.8f)];
                Tinkle(samples, 0, 784, 0.55f);
                Tinkle(samples, (int)(rate * 0.12f), 1175, 0.6f);
                break;
            case "debuff":
                samples = new float[(int)(rate * 0.7f)];
                Tinkle(samples, 0, 220, 0.4f, 0.5f);
                Tinkle(samples, (int)(rate * 0.18f), 165, 0.5f, 0.5f);
                break;
            case "refuse":
                // Two soft low notes, the second lower: "not this", and quiet enough to hear many times.
                samples = new float[(int)(rate * 0.26f)];
                Thump(samples, 0, 196, 0.28f);
                Thump(samples, (int)(rate * 0.09f), 147, 0.24f);
                break;
            case "hit_blade":
                samples = Strike(0.16f, 1900, 3500, 0.5f, 0.12f);
                break;
            case "hit_axe":
                samples = Strike(0.2f, 260, 1500, 0.85f, 0.4f);
                break;
            case "hit_pick":
                samples = Strike(0.14f, 1100, 3600, 0.5f, 0.35f);
                break;
            case "hit_bow":
                samples = Strike(0.13f, 700, 2400, 0.6f, 0.2f);
                break;
            case "hit_blunt":
                samples = Strike(0.18f, 140, 900, 0.9f, 0.6f);
                break;
            case "hit_crop":
                samples = Strike(0.09f, 2400, 5200, 0.2f, 0.05f);
                break;
            case "enemy_hurt":
                samples = Strike(0.2f, 420, 1700, 0.45f, 0.5f);
                break;
            case "felled":
                samples = Strike(0.3f, 190, 1100, 0.7f, 0.35f);
                break;
            default:
                return null;
        }

        return Wave(samples, rate, false);
    }

    private float Pulses(int index, int bed, float carrier, float chirpsPerSecond, float duty)
    {
        float time = (float)index / bed;
        float beat = time * chirpsPerSecond % 1;
        float gate = beat < duty ? MathF.Sin(beat / duty * MathF.PI) : 0;
        float group = 0.5f + (0.5f * MathF.Sin(time * MathF.Tau * 0.5f));
        return MathF.Sin(MathF.Tau * carrier * time) * gate * group;
    }

    // Fades what runs past the end into the start, at even power, and brings the whole to the loudness wanted.
    private float[] Looped(float[] noise, int count, float loudness)
    {
        float[] samples = noise[..count];
        int overlap = noise.Length - count;

        for (int index = 0; index < overlap; index++)
        {
            float mix = (float)index / overlap * MathF.PI / 2;
            samples[index] = (samples[index] * MathF.Sin(mix)) + (noise[count + index] * MathF.Cos(mix));
        }

        float gain = loudness / MathF.Sqrt(samples.Sum(sample => sample * sample) / count);

        for (int index = 0; index < count; index++)
        {
            samples[index] *= gain;
        }

        return samples;
    }

    private float[] Rumble()
    {
        float[] samples = new float[(int)(rate * 0.9f)];
        Random random = new(7);
        float low = 0;
        float phase = 0;

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length;
            low += (((random.NextSingle() * 2) - 1) - low) * 0.02f;
            phase += float.Lerp(78, 46, at) / rate;
            float swell = MathF.Sin(at * MathF.PI) * (0.6f + (0.4f * MathF.Sin(at * MathF.Tau * 5)));
            samples[index] = ((low * 3) + (MathF.Sin(phase * MathF.Tau) * 0.5f)) * swell * 0.5f;
        }

        return samples;
    }

    private void Thump(float[] samples, int start, float pitch, float volume)
    {
        for (int index = 0; index < rate / 6 && start + index < samples.Length; index++)
        {
            float at = (float)index / (rate / 6);
            samples[start + index] += MathF.Sin(MathF.Tau * float.Lerp(pitch * 1.6f, pitch, MathF.Min(1, at * 4)) * index / rate) * MathF.Exp(-at * 7) * volume;
        }
    }

    private void Tinkle(float[] samples, int start, float pitch, float volume, float wave = 0.25f)
    {
        for (int index = 0; index < rate / 2 && start + index < samples.Length; index++)
        {
            float at = (float)index / (rate / 2);
            float time = (float)index / rate;
            float tone = MathF.Sin(MathF.Tau * pitch * time) + (wave * MathF.Sin(MathF.Tau * pitch * 2 * time));
            samples[start + index] += tone * volume * 0.5f * MathF.Pow(1 - at, 2) * MathF.Min(1, index / 60f);
        }
    }

    private float[] Strike(float seconds, float pitch, float grit, float noise, float body)
    {
        float[] samples = new float[(int)(rate * seconds)];
        Random random = new((int)pitch);
        float low = 0;
        float smooth = MathF.Min(1, grit / rate * MathF.Tau);

        for (int index = 0; index < samples.Length; index++)
        {
            float at = (float)index / samples.Length;
            low += (((random.NextSingle() * 2) - 1) - low) * smooth;
            float tone = MathF.Sin(MathF.Tau * pitch * float.Lerp(1.3f, 0.7f, at) * index / rate);
            samples[index] = ((low * noise * 1.5f) + (tone * (1 - noise + body) * 0.5f)) * MathF.Exp(-at * 6) * MathF.Min(1, index / 25f);
        }

        return samples;
    }

    private AudioStreamWav Wave(float[] samples, int mix, bool loop)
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
            MixRate = mix,
            Data = data,
            LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopEnd = samples.Length,
        };
    }
}
