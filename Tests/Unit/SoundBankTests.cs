namespace Markwardt.TownSim;

/// <summary>Tests of how far an effect carries.</summary>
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
        bank.Play("chop", 16);
        float[] heard = Volumes();
        heard[0].ShouldBe(-8);
        heard[1].ShouldBeLessThan(-8);
        heard[1].ShouldBeGreaterThan(-24);
    }

    private float[] Volumes()
        => [.. parent.GetChildren().OfType<AudioStreamPlayer>().Take(8).Select(player => player.VolumeDb)];
}
