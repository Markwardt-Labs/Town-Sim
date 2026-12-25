namespace Markwardt.TownSim;

/// <summary>Tests that every sound the game asks for is there to be made, and is made cleanly.</summary>
internal sealed class SoundNamesTests(Node testScene) : TestClass(testScene)
{
    private readonly ISoundBank bank = new SoundBank();

    /// <summary>No name asked for in the code or the catalog falls back to the blip, and none of them clicks or clips.</summary>
    [Test]
    public void EveryNameAskedForHasACleanSound()
    {
        string[] names = [.. Asked().Order()];
        names.ShouldContain("pickup");
        names.ShouldContain("weed_cut");

        foreach (string name in names)
        {
            AudioStreamWav? sound = bank.Effect(name);
            sound.ShouldNotBeNull(name);
            float[] samples = Samples(sound);
            MathF.Abs(samples[0]).ShouldBeLessThan(0.02f, name);
            MathF.Abs(samples[^1]).ShouldBeLessThan(0.02f, name);
            samples.Max(MathF.Abs).ShouldBeLessThan(0.9f, name);
        }
    }

    /// <summary>Steps and calls neither click nor clip, and the beds do not clip however long they go on.</summary>
    [Test]
    public void StepsCallsAndBedsAreClean()
    {
        ISoundSynth synth = new SoundSynth();
        List<AudioStreamWav> brief = [synth.Call("birds", 0), synth.Call("owls", 0)];
        brief.AddRange(new[] { "grass", "dirt", "sand", "stone", "wood", "snow", "water", "mud" }.Select(set => synth.Step(set, 0)));

        foreach (AudioStreamWav sound in brief)
        {
            float[] samples = Samples(sound);
            MathF.Abs(samples[0]).ShouldBeLessThan(0.02f);
            MathF.Abs(samples[^1]).ShouldBeLessThan(0.02f);
            samples.Max(MathF.Abs).ShouldBeLessThan(0.9f);
        }

        foreach (string layer in (string[])["rain", "storm", "wind", "waves", "drip", "desert", "forest", "murmur", "insects", "crickets"])
        {
            Samples(synth.Bed(layer)).Max(MathF.Abs).ShouldBeLessThan(0.9f, layer);
        }
    }

    private float[] Samples(AudioStreamWav sound)
    {
        byte[] data = sound.Data;
        return [.. Enumerable.Range(0, data.Length / 2).Select(index => (short)(data[index * 2] | (data[(index * 2) + 1] << 8)) / 32768f)];
    }

    // The names written out at the calls, and those put together from the catalog or chosen as the game runs.
    private HashSet<string> Asked()
    {
        ICatalog catalog = new Catalog();
        string[] places = ["home", "arena", "settlement", "plaza"];
        HashSet<string> names = [.. Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories)
            .SelectMany(File.ReadLines)
            .Where(line => Regex.IsMatch(line, @"\bSound\(|Sounds\.Play\(|Sounded\?\.Invoke\(|SimEventKind\.Sound|Break\(context,"))
            .SelectMany(line => Regex.Matches(line, "\"([a-z]+(_[a-z]+)*)\"").Select(match => match.Groups[1].Value))
            .Except(places)];
        names.UnionWith(catalog.Animals.Values.Select(animal => animal.Call));
        names.UnionWith(catalog.Songs.Select(song => "song_" + song.Id));
        names.UnionWith(((string[])["piano", "lute", "harp", "music_box", "music_stand", "hand_drum", "wind_chime"]).Select(item => "tune_" + item));
        names.UnionWith(["horse", "gust", "huff", "rumble", "buff", "debuff", "heartbeat", "rustle", "giggle", "hit_blade", "hit_axe", "hit_pick", "hit_bow", "hit_blunt", "hit_crop"]);
        return names;
    }
}
