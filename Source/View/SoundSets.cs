namespace Markwardt.TownSim;

/// <summary>Which sounds go with what: the steps a ground makes and the sounds of the background in a place, at an hour, in the weather.</summary>
internal interface ISoundSets
{
    /// <summary>Gets how many variants each kind of step has.</summary>
    int Variants { get; }

    /// <summary>Gets the kind of step a ground makes.</summary>
    /// <param name="ground">The ground.</param>
    /// <returns>"grass", "dirt", "sand", "stone", "wood", "snow", "water" or "mud".</returns>
    string Footstep(Ground ground);

    /// <summary>Picks which variant of a step to play, never the one just played.</summary>
    /// <param name="last">The variant played last, or -1.</param>
    /// <param name="random">The luck.</param>
    /// <returns>The variant, from 0.</returns>
    int Variant(int last, Random random);

    /// <summary>Gets how fast a sample is played, so that no two steps sound the same.</summary>
    /// <param name="random">The luck.</param>
    /// <returns>A speed near 1.</returns>
    float Pitch(Random random);

    /// <summary>Gets what is heard behind everything else.</summary>
    /// <param name="scene">Where, when and in what weather.</param>
    /// <returns>Each sound with how loud it is, from 0 to 1; what is not listed is silent.</returns>
    IReadOnlyList<(string Layer, float Gain)> Ambience(AmbienceScene scene);
}

/// <inheritdoc />
internal sealed class SoundSets : ISoundSets
{
    /// <inheritdoc />
    public int Variants { get; } = 4;

    /// <inheritdoc />
    public string Footstep(Ground ground)
        => ground switch
        {
            Ground.Dirt or Ground.Path or Ground.Scree or Ground.Shingle or Ground.Ash => "dirt",
            Ground.Sand or Ground.Dune => "sand",
            Ground.Stone or Ground.Cave or Ground.Sandstone or Ground.Basalt or Ground.Plating or Ground.Brine or Ground.Vent or Ground.Ice or Ground.Cliff or Ground.Crag or Ground.Bluff or Ground.Bulkhead => "stone",
            Ground.Floor or Ground.Bridge => "wood",
            Ground.Snow => "snow",
            Ground.Water or Ground.Spring or Ground.Onsen or Ground.Seabed => "water",
            Ground.Mud => "mud",
            _ => "grass",
        };

    /// <inheritdoc />
    public int Variant(int last, Random random)
    {
        int pick = random.Next(Variants - 1);
        return pick >= last && last >= 0 ? pick + 1 : pick;
    }

    /// <inheritdoc />
    public float Pitch(Random random)
        => 0.92f + (random.NextSingle() * 0.16f);

    /// <inheritdoc />
    public IReadOnlyList<(string Layer, float Gain)> Ambience(AmbienceScene scene)
    {
        Dictionary<string, float> layers = [];
        bool raining = scene.Weather is Weather.Rain or Weather.Storm;

        void Add(string layer, float gain)
        {
            layers[layer] = MathF.Min(1, layers.GetValueOrDefault(layer) + gain);
        }

        if (scene.Map.IsUnderground || scene.Map == "seacave")
        {
            Add("drip", scene.Map == "seacave" ? 0.6f : 0.5f);

            if (scene.Map == "seacave")
            {
                Add("waves", 0.4f);
            }

            return [.. layers.Select(pair => (pair.Key, pair.Value))];
        }

        if (scene.Indoors)
        {
            // Rain is heard through a roof, and a tavern is full of talk.
            Add("rain", raining ? 0.25f : 0);
            Add("storm", scene.Weather == Weather.Storm ? 0.2f : 0);
            Add("murmur", scene.Map == "tavern_room" ? 0.5f : scene.Map == "arena" ? 0.3f : 0);
            Add("waves", scene.Map == "reef" ? 0.7f : 0);
            return [.. layers.Where(pair => pair.Value > 0).Select(pair => (pair.Key, pair.Value))];
        }

        float quiet = scene.Weather switch { Weather.Storm => 0, Weather.Rain => 0.3f, Weather.Snow => 0.5f, _ => 1 };
        bool cold = scene.Season == Season.Winter || scene.Area is "frostpeak" or "glacier";
        Add("rain", scene.Weather == Weather.Rain ? 0.7f : 0);
        Add("storm", scene.Weather == Weather.Storm ? 1 : 0);
        Add("wind", scene.Weather switch { Weather.Storm => 0.35f, Weather.Snow => 0.4f, _ => 0 });
        Add("wind", scene.Wind switch { Wind.Gale => 0.8f, Wind.Breezy => 0.3f, _ => scene.Phase == DayPhase.Afternoon ? 0.12f : 0 });

        switch (scene.Phase)
        {
            case DayPhase.Morning:
                Add("birds", (cold ? 0.25f : 0.6f) * quiet);
                break;
            case DayPhase.Afternoon:
                Add("insects", cold ? 0 : 0.45f * quiet);
                break;
            default:
                Add("crickets", cold ? 0 : 0.5f * quiet);
                Add("owls", scene.Area is "frostpeak" or "glacier" or "dunes" or "volcano" or "cinder" or "sea" ? 0 : 0.4f * quiet);
                break;
        }

        switch (scene.Area)
        {
            case "settlement":
                Add("murmur", scene.Phase == DayPhase.Evening ? 0.2f : 0.3f);
                break;
            case "forest" or "highlands" or "hollow" or "ruins":
                Add("forest", 0.5f);
                break;
            case "coast" or "isle" or "corsair" or "mangrove" or "headland":
                Add("waves", 0.6f);
                break;
            case "sea" or "reef":
                Add("waves", 0.8f);
                break;
            case "dunes":
                Add("desert", 0.6f);
                break;
            case "frostpeak" or "glacier" or "skyholm":
                Add("wind", 0.5f);
                break;
            case "volcano" or "cinder":
                Add("wind", 0.3f);
                break;
            case "marsh":
                Add("insects", cold ? 0 : 0.4f * quiet);
                Add("forest", 0.2f);
                break;
        }

        return [.. layers.Where(pair => pair.Value > 0.001f).Select(pair => (pair.Key, pair.Value))];
    }
}
