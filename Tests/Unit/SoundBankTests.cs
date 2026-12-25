namespace Markwardt.TownSim;

/// <summary>Tests of how effects are played: how far they carry, many at once and switched off.</summary>
internal sealed class SoundBankTests(Node testScene) : TestClass(testScene)
{
    private SoundBank bank = null!;
    private Node parent = null!;

    /// <summary>Gives a bank some players to sound through.</summary>
    [Setup]
    public void Setup()
    {
        bank = new SoundBank();
        parent = new Node();
        TestScene.AddChild(parent);
        bank.Attach(parent);
    }

    /// <summary>Takes the players away again.</summary>
    [Cleanup]
    public void Cleanup()
        => parent.QueueFree();

    /// <summary>A sound beyond earshot is not played, and one further off than the nearby is quieter than one close by.</summary>
    [Test]
    public void SoundsFadeWithDistanceAndCarryOnlySoFar()
    {
        bank.Play("chop", 40);
        Volumes().ShouldBe([-8, -8, -8, -8, -8, -8, -8, -8]);

        bank.Play("chop", 3);
        bank.Play("mine", 16);
        float[] heard = Volumes();
        heard[0].ShouldBe(-8);
        heard[1].ShouldBeLessThan(-8);
        heard[1].ShouldBeGreaterThan(-24);
    }

    /// <summary>The same sound many times at once is heard as one, as near as the nearest of them.</summary>
    [Test]
    public void ManyAtOnceSoundAsOne()
    {
        bank.Play("pickup", 20);

        for (int item = 0; item < 10; item++)
        {
            bank.Play("pickup", 2);
        }

        parent.GetChildren().OfType<AudioStreamPlayer>().Count(player => player.Playing).ShouldBe(1);
        Volumes()[0].ShouldBe(-8);
    }

    /// <summary>Switching sounds off stops what is already sounding.</summary>
    [Test]
    public void MutingStopsWhatIsSounding()
    {
        bank.Play("song_rain");
        bank.Muted = true;
        parent.GetChildren().OfType<AudioStreamPlayer>().Count(player => player.Playing).ShouldBe(0);
    }

    private float[] Volumes()
        => [.. parent.GetChildren().OfType<AudioStreamPlayer>().Take(8).Select(player => player.VolumeDb)];
}
