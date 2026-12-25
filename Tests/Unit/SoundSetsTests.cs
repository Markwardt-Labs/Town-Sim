namespace Markwardt.TownSim;

/// <summary>Tests of which steps and which background sounds go with what.</summary>
internal sealed class SoundSetsTests(Node testScene) : TestClass(testScene)
{
    private readonly ISoundSets sets = new SoundSets();

    /// <summary>Every kind of ground makes the step of a set that exists.</summary>
    [Test]
    public void EveryGroundHasAStep()
    {
        string[] known = ["grass", "dirt", "sand", "stone", "wood", "snow", "water", "mud"];

        foreach (Ground ground in Enum.GetValues<Ground>())
        {
            known.ShouldContain(sets.Footstep(ground), ground.ToString());
        }

        sets.Footstep(Ground.Grass).ShouldBe("grass");
        sets.Footstep(Ground.Path).ShouldBe("dirt");
        sets.Footstep(Ground.Dune).ShouldBe("sand");
        sets.Footstep(Ground.Cave).ShouldBe("stone");
        sets.Footstep(Ground.Bridge).ShouldBe("wood");
        sets.Footstep(Ground.Floor).ShouldBe("wood");
        sets.Footstep(Ground.Snow).ShouldBe("snow");
        sets.Footstep(Ground.Spring).ShouldBe("water");
        sets.Footstep(Ground.Mud).ShouldBe("mud");
    }

    /// <summary>No variant follows itself, every variant turns up, and the pitch stays near its own.</summary>
    [Test]
    public void StepsNeverRepeatAndVaryInPitch()
    {
        Random random = new(3);
        int last = -1;
        HashSet<int> seen = [];

        for (int step = 0; step < 400; step++)
        {
            int variant = sets.Variant(last, random);
            variant.ShouldNotBe(last);
            variant.ShouldBeInRange(0, sets.Variants - 1);
            float pitch = sets.Pitch(random);
            pitch.ShouldBeInRange(0.9f, 1.1f);
            seen.Add(variant);
            last = variant;
        }

        seen.Count.ShouldBe(sets.Variants);
    }

    /// <summary>Morning has birdsong, the afternoon insects and the evening crickets and owls, out of doors.</summary>
    [Test]
    public void TheHourChoosesTheCalls()
    {
        Gain(Scene(DayPhase.Morning), "birds").ShouldBeGreaterThan(0.3f);
        Gain(Scene(DayPhase.Morning), "crickets").ShouldBe(0);
        Gain(Scene(DayPhase.Afternoon), "insects").ShouldBeGreaterThan(0.3f);
        Gain(Scene(DayPhase.Afternoon), "birds").ShouldBe(0);
        Gain(Scene(DayPhase.Evening), "crickets").ShouldBeGreaterThan(0.3f);
        Gain(Scene(DayPhase.Evening), "owls").ShouldBeGreaterThan(0.2f);
        Gain(Scene(DayPhase.Evening, season: Season.Winter), "crickets").ShouldBe(0);
    }

    /// <summary>The place adds its own sound: the town its murmur, the shore its waves, the desert its wind, the woods their rustle, a cave its drip.</summary>
    [Test]
    public void ThePlaceChoosesTheBed()
    {
        Gain(Scene(area: "settlement"), "murmur").ShouldBeGreaterThan(0);
        Gain(Scene(area: "coast"), "waves").ShouldBeGreaterThan(0);
        Gain(Scene(area: "dunes"), "desert").ShouldBeGreaterThan(0);
        Gain(Scene(area: "forest"), "forest").ShouldBeGreaterThan(0);
        Gain(Scene(area: "frostpeak"), "wind").ShouldBeGreaterThan(0);

        AmbienceScene mine = new(DayPhase.Morning, Season.Spring, Weather.Rain, Wind.Calm, "mine_3", "", true);
        sets.Ambience(mine).ShouldBe([("drip", 0.5f)]);
        Gain(new AmbienceScene(DayPhase.Evening, Season.Spring, Weather.Sunny, Wind.Calm, "tavern_room", "", true), "murmur").ShouldBeGreaterThan(0);
    }

    /// <summary>Rain and storm are heard, the calls of the day are hushed under them, and a roof muffles the weather.</summary>
    [Test]
    public void TheWeatherCrossesTheDay()
    {
        Gain(Scene(weather: Weather.Rain), "rain").ShouldBeGreaterThan(0.5f);
        Gain(Scene(weather: Weather.Rain), "birds").ShouldBeLessThan(Gain(Scene(), "birds"));
        Gain(Scene(weather: Weather.Storm), "storm").ShouldBe(1);
        Gain(Scene(weather: Weather.Storm), "birds").ShouldBe(0);
        Gain(Scene(weather: Weather.Snow), "wind").ShouldBeGreaterThan(0);
        Gain(Scene(wind: Wind.Gale), "wind").ShouldBeGreaterThan(0.5f);

        AmbienceScene roofed = Scene(weather: Weather.Rain) with { Map = "home", Indoors = true };
        Gain(roofed, "rain").ShouldBeInRange(0.01f, 0.4f);
        Gain(roofed, "birds").ShouldBe(0);
    }

    /// <summary>Every layer a scene can ask for can be made as a sound.</summary>
    [Test]
    public void EveryLayerCanBeMade()
    {
        ISoundSynth synth = new SoundSynth();
        HashSet<string> layers = [];

        foreach (DayPhase phase in Enum.GetValues<DayPhase>())
        {
            foreach (string area in (string[])["settlement", "forest", "coast", "sea", "dunes", "frostpeak", "volcano", "marsh", ""])
            {
                foreach (Weather weather in Enum.GetValues<Weather>())
                {
                    layers.UnionWith(sets.Ambience(Scene(phase, area, weather)).Select(pair => pair.Layer));
                }
            }
        }

        layers.UnionWith(["drip"]);

        foreach (string layer in layers.Where(layer => layer is not ("birds" or "owls")))
        {
            synth.Bed(layer).Data.Length.ShouldBeGreaterThan(1000, layer);
        }

        synth.Call("birds", 1).Data.Length.ShouldBeGreaterThan(100);
        synth.Call("owls", 1).Data.Length.ShouldBeGreaterThan(100);

        foreach (string set in (string[])["grass", "dirt", "sand", "stone", "wood", "snow", "water", "mud"])
        {
            synth.Step(set, 2).Data.Length.ShouldBeGreaterThan(100, set);
        }

        foreach (string cue in (string[])["rumble", "buff", "debuff", "heartbeat", "refuse", "hit_blade", "hit_axe", "hit_pick", "hit_bow", "hit_blunt", "hit_crop", "enemy_hurt", "felled"])
        {
            synth.Cue(cue).ShouldNotBeNull(cue);
        }
    }

    private AmbienceScene Scene(DayPhase phase = DayPhase.Morning, string area = "meadow", Weather weather = Weather.Sunny, Wind wind = Wind.Calm, Season season = Season.Spring)
        => new(phase, season, weather, wind, "overworld", area, false);

    private float Gain(AmbienceScene scene, string layer)
        => sets.Ambience(scene).FirstOrDefault(pair => pair.Layer == layer).Gain;
}
