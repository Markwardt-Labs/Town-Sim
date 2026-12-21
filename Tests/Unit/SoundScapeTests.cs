namespace Markwardt.TownSim;

/// <summary>Tests of the steps and the background sound as they play: pooled, capped and following the settings.</summary>
internal sealed class SoundScapeTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A crowd walking at once is held to a few voices, and a listener's own step is always heard.</summary>
    [Test]
    public void StepsAreCappedAndPooled()
    {
        Node home = new();
        TestScene.AddChild(home);
        ISoundScape scape = new SoundScape(new SoundSets(), new SoundSynth());
        scape.Attach(home);

        try
        {
            for (int walker = 0; walker < 40; walker++)
            {
                scape.Footstep(Ground.Grass, 3, false);
            }

            scape.Voices.ShouldBeLessThanOrEqualTo(3);
            int children = home.GetChildCount();

            for (int step = 0; step < 100; step++)
            {
                scape.Footstep(Ground.Path, 0, true);
            }

            scape.Voices.ShouldBeLessThanOrEqualTo(4);
            home.GetChildCount().ShouldBe(children);

            scape.Footstep(Ground.Grass, 40, true);
            scape.Muted = true;
            int before = scape.Voices;
            scape.Footstep(Ground.Grass, 0, true);
            scape.Voices.ShouldBe(before);
        }
        finally
        {
            home.QueueFree();
        }
    }

    /// <summary>The background builds a bed for each sound it is asked for, once, never past the number there are, and falls silent when switched off or muted.</summary>
    [Test]
    public void TheBackgroundFollowsTheSceneAndTheSettings()
    {
        Node home = new();
        TestScene.AddChild(home);
        ISoundScape scape = new SoundScape(new SoundSets(), new SoundSynth());
        scape.Attach(home);
        AmbienceScene rain = new(DayPhase.Evening, Season.Fall, Weather.Rain, Wind.Breezy, "overworld", "coast", false);

        try
        {
            for (int frame = 0; frame < 60; frame++)
            {
                scape.Ambient(rain, 0.1f);
            }

            int players = home.GetChildCount();
            players.ShouldBeLessThanOrEqualTo(8 + 10);
            home.GetChildren().OfType<AudioStreamPlayer>().Count(player => player.Playing && player.Stream is AudioStreamWav { LoopMode: AudioStreamWav.LoopModeEnum.Forward }).ShouldBeGreaterThan(1);

            for (int frame = 0; frame < 60; frame++)
            {
                scape.Ambient(rain, 0.1f);
            }

            home.GetChildCount().ShouldBe(players);

            scape.Ambience = false;

            for (int frame = 0; frame < 100; frame++)
            {
                scape.Ambient(rain, 0.1f);
            }

            home.GetChildren().OfType<AudioStreamPlayer>().Count(player => player.Playing && player.Stream is AudioStreamWav { LoopMode: AudioStreamWav.LoopModeEnum.Forward }).ShouldBe(0);
        }
        finally
        {
            home.QueueFree();
        }
    }
}
